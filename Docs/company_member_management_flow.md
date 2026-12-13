# TÀI LIỆU ĐẶC TẢ NGHIỆP VỤ & KIẾN TRÚC QUẢN LÝ THÀNH VIÊN DOANH NGHIỆP (COMPANY MEMBER MANAGEMENT)

Tài liệu này quy định chi tiết luồng nghiệp vụ, phân quyền nội bộ (RBAC) và giải pháp kỹ thuật cho phân hệ **Quản lý Thành viên Công ty (`Company_Members`)** trong Cổng Nhà tuyển dụng (Employer Portal).

---

## 1. Cơ sở Thiết kế & Cấu trúc Dữ liệu

Trong hệ thống tuyển dụng, một Doanh nghiệp có thể có nhiều nhân viên cùng tham gia quy trình tuyển dụng (Chủ doanh nghiệp, Trưởng nhóm tuyển dụng, Chuyên viên tuyển dụng). Cấu trúc bảng SQL Server tương ứng:

```sql
CREATE TABLE Company_Members (
    CompanyId INT NOT NULL,
    UserId INT NOT NULL,
    CompanyRole VARCHAR(50) DEFAULT 'HR_STAFF' CHECK (CompanyRole IN ('ADMIN', 'HR_MANAGER', 'HR_STAFF')),
    JoinedAt DATETIME DEFAULT GETDATE(),
    PRIMARY KEY (CompanyId, UserId),
    FOREIGN KEY (CompanyId) REFERENCES Companies(Id),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);
```

---

## 2. Ma trận Phân quyền Nội bộ (Role-Based Access Control)

Hệ thống phân cấp 3 vai trò nội bộ:

| Quyền hạn & Nghiệp vụ | `ADMIN` (Quản trị viên / Chủ DN) | `HR_MANAGER` (Trưởng nhóm tuyển dụng) | `HR_STAFF` (Chuyên viên HR) |
| :--- | :---: | :---: | :---: |
| **Cập nhật hồ sơ công ty** (Tên, MST, Địa chỉ, Logo, Giấy phép) | ✅ Toàn quyền | ❌ Chỉ xem | ❌ Chỉ xem |
| **Mời thành viên mới** | ✅ Toàn quyền | ✅ Mời được `HR_STAFF` | ❌ Không có quyền |
| **Thay đổi vai trò thành viên** | ✅ Toàn quyền | ❌ Không có quyền | ❌ Không có quyền |
| **Xóa thành viên khỏi công ty** | ✅ Toàn quyền (trừ chính mình nếu là Admin duy nhất) | ❌ Không có quyền | ❌ Không có quyền |
| **Đăng tin tuyển dụng mới (`CreateJob`)** | ✅ Có | ✅ Có | ❌ Không có quyền |
| **Sửa / Đóng / Mở lại tin tuyển dụng** | ✅ Có | ✅ Có | ❌ Không có quyền |
| **Xem danh sách ứng viên đã nộp vào tin tuyển dụng** | ✅ Có | ✅ Có | ✅ Có |
| **Cập nhật trạng thái hồ sơ ứng viên** (`VIEWED`, `INTERVIEW`, `REJECTED`) | ✅ Có | ✅ Có | ✅ Có |
| **Ghi chú nội bộ về ứng viên (`EmployerNote`)** | ✅ Có | ✅ Có | ✅ Có |

---

## 3. Chi Tiết Các Luồng Nghiệp Vụ Chính

### 3.1. Luồng Khởi tạo Chủ Sở Hữu (Founder / Initial Admin)
```mermaid
sequenceDiagram
    actor NTD as Nhà tuyển dụng
    participant Web as Web / API
    participant BLL as AuthService
    participant DB as SQL Server

    NTD->>Web: Điền form đăng ký Nhà tuyển dụng (Email, Pass, Tên công ty, MST)
    Web->>BLL: RegisterAsync(RegisterDto)
    BLL->>DB: INSERT Users (Role='EMPLOYER', IsEmailVerified=0, Status='INACTIVE')
    BLL->>DB: INSERT Companies (Status='PENDING')
    BLL->>DB: INSERT Company_Members (CompanyId, UserId, CompanyRole='ADMIN')
    BLL->>DB: INSERT User_Otps (OtpType='VERIFY_EMAIL')
    BLL-->>NTD: Gửi email OTP xác thực tài khoản
    NTD->>Web: Nhập mã OTP
    Web->>BLL: VerifyRegisterOtpAsync(email, otp)
    BLL->>DB: UPDATE Users (IsEmailVerified=1, Status='ACTIVE')
    BLL-->>NTD: Tài khoản được kích hoạt thành công
```

---

### 3.2. Luồng Mời Thành Viên Mới (Invite Member)

```mermaid
sequenceDiagram
    actor Admin as Admin / HR Manager
    participant Web as Employer/MemberController
    participant BLL as CompanyMemberService
    participant Mail as EmailService
    participant DB as SQL Server

    Admin->>Web: Mở Modal "Thêm thành viên", nhập Email, Tên, chọn Role
    Web->>BLL: InviteOrAddMemberAsync(companyId, dto, requesterUserId)
    BLL->>BLL: Kiểm tra quyền requester (Admin hoặc HR Manager mời HR Staff)
    alt Email đã có tài khoản trên hệ thống
        BLL->>DB: Kiểm tra xem User đã thuộc Công ty nào chưa
        alt Đã thuộc công ty khác
            BLL-->>Web: Lỗi: "Email này đã thuộc về một công ty khác."
        else Chưa thuộc công ty nào
            BLL->>DB: INSERT Company_Members (CompanyId, UserId, CompanyRole)
            BLL->>Mail: Gửi thông báo: "Bạn đã được thêm vào công ty [Tên công ty]"
            BLL-->>Web: Thêm thành viên thành công!
        end
    else Email chưa có tài khoản
        BLL->>BLL: Tạo mật khẩu mặc định an toàn & Băm BCrypt
        BLL->>DB: INSERT Users (Role='EMPLOYER', IsEmailVerified=1, Status='ACTIVE')
        BLL->>DB: INSERT Company_Members (CompanyId, UserId, CompanyRole)
        BLL->>Mail: Gửi email lời mời kèm Mật khẩu tạm thời & hướng dẫn đăng nhập
        BLL-->>Web: Đã tạo và gửi lời mời thành viên thành công!
    end
```

---

### 3.3. Luồng Ràng Buộc Bối Cảnh Khi Đăng Nhập (Company Context Binding)

Khi bất kỳ nhân sự nào thuộc công ty đăng nhập thành công:
1. Hệ thống tra cứu bảng `Company_Members` dựa trên `User.Id`.
2. Trích xuất `CompanyId` và `CompanyRole`.
3. Lưu các thông tin này vào **Claims**:
   - `ClaimTypes.NameIdentifier`: `UserId`
   - `ClaimTypes.Role`: `"EMPLOYER"`
   - `CompanyId`: `membership.CompanyId`
   - `CompanyRole`: `membership.CompanyRole` (`ADMIN`, `HR_MANAGER`, `HR_STAFF`)
4. Các Controller thuộc Cổng Employer (`JobController`, `ApplicationController`, `MemberController`) sẽ tự động trích xuất `CompanyId` và `CompanyRole` từ Claims của User đang đăng nhập:
   - Dữ liệu truy vấn luôn kèm điều kiện `WHERE CompanyId = @currentCompanyId`, **ngăn chặn tuyệt đối việc rò rỉ dữ liệu giữa các công ty khác nhau**.

---

### 3.4. Luồng Thay Đổi Vai Trò & Thu Hồi Quyền Thành Viên

- **Cập nhật vai trò (`UpdateRole`)**:
  - Chỉ thành viên có `CompanyRole == 'ADMIN'` mới có quyền thăng cấp / hạ cấp thành viên khác.
  - Không được hạ cấp Admin của chính mình nếu công ty chỉ còn duy nhất 1 Admin.
- **Xóa thành viên khỏi công ty (`RemoveMember`)**:
  - Chỉ `ADMIN` mới có quyền xóa.
  - Không cho phép xóa chính mình nếu là Admin duy nhất.
  - Khi thực hiện xóa: Xóa bản ghi trong `Company_Members`. Tài khoản User vẫn tồn tại nhưng lập tức mất quyền truy cập vào Cổng tuyển dụng của công ty đó.

---

## 4. Đặc Tả Kỹ Thuật (Technical Implementation)

### 4.1. DTOs (`RMS.BLL/DTOs/CompanyMemberDTOs.cs`)
- `CompanyMemberDto`: `UserId`, `Email`, `FullName`, `CompanyRole`, `JoinedAt`, `IsOwner`.
- `InviteMemberDto`: `Email`, `FullName`, `CompanyRole`.
- `UpdateMemberRoleDto`: `MemberUserId`, `NewRole`.
- `CompanyMemberResultDto`: `Success`, `Message`, `Data`.

### 4.2. Business Service (`RMS.BLL/Services/ICompanyMemberService.cs`)
```csharp
public interface ICompanyMemberService
{
    Task<List<CompanyMemberDto>> GetCompanyMembersAsync(int companyId);
    Task<CompanyMemberResultDto> InviteOrAddMemberAsync(int companyId, InviteMemberDto dto, int requesterUserId);
    Task<CompanyMemberResultDto> UpdateMemberRoleAsync(int companyId, int memberUserId, string newRole, int requesterUserId);
    Task<CompanyMemberResultDto> RemoveMemberAsync(int companyId, int memberUserId, int requesterUserId);
}
```

### 4.3. Presentation Controller (`RMS.Web/Areas/Employer/Controllers/MemberController.cs`)
- Route: `/Employer/Member`
- `[Area("Employer")]`, `[Authorize(Roles = "EMPLOYER,Employer")]`
- Actions:
  - `GET /Employer/Member` -> Danh sách thành viên + Modal mời thành viên.
  - `POST /Employer/Member/Invite` -> Mời hoặc thêm thành viên.
  - `POST /Employer/Member/UpdateRole` -> Đổi role.
  - `POST /Employer/Member/Remove` -> Xóa thành viên.

## Quy tắc tài khoản khi được mời, bị gỡ hoặc tự rời công ty

- Mỗi tài khoản chỉ được là thành viên của một công ty tại một thời điểm. Lời mời vào công ty khác bị từ chối và hiển thị tên công ty hiện tại; thành viên cần rời công ty cũ trước.
- Tài khoản đang có role `CANDIDATE` có thể được thêm vào công ty. Role gốc vẫn là `CANDIDATE`; membership cấp thêm role `EMPLOYER` trong claims khi công ty đã được duyệt. Hồ sơ ứng viên được giữ nguyên, nên người dùng tiếp tục quản lý CV và ứng tuyển.
- Tài khoản `EMPLOYER` là tài khoản đăng ký/đại diện nhà tuyển dụng nên không được mời làm thành viên công ty khác, kể cả khi dữ liệu cũ không còn membership. Nếu email đã là thành viên cùng công ty thì báo trùng; nếu đang thuộc công ty khác thì báo công ty hiện tại.
- Thành viên tự rời công ty bằng POST có chống CSRF. Admin chỉ được rời khi công ty còn một Admin khác; nếu là Admin cuối cùng, cần chuyển quyền trước.
- Khi bản ghi membership cuối cùng bị xóa (do tự rời hoặc Admin gỡ), role chuyển về `CANDIDATE`, hồ sơ ứng viên được giữ lại hoặc khôi phục/tạo tối thiểu, và refresh token bị thu hồi. Cookie employer được kiểm tra lại theo membership thực tế ở request kế tiếp.
- Nếu dữ liệu cũ còn nhiều membership cho cùng một tài khoản, chỉ chuyển role về `CANDIDATE` sau khi membership cuối cùng bị xóa.

Các quy tắc này xuất phát từ thiết kế `Users.Role` chỉ có một role toàn cục. Nếu sau này cần người dùng thuộc nhiều công ty cùng lúc, cần đổi quyền sang membership theo công ty và cập nhật các controller/authorization dùng `CompanyId`.

| Trạng thái trước khi mời | Kết quả |
| --- | --- |
| Email chưa có tài khoản | Tạo tài khoản `EMPLOYER`, hồ sơ hiển thị và membership công ty được chọn |
| Đã có role `CANDIDATE`, chưa có membership | Giữ role `CANDIDATE`, giữ hồ sơ ứng viên, thêm membership; cấp thêm quyền Employer theo membership |
| Đã có role `EMPLOYER`, chưa có membership | Từ chối; không dùng tài khoản đăng ký doanh nghiệp làm nhân sự công ty khác |
| Đã là thành viên công ty được mời | Báo đã là thành viên |
| Đang là thành viên công ty khác | Từ chối và báo tên công ty hiện tại |
| Role `EMPLOYER` nhưng chưa có membership | Từ chối: đây là tài khoản đăng ký/đại diện nhà tuyển dụng, không dùng làm nhân sự của công ty khác |
