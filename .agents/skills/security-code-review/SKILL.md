---
name: security-code-review
description: >-
  Quy trình Security Code Review chuyên sâu cho từng nhóm nghiệp vụ trong dự án RecruitmentManagementSystem
  (ASP.NET Core MVC, PBAC, SignalR, MinIO, AI Chatbot, Trust & Safety, Form Validation & Rate Limit). Kích hoạt skill này
  khi người dùng yêu cầu kiểm tra lỗ hổng bảo mật, Security Code Review / Security Audit một module/nghiệp vụ, hoặc gia cố an toàn hệ thống trước khi hoàn thiện tính năng.
---

# Skill: Security Code Review theo Nhóm Nghiệp vụ (RecruitmentManagementSystem)

Khi được yêu cầu **Security Code Review** (hoặc audit/recheck bảo mật) cho một nhóm nghiệp vụ (Admin, Staff/PBAC, Candidate, Employer, Trust & Safety, Subscription/Curation, AI Assistant, Upload/MinIO...), AI Agent phải đọc trực tiếp mã nguồn thực tế của module đó và kiểm tra đầy đủ theo quy trình dưới đây. **Tuyệt đối không suy đoán hay báo lỗi từ trí nhớ nếu chưa đọc file.**

---

## 1. Quy trình 4 bước thực hiện

1. **Khoanh vùng phạm vi (Scope Mapping)**
   - Liệt kê toàn bộ **Entry Points** của nghiệp vụ: Controllers (HTTP GET/POST), SignalR Hubs, API/JSON endpoints, ViewComponents, Services (BLL), Entities/DTOs, và Views/JS (nơi render dữ liệu hoặc gọi `fetch`).
2. **Đọc & Rà soát theo Checklist 8 Lớp Bảo mật** (Mục 2 bên dưới).
3. **Phân loại & Đánh giá tác động**
   - Gắn mức độ cho từng phát hiện: `CRITICAL` / `HIGH` / `MEDIUM` / `LOW`.
   - Với mỗi lỗ hổng, bắt buộc giải thích **cả 2 góc nhìn**:
     - **Ý nghĩa nghiệp vụ**: Kẻ xấu/người dùng sai quyền có thể làm gì, ảnh hưởng gì tới vận hành/tài chính/dữ liệu công ty?
     - **Vị trí & Kỹ thuật**: Đường dẫn file, tên hàm/dòng code cụ thể và nguyên nhân kỹ thuật.
4. **Đề xuất & Triển khai khắc phục (nếu được yêu cầu)**
   - Sắp xếp theo thứ tự ưu tiên xử lý (Ưu tiên 1 → 2 → 3).
   - Khi sửa xong phải `dotnet build` và kiểm tra lại luồng chạy thực tế.

---

## 2. Checklist 8 Lớp Bảo mật Chuyên sâu

### Lớp 1: Xác thực & Trạng thái Tài khoản (Auth & Active Session)
- Kiểm tra `[Authorize(Roles = "...")]` và `[Area("...")]` trên toàn bộ Controller và SignalR Hub.
- Với các thao tác nhạy cảm (chat AI, duyệt hồ sơ, phân quyền, thanh toán/subscription), kiểm tra lại trực tiếp trạng thái tài khoản trong DB (`!u.IsDeleted && u.Status == "ACTIVE"`) để chặn trường hợp tài khoản vừa bị Admin khóa nhưng cookie đăng nhập vẫn còn hạn.

### Lớp 2: Phân quyền PBAC, Chống Leo thang Đặc quyền & Ủy quyền (Authorization)
- Các action trong Area Admin đã gắn đúng `[RequirePermission("...")]` chưa?
- **Chống tự duyệt / vượt quyền**:
  - Nhân viên gửi yêu cầu xin quyền (`PermissionRequest`) không được tự duyệt phiếu của chính mình nếu không có quyền `STAFF.PERMISSION_MANAGE`.
  - Khi ủy quyền (`Delegation`): kiểm tra người ủy quyền có quyền `CanDelegate = true`, người nhận không được ủy quyền bắc cầu (`CanDelegate = false`), và thu hồi dây chuyền (`CascadeRevoke`) khi nguồn bị thu hồi.
  - Tài khoản Employer/Candidate tuyệt đối không thể truy cập route Admin hoặc được mời làm Staff nội bộ.

### Lớp 3: Cô lập Dữ liệu & Chống IDOR (Insecure Direct Object Reference)
- Mọi endpoint nhận `id`, `jobId`, `companyId`, `applicationId`, `conversationId`, `requestId` phải kiểm tra quyền sở hữu ở tầng Server:
  - **Employer**: chỉ xem/sửa/xóa Job, Application, Member, Subscription thuộc `CompanyId` của mình.
  - **Candidate**: chỉ xem/sửa Resume, SavedJob, Application, InterviewInvitation thuộc `CandidateId` của mình.
  - **Admin Staff**: chỉ đọc/ẩn `AiConversation` của chính `userId` mình; chỉ `STAFF.PERMISSION_MANAGE` hoặc chính người gửi mới xem được `PermissionRequest/Detail`.

### Lớp 4: Bảo vệ Bí mật, API Key & Dữ liệu Cá nhân (Secrets & PII)
- Không hardcode mật khẩu, token, API Key, connection string trong code, `Docs/`, hoặc `handover/`.
- API Key lưu trong DB (như `Ai_Settings.ApiKey`) phải được mã hóa bằng `IDataProtectionProvider` trước khi lưu và không trả raw key ra View/DTO/AuditLog.
- Khi gọi API bên thứ 3 (Google Gemini, MinIO...), truyền key qua HTTP Header (VD: `x-goog-api-key`) thay vì query string `?key=` để tránh lộ trong proxy/server log.
- Áp dụng **Data Minimization**: không trả thừa trường nhạy cảm (`PasswordHash`, CCCD, token, email nội bộ không cần thiết) ra JSON response hoặc gửi sang AI bên thứ 3.

### Lớp 5: Chống Race Condition (TOCTOU) & Lạm dụng Tài nguyên (Quota / Rate Limit)
- Các nghiệp vụ có hạn mức (AI Token/Message Quota, RPM, Boost tin tuyển dụng, gửi Report Trust & Safety, Apply Job) phải kiểm tra nguyên tử hoặc dùng khóa tuần tự (như `SemaphoreSlim` theo `userId` / DB transaction) để tránh spam request song song vượt hạn mức.
- Giới hạn độ dài chuỗi đầu vào (`[MaxLength]`) cho prompt, lý do, mô tả để tránh DoS bộ nhớ, phình DB hoặc đốt token.

### Lớp 6: An toàn Upload File & Lưu trữ (MinIO / Local)
- Kiểm tra phần mở rộng hợp lệ (allowlist `.pdf`, `.jpg`, `.png`, `.webp`...), giới hạn dung lượng (VD: tối đa 5MB/ảnh), không tin tên file gốc từ client (đổi sang tên ngẫu nhiên GUID).
- Không để lộ thông tin đăng nhập MinIO xuống frontend; việc upload/xóa phải đi qua service backend có kiểm tra quyền.

### Lớp 7: Chống XSS, CSRF & Injection (SQL / Path / Markdown)
- Mọi HTTP `POST`/`PUT`/`DELETE` làm thay đổi dữ liệu phải có `[ValidateAntiForgeryToken]` (kể cả gọi qua `fetch` JS với header `RequestVerificationToken`).
- **Chống XSS**: Không dùng `@Html.Raw(...)` cho dữ liệu người dùng nhập; mọi hàm render Markdown/HTML phía client (`renderMarkdown`, `renderQuickMd`) bắt buộc phải `escapeHtml` trước khi format và không tự ý sinh thẻ `<a href="javascript:...">`.
- **Chống Injection**: Truy vấn DB dùng EF Core LINQ tham số hóa; whitelist các tham số động (tên Model AI, mã quyền CSV, tên cột sort, tên section) trước khi ghép URL, đường dẫn file hoặc câu lệnh.

### Lớp 8: Bảo mật Đặc thù cho AI & Kiểm duyệt Nội dung (Nếu có)
- Công cụ của AI chỉ được **đọc (Read-Only)**, áp dụng giao quyền `Quyền PBAC của User ∩ Quyền AI toàn cục ∩ Quyền User tự bật`.
- Dữ liệu từ người dùng ngoài (tiêu đề tin, tên công ty, nội dung báo cáo) phải được gắn cờ cảnh báo dữ liệu không tin cậy (`untrustedUserContent = true`) để hạn chế **Indirect Prompt Injection**.
- Mọi thay đổi cấu hình nhạy cảm (đổi API Key, tắt/bật module, sửa ngưỡng Trust & Safety, cấp quota) phải ghi vào `Staff_Audit_Logs`.

### Lớp 9: Ràng buộc Form (Client & Server Validation) & Rate Limit theo Action Nghiệp vụ
- **Kiểm kê toàn bộ `<form>` trong nhóm nghiệp vụ**: Liệt kê mọi form (tạo mới, chỉnh sửa, gửi yêu cầu, xét duyệt, báo cáo, ứng tuyển...) và đối chiếu từng trường với quy tắc nghiệp vụ thực tế:
  - **Ràng buộc nhóm Checkbox / Multi-select**: Những form yêu cầu chọn ít nhất 1 mục (VD: form Xin cấp quyền phải tick ít nhất 1 quyền, form chọn Sub-category...) phải chặn submit ngay ở Client (JS/Alpine hiển thị cảnh báo rõ ràng, không cho gửi form rỗng) **và** kiểm tra lại ở Server Controller/Service.
  - **Ràng buộc logic nghiệp vụ giữa các trường**: VD: `SalaryMin <= SalaryMax`, số lượng/số ngày nằm trong khoảng hợp lệ (`1..365`), `Deadline` không nằm trong quá khứ khi tạo tin mới, không chấp nhận chuỗi chỉ toàn khoảng trắng (`string.IsNullOrWhiteSpace`).
  - **Nguyên tắc kiểm tra 2 lớp**: Client validation giúp trải nghiệm mượt (UX), Server validation (`DataAnnotations` + kiểm tra trong BLL Service) là lớp chốt chặn bắt buộc để chống bypass qua DevTools/Postman.
- **Rate Limit cho từng Action nhạy cảm trong nghiệp vụ**:
  - Rà soát mọi action dễ bị spam, brute-force hoặc gây tốn tài nguyên: đăng nhập, quên mật khẩu, gửi email mời nhân viên, gửi yêu cầu xin quyền, gửi báo cáo vi phạm, ứng tuyển hàng loạt, xuất CSV/PDF, gọi AI/MinIO.
  - Xác định ngưỡng giới hạn phù hợp theo `UserId` hoặc `IP` (VD: tối đa N lượt/phút hoặc cooldown giữa 2 lần gửi liên tiếp), trả thông báo lỗi rõ ràng khi vượt ngưỡng.

---

## 3. Cấu trúc Báo cáo Đầu ra Chuẩn

Khi trả lời kết quả Security Code Review cho người dùng, trình bày gọn rõ theo 4 phần:
1. **A. Các lớp bảo mật đã làm tốt** (nêu rõ file/cơ chế đã kiểm chứng đang hoạt động đúng).
2. **B. Kiểm kê Form & Rate Limit của nghiệp vụ** (liệt kê các form/action đã kiểm tra, trường nào thiếu ràng buộc Client/Server hoặc action nào chưa có Rate Limit).
3. **C. Các lỗ hổng & rủi ro phát hiện được** (mỗi mục gồm: `[Mức độ]`, `Giải thích theo nghiệp vụ`, `Vị trí trong code`, `Cách khắc phục`).
4. **D. Lộ trình ưu tiên xử lý** (bảng tóm tắt Ưu tiên 1 / 2 / 3 và hỏi người dùng có muốn triển khai vá ngay không).
