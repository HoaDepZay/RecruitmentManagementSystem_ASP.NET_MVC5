# DANH SÁCH USE CASE TEST TOÀN HỆ THỐNG — NEXUSTALENT (RMS)

> Tài liệu tổng hợp các kịch bản kiểm thử (Test Cases) bám sát luồng nghiệp vụ thực tế của 3 phân hệ: **Admin**, **Nhà tuyển dụng (Employer)**, **Ứng viên (Candidate)** cùng nhóm **Xác thực & Phân quyền chung**.
> - **Cột `Check`:** Đánh dấu `[x]` nếu test đạt (OK).
> - **Cột `Error (Ghi chú lỗi)`:** Ghi lại mô tả lỗi / mã HTTP / ảnh chụp nếu test thất bại.

---

## PHẦN 0: XÁC THỰC & PHÂN QUYỀN CHUNG (AUTH & ROLE GUARDS)

| Mã TC | Tên Test Case | Điều kiện đầu vào / Thao tác | Kết quả mong đợi | Check | Error (Ghi chú lỗi) |
| :--- | :--- | :--- | :--- | :---: | :--- |
| **TC-AUTH-01** | Đăng nhập thủ công thành công (Candidate / Employer / Admin) | Nhập đúng Email & Mật khẩu tại `/Auth/Login` (tài khoản `ACTIVE`) | Đăng nhập thành công; điều hướng đúng Portal theo Role (`/Candidate/Dashboard`, `/Employer/Dashboard`, `/Admin/Dashboard`). | `[ ]` | |
| **TC-AUTH-02** | Đăng nhập Google — Email mới | Bấm **Tiếp tục với Google** với Gmail chưa có trong DB | Tự tạo `User` (`Role = CANDIDATE`, `Status = ACTIVE`, `IsEmailVerified = true`) + hồ sơ `Candidate` và đăng nhập ngay. | `[ ]` | |
| **TC-AUTH-03** | Đăng nhập Google — Email đã tồn tại (`CANDIDATE` / `EMPLOYER APPROVED`) | Bấm **Tiếp tục với Google** bằng Gmail đã đăng ký trước đó | Đăng nhập thẳng vào đúng role hiện có; nếu trước đó `Status = INACTIVE` (chưa OTP) thì tự động kích hoạt `ACTIVE`. | `[ ]` | |
| **TC-AUTH-04** | Đăng nhập Google — `EMPLOYER` chưa được Admin duyệt (`PENDING`) | Bấm **Tiếp tục với Google** bằng Gmail của `EMPLOYER` có `Company.Status = PENDING` | Chặn đăng nhập và hiển thị thông báo: *"Email của bạn đang chờ duyệt để trở thành nhà tuyển dụng với NexusTalent."* | `[ ]` | |
| **TC-AUTH-05** | Đăng nhập Google — `EMPLOYER` bị từ chối / khóa (`REJECTED` / `BLOCKED`) | Bấm **Tiếp tục với Google** bằng Gmail của công ty `REJECTED` hoặc `BLOCKED` | Chặn đăng nhập, hiển thị lý do từ chối (`RejectionReason`) hoặc thông báo khóa doanh nghiệp. | `[ ]` | |
| **TC-AUTH-06** | Đăng nhập Google — Tài khoản `ADMIN` | Bấm **Tiếp tục với Google** bằng Gmail trùng với user có `Role = ADMIN` | **Chặn tuyệt đối**, báo Admin chỉ được đăng nhập thủ công bằng Email + Mật khẩu. | `[ ]` | |
| **TC-AUTH-07** | Đăng nhập Google — Tài khoản bị khóa (`BLOCKED`) hoặc xóa mềm (`IsDeleted = true`) | Dùng Gmail của user bị khóa hoặc đã xóa mềm | Chặn đăng nhập, hiển thị thông báo tài khoản bị khóa/vô hiệu hóa (không tạo trùng user gây lỗi DB). | `[ ]` | |
| **TC-AUTH-08** | Admin truy cập trang hoặc action của Employer / Candidate | Đang đăng nhập `ADMIN`, truy cập `/Employer/*`, `/Candidate/*`, `/JobAlert/*`, `/CandidateProfile/*` | Điều hướng sang `/Auth/AccessDenied` hiển thị thông báo dành riêng cho Admin + nút **Về Admin Dashboard**. | `[ ]` | |
| **TC-AUTH-09** | Admin gọi action AJAX/POST của Candidate (Apply / Save / Follow) | Đang đăng nhập `ADMIN`, bấm **Ứng tuyển**, **Lưu tin**, hoặc **Theo dõi công ty** | Không thực thi nghiệp vụ; trả thông báo lỗi rõ ràng (Flash `TempData["Error"]` hoặc JSON `{ success: false, message: "...Admin..." }`). | `[ ]` | |
| **TC-AUTH-10** | Quên mật khẩu & Đặt lại mật khẩu | Thực hiện tại `/Auth/ForgotPassword` với email tồn tại | Gửi mã OTP về email, xác thực OTP thành công và cập nhật mật khẩu mới. | `[ ]` | |

---

## PHẦN 1: PHÂN HỆ QUẢN TRỊ VIÊN (`Areas/Admin`)

### 1.1. Dashboard & Bảo mật truy cập
| Mã TC | Tên Test Case | Đường dẫn / Action | Kết quả mong đợi | Check | Error (Ghi chú lỗi) |
| :--- | :--- | :--- | :--- | :---: | :--- |
| **TC-AD-01** | Truy cập Admin khi chưa đăng nhập hoặc sai Role | `GET /Admin/Dashboard`, `/Admin/EmployerRequest`, `/Admin/JobReport`, `/Admin/JobApproval`, `/Admin/UserManage` | Trả về `302` chuyển hướng tới `/Auth/Login` (nếu chưa login) hoặc `/Auth/AccessDenied` (nếu là Candidate/Employer). | `[ ]` | |
| **TC-AD-02** | Xem thống kê tổng quan Admin Dashboard | `GET /Admin/Dashboard` | Hiển thị đúng số lượng: Tổng Ứng viên, Tổng Doanh nghiệp, Tin đang mở, DN chờ duyệt, 5 công ty mới nhất, 5 tin tuyển dụng mới nhất. | `[ ]` | |

### 1.2. Kiểm duyệt Doanh nghiệp (`/Admin/EmployerRequest`)
| Mã TC | Tên Test Case | Thao tác | Kết quả mong đợi | Check | Error (Ghi chú lỗi) |
| :--- | :--- | :--- | :--- | :---: | :--- |
| **TC-AD-03** | Lọc & Tìm kiếm hồ sơ Doanh nghiệp | Chọn tab `Chờ duyệt` / `Đã phê duyệt` / `Đã từ chối` / `Đã khóa` / `Tất cả` và tìm theo tên/MST/email | Danh sách và số đếm trên từng tab khớp đúng dữ liệu DB. | `[ ]` | |
| **TC-AD-04** | Xem chi tiết hồ sơ pháp lý Doanh nghiệp | Bấm icon mắt (`GET /Admin/EmployerRequest/Detail/{id}`) | Mở modal hiển thị đầy đủ Tên DN, MST, người đại diện, SĐT, địa chỉ, website, email quản trị & trạng thái OTP. | `[ ]` | |
| **TC-AD-05** | Phê duyệt Doanh nghiệp (`PENDING` → `APPROVED`) | Bấm nút **Duyệt** (`POST /Admin/EmployerRequest/Approve`) | `Companies.Status = APPROVED`, tài khoản đại diện chuyển `ACTIVE`, gửi email chúc mừng, hiện `TempData["Success"]`. | `[ ]` | |
| **TC-AD-06** | Từ chối Doanh nghiệp (`PENDING` → `REJECTED`) | Bấm **Từ chối**, chọn/nhập lý do → **Xác nhận từ chối** (`POST /Admin/EmployerRequest/Reject`) | Lưu `rejectionReason` vào `Companies.RejectionReason`, đổi `Status = REJECTED`, gửi email giải thích cho DN, hiện thông báo thành công. | `[ ]` | |
| **TC-AD-07** | Duyệt lại Doanh nghiệp đã từ chối | Tại tab `Đã từ chối`, bấm **Duyệt lại** | Công ty chuyển sang `APPROVED`, xóa `RejectionReason`, user đại diện có thể đăng nhập lại. | `[ ]` | |
| **TC-AD-08** | Khóa & Mở khóa Doanh nghiệp | Tại tab `Đã phê duyệt` bấm **Khóa DN** (`BlockCompany`); tại tab `Đã khóa` bấm **Mở khóa** (`UnblockCompany`) | Đổi `Companies.Status` giữa `BLOCKED` ↔ `APPROVED`; khi `BLOCKED`, Employer không thể đăng nhập. | `[ ]` | |

### 1.3. Kiểm duyệt Báo cáo Vi phạm (`/Admin/JobReport`)
| Mã TC | Tên Test Case | Thao tác | Kết quả mong đợi | Check | Error (Ghi chú lỗi) |
| :--- | :--- | :--- | :--- | :---: | :--- |
| **TC-AD-09** | Lọc & Xem chi tiết báo cáo vi phạm | Chuyển các tab `Chờ xử lý` / `Đã xử lý` / `Đã bác bỏ` / `Tất cả`; bấm icon mắt (`Detail/{id}`) | Hiển thị đúng loại vi phạm (`FRAUD`, `FEES`, `INACCURATE`...), mô tả, thông tin người báo cáo và tin bị báo cáo. | `[ ]` | |
| **TC-AD-10** | Khóa bài đăng vi phạm (`BlockJob`) | Bấm **Khóa tin**, nhập ghi chú xử lý → **Xác nhận khóa bài đăng** (`POST /Admin/JobReport/BlockJob`) | `Jobs.Status = BLOCKED` (ẩn khỏi sàn public), `Job_Reports.Status = RESOLVED`, lưu `AdminNote` & `ResolvedAt`, gửi Notification cho Employer và người báo cáo. | `[ ]` | |
| **TC-AD-11** | Bác bỏ báo cáo (`Dismiss`) | Bấm **Bác bỏ** (`POST /Admin/JobReport/Dismiss`) | `Job_Reports.Status = DISMISSED`, bài đăng vẫn giữ nguyên `PUBLISHED`. | `[ ]` | |

### 1.4. Quản lý Tin tuyển dụng & Users (`/Admin/JobApproval`, `/Admin/UserManage`)
| Mã TC | Tên Test Case | Thao tác | Kết quả mong đợi | Check | Error (Ghi chú lỗi) |
| :--- | :--- | :--- | :--- | :---: | :--- |
| **TC-AD-12** | Lọc tin tuyển dụng toàn sàn theo trạng thái | Lọc `PUBLISHED`, `CLOSED`, `BLOCKED`, `EXPIRED` và tìm theo tiêu đề/công ty | Hiển thị đúng badge và danh sách tin khớp bộ lọc. | `[ ]` | |
| **TC-AD-13** | Đóng tin / Khóa vi phạm / Mở lại tin | Bấm **Đóng tin** (`CloseJob`), **Khóa tin** (`BlockJob`), hoặc **Mở lại** (`ReopenJob`) | Cập nhật đúng `Jobs.Status` (`CLOSED`, `BLOCKED`, `PUBLISHED`); nếu tin hết hạn được mở lại thì gia hạn `Deadline`. | `[ ]` | |
| **TC-AD-14** | Quản trị tài khoản Users | Lọc theo Role, tìm email; bấm **Xác thực** (`VerifyEmail`), **Khóa TK** / **Mở khóa** (`ToggleBlock`) | Cập nhật đúng `IsEmailVerified` và `Status` (`ACTIVE` ↔ `BLOCKED`); tài khoản `ADMIN` bị ẩn nút khóa và chặn tự khóa ở backend. | `[ ]` | |

---

## PHẦN 2: PHÂN HỆ NHÀ TUYỂN DỤNG (`Areas/Employer`)

### 2.1. Tổng quan & Bảo mật
| Mã TC | Tên Test Case | Đường dẫn / Thao tác | Kết quả mong đợi | Check | Error (Ghi chú lỗi) |
| :--- | :--- | :--- | :--- | :---: | :--- |
| **TC-EM-01** | Truy cập `/Employer` và `/Employer/Dashboard` | Truy cập `/Employer` hoặc `/Employer/Dashboard` (khi đã đăng nhập `EMPLOYER`) | Cả 2 route hoạt động (không bị 404); hiển thị số liệu thật từ DB (tin đang mở, CV tháng này, CV chờ duyệt, lịch PV, tin & hồ sơ gần đây). | `[ ]` | |
| **TC-EM-02** | Truy cập khi chưa đăng nhập hoặc sai Role | Chưa login hoặc login `CANDIDATE`/`ADMIN` vào `/Employer/*` | Redirect `/Auth/Login` hoặc `/Auth/AccessDenied`. | `[ ]` | |

### 2.2. Quản lý Tin tuyển dụng (`/Employer/Job`)
| Mã TC | Tên Test Case | Thao tác | Kết quả mong đợi | Check | Error (Ghi chú lỗi) |
| :--- | :--- | :--- | :--- | :---: | :--- |
| **TC-EM-03** | Đăng tin tuyển dụng mới (`BR-E01`) | Vào `/Employer/Job/Create` (hoặc `/Employer/CreateJob`), nhập đủ thông tin, chọn ngành/địa điểm/cấp bậc/tỉnh-phường → Submit | Chỉ cho phép khi `Company.Status == APPROVED`; lưu `Job` thành công với `Status = PUBLISHED`, điều hướng về `/Employer/Job`. | `[ ]` | |
| **TC-EM-04** | Kiểm tra phân quyền `HR_STAFF` khi tạo/sửa/xóa tin | Đăng nhập tài khoản thành viên công ty có `CompanyRole = HR_STAFF` | Không có quyền xóa tin (nút xóa ẩn và backend từ chối theo RBAC trong `JobService`). | `[ ]` | |
| **TC-EM-05** | Chỉnh sửa, Đóng/Mở lại và Xóa tin | Vào `/Employer/Job/Edit/{id}`, bấm **Đóng tin** / **Mở lại tin** (`ChangeStatus`), hoặc **Xóa tin** (`Delete`) | Dữ liệu tin cập nhật đúng DB; tin `CLOSED` không còn nhận hồ sơ mới; tin xóa mềm (`IsDeleted = true`) biến mất khỏi danh sách. | `[ ]` | |

### 2.3. Quản lý Ứng viên ATS (`/Employer/Candidates`, `/Employer/Application`)
| Mã TC | Tên Test Case | Thao tác | Kết quả mong đợi | Check | Error (Ghi chú lỗi) |
| :--- | :--- | :--- | :--- | :---: | :--- |
| **TC-EM-06** | Xem danh sách ứng viên toàn công ty & theo từng Job | Vào `/Employer/Candidates` hoặc `/Employer/Job/Candidates/{jobId}`, lọc theo trạng thái | Hiển thị đúng hồ sơ ứng tuyển thuộc công ty, kèm bộ đếm `PENDING`, `VIEWED`, `INTERVIEW`, `REJECTED`. | `[ ]` | |
| **TC-EM-07** | Tự động chuyển `PENDING` → `VIEWED` (`BR-E02`) | Mở xem chi tiết hồ sơ đang `PENDING` (`/Employer/Application/CandidateDetail/{id}` hoặc modal) | Trạng thái tự động đổi sang `VIEWED`, ghi log vào `Application_Histories` và gửi thông báo cho ứng viên. | `[ ]` | |
| **TC-EM-08** | Xem file CV đính kèm | Bấm mở CV trên danh sách hoặc trang chi tiết | Mở đúng đường dẫn `/media/...` hiển thị file PDF/ảnh (không bị 404). | `[ ]` | |
| **TC-EM-09** | Mời phỏng vấn ứng viên | Chọn thời gian, hình thức (`Trực tiếp` / `Online`), địa chỉ/link Meet, ghi chú → Xác nhận | Cập nhật `Status = INTERVIEW`, lưu lịch phỏng vấn, ghi lịch sử và gửi email + thông báo in-app cho ứng viên. | `[ ]` | |
| **TC-EM-10** | Từ chối hồ sơ & Ghi chú nội bộ | Chọn lý do từ chối / nhập `EmployerNote` → Xác nhận | Cập nhật `Status = REJECTED`, lưu `EmployerNote` (chỉ NTD xem được, ẩn với ứng viên). | `[ ]` | |

### 2.4. Hồ sơ Công ty & Thành viên (`/Employer/CompanyProfile`, `/Employer/Member`)
| Mã TC | Tên Test Case | Thao tác | Kết quả mong đợi | Check | Error (Ghi chú lỗi) |
| :--- | :--- | :--- | :--- | :---: | :--- |
| **TC-EM-11** | Cập nhật thông tin doanh nghiệp & Upload Logo AJAX | Vào `/Employer/CompanyProfile`, chọn file logo mới và bấm Lưu thông tin | Logo tải lên MinIO qua `/Employer/CompanyProfile/UploadLogo` cập nhật ngay UI; lưu thông tin công ty & giấy phép thành công (chặn nếu `HR_STAFF`). | `[ ]` | |
| **TC-EM-12** | Mời thành viên, Đổi vai trò, Xóa thành viên | Vào `/Employer/Member`, thực hiện `Invite`, `UpdateRole`, `Remove` | `ADMIN` mời được mọi role & đổi/xóa thành viên; `HR_MANAGER` chỉ mời được `HR_STAFF`; `HR_STAFF` chỉ được xem danh sách & ma trận RBAC. | `[ ]` | |

---

## PHẦN 3: PHÂN HỆ ỨNG VIÊN (`Areas/Candidate` & Public Flows)

### 3.1. Tìm kiếm, Xem & Tương tác Việc làm / Công ty (Public + Candidate)
| Mã TC | Tên Test Case | Đường dẫn / Thao tác | Kết quả mong đợi | Check | Error (Ghi chú lỗi) |
| :--- | :--- | :--- | :--- | :---: | :--- |
| **TC-CA-01** | Trang chủ & Tìm kiếm việc làm | Truy cập `/`, lọc nhanh trên trang chủ, hoặc tìm tại `/Job` theo từ khóa, địa điểm, ngành nghề, cấp bậc, hình thức làm việc | Dropdown hiển thị chữ rõ nét (không trùng màu nền), trả về đúng danh sách tin `PUBLISHED` còn hạn. | `[ ]` | |
| **TC-CA-02** | Xem chi tiết việc làm & Báo cáo vi phạm | Vào `/Job/Detail/{id}`, bấm **Báo cáo tin đăng** (`POST /Job/Report`) | Hiển thị đầy đủ mô tả, quyền lợi, mức lương, thông tin công ty; gửi báo cáo tạo bản ghi `Job_Reports` ở trạng thái `PENDING` cho Admin xử lý. | `[ ]` | |
| **TC-CA-03** | Ứng tuyển việc làm (`/Job/Apply`) | Đăng nhập `CANDIDATE`, vào `/Job/Detail/{id}` bấm **Ứng tuyển ngay**, chọn CV và nhập Cover Letter | Tạo bản ghi `Applications` (`Status = PENDING`), gửi thông báo real-time tới Nhà tuyển dụng; chặn nếu ứng tuyển trùng cùng 1 job. | `[ ]` | |
| **TC-CA-04** | Lưu / Bỏ lưu việc làm | Bấm nút **Lưu tin** (trái tim) trên Job Card hoặc trang chi tiết | Gọi `/Job/ToggleSave/{id}` trả JSON cập nhật icon và đồng bộ vào `/Candidate/Dashboard/SavedJobs`. | `[ ]` | |
| **TC-CA-05** | Xem trang Công ty, Theo dõi & Đánh giá | Vào `/Company`, `/Company/Detail/{id}`, bấm **Theo dõi** (`/FollowCompany/Toggle`) và **Viết đánh giá** (`/CompanyReview/Create`) | Cập nhật trạng thái follow đồng bộ `/Candidate/Dashboard/FollowedCompanies`; đánh giá công ty hiển thị điểm rating và nội dung. | `[ ]` | |

### 3.2. Cổng Ứng viên (`/Candidate/*` & `/JobAlert`)
| Mã TC | Tên Test Case | Đường dẫn / Thao tác | Kết quả mong đợi | Check | Error (Ghi chú lỗi) |
| :--- | :--- | :--- | :--- | :---: | :--- |
| **TC-CA-06** | Xem Dashboard & Lịch sử ứng tuyển | Vào `/Candidate/Dashboard` và `/Candidate/Dashboard/AppliedJobs` | Hiển thị đúng số lượng việc đã nộp, đã lưu, công ty đang theo dõi và trạng thái từng đơn (`Chờ duyệt`, `Đã xem`, `Phỏng vấn`, `Từ chối`). | `[ ]` | |
| **TC-CA-07** | Cập nhật Hồ sơ cá nhân & Kỳ vọng nghề nghiệp | Vào `/Candidate/Profile`, đổi Avatar, bật/tắt trạng thái tìm việc, chọn Tỉnh/TP → Phường/Xã, mức lương mong muốn, kỹ năng/kinh nghiệm/học vấn → Lưu | Ảnh đại diện upload thành công; dữ liệu lưu DB chính xác và giữ lại khi tải lại trang. | `[ ]` | |
| **TC-CA-08** | Quản lý CV (`/Candidate/Resume`) | Upload file CV PDF mới, đặt CV làm mặc định, xem hoặc xóa CV | File lưu lên MinIO, mở xem được qua `/media/...`, CV mặc định được ưu tiên chọn sẵn khi bấm Ứng tuyển. | `[ ]` | |
| **TC-CA-09** | Quản lý Thông báo việc làm (`/JobAlert`) | Vào `/JobAlert/Create`, tạo Job Alert theo từ khóa/ngành/địa điểm/mức lương; bật/tắt hoặc xóa Alert | Tạo tối đa 5 Job Alert hợp lệ; bật/tắt trạng thái và xóa hoạt động đúng. | `[ ]` | |
