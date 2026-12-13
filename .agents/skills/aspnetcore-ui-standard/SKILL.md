---
name: aspnetcore-ui-standard
description: >-
  Chuẩn mực thiết kế UI cho dự án ASP.NET Core MVC (Sử dụng ViewComponents, TagHelpers, Tailwind, HTMX).
  Hãy kích hoạt skill này khi bạn được yêu cầu xây dựng giao diện, module hoặc views cho dự án.
---

# Chuẩn Mực Code Giao Diện ASP.NET Core MVC

Khi xây dựng giao diện cho dự án này, AI Agent phải tuân thủ nghiêm ngặt các quy định sau để đảm bảo Clean Code và tối ưu hóa hiệu năng.

## 1. Tổ Chức Module & Routing
- Mỗi Module lớn (Jobs, Companies, Profile...) phải có thư mục Views riêng.
- Nếu thuộc Cổng Nhà tuyển dụng, bắt buộc code phải nằm trong Areas/Employer/Views.
- Nếu thuộc Cổng Quản trị viên, bắt buộc code phải nằm trong Areas/Admin/Views.
- Sử dụng thuộc tính [Route] hoặc khai báo trong Program.cs rõ ràng, không code hardcode link mà hãy dùng sp-action và sp-controller.

## 2. DRY Principle (Không lặp lại Code) - BẮT BUỘC DÙNG VIEW COMPONENT
- TUYỆT ĐỐI KHÔNG copy paste một đoạn HTML (như Card Việc Làm, Sidebar, Header, Filter Form) từ trang này sang trang khác.
- TUYỆT ĐỐI KHÔNG dùng Html.Partial hoặc Html.RenderPartial.
- **PHẢI SỬ DỤNG ViewComponents** cho các thành phần tái sử dụng.
  - Ví dụ: Thay vì viết code vẽ Job Card lặp lại, hãy tạo ViewComponents/JobCardViewComponent.cs và View Views/Shared/Components/JobCard/Default.cshtml.
  - Gọi nó ở ngoài View bằng cú pháp TagHelper: <vc:job-card job="item"></vc:job-card>

## 3. Tag Helpers (Sạch bóng C# trong HTML)
- Hạn chế tối đa dùng cú pháp @Html.TextBoxFor hoặc @Html.DropDownListFor.
- Thay vào đó, hãy dùng TagHelpers gốc của ASP.NET Core:
  - <input asp-for="Email" class="p-2 border" />
  - <span asp-validation-for="Email" class="text-red-500"></span>
  - <form asp-controller="Auth" asp-action="Login" method="post">

## 4. Công Nghệ Frontend Quy Định
- **CSS Framework:** Bắt buộc dùng **Tailwind CSS**. Không viết CSS chay (inline style) trừ khi cực kỳ cần thiết.
- **Tương tác (Interactivity):** Không dùng jQuery để DOM Manipulation (trừ thư viện jquery.validate). Sử dụng **HTMX** (cho các AJAX Request, Load partial) hoặc **Alpine.js** (cho Modal, Dropdown, Toggle).
- **Icons:** Sử dụng SVG hoặc thư viện Icon tương thích với Tailwind (như Heroicons).

## 5. Client-Side Validation
- Bắt buộc các Form thu thập dữ liệu (Login, Register, Post Job, Upload CV) phải có <partial name="_ValidationScriptsPartial" /> ở cuối View.
- Bắt buộc sử dụng Data Annotations trong class DTO/ViewModel ([Required], [StringLength]) để cơ chế unobtrusive tự động bắt lỗi ngay trên trình duyệt mà không cần F5.

## 6. Clean Code Layouts
- Giữ file _Layout.cshtml cực kỳ sạch sẽ. Khung sườn chỉ nên chứa cấu trúc <html>, <head>, <header>, <footer>, và @RenderBody().
- Các file script (@RenderSection("Scripts", required: false)) luôn đặt ở cuối thẻ <body>.
