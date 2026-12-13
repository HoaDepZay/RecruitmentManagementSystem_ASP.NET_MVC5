# E. Dữ liệu và schema

Nguồn: `RMS.Core/Entities`, `RMS.DAL/AppDbContext.cs`, `db.sql`, `Docs/candidate_centric_migration.sql`. [DATABASE_SCHEMA.md](DATABASE_SCHEMA.md) liệt kê **toàn bộ property scalar/annotation của 25 entity**, các CREATE TABLE gốc và index migration. Chưa introspect DB thực tế; không coi entity, DDL và database đang chạy là cùng một schema.

## Nhóm bảng

| Nhóm | Bảng map từ entity |
| --- | --- |
| Danh mục | Categories, Locations, Levels |
| Auth | Users, User_Otps, User_RefreshTokens |
| Doanh nghiệp | Companies, Company_Members |
| Ứng viên/CV | Candidates, Candidate_Cvs, Candidate_Skills, Candidate_Experiences, Candidate_Educations |
| Tin | Jobs, Job_Categories, Job_Locations, Saved_Jobs |
| ATS | Applications, Application_Histories |
| Thông báo/kiểm duyệt | Notifications, Job_Reports |
| Candidate mở rộng | Candidate_JobAlerts, Company_Reviews, Candidate_FollowedCompanies, Candidate_CareerExpectations |

`db.sql` có 24 CREATE TABLE; thiếu Job_Reports dù có entity/context/controller. Migration candidate-centric tạo 4 bảng mở rộng cũng đã có trong db.sql; không chạy cả hai nguyên trạng trên cùng DB vì trùng CREATE TABLE. Các ALTER Candidates trong migration đang là comment.

## Quan hệ chính

```mermaid
erDiagram
    Users ||--o| Candidates : profile
    Users ||--o{ Company_Members : membership
    Companies ||--o{ Company_Members : members
    Companies ||--o{ Jobs : publishes
    Candidates ||--o{ Candidate_Cvs : owns
    Candidates ||--o{ Applications : submits
    Jobs ||--o{ Applications : receives
    Candidate_Cvs ||--o{ Applications : attached
    Applications ||--o{ Application_Histories : history
    Candidates ||--o{ Candidate_FollowedCompanies : follows
    Companies ||--o{ Candidate_FollowedCompanies : followers
    Candidates ||--o{ Company_Reviews : writes
    Companies ||--o{ Company_Reviews : reviewed
    Candidates ||--o| Candidate_CareerExpectations : expects
```

Quan hệ 0/1 profile/expectation phản ánh UNIQUE trong DDL; EF Candidate→User cấu hình WithMany và không khai báo đầy đủ UNIQUE ở model. Job-category, job-location, saved-job, member và followed-company dùng khóa ghép. Locations/Category được tham chiếu tùy chọn ở alert/expectation; Job có LevelId tùy chọn.

## Constraint và index

- DDL unique: Users.Email, User_RefreshTokens.Token, Companies.TaxCode, Candidates.UserId, Applications(JobId,CandidateId), Company_Reviews(CandidateId,CompanyId), Candidate_CareerExpectations.CandidateId.
- PK ghép: Company_Members(CompanyId,UserId), Job_Categories(JobId,CategoryId), Job_Locations(JobId,LocationId), Saved_Jobs(CandidateId,JobId), Candidate_FollowedCompanies(CandidateId,CompanyId).
- CHECK: role/status user, role membership, status company/job/application/review, job type và rating 1–5; chi tiết DDL ở schema appendix. Nhiều string/decimal annotation không tương đương toàn bộ constraint SQL.
- Migration có index candidate/active alert; company/candidate/status review; hai phía follow; candidate expectation. `db.sql` không chép các CREATE INDEX này. Chưa xác nhận index đã được triển khai.
- Một User/một Company chỉ được kiểm tra ở service; DDL vẫn cho nhiều CompanyId trên cùng UserId, không ngăn race condition bằng UNIQUE UserId.

## Lưu/cập nhật/xóa

EF initializer bị tắt (`Database.SetInitializer(null)`); build không tạo/update DB. Không có EF migration chain chạy tự động. `UnitOfWork.Complete` gọi SaveChanges; nhiều use case có nhiều lần commit. Không có giao dịch DB + SMTP + MinIO nguyên tử.

Users/Companies/Candidates/Jobs/CVs/Applications có soft-delete flag; bảng liên kết như membership/follow/saved có xóa thật. GetAll không tự filter IsDeleted; mỗi caller phải lọc. Candidate skills trong form update bị remove và tạo lại; không có version column/concurrency token được thấy.

CV DB giữ MinIO object key (`cvs/...`); avatar/logo/license có thể là `/media/...`, URL ngoài hoặc legacy URL; không giả định mọi FileUrl là HTTP. CV Delete hiện thử xóa object thật trước soft-delete record, không kiểm tra CV đã gắn Application; cần xác nhận chính sách giữ hồ sơ đã nộp.

CreatedAt/UpdatedAt không đồng nhất: domain thường DateTime.Now, token/OTP UtcNow, SQL DEFAULT GETDATE. Chưa có timezone chuẩn toàn hệ thống. Không tự đổi sang UTC nếu chưa đánh giá dữ liệu cũ.

## Khác biệt cần giải quyết trước bootstrap

Entity Company có Phone, ContactName, RejectionReason, CompanySize, Description, Industry, WorkArea, social links; entity Job có EducationLevel/ExperienceRequired/WorkProvince/WorkWard; expectation có DesiredProvince/DesiredWard — các cột này không có trong CREATE TABLE tương ứng ở db.sql. Admin ghi Jobs.Status=BLOCKED nhưng CHECK gốc chỉ nhận PUBLISHED/CLOSED/EXPIRED. EF tắt cascade nhiều quan hệ trong khi DDL Job_Categories/Job_Locations đặt ON DELETE CASCADE.

Chưa có bằng chứng script nâng schema tất cả phần trên. Cần lấy schema export đã loại dữ liệu/credentials từ DB được phép, so sánh và tạo migration riêng trước khi agent mới coi db.sql là môi trường tái lập hoàn chỉnh. Không tự chạy seed để lấp khoảng trống schema.
