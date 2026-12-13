# 



# TÀI LIỆU PHÂN TÍCH NGHIỆP VỤ (BRD)
## DỰ ÁN WEB TUYỂN DỤNG
| Thông tin tài liệu | Chi tiết |
| ----- | ----- |
| **Phiên bản** | 1.0 |
| **Ngày tạo** | [DD/MM/YYYY] |
| **Tác giả** | [Tên tác giả] |
| **Trạng thái** | Draft |
---

## Mục lục
1. Tổng quan hệ thống
2. Phân quyền tác nhân (Actors)
3. Chi tiết nghiệp vụ: Người tìm việc (Candidate)
4. Chi tiết nghiệp vụ: Nhà tuyển dụng (Employer)
5. Chi tiết nghiệp vụ: Quản trị viên (Admin)
6. Các luồng xử lý tự động & giao tiếp (System Logic)
---

## 1. Tổng quan hệ thống
### 1.1. Mô tả chung
Hệ thống là một **nền tảng kết nối trực tuyến** mô hình **B2C (Business to Consumer)**, làm cầu nối giữa:

- **Nhà tuyển dụng (Doanh nghiệp)** - Bên cung cấp việc làm
- **Người tìm việc (Ứng viên)** - Bên tìm kiếm cơ hội việc làm
### 1.2. Chức năng cốt lõi
| STT | Chức năng | Mô tả |
| ----- | ----- | ----- |
| 1 | Đăng tin tuyển dụng | Công cụ cho NTD đăng và quản lý tin tuyển dụng |
| 2 | Tìm kiếm việc làm | Công cụ tìm kiếm và lọc việc làm cho ứng viên |
| 3 | Nộp hồ sơ | Quy trình ứng tuyển trực tuyến |
| 4 | Quản lý tuyển dụng (ATS) | Hệ thống theo dõi ứng viên cơ bản |
---

## 2. Phân quyền tác nhân (Actors)
### 2.1. Sơ đồ phân quyền
```
┌─────────────────────────────────────────────────────────┐
│                    HỆ THỐNG WEB TUYỂN DỤNG              │
├─────────────────────────────────────────────────────────┤
│                                                         │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐     │
│  │  CANDIDATE  │  │  EMPLOYER   │  │    ADMIN    │     │
│  │ (Người tìm  │  │ (Nhà tuyển  │  │ (Quản trị   │     │
│  │   việc)     │  │   dụng)     │  │   viên)     │     │
│  └─────────────┘  └─────────────┘  └─────────────┘     │
│                                                         │
└─────────────────────────────────────────────────────────┘
```
### 2.2. Chi tiết vai trò
| Vai trò | Mô tả | Quyền hạn chính |
| ----- | ----- | ----- |
| **Người tìm việc (Candidate)** | Người dùng cá nhân tìm kiếm cơ hội việc làm | Tạo hồ sơ, tìm việc, ứng tuyển |
| **Nhà tuyển dụng (Employer)** | Đại diện doanh nghiệp có nhu cầu tuyển dụng | Đăng tin, quản lý ứng viên |
| **Quản trị viên (Admin)** | Người vận hành nền tảng | Kiểm duyệt, quản lý hệ thống |
---

## 3. Chi tiết nghiệp vụ: Người tìm việc (Candidate)
### 3.1. Quản lý Tài khoản & Hồ sơ (Profile/CV)
#### 3.1.1. Đăng ký/Đăng nhập
| Hạng mục | Chi tiết |
| ----- | ----- |
| **Phương thức đăng ký** | Email & Mật khẩu |
| **Xác thực** | Bắt buộc xác thực Email bằng mã OTP hoặc Link kích hoạt |
| **Điều kiện kích hoạt** | Tài khoản chỉ hoạt động sau khi xác thực Email thành công |
#### 3.1.2. Quản lý CV (Hồ sơ xin việc)
**Upload CV có sẵn:**

- **Định dạng hỗ trợ:** PDF
- **Dung lượng tối đa:** 5MB
**Quản lý thông tin cá nhân:**

- Họ tên
- Kỹ năng (Skills)
- Kinh nghiệm làm việc
- Học vấn
#### 3.1.3. Thiết lập trạng thái tìm việc
| Trạng thái | Mô tả | Hiển thị với NTD |
| ----- | ----- | ----- |
| <p>**BẬT**</p><p> - Đang tìm việc</p> | Ứng viên đang tích cực tìm việc | ✅ Có thể tìm thấy |
| <p>**TẮT**</p><p> - Không tìm việc</p> | Ứng viên không muốn hiển thị | ❌ Không hiển thị |
### 3.2. Tìm kiếm & Lọc Việc làm
#### 3.2.1. Tìm kiếm từ khóa
Hỗ trợ tìm kiếm theo:

- Tên công việc
- Kỹ năng
- Tên công ty
#### 3.2.2. Bộ lọc đa luồng
| Tiêu chí lọc | Giá trị |
| ----- | ----- |
| **Địa điểm** | Tỉnh/Thành phố |
| **Mức lương** | Từ... Đến... |
| **Hình thức làm việc** | Full-time, Part-time, Remote |
| **Ngành nghề** | Danh mục ngành nghề hệ thống |
#### 3.2.3. Việc làm yêu thích
- Chức năng **Bookmark** (Lưu) các công việc quan tâm
- Xem lại danh sách việc làm đã lưu
### 3.3. Giao dịch Ứng tuyển (Apply)
#### 3.3.1. Luồng ứng tuyển
```
┌──────────────┐    ┌──────────────┐    ┌──────────────┐    ┌──────────────┐
│   Bấm        │───▶│   Chọn CV    │───▶│   Điền       │───▶│   Xác nhận   │
│  "Ứng tuyển" │    │  (đã upload) │    │ Cover Letter │    │     gửi      │
└──────────────┘    └──────────────┘    └──────────────┘    └──────────────┘
```
#### 3.3.2. Ràng buộc logic (Business Rules)
| Mã quy tắc | Quy tắc | Mô tả |
| ----- | ----- | ----- |
| **BR-C01** | Không trùng lặp ứng tuyển | <p>Một ứng viên </p><p>**KHÔNG ĐƯỢC**</p><p> nộp 2 lần vào cùng 1 tin tuyển dụng đang mở</p> |
| **BR-C02** | Kiểm tra trạng thái tin | <p>Không thể ứng tuyển vào công việc đã </p><p>**Hết hạn (Expired)**</p><p> hoặc </p><p>**Đã đóng (Closed)**</p> |
### 3.4. Quản lý Lịch sử Ứng tuyển
#### 3.4.1. Trạng thái CV trong quy trình tuyển dụng
| Trạng thái | Mã | Mô tả | Icon |
| ----- | ----- | ----- | ----- |
| **Chờ duyệt** | `Pending`  | CV vừa nộp, NTD chưa mở xem | ⏳ |
| **Đã xem** | `Viewed`  | NTD đã click vào xem CV | 👁️ |
| **Phỏng vấn** | `Interview`  | NTD đánh giá phù hợp và liên hệ | 📞 |
| **Từ chối** | `Rejected`  | CV không phù hợp | ❌ |
#### 3.4.2. Sơ đồ chuyển trạng thái CV
```
                    ┌─────────────┐
                    │   Pending   │
                    │ (Chờ duyệt) │
                    └──────┬──────┘
                           │
                           ▼
                    ┌─────────────┐
                    │   Viewed    │
                    │  (Đã xem)   │
                    └──────┬──────┘
                           │
              ┌────────────┴────────────┐
              ▼                         ▼
       ┌─────────────┐           ┌─────────────┐
       │  Interview  │           │  Rejected   │
       │ (Phỏng vấn) │           │ (Từ chối)   │
       └─────────────┘           └─────────────┘
```
---

## 4. Chi tiết nghiệp vụ: Nhà tuyển dụng (Employer)
### 4.1. Quản lý Hồ sơ Doanh nghiệp (Company Profile)
#### 4.1.1. Thông tin bắt buộc khai báo
| STT | Trường thông tin | Bắt buộc | Ghi chú |
| ----- | ----- | ----- | ----- |
| 1 | Tên công ty | ✅ |  |
| 2 | Mã số thuế | ✅ | Dùng để xác minh |
| 3 | Địa chỉ | ✅ |  |
| 4 | Website | ❌ |  |
| 5 | Logo | ❌ |  |
| 6 | Giấy phép kinh doanh | ✅ | Upload file để xác minh |
#### 4.1.2. Quy trình kiểm duyệt
```
┌──────────────┐    ┌──────────────┐    ┌──────────────┐
│  NTD đăng ký │───▶│  Chờ duyệt   │───▶│    Admin     │
│  & khai báo  │    │  (Pending)   │    │   xét duyệt  │
└──────────────┘    └──────────────┘    └──────┬───────┘
                                               │
                           ┌───────────────────┴───────────────────┐
                           ▼                                       ▼
                    ┌─────────────┐                         ┌─────────────┐
                    │  Approved   │                         │  Rejected   │
                    │ (Phê duyệt) │                         │ (Từ chối)   │
                    └─────────────┘                         └─────────────┘
                           │
                           ▼
                    ┌─────────────┐
                    │ Được phép   │
                    │  đăng tin   │
                    └─────────────┘
```
>  **Lưu ý:** Nghiệp vụ kiểm duyệt nhằm chống công ty ma/lừa đảo. 

### 4.2. Quản lý Tin Tuyển dụng (Job Posting)
#### 4.2.1. Tạo mới tin tuyển dụng
**Các trường thông tin:**

| STT | Trường | Bắt buộc | Mô tả |
| ----- | ----- | ----- | ----- |
| 1 | Tiêu đề | ✅ | Tên vị trí tuyển dụng |
| 2 | Mức lương | ✅ | Có thể là khoảng hoặc "Thỏa thuận" |
| 3 | Yêu cầu công việc | ✅ | Mô tả chi tiết yêu cầu |
| 4 | Quyền lợi | ✅ | Phúc lợi, đãi ngộ |
| 5 | Số lượng cần tuyển | ✅ | Số người |
| 6 | Địa điểm làm việc | ✅ | Tỉnh/Thành phố |
| 7 | Hạn chót nhận hồ sơ | ✅ | <p>**Deadline**</p><p> - Ngày hết hạn</p> |
#### 4.2.2. Quản lý vòng đời tin đăng
| Trạng thái | Mã | Mô tả | Trigger |
| ----- | ----- | ----- | ----- |
| **Đang mở** | `Published`  | Hiển thị cho ứng viên, cho phép nộp CV | NTD đăng tin |
| **Đã đóng** | `Closed`  | Không hiển thị, không nhận CV | NTD chủ động đóng |
| **Hết hạn** | `Expired`  | Tự động vô hiệu hóa | Hệ thống (khi qua Deadline) |
```
┌─────────────┐         ┌─────────────┐
│  Published  │────────▶│   Closed    │
│ (Đang mở)   │  [NTD]  │ (Đã đóng)   │
└──────┬──────┘         └─────────────┘
       │
       │ [Auto - Qua Deadline]
       ▼
┌─────────────┐
│   Expired   │
│ (Hết hạn)   │
└─────────────┘
```
### 4.3. Quản lý Ứng viên (ATS - Applicant Tracking System)
#### 4.3.1. Danh sách ứng viên
- Xem toàn bộ CV đã nộp vào **một tin tuyển dụng cụ thể**
- Hỗ trợ lọc, sắp xếp theo trạng thái, ngày nộp
#### 4.3.2. Thao tác xử lý CV
| Thao tác | Mô tả | Tác động |
| ----- | ----- | ----- |
| **Xem chi tiết** | Click xem CV | Hệ thống **tự động** đổi trạng thái thành `Viewed`  |
| **Hẹn phỏng vấn** | Cập nhật trạng thái | Chuyển sang `Interview`  |
| **Từ chối** | Cập nhật trạng thái | Chuyển sang `Rejected`  |
| **Ghi chú** | Thêm note nội bộ | Chỉ NTD thấy, không hiển thị với ứng viên |
---

## 5. Chi tiết nghiệp vụ: Quản trị viên (Admin)
### 5.1. Kiểm duyệt & Phân xử
#### 5.1.1. Duyệt Doanh nghiệp
| Hành động | Mô tả | Điều kiện |
| ----- | ----- | ----- |
| **Phê duyệt** | Cho phép NTD đăng tin | Mã số thuế/Giấy phép hợp lệ |
| **Từ chối** | Không cho phép hoạt động | Thông tin không hợp lệ |
| **Khóa tài khoản** | Vô hiệu hóa doanh nghiệp | Vi phạm chính sách |
#### 5.1.2. Duyệt/Gỡ Tin tuyển dụng
| Hành động | Mô tả | Lý do áp dụng |
| ----- | ----- | ----- |
| **Ẩn tin** | Tạm thời không hiển thị | Cần xác minh thêm |
| **Gỡ bỏ** | Xóa tin khỏi hệ thống | Vi phạm chính sách, lừa đảo, từ ngữ không phù hợp |
### 5.2. Quản lý Dữ liệu Danh mục (Master Data)
#### 5.2.1. Danh sách danh mục quản lý
| STT | Danh mục | Mục đích | Ví dụ |
| ----- | ----- | ----- | ----- |
| 1 | **Ngành nghề** | Phân loại công việc | IT, Marketing, Kế toán, Nhân sự... |
| 2 | **Tỉnh/Thành phố** | Lọc theo địa điểm | Hà Nội, TP.HCM, Đà Nẵng... |
>  **Mục đích:** Duy trì sự nhất quán của bộ lọc và phân loại trên toàn hệ thống. 

---

## 6. Các luồng xử lý tự động & giao tiếp (System Logic)
### 6.1. Job Expire Scheduler (Cronjob/Auto-task)
#### 6.1.1. Thông số kỹ thuật
| Hạng mục | Chi tiết |
| ----- | ----- |
| **Thời điểm chạy** | 00:00 mỗi ngày |
| **Bảng dữ liệu** | `Jobs`  |
| **Điều kiện** | `Deadline` < Ngày hiện tại |
| **Hành động** | Chuyển trạng thái sang `Expired` (Hết hạn) |
#### 6.1.2. Sơ đồ hoạt động
```
┌─────────────────────────────────────────────────────────┐
│                    CRONJOB - 00:00                      │
├─────────────────────────────────────────────────────────┤
│                                                         │
│   1. Quét bảng Jobs                                     │
│                    ▼                                    │
│   2. Lọc: Deadline < Current Date                       │
│      AND Status = 'Published'                           │
│                    ▼                                    │
│   3. Update Status = 'Expired'                          │
│                                                         │
└─────────────────────────────────────────────────────────┘
```
### 6.2. Hệ thống Thông báo (Notification System)
#### 6.2.1. Ma trận thông báo
| Sự kiện | Người nhận | Kênh thông báo |
| ----- | ----- | ----- |
| Có CV mới nộp vào tin tuyển dụng | **NTD** | 🔔 Chuông thông báo (Web - SignalR) |
| CV được xem (`Viewed`) | **NTV** | 📧 Email + 🔔 Chuông thông báo |
| CV được hẹn phỏng vấn (`Interview`) | **NTV** | 📧 Email + 🔔 Chuông thông báo |
| CV bị từ chối (`Rejected`) | **NTV** | 📧 Email + 🔔 Chuông thông báo |
#### 6.2.2. Công nghệ sử dụng
| Kênh | Công nghệ | Ghi chú |
| ----- | ----- | ----- |
| **Chuông thông báo (Web)** | SignalR | Real-time notification |
| **Email** | SMTP/Email Service | Gửi bất đồng bộ |
#### 6.2.3. Luồng thông báo chi tiết
**Khi NTV nộp CV:**

```
NTV nộp CV ──▶ Hệ thống lưu Application ──▶ Trigger Notification ──▶ Push to NTD (SignalR)
```
**Khi NTD cập nhật trạng thái CV:**

```
NTD cập nhật ──▶ Hệ thống lưu Status ──▶ Trigger Notification ──▶ Push to NTV (SignalR)
       │                                                                    │
       └──────────────────────────────────────────────────────────────────▶ Send Email (Async)
```
---

## Phụ lục
### A. Bảng mã trạng thái
#### A.1. Trạng thái CV (Application Status)
| Mã | Tên tiếng Việt | Tên tiếng Anh |
| ----- | ----- | ----- |
| `PENDING`  | Chờ duyệt | Pending |
| `VIEWED`  | Đã xem | Viewed |
| `INTERVIEW`  | Phỏng vấn | Interview |
| `REJECTED`  | Từ chối | Rejected |
#### A.2. Trạng thái Tin tuyển dụng (Job Status)
| Mã | Tên tiếng Việt | Tên tiếng Anh |
| ----- | ----- | ----- |
| `PUBLISHED`  | Đang mở | Published |
| `CLOSED`  | Đã đóng | Closed |
| `EXPIRED`  | Hết hạn | Expired |
#### A.3. Trạng thái Doanh nghiệp (Company Status)
| Mã | Tên tiếng Việt | Tên tiếng Anh |
| ----- | ----- | ----- |
| `PENDING`  | Chờ duyệt | Pending |
| `APPROVED`  | Đã duyệt | Approved |
| `REJECTED`  | Từ chối | Rejected |
| `BLOCKED`  | Bị khóa | Blocked |
### B. Danh sách Business Rules
| Mã | Mô tả | Áp dụng cho |
| ----- | ----- | ----- |
| **BR-C01** | Không trùng lặp ứng tuyển vào cùng 1 tin | Candidate |
| **BR-C02** | Không ứng tuyển tin Expired/Closed | Candidate |
| **BR-E01** | Phải có Company Profile được duyệt mới đăng tin | Employer |
| **BR-S01** | Auto-expire job khi qua Deadline | System |
---

_Tài liệu này được tạo để mô tả chi tiết các nghiệp vụ của hệ thống Web Tuyển dụng. Mọi thay đổi cần được ghi nhận và cập nhật phiên bản._



