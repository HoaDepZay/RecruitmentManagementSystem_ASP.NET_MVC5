# HỒ SƠ KIẾN TRÚC & TRIỂN KHAI DỰ ÁN

## 1. Tổng quan Công nghệ (Technology Stack)

Dự án được xây dựng theo kiến trúc **Monolith (Nguyên khối)** trên nền tảng .NET Framework, áp dụng mô hình N-Tier để tách biệt các tầng xử lý nghiệp vụ, đảm bảo khả năng bảo trì và mở rộng trong tương lai.

**Backend & Kiến trúc lõi:**

- **Framework:** ASP.NET MVC 5 (.NET Framework 4.x).
- **Ngôn ngữ:** C#.
- **Dependency Injection (DI):** Ninject (hoặc Autofac) để quản lý vòng đời các object, tuân thủ nguyên lý Inversion of Control (IoC).

**Quản trị Dữ liệu (Database):**

- **Hệ quản trị CSDL:** SQL Server. Tận dụng sức mạnh của T-SQL, Store Procedures và Triggers.
- **ORM:** Entity Framework 6 (EF6) - Tích hợp Repository Pattern và Unit of Work.

**Frontend & Giao diện (UI/UX):**

- **View Engine & Công cụ sinh mã:** **Razor (`.cshtml`)** kết hợp **HTML Helpers**. Sử dụng để tự động sinh mã HTML, Data Binding và Validation mà không cần viết HTML thuần rườm rà.
- **CSS Framework (Giao diện chuẩn):** **Bootstrap** (tiện dụng, có sẵn bộ UI chuẩn) hoặc **Tailwind CSS** (hiện đại, dễ custom linh hoạt).
- **UI Components nâng cao (Nếu cần):** Có thể tích hợp Telerik UI, DevExpress hoặc Syncfusion cho các tính năng cực kỳ phức tạp (Data Grid đa năng, Lịch, Biểu đồ).
- **Tương tác bất đồng bộ:** **AJAX** (thông qua jQuery) kết hợp với Partial Views để xử lý luồng sự kiện (CRUD) không tải lại trang.
- **Real-time (Thời gian thực):** **ASP.NET SignalR 2** (qua OWIN) cho các tính năng tức thời.

---

## 2. Kiến trúc Dự án (Project Explorer)

Dự án tuân thủ mô hình **N-Tier Architecture**, được chia thành các Class Library (Projects) riêng biệt trong cùng một Solution.

```text
Solution_TenDuAn/
│
├── 1. TenDuAn.Core/                  # [Tầng Lõi] Không phụ thuộc vào bất kỳ tầng nào
│   ├── Entities/                     # Các class đại diện cho table trong SQL Server
│   ├── Enums/                        # Khai báo các hằng số, trạng thái
│   └── Interfaces/                   # Hợp đồng giao tiếp (IUnitOfWork, IRepository...)
│
├── 2. TenDuAn.DAL/                   # [Tầng Data Access] Chịu trách nhiệm tương tác DB
│   ├── AppDbContext.cs               # File cấu hình DbContext của Entity Framework
│   ├── Repositories/                 # Chứa logic truy vấn (VD: ProductRepository)
│   └── UnitOfWork/                   # Gom nhóm các transaction để lưu dữ liệu an toàn
│
├── 3. TenDuAn.BLL/                   # [Tầng Business Logic] Xử lý nghiệp vụ lõi
│   ├── DTOs/                         # Data Transfer Objects (dữ liệu trung chuyển)
│   ├── Services/                     # Chứa logic nghiệp vụ
│   └── Helpers/                      # Các hàm tiện ích dùng chung
│
└── 4. TenDuAn.Web/                   # [Tầng Presentation] Điểm chạm với người dùng
    ├── App_Start/                    # Cấu hình Route, BundleConfig (nén CSS/JS), Ninject
    ├── Controllers/                  # Nhận Request, gọi BLL, trả về View/PartialView
    ├── Hubs/                         # Chứa SignalR Hubs để phát sóng realtime
    ├── Content/                      # Chứa file CSS tùy chỉnh
    ├── Scripts/                      # Chứa file JavaScript, cấu hình AJAX
    └── Views/
        ├── Shared/                   # Layout chính, Header, Footer
        └── [ControllerName]/         # Chứa View đầy đủ và các _PartialView (Ajax)



## 3. Hướng triển khai chính (Implementation Strategy)

### 3.1. Phân tách logic Backend (Thin Controller - Fat Service)
*   **Nghiêm cấm** viết logic nghiệp vụ tính toán phức tạp hoặc gọi trực tiếp `DbContext` bên trong Controller.
*   Controller chỉ làm nhiệm vụ: Nhận Request -> Validate đầu vào -> Gọi hàm từ `TenDuAn.BLL` -> Trả kết quả (View, PartialView, JSON) cho giao diện.

### 3.2. Chiến lược Xây dựng Giao diện (UI Development)
Để đảm bảo giao diện đẹp, code sạch mà không bị sa đà vào viết HTML/CSS thuần:
*   **Khai thác tối đa HTML Helpers:** Sử dụng `@Html.TextBoxFor`, `@Html.DropDownListFor` để tự động map dữ liệu từ Model ra giao diện. Kết hợp với tính năng **Unobtrusive Validation** của MVC để tự động hiển thị lỗi màu đỏ khi người dùng nhập sai form mà không cần viết thêm JavaScript.
*   **Tích hợp CSS Framework chuẩn:** Nhúng trực tiếp các class của CSS Framework (Bootstrap/Tailwind) vào HTML Helpers thông qua thuộc tính `@class`. Ví dụ: `@Html.TextBoxFor(m => m.Name, new { @class = "form-control rounded border-gray-300" })`.
*   **Tái sử dụng cấu trúc:** Gom Header, Footer, Menu vào `_Layout.cshtml`. Các thành phần UI lặp lại nhiều lần (như Card sản phẩm) sẽ được tách thành các Partial Views nhỏ gọn.

### 3.3. Chiến lược Tương tác theo nguyên tắc 80/20
*   **80% Chức năng (CRUD, Phân trang, Lọc tĩnh):** Áp dụng kiến trúc **AJAX + Partial View**. Khi người dùng thao tác, jQuery/AJAX gọi ngầm xuống Controller, nhận về một phần giao diện HTML (Partial View) và thay thế đè lên vùng màn hình cũ, mang lại trải nghiệm mượt mà không chớp trang.
*   **20% Chức năng "Sống" (Real-time):** Chỉ cấu hình **SignalR 2** cho các module bắt buộc phải có tính tức thời như: Chuông thông báo (Notifications), Chat nội bộ, cảnh báo trạng thái dữ liệu thay đổi. Tránh lạm dụng để bảo vệ tài nguyên máy chủ.

### 3.4. Bảo mật và Tối ưu hóa (Security & Performance)
*   **Bảo vệ dữ liệu:** Luôn sử dụng `ViewModels` và `DTOs` để đẩy dữ liệu ra View, không dùng trực tiếp Entity của database để tránh lộ cấu trúc DB và lỗ hổng Over-posting.
*   **Quản lý lỗi tập trung:** Bắt lỗi tại file `Global.asax` (`Application_Error`). Ghi log toàn bộ hệ thống bằng NLog/Serilog và điều hướng mượt mà ra trang báo lỗi thân thiện.
*   **Tối ưu tốc độ tải trang:** Sử dụng `BundleConfig` để gộp (bundle) và nén (minify) hàng loạt file CSS, JS lại thành 1 file duy nhất, giảm số lượng request HTTP từ trình duyệt.
*   **Toàn vẹn Transaction:** Tận dụng `UnitOfWork` để gom nhiều thao tác insert/update vào chung một giao dịch. Chỉ gọi `.SaveChanges()` ở bước cuối cùng (nguyên tắc ACID).
```
