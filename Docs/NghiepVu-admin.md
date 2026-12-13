# TÀI LIỆU NGHIỆP VỤ — HƯỚNG QUẢN TRỊ VIÊN HỆ THỐNG (ADMIN)

| Thông tin | Chi tiết |
| :--- | :--- |
| **Dự án** | Web Tuyển dụng — Recruitment Management System (RMS) |
| **Phân hệ** | Quản trị viên hệ thống (System Admin) |
| **Thành viên phụ trách** | **Đặng Quang Hóa** |
| **Phiên bản** | 1.0 |
| **Trạng thái** | Hoàn thiện (Implemented & Verified) |

> Tài liệu gồm 3 phần chuẩn hóa theo tài liệu kiến trúc dự án:  
> **(1) Nghiệp vụ (Business) → (2) Use Case (Đặc tả chức năng) → (3) Database tương ứng với Use Case.**

---

## 1. NGHIỆP VỤ (Business)

### 1.1. Mô tả tác nhân
**Quản trị viên (Admin)** là người vận hành và giám sát toàn bộ nền tảng tuyển dụng RMS, được cấp tài khoản đặc quyền với `Role = ADMIN`. Quản trị viên làm việc tại phân hệ riêng biệt (`Area: Admin`), sử dụng layout chuẩn `_AdminLayout.cshtml` mang tone màu đỏ Bordeaux quyền lực, tách biệt hoàn toàn với không gian của Ứng viên và Doanh nghiệp.

Nhiệm vụ cốt lõi của Quản trị viên:
1. **Kiểm duyệt tính pháp lý của Doanh nghiệp:** Phòng chống doanh nghiệp ma, công ty lừa đảo hoặc mạo danh thương hiệu.
2. **Kiểm duyệt tin tuyển dụng & Xử lý báo cáo vi phạm:** Bảo vệ ứng viên khỏi các hành vi lừa đảo nộp lệ phí, đa cấp, sai lệch mô tả công việc.
3. **Quản trị người dùng & Phân xử tranh chấp:** Quản lý tài khoản, xử lý khóa (ban) các đối tượng vi phạm chính sách sàn.
4. **Quản trị dữ liệu danh mục nền tảng (Master Data):** Giữ tính nhất quán của hệ thống bộ lọc (ngành nghề, địa điểm, cấp bậc).
5. **Giám sát vận hành & Báo cáo:** Theo dõi các chỉ số tăng trưởng, số lượng tin đăng, hồ sơ ứng tuyển và cảnh báo vi phạm theo thời gian thực.

---

### 1.2. Các nhóm nghiệp vụ chính

#### 1. Kiểm duyệt & Quản lý Doanh nghiệp (Company Verification & Moderation)
- **Tiếp nhận hồ sơ đăng ký:** Khi Doanh nghiệp đăng ký tài khoản mới và xác thực Email OTP, hồ sơ công ty được đưa vào trạng thái `PENDING`.
- **Chặn đăng nhập nghiêm ngặt:** Tài khoản Doanh nghiệp đang `PENDING` bị chặn đăng nhập kèm thông báo chờ Admin duyệt.
- **Thẩm định hồ sơ:** Admin kiểm tra Tên công ty, Mã số thuế (MST), Địa chỉ trụ sở, Website, Người đại diện, SĐT và Giấy phép kinh doanh.
- **Phê duyệt:** Kích hoạt công ty (`APPROVED`) và tài khoản đại diện (`ACTIVE`), cấp quyền đăng nhập và đăng tuyển. Tự động gửi Email thông báo và Notification in-app.
- **Từ chối duyệt:** Đổi trạng thái sang `REJECTED`, ghi nhận lý do chi tiết (MST không tồn tại, sai thông tin liên hệ, thiếu giấy phép...), gửi email giải thích và hướng dẫn doanh nghiệp bổ sung.

#### 2. Kiểm duyệt Tin tuyển dụng & Xử lý Báo cáo vi phạm (Job Moderation & Violation Reports)
- **Tiếp nhận phản ánh từ cộng đồng:** Ứng viên hoặc người dùng gửi báo cáo vi phạm trực tiếp tại trang chi tiết việc làm (`/Job/Detail/{id}`).
- **Phân loại hành vi vi phạm:**
  - `FRAUD`: Lừa đảo, đa cấp, chiếm đoạt tài sản.
  - `FEES`: Yêu cầu ứng viên nộp tiền cọc/lệ phí tuyển dụng trái phép.
  - `INACCURATE`: Sai lệch thông tin công ty, địa điểm hoặc mức lương ảo.
  - `INAPPROPRIATE`: Nội dung phản cảm, thô tục, phân biệt đối xử.
  - `EXPIRED`: Tin đã hết hạn hoặc ngưng tuyển nhưng không đóng.
- **Xử lý vi phạm (Khóa tin):** Chuyển trạng thái việc làm sang `BLOCKED` (hạ ngay khỏi cổng tuyển dụng), cập nhật báo cáo `RESOLVED`, lưu ghi chú xử lý của Admin, gửi cảnh báo vi phạm tới Doanh nghiệp và gửi thư cảm ơn người báo cáo.
- **Bác bỏ báo cáo (Dismiss):** Chuyển trạng thái báo cáo sang `DISMISSED` nếu phản ánh thiếu căn cứ hoặc vu khống, bảo vệ quyền lợi doanh nghiệp.

#### 3. Quản lý Người dùng & Tài khoản (User Account Management)
- Xem danh sách toàn bộ Users trên hệ thống, phân loại theo vai trò (`CANDIDATE`, `EMPLOYER`, `ADMIN`).
- Khóa tài khoản (`BLOCKED`) đối với người dùng vi phạm quy chế hoặc có dấu hiệu phá hoại hệ thống.
- Mở khóa (`ACTIVE`) và hỗ trợ khôi phục tài khoản khi người dùng hoàn tất khiếu nại.

#### 4. Quản lý Dữ liệu Danh mục Hệ thống (Master Data Management)
- Chuẩn hóa danh mục **Ngành nghề** (`Categories`): IT, Marketing, Kế toán, Nhân sự, Bán hàng...
- Chuẩn hóa danh mục **Địa điểm** (`Locations`): Hà Nội, TP. Hồ Chí Minh, Đà Nẵng, Cần Thơ...
- Chuẩn hóa danh mục **Cấp bậc** (`Levels`): Intern, Fresher, Junior, Middle, Senior, Leader, Manager...

#### 5. Giám sát & Báo cáo Thống kê (Dashboard & Operational Metrics)
- Dashboard đo lường các chỉ số trọng yếu: Tổng số Ứng viên, Tổng số Doanh nghiệp, Số lượng tin tuyển dụng đang mở (`Active/Published`), Số hồ sơ ứng tuyển.
- Hệ thống Badge thông báo realtime trên Sidebar: hiển thị trực quan số lượng Doanh nghiệp chờ duyệt và Báo cáo vi phạm chờ xử lý.

---

### 1.3. Vòng đời trạng thái liên quan

```
[Công ty - Companies.Status]
         ┌───────────────┐
         │    PENDING    │ (Mới đăng ký)
         └───────┬───────┘
                 │
       ┌─────────┴─────────┐
       ▼                   ▼
┌─────────────┐     ┌─────────────┐
│  APPROVED   │     │  REJECTED   │ (Kèm lý do chi tiết)
└──────┬──────┘     └─────────────┘
       │
       ▼
┌─────────────┐
│   BLOCKED   │ (Nếu vi phạm sau này)
└─────────────┘
```

```
[Báo cáo vi phạm - Job_Reports.Status]
         ┌───────────────┐
         │    PENDING    │ (Người dùng gửi báo cáo)
         └───────┬───────┘
                 │
       ┌─────────┴─────────┐
       ▼                   ▼
┌─────────────┐     ┌─────────────┐
│  RESOLVED   │     │  DISMISSED  │
│  (Khóa tin) │     │ (Bác bỏ)    │
└─────────────┘     └─────────────┘
```

```
[Tin tuyển dụng - Jobs.Status]
PUBLISHED ──(Admin khóa do vi phạm)──▶ BLOCKED (Gỡ bỏ khỏi sàn)
```

---

### 1.4. Quy tắc nghiệp vụ (Business Rules)

| Mã quy tắc | Quy tắc nghiệp vụ |
| :--- | :--- |
| **BR-A01** | **Bắt buộc phê duyệt Doanh nghiệp:** Tài khoản có `Role = EMPLOYER` chỉ được đăng nhập khi công ty liên kết có trạng thái `APPROVED`. Nếu ở trạng thái `PENDING`, `REJECTED`, hoặc `BLOCKED`, hệ thống lập tức chặn đăng nhập và xuất thông báo tương ứng. |
| **BR-A02** | **Kích hoạt đồng bộ tài khoản:** Khi Admin phê duyệt công ty (`APPROVED`), tài khoản User đại diện (`ADMIN` của công ty) tự động được chuyển sang `ACTIVE` và nhận email kích hoạt. |
| **BR-A03** | **Bắt buộc nhập lý do từ chối:** Khi Admin từ chối duyệt doanh nghiệp (`REJECTED`), bắt buộc phải cung cấp nội dung lý do để lưu vào cơ sở dữ liệu và gửi email hướng dẫn cho doanh nghiệp. |
| **BR-A04** | **Thu hồi tin tuyển dụng khi bị khóa:** Khi một báo cáo vi phạm được xử lý bằng lệnh `BlockJob`, tin tuyển dụng lập tức đổi trạng thái sang `BLOCKED`, biến mất khỏi kết quả tìm kiếm và không cho phép ứng viên nộp đơn tiếp. |
| **BR-A05** | **Ghi nhận lịch sử kiểm duyệt:** Mọi hành động duyệt/từ chối/khóa tin đều phải lưu thời gian xử lý (`ResolvedAt` / `UpdatedAt`) và ghi chú của kiểm duyệt viên (`AdminNote` / `RejectionReason`). |
| **BR-A06** | **Thông báo hai chiều:** Xử lý báo cáo vi phạm tự động kích hoạt thông báo in-app tới doanh nghiệp sở hữu tin đăng và thông báo cảm ơn tới người gửi phản ánh. |
| **BR-A07** | **Độc lập quyền hạn Quản trị:** Chỉ người dùng có Claim `Role = ADMIN` mới được truy cập vào bất kỳ Controller/Action nào thuộc `Area: Admin`. Mọi cố gắng truy cập trái phép bị điều hướng về trang chủ hoặc từ chối truy cập. |

---

## 2. USE CASE (Đặc Tả Chức Năng)

### 2.1. Danh sách Use Case Phân hệ Admin

| Mã UC | Tên Use Case | Nhóm chức năng | Trạng thái |
| :--- | :--- | :--- | :--- |
| **UC-A01** | Đăng nhập hệ thống quản trị | Xác thực & Bảo mật | Đã hoàn thành |
| **UC-A02** | Đăng xuất quản trị viên | Xác thực & Bảo mật | Đã hoàn thành |
| **UC-A03** | Đổi mật khẩu tài khoản Admin | Xác thực & Bảo mật | Đã hoàn thành |
| **UC-A04** | Xem danh sách & Lọc yêu cầu duyệt Doanh nghiệp | Kiểm duyệt DN | Đã hoàn thành |
| **UC-A05** | Xem chi tiết hồ sơ pháp lý Doanh nghiệp | Kiểm duyệt DN | Đã hoàn thành |
| **UC-A06** | Phê duyệt Doanh nghiệp (Approve) | Kiểm duyệt DN | Đã hoàn thành |
| **UC-A07** | Từ chối phê duyệt Doanh nghiệp (Reject) | Kiểm duyệt DN | Đã hoàn thành |
| **UC-A08** | Khóa / Mở khóa hoạt động Doanh nghiệp | Kiểm duyệt DN | Đã hoàn thành |
| **UC-A09** | Quản lý danh sách Tin tuyển dụng toàn sàn | Kiểm duyệt Tin | Đã hoàn thành |
| **UC-A10** | Xem danh sách Báo cáo vi phạm việc làm | Báo cáo Vi phạm | Đã hoàn thành |
| **UC-A11** | Xem chi tiết nội dung phản ánh & bằng chứng vi phạm | Báo cáo Vi phạm | Đã hoàn thành |
| **UC-A12** | Khóa bài đăng tuyển dụng vi phạm (Block Job) | Báo cáo Vi phạm | Đã hoàn thành |
| **UC-A13** | Bác bỏ báo cáo sai lệch / thiếu căn cứ (Dismiss) | Báo cáo Vi phạm | Đã hoàn thành |
| **UC-A14** | Tra cứu danh sách tài khoản người dùng (Users) | Quản lý Users | Đã hoàn thành |
| **UC-A15** | Khóa tài khoản người dùng vi phạm (Ban User) | Quản lý Users | Đã hoàn thành |
| **UC-A16** | Mở khóa tài khoản người dùng (Unban User) | Quản lý Users | Đã hoàn thành |
| **UC-A17** | Hỗ trợ kích hoạt / Đặt lại trạng thái tài khoản | Quản lý Users | Đã hoàn thành |
| **UC-A18** | Quản lý danh mục Ngành nghề (Categories) | Master Data | Sẵn sàng DB |
| **UC-A19** | Quản lý danh mục Địa điểm (Locations) | Master Data | Sẵn sàng DB |
| **UC-A20** | Quản lý danh mục Cấp bậc (Levels) | Master Data | Sẵn sàng DB |
| **UC-A21** | Xem Dashboard chỉ số thống kê toàn sàn | Dashboard | Đã hoàn thành |
| **UC-A22** | Giám sát huy hiệu cảnh báo hồ sơ/báo cáo tồn đọng | Dashboard & Alert | Đã hoàn thành |

---

### 2.2. Đặc tả chi tiết các Use Case trọng tâm

#### UC-A06 — Phê duyệt Doanh nghiệp (Approve Company)
- **Tác nhân:** Quản trị viên (Admin).
- **Tiền điều kiện:** Doanh nghiệp đang ở trạng thái `PENDING` (hoặc `REJECTED`).
- **Luồng xử lý chính:**
  1. Admin mở màn hình `/Admin/EmployerRequest`.
  2. Xem hồ sơ doanh nghiệp (Tên, MST, Địa chỉ, Người đại diện, SĐT, Giấy phép).
  3. Bấm nút **"Phê duyệt"** và xác nhận modal.
  4. Hệ thống cập nhật `Companies.Status = 'APPROVED'`, `UpdatedAt = DateTime.Now`.
  5. Hệ thống tìm `CompanyMember` và cập nhật `Users.Status = 'ACTIVE'` cho tài khoản đại diện.
  6. Hệ thống tạo bản ghi `Notifications` chúc mừng trong cơ sở dữ liệu.
  7. Hệ thống tự động gửi Email thông báo chính thức kèm đường dẫn đăng nhập.
  8. Hệ thống hiển thị Toast thông báo thành công và giảm số đếm badge chờ duyệt.
- **Hậu điều kiện:** Doanh nghiệp có thể đăng nhập bình thường và được quyền đăng tin tuyển dụng.

#### UC-A07 — Từ chối phê duyệt Doanh nghiệp (Reject Company)
- **Tác nhân:** Quản trị viên (Admin).
- **Tiền điều kiện:** Doanh nghiệp đang ở trạng thái `PENDING`.
- **Luồng xử lý chính:**
  1. Admin bấm nút **"Từ chối"** trên danh sách hoặc xem chi tiết.
  2. Modal hiển thị cho phép chọn nhanh các lý do mẫu (*MST không hợp lệ*, *Không thể xác minh pháp lý*, *Sai thông tin liên hệ*...) hoặc nhập nội dung tùy chỉnh.
  3. Bấm **"Xác nhận từ chối"**.
  4. Hệ thống cập nhật `Companies.Status = 'REJECTED'`, lưu nội dung vào `Companies.RejectionReason`.
  5. Cập nhật `Users.Status = 'INACTIVE'`.
  6. Hệ thống gửi email thông báo từ chối kèm lý do chi tiết tới địa chỉ email của doanh nghiệp.
  7. Hiển thị Toast thông báo đã xử lý từ chối.
- **Hậu điều kiện:** Doanh nghiệp không thể đăng nhập; nếu cố đăng nhập sẽ hiển thị rõ lý do bị từ chối.

#### UC-A12 — Khóa bài đăng tuyển dụng vi phạm (Block Violating Job)
- **Tác nhân:** Quản trị viên (Admin).
- **Tiền điều kiện:** Có phản ánh vi phạm trong bảng `Job_Reports` với trạng thái `PENDING`.
- **Luồng xử lý chính:**
  1. Admin truy cập `/Admin/JobReport`.
  2. Xem chi tiết báo cáo vi phạm, kiểm tra tin tuyển dụng tương ứng.
  3. Bấm **"Khóa tin"**.
  4. Modal mở ra cho phép nhập ghi chú xử lý của Quản trị viên (`AdminNote`).
  5. Admin xác nhận khóa.
  6. Hệ thống cập nhật `Jobs.Status = 'BLOCKED'`.
  7. Hệ thống cập nhật `Job_Reports.Status = 'RESOLVED'`, lưu `AdminNote` và `ResolvedAt = DateTime.Now`.
  8. Gửi cảnh báo vi phạm tới toàn bộ HR/Admin thuộc doanh nghiệp sở hữu tin qua Notification in-app.
  9. Gửi thông báo cảm ơn tới người báo cáo (nếu có tài khoản).
- **Hậu điều kiện:** Tin tuyển dụng bị gỡ bỏ ngay lập tức, không còn xuất hiện trên trang tìm kiếm việc làm.

#### UC-A13 — Bác bỏ báo cáo sai lệch (Dismiss Job Report)
- **Tác nhân:** Quản trị viên (Admin).
- **Luồng xử lý chính:**
  1. Admin xác minh thông tin và kết luận phản ánh không đúng sự thật.
  2. Bấm nút **"Bác bỏ"**.
  3. Hệ thống đổi `Job_Reports.Status = 'DISMISSED'`, `ResolvedAt = DateTime.Now`, lưu ghi chú bác bỏ.
  4. Giữ nguyên trạng thái hoạt động của tin tuyển dụng.

---

## 3. DATABASE TƯƠNG ỨNG VỚI USE CASE

### 3.1. Bảng ánh xạ Use Case ↔ Bảng dữ liệu

| Mã UC | Bảng chính (ghi / đọc) | Thao tác | Bảng liên quan |
| :--- | :--- | :--- | :--- |
| **UC-A04** | `Companies` | SELECT | `Company_Members`, `Users`, `Jobs` |
| **UC-A05** | `Companies` | SELECT | `Users`, `Company_Members` |
| **UC-A06** | `Companies`, `Users` | UPDATE (`APPROVED`, `ACTIVE`) | `Notifications` (INSERT) |
| **UC-A07** | `Companies`, `Users` | UPDATE (`REJECTED`, `INACTIVE`) | `Notifications` (INSERT) |
| **UC-A08** | `Companies` | UPDATE (`BLOCKED`) | `Jobs`, `Users` |
| **UC-A09** | `Jobs` | SELECT / UPDATE | `Companies`, `Categories`, `Locations`, `Levels` |
| **UC-A10** | `Job_Reports` | SELECT | `Jobs`, `Companies`, `Users` |
| **UC-A11** | `Job_Reports` | SELECT | `Jobs`, `Companies` |
| **UC-A12** | `Jobs`, `Job_Reports` | UPDATE (`BLOCKED`, `RESOLVED`) | `Notifications` (INSERT) |
| **UC-A13** | `Job_Reports` | UPDATE (`DISMISSED`) | — |
| **UC-A14** | `Users` | SELECT | `Candidates`, `Company_Members`, `Companies` |
| **UC-A15** | `Users` | UPDATE (`BLOCKED`) | — |
| **UC-A16** | `Users` | UPDATE (`ACTIVE`) | — |
| **UC-A18** | `Categories` | SELECT / INSERT / UPDATE | `Job_Categories` |
| **UC-A19** | `Locations` | SELECT / INSERT / UPDATE | `Job_Locations` |
| **UC-A20** | `Levels` | SELECT / INSERT / UPDATE | `Jobs` |
| **UC-A21** | `Users`, `Companies`, `Jobs`, `Applications` | COUNT / SELECT tổng hợp | — |
| **UC-A22** | `Companies`, `Job_Reports` | COUNT (`PENDING`) | Sidebar ViewComponent |

---

### 3.2. Cấu trúc các bảng dữ liệu quản trị trọng tâm

#### 1. Bảng `Companies` (Hồ sơ Doanh nghiệp)
| Tên cột | Kiểu dữ liệu | Ràng buộc | Mô tả nghiệp vụ |
| :--- | :--- | :--- | :--- |
| `Id` | INT | PK, Identity | Mã định danh công ty |
| `CompanyName` | NVARCHAR(255) | NOT NULL | Tên công ty đầy đủ theo ĐKKD |
| `TaxCode` | VARCHAR(50) | NOT NULL | Mã số thuế (dùng xác minh) |
| `Address` | NVARCHAR(500) | NOT NULL | Địa chỉ trụ sở chính |
| `Phone` | NVARCHAR(50) | NULL | Số điện thoại liên hệ doanh nghiệp |
| `ContactName` | NVARCHAR(255) | NULL | Họ tên người đại diện / HR liên hệ |
| `Website` | VARCHAR(255) | NULL | Website chính thức của doanh nghiệp |
| `LogoUrl` | VARCHAR(500) | NULL | Đường dẫn Logo lưu trữ trên MinIO |
| `BusinessLicenseUrl` | VARCHAR(500) | NOT NULL | Đường dẫn tài liệu Giấy phép kinh doanh |
| `Status` | VARCHAR(20) | NOT NULL | Trạng thái: `PENDING`, `APPROVED`, `REJECTED`, `BLOCKED` |
| `RejectionReason` | NVARCHAR(1000) | NULL | Ghi chú lý do từ chối của Admin |
| `IsDeleted` | BIT | DEFAULT 0 | Trạng thái xóa mềm |
| `CreatedAt` | DATETIME | NOT NULL | Ngày nộp hồ sơ đăng ký |
| `UpdatedAt` | DATETIME | NOT NULL | Ngày cập nhật hoặc duyệt hồ sơ |

#### 2. Bảng `Job_Reports` (Báo cáo vi phạm việc làm)
| Tên cột | Kiểu dữ liệu | Ràng buộc | Mô tả nghiệp vụ |
| :--- | :--- | :--- | :--- |
| `Id` | INT | PK, Identity | Mã định danh báo cáo |
| `JobId` | INT | FK → `Jobs(Id)` | Tin tuyển dụng bị tố cáo |
| `ReporterUserId` | INT | FK → `Users(Id)`, NULL | Tài khoản ứng viên báo cáo (nếu đã đăng nhập) |
| `ReporterEmail` | NVARCHAR(255) | NOT NULL | Email liên hệ của người báo cáo |
| `ReporterName` | NVARCHAR(255) | NULL | Tên người báo cáo |
| `Reason` | NVARCHAR(100) | NOT NULL | Mã vi phạm: `FRAUD`, `FEES`, `INACCURATE`, `INAPPROPRIATE`, `EXPIRED`, `OTHER` |
| `Description` | NVARCHAR(2000) | NOT NULL | Chi tiết mô tả sai phạm và bằng chứng |
| `Status` | NVARCHAR(50) | NOT NULL | Trạng thái xử lý: `PENDING`, `RESOLVED`, `DISMISSED` |
| `AdminNote` | NVARCHAR(1000) | NULL | Ghi chú kết quả xử lý của Quản trị viên |
| `CreatedAt` | DATETIME | NOT NULL | Thời điểm gửi báo cáo |
| `ResolvedAt` | DATETIME | NULL | Thời điểm Quản trị viên xử lý hoàn tất |

#### 3. Bảng `Jobs` (Tin tuyển dụng — Thuộc tính liên quan Admin)
| Tên cột | Kiểu dữ liệu | Ràng buộc | Mô tả nghiệp vụ |
| :--- | :--- | :--- | :--- |
| `Id` | INT | PK, Identity | Mã việc làm |
| `CompanyId` | INT | FK → `Companies(Id)` | Doanh nghiệp sở hữu tin |
| `Title` | NVARCHAR(255) | NOT NULL | Tiêu đề tin tuyển dụng |
| `Status` | VARCHAR(20) | NOT NULL | `PUBLISHED`, `CLOSED`, `EXPIRED`, `BLOCKED` |
| `Deadline` | DATETIME | NOT NULL | Hạn nộp hồ sơ |
| `IsDeleted` | BIT | DEFAULT 0 | Trạng thái xóa mềm |

---

### 3.3. Sơ đồ thực thể quan hệ liên quan Admin (ERD)

```
┌──────────────┐          ┌────────────────────┐          ┌──────────────┐
│    Users     │1        N│  Company_Members   │N        1│  Companies   │
│ (Admin/User) │──────────│(CompanyRole=ADMIN) │──────────│(Status/MST)  │
└──────┬───────┘          └────────────────────┘          └──────┬───────┘
       │                                                         │
       │                                                         │ 1
       │ 1 (Reporter)                                            │
       │                                                         │ N
       ▼ N                                                       ▼
┌──────────────┐          N                           1   ┌──────────────┐
│ Job_Reports  │──────────────────────────────────────────│     Jobs     │
│(Reason/Note) │                     FK                   │(Status=BLOCK)│
└──────────────┘                                          └──────────────┘
```
