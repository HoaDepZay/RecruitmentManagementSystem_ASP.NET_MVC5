using System;
using System.Collections.Generic;
using System.Linq;
using RMS.DAL;
using RMS.Core.Entities;

namespace RMS.Web
{
    public static class DbSeeder
    {
        public static void Seed()
        {
            var connStr = RMS.BLL.Services.AppConfigHelper.Get("ConnectionStrings:DefaultConnection")
                ?? System.Configuration.ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString
                ?? "";
            using (var context = new AppDbContext(connStr))
            {
                try
                {
                    // 1. Seed Master Data: Categories
                    if (!context.Categories.Any())
                    {
                        context.Categories.Add(new Category { Name = "IT - Phần mềm", Description = "Lập trình, kiểm thử, quản trị hệ thống, dữ liệu" });
                        context.Categories.Add(new Category { Name = "Marketing - Truyền thông", Description = "Digital Marketing, SEO, Content, Brand" });
                        context.Categories.Add(new Category { Name = "Kế toán - Tài chính", Description = "Kế toán thuế, kiểm toán, phân tích tài chính" });
                        context.Categories.Add(new Category { Name = "Nhân sự - Tuyển dụng", Description = "Headhunt, HR General, C&B" });
                        context.Categories.Add(new Category { Name = "Kinh doanh - Bán hàng", Description = "Sales B2B, B2C, Phát triển thị trường" });
                        context.SaveChanges();
                    }

                    // 2. Seed Master Data: Locations
                    if (!context.Locations.Any())
                    {
                        context.Locations.Add(new Location { Name = "TP. Hồ Chí Minh", Code = "HCM" });
                        context.Locations.Add(new Location { Name = "Hà Nội", Code = "HN" });
                        context.Locations.Add(new Location { Name = "Đà Nẵng", Code = "DN" });
                        context.Locations.Add(new Location { Name = "Toàn quốc (Remote)", Code = "REMOTE" });
                        context.SaveChanges();
                    }

                    // 3. Seed Master Data: Levels
                    if (!context.Levels.Any())
                    {
                        context.Levels.Add(new Level { Name = "Intern", Description = "Thực tập sinh" });
                        context.Levels.Add(new Level { Name = "Fresher", Description = "Mới tốt nghiệp" });
                        context.Levels.Add(new Level { Name = "Junior", Description = "1 - 2 năm kinh nghiệm" });
                        context.Levels.Add(new Level { Name = "Middle", Description = "2 - 4 năm kinh nghiệm" });
                        context.Levels.Add(new Level { Name = "Senior", Description = "4+ năm kinh nghiệm" });
                        context.Levels.Add(new Level { Name = "Lead / Manager", Description = "Quản lý / Trưởng nhóm" });
                        context.SaveChanges();
                    }

                    // 4. Seed Users and Domains
                    if (!context.Users.Any())
                    {
                        var defaultPasswordHash = BCrypt.Net.BCrypt.HashPassword("123456");

                        var userAdmin = new User
                        {
                            Email = "admin@test.com",
                            PasswordHash = defaultPasswordHash,
                            Role = "ADMIN",
                            IsEmailVerified = true,
                            Status = "ACTIVE",
                            IsDeleted = false,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        };
                        context.Users.Add(userAdmin);

                        var userEmp = new User
                        {
                            Email = "employer@techvn.com",
                            PasswordHash = defaultPasswordHash,
                            Role = "EMPLOYER",
                            IsEmailVerified = true,
                            Status = "ACTIVE",
                            IsDeleted = false,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        };
                        context.Users.Add(userEmp);

                        var userCand = new User
                        {
                            Email = "candidate@test.com",
                            PasswordHash = defaultPasswordHash,
                            Role = "CANDIDATE",
                            IsEmailVerified = true,
                            Status = "ACTIVE",
                            IsDeleted = false,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        };
                        context.Users.Add(userCand);
                        context.SaveChanges();

                        // Seed Company
                        var company = new Company
                        {
                            CompanyName = "TechVN Corporation",
                            TaxCode = "0102030405",
                            Address = "Số 123 Đường Lê Lợi, Quận 1, TP. Hồ Chí Minh",
                            Website = "https://techvn.example.com",
                            LogoUrl = "https://images.unsplash.com/photo-1618005182384-a83a8bd57fbe?w=200",
                            BusinessLicenseUrl = "/uploads/licenses/techvn_license.pdf",
                            Status = "APPROVED",
                            IsDeleted = false,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        };
                        context.Companies.Add(company);
                        context.SaveChanges();

                        // Link Employer to Company
                        context.CompanyMembers.Add(new CompanyMember
                        {
                            CompanyId = company.Id,
                            UserId = userEmp.Id,
                            CompanyRole = "ADMIN",
                            JoinedAt = DateTime.Now
                        });

                        // Seed Candidate Profile
                        var candidate = new Candidate
                        {
                            UserId = userCand.Id,
                            FullName = "Nguyễn Văn Test",
                            Phone = "0901234567",
                            JobSearchStatus = true,
                            IsDeleted = false,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        };
                        context.Candidates.Add(candidate);
                        context.SaveChanges();

                        // Candidate CV
                        context.CandidateCvs.Add(new CandidateCv
                        {
                            CandidateId = candidate.Id,
                            CvName = "CV_NguyenVanTest_Backend.pdf",
                            FileUrl = "/uploads/cvs/sample.pdf",
                            IsDefault = true,
                            IsDeleted = false,
                            CreatedAt = DateTime.Now
                        });

                        // Candidate Skills
                        context.CandidateSkills.Add(new CandidateSkill { CandidateId = candidate.Id, SkillName = "C#" });
                        context.CandidateSkills.Add(new CandidateSkill { CandidateId = candidate.Id, SkillName = "ASP.NET Core" });
                        context.CandidateSkills.Add(new CandidateSkill { CandidateId = candidate.Id, SkillName = "SQL Server" });

                        // Candidate Experiences
                        context.CandidateExperiences.Add(new CandidateExperience
                        {
                            CandidateId = candidate.Id,
                            CompanyName = "FPT Software",
                            Position = "Junior .NET Developer",
                            StartDate = DateTime.Now.AddYears(-2),
                            EndDate = DateTime.Now.AddMonths(-6),
                            Description = "Xây dựng các module microservice xử lý dữ liệu lớn bằng ASP.NET Core và SQL Server."
                        });

                        context.SaveChanges();

                        // Seed Jobs
                        var levelMid = context.Levels.FirstOrDefault(l => l.Name == "Middle");
                        var catIt = context.Categories.FirstOrDefault(c => c.Name.Contains("IT"));
                        var locHcm = context.Locations.FirstOrDefault(l => l.Code == "HCM");

                        var jobTitles = new[]
                        {
                            "Senior Backend .NET Developer",
                            "Fullstack C# / ReactJS Engineer",
                            "DevOps & Cloud Engineer (Azure/AWS)",
                            "Frontend Developer (Vue.js / Tailwind)",
                            "Product Manager (B2B SaaS)",
                            "QA / QC Automation Engineer"
                        };

                        for (int i = 0; i < jobTitles.Length; i++)
                        {
                            var job = new Job
                            {
                                CompanyId = company.Id,
                                LevelId = levelMid?.Id,
                                Title = jobTitles[i],
                                SalaryMin = 15000000 + (i * 3000000),
                                SalaryMax = 30000000 + (i * 5000000),
                                IsSalaryAgreement = false,
                                JobDescription = "Tham gia phát triển các sản phẩm công nghệ trọng điểm của công ty. Thiết kế kiến trúc giải pháp và tối ưu hóa hiệu năng hệ thống.",
                                Benefits = "Lương thưởng tháng 13, chế độ bảo hiểm sức khỏe cao cấp, du lịch hàng năm, môi trường làm việc năng động và cơ hội thăng tiến rõ ràng.",
                                Quantity = 2,
                                JobType = "FULL_TIME",
                                Deadline = DateTime.Now.AddDays(30 + i * 5),
                                Status = "PUBLISHED",
                                IsDeleted = false,
                                CreatedAt = DateTime.Now,
                                UpdatedAt = DateTime.Now
                            };
                            context.Jobs.Add(job);
                            context.SaveChanges();

                            if (catIt != null)
                            {
                                context.JobCategories.Add(new JobCategory { JobId = job.Id, CategoryId = catIt.Id });
                            }
                            if (locHcm != null)
                            {
                                context.JobLocations.Add(new JobLocation { JobId = job.Id, LocationId = locHcm.Id });
                            }
                        }
                        context.SaveChanges();
                    }

                    EnsureCurationAndSubscriptionSchemaAndSeed(context);
                    EnsureSubCategorySchemaAndSeed(context);
                    EnsureRichTestDataSeed(context);
                    EnsureStaffRbacSchemaAndSeed(context);
                    EnsureTrustSafetySchemaAndSeed(context);
                    EnsureTrustSafetySampleDataSeed(context);
                    EnsureViettelMockApplicationsSeed(context);
                    EnsureAiAssistantSchemaAndSeed(context);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error seeding DB: " + ex.ToString());
                }
            }
        }

        private static void EnsureCurationAndSubscriptionSchemaAndSeed(AppDbContext context)
        {
            var ddl = @"
IF OBJECT_ID('dbo.PlacementSections', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PlacementSections (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Code NVARCHAR(50) NOT NULL UNIQUE,
        Name NVARCHAR(150) NOT NULL,
        TargetType NVARCHAR(20) NOT NULL,
        MaxSlots INT NOT NULL DEFAULT 12,
        IsActive BIT NOT NULL DEFAULT 1
    );
END;

IF OBJECT_ID('dbo.JobPlacements', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.JobPlacements (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        JobId INT NOT NULL,
        SectionId INT NOT NULL,
        Priority INT NOT NULL DEFAULT 100,
        BadgeText NVARCHAR(30) NULL,
        BadgeColor NVARCHAR(20) NULL,
        Source NVARCHAR(30) NOT NULL DEFAULT 'ADMIN_MANUAL',
        StartAt DATETIME NOT NULL DEFAULT GETDATE(),
        EndAt DATETIME NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedByUserId INT NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_JobPlacements_Jobs FOREIGN KEY (JobId) REFERENCES dbo.Jobs(Id),
        CONSTRAINT FK_JobPlacements_Sections FOREIGN KEY (SectionId) REFERENCES dbo.PlacementSections(Id)
    );
    CREATE INDEX IX_JobPlacements_Active ON dbo.JobPlacements(SectionId, IsActive, StartAt, EndAt, Priority DESC);
END;

IF OBJECT_ID('dbo.CompanyPlacements', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CompanyPlacements (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CompanyId INT NOT NULL,
        SectionId INT NOT NULL,
        Priority INT NOT NULL DEFAULT 100,
        BadgeText NVARCHAR(30) NULL,
        Source NVARCHAR(30) NOT NULL DEFAULT 'ADMIN_MANUAL',
        StartAt DATETIME NOT NULL DEFAULT GETDATE(),
        EndAt DATETIME NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedByUserId INT NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_CompanyPlacements_Companies FOREIGN KEY (CompanyId) REFERENCES dbo.Companies(Id),
        CONSTRAINT FK_CompanyPlacements_Sections FOREIGN KEY (SectionId) REFERENCES dbo.PlacementSections(Id)
    );
    CREATE INDEX IX_CompanyPlacements_Active ON dbo.CompanyPlacements(SectionId, IsActive, StartAt, EndAt, Priority DESC);
END;

IF OBJECT_ID('dbo.SubscriptionPlans', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SubscriptionPlans (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Code NVARCHAR(30) NOT NULL UNIQUE,
        Name NVARCHAR(100) NOT NULL,
        Description NVARCHAR(500) NULL,
        PriceMonthly DECIMAL(18,2) NOT NULL DEFAULT 0,
        DurationDays INT NOT NULL DEFAULT 30,
        MaxActiveJobs INT NOT NULL DEFAULT 5,
        BoostCreditsPerCycle INT NOT NULL DEFAULT 0,
        BoostDurationDays INT NOT NULL DEFAULT 7,
        FeaturedCompanySlot BIT NOT NULL DEFAULT 0,
        BadgeLabel NVARCHAR(30) NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        DisplayOrder INT NOT NULL DEFAULT 1
    );
END;

IF OBJECT_ID('dbo.CompanySubscriptions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CompanySubscriptions (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CompanyId INT NOT NULL,
        PlanId INT NOT NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'ACTIVE',
        StartDate DATETIME NOT NULL DEFAULT GETDATE(),
        EndDate DATETIME NOT NULL,
        RemainingBoosts INT NOT NULL DEFAULT 0,
        AutoRenew BIT NOT NULL DEFAULT 0,
        ApprovedByAdminId INT NULL,
        Note NVARCHAR(500) NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_CompanySubscriptions_Companies FOREIGN KEY (CompanyId) REFERENCES dbo.Companies(Id),
        CONSTRAINT FK_CompanySubscriptions_Plans FOREIGN KEY (PlanId) REFERENCES dbo.SubscriptionPlans(Id)
    );
    CREATE INDEX IX_CompanySubscriptions_Company_Status ON dbo.CompanySubscriptions(CompanyId, Status, EndDate);
END;

IF OBJECT_ID('dbo.SubscriptionTransactions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SubscriptionTransactions (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CompanyId INT NOT NULL,
        PlanId INT NOT NULL,
        SubscriptionId INT NULL,
        Amount DECIMAL(18,2) NOT NULL DEFAULT 0,
        PaymentMethod NVARCHAR(30) NOT NULL DEFAULT 'BANK_TRANSFER',
        TransactionCode NVARCHAR(100) NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'PENDING',
        ProofImageUrl NVARCHAR(500) NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        PaidAt DATETIME NULL,
        CONSTRAINT FK_SubscriptionTransactions_Companies FOREIGN KEY (CompanyId) REFERENCES dbo.Companies(Id),
        CONSTRAINT FK_SubscriptionTransactions_Plans FOREIGN KEY (PlanId) REFERENCES dbo.SubscriptionPlans(Id)
    );
END;

IF OBJECT_ID('dbo.JobBoostLogs', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.JobBoostLogs (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CompanyId INT NOT NULL,
        JobId INT NOT NULL,
        SubscriptionId INT NOT NULL,
        PlacementId INT NOT NULL,
        UsedByUserId INT NOT NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        ExpiresAt DATETIME NOT NULL
    );
END;
";
            context.Database.ExecuteSqlCommand(ddl);

            if (!context.PlacementSections.Any())
            {
                context.PlacementSections.Add(new PlacementSection { Code = "HOME_BEST_JOBS", Name = "Trang chủ - Việc làm tốt nhất", TargetType = "JOB", MaxSlots = 18, IsActive = true });
                context.PlacementSections.Add(new PlacementSection { Code = "HOME_ATTRACTIVE_JOBS", Name = "Trang chủ - Việc làm hấp dẫn", TargetType = "JOB", MaxSlots = 12, IsActive = true });
                context.PlacementSections.Add(new PlacementSection { Code = "SEARCH_JOB_TOP", Name = "Danh sách Việc làm - Ghim Top đầu", TargetType = "JOB", MaxSlots = 0, IsActive = true });
                context.PlacementSections.Add(new PlacementSection { Code = "HOME_TOP_BRANDS", Name = "Trang chủ - Thương hiệu lớn", TargetType = "COMPANY", MaxSlots = 12, IsActive = true });
                context.PlacementSections.Add(new PlacementSection { Code = "COMPANY_FEATURED", Name = "Danh sách Công ty - NTD nổi bật", TargetType = "COMPANY", MaxSlots = 0, IsActive = true });
                context.SaveChanges();
            }

            if (!context.SubscriptionPlans.Any())
            {
                context.SubscriptionPlans.Add(new SubscriptionPlan
                {
                    Code = "FREE",
                    Name = "Gói Cơ bản (Free)",
                    Description = "Phù hợp doanh nghiệp mới đăng ký, đăng tin tiêu chuẩn.",
                    PriceMonthly = 0,
                    DurationDays = 30,
                    MaxActiveJobs = 5,
                    BoostCreditsPerCycle = 0,
                    BoostDurationDays = 3,
                    FeaturedCompanySlot = false,
                    BadgeLabel = null,
                    IsActive = true,
                    DisplayOrder = 1
                });
                context.SubscriptionPlans.Add(new SubscriptionPlan
                {
                    Code = "PRO",
                    Name = "Gói Chuyên nghiệp (Pro)",
                    Description = "Tăng tốc tuyển dụng với 5 lượt Đẩy Top/tháng và xuất hiện tại Thương hiệu lớn.",
                    PriceMonthly = 1490000,
                    DurationDays = 30,
                    MaxActiveJobs = 20,
                    BoostCreditsPerCycle = 5,
                    BoostDurationDays = 7,
                    FeaturedCompanySlot = true,
                    BadgeLabel = "PRO EMPLOYER",
                    IsActive = true,
                    DisplayOrder = 2
                });
                context.SubscriptionPlans.Add(new SubscriptionPlan
                {
                    Code = "ENTERPRISE",
                    Name = "Gói Doanh nghiệp (Enterprise)",
                    Description = "Tối đa 100 tin tuyển dụng, 20 lượt Đẩy Top ưu tiên 14 ngày & huy hiệu Đối tác VIP.",
                    PriceMonthly = 3990000,
                    DurationDays = 30,
                    MaxActiveJobs = 100,
                    BoostCreditsPerCycle = 20,
                    BoostDurationDays = 14,
                    FeaturedCompanySlot = true,
                    BadgeLabel = "TOP PARTNER",
                    IsActive = true,
                    DisplayOrder = 3
                });
                context.SaveChanges();
            }
        }

        private static void EnsureSubCategorySchemaAndSeed(AppDbContext context)
        {
            var ddl = @"
IF OBJECT_ID('dbo.SubCategories', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SubCategories (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CategoryId INT NOT NULL,
        Name NVARCHAR(120) NOT NULL,
        Description NVARCHAR(500) NULL,
        CONSTRAINT FK_SubCategories_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories(Id)
    );
    CREATE INDEX IX_SubCategories_CategoryId ON dbo.SubCategories(CategoryId);
END;

IF OBJECT_ID('dbo.Job_SubCategories', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Job_SubCategories (
        JobId INT NOT NULL,
        SubCategoryId INT NOT NULL,
        CONSTRAINT PK_Job_SubCategories PRIMARY KEY (JobId, SubCategoryId),
        CONSTRAINT FK_JobSubCategories_Jobs FOREIGN KEY (JobId) REFERENCES dbo.Jobs(Id),
        CONSTRAINT FK_JobSubCategories_SubCategories FOREIGN KEY (SubCategoryId) REFERENCES dbo.SubCategories(Id)
    );
END;

IF COL_LENGTH('dbo.Candidate_JobAlerts', 'SubCategoryId') IS NULL
BEGIN
    ALTER TABLE dbo.Candidate_JobAlerts ADD SubCategoryId INT NULL;
    ALTER TABLE dbo.Candidate_JobAlerts ADD CONSTRAINT FK_CandidateJobAlerts_SubCategories FOREIGN KEY (SubCategoryId) REFERENCES dbo.SubCategories(Id);
END;

IF COL_LENGTH('dbo.Candidate_CareerExpectations', 'DesiredSubCategoryId') IS NULL
BEGIN
    ALTER TABLE dbo.Candidate_CareerExpectations ADD DesiredSubCategoryId INT NULL;
    ALTER TABLE dbo.Candidate_CareerExpectations ADD CONSTRAINT FK_CandidateCareerExpectations_SubCategories FOREIGN KEY (DesiredSubCategoryId) REFERENCES dbo.SubCategories(Id);
END;
";
            context.Database.ExecuteSqlCommand(ddl);

            // Seed 12 nhóm ngành & sub-categories bao quát thị trường tuyển dụng (nếu chưa có)
            var catalog = new System.Collections.Generic.Dictionary<string, (string Desc, string[] Subs)>
            {
                ["IT - Phần mềm"] = ("Lập trình, kiểm thử, quản trị hệ thống, dữ liệu", new[] {
                    "Backend Developer", "Frontend Developer", "Fullstack Developer", "Mobile App (iOS / Android / Flutter)",
                    "AI / Machine Learning / Data Science", "Data Engineer / BI", "DevOps / Cloud / SRE",
                    "QA / QC / Tester", "An toàn thông tin (Cybersecurity)", "Business Analyst (BA) / Product Owner", "Quản trị hệ thống / IT Helpdesk"
                }),
                ["Marketing - Truyền thông"] = ("Digital Marketing, SEO, Content, Brand", new[] {
                    "Digital Marketing (Ads)", "SEO / SEM", "Content Marketing / Copywriter", "Social Media / Community",
                    "Brand Marketing", "PR / Truyền thông", "Trade Marketing", "Tổ chức sự kiện (Event)"
                }),
                ["Kế toán - Tài chính"] = ("Kế toán thuế, kiểm toán, phân tích tài chính, ngân hàng", new[] {
                    "Kế toán tổng hợp", "Kế toán thuế", "Kế toán thanh toán / Công nợ",
                    "Kiểm toán (Audit)", "Phân tích tài chính (FP&A)", "Tín dụng / Quan hệ khách hàng Ngân hàng"
                }),
                ["Nhân sự - Tuyển dụng"] = ("Headhunt, HR General, C&B, Hành chính - Pháp lý", new[] {
                    "Tuyển dụng (TA / Headhunt)", "C&B (Lương thưởng & Phúc lợi)", "HRBP / HR Generalist",
                    "Đào tạo & Phát triển (L&D)", "Hành chính văn phòng / Trợ lý", "Pháp chế doanh nghiệp (Legal)"
                }),
                ["Kinh doanh - Bán hàng"] = ("Sales B2B, B2C, Phát triển thị trường", new[] {
                    "Sales B2B / Doanh nghiệp", "Sales B2C / Bán lẻ", "Telesales / Tư vấn viên",
                    "Phát triển thị trường (BD)", "Key Account Manager", "Kinh doanh Bất động sản"
                }),
                ["Thiết kế - Sáng tạo"] = ("Đồ họa, UI/UX, Video, Kiến trúc & Nội thất", new[] {
                    "Thiết kế đồ họa (Graphic Design)", "UI/UX Designer", "Video Editor / Motion Graphics",
                    "3D Artist / Game Art", "Kiến trúc / Thiết kế nội thất"
                }),
                ["Logistics - Chuỗi cung ứng"] = ("Xuất nhập khẩu, kho vận, mua hàng, vận tải", new[] {
                    "Xuất nhập khẩu (Import/Export)", "Mua hàng (Purchasing)", "Quản lý kho vận (Warehouse)",
                    "Điều phối vận tải", "Hoạch định chuỗi cung ứng (Supply Chain)"
                }),
                ["Kỹ thuật - Sản xuất"] = ("Cơ khí, điện tử, tự động hóa, vận hành nhà máy", new[] {
                    "Cơ khí - Chế tạo máy", "Điện - Điện tử - Tự động hóa", "Bảo trì công nghiệp",
                    "QA/QC Sản xuất", "Kỹ sư quy trình / Vận hành", "An toàn lao động (HSE)"
                }),
                ["Xây dựng - Bất động sản"] = ("Xây dựng dân dụng, dự toán, cơ điện lạnh MEP", new[] {
                    "Kỹ sư xây dựng dân dụng", "Giám sát thi công", "Kỹ sư QS / Dự toán",
                    "Cơ điện lạnh (MEP)", "Quản lý dự án xây dựng"
                }),
                ["Giáo dục - Đào tạo"] = ("Giảng dạy ngoại ngữ, chuyên ngành, học vụ, biên phiên dịch", new[] {
                    "Giáo viên / Giảng viên ngoại ngữ", "Giảng viên chuyên ngành / Mentor", "Tư vấn tuyển sinh / Giáo vụ", "Biên - Phiên dịch"
                }),
                ["Dịch vụ khách hàng - F&B / Du lịch"] = ("CSKH, nhà hàng, khách sạn, lữ hành", new[] {
                    "Chăm sóc khách hàng (CSKH)", "Lễ tân / Điều hành tour", "Quản lý F&B / Khách sạn", "Pha chế / Bếp / Phục vụ"
                }),
                ["Y tế - Dược phẩm"] = ("Thiết bị y tế, dược sĩ, bác sĩ, điều dưỡng", new[] {
                    "Trình dược viên / Thiết bị y tế", "Dược sĩ", "Bác sĩ / Điều dưỡng", "Kiểm nghiệm & Nghiên cứu dược"
                })
            };

            var existingCats = context.Categories.ToList();
            foreach (var kv in catalog)
            {
                var cat = existingCats.FirstOrDefault(c => string.Equals(c.Name, kv.Key, StringComparison.OrdinalIgnoreCase));
                if (cat == null)
                {
                    cat = new Category { Name = kv.Key, Description = kv.Value.Desc };
                    context.Categories.Add(cat);
                    context.SaveChanges();
                    existingCats.Add(cat);
                }

                var existingSubs = context.SubCategories.Where(s => s.CategoryId == cat.Id).ToList();
                foreach (var subName in kv.Value.Subs)
                {
                    if (!existingSubs.Any(s => string.Equals(s.Name, subName, StringComparison.OrdinalIgnoreCase)))
                    {
                        context.SubCategories.Add(new SubCategory
                        {
                            CategoryId = cat.Id,
                            Name = subName
                        });
                    }
                }
                context.SaveChanges();
            }
        }

        private static void EnsureRichTestDataSeed(AppDbContext context)
        {
            // Sentinel check: chỉ seed 1 lần duy nhất
            if (context.Users.Any(u => u.Email == "seed.cand01@nexustalent.local"))
            {
                return;
            }

            var today = DateTime.Today;
            var allCategories = context.Categories.ToList();
            var allSubCategories = context.SubCategories.ToList();
            var allLocations = context.Locations.ToList();
            var allLevels = context.Levels.ToList();
            var approvedCompanies = context.Companies.Where(c => !c.IsDeleted && c.Status == "APPROVED").ToList();
            if (!approvedCompanies.Any())
            {
                approvedCompanies = context.Companies.Where(c => !c.IsDeleted).ToList();
            }
            if (!approvedCompanies.Any() || !allCategories.Any() || !allSubCategories.Any() || !allLocations.Any())
            {
                return;
            }

            // 1. Gắn Sub-categories cho các Job hiện hữu chưa có SubCategory
            var existingJobs = context.Jobs.Where(j => !j.IsDeleted).ToList();
            var existingJobCats = context.JobCategories.ToList();
            var existingJobSubJobIds = context.JobSubCategories.Select(js => js.JobId).ToHashSet();
            foreach (var job in existingJobs)
            {
                if (existingJobSubJobIds.Contains(job.Id)) continue;
                var catIds = existingJobCats.Where(jc => jc.JobId == job.Id).Select(jc => jc.CategoryId).ToList();
                var matchingSubs = allSubCategories.Where(s => catIds.Contains(s.CategoryId)).Take(2).ToList();
                if (!matchingSubs.Any())
                {
                    matchingSubs = allSubCategories.Take(1).ToList();
                }
                foreach (var sub in matchingSubs)
                {
                    context.JobSubCategories.Add(new JobSubCategory { JobId = job.Id, SubCategoryId = sub.Id });
                }
            }
            context.SaveChanges();

            // 2. Seed 28 Ứng viên mới phân bổ đều trong 30 ngày gần nhất + CareerExpectation (kèm SubCategory) + Skills + CV
            string[] vnFirstNames = { "Nguyễn", "Trần", "Lê", "Phạm", "Hoàng", "Huỳnh", "Phan", "Vũ", "Đặng", "Bùi" };
            string[] vnMiddleNames = { "Minh", "Quốc", "Gia", "Thanh", "Ngọc", "Thảo", "Anh", "Đức", "Hoài", "Bảo" };
            string[] vnLastNames = { "Tuấn", "Linh", "Huy", "Trang", "Khang", "Nhi", "Nam", "Vy", "Dũng", "Phương", "Long", "Hà", "Đạt", "Mai" };
            string[] skillPool = { "C# / .NET", "Java Spring Boot", "ReactJS", "TypeScript", "SQL Server", "Python", "Docker", "Digital Marketing", "SEO", "Excel / PowerBI", "Kế toán thuế", "B2B Sales", "UI/UX Figma", "Logistics", "Tiếng Anh IELTS 7.0" };
            string[] jobTypes = { "FULL_TIME", "FULL_TIME", "FULL_TIME", "REMOTE", "PART_TIME" };

            var seededCandidates = new System.Collections.Generic.List<(Candidate Cand, CandidateCv Cv)>();
            var defaultPassHash = BCrypt.Net.BCrypt.HashPassword("Candidate@123");

            for (int i = 1; i <= 28; i++)
            {
                int dayOffset = (i * 30) / 28; // trải đều từ hôm nay đến 30 ngày trước
                var createdTime = today.AddDays(-dayOffset).AddHours(8 + (i % 12)).AddMinutes((i * 7) % 60);
                var email = $"seed.cand{i:00}@nexustalent.local";

                string fullName = $"{vnFirstNames[i % vnFirstNames.Length]} {vnMiddleNames[(i * 3) % vnMiddleNames.Length]} {vnLastNames[(i * 5) % vnLastNames.Length]}";
                var targetSub = allSubCategories[(i * 2) % allSubCategories.Count];
                var targetLoc = allLocations[i % allLocations.Count];
                decimal salMin = 10000000m + (i % 8) * 3000000m;

                var user = new User
                {
                    Email = email,
                    PasswordHash = defaultPassHash,
                    Role = "CANDIDATE",
                    Status = "ACTIVE",
                    IsEmailVerified = true,
                    IsDeleted = false,
                    CreatedAt = createdTime,
                    UpdatedAt = createdTime
                };

                var cand = new Candidate
                {
                    User = user,
                    FullName = fullName,
                    Phone = $"09{10000000 + i * 12345}",
                    Headline = $"Ứng viên chuyên môn {targetSub.Name}",
                    JobSearchStatus = true,
                    IsPublicProfile = (i % 2 == 0),
                    CreatedAt = createdTime,
                    UpdatedAt = createdTime
                };

                var cv = new CandidateCv
                {
                    Candidate = cand,
                    CvName = $"CV_{fullName.Replace(" ", "_")}_2026.pdf",
                    FileUrl = "/uploads/seed_cv.pdf",
                    IsDefault = true,
                    IsDeleted = false,
                    CreatedAt = createdTime
                };

                cand.CandidateCvs.Add(cv);
                for (int s = 0; s < 3; s++)
                {
                    cand.CandidateSkills.Add(new CandidateSkill
                    {
                        Candidate = cand,
                        SkillName = skillPool[(i + s * 4) % skillPool.Length]
                    });
                }

                context.Users.Add(user);
                context.Candidates.Add(cand);
                context.CandidateCareerExpectations.Add(new CandidateCareerExpectation
                {
                    Candidate = cand,
                    DesiredCategoryId = targetSub.CategoryId,
                    DesiredSubCategoryId = targetSub.Id,
                    DesiredLocationId = targetLoc.Id,
                    DesiredJobType = jobTypes[i % jobTypes.Length],
                    DesiredSalaryMin = salMin,
                    DesiredSalaryMax = salMin + 8000000m,
                    Summary = $"Mong muốn phát triển sự nghiệp chuyên sâu mảng {targetSub.Name}.",
                    UpdatedAt = createdTime
                });
                seededCandidates.Add((cand, cv));
            }
            context.SaveChanges();

            // 3. Seed 45 Tin tuyển dụng mới phủ đều 12 Category & Sub-categories, phân bổ đều 30 ngày gần nhất
            var seededJobs = new System.Collections.Generic.List<Job>();
            for (int j = 0; j < 45; j++)
            {
                int dayOffset = (j * 30) / 45; // trải đều mỗi ngày 1-2 tin trong 30 ngày
                var jobCreated = today.AddDays(-dayOffset).AddHours(9 + (j % 10)).AddMinutes((j * 11) % 60);
                var sub = allSubCategories[(j * 3) % allSubCategories.Count];
                var comp = approvedCompanies[j % approvedCompanies.Count];
                var level = allLevels.Any() ? allLevels[j % allLevels.Count] : null;
                var loc = allLocations[j % allLocations.Count];

                bool isAgreement = (j % 7 == 0);
                decimal minSal = 12000000m + (j % 9) * 3000000m;
                decimal maxSal = minSal + 10000000m;

                var job = new Job
                {
                    CompanyId = comp.Id,
                    LevelId = level?.Id,
                    Title = $"Tuyển {sub.Name} ({(level?.Name ?? "Middle")}) - #{j + 1}",
                    SalaryMin = isAgreement ? (decimal?)null : minSal,
                    SalaryMax = isAgreement ? (decimal?)null : maxSal,
                    IsSalaryAgreement = isAgreement,
                    JobDescription = $"• Tham gia triển khai công việc chuyên môn {sub.Name} tại {comp.CompanyName}.\n• Phối hợp cùng đội ngũ liên phòng ban để đạt KPI quý.\n• Báo cáo tiến độ và tối ưu quy trình làm việc.",
                    Benefits = "• Lương thưởng hấp dẫn, xét tăng lương định kỳ 2 lần/năm.\n• Đóng BHXH đầy đủ, khám sức khỏe định kỳ & du lịch công ty.\n• Môi trường trẻ trung, hỗ trợ đào tạo chuyên sâu.",
                    Quantity = 1 + (j % 4),
                    JobType = jobTypes[j % jobTypes.Length],
                    EducationLevel = "Đại học",
                    ExperienceRequired = $"{1 + (j % 4)} năm",
                    Status = "PUBLISHED",
                    Deadline = today.AddDays(15 + (j % 30)),
                    IsDeleted = false,
                    CreatedAt = jobCreated,
                    UpdatedAt = jobCreated
                };

                job.JobCategories.Add(new JobCategory { Job = job, CategoryId = sub.CategoryId });
                job.JobSubCategories.Add(new JobSubCategory { Job = job, SubCategoryId = sub.Id });
                var secondSub = allSubCategories.FirstOrDefault(s => s.CategoryId == sub.CategoryId && s.Id != sub.Id);
                if (secondSub != null && j % 2 == 0)
                {
                    job.JobSubCategories.Add(new JobSubCategory { Job = job, SubCategoryId = secondSub.Id });
                }
                job.JobLocations.Add(new JobLocation { Job = job, LocationId = loc.Id });

                context.Jobs.Add(job);
                seededJobs.Add(job);
            }
            context.SaveChanges();

            // 4. Seed 160 Đơn ứng tuyển + Phản hồi NTD (ApplicationHistories) phân bổ đều 30 ngày gần nhất
            var targetJobs = seededJobs.Concat(existingJobs.Where(j => j.Status == "PUBLISHED")).ToList();
            var usedPairs = new System.Collections.Generic.HashSet<string>(
                context.Applications.Select(a => a.JobId + "_" + a.CandidateId).ToList()
            );

            int createdApps = 0;
            int attempt = 0;
            while (createdApps < 160 && attempt < 600)
            {
                attempt++;
                var (cand, cv) = seededCandidates[attempt % seededCandidates.Count];
                var job = targetJobs[(attempt * 7 + createdApps) % targetJobs.Count];
                string pairKey = job.Id + "_" + cand.Id;
                if (usedPairs.Contains(pairKey)) continue;
                usedPairs.Add(pairKey);

                int dayOffset = (createdApps * 30) / 160; // ~5-6 đơn mỗi ngày suốt 30 ngày
                var appliedAt = today.AddDays(-dayOffset).AddHours(8 + (createdApps % 12)).AddMinutes((createdApps * 9) % 60);
                if (appliedAt < job.CreatedAt)
                {
                    appliedAt = job.CreatedAt.AddHours(2 + (createdApps % 10));
                    if (appliedAt > DateTime.Now) appliedAt = DateTime.Now.AddHours(-1);
                }

                // Tỷ lệ phễu: 20% PENDING, 25% VIEWED, 35% INTERVIEW, 20% REJECTED
                int bucket = createdApps % 20;
                string status = bucket < 4 ? "PENDING" : (bucket < 9 ? "VIEWED" : (bucket < 16 ? "INTERVIEW" : "REJECTED"));

                int responseHours = 2 + (createdApps * 3) % 40; // phản hồi sau 2 - 41 giờ
                var respondedAt = appliedAt.AddHours(responseHours);
                if (respondedAt > DateTime.Now) respondedAt = DateTime.Now;

                string empNote = status switch
                {
                    "VIEWED" => "Bộ phận Nhân sự đã tiếp nhận và xem xét CV của bạn.",
                    "INTERVIEW" => $"Thời gian: {today.AddDays(3 + (createdApps % 5)):dd/MM/yyyy} lúc 14:00\nHình thức: {(createdApps % 2 == 0 ? "Online (Google Meet)" : "Trực tiếp tại văn phòng")}\nĐịa điểm: Văn phòng công ty / Link họp sẽ gửi qua email\nGhi chú: Vui lòng mang theo laptop hoặc chuẩn bị giới thiệu dự án đã làm.",
                    "REJECTED" => "Cảm ơn bạn đã ứng tuyển. Hiện tại kinh nghiệm của bạn chưa thật sự phù hợp với yêu cầu vị trí này, chúng tôi xin lưu hồ sơ cho các đợt tuyển tới.",
                    _ => null
                };

                var app = new Application
                {
                    JobId = job.Id,
                    CandidateId = cand.Id,
                    CvId = cv.Id,
                    CoverLetter = $"Kính gửi Quý công ty, tôi rất quan tâm đến vị trí {job.Title} và tin rằng kinh nghiệm của mình phù hợp với yêu cầu công việc.",
                    Status = status,
                    EmployerNote = empNote,
                    IsDeleted = false,
                    AppliedAt = appliedAt,
                    UpdatedAt = status == "PENDING" ? appliedAt : respondedAt
                };

                if (status != "PENDING")
                {
                    var viewedAt = appliedAt.AddHours(Math.Max(1, responseHours / 2));
                    if (viewedAt > respondedAt) viewedAt = respondedAt;

                    app.ApplicationHistories.Add(new ApplicationHistory
                    {
                        Application = app,
                        OldStatus = "PENDING",
                        NewStatus = "VIEWED",
                        Note = "Nhà tuyển dụng đã mở xem CV",
                        CreatedAt = viewedAt
                    });

                    if (status == "INTERVIEW" || status == "REJECTED")
                    {
                        app.ApplicationHistories.Add(new ApplicationHistory
                        {
                            Application = app,
                            OldStatus = "VIEWED",
                            NewStatus = status,
                            Note = empNote,
                            CreatedAt = respondedAt
                        });
                    }
                }

                context.Applications.Add(app);
                createdApps++;
            }
            context.SaveChanges();
        }

        private static void EnsureStaffRbacSchemaAndSeed(AppDbContext context)
        {
            var ddl = @"
IF COL_LENGTH('dbo.Users', 'IsInternalStaff') IS NULL
    ALTER TABLE dbo.Users ADD IsInternalStaff BIT NOT NULL CONSTRAINT DF_Users_IsInternalStaff DEFAULT 0;

IF COL_LENGTH('dbo.Users', 'IsSuperAdmin') IS NULL
    ALTER TABLE dbo.Users ADD IsSuperAdmin BIT NOT NULL CONSTRAINT DF_Users_IsSuperAdmin DEFAULT 0;

IF OBJECT_ID('dbo.Internal_Staff_Profiles', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Internal_Staff_Profiles (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        UserId INT NOT NULL UNIQUE,
        FullName NVARCHAR(150) NOT NULL,
        Phone NVARCHAR(30) NULL,
        DepartmentNote NVARCHAR(250) NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'ACTIVE',
        InvitedByUserId INT NULL,
        JoinedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
        CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_StaffProfiles_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(Id)
    );
END;

IF OBJECT_ID('dbo.Internal_Staff_Invitations', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Internal_Staff_Invitations (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Email NVARCHAR(255) NOT NULL,
        FullName NVARCHAR(150) NOT NULL,
        DepartmentNote NVARCHAR(250) NULL,
        Token NVARCHAR(120) NOT NULL UNIQUE,
        Status NVARCHAR(20) NOT NULL DEFAULT 'PENDING',
        InitialGroupIdsJson NVARCHAR(MAX) NULL,
        InitialPermissionsJson NVARCHAR(MAX) NULL,
        InvitedByUserId INT NOT NULL,
        ExpiresAt DATETIME2 NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
    );
END;

IF OBJECT_ID('dbo.Permissions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Permissions (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Code NVARCHAR(100) NOT NULL UNIQUE,
        Name NVARCHAR(150) NOT NULL,
        ModuleGroup NVARCHAR(50) NOT NULL,
        Description NVARCHAR(300) NULL,
        IsSensitive BIT NOT NULL DEFAULT 0
    );
END;

IF OBJECT_ID('dbo.Permission_Groups', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Permission_Groups (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Code NVARCHAR(80) NOT NULL UNIQUE,
        Name NVARCHAR(150) NOT NULL,
        Description NVARCHAR(300) NULL,
        IsSystemDefault BIT NOT NULL DEFAULT 0,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
    );
END;

IF OBJECT_ID('dbo.Permission_Group_Items', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Permission_Group_Items (
        GroupId INT NOT NULL,
        PermissionId INT NOT NULL,
        CanDelegate BIT NOT NULL DEFAULT 0,
        CONSTRAINT PK_PermissionGroupItems PRIMARY KEY (GroupId, PermissionId),
        CONSTRAINT FK_PGI_Group FOREIGN KEY (GroupId) REFERENCES dbo.Permission_Groups(Id),
        CONSTRAINT FK_PGI_Permission FOREIGN KEY (PermissionId) REFERENCES dbo.Permissions(Id)
    );
END;

IF OBJECT_ID('dbo.Staff_Permission_Groups', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Staff_Permission_Groups (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        StaffUserId INT NOT NULL,
        GroupId INT NOT NULL,
        AssignedByUserId INT NULL,
        AssignedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_SPG_User FOREIGN KEY (StaffUserId) REFERENCES dbo.Users(Id),
        CONSTRAINT FK_SPG_Group FOREIGN KEY (GroupId) REFERENCES dbo.Permission_Groups(Id)
    );
END;

IF OBJECT_ID('dbo.Staff_Direct_Permissions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Staff_Direct_Permissions (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        StaffUserId INT NOT NULL,
        PermissionId INT NOT NULL,
        CanDelegate BIT NOT NULL DEFAULT 0,
        SourceType NVARCHAR(30) NOT NULL,
        GrantedByUserId INT NULL,
        ParentDelegationId INT NULL,
        ExpiresAt DATETIME2 NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_SDP_User FOREIGN KEY (StaffUserId) REFERENCES dbo.Users(Id),
        CONSTRAINT FK_SDP_Permission FOREIGN KEY (PermissionId) REFERENCES dbo.Permissions(Id)
    );
END;

IF OBJECT_ID('dbo.Permission_Requests', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Permission_Requests (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        RequesterUserId INT NOT NULL,
        PermissionId INT NOT NULL,
        RequestReason NVARCHAR(500) NOT NULL,
        RequestCanDelegate BIT NOT NULL DEFAULT 0,
        RequestedDays INT NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'PENDING',
        ReviewedByUserId INT NULL,
        ReviewNote NVARCHAR(500) NULL,
        ReviewedAt DATETIME2 NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_PR_User FOREIGN KEY (RequesterUserId) REFERENCES dbo.Users(Id),
        CONSTRAINT FK_PR_Permission FOREIGN KEY (PermissionId) REFERENCES dbo.Permissions(Id)
    );
END;

IF OBJECT_ID('dbo.Permission_Requests', 'U') IS NOT NULL AND COL_LENGTH('dbo.Permission_Requests', 'BatchCode') IS NULL
    ALTER TABLE dbo.Permission_Requests ADD BatchCode NVARCHAR(50) NULL;

IF OBJECT_ID('dbo.Staff_Audit_Logs', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Staff_Audit_Logs (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        ActorUserId INT NOT NULL,
        TargetUserId INT NULL,
        ActionType NVARCHAR(60) NOT NULL,
        Detail NVARCHAR(1000) NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
    );
END;
";
            context.Database.ExecuteSqlCommand(ddl);

            // Đánh dấu Admin gốc hiện hữu thành SuperAdmin (chỉ khi chưa có SuperAdmin nào)
            if (!context.Users.Any(u => u.IsSuperAdmin))
            {
                context.Database.ExecuteSqlCommand(
                    "UPDATE dbo.Users SET IsSuperAdmin = 1, IsInternalStaff = 1 WHERE UPPER(Role) = 'ADMIN' AND IsDeleted = 0;"
                );
            }

            // Seed 22 Permissions chuẩn
            var permDefs = new (string Code, string Name, string Group, string Desc, bool Sensitive)[]
            {
                ("ANALYTICS.DASHBOARD", "Xem Thống kê chung", "ANALYTICS", "Truy cập trang tổng quan KPI & xu hướng sàn", false),
                ("ANALYTICS.FUNNEL", "Xem Phễu Ứng tuyển", "ANALYTICS", "Xem hiệu suất phản hồi NTD, tỷ lệ phỏng vấn", false),
                ("ANALYTICS.CATEGORY", "Xem Ngành nghề & Sub", "ANALYTICS", "Xem biểu đồ và chi tiết cung - cầu ngành nghề", false),
                ("ANALYTICS.MARKET", "Xem Thị trường & Lương", "ANALYTICS", "Xem mặt bằng lương, khu vực và kỹ năng", false),
                ("ANALYTICS.EXPORT", "Xuất báo cáo CSV", "ANALYTICS", "Tải xuống dữ liệu thống kê CSV", false),
                ("ANALYTICS.REPORT", "Xem Dashboard Báo cáo & Rủi ro", "ANALYTICS", "Xem thống kê báo cáo vi phạm, lừa đảo và Blacklist", false),

                ("COMPANY.VIEW", "Xem hồ sơ Doanh nghiệp", "MODERATION", "Xem danh sách doanh nghiệp chờ duyệt & tra cứu MST", false),
                ("COMPANY.APPROVE", "Phê duyệt / Khóa Doanh nghiệp", "MODERATION", "Duyệt, từ chối, khóa hoặc mở khóa doanh nghiệp", true),
                ("REPORT.VIEW", "Xem Báo cáo Vi phạm", "MODERATION", "Xem danh sách báo cáo tin tuyển dụng & doanh nghiệp vi phạm", false),
                ("REPORT.RESOLVE", "Xử lý Báo cáo Vi phạm", "MODERATION", "Khóa tin vi phạm hoặc bác bỏ báo cáo", true),
                ("REPORT.BLACKLIST_COMPANY", "Khóa dây chuyền Doanh nghiệp & Blacklist", "MODERATION", "Khóa toàn bộ doanh nghiệp, tin, gói cước và quản lý Blacklist", true),
                ("REPORT.SETTINGS_MANAGE", "Cấu hình ngưỡng Trust & Safety", "MODERATION", "Chỉnh sửa thông số tự động tạm ẩn và từ khóa rủi ro", true),
                ("JOB.VIEW", "Xem Quản lý Việc làm", "MODERATION", "Xem danh sách & chi tiết tin tuyển dụng toàn sàn", false),
                ("JOB.MODERATE", "Đóng / Khóa / Mở lại Việc làm", "MODERATION", "Can thiệp trạng thái tin tuyển dụng trên sàn", true),
                ("CATEGORY.MANAGE", "Quản lý Danh mục & Sub", "MODERATION", "Thêm, sửa, xóa danh mục chính & chuyên môn con", false),

                ("CURATION.VIEW", "Xem Điều phối Đề xuất", "CURATION_SUB", "Xem danh sách tin và NTD đang được ghim Top/Section", false),
                ("CURATION.MANAGE", "Quản lý Đề xuất Top/Section", "CURATION_SUB", "Tạo, sửa, gỡ đề xuất tin & thương hiệu nổi bật", false),
                ("PLAN.MANAGE", "Quản lý Gói dịch vụ (Plans)", "CURATION_SUB", "Thiết lập bảng giá, hạn mức tin và lượt Đẩy Top", true),
                ("SUBSCRIPTION.VIEW", "Xem Subscription & Giao dịch", "CURATION_SUB", "Theo dõi gói đang dùng & lịch sử giao dịch", false),
                ("SUBSCRIPTION.MANAGE", "Cấp gói / Duyệt thanh toán", "CURATION_SUB", "Cấp gói thủ công, hủy gói, duyệt/từ chối giao dịch", true),

                ("USER.VIEW", "Xem Tài khoản Người dùng", "SYSTEM", "Xem danh sách & chi tiết Ứng viên, Nhà tuyển dụng, Users", false),
                ("USER.MANAGE", "Khóa / Mở khóa / Xác thực User", "SYSTEM", "Xác thực email thủ công và khóa/mở khóa tài khoản", true),

                ("STAFF.VIEW", "Xem Nhân sự NexusTalent", "STAFF_HR", "Xem danh sách nhân sự nội bộ và cấu hình quyền", false),
                ("STAFF.INVITE", "Mời & Quản lý Nhân sự", "STAFF_HR", "Gửi email mời nhân sự mới, thu hồi lời mời, tạm khóa NV", true),
                ("STAFF.PERMISSION_MANAGE", "Quản lý Phân quyền & Duyệt yêu cầu", "STAFF_HR", "Tạo/sửa nhóm quyền, cấp/thu hồi quyền & duyệt xin quyền", true),
                ("AI.ASSISTANT_USE", "Sử dụng Trợ lý AI Admin", "SYSTEM", "Mở và chat với Trợ lý AI tra cứu dữ liệu tuyển dụng", false),
                ("AI.SETTINGS_MANAGE", "Quản trị Cấu hình & Hạn mức AI", "SYSTEM", "Điều chỉnh hạn mức token toàn cục, cấp thêm quota nhân viên và xem audit log AI", true)
            };

            var existingPerms = context.Permissions.ToList();
            foreach (var p in permDefs)
            {
                if (!existingPerms.Any(x => x.Code == p.Code))
                {
                    var entity = new Permission
                    {
                        Code = p.Code,
                        Name = p.Name,
                        ModuleGroup = p.Group,
                        Description = p.Desc,
                        IsSensitive = p.Sensitive
                    };
                    context.Permissions.Add(entity);
                    existingPerms.Add(entity);
                }
            }
            context.SaveChanges();

            // Seed 4 Nhóm quyền mẫu
            var groupDefs = new (string Code, string Name, string Desc, string[] PermCodes)[]
            {
                ("MODERATOR", "Kiểm duyệt viên (Moderator)", "Kiểm duyệt đăng ký doanh nghiệp, xử lý báo cáo vi phạm và giám sát tin tuyển dụng.",
                    new[] { "ANALYTICS.DASHBOARD", "COMPANY.VIEW", "COMPANY.APPROVE", "REPORT.VIEW", "REPORT.RESOLVE", "JOB.VIEW", "JOB.MODERATE" }),
                ("CURATION_GROWTH", "Điều phối & Kinh doanh (Growth)", "Điều phối tin & thương hiệu lên Top/Section và xử lý gói Subscription.",
                    new[] { "ANALYTICS.DASHBOARD", "ANALYTICS.CATEGORY", "CURATION.VIEW", "CURATION.MANAGE", "SUBSCRIPTION.VIEW", "SUBSCRIPTION.MANAGE" }),
                ("DATA_ANALYST", "Chuyên viên Phân tích Dữ liệu", "Theo dõi toàn bộ bảng phân tích, xuất CSV và quản lý danh mục ngành nghề.",
                    new[] { "ANALYTICS.DASHBOARD", "ANALYTICS.FUNNEL", "ANALYTICS.CATEGORY", "ANALYTICS.MARKET", "ANALYTICS.EXPORT", "CATEGORY.MANAGE" }),
                ("SUPPORT_OPS", "Hỗ trợ Vận hành (Support Ops)", "Tra cứu và hỗ trợ tài khoản Ứng viên, Nhà tuyển dụng trên sàn.",
                    new[] { "ANALYTICS.DASHBOARD", "USER.VIEW", "USER.MANAGE", "COMPANY.VIEW", "JOB.VIEW" })
            };

            var permByCode = context.Permissions.ToDictionary(p => p.Code, p => p);
            var existingGroups = context.PermissionGroups.ToList();
            foreach (var g in groupDefs)
            {
                if (!existingGroups.Any(x => x.Code == g.Code))
                {
                    var grp = new PermissionGroup
                    {
                        Code = g.Code,
                        Name = g.Name,
                        Description = g.Desc,
                        IsSystemDefault = true,
                        IsActive = true
                    };
                    foreach (var code in g.PermCodes)
                    {
                        if (permByCode.TryGetValue(code, out var perm))
                        {
                            grp.Items.Add(new PermissionGroupItem
                            {
                                PermissionGroup = grp,
                                PermissionId = perm.Id,
                                CanDelegate = false
                            });
                        }
                    }
                    context.PermissionGroups.Add(grp);
                }
            }
            context.SaveChanges();
        }

        private static void EnsureTrustSafetySchemaAndSeed(AppDbContext context)
        {
            var ddl = @"
IF OBJECT_ID('dbo.Job_Reports', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Job_Reports (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        JobId INT NULL,
        TargetType NVARCHAR(20) NOT NULL DEFAULT 'JOB',
        CompanyId INT NULL,
        ReporterUserId INT NULL,
        ReporterEmail NVARCHAR(255) NOT NULL,
        ReporterName NVARCHAR(255) NULL,
        Reason NVARCHAR(100) NOT NULL,
        Description NVARCHAR(2000) NOT NULL,
        SuspectContact NVARCHAR(255) NULL,
        TrustWeight INT NOT NULL DEFAULT 1,
        IsHighRisk BIT NOT NULL DEFAULT 0,
        MatchedKeywords NVARCHAR(500) NULL,
        Status NVARCHAR(50) NOT NULL DEFAULT 'PENDING',
        AdminNote NVARCHAR(1000) NULL,
        ReviewedByUserId INT NULL,
        ActionTaken NVARCHAR(50) NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        ResolvedAt DATETIME NULL
    );
END
ELSE
BEGIN
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Job_Reports') AND name = 'JobId' AND is_nullable = 0)
        ALTER TABLE dbo.Job_Reports ALTER COLUMN JobId INT NULL;

    IF COL_LENGTH('dbo.Job_Reports', 'TargetType') IS NULL
        ALTER TABLE dbo.Job_Reports ADD TargetType NVARCHAR(20) NOT NULL CONSTRAINT DF_JobReports_TargetType DEFAULT 'JOB';
    IF COL_LENGTH('dbo.Job_Reports', 'CompanyId') IS NULL
        ALTER TABLE dbo.Job_Reports ADD CompanyId INT NULL;
    IF COL_LENGTH('dbo.Job_Reports', 'SuspectContact') IS NULL
        ALTER TABLE dbo.Job_Reports ADD SuspectContact NVARCHAR(255) NULL;
    IF COL_LENGTH('dbo.Job_Reports', 'TrustWeight') IS NULL
        ALTER TABLE dbo.Job_Reports ADD TrustWeight INT NOT NULL CONSTRAINT DF_JobReports_TrustWeight DEFAULT 1;
    IF COL_LENGTH('dbo.Job_Reports', 'IsHighRisk') IS NULL
        ALTER TABLE dbo.Job_Reports ADD IsHighRisk BIT NOT NULL CONSTRAINT DF_JobReports_IsHighRisk DEFAULT 0;
    IF COL_LENGTH('dbo.Job_Reports', 'MatchedKeywords') IS NULL
        ALTER TABLE dbo.Job_Reports ADD MatchedKeywords NVARCHAR(500) NULL;
    IF COL_LENGTH('dbo.Job_Reports', 'ReviewedByUserId') IS NULL
        ALTER TABLE dbo.Job_Reports ADD ReviewedByUserId INT NULL;
    IF COL_LENGTH('dbo.Job_Reports', 'ActionTaken') IS NULL
        ALTER TABLE dbo.Job_Reports ADD ActionTaken NVARCHAR(50) NULL;
END

IF OBJECT_ID('dbo.Report_Evidences', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Report_Evidences (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ReportId INT NOT NULL,
        FileUrl NVARCHAR(500) NOT NULL,
        FileName NVARCHAR(255) NULL,
        ContentType NVARCHAR(100) NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
    );
END

IF OBJECT_ID('dbo.Entity_Blacklists', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Entity_Blacklists (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        EntityType NVARCHAR(30) NOT NULL,
        EntityValue NVARCHAR(255) NOT NULL,
        Reason NVARCHAR(500) NULL,
        SourceCompanyId INT NULL,
        CreatedByUserId INT NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        ExpiresAt DATETIME NULL
    );
END

IF OBJECT_ID('dbo.Trust_Safety_Settings', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Trust_Safety_Settings (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        MinIndependentReports INT NOT NULL DEFAULT 3,
        MinTrustWeightScore INT NOT NULL DEFAULT 7,
        WindowHours INT NOT NULL DEFAULT 48,
        MinHighRiskEvidenceReports INT NOT NULL DEFAULT 2,
        ApplyEligibilityDays INT NOT NULL DEFAULT 7,
        AlertApplicantsDays INT NOT NULL DEFAULT 7,
        MaxReportsPerDay INT NOT NULL DEFAULT 5,
        AutoQuarantineEnabled BIT NOT NULL DEFAULT 1,
        HighRiskKeywords NVARCHAR(2000) NULL,
        UpdatedByUserId INT NULL,
        UpdatedAt DATETIME NOT NULL DEFAULT GETDATE()
    );
END
";
            context.Database.ExecuteSqlCommand(ddl);

            // Ensure CHECK constraints on Companies.Status and Jobs.Status allow 'UNDER_REVIEW' and 'BLOCKED'
            context.Database.ExecuteSqlCommand(@"
                DECLARE @sql NVARCHAR(MAX) = N'';
                SELECT @sql += N'ALTER TABLE dbo.Companies DROP CONSTRAINT ' + QUOTENAME(cc.name) + N';'
                FROM sys.check_constraints cc
                INNER JOIN sys.columns col ON cc.parent_object_id = col.object_id AND cc.parent_column_id = col.column_id
                WHERE cc.parent_object_id = OBJECT_ID('dbo.Companies') AND col.name = 'Status';

                SELECT @sql += N'ALTER TABLE dbo.Jobs DROP CONSTRAINT ' + QUOTENAME(cc.name) + N';'
                FROM sys.check_constraints cc
                INNER JOIN sys.columns col ON cc.parent_object_id = col.object_id AND cc.parent_column_id = col.column_id
                WHERE cc.parent_object_id = OBJECT_ID('dbo.Jobs') AND col.name = 'Status';

                IF LEN(@sql) > 0 EXEC sp_executesql @sql;

                ALTER TABLE dbo.Companies ADD CONSTRAINT CK_Companies_Status_V2
                    CHECK (Status IN ('PENDING', 'APPROVED', 'ACTIVE', 'REJECTED', 'BLOCKED', 'UNDER_REVIEW'));
                ALTER TABLE dbo.Jobs ADD CONSTRAINT CK_Jobs_Status_V2
                    CHECK (Status IN ('DRAFT', 'PUBLISHED', 'CLOSED', 'EXPIRED', 'BLOCKED', 'UNDER_REVIEW'));

                IF COL_LENGTH('dbo.Jobs', 'Requirements') IS NULL
                    ALTER TABLE dbo.Jobs ADD Requirements NVARCHAR(MAX) NULL;
            ");

            // Backfill CompanyId on existing Job_Reports where missing
            context.Database.ExecuteSqlCommand(@"
                UPDATE r
                SET r.CompanyId = j.CompanyId
                FROM dbo.Job_Reports r
                INNER JOIN dbo.Jobs j ON r.JobId = j.Id
                WHERE r.CompanyId IS NULL;
            ");

            if (!context.TrustSafetySettings.Any())
            {
                context.TrustSafetySettings.Add(new TrustSafetySetting());
                context.SaveChanges();
            }
        }

        private static void EnsureTrustSafetySampleDataSeed(AppDbContext context)
        {
            if (context.Companies.Any(c => c.TaxCode == "0399887766"))
                return;

            var now = DateTime.Now;
            var candidates = context.Candidates.Where(c => !c.IsDeleted).OrderBy(c => c.Id).Take(6).ToList();
            if (!candidates.Any()) return;

            var demoCandidateUser = context.Users.FirstOrDefault(u => u.Email == "candidate@test.com" && !u.IsDeleted);
            var demoCandidate = demoCandidateUser != null
                ? candidates.FirstOrDefault(c => c.UserId == demoCandidateUser.Id) ?? candidates.First()
                : candidates.First();

            var passHash = BCrypt.Net.BCrypt.HashPassword("Employer@123");

            // 1. Tạo 2 Doanh nghiệp mẫu phục vụ test Trust & Safety
            var scamUser1 = context.Users.FirstOrDefault(u => u.Email == "hr.toancau.demo@scamtest.local");
            if (scamUser1 == null)
            {
                scamUser1 = new User { Email = "hr.toancau.demo@scamtest.local", PasswordHash = passHash, Role = "EMPLOYER", Status = "ACTIVE", IsEmailVerified = true, CreatedAt = now.AddDays(-20) };
                context.Users.Add(scamUser1);
            }
            var scamUser2 = context.Users.FirstOrDefault(u => u.Email == "tuyendung.nexusplus@mlmtest.local");
            if (scamUser2 == null)
            {
                scamUser2 = new User { Email = "tuyendung.nexusplus@mlmtest.local", PasswordHash = passHash, Role = "EMPLOYER", Status = "ACTIVE", IsEmailVerified = true, CreatedAt = now.AddDays(-18) };
                context.Users.Add(scamUser2);
            }
            context.SaveChanges();

            var compGlobal = new Company
            {
                CompanyName = "Công ty TNHH Đầu tư Việc làm Toàn Cầu",
                TaxCode = "0399887766",
                Address = "Tầng 9, Tòa nhà Demo, Quận 1, TP.HCM",
                Website = "https://global-jobs-demo.local",
                BusinessLicenseUrl = "/uploads/licenses/sample_global.pdf",
                Description = "Doanh nghiệp dữ liệu mẫu phục vụ kiểm thử nghiệp vụ báo cáo thu phí, lừa đảo và khóa dây chuyền.",
                Status = "APPROVED",
                CreatedAt = now.AddDays(-18)
            };
            var compMlm = new Company
            {
                CompanyName = "Tập đoàn Kinh doanh Hệ thống NexusPlus",
                TaxCode = "0399112233",
                Address = "Số 88 Đường Nguyễn Trãi, Thanh Xuân, Hà Nội",
                Website = "https://nexusplus-mlm-demo.local",
                BusinessLicenseUrl = "/uploads/licenses/sample_mlm.pdf",
                Description = "Doanh nghiệp dữ liệu mẫu đang ở trạng thái Auto-Quarantine (UNDER_REVIEW) để kiểm thử xử lý báo cáo đa cấp.",
                Status = "UNDER_REVIEW",
                CreatedAt = now.AddDays(-15)
            };
            context.Companies.Add(compGlobal);
            context.Companies.Add(compMlm);
            context.SaveChanges();

            context.CompanyMembers.Add(new CompanyMember { CompanyId = compGlobal.Id, UserId = scamUser1.Id, CompanyRole = "ADMIN", JoinedAt = now.AddDays(-18) });
            context.CompanyMembers.Add(new CompanyMember { CompanyId = compMlm.Id, UserId = scamUser2.Id, CompanyRole = "ADMIN", JoinedAt = now.AddDays(-15) });
            context.SaveChanges();

            // 2. Tạo tin tuyển dụng mẫu (gồm tin UNDER_REVIEW và tin PUBLISHED để ứng viên test)
            var jobQuarantined = new Job
            {
                CompanyId = compGlobal.Id,
                Title = "Cộng tác viên Nhập liệu Online - Việc nhẹ lương cao 25 triệu/tháng",
                SalaryMin = 18000000,
                SalaryMax = 25000000,
                JobDescription = "Làm việc tại nhà 2h/ngày, yêu cầu đặt cọc phí giữ chỗ 500k và nhắn Telegram để nhận nhiệm vụ.",
                Benefits = "Hoa hồng hệ thống cao, không cần kinh nghiệm.",
                Quantity = 20,
                JobType = "REMOTE",
                WorkProvince = "TP. Hồ Chí Minh",
                Deadline = now.AddDays(30),
                Status = "UNDER_REVIEW",
                CreatedAt = now.AddDays(-6)
            };
            var jobPublishedSuspect = new Job
            {
                CompanyId = compGlobal.Id,
                Title = "Nhân viên Kinh doanh & Phát triển Hệ thống Đối tác (Thu nhập 30M+)",
                SalaryMin = 15000000,
                SalaryMax = 35000000,
                JobDescription = "Tuyển gấp nhân sự phát triển mạng lưới khách hàng. Phỏng vấn đi làm ngay, thu phí đồng phục 350k khi nhận việc.",
                Benefits = "Thưởng doanh số hệ thống, du lịch hàng quý.",
                Quantity = 10,
                JobType = "FULL_TIME",
                WorkProvince = "TP. Hồ Chí Minh",
                Deadline = now.AddDays(25),
                Status = "PUBLISHED",
                CreatedAt = now.AddDays(-4)
            };
            var jobMlm = new Job
            {
                CompanyId = compMlm.Id,
                Title = "Chuyên viên Tư vấn Tài chính 4.0 (Tuyển dụng liên tục)",
                SalaryMin = 20000000,
                SalaryMax = 45000000,
                JobDescription = "Xây dựng đội nhóm kinh doanh đa tầng, không áp doanh số cứng, nhắn Zalo để được hướng dẫn nộp phí hồ sơ.",
                Benefits = "Hoa hồng 40% theo cấp bậc hệ thống.",
                Quantity = 15,
                JobType = "FULL_TIME",
                WorkProvince = "Hà Nội",
                Deadline = now.AddDays(20),
                Status = "PUBLISHED",
                CreatedAt = now.AddDays(-5)
            };
            context.Jobs.Add(jobQuarantined);
            context.Jobs.Add(jobPublishedSuspect);
            context.Jobs.Add(jobMlm);
            context.SaveChanges();

            // 3. Tạo Application trong 7 ngày gần nhất cho candidate@test.com và các ứng viên mẫu
            // Giúp đăng nhập candidate@test.com là đủ điều kiện 7 ngày để test Report Job & Report Company ngay!
            var existingPublishedJob = context.Jobs.FirstOrDefault(j => !j.IsDeleted && j.Status == "PUBLISHED" && j.CompanyId != compGlobal.Id && j.CompanyId != compMlm.Id);
            var jobsToApply = new List<Job> { jobPublishedSuspect, jobQuarantined };
            if (existingPublishedJob != null) jobsToApply.Add(existingPublishedJob);

            var defaultCvId = context.CandidateCvs.Where(cv => !cv.IsDeleted).Select(cv => cv.Id).FirstOrDefault();
            if (defaultCvId == 0)
            {
                var sampleCv = new CandidateCv
                {
                    CandidateId = demoCandidate.Id,
                    CvName = "CV Mẫu Kiểm Thử",
                    FileUrl = "/uploads/cvs/sample.pdf",
                    IsDefault = true,
                    CreatedAt = now
                };
                context.CandidateCvs.Add(sampleCv);
                context.SaveChanges();
                defaultCvId = sampleCv.Id;
            }

            foreach (var j in jobsToApply)
            {
                if (!context.Applications.Any(a => a.CandidateId == demoCandidate.Id && a.JobId == j.Id))
                {
                    var candCvId = context.CandidateCvs.Where(cv => cv.CandidateId == demoCandidate.Id && !cv.IsDeleted).Select(cv => cv.Id).FirstOrDefault();
                    context.Applications.Add(new Application
                    {
                        JobId = j.Id,
                        CandidateId = demoCandidate.Id,
                        CvId = candCvId > 0 ? candCvId : defaultCvId,
                        CoverLetter = "Ứng tuyển kiểm thử hệ thống.",
                        Status = "PENDING",
                        AppliedAt = now.AddDays(-2)
                    });
                }
            }
            foreach (var c in candidates.Skip(1).Take(3))
            {
                if (!context.Applications.Any(a => a.CandidateId == c.Id && a.JobId == jobQuarantined.Id))
                {
                    var candCvId = context.CandidateCvs.Where(cv => cv.CandidateId == c.Id && !cv.IsDeleted).Select(cv => cv.Id).FirstOrDefault();
                    context.Applications.Add(new Application
                    {
                        JobId = jobQuarantined.Id,
                        CandidateId = c.Id,
                        CvId = candCvId > 0 ? candCvId : defaultCvId,
                        CoverLetter = "Ứng tuyển vị trí cộng tác viên.",
                        Status = "PENDING",
                        AppliedAt = now.AddDays(-3)
                    });
                }
            }
            context.SaveChanges();

            // 4. Tạo ảnh bằng chứng mẫu trong wwwroot/uploads/evidences
            var evidenceDir = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "wwwroot", "uploads", "evidences");
            System.IO.Directory.CreateDirectory(evidenceDir);
            byte[] samplePng = Convert.FromBase64String(
                "iVBORw0KGgoAAAANSUhEUgAAAEAAAABACAIAAAAlC+aJAAAAWElEQVR42u3PQQ0AAAgEIP1/2j3gQ3A6" +
                "WJJN0yRJkiRJkiRJkiRJkiRJkiRJkiRJkiRJkiRJkiRJkiRJkiRJkiRJkiRJkiRJkiRJkiRJkiTpZQFv" +
                "4gABu30y/gAAAABJRU5ErkJggg==");
            var evFile1 = System.IO.Path.Combine(evidenceDir, "sample_scam_chat.png");
            var evFile2 = System.IO.Path.Combine(evidenceDir, "sample_fee_receipt.png");
            if (!System.IO.File.Exists(evFile1)) System.IO.File.WriteAllBytes(evFile1, samplePng);
            if (!System.IO.File.Exists(evFile2)) System.IO.File.WriteAllBytes(evFile2, samplePng);

            // 5. Seed 14 Báo cáo trải đều 14 ngày & đủ 9 case cố định
            var userById = context.Users.ToDictionary(u => u.Id, u => u);
            var sampleReports = new (string TargetType, int? JobId, int CompanyId, int CandIdx, string Reason, string Desc, string Contact, int Weight, bool HighRisk, string Keywords, string Status, int DaysAgo, bool AttachEvidence)[]
            {
                ("JOB", jobQuarantined.Id, compGlobal.Id, 0, "SCAM_FEES", "Nhà tuyển dụng nhắn Zalo yêu cầu chuyển khoản 500.000đ phí giữ chỗ trước khi nhận tài liệu nhập liệu.", "0901234567 (Zalo HR)", 5, true, "chuyển khoản, phí giữ chỗ", "PENDING", 1, true),
                ("JOB", jobQuarantined.Id, compGlobal.Id, 1, "DATA_HARVEST", "Yêu cầu chụp 2 mặt CCCD và gửi mã OTP ngân hàng qua Telegram để xác minh hồ sơ.", "@tuyendung_nhaplieu_tg", 5, true, "telegram", "PENDING", 1, true),
                ("JOB", jobQuarantined.Id, compGlobal.Id, 2, "BAIT_AND_SWITCH", "Tin ghi việc nhẹ lương cao 25 triệu nhưng khi vào nhóm lại ép nạp tiền làm nhiệm vụ đặt đơn.", "0901234567", 4, true, "việc nhẹ lương cao, nạp tiền", "PENDING", 2, false),

                ("COMPANY", null, compMlm.Id, 1, "MLM", "Công ty hoạt động theo mô hình đa cấp biến tướng, yêu cầu mua gói sản phẩm 5 triệu và lôi kéo người thân.", "0988776655", 5, true, "đa cấp", "PENDING", 2, true),
                ("COMPANY", null, compMlm.Id, 2, "SCAM_FEES", "Phỏng vấn xong bắt đóng 450k phí hồ sơ và đồng phục ngay tại văn phòng.", "0988776655", 5, true, "phí hồ sơ, phí đồng phục", "PENDING", 3, false),

                ("JOB", jobPublishedSuspect.Id, compGlobal.Id, 3, "FAKE_IDENTITY", "Sử dụng địa chỉ văn phòng ảo, mạo danh đối tác tập đoàn lớn để tuyển cộng tác viên.", "hr.fake@demo.local", 4, true, "", "PENDING", 4, false),
                ("JOB", jobPublishedSuspect.Id, compGlobal.Id, 4 % candidates.Count, "SCAM_FEES", "Đòi đặt cọc thiết bị 1 triệu đồng trước khi ký hợp đồng.", "0912334455", 5, true, "đặt cọc", "PENDING", 5, true),

                ("JOB", existingPublishedJob?.Id ?? jobPublishedSuspect.Id, existingPublishedJob?.CompanyId ?? compGlobal.Id, 2, "INACCURATE", "Mức lương thực tế trao đổi khi phỏng vấn thấp hơn nhiều so với tin đăng.", "", 4, false, "", "DISMISSED", 7, false),
                ("JOB", existingPublishedJob?.Id ?? jobPublishedSuspect.Id, existingPublishedJob?.CompanyId ?? compGlobal.Id, 3, "EXPIRED", "Vị trí này đã tuyển đủ từ tuần trước nhưng tin vẫn hiển thị.", "", 4, false, "", "RESOLVED", 8, false),
                ("JOB", jobMlm.Id, compMlm.Id, 4 % candidates.Count, "INAPPROPRIATE", "Nội dung mô tả có lời lẽ thiếu tôn trọng ứng viên mới ra trường.", "", 4, false, "", "RESOLVED", 9, false),
                ("COMPANY", null, compGlobal.Id, 5 % candidates.Count, "MLM", "Mời chào tham gia hệ thống hoa hồng đa tầng thay vì vị trí nhân viên kinh doanh.", "@nexus_mlm_hr", 5, true, "hoa hồng hệ thống", "PENDING", 10, false),
                ("JOB", jobMlm.Id, compMlm.Id, 1, "DATA_HARVEST", "Yêu cầu cung cấp thông tin thẻ tín dụng để mở tài khoản nội bộ.", "", 5, true, "", "RESOLVED", 11, false),
                ("JOB", jobQuarantined.Id, compGlobal.Id, 3, "OTHER", "Địa chỉ phỏng vấn không khớp với thông tin đăng ký trên hồ sơ công ty.", "", 4, false, "", "DISMISSED", 12, false),
                ("JOB", jobPublishedSuspect.Id, compGlobal.Id, 2, "BAIT_AND_SWITCH", "Đăng tuyển IT Support nhưng thực chất ép làm telesale chứng khoán quốc tế.", "", 5, true, "", "RESOLVED", 13, false)
            };

            foreach (var sr in sampleReports)
            {
                var cand = candidates[sr.CandIdx % candidates.Count];
                userById.TryGetValue(cand.UserId, out var u);
                var createdAt = now.AddDays(-sr.DaysAgo).AddHours(-2);

                var report = new JobReport
                {
                    TargetType = sr.TargetType,
                    JobId = sr.JobId,
                    CompanyId = sr.CompanyId,
                    ReporterUserId = cand.UserId,
                    ReporterEmail = u?.Email ?? "candidate@test.com",
                    ReporterName = cand.FullName ?? "Ứng viên",
                    Reason = sr.Reason,
                    Description = sr.Desc,
                    SuspectContact = string.IsNullOrEmpty(sr.Contact) ? null : sr.Contact,
                    TrustWeight = sr.Weight,
                    IsHighRisk = sr.HighRisk,
                    MatchedKeywords = string.IsNullOrEmpty(sr.Keywords) ? null : sr.Keywords,
                    Status = sr.Status,
                    AdminNote = sr.Status == "RESOLVED" ? "Đã xác minh vi phạm và xử lý theo quy chế Trust & Safety."
                              : sr.Status == "DISMISSED" ? "Đã kiểm tra lại, chưa đủ căn cứ kết luận vi phạm." : null,
                    ActionTaken = sr.Status == "RESOLVED" ? "BLOCK_JOB" : (sr.Status == "DISMISSED" ? "DISMISSED" : null),
                    CreatedAt = createdAt,
                    ResolvedAt = sr.Status == "PENDING" ? (DateTime?)null : createdAt.AddHours(6)
                };
                context.JobReports.Add(report);
                context.SaveChanges();

                if (sr.AttachEvidence)
                {
                    context.ReportEvidences.Add(new ReportEvidence
                    {
                        ReportId = report.Id,
                        FileUrl = sr.Reason == "SCAM_FEES" ? "local:sample_fee_receipt.png" : "local:sample_scam_chat.png",
                        FileName = sr.Reason == "SCAM_FEES" ? "bien_lai_thu_phi.png" : "tin_nhan_zalo_lua_dao.png",
                        ContentType = "image/png",
                        CreatedAt = createdAt
                    });
                }
            }

            // 6. Seed Blacklist mẫu
            if (!context.EntityBlacklists.Any())
            {
                context.EntityBlacklists.Add(new EntityBlacklist
                {
                    EntityType = "TAX_CODE",
                    EntityValue = "0311009988",
                    Reason = "Tổ chức mạo danh doanh nghiệp lớn, thu phí đặt cọc ứng viên hàng loạt.",
                    IsActive = true,
                    CreatedAt = now.AddDays(-10)
                });
                context.EntityBlacklists.Add(new EntityBlacklist
                {
                    EntityType = "EMAIL_DOMAIN",
                    EntityValue = "viec-nhe-luong-cao.xyz",
                    Reason = "Tên miền lừa đảo tuyển cộng tác viên nạp tiền.",
                    IsActive = true,
                    CreatedAt = now.AddDays(-7)
                });
                context.EntityBlacklists.Add(new EntityBlacklist
                {
                    EntityType = "PHONE_ZALO",
                    EntityValue = "0909999888",
                    Reason = "Số Zalo yêu cầu ứng viên chuyển khoản phí đồng phục.",
                    IsActive = true,
                    CreatedAt = now.AddDays(-4)
                });
            }

            context.SaveChanges();
        }

        private static void EnsureViettelMockApplicationsSeed(AppDbContext context)
        {
            var viettel = context.Companies.FirstOrDefault(c =>
                !c.IsDeleted && c.CompanyName != null &&
                c.CompanyName.Contains("THƯƠNG MẠI VÀ XUẤT NHẬP KHẨU VIETTEL"));

            if (viettel == null) return;

            var jobs = context.Jobs
                .Where(j => j.CompanyId == viettel.Id && !j.IsDeleted)
                .OrderByDescending(j => j.CreatedAt)
                .ToList();

            if (!jobs.Any()) return;

            var candidates = context.Candidates
                .Where(c => !c.IsDeleted)
                .OrderBy(c => c.Id)
                .Take(10)
                .ToList();

            if (!candidates.Any()) return;

            var defaultCvId = context.CandidateCvs.Where(cv => !cv.IsDeleted).Select(cv => cv.Id).FirstOrDefault();
            if (defaultCvId == 0) return;

            var now = DateTime.Now;
            var statuses = new[] { "PENDING", "VIEWED", "INTERVIEW", "PENDING", "VIEWED", "REJECTED" };
            var coverLetters = new[]
            {
                "Kính gửi Quý công ty, tôi có kinh nghiệm phù hợp với vị trí này và mong muốn được đóng góp cho đội ngũ.",
                "Tôi rất ấn tượng với môi trường làm việc tại Viettel và xin gửi CV ứng tuyển cho vị trí đang mở.",
                "Với nền tảng chuyên môn vững vàng và tinh thần cầu tiến, tôi hy vọng có cơ hội phỏng vấn cùng Quý công ty.",
                "Tôi đã tìm hiểu kỹ mô tả công việc và tự tin đáp ứng tốt các yêu cầu của vị trí."
            };

            // Đảm bảo candidate@test.com có đơn ứng tuyển gần nhất (1 ngày trước) vào tin đầu tiên của Viettel
            var demoUser = context.Users.FirstOrDefault(u => u.Email == "candidate@test.com" && !u.IsDeleted);
            if (demoUser != null)
            {
                var demoCand = candidates.FirstOrDefault(c => c.UserId == demoUser.Id)
                    ?? context.Candidates.FirstOrDefault(c => c.UserId == demoUser.Id && !c.IsDeleted);
                if (demoCand != null)
                {
                    var firstJob = jobs.First();
                    if (!context.Applications.Any(a => a.CandidateId == demoCand.Id && a.JobId == firstJob.Id))
                    {
                        var cvId = context.CandidateCvs.Where(cv => cv.CandidateId == demoCand.Id && !cv.IsDeleted).Select(cv => cv.Id).FirstOrDefault();
                        context.Applications.Add(new Application
                        {
                            JobId = firstJob.Id,
                            CandidateId = demoCand.Id,
                            CvId = cvId > 0 ? cvId : defaultCvId,
                            CoverLetter = coverLetters[0],
                            Status = "PENDING",
                            AppliedAt = now.AddDays(-1),
                            UpdatedAt = now.AddDays(-1)
                        });
                        context.SaveChanges();
                    }
                }
            }

            // Seed thêm ứng tuyển từ các ứng viên khác vào các tin của Viettel
            int idx = 0;
            foreach (var job in jobs.Take(4))
            {
                foreach (var cand in candidates.Take(6))
                {
                    if (!context.Applications.Any(a => a.CandidateId == cand.Id && a.JobId == job.Id))
                    {
                        var cvId = context.CandidateCvs.Where(cv => cv.CandidateId == cand.Id && !cv.IsDeleted).Select(cv => cv.Id).FirstOrDefault();
                        var appliedAt = now.AddDays(-(idx % 6 + 1)).AddHours(-(idx % 5));
                        context.Applications.Add(new Application
                        {
                            JobId = job.Id,
                            CandidateId = cand.Id,
                            CvId = cvId > 0 ? cvId : defaultCvId,
                            CoverLetter = coverLetters[idx % coverLetters.Length],
                            Status = statuses[idx % statuses.Length],
                            AppliedAt = appliedAt,
                            UpdatedAt = appliedAt
                        });
                        idx++;
                    }
                }
            }

            context.SaveChanges();
        }

        private static void EnsureAiAssistantSchemaAndSeed(AppDbContext context)
        {
            var ddl = @"
IF OBJECT_ID('dbo.Ai_Conversations', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Ai_Conversations (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        Title NVARCHAR(200) NOT NULL DEFAULT N'Cuộc trò chuyện mới',
        IsArchived BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        UpdatedAt DATETIME NOT NULL DEFAULT GETDATE()
    );
END

IF OBJECT_ID('dbo.Ai_Messages', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Ai_Messages (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ConversationId INT NOT NULL,
        Role NVARCHAR(20) NOT NULL,
        Content NVARCHAR(MAX) NOT NULL,
        ToolsCalledJson NVARCHAR(1000) NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
    );
END

IF OBJECT_ID('dbo.Ai_Usage_Logs', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Ai_Usage_Logs (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        Provider NVARCHAR(50) NULL,
        Model NVARCHAR(100) NULL,
        PromptTokens INT NOT NULL DEFAULT 0,
        CompletionTokens INT NOT NULL DEFAULT 0,
        TotalTokens INT NOT NULL DEFAULT 0,
        ToolsCalled NVARCHAR(500) NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
    );
END

IF OBJECT_ID('dbo.Ai_Settings', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Ai_Settings (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        IsEnabled BIT NOT NULL DEFAULT 1,
        AiModel NVARCHAR(100) NULL DEFAULT 'gemini-2.5-flash',
        ApiKey NVARCHAR(500) NULL,
        DailyTokenLimitPerUser INT NOT NULL DEFAULT 100000,
        DailyMessageLimitPerUser INT NOT NULL DEFAULT 50,
        MaxHistoryMessages INT NOT NULL DEFAULT 8,
        MaxOutputTokens INT NOT NULL DEFAULT 1024,
        RequestsPerMinuteLimit INT NOT NULL DEFAULT 6,
        AllowedModuleGroupsCsv NVARCHAR(500) NULL,
        SystemSafetyPrompt NVARCHAR(2000) NULL,
        UpdatedByUserId INT NULL,
        UpdatedAt DATETIME NOT NULL DEFAULT GETDATE()
    );
END
ELSE
BEGIN
    IF COL_LENGTH('dbo.Ai_Settings', 'AiModel') IS NULL
        ALTER TABLE dbo.Ai_Settings ADD AiModel NVARCHAR(100) NULL DEFAULT 'gemini-2.5-flash';
    IF COL_LENGTH('dbo.Ai_Settings', 'ApiKey') IS NULL
        ALTER TABLE dbo.Ai_Settings ADD ApiKey NVARCHAR(1000) NULL;
    ELSE IF COL_LENGTH('dbo.Ai_Settings', 'ApiKey') < 2000
        ALTER TABLE dbo.Ai_Settings ALTER COLUMN ApiKey NVARCHAR(1000) NULL;
    IF COL_LENGTH('dbo.Ai_Settings', 'AllowedPermissionsCsv') IS NULL
        ALTER TABLE dbo.Ai_Settings ADD AllowedPermissionsCsv NVARCHAR(1500) NULL;
END

IF OBJECT_ID('dbo.Ai_User_Quotas', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Ai_User_Quotas (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL UNIQUE,
        CustomDailyTokenLimit INT NULL,
        CustomDailyMessageLimit INT NULL,
        BonusTokens INT NOT NULL DEFAULT 0,
        BonusMessages INT NOT NULL DEFAULT 0,
        BonusDate DATETIME NULL,
        RevokedAiPermissionsCsv NVARCHAR(1000) NULL,
        UpdatedByUserId INT NULL,
        UpdatedAt DATETIME NOT NULL DEFAULT GETDATE()
    );
END
";
            context.Database.ExecuteSqlCommand(ddl);

            if (!context.AiSettings.Any())
            {
                context.AiSettings.Add(new AiSetting());
                context.SaveChanges();
            }
        }
    }
}
