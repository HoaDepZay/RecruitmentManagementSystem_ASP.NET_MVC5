# Tài Liệu Nghiệp Vụ Mở Rộng: Candidate-Centric (Hướng Ứng Viên)

> **Phiên bản:** 1.0  
> **Ngày tạo:** 2026-10-30  
> **Thuộc hệ thống:** Recruitment Management System (RMS)  
> **Stack:** ASP.NET MVC 5, C#, Entity Framework 6, SQL Server, N-Tier Architecture

---

## Tổng Quan

Module **Candidate-Centric** bổ sung các nghiệp vụ tập trung vào trải nghiệm của **Ứng viên / Người tìm việc**, bao gồm:

| Mã UC | Tên nghiệp vụ | Mô tả tóm tắt |
|-------|--------------|--------------|
| UC-C05 | Job Alerts | Thông báo việc làm tự động theo tiêu chí |
| UC-C06 | Company Review | Đánh giá công ty sau khi ứng tuyển |
| UC-C07 | Follow Company | Theo dõi công ty yêu thích |
| UC-C08 | Public Profile | Hồ sơ công khai cho NTD tìm kiếm |
| UC-C09 | Career Expectation | Khai báo kỳ vọng nghề nghiệp |

---

## UC-C05: Quản lý Alerts / Job Alerts (Thông báo việc làm tự động)

### Mô tả
Ứng viên có thể thiết lập "Job Alert" – bộ tiêu chí tìm việc tự động. Khi hệ thống có tin tuyển dụng mới khớp với tiêu chí, hệ thống sẽ gửi thông báo tự động trong ứng dụng (in-app notification).

### Luồng nghiệp vụ

```
[Ứng viên] → Tạo Job Alert (đặt tên + tiêu chí)
     ↓
[Hệ thống] → Lưu vào Candidate_JobAlerts
     ↓
[Employer đăng Job mới] → JobService.CreateJob() gọi JobAlertService.ProcessJobAlerts(jobId)
     ↓
[JobAlertService] → Match Job với tất cả Alert đang active
     ↓
[Kết quả match] → Tạo Notification cho ứng viên sở hữu Alert
```

### Tiêu chí match (AND logic)
- `Keywords`: So sánh với `Job.Title` và `Job.JobDescription` (LIKE)
- `CategoryId`: So khớp với `Job_Categories`
- `LocationId`: So khớp với `Job_Locations`
- `SalaryMin / SalaryMax`: Khoảng lương của job phải giao với khoảng alert
- `JobType`: So khớp chính xác với `Job.JobType`

### Business Rules
| Mã | Nội dung |
|----|---------|
| **BR-C01** | Mỗi ứng viên tối đa **5 job alerts** đang hoạt động |
| **BR-C02** | AlertName là bắt buộc, tối đa 100 ký tự |
| **BR-C03** | Ít nhất 1 tiêu chí lọc phải được điền (Keywords, Category, Location, Salary, hoặc JobType) |
| **BR-C04** | Ứng viên có thể bật/tắt (IsActive) từng alert mà không cần xóa |
| **BR-C05** | Khi đếm giới hạn 5 alerts, chỉ tính các alert đang `IsActive = true` |

### Actors
- **Ứng viên**: Tạo, sửa, bật/tắt, xóa job alert của mình
- **Hệ thống**: Tự động match và tạo thông báo khi có job mới

### Màn hình liên quan
- `/JobAlert/Index` – Danh sách alerts cá nhân
- `/JobAlert/Create` – Tạo alert mới
- `/JobAlert/Toggle/{id}` – AJAX bật/tắt
- `/JobAlert/Delete/{id}` – AJAX xóa

---

## UC-C06: Đánh giá Công ty (Company Review)

### Mô tả
Ứng viên đã từng ứng tuyển vào một công ty có quyền để lại đánh giá (rating sao + nhận xét văn bản). Hệ thống hỗ trợ đánh giá ẩn danh và Admin có thể ẩn/xóa các review vi phạm.

### Luồng nghiệp vụ

```
[Ứng viên] → Truy cập trang công ty
     ↓
[Hệ thống] → Kiểm tra: đã có Application vào company này chưa?
     |── Chưa → Hiển thị thông báo "Bạn cần ứng tuyển trước"
     └── Rồi → Kiểm tra: đã review công ty này chưa?
              |── Rồi → Cho phép sửa review
              └── Chưa → Hiển thị form tạo review mới
     ↓
[Ứng viên] → Điền Rating (1-5) + Title + Content + IsAnonymous
     ↓
[Hệ thống] → Lưu vào Company_Reviews, Status = 'VISIBLE'
```

### Business Rules
| Mã | Nội dung |
|----|---------|
| **BR-C06** | Chỉ ứng viên có ít nhất 1 `Application` vào công ty đó (không bị xóa) mới được review |
| **BR-C07** | Mỗi ứng viên chỉ được review **1 lần** / 1 công ty (UNIQUE constraint) |
| **BR-C08** | Rating bắt buộc từ 1 đến 5 sao |
| **BR-C09** | Nếu `IsAnonymous = true`, frontend không hiển thị tên ứng viên |
| **BR-C10** | Admin có thể đặt `Status = 'HIDDEN'` để ẩn review vi phạm |
| **BR-C11** | Review bị ẩn không xuất hiện trong tính điểm trung bình |

### Actors
- **Ứng viên**: Tạo, sửa review của mình
- **Admin**: Xem tất cả review, ẩn/hiện review vi phạm
- **Nhà tuyển dụng / Khách**: Xem danh sách review và điểm trung bình công ty

### Màn hình liên quan
- `/CompanyReview/Create?companyId={id}` – Tạo review
- `/CompanyReview/Edit/{id}` – Sửa review
- Embedded trong trang chi tiết công ty: danh sách review + điểm TB

---

## UC-C07: Theo dõi Công ty (Follow Company)

### Mô tả
Ứng viên có thể follow/unfollow các công ty yêu thích. Khi công ty đăng tin tuyển dụng mới, hệ thống tự động gửi in-app notification đến tất cả ứng viên đang follow công ty đó.

### Luồng nghiệp vụ

```
[Ứng viên] → Click "Follow" trên trang công ty
     ↓
[Hệ thống] → Insert vào Candidate_FollowedCompanies
     ↓ (asynchronous trigger)
[Employer đăng Job mới] → FollowCompanyService.NotifyFollowers(companyId, jobId)
     ↓
[Hệ thống] → Tạo Notification cho tất cả ứng viên đang follow công ty
```

### Business Rules
| Mã | Nội dung |
|----|---------|
| **BR-C12** | Không giới hạn số công ty mà ứng viên có thể follow |
| **BR-C13** | Follow/unfollow là toggle: follow lại công ty đã unfollow được phép |
| **BR-C14** | Thông báo chỉ tạo 1 lần mỗi lần job mới được đăng (không trùng lặp) |

### Actors
- **Ứng viên**: Follow/unfollow công ty, xem danh sách công ty đang follow
- **Hệ thống**: Tự động notify ứng viên khi công ty đăng job mới

### Màn hình liên quan
- Button "Follow/Unfollow" trên trang chi tiết công ty (AJAX)
- `/FollowCompany/GetFollowed` – Danh sách công ty đang follow

---

## UC-C08: Hồ sơ Công khai (Public Profile)

### Mô tả
Ứng viên có thể bật chế độ "Public Profile" để xuất hiện trong kết quả tìm kiếm của Nhà tuyển dụng. Khi tắt, hồ sơ hoàn toàn bị ẩn.

### Luồng nghiệp vụ

```
[Ứng viên] → Bật IsPublicProfile = true trong phần Cài đặt hồ sơ
     ↓
[NTD] → Truy cập chức năng tìm kiếm ứng viên
     ↓
[Hệ thống] → Chỉ trả về Candidate có IsPublicProfile = true
     ↓
[NTD] → Xem hồ sơ công khai ứng viên (kỹ năng, kinh nghiệm, kỳ vọng)
```

### Thông tin hiển thị trong Public Profile
- FullName, Headline (giới thiệu ngắn), AvatarUrl
- CandidateSkills (danh sách kỹ năng)
- CandidateExperiences (kinh nghiệm làm việc)
- CandidateEducations (học vấn)
- CareerExpectation (kỳ vọng nghề nghiệp, nếu có)

### Business Rules
| Mã | Nội dung |
|----|---------|
| **BR-C15** | Chỉ ứng viên có `IsPublicProfile = true` mới xuất hiện trong tìm kiếm của NTD |
| **BR-C16** | `JobSearchStatus = true` (đang tìm việc) là điều kiện phụ để ưu tiên trong kết quả tìm kiếm |
| **BR-C17** | NTD xem public profile không cần đăng nhập (nếu profile public) |
| **BR-C18** | Thông tin email/phone không hiển thị trong public profile (bảo vệ privacy) |

### Search filters cho NTD
- Từ khóa (FullName, Headline, Skills)
- Kỹ năng cụ thể
- Kỳ vọng địa điểm (`CareerExpectation.DesiredLocationId`)
- Kỳ vọng ngành nghề (`CareerExpectation.DesiredCategoryId`)

---

## UC-C09: Quản lý Kỳ vọng nghề nghiệp (Career Expectation)

### Mô tả
Ứng viên khai báo kỳ vọng nghề nghiệp của mình: mức lương mong muốn, loại hình làm việc, địa điểm mong muốn và ngành nghề mong muốn. Thông tin này được dùng để matching với tin tuyển dụng phù hợp (Job Alerts) và hiển thị trong Public Profile.

### Luồng nghiệp vụ

```
[Ứng viên] → Điền thông tin kỳ vọng tại /CandidateProfile/Edit
     ↓
[Hệ thống] → Upsert vào Candidate_CareerExpectations (1 bản ghi / 1 ứng viên)
     ↓
[Job Alert Service] → Sử dụng CareerExpectation để bổ sung tiêu chí match
     ↓
[Public Profile] → Hiển thị thông tin kỳ vọng cho NTD xem
```

### Business Rules
| Mã | Nội dung |
|----|---------|
| **BR-C19** | Mỗi ứng viên có tối đa **1 bản ghi** Career Expectation (UNIQUE CandidateId) |
| **BR-C20** | `DesiredSalaryMin` phải nhỏ hơn hoặc bằng `DesiredSalaryMax` nếu cả hai được điền |
| **BR-C21** | `DesiredJobType` phải là một trong: `FULL_TIME`, `PART_TIME`, `REMOTE`, `ANY` |
| **BR-C22** | Tất cả các trường đều tùy chọn (không bắt buộc) |

---

## Sơ đồ quan hệ (ER mở rộng)

```
Candidates (đã có)
    ├── [1:N] Candidate_JobAlerts
    │           ├── FK: CategoryId → Categories
    │           └── FK: LocationId → Locations
    ├── [1:N] Company_Reviews
    │           └── FK: CompanyId → Companies
    ├── [1:N] Candidate_FollowedCompanies
    │           └── FK: CompanyId → Companies
    └── [1:1] Candidate_CareerExpectations
                ├── FK: DesiredLocationId → Locations
                └── FK: DesiredCategoryId → Categories
```

---

## Phân quyền

| Chức năng | Ứng viên | NTD | Admin |
|-----------|----------|-----|-------|
| Tạo/sửa/xóa Job Alert của mình | ✅ | ❌ | ❌ |
| Tạo/sửa Company Review | ✅ | ❌ | ❌ |
| Ẩn/hiện Company Review | ❌ | ❌ | ✅ |
| Follow/unfollow Company | ✅ | ❌ | ❌ |
| Bật/tắt Public Profile | ✅ | ❌ | ❌ |
| Tìm kiếm ứng viên (Public Profile) | ❌ | ✅ | ✅ |
| Cập nhật Career Expectation | ✅ | ❌ | ❌ |

---

## Ghi chú kỹ thuật

- **Notification Pattern**: Tất cả thông báo tự động (job alert match, follow company notify) đều tạo bản ghi trong bảng `Notifications` hiện có (UserId, Title, Content).
- **Cascade Delete**: Các bảng mới đều có FK về `Candidates` và `Companies` với `WillCascadeOnDelete(false)` để tránh vô tình xóa dây chuyền.
- **Composite PK**: `Candidate_FollowedCompanies` dùng composite PK `(CandidateId, CompanyId)`.
- **Upsert Pattern**: `CareerExpectation` dùng Upsert (Insert or Update) vì mỗi candidate chỉ có 1 bản ghi.
