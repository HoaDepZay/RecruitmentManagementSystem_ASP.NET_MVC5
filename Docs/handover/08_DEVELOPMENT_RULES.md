# H. Quy trình phát triển và kiểm tra

Điểm vào bắt buộc là `AGENTS.md`, checkpoint và tài liệu đúng module. Đọc skill liên quan trước khi sửa Area/Auth, UI hay build/restart. Không cần đọc lại toàn bộ bộ bàn giao cho mỗi thay đổi nhỏ.

## Khi thêm tính năng/sửa lỗi

1. Xác định mục tiêu, acceptance criteria, route/role/tenant bị tác động. Kiểm tra git status/diff để giữ nguyên thay đổi người dùng.
2. Đọc controller → service → repository/entity và call site UI hiện hữu. Kiểm tra docs có đang mô tả thiết kế cũ hay không; ghi mâu thuẫn, không tự hợp thức hóa.
3. Tìm hàm/component/DTO sẵn có để tái sử dụng. Sửa đúng tầng/phạm vi; xác nhận riêng trước khi thay kiến trúc, kiểu role, chính sách dữ liệu hoặc dịch vụ đang dùng.
4. Kiểm tra thích hợp: build C#/Razor; test nghiệp vụ/permission/schema với môi trường test khi chạm logic; UI/browser khi đổi hành vi tương tác. Dùng test có ý nghĩa, không tạo test chỉ lặp lại code cho thay đổi tài liệu.
5. Ghi rõ đã chạy gì, kết quả, side effect và giới hạn. Cập nhật checkpoint trước final và khi hoàn tất mốc dài; không đợi hết token.

## Kiểm thử hiện tại

Có `Docs/TestCases_ToanHeThong.md` là tài liệu case thủ công; không tìm thấy test project/CI trong baseline. `TestDb.cs` ở root là chương trình kiểm tra kết nối rời, không nằm trong project solution và có cấu hình local; không coi đó là suite tự động hoặc chạy nó để tiết lộ connection string.

Build audit đã đạt; chưa chạy chức năng. Quy trình khuyến nghị tiếp theo là xác nhận schema trên DB test rồi smoke-test theo [runbook](RUNBOOK.md), ưu tiên auth/tenant/membership/CV/ATS. Đây là công việc tiếp theo được đề xuất, không phải test đã hoàn thành hoặc backlog đã được duyệt toàn bộ.

## Git và artifact

Nhánh local snapshot main/HEAD d1a4e9a; đã có diff trước bàn giao, xem [verification](../../handover/VERIFICATION.md). Không reset/clean/checkout đè để làm workspace sạch, không gộp source cũ vào commit tài liệu khi chưa kiểm tra. Không tự commit/push/merge.

Hội thoại có yêu cầu review PR trước merge và một lượt cho thử push main sau đổi quyền. Không biến một lần thử thành chính sách bypass nhánh. Branch protection remote hiện tại chưa đọc lại. Quy ước môi trường Codex: nhánh mới `codex/`, PR mới mặc định draft, trừ yêu cầu cụ thể khác. Không tự tạo worktree/PR nếu nhiệm vụ không cần.

Không đưa `bin`, `obj`, output kiểm tra tạm, uploads, ảnh chụp hoặc cấu hình nhạy cảm vào commit. `.gitignore` ignore bin/obj/packages/.vs và XML secrets/connections; appsettings.json vẫn tracked. Đợt này chỉ thêm docs, AGENTS và skill, không đổi ignore hoặc di chuyển credentials.

## Packages và file trọng yếu

Chưa tìm thấy quy trình phê duyệt dependency hay lockfile/pin SDK của đội. Khi cần package mới, ghi lý do, kiểm tra tương thích .NET 8/EF6 và chỉ thêm trong phạm vi nhiệm vụ. Không tự upgrade hàng loạt hoặc chuyển ORM do version nhìn cũ.

Đặc biệt thận trọng với Program.cs (schemes, DI, middleware, routes, seeding), DbSeeder.cs (ghi dữ liệu), AppDbContext/Entities/db.sql/migration (schema), AuthService/cookie validator (claims/thu hồi phiên), config/secrets, shared layouts/components (ảnh hưởng nhiều portal), interview parser (phụ thuộc dữ liệu lịch sử). Không có file nào trong danh sách được tuyên bố “bất biến”; cần đánh giá tác động thay đổi.

## Quy trình chạy lại

Theo `.agents/skills/aspnetcore-run-rebuild/SKILL.md`; dừng đúng process → build output chuẩn → chạy profile đúng → kiểm tra listener/HTTP → reload client. Không kill toàn bộ dotnet, không xóa bin/obj để né khóa. Database không được cập nhật bởi build; startup seed không thay migration.

Đọc [CONTEXT_CONTINUITY.md](CONTEXT_CONTINUITY.md) khi đổi chat/agent. Skill checkpoint đã được catalog nhận diện trong phiên này; khả năng agent tương lai thực hiện đều đặn chưa phải bảo đảm tuyệt đối. Hook chưa được cài.
