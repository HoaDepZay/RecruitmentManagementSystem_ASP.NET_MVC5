# A. Tổng quan dự án

Snapshot: 2026-12-05, Asia/Bangkok; local branch `main`, HEAD ban đầu `d1a4e9a`, kèm thay đổi chưa commit. Đây là bàn giao trạng thái workspace, không chỉ HEAD. Mức bằng chứng: source và Git local; chưa chứng nhận production hoặc nghiệm thu người dùng.

## Mục đích và phạm vi

Recruitment Management System (RMS), tên giao diện **NexusTalent**, là website kết nối ứng viên với doanh nghiệp và quản lý quá trình tiếp nhận hồ sơ tuyển dụng. Vấn đề được giải quyết qua chức năng hiện có: tập trung tin việc làm, hồ sơ/CV, đơn ứng tuyển, trạng thái xử lý, thư mời phỏng vấn, xác minh doanh nghiệp và kiểm duyệt vi phạm.

| Nhóm sử dụng | Phạm vi |
| --- | --- |
| Khách | Trang chủ, tìm/xem việc, công ty, đăng ký và đăng nhập |
| Candidate | Hồ sơ, CV, lưu việc, ứng tuyển, lịch sử và thư mời, job alert, theo dõi và đánh giá công ty |
| Employer | Công ty, tin tuyển dụng, hồ sơ ứng viên, thành viên nội bộ, follower, lịch phỏng vấn và thông báo |
| Admin hệ thống | Tổng quan, duyệt/khóa doanh nghiệp, quản lý user/tin/báo cáo |

Không có bằng chứng đã triển khai thanh toán, gói dịch vụ, chat hai chiều hoặc hệ thống AI chấm CV. Không suy từ chữ “thông minh” trong marketing thành chức năng AI.

## Trạng thái

Có một ứng dụng MVC monolith gồm bốn project .NET 8; source có cả UI và nghiệp vụ của các phân hệ. Build cô lập đã đạt 0 lỗi/0 cảnh báo. Có lỗi tĩnh và khác biệt schema/tài liệu được ghi ở [trạng thái chi tiết](09_CURRENT_STATUS.md). Chưa chạy bộ kiểm thử chức năng hoặc xác nhận các dịch vụ ngoài trong đợt này.

Thay đổi có sẵn chưa commit liên quan Auth/membership, tự rời công ty, quyền kép Candidate/Employer, Google config, company profile completion. Không mặc định những thay đổi đó đã phát hành. Xem [baseline và phạm vi kiểm tra](../../handover/VERIFICATION.md).

## Bản đồ đọc

- Điểm khởi động: [Program.cs](../../RMS.Web/Program.cs), [launchSettings.json](../../RMS.Web/Properties/launchSettings.json).
- Bốn tầng: [kiến trúc](04_SYSTEM_ARCHITECTURE.md).
- Nghiệp vụ thực tế và ngoại lệ: [business context](02_BUSINESS_CONTEXT.md).
- Cách chạy: [runbook](RUNBOOK.md).
- Tiếp tục công việc: [checkpoint](../../handover/SESSION_STATE.md).
