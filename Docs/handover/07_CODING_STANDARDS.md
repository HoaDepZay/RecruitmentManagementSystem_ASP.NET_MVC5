# G. Quy ước code: chỉ dẫn và thực tế

Nguồn quy định hiện hữu: `.agents/skills/project-architecture`, `ux-ui-mastery`, `aspnetcore-ui-standard`; yêu cầu trong chat là clean code, tìm và tái sử dụng hàm/component trước khi thêm mới. Không có .editorconfig/analyzer policy riêng được thấy; không suy ra style toàn đội đã phê duyệt ngoài các file này.

## Tổ chức và tên

C# dùng namespace RMS.{tầng}, PascalCase class/property/method, interface tiền tố I, field `_camelCase`, DTO/view model dạng class; một số hậu tố DTO/Dto chưa thống nhất. Trạng thái là string uppercase, `Core/Enums` chưa có triển khai. Không tự rename hàng loạt cho đồng nhất khi chỉ sửa tính năng nhỏ.

Controller/view của Area đặt trong đúng `RMS.Web/Areas/{Candidate|Employer|Admin}`; public ở root Web. ViewComponent ở `ViewComponents/{Name}ViewComponent.cs`, view `Views/Shared/Components/{Name}/Default.cshtml`. Kiểm tra component/service/DTO đang có trước khi thêm. Có trùng tên CandidateProfileViewModel ở root và Candidate Area; dùng namespace/alias rõ ràng.

## Controller/service/repository

Quy định hướng tới controller nhận/bind/validate, gọi BLL, trả View/JSON; nghiệp vụ ở service, DB ở DAL/Core contracts. Source vẫn có nghiệp vụ trực tiếp ở controller/layout và BLL reference DAL; đây là nợ kỹ thuật hiện hữu, không phải giấy phép thêm logic ở mọi nơi hoặc tự refactor rộng.

Kiểm tra authentication, membership và ownership tại server; CompanyId lấy từ bối cảnh đã xác minh, không tin input. Mọi query/update theo tenant phải giới hạn đúng company; ẩn nút không thay phân quyền. Dùng DTO/ViewModel cho input và view khi thêm mới; code cũ còn dùng entity trực tiếp.

`GetAll` trả snapshot ToList; dùng `Find` hoặc thiết kế query phù hợp khi sửa bài toán hiệu năng. Không tuyên bố sửa hiệu năng chỉ bằng thêm `.Where` sau GetAll. Giữ thay đổi schema và nghiệp vụ trong cùng phạm vi được yêu cầu.

## Frontend

Skill UI ưu tiên Tailwind, Tag Helpers, ViewComponents, Alpine/HTMX; hạn chế inline CSS và không dùng jQuery DOM mới. Có rule không dùng `Html.Partial`/`RenderPartial`, trong khi source dùng thẻ `<partial>` cho các tiện ích dùng chung. Không tự xóa partial chỉ để tuân wording của tài liệu cũ; ưu tiên tái sử dụng đúng thành phần hiện hữu.

Montserrat, rounded cards/modals, hover/focus, label và validation/error/empty states rõ ràng, responsive. **Màu:** skill nói primary blue #2563eb; portal dùng blue, public dùng green #00b14f. Đây là khác biệt cần giữ hoặc hỏi rõ khi làm redesign, không thay cả site theo một mã màu từ bàn giao.

**Loading:** skill UX đề nghị spinner/disabled; người dùng trong chat đã yêu cầu thêm global loading, đổi skeleton rồi **bỏ hiệu ứng đó**. Không tái cài global overlay/skeleton như yêu cầu còn hiệu lực. Loading cục bộ theo thao tác cần đánh giá theo nhiệm vụ mới; chưa suy ra người dùng cấm mọi disabled/loading state.

## Validation, lỗi, logging, comment

DataAnnotations có ở CreateJobDto/ApplyJobDto và một số view model, nhưng Auth DTO và Candidate profile view model thiếu nhiều annotation. Cần ModelState và nghiệp vụ BLL tại đường gọi thực tế; không mặc định browser đã validate chỉ vì DTO khác có `[Required]`. File `_ValidationScriptsPartial` được skill nhắc nhưng chưa có trong baseline.

Response hiện hỗn hợp ServiceResultDto, AuthResultDto, JSON anonymous, TempData/ViewBag. Khi thêm/sửa phải tương thích client call site, không đổi envelope âm thầm. Không nuốt exception mới nếu cần biết lỗi; logging ASP.NET Core ILogger đã có ở background service, còn nhiều nơi Console/catch rỗng. Chưa có Serilog/NLog hay policy trace-id tập trung.

Comment hiện pha Việt/Anh và có comment cũ lỗi encoding; chú thích lý do/quy tắc khó thấy, không coi comment là bằng chứng hành vi nếu code trái ngược. Không ghi secrets/PII vào log/comment/checkpoint.

## Pattern cần tránh khi tiếp tục

Không tạo component/fn trùng, không lẫn Area/tenant, không thay toàn bộ style hoặc auth ngoài phạm vi, không chuyển sang EF Core/MVC5 theo tài liệu cũ, không coi async suffix là query async, không dựa vào compile để chứng minh external integration. Đây là hướng dẫn bàn giao mới dựa trên yêu cầu/quy định và hạn chế quan sát được; không gán chúng thành quyết định lịch sử chưa có nguồn.
