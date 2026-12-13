# Danh mục endpoint từ controller

Sinh từ source ngày 2026-12-05. Đây là đối chiếu tĩnh, chưa gọi HTTP. Không có thuộc tính HTTP được ghi ANY (không mặc định GET). Route conventional cho phép bỏ `/Index` và id cuối tùy chọn theo `Program.cs`; route attribute được ghi riêng. `Auth` là thuộc tính khai báo, không thay cho kiểm tra quyền trong thân hàm. `CSRF: không khai báo` không khẳng định có filter toàn cục. Xem [mô tả API](06_API_DOCUMENTATION.md).

## Admin/Dashboard

[RMS.Web/Areas/Admin/Controllers/DashboardController.cs](../../RMS.Web/Areas/Admin/Controllers/DashboardController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| ANY /Admin/Dashboard/Index | `—` | Roles = "ADMIN,Admin"; CSRF: không khai báo | View; dòng 20 |

## Admin/EmployerRequest

[RMS.Web/Areas/Admin/Controllers/EmployerRequestController.cs](../../RMS.Web/Areas/Admin/Controllers/EmployerRequestController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| GET /Admin/EmployerRequest/Index | `string status = "PENDING", string q = ""` | Roles = "ADMIN,Admin"; CSRF: không khai báo | View; dòng 26 |
| POST /Admin/EmployerRequest/Approve/{id?} | `int id` | Roles = "ADMIN,Admin"; CSRF: có | Json, RedirectToAction; dòng 111 |
| POST /Admin/EmployerRequest/Reject/{id?} | `int id, string rejectionReason` | Roles = "ADMIN,Admin"; CSRF: có | Json, RedirectToAction; dòng 173 |
| POST /Admin/EmployerRequest/BlockCompany/{id?} | `int id` | Roles = "ADMIN,Admin"; CSRF: có | RedirectToAction; dòng 234 |
| POST /Admin/EmployerRequest/UnblockCompany/{id?} | `int id` | Roles = "ADMIN,Admin"; CSRF: có | RedirectToAction; dòng 254 |
| GET /Admin/EmployerRequest/Detail/{id?} | `int id` | Roles = "ADMIN,Admin"; CSRF: không khai báo | Json, NotFound; dòng 274 |

## Admin/JobApproval

[RMS.Web/Areas/Admin/Controllers/JobApprovalController.cs](../../RMS.Web/Areas/Admin/Controllers/JobApprovalController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| GET /Admin/JobApproval/Index | `string status = null, string search = null` | Roles = "ADMIN,Admin"; CSRF: không khai báo | View; dòng 21 |
| POST /Admin/JobApproval/CloseJob/{id?} | `int id` | Roles = "ADMIN,Admin"; CSRF: có | RedirectToAction; dòng 52 |
| POST /Admin/JobApproval/BlockJob/{id?} | `int id` | Roles = "ADMIN,Admin"; CSRF: có | RedirectToAction; dòng 72 |
| POST /Admin/JobApproval/ReopenJob/{id?} | `int id` | Roles = "ADMIN,Admin"; CSRF: có | RedirectToAction; dòng 92 |

## Admin/JobReport

[RMS.Web/Areas/Admin/Controllers/JobReportController.cs](../../RMS.Web/Areas/Admin/Controllers/JobReportController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| GET /Admin/JobReport/Index | `string status = "PENDING", string q = ""` | Roles = "ADMIN,Admin"; CSRF: không khai báo | View; dòng 40 |
| POST /Admin/JobReport/BlockJob | `int reportId, string adminNote` | Roles = "ADMIN,Admin"; CSRF: có | Json, RedirectToAction; dòng 115 |
| POST /Admin/JobReport/Dismiss | `int reportId, string adminNote` | Roles = "ADMIN,Admin"; CSRF: có | Json, RedirectToAction; dòng 181 |
| GET /Admin/JobReport/Detail/{id?} | `int id` | Roles = "ADMIN,Admin"; CSRF: không khai báo | Json, NotFound; dòng 208 |

## Admin/UserManage

[RMS.Web/Areas/Admin/Controllers/UserManageController.cs](../../RMS.Web/Areas/Admin/Controllers/UserManageController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| GET /Admin/UserManage/Index | `string role = null, string search = null` | Roles = "ADMIN,Admin"; CSRF: không khai báo | View; dòng 22 |
| POST /Admin/UserManage/ToggleBlock/{id?} | `int id` | Roles = "ADMIN,Admin"; CSRF: có | RedirectToAction; dòng 47 |
| POST /Admin/UserManage/VerifyEmail/{id?} | `int id` | Roles = "ADMIN,Admin"; CSRF: có | RedirectToAction; dòng 91 |

## Candidate/Dashboard

[RMS.Web/Areas/Candidate/Controllers/DashboardController.cs](../../RMS.Web/Areas/Candidate/Controllers/DashboardController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| ANY /Candidate/Dashboard/Index | `—` | Roles = "CANDIDATE,Candidate"; CSRF: không khai báo | Redirect, View; dòng 26 |
| ANY /Candidate/Dashboard/AppliedJobs | `—` | Roles = "CANDIDATE,Candidate"; CSRF: không khai báo | Redirect, View; dòng 78 |
| ANY /Candidate/Dashboard/InterviewInvitation/{id?} | `int id` | Roles = "CANDIDATE,Candidate"; CSRF: không khai báo | NotFound, Redirect, View; dòng 87 |
| ANY /Candidate/Dashboard/SavedJobs | `—` | Roles = "CANDIDATE,Candidate"; CSRF: không khai báo | Redirect, View; dòng 98 |
| POST /Candidate/Dashboard/UnsaveJob | `int jobId` | Roles = "CANDIDATE,Candidate"; CSRF: không khai báo | Json; dòng 132 |
| ANY /Candidate/Dashboard/FollowedCompanies | `—` | Roles = "CANDIDATE,Candidate"; CSRF: không khai báo | Redirect, View; dòng 151 |
| POST /Candidate/Dashboard/UnfollowCompany | `int companyId` | Roles = "CANDIDATE,Candidate"; CSRF: không khai báo | Json; dòng 179 |

## Candidate/Profile

[RMS.Web/Areas/Candidate/Controllers/ProfileController.cs](../../RMS.Web/Areas/Candidate/Controllers/ProfileController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| GET /Candidate/Profile/Index | `—` | Roles = "CANDIDATE,Candidate"; CSRF: không khai báo | NotFound, View; dòng 32 |
| POST /Candidate/Profile/UploadAvatar | `IFormFile avatarFile` | Roles = "CANDIDATE,Candidate"; CSRF: không khai báo | Json; dòng 138 |
| POST /Candidate/Profile/Update | `CandidateProfileViewModel model, IFormFile avatarFile` | Roles = "CANDIDATE,Candidate"; CSRF: không khai báo | NotFound, RedirectToAction; dòng 176 |

## Candidate/Resume

[RMS.Web/Areas/Candidate/Controllers/ResumeController.cs](../../RMS.Web/Areas/Candidate/Controllers/ResumeController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| GET /Candidate/Resume/Index | `—` | Roles = "CANDIDATE,Candidate"; CSRF: không khai báo | Redirect, View; dòng 65 |
| POST /Candidate/Resume/Upload | `IFormFile cvFile, string cvName, bool isDefault = false` | Roles = "CANDIDATE,Candidate"; CSRF: có | Json, Redirect, RedirectToAction; dòng 80 |
| POST /Candidate/Resume/SetDefault/{id?} | `int id` | Roles = "CANDIDATE,Candidate"; CSRF: có | Json, Redirect, RedirectToAction; dòng 183 |
| POST /Candidate/Resume/Delete/{id?} | `int id` | Roles = "CANDIDATE,Candidate"; CSRF: có | Json, Redirect, RedirectToAction; dòng 221 |
| GET /Candidate/Resume/ViewCv/{id?} | `int id` | Roles = "CANDIDATE,Candidate"; CSRF: không khai báo | File, Forbid, NotFound, RedirectToAction; dòng 276 |
| GET /Candidate/Resume/DownloadCv/{id?} | `int id` | Roles = "CANDIDATE,Candidate"; CSRF: không khai báo | File, Forbid, NotFound, RedirectToAction; dòng 310 |

## Employer/Application

[RMS.Web/Areas/Employer/Controllers/ApplicationController.cs](../../RMS.Web/Areas/Employer/Controllers/ApplicationController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| GET /Employer/Application/Index | `int? jobId = null, string status = null` | Roles = "EMPLOYER,Employer"; CSRF: không khai báo | View; dòng 29 |
| GET /Employer/Application/Detail/{id?} | `int id` | Roles = "EMPLOYER,Employer"; CSRF: không khai báo | Json, NotFound; dòng 75 |
| GET /Employer/Application/CandidateDetail/{id?} | `int id` | Roles = "EMPLOYER,Employer"; CSRF: không khai báo | RedirectToAction, View; dòng 85 |
| POST /Employer/Application/UpdateStatusFromDetail | `UpdateApplicationStatusDto dto` | Roles = "EMPLOYER,Employer"; CSRF: có | RedirectToAction; dòng 166 |
| POST /Employer/Application/QuickUpdateStatus | `int applicationId, string newStatus, string note = null` | Roles = "EMPLOYER,Employer"; CSRF: không khai báo | Json; dòng 178 |

## Employer/Calendar

[RMS.Web/Areas/Employer/Controllers/CalendarController.cs](../../RMS.Web/Areas/Employer/Controllers/CalendarController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| GET /Employer/Calendar | `—` | Roles = "EMPLOYER,Employer"; CSRF: không khai báo | View; dòng 26 |

## Employer/CompanyProfile

[RMS.Web/Areas/Employer/Controllers/CompanyProfileController.cs](../../RMS.Web/Areas/Employer/Controllers/CompanyProfileController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| GET /Employer/CompanyProfile/Index | `—` | Roles = "EMPLOYER,Employer"; CSRF: không khai báo | View; dòng 27 |
| POST /Employer/CompanyProfile/UploadLogo | `IFormFile logoFile` | Roles = "EMPLOYER,Employer"; CSRF: không khai báo | Json; dòng 63 |
| POST /Employer/CompanyProfile/Update | `string companyName, string taxCode, string address, string website, string companySize, string industry, string workArea, string description, string facebookUrl, string tikTokUrl, string linkedInUrl, IFormFile logoFile, IFormFile licenseFile` | Roles = "EMPLOYER,Employer"; CSRF: có | RedirectToAction; dòng 102 |

## Employer/Dashboard

[RMS.Web/Areas/Employer/Controllers/DashboardController.cs](../../RMS.Web/Areas/Employer/Controllers/DashboardController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| GET /Employer<br>GET /Employer/Dashboard<br>GET /Employer/Dashboard/Index | `—` | Roles = "EMPLOYER,Employer"; CSRF: không khai báo | View; dòng 21 |

## Employer/Employer

[RMS.Web/Areas/Employer/Controllers/EmployerController.cs](../../RMS.Web/Areas/Employer/Controllers/EmployerController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| GET /Employer/CreateJob<br>GET /Employer/Employer/CreateJob | `—` | Roles = "EMPLOYER,Employer"; CSRF: không khai báo | RedirectToAction; dòng 23 |
| POST /Employer/Employer/ChangeApplicationStatus | `int applicationId, string status, string note = ""` | Roles = "EMPLOYER,Employer"; CSRF: không khai báo | Json; dòng 30 |

## Employer/Followers

[RMS.Web/Areas/Employer/Controllers/FollowersController.cs](../../RMS.Web/Areas/Employer/Controllers/FollowersController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| GET /Employer/Followers/Index | `—` | Roles = "EMPLOYER,Employer"; CSRF: không khai báo | View; dòng 22 |
| GET /Candidate/Profile/{candidateId:int} | `int candidateId` | Roles = "EMPLOYER,Employer"; CSRF: không khai báo | NotFound, View; dòng 69 |

## Employer/Job

[RMS.Web/Areas/Employer/Controllers/JobController.cs](../../RMS.Web/Areas/Employer/Controllers/JobController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| GET /Employer/Job/Index | `string status = null` | Roles = "EMPLOYER,Employer"; CSRF: không khai báo | View; dòng 28 |
| GET /Employer/Job/Create | `—` | Roles = "EMPLOYER,Employer"; CSRF: không khai báo | RedirectToAction, View; dòng 55 |
| POST /Employer/Job/Create | `CreateJobDto dto` | Roles = "EMPLOYER,Employer"; CSRF: có | RedirectToAction, View; dòng 82 |
| GET /Employer/Job/Edit/{id?} | `int id` | Roles = "EMPLOYER,Employer"; CSRF: không khai báo | RedirectToAction, View; dòng 111 |
| POST /Employer/Job/Edit | `UpdateJobDto dto` | Roles = "EMPLOYER,Employer"; CSRF: có | RedirectToAction, View; dòng 160 |
| POST /Employer/Job/ChangeStatus | `int jobId, string newStatus` | Roles = "EMPLOYER,Employer"; CSRF: có | RedirectToAction; dòng 183 |
| POST /Employer/Job/Delete | `int jobId` | Roles = "EMPLOYER,Employer"; CSRF: có | RedirectToAction; dòng 195 |
| GET /Employer/Job/Candidates/{id?} | `int id, string status = null` | Roles = "EMPLOYER,Employer"; CSRF: không khai báo | RedirectToAction, View; dòng 211 |
| GET /Employer/Job/ApplicationDetail/{id?} | `int id` | Roles = "EMPLOYER,Employer"; CSRF: không khai báo | Json, NotFound; dòng 231 |
| POST /Employer/Job/UpdateApplicationStatus | `UpdateApplicationStatusDto dto, int jobId` | Roles = "EMPLOYER,Employer"; CSRF: có | RedirectToAction; dòng 241 |

## Employer/Member

[RMS.Web/Areas/Employer/Controllers/MemberController.cs](../../RMS.Web/Areas/Employer/Controllers/MemberController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| GET /Employer/Member/Index | `—` | Roles = "EMPLOYER,Employer"; CSRF: không khai báo | View; dòng 26 |
| POST /Employer/Member/Index | `object dummy = null` | Roles = "EMPLOYER,Employer"; CSRF: không khai báo | RedirectToAction; dòng 46 |
| POST /Employer/Member/Invite | `InviteMemberDto dto` | Roles = "EMPLOYER,Employer"; CSRF: có | RedirectToAction; dòng 52 |
| POST /Employer/Member/UpdateRole | `int memberUserId, string newRole` | Roles = "EMPLOYER,Employer"; CSRF: có | RedirectToAction; dòng 86 |
| POST /Employer/Member/Remove | `int memberUserId` | Roles = "EMPLOYER,Employer"; CSRF: có | RedirectToAction; dòng 110 |
| POST /Employer/Member/Leave | `—` | Roles = "EMPLOYER,Employer"; CSRF: có | RedirectToAction; dòng 134 |

## Employer/Notification

[RMS.Web/Areas/Employer/Controllers/NotificationController.cs](../../RMS.Web/Areas/Employer/Controllers/NotificationController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| GET /Employer/Notification/Recent | `int take = 15` | Roles = "EMPLOYER,Employer"; CSRF: không khai báo | Json, Unauthorized; dòng 20 |
| POST /Employer/Notification/MarkRead/{id?} | `int id` | Roles = "EMPLOYER,Employer"; CSRF: không khai báo | Json, Unauthorized; dòng 35 |
| POST /Employer/Notification/MarkAllRead | `—` | Roles = "EMPLOYER,Employer"; CSRF: không khai báo | Json, Unauthorized; dòng 46 |

## AuthApi

[RMS.Web/Controllers/Api/V1/AuthApiController.cs](../../RMS.Web/Controllers/Api/V1/AuthApiController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| POST /api/v1/auth/register | `[FromBody] RegisterDto request` | không khai báo; CSRF: không khai báo | BadRequest, Ok; dòng 22 |
| POST /api/v1/auth/verify-register-otp | `[FromBody] VerifyOtpDto request` | không khai báo; CSRF: không khai báo | BadRequest, Ok; dòng 31 |
| POST /api/v1/auth/login | `[FromBody] LoginDto request` | không khai báo; CSRF: không khai báo | Ok, Unauthorized; dòng 40 |
| POST /api/v1/auth/verify-login-otp | `[FromBody] VerifyOtpDto request` | không khai báo; CSRF: không khai báo | BadRequest, Ok; dòng 56 |
| POST /api/v1/auth/refresh | `—` | không khai báo; CSRF: không khai báo | Ok, Unauthorized; dòng 70 |
| POST /api/v1/auth/logout | `—` | không khai báo; CSRF: không khai báo | Ok; dòng 87 |
| POST /api/v1/auth/forgot-password | `[FromBody] ForgotPasswordDto request` | không khai báo; CSRF: không khai báo | Ok; dòng 104 |
| POST /api/v1/auth/reset-password | `[FromBody] ResetPasswordDto request` | không khai báo; CSRF: không khai báo | BadRequest, Ok; dòng 111 |
| POST /api/v1/auth/request-change-password-otp | `—` | authenticated (Authorize đầy đủ namespace); CSRF: không khai báo | Ok, Unauthorized; dòng 119 |
| POST /api/v1/auth/change-password | `[FromBody] ChangePasswordDto request` | authenticated (Authorize đầy đủ namespace); CSRF: không khai báo | BadRequest, Ok, Unauthorized; dòng 131 |

## Auth

[RMS.Web/Controllers/AuthController.cs](../../RMS.Web/Controllers/AuthController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| GET /Auth/AccessDenied | `string returnUrl = null` | không khai báo; CSRF: không khai báo | View; dòng 30 |
| GET /Auth/Login | `string returnUrl = null, string remoteError = null` | không khai báo; CSRF: không khai báo | View; dòng 39 |
| POST /Auth/Login | `string email, string password, string returnUrl = null` | không khai báo; CSRF: không khai báo | View; dòng 50 |
| GET /Auth/GoogleLogin | `string returnUrl = null` | không khai báo; CSRF: không khai báo | Challenge, View; dòng 64 |
| GET /Auth/GoogleCallback | `string returnUrl = null, string remoteError = null` | không khai báo; CSRF: không khai báo | View; dòng 82 |
| POST /Auth/VerifyLoginOtp | `string email, string otpCode` | không khai báo; CSRF: không khai báo | Redirect, View; dòng 119 |
| GET /Auth/Register | `string role = "Candidate"` | không khai báo; CSRF: không khai báo | View; dòng 251 |
| POST /Auth/Register | `RegisterDto dto` | không khai báo; CSRF: không khai báo | View; dòng 258 |
| POST /Auth/VerifyRegisterOtp | `string email, string otpCode` | không khai báo; CSRF: không khai báo | View; dòng 276 |
| POST /Auth/ForgotPassword | `string email` | không khai báo; CSRF: không khai báo | View; dòng 304 |
| POST /Auth/ResetPassword | `string email, string otpCode, string newPassword` | không khai báo; CSRF: không khai báo | View; dòng 314 |
| GET /Auth/Logout | `—` | không khai báo; CSRF: không khai báo | Redirect; dòng 338 |

## Candidate

[RMS.Web/Controllers/CandidateController.cs](../../RMS.Web/Controllers/CandidateController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| GET /Candidate/Index | `—` | không khai báo; CSRF: không khai báo | View; dòng 18 |
| POST /Candidate/ApplyJob | `ApplyJobDto dto` | không khai báo; CSRF: có | Json; dòng 24 |

## CandidateProfile

[RMS.Web/Controllers/CandidateProfileController.cs](../../RMS.Web/Controllers/CandidateProfileController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| GET /CandidateProfile/Index | `—` | Roles = "CANDIDATE,Candidate"; CSRF: không khai báo | Redirect; dòng 22 |
| GET /CandidateProfile/Edit | `—` | Roles = "CANDIDATE,Candidate"; CSRF: không khai báo | Redirect; dòng 28 |
| POST /CandidateProfile/UpdateJobSearchStatus | `bool status` | Roles = "CANDIDATE,Candidate"; CSRF: không khai báo | Json; dòng 34 |

## Company

[RMS.Web/Controllers/CompanyController.cs](../../RMS.Web/Controllers/CompanyController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| ANY /Company/Index | `string search = null` | không khai báo; CSRF: không khai báo | View; dòng 31 |
| ANY /Company/Detail/{id?} | `int id` | không khai báo; CSRF: không khai báo | NotFound, View; dòng 69 |

## CompanyReview

[RMS.Web/Controllers/CompanyReviewController.cs](../../RMS.Web/Controllers/CompanyReviewController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| GET /CompanyReview/Create | `int companyId` | Roles = "CANDIDATE,Candidate"; CSRF: không khai báo | NotFound, View; dòng 31 |
| POST /CompanyReview/Create | `CompanyReviewViewModel model` | Roles = "CANDIDATE,Candidate"; CSRF: có | RedirectToAction, View; dòng 50 |
| GET /CompanyReview/Edit/{id?} | `int id` | Roles = "CANDIDATE,Candidate"; CSRF: không khai báo | Forbid, RedirectToAction, View; dòng 91 |
| POST /CompanyReview/Edit/{id?} | `int id, CompanyReviewViewModel model` | Roles = "CANDIDATE,Candidate"; CSRF: có | RedirectToAction, View; dòng 124 |
| POST /CompanyReview/Hide/{id?} | `int id` | Roles = "ADMIN"; CSRF: không khai báo | Json; dòng 166 |
| POST /CompanyReview/Show/{id?} | `int id` | Roles = "ADMIN"; CSRF: không khai báo | Json; dòng 177 |

## FollowCompany

[RMS.Web/Controllers/FollowCompanyController.cs](../../RMS.Web/Controllers/FollowCompanyController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| POST /FollowCompany/Toggle | `int companyId` | authenticated; CSRF: không khai báo | Json; dòng 34 |
| GET /FollowCompany/GetFollowed | `—` | authenticated; CSRF: không khai báo | Json, RedirectToAction, View; dòng 60 |
| GET /FollowCompany/IsFollowing | `int companyId` | authenticated; CSRF: không khai báo | Json; dòng 93 |

## Home

[RMS.Web/Controllers/HomeController.cs](../../RMS.Web/Controllers/HomeController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| GET /Home/Index | `—` | không khai báo; CSRF: không khai báo | View; dòng 22 |
| GET /Home/StatusCodeError | `int statusCode = 404` | không khai báo; CSRF: không khai báo | StatusCode, View; dòng 343 |

## JobAlert

[RMS.Web/Controllers/JobAlertController.cs](../../RMS.Web/Controllers/JobAlertController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| GET /JobAlert/Index | `—` | Roles = "CANDIDATE,Candidate"; CSRF: không khai báo | RedirectToAction, View; dòng 31 |
| GET /JobAlert/Matches/{id?} | `int id` | Roles = "CANDIDATE,Candidate"; CSRF: không khai báo | NotFound, RedirectToAction, View; dòng 50 |
| GET /JobAlert/Create | `—` | Roles = "CANDIDATE,Candidate"; CSRF: không khai báo | View; dòng 65 |
| POST /JobAlert/Create | `CreateJobAlertViewModel model` | Roles = "CANDIDATE,Candidate"; CSRF: có | RedirectToAction, View; dòng 78 |
| POST /JobAlert/Toggle/{id?} | `int id` | Roles = "CANDIDATE,Candidate"; CSRF: không khai báo | Json; dòng 118 |
| POST /JobAlert/Delete/{id?} | `int id` | Roles = "CANDIDATE,Candidate"; CSRF: không khai báo | Json; dòng 132 |

## Job

[RMS.Web/Controllers/JobController.cs](../../RMS.Web/Controllers/JobController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| GET /Job/Index | `string q = "", int? categoryId = null, int? locationId = null, int? levelId = null, string jobType = null, int page = 1` | không khai báo; CSRF: không khai báo | View; dòng 29 |
| GET /Job/Detail/{id?} | `int id` | không khai báo; CSRF: không khai báo | NotFound, RedirectToAction, View; dòng 58 |
| POST /Job/Apply | `ApplyJobDto dto` | không khai báo; CSRF: có | Redirect, RedirectToAction; dòng 182 |
| POST /Job/ToggleSave/{id?} | `int id` | không khai báo; CSRF: có | Json; dòng 211 |
| POST /Job/Report | `int jobId, string reason, string description, string reporterEmail, string reporterName` | không khai báo; CSRF: có | Json, RedirectToAction; dòng 230 |

## Media

[RMS.Web/Controllers/MediaController.cs](../../RMS.Web/Controllers/MediaController.cs)

| HTTP / đường dẫn | Request (binding theo chữ ký) | Auth khai báo / CSRF | Các loại response trong code |
| --- | --- | --- | --- |
| GET /media/{*objectName} | `string objectName` | AllowAnonymous; CSRF: không khai báo | BadRequest, File, Forbid, NotFound; dòng 21 |

## Route ngoài action conventional

- `/`: `Home/Index`.
- `/Employer/Candidates`: alias ưu tiên cho `Employer/Application/Index`.
- `/signin-google`: callback middleware Google; không phải action `Auth/GoogleCallback`.
- `/signalr/hubs`: SignalR transport endpoint, xem `06_API_DOCUMENTATION.md`.

Tổng số action overload được thống kê: **119**. Chưa phải OpenAPI hoặc cam kết route đã được runtime kiểm thử.
