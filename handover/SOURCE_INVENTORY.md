# Kiểm kê file ở thời điểm bắt đầu

Baseline trước khi tạo bộ bàn giao: 442 file, không gồm `.git`, `.vs`, `bin`, `obj`, `packages`, `node_modules`. Có cả một số file ignored/local; không đồng nghĩa tất cả nằm trong Git. Không chép nội dung private config. File binary chỉ kiểm kê, chưa phân tích như source.

Mỗi file C#/Razor/JS được quét văn bản để lập bề mặt cấu trúc, dependency và UI. Các luồng nghiệp vụ trọng tâm được đọc và đối chiếu sâu trong tài liệu A–J. Đây không phải cam kết đã kiểm chứng từng nhánh hoặc từng pixel.

| File | Bytes | Dòng văn bản | Bề mặt được trích xuất |
| --- | --- | --- | --- |
| `.agents/skills/aspnetcore-run-rebuild/SKILL.md` | 4758 | 38 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `.agents/skills/aspnetcore-ui-standard/SKILL.md` | 3194 | 43 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `.agents/skills/project-architecture/SKILL.md` | 3034 | 52 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `.agents/skills/ux-ui-mastery/SKILL.md` | 4734 | 47 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `.gitignore` | 184 | — | Binary hoặc file khác; chỉ kiểm kê |
| `db.sql` | 11313 | 299 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `Desgin/LichSuTuyenDuVaHoSo/code.html` | 57924 | — | Binary hoặc file khác; chỉ kiểm kê |
| `Desgin/LichSuTuyenDuVaHoSo/screen.png` | 301678 | — | Binary hoặc file khác; chỉ kiểm kê |
| `Desgin/nexus_talent_ats/DESIGN.md` | 13977 | 287 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `Desgin/nexustalent_logo/code.html` | 732 | — | Binary hoặc file khác; chỉ kiểm kê |
| `Desgin/nexustalent_logo/screen.png` | 6879 | — | Binary hoặc file khác; chỉ kiểm kê |
| `Desgin/QuanLyTinTuyenDung/code.html` | 47863 | — | Binary hoặc file khác; chỉ kiểm kê |
| `Desgin/QuanLyTinTuyenDung/screen.png` | 355178 | — | Binary hoặc file khác; chỉ kiểm kê |
| `Desgin/QuanLyUngVien/code.html` | 55803 | — | Binary hoặc file khác; chỉ kiểm kê |
| `Desgin/QuanLyUngVien/screen.png` | 409837 | — | Binary hoặc file khác; chỉ kiểm kê |
| `Desgin/TiemViecVaUngTuyen/code.html` | 45759 | — | Binary hoặc file khác; chỉ kiểm kê |
| `Desgin/TiemViecVaUngTuyen/screen.png` | 386476 | — | Binary hoặc file khác; chỉ kiểm kê |
| `Docs/ArchitectureTechnical.md` | 7049 | 83 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `Docs/BaoCaoTienDo-Nhom7.md` | 18102 | 189 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `Docs/candidate_centric_business.md` | 11045 | 252 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `Docs/candidate_centric_migration.sql` | 10023 | 185 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `Docs/company_member_management_flow.md` | 10778 | 174 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `Docs/Database_Diagram-Nhom7.md` | 28782 | 562 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `Docs/diagrams/RMS.BLL/DTOs/ApplicationDTO.puml` | 2089 | 59 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/DTOs/AuthDTOs.puml` | 1309 | 43 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/DTOs/CandidateDtos.puml` | 1578 | 43 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/DTOs/CareerExpectationDtos.puml` | 883 | 23 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/DTOs/CompanyMemberDTOs.puml` | 830 | 27 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/DTOs/CompanyReviewDtos.puml` | 1314 | 39 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/DTOs/JobAlertDtos.puml` | 906 | 26 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/DTOs/JobDTO.puml` | 3530 | 90 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/DTOs/MinioSettings.puml` | 308 | 9 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/DTOs/NotificationDTOs.puml` | 416 | 14 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Helpers/EmailHelper.puml` | 114 | 5 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Helpers/MinioHelper.puml` | 114 | 5 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/include.puml` | 28862 | 607 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/ApplicationService.puml` | 1049 | 15 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/AuthService.puml` | 1569 | 25 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/CandidateService.puml` | 577 | 11 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/CareerExpectationService.puml` | 467 | 10 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/CompanyMemberService.puml` | 1070 | 16 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/CompanyReviewService.puml` | 945 | 15 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/CompanyService.puml` | 237 | 8 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/EmailService.puml` | 250 | 8 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/FollowCompanyService.puml` | 709 | 13 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/IApplicationService.puml` | 657 | 10 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/IAuthService.puml` | 879 | 15 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/ICandidateService.puml` | 399 | 8 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/ICareerExpectationService.puml` | 235 | 6 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/ICompanyMemberService.puml` | 576 | 9 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/ICompanyReviewService.puml` | 625 | 11 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/ICompanyService.puml` | 111 | 5 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/IEmailService.puml` | 122 | 5 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/IFollowCompanyService.puml` | 495 | 10 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/IJobAlertService.puml` | 414 | 9 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/IJobService.puml` | 748 | 12 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/INotificationService.puml` | 506 | 10 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/JobAlertService.puml` | 757 | 14 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/JobExpireScheduler.puml` | 182 | 7 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/JobService.puml` | 1156 | 18 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/MinioStorageService.puml` | 646 | 13 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.BLL/Services/NotificationService.puml` | 830 | 15 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/Application.puml` | 716 | 19 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/ApplicationHistory.puml` | 380 | 12 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/Candidate.puml` | 1297 | 26 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/CandidateCareerExpectation.puml` | 770 | 19 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/CandidateCv.puml` | 473 | 14 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/CandidateEducation.puml` | 393 | 12 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/CandidateExperience.puml` | 398 | 12 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/CandidateFollowedCompany.puml` | 326 | 10 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/CandidateJobAlert.puml` | 693 | 19 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/CandidateSkill.puml` | 219 | 8 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/Category.puml` | 248 | 9 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/Company.puml` | 1249 | 30 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/CompanyMember.puml` | 331 | 11 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/CompanyReview.puml` | 575 | 17 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/Job.puml` | 1289 | 31 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/JobCategory.puml` | 219 | 8 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/JobLocation.puml` | 219 | 8 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/JobReport.puml` | 618 | 18 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/Level.puml` | 225 | 9 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/Location.puml` | 240 | 9 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/Notification.puml` | 341 | 12 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/SavedJob.puml` | 281 | 10 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/User.puml` | 724 | 18 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/UserOtp.puml` | 377 | 13 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Entities/UserRefreshToken.puml` | 394 | 13 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/include.puml` | 15020 | 369 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Interfaces/IGenericRepository.puml` | 365 | 12 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Interfaces/IRealtimeNotifier.puml` | 172 | 6 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Interfaces/IStorageService.puml` | 389 | 9 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Core/Interfaces/IUnitOfWork.puml` | 1659 | 31 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.DAL/AppDbContext.puml` | 1675 | 32 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.DAL/include.puml` | 4010 | 78 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.DAL/Repositories/GenericRepository.puml` | 562 | 16 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.DAL/UnitOfWork/UnitOfWork.puml` | 1813 | 34 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Areas/Admin/Controllers/DashboardController.puml` | 217 | 8 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Areas/Admin/Controllers/EmployerRequestController.puml` | 597 | 14 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Areas/Admin/Controllers/JobApprovalController.puml` | 372 | 11 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Areas/Admin/Controllers/JobReportController.puml` | 553 | 13 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Areas/Admin/Controllers/UserManageController.puml` | 332 | 10 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Areas/Admin/Models/AdminModerationViewModels.puml` | 2296 | 59 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Areas/Candidate/Controllers/DashboardController.puml` | 655 | 16 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Areas/Candidate/Controllers/ProfileController.puml` | 472 | 11 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Areas/Candidate/Controllers/ResumeController.puml` | 686 | 16 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Areas/Candidate/ViewModels/CandidateProfileViewModel.puml` | 1501 | 36 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Areas/Employer/Controllers/ApplicationController.puml` | 832 | 15 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Areas/Employer/Controllers/CompanyProfileController.puml` | 795 | 13 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Areas/Employer/Controllers/DashboardController.puml` | 217 | 8 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Areas/Employer/Controllers/EmployerController.puml` | 446 | 10 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Areas/Employer/Controllers/JobController.puml` | 1107 | 21 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Areas/Employer/Controllers/MemberController.puml` | 659 | 14 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Areas/Employer/Controllers/NotificationController.puml` | 428 | 11 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Areas/Employer/ViewModels/EmployerCandidateDetailViewModel.puml` | 1497 | 35 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Controllers/Api/V1/AuthApiController.puml` | 888 | 18 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Controllers/AuthController.puml` | 1313 | 22 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Controllers/CandidateController.puml` | 314 | 9 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Controllers/CandidateProfileController.puml` | 436 | 11 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Controllers/CompanyController.puml` | 523 | 12 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Controllers/CompanyReviewController.puml` | 706 | 15 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Controllers/FollowCompanyController.puml` | 511 | 12 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Controllers/HomeController.puml` | 566 | 14 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Controllers/JobAlertController.puml` | 692 | 16 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Controllers/JobController.puml` | 921 | 16 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Controllers/MediaController.puml` | 308 | 9 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/DbSeeder.puml` | 114 | 5 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Helpers/MediaUrlHelper.puml` | 103 | 5 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Hubs/NotificationHub.puml` | 363 | 10 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Hubs/SignalRRealtimeNotifier.puml` | 361 | 9 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/include.puml` | 33398 | 751 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Program.puml` | 20 | 2 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/Services/JobExpireHostedService.puml` | 407 | 9 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewComponents/AdminEmployerModalsViewComponent.puml` | 157 | 6 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewComponents/AdminJobReportModalsViewComponent.puml` | 159 | 6 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewComponents/AuthModalViewComponent.puml` | 137 | 6 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewComponents/CategoryTileViewComponent.puml` | 171 | 6 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewComponents/CompanyCardViewComponent.puml` | 616 | 18 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewComponents/CompanyDetailSidebarViewComponent.puml` | 172 | 6 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewComponents/DropdownViewComponent.puml` | 158 | 6 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewComponents/EmployerCandidateModalsViewComponent.puml` | 203 | 6 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewComponents/EmployerJobCandidatesModalsViewComponent.puml` | 182 | 6 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewComponents/EmployerJobFormViewComponent.puml` | 1190 | 30 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewComponents/EmployerMemberModalsViewComponent.puml` | 189 | 6 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewComponents/FlashAlertViewComponent.puml` | 139 | 6 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewComponents/GoogleAuthButtonViewComponent.puml` | 368 | 11 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewComponents/HomeCtaDirectoryViewComponent.puml` | 174 | 6 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewComponents/HomeHeroViewComponent.puml` | 158 | 6 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewComponents/HomeTopBrandsViewComponent.puml` | 168 | 6 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewComponents/JobCardViewComponent.puml` | 897 | 25 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewComponents/JobDetailModalsViewComponent.puml` | 177 | 6 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewComponents/JobDetailSidebarViewComponent.puml` | 179 | 6 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewComponents/SearchBannerViewComponent.puml` | 565 | 16 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewComponents/SectionHeaderViewComponent.puml` | 491 | 14 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewModels/CandidateProfileViewModel.puml` | 1363 | 37 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewModels/CompanyReviewViewModel.puml` | 754 | 21 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewModels/HomePageViewModel.puml` | 1069 | 27 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewModels/JobAlertViewModel.puml` | 680 | 19 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewModels/JobDetailPageViewModel.puml` | 310 | 9 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/diagrams/RMS.Web/ViewModels/UIComponents.puml` | 1584 | 41 | Sơ đồ PlantUML; artifact tham khảo, chưa kiểm tra rendering |
| `Docs/ERD.png` | 1218995 | — | Binary hoặc file khác; chỉ kiểm kê |
| `Docs/job_management_and_application_flow.md` | 18552 | 337 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `Docs/LogicBusiness.md` | 17898 | 333 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `Docs/NghiepVu-admin.md` | 22137 | 296 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `Docs/NghiepVu-Candidate.md` | 11045 | 252 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `Docs/NghiepVu_Employer.md` | 11870 | 220 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `Docs/seed_test_job_alert.sql` | 2833 | 64 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `Docs/seed_top_companies_jobs.sql` | 27348 | 287 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `Docs/TestCases_ToanHeThong.md` | 17131 | 109 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `Docs/UI_Layout_Ideas.md` | 4968 | 45 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `Docs/web_authentication_flow_architecture.md` | 12142 | 171 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `GiaoDien.md` | 0 | 0 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `nuget.exe` | 8695632 | — | Binary hoặc file khác; chỉ kiểm kê |
| `RMS.BLL/DTOs/.gitkeep` | 0 | — | Binary hoặc file khác; chỉ kiểm kê |
| `RMS.BLL/DTOs/ApplicationDTO.cs` | 3427 | 100 | ApplicationDTO, ApplyJobDto, JobApplicationItemDto, UpdateApplicationStatusDto, CandidateApplicationHistoryDto, CandidateInterviewInvitationDto, ServiceResultDto |
| `RMS.BLL/DTOs/AuthDTOs.cs` | 1638 | 58 | LoginDto, RegisterDto, VerifyOtpDto, ForgotPasswordDto, ResetPasswordDto, ChangePasswordDto, AuthResultDto |
| `RMS.BLL/DTOs/CandidateDtos.cs` | 3929 | 96 | UpdateCandidateDto, CandidateSearchDto, CandidateProfileDto, PublicCandidateDto |
| `RMS.BLL/DTOs/CareerExpectationDtos.cs` | 1987 | 52 | UpsertCareerExpectationDto, CareerExpectationDto |
| `RMS.BLL/DTOs/CompanyMemberDTOs.cs` | 1704 | 50 | CompanyMemberDto, InviteMemberDto, UpdateMemberRoleDto, CompanyMemberResultDto |
| `RMS.BLL/DTOs/CompanyReviewDtos.cs` | 2863 | 77 | CreateCompanyReviewDto, UpdateCompanyReviewDto, CompanyReviewDto, CompanyRatingSummaryDto |
| `RMS.BLL/DTOs/InterviewCalendarEventDto.cs` | 592 | 18 | InterviewCalendarEventDto |
| `RMS.BLL/DTOs/JobAlertDtos.cs` | 2139 | 56 | CreateJobAlertDto, JobAlertDto |
| `RMS.BLL/DTOs/JobDTO.cs` | 5027 | 126 | CreateJobDto, UpdateJobDto, JobDetailDto, EmployerJobItemDto, JobFilterDto |
| `RMS.BLL/DTOs/MinioSettings.cs` | 357 | 11 | MinioSettings |
| `RMS.BLL/DTOs/NotificationDTOs.cs` | 595 | 21 | NotificationItemDto, NotificationSummaryDto |
| `RMS.BLL/Helpers/.gitkeep` | 0 | — | Binary hoặc file khác; chỉ kiểm kê |
| `RMS.BLL/Helpers/EmailHelper.cs` | 468 | 18 | EmailHelper |
| `RMS.BLL/Helpers/InterviewInvitationParser.cs` | 1849 | 40 | InterviewInvitationParser |
| `RMS.BLL/Helpers/MinioHelper.cs` | 838 | 24 | MinioHelper |
| `RMS.BLL/RMS.BLL.csproj` | 695 | 16 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `RMS.BLL/Services/.gitkeep` | 0 | — | Binary hoặc file khác; chỉ kiểm kê |
| `RMS.BLL/Services/ApplicationService.cs` | 31274 | 612 | ApplicationService |
| `RMS.BLL/Services/AuthService.cs` | 36834 | 826 | AuthService |
| `RMS.BLL/Services/CandidateService.cs` | 12568 | 281 | CandidateService |
| `RMS.BLL/Services/CareerExpectationService.cs` | 6172 | 145 | CareerExpectationService |
| `RMS.BLL/Services/CompanyMemberService.cs` | 26252 | 544 | CompanyMemberService |
| `RMS.BLL/Services/CompanyReviewService.cs` | 9589 | 243 | CompanyReviewService |
| `RMS.BLL/Services/CompanyService.cs` | 1040 | 36 | CompanyService |
| `RMS.BLL/Services/EmailService.cs` | 1320 | 38 | EmailService |
| `RMS.BLL/Services/FollowCompanyService.cs` | 6252 | 161 | FollowCompanyService |
| `RMS.BLL/Services/IApplicationService.cs` | 1124 | 21 | IApplicationService |
| `RMS.BLL/Services/IAuthService.cs` | 1000 | 20 | IAuthService |
| `RMS.BLL/Services/ICandidateService.cs` | 1181 | 28 | ICandidateService |
| `RMS.BLL/Services/ICareerExpectationService.cs` | 847 | 22 | ICareerExpectationService |
| `RMS.BLL/Services/ICompanyMemberService.cs` | 782 | 16 | ICompanyMemberService |
| `RMS.BLL/Services/ICompanyReviewService.cs` | 1997 | 50 | ICompanyReviewService |
| `RMS.BLL/Services/ICompanyService.cs` | 145 | 7 | ICompanyService |
| `RMS.BLL/Services/IEmailService.cs` | 183 | 9 | IEmailService |
| `RMS.BLL/Services/IFollowCompanyService.cs` | 1594 | 40 | IFollowCompanyService |
| `RMS.BLL/Services/IJobAlertService.cs` | 2318 | 52 | IJobAlertService |
| `RMS.BLL/Services/IJobService.cs` | 982 | 21 | IJobService |
| `RMS.BLL/Services/INotificationService.cs` | 631 | 15 | INotificationService |
| `RMS.BLL/Services/JobAlertService.cs` | 25236 | 548 | JobAlertService |
| `RMS.BLL/Services/JobExpireScheduler.cs` | 1283 | 43 | JobExpireScheduler |
| `RMS.BLL/Services/JobService.cs` | 29705 | 680 | JobService |
| `RMS.BLL/Services/MinioStorageService.cs` | 4379 | 128 | MinioStorageService |
| `RMS.BLL/Services/NotificationService.cs` | 7101 | 201 | NotificationService |
| `RMS.Core/Entities/.gitkeep` | 0 | — | Binary hoặc file khác; chỉ kiểm kê |
| `RMS.Core/Entities/Application.cs` | 1478 | 55 | Application |
| `RMS.Core/Entities/ApplicationHistory.cs` | 861 | 36 | ApplicationHistory |
| `RMS.Core/Entities/Candidate.cs` | 3139 | 79 | Candidate |
| `RMS.Core/Entities/CandidateCareerExpectation.cs` | 2365 | 66 | CandidateCareerExpectation |
| `RMS.Core/Entities/CandidateCv.cs` | 1097 | 44 | CandidateCv |
| `RMS.Core/Entities/CandidateEducation.cs` | 805 | 33 | CandidateEducation |
| `RMS.Core/Entities/CandidateExperience.cs` | 811 | 33 | CandidateExperience |
| `RMS.Core/Entities/CandidateFollowedCompany.cs` | 1202 | 38 | CandidateFollowedCompany |
| `RMS.Core/Entities/CandidateJobAlert.cs` | 2345 | 67 | CandidateJobAlert |
| `RMS.Core/Entities/CandidateSkill.cs` | 549 | 22 | CandidateSkill |
| `RMS.Core/Entities/Category.cs` | 680 | 28 | Category |
| `RMS.Core/Entities/Company.cs` | 2947 | 99 | Company |
| `RMS.Core/Entities/CompanyMember.cs` | 820 | 33 | CompanyMember |
| `RMS.Core/Entities/CompanyReview.cs` | 2028 | 61 | CompanyReview |
| `RMS.Core/Entities/Job.cs` | 2570 | 88 | Job |
| `RMS.Core/Entities/JobCategory.cs` | 518 | 21 | JobCategory |
| `RMS.Core/Entities/JobLocation.cs` | 517 | 21 | JobLocation |
| `RMS.Core/Entities/JobReport.cs` | 1457 | 55 | JobReport |
| `RMS.Core/Entities/Level.cs` | 636 | 28 | Level |
| `RMS.Core/Entities/Location.cs` | 669 | 28 | Location |
| `RMS.Core/Entities/Notification.cs` | 806 | 36 | Notification |
| `RMS.Core/Entities/SavedJob.cs` | 663 | 29 | SavedJob |
| `RMS.Core/Entities/User.cs` | 1732 | 57 | User |
| `RMS.Core/Entities/UserOtp.cs` | 902 | 39 | UserOtp |
| `RMS.Core/Entities/UserRefreshToken.cs` | 897 | 39 | UserRefreshToken |
| `RMS.Core/Enums/.gitkeep` | 0 | — | Binary hoặc file khác; chỉ kiểm kê |
| `RMS.Core/Interfaces/.gitkeep` | 0 | — | Binary hoặc file khác; chỉ kiểm kê |
| `RMS.Core/Interfaces/IGenericRepository.cs` | 792 | 34 | IGenericRepository |
| `RMS.Core/Interfaces/IRealtimeNotifier.cs` | 248 | 10 | IRealtimeNotifier |
| `RMS.Core/Interfaces/IStorageService.cs` | 493 | 14 | IStorageService |
| `RMS.Core/Interfaces/IUnitOfWork.cs` | 1890 | 39 | IUnitOfWork |
| `RMS.Core/RMS.Core.csproj` | 170 | 8 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `RMS.DAL/AppDbContext.cs` | 9190 | 215 | AppDbContext |
| `RMS.DAL/Repositories/.gitkeep` | 0 | — | Binary hoặc file khác; chỉ kiểm kê |
| `RMS.DAL/Repositories/GenericRepository.cs` | 1564 | 66 | GenericRepository |
| `RMS.DAL/RMS.DAL.csproj` | 327 | 11 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `RMS.DAL/UnitOfWork/.gitkeep` | 0 | — | Binary hoặc file khác; chỉ kiểm kê |
| `RMS.DAL/UnitOfWork/UnitOfWork.cs` | 4667 | 83 | UnitOfWork |
| `RMS.slnx` | 287 | 7 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `RMS.Web/appsettings.json` | 1095 | 38 | Cấu hình; bỏ toàn bộ giá trị |
| `RMS.Web/Areas/Admin/Controllers/DashboardController.cs` | 2241 | 57 | DashboardController |
| `RMS.Web/Areas/Admin/Controllers/EmployerRequestController.cs` | 15206 | 315 | EmployerRequestController |
| `RMS.Web/Areas/Admin/Controllers/JobApprovalController.cs` | 3935 | 116 | JobApprovalController |
| `RMS.Web/Areas/Admin/Controllers/JobReportController.cs` | 10737 | 244 | JobReportController |
| `RMS.Web/Areas/Admin/Controllers/UserManageController.cs` | 3988 | 112 | UserManageController |
| `RMS.Web/Areas/Admin/Models/AdminModerationViewModels.cs` | 2859 | 73 | EmployerRequestItemDto, EmployerRequestIndexViewModel, JobReportItemDto, JobReportIndexViewModel |
| `RMS.Web/Areas/Admin/Views/_ViewImports.cshtml` | 170 | 6 | Razor; layout/component/view; forms 0 |
| `RMS.Web/Areas/Admin/Views/_ViewStart.cshtml` | 38 | 3 | Razor; layout/component/view; forms 0 |
| `RMS.Web/Areas/Admin/Views/Dashboard/Index.cshtml` | 6922 | 125 | Razor; layout/component/view; forms 0 |
| `RMS.Web/Areas/Admin/Views/EmployerRequest/Index.cshtml` | 21777 | 322 | Razor; model RMS.Web.Areas.Admin.Models.EmployerRequestIndexViewModel; forms 5 |
| `RMS.Web/Areas/Admin/Views/JobApproval/Index.cshtml` | 8964 | 139 | Razor; model List<RMS.Core.Entities.Job>; forms 4 |
| `RMS.Web/Areas/Admin/Views/JobReport/Index.cshtml` | 17490 | 281 | Razor; model RMS.Web.Areas.Admin.Models.JobReportIndexViewModel; forms 2 |
| `RMS.Web/Areas/Admin/Views/Shared/_AdminLayout.cshtml` | 157 | 7 | Razor; layout/component/view; forms 0 |
| `RMS.Web/Areas/Admin/Views/UserManage/Index.cshtml` | 9104 | 146 | Razor; model List<RMS.Core.Entities.User>; forms 3 |
| `RMS.Web/Areas/Candidate/Controllers/DashboardController.cs` | 8566 | 211 | DashboardController |
| `RMS.Web/Areas/Candidate/Controllers/ProfileController.cs` | 15360 | 302 | ProfileController |
| `RMS.Web/Areas/Candidate/Controllers/ResumeController.cs` | 13384 | 350 | ResumeController |
| `RMS.Web/Areas/Candidate/ViewModels/CandidateProfileViewModel.cs` | 2265 | 54 | ProfileMissingItem, CandidateProfileViewModel |
| `RMS.Web/Areas/Candidate/Views/_ViewImports.cshtml` | 170 | 6 | Razor; layout/component/view; forms 0 |
| `RMS.Web/Areas/Candidate/Views/_ViewStart.cshtml` | 42 | 3 | Razor; layout/component/view; forms 0 |
| `RMS.Web/Areas/Candidate/Views/Dashboard/AppliedJobs.cshtml` | 11662 | 172 | Razor; model List<RMS.BLL.DTOs.CandidateApplicationHistoryDto>; forms 0 |
| `RMS.Web/Areas/Candidate/Views/Dashboard/FollowedCompanies.cshtml` | 5557 | 96 | Razor; layout/component/view; forms 0 |
| `RMS.Web/Areas/Candidate/Views/Dashboard/Index.cshtml` | 17855 | 276 | Razor; layout/component/view; forms 0 |
| `RMS.Web/Areas/Candidate/Views/Dashboard/InterviewInvitation.cshtml` | 5729 | 83 | Razor; model RMS.BLL.DTOs.CandidateInterviewInvitationDto; forms 0 |
| `RMS.Web/Areas/Candidate/Views/Dashboard/SavedJobs.cshtml` | 6529 | 109 | Razor; layout/component/view; forms 0 |
| `RMS.Web/Areas/Candidate/Views/Profile/Index.cshtml` | 31247 | 410 | Razor; model RMS.Web.Areas.Candidate.ViewModels.CandidateProfileViewModel; forms 1 |
| `RMS.Web/Areas/Candidate/Views/Resume/Index.cshtml` | 17796 | 324 | Razor; model List<RMS.Core.Entities.CandidateCv>; forms 1 |
| `RMS.Web/Areas/Candidate/Views/Shared/_CandidateLayout.cshtml` | 157 | 7 | Razor; layout/component/view; forms 0 |
| `RMS.Web/Areas/Employer/Controllers/ApplicationController.cs` | 10097 | 217 | ApplicationController |
| `RMS.Web/Areas/Employer/Controllers/CalendarController.cs` | 3427 | 82 | CalendarController |
| `RMS.Web/Areas/Employer/Controllers/CompanyProfileController.cs` | 9794 | 221 | CompanyProfileController |
| `RMS.Web/Areas/Employer/Controllers/DashboardController.cs` | 3401 | 79 | DashboardController |
| `RMS.Web/Areas/Employer/Controllers/EmployerController.cs` | 1799 | 50 | EmployerController |
| `RMS.Web/Areas/Employer/Controllers/FollowersController.cs` | 6307 | 133 | FollowersController |
| `RMS.Web/Areas/Employer/Controllers/JobController.cs` | 10946 | 273 | JobController |
| `RMS.Web/Areas/Employer/Controllers/MemberController.cs` | 6269 | 178 | MemberController |
| `RMS.Web/Areas/Employer/Controllers/NotificationController.cs` | 2080 | 62 | NotificationController |
| `RMS.Web/Areas/Employer/ViewModels/EmployerCandidateDetailViewModel.cs` | 2057 | 50 | EmployerCandidateDetailViewModel |
| `RMS.Web/Areas/Employer/ViewModels/EmployerFollowerViewModels.cs` | 1414 | 35 | EmployerFollowerViewModel, EmployerFollowerProfileViewModel |
| `RMS.Web/Areas/Employer/ViewModels/InterviewCalendarViewModel.cs` | 584 | 15 | InterviewCalendarViewModel |
| `RMS.Web/Areas/Employer/Views/_ViewImports.cshtml` | 170 | 6 | Razor; layout/component/view; forms 0 |
| `RMS.Web/Areas/Employer/Views/_ViewStart.cshtml` | 41 | 3 | Razor; layout/component/view; forms 0 |
| `RMS.Web/Areas/Employer/Views/Application/CandidateDetail.cshtml` | 20423 | 337 | Razor; model RMS.Web.Areas.Employer.ViewModels.EmployerCandidateDetailViewModel; forms 0 |
| `RMS.Web/Areas/Employer/Views/Application/Index.cshtml` | 10370 | 156 | Razor; model List<RMS.BLL.DTOs.JobApplicationItemDto>; forms 1 |
| `RMS.Web/Areas/Employer/Views/Calendar/Index.cshtml` | 3856 | 53 | Razor; model RMS.Web.Areas.Employer.ViewModels.InterviewCalendarViewModel; forms 0 |
| `RMS.Web/Areas/Employer/Views/CompanyProfile/Index.cshtml` | 20374 | 300 | Razor; model RMS.Core.Entities.Company; forms 1 |
| `RMS.Web/Areas/Employer/Views/Dashboard/Index.cshtml` | 7858 | 126 | Razor; layout/component/view; forms 0 |
| `RMS.Web/Areas/Employer/Views/Followers/Index.cshtml` | 5284 | 70 | Razor; model IReadOnlyList<RMS.Web.Areas.Employer.ViewModels.EmployerFollowerViewModel>; forms 0 |
| `RMS.Web/Areas/Employer/Views/Followers/Profile.cshtml` | 9820 | 124 | Razor; model RMS.Web.Areas.Employer.ViewModels.EmployerFollowerProfileViewModel; forms 0 |
| `RMS.Web/Areas/Employer/Views/Job/Candidates.cshtml` | 13981 | 224 | Razor; model List<RMS.BLL.DTOs.JobApplicationItemDto>; forms 0 |
| `RMS.Web/Areas/Employer/Views/Job/Create.cshtml` | 1284 | 36 | Razor; model RMS.BLL.DTOs.CreateJobDto; forms 0 |
| `RMS.Web/Areas/Employer/Views/Job/Edit.cshtml` | 1308 | 37 | Razor; model RMS.BLL.DTOs.UpdateJobDto; forms 0 |
| `RMS.Web/Areas/Employer/Views/Job/Index.cshtml` | 17708 | 263 | Razor; model List<RMS.BLL.DTOs.EmployerJobItemDto>; forms 2 |
| `RMS.Web/Areas/Employer/Views/Member/Index.cshtml` | 22070 | 333 | Razor; model List<RMS.BLL.DTOs.CompanyMemberDto>; forms 0 |
| `RMS.Web/Areas/Employer/Views/Shared/_EmployerLayout.cshtml` | 157 | 7 | Razor; layout/component/view; forms 0 |
| `RMS.Web/connections.config` | 366 | 6 | Cấu hình; bỏ toàn bộ giá trị |
| `RMS.Web/connections.example.config` | 376 | 6 | Cấu hình; bỏ toàn bộ giá trị |
| `RMS.Web/Controllers/Api/V1/AuthApiController.cs` | 6038 | 154 | AuthApiController |
| `RMS.Web/Controllers/AuthController.cs` | 14489 | 345 | AuthController |
| `RMS.Web/Controllers/CandidateController.cs` | 1137 | 38 | CandidateController |
| `RMS.Web/Controllers/CandidateProfileController.cs` | 1798 | 53 | CandidateProfileController |
| `RMS.Web/Controllers/CompanyController.cs` | 5595 | 141 | CompanyController |
| `RMS.Web/Controllers/CompanyReviewController.cs` | 7410 | 196 | CompanyReviewController |
| `RMS.Web/Controllers/FollowCompanyController.cs` | 4136 | 117 | FollowCompanyController |
| `RMS.Web/Controllers/HomeController.cs` | 17836 | 358 | HomeController |
| `RMS.Web/Controllers/JobAlertController.cs` | 6364 | 172 | JobAlertController |
| `RMS.Web/Controllers/JobController.cs` | 12326 | 289 | JobController |
| `RMS.Web/Controllers/MediaController.cs` | 2187 | 69 | MediaController |
| `RMS.Web/DbSeeder.cs` | 11579 | 222 | DbSeeder |
| `RMS.Web/Helpers/MediaUrlHelper.cs` | 725 | 23 | MediaUrlHelper |
| `RMS.Web/Hubs/.gitkeep` | 0 | — | Binary hoặc file khác; chỉ kiểm kê |
| `RMS.Web/Hubs/NotificationHub.cs` | 1793 | 55 | NotificationHub |
| `RMS.Web/Hubs/SignalRRealtimeNotifier.cs` | 820 | 26 | SignalRRealtimeNotifier |
| `RMS.Web/Program.cs` | 8531 | 180 |  |
| `RMS.Web/Properties/launchSettings.json` | 280 | 12 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `RMS.Web/RMS.Web.csproj` | 701 | 16 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `RMS.Web/RMS.Web.csproj.user` | 1600 | — | Binary hoặc file khác; chỉ kiểm kê |
| `RMS.Web/secrets.config` | 606 | 13 | Cấu hình; bỏ toàn bộ giá trị |
| `RMS.Web/secrets.example.config` | 589 | 13 | Cấu hình; bỏ toàn bộ giá trị |
| `RMS.Web/Security/EmployerMembershipCookieValidator.cs` | 4390 | 100 | EmployerMembershipCookieValidator |
| `RMS.Web/Services/JobAlertHostedService.cs` | 3412 | 78 | JobAlertHostedService |
| `RMS.Web/Services/JobExpireHostedService.cs` | 1612 | 46 | JobExpireHostedService |
| `RMS.Web/ViewComponents/AdminEmployerModalsViewComponent.cs` | 252 | 12 | AdminEmployerModalsViewComponent |
| `RMS.Web/ViewComponents/AdminJobReportModalsViewComponent.cs` | 253 | 12 | AdminJobReportModalsViewComponent |
| `RMS.Web/ViewComponents/AuthModalViewComponent.cs` | 233 | 11 | AuthModalViewComponent |
| `RMS.Web/ViewComponents/CalendarViewComponent.cs` | 699 | 22 | CalendarViewComponent |
| `RMS.Web/ViewComponents/CategoryTileViewComponent.cs` | 308 | 13 | CategoryTileViewComponent |
| `RMS.Web/ViewComponents/CompanyCardViewComponent.cs` | 799 | 26 | CompanyCardModel, CompanyCardViewComponent |
| `RMS.Web/ViewComponents/CompanyDetailSidebarViewComponent.cs` | 297 | 13 | CompanyDetailSidebarViewComponent |
| `RMS.Web/ViewComponents/DropdownViewComponent.cs` | 323 | 13 | DropdownViewComponent |
| `RMS.Web/ViewComponents/EmployerCandidateModalsViewComponent.cs` | 341 | 13 | EmployerCandidateModalsViewComponent |
| `RMS.Web/ViewComponents/EmployerJobCandidatesModalsViewComponent.cs` | 274 | 12 | EmployerJobCandidatesModalsViewComponent |
| `RMS.Web/ViewComponents/EmployerJobFormViewComponent.cs` | 1611 | 42 | EmployerJobFormModel, EmployerJobFormViewComponent |
| `RMS.Web/ViewComponents/EmployerMemberModalsViewComponent.cs` | 371 | 14 | EmployerMemberModalsViewComponent |
| `RMS.Web/ViewComponents/FlashAlertViewComponent.cs` | 243 | 12 | FlashAlertViewComponent |
| `RMS.Web/ViewComponents/GoogleAuthButtonViewComponent.cs` | 541 | 19 | GoogleAuthButtonModel, GoogleAuthButtonViewComponent |
| `RMS.Web/ViewComponents/HomeCtaDirectoryViewComponent.cs` | 331 | 13 | HomeCtaDirectoryViewComponent |
| `RMS.Web/ViewComponents/HomeHeroViewComponent.cs` | 323 | 13 | HomeHeroViewComponent |
| `RMS.Web/ViewComponents/HomeTopBrandsViewComponent.cs` | 301 | 13 | HomeTopBrandsViewComponent |
| `RMS.Web/ViewComponents/JobCardViewComponent.cs` | 1337 | 36 | JobCardModel, JobCardViewComponent |
| `RMS.Web/ViewComponents/JobDetailModalsViewComponent.cs` | 340 | 13 | JobDetailModalsViewComponent |
| `RMS.Web/ViewComponents/JobDetailSidebarViewComponent.cs` | 341 | 13 | JobDetailSidebarViewComponent |
| `RMS.Web/ViewComponents/SearchBannerViewComponent.cs` | 872 | 26 | SearchBannerModel, SearchBannerViewComponent |
| `RMS.Web/ViewComponents/SectionHeaderViewComponent.cs` | 671 | 22 | SectionHeaderModel, SectionHeaderViewComponent |
| `RMS.Web/ViewModels/CalendarComponentViewModel.cs` | 339 | 11 | CalendarComponentViewModel |
| `RMS.Web/ViewModels/CalendarEventViewModel.cs` | 428 | 15 | CalendarEventViewModel |
| `RMS.Web/ViewModels/CandidateProfileViewModel.cs` | 3271 | 88 | CandidateProfileViewModel, EditCandidateProfileViewModel, LocationSelectItem, CategorySelectItem |
| `RMS.Web/ViewModels/CompanyReviewViewModel.cs` | 2155 | 58 | CompanyReviewViewModel, CompanyReviewListViewModel |
| `RMS.Web/ViewModels/HomePageViewModel.cs` | 2503 | 55 | HomePageViewModel, CategorySummaryItem, CategorySubItem |
| `RMS.Web/ViewModels/JobAlertViewModel.cs` | 2409 | 65 | JobAlertIndexViewModel, CreateJobAlertViewModel, JobAlertMatchesViewModel |
| `RMS.Web/ViewModels/JobDetailPageViewModel.cs` | 589 | 16 | JobDetailPageViewModel |
| `RMS.Web/ViewModels/UIComponents.cs` | 2061 | 50 | DatePickerViewModel, DropdownItemViewModel, DropdownViewModel |
| `RMS.Web/Views/_ViewImports.cshtml` | 170 | 6 | Razor; layout/component/view; forms 0 |
| `RMS.Web/Views/_ViewStart.cshtml` | 55 | 3 | Razor; layout/component/view; forms 0 |
| `RMS.Web/Views/Auth/AccessDenied.cshtml` | 3817 | 60 | Razor; layout/component/view; forms 0 |
| `RMS.Web/Views/Auth/ForgotPassword.cshtml` | 5898 | 84 | Razor; layout/component/view; forms 2 |
| `RMS.Web/Views/Auth/Login.cshtml` | 6291 | 99 | Razor; layout/component/view; forms 1 |
| `RMS.Web/Views/Auth/Register.cshtml` | 18592 | 259 | Razor; layout/component/view; forms 2 |
| `RMS.Web/Views/Auth/ResetPassword.cshtml` | 72 | 2 | Razor; layout/component/view; forms 0 |
| `RMS.Web/Views/Candidate/Index.cshtml` | 6889 | 129 | Razor; layout/component/view; forms 1 |
| `RMS.Web/Views/Company/Detail.cshtml` | 18622 | 298 | Razor; model RMS.Core.Entities.Company; forms 0 |
| `RMS.Web/Views/Company/Index.cshtml` | 4190 | 76 | Razor; model List<RMS.Core.Entities.Company>; forms 1 |
| `RMS.Web/Views/CompanyReview/Create.cshtml` | 5525 | 87 | Razor; model RMS.Web.ViewModels.CompanyReviewViewModel; forms 1 |
| `RMS.Web/Views/CompanyReview/Edit.cshtml` | 5470 | 88 | Razor; model RMS.Web.ViewModels.CompanyReviewViewModel; forms 1 |
| `RMS.Web/Views/Home/Index.cshtml` | 13606 | 222 | Razor; model RMS.Web.ViewModels.HomePageViewModel; forms 0 |
| `RMS.Web/Views/Index.cshtml` | 6889 | 129 | Razor; layout/component/view; forms 1 |
| `RMS.Web/Views/Job/Apply.cshtml` | 3771 | 57 | Razor; model RMS.Core.Entities.Job; forms 1 |
| `RMS.Web/Views/Job/Detail.cshtml` | 20381 | 352 | Razor; model RMS.Web.ViewModels.JobDetailPageViewModel; forms 0 |
| `RMS.Web/Views/Job/Index.cshtml` | 9921 | 153 | Razor; model List<RMS.BLL.DTOs.JobDetailDto>; forms 1 |
| `RMS.Web/Views/JobAlert/Create.cshtml` | 5932 | 102 | Razor; model RMS.Web.ViewModels.CreateJobAlertViewModel; forms 1 |
| `RMS.Web/Views/JobAlert/Index.cshtml` | 7927 | 132 | Razor; model RMS.Web.ViewModels.JobAlertIndexViewModel; forms 0 |
| `RMS.Web/Views/JobAlert/Matches.cshtml` | 8231 | 123 | Razor; model RMS.Web.ViewModels.JobAlertMatchesViewModel; forms 0 |
| `RMS.Web/Views/Shared/_DatePicker.cshtml` | 2376 | 44 | Razor; model RMS.Web.ViewModels.DatePickerViewModel; forms 0 |
| `RMS.Web/Views/Shared/_Dropdown.cshtml` | 94 | 2 | Razor; model RMS.Web.ViewModels.DropdownViewModel; forms 0 |
| `RMS.Web/Views/Shared/_Layout.cshtml` | 20320 | 306 | Razor; layout/component/view; forms 1 |
| `RMS.Web/Views/Shared/_ModernControlsScripts.cshtml` | 5241 | 125 | Razor; layout/component/view; forms 0 |
| `RMS.Web/Views/Shared/_ModernControlsStyles.cshtml` | 7964 | 246 | Razor; layout/component/view; forms 0 |
| `RMS.Web/Views/Shared/_PortalLayout.cshtml` | 25146 | 402 | Razor; layout/component/view; forms 0 |
| `RMS.Web/Views/Shared/_ToastNotification.cshtml` | 3719 | 84 | Razor; layout/component/view; forms 0 |
| `RMS.Web/Views/Shared/Components/AdminEmployerModals/Default.cshtml` | 9778 | 145 | Razor; layout/component/view; forms 1 |
| `RMS.Web/Views/Shared/Components/AdminJobReportModals/Default.cshtml` | 9760 | 147 | Razor; layout/component/view; forms 1 |
| `RMS.Web/Views/Shared/Components/AuthModal/Default.cshtml` | 7773 | 98 | Razor; layout/component/view; forms 2 |
| `RMS.Web/Views/Shared/Components/Calendar/Default.cshtml` | 7766 | 92 | Razor; model RMS.Web.ViewModels.CalendarComponentViewModel; forms 0 |
| `RMS.Web/Views/Shared/Components/CategoryTile/Default.cshtml` | 835 | 14 | Razor; model RMS.Web.ViewModels.CategorySummaryItem; forms 0 |
| `RMS.Web/Views/Shared/Components/CompanyCard/Default.cshtml` | 3407 | 63 | Razor; model RMS.Web.ViewComponents.CompanyCardModel; forms 0 |
| `RMS.Web/Views/Shared/Components/CompanyDetailSidebar/Default.cshtml` | 7524 | 122 | Razor; model RMS.Core.Entities.Company; forms 0 |
| `RMS.Web/Views/Shared/Components/Dropdown/Default.cshtml` | 8899 | 177 | Razor; model RMS.Web.ViewModels.DropdownViewModel; forms 0 |
| `RMS.Web/Views/Shared/Components/EmployerCandidateModals/Default.cshtml` | 15745 | 182 | Razor; model RMS.Web.Areas.Employer.ViewModels.EmployerCandidateDetailViewModel; forms 2 |
| `RMS.Web/Views/Shared/Components/EmployerJobCandidatesModals/Default.cshtml` | 12851 | 203 | Razor; model int; forms 2 |
| `RMS.Web/Views/Shared/Components/EmployerJobForm/Default.cshtml` | 25330 | 319 | Razor; model RMS.Web.ViewComponents.EmployerJobFormModel; forms 1 |
| `RMS.Web/Views/Shared/Components/EmployerMemberModals/Default.cshtml` | 13085 | 210 | Razor; layout/component/view; forms 4 |
| `RMS.Web/Views/Shared/Components/FlashAlert/Default.cshtml` | 1726 | 36 | Razor; layout/component/view; forms 0 |
| `RMS.Web/Views/Shared/Components/GoogleAuthButton/Default.cshtml` | 1441 | 19 | Razor; model RMS.Web.ViewComponents.GoogleAuthButtonModel; forms 0 |
| `RMS.Web/Views/Shared/Components/HomeCtaDirectory/Default.cshtml` | 6830 | 105 | Razor; model RMS.Web.ViewModels.HomePageViewModel; forms 0 |
| `RMS.Web/Views/Shared/Components/HomeHero/Default.cshtml` | 22214 | 294 | Razor; model RMS.Web.ViewModels.HomePageViewModel; forms 1 |
| `RMS.Web/Views/Shared/Components/HomeTopBrands/Default.cshtml` | 5257 | 93 | Razor; model RMS.Web.ViewModels.HomePageViewModel; forms 0 |
| `RMS.Web/Views/Shared/Components/JobCard/Default.cshtml` | 7413 | 121 | Razor; model RMS.Web.ViewComponents.JobCardModel; forms 0 |
| `RMS.Web/Views/Shared/Components/JobDetailModals/Default.cshtml` | 10282 | 158 | Razor; model RMS.Web.ViewModels.JobDetailPageViewModel; forms 2 |
| `RMS.Web/Views/Shared/Components/JobDetailSidebar/Default.cshtml` | 9929 | 185 | Razor; model RMS.Web.ViewModels.JobDetailPageViewModel; forms 0 |
| `RMS.Web/Views/Shared/Components/SearchBanner/Default.cshtml` | 3630 | 63 | Razor; model RMS.Web.ViewComponents.SearchBannerModel; forms 1 |
| `RMS.Web/Views/Shared/Components/SectionHeader/Default.cshtml` | 1317 | 28 | Razor; model RMS.Web.ViewComponents.SectionHeaderModel; forms 0 |
| `RMS.Web/Views/Shared/NotFound404.cshtml` | 4813 | 81 | Razor; layout/component/view; forms 1 |
| `RMS.Web/wwwroot/data/vn-addresses.json` | 12309 | 138 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `RMS.Web/wwwroot/images/favicon.svg` | 733 | 15 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `RMS.Web/wwwroot/images/logos/bosch.svg` | 667 | 7 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `RMS.Web/wwwroot/images/logos/fpt-software.svg` | 662 | 7 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `RMS.Web/wwwroot/images/logos/grab.svg` | 663 | 7 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `RMS.Web/wwwroot/images/logos/kms.svg` | 664 | 7 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `RMS.Web/wwwroot/images/logos/momo.svg` | 662 | 7 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `RMS.Web/wwwroot/images/logos/nab.svg` | 664 | 7 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `RMS.Web/wwwroot/images/logos/samsung.svg` | 676 | 7 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `RMS.Web/wwwroot/images/logos/shopee.svg` | 664 | 7 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `RMS.Web/wwwroot/images/logos/techcombank.svg` | 665 | 7 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `RMS.Web/wwwroot/images/logos/tiki.svg` | 664 | 7 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `RMS.Web/wwwroot/images/logos/viettel-group.svg` | 663 | 7 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `RMS.Web/wwwroot/images/logos/vinamilk.svg` | 662 | 7 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `RMS.Web/wwwroot/images/logos/vingroup.svg` | 659 | 7 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `RMS.Web/wwwroot/images/logos/vng-corp.svg` | 665 | 7 | Đã kiểm kê/quét; không phải kiểm chứng runtime |
| `RMS.Web/wwwroot/js/calendar.js` | 3862 | 95 | JavaScript; nexusInterviewCalendar |
| `RMS.Web/wwwroot/js/candidate-profile.js` | 4968 | 128 | JavaScript; scrollToMissingField, profileFormHandler |
| `RMS.Web/wwwroot/js/employer-candidate-detail.js` | 2419 | 64 | JavaScript; interviewDetailHandler |
| `RMS.Web/wwwroot/js/employer-job-form.js` | 2685 | 69 | JavaScript; createJobFormHandler |
| `RMS.Web/wwwroot/js/home.js` | 6920 | 153 | JavaScript; initHomeGridFilters, renderBestJobs, filterAttractive, filterBrands, initHomeGridFilters |
| `RMS.Web/wwwroot/js/site-actions.js` | 2771 | 61 | JavaScript; toggleSaveJob, showToast, showToast, showToast, showToast, location, showToast, showToast |
| `TestDb.cs` | 596 | 22 | Program |
