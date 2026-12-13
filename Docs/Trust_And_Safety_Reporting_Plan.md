# Kế hoạch Triển khai: Hệ thống Báo cáo Vi phạm, Chống Lừa đảo & Bảo vệ Ứng viên (Trust & Safety)

> **Mục tiêu:** Nâng cấp cơ chế báo cáo hiện có (`Job_Reports`) thành hệ thống **Trust & Safety** hoàn chỉnh cho NexusTalent: hỗ trợ ứng viên tố cáo cả **Tin tuyển dụng** lẫn **Doanh nghiệp** lừa đảo/đa cấp/thu phí trái phép kèm bằng chứng; tự động tạm ẩn khi vượt ngưỡng rủi ro; trang bị quy trình xử lý 3 cấp độ kèm khóa dây chuyền & Blacklist cho Admin; và chủ động cảnh báo ngược lại cho các ứng viên đã nộp hồ sơ.

---

## 1. Hiện trạng Hệ thống & Khoảng trống cần Giải quyết

| Thành phần hiện có | Giới hạn hiện tại | Hướng nâng cấp trong Plan |
| :--- | :--- | :--- |
| `RMS.Core/Entities/JobReport.cs` (`Job_Reports`) | Chỉ report được `JobId`, chưa report được trực tiếp `CompanyId`. | Mở rộng hỗ trợ `TargetType` (`JOB` / `COMPANY`) và `CompanyId`. |
| `RMS.Web/Controllers/JobController.cs` (`Report`) | Chỉ nhận text lý do + mô tả; chưa cho đính kèm ảnh bằng chứng, chưa chống spam report. | Thêm upload ảnh bằng chứng (`Report_Evidences`), kiểm tra trùng lặp, chấm điểm tin cậy (`TrustScore`). |
| `RMS.Web/Areas/Admin/Controllers/JobReportController.cs` | Chỉ mới có `BlockJob` (khóa 1 tin lẻ) và `Dismiss`; chưa gom nhóm theo đối tượng, logic nằm trực tiếp ở Controller. | Tách nghiệp vụ xuống `RMS.BLL` (`TrustSafetyService`), gom nhóm Master–Detail theo đối tượng bị report, bổ sung khóa dây chuyền Doanh nghiệp & Blacklist. |
| Phía Ứng viên (`Candidate`) | Chưa có trang xem lại các báo cáo đã gửi; chưa được cảnh báo nếu tin mình vừa nộp CV bị phát hiện lừa đảo. | Thêm trang `/Candidate/Dashboard/MyReports` và cơ chế gửi cảnh báo khẩn tự động tới ứng viên đã apply. |

---

## 2. Thiết kế Nghiệp vụ Chi tiết (5 Trụ cột)

### 2.1. Báo cáo Đa đối tượng & Đính kèm Bằng chứng (Evidence-based Reporting)
- **Điểm kích hoạt (Entry Points):**
  1. Trang chi tiết việc làm (`/Job/Detail/{id}`): Nút **Báo cáo tin tuyển dụng**.
  2. Trang chi tiết doanh nghiệp (`/Company/Detail/{id}`): Nút **Báo cáo doanh nghiệp** (dùng cho công ty ma, đa cấp, mạo danh).
- **Danh mục lý do chuẩn hóa cho Anti-Scam:**
  - `SCAM_FEES`: Thu phí giữ chỗ, phí hồ sơ, đồng phục, đặt cọc, đào tạo trả phí.
  - `MLM`: Đa cấp biến tướng, lôi kéo xây dựng hệ thống / bán hàng đa cấp trá hình.
  - `FAKE_IDENTITY`: Mạo danh thương hiệu lớn, dùng Mã số thuế / địa chỉ giả.
  - `BAIT_AND_SWITCH`: Treo "việc nhẹ lương cao", thực chất ép làm việc khác hoặc telesale bất hợp pháp.
  - `DATA_HARVEST`: Yêu cầu cung cấp trái phép CCCD, tài khoản ngân hàng, OTP, ví điện tử.
  - `INACCURATE` / `INAPPROPRIATE` / `EXPIRED` / `OTHER`: Các lý do vi phạm nội dung thông thường.
- **Bằng chứng & Thông tin bổ sung:**
  - Upload tối đa **5 ảnh** chụp màn hình (tin nhắn Zalo/Telegram đòi chuyển khoản, giấy thu phí, hợp đồng mờ ám; định dạng `JPG/PNG/WEBP`, tối đa `5MB/ảnh`, lưu qua `MinioStorageService`).
  - Trường tùy chọn: **SĐT / Tài khoản liên hệ của đối tượng lừa đảo** (`SuspectContact` — VD: số Zalo/Telegram) để phục vụ tra cứu chéo và Blacklist.
  - Hiển thị **Banner khuyến cáo an toàn** ngay trong modal Report (*"NexusTalent nghiêm cấm nhà tuyển dụng thu phí ứng viên dưới mọi hình thức..."*).

### 2.2. Chống Spam Report, Chấm điểm Tin cậy & Tự động Tạm ẩn (Auto-Quarantine)
- **Chống đối thủ chơi xấu (Anti-Abuse):**
  - Tài khoản đã đăng nhập chỉ được gửi **1 báo cáo / 1 đối tượng trong vòng 7 ngày**; giới hạn tối đa **5 báo cáo / ngày / user**.
  - Khách vãng lai (nếu cho phép) bị giới hạn theo Email/IP và có trọng số tin cậy thấp hơn.
- **Trọng số Tin cậy (`TrustWeight`):**
  - Tài khoản `Candidate` **đã từng nộp hồ sơ (`Application`)** vào tin/công ty đó: `+3 điểm`.
  - Tài khoản đã xác thực Email (`IsEmailVerified = true`): `+2 điểm`.
  - Tài khoản thường / mới tạo hoặc khách vãng lai: `+1 điểm`.
- **Quét từ khóa Rủi ro cao (Keyword Red-flag):**
  - Tự động quét nội dung mô tả báo cáo (và nội dung tin tuyển dụng) theo bộ từ khóa nhạy cảm (*"đặt cọc", "phí giữ chỗ", "phí hồ sơ", "chuyển khoản", "Telegram", "việc nhẹ lương cao", "hoa hồng hệ thống", "cộng tác viên nạp tiền"*). Nếu khớp -> gắn cờ `IsHighRisk = true` và badge **`Rủi ro cao`**.
- **Cơ chế Tạm ẩn Tự động (Circuit Breaker / Auto-Quarantine):**
  - Khi một Tin tuyển dụng hoặc Doanh nghiệp đạt ngưỡng (VD: **từ `>= 3` báo cáo độc lập từ các user khác nhau** hoặc **tổng `TrustWeight >= 7`** trong vòng 48 giờ, hoặc có ít nhất 2 báo cáo `SCAM_FEES`/`MLM`/`DATA_HARVEST` kèm ảnh bằng chứng):
    - Hệ thống tự động chuyển trạng thái đối tượng sang **`UNDER_REVIEW`** (tạm ẩn khỏi kết quả tìm kiếm Public `/Job`, `/Company` và các section đề xuất trên Trang chủ).
    - Tạo thông báo ưu tiên cao cho Admin/Moderator xử lý ngay, tránh thêm ứng viên khác bị lừa trong lúc chờ duyệt.

### 2.3. Quy trình Xử lý 3 Cấp độ của Admin (Master–Detail & Cascading Actions)
Áp dụng chuẩn **Master–Detail + Clickable Card/Row** tại `/Admin/JobReport`:
- **Gom nhóm báo cáo ở màn hình Danh sách (`Index`):**
  - Hiển thị danh sách gom theo **Đối tượng bị report** (VD: *Công ty X — 8 báo cáo chờ xử lý — Tag: Rủi ro cao / Đang tạm ẩn*), hỗ trợ lọc theo Trạng thái (`PENDING`, `UNDER_REVIEW`, `RESOLVED`, `DISMISSED`), Loại đối tượng (`JOB` / `COMPANY`), Mức rủi ro, Tìm kiếm & Phân trang.
  - Click vào cả dòng/card -> mở trang **`/Admin/JobReport/TargetDetail?type=JOB&id=...`** (hoặc `type=COMPANY&id=...`).
- **Trang Chi tiết Xử lý (`TargetDetail`):**
  - Hiển thị thông tin Tin/Doanh nghiệp (kèm MST, lịch sử các lần bị report trước đây), danh sách toàn bộ các báo cáo gộp lại, **Gallery xem phóng to ảnh bằng chứng**, và **3 mức xử lý**:
    1. **Mức 1 — Khóa Tin vi phạm (`BlockJob`):**
       - Đặt `Job.Status = "BLOCKED"`.
       - Tự động vô hiệu hóa/gỡ tin khỏi `JobPlacements` (Top/Section).
       - Cập nhật toàn bộ báo cáo `PENDING` của tin đó thành `RESOLVED`.
       - Gửi thông báo cảnh báo cho NTD và thông báo kết quả cho người báo cáo.
    2. **Mức 2 — Khóa Toàn bộ Doanh nghiệp & Blacklist (`BlockCompanyCascade`):**
       - Khóa doanh nghiệp (`Company.Status = "BLOCKED"`).
       - Khóa hàng loạt **toàn bộ tin tuyển dụng** của công ty (`Jobs.Status = "BLOCKED"`).
       - Gỡ toàn bộ `CompanyPlacements` và `JobPlacements` khỏi các Section nổi bật.
       - Hủy/tạm dừng gói `CompanySubscription` đang hoạt động của doanh nghiệp.
       - Ghi nhận `TaxCode`, `EmailDomain` (nếu không phải domain công cộng như `gmail.com`), và `SuspectContact` vào bảng **`Entity_Blacklists`**.
    3. **Mức 3 — Bác bỏ / Khôi phục (`DismissReports`):**
       - Đánh dấu các báo cáo là `DISMISSED` kèm ghi chú.
       - Nếu đối tượng đang ở trạng thái `UNDER_REVIEW` (do Auto-Quarantine), tự động khôi phục lại `PUBLISHED` / `APPROVED`.

### 2.4. Bảo vệ & Minh bạch ngược lại cho Ứng viên (Candidate Trust Loop)
- **Cảnh báo khẩn tự động cho ứng viên đã nộp CV:**
  - Khi Admin thực thi **Mức 1** hoặc **Mức 2** với các lý do thuộc nhóm lừa đảo (`SCAM_FEES`, `MLM`, `FAKE_IDENTITY`, `DATA_HARVEST`, `BAIT_AND_SWITCH`):
    - Hệ thống truy vấn toàn bộ ứng viên có đơn ứng tuyển (`Applications`) vào tin/công ty đó (trong 30 ngày gần nhất).
    - Tự động gửi **Notification trong hệ thống + Email cảnh báo khẩn**: thông báo tin/công ty vừa bị khóa do dấu hiệu vi phạm, khuyến cáo ứng viên **không chuyển khoản đặt cọc, không cung cấp CCCD/OTP** và ngừng tương tác nếu bị đòi phí.
- **Trang "Báo cáo của tôi" (`/Candidate/Dashboard/MyReports`):**
  - Thêm mục menu trong Area `Candidate` (kèm phân trang & click xem chi tiết) để ứng viên theo dõi các báo cáo mình đã gửi, trạng thái (`Đang chờ`, `Đang tạm ẩn xác minh`, `Đã xử lý & gỡ bỏ`, `Đã bác bỏ`) và phản hồi từ BQT.

### 2.5. Blacklist & Thống kê Trust & Safety
- **Chặn tái phạm tại bước Đăng ký / Tạo doanh nghiệp:**
  - Khi NTD đăng ký mới hoặc cập nhật `TaxCode`, kiểm tra đối chiếu bảng `Entity_Blacklists` (`IsActive = true`). Nếu trùng `TaxCode` đã bị khóa vì lừa đảo -> từ chối đăng ký ngay và ghi log cảnh báo Admin.
- **Thống kê rủi ro trên Admin Dashboard:**
  - Bổ sung widget/thống kê số lượng báo cáo theo nhóm lý do (`SCAM_FEES`, `MLM`...), số đối tượng đang `UNDER_REVIEW` và số tài khoản trong Blacklist.

---

## 3. Thiết kế Cơ sở Dữ liệu (Database Schema)

Thực hiện qua DDL idempotent trong `DbSeeder.cs` (giữ nguyên bảng `Job_Reports` hiện có và mở rộng để tương thích ngược hoàn toàn):

1. **Mở rộng bảng `Job_Reports`:**
   - `TargetType NVARCHAR(20) NOT NULL DEFAULT 'JOB'` (`JOB` / `COMPANY`)
   - `CompanyId INT NULL` *(FK -> `Companies.Id`, tự động điền cả khi report Job để tiện gom nhóm)*
   - `SuspectContact NVARCHAR(255) NULL` *(SĐT / Zalo / Telegram đối tượng liên hệ)*
   - `TrustWeight INT NOT NULL DEFAULT 1`
   - `IsHighRisk BIT NOT NULL DEFAULT 0`
   - `MatchedKeywords NVARCHAR(500) NULL`
   - `ReviewedByUserId INT NULL` *(Lưu Admin/Staff nào đã xử lý)*
   - `ActionTaken NVARCHAR(50) NULL` (`NONE`, `BLOCK_JOB`, `BLOCK_COMPANY_BLACKLIST`, `DISMISSED`)
2. **Bảng mới `Report_Evidences`:**
   - `Id`, `ReportId (FK -> Job_Reports)`, `FileUrl`, `FileName`, `CreatedAt`.
3. **Bảng mới `Entity_Blacklists`:**
   - `Id`, `EntityType` (`TAX_CODE`, `EMAIL_DOMAIN`, `PHONE_ZALO`), `EntityValue`, `Reason`, `SourceCompanyId (NULL)`, `CreatedByUserId`, `IsActive (BIT)`, `CreatedAt`, `ExpiresAt (NULL)`.
4. **Cập nhật trạng thái hỗ trợ Auto-Quarantine:**
   - Bổ sung nhận diện trạng thái `UNDER_REVIEW` cho `Jobs.Status` và `Companies.Status` trong các truy vấn lọc Public (`JobService.SearchPublicJobsAsync`, `CompanyController`, `HomeController`).

---

## 4. Kiến trúc Code & Tích hợp Phân quyền (PBAC)

### 4.1. Tầng Core & DAL (`RMS.Core`, `RMS.DAL`)
- Cập nhật `JobReport.cs`, thêm `ReportEvidence.cs`, `EntityBlacklist.cs`.
- Cập nhật `AppDbContext`, `IUnitOfWork`, `UnitOfWork` (thêm `ReportEvidences`, `EntityBlacklists`).

### 4.2. Tầng BLL (`RMS.BLL`)
- Tạo `ITrustSafetyService` / `TrustSafetyService` (di chuyển và mở rộng toàn bộ nghiệp vụ xử lý report từ `JobReportController` về BLL đúng chuẩn kiến trúc):
  - `SubmitReportAsync(...)`: Validate chống spam, upload ảnh bằng chứng qua `MinioStorageService`, tính `TrustWeight`, quét từ khóa rủi ro, và kiểm tra ngưỡng **Auto-Quarantine**.
  - `GetGroupedReportTargetsAsync(...)` & `GetTargetReportDetailAsync(...)`: Gom nhóm báo cáo theo Tin/Công ty cho Admin.
  - `BlockJobFromReportsAsync(...)`: Khóa tin + gỡ `JobPlacements` + cảnh báo ứng viên đã apply.
  - `BlockCompanyCascadeAsync(...)`: Khóa công ty + khóa hàng loạt tin + gỡ Placements + hủy Subscription + thêm Blacklist + cảnh báo ứng viên.
  - `DismissTargetReportsAsync(...)`: Bác bỏ báo cáo + mở lại nếu đang `UNDER_REVIEW`.
  - `GetCandidateReportsAsync(int userId, int page)`: Lấy lịch sử báo cáo cho Candidate.
  - `IsBlacklistedAsync(string taxCode, string email)`: Kiểm tra Blacklist khi đăng ký NTD.

### 4.3. Tầng Web & PBAC (`RMS.Web`)
- **Tích hợp PBAC (`DbSeeder` & `[RequirePermission]`):**
  - Tận dụng 2 quyền sẵn có: `REPORT.VIEW` (xem danh sách & chi tiết bằng chứng), `REPORT.RESOLVE` (khóa tin lẻ, bác bỏ báo cáo).
  - Bổ sung 1 quyền nhạy cảm mới trong catalog `Permissions`: **`REPORT.BLACKLIST_COMPANY`** (khóa dây chuyền toàn bộ Doanh nghiệp & quản lý danh sách Blacklist).
- **Views cần thêm/nâng cấp:**
  - Modal Report nâng cấp ở `Views/Job/Detail.cshtml` và `Views/Company/Detail.cshtml` (có chọn lý do Anti-Scam, upload ảnh bằng chứng, cảnh báo an toàn).
  - `Areas/Admin/Views/JobReport/Index.cshtml` (danh sách gom nhóm chuẩn Clickable Row/Card) & `TargetDetail.cshtml` (xem gallery bằng chứng + 3 mức xử lý).
  - `Areas/Admin/Views/Blacklist/Index.cshtml` (quản lý danh sách MST/SĐT/Domain bị chặn — thuộc nhóm `Kiểm duyệt sàn`).
  - `Areas/Candidate/Views/Dashboard/MyReports.cshtml` (theo dõi báo cáo của ứng viên).

---

## 5. Lộ trình Triển khai Đề xuất (4 Giai đoạn)

1. **Giai đoạn 1 — Schema, Entities & Service nền tảng (`Core` / `DAL` / `BLL`):**
   - Cập nhật `JobReport`, thêm `ReportEvidence` & `EntityBlacklist`, cập nhật `DbSeeder` (DDL idempotent + thêm quyền `REPORT.BLACKLIST_COMPANY`).
   - Xây dựng `TrustSafetyService` (chống spam, chấm điểm tin cậy, quét từ khóa, Auto-Quarantine `UNDER_REVIEW`).
2. **Giai đoạn 2 — Luồng Gửi Báo cáo & Bằng chứng phía Public (`Job` & `Company`):**
   - Nâng cấp modal báo cáo ở `/Job/Detail/{id}` và bổ sung nút + modal báo cáo doanh nghiệp tại `/Company/Detail/{id}` (hỗ trợ upload tối đa 5 ảnh).
   - Cập nhật bộ lọc Public ẩn tin/công ty đang `UNDER_REVIEW`.
3. **Giai đoạn 3 — Trang Xử lý Gom nhóm 3 Cấp độ & Blacklist phía Admin:**
   - Nâng cấp `JobReportController` (chuyển sang chuẩn Master–Detail `Index` + `TargetDetail`, xem bằng chứng, thực thi `BlockJob`, `BlockCompanyCascade`, `Dismiss`).
   - Xây dựng `BlacklistController` (`/Admin/Blacklist`) và tích hợp kiểm tra Blacklist vào luồng đăng ký NTD (`AuthService`).
4. **Giai đoạn 4 — Vòng lặp Bảo vệ Ứng viên (`Candidate Trust Loop`) & Thống kê:**
   - Triển khai gửi Notification + Email cảnh báo khẩn cho các ứng viên đã apply khi tin/công ty bị khóa vì lừa đảo/đa cấp.
   - Thêm trang `/Candidate/Dashboard/MyReports` cho ứng viên.
