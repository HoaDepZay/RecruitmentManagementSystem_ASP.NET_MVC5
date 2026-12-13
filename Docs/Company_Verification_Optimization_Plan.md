# Kế hoạch tối ưu & rút ngắn quy trình Kiểm duyệt Doanh nghiệp

## Mục tiêu
Hiện tại trong phân hệ Admin (`/Admin/EmployerRequest`), mỗi khi duyệt một doanh nghiệp mới, Quản trị viên phải mở tab trình duyệt ngoài để tra cứu Mã số thuế (MST), đóng/mở nhiều lần giữa bảng danh sách và Modal chi tiết, tự kiểm tra bằng mắt xem email/giấy phép có đáng tin hay không, và phải duyệt thủ công từng dòng một.

Kế hoạch này mô tả chi tiết **5 cơ chế** giúp rút ngắn thời gian kiểm duyệt từ vài phút/hồ sơ xuống còn **vài giây/hồ sơ** nhưng vẫn đảm bảo chặt chẽ pháp lý.

---

## 1. Kiến trúc luồng kiểm duyệt tối ưu (Tổng quan)

```mermaid
flowchart LR
    A["NTD Đăng ký (/Auth/Register)"] -->|"Nhập MST -> Auto-fill từ VietQR API"| B["Chặn trùng MST APPROVED/BLOCKED"]
    B --> C["Lưu Company (PENDING)"]
    C --> D["Pre-screening tự động gắn cờ Rủi ro"]
    D --> E["Admin mở /Admin/EmployerRequest"]
    E -->|"Cách 1: Duyệt hàng loạt nhóm Tin cậy cao"| F["BulkApprove -> APPROVED + Email"]
    E -->|"Cách 2: Mở Modal Chi tiết"| G["Xem Preview GPKD + Đối chiếu VietQR MST"]
    G -->|"1-Click ngay trong Modal"| F
    G -->|"Nếu sai lệch / giả mạo"| H["Reject + Lý do -> REJECTED + Email"]
```

---

## 2. Mô tả chi tiết cách thức hoạt động từng giải pháp

### Giải pháp 1: Tích hợp API Tra cứu Mã số thuế Doanh nghiệp (VietQR Business API)
**Cách thức hoạt động:**
1. Tạo service `ITaxCodeLookupService` / `VietQrTaxCodeService` trong `RMS.BLL` sử dụng `HttpClient` (timeout 5 giây) gọi endpoint công khai miễn phí:
   `GET https://api.vietqr.io/v2/business/{taxCode}`
2. Khi API trả về `code == "00"` và có `data`: trích xuất `data.name` (tên pháp nhân trên ĐKKD), `data.shortName`, `data.address` (địa chỉ trụ sở chính thức).
3. **Ở phía Admin (`/Admin/EmployerRequest`):**
   - Bổ sung action `GET /Admin/EmployerRequest/VerifyTaxCode?taxCode=...&companyName=...`.
   - Khi Admin mở Modal chi tiết (hoặc bấm **"Tra cứu MST"**), frontend gọi endpoint này và đối chiếu `data.name` với `CompanyName` do doanh nghiệp khai báo (chuẩn hóa bỏ dấu/chữ hoa/thường để so khớp).
   - Hiển thị ngay thẻ kết quả 3 trạng thái:
     - **Xanh (Khớp ĐKKD):** Tên pháp nhân trên VietQR trùng khớp với tên khai báo, hiển thị kèm địa chỉ ĐKKD.
     - **Vàng (Cảnh báo lệch tên):** MST có thật nhưng tên công ty khai báo khác với tên ĐKKD chính thức → Admin kiểm tra thêm GPKD.
     - **Đỏ (Không tìm thấy MST):** MST không tồn tại hoặc sai định dạng → Có thể từ chối nhanh ngay.
4. **Ở phía Nhà tuyển dụng (`/Auth/Register`):**
   - Thêm nút **"Lấy thông tin từ MST"** bên cạnh ô nhập `taxCode` gọi `GET /Auth/LookupTaxCode?taxCode=...`.
   - Tự động điền sẵn `companyName` và `address` chuẩn từ dữ liệu ĐKKD → hạn chế lỗi gõ sai chính tả ngay từ đầu.

> [!NOTE]
> Vì API VietQR có thể bị chậm hoặc rate-limit tạm thời, `VietQrTaxCodeService` luôn bọc `try/catch` với timeout ngắn (5s) và trả trạng thái `API_UNAVAILABLE` nếu lỗi mạng — tuyệt đối không làm treo trang Admin hay chặn luồng đăng ký khi API ngoài bảo trì.

---

### Giải pháp 2: Gắn cờ Độ tin cậy Tự động (Pre-screening Risk Badge)
**Cách thức hoạt động:**
Ngay khi tải danh sách ở `EmployerRequestController.Index`, backend tính điểm tin cậy cho từng hồ sơ `PENDING` dựa trên 4 tiêu chí có sẵn trong DB (không cần gọi API ngoài gây chậm trang):
1. **Email đã xác thực OTP (`IsEmailVerified == true`)**: `+1` điểm.
2. **Email doanh nghiệp khớp domain Website** (ví dụ `hr@fptsoftware.vn` và `https://fptsoftware.com`): `+2` điểm; nếu dùng email miễn phí (`gmail.com`, `yahoo.com`, `outlook.com`): `0` điểm (gắn ghi chú *"Email cá nhân"*).
3. **Giấy phép kinh doanh hợp lệ** (`BusinessLicenseUrl` khác rỗng và khác giá trị mặc định `/uploads/licenses/pending.pdf`): `+1` điểm.
4. **Không trùng MST** với bất kỳ công ty nào khác đang ở trạng thái `BLOCKED` hoặc `REJECTED`: nếu trùng sẽ lập tức gắn cờ đỏ **Rủi ro cao**.

Từ tổng điểm, mỗi dòng trong bảng `Chờ duyệt` hiển thị 1 badge trực quan:
- **Tin cậy cao (Xanh):** Đủ OTP + có GPKD + email domain khớp website → Admin có thể ưu tiên duyệt nhanh.
- **Cần xem kỹ (Vàng):** Thiếu GPKD hoặc dùng email cá nhân.
- **Cảnh báo (Đỏ):** Chưa verify OTP hoặc trùng MST từng bị khóa/từ chối.

---

### Giải pháp 3: Preview Giấy phép & Duyệt / Từ chối 1-Click ngay trong Modal Chi tiết
**Cách thức hoạt động:**
Hiện tại `EmployerRequestController.Detail` đã trả về `BusinessLicenseUrl`, nhưng `AdminEmployerModals` chưa hiển thị ra giao diện và chưa có nút xử lý ngay trong modal.
1. Chuẩn hóa `BusinessLicenseUrl` qua `MediaUrlHelper.Resolve(...)` khi trả JSON ở `Detail(id)`.
2. Trong Modal Chi tiết ([AdminEmployerModals/Default.cshtml](file:///d:/RecruitmentManagementSystem/RMS.Web/Views/Shared/Components/AdminEmployerModals/Default.cshtml)):
   - Thêm khối **Giấy phép kinh doanh (ĐKKD)**: nếu là ảnh (`.png/.jpg/.jpeg/.webp`) hiển thị thumbnail xem trước + link mở tab mới; nếu là `.pdf` hiển thị nút mở xem trực tiếp.
   - Thêm khối **Đối chiếu MST (VietQR)** tự động nạp khi mở modal.
   - Khi hồ sơ đang `PENDING`, hiển thị trực tiếp 2 nút **Phê duyệt ngay** và **Từ chối** ở footer Modal (bấm Từ chối sẽ đóng Modal Chi tiết và mở thẳng Modal nhập lý do từ chối cho đúng `companyId` đó).

---

### Giải pháp 4: Duyệt hàng loạt (Bulk Approve)
**Cách thức hoạt động:**
1. Thêm cột checkbox đầu bảng ở tab `PENDING` (kèm nút "Chọn tất cả" trên header bảng và nút "Chọn nhanh hồ sơ Tin cậy cao").
2. Khi tick chọn $\ge 1$ dòng, hiển thị thanh thao tác nổi: **`Duyệt X hồ sơ đã chọn`**.
3. Gửi danh sách `List<int> ids` qua `POST /Admin/EmployerRequest/BulkApprove` (kèm `@Html.AntiForgeryToken()`):
   - Backend cập nhật đồng loạt `Companies.Status = "APPROVED"`, kích hoạt `User.Status = "ACTIVE"`, và gửi email thông báo cho từng doanh nghiệp.

---

### Giải pháp 5: Chặn trùng Mã số thuế ngay lúc Đăng ký (`AuthService.RegisterAsync`)
**Cách thức hoạt động:**
Khi người dùng đăng ký với `Role = "EMPLOYER"` và nhập `TaxCode`:
- Chuẩn hóa `TaxCode` (`Trim()`).
- Kiểm tra trong bảng `Companies` (`!IsDeleted`):
  - Nếu đã có công ty `APPROVED` dùng MST này → Báo lỗi: *"Mã số thuế này đã được đăng ký trên hệ thống. Vui lòng liên hệ quản trị viên doanh nghiệp của bạn để được mời vào công ty."*
  - Nếu có công ty `BLOCKED` dùng MST này → Chặn đăng ký ngay lập tức, tránh tạo tài khoản rác lọt vào hàng đợi kiểm duyệt của Admin.

---

## 3. Các file dự kiến thay đổi (Proposed Changes)

### Tầng BLL (`RMS.BLL`)
- `[NEW]` `Services/ITaxCodeLookupService.cs` & `Services/VietQrTaxCodeService.cs`: Gọi VietQR Business API (`https://api.vietqr.io/v2/business/{taxCode}`) với `HttpClient`, timeout 5s, và logic chuẩn hóa/so khớp tên doanh nghiệp.
- `[MODIFY]` `Services/AuthService.cs`: Bổ sung kiểm tra trùng `TaxCode` khi đăng ký `EMPLOYER`.

### Tầng Web (`RMS.Web`)
- `[MODIFY]` `Program.cs`: Đăng ký `AddHttpClient<ITaxCodeLookupService, VietQrTaxCodeService>()`.
- `[MODIFY]` `Areas/Admin/Models/AdminModerationViewModels.cs`: Thêm thuộc tính `RiskLevel` (`HIGH_TRUST`, `MEDIUM`, `WARNING`), `RiskNotes` vào `EmployerRequestItemDto`.
- `[MODIFY]` `Areas/Admin/Controllers/EmployerRequestController.cs`:
  - Tính `RiskLevel` / `RiskNotes` trong `Index`.
  - Resolve `BusinessLicenseUrl` trong `Detail(id)`.
  - Thêm `GET VerifyTaxCode(string taxCode, string companyName)` và `POST BulkApprove(List<int> ids)`.
- `[MODIFY]` `Areas/Admin/Views/EmployerRequest/Index.cshtml`: Thêm checkbox chọn nhiều, nút Bulk Approve và cột/badge Pre-screening.
- `[MODIFY]` `Views/Shared/Components/AdminEmployerModals/Default.cshtml`: Thêm khối đối chiếu MST VietQR, preview GPKD và nút Duyệt/Từ chối ngay trong Modal Chi tiết.
- `[MODIFY]` `Controllers/AuthController.cs` & `Views/Auth/Register.cshtml`: Thêm `GET LookupTaxCode` và nút auto-fill Tên/Địa chỉ công ty từ MST.

---

## 4. Câu hỏi cần bạn chốt trước khi triển khai (Open Questions)

> [!IMPORTANT]
> 1. Bạn muốn triển khai **toàn bộ cả 5 giải pháp** trên, hay ưu tiên làm trước **Giải pháp 1 + 2 + 3** (Check MST VietQR + Pre-screening Badge + Preview GPKD & Duyệt trong Modal)?
> 2. Ở Giải pháp 5 (Chặn trùng MST khi đăng ký): nếu một doanh nghiệp từng bị **từ chối (`REJECTED`)** trước đó, bạn muốn cho phép họ đăng ký lại bằng MST đó (để Admin duyệt lại) hay chặn luôn bắt liên hệ Admin?

---

## 5. Kế hoạch kiểm thử (Verification Plan)

### Automated / Build Checks
- Chạy `dotnet build RMS.Web\RMS.Web.csproj --no-restore`: phải đạt `0 Warning(s), 0 Error(s)`.
- Kiểm tra endpoint `GET /Admin/EmployerRequest/VerifyTaxCode?taxCode=0102100740` (MST của FPT Software) trả về JSON khớp tên từ VietQR API.

### Manual Verification
1. Mở `/Auth/Register?role=Employer`, nhập MST `0102100740` → bấm tự động điền → kiểm tra Tên công ty & Địa chỉ tự điền đúng.
2. Đăng nhập `/Admin/EmployerRequest` → kiểm tra badge Pre-screening (`Tin cậy cao` / `Cần xem kỹ` / `Cảnh báo`).
3. Bấm xem chi tiết 1 công ty → kiểm tra hiển thị đối chiếu MST VietQR, xem được file Giấy phép kinh doanh, và bấm **Phê duyệt ngay** trong modal.
4. Tick chọn 2 công ty `PENDING` → bấm **Duyệt hàng loạt** → xác nhận cả 2 chuyển sang `APPROVED`.
