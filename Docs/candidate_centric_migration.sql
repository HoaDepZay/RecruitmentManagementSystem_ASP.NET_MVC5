-- ============================================================
-- SQL MIGRATION: Candidate-Centric Extension
-- Hệ thống: Recruitment Management System (RMS)
-- Ngày tạo: 2026-10-30
-- Mô tả: Thêm các bảng mới hỗ trợ nghiệp vụ Candidate-Centric
--         (Job Alerts, Company Reviews, Follow Company, Career Expectations)
-- ============================================================

-- ----------------------------------------------------------------
-- BƯỚC 0: MỞ RỘNG BẢNG Candidates (ALTER TABLE)
-- ----------------------------------------------------------------
-- Chạy từng lệnh ALTER TABLE riêng lẻ để tránh lỗi nếu cột đã tồn tại.
-- Bỏ comment "--" trước từng lệnh khi cần thực thi.

-- Thêm ảnh đại diện ứng viên
-- ALTER TABLE Candidates ADD AvatarUrl VARCHAR(500) NULL;

-- Thêm giới thiệu ngắn (headline/tagline)
-- ALTER TABLE Candidates ADD Headline NVARCHAR(255) NULL;

-- Thêm cờ hồ sơ công khai (NTD có thể tìm kiếm)
-- ALTER TABLE Candidates ADD IsPublicProfile BIT NOT NULL DEFAULT 0;

-- ----------------------------------------------------------------
-- BƯỚC 1: TẠO BẢNG Candidate_JobAlerts
-- ----------------------------------------------------------------
-- Lưu trữ các bộ tiêu chí thông báo việc làm tự động của ứng viên.
-- Mỗi ứng viên tối đa 5 job alerts đang hoạt động (kiểm tra tại BLL).
-- ----------------------------------------------------------------
CREATE TABLE Candidate_JobAlerts (
    Id          INT             IDENTITY(1,1)   PRIMARY KEY,
    CandidateId INT             NOT NULL,
    AlertName   NVARCHAR(100)   NOT NULL,           -- Tên alert do ứng viên đặt
    Keywords    NVARCHAR(255)   NULL,               -- Từ khóa tìm kiếm (match với Job.Title, JobDescription)
    CategoryId  INT             NULL,               -- Lọc theo ngành nghề
    LocationId  INT             NULL,               -- Lọc theo địa điểm
    SalaryMin   DECIMAL(18,2)   NULL,               -- Mức lương tối thiểu mong muốn
    SalaryMax   DECIMAL(18,2)   NULL,               -- Mức lương tối đa mong muốn
    JobType     VARCHAR(50)     NULL                -- Loại hình công việc: FULL_TIME / PART_TIME / REMOTE
        CONSTRAINT CK_JobAlert_JobType CHECK (JobType IN ('FULL_TIME', 'PART_TIME', 'REMOTE') OR JobType IS NULL),
    IsActive    BIT             NOT NULL DEFAULT 1, -- Bật/tắt alert
    CreatedAt   DATETIME        NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_JobAlert_Candidate    FOREIGN KEY (CandidateId)   REFERENCES Candidates(Id),
    CONSTRAINT FK_JobAlert_Category     FOREIGN KEY (CategoryId)    REFERENCES Categories(Id),
    CONSTRAINT FK_JobAlert_Location     FOREIGN KEY (LocationId)    REFERENCES Locations(Id)
);
GO

-- Index để tìm nhanh alerts của một ứng viên
CREATE INDEX IX_JobAlert_CandidateId ON Candidate_JobAlerts (CandidateId);
-- Index để lọc alerts đang active
CREATE INDEX IX_JobAlert_IsActive ON Candidate_JobAlerts (IsActive);
GO

-- ----------------------------------------------------------------
-- BƯỚC 2: TẠO BẢNG Company_Reviews
-- ----------------------------------------------------------------
-- Lưu trữ đánh giá của ứng viên về công ty mà họ đã ứng tuyển.
-- Ràng buộc: mỗi ứng viên chỉ review 1 lần / 1 công ty (UNIQUE).
-- ----------------------------------------------------------------
CREATE TABLE Company_Reviews (
    Id          INT             IDENTITY(1,1)   PRIMARY KEY,
    CandidateId INT             NOT NULL,
    CompanyId   INT             NOT NULL,
    Rating      TINYINT         NOT NULL            -- Điểm đánh giá từ 1 đến 5 sao
        CONSTRAINT CK_Review_Rating CHECK (Rating BETWEEN 1 AND 5),
    Title       NVARCHAR(255)   NULL,               -- Tiêu đề đánh giá
    Content     NVARCHAR(MAX)   NULL,               -- Nội dung chi tiết
    IsAnonymous BIT             NOT NULL DEFAULT 0, -- Đánh giá ẩn danh (không hiển thị tên)
    Status      VARCHAR(20)     NOT NULL DEFAULT 'VISIBLE' -- Trạng thái hiển thị
        CONSTRAINT CK_Review_Status CHECK (Status IN ('VISIBLE', 'HIDDEN')),
    CreatedAt   DATETIME        NOT NULL DEFAULT GETDATE(),
    UpdatedAt   DATETIME        NOT NULL DEFAULT GETDATE(),

    -- Mỗi ứng viên chỉ được review 1 lần / 1 công ty
    CONSTRAINT UQ_Candidate_Company_Review  UNIQUE (CandidateId, CompanyId),
    CONSTRAINT FK_Review_Candidate          FOREIGN KEY (CandidateId)   REFERENCES Candidates(Id),
    CONSTRAINT FK_Review_Company            FOREIGN KEY (CompanyId)     REFERENCES Companies(Id)
);
GO

-- Index để tìm nhanh reviews của một công ty
CREATE INDEX IX_Review_CompanyId ON Company_Reviews (CompanyId);
-- Index để tìm reviews của một ứng viên
CREATE INDEX IX_Review_CandidateId ON Company_Reviews (CandidateId);
-- Index để lọc reviews đang hiển thị
CREATE INDEX IX_Review_Status ON Company_Reviews (Status);
GO

-- ----------------------------------------------------------------
-- BƯỚC 3: TẠO BẢNG Candidate_FollowedCompanies
-- ----------------------------------------------------------------
-- Lưu trữ mối quan hệ follow giữa ứng viên và công ty.
-- Dùng Composite PK (CandidateId, CompanyId) thay vì surrogate key.
-- Không giới hạn số công ty follow.
-- ----------------------------------------------------------------
CREATE TABLE Candidate_FollowedCompanies (
    CandidateId INT      NOT NULL,
    CompanyId   INT      NOT NULL,
    FollowedAt  DATETIME NOT NULL DEFAULT GETDATE(), -- Thời điểm follow

    CONSTRAINT PK_FollowedCompanies    PRIMARY KEY (CandidateId, CompanyId),
    CONSTRAINT FK_Follow_Candidate     FOREIGN KEY (CandidateId)   REFERENCES Candidates(Id),
    CONSTRAINT FK_Follow_Company       FOREIGN KEY (CompanyId)     REFERENCES Companies(Id)
);
GO

-- Index để tìm nhanh danh sách công ty mà một ứng viên đang follow
CREATE INDEX IX_Follow_CandidateId ON Candidate_FollowedCompanies (CandidateId);
-- Index để tìm nhanh danh sách ứng viên đang follow một công ty
CREATE INDEX IX_Follow_CompanyId ON Candidate_FollowedCompanies (CompanyId);
GO

-- ----------------------------------------------------------------
-- BƯỚC 4: TẠO BẢNG Candidate_CareerExpectations
-- ----------------------------------------------------------------
-- Lưu trữ kỳ vọng nghề nghiệp của ứng viên.
-- Mỗi ứng viên chỉ có TỐI ĐA 1 bản ghi (UNIQUE CandidateId).
-- Dùng Upsert (INSERT OR UPDATE) khi cập nhật.
-- ----------------------------------------------------------------
CREATE TABLE Candidate_CareerExpectations (
    Id                  INT             IDENTITY(1,1)   PRIMARY KEY,
    CandidateId         INT             NOT NULL        UNIQUE, -- Mỗi ứng viên 1 bản ghi
    DesiredSalaryMin    DECIMAL(18,2)   NULL,                   -- Mức lương tối thiểu mong muốn
    DesiredSalaryMax    DECIMAL(18,2)   NULL,                   -- Mức lương tối đa mong muốn
    DesiredJobType      VARCHAR(50)     NULL                    -- Loại hình công việc mong muốn
        CONSTRAINT CK_CareerExp_JobType CHECK (DesiredJobType IN ('FULL_TIME', 'PART_TIME', 'REMOTE', 'ANY') OR DesiredJobType IS NULL),
    DesiredLocationId   INT             NULL,                   -- Địa điểm mong muốn
    DesiredCategoryId   INT             NULL,                   -- Ngành nghề mong muốn
    Summary             NVARCHAR(MAX)   NULL,                   -- Mô tả ngắn về bản thân / mong muốn
    UpdatedAt           DATETIME        NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_CareerExp_Candidate       FOREIGN KEY (CandidateId)       REFERENCES Candidates(Id),
    CONSTRAINT FK_CareerExp_Location        FOREIGN KEY (DesiredLocationId) REFERENCES Locations(Id),
    CONSTRAINT FK_CareerExp_Category        FOREIGN KEY (DesiredCategoryId) REFERENCES Categories(Id)
);
GO

-- Index (UNIQUE đã được tạo tự động bởi constraint)
CREATE INDEX IX_CareerExp_CandidateId ON Candidate_CareerExpectations (CandidateId);
GO

-- ----------------------------------------------------------------
-- BƯỚC 5: KIỂM TRA DỮ LIỆU SAU KHI MIGRATE
-- ----------------------------------------------------------------

-- Kiểm tra cấu trúc bảng mới
SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE, IS_NULLABLE, COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME IN (
    'Candidate_JobAlerts',
    'Company_Reviews',
    'Candidate_FollowedCompanies',
    'Candidate_CareerExpectations'
)
ORDER BY TABLE_NAME, ORDINAL_POSITION;
GO

-- Kiểm tra các constraint
SELECT tc.TABLE_NAME, tc.CONSTRAINT_NAME, tc.CONSTRAINT_TYPE
FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc
WHERE tc.TABLE_NAME IN (
    'Candidate_JobAlerts',
    'Company_Reviews',
    'Candidate_FollowedCompanies',
    'Candidate_CareerExpectations'
)
ORDER BY tc.TABLE_NAME, tc.CONSTRAINT_TYPE;
GO

-- ----------------------------------------------------------------
-- ROLLBACK SCRIPT (Nếu cần hoàn tác migration)
-- ----------------------------------------------------------------
-- Bỏ comment các lệnh dưới đây để rollback:

-- DROP TABLE IF EXISTS Candidate_CareerExpectations;
-- DROP TABLE IF EXISTS Candidate_FollowedCompanies;
-- DROP TABLE IF EXISTS Company_Reviews;
-- DROP TABLE IF EXISTS Candidate_JobAlerts;

-- Rollback ALTER TABLE Candidates (cần kiểm tra tên constraint trước):
-- ALTER TABLE Candidates DROP COLUMN IsPublicProfile;
-- ALTER TABLE Candidates DROP COLUMN Headline;
-- ALTER TABLE Candidates DROP COLUMN AvatarUrl;
