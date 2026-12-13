# Chạy và kiểm tra dự án

Áp dụng workspace `D:\RecruitmentManagementSystem`. Hướng dẫn chạy, không phải khẳng định hạ tầng hiện hoạt động. Đợt bàn giao chỉ compile cô lập, chưa khởi chạy server.

## Điều kiện

1. Cài .NET SDK hỗ trợ target net8.0 và runtime ASP.NET Core 8. SDK 10.0.400 trên máy này đã compile thành công; không có global.json pin SDK. IDE cần hỗ trợ RMS.slnx hoặc mở trực tiếp Web csproj.
2. Có SQL Server, database/schema khớp 25 entity. `db.sql` chỉ có 24 bảng và thiếu một số cột; so sánh [schema](05_DATABASE_DESIGN.md) trước khi tạo môi trường mới. Không có script bootstrap hoàn chỉnh đã được kiểm chứng.
3. Cấp cấu hình bằng nguồn configuration được đội dự án lựa chọn; xem [danh sách khóa](03_TECHNOLOGY_STACK.md). Không đưa giá trị thật vào tài liệu. XML .config mẫu không được Program nạp.
4. MinIO cần endpoint, credentials và bucket; SMTP cần STARTTLS; Google là tùy chọn nếu không thử OAuth. Frontend cần truy cập CDN để tải CSS/JS/font.

## Build và chạy thông thường

Trong PowerShell ở root:

```powershell
dotnet restore RMS.Web/RMS.Web.csproj
dotnet build RMS.Web/RMS.Web.csproj --no-restore -m:1
dotnet run --no-build --project RMS.Web/RMS.Web.csproj --launch-profile RMS.Web
```

Restore lần đầu cần NuGet/network. Chạy build không restore chỉ khi assets đã tồn tại. Đợi `Now listening on` rồi mở `https://localhost:50992/`; HTTP tương ứng là `http://localhost:50993/`, có thể redirect sang HTTPS.

**Startup có side effect:** `DbSeeder.Seed` chạy trước app.Run, kiểm tra và có thể thêm master data, tài khoản/domain demo nếu bảng rỗng; catch ghi lỗi rồi có thể tiếp tục. Hosted services cũng cập nhật jobs và gửi mail theo lịch. Chỉ chạy với DB/dev services được phép dùng; không dùng startup làm thao tác đọc schema trên DB chưa xác định.

## HTTPS và Google

Kiểm tra dev certificate nếu HTTPS lỗi; khi cần cấu hình cert tin cậy có thể chạy `dotnet dev-certs https --trust` bằng thao tác người dùng cho phép. Callback Google của profile:

```text
https://localhost:50992/signin-google
http://localhost:50993/signin-google
```

Giao thức/cổng phải khớp chính xác trong Authorized redirect URIs. `/signin-google` là callback middleware; middleware sau đó gọi action `/Auth/GoogleCallback`. Có khóa không chứng minh OAuth đã được Console chấp nhận. Chạy `--no-launch-profile` có thể đổi environment và không nạp Development User Secrets; tránh chẩn đoán sai credentials từ lần chạy khác profile.

## Rebuild/restart khi thay đổi code

Đọc `.agents/skills/aspnetcore-run-rebuild/SKILL.md`. Dừng đúng app bằng Ctrl+C hoặc Stop IDE, xác định process sở hữu port và executable trước khi dừng. Không kết thúc mọi tiến trình dotnet và không xóa bin/obj để né file lock. Build output chuẩn → chạy đúng profile → xác minh listener/HTTP → tải lại client. Build ra thư mục cô lập chỉ chứng minh compile, không cập nhật server IDE đang dùng.

Chẩn đoán chỉ đọc:

```powershell
dotnet --list-sdks
dotnet --list-runtimes
netstat -ano | Select-String ':50992|:50993'
Get-Process RMS.Web,dotnet -ErrorAction SilentlyContinue | Select-Object Id,ProcessName,Path
curl.exe -I --max-time 10 https://localhost:50992/
```

Không dùng HTTP success, TCP success hoặc build success thay thế cho nhau. SQL TCP thông không chứng minh query thành công; web timeout không đủ kết luận SQL hỏng. Log seed lỗi có thể làm startup chậm; cần đọc toàn bộ kết quả listener/request. Ở Production có `UseExceptionHandler("/Home/Error")` nhưng chưa có action Error, cần ghi nhận trước khi dựa vào trang lỗi.

## Kiểm chứng chức năng sau khi có môi trường

Chạy trên DB test với mail test: public job/company → đăng ký/OTP → login → CV/default → apply/duplicate → Employer xem/chuyển INTERVIEW → Candidate xem thư → lịch đúng tenant → mời/rời/gỡ thành viên → quyền kép và thu hồi phiên → alert matches → review → admin moderation. Tham khảo `Docs/TestCases_ToanHeThong.md`, nhưng các case trong file chưa phải kết quả chạy.

Lưu kết quả và blocker vào checkpoint. Không phát hành khi mới có bằng chứng compile hoặc đang có khác biệt schema chưa giải quyết.
