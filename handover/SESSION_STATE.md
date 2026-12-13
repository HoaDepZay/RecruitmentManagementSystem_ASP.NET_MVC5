# Ngữ cảnh tiếp tục công việc

Cập nhật: 2026-12-13, Asia/Bangkok.

## Mục tiêu / trạng thái

Đã hoàn tất xử lý **23 hạng mục sửa lỗi & bổ sung tính năng** cùng đợt **clean code** (loại bỏ biến thừa `roleSubtitle`, dọn `using` trùng trong 7 controller đã chỉnh, tách helper `ValidateOfferEligibility` trong `ApplicationService.cs`) trên solution ASP.NET MVC 5 (`D:\RecruitmentManagementSystem\RMS2.slnx`).
Build `Debug` với `/p:MvcBuildViews=true` đã pass **0 Error(s)** (`RMS.Core`, `RMS.DAL`, `RMS.BLL`, `RMS.Web`) và IIS Express đã khởi động lại trên `http://localhost:57791/`.
- **Build & View Precompile:** `MSBuild.exe RMS2.slnx /p:Configuration=Debug /p:MvcBuildViews=true /t:Build /m /v:m` hoàn tất với **0 lỗi** (code C# và toàn bộ Razor Views).
- **Database Migration:** Đã cập nhật `CK_Applications_Status` (`PENDING, VIEWED, INTERVIEW, OFFERED, HIRED, REJECTED`), tạo bảng `dbo.Penalty_Appeals`, và thêm cột `PermissionsJson` vào `dbo.Company_Members` trên cả 2 DB (`DefaultConnection` và `LocalConnection`).
- **Runtime Check:** Đã khởi chạy IIS Express tại `http://localhost:57791/`. Kiểm thử trình duyệt xác nhận `/`, `/Auth/Login`, `/Job`, `/Company` trả về **HTTP 200 OK**. Các trang `/Admin/*`, `/Employer/*`, `/Candidate/*` đã biên dịch sạch nhưng chưa test E2E sau đăng nhập trong trình duyệt (do chưa có thông tin đăng nhập Admin/Employer/Candidate trong phiên trình duyệt).

## Yêu cầu và ràng buộc đang giữ

- Nhiệm vụ hiện tại là kiểm tra Admin, xác định lỗi; không tự biến thành sửa rộng/đổi schema.
- Giữ mọi source diff có sẵn; không reset/commit/push. Không xuất secrets.
- Dùng AGENTS+context-checkpoint lưu sau mỗi yêu cầu và tại mốc dài.
- Skill context-checkpoint chỉ local repository, chưa cài global/hook. Catalog phiên này đã nhận skill; validator chính thức thiếu PyYAML.

## Bối cảnh dự án

- Local main, HEAD ban đầu d1a4e9a; 14 tracked file có diff và untracked Security/aspnetcore-run-rebuild trước audit. Xem handover/VERIFICATION.md, không ghi đè.
- ASP.NET Core MVC .NET8, Core/DAL/BLL/Web, EF6 6.4.4. Docs cũ có MVC5/.NET Framework.
- Source đang có quyền kép Candidate+Employer, tự rời công ty/cookie validation, company completion và Google config chưa commit.
- Candidate được mời giữ quyền Candidate; phương án chuyển role cũ đã bị thay. User đã bỏ global loading sau khi thử spinner/skeleton.
- Google keys ở appsettings là lựa chọn user trong chat cũ; không tự đổi nơi lưu, không chép giá trị vào docs.
- Bộ bàn giao A–J hoàn tất trước audit; index `Docs/handover/README.md`, hướng dẫn `handover/QUICK_START.md`.

## Audit Admin đã thực hiện

- Đọc 5 controllers Admin, models, toàn bộ view/modal/layout liên quan, Auth/cookie/password, root review moderation, services public/Employer chịu tác động và docs Admin.
- Harness tham chiếu source Web hiện tại, repository/email giả, actual UnitOfWork cho wiring; không chạy Program sản phẩm/DbSeeder, không query DB/SMTP/MinIO.
- Build Web/references+harness cô lập: 0 warning, 0 error. Restore tuần tự -m:1 đạt; lần đầu restore không chẩn đoán. Không đổi output server IDE.
- Kết quả cuối: 80 ca C#/Razor, 49 PASS / 31 FAIL theo kỳ vọng / 0 ERROR. FAIL không bằng số bug độc lập; có khác biệt docs được tách riêng.
- Render 5 Razor view thành công; 4 JS handler checks: 2 thường PASS, 2 tên newline FAIL. Chưa dùng browser để kiểm pixel/CDN.
- Script `Docs/reviews/admin-2026-12-05/harness/run-audit.ps1` đã chạy lại đạt thực thi và tái lập kết quả. Exit 0 chỉ xác nhận harness chạy hết, không khẳng định mọi test PASS.
- Lưu REPORT.md, TEST_RESULTS.md, admin-audit-results.json, handler-results.json và harness sources dưới cùng thư mục audit.
- Hash 226 file C#/Razor sản phẩm trước/sau không đổi; links và secret scan file mới không có phát hiện. Không commit/push.

## Nhóm lỗi ưu tiên đã tái hiện

1. ADM-01: public registration có thể register/verify/login lấy ADMIN.
2. ADM-02: UnitOfWork.JobReports không khởi tạo, actual report Index NullReference.
3. ADM-03: Employer republish tin BLOCKED trực tiếp hoặc qua CLOSED.
4. ADM-04: khóa company không ẩn public search/ngăn apply, dashboard vẫn đếm job active.
5. ADM-05: VerifyEmail/Approve đổi user BLOCKED thành ACTIVE.
6. ADM-06: logout/đổi password/ban không revoke refresh; token cũ refresh được sau ban/unban.
7. ADM-07: VerifyRegisterOtp chặn company PENDING trước verify, trái luồng OTP trước approval.

ADM-08..16 gồm thiếu license UI, handler newline SyntaxError, report state/replay, company transitions, admin reopen blocked company, email-before-commit/lặp, owner mismatch, max length validation và review CSRF. Xem REPORT để biết mức bằng chứng và điều kiện; không suy ra mọi FAIL là lỗ hổng đã khai thác qua HTTP.

## Chưa xác minh / cần chốt trước sửa rộng

- SQL schema/version thật (Job_Reports thiếu trong db.sql, Jobs CHECK thiếu BLOCKED), test environment và E2E HTTP/cookie/CSRF/SQL.
- SMTP delivery/MinIO/Google Console, production deployment/backup/timezone, branch protection remote.
- Policy revoke sessions, INACTIVE khi reject, notification approval, preconditions và license/role privacy còn khác docs.
- Master data UC-A18..20 chỉ sẵn DB theo docs; chưa có CRUD Admin. Change-password API có, UI Admin riêng chưa thấy; sidebar/report pending badge chưa có.

## Tiếp tục

Đọc REPORT và TEST_RESULTS trước khi sửa, xác nhận phạm vi user mới, giữ source diff. Khi được yêu cầu sửa, tái dùng harness để hồi quy và xác nhận schema/test env; đừng chạy seed trên DB chưa xác định. Cập nhật checkpoint sau mỗi yêu cầu.
