# Kế hoạch nâng cấp Nghiệp vụ Thống kê & Phân tích — Admin Dashboard

## 1. Bối cảnh & Mục tiêu
Hiện tại [DashboardController.cs](file:///d:/RecruitmentManagementSystem/RMS.Web/Areas/Admin/Controllers/DashboardController.cs) mới chỉ tính 6 con số đếm đơn giản và 2 danh sách 5 dòng mới nhất, chưa khai thác được kho dữ liệu liên kết giữa **Nhà tuyển dụng (`Companies`, `Company_Members`, `Company_Reviews`)**, **Ứng viên (`Candidates`, `Candidate_Cvs`, `Candidate_Skills`, `Candidate_CareerExpectations`, `Candidate_Job_Alerts`)**, và **Việc làm – Ứng tuyển (`Jobs`, `Applications`, `Job_Categories`, `Job_Locations`, `Job_Reports`)**.

Kế hoạch này chuẩn hóa hệ thống **5 nhóm nghiệp vụ phân tích chuyên sâu** giúp Admin nắm bắt sức khỏe sàn tuyển dụng theo thời gian thực và đưa ra quyết định vận hành chính xác.

---

## 2. Kiến trúc dữ liệu & Luồng xử lý

```mermaid
flowchart LR
    DB[("SQL Server\nUsers, Companies, Candidates\nJobs, Applications, Reports")] --> SVC["IAdminAnalyticsService\n(RMS.BLL)"]
    SVC --> VM["AdminDashboardAnalyticsViewModel\n(KPI + Chart Series + Top Lists)"]
    VM --> CTRL["DashboardController.Index(range)\n(7d / 30d / 90d / all)"]
    CTRL --> VIEW["Dashboard/Index.cshtml\n(KPI Cards + Chart.js + Tables)"]
```

---

## 3. Chi tiết 5 nhóm nghiệp vụ thống kê Dashboard

### Nhóm 1: Chỉ số Tăng trưởng & Tổng quan Sàn (Executive KPIs + So sánh kỳ trước)
Thay vì chỉ hiển thị tổng cộng dồn, mỗi thẻ KPI bổ sung **tăng trưởng so với kỳ trước (`+X%` / `-X%` trong 7/30/90 ngày)** và link drill-down thẳng tới trang quản lý:
1. **Ứng viên & Mức độ sẵn sàng tìm việc:** Tổng ứng viên, số ứng viên mới trong kỳ, tỷ lệ bật tìm việc (`JobSearchStatus == true`), số ứng viên đã có ít nhất 1 CV (`Candidate_Cvs`).
2. **Doanh nghiệp & Tỷ lệ kích hoạt:** Tổng DN, tỷ lệ DN đã duyệt (`APPROVED`), số DN đang chờ duyệt (`PENDING`) cần xử lý ngay.
3. **Tin tuyển dụng đang hoạt động:** Tin `PUBLISHED` còn hạn, số tin mới đăng trong kỳ, số tin sắp hết hạn trong 7 ngày tới.
4. **Hồ sơ ứng tuyển (`Applications`):** Tổng đơn trong kỳ, trung bình số đơn/tin tuyển dụng (đo độ sôi động của sàn).
5. **Tác vụ tồn đọng cần Admin xử lý ngay (Action Center):** `Companies.Status == PENDING` + `JobReports.Status == PENDING`.

---

### Nhóm 2: Phân tích Phễu Tuyển dụng & Tỷ lệ Chuyển đổi (Recruitment Funnel)
Khai thác bảng `Applications` và `Application_Histories` để đo chất lượng kết nối giữa NTD và Ứng viên trên toàn sàn:
- **4 tầng phễu:**
  1. `PENDING` (Mới nộp)
  2. `VIEWED` (NTD đã xem CV) → Đo **Tỷ lệ NTD phản hồi xem CV** (`(VIEWED + INTERVIEW + REJECTED) / Total`)
  3. `INTERVIEW` (Mời phỏng vấn) → Đo **Tỷ lệ chuyển đổi sang phỏng vấn** (`INTERVIEW / Total`)
  4. `REJECTED` (Từ chối)
- **Thời gian phản hồi trung bình của NTD:** Tính từ `Applications.AppliedAt` tới lần chuyển trạng thái đầu tiên trong `Application_Histories` (giúp Admin phát hiện doanh nghiệp "treo" CV ứng viên quá lâu).
- **Biểu đồ Xu hướng theo ngày (Time-Series Line Chart):** Số **Tin tuyển dụng mới**, **Đơn ứng tuyển mới**, và **Người dùng mới** theo từng ngày trong 30 ngày gần nhất.

---

### Nhóm 3: Phân tích Cung – Cầu Thị trường (Supply vs. Demand Analytics)
Kết hợp dữ liệu **Jobs (Cầu)** và **Candidates / CareerExpectations / Skills (Cung)** — đây là phần phân tích giá trị nhất của sàn:
1. **Top Ngành nghề (`Categories`):** So sánh **Số tin đang tuyển** vs **Số đơn ứng tuyển** vs **Số ứng viên kỳ vọng ngành đó (`Candidate_CareerExpectations.DesiredCategoryId`)** → chỉ ra ngành nào đang "khát nhân sự" (nhiều job, ít đơn) và ngành nào cạnh tranh cao.
2. **Top Khu vực / Địa điểm (`Locations`):** Phân bố việc làm & ứng viên theo tỉnh/thành (`TP. HCM`, `Hà Nội`, `Đà Nẵng`, `Remote`...).
3. **Top Kỹ năng được tìm kiếm (`Candidate_Skills`):** Thống kê 10 kỹ năng phổ biến nhất từ hồ sơ ứng viên.
4. **Phân tích Mức lương & Hình thức làm việc:**
   - Tỷ lệ `FULL_TIME` / `PART_TIME` / `REMOTE`.
   - Mức lương chào tuyển trung bình của NTD (`Jobs.SalaryMin`–`SalaryMax`) vs Mức lương kỳ vọng trung bình của Ứng viên (`Candidate_CareerExpectations.DesiredSalaryMin`–`DesiredSalaryMax`).

---

### Nhóm 4: Bảng xếp hạng Hiệu quả & Chất lượng Đối tác (Top Performers)
- **Top 5 Doanh nghiệp tuyển dụng tích cực nhất:** Xếp theo số lượng tin `PUBLISHED`, tổng số CV nhận được, và tỷ lệ phản hồi CV (`VIEWED`/`INTERVIEW`).
- **Top 5 Tin tuyển dụng thu hút nhiều ứng viên nhất:** Kèm công ty, mức lương, số đơn nộp và tỷ lệ mời phỏng vấn.
- **Top 5 Doanh nghiệp có điểm đánh giá (`Company_Reviews`) cao nhất / thấp nhất:** Giúp Admin theo dõi uy tín doanh nghiệp trên sàn.

---

### Nhóm 5: Giám sát An toàn, Vi phạm & Xuất Báo cáo (Moderation & Export)
- **Thống kê Báo cáo Vi phạm (`Job_Reports`):** Phân bố theo lý do (`FRAUD`, `FEES`, `INACCURATE`, `INAPPROPRIATE`, `EXPIRED`) và tỷ lệ xử lý (`PENDING` / `RESOLVED` / `DISMISSED`).
- **Cảnh báo nhanh:** Liệt kê các công ty có nhiều tin bị báo cáo vi phạm hoặc các tin sắp hết hạn/bị khóa.
- **Bộ lọc thời gian & Xuất báo cáo:** Chọn khoảng thời gian (`7 ngày`, `30 ngày`, `90 ngày`, `Tất cả`) trên Dashboard và nút **Xuất báo cáo CSV/Excel** tổng hợp các chỉ số để phục vụ báo cáo định kỳ.

---

## 4. Đề xuất triển khai kỹ thuật (Proposed Changes)

### Tầng BLL (`RMS.BLL`)
- `[NEW]` `DTOs/AdminAnalyticsDTOs.cs`: Các DTO cho KPI tăng trưởng, Funnel, Supply/Demand theo Category & Location, Time-series theo ngày, Top Companies/Jobs, Violation Breakdown.
- `[NEW]` `Services/IAdminAnalyticsService.cs` & `Services/AdminAnalyticsService.cs`: Tổng hợp dữ liệu sạch sẽ bằng LINQ/EF Core theo bộ lọc thời gian (`days = 7 | 30 | 90 | 0`).

### Tầng Web (`RMS.Web`)
- `[MODIFY]` `Program.cs`: Đăng ký `AddScoped<IAdminAnalyticsService, AdminAnalyticsService>()`.
- `[MODIFY]` `Areas/Admin/Controllers/DashboardController.cs`: Nhận tham số `int days = 30`, gọi `IAdminAnalyticsService.GetDashboardAnalyticsAsync(days)`, và thêm action `ExportCsv(int days = 30)`.
- `[MODIFY]` `Areas/Admin/Views/Dashboard/Index.cshtml` + ViewComponents biểu đồ (dùng **Chart.js** qua CDN, giữ đúng chuẩn Tailwind & ViewComponents):
  - Thanh filter thời gian (`7 ngày` / `30 ngày` / `90 ngày` / `Toàn thời gian`) + nút **Xuất CSV**.
  - Hàng KPI Cards (có % tăng trưởng + link nhanh).
  - Hàng biểu đồ 1: **Xu hướng 30 ngày** (Line Chart: Tin mới / Đơn ứng tuyển / Đăng ký mới) + **Phễu tuyển dụng** (Funnel/Bar Chart).
  - Hàng biểu đồ 2: **Cung – Cầu theo Ngành nghề** (Grouped Bar Chart) + **Phân bố Địa điểm & Hình thức làm việc** (Doughnut Chart).
  - Hàng bảng xếp hạng: **Top Doanh nghiệp nổi bật**, **Top Tin tuyển dụng hot**, và **Thống kê Báo cáo Vi phạm**.

---

## 5. Câu hỏi cần bạn chốt trước khi code (Open Questions)

> [!IMPORTANT]
> 1. Bạn muốn giữ Dashboard gọn thành **1 trang tổng hợp** với bộ lọc `7d / 30d / 90d / Tất cả` (như đề xuất trên), hay tách thêm tab con (vd: *Tổng quan*, *Thị trường Cung-Cầu*, *Kiểm duyệt & An toàn*)?
> 2. Về thư viện vẽ biểu đồ trên giao diện: dùng **Chart.js (CDN)** (nhẹ, dễ custom màu Bordeaux/Emerald khớp theme hiện tại) hay bạn có yêu cầu thư viện khác?
> 3. Bạn có muốn nút **Xuất báo cáo CSV** ngay trên Dashboard không?
