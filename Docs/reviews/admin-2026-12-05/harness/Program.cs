using System.Reflection;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RMS.BLL.DTOs;
using RMS.BLL.Services;
using RMS.Core.Entities;
using RMS.Core.Interfaces;
using RMS.DAL;
using RMS.DAL.UnitOfWork;
using RMS.Web.Areas.Admin.Controllers;
using RMS.Web.Areas.Admin.Models;
using RMS.Web.Controllers;
using RMS.Web.Security;
using AppEntity=RMS.Core.Entities.Application;

var results=new List<AuditResult>();
async Task Case(string id,string area,string expected,Func<Fixture,Task<bool>> test){
 using var f=new Fixture();
 try{var ok=await test(f);results.Add(new(id,area,expected,ok?"PASS":"FAIL",ok?"Invariant held":"Invariant violated"));}
 catch(Exception ex){results.Add(new(id,area,expected,"ERROR",ex.GetType().Name+": "+ex.Message));}
}
Task<bool> B(bool value)=>Task.FromResult(value);

await Case("AUTH-01","Authorization","All five Admin controllers require system ADMIN",async f=>{
 foreach(var type in new[]{typeof(DashboardController),typeof(EmployerRequestController),typeof(JobApprovalController),typeof(UserManageController),typeof(JobReportController)}){
  var attrs=type.GetCustomAttributes<AuthorizeAttribute>(true).ToArray();
  var services=new ServiceCollection().AddLogging().AddAuthorization().BuildServiceProvider();
  var policy=await AuthorizationPolicy.CombineAsync(services.GetRequiredService<IAuthorizationPolicyProvider>(),attrs);
  var auth=services.GetRequiredService<IAuthorizationService>();
  if(!(await auth.AuthorizeAsync(Fixture.Principal("ADMIN"),null,policy)).Succeeded)return false;
  foreach(var role in new[]{"CANDIDATE","EMPLOYER",""})if((await auth.AuthorizeAsync(Fixture.Principal(role),null,policy)).Succeeded)return false;
 } return true;
});
await Case("AUTH-02","Authorization","All Admin mutations declare POST and antiforgery",f=>B(new[]{typeof(EmployerRequestController),typeof(JobApprovalController),typeof(UserManageController),typeof(JobReportController)}.SelectMany(t=>t.GetMethods(BindingFlags.DeclaredOnly|BindingFlags.Public|BindingFlags.Instance)).Where(m=>m.GetCustomAttribute<HttpPostAttribute>()!=null).All(m=>m.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>()!=null)));
await Case("AUTH-03","Authorization","Self-registration cannot obtain system ADMIN",async f=>{
 var register=await f.Auth.RegisterAsync(new RegisterDto{Email="new-admin@audit.invalid",Password=Fixture.Password,Role="ADMIN",FullName="Synthetic"});
 if(!register.Success)return true;
 var user=f.U.Repo<User>().Items.Single(u=>u.Email=="new-admin@audit.invalid");
 var otp=f.U.Repo<UserOtp>().Items.Single(o=>o.UserId==user.Id);
 var verified=await f.Auth.VerifyRegisterOtpAsync(new VerifyOtpDto{Email=user.Email,OtpCode=otp.OtpCode});
 if(!verified.Success)return true;
 var login=await f.Auth.LoginAsync(new LoginDto{Email=user.Email,Password=Fixture.Password});
 return !login.Success || user.Role!="ADMIN";
});
await Case("AUTH-04","Admin login","Verified active Admin can login",async f=>{f.Admin.PasswordHash=BCrypt.Net.BCrypt.HashPassword(Fixture.Password);return (await f.Auth.LoginAsync(new LoginDto{Email=f.Admin.Email,Password=Fixture.Password})).Success;});
await Case("AUTH-05","Admin login","Blocked Admin cannot create a fresh session",async f=>{f.Admin.Status="BLOCKED";f.Admin.PasswordHash=BCrypt.Net.BCrypt.HashPassword(Fixture.Password);return !(await f.Auth.LoginAsync(new LoginDto{Email=f.Admin.Email,Password=Fixture.Password})).Success;});
await Case("AUTH-06","Admin login","Wrong password rejected",async f=>!(await f.Auth.LoginAsync(new LoginDto{Email=f.Admin.Email,Password="invalid"})).Success);
await Case("AUTH-07","Admin login","Google does not login existing system Admin",async f=>!(await f.Auth.LoginWithGoogleAsync(f.Admin.Email,"Admin",null,"audit","loopback")).Success);
await Case("AUTH-08","Admin session","Logout signs out cookie and revokes refresh token",async f=>{
 f.U.UserRefreshTokens.Add(new UserRefreshToken{UserId=1,Token="synthetic-refresh",ExpiredAt=DateTime.UtcNow.AddDays(1)});
 var http=f.Context();http.Request.Headers.Cookie="refreshToken=synthetic-refresh";
 var auth=new RecordingAuthentication();http.RequestServices=new ServiceCollection().AddSingleton<IAuthenticationService>(auth).BuildServiceProvider();
 var c=f.Setup(new AuthController(f.U,f.Auth,null),http);
 await c.Logout();return auth.SignedOut&&f.U.Repo<UserRefreshToken>().Items.All(t=>t.IsRevoked);
});
await Case("AUTH-09","Admin password","Valid OTP and old password change Admin password",async f=>{
 f.Admin.PasswordHash=BCrypt.Net.BCrypt.HashPassword(Fixture.Password);await f.Auth.RequestChangePasswordOtpAsync(1);
 var code=f.U.Repo<UserOtp>().Items.Single().OtpCode;
 return f.Auth.ChangePassword(1,new ChangePasswordDto{OldPassword=Fixture.Password,NewPassword="SyntheticNew!42",OtpCode=code}).Success&&BCrypt.Net.BCrypt.Verify("SyntheticNew!42",f.Admin.PasswordHash);
});
await Case("AUTH-10","Admin password","Password change revokes existing refresh sessions",async f=>{
 f.Admin.PasswordHash=BCrypt.Net.BCrypt.HashPassword(Fixture.Password);
 f.U.UserRefreshTokens.Add(new UserRefreshToken{UserId=1,Token="audit-token",ExpiredAt=DateTime.UtcNow.AddDays(1)});
 await f.Auth.RequestChangePasswordOtpAsync(1);
 f.Auth.ChangePassword(1,new ChangePasswordDto{OldPassword=Fixture.Password,NewPassword="SyntheticNew!42",OtpCode=f.U.Repo<UserOtp>().Items.Single().OtpCode});
 return f.U.Repo<UserRefreshToken>().Items.All(t=>t.IsRevoked);
});

await Case("DASH-01","Dashboard","Dashboard excludes deleted records and expired jobs",f=>{
 f.U.Candidates.Add(new Candidate{Id=31,UserId=4,IsDeleted=true});
 f.U.Jobs.Add(new Job{Id=21,CompanyId=10,Status="PUBLISHED",Deadline=DateTime.Today.AddDays(-1)});
 var c=f.Setup(new DashboardController(f.U));c.Index();
 return B((int)c.ViewData["TotalCandidates"]==1&&(int)c.ViewData["TotalCompanies"]==1&&(int)c.ViewData["ActiveJobs"]==1&&(int)c.ViewData["TotalUsers"]==3);
});
await Case("DASH-02","Dashboard","Blocked company jobs are not counted as active",f=>{f.Company.Status="BLOCKED";var c=f.Setup(new DashboardController(f.U));c.Index();return B((int)c.ViewData["ActiveJobs"]==0);});

await Case("EMP-01","Company list","Default filter is PENDING and global tabs count all records",f=>{
 f.Company.Status="PENDING";f.U.Companies.Add(new Company{Id=11,CompanyName="Approved",Status="APPROVED"});f.U.Companies.Add(new Company{Id=12,IsDeleted=true,Status="PENDING"});
 var vm=(EmployerRequestIndexViewModel)((ViewResult)f.Employers().Index()).Model;
 return B(vm.Companies.Count==1&&vm.PendingCount==1&&vm.ApprovedCount==1&&vm.AllCount==2);
});
await Case("EMP-02","Company list","Company search matches owner email with ALL filter",f=>{var vm=(EmployerRequestIndexViewModel)((ViewResult)f.Employers().Index("ALL",f.Owner.Email)).Model;return B(vm.Companies.Count==1);});
await Case("EMP-03","Company detail","Missing/deleted company returns 404",f=>{f.Company.IsDeleted=true;return B(f.Employers().Detail(10) is NotFoundObjectResult&&f.Employers().Detail(999) is NotFoundObjectResult);});
await Case("EMP-04","Company detail","Detail and list select company ADMIN owner consistently",f=>{
 f.U.Repo<CompanyMember>().Items.Insert(0,new CompanyMember{CompanyId=10,UserId=3,CompanyRole="HR_STAFF"});
 var data=JsonSerializer.SerializeToElement(((JsonResult)f.Employers().Detail(10)).Value);
 return B(data.GetProperty("data").GetProperty("Owner").GetProperty("Id").GetInt32()==f.Owner.Id);
});
await Case("EMP-05","Company approve","Approval activates owner and clears rejection",async f=>{f.Company.Status="PENDING";f.Company.RejectionReason="Old";f.Owner.Status="INACTIVE";await f.Employers().Approve(10);return f.Company.Status=="APPROVED"&&f.Owner.Status=="ACTIVE"&&f.Company.RejectionReason==null&&f.Mail.Sent==1;});
await Case("EMP-06","Company approve","Missing company is rejected without commit",async f=>{await f.Employers().Approve(999);return f.U.Commits==0;});
await Case("EMP-07","Company approve","Approve creates required in-app notification",async f=>{f.Company.Status="PENDING";await f.Employers().Approve(10);return f.U.Repo<Notification>().Items.Any(n=>n.UserId==f.Owner.Id);});
await Case("EMP-08","Company approve","Approve cannot reactivate independently blocked owner",async f=>{f.Owner.Status="BLOCKED";f.Company.Status="PENDING";await f.Employers().Approve(10);return f.Owner.Status=="BLOCKED";});
await Case("EMP-09","Company approve","Approval rejects company without representative",async f=>{f.U.Repo<CompanyMember>().Items.Clear();f.Company.Status="PENDING";await f.Employers().Approve(10);return f.Company.Status!="APPROVED";});
await Case("EMP-10","Company approve","Repeated approval is idempotent for activation email",async f=>{f.Company.Status="PENDING";var c=f.Employers();await c.Approve(10);await c.Approve(10);return f.Mail.Sent==1;});
await Case("EMP-11","Company approve","Commit failure does not send approval email",async f=>{f.Company.Status="PENDING";f.U.FailCommit=true;try{await f.Employers().Approve(10);}catch(InvalidOperationException){}return f.Mail.Sent==0;});
await Case("EMP-12","Company reject","Reject persists supplied reason",async f=>{f.Company.Status="PENDING";await f.Employers().Reject(10,"  Legal details invalid  ");return f.Company.Status=="REJECTED"&&f.Company.RejectionReason=="Legal details invalid";});
await Case("EMP-13","Company reject","Reject requires nonblank reason at server",async f=>{f.Company.Status="PENDING";await f.Employers().Reject(10," ");return f.Company.Status=="PENDING"&&f.U.Commits==0;});
await Case("EMP-14","Company reject","Reject sets representative INACTIVE per documented flow",async f=>{f.Company.Status="PENDING";await f.Employers().Reject(10,"Invalid");return f.Owner.Status=="INACTIVE";});
await Case("EMP-15","Company state","Reject only acts on pending companies",async f=>{f.Company.Status="APPROVED";await f.Employers().Reject(10,"Invalid");return f.Company.Status=="APPROVED";});
await Case("EMP-16","Company state","Unblock cannot approve a never-reviewed pending company",f=>{f.Company.Status="PENDING";f.Employers().UnblockCompany(10);return B(f.Company.Status=="PENDING");});
await Case("EMP-17","Company state","Normal block/unblock transition works",f=>{var c=f.Employers();c.BlockCompany(10);var blocked=f.Company.Status=="BLOCKED";c.UnblockCompany(10);return B(blocked&&f.Company.Status=="APPROVED");});
await Case("EMP-18","Company block","Blocking company hides existing published jobs in public search",async f=>{f.Employers().BlockCompany(10);return (await new JobService(f.U).SearchPublicJobsAsync(new JobFilterDto())).Count==0;});
await Case("EMP-19","Company block","Blocking company prevents new applications",async f=>{f.Employers().BlockCompany(10);return !(await new ApplicationService(f.U,f.Mail).ApplyJobAsync(new ApplyJobDto{JobId=20,CvId=40},3)).Success;});
await Case("EMP-20","Company auth flow","Employer OTP can be verified before company approval",async f=>{f.Company.Status="PENDING";f.Owner.Status="INACTIVE";f.Owner.IsEmailVerified=false;f.U.UserOtps.Add(new UserOtp{UserId=2,OtpCode="123456",OtpType="VERIFY_EMAIL",ExpiredAt=DateTime.UtcNow.AddMinutes(5)});return (await f.Auth.VerifyRegisterOtpAsync(new VerifyOtpDto{Email=f.Owner.Email,OtpCode="123456"})).Success;});

await Case("USR-01","Users list","Role/email filters and deleted exclusion work",f=>{f.U.Users.Add(new User{Id=4,Email="hidden@audit.invalid",Role="CANDIDATE",IsDeleted=true});var model=(List<User>)((ViewResult)f.Users().Index("CANDIDATE","candidate@")).Model;return B(model.Count==1&&model[0].Id==3);});
await Case("USR-02","Users block","Admin cannot block self",f=>{f.Users().ToggleBlock(1);return B(f.Admin.Status=="ACTIVE"&&f.U.Commits==0);});
await Case("USR-03","Users block","Admin cannot block another system Admin",f=>{var u=new User{Id=4,Email="admin2@audit.invalid",Role="ADMIN",Status="ACTIVE"};f.U.Users.Add(u);f.Users().ToggleBlock(4);return B(u.Status=="ACTIVE"&&f.U.Commits==0);});
await Case("USR-04","Users block","Normal candidate block/unblock works",f=>{var c=f.Users();c.ToggleBlock(3);var blocked=f.CandidateUser.Status=="BLOCKED";c.ToggleBlock(3);return B(blocked&&f.CandidateUser.Status=="ACTIVE");});
await Case("USR-05","Users block","Missing/deleted user is not modified",f=>{f.CandidateUser.IsDeleted=true;var c=f.Users();c.ToggleBlock(3);c.VerifyEmail(999);return B(f.U.Commits==0);});
await Case("USR-06","Users verify","Manual verify activates an unverified inactive user",f=>{f.CandidateUser.Status="INACTIVE";f.CandidateUser.IsEmailVerified=false;f.Users().VerifyEmail(3);return B(f.CandidateUser.IsEmailVerified&&f.CandidateUser.Status=="ACTIVE");});
await Case("USR-07","Users verify","Manual email verification preserves BLOCKED status",f=>{f.CandidateUser.Status="BLOCKED";f.CandidateUser.IsEmailVerified=false;f.Users().VerifyEmail(3);return B(f.CandidateUser.Status=="BLOCKED");});
await Case("USR-08","Users block","Blocking a user revokes refresh tokens",f=>{f.U.UserRefreshTokens.Add(new UserRefreshToken{UserId=3,Token="synthetic-token",ExpiredAt=DateTime.UtcNow.AddDays(1)});f.Users().ToggleBlock(3);return B(f.U.Repo<UserRefreshToken>().Items.All(t=>t.IsRevoked));});
await Case("USR-09","Users session","Old refresh token stays invalid after block then unblock",async f=>{f.U.UserRefreshTokens.Add(new UserRefreshToken{UserId=3,Token="synthetic-token",ExpiredAt=DateTime.UtcNow.AddDays(1)});var c=f.Users();c.ToggleBlock(3);c.ToggleBlock(3);return !(await f.Auth.RefreshTokenAsync("synthetic-token","audit","loopback")).Success;});

await Case("JOB-01","Jobs list","Status/company-title filters work and exclude deleted jobs",f=>{var c=f.Jobs();var model=(List<Job>)((ViewResult)c.Index("PUBLISHED","Example")).Model;return B(model.Count==1&&model[0].Id==20);});
await Case("JOB-02","Job moderation","Missing/deleted jobs do not commit",f=>{f.Job.IsDeleted=true;var c=f.Jobs();c.CloseJob(20);c.BlockJob(999);c.ReopenJob(20);return B(f.U.Commits==0);});
await Case("JOB-03","Job moderation","Closing published job sets CLOSED",f=>{f.Jobs().CloseJob(20);return B(f.Job.Status=="CLOSED");});
await Case("JOB-04","Job moderation","Admin blocking sets BLOCKED",f=>{f.Jobs().BlockJob(20);return B(f.Job.Status=="BLOCKED");});
await Case("JOB-05","Job moderation","Reopening expired job extends future deadline",f=>{f.Job.Status="EXPIRED";f.Job.Deadline=DateTime.Today.AddDays(-1);f.Jobs().ReopenJob(20);return B(f.Job.Status=="PUBLISHED"&&f.Job.Deadline>=DateTime.Today);});
await Case("JOB-06","Job moderation","Admin cannot publish job of blocked company",f=>{f.Company.Status="BLOCKED";f.Job.Status="CLOSED";f.Jobs().ReopenJob(20);return B(f.Job.Status!="PUBLISHED");});
await Case("JOB-07","Job moderation","Closing a BLOCKED job does not erase moderation lock",f=>{f.Job.Status="BLOCKED";f.Jobs().CloseJob(20);return B(f.Job.Status=="BLOCKED");});
await Case("JOB-08","Moderation bypass","Employer cannot republish job blocked by Admin",async f=>{f.Jobs().BlockJob(20);return !(await new JobService(f.U).ChangeJobStatusAsync(20,"PUBLISHED",10,2)).Success&&f.Job.Status=="BLOCKED";});
await Case("JOB-09","Moderation bypass","Blocked job does not become republishable via CLOSED",async f=>{f.Jobs().BlockJob(20);var service=new JobService(f.U);await service.ChangeJobStatusAsync(20,"CLOSED",10,2);await service.ChangeJobStatusAsync(20,"PUBLISHED",10,2);return f.Job.Status=="BLOCKED";});

await Case("RPT-01","Production wiring","Actual UnitOfWork initializes JobReports",f=>{
 using var context=new AppDbContext("Server=(local);Database=AdminAuditOffline;Integrated Security=True;Connect Timeout=1");
 using var uow=new UnitOfWork(context);return B(uow.JobReports!=null);
});
await Case("RPT-02","Production wiring","Report index does not null-reference actual repository",f=>{
 using var context=new AppDbContext("Server=(local);Database=AdminAuditOffline;Integrated Security=True;Connect Timeout=1");
 using var uow=new UnitOfWork(context);var c=f.Setup(new JobReportController(uow,f.Mail));
 try{c.Index();return B(true);}catch(NullReferenceException){return B(false);}
});
await Case("RPT-03","Reports list","Pending filter/counts/search work with valid repository",f=>{f.U.JobReports.Add(new JobReport{Id=51,JobId=20,Status="DISMISSED",ReporterEmail="other@audit.invalid"});var vm=(JobReportIndexViewModel)((ViewResult)f.Reports().Index("PENDING","Example")).Model;return B(vm.Reports.Count==1&&vm.PendingCount==1&&vm.DismissedCount==1&&vm.AllCount==2);});
await Case("RPT-04","Reports detail","Missing report returns 404",f=>B(f.Reports().Detail(999) is NotFoundObjectResult));
await Case("RPT-05","Reports detail","Report detail exposes job/company/reason fields",f=>{var data=JsonSerializer.SerializeToElement(((JsonResult)f.Reports().Detail(50)).Value).GetProperty("data");return B(data.GetProperty("JobId").GetInt32()==20&&data.GetProperty("CompanyName").GetString()==f.Company.CompanyName);});
await Case("RPT-06","Reports block","Block report updates job/report and notifies owner/reporter",async f=>{await f.Reports().BlockJob(50,"Violation confirmed");return f.Job.Status=="BLOCKED"&&f.Report.Status=="RESOLVED"&&f.Report.ResolvedAt.HasValue&&f.U.Repo<Notification>().Items.Select(n=>n.UserId).Order().SequenceEqual(new[]{2,3});});
await Case("RPT-07","Reports dismiss","Dismiss does not change job status",f=>{f.Reports().Dismiss(50,"Insufficient evidence");return B(f.Report.Status=="DISMISSED"&&f.Report.ResolvedAt.HasValue&&f.Job.Status=="PUBLISHED");});
await Case("RPT-08","Reports state","Resolved report cannot be overwritten as dismissed",f=>{f.Report.Status="RESOLVED";f.Report.AdminNote="First audit decision";f.Reports().Dismiss(50,"Overwrite");return B(f.Report.Status=="RESOLVED"&&f.Report.AdminNote=="First audit decision");});
await Case("RPT-09","Reports state","Repeated block does not duplicate notifications",async f=>{var c=f.Reports();await c.BlockJob(50,"Confirmed");var count=f.U.Repo<Notification>().Items.Count;await c.BlockJob(50,"Confirmed");return f.U.Repo<Notification>().Items.Count==count;});
await Case("RPT-10","Reports validation","Admin note over max length is rejected before commit",async f=>{await f.Reports().BlockJob(50,new string('x',1001));return f.U.Commits==0;});

await Case("AUTH-11","Admin password","Expired password-change OTP is rejected",f=>{f.Admin.PasswordHash=BCrypt.Net.BCrypt.HashPassword(Fixture.Password);f.U.UserOtps.Add(new UserOtp{UserId=1,OtpCode="654321",ExpiredAt=DateTime.UtcNow.AddMinutes(-1)});return B(!f.Auth.ChangePassword(1,new ChangePasswordDto{OldPassword=Fixture.Password,NewPassword="SyntheticNew!42",OtpCode="654321"}).Success);});
await Case("AUTH-12","Admin password","Incorrect old password is rejected",f=>B(!f.Auth.ChangePassword(1,new ChangePasswordDto{OldPassword="invalid",NewPassword="SyntheticNew!42",OtpCode="invalid"}).Success));
await Case("AUTH-13","Admin login","MVC login issues cookie principal and redirects Admin dashboard",async f=>{
 f.Admin.PasswordHash=BCrypt.Net.BCrypt.HashPassword(Fixture.Password);var auth=new RecordingAuthentication();var http=f.Context();http.RequestServices=new ServiceCollection().AddSingleton<IAuthenticationService>(auth).BuildServiceProvider();
 var c=f.Setup(new AuthController(f.U,f.Auth,null),http);var result=await c.Login(f.Admin.Email,Fixture.Password,null);
 return result is RedirectResult redirect&&redirect.Url=="/Admin/Dashboard"&&auth.SignedIn?.IsInRole("ADMIN")==true;
});
await Case("EMP-21","Company approve","AJAX approval returns success envelope",async f=>{f.Company.Status="PENDING";var c=f.Employers();c.Request.Headers["X-Requested-With"]="XMLHttpRequest";var result=await c.Approve(10);return result is JsonResult json&&JsonSerializer.SerializeToElement(json.Value).GetProperty("success").GetBoolean();});
await Case("EMP-22","Company approve","SMTP failure does not undo committed approval",async f=>{f.Company.Status="PENDING";f.Mail.Fail=true;await f.Employers().Approve(10);return f.Company.Status=="APPROVED"&&f.U.Commits==1;});
await Case("RPT-11","Reports dismiss","Missing report does not commit",f=>{f.Reports().Dismiss(999,"Invalid");return B(f.U.Commits==0);});
await Case("RPT-12","Reports block","Missing report does not commit",async f=>{await f.Reports().BlockJob(999,"Invalid");return f.U.Commits==0;});
await Case("REVIEW-01","Company review moderation","Hide removes review from rating summary",async f=>{f.U.CompanyReviews.Add(new CompanyReview{Id=60,CompanyId=10,CandidateId=30,Rating=5,Status="VISIBLE"});var service=new CompanyReviewService(f.U);var c=f.Setup(new CompanyReviewController(service,f.U));await c.Hide(60);return f.U.Repo<CompanyReview>().Items.Single().Status=="HIDDEN"&&(await service.GetRatingSummaryAsync(10)).TotalReviews==0;});
await Case("REVIEW-02","Company review moderation","Show restores review in rating summary",async f=>{f.U.CompanyReviews.Add(new CompanyReview{Id=60,CompanyId=10,CandidateId=30,Rating=4,Status="HIDDEN"});var service=new CompanyReviewService(f.U);var c=f.Setup(new CompanyReviewController(service,f.U));await c.Show(60);return (await service.GetRatingSummaryAsync(10)).AverageRating==4;});
await Case("REVIEW-03","Company review moderation","Missing review returns failure envelope",async f=>{var c=f.Setup(new CompanyReviewController(new CompanyReviewService(f.U),f.U));var result=(JsonResult)await c.Hide(999);return !JsonSerializer.SerializeToElement(result.Value).GetProperty("success").GetBoolean();});
await Case("REVIEW-04","Company review moderation","Hide/Show declare Admin role",f=>B(new[]{"Hide","Show"}.All(n=>typeof(CompanyReviewController).GetMethod(n).GetCustomAttribute<AuthorizeAttribute>()?.Roles=="ADMIN")));
await Case("REVIEW-05","Company review moderation","Hide/Show validate antiforgery for cookie-authenticated actions",f=>B(new[]{"Hide","Show"}.All(n=>typeof(CompanyReviewController).GetMethod(n).GetCustomAttribute<ValidateAntiForgeryTokenAttribute>()!=null)));

foreach(var page in new[]{"Dashboard","EmployerRequest","UserManage","JobApproval","JobReport"}){
 await Case("VIEW-"+page,"Razor rendering",page+" renders compiled view with synthetic data",async f=>{
  if(page=="EmployerRequest")f.Company.Status="PENDING";
  Controller c=page switch {"Dashboard"=>f.Setup(new DashboardController(f.U)),"EmployerRequest"=>f.Employers(),"UserManage"=>f.Users(),"JobApproval"=>f.Jobs(),_=>f.Reports()};
  switch(page){case "Dashboard":((DashboardController)c).Index();break;case "EmployerRequest":((EmployerRequestController)c).Index("ALL");break;case "UserManage":((UserManageController)c).Index();break;case "JobApproval":((JobApprovalController)c).Index();break;default:((JobReportController)c).Index();break;}
  var html=await RazorAudit.Render(page,c,f);
  File.WriteAllText(Path.Combine(AppContext.BaseDirectory,"view-"+page+".html"),html);
  return html.Contains("<html")&&html.Length>1000;
 });
}
await Case("VIEW-LICENSE","Legal-document verification","Company legal detail displays supplied business license",async f=>{
 f.Company.BusinessLicenseUrl="/media/licenses/synthetic-legal-proof.pdf";var c=f.Employers();c.Index("ALL");var html=await RazorAudit.Render("EmployerRequest",c,f);
 return html.Contains(f.Company.BusinessLicenseUrl)||html.Contains("companyDetail.businessLicenseUrl");
});
await Case("VIEW-SPECIAL-COMPANY","Razor rendering","Company with newline renders for JavaScript follow-up",async f=>{
 f.Company.Status="PENDING";f.Company.CompanyName="Example\nAudit Company";var c=f.Employers();c.Index("ALL");
 File.WriteAllText(Path.Combine(AppContext.BaseDirectory,"view-special-company.html"),await RazorAudit.Render("EmployerRequest",c,f));return true;
});
await Case("VIEW-SPECIAL-JOB","Razor rendering","Reported title with newline renders for JavaScript follow-up",async f=>{
 f.Job.Title="Example\nAudit vacancy";var c=f.Reports();c.Index();
 File.WriteAllText(Path.Combine(AppContext.BaseDirectory,"view-special-job.html"),await RazorAudit.Render("JobReport",c,f));return true;
});

var options=new JsonSerializerOptions{WriteIndented=true};
var summary=new{Executed=results.Count,Passed=results.Count(r=>r.Status=="PASS"),Failed=results.Count(r=>r.Status=="FAIL"),Errors=results.Count(r=>r.Status=="ERROR"),Results=results};
File.WriteAllText(Path.Combine(AppContext.BaseDirectory,"admin-audit-results.json"),JsonSerializer.Serialize(summary,options));
Console.WriteLine($"Executed {summary.Executed}; PASS {summary.Passed}; FAIL {summary.Failed}; ERROR {summary.Errors}");
foreach(var r in results.Where(r=>r.Status!="PASS"))Console.WriteLine($"{r.Status} {r.Id}: {r.Expected} ({r.Observed})");
Console.WriteLine("No live application startup, database query, SMTP, or external service was used.");
return summary.Errors==0?0:1;

record AuditResult(string Id,string Area,string Expected,string Status,string Observed);
class Fixture:IDisposable {
 public const string Password="SyntheticAudit!42";
 public MemoryUow U=new(); public RecordingEmail Mail=new();
 public User Admin=new(){Id=1,Email="admin@audit.invalid",Role="ADMIN",Status="ACTIVE",IsEmailVerified=true,PasswordHash="unused"};
 public User Owner=new(){Id=2,Email="owner@audit.invalid",Role="EMPLOYER",Status="ACTIVE",IsEmailVerified=true,PasswordHash="unused"};
 public User CandidateUser=new(){Id=3,Email="candidate@audit.invalid",Role="CANDIDATE",Status="ACTIVE",IsEmailVerified=true,PasswordHash="unused"};
 public Company Company=new(){Id=10,CompanyName="Example Audit Company",TaxCode="AUD-10",Address="Synthetic address",Status="APPROVED",BusinessLicenseUrl="/synthetic.pdf"};
 public Job Job=new(){Id=20,CompanyId=10,Title="Example audit vacancy",JobDescription="Synthetic description",Benefits="Synthetic benefits",Status="PUBLISHED",Deadline=DateTime.Today.AddDays(10)};
 public JobReport Report=new(){Id=50,JobId=20,ReporterUserId=3,ReporterEmail="candidate@audit.invalid",Reason="FRAUD",Description="Synthetic report",Status="PENDING"};
 public AuthService Auth;
 public Fixture(){
  U.Users.AddRange(new[]{Admin,Owner,CandidateUser});U.Companies.Add(Company);U.Jobs.Add(Job);U.JobReports.Add(Report);
  U.CompanyMembers.Add(new CompanyMember{CompanyId=10,UserId=2,CompanyRole="ADMIN"});
  U.Candidates.Add(new Candidate{Id=30,UserId=3,FullName="Synthetic Candidate"});
  U.CandidateCvs.Add(new CandidateCv{Id=40,CandidateId=30,CvName="Synthetic",FileUrl="cvs/synthetic.pdf",IsDefault=true});
  var config=new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string>{{"JwtSettings:SecretKey",Guid.NewGuid().ToString("N")+Guid.NewGuid().ToString("N")}}).Build();
  Auth=new AuthService(U,config,Mail);
 }
 public static ClaimsPrincipal Principal(string role)=>new(new ClaimsIdentity(new[]{new Claim(ClaimTypes.NameIdentifier,"1"),new Claim(ClaimTypes.Email,"admin@audit.invalid"),new Claim(ClaimTypes.Role,role),new Claim("CompanyRole","ADMIN")},string.IsNullOrEmpty(role)?null:"audit"));
 public DefaultHttpContext Context()=>new(){User=Principal("ADMIN")};
 public T Setup<T>(T controller,DefaultHttpContext http=null) where T:Controller{
  http??=Context();controller.ControllerContext=new ControllerContext{HttpContext=http};controller.TempData=new TempDataDictionary(http,new MemoryTempData());return controller;
 }
 public EmployerRequestController Employers()=>Setup(new EmployerRequestController(U,Mail));
 public UserManageController Users()=>Setup(new UserManageController(U));
 public JobApprovalController Jobs()=>Setup(new JobApprovalController(U));
 public JobReportController Reports()=>Setup(new JobReportController(U,Mail));
 public void Dispose(){}
}
class MemoryTempData:ITempDataProvider {
 public IDictionary<string,object> LoadTempData(HttpContext context)=>new Dictionary<string,object>();
 public void SaveTempData(HttpContext context,IDictionary<string,object> values){}
}
class RecordingAuthentication:IAuthenticationService {
 public bool SignedOut;
 public ClaimsPrincipal SignedIn;
 public Task<AuthenticateResult> AuthenticateAsync(HttpContext c,string scheme)=>Task.FromResult(AuthenticateResult.NoResult());
 public Task ChallengeAsync(HttpContext c,string s,AuthenticationProperties p)=>Task.CompletedTask;
 public Task ForbidAsync(HttpContext c,string s,AuthenticationProperties p)=>Task.CompletedTask;
 public Task SignInAsync(HttpContext c,string s,ClaimsPrincipal user,AuthenticationProperties p){SignedIn=user;return Task.CompletedTask;}
 public Task SignOutAsync(HttpContext c,string s,AuthenticationProperties p){SignedOut=true;return Task.CompletedTask;}
}
static class RazorAudit {
 public static async Task<string> Render(string page,Controller controller,Fixture f){
  var builder=WebApplication.CreateBuilder(new WebApplicationOptions{ApplicationName=typeof(DashboardController).Assembly.GetName().Name,EnvironmentName="Production",ContentRootPath=Path.Combine(Environment.GetEnvironmentVariable("RMS_AUDIT_REPOSITORY_ROOT")??"D:/RecruitmentManagementSystem","RMS.Web")});
  builder.Logging.ClearProviders();
  builder.Services.AddSingleton<IUnitOfWork>(f.U);
  builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();
  builder.Services.AddControllersWithViews().AddApplicationPart(typeof(DashboardController).Assembly);
  await using var app=builder.Build();
  app.MapControllerRoute("areas","{area:exists}/{controller=Home}/{action=Index}/{id?}");
  app.MapControllerRoute("default","{controller=Home}/{action=Index}/{id?}");
  foreach(var dataSource in ((IEndpointRouteBuilder)app).DataSources){_ = dataSource.Endpoints.Count;}
  using var scope=app.Services.CreateScope();
  var http=f.Context();http.RequestServices=scope.ServiceProvider;http.Request.Scheme="https";http.Request.Host=new HostString("localhost");http.Request.Path="/Admin/"+page;
  http.SetEndpoint(new Endpoint(_=>Task.CompletedTask,new EndpointMetadataCollection(),"audit-render"));
  var route=new RouteData();route.Values["area"]="Admin";route.Values["controller"]=page;route.Values["action"]="Index";
  var action=new ActionContext(http,route,new ActionDescriptor{RouteValues=new Dictionary<string,string>{{"area","Admin"},{"controller",page},{"action","Index"}}});
  var engine=scope.ServiceProvider.GetRequiredService<IRazorViewEngine>();
  var result=engine.GetView(null,"/Areas/Admin/Views/"+page+"/Index.cshtml",true);
  if(!result.Success)throw new InvalidOperationException("Compiled Razor view not found");
  using var writer=new StringWriter();
  var context=new ViewContext(action,result.View,controller.ViewData,controller.TempData,writer,new HtmlHelperOptions());
  await result.View.RenderAsync(context);
  return writer.ToString();
 }
}
