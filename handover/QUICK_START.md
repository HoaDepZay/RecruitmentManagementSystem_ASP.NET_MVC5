# Hướng dẫn ngắn cho AI mới

1. Đọc `AGENTS.md`, `handover/SESSION_STATE.md`, các mục log gần nhất và `Docs/handover/README.md`. Chỉ nạp phụ lục liên quan nhiệm vụ.
2. Kiểm tra `git status --short` và diff. Đã có thay đổi chưa commit từ trước; không reset/clean hoặc ghi đè. HEAD d1a4e9a không chứa tất cả source hiện tại.
3. Hiểu lõi: .NET8 ASP.NET Core MVC, Core/DAL/BLL/Web; EF6 không phải EF Core, cookie website + auth API, SQL/MinIO/SMTP và hosted jobs.
4. Đọc `09_CURRENT_STATUS.md`. Ưu tiên xác nhận schema/test environment; không chạy app/seed trên DB chưa xác định. JobReports, self-registration ADMIN, Employer OTP, hub auth, CSRF/Bearer và schema là các phát hiện cần nhiệm vụ sửa riêng.
5. Cần chạy: theo `RUNBOOK.md` và skill aspnetcore-run-rebuild. Build audit đạt nhưng không thay output IDE và không chứng minh môi trường đang chạy.
6. Dùng skill context-checkpoint; cập nhật state/log sau mỗi yêu cầu và tại mốc dài. Không đợi lượt cuối để tổng kết.

Prompt khởi đầu:

```text
Tiếp nhận workspace theo AGENTS.md và handover/SESSION_STATE.md.
Đọc Docs/handover/README.md, kiểm tra git status rồi làm yêu cầu mới của tôi.
Phân biệt source, kiểm chứng runtime và đề xuất chưa duyệt.
Dùng skill context-checkpoint để lưu ngữ cảnh trong quá trình làm việc.
```

Không suy ra quyền push/merge, đổi secret storage hoặc chạy schema từ một lần thao tác trong lịch sử. Nếu thiếu dữ liệu, đối chiếu `OPEN_QUESTIONS.md` và hỏi đúng phần cần cho nhiệm vụ.
