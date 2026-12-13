# Kế hoạch Triển khai: Quản lý Nhân sự NexusTalent, Phân quyền (PBAC), Ủy quyền & Chế độ Test Đa vai trò

> **Mục tiêu:** Xây dựng hệ thống quản trị nhân sự nội bộ cho công ty **NexusTalent** ngay trong Area `Admin`, kiểm soát truy cập dựa trên **Quyền (Permission)**, **Nhóm quyền (Permission Group)** và **Ủy quyền (Delegation)** thay cho mô hình chức vụ truyền thống; đồng thời hỗ trợ cơ chế **Staff Sandbox (Đa vai trò ngược)** để nhân viên NexusTalent có thể chuyển đổi nhanh sang góc nhìn **Nhà tuyển dụng** hoặc **Ứng viên** nhằm kiểm thử và vận hành hệ thống.

---

## 1. Các Nguyên tắc Cốt lõi & Đối tượng Hệ thống

| Đối tượng | Định nghĩa & Phạm vi | Quyền hạn |
| :--- | :--- | :--- |
| **Super Admin (Root)** | Tài khoản quản trị cao nhất của NexusTalent (`User.Role = "ADMIN"`, `IsSuperAdmin = true`). | Toàn quyền tuyệt đối trên mọi module, không bị giới hạn quyền, không ai có thể khóa hoặc thu hồi quyền. |
| **Nhân viên NexusTalent (`Internal Staff`)** | Tài khoản được Super Admin (hoặc nhân sự có quyền `STAFF.INVITE`) mời qua email (`IsInternalStaff = true`). | Chỉ truy cập được các chức năng Admin nằm trong **Nhóm quyền**, **Quyền cấp lẻ** hoặc **Quyền được ủy quyền** còn hiệu lực. |
| **Tài khoản Công cộng (`Employer` / `Candidate`)** | Người dùng đăng ký ngoài cổng Public (`IsInternalStaff = false`). | **Tách bạch hoàn toàn.** Không thể dùng email đang thuộc NTD hoặc Ứng viên để mời làm nhân viên NexusTalent. |

---

## 2. Nghiệp vụ 1: Quản lý Nhân sự & Luồng Mời qua Email

### 2.1. Quy tắc kiểm tra Email khi mời (Conflict Validation)
Khi Admin nhập email mời nhân viên mới tại `/Admin/Staff/Invite`:
1. **Email đang là `EMPLOYER` hoặc `CANDIDATE` (`IsInternalStaff == false`):**
   - **Từ chối ngay** và hiển thị thông báo rõ ràng:
     *"Email này đã tồn tại trên hệ thống với tư cách Nhà tuyển dụng / Ứng viên. Không được phép mời làm nhân viên nội bộ NexusTalent."*
2. **Email đã là nhân viên NexusTalent (`IsInternalStaff == true`):**
   - Thông báo nhân viên đã thuộc hệ thống và gợi ý mở trang chi tiết nhân sự để điều chỉnh quyền.
3. **Email đang có lời mời `PENDING` chưa hết hạn:**
   - Cho phép **Gửi lại email mời** (Resend Token mới) hoặc **Thu hồi lời mời**.
4. **Email hợp lệ (chưa tồn tại):**
   - Tạo bản ghi `InternalStaffInvitations` (Token bảo mật hết hạn sau **48 giờ**), đính kèm cấu hình **Nhóm quyền ban đầu** và **Quyền lẻ + cờ Ủy quyền (`CanDelegate`)**, rồi gửi email mời qua `EmailService`.

### 2.2. Luồng Kích hoạt Tài khoản Nhân viên
1. Nhân viên mở link `/Auth/AcceptStaffInvite?token=...` từ email.
2. Hệ thống kiểm tra token hợp lệ & chưa hết hạn -> hiển thị form thiết lập **Mật khẩu** và cập nhật **Họ tên / SĐT**.
3. Khi xác nhận:
   - Tạo `User` với `Role = "ADMIN"`, `IsInternalStaff = true`, `IsSuperAdmin = false`, `IsEmailVerified = true`, `Status = "ACTIVE"`.
   - Tạo `InternalStaffProfile` (`Status = "ACTIVE"`, lưu `InvitedByUserId`).
   - Tự động gán toàn bộ `PermissionGroups` và `DirectPermissions` đã cấu hình trong lời mời.
   - Ghi nhận vào `StaffAuditLogs`.

---

## 3. Nghiệp vụ 2: Cơ chế Thích nghi Ngược — Đa vai trò Test Hệ thống (Staff Sandbox)

> **Giải quyết bài toán:** Email nhân viên NexusTalent không phải là NTD/Ứng viên thông thường, nhưng nhân viên vẫn cần đăng nhập/thao tác với tư cách **Nhà tuyển dụng** hoặc **Ứng viên** để kiểm thử luồng đăng tin, nộp CV, duyệt đơn, thanh toán gói cước... mà không làm sai lệch dữ liệu kinh doanh thật.

### 3.1. Đánh dấu & Cách ly Dữ liệu Test (`Sandbox`)
- Tài khoản nhân viên được gắn cờ **`Users.IsInternalStaff = true`** trên toàn hệ thống.
- Khi nhân viên chuyển sang chế độ **Nhà tuyển dụng** hoặc **Ứng viên** lần đầu (hoặc khi kích hoạt tài khoản), hệ thống tự động cấp sẵn:
  - **1 Hồ sơ Ứng viên Sandbox** (`Candidates` gắn với `UserId` của nhân viên).
  - **1 Hồ sơ Công ty Sandbox nội bộ** (VD: `NexusTalent Sandbox - [Tên NV]` hoặc dùng chung 1 công ty test nội bộ `NexusTalent QA Lab`, `Status = "APPROVED"`), gắn `CompanyMembers` (`ADMIN`).
- **Chống nhiễu dữ liệu thật (Khuyến nghị):**
  - Thêm cờ `IsSandbox` (hoặc lọc theo `User.IsInternalStaff`) để loại trừ hoặc gắn nhãn `[TEST]` trên các báo cáo doanh thu Subscription, thống kê tăng trưởng Dashboard và ẩn khỏi kết quả tìm kiếm Public nếu cần.

### 3.2. Nút Chuyển Vai trò ở Góc phải Header (`Role / Persona Switcher`)
- Tại góc phải trên `_Layout.cshtml` và `_PortalLayout.cshtml`, đối với user có `IsInternalStaff == true`:
  - Thay nút `[Quản trị]` tĩnh hiện tại bằng **Dropdown Switcher** hiển thị vai trò đang hoạt động kèm badge **`Staff Mode`**:
    - **Quản trị viên (Admin Portal)** -> chuyển về `/Admin/Dashboard` (hoặc module đầu tiên có quyền).
    - **Nhà tuyển dụng (Test NTD)** -> chuyển sang `/Employer/Dashboard`.
    - **Ứng viên (Test Ứng viên)** -> chuyển sang `/Candidate/Dashboard`.
- **Cơ chế kỹ thuật (`POST /Auth/SwitchPersona`):**
  - Chỉ cho phép gọi nếu `Claim("IsInternalStaff") == "true"`.
  - Cập nhật lại Cookie Authentication Claims (`ClaimTypes.Role` tạm thời đổi thành `ADMIN` / `EMPLOYER` / `CANDIDATE` tương ứng với Persona đã chọn, đồng thời luôn giữ nguyên `Claim("IsInternalStaff", "true")` và `Claim("StaffBaseRole", "ADMIN")`).
  - Nhân viên có thể chuyển qua lại tức thì giữa 3 Portal mà **không cần đăng xuất hay tạo nhiều tài khoản phụ**.

---

## 4. Nghiệp vụ 3: Hệ thống Quyền, Nhóm quyền, Xin cấp quyền & Ủy quyền

### 4.1. Danh mục Quyền chuẩn hóa từ toàn bộ chức năng Admin hiện tại
Thay vì chức vụ cứng, mọi chức năng Admin được tách thành các **Permission Code** rõ ràng theo 5 cụm nghiệp vụ:

| Cụm nghiệp vụ | Mã Quyền (`Code`) | Mô tả chức năng | Controller / Action tương ứng |
| :--- | :--- | :--- | :--- |
| **Tổng quan** | `ANALYTICS.DASHBOARD` | Xem Thống kê chung | `DashboardController.Index` |
| | `ANALYTICS.FUNNEL` | Xem Phễu Ứng tuyển & Hiệu suất | `DashboardController.RecruitmentFunnel` |
| | `ANALYTICS.CATEGORY` | Xem Ngành nghề & Sub-categories | `DashboardController.CategoryAnalytics` |
| | `ANALYTICS.MARKET` | Xem Thị trường, Kỹ năng & Lương | `DashboardController.MarketInsights` |
| | `ANALYTICS.EXPORT` | Xuất file báo cáo CSV | `DashboardController.ExportCsv` |
| **Kiểm duyệt sàn** | `COMPANY.VIEW` | Xem hồ sơ Doanh nghiệp & tra cứu MST | `EmployerRequestController.Index/Detail/VerifyTaxCode` |
| | `COMPANY.APPROVE` | Duyệt / Từ chối / Khóa / Mở khóa DN | `EmployerRequestController.Approve/Reject/Block/Unblock` |
| | `REPORT.VIEW` | Xem báo cáo vi phạm việc làm | `JobReportController.Index/Detail` |
| | `REPORT.RESOLVE` | Khóa tin vi phạm / Bác bỏ báo cáo | `JobReportController.BlockJob/Dismiss` |
| | `JOB.VIEW` | Xem danh sách & chi tiết việc làm | `JobApprovalController.Index/Detail` |
| | `JOB.MODERATE` | Đóng tin / Khóa tin / Mở lại tin | `JobApprovalController.CloseJob/BlockJob/ReopenJob` |
| | `CATEGORY.MANAGE` | Thêm / Sửa / Xóa Danh mục & Sub | `CategoryController`, `SubCategoryController` |
| **Điều phối & Gói** | `CURATION.VIEW` | Xem danh sách đề xuất Tin & NTD | `CurationController.Index` |
| | `CURATION.MANAGE` | Tạo / Sửa / Gỡ đề xuất lên Top/Section | `CurationController.Create*/Edit*/Delete*` |
| | `PLAN.MANAGE` | Quản lý bảng giá Gói dịch vụ | `SubscriptionPlanController.*` |
| | `SUBSCRIPTION.VIEW` | Xem gói đang dùng & giao dịch | `CompanySubscriptionController.Index` |
| | `SUBSCRIPTION.MANAGE` | Cấp gói, Hủy gói, Duyệt/Từ chối giao dịch | `CompanySubscriptionController.Grant/Cancel/Approve*/Reject*` |
| **Hệ thống** | `USER.VIEW` | Xem danh sách & chi tiết NTD / Ứng viên / Users | `UserManageController.Index/Employers/Candidates/Detail` |
| | `USER.MANAGE` | Xác thực Email, Khóa / Mở khóa tài khoản | `UserManageController.VerifyEmail/ToggleBlock` |
| **Nhân sự nội bộ** | `STAFF.VIEW` | Xem danh sách nhân sự nội bộ | `StaffController.Index/Detail` |
| | `STAFF.INVITE` | Mời nhân viên mới / Hủy lời mời / Khóa NV | `StaffController.Invite/Revoke/ToggleStatus` |
| | `STAFF.PERMISSION_MANAGE` | Quản lý Nhóm quyền, cấp/thu hồi quyền, duyệt xin quyền | `PermissionGroupController`, `PermissionRequestController` |

### 4.2. Nhóm quyền gợi ý mặc định (Templates — Admin có thể sửa/tạo thêm)
- **Kiểm duyệt viên (Content & Trust Moderator):** `ANALYTICS.DASHBOARD`, `COMPANY.VIEW`, `COMPANY.APPROVE`, `REPORT.VIEW`, `REPORT.RESOLVE`, `JOB.VIEW`, `JOB.MODERATE`.
- **Chuyên viên Điều phối & Kinh doanh (Curation & Growth):** `ANALYTICS.DASHBOARD`, `ANALYTICS.CATEGORY`, `CURATION.VIEW`, `CURATION.MANAGE`, `SUBSCRIPTION.VIEW`, `SUBSCRIPTION.MANAGE`.
- **Chuyên viên Phân tích Dữ liệu (Data Analyst):** Toàn bộ nhóm `ANALYTICS.*`, `CATEGORY.MANAGE`.
- **Hỗ trợ Vận hành (Support Ops):** `USER.VIEW`, `USER.MANAGE`, `COMPANY.VIEW`, `JOB.VIEW`.

### 4.3. Cơ chế Xin cấp quyền (`Permission Request`)
1. Khi nhân viên bị thiếu quyền (ví dụ vào trang bị chặn `/Admin/AccessDenied?permission=CURATION.MANAGE`), giao diện hiển thị nút **"Yêu cầu Admin cấp quyền này"**.
2. Nhân viên cũng có thể vào trang `/Admin/PermissionRequest` để chọn quyền còn thiếu, nhập **Lý do**, chọn **Có cần quyền Ủy quyền (`CanDelegate`) hay không**, và **Thời hạn** (vĩnh viễn hoặc số ngày cụ thể).
3. Admin xem danh sách yêu cầu `PENDING`, có thể **Phê duyệt** (cho phép điều chỉnh lại cờ `CanDelegate` và ngày hết hạn trước khi duyệt) hoặc **Từ chối** kèm ghi chú.

### 4.4. Cơ chế Ủy quyền (`Delegation`) & Quy tắc Chống Leo thang Đặc quyền
Mỗi quyền gắn cho nhân viên đều đi kèm thuộc tính **`CanDelegate` (bool)**:
- **Nguyên tắc 1 — Chỉ được share quyền mình đang có và được phép share:**
  - Nhân viên A chỉ nhìn thấy và ủy quyền được quyền `P` cho nhân viên B nếu `A` đang có `P` (hiệu lực) **VÀ** `P.CanDelegate == true`.
- **Nguyên tắc 2 — Chống ủy quyền bắc cầu vô hạn (Anti-Re-delegation):**
  - Mặc định khi A ủy quyền `P` cho B, bản ghi của B có `CanDelegate = false` (B chỉ dùng để xử lý công việc, không tự ý chia sẻ tiếp cho C) và ghi rõ `ParentDelegationId` + `GrantedByUserId = A`.
- **Nguyên tắc 3 — Ủy quyền có thời hạn (Temporary Delegation):**
  - Hỗ trợ đặt `ExpiresAt` (VD: ủy quyền duyệt công ty trong 3 ngày A đi công tác); quá hạn hệ thống tự động hết hiệu lực.
- **Nguyên tắc 4 — Thu hồi dây chuyền (Cascading Revocation):**
  - Nếu Admin thu hồi quyền `P` của A (hoặc tắt `CanDelegate` của A), toàn bộ quyền `P` mà A đã ủy quyền cho B/C cũng **tự động bị thu hồi ngay lập tức**.
  - A cũng có thể chủ động thu hồi bất kỳ lúc nào tại trang **Ủy quyền của tôi** (`/Admin/Delegation`).

---

## 5. Thiết kế Cơ sở Dữ liệu (Database Schema)

Bổ sung **8 bảng mới** và **2 cột** trên bảng `Users` (tạo DDL idempotent trong `DbSeeder` tương tự module Curation/SubCategory):

1. **`Users` (Cập nhật):**
   - `IsInternalStaff BIT NOT NULL DEFAULT 0`
   - `IsSuperAdmin BIT NOT NULL DEFAULT 0`
2. **`Internal_Staff_Profiles`:** `Id`, `UserId (UNIQUE)`, `FullName`, `Phone`, `DepartmentNote`, `Status` (`ACTIVE`/`SUSPENDED`), `InvitedByUserId`, `JoinedAt`, `CreatedAt`.
3. **`Internal_Staff_Invitations`:** `Id`, `Email`, `FullName`, `Token (UNIQUE)`, `Status` (`PENDING`/`ACCEPTED`/`EXPIRED`/`REVOKED`), `InitialGroupIdsJson`, `InitialPermissionsJson`, `InvitedByUserId`, `ExpiresAt`, `CreatedAt`.
4. **`Permissions`:** `Id`, `Code (UNIQUE)`, `Name`, `ModuleGroup`, `Description`, `IsSensitive`.
5. **`Permission_Groups`:** `Id`, `Code (UNIQUE)`, `Name`, `Description`, `IsSystemDefault`, `IsActive`, `CreatedAt`.
6. **`Permission_Group_Items`:** `GroupId`, `PermissionId`, `CanDelegate (BIT)` *(PK: `GroupId, PermissionId`)*.
7. **`Staff_Permission_Groups`:** `Id`, `StaffUserId`, `GroupId`, `AssignedByUserId`, `AssignedAt`.
8. **`Staff_Direct_Permissions`:** `Id`, `StaffUserId`, `PermissionId`, `CanDelegate (BIT)`, `SourceType` (`ADMIN_GRANTED`/`REQUEST_APPROVED`/`DELEGATED`), `GrantedByUserId`, `ParentDelegationId (NULL)`, `ExpiresAt (NULL)`, `IsActive (BIT)`, `CreatedAt`.
9. **`Permission_Requests`:** `Id`, `RequesterUserId`, `PermissionId`, `RequestReason`, `RequestCanDelegate (BIT)`, `RequestedDays (NULL)`, `Status` (`PENDING`/`APPROVED`/`REJECTED`), `ReviewedByUserId`, `ReviewNote`, `ReviewedAt`, `CreatedAt`.
10. **`Staff_Audit_Logs`:** `Id`, `ActorUserId`, `TargetUserId (NULL)`, `ActionType`, `Detail`, `CreatedAt`.

---

## 6. Kiến trúc Thực thi & Kiểm soát Quyền trong ASP.NET Core MVC

### 6.1. Tầng Service (`RMS.BLL`)
- `IStaffService` / `StaffService`: Quản lý lời mời, kiểm tra xung đột email Employer/Candidate, kích hoạt tài khoản, tạo/đồng bộ Sandbox profile, chuyển Persona.
- `IPermissionService` / `PermissionService`:
  - `GetEffectivePermissionsAsync(int userId)` (gộp từ `Staff_Permission_Groups` + `Staff_Direct_Permissions` chưa hết hạn & `IsActive = true`; cache theo request hoặc `IMemoryCache` với invalidation ngay khi sửa/thu hồi quyền).
  - `HasPermissionAsync(int userId, string permissionCode)`.
  - `CanDelegateAsync(int userId, string permissionCode)`.
  - `DelegatePermissionAsync(...)`, `RevokeDelegationAsync(...)` (kèm thu hồi dây chuyền), `SubmitPermissionRequestAsync(...)`, `ReviewPermissionRequestAsync(...)`.

### 6.2. Tầng Web Enforcement (`RMS.Web/Security`)
- **`[RequirePermission("CODE")]` (`TypeFilterAttribute` / `IAsyncAuthorizationFilter`):**
  - Gắn lên từng Controller/Action trong `Areas/Admin/Controllers/`.
  - Nếu `IsSuperAdmin == true` -> Cho qua.
  - Nếu thiếu quyền -> Redirect `/Admin/AccessDenied?code=CODE` (hoặc trả `403 JSON` nếu là `XMLHttpRequest`/API).
- **Menu Sidebar động (`_PortalLayout.cshtml`):**
  - Lọc hiển thị từng mục menu & từng nhóm dropdown dựa trên `EffectivePermissions` của nhân viên đang đăng nhập; ẩn nhóm nếu không có mục con nào được cấp.

---

## 7. Giao diện Quản trị Nhân sự & Phân quyền (Area `Admin`)

Áp dụng nhất quán chuẩn **Master–Detail + Clickable Card/Row** đã triển khai trên toàn dự án:

1. **Nhóm Sidebar mới: `Nhân sự & Phân quyền`** (4 mục):
   - **Nhân sự NexusTalent (`/Admin/Staff`):**
     - Danh sách nhân viên & lời mời đang chờ (`PENDING`), kèm nút **Mời nhân viên mới**.
     - Click vào dòng nhân viên -> mở trang `/Admin/Staff/Detail/{id}` để xem: Nhóm quyền đang có, Quyền lẻ, Quyền được ủy quyền, Gán/Gỡ nhóm quyền, Cấp/Thu hồi quyền + bật/tắt `CanDelegate`, Khóa/Mở khóa nhân sự.
   - **Nhóm quyền (`/Admin/PermissionGroup`):**
     - Danh sách Nhóm quyền (click vào thẻ/dòng để vào `/Admin/PermissionGroup/Detail/{id}` tick chọn các quyền thuộc nhóm và bật/tắt `CanDelegate` mặc định).
   - **Yêu cầu cấp quyền (`/Admin/PermissionRequest`):**
     - **Góc nhìn Admin:** Xem và duyệt/từ chối các yêu cầu xin cấp quyền từ nhân viên.
     - **Góc nhìn Nhân viên:** Xem lịch sử yêu cầu của mình và gửi yêu cầu xin cấp thêm quyền mới.
   - **Ủy quyền của tôi (`/Admin/Delegation`):**
     - Liệt kê các quyền mà nhân viên đang có kèm cờ `CanDelegate = true`, cho phép chọn đồng nghiệp + thời hạn để chia sẻ quyền, hoặc thu hồi quyền đã chia sẻ.

---

## 8. Lộ trình Triển khai Đề xuất (5 Giai đoạn)

1. **Giai đoạn 1 — Schema, Entities & Seed Catalog `[Đã hoàn thành]`:**
   - Thêm 8 Entities mới + cập nhật `User.cs`, `AppDbContext`, `UnitOfWork`.
   - Thêm DDL idempotent + Seed 22 `Permissions` chuẩn & 4 `Permission_Groups` mẫu + gán `IsSuperAdmin = true` cho tài khoản Admin gốc trong `DbSeeder.cs`.
2. **Giai đoạn 2 — Core Services & Permission Enforcement `[Đã hoàn thành]`:**
   - Xây dựng `PermissionService` (tổng hợp quyền hiệu lực, chống leo thang đặc quyền, thu hồi dây chuyền) & `[RequirePermission]` filter.
   - Gắn `[RequirePermission]` lên toàn bộ 10 Admin controllers hiện hữu và cập nhật Sidebar động tại `_PortalLayout.cshtml`.
3. **Giai đoạn 3 — Quản lý Nhân sự, Mời Email & Nhóm quyền `[Đã hoàn thành]`:**
   - Xây dựng `StaffController`, `PermissionGroupController`, luồng `AcceptStaffInvite` trong `AuthController` (kèm kiểm tra chặn email Employer/Candidate).
4. **Giai đoạn 4 — Xin cấp quyền & Ủy quyền (`PermissionRequest` & `Delegation`) `[Đã hoàn thành]`:**
   - Xây dựng `PermissionRequestController`, `DelegationController`, trang `/Admin/AccessDenied` có nút xin cấp quyền nhanh.
5. **Giai đoạn 5 — Cơ chế Staff Sandbox (Đa vai trò ngược) `[Tạm ngưng theo yêu cầu]`:**
   - Xây dựng `SwitchPersona` trong `AuthController`, tự tạo Sandbox Profile, nâng cấp nút `[Quản trị]` ở góc phải `_Layout.cshtml` & `_PortalLayout.cshtml` thành Dropdown chuyển vai trò `Admin / NTD / Ứng viên` cho tài khoản `IsInternalStaff = true`.
