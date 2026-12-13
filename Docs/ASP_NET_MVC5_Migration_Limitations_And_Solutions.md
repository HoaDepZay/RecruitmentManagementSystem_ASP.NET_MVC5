# Hạn chế của ASP.NET MVC 5 (.NET Framework 4.7.2) so với ASP.NET Core (.NET 8) và Cách khắc phục

Tài liệu tổng hợp các khác biệt, hạn chế thực tế gặp phải trong quá trình chuyển đổi dự án **NexusTalent (RecruitmentManagementSystem)** từ **ASP.NET Core MVC (.NET 8)** sang **ASP.NET MVC 5 (.NET Framework 4.7.2)** và giải pháp đã áp dụng.

---

## 1. Không có Dependency Injection (DI) Container tích hợp sẵn

- **Giải thích dễ hiểu (Góc độ nghiệp vụ & vận hành):**
  - Trong một hệ thống lớn như **NexusTalent** (có quản lý tin tuyển dụng, hồ sơ ứng viên, phân quyền nhân viên, AI hỗ trợ...), các chức năng cần dùng chung nhiều bộ phận xử lý (ví dụ: gửi email, lưu file, kiểm tra quyền).
  - Ở bản **ASP.NET Core**, hệ thống giống như một văn phòng hiện đại có sẵn "bộ phận điều phối" tự động cung cấp đúng công cụ cho từng nhân viên/trang web khi cần.
  - Sang **ASP.NET MVC 5**, bộ phận điều phối đó không có sẵn, nên nếu không tự lắp vào thì các trang web không tự lấy được dịch vụ gửi mail, kiểm tra quyền hay kết nối dữ liệu để chạy.
- **Hạn chế của ASP.NET MVC 5:**
  - ASP.NET Core tích hợp sẵn IoC Container (`IServiceCollection`) hỗ trợ `AddScoped`, `AddSingleton`, `AddTransient`, đồng thời cho phép inject trực tiếp vào Controller, Razor View (`@inject`), SignalR Hub và Middleware.
  - ASP.NET MVC 5 không có DI container tích hợp sẵn; mặc định controller được khởi tạo bằng constructor không tham số.
- **Cách khắc phục:**
  - Tích hợp **`Unity.Mvc5`** tại `RMS.Web/App_Start/UnityConfig.cs`, sử dụng `HierarchicalLifetimeManager` (tương đương `Scoped` theo HTTP request) và `ContainerControlledLifetimeManager` (tương đương `Singleton`).
  - Với Razor Layout và SignalR Hub (không đi qua `UnityDependencyResolver` của MVC Controller), resolve service thông qua `System.Web.Mvc.DependencyResolver.Current.GetService<T>()`.

---

## 2. Không hỗ trợ `appsettings.json` và `.env` mặc định

- **Giải thích dễ hiểu (Góc độ nghiệp vụ & vận hành):**
  - Hệ thống cần lưu nhiều thông tin cấu hình quan trọng như: chuỗi kết nối Database, tài khoản gửi Email OTP, kho lưu trữ ảnh/CV (MinIO), Google Login, AI key...
  - Bản **ASP.NET Core** đọc tự động rất gọn từ file cấu hình JSON (`appsettings.json`) và `.env` — dễ quản lý khi đưa lên nhiều môi trường (máy cá nhân, server test, server thật).
  - Bản **ASP.NET MVC 5** theo chuẩn cũ chỉ đọc mỗi file `Web.config`, nên khi chuyển sang thì các tính năng như **xem/upload CV trên MinIO** hoặc **đăng nhập Google** bị báo thiếu thông tin cấu hình.
- **Hạn chế của ASP.NET MVC 5:**
  - ASP.NET Core hỗ trợ `IConfiguration`, `IOptions<T>` đọc tự động từ `appsettings.json`, `appsettings.{Environment}.json`, biến môi trường và user secrets.
  - ASP.NET MVC 5 mặc định chỉ đọc `Web.config` (`<appSettings>`, `<connectionStrings>`), không đọc được cấu trúc JSON lồng nhau (`Minio:Endpoint`, `Authentication:Google:ClientId`, v.v.).
- **Cách khắc phục:**
  - Xây dựng lớp `AppConfigHelper` tại `RMS.BLL/Services/AppConfigHelper.cs` đọc cấu hình thống nhất theo thứ tự ưu tiên:
    1. `ConfigurationManager.AppSettings` (`Web.config`)
    2. Biến môi trường hệ thống (`Environment.GetEnvironmentVariable`)
    3. File `.env`
    4. `appsettings.json` và `appsettings.Development.json` (tự động làm phẳng các key JSON thành dạng `Section:Key`).

---

## 3. Thiếu `IDataProtectionProvider` và `IMemoryCache` tích hợp

- **Giải thích dễ hiểu (Góc độ nghiệp vụ & vận hành):**
  - Về **bảo mật nghiệp vụ**: Khi Admin nhập API Key của trợ lý AI (Gemini) trên giao diện quản trị, hệ thống bắt buộc phải **mã hóa** key đó trước khi lưu xuống Database (tránh lộ key nếu bị xem trộm DB). Ngoài ra, các nghiệp vụ nhạy cảm như **mời nhân viên, xin quyền, ủy quyền** cần **giới hạn tần suất bấm** (rate-limit, ví dụ không cho bấm gửi mail liên tục trong 60 giây để chống spam).
  - **ASP.NET Core** có sẵn công cụ mã hóa và bộ nhớ tạm cho việc này, còn **ASP.NET MVC 5** không có sẵn dạng chuẩn đó nên phải thay bằng cơ chế tương đương trên Windows/IIS để đảm bảo **không mất tính năng bảo mật**.
- **Hạn chế của ASP.NET MVC 5:**
  - Không có `Microsoft.AspNetCore.DataProtection` để mã hóa/giải mã dữ liệu nhạy cảm (như API Key Gemini lưu trong DB) và không có `IMemoryCache` tích hợp sẵn cho DI.
- **Cách khắc phục:**
  - Thay `IDataProtectionProvider` bằng `System.Web.Security.MachineKey.Protect` / `MachineKey.Unprotect` trong `RMS.BLL/Services/AiAssistantService.cs`.
  - Tạo lớp `AppMemoryCache` tại `RMS.Web/Helpers/AppMemoryCache.cs` bọc `System.Web.HttpRuntime.Cache` và đăng ký vào Unity để giữ nguyên logic rate-limit cho các module `Staff`, `Delegation`, `PermissionRequest`.

---

## 4. Authentication (OWIN), Claims và lỗi `AntiForgeryToken`

- **Giải thích dễ hiểu (Góc độ nghiệp vụ & vận hành):**
  - Khi người dùng (Ứng viên, Nhà tuyển dụng, Admin) **đăng nhập**, hệ thống cần nhớ xem người đó là ai, thuộc vai trò nào, và phải **chống giả mạo thao tác** (tránh việc kẻ xấu lừa người dùng bấm vào link lạ để tự động duyệt tin, khóa công ty hay gửi đơn ứng tuyển trái phép).
  - Ở **ASP.NET MVC 5**, cơ chế kiểm tra chống giả mạo (`AntiForgeryToken`) và đăng nhập Google hoạt động theo chuẩn cũ nên khắt khe hơn: sau khi đăng nhập xong, nếu thiếu thông tin định danh nhà cung cấp đăng nhập thì **tất cả các trang có form thao tác đều bị báo lỗi hệ thống**.
- **Hạn chế của ASP.NET MVC 5:**
  - Không có middleware xác thực tích hợp như Core; phải cấu hình qua **OWIN** (`Microsoft.Owin.Security.Cookies` và `Microsoft.Owin.Security.Google`).
  - Đối tượng `IPrincipal` của MVC 5 không có sẵn extension `.FindFirst()` hay `.Claims` như `ClaimsPrincipal` trong Core.
  - `@Html.AntiForgeryToken()` của MVC 5 yêu cầu `ClaimsIdentity` phải có cả `ClaimTypes.NameIdentifier` lẫn claim `identityprovider`; nếu thiếu sẽ ném ngoại lệ `HTTP 500` (`InvalidOperationException`) ngay khi render trang đã đăng nhập.
  - `[ValidateAntiForgeryToken]` mặc định chỉ đọc form field, không tự đọc header `RequestVerificationToken` từ các lệnh gọi `fetch` JSON POST.
- **Cách khắc phục:**
  - Cấu hình Cookie Auth + Google OAuth2 trong `RMS.Web/Startup.cs` (`OWIN`), chuyển `AuthController` sang `HttpContext.GetOwinContext().Authentication`.
  - Gán `AntiForgeryConfig.UniqueClaimTypeIdentifier = ClaimTypes.NameIdentifier;` trong `Application_Start()` (`RMS.Web/Global.asax.cs`).
  - Bổ sung `PrincipalExtensions.cs` (`FindFirst`, `FindFirstValue`) và `ValidateJsonAntiForgeryTokenAttribute.cs` để kiểm tra token từ header HTTP trên các endpoint JSON POST.

---

## 5. Razor Engine v3 cũ hơn: Thiếu TagHelper và giới hạn C# 7.3

- **Giải thích dễ hiểu (Góc độ nghiệp vụ & vận hành):**
  - Toàn bộ giao diện người dùng (thẻ tin tuyển dụng, thẻ công ty, bộ lọc tìm kiếm, lịch phỏng vấn, bảng phân quyền nhân sự...) được xây dựng từ hơn 120 file giao diện.
  - Bản **ASP.NET Core** cho phép viết giao diện theo kiểu mới rất gọn và tái sử dụng nhanh (giống như lắp các khối Lego). Sang **ASP.NET MVC 5**, trình hiển thị giao diện đời cũ hơn nên **không hiểu các thẻ lắp ghép kiểu mới**, không tự tìm đường dẫn khung giao diện (Layout), không hiểu cú pháp code mới, và dễ bị **lỗi font tiếng Việt** nếu không cấu hình chuẩn UTF-8.
- **Hạn chế của ASP.NET MVC 5:**
  - Không hỗ trợ **TagHelpers** (`<vc:...>`, `<partial>`, `asp-action`, `asp-controller`, `asp-area`, `asp-for`, `asp-validation-for`, `asp-append-version`) và `@inject`.
  - Gán đường dẫn rút gọn như `Layout = "_AdminLayout";` trong `_ViewStart.cshtml` không tự tìm trong `Shared/` và không tự nối `.cshtml` như ASP.NET Core.
  - Bộ biên dịch `AspNetCompiler` (`MvcBuildViews`) biên dịch `.cshtml` với **C# 7.3**, không hiểu các cú pháp C# 8/9+ (như `switch` expression, target-typed `new()`, nested `@if` trong code block, single-statement `if` không có `{ }`) và dễ lỗi mã hóa Unicode tiếng Việt nếu không ép UTF-8.
  - Không hỗ trợ `@await RenderSectionAsync(...)`.
- **Cách khắc phục:**
  - Chuyển toàn bộ **25 ViewComponents** sang **Partial Views** (`@Html.Partial("~/Views/Shared/Components/.../Default.cshtml", ...)`).
  - Chuyển toàn bộ `asp-*` TagHelpers sang `@Url.Action(...)`, `@Html.TextBoxFor(...)`, `@Html.ValidationMessageFor(...)`.
  - Chuẩn hóa toàn bộ `Layout = ...` sang đường dẫn đầy đủ `~/.../Shared/...cshtml`; đổi `@await RenderSectionAsync` thành `@RenderSection`.
  - Viết lại các `switch` expression, `new()`, nested `@if` trong `.cshtml` về C# 7.3; thêm `<globalization fileEncoding="utf-8" requestEncoding="utf-8" responseEncoding="utf-8" culture="vi-VN" uiCulture="vi-VN" />` vào `Web.config`.
  - Bật kiểm tra biên dịch toàn bộ 127 Views bằng `MSBuild /p:MvcBuildViews=true`.

---

## 6. Truyền dữ liệu `ViewBag`, Routing Area và Upload File

- **Giải thích dễ hiểu (Góc độ nghiệp vụ & vận hành):**
  - Đây là những lỗi **lúc chạy mới lộ ra** khi người dùng thao tác thực tế:
    - Ở cổng **Nhà tuyển dụng**, khi vào trang Tổng quan xem danh sách hồ sơ mới ứng tuyển, cách truyền dữ liệu tạm không có khuôn mẫu rõ ràng khiến giao diện không đọc được dữ liệu.
    - Đường dẫn truy cập cổng Nhà tuyển dụng (`/Employer/Dashboard`) bị xung đột cách định tuyến nên báo **404 (Không tìm thấy trang)**.
    - Nghiệp vụ **Ứng viên nộp CV PDF, cập nhật ảnh đại diện, hay báo cáo tin lừa đảo kèm ảnh bằng chứng** dùng cách nhận file tải lên khác nhau giữa 2 nền tảng.
- **Hạn chế của ASP.NET MVC 5:**
  - **Anonymous type qua `ViewBag`:** Các file `.cshtml` trong MVC 5 được biên dịch thành assembly riêng (`App_Web_*`), nên anonymous type (`new { ... }`) có phạm vi `internal` sẽ gây `RuntimeBinderException` tại runtime khi view đọc thuộc tính.
  - **Attribute Routing trong Area:** Dùng `[Route("...")]` trên Controller trong Area mà thiếu `[RouteArea]` dễ gây xung đột hoặc `HTTP 404`.
  - **Upload File:** MVC 5 sử dụng `HttpPostedFileBase` (`.ContentLength`, `.InputStream`) thay cho `IFormFile` (`.Length`, `.OpenReadStream()`).
  - **JSON Response:** `Json(...)` trong MVC 5 mặc định chặn HTTP GET nếu không truyền `JsonRequestBehavior.AllowGet`.
- **Cách khắc phục:**
  - Thay anonymous type trong `ViewBag.RecentApplications` của Employer `DashboardController` bằng ViewModel `public` (`EmployerRecentApplicationItem`).
  - Bỏ attribute `[Route(...)]` gây xung đột trên các Employer Controller và định tuyến tập trung trong `AreaRegistration` (`EmployerAreaRegistration.cs`).
  - Chuyển toàn bộ tham số upload sang `HttpPostedFileBase` và bổ sung `JsonRequestBehavior.AllowGet` cho các action GET trả JSON.

---

## 7. SignalR và Tác vụ chạy nền (`IHostedService`)

- **Giải thích dễ hiểu (Góc độ nghiệp vụ & vận hành):**
  - Hệ thống có 2 nhóm nghiệp vụ chạy ngầm và tương tác trực tiếp:
    1. **Tác vụ tự động chạy nền:** Tự động đóng tin tuyển dụng hết hạn, tự động hạ tin/gói đề xuất hết thời gian ưu tiên, và quét gửi email **Thông báo việc làm (Job Alert)** hằng ngày cho ứng viên.
    2. **Tương tác thời gian thực (Realtime):** Khi nhân viên Admin chat với **Trợ lý AI**, câu trả lời hiện ra từng chữ ngay lập tức, và khi ứng viên nộp hồ sơ thì Nhà tuyển dụng nhận thông báo ngay.
  - Trên **ASP.NET MVC 5**, cả 2 phần này đều dùng cơ chế đời cũ hơn của .NET Framework nên phải viết lại lớp kết nối và bộ hẹn giờ chạy nền riêng để **giữ nguyên trải nghiệm người dùng**.
- **Hạn chế của ASP.NET MVC 5:**
  - Không có `IHostedService` / `BackgroundService` tích hợp sẵn như ASP.NET Core để chạy các tác vụ định kỳ (`JobExpire`, `JobAlert`, `SubscriptionMaintenance`).
  - **SignalR 2.4.3** dùng mô hình OWIN + jQuery proxy (`/signalr/hubs`, `$.connection.hub`), khác hoàn toàn thư viện `@microsoft/signalr` và `Clients.Caller.SendAsync(...)` của SignalR Core.
- **Cách khắc phục:**
  - Tạo `BackgroundJobsRunner` (`RMS.Web/App_Start/BackgroundJobsRunner.cs`) sử dụng `System.Threading.Timer` kết hợp `HostingEnvironment.QueueBackgroundWorkItem`, kích hoạt trong `Application_Start()`.
  - Chuyển `AiChatHub`, `NotificationHub`, `SignalRRealtimeNotifier` sang `Microsoft.AspNet.SignalR 2.4.3` (`dynamic` caller/group methods) và cập nhật client script sang `jquery.signalR-2.4.3.min.js`.

---

## 8. Cấu trúc `.csproj` truyền thống, Binding Redirect và Phụ thuộc Windows

- **Giải thích dễ hiểu (Góc độ nghiệp vụ & vận hành):**
  - Về mặt **triển khai và bảo trì lâu dài**:
    - Với **ASP.NET Core**, dự án gọn nhẹ hơn, tự nhận diện file mới thêm vào thư mục, và chạy được trên nhiều hệ điều hành (Windows, Linux, Docker).
    - Với **ASP.NET MVC 5**, dự án quản lý file chặt chẽ theo danh sách khai báo cố định (nếu quên khai báo một file mới hoặc thiếu một file thư viện đi kèm thì trang web sẽ lỗi ngay khi mở), và **bắt buộc phải chạy trên môi trường Windows / IIS**.
    - Vì vậy khi chuyển đổi sang MVC 5 cần kiểm tra kỹ cả lúc **biên dịch code/giao diện** lẫn **chạy thử trực tiếp trên trình duyệt** để chắc chắn không sót file hay xung đột thư viện.
- **Hạn chế của ASP.NET MVC 5:**
  - File `.csproj` kiểu cũ (non-SDK) bắt buộc khai báo thủ công từng file `.cs`, `.cshtml`, file tĩnh trong `<ItemGroup>`.
  - Dễ gặp xung đột phiên bản thư viện NuGet/BCL (`MSB3247`) hoặc thiếu DLL phụ thuộc trong `bin\` tại runtime (ví dụ `System.ValueTuple.dll`) nếu thiếu `<bindingRedirect>` trong `Web.config`.
  - Chỉ chạy được trên **Windows / IIS** (.NET Framework 4.7.2), không hỗ trợ chạy đa nền tảng Linux/Docker nhẹ như ASP.NET Core (.NET 8).
- **Cách khắc phục:**
  - Đồng bộ đầy đủ `<Compile>` và `<Content>` trong `RMS.Web.csproj`.
  - Cấu hình đầy đủ `<dependentAssembly>` / `<bindingRedirect>` trong `Web.config` và khai báo `<Reference>` kèm `Private=True` cho các gói quan trọng (`Unity.Mvc5`, `Owin`, `BCrypt.Net-Next`, `System.ValueTuple`).
  - Kết hợp kiểm tra 2 lớp: biên dịch tĩnh (`MSBuild /p:MvcBuildViews=true`) và kiểm thử thực tế các luồng Public, Auth, Admin, Employer, Candidate trên IIS Express.
