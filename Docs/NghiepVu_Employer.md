# TÀI LIỆU NGHIỆP VỤ — HƯỚNG NHÀ TUYỂN DỤNG (EMPLOYER)

| Thông tin | Chi tiết |
| ----- | ----- |
| **Dự án** | Web Tuyển dụng — Recruitment Management System (RMS) |
| **Phân hệ** | Nhà tuyển dụng (Employer) |
| **Thành viên phụ trách** | Nguyễn Trung Kiên, Lê Đạt Tuấn Kiệt |
| **Phiên bản** | 1.0 |
| **Trạng thái** | Draft |

> Tài liệu gồm 3 phần theo yêu cầu: **(1) Nghiệp vụ → (2) Use Case → (3) Database tương ứng với Use Case.**

---

## 1. NGHIỆP VỤ (Business)

### 1.1. Mô tả tác nhân
**Nhà tuyển dụng (Employer)** là người đại diện doanh nghiệp, đăng nhập với vai trò `EMPLOYER`. Một người dùng thuộc về một **công ty** (qua bảng `Company_Members`) và có vai trò trong công ty: `ADMIN`, `HR_MANAGER`, hoặc `HR_STAFF`.

Nhà tuyển dụng dùng hệ thống để: khai báo hồ sơ doanh nghiệp, đăng & quản lý tin tuyển dụng, và quản lý hồ sơ ứng viên (ATS — Applicant Tracking System).

### 1.2. Các nhóm nghiệp vụ chính
1. **Quản lý hồ sơ doanh nghiệp:** khai báo thông tin công ty (tên, mã số thuế, địa chỉ, giấy phép kinh doanh…), chờ Admin xét duyệt, cập nhật hồ sơ.
2. **Quản lý tin tuyển dụng (Job Posting):** đăng tin mới, chỉnh sửa, đóng tin, xem danh sách tin đã đăng theo trạng thái.
3. **Quản lý ứng viên (ATS):** xem danh sách CV nộp vào từng tin, xem chi tiết CV, hẹn phỏng vấn, từ chối, ghi chú nội bộ.
4. **Quản lý thành viên công ty:** mời thành viên, phân vai trò.
5. **Dashboard & Thông báo:** xem thống kê, nhận thông báo real-time khi có CV mới.

### 1.3. Vòng đời trạng thái liên quan
- **Công ty (`Companies.Status`):** `PENDING` → `APPROVED` / `REJECTED` / `BLOCKED`
- **Tin tuyển dụng (`Jobs.Status`):** `PUBLISHED` → `CLOSED` (NTD chủ động) / `EXPIRED` (hệ thống tự động khi quá `Deadline`)
- **Hồ sơ ứng tuyển (`Applications.Status`):** `PENDING` → `VIEWED` → `INTERVIEW` / `REJECTED`

### 1.4. Quy tắc nghiệp vụ (Business Rules)
| Mã | Quy tắc |
| ----- | ----- |
| **BR-E01** | Công ty phải ở trạng thái `APPROVED` thì Nhà tuyển dụng mới được đăng tin tuyển dụng. |
| **BR-E02** | Khi NTD mở xem một CV đang `PENDING`, hệ thống **tự động** chuyển trạng thái sang `VIEWED`. |
| **BR-E03** | Mỗi lần đổi trạng thái hồ sơ phải ghi một dòng lịch sử vào `Application_Histories` (OldStatus → NewStatus). |
| **BR-E04** | Khi trạng thái hồ sơ đổi (`Viewed`/`Interview`/`Rejected`), hệ thống gửi thông báo (chuông + email) cho ứng viên. |
| **BR-E05** | `EmployerNote` (ghi chú nội bộ) chỉ Nhà tuyển dụng thấy, không hiển thị cho ứng viên. |

---

## 2. USE CASE

### 2.1. Danh sách Use Case
| Mã UC | Tên Use Case | Nhóm |
| ----- | ----- | ----- |
| UC-E01 | Khai báo hồ sơ doanh nghiệp | Hồ sơ DN |
| UC-E02 | Cập nhật hồ sơ doanh nghiệp | Hồ sơ DN |
| UC-E03 | Đăng tin tuyển dụng mới | Tin tuyển dụng |
| UC-E04 | Chỉnh sửa tin tuyển dụng | Tin tuyển dụng |
| UC-E05 | Đóng tin tuyển dụng | Tin tuyển dụng |
| UC-E06 | Xem / lọc danh sách tin đã đăng | Tin tuyển dụng |
| UC-E07 | Xem danh sách CV ứng tuyển vào một tin | ATS |
| UC-E08 | Xem chi tiết CV ứng viên | ATS |
| UC-E09 | Hẹn phỏng vấn ứng viên | ATS |
| UC-E10 | Từ chối hồ sơ ứng viên | ATS |
| UC-E11 | Ghi chú nội bộ cho hồ sơ | ATS |
| UC-E12 | Mời / thêm thành viên vào công ty | Thành viên |
| UC-E13 | Phân vai trò cho thành viên | Thành viên |
| UC-E14 | Xem dashboard thống kê | Dashboard |
| UC-E15 | Nhận thông báo CV mới (real-time) | Thông báo |

### 2.2. Đặc tả chi tiết các Use Case trọng tâm

#### UC-E01 — Khai báo hồ sơ doanh nghiệp
- **Tác nhân:** Nhà tuyển dụng
- **Tiền điều kiện:** Đã đăng nhập vai trò `EMPLOYER`; chưa có hồ sơ công ty.
- **Luồng chính:**
  1. NTD mở form khai báo công ty.
  2. Nhập: Tên công ty, Mã số thuế, Địa chỉ (bắt buộc); Website, Logo (tùy chọn); upload Giấy phép kinh doanh (bắt buộc).
  3. Hệ thống lưu công ty với `Status = PENDING` và tạo liên kết thành viên (`CompanyRole = ADMIN`).
- **Hậu điều kiện:** Có bản ghi `Companies` (PENDING) + `Company_Members`; chờ Admin duyệt.

#### UC-E03 — Đăng tin tuyển dụng mới
- **Tác nhân:** Nhà tuyển dụng
- **Tiền điều kiện:** Công ty có `Status = APPROVED` *(BR-E01)*.
- **Luồng chính:**
  1. NTD mở form đăng tin.
  2. Nhập: Tiêu đề, Mô tả công việc, Quyền lợi, Số lượng, Mức lương (hoặc "Thỏa thuận"), Hình thức (`FULL_TIME`/`PART_TIME`/`REMOTE`), Cấp bậc, Ngành nghề, Địa điểm, Deadline.
  3. Hệ thống lưu tin với `Status = PUBLISHED` và các liên kết ngành nghề / địa điểm.
- **Ngoại lệ:** Nếu công ty chưa `APPROVED` → từ chối, báo lỗi.
- **Hậu điều kiện:** Tin hiển thị công khai cho ứng viên.

#### UC-E07 — Xem danh sách CV ứng tuyển vào một tin
- **Tác nhân:** Nhà tuyển dụng
- **Tiền điều kiện:** NTD sở hữu tin tuyển dụng.
- **Luồng chính:** Chọn một tin → hệ thống hiển thị danh sách hồ sơ (`Applications`) kèm thông tin ứng viên & CV, hỗ trợ lọc theo trạng thái / ngày nộp.

#### UC-E08 — Xem chi tiết CV ứng viên
- **Luồng chính:** NTD click xem một hồ sơ. Nếu hồ sơ đang `PENDING`, hệ thống tự chuyển sang `VIEWED` *(BR-E02)*, ghi `Application_Histories` *(BR-E03)* và gửi thông báo cho ứng viên *(BR-E04)*.

#### UC-E09 / UC-E10 — Hẹn phỏng vấn / Từ chối
- **Luồng chính:** NTD đổi trạng thái hồ sơ sang `INTERVIEW` (UC-E09) hoặc `REJECTED` (UC-E10).
  - Ghi `Application_Histories` (OldStatus → NewStatus) *(BR-E03)*.
  - Gửi thông báo chuông (SignalR) + email cho ứng viên *(BR-E04)*.

#### UC-E12 / UC-E13 — Quản lý thành viên công ty
- **Tác nhân:** Thành viên công ty có vai trò `ADMIN`.
- **Luồng chính:** Mời user vào công ty (UC-E12); gán vai trò `ADMIN`/`HR_MANAGER`/`HR_STAFF` (UC-E13), lưu vào `Company_Members`.

---

## 3. DATABASE TƯƠNG ỨNG VỚI USE CASE

### 3.1. Bảng ánh xạ Use Case ↔ Bảng dữ liệu
| Mã UC | Bảng chính (ghi/đọc) | Bảng liên quan |
| ----- | ----- | ----- |
| UC-E01 | `Companies` (INSERT) | `Company_Members`, `Users` |
| UC-E02 | `Companies` (UPDATE) | — |
| UC-E03 | `Jobs` (INSERT) | `Job_Categories`, `Job_Locations`, `Categories`, `Locations`, `Levels`, `Companies` |
| UC-E04 | `Jobs` (UPDATE) | `Job_Categories`, `Job_Locations` |
| UC-E05 | `Jobs` (UPDATE `Status`=CLOSED) | — |
| UC-E06 | `Jobs` (SELECT) | `Categories`, `Locations`, `Levels`, `Applications` (đếm số CV) |
| UC-E07 | `Applications` (SELECT) | `Jobs`, `Candidates`, `Candidate_Cvs` |
| UC-E08 | `Applications` (UPDATE `Status`=VIEWED) | `Application_Histories`, `Candidate_Cvs`, `Notifications` |
| UC-E09 | `Applications` (UPDATE `Status`=INTERVIEW) | `Application_Histories`, `Notifications` |
| UC-E10 | `Applications` (UPDATE `Status`=REJECTED) | `Application_Histories`, `Notifications` |
| UC-E11 | `Applications` (UPDATE `EmployerNote`) | — |
| UC-E12 | `Company_Members` (INSERT) | `Users`, `Companies` |
| UC-E13 | `Company_Members` (UPDATE `CompanyRole`) | — |
| UC-E14 | `Jobs`, `Applications` (SELECT tổng hợp) | `Companies` |
| UC-E15 | `Notifications` (INSERT/SELECT) | `Users` |

### 3.2. Cấu trúc các bảng chính (của phân hệ Nhà tuyển dụng)

**`Companies`** — Hồ sơ doanh nghiệp
| Cột | Kiểu | Ghi chú |
| ----- | ----- | ----- |
| Id | int (PK) | |
| CompanyName | nvarchar(255) | Bắt buộc |
| TaxCode | nvarchar(50) | Bắt buộc — dùng xác minh |
| Address | nvarchar(500) | Bắt buộc |
| Website | nvarchar(255) | |
| LogoUrl | nvarchar(500) | Lưu trên MinIO |
| BusinessLicenseUrl | nvarchar(500) | Bắt buộc — giấy phép KD |
| Status | nvarchar(20) | PENDING/APPROVED/REJECTED/BLOCKED |
| IsDeleted | bit | Soft delete |
| CreatedAt / UpdatedAt | datetime | |

**`Company_Members`** — Thành viên công ty (khóa chính kép)
| Cột | Kiểu | Ghi chú |
| ----- | ----- | ----- |
| CompanyId | int (PK, FK→Companies) | |
| UserId | int (PK, FK→Users) | |
| CompanyRole | nvarchar(50) | ADMIN/HR_MANAGER/HR_STAFF |
| JoinedAt | datetime | |

**`Jobs`** — Tin tuyển dụng
| Cột | Kiểu | Ghi chú |
| ----- | ----- | ----- |
| Id | int (PK) | |
| CompanyId | int (FK→Companies) | |
| LevelId | int? (FK→Levels) | Cấp bậc |
| Title | nvarchar(255) | Bắt buộc |
| SalaryMin / SalaryMax | decimal? | |
| IsSalaryAgreement | bit | Lương thỏa thuận |
| JobDescription | nvarchar(max) | Bắt buộc |
| Benefits | nvarchar(max) | Bắt buộc |
| Quantity | int | Số lượng cần tuyển |
| JobType | nvarchar(50) | FULL_TIME/PART_TIME/REMOTE |
| Deadline | datetime | Hạn nhận hồ sơ |
| Status | nvarchar(20) | PUBLISHED/CLOSED/EXPIRED |
| IsDeleted | bit | |
| CreatedAt / UpdatedAt | datetime | |

**`Job_Categories`** (JobId, CategoryId) — N-N giữa tin & ngành nghề
**`Job_Locations`** (JobId, LocationId) — N-N giữa tin & địa điểm
**`Categories`** (Id, Name, Description) — Ngành nghề
**`Locations`** (Id, Name, Code) — Tỉnh/Thành phố
**`Levels`** (Id, Name, Description) — Cấp bậc (Intern…Lead/Manager)

**`Applications`** — Hồ sơ ứng tuyển
| Cột | Kiểu | Ghi chú |
| ----- | ----- | ----- |
| Id | int (PK) | |
| JobId | int (FK→Jobs) | |
| CandidateId | int (FK→Candidates) | |
| CvId | int (FK→Candidate_Cvs) | CV ứng viên chọn nộp |
| CoverLetter | nvarchar(max) | Thư ứng tuyển |
| Status | nvarchar(20) | PENDING/VIEWED/INTERVIEW/REJECTED |
| EmployerNote | nvarchar(500) | Ghi chú nội bộ (BR-E05) |
| IsDeleted | bit | |
| AppliedAt / UpdatedAt | datetime | |

**`Application_Histories`** — Lịch sử đổi trạng thái hồ sơ
| Cột | Kiểu | Ghi chú |
| ----- | ----- | ----- |
| Id | int (PK) | |
| ApplicationId | int (FK→Applications) | |
| OldStatus / NewStatus | nvarchar(20) | |
| Note | nvarchar(500) | |
| CreatedAt | datetime | |

**`Notifications`** — Thông báo
| Cột | Kiểu | Ghi chú |
| ----- | ----- | ----- |
| Id | int (PK) | |
| UserId | int (FK→Users) | Người nhận |
| Title | nvarchar(255) | |
| Content | nvarchar(max) | |
| IsRead | bit | |
| CreatedAt | datetime | |

---

## Phụ lục — Sơ đồ liên kết dữ liệu (phân hệ Employer)
```
Users 1──N Company_Members N──1 Companies 1──N Jobs
                                              │
                        ┌─────────────────────┼─────────────────────┐
                        │                      │                     │
                  Job_Categories          Job_Locations         Applications 1──N Application_Histories
                        │                      │                     │
                   Categories              Locations            Candidate_Cvs / Candidates
Jobs N──1 Levels
Notifications N──1 Users
```
