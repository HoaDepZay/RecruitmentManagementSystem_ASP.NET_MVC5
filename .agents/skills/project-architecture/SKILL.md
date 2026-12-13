---
name: project-architecture
description: >-
  Quy định về kiến trúc phân trang (Routing & Pages) và luồng nghiệp vụ của hệ thống Recruitment Management. 
  Kích hoạt skill này khi cần tạo trang mới, tìm hiểu cấu trúc hệ thống hoặc khi code các chức năng liên quan đến Auth, Candidate, Employer, Admin.
---

# Kiến Trúc và Sơ Đồ Trang (Site Map) Dự Án Tuyển Dụng

Dự án này là một nền tảng Job Portal, được chia thành 4 phân hệ chính sử dụng ASP.NET Core MVC (có Areas).

## 1. Phân hệ Public & Auth (Vòng ngoài)
- **Controller/Routing:**
  - `HomeController`: Trang chủ.
  - `JobController`: Hiển thị danh sách việc làm (`/Job`), chi tiết việc làm (`/Job/Detail/{id}`), ứng tuyển (`/Job/Apply`).
  - `CompanyController`: Danh sách công ty (`/Company`), chi tiết công ty (`/Company/Detail/{id}`).
  - `AuthController`: Đăng nhập, Đăng ký (ứng viên/NTD), Quên mật khẩu, Reset mật khẩu.

## 2. Phân hệ Candidate (Area: Candidate)
*Dành riêng cho Ứng viên. Yêu cầu đăng nhập với Role Candidate.*
- **Controllers:**
  - `DashboardController`: Tổng quan thông kê của ứng viên.
  - `ProfileController`: Quản lý thông tin cá nhân.
  - `ResumeController`: Quản lý CV (Tạo mới, Upload).
  - (Các chức năng khác: Việc làm đã lưu, Việc làm đã ứng tuyển - có thể nằm trong Dashboard hoặc Controller riêng).

## 3. Phân hệ Employer (Area: Employer)
*Dành riêng cho Nhà tuyển dụng. Yêu cầu đăng nhập với Role Employer.*
- **Controllers:**
  - `DashboardController`: Tổng quan của NTD.
  - `CompanyProfileController`: Cập nhật thông tin công ty của NTD.
  - `JobController`: Đăng tin tuyển dụng mới, quản lý các tin đã đăng.
  - `ApplicationController`: Quản lý hồ sơ ứng viên đã nộp vào các tin tuyển dụng, thay đổi trạng thái hồ sơ (Chờ duyệt, Phỏng vấn, Loại, Chấp nhận).

## 4. Phân hệ Admin (Area: Admin)
*Dành riêng cho Quản trị viên hệ thống.*
- **Controllers:**
  - `DashboardController`: Thống kê toàn sàn.
  - `EmployerRequestController`: Phê duyệt yêu cầu đăng ký của Nhà tuyển dụng (xác minh công ty).
  - `JobApprovalController`: Duyệt tin tuyển dụng trước khi hiển thị ra Public (nếu có yêu cầu).
  - `UserManageController`: Quản lý tài khoản (Ban/Unban).

---

## 🛑 Nguyên Tắc Lập Trình (Rules)
1. **Tuân thủ đúng Area:** Không đặt Controller/View của Employer sang Area Candidate và ngược lại.
2. **Layout riêng biệt:** 
   - Public dùng `_Layout.cshtml`.
   - Admin dùng `_AdminLayout.cshtml`.
   - Employer dùng `_EmployerLayout.cshtml`.
   - Candidate dùng `_CandidateLayout.cshtml`.
3. Khi người dùng yêu cầu làm chức năng nào, hãy check kỹ nó thuộc Controller và Area nào trong kiến trúc này trước khi code.
