# TÀI LIỆU THIẾT KẾ & SƠ ĐỒ CƠ SỞ DỮ LIỆU
## RECRUITMENT MANAGEMENT SYSTEM (RMS)

| Thông tin tài liệu | Chi tiết |
| :--- | :--- |
| **Hệ quản trị CSDL** | Microsoft SQL Server (Transact-SQL) |
| **Database Name** | `RecruitmentManagementSystem` |
| **Dự án** | Recruitment Management System (RMS) |
| **Chuẩn thiết kế** | Chuẩn hóa 3NF, Khóa ngoại toàn vẹn (Referential Integrity), Soft-Delete Pattern |
| **Tổng số bảng** | 21 bảng nghiệp vụ |
| **Phiên bản** | 2.0 (Cập nhật Job_Reports & Company Phone/Contact/Rejection) |
| **Ngày tạo** | 17/11/2026 |

---

## 1. SƠ ĐỒ THỰC THỂ QUAN HỆ TOÀN DIỆN (ERD - MERMAID DIAGRAM)

```mermaid
erDiagram
    %% ==========================================
    %% 1. TÀI KHOẢN & XÁC THỰC (AUTH & SECURITY)
    %% ==========================================
    Users ||--o{ User_Otps : "has"
    Users ||--o{ User_RefreshTokens : "issues"
    Users ||--o{ Notifications : "receives"
    Users ||--o| Candidates : "is"
    Users ||--o{ Company_Members : "participates"
    Users ||--o{ Job_Reports : "reports"

    Users {
        int Id PK
        varchar Email "Unique user email"
        varchar PasswordHash "BCrypt hashed password"
        varchar Role "CANDIDATE, EMPLOYER, ADMIN"
        bit IsEmailVerified "Email OTP verification flag"
        varchar Status "ACTIVE, INACTIVE, BLOCKED"
        bit IsDeleted "Soft delete flag"
        datetime CreatedAt
        datetime UpdatedAt
    }

    User_Otps {
        int Id PK
        int UserId FK
        varchar OtpCode "6 digits OTP"
        varchar OtpType "VERIFY_EMAIL, FORGOT_PASSWORD"
        datetime ExpiredAt "10 mins expiry"
        bit IsUsed
        datetime CreatedAt
    }

    User_RefreshTokens {
        int Id PK
        int UserId FK
        varchar Token "Cryptographic random token"
        varchar JwtId "Linked JWT JTI identifier"
        datetime ExpiredAt
        bit IsRevoked
        datetime CreatedAt
    }

    Notifications {
        int Id PK
        int UserId FK
        nvarchar Title
        nvarchar Content
        bit IsRead
        datetime CreatedAt
    }

    %% ==========================================
    %% 2. ỨNG VIÊN & HỒ SƠ CV (CANDIDATES & CVS)
    %% ==========================================
    Candidates ||--o{ Candidate_Cvs : "manages"
    Candidates ||--o{ Candidate_Skills : "possesses"
    Candidates ||--o{ Candidate_Experiences : "has"
    Candidates ||--o{ Candidate_Educations : "has"
    Candidates ||--o{ Saved_Jobs : "bookmarks"
    Candidates ||--o{ Applications : "submits"

    Candidates {
        int Id PK
        int UserId FK "One-to-One with Users"
        nvarchar FullName
        varchar Phone
        bit JobSearchStatus "Find job toggle"
        bit IsDeleted
        datetime CreatedAt
        datetime UpdatedAt
    }

    Candidate_Cvs {
        int Id PK
        int CandidateId FK
        nvarchar CvName "Display name of resume"
        varchar FileUrl "MinIO S3 storage URL"
        bit IsDefault "Default CV for 1-click apply"
        bit IsDeleted
        datetime CreatedAt
    }

    Candidate_Skills {
        int Id PK
        int CandidateId FK
        nvarchar SkillName
    }

    Candidate_Experiences {
        int Id PK
        int CandidateId FK
        nvarchar CompanyName
        nvarchar Position
        date StartDate
        date EndDate "Null if current working"
        nvarchar Description
    }

    Candidate_Educations {
        int Id PK
        int CandidateId FK
        nvarchar SchoolName
        nvarchar Major
        date StartDate
        date EndDate "Null if studying"
        nvarchar Description
    }

    %% ==========================================
    %% 3. DOANH NGHIỆP & THÀNH VIÊN (COMPANIES)
    %% ==========================================
    Companies ||--o{ Company_Members : "employs"
    Companies ||--o{ Jobs : "publishes"

    Companies {
        int Id PK
        nvarchar CompanyName
        varchar TaxCode "Tax code for verification"
        nvarchar Address
        varchar Website
        varchar LogoUrl "MinIO S3 URL"
        varchar BusinessLicenseUrl "License PDF on MinIO"
        varchar Status "PENDING, APPROVED, REJECTED, BLOCKED"
        nvarchar Phone "Hotline"
        nvarchar ContactName "Representative HR"
        nvarchar RejectionReason "Admin rejection feedback"
        bit IsDeleted
        datetime CreatedAt
        datetime UpdatedAt
    }

    Company_Members {
        int CompanyId PK,FK "Composite PK"
        int UserId PK,FK "Composite PK"
        varchar CompanyRole "ADMIN, HR_MANAGER, HR_STAFF"
        datetime JoinedAt
    }

    %% ==========================================
    %% 4. MASTER DATA (NGÀNH NGHỀ, ĐỊA ĐIỂM, CẤP BẬC)
    %% ==========================================
    Categories ||--o{ Job_Categories : "categorizes"
    Locations ||--o{ Job_Locations : "located_at"
    Levels ||--o{ Jobs : "requires"

    Categories {
        int Id PK
        nvarchar Name "IT, Marketing, Accounting..."
        nvarchar Description
    }

    Locations {
        int Id PK
        nvarchar Name "Ha Noi, TP HCM, Da Nang..."
        varchar Code
    }

    Levels {
        int Id PK
        nvarchar Name "Intern, Fresher, Junior, Senior..."
        nvarchar Description
    }

    %% ==========================================
    %% 5. VIỆC LÀM & TƯƠNG TÁC (JOBS)
    %% ==========================================
    Jobs ||--o{ Job_Categories : "has_category"
    Jobs ||--o{ Job_Locations : "has_location"
    Jobs ||--o{ Saved_Jobs : "is_saved"
    Jobs ||--o{ Applications : "receives_application"
    Jobs ||--o{ Job_Reports : "is_reported"

    Jobs {
        int Id PK
        int CompanyId FK
        int LevelId FK
        nvarchar Title
        decimal SalaryMin
        decimal SalaryMax
        bit IsSalaryAgreement "Negotiable salary flag"
        nvarchar JobDescription
        nvarchar Benefits
        int Quantity "Number of hires"
        varchar JobType "FULL_TIME, PART_TIME, REMOTE"
        date Deadline "Application deadline"
        varchar Status "PUBLISHED, CLOSED, EXPIRED, BLOCKED"
        bit IsDeleted
        datetime CreatedAt
        datetime UpdatedAt
    }

    Job_Categories {
        int JobId PK,FK "Composite PK"
        int CategoryId PK,FK "Composite PK"
    }

    Job_Locations {
        int JobId PK,FK "Composite PK"
        int LocationId PK,FK "Composite PK"
    }

    Saved_Jobs {
        int CandidateId PK,FK "Composite PK"
        int JobId PK,FK "Composite PK"
        datetime CreatedAt
    }

    %% ==========================================
    %% 6. ATS & BÁO CÁO VI PHẠM (APPLICATIONS & REPORTS)
    %% ==========================================
    Applications ||--o{ Application_Histories : "has_history"

    Applications {
        int Id PK
        int JobId FK
        int CandidateId FK
        int CvId FK
        nvarchar CoverLetter
        varchar Status "PENDING, VIEWED, INTERVIEW, REJECTED"
        nvarchar EmployerNote "Internal note for HR"
        bit IsDeleted
        datetime AppliedAt
        datetime UpdatedAt
    }

    Application_Histories {
        int Id PK
        int ApplicationId FK
        varchar OldStatus
        varchar NewStatus
        nvarchar Note
        datetime CreatedAt
    }

    Job_Reports {
        int Id PK
        int JobId FK
        int ReporterUserId FK "Null if anonymous"
        nvarchar ReporterEmail
        nvarchar ReporterName
        nvarchar Reason "FRAUD, FEES, INACCURATE, INAPPROPRIATE..."
        nvarchar Description "Violation details"
        nvarchar Status "PENDING, RESOLVED, DISMISSED"
        nvarchar AdminNote "Moderator resolution note"
        datetime CreatedAt
        datetime ResolvedAt
    }
```

---

## 2. KIẾN TRÚC PHÂN CỤM DỮ LIỆU (DATABASE SUBSYSTEMS)

Cơ sở dữ liệu được thiết kế thành **5 phân hệ logic** độc lập nhưng liên kết chặt chẽ qua các khóa ngoại:

```
┌────────────────────────────────────────────────────────────────────────┐
│                        RECRUITMENT DATABASE                            │
├─────────────────┬─────────────────┬──────────────────┬─────────────────┤
│ 1. AUTH & USER  │ 2. CANDIDATE    │ 3. EMPLOYER & CO │ 4. JOBS & MSTR  │
├─────────────────┼─────────────────┼──────────────────┼─────────────────┤
│ • Users         │ • Candidates    │ • Companies      │ • Jobs          │
│ • User_Otps     │ • Candidate_Cvs │ • Company_Members│ • Categories    │
│ • User_Refresh  │ • Skills        │                  │ • Locations     │
│ • Notifications │ • Experiences   │                  │ • Levels        │
│                 │ • Educations    │                  │ • Job_Categories│
│                 │ • Saved_Jobs    │                  │ • Job_Locations │
├─────────────────┴─────────────────┴──────────────────┴─────────────────┤
│                  5. ATS RECRUITMENT & MODERATION                       │
│ • Applications          • Application_Histories     • Job_Reports      │
└────────────────────────────────────────────────────────────────────────┘
```

---

## 3. TỪ ĐIỂN DỮ LIỆU CHI TIẾT (DATA DICTIONARY)

### Phân Hệ 1: Xác Thực & Người Dùng (Auth & Security)

#### 1. Bảng `Users` (Tài khoản người dùng toàn sàn)
| Tên Cột | Kiểu Dữ Liệu | Khóa | Ràng buộc | Mô tả Nghiệp vụ |
| :--- | :--- | :---: | :--- | :--- |
| `Id` | `INT` | **PK** | Identity(1,1), NOT NULL | Khóa chính mã người dùng |
| `Email` | `VARCHAR(255)` | | NOT NULL, Unique | Email đăng nhập định danh duy nhất |
| `PasswordHash` | `VARCHAR(255)` | | NOT NULL | Mật khẩu mã hóa bảo mật BCrypt |
| `Role` | `VARCHAR(20)` | | NOT NULL | Vai trò: `CANDIDATE`, `EMPLOYER`, `ADMIN` |
| `IsEmailVerified`| `BIT` | | DEFAULT 0 | Trạng thái xác thực Email qua OTP (True/False) |
| `Status` | `VARCHAR(20)` | | DEFAULT 'ACTIVE' | Trạng thái: `ACTIVE`, `INACTIVE`, `BLOCKED` |
| `IsDeleted` | `BIT` | | DEFAULT 0 | Cờ xóa mềm (Soft Delete) |
| `CreatedAt` | `DATETIME` | | NOT NULL, GETDATE() | Thời gian khởi tạo tài khoản |
| `UpdatedAt` | `DATETIME` | | NOT NULL, GETDATE() | Thời gian cập nhật gần nhất |

#### 2. Bảng `User_Otps` (Mã xác thực một lần)
| Tên Cột | Kiểu Dữ Liệu | Khóa | Ràng buộc | Mô tả Nghiệp vụ |
| :--- | :--- | :---: | :--- | :--- |
| `Id` | `INT` | **PK** | Identity(1,1) | Khóa chính mã OTP |
| `UserId` | `INT` | **FK** | NOT NULL, FK → `Users(Id)` | Người nhận mã OTP |
| `OtpCode` | `VARCHAR(6)` | | NOT NULL | Mã 6 chữ số ngẫu nhiên |
| `OtpType` | `VARCHAR(20)` | | NOT NULL | Loại OTP: `VERIFY_EMAIL`, `FORGOT_PASSWORD` |
| `ExpiredAt` | `DATETIME` | | NOT NULL | Hạn hiệu lực (mặc định 10 phút) |
| `IsUsed` | `BIT` | | DEFAULT 0 | Đã sử dụng hay chưa |
| `CreatedAt` | `DATETIME` | | NOT NULL, GETDATE() | Thời điểm sinh mã |

#### 3. Bảng `User_RefreshTokens` (Phiên duy trì đăng nhập)
| Tên Cột | Kiểu Dữ Liệu | Khóa | Ràng buộc | Mô tả Nghiệp vụ |
| :--- | :--- | :---: | :--- | :--- |
| `Id` | `INT` | **PK** | Identity(1,1) | Khóa chính token |
| `UserId` | `INT` | **FK** | NOT NULL, FK → `Users(Id)` | Chủ sở hữu token |
| `Token` | `VARCHAR(255)` | | NOT NULL | Chuỗi Refresh Token ngẫu nhiên an toàn |
| `JwtId` | `VARCHAR(255)` | | NOT NULL | Khóa JTI liên kết với Access Token JWT |
| `ExpiredAt` | `DATETIME` | | NOT NULL | Hạn token (mặc định 7 ngày) |
| `IsRevoked` | `BIT` | | DEFAULT 0 | Token đã bị thu hồi khi đăng xuất/đổi pass |
| `CreatedAt` | `DATETIME` | | NOT NULL, GETDATE() | Ngày cấp token |

#### 4. Bảng `Notifications` (Hệ thống thông báo Realtime)
| Tên Cột | Kiểu Dữ Liệu | Khóa | Ràng buộc | Mô tả Nghiệp vụ |
| :--- | :--- | :---: | :--- | :--- |
| `Id` | `INT` | **PK** | Identity(1,1) | Mã định danh thông báo |
| `UserId` | `INT` | **FK** | NOT NULL, FK → `Users(Id)` | Người nhận thông báo |
| `Title` | `NVARCHAR(255)` | | NOT NULL | Tiêu đề thông báo ngắn |
| `Content` | `NVARCHAR(MAX)` | | NOT NULL | Nội dung chi tiết thông báo |
| `IsRead` | `BIT` | | DEFAULT 0 | Trạng thái đã đọc |
| `CreatedAt` | `DATETIME` | | NOT NULL, GETDATE() | Thời gian phát thông báo |

---

### Phân Hệ 2: Ứng Viên & Quản Lý CV (Candidate Profile & CVs)

#### 5. Bảng `Candidates` (Hồ sơ người tìm việc)
| Tên Cột | Kiểu Dữ Liệu | Khóa | Ràng buộc | Mô tả Nghiệp vụ |
| :--- | :--- | :---: | :--- | :--- |
| `Id` | `INT` | **PK** | Identity(1,1) | Khóa chính hồ sơ ứng viên |
| `UserId` | `INT` | **FK** | NOT NULL, FK → `Users(Id)` (1:1) | Tài khoản sở hữu hồ sơ |
| `FullName` | `NVARCHAR(100)` | | NOT NULL | Họ và tên đầy đủ |
| `Phone` | `VARCHAR(20)` | | NULL | Số điện thoại cá nhân |
| `JobSearchStatus`| `BIT` | | DEFAULT 1 | Bật/tắt trạng thái đang tìm kiếm việc làm |
| `IsDeleted` | `BIT` | | DEFAULT 0 | Cờ xóa mềm |
| `CreatedAt` / `UpdatedAt` | `DATETIME` | | NOT NULL | Dấu thời gian tạo & cập nhật |

#### 6. Bảng `Candidate_Cvs` (Kho lưu trữ CV ứng viên trên MinIO S3)
| Tên Cột | Kiểu Dữ Liệu | Khóa | Ràng buộc | Mô tả Nghiệp vụ |
| :--- | :--- | :---: | :--- | :--- |
| `Id` | `INT` | **PK** | Identity(1,1) | Mã bản CV |
| `CandidateId` | `INT` | **FK** | NOT NULL, FK → `Candidates(Id)` | Ứng viên sở hữu CV |
| `CvName` | `NVARCHAR(255)` | | NOT NULL | Tên hiển thị (VD: CV Backend .NET 2026) |
| `FileUrl` | `VARCHAR(500)` | | NOT NULL | Đường dẫn lưu trữ object trên MinIO bucket `rms` |
| `IsDefault` | `BIT` | | DEFAULT 0 | Đánh dấu CV chính dùng để 1-click apply |
| `IsDeleted` | `BIT` | | DEFAULT 0 | Cờ xóa mềm |
| `CreatedAt` | `DATETIME` | | NOT NULL, GETDATE() | Thời điểm upload |

#### 7. Bảng `Candidate_Skills` (Kỹ năng chuyên môn)
| Tên Cột | Kiểu Dữ Liệu | Khóa | Ràng buộc | Mô tả Nghiệp vụ |
| :--- | :--- | :---: | :--- | :--- |
| `Id` | `INT` | **PK** | Identity(1,1) | Khóa chính kỹ năng |
| `CandidateId` | `INT` | **FK** | NOT NULL, FK → `Candidates(Id)` | Ứng viên |
| `SkillName` | `NVARCHAR(100)` | | NOT NULL | Tên kỹ năng: C#, SQL Server, React... |

#### 8. Bảng `Candidate_Experiences` (Kinh nghiệm làm việc)
| Tên Cột | Kiểu Dữ Liệu | Khóa | Ràng buộc | Mô tả Nghiệp vụ |
| :--- | :--- | :---: | :--- | :--- |
| `Id` | `INT` | **PK** | Identity(1,1) | Mã kinh nghiệm |
| `CandidateId` | `INT` | **FK** | NOT NULL, FK → `Candidates(Id)` | Ứng viên |
| `CompanyName` | `NVARCHAR(255)` | | NOT NULL | Tên công ty đã từng làm việc |
| `Position` | `NVARCHAR(100)` | | NOT NULL | Vị trí / Chức danh đảm nhiệm |
| `StartDate` | `DATE` | | NOT NULL | Thời gian bắt đầu |
| `EndDate` | `DATE` | | NULL | Thời gian kết thúc (Null nếu đang làm) |
| `Description` | `NVARCHAR(MAX)` | | NULL | Mô tả công việc và thành tựu |

#### 9. Bảng `Candidate_Educations` (Trình độ học vấn)
| Tên Cột | Kiểu Dữ Liệu | Khóa | Ràng buộc | Mô tả Nghiệp vụ |
| :--- | :--- | :---: | :--- | :--- |
| `Id` | `INT` | **PK** | Identity(1,1) | Mã học vấn |
| `CandidateId` | `INT` | **FK** | NOT NULL, FK → `Candidates(Id)` | Ứng viên |
| `SchoolName` | `NVARCHAR(255)` | | NOT NULL | Tên trường Đại học / Cao đẳng / Tổ chức |
| `Major` | `NVARCHAR(100)` | | NOT NULL | Chuyên ngành học tập |
| `StartDate` | `DATE` | | NOT NULL | Năm bắt đầu |
| `EndDate` | `DATE` | | NULL | Năm tốt nghiệp |
| `Description` | `NVARCHAR(MAX)` | | NULL | Bằng cấp, GPA, học bổng |

---

### Phân Hệ 3: Doanh Nghiệp & Thành Viên (Company & Members)

#### 10. Bảng `Companies` (Hồ sơ Doanh nghiệp & Kiểm duyệt pháp lý)
| Tên Cột | Kiểu Dữ Liệu | Khóa | Ràng buộc | Mô tả Nghiệp vụ |
| :--- | :--- | :---: | :--- | :--- |
| `Id` | `INT` | **PK** | Identity(1,1) | Mã doanh nghiệp |
| `CompanyName` | `NVARCHAR(255)` | | NOT NULL | Tên đầy đủ của công ty theo ĐKKD |
| `TaxCode` | `VARCHAR(50)` | | NOT NULL | Mã số thuế doanh nghiệp (dùng xác minh) |
| `Address` | `NVARCHAR(500)` | | NOT NULL | Địa chỉ trụ sở chính |
| `Website` | `VARCHAR(255)` | | NULL | Địa chỉ Website chính thức |
| `Phone` | `NVARCHAR(50)` | | NULL | Số điện thoại hotline liên hệ |
| `ContactName` | `NVARCHAR(255)` | | NULL | Họ tên đại diện pháp luật hoặc HR |
| `LogoUrl` | `VARCHAR(500)` | | NULL | Đường dẫn Logo lưu trên MinIO |
| `BusinessLicenseUrl` | `VARCHAR(500)` | | NOT NULL | Đường dẫn file scan Giấy phép ĐKKD trên MinIO |
| `Status` | `VARCHAR(20)` | | DEFAULT 'PENDING' | Trạng thái: `PENDING`, `APPROVED`, `REJECTED`, `BLOCKED` |
| `RejectionReason` | `NVARCHAR(1000)`| | NULL | Lý do Admin từ chối phê duyệt hồ sơ |
| `IsDeleted` | `BIT` | | DEFAULT 0 | Cờ xóa mềm |
| `CreatedAt` / `UpdatedAt` | `DATETIME` | | NOT NULL | Dấu thời gian đăng ký & phê duyệt |

#### 11. Bảng `Company_Members` (Thành viên nhân sự thuộc công ty)
| Tên Cột | Kiểu Dữ Liệu | Khóa | Ràng buộc | Mô tả Nghiệp vụ |
| :--- | :--- | :---: | :--- | :--- |
| `CompanyId` | `INT` | **PK, FK** | NOT NULL, FK → `Companies(Id)` | Khóa chính kép (Composite Key) |
| `UserId` | `INT` | **PK, FK** | NOT NULL, FK → `Users(Id)` | Khóa chính kép (Composite Key) |
| `CompanyRole` | `VARCHAR(50)` | | DEFAULT 'HR_STAFF' | Quyền hạn: `ADMIN`, `HR_MANAGER`, `HR_STAFF` |
| `JoinedAt` | `DATETIME` | | NOT NULL, GETDATE() | Thời gian tham gia công ty |

---

### Phân Hệ 4: Tin Tuyển Dụng & Master Data (Jobs & Categories)

#### 12. Bảng `Jobs` (Tin tuyển dụng việc làm)
| Tên Cột | Kiểu Dữ Liệu | Khóa | Ràng buộc | Mô tả Nghiệp vụ |
| :--- | :--- | :---: | :--- | :--- |
| `Id` | `INT` | **PK** | Identity(1,1) | Mã tin tuyển dụng |
| `CompanyId` | `INT` | **FK** | NOT NULL, FK → `Companies(Id)` | Doanh nghiệp đăng tuyển |
| `LevelId` | `INT` | **FK** | NULL, FK → `Levels(Id)` | Cấp bậc tuyển dụng |
| `Title` | `NVARCHAR(255)` | | NOT NULL | Tiêu đề vị trí việc làm |
| `SalaryMin` | `DECIMAL(18,2)` | | NULL | Mức lương tối thiểu (VNĐ) |
| `SalaryMax` | `DECIMAL(18,2)` | | NULL | Mức lương tối đa (VNĐ) |
| `IsSalaryAgreement`| `BIT` | | DEFAULT 0 | Lương thỏa thuận (True/False) |
| `JobDescription` | `NVARCHAR(MAX)`| | NOT NULL | Chi tiết mô tả công việc, yêu cầu |
| `Benefits` | `NVARCHAR(MAX)`| | NOT NULL | Chế độ đãi ngộ, bảo hiểm, thưởng |
| `Quantity` | `INT` | | DEFAULT 1 | Số lượng nhân sự cần tuyển |
| `JobType` | `VARCHAR(50)` | | DEFAULT 'FULL_TIME' | Hình thức: `FULL_TIME`, `PART_TIME`, `REMOTE` |
| `Deadline` | `DATE` | | NOT NULL | Hạn chót nhận hồ sơ |
| `Status` | `VARCHAR(20)` | | DEFAULT 'PUBLISHED'| Trạng thái: `PUBLISHED`, `CLOSED`, `EXPIRED`, `BLOCKED` |
| `IsDeleted` | `BIT` | | DEFAULT 0 | Cờ xóa mềm |
| `CreatedAt` / `UpdatedAt` | `DATETIME` | | NOT NULL | Dấu thời gian đăng & cập nhật |

#### 13. Bảng `Categories` (Master Data: Danh mục Ngành nghề)
| Tên Cột | Kiểu Dữ Liệu | Khóa | Ràng buộc | Mô tả Nghiệp vụ |
| :--- | :--- | :---: | :--- | :--- |
| `Id` | `INT` | **PK** | Identity(1,1) | Mã ngành nghề |
| `Name` | `NVARCHAR(100)` | | NOT NULL | Tên ngành nghề: Công nghệ thông tin, Kế toán... |
| `Description` | `NVARCHAR(500)` | | NULL | Mô tả phạm vi ngành nghề |

#### 14. Bảng `Locations` (Master Data: Tỉnh / Thành phố)
| Tên Cột | Kiểu Dữ Liệu | Khóa | Ràng buộc | Mô tả Nghiệp vụ |
| :--- | :--- | :---: | :--- | :--- |
| `Id` | `INT` | **PK** | Identity(1,1) | Mã địa điểm |
| `Name` | `NVARCHAR(100)` | | NOT NULL | Tên địa phương: Hà Nội, TP. Hồ Chí Minh... |
| `Code` | `VARCHAR(20)` | | NULL | Mã hành chính tỉnh thành |

#### 15. Bảng `Levels` (Master Data: Cấp bậc công việc)
| Tên Cột | Kiểu Dữ Liệu | Khóa | Ràng buộc | Mô tả Nghiệp vụ |
| :--- | :--- | :---: | :--- | :--- |
| `Id` | `INT` | **PK** | Identity(1,1) | Mã cấp bậc |
| `Name` | `NVARCHAR(100)` | | NOT NULL | Tên: Intern, Fresher, Junior, Middle, Senior, Manager |
| `Description` | `NVARCHAR(500)` | | NULL | Định nghĩa số năm kinh nghiệm yêu cầu |

#### 16. Bảng `Job_Categories` (Liên kết N-N Tin tuyển dụng & Ngành nghề)
| Tên Cột | Kiểu Dữ Liệu | Khóa | Ràng buộc | Mô tả Nghiệp vụ |
| :--- | :--- | :---: | :--- | :--- |
| `JobId` | `INT` | **PK, FK** | NOT NULL, FK → `Jobs(Id)` | Khóa chính kép (Composite Key) |
| `CategoryId` | `INT` | **PK, FK** | NOT NULL, FK → `Categories(Id)` | Khóa chính kép (Composite Key) |

#### 17. Bảng `Job_Locations` (Liên kết N-N Tin tuyển dụng & Địa điểm)
| Tên Cột | Kiểu Dữ Liệu | Khóa | Ràng buộc | Mô tả Nghiệp vụ |
| :--- | :--- | :---: | :--- | :--- |
| `JobId` | `INT` | **PK, FK** | NOT NULL, FK → `Jobs(Id)` | Khóa chính kép (Composite Key) |
| `LocationId` | `INT` | **PK, FK** | NOT NULL, FK → `Locations(Id)` | Khóa chính kép (Composite Key) |

#### 18. Bảng `Saved_Jobs` (Việc làm đã lưu của Ứng viên)
| Tên Cột | Kiểu Dữ Liệu | Khóa | Ràng buộc | Mô tả Nghiệp vụ |
| :--- | :--- | :---: | :--- | :--- |
| `CandidateId` | `INT` | **PK, FK** | NOT NULL, FK → `Candidates(Id)` | Khóa chính kép (Composite Key) |
| `JobId` | `INT` | **PK, FK** | NOT NULL, FK → `Jobs(Id)` | Khóa chính kép (Composite Key) |
| `CreatedAt` | `DATETIME` | | NOT NULL, GETDATE() | Ngày lưu tin |

---

### Phân Hệ 5: Quy Trình ATS & Kiểm Duyệt Vi Phạm (Applications & Reports)

#### 19. Bảng `Applications` (Hồ sơ ứng tuyển của Ứng viên)
| Tên Cột | Kiểu Dữ Liệu | Khóa | Ràng buộc | Mô tả Nghiệp vụ |
| :--- | :--- | :---: | :--- | :--- |
| `Id` | `INT` | **PK** | Identity(1,1) | Mã hồ sơ ứng tuyển |
| `JobId` | `INT` | **FK** | NOT NULL, FK → `Jobs(Id)` | Tin tuyển dụng được nộp |
| `CandidateId` | `INT` | **FK** | NOT NULL, FK → `Candidates(Id)` | Ứng viên nộp đơn |
| `CvId` | `INT` | **FK** | NOT NULL, FK → `Candidate_Cvs(Id)`| Bản CV được đính kèm theo đơn |
| `CoverLetter` | `NVARCHAR(MAX)`| | NULL | Thư giới thiệu bản thân |
| `Status` | `VARCHAR(20)` | | DEFAULT 'PENDING' | Tiến trình ATS: `PENDING`, `VIEWED`, `INTERVIEW`, `REJECTED` |
| `EmployerNote`| `NVARCHAR(500)`| | NULL | Ghi chú bí mật nội bộ của Nhà tuyển dụng |
| `IsDeleted` | `BIT` | | DEFAULT 0 | Cờ xóa mềm |
| `AppliedAt` / `UpdatedAt`| `DATETIME`| | NOT NULL | Dấu thời gian nộp đơn & đổi trạng thái |

#### 20. Bảng `Application_Histories` (Nhật ký lịch sử tiến trình ATS)
| Tên Cột | Kiểu Dữ Liệu | Khóa | Ràng buộc | Mô tả Nghiệp vụ |
| :--- | :--- | :---: | :--- | :--- |
| `Id` | `INT` | **PK** | Identity(1,1) | Mã dòng lịch sử |
| `ApplicationId`| `INT` | **FK** | NOT NULL, FK → `Applications(Id)` | Hồ sơ ứng tuyển liên quan |
| `OldStatus` | `VARCHAR(20)` | | NULL | Trạng thái trước khi đổi |
| `NewStatus` | `VARCHAR(20)` | | NOT NULL | Trạng thái mới được áp dụng |
| `Note` | `NVARCHAR(500)` | | NULL | Ghi chú lý do chuyển bước |
| `CreatedAt` | `DATETIME` | | NOT NULL, GETDATE() | Thời điểm ghi nhận thao tác |

#### 21. Bảng `Job_Reports` (Kiểm duyệt Báo cáo vi phạm tin tuyển dụng)
| Tên Cột | Kiểu Dữ Liệu | Khóa | Ràng buộc | Mô tả Nghiệp vụ |
| :--- | :--- | :---: | :--- | :--- |
| `Id` | `INT` | **PK** | Identity(1,1) | Mã báo cáo vi phạm |
| `JobId` | `INT` | **FK** | NOT NULL, FK → `Jobs(Id)` | Tin tuyển dụng bị tố cáo |
| `ReporterUserId`| `INT` | **FK** | NULL, FK → `Users(Id)` | Tài khoản người báo cáo (nếu đã đăng nhập) |
| `ReporterEmail`| `NVARCHAR(255)`| | NOT NULL | Email liên hệ của người báo cáo |
| `ReporterName` | `NVARCHAR(255)`| | NULL | Tên người báo cáo |
| `Reason` | `NVARCHAR(100)` | | NOT NULL | Loại vi phạm: `FRAUD`, `FEES`, `INACCURATE`, `INAPPROPRIATE`, `EXPIRED`, `OTHER` |
| `Description` | `NVARCHAR(2000)`| | NOT NULL | Mô tả chi tiết hành vi sai phạm & bằng chứng |
| `Status` | `NVARCHAR(50)` | | DEFAULT 'PENDING' | Trạng thái xử lý của Admin: `PENDING`, `RESOLVED`, `DISMISSED` |
| `AdminNote` | `NVARCHAR(1000)`| | NULL | Ghi chú phân xử và lý do khóa tin của Quản trị viên |
| `CreatedAt` | `DATETIME` | | NOT NULL, GETDATE() | Thời điểm người dùng gửi báo cáo |
| `ResolvedAt` | `DATETIME` | | NULL | Thời điểm Admin hoàn tất xử lý |

---

## 4. MA TRẬN KHÓA NGOẠI & QUAN HỆ TOÀN VẸN (FOREIGN KEYS MATRIX)

| Bảng Nguồn (Child Table) | Cột Khóa Ngoại | Bảng Tham Chiếu (Parent Table) | Cột Khóa Chính | Hành Vi Ràng Buộc |
| :--- | :--- | :--- | :--- | :--- |
| `User_Otps` | `UserId` | `Users` | `Id` | ON DELETE NO ACTION |
| `User_RefreshTokens` | `UserId` | `Users` | `Id` | ON DELETE NO ACTION |
| `Notifications` | `UserId` | `Users` | `Id` | ON DELETE NO ACTION |
| `Candidates` | `UserId` | `Users` | `Id` | ON DELETE NO ACTION (1:1 Logic) |
| `Candidate_Cvs` | `CandidateId` | `Candidates` | `Id` | ON DELETE NO ACTION |
| `Candidate_Skills` | `CandidateId` | `Candidates` | `Id` | ON DELETE NO ACTION |
| `Candidate_Experiences` | `CandidateId` | `Candidates` | `Id` | ON DELETE NO ACTION |
| `Candidate_Educations` | `CandidateId` | `Candidates` | `Id` | ON DELETE NO ACTION |
| `Company_Members` | `CompanyId` | `Companies` | `Id` | ON DELETE NO ACTION |
| `Company_Members` | `UserId` | `Users` | `Id` | ON DELETE NO ACTION |
| `Jobs` | `CompanyId` | `Companies` | `Id` | ON DELETE NO ACTION |
| `Jobs` | `LevelId` | `Levels` | `Id` | ON DELETE SET NULL |
| `Job_Categories` | `JobId` | `Jobs` | `Id` | ON DELETE CASCADE |
| `Job_Categories` | `CategoryId` | `Categories` | `Id` | ON DELETE CASCADE |
| `Job_Locations` | `JobId` | `Jobs` | `Id` | ON DELETE CASCADE |
| `Job_Locations` | `LocationId` | `Locations` | `Id` | ON DELETE CASCADE |
| `Saved_Jobs` | `CandidateId` | `Candidates` | `Id` | ON DELETE NO ACTION |
| `Saved_Jobs` | `JobId` | `Jobs` | `Id` | ON DELETE NO ACTION |
| `Applications` | `JobId` | `Jobs` | `Id` | ON DELETE NO ACTION |
| `Applications` | `CandidateId` | `Candidates` | `Id` | ON DELETE NO ACTION |
| `Applications` | `CvId` | `Candidate_Cvs` | `Id` | ON DELETE NO ACTION |
| `Application_Histories`| `ApplicationId`| `Applications` | `Id` | ON DELETE NO ACTION |
| `Job_Reports` | `JobId` | `Jobs` | `Id` | ON DELETE NO ACTION |
| `Job_Reports` | `ReporterUserId`| `Users` | `Id` | ON DELETE SET NULL |
