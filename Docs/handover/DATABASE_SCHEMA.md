# Từ điển schema từ source

Phân biệt entity EF và DDL trong `db.sql`. Không phải bản introspection DB đang chạy. Không sao chép dữ liệu seed hoặc secrets. Xem [thiết kế dữ liệu](05_DATABASE_DESIGN.md).

## Applications

[RMS.Core/Entities/Application.cs](../../RMS.Core/Entities/Application.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| Id | `int` | Key; DatabaseGenerated(DatabaseGeneratedOption.Identity) |
| JobId | `int` | — |
| CandidateId | `int` | — |
| CvId | `int` | — |
| CoverLetter | `string` | — |
| Status | `string` | MaxLength(20) |
| EmployerNote | `string` | MaxLength(500) |
| IsDeleted | `bool` | — |
| AppliedAt | `DateTime` | — |
| UpdatedAt | `DateTime` | — |

## Application_Histories

[RMS.Core/Entities/ApplicationHistory.cs](../../RMS.Core/Entities/ApplicationHistory.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| Id | `int` | Key; DatabaseGenerated(DatabaseGeneratedOption.Identity) |
| ApplicationId | `int` | — |
| OldStatus | `string` | MaxLength(20) |
| NewStatus | `string` | Required; MaxLength(20) |
| Note | `string` | MaxLength(500) |
| CreatedAt | `DateTime` | — |

## Candidates

[RMS.Core/Entities/Candidate.cs](../../RMS.Core/Entities/Candidate.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| Id | `int` | Key; DatabaseGenerated(DatabaseGeneratedOption.Identity) |
| UserId | `int` | — |
| FullName | `string` | Required; MaxLength(100) |
| Phone | `string` | MaxLength(20) |
| AvatarUrl | `string` | MaxLength(500) |
| Headline | `string` | MaxLength(255) |
| JobSearchStatus | `bool` | — |
| IsPublicProfile | `bool` | — |
| IsDeleted | `bool` | — |
| CreatedAt | `DateTime` | — |
| UpdatedAt | `DateTime` | — |

## Candidate_CareerExpectations

[RMS.Core/Entities/CandidateCareerExpectation.cs](../../RMS.Core/Entities/CandidateCareerExpectation.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| Id | `int` | Key; DatabaseGenerated(DatabaseGeneratedOption.Identity) |
| CandidateId | `int` | — |
| DesiredSalaryMin | `decimal?` | — |
| DesiredSalaryMax | `decimal?` | — |
| DesiredJobType | `string` | MaxLength(50) |
| DesiredLocationId | `int?` | — |
| DesiredProvince | `string` | MaxLength(150) |
| DesiredWard | `string` | MaxLength(150) |
| DesiredCategoryId | `int?` | — |
| Summary | `string` | — |
| UpdatedAt | `DateTime` | — |

## Candidate_Cvs

[RMS.Core/Entities/CandidateCv.cs](../../RMS.Core/Entities/CandidateCv.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| Id | `int` | Key; DatabaseGenerated(DatabaseGeneratedOption.Identity) |
| CandidateId | `int` | — |
| CvName | `string` | Required; MaxLength(255) |
| FileUrl | `string` | Required; MaxLength(500) |
| IsDefault | `bool` | — |
| IsDeleted | `bool` | — |
| CreatedAt | `DateTime` | — |

## Candidate_Educations

[RMS.Core/Entities/CandidateEducation.cs](../../RMS.Core/Entities/CandidateEducation.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| Id | `int` | Key; DatabaseGenerated(DatabaseGeneratedOption.Identity) |
| CandidateId | `int` | — |
| SchoolName | `string` | Required; MaxLength(255) |
| Major | `string` | Required; MaxLength(100) |
| StartDate | `DateTime` | — |
| EndDate | `DateTime?` | — |
| Description | `string` | — |

## Candidate_Experiences

[RMS.Core/Entities/CandidateExperience.cs](../../RMS.Core/Entities/CandidateExperience.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| Id | `int` | Key; DatabaseGenerated(DatabaseGeneratedOption.Identity) |
| CandidateId | `int` | — |
| CompanyName | `string` | Required; MaxLength(255) |
| Position | `string` | Required; MaxLength(100) |
| StartDate | `DateTime` | — |
| EndDate | `DateTime?` | — |
| Description | `string` | — |

## Candidate_FollowedCompanies

[RMS.Core/Entities/CandidateFollowedCompany.cs](../../RMS.Core/Entities/CandidateFollowedCompany.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| CandidateId | `int` | Key, Column(Order = 0) |
| CompanyId | `int` | Key, Column(Order = 1) |
| FollowedAt | `DateTime` | — |

## Candidate_JobAlerts

[RMS.Core/Entities/CandidateJobAlert.cs](../../RMS.Core/Entities/CandidateJobAlert.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| Id | `int` | Key; DatabaseGenerated(DatabaseGeneratedOption.Identity) |
| CandidateId | `int` | — |
| AlertName | `string` | Required; MaxLength(100) |
| Keywords | `string` | MaxLength(255) |
| CategoryId | `int?` | — |
| LocationId | `int?` | — |
| SalaryMin | `decimal?` | — |
| SalaryMax | `decimal?` | — |
| JobType | `string` | MaxLength(50) |
| IsActive | `bool` | — |
| CreatedAt | `DateTime` | — |

## Candidate_Skills

[RMS.Core/Entities/CandidateSkill.cs](../../RMS.Core/Entities/CandidateSkill.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| Id | `int` | Key; DatabaseGenerated(DatabaseGeneratedOption.Identity) |
| CandidateId | `int` | — |
| SkillName | `string` | Required; MaxLength(100) |

## Categories

[RMS.Core/Entities/Category.cs](../../RMS.Core/Entities/Category.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| Id | `int` | Key; DatabaseGenerated(DatabaseGeneratedOption.Identity) |
| Name | `string` | Required; MaxLength(100) |
| Description | `string` | MaxLength(500) |

## Companies

[RMS.Core/Entities/Company.cs](../../RMS.Core/Entities/Company.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| Id | `int` | Key; DatabaseGenerated(DatabaseGeneratedOption.Identity) |
| CompanyName | `string` | Required; MaxLength(255) |
| TaxCode | `string` | Required; MaxLength(50) |
| Address | `string` | Required; MaxLength(500) |
| Website | `string` | MaxLength(255) |
| Phone | `string` | MaxLength(50) |
| ContactName | `string` | MaxLength(255) |
| RejectionReason | `string` | MaxLength(1000) |
| CompanySize | `string` | MaxLength(100) |
| Description | `string` | — |
| Industry | `string` | MaxLength(200) |
| WorkArea | `string` | MaxLength(255) |
| FacebookUrl | `string` | MaxLength(500) |
| TikTokUrl | `string` | MaxLength(500) |
| LinkedInUrl | `string` | MaxLength(500) |
| LogoUrl | `string` | MaxLength(500) |
| BusinessLicenseUrl | `string` | Required; MaxLength(500) |
| Status | `string` | MaxLength(20) |
| IsDeleted | `bool` | — |
| CreatedAt | `DateTime` | — |
| UpdatedAt | `DateTime` | — |

## Company_Members

[RMS.Core/Entities/CompanyMember.cs](../../RMS.Core/Entities/CompanyMember.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| CompanyId | `int` | Key, Column(Order = 0) |
| UserId | `int` | Key, Column(Order = 1) |
| CompanyRole | `string` | MaxLength(50) |
| JoinedAt | `DateTime` | — |

## Company_Reviews

[RMS.Core/Entities/CompanyReview.cs](../../RMS.Core/Entities/CompanyReview.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| Id | `int` | Key; DatabaseGenerated(DatabaseGeneratedOption.Identity) |
| CandidateId | `int` | — |
| CompanyId | `int` | — |
| Rating | `byte` | Required |
| Title | `string` | MaxLength(255) |
| Content | `string` | — |
| IsAnonymous | `bool` | — |
| Status | `string` | MaxLength(20) |
| CreatedAt | `DateTime` | — |
| UpdatedAt | `DateTime` | — |

## Jobs

[RMS.Core/Entities/Job.cs](../../RMS.Core/Entities/Job.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| Id | `int` | Key; DatabaseGenerated(DatabaseGeneratedOption.Identity) |
| CompanyId | `int` | — |
| LevelId | `int?` | — |
| Title | `string` | Required; MaxLength(255) |
| SalaryMin | `decimal?` | — |
| SalaryMax | `decimal?` | — |
| IsSalaryAgreement | `bool` | — |
| JobDescription | `string` | Required |
| Benefits | `string` | Required |
| Quantity | `int` | — |
| JobType | `string` | MaxLength(50) |
| EducationLevel | `string` | MaxLength(100) |
| ExperienceRequired | `string` | MaxLength(100) |
| WorkProvince | `string` | MaxLength(150) |
| WorkWard | `string` | MaxLength(150) |
| Deadline | `DateTime` | — |
| Status | `string` | MaxLength(20) |
| IsDeleted | `bool` | — |
| CreatedAt | `DateTime` | — |
| UpdatedAt | `DateTime` | — |

## Job_Categories

[RMS.Core/Entities/JobCategory.cs](../../RMS.Core/Entities/JobCategory.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| JobId | `int` | Key, Column(Order = 0) |
| CategoryId | `int` | Key, Column(Order = 1) |

## Job_Locations

[RMS.Core/Entities/JobLocation.cs](../../RMS.Core/Entities/JobLocation.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| JobId | `int` | Key, Column(Order = 0) |
| LocationId | `int` | Key, Column(Order = 1) |

## Job_Reports

[RMS.Core/Entities/JobReport.cs](../../RMS.Core/Entities/JobReport.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| Id | `int` | Key; DatabaseGenerated(DatabaseGeneratedOption.Identity) |
| JobId | `int` | — |
| ReporterUserId | `int?` | — |
| ReporterEmail | `string` | Required; MaxLength(255) |
| ReporterName | `string` | MaxLength(255) |
| Reason | `string` | Required; MaxLength(100) |
| Description | `string` | Required; MaxLength(2000) |
| Status | `string` | MaxLength(50) |
| AdminNote | `string` | MaxLength(1000) |
| CreatedAt | `DateTime` | — |
| ResolvedAt | `DateTime?` | — |

## Levels

[RMS.Core/Entities/Level.cs](../../RMS.Core/Entities/Level.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| Id | `int` | Key; DatabaseGenerated(DatabaseGeneratedOption.Identity) |
| Name | `string` | Required; MaxLength(100) |
| Description | `string` | MaxLength(500) |

## Locations

[RMS.Core/Entities/Location.cs](../../RMS.Core/Entities/Location.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| Id | `int` | Key; DatabaseGenerated(DatabaseGeneratedOption.Identity) |
| Name | `string` | Required; MaxLength(100) |
| Code | `string` | MaxLength(20) |

## Notifications

[RMS.Core/Entities/Notification.cs](../../RMS.Core/Entities/Notification.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| Id | `int` | Key; DatabaseGenerated(DatabaseGeneratedOption.Identity) |
| UserId | `int` | — |
| Title | `string` | Required; MaxLength(255) |
| Content | `string` | Required |
| IsRead | `bool` | — |
| CreatedAt | `DateTime` | — |

## Saved_Jobs

[RMS.Core/Entities/SavedJob.cs](../../RMS.Core/Entities/SavedJob.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| CandidateId | `int` | Key, Column(Order = 0) |
| JobId | `int` | Key, Column(Order = 1) |
| CreatedAt | `DateTime` | — |

## Users

[RMS.Core/Entities/User.cs](../../RMS.Core/Entities/User.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| Id | `int` | Key; DatabaseGenerated(DatabaseGeneratedOption.Identity) |
| Email | `string` | Required; MaxLength(255) |
| PasswordHash | `string` | Required; MaxLength(255) |
| Role | `string` | Required; MaxLength(20) |
| IsEmailVerified | `bool` | — |
| Status | `string` | MaxLength(20) |
| IsDeleted | `bool` | — |
| CreatedAt | `DateTime` | — |
| UpdatedAt | `DateTime` | — |

## User_Otps

[RMS.Core/Entities/UserOtp.cs](../../RMS.Core/Entities/UserOtp.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| Id | `int` | Key; DatabaseGenerated(DatabaseGeneratedOption.Identity) |
| UserId | `int` | — |
| OtpCode | `string` | Required; MaxLength(6) |
| OtpType | `string` | Required; MaxLength(20) |
| ExpiredAt | `DateTime` | — |
| IsUsed | `bool` | — |
| CreatedAt | `DateTime` | — |

## User_RefreshTokens

[RMS.Core/Entities/UserRefreshToken.cs](../../RMS.Core/Entities/UserRefreshToken.cs)

| Property | Kiểu C# | Annotation |
| --- | --- | --- |
| Id | `int` | Key; DatabaseGenerated(DatabaseGeneratedOption.Identity) |
| UserId | `int` | — |
| Token | `string` | Required; MaxLength(255) |
| JwtId | `string` | Required; MaxLength(255) |
| ExpiredAt | `DateTime` | — |
| IsRevoked | `bool` | — |
| CreatedAt | `DateTime` | — |

## DDL gốc (chỉ CREATE TABLE)

Các giá trị DEFAULT dưới đây là default schema, không phải thông tin xác thực. DDL gốc thiếu một số cột/bảng đang có ở entity.

### Categories

```sql
CREATE TABLE Categories (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500)
);
```

### Locations

```sql
CREATE TABLE Locations (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Code VARCHAR(20)
);
```

### Levels

```sql
CREATE TABLE Levels (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500)
);
```

### Users

```sql
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Email VARCHAR(255) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    Role VARCHAR(20) NOT NULL CHECK (Role IN ('CANDIDATE', 'EMPLOYER', 'ADMIN')),
    IsEmailVerified BIT DEFAULT 0,
    Status VARCHAR(20) DEFAULT 'ACTIVE' CHECK (Status IN ('ACTIVE', 'INACTIVE', 'BLOCKED')),
    IsDeleted BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME DEFAULT GETDATE()
);
```

### User_Otps

```sql
CREATE TABLE User_Otps (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    OtpCode VARCHAR(6) NOT NULL,
    OtpType VARCHAR(20) NOT NULL CHECK (OtpType IN ('VERIFY_EMAIL', 'FORGOT_PASSWORD')),
    ExpiredAt DATETIME NOT NULL,
    IsUsed BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);
```

### User_RefreshTokens

```sql
CREATE TABLE User_RefreshTokens (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    Token VARCHAR(255) NOT NULL UNIQUE,
    JwtId VARCHAR(255) NOT NULL,
    ExpiredAt DATETIME NOT NULL,
    IsRevoked BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);
```

### Companies

```sql
CREATE TABLE Companies (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CompanyName NVARCHAR(255) NOT NULL,
    TaxCode VARCHAR(50) NOT NULL UNIQUE,
    Address NVARCHAR(500) NOT NULL,
    Website VARCHAR(255),
    LogoUrl VARCHAR(500),
    BusinessLicenseUrl VARCHAR(500) NOT NULL,
    Status VARCHAR(20) DEFAULT 'PENDING' CHECK (Status IN ('PENDING', 'APPROVED', 'REJECTED', 'BLOCKED')),
    IsDeleted BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME DEFAULT GETDATE()
);
```

### Company_Members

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

### Candidates

```sql
CREATE TABLE Candidates (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL UNIQUE,
    FullName NVARCHAR(100) NOT NULL,
    Phone VARCHAR(20),
    AvatarUrl VARCHAR(500),
    Headline NVARCHAR(255),
    JobSearchStatus BIT DEFAULT 1,
    IsPublicProfile BIT DEFAULT 0,
    IsDeleted BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);
```

### Candidate_Cvs

```sql
CREATE TABLE Candidate_Cvs (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CandidateId INT NOT NULL,
    CvName NVARCHAR(255) NOT NULL,
    FileUrl VARCHAR(500) NOT NULL,
    IsDefault BIT DEFAULT 0,
    IsDeleted BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CandidateId) REFERENCES Candidates(Id)
);
```

### Candidate_Skills

```sql
CREATE TABLE Candidate_Skills (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CandidateId INT NOT NULL,
    SkillName NVARCHAR(100) NOT NULL,
    FOREIGN KEY (CandidateId) REFERENCES Candidates(Id)
);
```

### Candidate_Experiences

```sql
CREATE TABLE Candidate_Experiences (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CandidateId INT NOT NULL,
    CompanyName NVARCHAR(255) NOT NULL,
    Position NVARCHAR(100) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE,
    Description NVARCHAR(MAX),
    FOREIGN KEY (CandidateId) REFERENCES Candidates(Id)
);
```

### Candidate_Educations

```sql
CREATE TABLE Candidate_Educations (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CandidateId INT NOT NULL,
    SchoolName NVARCHAR(255) NOT NULL,
    Major NVARCHAR(100) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE,
    Description NVARCHAR(MAX),
    FOREIGN KEY (CandidateId) REFERENCES Candidates(Id)
);
```

### Jobs

```sql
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
```

### Job_Categories

```sql
CREATE TABLE Job_Categories (
    JobId INT NOT NULL,
    CategoryId INT NOT NULL,
    PRIMARY KEY (JobId, CategoryId),
    FOREIGN KEY (JobId) REFERENCES Jobs(Id) ON DELETE CASCADE,
    FOREIGN KEY (CategoryId) REFERENCES Categories(Id) ON DELETE CASCADE
);
```

### Job_Locations

```sql
CREATE TABLE Job_Locations (
    JobId INT NOT NULL,
    LocationId INT NOT NULL,
    PRIMARY KEY (JobId, LocationId),
    FOREIGN KEY (JobId) REFERENCES Jobs(Id) ON DELETE CASCADE,
    FOREIGN KEY (LocationId) REFERENCES Locations(Id) ON DELETE CASCADE
);
```

### Saved_Jobs

```sql
CREATE TABLE Saved_Jobs (
    CandidateId INT NOT NULL,
    JobId INT NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    PRIMARY KEY (CandidateId, JobId),
    FOREIGN KEY (CandidateId) REFERENCES Candidates(Id),
    FOREIGN KEY (JobId) REFERENCES Jobs(Id)
);
```

### Applications

```sql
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
```

### Application_Histories

```sql
CREATE TABLE Application_Histories (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ApplicationId INT NOT NULL,
    OldStatus VARCHAR(20),
    NewStatus VARCHAR(20) NOT NULL,
    Note NVARCHAR(500),
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ApplicationId) REFERENCES Applications(Id)
);
```

### Notifications

```sql
CREATE TABLE Notifications (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    Title NVARCHAR(255) NOT NULL,
    Content NVARCHAR(MAX) NOT NULL,
    IsRead BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);
```

### Candidate_JobAlerts

```sql
CREATE TABLE Candidate_JobAlerts (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CandidateId INT NOT NULL,
    AlertName NVARCHAR(100) NOT NULL,
    Keywords NVARCHAR(255),
    CategoryId INT,
    LocationId INT,
    SalaryMin DECIMAL(18,2),
    SalaryMax DECIMAL(18,2),
    JobType VARCHAR(50) CHECK (JobType IN ('FULL_TIME', 'PART_TIME', 'REMOTE') OR JobType IS NULL),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (CandidateId) REFERENCES Candidates(Id),
    FOREIGN KEY (CategoryId) REFERENCES Categories(Id),
    FOREIGN KEY (LocationId) REFERENCES Locations(Id)
);
```

### Company_Reviews

```sql
CREATE TABLE Company_Reviews (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CandidateId INT NOT NULL,
    CompanyId INT NOT NULL,
    Rating TINYINT NOT NULL CHECK (Rating BETWEEN 1 AND 5),
    Title NVARCHAR(255),
    Content NVARCHAR(MAX),
    IsAnonymous BIT NOT NULL DEFAULT 0,
    Status VARCHAR(20) NOT NULL DEFAULT 'VISIBLE' CHECK (Status IN ('VISIBLE', 'HIDDEN')),
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT UQ_Candidate_Company_Review UNIQUE (CandidateId, CompanyId),
    FOREIGN KEY (CandidateId) REFERENCES Candidates(Id),
    FOREIGN KEY (CompanyId) REFERENCES Companies(Id)
);
```

### Candidate_FollowedCompanies

```sql
CREATE TABLE Candidate_FollowedCompanies (
    CandidateId INT NOT NULL,
    CompanyId INT NOT NULL,
    FollowedAt DATETIME NOT NULL DEFAULT GETDATE(),
    PRIMARY KEY (CandidateId, CompanyId),
    FOREIGN KEY (CandidateId) REFERENCES Candidates(Id),
    FOREIGN KEY (CompanyId) REFERENCES Companies(Id)
);
```

### Candidate_CareerExpectations

```sql
CREATE TABLE Candidate_CareerExpectations (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CandidateId INT NOT NULL UNIQUE,
    DesiredSalaryMin DECIMAL(18,2),
    DesiredSalaryMax DECIMAL(18,2),
    DesiredJobType VARCHAR(50) CHECK (DesiredJobType IN ('FULL_TIME', 'PART_TIME', 'REMOTE', 'ANY') OR DesiredJobType IS NULL),
    DesiredLocationId INT,
    DesiredCategoryId INT,
    Summary NVARCHAR(MAX),
    UpdatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (CandidateId) REFERENCES Candidates(Id),
    FOREIGN KEY (DesiredLocationId) REFERENCES Locations(Id),
    FOREIGN KEY (DesiredCategoryId) REFERENCES Categories(Id)
);
```

## Index trong migration mở rộng

```sql
CREATE INDEX IX_JobAlert_CandidateId ON Candidate_JobAlerts (CandidateId);
CREATE INDEX IX_JobAlert_IsActive ON Candidate_JobAlerts (IsActive);
CREATE INDEX IX_Review_CompanyId ON Company_Reviews (CompanyId);
CREATE INDEX IX_Review_CandidateId ON Company_Reviews (CandidateId);
CREATE INDEX IX_Review_Status ON Company_Reviews (Status);
CREATE INDEX IX_Follow_CandidateId ON Candidate_FollowedCompanies (CandidateId);
CREATE INDEX IX_Follow_CompanyId ON Candidate_FollowedCompanies (CompanyId);
CREATE INDEX IX_CareerExp_CandidateId ON Candidate_CareerExpectations (CandidateId);
```

Khóa chính/UNIQUE cũng tạo index theo SQL Server. Sự tồn tại của file migration không chứng minh index đã được áp dụng.
