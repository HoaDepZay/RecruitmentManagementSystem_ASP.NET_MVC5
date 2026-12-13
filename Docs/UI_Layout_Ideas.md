# Ý Tưởng Triển Khai Giao Diện (UI Architecture)

## 1. Cổng Public & Người tìm việc (B2C Portal)
Đây là "bộ mặt" của website, nơi bất kỳ ai (dù chưa đăng nhập) cũng có thể truy cập. Bố cục tập trung vào thanh tìm kiếm lớn và thương hiệu nhà tuyển dụng.
- **Bố cục chung (Layout):** Header có thanh menu điều hướng cơ bản (Việc làm, Công ty, Tạo CV, Đăng nhập/Đăng ký). Footer chứa thông tin liên hệ và liên kết mxh.
- **Trang chủ (Home):**
  - Hero Section: Ô tìm kiếm to, nổi bật ngay giữa màn hình (Tìm theo từ khóa, địa điểm).
  - Section 1: Carousel/Grid hiển thị "Việc làm HOT" (có hiệu ứng nổi bật).
  - Section 2: Danh sách "Top Công ty hàng đầu" (Hiển thị Logo to).
- **Trang Danh sách Việc làm:**
  - Cột trái (20%): Thanh bộ lọc (Filter) cố định - Lọc theo lương, kinh nghiệm, loại hình (Dùng AJAX để click lọc không load trang).
  - Cột phải (80%): Hiển thị Job Cards (Mỗi thẻ gồm: Tiêu đề, Tên công ty, Mức lương, Địa điểm, Tag kỹ năng).
- **Trang Chi tiết Việc làm:** Chia 2 phần. Phần chính chứa mô tả, yêu cầu. Phần sidebar bên phải chứa nút "Ứng tuyển ngay" (Sticky trượt theo màn hình) và tóm tắt thông tin công ty.
- **Trang Cá nhân Ứng viên (Chỉ khi đăng nhập):**
  - Tab 1: Quản lý Hồ sơ/CV (Nơi upload file PDF hoặc form điền kỹ năng).
  - Tab 2: Việc làm đã ứng tuyển (Hiển thị timeline trạng thái CV: Đã nộp -> Đã xem -> Hẹn phỏng vấn).
  - Tab 3: Việc làm đã lưu.

## 2. Cổng Nhà Tuyển Dụng (Employer Dashboard)
Khi User có Role là Nhà tuyển dụng đăng nhập, hệ thống sẽ điều hướng họ vào một khu vực hoàn toàn khác. Bố cục lúc này không phải là trang web đọc tin tức nữa, mà là một Trang quản trị (Dashboard).
- **Bố cục chung (Layout):** Sử dụng Sidebar bên trái (Menu dọc) và Topbar (chứa chuông thông báo SignalR).
- **Màn hình Tổng quan (Dashboard):** Hiển thị các Widget/Biểu đồ số liệu: Số tin đang mở, Tổng số CV tiếp nhận, Tỷ lệ duyệt CV trong tháng.
- **Màn hình Quản lý Tin tuyển dụng:**
  - Sử dụng Data Grid (Bảng dữ liệu) liệt kê các tin.
  - Mỗi dòng có các nút thao tác (Action): Xem trước (Preview giao diện Public), Chỉnh sửa, Tắt/Mở tin, Xem danh sách ứng viên của tin đó.
- **Màn hình Quản lý Ứng viên (ATS thu nhỏ):**
  - Thay vì dùng bảng nhàm chán, bạn có thể thiết kế theo dạng Kanban Board (giống Trello).
  - Các cột trạng thái: CV Mới | Đang đánh giá | Phỏng vấn | Từ chối.
  - NTD có thể kéo thả CV giữa các cột, hoặc bấm vào CV để xem chi tiết thông tin ứng viên ngay trên Modal (Popup) mà không chuyển trang.
- **Màn hình Hồ sơ Công ty:** Nơi cập nhật Logo, Banner, Giới thiệu công ty để hiển thị ra ngoài Cổng Public.

## 3. Cổng Quản trị Viên (Admin Dashboard)
Tương tự Nhà tuyển dụng, Admin dùng bố cục Sidebar Dashboard nhưng với các menu quyền lực hơn để kiểm soát toàn bộ hệ sinh thái.
- **Quản lý Hệ thống (Tổng quan):** Biểu đồ doanh thu (nếu có tính phí), Biểu đồ lượng người dùng mới, Số lượng tin đăng mỗi ngày.
- **Phân hệ Kiểm duyệt:**
  - Duyệt Doanh nghiệp: Danh sách các công ty mới đăng ký chờ xác thực (Kèm ảnh chụp Giấy phép kinh doanh). Nút Action: Phê duyệt hoặc Từ chối.
  - Duyệt/Quản lý Việc làm: Xem toàn bộ tin tuyển dụng trên hệ thống. Admin có nút "Khóa tin" nếu phát hiện lừa đảo hoặc vi phạm từ ngữ.
- **Quản lý Người dùng (Users):** Bảng danh sách toàn bộ NTD và Ứng viên. Chức năng Reset mật khẩu, Khóa tài khoản (Ban/Block).
- **Cài đặt Danh mục (Master Data):** Nơi Admin thêm/sửa/xóa các danh mục dùng chung (Ví dụ: Thêm danh mục ngành nghề "Trí tuệ nhân tạo", thêm các tỉnh thành mới).

## Áp dụng kỹ thuật vào ASP.NET MVC / ASP.NET Core
Để quản lý 3 giao diện hoàn toàn khác biệt này một cách gọn gàng trong 1 dự án (Monolith), sử dụng tính năng **Areas** của ASP.NET Core MVC:
- **Thư mục Controllers & Views gốc:** Dành trọn cho Cổng Public & Ứng viên, sử dụng chung file `_Layout.cshtml` (Header/Footer truyền thống).
- **Tạo Area Employer:** Có thư mục Controllers và Views riêng, sử dụng `_EmployerLayout.cshtml` (Sidebar + Topbar).
- **Tạo Area Admin:** Có thư mục Controllers và Views riêng, sử dụng `_AdminLayout.cshtml` (Sidebar nhiều chức năng hơn).
