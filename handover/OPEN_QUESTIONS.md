# Điểm cần xác nhận

Ngày lập: 2026-12-05, Asia/Bangkok. Danh sách ban đầu, chưa phải toàn bộ kết quả kiểm tra.

| Nội dung | Bằng chứng | Chưa xác minh |
| --- | --- | --- |
| Framework | `Docs/ArchitectureTechnical.md` ghi MVC 5/.NET Framework; source hiện target .NET 8/ASP.NET Core | Lý do chính thức đổi thiết kế |
| Membership | Hội thoại có phương án cũ đổi Candidate sang Employer; lượt sau và source hiện giữ Candidate, cấp Employer theo membership | Kiểm thử quyền kép, rời công ty, thu hồi phiên/token |
| Database | `db.sql` có 24 CREATE TABLE; context có thêm JobReports | Schema đang chạy và trình tự tạo DB đầy đủ |
| Google OAuth | Có source và lịch sử redirect mismatch; profile HTTPS dùng 50992 | Cấu hình Console và login hiện tại |
| Hạ tầng | Có SQL, SMTP, MinIO, hosted services | Kết nối thực tế và deployment production |
| Git | Hội thoại từng yêu cầu duyệt PR rồi cho thử push main một lần | Branch protection hiện tại; không suy ra quyền push lâu dài |
| Checkpoint hook | Đã soạn skill và chỉ dẫn | Hook chưa cài; discovery trong chat mới chưa thử |

## Mâu thuẫn bổ sung đã đối chiếu

- Company profile: ma trận cũ ghi chỉ ADMIN sửa; controller hiện chặn HR_STAFF, cho HR_MANAGER và ADMIN. Chưa có yêu cầu rõ cuối cùng về HR_MANAGER sửa thông tin pháp lý.
- Public profile docs cho xem không đăng nhập và không lộ email/phone; source có follower route yêu cầu Employer, follow đúng company, trả email/phone dù IsPublicProfile=false. Đây là use case khác nhưng chính sách privacy chưa được xác nhận rõ.
- Tên JobApproval gợi bước duyệt trước đăng, nhưng service đăng PUBLISHED trực tiếp; controller Admin quản lý đóng/khóa/mở, không có queue duyệt tin mới.
- User.Role đơn, DB PK membership vẫn cho nhiều công ty, nhiều caller FirstOrDefault; service mời chỉ cho một công ty. Cần xác nhận dữ liệu cũ và constraint mong muốn trước migration.
- Hồ sơ lưu lịch phỏng vấn trong Note text, chưa có cột thời gian chuẩn. Không mặc định parser hỗ trợ mọi dữ liệu lịch sử/timezone.
- Skill UX blue primary và spinner khác public green và yêu cầu đã bỏ global loading. Không tự khôi phục global overlay.
- Tài liệu auth thiết kế bearer/silent refresh/reuse detection; source website dùng cookie, API không chọn Bearer scheme cho protected actions, refresh chưa có token-family reuse detection đầy đủ.

## Cần nhà phát triển xác nhận để làm tiếp

1. DB test nào được dùng, schema export/SQL Server version và script cập nhật nào đang áp dụng? `db.sql` chưa đủ cho entity hiện tại.
2. Role đăng ký công khai chỉ Candidate/Employer có phải yêu cầu chính thức? Cần xử lý nhánh nhận ADMIN trong public registration trước khi public deploy.
3. Thứ tự Employer OTP → Admin approve mong muốn, quyền HR_MANAGER sửa pháp lý và privacy follower có cần sửa theo docs cũ hay theo UI hiện tại?
4. CV đã nộp phải giữ bao lâu khi ứng viên xóa CV? Lịch phỏng vấn/timezone cần chuẩn hóa hay tiếp tục đọc Note?
5. Google Console, SMTP, MinIO và production host hiện do ai quản lý; đã có test accounts/dịch vụ sandbox chưa? Không gửi credentials vào tài liệu.
6. Quy tắc PR/review/branch protection hiện hành là gì? Lần cho push main trước không đủ suy ra quyền bypass về sau.
7. Có muốn cài hook checkpoint riêng sau khi xác minh client hay chỉ dùng AGENTS+skill? Hiện catalog phiên này đã nhận skill, chưa có hook.

Chi tiết phát hiện có source ở [09_CURRENT_STATUS](../Docs/handover/09_CURRENT_STATUS.md). Không sửa lỗi hoặc đổi hành vi chỉ để đóng câu hỏi trong đợt bàn giao.

## Bằng chứng bổ sung từ recheck Admin

Audit mới đã tái hiện bằng action/service thật và repository/email giả: đăng ký lấy role ADMIN, JobReports null, Employer đảo khóa tin, company block không chặn public/apply, VerifyEmail/Approve mở khóa user, refresh token tồn tại sau ban/unban và Employer OTP bị approval guard. Render Razor xác nhận thiếu license UI; compile handler JS xác nhận lỗi tên newline. Xem [báo cáo và mã ca](../Docs/reviews/admin-2026-12-05/REPORT.md).

Các phát hiện trên đã vượt mức chỉ nghi ngờ từ đọc code, nhưng vẫn chưa phải E2E HTTP/SQL. Những FAIL dựa trên docs (notification duyệt, INACTIVE khi reject, bắt buộc lý do) được tách riêng để chốt nghiệp vụ, không tự sửa theo giả định.
