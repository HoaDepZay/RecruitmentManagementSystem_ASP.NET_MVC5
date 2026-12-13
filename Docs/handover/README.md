# Bộ tài liệu bàn giao RMS / NexusTalent

Lập ngày 2026-12-05, Asia/Bangkok. Snapshot local HEAD `d1a4e9a` **và các thay đổi có sẵn chưa commit**. Đối chiếu tĩnh source/Git/hội thoại; build cô lập đạt. Không phải chứng nhận toàn bộ chức năng hoặc production hoạt động.

| Mục | Tài liệu |
| --- | --- |
| A | [Tổng quan](01_PROJECT_OVERVIEW.md) |
| B | [Nghiệp vụ, quyền, ngoại lệ](02_BUSINESS_CONTEXT.md) |
| C | [Stack, phiên bản, cấu hình, hạ tầng](03_TECHNOLOGY_STACK.md) |
| D | [Kiến trúc và data flow](04_SYSTEM_ARCHITECTURE.md) |
| E | [Dữ liệu và khác biệt schema](05_DATABASE_DESIGN.md) |
| F | [API và request/response](06_API_DOCUMENTATION.md) |
| G | [Quy ước code](07_CODING_STANDARDS.md) |
| H | [Quy trình phát triển/kiểm thử/Git](08_DEVELOPMENT_RULES.md) |
| I | [Trạng thái và lỗi](09_CURRENT_STATUS.md) |
| J | [Quyết định và thử nghiệm thất bại](10_TECHNICAL_DECISIONS.md) |

Phụ lục: [119 action / 28 controller](API_ENDPOINTS.md), [25 entity và DDL gốc](DATABASE_SCHEMA.md), [DTO/ViewModel contracts](DTO_CONTRACTS.md), [runbook](RUNBOOK.md), [lưu ngữ cảnh](CONTEXT_CONTINUITY.md).

Tiếp nhận: [bằng chứng/phạm vi](../../handover/VERIFICATION.md), [kiểm kê 442 file](../../handover/SOURCE_INVENTORY.md), [câu hỏi còn mở](../../handover/OPEN_QUESTIONS.md), [hướng dẫn ngắn](../../handover/QUICK_START.md), [checkpoint](../../handover/SESSION_STATE.md), [nhật ký](../../handover/WORK_LOG.md).

Giữ tên `Docs/` có sẵn; trên Windows, `docs/` là cùng thư mục. Tài liệu cũ được giữ nguyên; mâu thuẫn MVC5/.NET8, role, approval, schema vẫn được ghi rõ.

## Kiểm tra bổ sung sau bàn giao

[Audit nghiệp vụ Admin 2026-12-05](../reviews/admin-2026-12-05/REPORT.md): 80 ca action/service/Razor bằng dữ liệu giả, 4 kiểm tra cú pháp JS; có báo cáo lỗi, ma trận UC-A01..22 và harness chạy lại. Chưa sửa source sản phẩm hoặc kiểm thử dữ liệu thật.
