# Lưu ngữ cảnh khi chuyển AI agent

Ngày lập: 2026-12-05, Asia/Bangkok. Đây là quy trình agent do người dùng yêu cầu, không phải chức năng của website tuyển dụng.

## Quy trình áp dụng

`AGENTS.md` yêu cầu lưu sau mỗi yêu cầu trong chat; công việc dài phải lưu thêm tại các mốc có kết quả. Không đợi agent cũ hết quota mới xin tóm tắt. Skill nguồn ở `handover/skills/context-checkpoint/SKILL.md`; vị trí để Codex khám phá trong repository là `.agents/skills/context-checkpoint/SKILL.md` khi cài thành công.

| File | Trách nhiệm |
| --- | --- |
| `handover/SESSION_STATE.md` | Trạng thái mới nhất; thay nội dung đã cũ |
| `handover/WORK_LOG.md` | Nhật ký ngắn gồm yêu cầu, kết quả, quyết định, kiểm tra, bước tiếp theo |
| `handover/OPEN_QUESTIONS.md` | Mâu thuẫn và thông tin chưa xác nhận |
| `Docs/handover/` | Kiến thức kỹ thuật ổn định, cập nhật theo thay đổi |

Mỗi checkpoint ghi mục tiêu, ràng buộc đã xác nhận, kết quả có dẫn chứng, việc dang dở, file liên quan, kiểm tra thực tế, kết quả chưa rõ và bước tiếp theo. Giữ state khoảng 100–150 dòng hoặc ít hơn nếu có thể. Không chép từng lệnh terminal hay toàn bộ hội thoại; không ghi secrets. Ý định chạy lệnh không chứng minh lệnh đã hoàn thành.

## Khi mở agent mới

Mở cùng workspace rồi gửi:

```text
Đọc AGENTS.md và handover/SESSION_STATE.md, đối chiếu git status cùng các file
liên quan rồi tiếp tục công việc dang dở. Đọc skill context-checkpoint trong
.agents/skills/ hoặc bản nguồn handover/skills/; lưu checkpoint trong lúc làm.
```

Nếu chuyển máy, cần mang theo các file chưa commit hoặc dùng bản Git đã được duyệt. Với agent khác Codex, cần kiểm tra nó có đọc `AGENTS.md` và hỗ trợ skill hay không; có thể chỉ rõ đường dẫn trong prompt.

## Hai mức tự động hóa

- **Chỉ dẫn + skill:** đã soạn và cài để agent tự lưu trong quá trình làm. Catalog phiên này đã nhận diện `context-checkpoint`; chưa kiểm thử hành vi tự cập nhật đều đặn trong một chat mới.
- **Lifecycle hook:** chưa cài. Có thể bổ sung ghi metadata sự kiện, thời điểm và Git khi client hỗ trợ. Cần xác minh schema và chạy thử trên client thực tế; script ghi metadata không tự hiểu quyết định nghiệp vụ.

Không có skill nào bảo đảm tạo được bản tóm tắt mới sau khi model hết quota, mất quyền gọi hoặc tiến trình bị tắt cứng. Lưu giữa chừng giảm phần ngữ cảnh có thể mất. Công việc sau lần lưu cuối vẫn có thể phải dựng lại từ diff/log; sự kiện kết thúc cũng có thể không chạy khi crash.

## Tài liệu tham chiếu

Đã đọc manual Codex chính thức trong đợt này: `AGENTS.md` cho chỉ dẫn bền vững, skill cho quy trình dùng lại, hook cho thao tác theo vòng đời. Chưa kiểm thử hỗ trợ hook trên client cụ thể.

- [AGENTS.md](https://learn.chatgpt.com/docs/agent-configuration/agents-md)
- [Build skills](https://learn.chatgpt.com/docs/build-skills)
- [Hooks](https://learn.chatgpt.com/docs/hooks)

Không có hook, automation định kỳ hay cấu hình toàn cục nào được cài.
