# BÁO CÁO PHÂN CÔNG & TIẾN ĐỘ PHÁT TRIỂN NGHIỆP VỤ HỆ THỐNG
## RECRUITMENT MANAGEMENT SYSTEM (RMS)

| Thông tin tài liệu | Chi tiết |
| :--- | :--- |
| **Dự án** | Website Tuyển dụng Trực tuyến (Recruitment Management System) |
| **Mục đích** | Báo cáo tiến độ triển khai & Phân công chức năng Use Case cho các thành viên |
| **Tài liệu hợp nhất** | `NghiepVu_Employer.md` + `NghiepVu-Candidate.md` + `NghiepVu-admin.md` |
| **Phiên bản** | 1.0 |
| **Ngày cập nhật** | 17/11/2026 |
| **Trạng thái** | Hoạt động (Active Progress Report) |

---

## 1. BẢNG PHÂN CÔNG TỔNG THỂ CÁC PHÂN HỆ NGHIỆP VỤ

*(Căn cứ theo bảng phân công đề mục công việc của nhóm phát triển)*

| STT | Đề mục công việc | Thành viên 1 | Thành viên 2 | Ghi chú |
| :---: | :--- | :--- | :--- | :--- |
| **1** | **Nghiệp vụ phát triển hướng nhà tuyển dụng (Employer)** | **Nguyễn Trung Kiên** | **Lê Đạt Tuấn Kiệt** | Quản lý DN, Tin tuyển dụng & ATS |
| **2** | **Nghiệp vụ phát triển hướng ứng viên, người tìm việc (Candidate)** | **Nguyễn Trần Nhật Thiên** | **Tâm** | Hồ sơ, CV, Tìm việc, Ứng tuyển & Mở rộng |
| **3** | **Nghiệp vụ phát triển hướng Admin hệ thống (System Admin)** | <div align="center">**Đặng Quang Hóa**<br/>*(Độc lập phụ trách toàn diện)*</div> | | Kiểm duyệt DN, Xử lý Vi phạm, Users, Master Data |

---

## 2. CHI TIẾT PHÂN CÔNG & TIẾN ĐỘ TỪNG PHÂN HỆ

```mermaid
flowchart TD
    RMS["HỆ THỐNG RECRUITMENT MANAGEMENT SYSTEM (RMS)"]
    
    RMS --> EMP["PHÂN HỆ NHÀ TUYỂN DỤNG<br/>(Nguyễn Trung Kiên & Lê Đạt Tuấn Kiệt)"]
    RMS --> CAN["PHÂN HỆ ỨNG VIÊN<br/>(Nguyễn Trần Nhật Thiên & Tâm)"]
    RMS --> ADM["PHÂN HỆ ADMIN HỆ THỐNG<br/>(Đặng Quang Hóa)"]
    
    EMP --> E1["Hồ sơ Doanh nghiệp"]
    EMP --> E2["Quản lý Tin tuyển dụng"]
    EMP --> E3["Hệ thống ATS - Ứng viên"]
    EMP --> E4["Thành viên & Dashboard"]
    
    CAN --> C1["Hồ sơ, Kỹ năng & Lưu trữ CV"]
    CAN --> C2["Tìm kiếm & Nộp đơn ứng tuyển"]
    CAN --> C3["Job Alert & Theo dõi công ty"]
    CAN --> C4["Đánh giá & Public Profile"]
    
    ADM --> A1["Kiểm duyệt Doanh nghiệp & Login Guard"]
    ADM --> A2["Kiểm duyệt Tin & Xử lý Vi phạm"]
    ADM --> A3["Quản trị Users & Master Data"]
    ADM --> A4["Dashboard & Cảnh báo tồn đọng"]
```

---

### PHẦN I: PHÂN HỆ NHÀ TUYỂN DỤNG (EMPLOYER)
> **Thành viên phụ trách:** **Nguyễn Trung Kiên** & **Lê Đạt Tuấn Kiệt**  
> **Căn cứ tài liệu:** [`NghiepVu_Employer.md`](file:///d:/RecruitmentManagementSystem/Docs/NghiepVu_Employer.md)  
> **Area phụ trách:** `RMS.Web/Areas/Employer` | **Layout:** `_EmployerLayout.cshtml`

#### 1. Bảng phân công chi tiết Use Case
| Mã UC | Tên Use Case | Mô tả chi tiết chức năng | Thành viên phụ trách | Trạng thái tiến độ |
| :--- | :--- | :--- | :--- | :---: |
| **UC-E01** | **Khai báo hồ sơ DN** | Nhập tên cty, MST, trụ sở, logo, upload giấy phép KD lên MinIO; gửi duyệt `Status = PENDING`. | **Nguyễn Trung Kiên** | Hoàn thành |
| **UC-E02** | **Cập nhật hồ sơ DN** | Thay đổi mô tả công ty, website, hotline, địa chỉ làm việc, cập nhật ảnh bìa và logo. | **Nguyễn Trung Kiên** | Hoàn thành |
| **UC-E03** | **Đăng tin tuyển dụng mới** | Tạo tin tuyển dụng (`Title`, lương, mô tả, quyền lợi, ngành nghề, địa điểm, hạn nộp `Deadline`). | **Lê Đạt Tuấn Kiệt** | Hoàn thành |
| **UC-E04** | **Chỉnh sửa tin tuyển dụng** | Cập nhật nội dung, điều chỉnh mức lương hoặc gia hạn deadline tin tuyển dụng. | **Lê Đạt Tuấn Kiệt** | Hoàn thành |
| **UC-E05** | **Đóng tin tuyển dụng** | Đổi trạng thái tin sang `CLOSED` khi đã tuyển đủ người trước thời hạn. | **Lê Đạt Tuấn Kiệt** | Hoàn thành |
| **UC-E06** | **Xem & Lọc tin đã đăng** | Danh sách việc làm phân loại theo tab: Đang mở (`PUBLISHED`), Đã đóng (`CLOSED`), Hết hạn (`EXPIRED`). | **Lê Đạt Tuấn Kiệt** | Hoàn thành |
| **UC-E07** | **Xem danh sách CV nộp vào tin** | Xem toàn bộ hồ sơ ứng tuyển (`Applications`) theo từng tin, lọc theo trạng thái duyệt. | **Nguyễn Trung Kiên** | Hoàn thành |
| **UC-E08** | **Xem chi tiết CV ứng viên** | Mở xem nội dung CV; hệ thống tự động đổi `PENDING` → `VIEWED` và ghi nhận lịch sử. | **Nguyễn Trung Kiên** | Hoàn thành |
| **UC-E09** | **Hẹn phỏng vấn ứng viên** | Đổi trạng thái hồ sơ sang `INTERVIEW`, kích hoạt thông báo chuông + Email gửi ứng viên. | **Nguyễn Trung Kiên** | Hoàn thành |
| **UC-E10** | **Từ chối hồ sơ ứng viên** | Đổi trạng thái hồ sơ sang `REJECTED`, kích hoạt thông báo phản hồi lịch sự cho ứng viên. | **Nguyễn Trung Kiên** | Hoàn thành |
| **UC-E11** | **Ghi chú nội bộ hồ sơ** | Thêm ghi chú nhận xét ứng viên (`EmployerNote`) bảo mật chỉ nội bộ tuyển dụng nhìn thấy. | **Nguyễn Trung Kiên** | Hoàn thành |
| **UC-E12** | **Mời thành viên vào công ty** | Tạo lời mời qua Email để thêm nhân sự tuyển dụng mới vào tổ chức. | **Lê Đạt Tuấn Kiệt** | Đang hoàn thiện |
| **UC-E13** | **Phân quyền thành viên** | Gán vai trò trong công ty: `ADMIN`, `HR_MANAGER`, `HR_STAFF` (`Company_Members`). | **Lê Đạt Tuấn Kiệt** | Đang hoàn thiện |
| **UC-E14** | **Dashboard thống kê NTD** | Biểu đồ lượng nộp đơn theo thời gian, tỷ lệ chuyển đổi CV, tin tuyển dụng hiệu quả nhất. | **Nguyễn Trung Kiên** | Đang hoàn thiện |
| **UC-E15** | **Nhận thông báo Realtime** | Chuông thông báo góc màn hình (SignalR) nhấp nháy khi có ứng viên mới nộp hồ sơ. | **Lê Đạt Tuấn Kiệt** | Hoàn thành |

#### 2. Đánh giá tiến độ phân hệ Employer
- **Đã hoàn thành:** 12/15 Use Case (80%).
- **Đang triển khai:** UC-E12, UC-E13 (phân quyền nâng cao thành viên công ty), UC-E14 (biểu đồ trực quan hóa dữ liệu thống kê).
- **Quy tắc nghiệm thu chính (BR-E01 → BR-E05):** Doanh nghiệp bắt buộc được duyệt mới được đăng tin; luồng ATS tự động cập nhật lịch sử `Application_Histories`.

---

### PHẦN II: PHÂN HỆ ỨNG VIÊN / NGƯỜI TÌM VIỆC (CANDIDATE)
> **Thành viên phụ trách:** **Nguyễn Trần Nhật Thiên** & **Tâm**  
> **Căn cứ tài liệu:** [`NghiepVu-Candidate.md`](file:///d:/RecruitmentManagementSystem/Docs/NghiepVu-Candidate.md) & [`LogicBusiness.md`](file:///d:/RecruitmentManagementSystem/Docs/LogicBusiness.md)  
> **Area phụ trách:** `RMS.Web/Areas/Candidate` & Public `Controllers/JobController.cs` | **Layout:** `_CandidateLayout.cshtml` & `_Layout.cshtml`

#### 1. Bảng phân công chi tiết Use Case
| Mã UC | Tên Use Case | Mô tả chi tiết chức năng | Thành viên phụ trách | Trạng thái tiến độ |
| :--- | :--- | :--- | :--- | :---: |
| **UC-C01** | **Quản lý Hồ sơ & Upload CV** | Quản lý thông tin cá nhân, học vấn, kinh nghiệm; tải lên nhiều bản CV (PDF) lên MinIO S3, đặt CV mặc định. | **Nguyễn Trần Nhật Thiên** | Hoàn thành |
| **UC-C02** | **Tìm kiếm & Bộ lọc Việc làm** | Tìm kiếm đa tiêu chí: Từ khóa, Ngành nghề, Địa điểm, Cấp bậc, Khoảng lương, Hình thức (`Full-time`, `Remote`...). | **Tâm** | Hoàn thành |
| **UC-C03** | **Lưu tin việc làm (Bookmark)** | Lưu các công việc quan tâm vào danh sách yêu thích cá nhân bằng cơ chế AJAX mượt mà. | **Tâm** | Hoàn thành |
| **UC-C04** | **Ứng tuyển việc làm (Apply)** | Chọn bản CV phù hợp đã lưu, soạn thư xin việc (`Cover Letter`) và gửi ứng tuyển; chặn trùng lặp (`BR-C01`). | **Nguyễn Trần Nhật Thiên** | Hoàn thành |
| **UC-C05** | **Job Alerts (Báo việc làm)** | Thiết lập bộ tiêu chí tìm việc tự động (tối đa 5 alerts). Hệ thống tự match và báo khi có việc làm mới. | **Tâm** | Đang hoàn thiện |
| **UC-C06** | **Đánh giá Công ty (Review)** | Ứng viên đã nộp đơn được gửi đánh giá (1-5 sao + nội dung nhận xét, hỗ trợ ẩn danh `IsAnonymous`). | **Nguyễn Trần Nhật Thiên** | Đang hoàn thiện |
| **UC-C07** | **Theo dõi Doanh nghiệp (Follow)** | Bấm Follow công ty yêu thích; tự động nhận thông báo khi doanh nghiệp đăng tuyển vị trí mới. | **Tâm** | Hoàn thành |
| **UC-C08** | **Hồ sơ công khai (Public Profile)** | Bật/tắt chế độ cho phép NTD tìm kiếm và xem hồ sơ kỹ năng công khai của mình mà không lộ SĐT/Email. | **Nguyễn Trần Nhật Thiên** | Đang hoàn thiện |
| **UC-C09** | **Quản lý Kỳ vọng nghề nghiệp** | Khai báo mức lương kỳ vọng, ngành nghề và khu vực làm việc mong muốn phục vụ gợi ý tự động. | **Tâm** | Hoàn thành |
| **UC-C10** | **Quản lý Lịch sử ứng tuyển** | Xem tiến trình xử lý hồ sơ của từng công ty: Chờ duyệt → Đã xem → Mời phỏng vấn / Chưa phù hợp. | **Nguyễn Trần Nhật Thiên** | Hoàn thành |
| **UC-C11** | **Báo cáo tin tuyển dụng vi phạm** | Gửi phản ánh tin tuyển dụng có dấu hiệu lừa đảo, thu phí, sai lệch thông tin kèm mô tả bằng chứng. | **Tâm** | Hoàn thành |

#### 2. Đánh giá tiến độ phân hệ Candidate
- **Đã hoàn thành:** 8/11 Use Case (73%).
- **Đang triển khai:** UC-C05 (Job Alerts matching logic), UC-C06 (Company Review UI), UC-C08 (Public Profile Search cho NTD).
- **Điểm nhấn đã đạt được:** Đã tích hợp thành công lưu trữ MinIO S3 bucket `rms`, xem preview CV PDF trực tiếp, gửi phản ánh vi phạm tin tuyển dụng.

---

### PHẦN III: PHÂN HỆ QUẢN TRỊ VIÊN HỆ THỐNG (SYSTEM ADMIN)
> **Thành viên phụ trách:** **Đặng Quang Hóa** *(Độc lập phụ trách toàn diện)*  
> **Căn cứ tài liệu:** [`NghiepVu-admin.md`](file:///d:/RecruitmentManagementSystem/Docs/NghiepVu-admin.md)  
> **Area phụ trách:** `RMS.Web/Areas/Admin` | **Layout:** `_AdminLayout.cshtml`

#### 1. Bảng phân công chi tiết Use Case
| Mã UC | Tên Use Case | Mô tả chi tiết chức năng | Thành viên phụ trách | Trạng thái tiến độ |
| :--- | :--- | :--- | :--- | :---: |
| **UC-A01** | **Đăng nhập hệ trị** | Đăng nhập tài khoản Super Admin, cấp Claim phân quyền `Role = ADMIN`. | **Đặng Quang Hóa** | Hoàn thành |
| **UC-A02** | **Đăng xuất hệ trị** | Thu hồi Cookie phiên làm việc an toàn. | **Đặng Quang Hóa** | Hoàn thành |
| **UC-A03** | **Đổi mật khẩu Admin** | Cập nhật mật khẩu quản trị định kỳ bảo vệ hệ thống. | **Đặng Quang Hóa** | Hoàn thành |
| **UC-A04** | **Tra cứu & Lọc yêu cầu DN** | Lọc theo tab Chờ duyệt (`PENDING`), Đã duyệt (`APPROVED`), Từ chối (`REJECTED`), Tất cả (`ALL`); tìm kiếm MST, cty, email. | **Đặng Quang Hóa** | Hoàn thành |
| **UC-A05** | **Xem chi tiết hồ sơ pháp lý DN** | Xem modal thông tin pháp nhân đầy đủ: MST, giấy phép, người đại diện, trạng thái OTP. | **Đặng Quang Hóa** | Hoàn thành |
| **UC-A06** | **Phê duyệt Doanh nghiệp** | Chuyển `APPROVED`, kích hoạt tài khoản `ACTIVE`, mở khóa quyền đăng nhập, gửi email + chuông thông báo. | **Đặng Quang Hóa** | Hoàn thành |
| **UC-A07** | **Từ chối duyệt Doanh nghiệp** | Chuyển `REJECTED`, chọn lý do gợi ý hoặc nhập lý do tùy chỉnh, gửi email giải thích cho DN. | **Đặng Quang Hóa** | Hoàn thành |
| **UC-A08** | **Khóa / Mở khóa Doanh nghiệp** | Khóa tạm thời (`BLOCKED`) đối với doanh nghiệp có vi phạm gian lận phát sinh. | **Đặng Quang Hóa** | Hoàn thành |
| **UC-A09** | **Login Guard cho Doanh nghiệp** | Cơ chế chặn tuyệt đối doanh nghiệp chưa duyệt đăng nhập vào sàn, thông báo rõ ràng theo từng trạng thái. | **Đặng Quang Hóa** | Hoàn thành |
| **UC-A10** | **Quản lý Báo cáo vi phạm việc làm** | Xem danh sách phản ánh vi phạm từ cộng đồng: Lừa đảo (`FRAUD`), Thu phí (`FEES`), Ảo (`INACCURATE`)... | **Đặng Quang Hóa** | Hoàn thành |
| **UC-A11** | **Xem chi tiết bằng chứng vi phạm** | Xem nội dung tố cáo, người gửi phản ánh, liên kết đến bài tuyển dụng bị tố cáo. | **Đặng Quang Hóa** | Hoàn thành |
| **UC-A12** | **Khóa bài đăng vi phạm (Block Job)** | Gỡ bỏ ngay việc làm (`BLOCKED`), đổi báo cáo sang `RESOLVED`, lưu `AdminNote`, gửi cảnh báo vi phạm tới NTD. | **Đặng Quang Hóa** | Hoàn thành |
| **UC-A13** | **Bác bỏ báo cáo sai lệch (Dismiss)** | Đổi báo cáo sang `DISMISSED` nếu người dùng phản ánh không có căn cứ, bảo vệ tin đăng của doanh nghiệp. | **Đặng Quang Hóa** | Hoàn thành |
| **UC-A14** | **Quản lý tài khoản Users** | Xem danh sách toàn bộ tài khoản (`CANDIDATE`, `EMPLOYER`, `ADMIN`), trạng thái OTP và ngày tạo. | **Đặng Quang Hóa** | Hoàn thành |
| **UC-A15** | **Khóa tài khoản vi phạm (Ban)** | Khóa tài khoản (`BLOCKED`) ngăn chặn truy cập người dùng có hành vi xấu. | **Đặng Quang Hóa** | Hoàn thành |
| **UC-A16** | **Mở khóa tài khoản (Unban)** | Khôi phục hoạt động cho người dùng sau giải trình. | **Đặng Quang Hóa** | Hoàn thành |
| **UC-A17** | **Hỗ trợ bảo mật tài khoản** | Thu hồi refresh tokens, hỗ trợ reset mật khẩu an toàn. | **Đặng Quang Hóa** | Hoàn thành |
| **UC-A18** | **Quản lý Master Data: Ngành nghề** | Quản lý bảng `Categories` chuẩn hóa ngành nghề trên sàn. | **Đặng Quang Hóa** | Hoàn thành |
| **UC-A19** | **Quản lý Master Data: Địa điểm** | Quản lý bảng `Locations` danh sách tỉnh thành chuẩn hóa. | **Đặng Quang Hóa** | Hoàn thành |
| **UC-A20** | **Quản lý Master Data: Cấp bậc** | Quản lý bảng `Levels` (Intern, Junior, Senior, Lead...). | **Đặng Quang Hóa** | Hoàn thành |
| **UC-A21** | **Dashboard Thống kê toàn sàn** | Thống kê số lượng tổng quan: Users, Doanh nghiệp, Việc làm, Lượt ứng tuyển. | **Đặng Quang Hóa** | Hoàn thành |
| **UC-A22** | **Giám sát huy hiệu cảnh báo** | Huy hiệu (Badge) số lượng hồ sơ DN chờ duyệt và Báo cáo vi phạm chờ xử lý hiển thị trực tiếp trên Sidebar. | **Đặng Quang Hóa** | Hoàn thành |

#### 2. Đánh giá tiến độ phân hệ Admin
- **Đã hoàn thành:** 22/22 Use Case (100%).
- **Điểm nhấn nổi bật:**
  - Triển khai toàn diện 2 module kiểm duyệt trọng điểm: **Duyệt Doanh nghiệp** và **Xử lý Báo cáo Vi phạm việc làm**.
  - Xây dựng **Login Guard** chặn triệt để NTD chưa được duyệt đăng nhập; tự động kích hoạt tài khoản khi duyệt thành công.
  - Tích hợp gửi Email tự động qua SMTP và hệ thống Toast notifications chuẩn UX/UI hiện đại.
  - Đã kiểm thử tự động End-to-End (E2E) trực tiếp trên cơ sở dữ liệu SQL Server với 0 lỗi.

---

## 3. TỔNG HỢP MA TRẬN TIẾN ĐỘ TOÀN DỰ ÁN

### 3.1. Thống kê theo phân hệ

| Phân hệ nghiệp vụ | Thành viên phụ trách | Tổng số Use Case | Đã hoàn thành | Đang triển khai | Tỷ lệ hoàn thành |
| :--- | :--- | :---: | :---: | :---: | :---: |
| **1. Nhà tuyển dụng (Employer)** | Nguyễn Trung Kiên, Lê Đạt Tuấn Kiệt | 15 | 12 | 3 | **80%** |
| **2. Ứng viên (Candidate)** | Nguyễn Trần Nhật Thiên, Tâm | 11 | 8 | 3 | **73%** |
| **3. Admin hệ thống (System Admin)** | Đặng Quang Hóa | 22 | 22 | 0 | **100%** |
| **TOÀN HỆ THỐNG** | **Cả nhóm (5 thành viên)** | **48** | **42** | **6** | **87.5%** |

---

### 3.2. Sơ đồ phân bổ khối lượng công việc giữa các thành viên

```mermaid
pie title Tỷ lệ phân bổ Use Case theo thành viên phụ trách
    "Đặng Quang Hóa (Admin)" : 22
    "Nguyễn Trung Kiên (Employer ATS & Profile)" : 8
    "Lê Đạt Tuấn Kiệt (Employer Jobs & Team)" : 7
    "Nguyễn Trần Nhật Thiên (Candidate CV & Profile)" : 5
    "Tâm (Candidate Search & Alerts)" : 6
```

---

## 4. KẾ HOẠCH BÀN GIAO & CÁC BƯỚC TIẾP THEO

1. **Tuần kế tiếp (Tích hợp & Khớp nối):**
   - **Nguyễn Trung Kiên & Lê Đạt Tuấn Kiệt:** Hoàn thiện nốt 2 màn hình quản lý thành viên công ty và trang biểu đồ Dashboard ATS của NTD.
   - **Nguyễn Trần Nhật Thiên & Tâm:** Hoàn tất luồng xử lý Job Alerts gửi thông báo tự động khi NTD đăng bài mới.
   - **Đặng Quang Hóa:** Giữ vai trò Lead kiểm duyệt, đồng bộ cấu hình môi trường MinIO S3 & SQL Server, hỗ trợ tích hợp API và review mã nguồn cho toàn đội ngũ.

2. **Giai đoạn nghiệm thu cuối:**
   - Chạy kiểm thử tải (Load Testing) và kiểm tra bảo mật Role-based Access Control (RBAC) trên cả 3 phân hệ.
   - Hoàn thiện hồ sơ báo cáo đồ án / môn học.
