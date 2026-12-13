# Hướng dẫn cho AI Coding Agent

- Bắt đầu bằng `handover/SESSION_STATE.md`, `handover/README.md` và `Docs/handover/README.md`; chỉ đọc sâu tài liệu liên quan đến nhiệm vụ.
- Sau mỗi yêu cầu của người dùng, cập nhật `handover/SESSION_STATE.md` trước câu trả lời cuối và thêm một mục ngắn vào `handover/WORK_LOG.md`. Với công việc dài, lưu thêm sau mỗi mốc có kết quả và trước thao tác khó phục hồi. Xem `Docs/handover/CONTEXT_CONTINUITY.md`.
- Đọc `.agents/skills/context-checkpoint/SKILL.md` khi lưu/khôi phục ngữ cảnh; hook tự động chưa được cài.
- Checkpoint phải ghi mục tiêu, yêu cầu đã xác nhận, việc hoàn thành, việc dang dở, file liên quan, kiểm tra thực tế, lỗi/chặn và bước tiếp theo. Ghi rõ thao tác đã thực hiện hay mới dự định; không dựa vào việc còn một lượt để tổng kết.
- Trước khi sửa, kiểm tra `git status` và diff liên quan; giữ nguyên thay đổi có sẵn. Không commit/push, đổi schema hay chạy seed chỉ để khám phá dự án.
- Phân biệt bằng chứng từ source, yêu cầu người dùng, tài liệu cũ và kết quả chạy thực tế. Ghi mâu thuẫn vào `handover/OPEN_QUESTIONS.md`; không biến suy đoán thành quyết định.
- Giữ controller/view đúng Area; nghiệp vụ ở BLL, truy cập dữ liệu ở DAL/Core. Có ngoại lệ trong code hiện hữu; không tự refactor ngoài phạm vi. Xem `Docs/handover/04_SYSTEM_ARCHITECTURE.md` và `Docs/handover/07_CODING_STANDARDS.md`.
- Đọc skill dự án phù hợp trước khi thay đổi Auth/Area, UI hoặc build/restart. Các skill nằm trong `.agents/skills/`.
- Chạy kiểm tra phù hợp và báo đúng mức đã xác minh. Build thành công không đồng nghĩa ứng dụng đã chạy. `DbSeeder.Seed` chạy lúc startup và có thể ghi DB. Xem `Docs/handover/08_DEVELOPMENT_RULES.md` và `Docs/handover/RUNBOOK.md`.
- Không ghi key, mật khẩu, token, connection string có thông tin xác thực vào tài liệu/checkpoint/log. Không đổi cách lưu cấu hình đã được người dùng chọn khi chưa có yêu cầu.
- Quy tắc này áp dụng cho công việc tiếp theo; trong đợt bàn giao hiện tại chỉ thêm tài liệu và file hướng dẫn, không sửa mã sản phẩm.
