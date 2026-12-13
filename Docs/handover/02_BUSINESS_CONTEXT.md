# B. Nghiệp vụ và ràng buộc

Nguồn chính: các service trong `RMS.BLL/Services`, controller của các Area, `Docs/LogicBusiness.md`, các tài liệu luồng nghiệp vụ hiện hữu và chat `Rebuild dự án`. Bảng dưới mô tả hành vi source, không phải chứng nhận runtime. Mâu thuẫn được giữ ở [OPEN_QUESTIONS](../../handover/OPEN_QUESTIONS.md).

## Tài khoản và doanh nghiệp

- `Users.Role`: `CANDIDATE`, `EMPLOYER`, `ADMIN`. `ADMIN` hệ thống khác với `CompanyRole=ADMIN` của một công ty.
- `Company_Members.CompanyRole`: `ADMIN`, `HR_MANAGER`, `HR_STAFF`. Nghiệp vụ chỉ cho một công ty mỗi tài khoản, trong khi PK DB là `(CompanyId, UserId)` và không có UNIQUE UserId trong DDL gốc. Nhiều nơi dùng membership đầu tiên.
- Candidate được mời giữ role gốc và hồ sơ ứng viên, nhận thêm quyền Employer theo membership khi công ty được duyệt; vẫn quản lý CV/ứng tuyển. Đây là phương án mới thay phương án chuyển role từng xuất hiện trong chat.
- Không cho mời tài khoản Admin hệ thống hoặc tài khoản gốc Employer đại diện doanh nghiệp khác. Email đã ở công ty khác bị từ chối; cùng công ty báo trùng. Email mới được tạo User Employer, profile hiển thị và membership; gửi thông tin đăng nhập tạm qua email.
- Admin công ty mời/đổi quyền/gỡ thành viên. HR Manager chỉ mời HR Staff. Mọi thành viên được tự rời, nhưng Admin cuối cùng không được tự rời/tự hạ quyền. Khi mất membership cuối, chuyển về Candidate, giữ/khôi phục profile và thu hồi refresh token.
- Cookie validator kiểm tra lại membership/User/company theo request; JWT validator có kiểm tra Employer membership nhưng không đồng bộ lại mọi claim quyền nội bộ. Cần kiểm thử thu hồi/quyền đổi thực tế.

## Luồng đăng ký và đăng nhập

`RegisterAsync` tạo User chưa xác thực/INACTIVE; Candidate có profile, Employer có company PENDING và membership ADMIN; tạo OTP VERIFY_EMAIL 10 phút, gửi email. Login kiểm tra email đã xác thực, User ACTIVE và approval với tài khoản gốc Employer. Company PENDING/REJECTED/BLOCKED bị chặn.

**Mâu thuẫn cần xử lý sau:** `VerifyRegisterOtpAsync` gọi approval guard trước khi đánh dấu email verified, trong khi company mới PENDING. `Approve` kích hoạt User nhưng không tự đặt email verified. Quy trình “OTP trước, duyệt sau” trong tài liệu có thể bị chặn; chưa chạy tái hiện.

Google tạo Candidate khi email mới; email có sẵn được gắn luồng đăng nhập theo email. Admin không được Google login; tài khoản bị khóa/xóa bị chặn; tài khoản INACTIVE có thể được kích hoạt khi Google xác thực email. Chưa xác minh Google Console hiện tại.

## Tin tuyển dụng và đơn ứng tuyển

| Quy tắc | Source hiện tại |
| --- | --- |
| Đăng/sửa/đóng/mở tin | Company APPROVED; ADMIN hoặc HR_MANAGER; kiểm tra membership ở BLL |
| Xóa tin | ADMIN công ty; soft delete |
| Đăng mới | Gán PUBLISHED trực tiếp; không có bước job PENDING_APPROVAL trong service |
| Deadline | Đăng mới không trước hôm nay; tin quá hạn được hiển thị effective EXPIRED và tác vụ nền cập nhật |
| Trạng thái job | DDL: PUBLISHED/CLOSED/EXPIRED; admin code còn ghi BLOCKED — khác biệt cần xác nhận DB |
| Ứng tuyển | Có Candidate profile, job tồn tại/công khai/còn hạn, không trùng job-candidate |
| Chọn CV | CV được chọn phải thuộc ứng viên và chưa xóa; nếu không hợp lệ dùng CV mặc định/mới nhất; thiếu CV thì từ chối |
| Tiếp nhận | Tạo Application PENDING và history; gửi thông báo công ty và email xác nhận |
| Xem hồ sơ | Lần đầu PENDING chuyển VIEWED, kể cả qua GET xem chi tiết |
| Chuyển trạng thái | Service cho VIEWED/INTERVIEW/REJECTED; chưa có trạng thái hired/accepted và chưa khóa chặt ma trận chuyển trạng thái cũ-mới |
| Mời phỏng vấn | Time/type/location/note được ghép vào history.Note/EmployerNote; email tùy SendEmail |

Nhiều thao tác commit DB trước khi gửi mail; một số nơi nuốt lỗi gửi mail và vẫn báo thành công. Không dùng thông báo “đã gửi” làm bằng chứng email tới hộp thư.

## Thư mời, lịch, follower

Thư mời Candidate lấy history INTERVIEW mới nhất, kiểm tra sở hữu Application. Lịch Employer lấy các Application đang INTERVIEW của đúng công ty, parse chuỗi thư mời bằng `InterviewInvitationParser` và định dạng thời gian hỗ trợ. Sự kiện không parse được được đưa vào danh sách chưa có lịch hợp lệ. Không có bảng appointment riêng, chưa có RSVP/reschedule chuẩn hóa.

Người dùng đã yêu cầu follower hiển thị dạng list, mở `/Candidate/Profile/{candidateId}`, chỉ đọc và chỉ hiện CV mặc định. `FollowersController` thuộc Employer Area khai báo route này, kiểm tra ứng viên thực sự follow đúng công ty. Nó trả email/phone, không yêu cầu `IsPublicProfile=true`: khác với đặc tả public profile tổng quát cần xác nhận về privacy.

## Chức năng hướng ứng viên

- CV upload `.pdf/.doc/.docx`, tối đa 10 MB; lưu object MinIO, DB giữ object key; CV đầu tiên mặc định, đổi mặc định xóa cờ các CV khác của cùng ứng viên. CV bị xóa mềm; kiểm tra tác động đơn đã nộp trước khi thay đổi quy tắc lưu trữ.
- Hồ sơ Candidate có tiến độ trọng số: họ tên+phone 15, headline 10, avatar 10, salary 15, địa điểm+ngành+job type 15, summary 10, skills 10, CV 15. Company completion khác: 10 trường, mỗi trường 10%; không phải xác minh tính hợp lệ của trường.
- Job alerts: tối đa 5 active; tên bắt buộc và ít nhất một điều kiện. Các nhóm điều kiện kết hợp AND; keyword tách dấu phẩy/chấm phẩy, khớp bất kỳ token trong title/description; salary dùng khoảng giao nhau, job lương thỏa thuận không khớp alert có salary.
- Alert có màn hình matches, tạo notification khi job mới và email tổng hợp theo lịch. Không có bằng chứng cơ chế khóa phân tán hoặc exactly-once; nhiều alert có thể tạo nhiều thông báo cùng job.
- Review: phải từng ứng tuyển vào company, tối đa một review/candidate-company, rating 1–5, VISIBLE/HIDDEN; review ẩn không được tính điểm công khai. Có endpoint admin Hide/Show, chưa thấy dashboard moderation review riêng.
- Follow là toggle, PK candidate-company, không giới hạn số company theo tài liệu. Hàm `NotifyFollowersAsync` tồn tại; cần kiểm tra wiring luồng đăng job vì `JobService` hiện không gọi trực tiếp service follow.
- Career expectations: một record/candidate, salary min không vượt max tại service; FULL_TIME/PART_TIME/REMOTE/ANY. Profile controller còn tự upsert nên không mặc định mọi validation BLL áp dụng tại form.

## Giới hạn nghiệp vụ chưa xác nhận

Chưa xác nhận thời gian lưu dữ liệu/CV, timezone production, nghĩa vụ pháp lý, SLA email, hạn mức upload toàn tài khoản, hay quy tắc apply vào công ty mình đang làm. Không tự thêm các quy tắc này vào code từ tài liệu bàn giao.
