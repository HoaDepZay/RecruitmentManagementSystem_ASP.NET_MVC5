using System.Linq.Expressions;
using RMS.Core.Entities;
using RMS.Core.Interfaces;
using RMS.BLL.Services;
public class MemoryRepo<T> : IGenericRepository<T> where T:class {
 public List<T> Items=new();
 public T GetById(object id)=>Items.FirstOrDefault(x=>Equals(typeof(T).GetProperty("Id")?.GetValue(x),id));
 public IEnumerable<T> GetAll()=>Items.ToList();
 public IEnumerable<T> Find(Expression<Func<T,bool>> predicate)=>Items.Where(predicate.Compile()).ToList();
 public void Add(T item){var p=typeof(T).GetProperty("Id"); if(p?.PropertyType==typeof(int)&&(int)p.GetValue(item)==0)p.SetValue(item,Items.Count+100);Items.Add(item);}
 public void AddRange(IEnumerable<T> items){foreach(var item in items)Add(item);}
 public void Update(T item){}
 public void Remove(T item)=>Items.Remove(item);
 public void RemoveRange(IEnumerable<T> items){foreach(var item in items.ToList())Items.Remove(item);}
}
public class MemoryUow:IUnitOfWork {
 public int Commits; public bool FailCommit;
 public int Complete(){if(FailCommit)throw new InvalidOperationException("Simulated commit failure");return ++Commits;}
 public void Dispose(){}
 public MemoryRepo<T> Repo<T>() where T:class=>(MemoryRepo<T>)GetType().GetProperties().First(p=>p.PropertyType==typeof(IGenericRepository<T>)).GetValue(this);
 public IGenericRepository<User> Users {get;set;}=new MemoryRepo<User>();
 public IGenericRepository<UserOtp> UserOtps {get;set;}=new MemoryRepo<UserOtp>();
 public IGenericRepository<UserRefreshToken> UserRefreshTokens {get;set;}=new MemoryRepo<UserRefreshToken>();
 public IGenericRepository<Category> Categories {get;set;}=new MemoryRepo<Category>();
 public IGenericRepository<Location> Locations {get;set;}=new MemoryRepo<Location>();
 public IGenericRepository<Level> Levels {get;set;}=new MemoryRepo<Level>();
 public IGenericRepository<Company> Companies {get;set;}=new MemoryRepo<Company>();
 public IGenericRepository<CompanyMember> CompanyMembers {get;set;}=new MemoryRepo<CompanyMember>();
 public IGenericRepository<Candidate> Candidates {get;set;}=new MemoryRepo<Candidate>();
 public IGenericRepository<CandidateCv> CandidateCvs {get;set;}=new MemoryRepo<CandidateCv>();
 public IGenericRepository<CandidateSkill> CandidateSkills {get;set;}=new MemoryRepo<CandidateSkill>();
 public IGenericRepository<CandidateExperience> CandidateExperiences {get;set;}=new MemoryRepo<CandidateExperience>();
 public IGenericRepository<CandidateEducation> CandidateEducations {get;set;}=new MemoryRepo<CandidateEducation>();
 public IGenericRepository<Job> Jobs {get;set;}=new MemoryRepo<Job>();
 public IGenericRepository<JobCategory> JobCategories {get;set;}=new MemoryRepo<JobCategory>();
 public IGenericRepository<JobLocation> JobLocations {get;set;}=new MemoryRepo<JobLocation>();
 public IGenericRepository<SavedJob> SavedJobs {get;set;}=new MemoryRepo<SavedJob>();
 public IGenericRepository<Application> Applications {get;set;}=new MemoryRepo<Application>();
 public IGenericRepository<ApplicationHistory> ApplicationHistories {get;set;}=new MemoryRepo<ApplicationHistory>();
 public IGenericRepository<Notification> Notifications {get;set;}=new MemoryRepo<Notification>();
 public IGenericRepository<JobReport> JobReports {get;set;}=new MemoryRepo<JobReport>();
 public IGenericRepository<CandidateJobAlert> CandidateJobAlerts {get;set;}=new MemoryRepo<CandidateJobAlert>();
 public IGenericRepository<CompanyReview> CompanyReviews {get;set;}=new MemoryRepo<CompanyReview>();
 public IGenericRepository<CandidateFollowedCompany> CandidateFollowedCompanies {get;set;}=new MemoryRepo<CandidateFollowedCompany>();
 public IGenericRepository<CandidateCareerExpectation> CandidateCareerExpectations {get;set;}=new MemoryRepo<CandidateCareerExpectation>();
}
public class RecordingEmail:IEmailService {
 public int Sent; public bool Fail;
 public Task SendEmailAsync(string toEmail,string subject,string body){if(Fail)throw new InvalidOperationException("Simulated SMTP failure");Sent++;return Task.CompletedTask;}
}
