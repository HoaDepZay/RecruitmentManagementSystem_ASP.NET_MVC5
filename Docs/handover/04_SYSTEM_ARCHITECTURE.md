# D. Kiến trúc hệ thống

Hệ thống hiện là một ASP.NET Core MVC monolith nhiều project. N-Tier là cấu trúc thực tế và có trong commit `7a2944a`; không suy ra đã thống nhất Clean Architecture hoặc microservices.

```mermaid
flowchart LR
    Browser[Browser: Razor / Alpine / fetch] --> Web[RMS.Web MVC / Areas / Auth API]
    Web --> BLL[RMS.BLL services / DTOs]
    BLL --> Core[RMS.Core contracts / entities]
    Web --> Core
    Web --> DAL[RMS.DAL UnitOfWork / Repository / EF6]
    BLL --> DAL
    DAL --> SQL[(SQL Server)]
    DAL --> Core
    BLL --> Storage[MinIO / SMTP]
    BLL --> RT[IRealtimeNotifier]
    RT --> Hub[SignalRRealtimeNotifier / NotificationHub]
    Hub --> Browser
```

## Trách nhiệm và dependency

| Project/module | Trách nhiệm / điểm cần giữ |
| --- | --- |
| Core | 25 entity, IUnitOfWork/IGenericRepository, IStorageService/IRealtimeNotifier; không reference project khác |
| DAL | AppDbContext EF6, GenericRepository, UnitOfWork; reference Core |
| BLL | Auth/job/application/member/candidate/review/follow/alerts/expectations/notification, email/MinIO; reference Core **và DAL** |
| Web | Entry point, DI/auth/routing, controller, ViewModel, Areas, ViewComponents, static assets, hosted jobs và SignalR; reference cả ba tầng |
| Program | Lắp ráp toàn bộ lifetime scoped service, middleware, seed trước app.Run |
| Hubs | Group user/company; realtime adapter triển khai interface Core để BLL không cần reference Web |

Luồng thường: controller bind form/query → service BLL kiểm tra nghiệp vụ → repository qua IUnitOfWork → EF6/SQL → DTO/ViewModel → Razor hoặc JSON. Ngoại lệ hiện hữu: nhiều controller Admin/Profile/Resume/Home/layout truy cập UnitOfWork và làm nghiệp vụ trực tiếp; không mô tả code như đã đạt thin-controller hoàn toàn.

`GenericRepository.GetAll()` gọi `ToList()` trước khi trả IEnumerable. Nhiều `Where` phía caller chạy trong RAM, không phải filter tại SQL. Service async thường vẫn dùng EF sync; tên Async không chứng minh I/O bất đồng bộ toàn tuyến. `Complete()` là SaveChanges; nhiều thao tác gọi nhiều lần, không có transaction bao toàn bộ use case hoặc mail outbox.

## Phân trang và UI

Public controllers ở `RMS.Web/Controllers`; Candidate/Employer/Admin có Areas riêng. Candidate-related JobAlert/CompanyReview/FollowCompany/CandidateProfile vẫn là root controllers, cần giữ route đang dùng khi thay đổi. `/Employer/Candidates` là route alias ưu tiên trong Program cho Application.Index. `/Candidate/Profile/{candidateId:int}` thực chất là action Employer/Followers.Profile.

Public `_Layout.cshtml`; các layout Area bọc `_PortalLayout.cshtml`. Reusable UI ở `ViewComponents/` và `Views/Shared/Components/`, gồm JobCard, company card, dropdown, modal, calendar. Có shared partial modern controls, date picker và toast. JavaScript địa chỉ Việt Nam đọc `wwwroot/data/vn-addresses.json`. Không có SPA router hoặc frontend API tách riêng.

## Xác thực và dữ liệu xuyên module

Website dùng cookie; Google dùng ExternalCookie 5 phút rồi đổi sang cookie chính. AuthService cũng phát JWT 15 phút/refresh 7 ngày. API controller không tự chọn Bearer scheme; default scheme trong Program là cookie. Vì vậy không mặc định mọi `[Authorize]` đã chấp nhận access token từ header.

Claims NameIdentifier, Name, Email, Role (có biến thể hoa/thường/title), CompanyId/CompanyRole/CompanyName điều khiển portal. `EmployerMembershipCookieValidator` làm mới role/company claims khi membership thay đổi. Membership DB là căn cứ cho nhiều thao tác; không giữ quyền tenant chỉ bằng UI ẩn nút.

Application history vừa phục vụ audit trạng thái vừa giữ chuỗi thư mời; parser lịch phụ thuộc câu tiếng Việt và định dạng thời gian. Notifications lưu title/content/read flag, còn linkUrl thường chỉ nằm trong payload realtime; không giả định DB có cột link.

## Quyết định và mâu thuẫn

Các quyết định có nguồn hội thoại ở [technical decisions](10_TECHNICAL_DECISIONS.md). Tài liệu `ArchitectureTechnical.md` mô tả MVC5/OWIN/Ninject/Global.asax/BundleConfig; source hiện không dùng các điểm khởi động đó. Giữ mâu thuẫn trong bàn giao thay vì sửa tài liệu gốc hoặc suy diễn lý do migration.
