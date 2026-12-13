# Kế hoạch Nghiệp vụ: Quản lý Đề xuất (Top / Section) & Gói Subscription Nhà tuyển dụng

> [!NOTE]
> Tài liệu này thiết kế trọn bộ kiến trúc từ **kiểm soát hiển thị (Admin Curation)** đến **thương mại hóa bằng gói dịch vụ (Employer Subscription)** trên nền tảng **NexusTalent (ASP.NET Core 8 + EF6)**.

---

## 1. Bối cảnh & Mục tiêu nghiệp vụ

### Hiện trạng hệ thống
- Trang chủ ([Home/Index.cshtml](file:///d:/RecruitmentManagementSystem/RMS.Web/Views/Home/Index.cshtml)) hiện có 3 vùng hiển thị dữ liệu động:
  1. **Việc làm tốt nhất (`BestJobs`)**
  2. **Việc làm hấp dẫn (`AttractiveJobs`)**
  3. **Thương hiệu lớn (`HomeTopBrands`)**
- Hiện tại [HomeController.cs](file:///d:/RecruitmentManagementSystem/RMS.Web/Controllers/HomeController.cs), `JobService.SearchPublicJobsAsync` và [CompanyController.cs](file:///d:/RecruitmentManagementSystem/RMS.Web/Controllers/CompanyController.cs) đang lấy dữ liệu theo thứ tự mặc định (`CreatedAt DESC` hoặc mức lương), chưa có cơ chế:
  - Chỉ định **tin nào** được ghim lên Top hoặc xuất hiện ở **Section nào**.
  - Chỉ định **nhà tuyển dụng nào** được vào Section Thương hiệu lớn / Đối tác nổi bật / Top đầu trang `/Company`.
  - Quản lý **gói cước (Subscription)** để nhà tuyển dụng tự mua/nâng cấp quyền đẩy tin lên Top.

### Mục tiêu
1. **Ngắn hạn (Kiểm soát sàn):** Admin toàn quyền điều phối tin tuyển dụng và nhà tuyển dụng vào đúng Section, sắp xếp thứ tự ưu tiên (`Priority`), gắn nhãn nổi bật (`HOT`, `TUYỂN GẤP`, `TOP BRAND`) và hẹn ngày hết hạn hiển thị.
2. **Dài hạn (Thương mại hóa):** Xây dựng hệ thống **Gói dịch vụ (Subscription Plans)** giúp Nhà tuyển dụng đăng ký gói (`Free`, `Pro`, `Enterprise`) để nhận lượt **Đẩy Top (Boost)** và slot xuất hiện ở các Section VIP; Admin quản lý gói, duyệt kích hoạt/gia hạn và theo dõi doanh thu.

---

## 2. Thiết kế Cơ sở dữ liệu (Database Schema)

Đề xuất mô hình tách bảng **Placement** (thay vì chỉ gắn 1 cờ `IsFeatured` cứng trên `Jobs`/`Companies`) để **một tin hoặc một công ty có thể xuất hiện ở nhiều Section khác nhau với thứ tự ưu tiên và thời hạn riêng**.

### A. Nhóm bảng Đề xuất & Phân bổ Section (Admin Curation)

#### 1. `PlacementSections` (Danh mục các Section trên hệ thống)
| Cột | Kiểu dữ liệu | Mô tả |
|---|---|---|
| `Id` | `int` (PK) | Khóa chính |
| `Code` | `nvarchar(50)` (Unique) | Mã định danh: `HOME_BEST_JOBS`, `HOME_ATTRACTIVE_JOBS`, `SEARCH_JOB_TOP`, `HOME_TOP_BRANDS`, `COMPANY_FEATURED` |
| `Name` | `nvarchar(150)` | Tên hiển thị cho Admin (vd: "Trang chủ - Việc làm tốt nhất") |
| `TargetType` | `nvarchar(20)` | `JOB` hoặc `COMPANY` |
| `MaxSlots` | `int` | Số lượng tối đa hiển thị trong Section (vd: `12`, `8`, `0` = không giới hạn) |
| `IsActive` | `bit` | Bật/tắt Section |

#### 2. `JobPlacements` (Ghim & phân bổ Tin tuyển dụng vào Section)
| Cột | Kiểu dữ liệu | Mô tả |
|---|---|---|
| `Id` | `int` (PK) | Khóa chính |
| `JobId` | `int` (FK -> `Jobs`) | Tin tuyển dụng được đề xuất |
| `SectionId` | `int` (FK -> `PlacementSections`) | Section đích |
| `Priority` | `int` | Độ ưu tiên sắp xếp (số càng lớn càng lên đầu, mặc định `100` cho Admin, `50` cho Subscription Boost) |
| `BadgeText` | `nvarchar(30)` | Nhãn hiển thị tùy chọn: `HOT`, `GẤP`, `TOP`, `ĐỀ XUẤT` |
| `BadgeColor` | `nvarchar(20)` | `rose`, `amber`, `emerald`, `indigo` |
| `Source` | `nvarchar(30)` | `ADMIN_MANUAL` (Admin ghim) hoặc `SUBSCRIPTION_BOOST` (NTD dùng lượt Boost) |
| `StartAt` | `datetime` | Thời điểm bắt đầu hiệu lực |
| `EndAt` | `datetime?` | Thời điểm tự động hạ khỏi Top/Section (`null` = vô thời hạn) |
| `IsActive` | `bit` | Trạng thái kích hoạt |
| `CreatedByUserId` | `int?` | Admin hoặc HR thao tác |
| `CreatedAt` | `datetime` | Ngày tạo |

#### 3. `CompanyPlacements` (Ghim & phân bổ Nhà tuyển dụng vào Section)
| Cột | Kiểu dữ liệu | Mô tả |
|---|---|---|
| `Id` | `int` (PK) | Khóa chính |
| `CompanyId` | `int` (FK -> `Companies`) | Doanh nghiệp được đề xuất |
| `SectionId` | `int` (FK -> `PlacementSections`) | Section đích (`HOME_TOP_BRANDS`, `COMPANY_FEATURED`,...) |
| `Priority` | `int` | Độ ưu tiên sắp xếp |
| `BadgeText` | `nvarchar(30)` | Vd: `TOP BRAND`, `ĐỐI TÁC VIP`, `PRO` |
| `Source` | `nvarchar(30)` | `ADMIN_MANUAL` hoặc `SUBSCRIPTION_PERK` |
| `StartAt` | `datetime` | Ngày bắt đầu |
| `EndAt` | `datetime?` | Ngày hết hạn |
| `IsActive` | `bit` | Trạng thái |
| `CreatedByUserId` | `int?` | Người tạo |
| `CreatedAt` | `datetime` | Ngày tạo |

---

### B. Nhóm bảng Gói dịch vụ & Subscription (Monetization)

#### 4. `SubscriptionPlans` (Cấu hình các gói dịch vụ)
| Cột | Kiểu dữ liệu | Mô tả |
|---|---|---|
| `Id` | `int` (PK) | Khóa chính |
| `Code` | `nvarchar(30)` (Unique) | `FREE`, `GROWTH`, `PRO`, `ENTERPRISE` |
| `Name` | `nvarchar(100)` | Tên gói hiển thị |
| `Description` | `nvarchar(500)` | Mô tả ngắn |
| `PriceMonthly` | `decimal(18,2)` | Giá theo tháng (VNĐ) |
| `DurationDays` | `int` | Chu kỳ gói (30 ngày, 90 ngày, 365 ngày) |
| `MaxActiveJobs` | `int` | Số tin tuyển dụng được mở cùng lúc |
| `BoostCreditsPerCycle` | `int` | Số lượt Đẩy Top tin tuyển dụng được cấp mỗi chu kỳ |
| `BoostDurationDays` | `int` | Mỗi lượt Boost giữ tin trên Top bao nhiêu ngày (vd: `7` ngày) |
| `FeaturedCompanySlot` | `bit` | Có được vào section Thương hiệu lớn / NTD nổi bật không |
| `BadgeLabel` | `nvarchar(30)` | Huy hiệu gắn lên hồ sơ công ty (vd: `Verified Pro`) |
| `IsActive` | `bit` | Còn mở bán hay không |
| `DisplayOrder` | `int` | Thứ tự hiển thị bảng giá |

#### 5. `CompanySubscriptions` (Gói đang sử dụng của từng Doanh nghiệp)
| Cột | Kiểu dữ liệu | Mô tả |
|---|---|---|
| `Id` | `int` (PK) | Khóa chính |
| `CompanyId` | `int` (FK -> `Companies`) | Doanh nghiệp sở hữu |
| `PlanId` | `int` (FK -> `SubscriptionPlans`) | Gói đang dùng |
| `Status` | `nvarchar(20)` | `PENDING`, `ACTIVE`, `EXPIRED`, `CANCELLED` |
| `StartDate` | `datetime` | Ngày bắt đầu hiệu lực |
| `EndDate` | `datetime` | Ngày hết hạn |
| `RemainingBoosts` | `int` | Số lượt Đẩy Top còn lại trong kỳ |
| `AutoRenew` | `bit` | Tự gia hạn (mặc định `false`) |
| `ApprovedByAdminId` | `int?` | Admin duyệt kích hoạt (nếu chuyển khoản/cấp tay) |
| `Note` | `nvarchar(500)` | Ghi chú nội bộ |
| `CreatedAt` | `datetime` | Ngày tạo |

#### 6. `SubscriptionTransactions` (Lịch sử thanh toán / cấp gói)
| Cột | Kiểu dữ liệu | Mô tả |
|---|---|---|
| `Id` | `int` (PK) | Khóa chính |
| `CompanyId` | `int` (FK -> `Companies`) | Doanh nghiệp |
| `PlanId` | `int` (FK -> `SubscriptionPlans`) | Gói mua |
| `SubscriptionId` | `int?` (FK -> `CompanySubscriptions`) | Bản ghi subscription tạo ra |
| `Amount` | `decimal(18,2)` | Số tiền thực thu (`0` nếu Admin cấp tặng) |
| `PaymentMethod` | `nvarchar(30)` | `ADMIN_GRANT`, `BANK_TRANSFER`, `VNPAY`, `MOMO` |
| `TransactionCode` | `nvarchar(100)` | Mã tham chiếu chuyển khoản / cổng thanh toán |
| `Status` | `nvarchar(20)` | `PENDING`, `PAID`, `FAILED`, `REFUNDED` |
| `ProofImageUrl` | `nvarchar(500)` | Ảnh ủy nhiệm chi (nếu NTD chuyển khoản thủ công) |
| `CreatedAt` | `datetime` | Thời điểm tạo giao dịch |
| `PaidAt` | `datetime?` | Thời điểm xác nhận thanh toán |

#### 7. `JobBoostLogs` (Lịch sử tiêu dùng lượt Đẩy Top)
- Ghi lại mỗi lần NTD bấm "Đẩy Top" cho 1 Job: `Id`, `CompanyId`, `JobId`, `SubscriptionId`, `PlacementId`, `UsedByUserId`, `CreatedAt`, `ExpiresAt`. Giúp Admin & NTD đối soát minh bạch lượt Boost đã dùng.

---

## 3. Thuật toán Xếp hạng & Quy tắc Hiển thị (Ranking Engine)

Để đảm bảo không xung đột giữa **Admin ghim tay**, **NTD trả phí Boost** và **tin tự nhiên**, hệ thống áp dụng công thức sắp xếp thống nhất ở `JobService` và `HomeController`:

1. **Điều kiện lọc bắt buộc (Eligibility Gate):**
   - Job phải có `Status == "PUBLISHED"`, `!IsDeleted`, `Deadline >= Today`.
   - Company chủ quản phải có `Status == "APPROVED"`, `!IsDeleted`.
   - *Lưu ý:* Nếu Admin khóa Job (`BLOCKED`) hoặc khóa Company, các bản ghi `JobPlacements`/`CompanyPlacements` liên quan lập tức bị bỏ qua khi query (hoặc tự động set `IsActive = false`).
2. **Thứ tự ưu tiên trong từng Section (Trang chủ):**
   - Tầng 1: Các item có `Placement` hợp lệ (`IsActive == true`, `StartAt <= Now`, `EndAt == null || EndAt >= Now`) thuộc đúng `SectionCode` -> sắp xếp theo `Priority DESC`, sau đó `CreatedAt DESC`.
   - Tầng 2 (Fallback lấp đầy `MaxSlots`): Nếu số lượng item được ghim chưa đủ `MaxSlots`, hệ thống tự động điền thêm các tin/công ty tự nhiên đạt chuẩn (tin mới nhất hoặc lương cao nhất) để giao diện Trang chủ không bao giờ bị trống.
3. **Thứ tự ưu tiên trên trang Danh sách (`/Job`, `/Company`):**
   - Ghim trong Section `SEARCH_JOB_TOP` / `COMPANY_FEATURED` (gồm cả `ADMIN_MANUAL` và `SUBSCRIPTION_BOOST`) luôn đứng đầu danh sách + hiện badge `Tài trợ / Nổi bật`, sau đó mới tới danh sách sắp xếp theo ngày đăng mới nhất.

---

## 4. Phân rã Chức năng theo từng Area

### A. Area Admin (`/Admin`)
1. **Menu Sidebar mới (nhóm "Điều phối & Gói dịch vụ"):**
   - **Đề xuất Tin & NTD** (`/Admin/Curation`)
   - **Gói dịch vụ (Plans)** (`/Admin/SubscriptionPlan`)
   - **Quản lý Subscription** (`/Admin/CompanySubscription`)
2. **Trang `/Admin/Curation` (Quản lý Đề xuất & Section):**
   - **Tab 1 — Tin tuyển dụng nổi bật:**
     - Bộ lọc theo Section (`Việc làm tốt nhất`, `Việc làm hấp dẫn`, `Top Tìm việc`), trạng thái hiệu lực (`Đang chạy`, `Sắp chạy`, `Đã hết hạn`).
     - Nút **"+ Thêm tin vào Section"**: Chọn Job (tìm kiếm dropdown theo tên Job/Công ty), chọn Section, nhập `Priority` (1–999), chọn `BadgeText` (`HOT`, `GẤP`, `TOP`), chọn `StartAt` – `EndAt`.
     - Sửa nhanh `Priority` / `EndAt` / Gỡ khỏi Section chỉ với 1 click.
     - Ngoài ra, tại trang `/Admin/JobApproval` hiện có, thêm nút **"Ghim Top / Đề xuất"** mở modal nhanh cho từng tin.
   - **Tab 2 — Nhà tuyển dụng nổi bật:**
     - Bộ lọc theo Section (`Thương hiệu lớn Trang chủ`, `Top Công ty`).
     - Chọn Company đã `APPROVED`, gán Section, chỉnh `Priority`, thời hạn, badge (`TOP BRAND`, `ĐỐI TÁC`).
     - Tích hợp nút **"Đưa vào Top Brands"** ngay tại `/Admin/UserManage/Employers` hoặc `/Admin/UserManage/Detail/{id}`.
3. **Trang `/Admin/SubscriptionPlan`:**
   - CRUD các gói dịch vụ (`FREE`, `PRO`, `ENTERPRISE`), bật/tắt gói, cấu hình số lượng tin tối đa, số lượt Boost, thời gian giữ Top, quyền vào Section Thương hiệu lớn.
4. **Trang `/Admin/CompanySubscription`:**
   - Danh sách các Doanh nghiệp đang dùng gói gì, ngày hết hạn, số lượt Boost còn lại.
   - **Duyệt nâng cấp / Thanh toán:** Xem ảnh chứng từ chuyển khoản do NTD tải lên -> Bấm **Duyệt kích hoạt** (tự động cập nhật `CompanySubscriptions`, cộng `RemainingBoosts`, gửi email xác nhận cho NTD).
   - **Cấp gói / Tặng lượt Boost thủ công:** Admin chọn Công ty + Gói (hoặc nhập số lượt Boost tặng thêm) để hỗ trợ khách hàng VIP.
   - **Thu hồi / Hủy gói** khi doanh nghiệp vi phạm.
5. **Tích hợp vào `/Admin/Dashboard`:**
   - Thêm card KPI doanh thu tháng từ Subscription, số lượng NTD trả phí (`Paid Employers`), số tin đang được Boost, và biểu đồ doanh thu theo tháng.

### B. Area Employer (`/Employer`)
1. **Trang `/Employer/Subscription`:**
   - Hiển thị gói hiện tại (tên gói, hạn sử dụng, thanh tiến trình lượt Boost còn lại, số tin đang mở / giới hạn gói).
   - Bảng so sánh các gói nâng cấp + nút **"Đăng ký / Gia hạn"** (tạo giao dịch `PENDING`, hiển thị mã QR chuyển khoản VietQR kèm nội dung chuyển khoản tự động và ô upload ảnh chứng từ để Admin duyệt).
   - Bảng lịch sử giao dịch & lịch sử sử dụng lượt Boost.
2. **Nút "Đẩy Top" tại `/Employer/Job`:**
   - Trên mỗi tin đang `PUBLISHED`, hiển thị nút **"Đẩy Top"** (hoặc trạng thái `"Đang trên Top đến dd/MM HH:mm"` nếu đang chạy).
   - Khi bấm: Kiểm tra `RemainingBoosts > 0` -> trừ 1 lượt, tạo bản ghi `JobPlacements` vào Section `SEARCH_JOB_TOP` (và `HOME_BEST_JOBS` nếu gói hỗ trợ) với thời hạn `BoostDurationDays` của gói, ghi `JobBoostLogs`.

### C. Tác vụ nền (Background Service)
- Mở rộng hoặc thêm `SubscriptionMaintenanceHostedService` chạy định kỳ mỗi 1 giờ:
  1. Tự động chuyển `IsActive = false` cho các `JobPlacements` / `CompanyPlacements` đã quá `EndAt`.
  2. Tự động chuyển `Status = "EXPIRED"` cho các `CompanySubscriptions` đã quá `EndDate` (và thu hồi `CompanyPlacement` từ gói nếu không có `ADMIN_MANUAL`).
  3. Gửi thông báo Web + Email nhắc NTD trước 3 ngày khi gói Subscription sắp hết hạn.

---

## 5. Lộ trình Triển khai (3 Phase)

| Giai đoạn | Phạm vi | Giá trị bàn giao |
|---|---|---|
| **Phase 1: Admin Curation (MVP)** | • Tạo `PlacementSections`, `JobPlacements`, `CompanyPlacements` + seed 5 section mặc định.<br>• Xây dựng `ICurationService` & `CurationService`.<br>• Tạo trang `/Admin/Curation` (quản lý Tin & NTD theo Section, Priority, Badge, Thời hạn).<br>• Cập nhật `HomeController`, `JobService`, `CompanyController` đọc dữ liệu ưu tiên từ bảng Placement + hiển thị Badge trên `JobCard`/`CompanyCard`. | Admin kiểm soát được ngay **tin nào lên Top**, **NTD nào lên Top**, và **vào Section nào** trên Trang chủ & các trang tìm kiếm. |
| **Phase 2: Gói dịch vụ & Quota Boost** | • Tạo `SubscriptionPlans`, `CompanySubscriptions`, `SubscriptionTransactions`, `JobBoostLogs` + seed 3 gói mẫu (`FREE`, `PRO`, `ENTERPRISE`).<br>• Xây dựng `ISubscriptionService` (kiểm tra quota, trừ lượt Boost an toàn chống double-click/race condition).<br>• Tạo `/Admin/SubscriptionPlan` & `/Admin/CompanySubscription`.<br>• Tạo `/Employer/Subscription` & nút **Đẩy Top** ở `/Employer/Job`. | Hoàn chỉnh luồng thương mại: NTD đăng ký gói (VietQR/chứng từ) -> Admin duyệt -> NTD tự bấm đẩy tin lên Top bằng quota. |
| **Phase 3: Tự động hóa & Analytics** | • Thêm `SubscriptionMaintenanceHostedService` tự hạ Top/hết hạn gói & gửi email nhắc gia hạn.<br>• Tích hợp KPI doanh thu & biểu đồ Subscription vào `/Admin/Dashboard` + xuất CSV.<br>• (Mở rộng tương lai) Webhook cổng thanh toán tự động (VNPay/PayOS/SePay) duyệt gói tức thì không cần Admin bấm tay. | Hệ thống vận hành tự động, tự dọn dẹp Placement hết hạn và cung cấp báo cáo tài chính cho Admin. |

---

## 6. Rủi ro kỹ thuật & Biện pháp phòng ngừa

1. **Hiệu năng truy vấn Trang chủ & `/Job`:**
   - Truy vấn `Placements` đang active rất nhẹ; cần index theo `(SectionId, IsActive, StartAt, EndAt, Priority)` để tránh full-table scan.
2. **Xung đột quyền lợi khi tin bị khóa/hết hạn:**
   - Khi Admin khóa tin (`BLOCKED`) hoặc khóa công ty, service khóa phải đồng thời vô hiệu hóa (`IsActive = false`) các `JobPlacements`/`CompanyPlacements` đang chạy của đối tượng đó.
3. **Chống trừ sai lượt Boost (Race Condition):**
   - Trong `ISubscriptionService.BoostJobAsync`, cần kiểm tra điều kiện tin chưa đang được Boost ở cùng Section và dùng transaction kiểm tra `RemainingBoosts > 0` trước khi trừ.
4. **Tương thích ngược dữ liệu cũ:**
   - Với các tin và công ty hiện có chưa từng được cấu hình Placement, hệ thống vẫn dùng cơ chế Fallback tự nhiên (tin mới nhất / công ty đã duyệt có nhiều việc nhất) để Trang chủ và trang `/Job`, `/Company` luôn đầy đặn.
