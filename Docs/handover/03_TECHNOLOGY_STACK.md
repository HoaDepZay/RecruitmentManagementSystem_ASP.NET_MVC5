# C. Công nghệ và cấu hình

Phiên bản dưới đây lấy từ `.csproj` hoặc URL thư viện trong layout. Phiên bản máy phát triển không đại diện production.

| Thành phần | Hiện có |
| --- | --- |
| Backend | C#, ASP.NET Core MVC, .NET target `net8.0`, built-in DI |
| ORM | EntityFramework **6.4.4** (`System.Data.Entity`), không phải EF Core |
| Database | SQL Server/T-SQL; version máy chủ chưa xác định |
| Password | BCrypt.Net-Next **4.2.0**; còn fallback so sánh dữ liệu cũ trong AuthService |
| Auth Google/JWT middleware | Microsoft.AspNetCore.Authentication.Google / JwtBearer **8.0.8** |
| JWT tạo token | System.IdentityModel.Tokens.Jwt **8.23.0** |
| Configuration abstraction | Microsoft.Extensions.Configuration.Abstractions **10.0.12** |
| Email | MailKit **4.18.0**, MimeKit theo dependency; SMTP STARTTLS |
| Object storage | Minio **7.0.0**, bucket/object APIs |
| View | Razor `.cshtml`, Tag Helpers, ViewComponents, partials hiện có |
| CSS | Tailwind CDN `cdn.tailwindcss.com` không pin version |
| JS UI | Alpine `3.x.x`; HTMX **1.9.10** trong portal; vanilla JS/fetch |
| Icons/font | Font Awesome **6.4.0**, Lucide `latest`, Montserrat từ Google Fonts |
| Realtime | ASP.NET Core SignalR; browser client **8.0.7** ở layout public |
| Build machine | SDK **8.0.415**, **10.0.400** có trên máy; build audit dùng 10.0.400; runtime .NET 8 có cài |

Không tìm thấy package.json, Node bundler, Dockerfile/compose, pipeline CI, global.json, test project hoặc deployment manifest trong baseline. Node/Python dùng để kiểm tra/bàn giao, không phải runtime ứng dụng. Solution là `RMS.slnx`; build project Web trực tiếp tránh phụ thuộc IDE có hỗ trợ định dạng solution này hay không.

## Nguồn cấu hình thực tế

`WebApplication.CreateBuilder` dùng hệ thống configuration ASP.NET Core; có UserSecretsId trong project. Development có thể nạp User Secrets, biến môi trường/CLI có thể override file. Chưa đọc hoặc xuất giá trị secret từ hồ sơ cá nhân trong đợt bàn giao.

| Nhóm khóa | Nơi dùng / mục đích |
| --- | --- |
| `ConnectionStrings:DefaultConnection` | Program tạo AppDbContext; SQL Server |
| `Minio:Endpoint`, `AccessKey`, `SecretKey`, `BucketName`, `WithSSL` | IOptions MinioSettings, storage service |
| `EmailSettings:SmtpServer`, `Port`, `SenderName`, `SenderEmail`, `Password` | EmailService |
| `Authentication:Google:ClientId`, `ClientSecret` | Program chỉ AddGoogle khi có đủ hai khóa |
| `JwtSettings:SecretKey`, `Issuer`, `Audience` | AuthService tạo token; validation hiện tắt issuer/audience; appsettings hiện không khai báo section JWT |
| `JobAlertSchedule:RunAtHour`, `RunAtMinute`, `LookbackHours`, `BaseUrl` | Email job alerts theo giờ của máy chủ |
| `Logging:LogLevel`, `AllowedHosts` | Hạ tầng ASP.NET Core |

File XML `connections.example.config` / `secrets.example.config` là mẫu thiết kế cũ; Program không nạp XML này. Không hướng dẫn chỉ đổi tên XML rồi kỳ vọng web đọc được.

Người dùng đã yêu cầu chuyển Google keys sang appsettings để thống nhất cấu hình; source đang theo lựa chọn đó. Không tự chuyển lại nơi lưu. `appsettings.json` được Git theo dõi và có cấu hình nhạy cảm; bàn giao chỉ liệt kê tên khóa, không chép giá trị. Việc thay cách quản lý/rotation secrets cần được xử lý trong nhiệm vụ riêng được xác nhận.

## Hạ tầng và lịch nền

Launch profile Development: `https://localhost:50992`, `http://localhost:50993`. Có HTTPS redirection và Google callback `/signin-google`. SQL/MinIO là dịch vụ bên ngoài tiến trình; SMTP và Google cần network/config. Không có bằng chứng host production, reverse proxy, certificate production, backup, secret manager hay nhiều instance đã vận hành.

Job expiration chạy ngay khi hosted service bắt đầu rồi mỗi giờ. Job alerts chạy hằng ngày theo config với `DateTime.Now`; appsettings snapshot là 14:40, lookback 24 giờ, default trong code là 08:00 nếu thiếu khóa. Các tác vụ dừng khi app dừng, không có durable queue.
