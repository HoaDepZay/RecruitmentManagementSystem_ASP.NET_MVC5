# Hợp đồng DTO và ViewModel

Sinh từ khai báo public properties của DTOs và các thư mục ViewModels/Models liên quan. Bao gồm khai báo kế thừa; property của lớp cha cần đọc tại lớp cha. Annotation không chứng minh mọi action đều kiểm tra ModelState. Không xuất giá trị default hoặc dữ liệu nhạy cảm. Xem [API](06_API_DOCUMENTATION.md).

## RMS.BLL/DTOs/ApplicationDTO.cs

[ApplicationDTO.cs](../../RMS.BLL/DTOs/ApplicationDTO.cs)

| Class | Property | Kiểu | Annotation |
| --- | --- | --- | --- |
| ApplicationDTO | Id | `int` | — |
| ApplicationDTO | JobId | `int` | — |
| ApplicationDTO | CandidateId | `int` | — |
| ApplicationDTO | CvId | `int` | — |
| ApplicationDTO | CoverLetter | `string` | — |
| ApplicationDTO | Status | `string` | — |
| ApplicationDTO | EmployerNote | `string` | — |
| ApplicationDTO | AppliedAt | `DateTime?` | — |
| ApplyJobDto | JobId | `int` | Required(ErrorMessage = "Thiếu thông tin công việc cần ứng tuyển.") |
| ApplyJobDto | CvId | `int?` | — |
| ApplyJobDto | CoverLetter | `string` | — |
| JobApplicationItemDto | Id | `int` | — |
| JobApplicationItemDto | JobId | `int` | — |
| JobApplicationItemDto | JobTitle | `string` | — |
| JobApplicationItemDto | CandidateId | `int` | — |
| JobApplicationItemDto | CandidateName | `string` | — |
| JobApplicationItemDto | CandidateEmail | `string` | — |
| JobApplicationItemDto | CandidatePhone | `string` | — |
| JobApplicationItemDto | CvId | `int` | — |
| JobApplicationItemDto | CvName | `string` | — |
| JobApplicationItemDto | CvUrl | `string` | — |
| JobApplicationItemDto | CoverLetter | `string` | — |
| JobApplicationItemDto | Status | `string` | — |
| JobApplicationItemDto | EmployerNote | `string` | — |
| JobApplicationItemDto | AppliedAt | `DateTime` | — |
| JobApplicationItemDto | UpdatedAt | `DateTime?` | — |
| UpdateApplicationStatusDto | ApplicationId | `int` | Required |
| UpdateApplicationStatusDto | NewStatus | `string` | Required(ErrorMessage = "Vui lòng chọn trạng thái mới.") |
| UpdateApplicationStatusDto | InterviewTime | `string` | — |
| UpdateApplicationStatusDto | InterviewLocation | `string` | — |
| UpdateApplicationStatusDto | InterviewType | `string` | — |
| UpdateApplicationStatusDto | Note | `string` | — |
| UpdateApplicationStatusDto | SendEmail | `bool` | — |
| CandidateApplicationHistoryDto | ApplicationId | `int` | — |
| CandidateApplicationHistoryDto | JobId | `int` | — |
| CandidateApplicationHistoryDto | JobTitle | `string` | — |
| CandidateApplicationHistoryDto | CompanyName | `string` | — |
| CandidateApplicationHistoryDto | CompanyLogoUrl | `string` | — |
| CandidateApplicationHistoryDto | Status | `string` | — |
| CandidateApplicationHistoryDto | EmployerNote | `string` | — |
| CandidateApplicationHistoryDto | AppliedAt | `DateTime` | — |
| CandidateApplicationHistoryDto | UpdatedAt | `DateTime?` | — |
| CandidateInterviewInvitationDto | ApplicationId | `int` | — |
| CandidateInterviewInvitationDto | JobId | `int` | — |
| CandidateInterviewInvitationDto | JobTitle | `string` | — |
| CandidateInterviewInvitationDto | CompanyName | `string` | — |
| CandidateInterviewInvitationDto | InterviewType | `string` | — |
| CandidateInterviewInvitationDto | InterviewTime | `string` | — |
| CandidateInterviewInvitationDto | InterviewLocation | `string` | — |
| CandidateInterviewInvitationDto | Note | `string` | — |
| CandidateInterviewInvitationDto | InvitedAt | `DateTime` | — |
| ServiceResultDto | Success | `bool` | — |
| ServiceResultDto | Message | `string` | — |
| ServiceResultDto | Data | `object` | — |

## RMS.BLL/DTOs/AuthDTOs.cs

[AuthDTOs.cs](../../RMS.BLL/DTOs/AuthDTOs.cs)

| Class | Property | Kiểu | Annotation |
| --- | --- | --- | --- |
| LoginDto | Email | `string` | — |
| LoginDto | Password | `string` | — |
| RegisterDto | Email | `string` | — |
| RegisterDto | Password | `string` | — |
| RegisterDto | Role | `string` | — |
| RegisterDto | FullName | `string` | — |
| RegisterDto | Phone | `string` | — |
| RegisterDto | CompanyName | `string` | — |
| RegisterDto | TaxCode | `string` | — |
| RegisterDto | Address | `string` | — |
| RegisterDto | Website | `string` | — |
| RegisterDto | BusinessLicenseUrl | `string` | — |
| VerifyOtpDto | Email | `string` | — |
| VerifyOtpDto | OtpCode | `string` | — |
| ForgotPasswordDto | Email | `string` | — |
| ResetPasswordDto | Email | `string` | — |
| ResetPasswordDto | OtpCode | `string` | — |
| ResetPasswordDto | NewPassword | `string` | — |
| ChangePasswordDto | OldPassword | `string` | — |
| ChangePasswordDto | NewPassword | `string` | — |
| ChangePasswordDto | OtpCode | `string` | — |
| AuthResultDto | Success | `bool` | — |
| AuthResultDto | Message | `string` | — |
| AuthResultDto | AccessToken | `string` | — |
| AuthResultDto | RefreshToken | `string` | — |
| AuthResultDto | UserInfo | `object` | — |
| AuthResultDto | RequireOtp | `bool` | — |

## RMS.BLL/DTOs/CandidateDtos.cs

[CandidateDtos.cs](../../RMS.BLL/DTOs/CandidateDtos.cs)

| Class | Property | Kiểu | Annotation |
| --- | --- | --- | --- |
| UpdateCandidateDto | FullName | `string` | Required(ErrorMessage = "Họ tên không được để trống."); MaxLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự.") |
| UpdateCandidateDto | Phone | `string` | MaxLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự.") |
| UpdateCandidateDto | Headline | `string` | MaxLength(255, ErrorMessage = "Giới thiệu ngắn tối đa 255 ký tự.") |
| UpdateCandidateDto | AvatarUrl | `string` | MaxLength(500) |
| UpdateCandidateDto | IsPublicProfile | `bool` | — |
| UpdateCandidateDto | JobSearchStatus | `bool` | — |
| CandidateSearchDto | Keywords | `string` | — |
| CandidateSearchDto | Skill | `string` | — |
| CandidateSearchDto | DesiredLocationId | `int?` | — |
| CandidateSearchDto | DesiredCategoryId | `int?` | — |
| CandidateSearchDto | DesiredJobType | `string` | — |
| CandidateSearchDto | Page | `int` | — |
| CandidateSearchDto | PageSize | `int` | — |
| CandidateProfileDto | Id | `int` | — |
| CandidateProfileDto | UserId | `int` | — |
| CandidateProfileDto | FullName | `string` | — |
| CandidateProfileDto | Phone | `string` | — |
| CandidateProfileDto | Email | `string` | — |
| CandidateProfileDto | AvatarUrl | `string` | — |
| CandidateProfileDto | Headline | `string` | — |
| CandidateProfileDto | JobSearchStatus | `bool` | — |
| CandidateProfileDto | IsPublicProfile | `bool` | — |
| CandidateProfileDto | CreatedAt | `DateTime` | — |
| CandidateProfileDto | CareerExpectation | `CareerExpectationDto` | — |
| PublicCandidateDto | Id | `int` | — |
| PublicCandidateDto | FullName | `string` | — |
| PublicCandidateDto | AvatarUrl | `string` | — |
| PublicCandidateDto | Headline | `string` | — |
| PublicCandidateDto | JobSearchStatus | `bool` | — |
| PublicCandidateDto | Skills | `List<string>` | — |
| PublicCandidateDto | LatestExperience | `string` | — |
| PublicCandidateDto | LatestEducation | `string` | — |
| PublicCandidateDto | CareerExpectation | `CareerExpectationDto` | — |

## RMS.BLL/DTOs/CareerExpectationDtos.cs

[CareerExpectationDtos.cs](../../RMS.BLL/DTOs/CareerExpectationDtos.cs)

| Class | Property | Kiểu | Annotation |
| --- | --- | --- | --- |
| UpsertCareerExpectationDto | DesiredSalaryMin | `decimal?` | — |
| UpsertCareerExpectationDto | DesiredSalaryMax | `decimal?` | — |
| UpsertCareerExpectationDto | DesiredJobType | `string` | — |
| UpsertCareerExpectationDto | DesiredLocationId | `int?` | — |
| UpsertCareerExpectationDto | DesiredCategoryId | `int?` | — |
| UpsertCareerExpectationDto | Summary | `string` | — |
| CareerExpectationDto | Id | `int` | — |
| CareerExpectationDto | CandidateId | `int` | — |
| CareerExpectationDto | DesiredSalaryMin | `decimal?` | — |
| CareerExpectationDto | DesiredSalaryMax | `decimal?` | — |
| CareerExpectationDto | DesiredJobType | `string` | — |
| CareerExpectationDto | DesiredLocationId | `int?` | — |
| CareerExpectationDto | DesiredLocationName | `string` | — |
| CareerExpectationDto | DesiredCategoryId | `int?` | — |
| CareerExpectationDto | DesiredCategoryName | `string` | — |
| CareerExpectationDto | Summary | `string` | — |
| CareerExpectationDto | UpdatedAt | `DateTime` | — |

## RMS.BLL/DTOs/CompanyMemberDTOs.cs

[CompanyMemberDTOs.cs](../../RMS.BLL/DTOs/CompanyMemberDTOs.cs)

| Class | Property | Kiểu | Annotation |
| --- | --- | --- | --- |
| CompanyMemberDto | UserId | `int` | — |
| CompanyMemberDto | Email | `string` | — |
| CompanyMemberDto | FullName | `string` | — |
| CompanyMemberDto | Phone | `string` | — |
| CompanyMemberDto | CompanyRole | `string` | — |
| CompanyMemberDto | JoinedAt | `DateTime` | — |
| CompanyMemberDto | IsSelf | `bool` | — |
| CompanyMemberDto | IsOwner | `bool` | — |
| InviteMemberDto | Email | `string` | Required(ErrorMessage = "Vui lòng nhập địa chỉ email."); EmailAddress(ErrorMessage = "Địa chỉ email không đúng định dạng.") |
| InviteMemberDto | FullName | `string` | Required(ErrorMessage = "Vui lòng nhập họ và tên thành viên."); StringLength(100, ErrorMessage = "Họ tên không được vượt quá 100 ký tự.") |
| InviteMemberDto | Phone | `string` | Phone(ErrorMessage = "Số điện thoại không hợp lệ.") |
| InviteMemberDto | CompanyRole | `string` | Required(ErrorMessage = "Vui lòng chọn vai trò cho thành viên.") |
| UpdateMemberRoleDto | MemberUserId | `int` | Required |
| UpdateMemberRoleDto | NewRole | `string` | Required(ErrorMessage = "Vui lòng chọn vai trò mới.") |
| CompanyMemberResultDto | Success | `bool` | — |
| CompanyMemberResultDto | Message | `string` | — |
| CompanyMemberResultDto | Data | `object` | — |

## RMS.BLL/DTOs/CompanyReviewDtos.cs

[CompanyReviewDtos.cs](../../RMS.BLL/DTOs/CompanyReviewDtos.cs)

| Class | Property | Kiểu | Annotation |
| --- | --- | --- | --- |
| CreateCompanyReviewDto | CompanyId | `int` | Required(ErrorMessage = "Vui lòng chọn công ty cần đánh giá.") |
| CreateCompanyReviewDto | Rating | `byte` | Required(ErrorMessage = "Vui lòng chọn số sao đánh giá."); Range(1, 5, ErrorMessage = "Rating phải từ 1 đến 5 sao.") |
| CreateCompanyReviewDto | Title | `string` | MaxLength(255, ErrorMessage = "Tiêu đề tối đa 255 ký tự.") |
| CreateCompanyReviewDto | Content | `string` | — |
| CreateCompanyReviewDto | IsAnonymous | `bool` | — |
| UpdateCompanyReviewDto | Rating | `byte` | Required(ErrorMessage = "Vui lòng chọn số sao đánh giá."); Range(1, 5, ErrorMessage = "Rating phải từ 1 đến 5 sao.") |
| UpdateCompanyReviewDto | Title | `string` | MaxLength(255, ErrorMessage = "Tiêu đề tối đa 255 ký tự.") |
| UpdateCompanyReviewDto | Content | `string` | — |
| UpdateCompanyReviewDto | IsAnonymous | `bool` | — |
| CompanyReviewDto | Id | `int` | — |
| CompanyReviewDto | CandidateId | `int` | — |
| CompanyReviewDto | CandidateName | `string` | — |
| CompanyReviewDto | CompanyId | `int` | — |
| CompanyReviewDto | CompanyName | `string` | — |
| CompanyReviewDto | Rating | `byte` | — |
| CompanyReviewDto | Title | `string` | — |
| CompanyReviewDto | Content | `string` | — |
| CompanyReviewDto | IsAnonymous | `bool` | — |
| CompanyReviewDto | Status | `string` | — |
| CompanyReviewDto | CreatedAt | `DateTime` | — |
| CompanyReviewDto | UpdatedAt | `DateTime` | — |
| CompanyRatingSummaryDto | CompanyId | `int` | — |
| CompanyRatingSummaryDto | AverageRating | `double` | — |
| CompanyRatingSummaryDto | TotalReviews | `int` | — |
| CompanyRatingSummaryDto | FiveStars | `int` | — |
| CompanyRatingSummaryDto | FourStars | `int` | — |
| CompanyRatingSummaryDto | ThreeStars | `int` | — |
| CompanyRatingSummaryDto | TwoStars | `int` | — |
| CompanyRatingSummaryDto | OneStar | `int` | — |

## RMS.BLL/DTOs/InterviewCalendarEventDto.cs

[InterviewCalendarEventDto.cs](../../RMS.BLL/DTOs/InterviewCalendarEventDto.cs)

| Class | Property | Kiểu | Annotation |
| --- | --- | --- | --- |
| InterviewCalendarEventDto | ApplicationId | `int` | — |
| InterviewCalendarEventDto | CandidateId | `int` | — |
| InterviewCalendarEventDto | CandidateName | `string` | — |
| InterviewCalendarEventDto | CandidateEmail | `string` | — |
| InterviewCalendarEventDto | JobId | `int` | — |
| InterviewCalendarEventDto | JobTitle | `string` | — |
| InterviewCalendarEventDto | StartsAt | `DateTime?` | — |
| InterviewCalendarEventDto | InterviewType | `string` | — |
| InterviewCalendarEventDto | InterviewLocation | `string` | — |
| InterviewCalendarEventDto | Note | `string` | — |

## RMS.BLL/DTOs/JobAlertDtos.cs

[JobAlertDtos.cs](../../RMS.BLL/DTOs/JobAlertDtos.cs)

| Class | Property | Kiểu | Annotation |
| --- | --- | --- | --- |
| CreateJobAlertDto | AlertName | `string` | Required(ErrorMessage = "Tên alert không được để trống."); MaxLength(100, ErrorMessage = "Tên alert tối đa 100 ký tự.") |
| CreateJobAlertDto | Keywords | `string` | MaxLength(255, ErrorMessage = "Từ khóa tối đa 255 ký tự.") |
| CreateJobAlertDto | CategoryId | `int?` | — |
| CreateJobAlertDto | LocationId | `int?` | — |
| CreateJobAlertDto | SalaryMin | `decimal?` | — |
| CreateJobAlertDto | SalaryMax | `decimal?` | — |
| CreateJobAlertDto | JobType | `string` | — |
| JobAlertDto | Id | `int` | — |
| JobAlertDto | CandidateId | `int` | — |
| JobAlertDto | AlertName | `string` | — |
| JobAlertDto | Keywords | `string` | — |
| JobAlertDto | CategoryId | `int?` | — |
| JobAlertDto | CategoryName | `string` | — |
| JobAlertDto | LocationId | `int?` | — |
| JobAlertDto | LocationName | `string` | — |
| JobAlertDto | SalaryMin | `decimal?` | — |
| JobAlertDto | SalaryMax | `decimal?` | — |
| JobAlertDto | JobType | `string` | — |
| JobAlertDto | IsActive | `bool` | — |
| JobAlertDto | CreatedAt | `DateTime` | — |

## RMS.BLL/DTOs/JobDTO.cs

[JobDTO.cs](../../RMS.BLL/DTOs/JobDTO.cs)

Kế thừa: `UpdateJobDto : CreateJobDto`.

| Class | Property | Kiểu | Annotation |
| --- | --- | --- | --- |
| CreateJobDto | Title | `string` | Required(ErrorMessage = "Vui lòng nhập tiêu đề tuyển dụng."); StringLength(255, ErrorMessage = "Tiêu đề không được vượt quá 255 ký tự.") |
| CreateJobDto | LevelId | `int?` | — |
| CreateJobDto | JobType | `string` | Required(ErrorMessage = "Vui lòng chọn loại hình công việc.") |
| CreateJobDto | Quantity | `int` | Range(1, 999, ErrorMessage = "Số lượng tuyển tối thiểu là 1.") |
| CreateJobDto | Deadline | `DateTime` | Required(ErrorMessage = "Vui lòng chọn hạn nộp hồ sơ.") |
| CreateJobDto | SalaryMin | `decimal?` | — |
| CreateJobDto | SalaryMax | `decimal?` | — |
| CreateJobDto | IsSalaryAgreement | `bool` | — |
| CreateJobDto | JobDescription | `string` | Required(ErrorMessage = "Vui lòng nhập mô tả công việc.") |
| CreateJobDto | Benefits | `string` | Required(ErrorMessage = "Vui lòng nhập quyền lợi ứng viên.") |
| CreateJobDto | CategoryIds | `List<int>` | — |
| CreateJobDto | CustomCategoryName | `string` | — |
| CreateJobDto | LocationIds | `List<int>` | — |
| CreateJobDto | WorkProvince | `string` | — |
| CreateJobDto | WorkWard | `string` | — |
| CreateJobDto | EducationLevel | `string` | — |
| CreateJobDto | ExperienceRequired | `string` | — |
| UpdateJobDto | Id | `int` | Required |
| JobDetailDto | Id | `int` | — |
| JobDetailDto | CompanyId | `int` | — |
| JobDetailDto | CompanyName | `string` | — |
| JobDetailDto | CompanyLogoUrl | `string` | — |
| JobDetailDto | CompanyAddress | `string` | — |
| JobDetailDto | CompanyWebsite | `string` | — |
| JobDetailDto | CompanySize | `string` | — |
| JobDetailDto | CompanyIndustry | `string` | — |
| JobDetailDto | Title | `string` | — |
| JobDetailDto | LevelId | `int?` | — |
| JobDetailDto | LevelName | `string` | — |
| JobDetailDto | JobType | `string` | — |
| JobDetailDto | Quantity | `int` | — |
| JobDetailDto | Deadline | `DateTime` | — |
| JobDetailDto | SalaryMin | `decimal?` | — |
| JobDetailDto | SalaryMax | `decimal?` | — |
| JobDetailDto | IsSalaryAgreement | `bool` | — |
| JobDetailDto | JobDescription | `string` | — |
| JobDetailDto | Benefits | `string` | — |
| JobDetailDto | Status | `string` | — |
| JobDetailDto | EducationLevel | `string` | — |
| JobDetailDto | ExperienceRequired | `string` | — |
| JobDetailDto | WorkProvince | `string` | — |
| JobDetailDto | WorkWard | `string` | — |
| JobDetailDto | CreatedAt | `DateTime` | — |
| JobDetailDto | UpdatedAt | `DateTime?` | — |
| JobDetailDto | Categories | `List<string>` | — |
| JobDetailDto | CategoryIds | `List<int>` | — |
| JobDetailDto | Locations | `List<string>` | — |
| JobDetailDto | LocationIds | `List<int>` | — |
| JobDetailDto | TotalApplicants | `int` | — |
| JobDetailDto | IsSaved | `bool` | — |
| JobDetailDto | HasApplied | `bool` | — |
| JobDetailDto | ApplicationStatus | `string` | — |
| EmployerJobItemDto | Id | `int` | — |
| EmployerJobItemDto | Title | `string` | — |
| EmployerJobItemDto | LevelName | `string` | — |
| EmployerJobItemDto | JobType | `string` | — |
| EmployerJobItemDto | Deadline | `DateTime` | — |
| EmployerJobItemDto | Status | `string` | — |
| EmployerJobItemDto | CreatedAt | `DateTime` | — |
| EmployerJobItemDto | SalaryMin | `decimal?` | — |
| EmployerJobItemDto | SalaryMax | `decimal?` | — |
| EmployerJobItemDto | IsSalaryAgreement | `bool` | — |
| EmployerJobItemDto | TotalApplicants | `int` | — |
| EmployerJobItemDto | PendingCount | `int` | — |
| EmployerJobItemDto | ViewedCount | `int` | — |
| EmployerJobItemDto | InterviewCount | `int` | — |
| EmployerJobItemDto | RejectedCount | `int` | — |
| EmployerJobItemDto | Categories | `List<string>` | — |
| EmployerJobItemDto | Locations | `List<string>` | — |
| JobFilterDto | Keyword | `string` | — |
| JobFilterDto | CategoryId | `int?` | — |
| JobFilterDto | LocationId | `int?` | — |
| JobFilterDto | LevelId | `int?` | — |
| JobFilterDto | JobType | `string` | — |
| JobFilterDto | SalaryMin | `decimal?` | — |
| JobFilterDto | Page | `int` | — |
| JobFilterDto | PageSize | `int` | — |

## RMS.BLL/DTOs/MinioSettings.cs

[MinioSettings.cs](../../RMS.BLL/DTOs/MinioSettings.cs)

| Class | Property | Kiểu | Annotation |
| --- | --- | --- | --- |
| MinioSettings | Endpoint | `string` | — |
| MinioSettings | AccessKey | `string` | — |
| MinioSettings | SecretKey | `string` | — |
| MinioSettings | BucketName | `string` | — |
| MinioSettings | WithSSL | `bool` | — |

## RMS.BLL/DTOs/NotificationDTOs.cs

[NotificationDTOs.cs](../../RMS.BLL/DTOs/NotificationDTOs.cs)

| Class | Property | Kiểu | Annotation |
| --- | --- | --- | --- |
| NotificationItemDto | Id | `int` | — |
| NotificationItemDto | Title | `string` | — |
| NotificationItemDto | Content | `string` | — |
| NotificationItemDto | IsRead | `bool` | — |
| NotificationItemDto | CreatedAt | `DateTime` | — |
| NotificationItemDto | TimeAgo | `string` | — |
| NotificationSummaryDto | UnreadCount | `int` | — |
| NotificationSummaryDto | Items | `List<NotificationItemDto>` | — |

## RMS.Web/Areas/Admin/Models/AdminModerationViewModels.cs

[AdminModerationViewModels.cs](../../RMS.Web/Areas/Admin/Models/AdminModerationViewModels.cs)

| Class | Property | Kiểu | Annotation |
| --- | --- | --- | --- |
| EmployerRequestItemDto | Id | `int` | — |
| EmployerRequestItemDto | CompanyName | `string` | — |
| EmployerRequestItemDto | TaxCode | `string` | — |
| EmployerRequestItemDto | Address | `string` | — |
| EmployerRequestItemDto | Website | `string` | — |
| EmployerRequestItemDto | Phone | `string` | — |
| EmployerRequestItemDto | ContactName | `string` | — |
| EmployerRequestItemDto | LogoUrl | `string` | — |
| EmployerRequestItemDto | BusinessLicenseUrl | `string` | — |
| EmployerRequestItemDto | Status | `string` | — |
| EmployerRequestItemDto | RejectionReason | `string` | — |
| EmployerRequestItemDto | CreatedAt | `DateTime` | — |
| EmployerRequestItemDto | UpdatedAt | `DateTime` | — |
| EmployerRequestItemDto | OwnerUserId | `int?` | — |
| EmployerRequestItemDto | OwnerEmail | `string` | — |
| EmployerRequestItemDto | OwnerEmailVerified | `bool` | — |
| EmployerRequestItemDto | OwnerStatus | `string` | — |
| EmployerRequestItemDto | TotalJobs | `int` | — |
| EmployerRequestIndexViewModel | Companies | `List<EmployerRequestItemDto>` | — |
| EmployerRequestIndexViewModel | PendingCount | `int` | — |
| EmployerRequestIndexViewModel | ApprovedCount | `int` | — |
| EmployerRequestIndexViewModel | RejectedCount | `int` | — |
| EmployerRequestIndexViewModel | BlockedCount | `int` | — |
| EmployerRequestIndexViewModel | AllCount | `int` | — |
| EmployerRequestIndexViewModel | CurrentStatus | `string` | — |
| EmployerRequestIndexViewModel | SearchQuery | `string` | — |
| JobReportItemDto | Id | `int` | — |
| JobReportItemDto | JobId | `int` | — |
| JobReportItemDto | JobTitle | `string` | — |
| JobReportItemDto | CompanyName | `string` | — |
| JobReportItemDto | JobStatus | `string` | — |
| JobReportItemDto | JobDeadline | `DateTime?` | — |
| JobReportItemDto | ReporterUserId | `int?` | — |
| JobReportItemDto | ReporterEmail | `string` | — |
| JobReportItemDto | ReporterName | `string` | — |
| JobReportItemDto | Reason | `string` | — |
| JobReportItemDto | ReasonText | `string` | — |
| JobReportItemDto | Description | `string` | — |
| JobReportItemDto | Status | `string` | — |
| JobReportItemDto | AdminNote | `string` | — |
| JobReportItemDto | CreatedAt | `DateTime` | — |
| JobReportItemDto | ResolvedAt | `DateTime?` | — |
| JobReportIndexViewModel | Reports | `List<JobReportItemDto>` | — |
| JobReportIndexViewModel | PendingCount | `int` | — |
| JobReportIndexViewModel | ResolvedCount | `int` | — |
| JobReportIndexViewModel | DismissedCount | `int` | — |
| JobReportIndexViewModel | AllCount | `int` | — |
| JobReportIndexViewModel | CurrentStatus | `string` | — |
| JobReportIndexViewModel | SearchQuery | `string` | — |

## RMS.Web/Areas/Candidate/ViewModels/CandidateProfileViewModel.cs

[CandidateProfileViewModel.cs](../../RMS.Web/Areas/Candidate/ViewModels/CandidateProfileViewModel.cs)

| Class | Property | Kiểu | Annotation |
| --- | --- | --- | --- |
| ProfileMissingItem | Label | `string` | — |
| ProfileMissingItem | TargetId | `string` | — |
| ProfileMissingItem | ActionUrl | `string` | — |
| CandidateProfileViewModel | Id | `int` | — |
| CandidateProfileViewModel | UserId | `int` | — |
| CandidateProfileViewModel | FullName | `string` | — |
| CandidateProfileViewModel | Phone | `string` | — |
| CandidateProfileViewModel | Email | `string` | — |
| CandidateProfileViewModel | AvatarUrl | `string` | — |
| CandidateProfileViewModel | Headline | `string` | — |
| CandidateProfileViewModel | JobSearchStatus | `bool` | — |
| CandidateProfileViewModel | IsPublicProfile | `bool` | — |
| CandidateProfileViewModel | DesiredSalaryMin | `decimal?` | — |
| CandidateProfileViewModel | DesiredSalaryMax | `decimal?` | — |
| CandidateProfileViewModel | DesiredJobType | `string` | — |
| CandidateProfileViewModel | DesiredLocationId | `int?` | — |
| CandidateProfileViewModel | DesiredProvince | `string` | — |
| CandidateProfileViewModel | DesiredWard | `string` | — |
| CandidateProfileViewModel | DesiredCategoryId | `int?` | — |
| CandidateProfileViewModel | CareerSummary | `string` | — |
| CandidateProfileViewModel | ProfileCompletionPercent | `int` | — |
| CandidateProfileViewModel | MissingFields | `List<ProfileMissingItem>` | — |
| CandidateProfileViewModel | Cvs | `List<CandidateCv>` | — |
| CandidateProfileViewModel | Skills | `List<CandidateSkill>` | — |
| CandidateProfileViewModel | Experiences | `List<CandidateExperience>` | — |
| CandidateProfileViewModel | Educations | `List<CandidateEducation>` | — |
| CandidateProfileViewModel | Locations | `List<LocationSelectItem>` | — |
| CandidateProfileViewModel | Categories | `List<CategorySelectItem>` | — |
| CandidateProfileViewModel | SkillsString | `string` | — |
| CandidateProfileViewModel | Summary | `string` | — |

## RMS.Web/Areas/Employer/ViewModels/EmployerCandidateDetailViewModel.cs

[EmployerCandidateDetailViewModel.cs](../../RMS.Web/Areas/Employer/ViewModels/EmployerCandidateDetailViewModel.cs)

| Class | Property | Kiểu | Annotation |
| --- | --- | --- | --- |
| EmployerCandidateDetailViewModel | ApplicationId | `int` | — |
| EmployerCandidateDetailViewModel | JobId | `int` | — |
| EmployerCandidateDetailViewModel | JobTitle | `string` | — |
| EmployerCandidateDetailViewModel | ApplicationStatus | `string` | — |
| EmployerCandidateDetailViewModel | AppliedAt | `DateTime` | — |
| EmployerCandidateDetailViewModel | CoverLetter | `string` | — |
| EmployerCandidateDetailViewModel | EmployerNote | `string` | — |
| EmployerCandidateDetailViewModel | CompanyAddress | `string` | — |
| EmployerCandidateDetailViewModel | AppliedCvId | `int` | — |
| EmployerCandidateDetailViewModel | AppliedCvName | `string` | — |
| EmployerCandidateDetailViewModel | AppliedCvUrl | `string` | — |
| EmployerCandidateDetailViewModel | CandidateId | `int` | — |
| EmployerCandidateDetailViewModel | FullName | `string` | — |
| EmployerCandidateDetailViewModel | Email | `string` | — |
| EmployerCandidateDetailViewModel | Phone | `string` | — |
| EmployerCandidateDetailViewModel | AvatarUrl | `string` | — |
| EmployerCandidateDetailViewModel | Headline | `string` | — |
| EmployerCandidateDetailViewModel | JobSearchStatus | `bool` | — |
| EmployerCandidateDetailViewModel | IsPublicProfile | `bool` | — |
| EmployerCandidateDetailViewModel | DesiredSalaryMin | `decimal?` | — |
| EmployerCandidateDetailViewModel | DesiredSalaryMax | `decimal?` | — |
| EmployerCandidateDetailViewModel | DesiredJobType | `string` | — |
| EmployerCandidateDetailViewModel | DesiredProvince | `string` | — |
| EmployerCandidateDetailViewModel | DesiredWard | `string` | — |
| EmployerCandidateDetailViewModel | DesiredLocationName | `string` | — |
| EmployerCandidateDetailViewModel | DesiredCategoryName | `string` | — |
| EmployerCandidateDetailViewModel | CareerSummary | `string` | — |
| EmployerCandidateDetailViewModel | Skills | `List<CandidateSkill>` | — |
| EmployerCandidateDetailViewModel | Experiences | `List<CandidateExperience>` | — |
| EmployerCandidateDetailViewModel | Educations | `List<CandidateEducation>` | — |
| EmployerCandidateDetailViewModel | AllCvs | `List<CandidateCv>` | — |

## RMS.Web/Areas/Employer/ViewModels/EmployerFollowerViewModels.cs

[EmployerFollowerViewModels.cs](../../RMS.Web/Areas/Employer/ViewModels/EmployerFollowerViewModels.cs)

Kế thừa: `EmployerFollowerProfileViewModel : EmployerFollowerViewModel`.

| Class | Property | Kiểu | Annotation |
| --- | --- | --- | --- |
| EmployerFollowerViewModel | CandidateId | `int` | — |
| EmployerFollowerViewModel | FullName | `string` | — |
| EmployerFollowerViewModel | Headline | `string` | — |
| EmployerFollowerViewModel | Email | `string` | — |
| EmployerFollowerViewModel | Phone | `string` | — |
| EmployerFollowerViewModel | AvatarUrl | `string` | — |
| EmployerFollowerViewModel | JobSearchStatus | `bool` | — |
| EmployerFollowerViewModel | IsPublicProfile | `bool` | — |
| EmployerFollowerViewModel | FollowedAt | `DateTime` | — |
| EmployerFollowerProfileViewModel | DesiredSalaryMin | `decimal?` | — |
| EmployerFollowerProfileViewModel | DesiredSalaryMax | `decimal?` | — |
| EmployerFollowerProfileViewModel | DesiredJobType | `string` | — |
| EmployerFollowerProfileViewModel | DesiredProvince | `string` | — |
| EmployerFollowerProfileViewModel | DesiredWard | `string` | — |
| EmployerFollowerProfileViewModel | DesiredLocationName | `string` | — |
| EmployerFollowerProfileViewModel | DesiredCategoryName | `string` | — |
| EmployerFollowerProfileViewModel | CareerSummary | `string` | — |
| EmployerFollowerProfileViewModel | Skills | `List<CandidateSkill>` | — |
| EmployerFollowerProfileViewModel | Experiences | `List<CandidateExperience>` | — |
| EmployerFollowerProfileViewModel | Educations | `List<CandidateEducation>` | — |
| EmployerFollowerProfileViewModel | DefaultCv | `CandidateCv` | — |

## RMS.Web/Areas/Employer/ViewModels/InterviewCalendarViewModel.cs

[InterviewCalendarViewModel.cs](../../RMS.Web/Areas/Employer/ViewModels/InterviewCalendarViewModel.cs)

| Class | Property | Kiểu | Annotation |
| --- | --- | --- | --- |
| InterviewCalendarViewModel | CompanyName | `string` | — |
| InterviewCalendarViewModel | InitialDate | `DateTime` | — |
| InterviewCalendarViewModel | Events | `IReadOnlyList<CalendarEventViewModel>` | — |
| InterviewCalendarViewModel | UnscheduledEvents | `IReadOnlyList<InterviewCalendarEventDto>` | — |

## RMS.Web/ViewModels/CalendarComponentViewModel.cs

[CalendarComponentViewModel.cs](../../RMS.Web/ViewModels/CalendarComponentViewModel.cs)

| Class | Property | Kiểu | Annotation |
| --- | --- | --- | --- |
| CalendarComponentViewModel | Events | `IReadOnlyList<CalendarEventViewModel>` | — |
| CalendarComponentViewModel | InitialDate | `DateTime` | — |

## RMS.Web/ViewModels/CalendarEventViewModel.cs

[CalendarEventViewModel.cs](../../RMS.Web/ViewModels/CalendarEventViewModel.cs)

| Class | Property | Kiểu | Annotation |
| --- | --- | --- | --- |
| CalendarEventViewModel | Id | `string` | — |
| CalendarEventViewModel | Title | `string` | — |
| CalendarEventViewModel | Subtitle | `string` | — |
| CalendarEventViewModel | Description | `string` | — |
| CalendarEventViewModel | Category | `string` | — |
| CalendarEventViewModel | Url | `string` | — |
| CalendarEventViewModel | StartsAt | `DateTime` | — |

## RMS.Web/ViewModels/CandidateProfileViewModel.cs

[CandidateProfileViewModel.cs](../../RMS.Web/ViewModels/CandidateProfileViewModel.cs)

| Class | Property | Kiểu | Annotation |
| --- | --- | --- | --- |
| CandidateProfileViewModel | CandidateId | `int` | — |
| CandidateProfileViewModel | FullName | `string` | — |
| CandidateProfileViewModel | Email | `string` | — |
| CandidateProfileViewModel | Phone | `string` | — |
| CandidateProfileViewModel | AvatarUrl | `string` | — |
| CandidateProfileViewModel | Headline | `string` | — |
| CandidateProfileViewModel | JobSearchStatus | `bool` | — |
| CandidateProfileViewModel | IsPublicProfile | `bool` | — |
| CandidateProfileViewModel | CareerExpectation | `CareerExpectationDto` | — |
| EditCandidateProfileViewModel | FullName | `string` | Required(ErrorMessage = "Họ tên không được để trống."); MaxLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự."); Display(Name = "Họ và tên") |
| EditCandidateProfileViewModel | Phone | `string` | MaxLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự."); Display(Name = "Số điện thoại") |
| EditCandidateProfileViewModel | Headline | `string` | MaxLength(255, ErrorMessage = "Giới thiệu ngắn tối đa 255 ký tự."); Display(Name = "Giới thiệu ngắn") |
| EditCandidateProfileViewModel | AvatarUrl | `string` | Display(Name = "URL ảnh đại diện") |
| EditCandidateProfileViewModel | IsPublicProfile | `bool` | Display(Name = "Hồ sơ công khai") |
| EditCandidateProfileViewModel | JobSearchStatus | `bool` | Display(Name = "Đang tìm việc") |
| EditCandidateProfileViewModel | DesiredSalaryMin | `decimal?` | Display(Name = "Mức lương tối thiểu mong muốn") |
| EditCandidateProfileViewModel | DesiredSalaryMax | `decimal?` | Display(Name = "Mức lương tối đa mong muốn") |
| EditCandidateProfileViewModel | DesiredJobType | `string` | Display(Name = "Loại hình công việc mong muốn") |
| EditCandidateProfileViewModel | DesiredLocationId | `int?` | Display(Name = "Địa điểm làm việc mong muốn") |
| EditCandidateProfileViewModel | DesiredCategoryId | `int?` | Display(Name = "Ngành nghề mong muốn") |
| EditCandidateProfileViewModel | CareerSummary | `string` | Display(Name = "Mô tả về bản thân / mong muốn") |
| EditCandidateProfileViewModel | Locations | `List<LocationSelectItem>` | — |
| EditCandidateProfileViewModel | Categories | `List<CategorySelectItem>` | — |
| LocationSelectItem | Id | `int` | — |
| LocationSelectItem | Name | `string` | — |
| CategorySelectItem | Id | `int` | — |
| CategorySelectItem | Name | `string` | — |

## RMS.Web/ViewModels/CompanyReviewViewModel.cs

[CompanyReviewViewModel.cs](../../RMS.Web/ViewModels/CompanyReviewViewModel.cs)

| Class | Property | Kiểu | Annotation |
| --- | --- | --- | --- |
| CompanyReviewViewModel | CompanyId | `int` | — |
| CompanyReviewViewModel | CompanyName | `string` | — |
| CompanyReviewViewModel | CompanyLogoUrl | `string` | — |
| CompanyReviewViewModel | ReviewId | `int?` | — |
| CompanyReviewViewModel | Rating | `byte` | Required(ErrorMessage = "Vui lòng chọn số sao đánh giá."); Range(1, 5, ErrorMessage = "Rating phải từ 1 đến 5 sao."); Display(Name = "Đánh giá") |
| CompanyReviewViewModel | Title | `string` | MaxLength(255, ErrorMessage = "Tiêu đề tối đa 255 ký tự."); Display(Name = "Tiêu đề") |
| CompanyReviewViewModel | Content | `string` | Display(Name = "Nội dung đánh giá") |
| CompanyReviewViewModel | IsAnonymous | `bool` | Display(Name = "Đánh giá ẩn danh") |
| CompanyReviewListViewModel | CompanyId | `int` | — |
| CompanyReviewListViewModel | CompanyName | `string` | — |
| CompanyReviewListViewModel | RatingSummary | `CompanyRatingSummaryDto` | — |
| CompanyReviewListViewModel | Reviews | `List<CompanyReviewDto>` | — |
| CompanyReviewListViewModel | CurrentUserReview | `CompanyReviewDto` | — |
| CompanyReviewListViewModel | CanReview | `bool` | — |

## RMS.Web/ViewModels/HomePageViewModel.cs

[HomePageViewModel.cs](../../RMS.Web/ViewModels/HomePageViewModel.cs)

| Class | Property | Kiểu | Annotation |
| --- | --- | --- | --- |
| HomePageViewModel | TotalActiveJobs | `int` | — |
| HomePageViewModel | TotalApprovedCompanies | `int` | — |
| HomePageViewModel | Categories | `List<CategorySummaryItem>` | — |
| HomePageViewModel | Locations | `List<Location>` | — |
| HomePageViewModel | BestJobs | `List<JobCardModel>` | — |
| HomePageViewModel | AttractiveJobs | `List<JobCardModel>` | — |
| HomePageViewModel | TopCompanies | `List<CompanyCardModel>` | — |
| HomePageViewModel | CompanyIndustries | `List<string>` | — |
| HomePageViewModel | SpotlightLogos | `List<CompanyCardModel>` | — |
| CategorySummaryItem | Id | `int` | — |
| CategorySummaryItem | Name | `string` | — |
| CategorySummaryItem | Description | `string` | — |
| CategorySummaryItem | JobCount | `int` | — |
| CategorySummaryItem | IconName | `string` | — |
| CategorySummaryItem | AccentColor | `string` | — |
| CategorySummaryItem | SubItems | `List<CategorySubItem>` | — |
| CategorySummaryItem | FeaturedJobs | `List<JobCardModel>` | — |
| CategorySubItem | Label | `string` | — |
| CategorySubItem | QueryKeyword | `string` | — |

## RMS.Web/ViewModels/JobAlertViewModel.cs

[JobAlertViewModel.cs](../../RMS.Web/ViewModels/JobAlertViewModel.cs)

| Class | Property | Kiểu | Annotation |
| --- | --- | --- | --- |
| JobAlertIndexViewModel | Alerts | `List<JobAlertDto>` | — |
| JobAlertIndexViewModel | ActiveAlertCount | `int` | — |
| JobAlertIndexViewModel | MaxAlerts | `int` | — |
| CreateJobAlertViewModel | AlertName | `string` | Required(ErrorMessage = "Tên alert không được để trống."); MaxLength(100, ErrorMessage = "Tên alert tối đa 100 ký tự."); Display(Name = "Tên alert") |
| CreateJobAlertViewModel | Keywords | `string` | MaxLength(255, ErrorMessage = "Từ khóa tối đa 255 ký tự."); Display(Name = "Từ khóa tìm kiếm") |
| CreateJobAlertViewModel | CategoryId | `int?` | Display(Name = "Ngành nghề") |
| CreateJobAlertViewModel | LocationId | `int?` | Display(Name = "Địa điểm") |
| CreateJobAlertViewModel | SalaryMin | `decimal?` | Display(Name = "Lương tối thiểu (VND)") |
| CreateJobAlertViewModel | SalaryMax | `decimal?` | Display(Name = "Lương tối đa (VND)") |
| CreateJobAlertViewModel | JobType | `string` | Display(Name = "Loại hình công việc") |
| CreateJobAlertViewModel | Categories | `List<CategorySelectItem>` | — |
| CreateJobAlertViewModel | Locations | `List<LocationSelectItem>` | — |
| JobAlertMatchesViewModel | Alert | `JobAlertDto` | — |
| JobAlertMatchesViewModel | Jobs | `List<JobDetailDto>` | — |

## RMS.Web/ViewModels/JobDetailPageViewModel.cs

[JobDetailPageViewModel.cs](../../RMS.Web/ViewModels/JobDetailPageViewModel.cs)

| Class | Property | Kiểu | Annotation |
| --- | --- | --- | --- |
| JobDetailPageViewModel | Job | `JobDetailDto` | — |
| JobDetailPageViewModel | CandidateCvs | `List<CandidateCv>` | — |
| JobDetailPageViewModel | Locations | `List<Location>` | — |
| JobDetailPageViewModel | Categories | `List<Category>` | — |
| JobDetailPageViewModel | RelatedJobs | `List<JobCardModel>` | — |

## RMS.Web/ViewModels/UIComponents.cs

[UIComponents.cs](../../RMS.Web/ViewModels/UIComponents.cs)

| Class | Property | Kiểu | Annotation |
| --- | --- | --- | --- |
| DatePickerViewModel | Id | `string` | — |
| DatePickerViewModel | Name | `string` | — |
| DatePickerViewModel | Value | `string` | — |
| DatePickerViewModel | Label | `string` | — |
| DatePickerViewModel | Placeholder | `string` | — |
| DatePickerViewModel | Required | `bool` | — |
| DatePickerViewModel | MinDate | `string` | — |
| DatePickerViewModel | MaxDate | `string` | — |
| DatePickerViewModel | EnableTime | `bool` | — |
| DatePickerViewModel | DateFormat | `string` | — |
| DatePickerViewModel | AltFormat | `string` | — |
| DatePickerViewModel | Class | `string` | — |
| DatePickerViewModel | HelpText | `string` | — |
| DropdownItemViewModel | Value | `string` | — |
| DropdownItemViewModel | Text | `string` | — |
| DropdownItemViewModel | Icon | `string` | — |
| DropdownItemViewModel | Subtext | `string` | — |
| DropdownItemViewModel | Selected | `bool` | — |
| DropdownItemViewModel | Disabled | `bool` | — |
| DropdownViewModel | Id | `string` | — |
| DropdownViewModel | Name | `string` | — |
| DropdownViewModel | Label | `string` | — |
| DropdownViewModel | Placeholder | `string` | — |
| DropdownViewModel | SelectedValue | `string` | — |
| DropdownViewModel | Required | `bool` | — |
| DropdownViewModel | Searchable | `bool` | — |
| DropdownViewModel | AutoSubmit | `bool` | — |
| DropdownViewModel | Size | `string` | — |
| DropdownViewModel | Icon | `string` | — |
| DropdownViewModel | Class | `string` | — |
| DropdownViewModel | HelpText | `string` | — |
| DropdownViewModel | AlpineModel | `string` | — |
| DropdownViewModel | Items | `List<DropdownItemViewModel>` | — |

