# F. Endpoint và hợp đồng giao tiếp

Source hiện có MVC trả HTML/redirect/JSON và một REST-style auth controller. Chưa có OpenAPI/Swagger hoặc versioned API cho toàn bộ nghiệp vụ. [API_ENDPOINTS.md](API_ENDPOINTS.md) thống kê 119 action overload của 28 controller, HTTP method, route, tham số, auth/CSRF khai báo và response kinds. [DTO_CONTRACTS.md](DTO_CONTRACTS.md) ghi property/annotation request-response. Đây là phân tích tĩnh, chưa contract-test HTTP.

## Binding và phiên

MVC bind query/form mặc định; upload là multipart/form-data với IFormFile. Action `[FromBody]` của Auth API nhận JSON. Tên property DTO là PascalCase, JSON mặc định ASP.NET Core thường xuất camelCase; không ghi claim wire format đã đo qua HTTP.

Website dùng cookie authentication; role theo Area. Auth API đăng ký JWT middleware nhưng Program đặt default scheme cookie. Hai action API đổi password dùng `[Authorize]` không chỉ định JwtBearer; cần thử Bearer-only trước khi tích hợp client ngoài. Không có policy chọn scheme tự động được thấy. Refresh token là cookie `refreshToken`, HttpOnly, Secure, SameSite=Lax, 7 ngày; API login còn trả refresh token trong body.

## Auth API `/api/v1/auth`

Tất cả endpoint dưới đây là POST. Trường trong bảng là DTO field, không phải giá trị mẫu thật.

| Đường dẫn | Request | Thành công | Thất bại được code trả |
| --- | --- | --- | --- |
| `register` | RegisterDto: Email, Password, Role, FullName, Phone; Employer thêm CompanyName, TaxCode, Address, Website, BusinessLicenseUrl | 200 message, requireOtp, user | 400 message |
| `verify-register-otp` | VerifyOtpDto: Email, OtpCode | 200 message, user | 400 message |
| `login` | LoginDto: Email, Password | 200 message, accessToken, refreshToken, user; set refresh cookie | 401 message |
| `verify-login-otp` | VerifyOtpDto | 200 accessToken, user; set refresh cookie | 400 message |
| `refresh` | Cookie refreshToken; không lấy token từ JSON | 200 accessToken, user; rotate cookie | 401 nếu thiếu/không hợp lệ |
| `logout` | Cookie refreshToken | 200 message; revoke token và expire cookie | Theo service; không có response lỗi riêng |
| `forgot-password` | ForgotPasswordDto: Email | 200 message | Controller không phân biệt result.Success |
| `reset-password` | ResetPasswordDto: Email, OtpCode, NewPassword | 200 message | 400 message |
| `request-change-password-otp` | Phiên đã auth, lấy UserId từ claim | 200 message | 401 |
| `change-password` | Phiên đã auth; ChangePasswordDto: OldPassword, NewPassword, OtpCode | 200 message | 400/401 |

`AuthResultDto` của BLL có Success, Message, AccessToken, RefreshToken, UserInfo, RequireOtp; controller API không trả nguyên DTO ở mọi action. MVC `/Auth/Login`, `/Auth/Register`, `/Auth/VerifyRegisterOtp`, `/Auth/ForgotPassword`, `/Auth/ResetPassword` có response khác. MVC Logout hiện là GET có side effect.

Login hiện không yêu cầu OTP sau kiểm tra credentials (RequireOtp=false); action verify-login-otp vẫn tồn tại. `VerifyLoginOtpAsync` tìm OTP chưa dùng chưa hết hạn nhưng không lọc OtpType; không mô tả đây là MFA hoàn chỉnh. JWT 15 phút, refresh 7 ngày, rotate mỗi refresh; không có bằng chứng token-family reuse detection đầy đủ như tài liệu thiết kế cũ.

## Các nhóm MVC quan trọng

| Nhóm | Ví dụ và kiểu dữ liệu |
| --- | --- |
| Job public | GET `/Job` với q/categoryId/locationId/levelId/jobType/page; GET Detail; POST Apply(ApplyJobDto), ToggleSave(id), Report(jobId,reason,description,reporterEmail,reporterName) |
| Candidate | Dashboard/AppliedJobs/SavedJobs/FollowedCompanies/InterviewInvitation; Profile Update và UploadAvatar; Resume Upload/SetDefault/Delete/ViewCv/DownloadCv |
| Alerts/review/follow | Root `/JobAlert`, `/CompanyReview`, `/FollowCompany`, có kiểm tra Candidate/ownership trong controller/service; không phải toàn bộ dưới Candidate Area |
| Employer jobs | CreateJobDto/UpdateJobDto; ChangeStatus(jobId,newStatus), Delete(jobId), Candidates(id,status), ApplicationDetail(id), UpdateApplicationStatus(dto,jobId) |
| Employer application | `/Employer/Candidates` alias Index; Detail/CandidateDetail; UpdateStatusFromDetail(dto), QuickUpdateStatus(applicationId,newStatus,note) |
| Members | Invite(InviteMemberDto), UpdateRole(memberUserId,newRole), Remove(memberUserId), Leave() |
| Company | Update multipart cơ bản/social/logoFile/licenseFile; UploadLogo riêng; Index trả Company entity |
| Followers/calendar | `/Employer/Followers`; `/Candidate/Profile/{candidateId:int}` chỉ Employer có follower đúng company; `/Employer/Calendar` trả view model lịch |
| Admin | EmployerRequest approve/reject/block/unblock, JobApproval close/block/reopen, UserManage block/verify-email, JobReport block/dismiss |

MVC JSON thường có `success`, `message`, đôi khi `data`, `url`, `isSaved`. Cùng action có thể redirect hoặc JSON tùy X-Requested-With, ví dụ upload CV/member/moderation. Client phải xử lý auth redirect hoặc HTML error, không chỉ gọi res.json vô điều kiện.

## Media và realtime

`GET /media/{*objectName}` AllowAnonymous: từ chối tên rỗng/`..` (400), chỉ cho prefix logos/avatars/licenses (Forbid), trả file content-type theo extension, cache public 86400 giây; storage lỗi trả 404. CV không nằm trong allowlist này; đường dẫn xem/tải CV của Candidate kiểm tra ownership. Hồ sơ follower/ứng tuyển có thể dùng presigned URL khi cần truy cập CV.

SignalR `/signalr/hubs`: group `user_{id}` và `company_{id}` được join từ UserId/membership khi connect. Server adapter gửi `ReceiveNotification`; payload gồm title/content và tùy call có id/isRead/linkUrl/timeAgo/createdAt. Hub còn có method `SendNotificationToUser(userId,message)` và `BroadcastNotification(message)`, event broadcast là `ReceiveBroadcast`.

Hub hiện không có `[Authorize]` hoặc kiểm tra quyền cho hai method gửi; cần đánh giá trước khi đưa lên public. Không gọi broadcast thử trên môi trường thật trong đợt bàn giao.

## Error handling và tích hợp ngoài

Không có error envelope thống nhất. MVC có ViewBag/TempData/JSON failures với HTTP 200 ở nhiều nơi; API dùng 400/401; cookie access denied AJAX trả 403 JSON, browser redirect. Production handler trỏ `/Home/Error` nhưng không tìm thấy action; status code handler re-execute `/Home/StatusCodeError`.

Google OAuth qua package middleware; SMTP qua MailKit; MinIO qua SDK S3-compatible; không có hợp đồng REST do dự án tự định nghĩa cho ba dịch vụ này. Các URL, account hay trạng thái remote thực tế chưa xác nhận. Không copy Authorization headers, token hoặc credentials vào ví dụ API.
