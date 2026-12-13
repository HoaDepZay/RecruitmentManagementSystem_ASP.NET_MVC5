# Nhật ký tiếp nối

Chỉ ghi kết quả và thay đổi ngữ cảnh có ích; không sao chép toàn bộ hội thoại hoặc tool output.

## 2026-12-05 — Khởi tạo đợt bàn giao và cơ chế checkpoint

- Yêu cầu: tổng hợp A–J từ dự án thật, không sửa source; người dùng bổ sung nhu cầu lưu ngữ cảnh sau mỗi yêu cầu vì agent cũ có thể hết token/quota trước khi tóm tắt.
- Phát hiện: HEAD `d1a4e9a`; source và cấu hình đã có diff trước khi kiểm tra. Có chat cũ tên `Rebuild dự án` liên quan đến cùng workspace.
- Đã làm: kiểm kê, đọc quy ước, tạo `AGENTS.md` và checkpoint ban đầu.
- Chưa làm: chưa hoàn tất bộ tài liệu, chưa chạy kiểm thử chức năng hay xác minh hạ tầng.
- Tiếp theo: phân tích source/tài liệu/hội thoại, soạn tài liệu có dẫn chứng, kiểm tra tính toàn vẹn.

## 2026-12-05 — Hoàn thiện skill lưu ngữ cảnh; trả lời tiến độ

- Người dùng hỏi tiến độ build skill; ưu tiên hoàn thiện phần duy trì ngữ cảnh trong mục tiêu bàn giao đang làm.
- Tạo skill nguồn `handover/skills/context-checkpoint/SKILL.md`; cài vào `.agents/skills/context-checkpoint/SKILL.md` sau khi thao tác ghi thư mục bảo vệ được phê duyệt. Đối chiếu SHA-256 hai bản giống nhau.
- Tạo tài liệu quy trình, chỉ mục tiếp nhận và danh sách câu hỏi; thêm đường dẫn skill vào `AGENTS.md`.
- Validator chính thức bị chặn do thiếu `PyYAML`; kiểm tra thay thế chỉ xác nhận cấu trúc cơ bản, không thay cho đánh giá hành vi trong chat mới. Hook tự động chưa cài.
- Bổ sung bằng chứng build cô lập đạt 0 lỗi/0 cảnh báo; không chạy app hoặc kết nối dịch vụ. Sửa số bảng `db.sql` thành 24; không gán sự cố DLL khóa trong lịch sử cho lần build đầu của đợt kiểm tra.
- Còn lại: hoàn tất kiểm tra source/hội thoại và bộ tài liệu A–J; kiểm tra liên kết, secrets và hash source. Không báo toàn bộ bàn giao đã xong.

## 2026-12-05 — Hoàn tất bộ bàn giao, kiểm tra chất lượng

- Tạo đủ 10 tài liệu A–J, runbook, phụ lục 119 action/28 controller, schema 25 entity/24 DDL tables, DTO/ViewModel contracts; chỉ mục, hướng dẫn tiếp nhận, verification và inventory baseline.
- Đọc các page chat cũ đến đầu; ghi quyết định user, báo cáo lịch sử, phương án đã thay/gỡ và giới hạn item/ảnh chưa truy xuất toàn bộ.
- Ghi lỗi JobReports, registration ADMIN, Employer OTP, hub auth, CSRF/Bearer, schema, CV retention, email và wiring thiếu. Không sửa source hoặc tự thực thi backlog đề xuất.
- Kiểm tra cuối đạt: 130 liên kết nội bộ, đủ A–J, 119 endpoint rows; không thấy secrets đã biết/pattern trong file mới; hash 442 file baseline không thay đổi/xóa; bản skill cài giống nguồn. Hai đường dẫn rút gọn trong AGENTS được sửa thành đầy đủ.
- Công cụ link check ban đầu có lỗi unpack và lần tiếp theo phát hiện đường dẫn AGENTS rút gọn; đã sửa công cụ/đường dẫn rồi chạy lại đạt. Đây là lỗi soạn tài liệu/kiểm tra, không phải lỗi sản phẩm.
- Validator skill chính thức vẫn thiếu PyYAML cả Python hệ thống và bundled runtime. Catalog đã nhận skill; chưa có hook hoặc kiểm thử hành vi chat mới.
- Build cô lập trước đó đạt, không chạy lại khi chỉ sửa docs. Không HTTP/E2E, không seed/external services, không commit/push.
- Trạng thái cuối: tài liệu bàn giao đã hoàn tất với giới hạn được ghi rõ; chờ yêu cầu phát triển mới. Các câu hỏi cần xác nhận ở OPEN_QUESTIONS, không bị biến thành quyết định đã thống nhất.

## 2026-12-05 — Làm rõ phạm vi skill

- Người dùng hỏi skill local hay global. Bản cài của đợt này ở `.agents/skills/context-checkpoint/SKILL.md` trong repository; không cài vào thư mục skill toàn cục.
- Các chat mở cùng dự án có thể sử dụng; không tự áp dụng quy trình này cho mọi dự án Codex. Chưa có yêu cầu cài global, không thay cấu hình hoặc sao chép ra ngoài workspace.

## 2026-12-05 — Bắt đầu kiểm tra nghiệp vụ Admin

- Yêu cầu mới: recheck tất cả chức năng/nghiệp vụ Admin để xác định lỗi.
- Đọc controller Dashboard, EmployerRequest, JobApproval, UserManage, JobReport cùng model/repository/views/modals và tài liệu nghiệp vụ.
- Giữ nguyên source/diff có sẵn. Chưa thấy listener local 50992/50993; chưa khởi động web/seed hoặc thay dữ liệu thật.
- Tiếp theo: đối chiếu state/permission và UI; tạo kiểm thử action bằng repository/email giả để tái hiện lỗi, sau đó lập báo cáo đầy đủ.

## 2026-12-05 — Hoàn tất recheck Admin

- Tạo `Docs/reviews/admin-2026-12-05/REPORT.md`, `TEST_RESULTS.md`, hai JSON kết quả và harness độc lập (không thêm solution, không sửa source sản phẩm).
- Chạy 80 ca C#/Razor: 49 PASS, 31 FAIL theo kỳ vọng, 0 ERROR; nhóm thành lỗi và khác biệt đặc tả. Thêm 4 kiểm tra cú pháp handler: 2 PASS thường, 2 FAIL tên company/job có newline.
- Tái hiện 7 nhóm ưu tiên P1: self-registration ADMIN; JobReports null; Employer mở lại tin bị Admin khóa; khóa company không ngăn search/apply; verify/approve xóa BLOCKED của user; thiếu revoke refresh khi logout/password/ban; Employer OTP trước duyệt bị chặn.
- Ghi 9 nhóm P2 về license UI, JS encoding, report replay/state, company state, admin reopen, email trước commit/lặp, owner mismatch, validation và CSRF review; tách khác biệt docs và rủi ro SQL chưa xác nhận.
- 5 compiled Razor view render đạt với dữ liệu giả. Harness ban đầu thiếu imports/nhầm overload và setup DataProtection/route context; đã sửa harness và chạy lại, không tính các lỗi setup là lỗi sản phẩm.
- Script chạy lại trong repo `harness/run-audit.ps1` được thực thi thành công; build Web/references+harness đạt 0 warning/error và tái lập cùng kết quả. Script exit 0 chỉ là thực thi audit thành công, không phải regression đạt hết.
- So sánh 226 file C#/Razor sản phẩm với baseline audit: 0 thay đổi. Kiểm links báo cáo và secret scan theo cấu hình thực không có phát hiện. Không start server/seed/query SQL/gửi SMTP/MinIO/mutation thật, không commit/push.
- Trạng thái: audit hoàn tất, lỗi chưa sửa; chờ yêu cầu tiếp theo. Kỳ vọng nghiệp vụ còn mâu thuẫn và schema thật cần được xác nhận khi sửa.

## 2026-12-07 — Tinh chỉnh layout cho cả 3 Area & lưu 2 file kế hoạch

- Lưu `Docs/Admin_Dashboard_Analytics_Plan.md` và `Docs/Company_Verification_Optimization_Plan.md`.
- Tinh chỉnh `RMS.Web/Views/Shared/_PortalLayout.cshtml` (layout dùng chung cho `_AdminLayout.cshtml`, `_EmployerLayout.cshtml`, `_CandidateLayout.cshtml`): mở rộng container từ `max-w-7xl` (1280px) lên `max-w-[1600px]` với padding responsive `px-4 sm:px-6 lg:px-8` và giảm khoảng đệm dọc/ngang (`py-6`, `gap-6`) ở Header, Main Container và Footer để giảm khoảng trắng dư 2 bên và tăng không gian cho phần nội dung chính.
- Đã build `RMS.Web/RMS.Web.csproj --no-restore` (0 warning, 0 error) và khởi động lại server `RMS.Web` (`https://localhost:50992` / `http://localhost:50993`).

## 2026-12-07 — Đổi màu chủ đạo Area Admin sang Indigo

- Đổi theme màu chủ đạo của Area Admin từ đỏ (`rose`/`red`/`#991b1b`) sang **Indigo** (`indigo-600`/`indigo-700`/`#4338ca`) trong `_PortalLayout.cshtml` và các view Admin (`Dashboard/Index.cshtml`, `EmployerRequest/Index.cshtml`, `JobApproval/Index.cshtml`, `JobReport/Index.cshtml`, `UserManage/Index.cshtml`, `Employers.cshtml`, `Candidates.cshtml`, `Detail.cshtml`).
- Giữ nguyên màu `rose`/`red` cho các trạng thái/hành động cảnh báo thực sự (Đăng xuất, Khóa tài khoản, Từ chối, Báo cáo lừa đảo, `TempData["ErrorMessage"]`).

## 2026-12-07 — Triển khai phân trang đồng bộ trên toàn dự án

- Tạo `RMS.Web/Models/PaginationViewModel.cs`, `RMS.Web/Helpers/PaginationHelper.cs`, `RMS.Web/ViewComponents/PaginationViewComponent.cs` và `RMS.Web/Views/Shared/Components/Pagination/Default.cshtml` (giữ nguyên toàn bộ query string lọc/tìm kiếm, chỉ thay tham số `page`, hỗ trợ màu theme `emerald`/`indigo`/`blue`).
- **Public:** Cập nhật `JobFilterDto` (`TotalCount`), `JobService.SearchPublicJobsAsync`, `JobController.Index`, `CompanyController.Index` và các View tương ứng (`Views/Job/Index.cshtml`, `Views/Company/Index.cshtml`).
- **Admin Area:** Phân trang `EmployerRequestController.Index`, `JobReportController.Index`, `JobApprovalController.Index`, `UserManageController.{Index,Employers,Candidates}` và 6 Views tương ứng.
- **Employer Area:** Phân trang `JobController.{Index,Candidates}`, `ApplicationController.Index`, `FollowersController.Index`, `MemberController.Index` và 5 Views tương ứng.
- **Candidate Area:** Phân trang `DashboardController.{AppliedJobs,SavedJobs,FollowedCompanies}` và 3 Views tương ứng.

## 2026-12-07 — Soạn kế hoạch Quản lý Đề xuất (Top/Section) & Subscription NTD

- Soạn bản kế hoạch đầy đủ tại artifact `admin_curation_and_subscription_plan.md` gồm 3 Phase: (1) Admin Curation (quản lý `PlacementSections`, `JobPlacements`, `CompanyPlacements` cho Trang chủ & `/Job`, `/Company`), (2) Hệ thống gói `SubscriptionPlans`, `CompanySubscriptions`, `SubscriptionTransactions`, `JobBoostLogs` & nút Đẩy Top cho NTD, (3) Tự động hóa hạ Top/hết hạn gói & KPI doanh thu Admin Dashboard. Chờ người dùng duyệt để triển khai.

## 2026-12-07 — Triển khai toàn bộ kế hoạch Admin Curation (Top/Section) & Employer Subscription

- **Core & DAL:** Tạo 7 entities (`PlacementSection`, `JobPlacement`, `CompanyPlacement`, `SubscriptionPlan`, `CompanySubscription`, `SubscriptionTransaction`, `JobBoostLog`), cập nhật `IUnitOfWork`, `AppDbContext`, `UnitOfWork`, và `DbSeeder` (tạo bảng idempotent + seed 5 `PlacementSections` và 3 `SubscriptionPlans`: `FREE`, `PRO`, `ENTERPRISE`).
- **BLL & Background Service:** Tạo `CurationService`, `SubscriptionService`, `SubscriptionMaintenanceHostedService` (tự động hết hạn Placement/Subscription mỗi 1 giờ) và cập nhật Ranking Engine trong `HomeController`, `CompanyController`, `JobService`.
- **Admin Area:** Thêm menu & các trang `/Admin/Curation`, `/Admin/SubscriptionPlan`, `/Admin/CompanySubscription` và tích hợp dải KPI Subscription vào `/Admin/Dashboard`.
- **Employer Area:** Thêm menu `/Employer/Subscription` (xem gói, đăng ký nâng cấp VietQR, lịch sử giao dịch/Boost) và nút **Đẩy Top** trên từng tin `PUBLISHED` ở `/Employer/Job`.
- **Kiểm tra:** `dotnet build RMS.Web\RMS.Web.csproj --no-restore` (0 warning, 0 error); chạy server trên `https://localhost:50992` / `http://localhost:50993`; HTTP smoke test `/`, `/Job`, `/Company` đạt `200 OK`.

## 2026-12-09 — Lưu file Admin_Curation_And_Subscription_Plan.md

- Lưu bản sao artifact `admin_curation_and_subscription_plan.md` vào `Docs/Admin_Curation_And_Subscription_Plan.md` (17,214 bytes).

## 2026-12-09 — Bỏ khối avatar/tên ở đầu sidebar _PortalLayout.cshtml

- Xóa khối `<div class="mb-6 px-3 flex flex-col items-center border-b border-slate-100 pb-6">...</div>` trong `RMS.Web/Views/Shared/_PortalLayout.cshtml` để menu sidebar gọn hơn.

## 2026-12-09 — Cho phép cuộn độc lập trên sidebar _PortalLayout.cshtml

- Thêm `md:sticky md:top-24 md:max-h-[calc(100vh-7rem)] md:overflow-y-auto` cho container sidebar trong `RMS.Web/Views/Shared/_PortalLayout.cshtml` để cuộn được menu sidebar độc lập với phần content chính.

## 2026-12-09 — Chuyển popup Curation thành trang Create & nâng cấp Dropdown Remote Search

- Nâng cấp `DropdownViewModel` (`RMS.Web/ViewModels/UIComponents.cs`) và `RMS.Web/Views/Shared/Components/Dropdown/Default.cshtml` hỗ trợ `RemoteUrl` (debounce 250ms, fetch JSON theo từ khóa, chỉ nạp trước tối đa 20 mục để xử lý dữ liệu lớn).
- Chuyển 2 popup đề xuất ở `/Admin/Curation` thành 2 trang Create riêng: `/Admin/Curation/CreateJob` (`CreateJob.cshtml`) và `/Admin/Curation/CreateCompany` (`CreateCompany.cshtml`), kèm API `/Admin/Curation/SearchJobs` và `/Admin/Curation/SearchCompanies`.
- Thay toàn bộ `<select>` HTML ở `Curation/Index.cshtml`, `CreateJob.cshtml`, `CreateCompany.cshtml` bằng `<vc:dropdown>`.

## 2026-12-09 — Sửa lỗi escape JSON trong Dropdown RemoteUrl

- Sửa `RMS.Web/Views/Shared/Components/Dropdown/Default.cshtml`: tách `initialItemsJson` ra thẻ `<script type="application/json" id="@(id)_init">` và parse trong `init()` thay vì nhúng trực tiếp chuỗi JSON chứa dấu `"` vào thuộc tính `x-data="..."`.

## 2026-12-10 — Phân trang 4 section trên Trang chủ (9 việc làm / 6 công ty mỗi trang)

- Cập nhật `HomeController.cs`: bỏ giới hạn cắt ngắn ở `BestJobs`, `AttractiveJobs`, `TopCompanies`, `SpotlightLogos` để các section có đủ dữ liệu phân trang (vẫn ưu tiên thứ tự `PlacementSections` lên đầu).
- Cập nhật `Views/Home/Index.cshtml`, `Views/Shared/Components/HomeTopBrands/Default.cshtml`, và `wwwroot/js/home.js`: bổ sung điều hướng phân trang (`prev`/`next`/`page-indicator`) cho cả 4 section (`Việc làm tốt nhất`: 9/trang, `Việc làm hấp dẫn`: 9/trang lưới `xl:grid-cols-3`, `Thương hiệu lớn tiêu biểu`: 6/trang, `Nhà tuyển dụng nổi bật`: 6/trang), giữ nguyên bộ lọc theo chip/ngành nghề.

## 2026-12-10 — Gộp Nhãn & Màu nhãn thành 3 cấp độ mặc định cho Curation + hiển thị trên Card

- Gộp trường Nhãn & Màu nhãn trong `CreateJob.cshtml` (`HOT|rose`, `TOP|amber`, `ĐỀ XUẤT|indigo`) và `CreateCompany.cshtml` (`TOP BRAND|amber`, `VIP PARTNER|indigo`, `NỔI BẬT|emerald`) dùng `<vc:dropdown>`.
- Cập nhật `CurationController.cs` parse `badgePreset`, cập nhật `JobCardModel`, `JobCard/Default.cshtml`, `CompanyCardModel`, `CompanyCard/Default.cshtml` và `HomeController.cs` để hiển thị đúng nhãn và màu sắc theo từng cấp độ đề xuất.

## 2026-12-10 — Khóa sửa inline ở Curation/Index & tái sử dụng trang Create làm Edit

- Khóa cột `Ưu tiên / Nhãn` trong `Curation/Index.cshtml` thành dạng chỉ đọc (badge) và thêm nút `Sửa` dẫn sang `/Admin/Curation/EditJob/{id}` và `/Admin/Curation/EditCompany/{id}`.
- Thêm `UpdateJobPlacement` và `UpdateCompanyPlacement` vào `CurationService.cs`, thêm `EditJob`/`EditCompany` (GET + POST) vào `CurationController.cs`, tái sử dụng `CreateJob.cshtml` & `CreateCompany.cshtml` (đổi tiêu đề và nút submit thành `Cập nhật` khi ở chế độ Edit).

## 2026-12-10 — Thêm chức năng CRUD Danh mục Việc làm (chỉ Admin)

- Tạo `RMS.BLL/DTOs/CategoryDtos.cs` và `RMS.BLL/Services/CategoryService.cs` (`ICategoryService` + `CategoryService`: kiểm tra trùng tên, kiểm tra ràng buộc khóa ngoại JobCategories/JobAlerts/CareerExpectations trước khi xóa).
- Tạo `RMS.Web/Areas/Admin/Controllers/CategoryController.cs` (`[Area("Admin")]`, `[Authorize(Roles = "ADMIN,Admin")]`) và 2 views `Index.cshtml`, `Create.cshtml` (dùng chung cho Create & Edit).
- Thêm menu `Danh mục Việc làm` (`/Admin/Category`) vào `_PortalLayout.cshtml` và bỏ lọc cứng `"Back end"` ở `HomeController.cs`.

## 2026-12-10 — Triển khai Sub-categories (Phương án B: tách bảng riêng) & đồng bộ toàn hệ thống

- **Core, DAL & Seeder:** Tạo `SubCategory.cs`, `JobSubCategory.cs`; thêm `SubCategoryId`/`DesiredSubCategoryId` vào `CandidateJobAlert` & `CandidateCareerExpectation`; cập nhật `IUnitOfWork`, `AppDbContext`, `UnitOfWork`; cập nhật `DbSeeder.cs` tự tạo bảng `SubCategories`, `Job_SubCategories` + cột FK và seed 12 nhóm ngành lớn cùng bộ Sub-categories bao quát thị trường tuyển dụng.
- **BLL:** Mở rộng `CategoryService` (CRUD Sub-category, kiểm tra ràng buộc xóa), `JobService` (lưu/sửa/lọc/hiển thị `JobSubCategories`), `CareerExpectationService` (`DesiredSubCategoryId`), `JobAlertService` (`SubCategoryId` matching).
- **Admin:** Tạo `SubCategoryController.cs` + Views `Index.cshtml` & `Create.cshtml` (chỉ Admin `[Authorize(Roles = "ADMIN,Admin")]`), thêm menu `Sub-categories` trong `_PortalLayout.cshtml` và cột số Sub-categories ở `Category/Index.cshtml`.
- **Employer, Candidate & Public:** Cập nhật `EmployerJobForm` (chọn nhiều Sub-categories theo nhóm ngành), `Views/Job/Index.cshtml` & `Detail.cshtml`, `Candidate/Profile/Index.cshtml` (chọn `DesiredSubCategoryId`), `JobAlert/Create.cshtml` (chọn `SubCategoryId`).

## 2026-12-10 — Gộp trang quản lý Danh mục & Sub-categories thành 1 trang (/Admin/Category)

- Gộp 2 mục menu sidebar Admin (`Danh mục Việc làm` và `Sub-categories`) thành 1 mục duy nhất `Danh mục & Sub` (`/Admin/Category`) trong `_PortalLayout.cshtml`.
- Thiết kế lại `CategoryController.cs` + `Areas/Admin/Views/Category/Index.cshtml` thành giao diện 2 Tab (`Danh mục chính` và `Sub-categories`), hỗ trợ lọc theo Danh mục cha, tìm kiếm, phân trang và các trang `Create`/`Edit`/`CreateSub`/`EditSub` (`CreateSub.cshtml`).
- Redirect `/Admin/SubCategory` về `/Admin/Category?tab=subcategories`.

## 2026-12-10 — Tạo trang Detail cho Danh mục & sửa lỗi /Admin/Category/Create

- Sửa lỗi không truy cập được `/Admin/Category/Create` (do tham chiếu `<partial name="_ValidationScriptsPartial" />` không tồn tại trong project) ở `Category/Create.cshtml`, `Category/CreateSub.cshtml`, `SubCategory/Create.cshtml`.
- Bỏ nút `[Thêm Sub-category]` trên header `Category/Index.cshtml`.
- Tạo trang `/Admin/Category/Detail/{id}` (`Detail.cshtml` + action `Detail` trong `CategoryController.cs`) cho phép chỉnh sửa trực tiếp `Name`/`Description` của Danh mục và thêm/sửa/xóa `Sub-categories` trực thuộc ngay tại trang Detail.

## 2026-12-10 — Bỏ cột Thao tác ở Category/Index & cho click cả dòng vào Detail

- Xóa cột `Thao tác` (và nút `Chi tiết`) ở bảng Danh mục chính trong `Areas/Admin/Views/Category/Index.cshtml`, chuyển cả dòng `<tr>` thành clickable (`onclick="window.location='/Admin/Category/Detail/@item.Id'"`).
- Đặt nút `Xóa Danh mục` lên thanh top của `Areas/Admin/Views/Category/Detail.cshtml`.

## 2026-12-10 — Chuyển Danh mục chính sang dạng Card Grid clickable toàn thẻ

- Chuyển Tab Danh mục chính trong `Areas/Admin/Views/Category/Index.cshtml` từ bảng sang Card Grid 3 cột (`<a href="/Admin/Category/Detail/@item.Id">`), click vào bất kỳ vị trí nào trên card đều vào trang chi tiết.


## 2026-12-10 — Thu gọn Admin Sidebar thành 4 nhóm Dropdown (Accordion)

- Yêu cầu: Gom 4 nhóm menu trên sidebar Admin (`Tổng quan`, `Kiểm duyệt sàn`, `Điều phối & Gói dịch vụ`, `Hệ thống`) thành dropdown để giao diện gọn hơn.
- Đã làm: Cập nhật `RMS.Web/Views/Shared/_PortalLayout.cshtml` dùng Alpine.js (`x-data`, `@@click`, `x-show`, `x-transition`) và icon `chevron-down` xoay theo trạng thái mở/đóng; nhóm chứa route hiện tại tự động mở mặc định.
- Kiểm tra: Dừng daemon cũ `RMS.Web`, chạy `dotnet build RMS.Web\RMS.Web.csproj --no-restore` và khởi động lại daemon `RMS.Web`.

## 2026-12-10 — Giải đáp thuật ngữ UX/UI cho thao tác bỏ cột Thao tác & Click vào Card

- Yêu cầu: Giải thích tên gọi của kỹ thuật xóa cột thao tác ở danh sách, click toàn bộ thẻ để vào trang chi tiết và đặt các thao tác trong trang chi tiết.
- Đã làm: Giải thích các khái niệm **Master-Detail (List-Detail) Pattern**, **Progressive Disclosure** và kỹ thuật **Clickable Card / Whole-Card Link** (áp dụng Fitts's Law); không sửa code.

## 2026-12-10 — Áp dụng Master–Detail & Clickable Card/Row cho toàn bộ 3 Area (Admin, Employer, Candidate)

- Yêu cầu: Xóa cột/nút thao tác trên các trang danh sách, chuyển toàn bộ thao tác vào trang/modal chi tiết và bấm trực tiếp vào thẻ/dòng để mở chi tiết trên cả 3 Area.
- Đã làm:
  - **Admin:** `UserManage/Index.cshtml`, `EmployerRequest/Index.cshtml` (+ `AdminEmployerModals`), `JobReport/Index.cshtml` (+ `AdminJobReportModals`), `JobApprovalController.Detail` + `JobApproval/Index.cshtml` + `Detail.cshtml`, `Curation/Index.cshtml` + `CreateJob.cshtml` + `CreateCompany.cshtml`, `SubscriptionPlan/Index.cshtml`, `CompanySubscription/Index.cshtml`.
  - **Employer:** `JobController.Detail` + `Job/Index.cshtml` + `Detail.cshtml`, `Job/Candidates.cshtml`, `Application/Index.cshtml`, `Followers/Index.cshtml`, `Member/Index.cshtml`.
  - **Candidate:** `Dashboard/AppliedJobs.cshtml`, `Dashboard/SavedJobs.cshtml`, `Dashboard/FollowedCompanies.cshtml`, `Resume/Index.cshtml`.
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` (0 lỗi/0 cảnh báo) và khởi động lại daemon `RMS.Web`.

## 2026-12-10 — Tách trang Thống kê Admin thành 4 trang chuyên biệt & bổ sung thống kê Sub-categories

- Yêu cầu: Chia trang thống kê Admin thành từng nghiệp vụ riêng dưới nhóm **Tổng quan** và cập nhật thống kê Categories để phản ánh dữ liệu Sub-categories mới thêm.
- Đã làm:
  - Mở rộng `AdminAnalyticsDTOs` (`AllCategories`, `TopSubCategories`, `SubCategorySupplyDemandDto`) & `AdminAnalyticsService` (thống kê từ `SubCategories`, `JobSubCategories`, `DesiredSubCategoryId`).
  - Tách `DashboardController` + Views thành 4 trang: `Index` (`Thống kê chung`), `RecruitmentFunnel` (`Phễu Ứng tuyển`), `CategoryAnalytics` (`Ngành nghề & Sub-categories` với 2 biểu đồ & 2 bảng chi tiết clickable), `MarketInsights` (`Thị trường, Kỹ năng & Lương`); cập nhật `ExportCsv`.
  - Cập nhật 4 link nhóm `Tổng quan` trong `RMS.Web/Views/Shared/_PortalLayout.cshtml`.
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` (0 lỗi/0 cảnh báo) và khởi chạy lại daemon `RMS.Web`.

## 2026-12-10 — Xếp 2 biểu đồ Ngành nghề & Sub-categories thành 2 section trên dưới

- Yêu cầu: Chia 2 section biểu đồ ở trang `CategoryAnalytics` thành 2 hàng trên dưới để biểu đồ có nhiều không gian hơn.
- Đã làm: Đổi layout `grid-cols-1 lg:grid-cols-2` thành `space-y-6` và tăng chiều cao canvas lên `h-80` trong `RMS.Web/Areas/Admin/Views/Dashboard/CategoryAnalytics.cshtml`.
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` và khởi chạy lại daemon `RMS.Web`.

## 2026-12-10 — Gộp bảng Category & Sub-category thành Dropdown Accordion + Search + Phân trang

- Yêu cầu: Gộp 2 bảng ở `/Admin/Dashboard/CategoryAnalytics` thành 1 list danh mục chính có nút mũi tên xổ dropdown Sub-categories bên trong, kèm form search và phân trang.
- Đã làm: Cập nhật `DashboardController.CategoryAnalytics` (lọc theo tên Category/Sub-category và phân trang 6 danh mục/trang) và gộp thành 1 bảng có nút mũi tên xổ danh sách Sub-categories + form tìm kiếm + `<vc:pagination />` trong `CategoryAnalytics.cshtml`.
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` (0 lỗi/0 cảnh báo) và khởi chạy lại daemon `RMS.Web`.

## 2026-12-10 — Chỉnh hướng mũi tên dropdown & chuyển Sub-categories thành dạng danh sách

- Yêu cầu: Mũi tên đóng chỉ ngang, mở chỉ xuống; bên trong Sub-categories hiển thị dạng danh sách.
- Đã làm: Dùng `chevron-right` xoay `rotate-90` khi mở và chuyển danh sách Sub-categories sang dạng list dọc trong `RMS.Web/Areas/Admin/Views/Dashboard/CategoryAnalytics.cshtml`.
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` và khởi chạy lại daemon `RMS.Web`.

## 2026-12-10 — Bổ sung bộ khởi tạo dữ liệu test phân bổ đều 30 ngày (`EnsureRichTestDataSeed`)

- Yêu cầu: Tạo bộ khởi tạo dữ liệu tuyển dụng (kèm Sub-categories), ứng viên apply, và NTD phản hồi ảo phân bổ đều theo thời gian để test toàn bộ hệ thống & biểu đồ thống kê.
- Đã làm: Thêm `EnsureRichTestDataSeed(context)` vào `RMS.Web/DbSeeder.cs` (idempotent qua sentinel `seed.cand01@nexustalent.local`):
  - Gắn Sub-categories cho các Job cũ còn thiếu.
  - Seed 28 Ứng viên (`Candidate`, `CandidateCv`, `CandidateCareerExpectation` kèm `DesiredSubCategoryId`, `CandidateSkill`) phân bổ đều 30 ngày.
  - Seed 45 Tin tuyển dụng phủ 12 Categories & Sub-categories phân bổ đều 30 ngày.
  - Seed 160 Đơn ứng tuyển & `ApplicationHistories` (`PENDING`, `VIEWED`, `INTERVIEW`, `REJECTED`) với thời gian nộp và phản hồi NTD phân bổ đều 30 ngày.
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` và khởi chạy lại daemon `RMS.Web` để thực thi seed.

## 2026-12-10 — Thêm bộ chọn Checkbox so sánh trực quan cho 2 biểu đồ Ngành nghề & Sub-categories

- Yêu cầu: Cho phép người dùng tick chọn các Danh mục / Sub-categories để so sánh trực quan trên 2 biểu đồ ngoài chế độ mặc định Top 8 / Top 10.
- Đã làm: Bổ sung Alpine.js checkbox picker (`Chọn danh mục so sánh`, `Chọn chuyên môn so sánh` kèm ô lọc nhanh, nút `Mặc định`, `Chọn tất cả`, `Bỏ chọn`) và đồng bộ cập nhật real-time lên Chart.js trong `RMS.Web/Areas/Admin/Views/Dashboard/CategoryAnalytics.cshtml`.
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` (0 lỗi/0 cảnh báo) và khởi chạy lại daemon `RMS.Web`.

## 2026-12-10 — Bỏ section Subscription KPI khỏi `/Admin/Dashboard`

- Yêu cầu: Xóa section 4 thẻ Subscription/Boost trên trang `/Admin/Dashboard`.
- Đã làm: Xóa khối `@if (ViewBag.SubscriptionSummary is ...)` trong `RMS.Web/Areas/Admin/Views/Dashboard/Index.cshtml`.
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` (0 lỗi/0 cảnh báo) và khởi chạy lại daemon `RMS.Web`.

## 2026-12-10 — Commit & Push code lên `origin/main`

- Yêu cầu: Push toàn bộ code đã hoàn thiện lên remote repository.
- Đã làm: Stage toàn bộ thay đổi (loại trừ `RMS.Web/appsettings.json` chứa cấu hình local/keys), tạo commit trên nhánh `main` và `git push origin main`.

## 2026-12-10 — Giải đáp về file `RMS.Web/appsettings.json` khi push Git

- Yêu cầu: Xác nhận `appsettings.json` có được push lên hay không.
- Đã làm: Giải thích rõ `RMS.Web/appsettings.json` **chưa được push** (được giữ lại ở local vì chứa khóa/thông tin cấu hình nhạy cảm, tránh bị GitHub Secret Scanning chặn hoặc lộ key).

## 2026-12-10 — Soạn Plan Quản lý Nhân sự NexusTalent, Phân quyền (PBAC), Ủy quyền & Staff Sandbox

- Yêu cầu: Thiết kế plan chi tiết cho quản lý nhân sự nội bộ NexusTalent (mời qua email, chặn trùng email NTD/Ứng viên, cơ chế Staff Sandbox chuyển đổi Admin/NTD/Ứng viên ở nút góc phải để test, phân quyền theo quyền & nhóm quyền, xin cấp quyền, và ủy quyền).
- Đã làm: Khảo sát 10 Admin controllers và `_Layout.cshtml` / `_PortalLayout.cshtml`; lập plan đầy đủ tại `Docs/Admin_Staff_RBAC_And_Delegation_Plan.md` gồm Schema 8 bảng + 2 cột `Users`, Catalog 22 quyền, quy tắc chống leo thang đặc quyền & thu hồi dây chuyền, luồng Sandbox an toàn và lộ trình 5 giai đoạn.

## 2026-12-10 — Giải đáp thời hạn token email mời nhân sự

- Yêu cầu: Hỏi thời gian hết hạn của thư mời nhân sự trong plan.
- Đã làm: Xác nhận trong `Docs/Admin_Staff_RBAC_And_Delegation_Plan.md` đang đặt mặc định **48 giờ** (và hỗ trợ gửi lại mail cấp token mới khi hết hạn); không sửa code.

## 2026-12-10 — Triển khai Quản lý Nhân sự NexusTalent, Phân quyền (PBAC), Xin cấp quyền & Ủy quyền (Phases 1–4)

- Yêu cầu: Triển khai plan `Admin_Staff_RBAC_And_Delegation_Plan.md` (tạm ngưng phần 3 Staff Sandbox, giữ chặt Anti-Re-delegation `CanDelegate = false` khi ủy quyền và Cascading Revocation).
- Đã làm:
  - Core & DAL: Thêm `IsInternalStaff`, `IsSuperAdmin` vào `User.cs` và 9 Entity mới (`InternalStaffProfile`, `InternalStaffInvitation`, `Permission`, `PermissionGroup`, `PermissionGroupItem`, `StaffPermissionGroup`, `StaffDirectPermission`, `PermissionRequest`, `StaffAuditLog`), cập nhật `AppDbContext`, `IUnitOfWork`, `UnitOfWork`.
  - DbSeeder: Thêm `EnsureStaffRbacSchemaAndSeed` tạo 8 bảng + 2 cột `Users`, gán `IsSuperAdmin = 1` cho Admin gốc, seed 22 Permissions & 4 Nhóm quyền mẫu.
  - BLL: Thêm `StaffRbacDtos.cs`, `IPermissionService`/`PermissionService` (tổng hợp quyền hiệu lực, chống ủy quyền bắc cầu, thu hồi dây chuyền, xin cấp quyền), `IStaffService`/`StaffService` (mời qua email 48h, chặn trùng email Employer/Candidate, kích hoạt tài khoản).
  - Web & Security: Thêm `[RequirePermission]`, `AuthController.AcceptStaffInvite`, 5 Admin Controllers (`Staff`, `PermissionGroup`, `PermissionRequest`, `Delegation`, `AccessDenied`) + Views chuẩn Master–Detail, gắn `[RequirePermission]` lên 10 Admin Controllers hiện hữu, và cập nhật Sidebar động theo quyền tại `_PortalLayout.cshtml`.
- Kiểm tra: Build `RMS.Web` và khởi chạy daemon để chạy `DbSeeder`.

## 2026-12-10 — Giải đáp cơ chế gắn `[RequirePermission]` lên Controller/Action

- Yêu cầu: Xác nhận việc kiểm tra quyền có gắn thẳng lên Controller hay không.
- Đã làm: Giải thích rõ `[RequirePermission]` (`IAuthorizationFilter`) gắn trực tiếp trên Controller/Action để chặn truy cập URL/POST trái phép, kết hợp lọc Sidebar động ở `_PortalLayout.cshtml`, đồng thời lưu ý khả năng gắn chi tiết thêm lên các Action POST (`*.APPROVE`, `*.MANAGE`, `*.MODERATE`) nếu muốn tách riêng quyền chỉ xem và quyền thao tác.

## 2026-12-10 — Tư vấn kiến trúc `[RequirePermission]` Filter vs Middleware

- Yêu cầu: Đánh giá việc gắn phân quyền trên Controller có ổn không và có cần tách ra Middleware hay không.
- Đã làm: Phân tích ưu/nhược điểm giữa Authorization Filter (`[RequirePermission]`) và Middleware map route, khuyến nghị giữ `[RequirePermission]` theo chuẩn ASP.NET Core MVC và đề xuất 2 nâng cấp thực tế nếu muốn siết chặt hơn (gắn thêm quyền `APPROVE`/`MANAGE`/`MODERATE` lên các action POST và kiểm tra trạng thái `SUSPENDED` real-time).

## 2026-12-10 — Giải thích việc tách quyền Xem (`*.VIEW`) và Thao tác (`*.APPROVE`/`*.MANAGE`)

- Yêu cầu: Giải thích đoạn đề xuất gắn thêm quyền thao tác (`POST`) ở 6 Admin Controllers.
- Đã làm: Giải thích cụ thể bằng ví dụ `EmployerRequestController` (`COMPANY.VIEW` vs `COMPANY.APPROVE`); chưa sửa code, chờ user xác nhận có muốn gắn chi tiết không.

## 2026-12-10 — Gắn phân quyền chi tiết lên các Action thao tác của 6 Admin Controllers

- Yêu cầu: Tách rạch ròi quyền Chỉ xem (`*.VIEW`) và quyền Thao tác trên 6 Admin Controllers.
- Đã làm: Gắn `[RequirePermission("COMPANY.APPROVE")]`, `REPORT.RESOLVE`, `JOB.MODERATE`, `CURATION.MANAGE`, `SUBSCRIPTION.MANAGE`, `USER.MANAGE` lên các Action `POST`/`Create`/`Edit`/`Delete` trong `EmployerRequestController`, `JobReportController`, `JobApprovalController`, `CurationController`, `CompanySubscriptionController`, `UserManageController`.
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` và khởi chạy lại daemon `RMS.Web`.

## 2026-12-10 — Tự động tick hiển thị quyền khi chọn Nhóm quyền ở trang Mời nhân viên

- Yêu cầu: Khi click chọn Nhóm quyền ở `/Admin/Staff/Invite`, danh sách quyền bên dưới tự động checked để người dùng biết nhóm đó gồm những quyền nào.
- Đã làm: Truyền `groupPermsMap` sang Alpine.js trong `RMS.Web/Areas/Admin/Views/Staff/Invite.cshtml`; khi tick Nhóm quyền, các quyền thuộc nhóm tự động hiện checked (`disabled` + badge `Từ nhóm đã chọn` để tránh lưu trùng vào quyền lẻ) và tự động bỏ check khi bỏ chọn nhóm.
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` và khởi chạy lại daemon `RMS.Web`.

## 2026-12-10 — Trang Detail từ tab Lời mời `/Admin/Staff?tab=invitations`

- Yêu cầu: Bấm vào mục ở `/Admin/Staff?tab=invitations` mở trang chi tiết nhân sự để gắn thêm quyền, block nhân sự, thu hồi quyền.
- Đã làm: Bổ sung `AcceptedUserId` & `InvitationDetailDto` trong `StaffRbacDtos.cs` / `StaffService.cs`, thêm `InvitationDetail` + `UpdateInvitationPermissions` trong `StaffController.cs` và `Areas/Admin/Views/Staff/InvitationDetail.cshtml`; cập nhật `Staff/Index.cshtml` điều hướng sang `Detail/{AcceptedUserId}` (nếu đã kích hoạt) hoặc `InvitationDetail/{Id}` (nếu chưa kích hoạt).
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` và khởi chạy lại daemon `RMS.Web`.

## 2026-12-10 — Gộp UI phân quyền Staff/Detail thành checklist 1 nút `Lưu thay đổi`

- Yêu cầu: Đổi phần cấp quyền lẻ ở `/Admin/Staff/Detail/{id}` thành dạng list check và gộp 2 nút lưu nhóm quyền + cấp quyền ngay thành 1 nút `Lưu thay đổi`.
- Đã làm: Thêm `SaveStaffPermissions` trong `IPermissionService`/`PermissionService` và `StaffController.SavePermissions`; cập nhật `Areas/Admin/Views/Staff/Detail.cshtml` gộp chung form Nhóm quyền & Quyền lẻ (auto-check quyền từ nhóm, 1 nút `Lưu thay đổi`).
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` và khởi chạy lại daemon `RMS.Web`.


## 2026-12-10 — Lưu artifact Kế hoạch Quản lý Nhân sự, Phân quyền (PBAC) & Ủy quyền

- Yêu cầu: Lưu file kế hoạch *Kế hoạch Triển khai: Quản lý Nhân sự NexusTalent, Phân quyền (PBAC), Ủy quyền & Chế độ Test Đa vai trò*.
- Đã làm: Cập nhật trạng thái lộ trình 5 giai đoạn trong `Docs/Admin_Staff_RBAC_And_Delegation_Plan.md` (Giai đoạn 1–4 `[Đã hoàn thành]`, Giai đoạn 5 Staff Sandbox `[Tạm ngưng theo yêu cầu]`) và lưu bản đầy đủ làm artifact `admin_staff_rbac_and_delegation_plan.md`. Không sửa source code; server `RMS.Web` (`task-6327`) tiếp tục chạy.


## 2026-12-10 — Đề xuất ý tưởng nghiệp vụ Ứng viên Report Doanh nghiệp / Tin tuyển dụng (Lừa đảo, Đa cấp)

- Yêu cầu: Gợi ý ý tưởng thiết kế cho nghiệp vụ ứng viên report doanh nghiệp hoặc tin tuyển dụng lừa đảo, đa cấp.
- Đã làm: Kiểm tra hiện trạng `RMS.Core/Entities/JobReport.cs`, `RMS.Web/Areas/Admin/Controllers/JobReportController.cs` và `RMS.Web/Controllers/JobController.cs` (hiện mới hỗ trợ report từng `Job`, chưa có report `Company`, chưa có upload bằng chứng, chưa có auto-hold/blacklist MST hay cảnh báo ứng viên đã nộp CV); tổng hợp đề xuất 5 nhóm nghiệp vụ để user chọn hướng lập plan. Không sửa code sản phẩm.


## 2026-12-10 — Soạn và lưu Plan Nghiệp vụ Trust & Safety (Chống lừa đảo, đa cấp)

- Yêu cầu: Viết 1 file plan hoàn chỉnh cho nghiệp vụ ứng viên report doanh nghiệp hoặc tin tuyển dụng lừa đảo, đa cấp.
- Đã làm: Kiểm tra `CompanyController.cs`, `Candidate/DashboardController.cs`, `MinioStorageService.cs`; soạn plan đầy đủ 5 phần (hiện trạng, 5 trụ cột nghiệp vụ, schema mở rộng `Job_Reports` + `Report_Evidences` + `Entity_Blacklists`, kiến trúc `TrustSafetyService` + quyền `REPORT.BLACKLIST_COMPANY`, lộ trình 4 giai đoạn) tại `Docs/Trust_And_Safety_Reporting_Plan.md` và lưu artifact `trust_and_safety_reporting_plan.md`. Không sửa code sản phẩm.


## 2026-12-10 — Triển khai Nghiệp vụ Trust & Safety (Chống lừa đảo, Đa cấp & Bảo vệ Ứng viên)

- Yêu cầu: Triển khai plan `Trust_And_Safety_Reporting_Plan.md` kèm các góp ý: lưu bằng chứng MinIO qua biến môi trường, chỉ ứng viên đã apply trong 7 ngày mới được report Tin hoặc Công ty, cố định 9 case báo cáo + thêm Dashboard Báo cáo, thông số Auto-Quarantine động có phân quyền, và cảnh báo khẩn ứng viên đã apply trong 7 ngày.
- Đã làm:
  - Cấu hình & Core/DAL: Thêm `.env` (đưa vào `.gitignore`, load vào biến môi trường trong `Program.cs`, không ghi mật khẩu vào tài liệu/log); cập nhật `JobReport.cs` (hỗ trợ `TargetType`, `CompanyId`, `SuspectContact`, `TrustWeight`, `IsHighRisk`, `MatchedKeywords`, `ReviewedByUserId`, `ActionTaken`), thêm `ReportEvidence.cs`, `EntityBlacklist.cs`, `TrustSafetySetting.cs`, cập nhật `AppDbContext`, `IUnitOfWork`, `UnitOfWork`.
  - DbSeeder: Thêm `EnsureTrustSafetySchemaAndSeed` (DDL idempotent + backfill `CompanyId` + seed `Trust_Safety_Settings`) và bổ sung 3 quyền vào catalog (`ANALYTICS.REPORT`, `REPORT.BLACKLIST_COMPANY`, `REPORT.SETTINGS_MANAGE`).
  - BLL: Tạo `EvidenceMinioStorageService` (bucket cấu hình qua env var) và `TrustSafetyService` (9 case cố định, kiểm tra điều kiện 7 ngày sau apply, chống spam/ngày, chấm điểm `TrustWeight`, quét từ khóa rủi ro, Auto-Quarantine `UNDER_REVIEW`, xử lý 3 cấp độ, cảnh báo khẩn ứng viên trong 7 ngày, thống kê Dashboard, quản lý Blacklist & Settings); tích hợp kiểm tra Blacklist khi đăng ký NTD trong `AuthService.cs`.
  - Web & Views: Tạo `ReportEvidenceController` (stream ảnh bằng chứng qua quyền), `_ReportTargetModal.cshtml` dùng chung ở `/Job/Detail` & `/Company/Detail`, `Candidate/Dashboard/MyReports`, nâng cấp `Admin/JobReport` (Master–Detail gom nhóm `Index` + `TargetDetail` + `Settings`), thêm `Admin/Blacklist`, `Admin/Dashboard/ReportAnalytics` (Chart.js) và cập nhật menu `_PortalLayout.cshtml`.
- Kiểm tra: `dotnet build RMS.Web\RMS.Web.csproj --no-restore` đạt 0 Error(s); khởi chạy `RMS.Web` (`task-6541`) trên `https://localhost:50992` / `http://localhost:50993`, `DbSeeder` chạy thành công.


## 2026-12-10 — Thay thế `<select>` thuần bằng `<vc:dropdown>` trên các view Trust & Safety

- Yêu cầu: Sửa dropdown bị sai (đang dùng `<select>` thuần) trên trang `/Admin/JobReport`.
- Đã làm: Chuyển sang dùng ViewComponent `<vc:dropdown>` (`DropdownViewModel`) trong `Areas/Admin/Views/JobReport/Index.cshtml`, `Areas/Admin/Views/Blacklist/Index.cshtml` và `Views/Shared/_ReportTargetModal.cshtml`.
- Kiểm tra: Dừng daemon cũ, build lại `RMS.Web` và khởi chạy lại server.


## 2026-12-10 — Bổ sung bộ Seeder dữ liệu mẫu Trust & Safety (Báo cáo, Bằng chứng, Blacklist, Đơn ứng tuyển 7 ngày)

- Yêu cầu: Tạo dữ liệu ảo seeder xuống DB để test hệ thống, đặc biệt có dữ liệu tuyển dụng và báo cáo để test chức năng Report mới.
- Đã làm: Thêm `EnsureTrustSafetySampleDataSeed` (idempotent theo MST `0399887766`) trong `RMS.Web/DbSeeder.cs`: tạo 2 doanh nghiệp mẫu (`APPROVED` và `UNDER_REVIEW`), 3 tin tuyển dụng mẫu, đơn `Applications` trong 2–3 ngày gần nhất cho `candidate@test.com` (đạt điều kiện 7 ngày để test gửi report ngay), 14 bản ghi `Job_Reports` trải đều 14 ngày phủ đủ 9 lý do cố định, 2 ảnh bằng chứng PNG mẫu tại `wwwroot/uploads/evidences/` gắn `Report_Evidences`, và 3 mục `Entity_Blacklists` mẫu.
- Kiểm tra: Build `RMS.Web` và khởi chạy server để chạy `DbSeeder`.


## 2026-12-10 — Mở rộng Sub-categories full-width & tách riêng cột Requirements trên form Tạo/Sửa tin tuyển dụng

- Yêu cầu: Ở trang create tin tuyển dụng, đưa phần Ngành nghề & Chuyên môn con thành full-width, đẩy Địa điểm làm việc xuống dưới, và tách riêng Mô tả công việc với Yêu cầu ứng viên thành 2 trường độc lập cả dưới DB lẫn UI.
- Đã làm: Thêm `Requirements` vào `Job.cs`, DDL idempotent `ALTER TABLE dbo.Jobs ADD Requirements NVARCHAR(MAX) NULL` trong `DbSeeder.cs`, `JobDTO.cs`, `JobService.cs`, `EmployerJobFormViewComponent.cs`, `Employer/JobController.cs`, `Employer/Views/Job/Edit.cshtml`; cập nhật `Views/Shared/Components/EmployerJobForm/Default.cshtml` (Sub-categories full-width 3 cột, Địa điểm làm việc xuống hàng dưới, 2 textarea riêng `JobDescription` & `Requirements`) và hiển thị `Requirements` tại `Views/Job/Detail.cshtml` & `Areas/Employer/Views/Job/Detail.cshtml`.
- Kiểm tra: Build `RMS.Web` và khởi chạy lại server để chạy DDL `DbSeeder`.


## 2026-12-10 — Seed dữ liệu ứng tuyển ảo cho Tổng Công ty Thương mại và Xuất nhập khẩu Viettel

- Yêu cầu: Tạo dữ liệu ứng tuyển ảo cho `CÔNG TY TNHH MỘT THÀNH VIÊN TỔNG CÔNG TY THƯƠNG MẠI VÀ XUẤT NHẬP KHẨU VIETTEL`.
- Đã làm: Thêm `EnsureViettelMockApplicationsSeed` vào `RMS.Web/DbSeeder.cs` tạo đơn `Applications` trong 1–6 ngày gần nhất cho tối đa 4 tin của Viettel từ các ứng viên mẫu (gồm cả `candidate@test.com` để đủ điều kiện 7 ngày test Report).
- Kiểm tra: Build `RMS.Web` và khởi chạy server để chạy `DbSeeder`.


## 2026-12-11 — Commit & Push code lên repository

- Yêu cầu: Push code lên remote repository.
- Đã làm: Kiểm tra `git status -s` (xác nhận `.env` đã được `.gitignore` loại trừ), stage toàn bộ thay đổi, tạo commit và push lên branch hiện tại.


## 2026-12-11 — Khởi chạy lại dự án RMS.Web

- Yêu cầu: Khởi chạy lại dự án sau khi background tasks dừng do server restart.
- Đã làm: Khởi chạy lại `dotnet run --project RMS.Web\RMS.Web.csproj --no-build` và xác nhận server lắng nghe tại `https://localhost:50992` / `http://localhost:50993`.


## 2026-12-11 — Thiết kế lại Card Tin tuyển dụng (JobCard) theo mẫu mới

- Yêu cầu: Sửa lại giao diện card tin tuyển dụng bên phía website theo ảnh mẫu (badge sao cam góc logo, pill `HOT` phía trên tiêu đề, 2 pill xám lương/địa điểm, nút tim viền xanh tròn).
- Đã làm: Cập nhật `RMS.Web/Views/Shared/Components/JobCard/Default.cshtml` (variant `compact`).
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` và khởi chạy lại server.


## 2026-12-11 — Tách màu 2 pill Mức lương & Địa điểm trên JobCard

- Yêu cầu: Làm 2 pill mức lương và địa điểm trên card tin tuyển dụng khác màu nhau để tăng độ nhận diện.
- Đã làm: Cập nhật `RMS.Web/Views/Shared/Components/JobCard/Default.cshtml` (pill Lương dùng `bg-emerald-50 text-[#009643] font-bold`, pill Địa điểm dùng `bg-slate-100 text-slate-700`).
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` và khởi chạy lại server.


## 2026-12-11 — Sửa lỗi xếp hạng & hết hạn sớm `00:00:00` ở Đề xuất Tin (Curation)

- Yêu cầu: Sửa lỗi section Việc làm tốt nhất đưa tin mới lên đầu trong khi tin được đề xuất ưu tiên bị đẩy xuống dưới.
- Phát hiện: 3 bản ghi `JobPlacements` (`Id` 1, 2, 3) có `EndAt = 2026-12-11 00:00:00` do date picker chỉ gửi phần ngày, nên qua nửa đêm `SubscriptionMaintenanceHostedService` tự động tắt `IsActive = 0`.
- Đã làm: Thêm `NormalizeEndAt` trong `RMS.BLL/Services/CurationService.cs` để chuẩn hóa `EndAt` không có giờ thành `23:59:59`; cập nhật sắp xếp ưu tiên item có placement lên trước trong `RMS.Web/Controllers/HomeController.cs`; khôi phục `IsActive = 1, EndAt = 2026-12-11 23:59:59` cho 3 bản ghi bị ảnh hưởng trong DB.
- Kiểm tra: Build `RMS.Web` và khởi chạy lại server.


## 2026-12-11 — Giải đáp vị trí kết nối Database của dự án

- Yêu cầu: Hỏi phần kết nối DB của dự án nằm ở đâu.
- Đã làm: Kiểm tra và chỉ rõ 3 vị trí (`RMS.Web/appsettings.json`, `RMS.Web/Program.cs`, `RMS.DAL/AppDbContext.cs`), không sao chép thông tin xác thực vào log/tài liệu.


## 2026-12-11 — Tự động gỡ nhãn trên card khi hết thời gian đề xuất

- Yêu cầu: Các tin tuyển dụng khi hết thời gian đề xuất phải tự động bị gỡ nhãn trên card.
- Phát hiện: `HomeController.cs` và `JobController.cs` đang gán sẵn `IsHot = SalaryMax >= 40000000m`, khiến tin hết hạn đề xuất (hoặc chưa từng đề xuất) vẫn hiện nhãn `HOT` và huy hiệu sao cam nếu lương >= 40 triệu.
- Đã làm: Bỏ điều kiện tự gắn `IsHot` theo lương trong `HomeController.cs` và `JobController.cs`; `IsHot` và `BadgeText`/`BadgeColor` chỉ được lấy từ `bestPlacements`/`attrPlacements` còn hiệu lực.
- Kiểm tra: Build `RMS.Web` và khởi chạy lại server.


## 2026-12-11 — Nâng cấp bộ lọc chuyên nghiệp cho trang Tìm kiếm Việc làm (`/Job`)

- Yêu cầu: Làm lại bộ lọc ở trang `/Job` chuyên nghiệp hơn và gắn thêm Categories & Sub-categories vào.
- Đã làm: Mở rộng `JobFilterDto` (`SubCategoryIds`, `SortBy`) và `JobService.SearchPublicJobsAsync` (lọc đa chuyên môn, mức lương tối thiểu `SalaryMin`, sắp xếp `priority`/`newest`/`salary_desc`); cập nhật `JobController.Index`; thiết kế lại `Views/Job/Index.cshtml` với cây Accordion Ngành nghề & Chuyên môn con có ô tìm nhanh, `<vc:dropdown>` Địa điểm & Cấp bậc, pill chọn Mức lương & Hình thức, dải chip bộ lọc đang áp dụng và card clickable.
- Kiểm tra: Build `RMS.Web` và khởi chạy lại server.


## 2026-12-11 — Mở rộng kích thước sidebar bộ lọc trang `/Job`

- Yêu cầu: Làm sidebar bộ lọc trên trang `/Job` bự hơn để các thành phần bên trong có nhiều không gian hơn.
- Đã làm: Mở rộng container từ `max-w-7xl` lên `max-w-[1440px]` và tăng bề rộng sidebar từ `310px` lên `lg:w-[380px] xl:w-[400px]` trong `RMS.Web/Views/Job/Index.cshtml`.
- Kiểm tra: Dừng daemon cũ, build `RMS.Web` và khởi chạy lại server.


## 2026-12-11 — Thiết lập Docker & Docker Compose cho dự án

- Yêu cầu: Set up Docker Compose cho dự án.
- Đã làm: Tạo `.dockerignore`, `Dockerfile` (multi-stage .NET 8 SDK -> ASP.NET 8 runtime), `docker-compose.yml` (`sqlserver` + healthcheck, `rms-web` mount `wwwroot/uploads` & nạp `.env`, và `minio` dưới profile `local-storage`), cùng `.env.example` (không chứa thông tin xác thực thật).
- Kiểm tra: `docker compose config --quiet` và `docker compose --profile local-storage config --quiet` đều hợp lệ (exit 0). Chưa chạy `docker compose up --build`.


## 2026-12-11 — Tạo tài liệu hướng dẫn khởi chạy Docker Compose

- Yêu cầu: Viết thêm file Markdown hướng dẫn khởi chạy các compose.
- Đã làm: Tạo `Docs/DOCKER_COMPOSE_GUIDE.md` hướng dẫn cấu hình `.env`, 3 kịch bản chạy (`docker compose up -d --build`, `--profile local-storage`, rebuild riêng `rms-web`), bảng lệnh quản trị và xử lý sự cố (không ghi mật khẩu thật).


## 2026-12-11 — Commit & Push toàn bộ mã nguồn và cấu hình Docker Compose

- Yêu cầu: Push code lên remote repository.
- Đã làm: Cho phép theo dõi `.env.example` trong `.gitignore` (giữ `.env` ngoài Git), stage toàn bộ thay đổi, commit và push lên remote.


## 2026-12-11 — Tư vấn phương án tích hợp AI Chatbot Trợ lý (Area Admin)

- Yêu cầu: Đề xuất 5 phương án cho nghiệp vụ AI Chatbot kết nối dữ liệu tuyển dụng trên Area `Admin` (chọn model miễn phí, giới hạn token, bảo mật chống prompt phá hoại, phân quyền cho AI theo mô hình nhân viên NexusTalent, và phương án triển khai tổng thể).
- Đã làm: Tổng hợp đề xuất kiến trúc bám sát hệ thống PBAC (`PermissionService`), BLL services hiện hữu và `.env`; chưa sửa code sản phẩm, chờ người dùng chốt lựa chọn.


## 2026-12-11 — Lập Implementation Plan tích hợp AI Chatbot Trợ lý (Area Admin)

- Yêu cầu: Viết 1 file plan hoàn chỉnh (`/plan`) cho nghiệp vụ tích hợp AI Chatbot trên Area `Admin`.
- Đã làm: Tạo Implementation Plan artifact `admin_ai_assistant_plan.md` (`RequestFeedback: true`, `UserFacing: true`) gồm kiến trúc bảo mật Function Calling, mô hình giao quyền `UserPerm ∩ AiAllowedPerm`, schema 4 bảng `Ai_*`, cấu hình Gemini `gemini-2.5-flash` miễn phí trong `.env`, giới hạn token/rate limit và kế hoạch kiểm thử; chưa sửa code sản phẩm, chờ người dùng duyệt.


## 2026-12-11 — Cập nhật Plan AI Assistant (Dynamic Quota per Staff) & Giải đáp cơ chế đọc dữ liệu

- Yêu cầu: Giải thích model AI đọc dữ liệu trực tiếp ở SQL hay qua đâu, đồng thời bổ sung yêu cầu Admin có thể điều chỉnh & cấp thêm hạn mức token động cho từng nhân viên.
- Đã làm: Cập nhật `admin_ai_assistant_plan.md` (thêm `AiUserQuota` / `Ai_User_Quotas` cho phép chỉnh hạn mức riêng & cấp bonus token/lượt theo `UserId`) và giải thích cơ chế Function Calling qua BLL C# (không truy cập SQL trực tiếp). Chờ user duyệt để triển khai.


## 2026-12-11 — Bổ sung file hướng dẫn định tuyến cho AI (`ai_routing_guide.md`) vào Plan

- Yêu cầu: Làm rõ việc nhân viên không cần gõ tên hàm kỹ thuật và viết 1 file hướng dẫn cho AI biết dựa vào câu prompt lấy dữ liệu từ đâu/hàm nào.
- Đã làm: Cập nhật `admin_ai_assistant_plan.md` bổ sung `RMS.Web/App_Data/ai_routing_guide.md` (nạp vào `SystemInstruction` của Gemini) và làm rõ nhân viên chỉ chat tiếng Việt tự nhiên. Chờ user duyệt để triển khai.


## 2026-12-11 — Cập nhật Plan AI Assistant (SignalR Realtime & User tự thu hồi quyền AI)

- Yêu cầu: Hỏi công nghệ chat realtime trên ASP.NET và bổ sung việc user có thể tự điều chỉnh/thu hồi 1 số quyền truy cập của AI.
- Đã làm: Giải đáp dùng **SignalR** (đã có sẵn trong `Program.cs`) hoặc SSE; cập nhật `admin_ai_assistant_plan.md` thêm `AiChatHub.cs` (streaming realtime) và `RevokedAiPermissionsCsv` trong `Ai_User_Quotas` + `UpdateMyAiPermissions` để user tự thu hồi quyền AI. Chờ duyệt triển khai.


## 2026-12-11 — Giải đáp Database Schema & Cơ chế Lưu trữ Lịch sử Chat từng Nhân viên

- Yêu cầu: Hỏi database có cập nhật gì không và cách quản lý lưu trữ lịch sử chat của từng nhân viên.
- Đã làm: Giải thích rõ 5 bảng mới (`Ai_Conversations`, `Ai_Messages`, `Ai_Usage_Logs`, `Ai_Settings`, `Ai_User_Quotas`) + 2 quyền `AI.*` (không ảnh hưởng bảng cũ), và cơ chế phân tách lịch sử theo `UserId`, Sliding Window 8 tin nhắn, lưu trữ/xóa mềm và audit log cho SuperAdmin.


## 2026-12-11 — Triển khai Trợ lý AI Dữ liệu Tuyển dụng (Area Admin)

- Yêu cầu: Triển khai plan `admin_ai_assistant_plan.md` đã thống nhất.
- Đã làm:
  - Core & DAL: Tạo `AiConversation`, `AiMessage`, `AiUsageLog`, `AiSetting`, `AiUserQuota`; đăng ký vào `AppDbContext`, `IUnitOfWork`, `UnitOfWork`.
  - DbSeeder: Thêm `EnsureAiAssistantSchemaAndSeed` tạo 5 bảng + seed `Ai_Settings` mặc định, và bổ sung 2 quyền `AI.ASSISTANT_USE`, `AI.SETTINGS_MANAGE`.
  - BLL: Tạo `AiDtos.cs`, `GeminiAiProvider.cs` (Function Calling + đếm token), `AiToolExecutor.cs` (7 tool chỉ đọc kiểm tra 3 lớp quyền PBAC + user tự thu hồi quyền AI), `AiAssistantService.cs` (lịch sử theo `UserId`, Sliding Window 8 tin nhắn, quota ngày + bonus, rate limit RPM) và `RMS.Web/App_Data/ai_routing_guide.md`.
  - Web & SignalR: Tạo `AiChatHub` (`/signalr/ai-chat`), `AiAssistantController`, views `Index.cshtml` (chat realtime + modal thu hồi quyền AI) & `Settings.cshtml` (cấu hình toàn cục + cấp thêm quota từng nhân viên + audit log), cập nhật `Program.cs`, `_PortalLayout.cshtml` và `.env.example`.
- Kiểm tra: Build `RMS.Web` và khởi chạy server để chạy `DbSeeder`.


## 2026-12-11 — Giải đáp cơ chế cấu hình API Key AI

- Yêu cầu: Hỏi phần cấu hình API Key AI hiện hardcode hay Admin tự cấu hình trên giao diện được không.
- Đã làm: Giải đáp hiện tại đang đọc từ `.env` (không hardcode trong code) và đề xuất bổ sung ô nhập `Model` & `ApiKey` trực tiếp trên `/Admin/AiAssistant/Settings` (che giá trị cũ, fallback về `.env`) nếu user muốn. Chưa sửa code.


## 2026-12-11 — Giải đáp trường Nhóm module AI được phép đọc

- Yêu cầu: Xác nhận ý nghĩa của trường `Nhóm module AI được phép đọc` (`AllowedModuleGroupsCsv`).
- Đã làm: Giải thích chính xác cơ chế lọc ở `AiToolExecutor.IsToolAuthorized` đối với 3 nhóm dữ liệu (`ANALYTICS`, `MODERATION`, `CURATION_SUB`) kết hợp quyền PBAC của user. Không sửa code.


## 2026-12-11 — Bổ sung cấu hình API Key / Model AI & Checklist phân quyền AI lên giao diện Settings

- Yêu cầu: Chuyển phần cấp quyền nhóm module AI sang dạng checkbox như phân quyền user, và đưa phần cấu hình Gemini API Key lên giao diện `/Admin/AiAssistant/Settings`.
- Đã làm: Thêm `AiModel` & `ApiKey` vào `AiSetting.cs` và DDL `DbSeeder.cs`; cập nhật `GeminiAiProvider.cs` & `AiAssistantService.cs` ưu tiên đọc key/model từ DB (che key đã lưu, fallback về `.env`); cập nhật `AiAssistantController.cs` & `Settings.cshtml` với dropdown Model, ô nhập API Key bảo mật và 3 thẻ checkbox nhóm module (`ANALYTICS`, `MODERATION`, `CURATION_SUB`).
- Kiểm tra: Build `RMS.Web` và khởi chạy lại server.


## 2026-12-11 — Chuyển model mặc định Gemini sang `gemini-3.5-flash-lite`

- Yêu cầu: Xử lý lỗi Gemini API 404 (`models/gemini-2.5-flash is no longer available to new users`).
- Đã làm: Cập nhật model mặc định sang `gemini-3.5-flash-lite` trong `AiSetting.cs`, `AiUsageLog.cs`, `AiDtos.cs`, `GeminiAiProvider.cs`, `AiAssistantService.cs`, `Settings.cshtml`, `.env`, `.env.example` và cập nhật dòng `dbo.Ai_Settings` trong DB.
- Kiểm tra: Build `RMS.Web` và khởi chạy lại server.


## 2026-12-11 — Sửa lỗi Gemini 400 `missing thought_signature` trong Function Calling

- Yêu cầu: Xử lý lỗi `Function call is missing a thought_signature in functionCall parts` từ Gemini API.
- Đã làm: Thêm `RawModelContentPartsJson` trong `AiDtos.cs`, giữ nguyên mảng `parts` (kèm `thoughtSignature`) của phản hồi `model` trong `GeminiAiProvider.cs` và truyền lại ở lượt Function Calling tiếp theo trong `AiAssistantService.cs`.
- Kiểm tra: Build `RMS.Web` và khởi chạy lại server.

## 2026-12-11 — Giải thích lỗi Gemini API 503 (High Demand)
- Người dùng gặp thông báo `Gemini API trả lỗi (503): This model is currently experiencing high demand. Spikes in demand are usually temporary. Please try again later.`
- Đã kiểm tra `RMS.BLL/Services/GeminiAiProvider.cs` (`GenerateTurnAsync`): lỗi 400 `thought_signature` đã hết, lỗi 503 là quá tải tạm thời từ phía server Google Gemini và hiện chưa có cơ chế retry tự động khi gặp `503`/`429`.

## 2026-12-11 — Redesign UI /Admin/AiAssistant chuẩn ChatGPT/Gemini & bổ sung tool `get_recent_jobs`
- `RMS.BLL/Services/AiToolExecutor.cs`: Thêm quyền `JOB.VIEW` vào `ControllablePermissions`, khai báo và xử lý tool `get_recent_jobs` (lấy tin tuyển dụng mới nhất/tìm theo keyword/status kèm tên công ty, mức lương, địa điểm, hạn nộp, số lượt ứng tuyển).
- `RMS.Web/App_Data/ai_routing_guide.md`: Bổ sung ánh xạ câu hỏi về tin tuyển dụng mới nhất/danh sách việc làm sang `get_recent_jobs`.
- `RMS.Web/Areas/Admin/Views/AiAssistant/Index.cshtml`: Thiết kế lại giao diện theo phong cách ChatGPT/Gemini (sidebar thu gọn, luồng chat `max-w-3xl`, bỏ khung xám thô ở câu trả lời AI, render Markdown `.ai-markdown`, composer nổi bo tròn tự giãn chiều cao, nút copy).
- `dotnet build RMS.Web\RMS.Web.csproj --no-restore`: 0 Error(s).

## 2026-12-11 — Bổ sung danh sách Quyền lẻ AI (List Check) cho giao diện /Admin/AiAssistant/Settings
- `RMS.Core/Entities/AiSetting.cs`, `RMS.BLL/DTOs/AiDtos.cs`, `RMS.Web/DbSeeder.cs`: Thêm cột/thuộc tính `AllowedPermissionsCsv`.
- `RMS.BLL/Services/AiToolExecutor.cs`: Cập nhật `IsToolAuthorized` kiểm tra `allowedByGroup || allowedByDirect`.
- `RMS.BLL/Services/AiAssistantService.cs`, `RMS.Web/Areas/Admin/Controllers/AiAssistantController.cs`: Thêm `GetAllAiControllablePermissions()` và nhận `allowedPermissions` khi POST Settings.
- `RMS.Web/Areas/Admin/Views/AiAssistant/Settings.cshtml`: Hiển thị 2 phần giống trang phân quyền nhân viên (`Staff/Detail.cshtml`): (1) Nhóm quyền dữ liệu AI + (2) Bảng danh sách Quyền lẻ AI (tự động check & gắn nhãn `"Từ nhóm đã chọn"` khi tick nhóm).

## 2026-12-11 — Tăng độ tương phản & màu sắc khung tin nhắn trên /Admin/AiAssistant
- `RMS.Web/Areas/Admin/Views/AiAssistant/Index.cshtml`: Đổi khung tin nhắn người dùng sang `bg-blue-600 text-white shadow-sm`, khung trả lời AI sang `bg-slate-50 border border-slate-200` với văn bản `#0f172a` (`strong` `#020617`) để phân biệt trực quan và đạt độ tương phản cao hơn.

## 2026-12-11 — Bổ sung Popup Chat nhanh Trợ lý AI ở góc phải Area Admin
- `RMS.Web/Views/Shared/_AiQuickChatWidget.cshtml`: Tạo widget popup chat nhanh (nút nổi `Trợ lý AI`, panel `380-410px x 540px`, gợi ý prompt nhanh, Markdown renderer, nút tạo đoạn chat mới, nút mở trang đầy đủ `/Admin/AiAssistant?conversationId=...`, nút đóng).
- `RMS.Web/Views/Shared/_PortalLayout.cshtml`: Thay nút link `/Admin/AiAssistant` ở góc dưới phải bằng `<partial name="_AiQuickChatWidget" />`.

## 2026-12-11 — Security Recheck nghiệp vụ Chatbot AI Admin
- Đã kiểm tra mã nguồn `AiAssistantController.cs`, `AiChatHub.cs`, `AiAssistantService.cs`, `AiToolExecutor.cs`, `GeminiAiProvider.cs`, `Index.cshtml` và `_AiQuickChatWidget.cshtml`.
- Đã tổng hợp các lỗ hổng/rủi ro (Plaintext API Key trong DB & query string, Race condition vượt quota/RPM, thiếu giới hạn độ dài prompt, chưa check user active realtime trên SignalR/API, thiếu whitelist `AiModel` & permission CSV, Indirect Prompt Injection, Data Minimization, Audit log thay đổi cấu hình) kèm hướng khắc phục cụ thể.

## 2026-12-11 — Xuất tài liệu Bảo mật Chatbot AI (`Docs/AI_Chatbot_Security_Audit_And_Hardening.md`)
- Viết lại toàn bộ báo cáo kiểm tra bảo mật & hướng dẫn khắc phục theo ngôn ngữ dễ hiểu về nghiệp vụ kèm bảng lộ trình ưu tiên triển khai.

## 2026-12-11 — Triển khai Hardening Bảo mật cho Trợ lý AI Admin
- `RMS.BLL/RMS.BLL.csproj`, `RMS.BLL/Services/AiAssistantService.cs`, `RMS.Core/Entities/AiSetting.cs`, `RMS.Web/DbSeeder.cs`: Mã hóa `ApiKey` bằng `IDataProtectionProvider` (`ENC:`), tăng `NVARCHAR(1000)`, kiểm tra user `ACTIVE` & `!IsDeleted` realtime, khóa `SemaphoreSlim` theo `userId` chống Race Condition, giới hạn prompt tối đa 4.000 ký tự, whitelist `AiModel` & mã quyền, ghi `StaffAuditLogs` (`AI_SETTINGS_UPDATED`, `AI_QUOTA_UPDATED`).
- `RMS.BLL/Services/GeminiAiProvider.cs`: Chuyển `ApiKey` sang header `x-goog-api-key` thay vì query string `?key=` và validate `model` regex.
- `RMS.BLL/Services/AiToolExecutor.cs`: Gắn cờ `untrustedUserContent = true` cho dữ liệu bên ngoài (`get_pending_report_targets`, `get_pending_companies`, `get_recent_jobs`).
- `RMS.BLL/DTOs/AiDtos.cs`: Thêm `[MaxLength(4000)]` cho `AiChatRequestDto.Message`.

## 2026-12-11 — Khởi chạy lại dự án `RMS.Web`
- Đã khởi chạy lại `RMS.Web` (`task-7458`, `dotnet run --project RMS.Web\RMS.Web.csproj --no-build`), ứng dụng đang lắng nghe tại `https://localhost:50992` và `http://localhost:50993`.

## 2026-12-11 — Chuyển popup Xin cấp quyền sang trang /Admin/PermissionRequest/Create
- `RMS.Web/Areas/Admin/Controllers/PermissionRequestController.cs`: Thêm `Create()` GET và redirect về `Create` khi `Submit` lỗi.
- `RMS.Web/Areas/Admin/Views/PermissionRequest/Create.cshtml`: Tạo trang form chuẩn dùng `<vc:dropdown>` (`Searchable = true`) cho danh sách quyền, textarea lý do, số ngày cần, checkbox `CanDelegate`.
- `RMS.Web/Areas/Admin/Views/PermissionRequest/Index.cshtml`: Đổi nút `+ Gửi yêu cầu xin quyền` sang link `/Admin/PermissionRequest/Create` và gỡ modal popup cũ.

## 2026-12-11 — Tách ViewComponent `<vc:permission-matrix>` dùng chung cho Invite, Detail & PermissionRequest/Create
- `RMS.Web/ViewModels/PermissionMatrixViewModel.cs`, `RMS.Web/ViewComponents/PermissionMatrixViewComponent.cs`, `RMS.Web/Views/Shared/Components/PermissionMatrix/Default.cshtml`: Tạo component ma trận chọn quyền (hỗ trợ lọc nhanh theo tên/mã/cụm, nhóm quyền auto-check, cột `CanDelegate` tùy chọn).
- `RMS.Web/Areas/Admin/Views/Staff/Invite.cshtml`, `RMS.Web/Areas/Admin/Views/Staff/Detail.cshtml`: Thay thế HTML/Alpine trùng lặp bằng `<vc:permission-matrix>`.
- `RMS.Web/Areas/Admin/Views/PermissionRequest/Create.cshtml`, `RMS.Web/Areas/Admin/Controllers/PermissionRequestController.cs`: Chuyển chọn quyền xin cấp sang dạng checkbox list qua `<vc:permission-matrix>` và hỗ trợ submit nhiều quyền cùng lúc (`List<int> permissionIds`).

## 2026-12-11 — Giải đáp về `PermissionMatrixViewComponent` (ViewComponent vs Partial View)
- Đã giải thích rõ tên gọi (`PermissionMatrixViewComponent` / `<vc:permission-matrix>`) và sự khác nhau giữa ViewComponent với Partial View ở quy mô của khối chọn quyền này.

## 2026-12-11 — Giải đáp tái sử dụng `<vc:permission-matrix>` cho phân quyền AI
- Đã giải thích lý do hiện tại `/Admin/AiAssistant/Settings` chưa dùng chung `<vc:permission-matrix>` (khác kiểu khóa `int` vs `string`) và cách chuẩn hóa để dùng chung cho cả 4 màn hình.

## 2026-12-11 — Tích hợp `<vc:permission-matrix>` vào `/Admin/AiAssistant/Settings`
- `RMS.Web/ViewModels/PermissionMatrixViewModel.cs`, `RMS.Web/ViewComponents/PermissionMatrixViewComponent.cs`, `RMS.Web/Views/Shared/Components/PermissionMatrix/Default.cshtml`: Mở rộng hỗ trợ khóa chuỗi (`CustomItems`, `CustomGroups`, `SelectedGroupKeys`, `DirectPermissionKeys`, `DirectDelegateKeys`) trong khi vẫn giữ tương thích ngược cho Staff (`int Id`).
- `RMS.Web/Areas/Admin/Views/AiAssistant/Settings.cshtml`: Thay thế HTML/Alpine phân quyền AI riêng bằng `<vc:permission-matrix>`.

## 2026-12-11 — Sửa lỗi khoảng cách giữa Content và Sidebar ở các trang Area
- Đã quét toàn bộ các view trong `RMS.Web/Areas/` và gỡ `max-w-... mx-auto` ở container ngoài cùng tại `Areas/Admin/Views/PermissionRequest/Create.cshtml` và `Areas/Candidate/Views/Dashboard/InterviewInvitation.cshtml` để nội dung bám sát đồng bộ với sidebar giống các trang khác.

## 2026-12-11 — Sửa lỗi hiển thị checkbox `<vc:permission-matrix>` & bật cột Xin ủy quyền từng quyền
- `RMS.Web/Views/Shared/Components/PermissionMatrix/Default.cshtml`: Sửa lỗi `JsonSerializer.Serialize` sinh ngoặc kép làm gãy thuộc tính Alpine `x-if`/`:class`/`x-show` khiến các checkbox không hiển thị.
- `RMS.Web/ViewModels/PermissionMatrixViewModel.cs`, `RMS.Web/Areas/Admin/Views/PermissionRequest/Create.cshtml`, `RMS.Web/Areas/Admin/Controllers/PermissionRequestController.cs`: Thêm `DelegateColumnTitle`, bật `ShowDelegateColumn = true` cho từng quyền xin cấp, bỏ checkbox ủy quyền chung, và xử lý `delegatablePermissionIds` theo từng quyền trong `Submit`.

## 2026-12-11 — Khóa checked quyền & ủy quyền đã sở hữu trên /Admin/PermissionRequest/Create
- `RMS.Web/ViewModels/PermissionMatrixViewModel.cs`, `RMS.Web/ViewComponents/PermissionMatrixViewComponent.cs`, `RMS.Web/Views/Shared/Components/PermissionMatrix/Default.cshtml`: Thêm `LockedPermissionIds`/`LockedDelegateIds` để khóa `checked disabled` và gắn badge `Đã có`.
- `RMS.Web/Areas/Admin/Controllers/PermissionRequestController.cs`, `RMS.Web/Areas/Admin/Views/PermissionRequest/Create.cshtml`: Lấy `GetEffectivePermissions(CurrentUserId)` để đánh dấu khóa các quyền/ủy quyền nhân viên đã có, và cho phép xin bổ sung riêng `CanDelegate` nếu đã có quyền nhưng chưa có ủy quyền.

## 2026-12-11 — Gộp Yêu cầu Xin cấp quyền theo Phiếu (1 lần xin = 1 record) & Trang Chi tiết xét duyệt từng quyền
- `RMS.Core/Entities/PermissionRequest.cs`, `RMS.Web/DbSeeder.cs`: Thêm cột `BatchCode NVARCHAR(50) NULL`.
- `RMS.BLL/DTOs/StaffRbacDtos.cs`, `RMS.BLL/Services/IPermissionService.cs`, `RMS.BLL/Services/PermissionService.cs`: Thêm `PermissionRequestBatchDto`, `SubmitPermissionRequestBatch`, `GetPermissionRequestBatches`, `GetPermissionRequestBatchDetail`, `ReviewPermissionRequestBatch` (hỗ trợ duyệt một phần hoặc toàn bộ phiếu).
- `RMS.Web/Areas/Admin/Controllers/PermissionRequestController.cs`, `Index.cshtml`, `Detail.cshtml`: Hiển thị 1 dòng/phiếu ở cả 2 tab Admin & Nhân viên; click vào mở trang `Detail` để xem trạng thái từng quyền và xét duyệt từng quyền.

## 2026-12-11 — Tạo skill `security-recheck`
- `.agents/skills/security-recheck/SKILL.md`: Thiết lập quy trình 4 bước và Checklist 8 lớp bảo mật đặc thù cho dự án (Auth/Active Session, PBAC/Delegation, IDOR, Secrets/PII, Race Condition/Quota, File Upload/MinIO, XSS/CSRF/Injection, AI & Trust & Safety) kèm mẫu báo cáo kết hợp góc độ nghiệp vụ & kỹ thuật.

## 2026-12-11 — Bổ sung Lớp 9 (Form Validation & Action Rate Limit) vào skill `security-recheck`
- `.agents/skills/security-recheck/SKILL.md`: Thêm Lớp 9 kiểm tra toàn bộ `<form>` (ràng buộc checkbox tối thiểu, ràng buộc logic giữa các trường, phòng thủ 2 lớp Client + Server) và Rate Limit cho từng action nhạy cảm trong nghiệp vụ.

## 2026-12-11 — Giải đáp thuật ngữ chuyên môn cho bước Security Recheck
- Đã giải thích các thuật ngữ chuẩn trong ngành: `Security Code Review`, `Security Audit`, `Vulnerability Assessment / Pentest`, `Security Retest` và `Security Hardening`.

## 2026-12-11 — Đổi tên skill sang `security-code-review`
- Di chuyển `.agents/skills/security-recheck/SKILL.md` sang `.agents/skills/security-code-review/SKILL.md` và cập nhật `name: security-code-review`.

## 2026-12-11 — Security Code Review nhóm nghiệp vụ Nhân sự & Phân quyền (Area Admin)
- Đã rà soát toàn bộ `StaffController.cs`, `PermissionGroupController.cs`, `PermissionRequestController.cs`, `DelegationController.cs`, `RequirePermissionAttribute.cs`, `StaffService.cs`, `PermissionService.cs` và các View form theo chuẩn 9 lớp của skill `security-code-review`.
- Phát hiện 6 điểm cần gia cố: chống tự duyệt phiếu xin quyền (`Self-Approval`), check `Status == "ACTIVE"` ở các controller không gắn `[RequirePermission]`, chặn client-side khi chưa tick quyền + validate độ dài/khoảng ngày ở server, chặn tự khóa mình & sửa Super Admin, Rate Limit gửi mail mời/xin quyền, và `HtmlEncode` trong email mời.

## 2026-12-11 — Triển khai các bản vá Security Code Review nhóm Nhân sự & Phân quyền
- `RMS.BLL/Services/PermissionService.cs`: Thêm `IsActiveInternalStaff`, chặn tự duyệt phiếu (`Self-Approval`), chặn sửa quyền `SuperAdmin`, lọc ID hợp lệ, validate độ dài `<= 500` và ngày `1..365`.
- `RMS.BLL/Services/StaffService.cs`: Validate email bằng `MailAddress`, chặn tự khóa mình trong `ToggleStaffStatus`, `WebUtility.HtmlEncode` trong `SendInviteEmailAsync`.
- `RMS.Web/Program.cs`, `StaffController.cs`, `PermissionRequestController.cs`, `DelegationController.cs`: Thêm `AddMemoryCache()` và Rate Limit cho `Invite`, `ResendInvite`, `Submit`, `Delegate`.
- `PermissionRequest/Create.cshtml`, `Detail.cshtml`, `PermissionGroup/Detail.cshtml`, `Delegation/Index.cshtml`: Thêm chặn Client-side khi chưa chọn quyền và giới hạn `maxlength="500"` / `max="365"`.

## 2026-12-11 — Giải đáp nền tảng framework của dự án
- Đã xác nhận trong `RMS.Web/RMS.Web.csproj`: dự án dùng **ASP.NET Core MVC** trên **.NET 8 (`net8.0`)**, không phải ASP.NET (.NET Framework) cũ.

## 2026-12-11 — Tư vấn phương án chuyển đổi ASP.NET Core MVC (.NET 8) sang ASP.NET MVC 5 (.NET Framework)
- Đã phân tích các điểm khác biệt lớn về hạ tầng (`Program.cs` vs OWIN/`Global.asax`, EF Core vs EF6, `<vc:...>` ViewComponents/TagHelpers, SignalR Core vs SignalR 2, HostedServices, SDK `.csproj`) và đề xuất các phương án khả thi cho đồ án.

## 2026-12-11 — Lộ trình chuyển đổi toàn bộ dự án sang ASP.NET MVC 5 (.NET Framework 4.8)
- Đã kiểm tra máy có sẵn Visual Studio 2022 và MSBuild (`v4.0.30319`).
- Đã lập lộ trình 6 giai đoạn chuyển đổi sang Solution ASP.NET MVC 5 (.NET Framework 4.8) (EF6, OWIN Auth, Unity/Autofac DI, `@Html.Action`/`@Html.Partial` thay `<vc:...>`, `HttpPostedFileBase`, `MachineKey`, `MemoryCache`).

## 2026-12-11 — Lưu file Plan chuyển đổi sang ASP.NET MVC 5 (.NET Framework 4.8)
- `Docs/Migration_Core_To_AspNetMvc5_Plan.md`: Tổng hợp kiểm kê thực tế (51 Entities, 41 Controllers, 25 ViewComponents, 3 HostedServices, 1 SignalR Hub), bảng ánh xạ công nghệ .NET 8 → .NET 4.8 MVC 5, lộ trình 5 giai đoạn và các lưu ý kỹ thuật quan trọng (EF6, AJAX AntiForgeryToken, upload `Web.config`).

## 2026-12-11 — Kiểm tra cấu hình tạo Solution ASP.NET MVC 5 mới
- Đã kiểm tra ảnh màn hình Visual Studio `Configure your new project` (`ASP.NET Web Application (.NET Framework)`, `.NET Framework 4.7.2`) và hướng dẫn chỉnh `Location` ra ngoài `D:\`, đặt tên project Web rõ ràng (`RMS.Web`/`RMS2.Web`) và chọn template **MVC** + **No Authentication** ở bước tiếp theo.

## 2026-12-11 — Xác nhận khả năng làm việc đa thư mục (`D:\RMS2` và `D:\RecruitmentManagementSystem`)
- Đã giải thích rõ: agent vẫn đọc/đối chiếu code ở `D:\RecruitmentManagementSystem` và tạo/sửa/build Solution MVC 5 ở `D:\RMS2` bình thường.

## 2026-12-11 — Xác nhận Solution MVC 5 mới tại `D:\RMS2`
- Đã kiểm tra `D:\RMS2\RMS2.slnx` và `D:\RMS2\RecruitmentManagementSystem_Mvc5` (ASP.NET MVC 5.2.9 trên `.NET Framework 4.7.2`, NuGet packages đã restore sạch).


## 2026-12-12 — Hoàn tất chuyển đổi ASP.NET Core (.NET 8) sang ASP.NET MVC 5 (.NET Framework 4.7.2) tại D:\RMS2

- **Mục tiêu:** Chuyển toàn bộ dự án sang ASP.NET MVC 5 (.NET Framework 4.7.2) tại `D:\RMS2\RMS2.slnx` theo `Docs/Migration_Core_To_AspNetMvc5_Plan.md`, giữ nguyên `D:\RecruitmentManagementSystem` (.NET 8).
- **Đã hoàn thành:**
  - `RMS.Core`, `RMS.DAL` (EF 6.4.4), `RMS.BLL` target `net472`: dùng `ConfigurationManager.AppSettings` + `.env` (`AppConfigHelper`), `MachineKey.Protect`/`Unprotect` thay `IDataProtectionProvider`.
  - Hạ tầng Web `RecruitmentManagementSystem_Mvc5`: `Unity.Mvc5` (`UnityConfig`), `OWIN` Cookie + Google OAuth2 (`Startup.cs`), `RequirePermissionAttribute`, `ValidateJsonAntiForgeryTokenAttribute`, `AppMemoryCache`, `AdminAreaRegistration`/`EmployerAreaRegistration`/`CandidateAreaRegistration`, `RouteConfig` + binding redirects + `<globalization fileEncoding="utf-8" />` trong `Web.config`.
  - Chuyển toàn bộ 41 Controllers (11 Public/Root, 3 Candidate, 10 Employer, 17 Admin), 25 ViewComponent templates -> Partial Views, SignalR 2.4.3 (`AiChatHub`, `NotificationHub`, `SignalRRealtimeNotifier`), `DbSeeder`, `BackgroundJobsRunner`, và toàn bộ 127 Razor Views (loại bỏ `@inject`, `<vc:...>`, `asp-*` TagHelpers, C# 8/9 syntax trong Razor v3).
- **Kiểm tra thực tế:** Chạy `MSBuild.exe "D:\RMS2\RMS2.slnx" /p:Configuration=Debug /p:MvcBuildViews=true /t:Build /m /v:m` -> `Command exited with code 0` (**0 Error(s)** cho cả 4 projects và toàn bộ Razor Views).
- **Chưa chạy:** Chưa khởi chạy IIS Express / kiểm thử HTTP runtime trực tiếp trên `D:\RMS2`.

## 2026-12-12 — Đổi tên project Web MVC 5 thành RMS.Web

- Đổi tên thư mục, file `.csproj`, `RootNamespace`, `AssemblyName`, namespace trong `Global.asax`, `Startup.cs`, `App_Start/*`, `Areas/*/AreaRegistration.cs`, `Views/Web.config`, `Properties/AssemblyInfo.cs` và [RMS2.slnx](file:///D:/RMS2/RMS2.slnx) từ `RecruitmentManagementSystem_Mvc5` sang `RMS.Web`.
- Xóa DLL cũ `RecruitmentManagementSystem_Mvc5*` trong `D:\RMS2\RMS.Web\bin\`.
- Rebuild toàn solution `D:\RMS2\RMS2.slnx` với `/p:Configuration=Debug /p:MvcBuildViews=true /t:Rebuild`: thoát mã `0` (**0 Error(s)** cho cả 4 projects và toàn bộ Razor Views).

## 2026-12-12 — Chạy IIS Express & Kiểm test trình duyệt D:\RMS2\RMS.Web

- Khởi chạy IIS Express tại `http://localhost:57791/` (`D:\RMS2\RMS.Web`, daemon `task-8479`) và mở trình duyệt kiểm tra.
- Phát hiện & xử lý lỗi runtime thiếu DLL: bổ sung `System.ValueTuple.dll` (4.6.1 / 4.0.5.0) vào `D:\RMS2\packages\` + `RMS.Web\bin\` + `<Reference>` trong `RMS.Web.csproj`, và copy `Microsoft.Extensions.Logging.Abstractions.dll` vào `RMS.Web\bin\`.
- Kết quả trình duyệt sau khi sửa:
  - `/Auth/Login` và `/Auth/Register`: **HTTP 200 OK**, render đầy đủ giao diện NexusTalent, **0 lỗi console**, **0 lỗi network**.
  - `/`, `/Job`, `/Company`: **HTTP 500** (`SqlException` timeout tới `100.109.65.2,1433`); kiểm tra TCP tới `100.109.65.2:1433` trả về `False` (chưa kết nối được SQL Server từ xa/Tailscale).

## 2026-12-12 — Test trình duyệt các trang Public có DB sau khi bật Tailscale

- `100.109.65.2:1433` kết nối thành công (`reachable: True`).
- Trình duyệt kiểm tra thực tế trên `http://localhost:57791/`:
  - `/` (Home), `/Job`, `/Job?page=2`, `/Job/Detail/1013`, `/Company`, `/Company/Detail/18`: tất cả đều **HTTP 200 OK**, render đầy đủ giao diện, bộ lọc chuyên môn con, phân trang, dữ liệu chi tiết công việc & công ty, **0 lỗi ASP.NET YSOD**, **0 lỗi JS console**.
  - Ghi nhận nhỏ: 1 logo (`/media/logos/760557d5-403a-4c9e-9bc6-5eb04d676ad7.webp`) trả về `404`; job `1044` có chuỗi địa điểm bị lỗi font sẵn trong DB (`ToĂ n quá»‘c (Remote)`).
- Chưa test sâu các luồng sau đăng nhập (Candidate, Employer, Admin/AI SignalR).

## 2026-12-12 — Fix Layout paths trong toàn bộ Views cho ASP.NET MVC 5

- Khắc phục lỗi `The layout page "_AdminLayout" could not be found` trên `/Admin/Dashboard`: chuẩn hóa toàn bộ `Layout = "_AdminLayout" / "_CandidateLayout" / "_EmployerLayout" / "_Layout"` sang đường dẫn đầy đủ `~/Areas/.../Views/Shared/...cshtml` và `~/Views/Shared/_Layout.cshtml` trên tất cả `_ViewStart.cshtml` và views liên quan.

## 2026-12-12 — Fix toàn bộ lỗi runtime 3 Areas & xác minh E2E trên trình duyệt

- **Các lỗi runtime đã phát hiện & xử lý:**
  1. Chuẩn hóa đường dẫn `Layout` đầy đủ trong tất cả `_ViewStart.cshtml` và views (`~/Areas/.../Views/Shared/...cshtml`, `~/Views/Shared/_Layout.cshtml`).
  2. Bỏ `[Route(...)]` attribute gây 404 Area trên 4 Employer Controllers (`Dashboard`, `Employer`, `Calendar`, `Followers`) và map tập trung trong [EmployerAreaRegistration.cs](file:///D:/RMS2/RMS.Web/Areas/Employer/EmployerAreaRegistration.cs).
  3. Cấu hình `AntiForgeryConfig.UniqueClaimTypeIdentifier = ClaimTypes.NameIdentifier` trong [Global.asax.cs](file:///D:/RMS2/RMS.Web/Global.asax.cs) để `@Html.AntiForgeryToken()` hoạt động với OWIN `ClaimsIdentity`.
  4. Thay anonymous type trong `ViewBag.RecentApplications` của Employer `DashboardController` bằng [EmployerRecentApplicationItem.cs](file:///D:/RMS2/RMS.Web/Areas/Employer/ViewModels/EmployerRecentApplicationItem.cs) tránh `RuntimeBinderException`.
  5. Cập nhật [AppConfigHelper.cs](file:///D:/RMS2/RMS.BLL/Services/AppConfigHelper.cs) đọc thêm `appsettings.json` / `appsettings.Development.json` (và copy sang `D:\RMS2\RMS.Web\`), đồng thời sửa [MinioStorageService.cs](file:///D:/RMS2/RMS.BLL/Services/MinioStorageService.cs) đọc section `Minio:*` (fallback `MinioSettings:*`).
- **Kết quả test trình duyệt (`http://localhost:57791/`):**
  - **Admin Area (5/5):** `/Admin/Dashboard`, `/Admin/Staff`, `/Admin/EmployerRequest`, `/Admin/JobReport`, `/Admin/AiAssistant` (SignalR 2.4.3 `webSockets` kết nối thành công) → **HTTP 200 OK**, 0 lỗi.
  - **Employer Area (8/8):** `/Employer/Dashboard`, `/Employer/Job`, `/Employer/Job/Create`, `/Employer/Candidates`, `/Employer/CompanyProfile`, `/Employer/Calendar`, `/Employer/Member`, `/Employer/Subscription` → **HTTP 200 OK**, 0 lỗi.
  - **Candidate Area (6/6):** `/Candidate/Dashboard`, `/Candidate/Profile`, `/Candidate/Resume`, `/Candidate/Dashboard/AppliedJobs`, `/Candidate/Dashboard/SavedJobs`, `/JobAlert` → **HTTP 200 OK**, 0 lỗi.

## 2026-12-13 — Backup DB sang SQL Server local & cấu hình chuyển đổi DB linh hoạt

- Dùng `SqlPackage.exe` export toàn bộ schema & dữ liệu từ `100.109.65.2,1433` và import vào SQL Server local `dasdv\SQLEXPRESS` (DB `RecruitmentManagementSystem`: 51 bảng, 54 Users, 49 Jobs, 20 Companies).
- Bổ sung `LocalConnection` và key `DatabaseMode` (`Auto` / `Server` / `Local`) trong `RMS.Web/Web.config`, kèm `AppConfigHelper.GetActiveConnectionString()` trong `RMS.BLL/Services/AppConfigHelper.cs` (chế độ `Auto` tự động fallback sang `LocalConnection` nếu server chính mất kết nối).
- Rebuild `RMS2.slnx` đạt `0 Error(s)` và khởi chạy lại IIS Express tại `http://localhost:57791/`.

## 2026-12-13 — Gom nhóm RMS.BLL\Services theo 9 thư mục nghiệp vụ

- Sắp xếp 43 file trong `RMS.BLL\Services` vào 9 thư mục nhóm nghiệp vụ: `Auth`, `Candidate`, `Company`, `Recruitment`, `StaffRbac`, `AdminGrowth`, `TrustSafety`, `AiAssistant`, `Infrastructure` (giữ nguyên `namespace RMS.BLL.Services`).
- Build lại `RMS2.slnx` đạt `0 Error(s)` và khởi chạy lại IIS Express tại `http://localhost:57791/`.

## 2026-12-13 — Fix Google OAuth2 SameSite HTTP & lỗi MinIO ReadOnlyMemoryContent

- Thêm `SameSiteFallbackCookieManager` trong `RMS.Web/Startup.cs` để cookie correlation của OWIN Google OAuth2 dùng `SameSite=Lax` khi chạy `http://localhost:57791/`.
- Sửa `UploadFileAsync` (`MinioStorageService.cs`) và `UploadEvidenceAsync` (`EvidenceMinioStorageService.cs`) sang `PresignedPutObjectAsync` + `HttpClient` (`ByteArrayContent`) nhằm khắc phục triệt để lỗi `ObjectDisposedException: ReadOnlyMemoryContent` của `Minio 7.0.0` trên `.NET Framework 4.7.2`.
- Rebuild `RMS2.slnx` đạt `0 Error(s)` và khởi chạy lại IIS Express tại `http://localhost:57791/`.

## 2026-12-13 — Fix hiển thị ảnh MinIO qua /media/... trong IIS Express

- Sửa `GetFileStreamAsync` (`MinioStorageService.cs`) và `GetEvidenceStreamAsync` (`EvidenceMinioStorageService.cs`) dùng `PresignedGetObjectAsync` + `HttpClient` thay cho `GetObjectAsync`.
- Thêm `<system.webServer><modules runAllManagedModulesForAllRequests="true" /></system.webServer>` vào `RMS.Web/Web.config` để route `/media/...` có đuôi file (`.jpg`, `.png`, `.webp`, `.pdf`) đi qua MVC routing.
- Kiểm tra `/media/avatars/6f773028-d721-4257-b5ed-9f551baebea7.jpg` trả về `200 OK` (`image/jpeg`, `65747 bytes`).

## 2026-12-13 — Sửa toàn bộ 23 lỗi & bổ sung tính năng sau test tay (MVC 5)

- **Auth & Form UX:** Cho phép nhân viên nội bộ (`ADMIN` có `Internal_Staff_Profiles` trạng thái `ACTIVE`) đăng nhập nhanh Google; khóa nút/form khi submit (`js/form-guard.js`) và khôi phục dữ liệu đã nhập khi server báo lỗi; sửa lỗi thanh trắng trên popup (`_ModernControlsStyles.cshtml`).
- **Employer ATS & CV:** Cho phép `MediaController` phục vụ prefix `cvs/` và `resumes/`; sửa lỗi hiển thị Razor DynamicProxy trên `Candidates.cshtml` và `Subscription/Index.cshtml`; tắt cache/thêm `pageshow` reload để trạng thái `VIEWED` cập nhật ngay khi quay lại danh sách; mở rộng luồng ứng tuyển thêm `OFFERED` và `HIRED` kèm modal, email và ràng buộc DB `CK_Applications_Status`.
- **Trust & Safety, Penalty & Blacklist:** Chặn truy cập trực tiếp `/Job/Detail/{id}` với tin `BLOCKED`/`UNDER_REVIEW` hoặc công ty `BLOCKED`; cập nhật `TargetDetail.cshtml` (giải thích mức phạt, ẩn/hiện nút theo `JOB`/`COMPANY`, khóa nút khi đã phạt); thêm tab `Đang bị phạt` và `Kháng cáo` ở `/Admin/JobReport`; tạo trang `/Employer/Penalty` và bảng `Penalty_Appeals`; mở rộng kiểm tra Blacklist (`TAX_CODE`, `EMAIL`, `EMAIL_DOMAIN`, `PHONE_ZALO`) trong `AuthService` và `TrustSafetyService`.
- **Admin & Employer RBAC:** Sửa `PermissionMatrix/Default.cshtml` tương thích với `PermissionRequest/Create`; sửa casing JSON camelCase ở `EmployerRequestController.Detail` & `VerifyTaxCode` để popup hiện đúng trạng thái OTP và nút Duyệt/Từ chối; thêm `(meta)` vào sidebar `"Điều phối & Gói dịch vụ (meta)"`; nâng cấp phân quyền thành viên Employer sang checkbox chi tiết (`PermissionsJson` trên `Company_Members` + `EmployerPermissionCatalog`).
- **Public & Candidate:** Xóa `@Html.AntiForgeryToken()` bị lặp và sửa SVG sao trong `CompanyReview/Create.cshtml` và `JobAlert/Create.cshtml`; sửa `x-data` JSON escape + `credentials: 'same-origin'` ở `Company/Detail.cshtml`; thêm trang xem đánh giá công ty `/Employer/Review`.
- **Kiểm tra:** `MSBuild.exe RMS2.slnx /p:Configuration=Debug /p:MvcBuildViews=true` đạt **0 Error(s)**; IIS Express chạy tại `http://localhost:57791/` với `/`, `/Auth/Login`, `/Job`, `/Company` đạt **HTTP 200 OK**. Các trang cần đăng nhập (`/Admin/*`, `/Employer/*`, `/Candidate/*`) chưa test E2E qua browser trong phiên này.
- **Fix Chatbot AI (2026-12-13):** Sửa lỗi `_AiQuickChatWidget.cshtml` và `AiAssistant/Index.cshtml` gửi AntiForgeryToken ở header thay vì form body `__RequestVerificationToken` (làm MVC 5 `[ValidateAntiForgeryToken]` báo lỗi 500); chuẩn hóa JSON `camelCase`/`PascalCase` giữa `AiAssistantController.SendMessage`, `AiChatHub` (SignalR) và JS; bỏ qua `form-guard.js` trên `#aiPromptForm` và `#aiQuickForm`. Rebuild `RMS2.slnx` (`/p:MvcBuildViews=true`) đạt **0 Error(s)** và khởi chạy lại IIS Express.
- **Tên nhân viên trên góc phải Admin (2026-12-13):** Cập nhật `_PortalLayout.cshtml` và `_Layout.cshtml` để lấy `FullName` từ `InternalStaffProfiles` khi user có role `ADMIN` (chỉ giữ `"Administrator"` cho Root Admin không có staff profile).
- **Trang 404 tùy chỉnh (2026-12-13):** Tạo `ErrorController.cs`, `Views/Error/NotFound.cshtml`, thêm route catch-all `NotFoundCatchAll` trong `RouteConfig.cs` và xử lý `Application_Error`/`Application_EndRequest` trong `Global.asax.cs`. Build `RMS.Web.csproj` (`/p:MvcBuildViews=true`) đạt **0 Error(s)**.
- **Tinh chỉnh vòng đời ứng tuyển theo sơ đồ (2026-12-13):** Ràng buộc ở `ApplicationService.UpdateApplicationStatusAsync` và `CandidateDetail.cshtml` chỉ cho phép NTD bấm **Gửi Offer** (`OFFERED` / *Offer đang chờ*) sau ngày giờ phỏng vấn (`InterviewTime`), bổ sung bước Ứng viên phản hồi Offer (`RespondToOfferAsync` + `Candidate/Dashboard/RespondOffer` + UI ở `AppliedJobs.cshtml`): **Đồng ý Offer** → `HIRED` (*Hoàn thành*), **Không đồng ý** → `REJECTED` (*Loại*).
- **Chuẩn hóa bảng Job_Offers (2026-12-13):** Tạo bảng `dbo.Job_Offers` trên cả 2 DB, entity `JobOffer.cs`, `SendStructuredOfferAsync` và form Offer chi tiết (Lương + Gross/Net, số ngày/tuần 1-7, khung giờ, hình thức Onsite/Hybrid/Remote, địa điểm + nút dùng địa chỉ công ty, phòng ban, loại vị trí + tự ẩn/null thời gian thử việc khi chọn Nhân viên chính thức, thời hạn HĐ, người quản lý, ngày bắt đầu, hạn phản hồi, phúc lợi, file đính kèm `.pdf/.doc/.docx`).
- **Thông báo công ty đang theo dõi & gộp quản lý vào `/JobAlert` (2026-12-13):** Bổ sung `NotifyCompanyFollowersAsync` trong `JobService` (gửi cả in-app `Notifications` và email khi công ty đăng tin mới hoặc mở lại tin `PUBLISHED`); nâng cấp `JobAlertController.Index` và `Views/JobAlert/Index.cshtml` thành 2 tab tách biệt: **Thông báo theo Tiêu chí (Job Alert)** và **Thông báo từ Công ty Theo dõi**.
- **Sửa link mời thành viên & Security Code Review nghiệp vụ Mời nhân viên Employer (2026-12-13):** Thay URL hardcode `https://localhost:50992/Auth/Login` bằng `App:BaseUrl` (`http://localhost:57791`) ở `CompanyMemberService.cs`, `BackgroundJobsRunner.cs`, `Web.config`; bổ sung kiểm tra `company.Status == "APPROVED"`, `existingUser.Status == "ACTIVE"`, quyền `EMP_MEMBER.MANAGE` chống leo thang đặc quyền của `HR_MANAGER`, `HtmlEncode` nội dung email và mật khẩu tạm CSPRNG 12 ký tự.
- **Clean code sau đợt fix (2026-12-13):** Gỡ biến thừa `roleSubtitle` (`CS0219`) trong `_PortalLayout.cshtml`, xóa các chỉ thị `using` trùng lặp (`CS0105`) ở các controller đã sửa, trích xuất helper `ValidateOfferEligibility` dùng chung trong `ApplicationService.cs`.
