using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.Services;
using RMS.Core.Entities;
using RMS.Core.Interfaces;
using RMS.Web.ViewComponents;
using RMS.Web.ViewModels;

namespace RMS.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurationService _curationService;

        public HomeController(IUnitOfWork unitOfWork, ICurationService curationService)
        {
            _unitOfWork = unitOfWork;
            _curationService = curationService;
        }

        [HttpGet]
        public ActionResult Index()
        {
            var today = DateTime.Today;
            var allPublishedJobs = _unitOfWork.Jobs.GetAll()
                .Where(j => !j.IsDeleted && j.Status == "PUBLISHED" && j.Deadline >= today)
                .OrderByDescending(j => j.CreatedAt)
                .ToList();

            var approvedCompanies = _unitOfWork.Companies.GetAll()
                .Where(c => !c.IsDeleted && c.Status == "APPROVED")
                .ToList();

            var companiesById = approvedCompanies.ToDictionary(c => c.Id);
            var levelsById = _unitOfWork.Levels.GetAll().ToDictionary(l => l.Id, l => l.Name);
            var locationsList = _unitOfWork.Locations.GetAll().OrderBy(l => l.Id).ToList();
            var locationsById = locationsList.ToDictionary(l => l.Id);
            var categoriesList = _unitOfWork.Categories.GetAll().OrderBy(c => c.Id).ToList();

            var jobCategories = _unitOfWork.JobCategories.GetAll().ToList();
            var jobLocations = _unitOfWork.JobLocations.GetAll().ToList();

            var savedJobIds = GetCurrentCandidateSavedJobIds();

            // Map active job IDs set for accurate category job counts
            var activeJobIdSet = new HashSet<int>(allPublishedJobs.Select(j => j.Id));
            var catJobCounts = jobCategories
                .Where(jc => activeJobIdSet.Contains(jc.JobId))
                .GroupBy(jc => jc.CategoryId)
                .ToDictionary(g => g.Key, g => g.Count());

            // Build JobCardModels first so categories can attach featured jobs dynamically
            var jobCatsLookup = jobCategories
                .GroupBy(jc => jc.JobId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.CategoryId).ToList());

            var jobLocsLookup = jobLocations
                .GroupBy(jl => jl.JobId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var mappedJobs = allPublishedJobs
                .Where(j => companiesById.ContainsKey(j.CompanyId))
                .Select(j =>
                {
                    var comp = companiesById[j.CompanyId];
                    var jLocs = jobLocsLookup.ContainsKey(j.Id) ? jobLocsLookup[j.Id] : new List<JobLocation>();
                    var locIds = jLocs.Select(l => l.LocationId).ToList();
                    var firstLoc = locIds.Select(id => locationsById.ContainsKey(id) ? locationsById[id] : null).FirstOrDefault(l => l != null);
                    var catIds = jobCatsLookup.ContainsKey(j.Id) ? jobCatsLookup[j.Id] : new List<int>();
                    var levelName = (j.LevelId.HasValue && levelsById.ContainsKey(j.LevelId.Value)) ? levelsById[j.LevelId.Value] : null;

                    return new JobCardModel
                    {
                        Id = j.Id,
                        CompanyId = comp.Id,
                        Title = j.Title,
                        CompanyName = comp.CompanyName,
                        CompanyLogoUrl = comp.LogoUrl,
                        LocationName = !string.IsNullOrEmpty(firstLoc?.Name) ? firstLoc.Name : (!string.IsNullOrEmpty(j.WorkProvince) ? j.WorkProvince : "Toàn quốc"),
                        LocationCode = firstLoc?.Code ?? "",
                        LocationIds = locIds,
                        CategoryIds = catIds,
                        SalaryText = FormatSalaryText(j),
                        SalaryMax = j.SalaryMax,
                        JobType = j.JobType,
                        LevelName = levelName,
                        Deadline = j.Deadline,
                        IsSaved = savedJobIds.Contains(j.Id),
                        IsHot = false,
                        Variant = "compact"
                    };
                })
                .ToList();

            var categorySummaries = categoriesList
                .Select(c => new CategorySummaryItem
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    JobCount = catJobCounts.ContainsKey(c.Id) ? catJobCounts[c.Id] : 0,
                    IconName = ResolveCategoryIcon(c.Name),
                    SubItems = ResolveCategorySubItems(c.Name),
                    FeaturedJobs = mappedJobs.Where(j => j.CategoryIds.Contains(c.Id)).Take(2).ToList()
                })
                .OrderByDescending(c => c.JobCount)
                .ThenBy(c => c.Id)
                .ToList();

            // Company Cards with active job count & review ratings
            var jobCountsByComp = allPublishedJobs
                .GroupBy(j => j.CompanyId)
                .ToDictionary(g => g.Key, g => g.Count());

            var visibleReviews = _unitOfWork.CompanyReviews.GetAll()
                .Where(r => string.Equals(r.Status, "VISIBLE", StringComparison.OrdinalIgnoreCase))
                .GroupBy(r => r.CompanyId)
                .ToDictionary(
                    g => g.Key,
                    g => (Avg: g.Average(x => (double)x.Rating), Count: g.Count())
                );

            var companyCards = approvedCompanies
                .Select(c =>
                {
                    var rev = visibleReviews.ContainsKey(c.Id) ? visibleReviews[c.Id] : (Avg: 0.0, Count: 0);
                    return new CompanyCardModel
                    {
                        Id = c.Id,
                        CompanyName = c.CompanyName,
                        LogoUrl = c.LogoUrl,
                        Address = ShortenAddress(c.WorkArea ?? c.Address),
                        Industry = string.IsNullOrWhiteSpace(c.Industry) ? "Đa ngành nghề" : c.Industry,
                        CompanySize = c.CompanySize,
                        ActiveJobsCount = jobCountsByComp.ContainsKey(c.Id) ? jobCountsByComp[c.Id] : 0,
                        AverageRating = rev.Avg,
                        TotalReviews = rev.Count,
                        IsVerified = true
                    };
                })
                .OrderByDescending(c => c.ActiveJobsCount)
                .ThenByDescending(c => c.TotalReviews)
                .ToList();

            var industries = companyCards
                .Select(c => c.Industry)
                .Where(i => !string.IsNullOrWhiteSpace(i) && i != "Đa ngành nghề")
                .Distinct()
                .ToList();

            var bestPlacements = _curationService.GetEffectiveJobPlacementsBySection("HOME_BEST_JOBS");
            var attrPlacements = _curationService.GetEffectiveJobPlacementsBySection("HOME_ATTRACTIVE_JOBS");
            var topBrandPlacements = _curationService.GetEffectiveCompanyPlacementsBySection("HOME_TOP_BRANDS");

            var bestJobs = mappedJobs
                .Select(j => new JobCardModel
                {
                    Id = j.Id,
                    CompanyId = j.CompanyId,
                    Title = j.Title,
                    CompanyName = j.CompanyName,
                    CompanyLogoUrl = j.CompanyLogoUrl,
                    LocationName = j.LocationName,
                    LocationCode = j.LocationCode,
                    LocationIds = j.LocationIds,
                    CategoryIds = j.CategoryIds,
                    SalaryText = j.SalaryText,
                    SalaryMax = j.SalaryMax,
                    JobType = j.JobType,
                    LevelName = j.LevelName,
                    Deadline = j.Deadline,
                    IsSaved = j.IsSaved,
                    IsHot = bestPlacements.ContainsKey(j.Id),
                    BadgeText = bestPlacements.ContainsKey(j.Id) ? bestPlacements[j.Id].BadgeText : null,
                    BadgeColor = bestPlacements.ContainsKey(j.Id) ? bestPlacements[j.Id].BadgeColor : null,
                    Variant = j.Variant
                })
                .OrderByDescending(j => bestPlacements.ContainsKey(j.Id) ? 1 : 0)
                .ThenByDescending(j => bestPlacements.ContainsKey(j.Id) ? bestPlacements[j.Id].Priority : 0)
                .ThenByDescending(j => j.Id)
                .ToList();

            var attractiveJobs = mappedJobs
                .Select(j => new JobCardModel
                {
                    Id = j.Id,
                    CompanyId = j.CompanyId,
                    Title = j.Title,
                    CompanyName = j.CompanyName,
                    CompanyLogoUrl = j.CompanyLogoUrl,
                    LocationName = j.LocationName,
                    LocationCode = j.LocationCode,
                    LocationIds = j.LocationIds,
                    CategoryIds = j.CategoryIds,
                    SalaryText = j.SalaryText,
                    SalaryMax = j.SalaryMax,
                    JobType = j.JobType,
                    LevelName = j.LevelName,
                    Deadline = j.Deadline,
                    IsSaved = j.IsSaved,
                    IsHot = attrPlacements.ContainsKey(j.Id),
                    BadgeText = attrPlacements.ContainsKey(j.Id) ? attrPlacements[j.Id].BadgeText : null,
                    BadgeColor = attrPlacements.ContainsKey(j.Id) ? attrPlacements[j.Id].BadgeColor : null,
                    Variant = j.Variant
                })
                .OrderByDescending(j => attrPlacements.ContainsKey(j.Id) ? 1 : 0)
                .ThenByDescending(j => attrPlacements.ContainsKey(j.Id) ? attrPlacements[j.Id].Priority : 0)
                .ThenByDescending(j => j.SalaryMax ?? 0)
                .ThenByDescending(j => j.Id)
                .ToList();

            var topCompanies = companyCards
                .Select(c =>
                {
                    if (topBrandPlacements.ContainsKey(c.Id))
                    {
                        var bt = topBrandPlacements[c.Id].BadgeText;
                        c.BadgeText = bt;
                        c.BadgeColor = bt?.ToUpperInvariant() switch
                        {
                            "VIP PARTNER" => "indigo",
                            "NỔI BẬT" => "emerald",
                            _ => "amber"
                        };
                    }
                    return c;
                })
                .OrderByDescending(c => topBrandPlacements.ContainsKey(c.Id) ? 1 : 0)
                .ThenByDescending(c => topBrandPlacements.ContainsKey(c.Id) ? topBrandPlacements[c.Id].Priority : 0)
                .ThenByDescending(c => c.ActiveJobsCount)
                .ThenByDescending(c => c.TotalReviews)
                .ToList();

            var featuredBrandPlacements = _curationService.GetEffectiveCompanyPlacementsBySection("COMPANY_FEATURED");
            var spotlightCompanies = companyCards
                .Where(c => !string.IsNullOrEmpty(c.LogoUrl))
                .OrderByDescending(c => featuredBrandPlacements.ContainsKey(c.Id) ? 1 : 0)
                .ThenByDescending(c => featuredBrandPlacements.ContainsKey(c.Id) ? featuredBrandPlacements[c.Id].Priority : 0)
                .ThenByDescending(c => c.ActiveJobsCount)
                .ThenByDescending(c => c.TotalReviews)
                .ToList();

            var model = new HomePageViewModel
            {
                TotalActiveJobs = allPublishedJobs.Count,
                TotalApprovedCompanies = approvedCompanies.Count,
                Categories = categorySummaries,
                Locations = locationsList,
                BestJobs = bestJobs,
                AttractiveJobs = attractiveJobs,
                TopCompanies = topCompanies,
                CompanyIndustries = industries,
                SpotlightLogos = spotlightCompanies
            };

            return View(model);
        }

        private HashSet<int> GetCurrentCandidateSavedJobIds()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId) || userId <= 0)
            {
                return new HashSet<int>();
            }

            var candidate = _unitOfWork.Candidates.GetAll()
                .FirstOrDefault(c => c.UserId == userId && !c.IsDeleted);
            if (candidate == null)
            {
                return new HashSet<int>();
            }

            return _unitOfWork.SavedJobs.GetAll()
                .Where(s => s.CandidateId == candidate.Id)
                .Select(s => s.JobId)
                .ToHashSet();
        }

        private static string FormatSalaryText(Job job)
        {
            if (job.IsSalaryAgreement || (!job.SalaryMin.HasValue && !job.SalaryMax.HasValue))
            {
                return "Thỏa thuận";
            }

            string FormatMillion(decimal amount)
            {
                if (amount >= 1000000m)
                {
                    var m = amount / 1000000m;
                    return m % 1 == 0 ? $"{m:0}" : $"{m:0.#}";
                }
                return $"{amount:N0}";
            }

            if (job.SalaryMin.HasValue && job.SalaryMax.HasValue)
            {
                return $"{FormatMillion(job.SalaryMin.Value)} - {FormatMillion(job.SalaryMax.Value)} triệu";
            }
            if (job.SalaryMax.HasValue)
            {
                return $"Tới {FormatMillion(job.SalaryMax.Value)} triệu";
            }
            return $"Từ {FormatMillion(job.SalaryMin.Value)} triệu";
        }

        private static string ShortenAddress(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return "Việt Nam";
            var parts = raw.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
            {
                return parts[parts.Length - 1].Trim();
            }
            return raw.Trim();
        }

        private static string ResolveCategoryIcon(string categoryName)
        {
            if (string.IsNullOrEmpty(categoryName)) return "briefcase";
            var lower = categoryName.ToLowerInvariant();
            if (lower.Contains("it") || lower.Contains("phần mềm")) return "code-2";
            if (lower.Contains("marketing") || lower.Contains("truyền thông")) return "megaphone";
            if (lower.Contains("kế toán") || lower.Contains("tài chính")) return "landmark";
            if (lower.Contains("nhân sự")) return "users";
            if (lower.Contains("kinh doanh") || lower.Contains("bán hàng")) return "trending-up";
            if (lower.Contains("thiết kế") || lower.Contains("sáng tạo")) return "palette";
            if (lower.Contains("logistics") || lower.Contains("chuỗi")) return "truck";
            if (lower.Contains("kỹ thuật") || lower.Contains("sản xuất")) return "cpu";
            return "briefcase";
        }

        private static List<CategorySubItem> ResolveCategorySubItems(string categoryName)
        {
            var lower = (categoryName ?? string.Empty).ToLowerInvariant();

            if (lower.Contains("it") || lower.Contains("phần mềm"))
            {
                return new List<CategorySubItem>
                {
                    new CategorySubItem { Label = "Backend (.NET / Java / Golang)", QueryKeyword = "Backend" },
                    new CategorySubItem { Label = "Frontend (React / Next.js / Vue)", QueryKeyword = "Frontend" },
                    new CategorySubItem { Label = "Fullstack Software Engineer", QueryKeyword = "Fullstack" },
                    new CategorySubItem { Label = "Mobile App (Android / iOS)", QueryKeyword = "Mobile" },
                    new CategorySubItem { Label = "DevOps & Cloud (AWS / Azure)", QueryKeyword = "DevOps" },
                    new CategorySubItem { Label = "QA / QC & Automation Testing", QueryKeyword = "QA" },
                    new CategorySubItem { Label = "Cyber Security / An toàn thông tin", QueryKeyword = "Security" },
                    new CategorySubItem { Label = "Bridge Software Engineer (BrSE)", QueryKeyword = "BrSE" }
                };
            }
            if (lower.Contains("marketing") || lower.Contains("truyền thông"))
            {
                return new List<CategorySubItem>
                {
                    new CategorySubItem { Label = "Performance / Digital Marketing", QueryKeyword = "Marketing" },
                    new CategorySubItem { Label = "Growth Marketing Manager", QueryKeyword = "Growth" },
                    new CategorySubItem { Label = "Brand Marketing (FMCG / Tech)", QueryKeyword = "Brand" },
                    new CategorySubItem { Label = "Social Media & Campaign", QueryKeyword = "Social" },
                    new CategorySubItem { Label = "Content & SEO Specialist", QueryKeyword = "Content" }
                };
            }
            if (lower.Contains("kế toán") || lower.Contains("tài chính"))
            {
                return new List<CategorySubItem>
                {
                    new CategorySubItem { Label = "Kế toán Tổng hợp / Nội bộ", QueryKeyword = "Kế toán" },
                    new CategorySubItem { Label = "Phân tích Dữ liệu Kinh doanh (BI)", QueryKeyword = "Analyst" },
                    new CategorySubItem { Label = "Quản trị Rủi ro Tài chính (Risk)", QueryKeyword = "Risk" },
                    new CategorySubItem { Label = "Kiểm toán & Kiểm soát nội bộ", QueryKeyword = "Kiểm soát" }
                };
            }
            if (lower.Contains("nhân sự") || lower.Contains("tuyển dụng"))
            {
                return new List<CategorySubItem>
                {
                    new CategorySubItem { Label = "IT Recruiter / Tech Talent", QueryKeyword = "Recruiter" },
                    new CategorySubItem { Label = "Talent Acquisition Partner", QueryKeyword = "Talent" },
                    new CategorySubItem { Label = "HR Business Partner (HRBP)", QueryKeyword = "HRBP" },
                    new CategorySubItem { Label = "C&B (Lương thưởng & Phúc lợi)", QueryKeyword = "HR" }
                };
            }
            if (lower.Contains("kinh doanh") || lower.Contains("bán hàng"))
            {
                return new List<CategorySubItem>
                {
                    new CategorySubItem { Label = "Key Account Manager (E-Commerce)", QueryKeyword = "Account" },
                    new CategorySubItem { Label = "Quan hệ Khách hàng Doanh nghiệp", QueryKeyword = "Khách hàng" },
                    new CategorySubItem { Label = "Trưởng phòng Kinh doanh B2B", QueryKeyword = "Kinh doanh" },
                    new CategorySubItem { Label = "Phát triển Thị trường (BD)", QueryKeyword = "Sales" }
                };
            }
            if (lower.Contains("logistics") || lower.Contains("chuỗi"))
            {
                return new List<CategorySubItem>
                {
                    new CategorySubItem { Label = "Hoạch định Chuỗi cung ứng", QueryKeyword = "Supply Chain" },
                    new CategorySubItem { Label = "Quản lý Kho vận & Giao nhận", QueryKeyword = "Kho vận" },
                    new CategorySubItem { Label = "Operations Excellence Analyst", QueryKeyword = "Operations" },
                    new CategorySubItem { Label = "Xuất nhập khẩu & Điều phối", QueryKeyword = "Logistics" }
                };
            }
            if (lower.Contains("thiết kế") || lower.Contains("sáng tạo"))
            {
                return new List<CategorySubItem>
                {
                    new CategorySubItem { Label = "Product Designer (UI/UX)", QueryKeyword = "Product Designer" },
                    new CategorySubItem { Label = "UX Researcher & Design System", QueryKeyword = "UX" },
                    new CategorySubItem { Label = "Graphic & Visual Designer", QueryKeyword = "Design" }
                };
            }
            if (lower.Contains("kỹ thuật") || lower.Contains("sản xuất"))
            {
                return new List<CategorySubItem>
                {
                    new CategorySubItem { Label = "Embedded Software (C/C++ / Linux)", QueryKeyword = "Embedded" },
                    new CategorySubItem { Label = "AI / Computer Vision Engineer", QueryKeyword = "AI" },
                    new CategorySubItem { Label = "5G & Telecom Software Engineer", QueryKeyword = "5G" },
                    new CategorySubItem { Label = "Kỹ sư Tự động hóa & IoT", QueryKeyword = "Engineer" }
                };
            }

            return new List<CategorySubItem>
            {
                new CategorySubItem { Label = "Tất cả việc làm " + categoryName, QueryKeyword = "" }
            };
        }

        [HttpGet]
        [OutputCache(Duration = 0, Location = System.Web.UI.OutputCacheLocation.None, NoStore = true)]
        public ActionResult StatusCodeError(int statusCode = 404)
        {
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
                (Request.Path != null && Request.Path.StartsWith("/api", StringComparison.OrdinalIgnoreCase)))
            {
                return new HttpStatusCodeResult(statusCode);
            }

            Response.StatusCode = statusCode;
            ViewBag.StatusCode = statusCode;
            return View("~/Views/Shared/NotFound404.cshtml");
        }
    }
}
