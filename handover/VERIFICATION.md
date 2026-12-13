# Bằng chứng và chất lượng bàn giao

Ngày kiểm tra: 2026-12-05, Asia/Bangkok. Không chỉnh source, cấu hình sản phẩm, tài liệu cũ hoặc Git history; không commit/push. Kết quả áp dụng local workspace, không remote production.

## Nguồn và mức tin cậy

| Nhãn | Nghĩa |
| --- | --- |
| Source | Đọc/quét mã, xác nhận cấu trúc/nhánh; chưa chứng minh request thực tế thành công |
| Git local | Commit/branch/diff checkout, không chứng minh remote đồng bộ |
| Hội thoại | Yêu cầu và báo cáo chat truy cập được; báo cáo agent cũ khác quan sát mới |
| Runtime audit | Lệnh có kết quả trong đợt này: chủ yếu compile và kiểm tra tài liệu |
| Chưa xác minh | Thiếu môi trường/dữ liệu/lịch sử/kiểm thử; không điền bằng suy đoán |

Baseline 442 file: 144 C#, 83 Razor, 6 JS, 4 csproj, 4 SQL, 136 PlantUML, 3 JSON cùng tài liệu/assets. Loại `.git`, `.vs`, `bin`, `obj`, `packages`, `node_modules`; không coi dependency/generated code là source sản phẩm.

Source văn bản baseline được quét cấu trúc/declaration, route/DTO/entity/UI surface và dependency. Luồng Auth/membership/job/application/alert/review/follow/profile/CV/admin/startup được đọc và đối chiếu trọng tâm. Inventory không đồng nghĩa manual line-by-line review hoặc kiểm chứng mọi nhánh/pixel. Binary/ảnh chỉ kiểm kê; chưa render lại 136 sơ đồ hoặc xem lại mọi ảnh chat. Xem `SOURCE_INVENTORY.md`.

## Đã xác minh

- 4 project net8.0 và dependency; DI/routing/auth/Area/service/hosted jobs.
- 119 action overload/28 controller; method/route, signature, auth/CSRF, response kinds trích source. Fully qualified Authorize của auth API đã được kiểm lại.
- 25 entity/annotation, 24 CREATE TABLE gốc, index migration. Số 23 từng nói trong commentary đã sửa thành 24.
- Lỗi tĩnh/mâu thuẫn trong `09_CURRENT_STATUS.md`/`OPEN_QUESTIONS.md` có căn cứ; chưa gọi runtime để khai thác/tái hiện.
- Chat `Rebuild dự án`, ID `01a24024-8862-7332-a369-bc09ff1c86a8`, được đọc các page tới đầu chat, page cuối hết cursor. Một số lượt dài còn item cursor; không tuyên bố đọc mọi tool item/ảnh hoặc lịch sử agent ngoài ứng dụng. Không gửi tin nhắn vào chat đó.
- A–J, runbook, phụ lục, quy trình checkpoint đã tạo; agent cũ không cần còn quota để đọc các file này.

## Build đã chạy

Web csproj và các references, `--no-restore -m:1 -p:UseAppHost=false`, OutputPath audit ngoài repo, SDK 10.0.400/target net8.0: exit 0, **0 Warning, 0 Error**. Chưa build Release/deploy, không thay output chuẩn IDE.

Lần đầu failed 0 Warning/0 Error chưa rõ nguyên nhân. Lần verbose tuần tự thấy compiler-server pipe timeout/access denied nhưng fallback compile đạt. Không gán DLL lock trong lịch sử làm nguyên nhân chắc chắn lần đầu audit. `dotnet --info` có lỗi quyền Service Control Manager tại phần workload, dù SDK/runtime liệt kê và compile đạt.

Không lặp build sau khi đạt vì source không đổi. Không chạy web/seed, query SQL, SMTP, MinIO, Google login hoặc gửi SignalR message trong audit.

## Skill checkpoint

Soạn theo skill-creator; bản nguồn `handover/skills/context-checkpoint/SKILL.md`, bản cài `.agents/skills/context-checkpoint/SKILL.md`, hash giống nhau. Ghi `.agents` được phê duyệt vì sandbox bảo vệ. Catalog sau đó liệt kê skill trong phiên này.

Validator chính thức `quick_validate.py` đã thử bằng Python hệ thống và runtime ứng dụng, đều thiếu PyYAML. Kiểm tra thay thế xác nhận name/description/frontmatter, tên hợp lệ, không scaffold TODO, hash hai bản và links. Không coi validator chính thức đã đạt. Chưa kiểm thử hành vi nhiều lượt trong chat mới; không cài hook/automation.

## Bảo toàn file

Baseline SHA-256 của mọi file có sẵn lưu ngoài repo lúc bắt đầu để phát hiện sửa/xóa ngoài phạm vi. Những diff có sẵn:

```text
Docs/company_member_management_flow.md
RMS.BLL/Services/AuthService.cs
RMS.BLL/Services/CompanyMemberService.cs
RMS.BLL/Services/ICompanyMemberService.cs
RMS.Web/Areas/Employer/Controllers/CompanyProfileController.cs
RMS.Web/Areas/Employer/Controllers/MemberController.cs
RMS.Web/Areas/Employer/Views/CompanyProfile/Index.cshtml
RMS.Web/Areas/Employer/Views/Member/Index.cshtml
RMS.Web/Controllers/AuthController.cs
RMS.Web/Program.cs
RMS.Web/Views/Shared/Components/EmployerMemberModals/Default.cshtml
RMS.Web/Views/Shared/_Layout.cshtml
RMS.Web/Views/Shared/_PortalLayout.cshtml
RMS.Web/appsettings.json
```

Đã có untracked `RMS.Web/Security/` và `.agents/skills/aspnetcore-run-rebuild/`; không tính là file mới bàn giao.

Kết quả kiểm tra kết thúc ghi trong `WORK_LOG.md`: link nội bộ, đủ A–J, số lượng inventory, secret scan không in giá trị, hash baseline, git diff --check. Secret scan so sánh giá trị cấu hình nhạy cảm hiện tại với **file mới**; không chỉnh/công bố secrets file cũ. Không chứng minh phát hiện mọi chuỗi nhạy cảm chưa biết.

## Còn thiếu ngoài kiểm chứng hiện tại

Schema/version DB thật, test environment/E2E, Google Console, SMTP/MinIO connectivity, production deployment/backup/timezone, branch protection và lịch sử agent ngoài ứng dụng. Runbook có lệnh chạy nhưng bootstrap DB sạch chưa tái lập vì schema files chưa đầy đủ. Đây là khoảng trống bàn giao, không phải thao tác đã làm.
