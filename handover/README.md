# Tiếp nhận dự án

Bộ tài liệu bàn giao đã tạo ngày 2026-12-05; các phần chưa kiểm chứng được đánh dấu. Bắt đầu từ [QUICK_START](QUICK_START.md), [SESSION_STATE](SESSION_STATE.md) và [chỉ mục A–J](../Docs/handover/README.md).

| File | Dùng khi |
| --- | --- |
| [SESSION_STATE](SESSION_STATE.md) | Xác định việc hiện tại và bước tiếp theo |
| [WORK_LOG](WORK_LOG.md) | Xem mốc gần nhất |
| [OPEN_QUESTIONS](OPEN_QUESTIONS.md) | Tra mâu thuẫn và thông tin chưa xác nhận |
| [VERIFICATION](VERIFICATION.md) | Đánh giá bằng chứng và giới hạn |
| [SOURCE_INVENTORY](SOURCE_INVENTORY.md) | Tra cấu trúc baseline |
| [Skill nguồn](skills/context-checkpoint/SKILL.md) | Chuyển quy trình sang agent/máy khác |

Skill đã cài ở `.agents/skills/context-checkpoint/SKILL.md` và xuất hiện trong catalog phiên này. [Quy trình checkpoint](../Docs/handover/CONTEXT_CONTINUITY.md) yêu cầu lưu sau mỗi yêu cầu và giữa tác vụ dài. Hook chưa cài; skill không bảo đảm có lượt tóm tắt mới sau khi hết quota.

Không có source sản phẩm hoặc tài liệu cũ nào được sửa. Chưa commit/push, chưa chạy seed hoặc dịch vụ ngoài. Không coi bộ tài liệu là chứng nhận nghiệm thu hệ thống.
