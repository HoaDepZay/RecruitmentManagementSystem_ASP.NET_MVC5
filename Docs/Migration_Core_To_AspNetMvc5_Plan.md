# Kế hoạch Chuyển đổi Toàn bộ Dự án từ ASP.NET Core MVC (.NET 8) sang ASP.NET MVC 5 (.NET Framework 4.8)

> **Mục tiêu:** Chuyển toàn bộ hệ thống **RecruitmentManagementSystem (NexusTalent)** từ `ASP.NET Core MVC (.NET 8.0)` sang **ASP.NET MVC 5 (.NET Framework 4.8)** theo đúng yêu cầu đồ án môn học, vẫn **giữ nguyên SQL Server Database, giữ nguyên giao diện Tailwind/Alpine/Chart.js/Lucide**, và **không làm hỏng bản `.NET 8` hiện tại**.

---

## 1. Quy mô thực tế đã kiểm kê từ mã nguồn hiện tại

| Thành phần | Số lượng | Ghi chú chuyển đổi |
| :--- | :---: | :--- |
| **Entities** (`RMS.Core/Entities`) | 51 | Tái sử dụng ~95% (giữ nguyên DataAnnotations, đổi `System.ComponentModel.DataAnnotations.Schema` sang EF6) |
| **DAL** (`RMS.DAL`) | 1 `AppDbContext` + Repositories + `UnitOfWork` | Viết lại `AppDbContext` theo **Entity Framework 6.4.4** (`System.Data.Entity.DbContext`) |
| **BLL Services** (`RMS.BLL/Services`) | 29+ Services | Tái sử dụng ~75–80%; thay API `.NET Core` sang `.NET Framework 4.8` |
| **Public/Root Controllers** | 11 | `Home`, `Job`, `Company`, `Auth`, `Candidate`, `CandidateProfile`, `CompanyReview`, `FollowCompany`, `JobAlert`, `Media`, `ReportEvidence` |
| **Admin Controllers** | 17 | `Dashboard`, `EmployerRequest`, `JobApproval`, `JobReport`, `Blacklist`, `Category`, `SubCategory`, `Curation`, `SubscriptionPlan`, `CompanySubscription`, `UserManage`, `Staff`, `PermissionGroup`, `PermissionRequest`, `Delegation`, `AiAssistant`, `AccessDenied` |
| **Employer Controllers** | 10 | `Dashboard`, `CompanyProfile`, `Job`, `Application`, `Member`, `Subscription`, `Calendar`, `Followers`, `Notification`, `Employer` |
| **Candidate Controllers** | 3 | `Dashboard`, `Profile`, `Resume` |
| **ViewComponents** (`<vc:...>`) | 25 | Chuyển thành **Partial Views** (`@Html.Partial`) hoặc **Child Actions** (`@Html.Action`) |
| **Hosted Services** | 3 | `JobExpireHostedService`, `JobAlertHostedService`, `SubscriptionMaintenanceHostedService` → chuyển sang `Timer`/`HostingEnvironment.QueueBackgroundWorkItem` hoặc `Hangfire` |
| **SignalR Hub** | 1 | `AiChatHub` → chuyển sang **Microsoft.AspNet.SignalR 2.4.3** (OWIN) |

---

## 2. Bảng ánh xạ Công nghệ (.NET 8 Core → .NET Framework 4.8 MVC 5)

| Thành phần ở .NET 8 Core | Thay thế tương ứng ở ASP.NET MVC 5 (.NET 4.8) |
| :--- | :--- |
| `Program.cs` (Minimal Hosting) | `Global.asax.cs` + `App_Start/RouteConfig.cs`, `FilterConfig.cs`, `Startup.cs` (OWIN) |
| Built-in DI (`builder.Services.AddScoped`) | **Unity.Mvc5** hoặc **Autofac.Mvc5** + `Autofac.SignalR` |
| `Microsoft.EntityFrameworkCore` | **EntityFramework 6.4.4** (`System.Data.Entity`) |
| `appsettings.json` / `.env` / `IConfiguration` | `Web.config` (`<connectionStrings>`, `<appSettings>`) + `ConfigurationManager.AppSettings` |
| Cookie Auth + Google OAuth (`Microsoft.AspNetCore.Authentication`) | **OWIN CookieAuthentication** + **Microsoft.Owin.Security.Google** |
| `ClaimsPrincipal` / `HttpContext.User` | `ClaimsPrincipal` qua OWIN `IAuthenticationManager` |
| `IDataProtectionProvider` (mã hóa `Ai_Settings.ApiKey`) | `System.Web.Security.MachineKey.Protect` / `Unprotect` (hoặc AES helper) |
| `IMemoryCache` (Rate Limit) | `System.Runtime.Caching.MemoryCache.Default` |
| `IFormFile` (Upload CV, Logo, Bằng chứng) | `System.Web.HttpPostedFileBase` (BLL nhận `Stream` + `FileName` + `ContentType` để tách Web) |
| `[RequirePermission]` (`TypeFilterAttribute`) | Custom `AuthorizeAttribute` / `IAuthorizationFilter` resolve `IPermissionService` qua `DependencyResolver.Current` |
| `<vc:ten-component model="..." />` | `@Html.Partial("_TenPartial", model)` hoặc `@Html.Action("Action", "ChildController")` |
| TagHelpers (`asp-area`, `asp-controller`, `asp-action`) | `@Url.Action("Action", "Controller", new { area = "..." })` hoặc `href="/Area/Controller/Action"` |
| `@inject IPermissionService` trong `.cshtml` | `DependencyResolver.Current.GetService<IPermissionService>()` hoặc `HtmlHelper` extension |
| `Microsoft.AspNetCore.SignalR` (`AiChatHub`) | `Microsoft.AspNet.SignalR` (v2.4.3) + `/signalr/hubs` |
| `IHostedService` (3 tác vụ nền) | `System.Threading.Timer` đăng ký trong `Global.asax` (`Application_Start`) hoặc `Hangfire` |

---

## 3. Chiến lược triển khai chi tiết (6 Giai đoạn)

### Giai đoạn 0: Chuẩn bị môi trường & Tách workspace an toàn
- Tạo Solution mới ở thư mục độc lập (VD: `D:\RecruitmentManagementSystem_Mvc5\RecruitmentManagementSystem.Mvc5.sln`) với 4 project `.NET Framework 4.8`:
  1. `RMS.Core` (Class Library - `.NET Framework 4.8`, `<LangVersion>latest</LangVersion>`)
  2. `RMS.DAL` (Class Library - `.NET Framework 4.8`)
  3. `RMS.BLL` (Class Library - `.NET Framework 4.8`)
  4. `RMS.Web` (ASP.NET Web Application MVC 5 - `.NET Framework 4.8`, bật Razor + Areas `Admin`, `Employer`, `Candidate`)
- **Database**: Giữ nguyên SQL Server hiện tại (`Web.config` trỏ vào cùng `ConnectionString`), **không chạy Drop/Recreate DB**.
- Bật `<LangVersion>latest</LangVersion>` trên cả 4 `.csproj` để giữ nguyên được cú pháp C# mới (`switch expression`, `target-typed new()`, `record` nếu có, pattern matching) mà không phải viết lại thủ công về C# 7.3.

### Giai đoạn 1: Chuyển `RMS.Core` & `RMS.DAL` (EF6)
1. Copy toàn bộ 51 file trong `RMS.Core/Entities` và Interfaces (`IRepository`, `IUnitOfWork`) sang `RMS.Core` mới.
2. Cài `EntityFramework` (`6.4.4`) cho `RMS.DAL` và `RMS.Web`.
3. Viết lại `AppDbContext : DbContext` (`System.Data.Entity`):
   - Khai báo đủ `DbSet<T>` cho toàn bộ 51 bảng.
   - Chuyển Fluent API từ `ModelBuilder` (EF Core) sang `DbModelBuilder` (EF6) trong `OnModelCreating`:
     - Tắt `OneToManyCascadeDeleteConvention` / cấu hình `WillCascadeOnDelete(false)` cho các quan hệ dễ gây multiple cascade paths trên SQL Server.
     - Cấu hình các khóa phức hợp nếu có (`HasKey(x => new { ... })`).
   - Đặt `Database.SetInitializer<AppDbContext>(null);` để EF6 **không tự động sửa/migrate schema** lên DB có sẵn.
4. Viết lại `GenericRepository<T>` & `UnitOfWork` (lưu ý EF6 dùng `.Include("Prop")` hoặc `.Include(x => x.Prop)` từ `System.Data.Entity`, bỏ `.AsNoTracking()` kiểu EF Core sang `System.Data.Entity.QueryableExtensions.AsNoTracking`).
5. **Kiểm tra mốc 1**: Viết 1 test/script nhỏ gọi `UnitOfWork.Jobs.GetAll().Take(1)` xác nhận EF6 kết nối và đọc SQL Server thành công.

### Giai đoạn 2: Chuyển `RMS.BLL` (Services & DTOs)
1. Copy toàn bộ `DTOs/` và `Services/` sang `RMS.BLL` mới.
2. Chuẩn hóa các phụ thuộc `.NET Core` sang `.NET Framework 4.8`:
   - `IConfiguration` → tạo `AppConfigHelper` đọc `ConfigurationManager.AppSettings[...]` (hoặc đọc file `.env` ở `AppDomain.CurrentDomain.BaseDirectory`).
   - `IFormFile` (trong `Resume`, `CompanyProfile`, `EvidenceMinioStorageService`, `Media`) → thay bằng `FileUploadDto` (`Stream Content`, `string FileName`, `string ContentType`, `long Length`) ở BLL; Controller MVC 5 chuyển `HttpPostedFileBase` sang `FileUploadDto`.
   - `AiAssistantService`: thay `IDataProtectionProvider` → `MachineKey.Protect`/`Unprotect` (kèm fallback đọc key cũ).
   - `GeminiAiProvider`: dùng `HttpClient` tĩnh/Factory đơn giản (`System.Net.Http`).
   - `Minio` & `MailKit` & `BCrypt.Net-Next` & `System.IdentityModel.Tokens.Jwt`: cài các bản NuGet hỗ trợ `.NET Framework 4.8` (`netstandard2.0` tương thích `.NET 4.8`).
3. **Kiểm tra mốc 2**: Build `RMS.Core`, `RMS.DAL`, `RMS.BLL` bằng `MSBuild.exe` đạt **0 Error**.

### Giai đoạn 3: Chuyển Hạ tầng Web (`RMS.Web` MVC 5)
1. **DI Container**: Cài `Unity.Mvc5` (hoặc `Autofac.Mvc5`), tạo `UnityConfig.cs` đăng ký toàn bộ 29+ Services, `AppDbContext` (PerRequestLifetimeManager), `IUnitOfWork`.
2. **Auth & Session (OWIN)**:
   - Tạo `Startup.cs` (`[assembly: OwinStartup(typeof(RMS.Web.Startup))]`):
     - `app.UseCookieAuthentication(...)` (LoginPath `/Auth/Login`).
     - `app.UseGoogleAuthentication(...)` (đọc ClientId/Secret từ `Web.config` / `.env`).
   - Viết lại `RequirePermissionAttribute` cho `System.Web.Mvc.AuthorizeAttribute` / `IAuthorizationFilter` (lấy `IPermissionService` qua `DependencyResolver.Current.GetService<IPermissionService>()`).
   - Thêm `EmployerMembershipCookieValidator` vào `Application_AuthenticateRequest` hoặc `ActionFilter` toàn cục.
3. **Chuyển 25 ViewComponents (`<vc:...>`)**:
   - **Nhóm UI thuần** (`JobCard`, `CompanyCard`, `CategoryTile`, `Pagination`, `Dropdown`, `SectionHeader`, `SearchBanner`, `HomeHero`, `HomeTopBrands`, `HomeCtaDirectory`, `PermissionMatrix`, `Calendar`, Modals...): chuyển sang **Partial Views** (`Views/Shared/Partials/_TenPartial.cshtml`, gọi bằng `@Html.Partial("_TenPartial", model)`).
   - **Nhóm có logic đọc DB/TempData** (`FlashAlert`, `AdminDashboardCharts`, `CompanyDetailSidebar`, `JobDetailSidebar`): chuyển sang **Child Actions** trong `ComponentController` (hoặc gọi `@Html.Action(...)`) / Partial View truyền model từ Controller.
4. **Layout & Razor Helpers**:
   - Chuyển `_Layout.cshtml`, `_PortalLayout.cshtml`, `_AdminLayout.cshtml`, `_EmployerLayout.cshtml`, `_CandidateLayout.cshtml` (đổi `asp-*` TagHelpers sang `@Url.Action` / `href`, đổi `@inject` sang `DependencyResolver.Current.GetService<...>()`).
   - Giữ nguyên toàn bộ Tailwind CSS, Alpine.js, Chart.js, Lucide Icons, `_AiQuickChatWidget.cshtml`, `calendar.js`.

### Giai đoạn 4: Chuyển lần lượt 4 Phân hệ (Controllers + Views)
Ưu tiên theo thứ tự từ ngoài vào trong để test chạy được ngay từng phần:
1. **Đợt 1 — Public & Auth (11 Controllers)**:
   - `AuthController` (Login, Register, Google OAuth, Forgot/Reset Password, `AcceptStaffInvite`, `SwitchRole` nếu có).
   - `HomeController`, `JobController`, `CompanyController`, `CompanyReviewController`, `FollowCompanyController`, `JobAlertController`, `MediaController`, `ReportEvidenceController`, `CandidateController`, `CandidateProfileController`.
2. **Đợt 2 — Candidate Area (3 Controllers)** & **Employer Area (10 Controllers)**:
   - Candidate: `Dashboard`, `Profile`, `Resume` (upload CV dùng `HttpPostedFileBase`).
   - Employer: `Dashboard`, `CompanyProfile`, `Job`, `Application`, `Member`, `Subscription`, `Calendar`, `Followers`, `Notification`, `Employer`.
3. **Đợt 3 — Admin Area (17 Controllers)**:
   - Kiểm duyệt & Vận hành: `Dashboard`, `EmployerRequest`, `JobApproval`, `JobReport`, `Blacklist`, `Category`, `SubCategory`.
   - Điều phối & Gói cước: `Curation`, `SubscriptionPlan`, `CompanySubscription`, `UserManage`.
   - Nhân sự & PBAC: `Staff`, `PermissionGroup`, `PermissionRequest`, `Delegation`, `AccessDenied`.
   - AI Chatbot: `AiAssistantController` + `AiChatHub` (chuyển sang `Microsoft.AspNet.SignalR` 2.4.3 + `jquery.signalR-2.4.x.js` ở View `AiAssistant/Index.cshtml`).
4. **Đợt 4 — Background Tasks (`DbSeeder` & 3 HostedServices)**:
   - Chuyển `DbSeeder.Seed` chạy trong `Application_Start` (hoặc tắt tự chạy nếu DB đã có sẵn dữ liệu).
   - Chuyển 3 tác vụ nền (`JobExpire`, `JobAlert`, `SubscriptionMaintenance`) sang `System.Threading.Timer` nhẹ nhàng trong `Global.asax`.

### Giai đoạn 5: Kiểm thử toàn diện & Đóng gói nộp đồ án
- Build Release bằng `MSBuild.exe` (0 Error).
- Test đầy đủ các luồng trên **IIS Express** (Visual Studio 2022):
  1. Đăng ký / Đăng nhập / Google Auth / Phân quyền 3 Role.
  2. Public: Tìm việc (lọc Category/Sub-category), Xem công ty, Apply Job, Report vi phạm (upload MinIO).
  3. Candidate: Quản lý CV, Lịch phỏng vấn, Thư mời phỏng vấn.
  4. Employer: Đăng tin (Sub-categories, tách Mô tả & Yêu cầu), Duyệt ứng viên, Mua/nâng cấp gói Subscription, Đẩy Top.
  5. Admin: Thống kê 5 trang, Duyệt NTD, Quản lý Category/Sub-category, Điều phối Top/Section, Quản lý Nhân sự/PBAC/Phiếu xin quyền/Ủy quyền, Trợ lý AI + Popup chat nhanh.
- Cập nhật `Docs/` hướng dẫn mở `.sln` bằng Visual Studio 2022 và nhấn `F5` chạy ngay.

---

## 4. Lưu ý quan trọng để tránh lỗi khi chuyển
- **Cẩn thận EF6 vs EF Core**: EF6 không hỗ trợ `.AsNoTracking()` trên `DbSet` trực tiếp nếu không `using System.Data.Entity;`, và không tự load navigation property nếu không `.Include(...)` hoặc bật `LazyLoadingEnabled = true`.
- **Anti-Forgery Token trong AJAX (`fetch`)**: MVC 5 `[ValidateAntiForgeryToken]` mặc định chỉ đọc token từ Form body (`__RequestVerificationToken`), **không tự đọc header `RequestVerificationToken`** như ASP.NET Core! Do đó các chỗ gọi `fetch` JSON (như AI Quick Chat, AI Assistant, ArchiveConversation) cần dùng `FormData` / `URLSearchParams` hoặc viết 1 `ValidateJsonAntiForgeryTokenAttribute` nhỏ đọc header `RequestVerificationToken`.
- **Upload file lớn (`Web.config`)**: Nhớ cấu hình `<httpRuntime maxRequestLength="51200" />` và `<requestLimits maxAllowedContentLength="52428800" />` để upload CV/ảnh bằng chứng không bị lỗi 404.13 trên IIS Express.
