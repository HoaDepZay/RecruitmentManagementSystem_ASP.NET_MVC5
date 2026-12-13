# I. Trạng thái và vấn đề còn lại

Ngày snapshot 2026-12-05. “Đã triển khai” trong tài liệu này nghĩa là có đường đi source/UI; chỉ build được xác minh bằng thực thi trong đợt bàn giao. Không đồng nghĩa mọi tính năng đã nghiệm thu.

## Phân loại chức năng

| Trạng thái | Nội dung / bằng chứng |
| --- | --- |
| Đã triển khai trong source | Public job/company/home; auth cookie/JWT/Google và OTP; Candidate profile/CV/apply/save/history/invitation; Employer jobs/applications/member/company/follower/calendar; Admin company/user/job/report controllers; reviews/alerts/follow/expectations; MinIO/SMTP/SignalR/hosted jobs |
| Đang hoàn thiện / chưa commit | Source có sẵn trước bàn giao: member leave/account normalization, Candidate+Employer claims, membership cookie validation, portal links, company completion, Google config. Có báo cáo build lịch sử và build audit, chưa regression-test |
| Chưa triển khai đầy đủ | Bootstrap schema tái lập; automated test/CI; API/OpenAPI toàn hệ thống; appointment table/RSVP; màn hình tìm Candidate công khai tổng quát chưa nối `GetPublicCandidatesAsync`; moderation review có endpoint nhưng chưa thấy dashboard riêng |
| Stub còn lại | `Helpers/EmailHelper.cs` trả true không gửi; `MinioHelper.cs` trả URL mô phỏng. DI thực tế dùng EmailService/MinioStorageService, không coi stub là tích hợp hoạt động |
| Đã thử thất bại trong lịch sử | Build/restore 0-error failure, output lock, app web timeout, thiếu HTTPS dev cert, Google missing config/redirect mismatch, push main bị branch protection; xem decision log |
| Đã làm rồi gỡ theo người dùng | Global loading spinner → skeleton → yêu cầu bỏ hiệu ứng |
| Đề xuất chưa được chấp thuận/cài | Hook checkpoint, chuyển/rotation secret, chuẩn hóa lịch phỏng vấn/schema/auth, refactor query/transactions. Không tự làm các phần này trong bàn giao |

## Lỗi và khoảng trống có dẫn chứng

| ID | Phát hiện | Mức xác minh / tác động |
| --- | --- | --- |
| BUG-01 | `UnitOfWork.JobReports` khai báo nhưng constructor không gán | Xác nhận source; controller Report/JobReport dereference sẽ gặp null với implementation hiện tại; chưa gọi runtime |
| BUG-02 | `RegisterAsync` chấp nhận normalized Role ADMIN; public Auth API nhận RegisterDto | Xác nhận đường code; cần giới hạn self-registration role và kiểm thử quyền, chưa chạy khai thác |
| BUG-03 | Employer OTP verification gọi approval guard khi company PENDING | Xác nhận nhánh source đối nghịch luồng docs; có thể không xác thực được trước duyệt; cần regression case |
| BUG-04 | `NotificationHub` có method gửi user/broadcast thiếu auth/permission guard | Xác nhận source và MapHub không RequireAuthorization; cần đánh giá trước expose, chưa gửi message thử |
| BUG-05 | CSRF không nhất quán | Nhiều mutating action như Auth, Candidate/Profile, Notification, alert toggles, review Hide/Show thiếu attribute; không có global AutoValidate được thấy. Auth scheme/headers cần test cụ thể |
| BUG-06 | API `[Authorize]` dùng default cookie, không chọn Bearer scheme | Xác nhận cấu hình; client JWT-only có thể không auth như tài liệu cũ mô tả |
| BUG-07 | 24 CREATE TABLE không khớp 25 entity; thiếu columns; Jobs CHECK thiếu BLOCKED | Xác nhận file; bootstrap từ db.sql nguyên trạng có thể fail query/update; DB thực tế chưa introspect |
| BUG-08 | CV Delete xóa MinIO object trước soft-delete, không kiểm tra Application tham chiếu | Xác nhận source; hồ sơ đã nộp có thể mất nội dung CV; cần thống nhất retention |
| BUG-09 | Cookie validator cập nhật quyền theo request, nhưng JWT không refresh CompanyRole sau đổi role | Cần kiểm thử các action dùng claim so với membership; không khẳng định toàn hệ thống bị bypass |
| BUG-10 | Các `catch` mail rỗng nhưng thông báo kết quả vẫn nói đã gửi | Xác nhận source, đặc biệt UpdateApplicationStatus; kết quả email chưa đo |
| BUG-11 | Production exception handler `/Home/Error` không có action | Xác nhận source; cần thử error path trong môi trường test |
| BUG-12 | `NotifyFollowersAsync` có implementation nhưng không thấy caller; `GetPublicCandidatesAsync` chưa được controller gọi | Xác nhận tìm tham chiếu toàn Web/BLL; notification follower và public search là phần nối chưa hoàn chỉnh |

Ngoài ra: GetAll tải nguyên bảng và lặp query/N+1; nhiều commits một use case; không có outbox/durable jobs/distributed lock; status strings/DateTime.Now-UtcNow pha trộn; config tracked có giá trị nhạy cảm/JWT fallback cố định; refresh token/OTP lưu raw; giới hạn request/logging chưa chuẩn hóa. Đây là quan sát để lên việc riêng, không có thay đổi hardening nào đã được thực hiện.

## Kết quả kiểm tra đợt bàn giao

- Build Web+Core+DAL+BLL cô lập `--no-restore -m:1 -p:UseAppHost=false`: **0 lỗi, 0 cảnh báo** bằng SDK 10.0.400/target net8.0.
- Lần đầu build trả failure không chẩn đoán; lần sau có compiler-server timeout/access denied nhưng fallback compile thành công. Không gán nguyên nhân lỗi đầu là DLL lock từ lịch sử.
- Không restart app, không chạy seed, không gọi SMTP/Google/MinIO/DB hoặc gửi SignalR message. Không có kết quả E2E mới.
- Skill checkpoint đã cài, kiểm tra cấu trúc cơ bản/hash; validator chính thức thiếu PyYAML. Catalog phiên này đã nhận skill; chưa thử chạy hành vi trong chat mới.

## Công việc tiếp theo được đề xuất

Trước tiên xác nhận DB/schema và môi trường test. Sau đó xử lý BUG-01..07 theo mức tác động quyền truy cập/đăng ký/schema, kiểm thử membership và CV retention/ATS. Tiếp theo nối follower notifications/public candidate search nếu còn trong scope sản phẩm, chuẩn hóa error/email delivery, rồi thêm kiểm thử tự động phù hợp. Thứ tự này là đề xuất bàn giao, chưa phải backlog đã được người dùng phê duyệt.
