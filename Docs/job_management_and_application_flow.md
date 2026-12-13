# TÀI LIỆU ĐẶC TẢ NGHIỆP VỤ & KIẾN TRÚC: QUẢN LÝ TIN TUYỂN DỤNG & QUY TRÌNH ỨNG TUYỂN (JOB MANAGEMENT & ATS PIPELINE)

Tài liệu này quy định chi tiết luồng nghiệp vụ, cơ chế phân quyền (RBAC), quy trình ứng tuyển, vòng đời xử lý hồ sơ (ATS) và cơ chế tự động gửi email thông báo kết quả (Đạt / Không đạt) cho ứng viên trong hệ thống Recruitment Management System.

---

## 1. Cơ sở Thiết kế & Cấu trúc Thực thể Dữ liệu

Phân hệ này vận hành dựa trên các bảng cốt lõi trong CSDL SQL Server:

```sql
-- 1. Bảng Tin tuyển dụng
CREATE TABLE Jobs (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CompanyId INT NOT NULL,
    LevelId INT,
    Title NVARCHAR(255) NOT NULL,
    SalaryMin DECIMAL(18,2),
    SalaryMax DECIMAL(18,2),
    IsSalaryAgreement BIT DEFAULT 0,
    JobDescription NVARCHAR(MAX) NOT NULL,
    Benefits NVARCHAR(MAX) NOT NULL,
    Quantity INT DEFAULT 1,
    JobType VARCHAR(50) CHECK (JobType IN ('FULL_TIME', 'PART_TIME', 'REMOTE')),
    Deadline DATE NOT NULL,
    Status VARCHAR(20) DEFAULT 'PUBLISHED' CHECK (Status IN ('PUBLISHED', 'CLOSED', 'EXPIRED')),
    IsDeleted BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CompanyId) REFERENCES Companies(Id),
    FOREIGN KEY (LevelId) REFERENCES Levels(Id)
);

-- 2. Liên kết Ngành nghề & Địa điểm (Quan hệ nhiều - nhiều)
CREATE TABLE Job_Categories (
    JobId INT NOT NULL,
    CategoryId INT NOT NULL,
    PRIMARY KEY (JobId, CategoryId),
    FOREIGN KEY (JobId) REFERENCES Jobs(Id) ON DELETE CASCADE,
    FOREIGN KEY (CategoryId) REFERENCES Categories(Id) ON DELETE CASCADE
);

CREATE TABLE Job_Locations (
    JobId INT NOT NULL,
    LocationId INT NOT NULL,
    PRIMARY KEY (JobId, LocationId),
    FOREIGN KEY (JobId) REFERENCES Jobs(Id) ON DELETE CASCADE,
    FOREIGN KEY (LocationId) REFERENCES Locations(Id) ON DELETE CASCADE
);

-- 3. Bảng Hồ sơ Ứng tuyển
CREATE TABLE Applications (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    JobId INT NOT NULL,
    CandidateId INT NOT NULL,
    CvId INT NOT NULL,
    CoverLetter NVARCHAR(MAX),
    Status VARCHAR(20) DEFAULT 'PENDING' CHECK (Status IN ('PENDING', 'VIEWED', 'INTERVIEW', 'REJECTED')),
    EmployerNote NVARCHAR(500),
    IsDeleted BIT DEFAULT 0,
    AppliedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME DEFAULT GETDATE(),
    CONSTRAINT UQ_Job_Candidate UNIQUE (JobId, CandidateId),
    FOREIGN KEY (JobId) REFERENCES Jobs(Id),
    FOREIGN KEY (CandidateId) REFERENCES Candidates(Id),
    FOREIGN KEY (CvId) REFERENCES Candidate_Cvs(Id)
);

-- 4. Bảng Lịch sử Chuyển trạng thái Hồ sơ (Audit Trail)
CREATE TABLE Application_Histories (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ApplicationId INT NOT NULL,
    OldStatus VARCHAR(20),
    NewStatus VARCHAR(20) NOT NULL,
    Note NVARCHAR(500),
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ApplicationId) REFERENCES Applications(Id)
);

-- 5. Bảng Tin đã lưu
CREATE TABLE Saved_Jobs (
    CandidateId INT NOT NULL,
    JobId INT NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    PRIMARY KEY (CandidateId, JobId),
    FOREIGN KEY (CandidateId) REFERENCES Candidates(Id),
    FOREIGN KEY (JobId) REFERENCES Jobs(Id)
);
```

---

## 2. Ma trận Phân quyền Nghiệp vụ (RBAC Matrix)

Dựa trên vai trò trong `Users.Role` và `Company_Members.CompanyRole`:

| Hành động & Nghiệp vụ | `ADMIN` (Chủ DN) | `HR_MANAGER` (Trưởng nhóm HR) | `HR_STAFF` (Chuyên viên HR) | `CANDIDATE` (Ứng viên) |
| :--- | :---: | :---: | :---: | :---: |
| **Đăng tin tuyển dụng mới (`Create Job`)** | ✅ Toàn quyền | ✅ Toàn quyền | ❌ Không có quyền | ❌ |
| **Chỉnh sửa tin tuyển dụng (`Edit Job`)** | ✅ Toàn quyền | ✅ Toàn quyền | ❌ Không có quyền | ❌ |
| **Đóng tin (`CLOSE`) / Mở lại (`RE-OPEN`)** | ✅ Toàn quyền | ✅ Toàn quyền | ❌ Không có quyền | ❌ |
| **Xóa mềm tin tuyển dụng (`Delete Job`)** | ✅ Toàn quyền | ❌ Không có quyền | ❌ Không có quyền | ❌ |
| **Xem danh sách ứng viên nộp vào Job** | ✅ Xem tất cả | ✅ Xem tất cả | ✅ Xem tất cả | ❌ |
| **Mở xem chi tiết CV ứng viên** | ✅ Có | ✅ Có | ✅ Có | ❌ |
| **Cập nhật trạng thái ứng viên (`VIEWED`, `INTERVIEW`, `REJECTED`)** | ✅ Có | ✅ Có | ✅ Có | ❌ |
| **Ghi chú nội bộ đánh giá ứng viên (`EmployerNote`)** | ✅ Có | ✅ Có | ✅ Có | ❌ |
| **Tìm kiếm & Xem chi tiết tin tuyển dụng** | ✅ | ✅ | ✅ | ✅ Toàn quyền |
| **Lưu tin tuyển dụng (`Saved_Jobs`)** | ❌ | ❌ | ❌ | ✅ Toàn quyền |
| **Nộp đơn ứng tuyển (`Apply Job`)** | ❌ | ❌ | ❌ | ✅ Toàn quyền |
| **Theo dõi lịch sử & kết quả ứng tuyển** | ❌ | ❌ | ❌ | ✅ Toàn quyền |

---

## 3. Luồng Nghiệp Vụ 1: Đăng & Quản Lý Tin Tuyển Dụng (Phía Nhà tuyển dụng)

### 3.1. Sơ đồ Luồng Đăng tin tuyển dụng
```mermaid
sequenceDiagram
    actor HR as Admin / HR Manager
    participant Web as Employer Portal (/Employer/Job)
    participant BLL as JobService
    participant DB as SQL Server (Jobs, Categories, Locations)
    
    HR->>Web: Nhấn "Tạo tin tuyển dụng mới"
    Web->>BLL: Lấy danh mục Categories, Locations, Levels
    Web-->>HR: Hiển thị Form đăng tin
    HR->>Web: Điền Tiêu đề, Mức lương, Hạn nộp (Deadline), Số lượng, Mô tả, Quyền lợi, chọn Ngành & Tỉnh/Thành
    Web->>BLL: CreateJobAsync(dto, companyId, currentUserId)
    BLL->>BLL: Kiểm tra quyền (Admin hoặc HR Manager)
    BLL->>BLL: Kiểm tra ràng buộc: Deadline >= Ngày mai; Lương Min <= Lương Max (nếu không Thỏa thuận)
    BLL->>DB: INSERT Jobs (CompanyId, Title, Status='PUBLISHED', ...)
    BLL->>DB: INSERT Job_Categories (JobId, CategoryId)
    BLL->>DB: INSERT Job_Locations (JobId, LocationId)
    BLL-->>Web: Tạo tin thành công!
    Web-->>HR: Chuyển hướng về Danh sách tin tuyển dụng
```

### 3.2. Vòng đời Trạng thái Tin Tuyển Dụng (Job Status Lifecycle)
- **`PUBLISHED` (Đang tuyển):** Tin hiển thị công khai trên cổng việc làm để ứng viên nộp hồ sơ.
- **`CLOSED` (Đã đóng tin):** Nhà tuyển dụng chủ động đóng tin khi đã tuyển đủ người hoặc tạm dừng đợt tuyển. Tin sẽ ẩn khỏi trang tìm kiếm công khai.
- **`EXPIRED` (Hết hạn nộp):** Khi ngày hiện tại vượt quá `Deadline`, hệ thống tự động khóa nhận đơn ứng tuyển mới.
- **`RE-OPEN` (Mở lại tin):** NTD gia hạn `Deadline` mới trong tương lai và chuyển trạng thái về `PUBLISHED`.
- **`Soft Delete` (Xóa mềm):** Đặt `IsDeleted = 1`. Bản ghi vẫn được lưu trữ để đảm bảo tính toàn vẹn dữ liệu cho các hồ sơ ứng tuyển cũ.

---

## 4. Luồng Nghiệp Vụ 2: Tìm Kiếm & Ứng Tuyển Việc Làm (Phía Ứng viên)

### 4.1. Sơ đồ Luồng Tìm kiếm & Nộp đơn
```mermaid
sequenceDiagram
    actor Cand as Ứng viên (Candidate)
    participant Web as Public Portal (/Job/Detail)
    participant BLL as ApplicationService
    participant DB as SQL Server (Applications, Candidate_Cvs)
    participant Mail as EmailService

    Cand->>Web: Tìm kiếm & Click xem chi tiết Job
    Web->>BLL: GetJobDetailAsync(jobId)
    BLL-->>Web: Trả về thông tin Job & Doanh nghiệp
    alt Chưa đăng nhập
        Cand->>Web: Nhấn nút "Ứng tuyển ngay"
        Web-->>Cand: Chuyển hướng tới trang Đăng nhập (/Auth/Login)
    else Đã đăng nhập vai trò Candidate
        Cand->>Web: Nhấn nút "Ứng tuyển ngay"
        Web->>BLL: Lấy danh sách CV của ứng viên (Candidate_Cvs)
        Web-->>Cand: Mở Modal ứng tuyển (Chọn CV có sẵn hoặc Upload CV mới, nhập Thư giới thiệu)
        Cand->>Web: Bấm "Xác nhận gửi hồ sơ"
        Web->>BLL: ApplyJobAsync(dto, candidateId)
        BLL->>DB: Kiểm tra xem đã nộp Job này chưa (UQ_Job_Candidate)
        alt Đã nộp trước đó
            BLL-->>Web: Báo lỗi "Bạn đã ứng tuyển vị trí này trước đó."
        else Chưa nộp
            BLL->>DB: INSERT Applications (JobId, CandidateId, CvId, CoverLetter, Status='PENDING')
            BLL->>DB: INSERT Application_Histories (ApplicationId, NewStatus='PENDING', Note='Ứng viên nộp hồ sơ')
            BLL->>Mail: Gửi email xác nhận nộp thành công cho Ứng viên
            BLL->>Mail: Gửi email thông báo hồ sơ mới cho Doanh nghiệp
            BLL-->>Web: Ứng tuyển thành công!
        end
    end
```

### 4.2. Ràng buộc ứng tuyển:
- **Tính duy nhất:** Mỗi ứng viên chỉ được nộp 1 lần cho 1 tin tuyển dụng (`UQ_Job_Candidate`).
- **CV đính kèm:** Bắt buộc phải có file CV hợp lệ (chọn từ danh sách đã lưu hoặc upload file `.pdf`, `.docx`, tối đa 5MB).
- **Lưu tin tuyển dụng (`Saved_Jobs`):** Ứng viên có thể bấm bookmark (Lưu việc làm) để lưu trữ và xem lại trong Cổng ứng viên.

---

## 5. Luồng Nghiệp Vụ 3: Quản Lý Hồ Sơ Ứng Tuyển & Tự Động Gửi Email Đạt / Rớt (ATS Pipeline)

### 5.1. Cỗ máy Trạng thái Hồ sơ (Application State Machine)

```mermaid
stateDiagram-v2
    [*] --> PENDING: Ứng viên nộp đơn
    PENDING --> VIEWED: NTD mở xem chi tiết CV
    VIEWED --> INTERVIEW: Đạt sơ loại -> Mời phỏng vấn (Tự động gửi Thư mời Phỏng vấn)
    VIEWED --> REJECTED: Hồ sơ không phù hợp (Tự động gửi Thư từ chối)
    INTERVIEW --> REJECTED: Phỏng vấn không đạt (Tự động gửi Thư từ chối)
    INTERVIEW --> [*]: Tuyển dụng thành công (Offer)
    REJECTED --> [*]
```

### 5.2. Quy trình Xử lý & Cơ chế Gửi Email Tự động:

#### Bước 1: Tiếp nhận (`PENDING`)
- Hồ sơ mới nộp, hiển thị nhãn màu xanh dương nổi bật trong danh sách ứng viên của NTD.

#### Bước 2: Xem hồ sơ (`VIEWED`)
- Khi nhân sự công ty (Admin, HR Manager hoặc HR Staff) bấm vào xem chi tiết hồ sơ hoặc tải CV, hệ thống tự động cập nhật trạng thái từ `PENDING` sang `VIEWED`.
- Ghi nhận lịch sử: `Application_Histories (OldStatus='PENDING', NewStatus='VIEWED', Note='NTD đã mở xem CV')`.

#### Bước 3: Đánh giá & Chuyển trạng thái kèm Gửi Email tự động

Sau khi xem xét CV, NTD đưa ra quyết định:

##### Trường hợp A: Đạt yêu cầu sơ bộ -> Mời phỏng vấn (`INTERVIEW`)
1. NTD chọn trạng thái **"Mời phỏng vấn"**.
2. Modal hiển thị cho phép nhập thông tin phỏng vấn:
   - **Hình thức phỏng vấn:** Trực tiếp tại văn phòng hoặc Online (Google Meet/Teams/Zoom).
   - **Thời gian phỏng vấn:** Ngày giờ dự kiến.
   - **Địa điểm / Đường link phỏng vấn:** Địa chỉ công ty hoặc URL phòng họp.
   - **Ghi chú thêm:** Người phỏng vấn, tài liệu cần mang theo,...
3. Hệ thống cập nhật:
   - Cập nhật `Applications.Status = 'INTERVIEW'`.
   - Lưu thông tin vào `Applications.EmployerNote`.
   - Thêm bản ghi vào `Application_Histories`.
4. **Hệ thống tự động gửi Email Thư Mời Phỏng Vấn** đến email ứng viên:
   - **Tiêu đề:** `[Thư mời phỏng vấn] Vị trí {JobTitle} - {CompanyName}`
   - **Nội dung email:**
     - Lời chúc mừng vì hồ sơ đã vượt qua vòng sơ loại.
     - Lịch hẹn chi tiết: Ngày, giờ, hình thức, địa điểm/link meeting.
     - Tên và số điện thoại liên hệ của nhân sự phụ trách.
     - Hướng dẫn phản hồi xác nhận tham dự.

##### Trường hợp B: Hồ sơ không phù hợp -> Từ chối (`REJECTED`)
1. NTD chọn trạng thái **"Từ chối hồ sơ"**.
2. Modal hiển thị cho phép chọn lý do từ chối (hoặc nhập lý do tùy chỉnh):
   - Kinh nghiệm chưa phù hợp với yêu cầu vị trí.
   - Mức lương mong muốn vượt quá ngân sách.
   - Kỹ năng chuyên môn chưa đáp ứng yêu cầu dự án.
   - Đã chọn đủ ứng viên cho đợt tuyển này.
3. Hệ thống cập nhật:
   - Cập nhật `Applications.Status = 'REJECTED'`.
   - Lưu lý do nội bộ vào `Applications.EmployerNote`.
   - Thêm bản ghi vào `Application_Histories`.
4. **Hệ thống tự động gửi Email Thư Từ Chối Lịch Sự (Regret Letter)** đến email ứng viên:
   - **Tiêu đề:** `[Thông báo kết quả ứng tuyển] Vị trí {JobTitle} - {CompanyName}`
   - **Nội dung email:**
     - Lời cảm ơn chân thành vì đã dành thời gian quan tâm và ứng tuyển vào công ty.
     - Thông báo khéo léo rằng hồ sơ chưa phù hợp với tiêu chí của vị trí ở thời điểm hiện tại.
     - Khẳng định hồ sơ đã được lưu trong cơ sở dữ liệu nhân tài của công ty và sẽ chủ động liên hệ lại khi có cơ hội mới phù hợp hơn.
     - Chúc ứng viên sớm tìm được công việc như ý.

---

## 6. Đặc Tả Kỹ Thuật (Technical Implementation Specifications)

### 6.1. DTOs Cần Xây Dựng (`RMS.BLL/DTOs/`)

#### Nhóm Job DTOs:
- `CreateJobDto`: `Title`, `LevelId`, `JobType`, `Quantity`, `Deadline`, `SalaryMin`, `SalaryMax`, `IsSalaryAgreement`, `JobDescription`, `Benefits`, `CategoryIds` (List<int>), `LocationIds` (List<int>).
- `UpdateJobDto`: Tương tự `CreateJobDto` kèm theo `JobId`.
- `JobDetailDto`: Thông tin đầy đủ của Job, thông tin Doanh nghiệp, danh sách ngành nghề, danh sách địa điểm, cờ `IsSaved`, cờ `HasApplied`.
- `JobFilterDto`: `Keyword`, `CategoryId`, `LocationId`, `LevelId`, `JobType`, `SalaryMin`, `Page`, `PageSize`.
- `EmployerJobItemDto`: `Id`, `Title`, `JobType`, `Deadline`, `Status`, `CreatedAt`, `TotalApplicants`, `PendingCount`, `InterviewCount`.

#### Nhóm Application DTOs:
- `ApplyJobDto`: `JobId`, `CvId`, `CoverLetter`, `NewCvFile` (IFormFile - trường hợp tải CV mới).
- `JobApplicationItemDto`: `ApplicationId`, `CandidateId`, `CandidateName`, `CandidateEmail`, `CandidatePhone`, `CvUrl`, `CvName`, `CoverLetter`, `Status`, `EmployerNote`, `AppliedAt`.
- `UpdateApplicationStatusDto`: `ApplicationId`, `NewStatus`, `InterviewTime`, `InterviewLocation`, `InterviewType`, `Note`, `SendEmail` (bool).
- `CandidateApplicationHistoryDto`: `ApplicationId`, `JobId`, `JobTitle`, `CompanyName`, `CompanyLogo`, `Status`, `AppliedAt`, `UpdatedAt`.

---

### 6.2. Business Services Cần Xây Dựng (`RMS.BLL/Services/`)

#### 1. `IJobService` & `JobService`:
```csharp
public interface IJobService
{
    Task<List<EmployerJobItemDto>> GetEmployerJobsAsync(int companyId, string statusFilter = null);
    Task<JobDetailDto> GetJobDetailForEditAsync(int jobId, int companyId);
    Task<ServiceResultDto> CreateJobAsync(CreateJobDto dto, int companyId, int userId);
    Task<ServiceResultDto> UpdateJobAsync(UpdateJobDto dto, int companyId, int userId);
    Task<ServiceResultDto> ChangeJobStatusAsync(int jobId, string newStatus, int companyId, int userId);
    Task<ServiceResultDto> DeleteJobAsync(int jobId, int companyId, int userId);
    
    // Public / Candidate API
    Task<PagedResultDto<JobCardDto>> SearchJobsAsync(JobFilterDto filter);
    Task<JobDetailDto> GetPublicJobDetailAsync(int jobId, int? candidateUserId = null);
}
```

#### 2. `IApplicationService` & `ApplicationService`:
```csharp
public interface IApplicationService
{
    // Candidate actions
    Task<ServiceResultDto> ApplyJobAsync(ApplyJobDto dto, int candidateUserId);
    Task<List<CandidateApplicationHistoryDto>> GetCandidateApplicationsAsync(int candidateUserId);
    Task<ServiceResultDto> ToggleSaveJobAsync(int jobId, int candidateUserId);
    
    // Employer actions
    Task<List<JobApplicationItemDto>> GetJobApplicationsAsync(int jobId, int companyId, string statusFilter = null);
    Task<JobApplicationItemDto> GetApplicationDetailAsync(int applicationId, int companyId, int userId);
    Task<ServiceResultDto> UpdateApplicationStatusAsync(UpdateApplicationStatusDto dto, int companyId, int userId);
}
```

---

### 6.3. Cấu Trúc Controllers & Views (`RMS.Web`)

#### Phía Nhà tuyển dụng (Area: `Employer`):
1. **`Employer/JobController`**:
   - `GET /Employer/Job`: Danh sách tin tuyển dụng, số lượng hồ sơ nộp, bộ lọc trạng thái.
   - `GET /Employer/Job/Create`: Form đăng tin mới với dropdown Level, Categories (multi-select), Locations (multi-select).
   - `POST /Employer/Job/Create`: Lưu tin tuyển dụng và gán quan hệ `Job_Categories`, `Job_Locations`.
   - `GET /Employer/Job/Edit/{id}`: Form chỉnh sửa tin.
   - `POST /Employer/Job/Edit`: Cập nhật thông tin tin tuyển dụng.
   - `POST /Employer/Job/ChangeStatus`: Đóng tin (`CLOSED`) hoặc Mở lại (`PUBLISHED`).
   - `POST /Employer/Job/Delete`: Xóa mềm tin (`IsDeleted = 1`).
2. **`Employer/ApplicationController`**:
   - `GET /Employer/Job/{jobId}/Candidates`: Danh sách ứng viên theo Job (giao diện Kanban hoặc Bảng lọc trạng thái `PENDING`, `VIEWED`, `INTERVIEW`, `REJECTED`).
   - `GET /Employer/Application/Detail/{id}`: Xem chi tiết CV, thư giới thiệu và lịch sử xử lý. Tự động chuyển trạng thái sang `VIEWED` nếu đang là `PENDING`.
   - `POST /Employer/Application/UpdateStatus`: Cập nhật trạng thái (`INTERVIEW` hoặc `REJECTED`) và tự động gửi email tương ứng.

#### Phía Khách & Ứng viên (Public & Area: `Candidate`):
1. **`JobController` (Public)**:
   - `GET /Job`: Tìm kiếm việc làm, lọc theo ngành nghề, vị trí, cấp bậc, mức lương.
   - `GET /Job/Detail/{id}`: Trang chi tiết việc làm, hiển thị nút "Ứng tuyển ngay" và nút "Lưu tin".
2. **`Candidate/ApplicationController`**:
   - `POST /Job/Apply`: Action nhận form ứng tuyển (chọn CV hoặc upload CV mới).
   - `GET /Candidate/Applications`: Trang "Việc làm đã nộp" hiển thị trạng thái hồ sơ theo thời gian thực.
   - `POST /Job/ToggleSave`: Bookmark / Bỏ lưu việc làm.
