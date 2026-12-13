# Kiểm tra nghiệp vụ Admin — 2026-12-05

**Có lỗi thực thi và lỗi nghiệp vụ.** Audit đã chạy **80 ca C#/Razor: 49 PASS, 31 FAIL theo kỳ vọng, 0 ERROR**, cộng **4 ca cú pháp JavaScript: 2 PASS, 2 FAIL**. Một lỗi có nhiều ca kiểm tra; một số FAIL là chênh lệch đặc tả cần chốt nghiệp vụ, không quy đổi thành 31 bug độc lập.

Phạm vi: 5 Admin controllers, views/modals/layout, login/logout/password, role authorization, company review moderation và tác động của quyết định Admin lên public/Employer. Source ở main d1a4e9a + working changes có sẵn. **Chưa sửa source sản phẩm, chưa chạy mutation trên dữ liệu thật.**

## Cách xác minh và giới hạn

- Harness reference project Web hiện tại, gọi action/service thật với IUnitOfWork/repository/email giả. Riêng wiring JobReports được kiểm tra bằng UnitOfWork và AppDbContext thật với chuỗi offline tổng hợp, không query DB.
- AuthorizationPolicy thực tế kiểm tra role Admin/Candidate/Employer/anonymous; metadata POST/antiforgery được kiểm tra. Không coi gọi action trực tiếp là đã chạy MVC auth/CSRF filter pipeline.
- 5 Razor view được render từ compiled view thực tế với data giả, ephemeral DataProtection và route context; không start HTTP server hoặc gọi Program sản phẩm/DbSeeder. Render thành công không chứng minh visual layout/browser/CDN chạy đúng.
- Handler JS lấy từ HTML đã render, HTML-decode rồi compile, không execute handler. Không khai thác injection trên dữ liệu thật.
- Build Web/references+harness đạt 0 error/0 warning. Không dùng build làm bằng chứng mọi nghiệp vụ đúng.
- SQL schema/check constraints, SMTP thật, Google, MinIO, cookie/browser qua HTTP và concurrency DB chưa chạy E2E. Không có listener 50992/50993 ở thời điểm kiểm tra đầu. Không tự chạy app vì startup seed/hosted jobs có side effect.

Kết quả từng ca: [TEST_RESULTS.md](TEST_RESULTS.md). Harness và cách chạy lại ở cuối báo cáo.

## Lỗi ưu tiên cao đã tái hiện

### ADM-01 — P1: Đăng ký công khai có thể tạo tài khoản Admin hệ thống

**Ca AUTH-03, FAIL.** Public registration nhận RegisterDto.Role; AuthService cho ADMIN qua whitelist. Với email giả/OTP trong repository giả, đăng ký → verify → login thành công với role ADMIN. `[Authorize(Roles="ADMIN,Admin")]` của khu vực Admin không ngăn được tài khoản đã tự lấy role này. Đây là thiếu kiểm soát cấp quyền trước cổng Admin, không phải lỗi menu.

Nguồn: [AuthService.cs](../../../RMS.BLL/Services/AuthService.cs) dòng 384–409, [AuthApiController.cs](../../../RMS.Web/Controllers/Api/V1/AuthApiController.cs) Register; MVC Register cũng dùng service này. Đề xuất: self-registration chỉ Candidate/Employer; cấp Admin bằng quy trình riêng có quyền.

### ADM-02 — P1: Màn hình và thao tác báo cáo vi phạm bị null reference

**RPT-01/RPT-02, FAIL.** `UnitOfWork.JobReports` được khai báo nhưng constructor không gán repository. Dùng implementation thật, gọi `JobReportController.Index` gặp NullReferenceException ngay tại GetAll, trước query DB. Block/Detail/Dismiss cũng dùng thuộc tính này. Các ca RPT còn lại dùng fake repository đầy đủ để kiểm tra lỗi phía sau; PASS của chúng không có nghĩa trang production đang chạy.

Nguồn: [UnitOfWork.cs](../../../RMS.DAL/UnitOfWork/UnitOfWork.cs) dòng 33, constructor dòng 40–70; [JobReportController.cs](../../../RMS.Web/Areas/Admin/Controllers/JobReportController.cs) dòng 43. Cần khởi tạo đúng repository; kiểm tra thêm schema Job_Reports.

### ADM-03 — P1: Employer có thể đảo ngược quyết định khóa tin của Admin

**JOB-08/JOB-09, FAIL.** Admin BlockJob đặt BLOCKED; thành viên ADMIN/HR_MANAGER của công ty gọi ChangeJobStatusAsync(..., PUBLISHED) và service chấp nhận. Thử BLOCKED → CLOSED → PUBLISHED cũng thành công. Service chỉ validate **trạng thái đích**, không bảo vệ trạng thái nguồn bị kiểm duyệt.

Nguồn: [JobService.cs](../../../RMS.BLL/Services/JobService.cs) dòng 368–423. Chặn nút trên UI không đủ; cần bảo vệ cả mở lại trực tiếp và đường qua CLOSED ở BLL. `JobApproval.CloseJob` cũng ghi CLOSED từ mọi trạng thái, có thể làm mất dấu khóa nếu gửi request trực tiếp (JOB-07).

### ADM-04 — P1: Khóa doanh nghiệp chưa chặn tin/ứng tuyển đang hoạt động

**EMP-18/EMP-19/DASH-02, FAIL.** BlockCompany chỉ đổi Companies.Status. Sau đó public SearchPublicJobsAsync vẫn trả tin PUBLISHED của công ty, ApplicationService vẫn nhận đơn mới và dashboard vẫn đếm active job. Chặn đăng nhập Employer không đủ để ngăn hoạt động tuyển dụng qua public.

Nguồn: [EmployerRequestController.cs](../../../RMS.Web/Areas/Admin/Controllers/EmployerRequestController.cs) dòng 236–248; [JobService.cs](../../../RMS.BLL/Services/JobService.cs) dòng 458; [ApplicationService.cs](../../../RMS.BLL/Services/ApplicationService.cs) dòng 26–44; [DashboardController.cs](../../../RMS.Web/Areas/Admin/Controllers/DashboardController.cs) dòng 24. Cần thống nhất việc ẩn tin/khóa apply theo trạng thái company và áp dụng ở các đường public/alert liên quan. Chưa khẳng định mọi trang public cùng một hành vi.

### ADM-05 — P1: Xác thực email/duyệt doanh nghiệp tự mở khóa user đang bị cấm

**USR-07/EMP-08, FAIL.** `VerifyEmail` luôn đặt ACTIVE; `Approve` cũng đặt owner ACTIVE không phân biệt INACTIVE với BLOCKED. User chưa verify nhưng bị ban có nút xác thực ngay trong danh sách, nên có thể bị mở khóa bằng thao tác không mang nghĩa “unban”. Việc duyệt company cũng có thể xóa quyết định ban riêng của user.

Nguồn: [UserManageController.cs](../../../RMS.Web/Areas/Admin/Controllers/UserManageController.cs) dòng 93–107; [EmployerRequestController.cs](../../../RMS.Web/Areas/Admin/Controllers/EmployerRequestController.cs) dòng 128–138. Nên tách email verified, kích hoạt ban đầu và unban; không đặt ACTIVE vô điều kiện.

### ADM-06 — P1: Thu hồi phiên chưa đầy đủ khi logout/đổi mật khẩu/ban

**AUTH-08/AUTH-10/USR-08/USR-09, FAIL.** MVC Logout chỉ SignOut cookie; refresh token không revoke. ChangePassword không revoke phiên cũ. ToggleBlock cũng không revoke token; refresh bị từ chối trong lúc user BLOCKED, nhưng **sau block → unblock, refresh token cũ lại dùng được** (đã tái hiện).

Nguồn: [AuthController.cs](../../../RMS.Web/Controllers/AuthController.cs) dòng 339–342; [AuthService.cs](../../../RMS.BLL/Services/AuthService.cs) ChangePassword/RefreshTokenAsync; [UserManageController.cs](../../../RMS.Web/Areas/Admin/Controllers/UserManageController.cs) ToggleBlock. Không diễn giải thành “ban không có tác dụng ngay” cho mọi client: Candidate/Employer cookie validator có check User.Status. Vấn đề được xác nhận là vòng đời token/phiên cũ và thiếu revoke.

### ADM-07 — P1: Employer mới không đi được luồng OTP trước duyệt theo đặc tả

**EMP-20, FAIL.** Company mới PENDING, User chưa xác thực email, OTP hợp lệ nhưng VerifyRegisterOtpAsync gọi ValidateEmployerApproval trước verify. Guard chặn company PENDING. Admin Approve đặt User ACTIVE nhưng không xác thực email; hậu điều kiện “duyệt là đăng nhập được ngay” không đúng nếu chưa xử lý OTP.

Nguồn: [AuthService.cs](../../../RMS.BLL/Services/AuthService.cs) dòng 501–527 và ValidateEmployerApproval; [EmployerRequestController.cs](../../../RMS.Web/Areas/Admin/Controllers/EmployerRequestController.cs) Approve. Có thể làm thủ công approve trước rồi verify OTP nếu OTP còn hạn, nhưng trái luồng được mô tả và dễ hết hạn. Cần xác nhận trình tự mong muốn, không bỏ approval guard login.

## Lỗi mức P2 và khác biệt nghiệp vụ

| ID | Phát hiện | Bằng chứng / tái hiện |
| --- | --- | --- |
| ADM-08 | Không xem được giấy phép khi thẩm định company | VIEW-LICENSE FAIL: Detail trả BusinessLicenseUrl nhưng table/modal không render link, ảnh, iframe hay binding đến trường đó. [AdminEmployerModals](../../../RMS.Web/Views/Shared/Components/AdminEmployerModals/Default.cshtml) phần detail; entity đã có license URL giả hợp lệ nhưng HTML không có nó |
| ADM-09 | Tên có newline làm hỏng nút modal | Hai ca JS FAIL trên HTML render thực tế: company name/JobTitle có newline tạo string literal JS không hợp lệ. View chỉ Replace dấu nháy, chưa JSON-encode dữ liệu cho handler. [EmployerRequest view](../../../RMS.Web/Areas/Admin/Views/EmployerRequest/Index.cshtml) dòng 258; [JobReport view](../../../RMS.Web/Areas/Admin/Views/JobReport/Index.cshtml) dòng 242 |
| ADM-10 | Lịch sử quyết định report bị ghi đè và gửi notification lặp | RPT-08/RPT-09 FAIL: RESOLVED bị Dismiss đổi thành DISMISSED, lặp BlockJob tạo thêm notification; không check chỉ xử lý PENDING/không có idempotency. [JobReportController](../../../RMS.Web/Areas/Admin/Controllers/JobReportController.cs) dòng 117–193 |
| ADM-11 | Unblock có thể duyệt company chưa xét, Reject tác động company đã duyệt | EMP-15/EMP-16 FAIL: gọi UnblockCompany trên PENDING thành APPROVED, Reject trên APPROVED thành REJECTED. UI ẩn nút theo trạng thái nhưng server không kiểm precondition. [EmployerRequestController](../../../RMS.Web/Areas/Admin/Controllers/EmployerRequestController.cs) dòng 175, 256 |
| ADM-12 | Admin ReopenJob công khai tin company bị khóa | JOB-06 FAIL: không kiểm company approved/deleted trước PUBLISHED; chỉ điều chỉnh deadline. [JobApprovalController](../../../RMS.Web/Areas/Admin/Controllers/JobApprovalController.cs) dòng 94–110 |
| ADM-13 | Email duyệt gửi trước khi commit; gửi lại khi lặp request | EMP-10/EMP-11 FAIL: approve hai lần gửi hai email; giả lập Complete lỗi vẫn có email đã gửi. SMTP lỗi bị nuốt không có trạng thái retry. [EmployerRequestController](../../../RMS.Web/Areas/Admin/Controllers/EmployerRequestController.cs) dòng 153 trước 162; Reject có cùng thứ tự |
| ADM-14 | Danh sách và modal có thể hiển thị sai người quản trị company | EMP-04 FAIL: Index ưu tiên CompanyRole ADMIN, Detail lấy member đầu tiên. Nếu HR_STAFF được enumerate trước, modal “Tài khoản Quản trị DN” trả email staff. [EmployerRequestController](../../../RMS.Web/Areas/Admin/Controllers/EmployerRequestController.cs) dòng 52 so với 283 |
| ADM-15 | Thiếu giới hạn input ở action moderation | RPT-10 FAIL: adminNote 1001 ký tự vẫn qua action dù entity MaxLength1000; Reject reason cũng thiếu giới hạn server. Với EF validation/schema thực, có thể phát sinh lỗi lưu thay vì thông báo nhập liệu. [JobReportController](../../../RMS.Web/Areas/Admin/Controllers/JobReportController.cs) dòng 151; [JobReport entity](../../../RMS.Core/Entities/JobReport.cs) AdminNote. Chưa chạy SQL để xác nhận response lỗi |
| ADM-16 | Hide/Show review thiếu chống CSRF khai báo | REVIEW-05 FAIL kiểm metadata; cả hai dùng cookie/Admin, thiếu ValidateAntiForgeryToken và Program không có global AutoValidate. [CompanyReviewController](../../../RMS.Web/Controllers/CompanyReviewController.cs) dòng 166–182. Chưa gửi cross-site request qua browser; mức rủi ro tùy cookie/HTTP client |

## Điểm chưa khớp tài liệu / cần chốt chính sách

- **EMP-07:** Approve chưa tạo notification in-app như UC-A06 bước 6, dù email có gọi. Không coi “đã gửi email” là đã có notification.
- **EMP-13:** BR-A03 yêu cầu lý do từ chối bắt buộc; server tự điền lý do mẫu khi nhận blank. UI required không thay validation server.
- **EMP-14:** UC-A07 nói đổi owner INACTIVE khi reject, code chỉ đổi company. Guard Employer vẫn chặn login nên đây là khác biệt trạng thái, không mặc định là bypass đăng nhập. Candidate có membership còn yêu cầu giữ quyền Candidate, cần quyết định theo loại tài khoản.
- **EMP-09:** Company không còn representative vẫn được approve; hậu điều kiện “owner được kích hoạt” không thể đạt. Có thể là dữ liệu lỗi/legacy, chưa xác nhận tỷ lệ xảy ra thật.
- UC-A03 có API đổi mật khẩu, kiểm tra old password/OTP hợp lệ và sai/hết hạn hoạt động trong harness; chưa thấy UI đổi mật khẩu riêng cho Admin dù tài liệu nói hoàn thành.
- UC-A22 nói badge hồ sơ/báo cáo chờ xử lý; dashboard có pending companies, nhưng sidebar không có badge pending counts và dashboard không có pending report count. Chưa coi việc thiếu master-data UI là bug vì UC-A18..20 được ghi “Sẵn sàng DB”.

## Rủi ro schema chưa kiểm trên DB thật

`db.sql` không có Job_Reports và Jobs.Status CHECK chỉ nhận PUBLISHED/CLOSED/EXPIRED trong khi Admin ghi BLOCKED. Nếu DB triển khai đúng file này thì xử lý report thiếu bảng/khóa tin vi phạm constraint; chưa xác nhận DB đang chạy có script cập nhật ngoài repo hay không. Entity Company cũng có nhiều cột mở rộng không có trong db.sql. Đây là điều kiện môi trường cần xác minh, không báo là lỗi SQL đã tái hiện.

## Ma trận toàn bộ use case Admin

| Use case | Kết luận kiểm tra |
| --- | --- |
| A01 Login | Fresh Admin login và redirect/cookie principal đạt; quyền Admin tự cấp qua registration là ADM-01 |
| A02 Logout | Cookie signout được gọi; refresh session còn hiệu lực, ADM-06 |
| A03 Change password | Service/OTP đạt với input hợp lệ, chặn sai/hết hạn; thiếu revoke và UI riêng chưa thấy |
| A04 Company list/filter | Filter/status/count/search và Razor render đạt với data giả |
| A05 Legal detail | 404/mapping cơ bản đạt; sai owner ADM-14, thiếu license ADM-08 |
| A06 Approve | Cập nhật company/owner hoạt động; còn ADM-05/07/11/13 và notification thiếu |
| A07 Reject | Ghi reason/email hoạt động; blank/state/INACTIVE khác đặc tả |
| A08 Block/unblock company | Trạng thái đổi được; public/apply không bị chặn, unblock thiếu precondition |
| A09 Jobs management | Filter và render đạt; block/reopen/state chưa an toàn, ADM-03/12 |
| A10 Report list | Lỗi production wiring ADM-02; mapping/filter fake repo đạt |
| A11 Report detail | Bị ADM-02; fake repo trả detail/404 đúng |
| A12 Block report/job | Bị ADM-02; khi giả repo đủ, update/notification đạt nhưng replay/state/input lỗi |
| A13 Dismiss | Bị ADM-02; fake repo giữ job status, nhưng có thể ghi đè report đã xử lý |
| A14 User list | Role/email/deleted filter và render đạt |
| A15 Ban user | Chặn self/system-admin đúng, Candidate đổi BLOCKED; chưa revoke token |
| A16 Unban user | Đổi ACTIVE được; token cũ có thể refresh lại sau unban |
| A17 Manual activation | INACTIVE chưa verify được activate; BLOCKED cũng bị ACTIVE, ADM-05 |
| A18 Categories | Chỉ sẵn DB theo docs; chưa có CRUD Admin, không gọi hoàn thành |
| A19 Locations | Chỉ sẵn DB theo docs; chưa có CRUD Admin |
| A20 Levels | Chỉ sẵn DB theo docs; chưa có CRUD Admin |
| A21 Dashboard | Render/count baseline đạt; active jobs không xét company blocked |
| A22 Backlog badges | Pending company card có; pending report/sidebar badges chưa thấy |
| Review moderation ngoài Area | Hide/Show/rating/missing handling đạt; CSRF thiếu, ADM-16 |

## Chạy lại kiểm thử

Harness được lưu riêng tại [harness](harness/Program.cs), không thêm vào solution hoặc sửa product source. Cần .NET8-compatible SDK, package cache/NuGet cho references và Node. Trong PowerShell ở repo root:

```powershell
& ./Docs/reviews/admin-2026-12-05/harness/run-audit.ps1
```

Script tạo output dưới temp, build source hiện tại, chạy test in-memory/Razor và kiểm cú pháp handler. Không gọi Program/seed, SMTP, MinIO hoặc SQL query. Code return 0 khi harness chạy hết không có ERROR, **không có nghĩa các FAIL của sản phẩm đã được sửa**. Xem JSON PASS/FAIL và báo cáo sau mỗi lần chạy. Output temp có config do Web SDK copy và HTML chứa token test; không commit/chia sẻ output này.

## Hướng sửa được đề xuất, chưa thực hiện

Ưu tiên ADM-01/02/03/04/05/06 và luồng OTP; sau đó các precondition/idempotency, license UI/encoding, validation và schema. Cần xác nhận retention/session policy, state transitions và DB test trước khi sửa rộng. Đợt này chỉ kiểm tra và lập báo cáo, không merge/push hoặc thay dữ liệu thật.
