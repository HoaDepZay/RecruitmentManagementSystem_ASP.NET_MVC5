using System;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;


using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.Core.Entities;
using RMS.Core.Interfaces;

namespace RMS.Web.Areas.Employer.Controllers
{
        [Authorize(Roles = "EMPLOYER,Employer")]
    public class CompanyProfileController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStorageService _storageService;

        public CompanyProfileController(IUnitOfWork unitOfWork, IStorageService storageService)
        {
            _unitOfWork = unitOfWork;
            _storageService = storageService;
        }

        [HttpGet]
        public ActionResult Index()
        {
            var company = GetCurrentCompany();
            if (company == null)
            {
                ViewBag.Error = "Tài khoản của bạn chưa được liên kết với hồ sơ doanh nghiệp nào.";
                ViewBag.ProfileCompletionPercent = 0;
                ViewBag.MissingProfileFields = Array.Empty<string>();
                return View(new Company());
            }

            var profileFields = new (string Label, bool IsComplete)[]
            {
                ("Tên công ty", !string.IsNullOrWhiteSpace(company.CompanyName)),
                ("Mã số thuế", !string.IsNullOrWhiteSpace(company.TaxCode)),
                ("Địa chỉ", !string.IsNullOrWhiteSpace(company.Address)),
                ("Ngành nghề", !string.IsNullOrWhiteSpace(company.Industry)),
                ("Quy mô nhân sự", !string.IsNullOrWhiteSpace(company.CompanySize)),
                ("Khu vực hoạt động", !string.IsNullOrWhiteSpace(company.WorkArea)),
                ("Giới thiệu công ty", !string.IsNullOrWhiteSpace(company.Description)),
                ("Website", !string.IsNullOrWhiteSpace(company.Website)),
                ("Logo", !string.IsNullOrWhiteSpace(company.LogoUrl)),
                ("Giấy phép kinh doanh", !string.IsNullOrWhiteSpace(company.BusinessLicenseUrl))
            };

            var completedFields = profileFields.Count(field => field.IsComplete);
            ViewBag.ProfileCompletionPercent = completedFields * 100 / profileFields.Length;
            ViewBag.MissingProfileFields = profileFields
                .Where(field => !field.IsComplete)
                .Select(field => field.Label)
                .ToArray();

            return View(company);
        }

        [HttpPost]
        public async Task<ActionResult> UploadLogo(HttpPostedFileBase logoFile)
        {
            if (logoFile == null || logoFile.ContentLength == 0)
                return Json(new { success = false, message = "Vui lòng chọn file logo hợp lệ." }, JsonRequestBehavior.AllowGet);

            var ext = Path.GetExtension(logoFile.FileName).ToLowerInvariant();
            var allowedExts = new[] { ".png", ".jpg", ".jpeg", ".webp", ".svg" };
            if (!allowedExts.Contains(ext))
                return Json(new { success = false, message = "Định dạng logo không hỗ trợ. Chỉ chấp nhận PNG, JPG, JPEG, WEBP, SVG." }, JsonRequestBehavior.AllowGet);

            var company = GetCurrentCompany();
            if (company == null)
                return Json(new { success = false, message = "Không tìm thấy hồ sơ doanh nghiệp." }, JsonRequestBehavior.AllowGet);

            var (_, _, currentRole) = GetUserCompanyContext();
            if (currentRole == "HR_STAFF")
                return Json(new { success = false, message = "Chuyên viên HR không có quyền cập nhật logo doanh nghiệp." }, JsonRequestBehavior.AllowGet);

            try
            {
                var fileName = $"company_{company.Id}_{Guid.NewGuid():N}{ext}";
                using var stream = logoFile.InputStream;
                var logoObj = await _storageService.UploadFileAsync(stream, fileName, logoFile.ContentType, "logos");
                var resolvedUrl = "/media/" + logoObj.TrimStart('/');

                company.LogoUrl = resolvedUrl;
                company.UpdatedAt = DateTime.Now;
                _unitOfWork.Companies.Update(company);
                _unitOfWork.Complete();

                return Json(new { success = true, url = resolvedUrl, message = "Đã cập nhật logo doanh nghiệp thành công!" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi khi tải lên logo: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Update(
            string companyName,
            string taxCode,
            string address,
            string website,
            string companySize,
            string industry,
            string workArea,
            string description,
            string facebookUrl,
            string tikTokUrl,
            string linkedInUrl,
            HttpPostedFileBase logoFile,
            HttpPostedFileBase licenseFile)
        {
            var company = GetCurrentCompany();
            if (company == null)
            {
                TempData["Error"] = "Không tìm thấy hồ sơ doanh nghiệp.";
                return RedirectToAction(nameof(Index));
            }

            var (_, _, currentRole) = GetUserCompanyContext();
            if (currentRole == "HR_STAFF")
            {
                TempData["Error"] = "Chuyên viên HR không có quyền cập nhật hồ sơ doanh nghiệp. Chỉ Quản trị viên/HR Manager mới có quyền.";
                return RedirectToAction(nameof(Index));
            }

            company.CompanyName = companyName ?? company.CompanyName;
            company.TaxCode = taxCode ?? company.TaxCode;
            company.Address = address ?? company.Address;
            company.Website = website;
            company.CompanySize = companySize;
            company.Industry = industry;
            company.WorkArea = workArea;
            company.Description = description;
            company.FacebookUrl = facebookUrl;
            company.TikTokUrl = tikTokUrl;
            company.LinkedInUrl = linkedInUrl;
            company.UpdatedAt = DateTime.Now;

            // Upload Logo
            if (logoFile != null && logoFile.ContentLength > 0)
            {
                try
                {
                    var ext = Path.GetExtension(logoFile.FileName).ToLower();
                    var allowedExts = new[] { ".png", ".jpg", ".jpeg", ".webp", ".svg" };
                    if (allowedExts.Contains(ext))
                    {
                        var fileName = $"company_{company.Id}_{Guid.NewGuid():N}{ext}";
                        using var stream = logoFile.InputStream;
                        var logoObj = await _storageService.UploadFileAsync(stream, fileName, logoFile.ContentType, "logos");
                        company.LogoUrl = "/media/" + logoObj.TrimStart('/');
                    }
                    else
                    {
                        TempData["Error"] = "Định dạng logo không hỗ trợ. Chỉ chấp nhận PNG, JPG, JPEG, WEBP, SVG.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Lỗi khi tải lên logo: " + ex.Message;
                }
            }

            // Upload Business License
            if (licenseFile != null && licenseFile.ContentLength > 0)
            {
                try
                {
                    var ext = Path.GetExtension(licenseFile.FileName).ToLower();
                    var allowedExts = new[] { ".pdf", ".png", ".jpg", ".jpeg" };
                    if (allowedExts.Contains(ext))
                    {
                        var fileName = $"license_{company.Id}_{Guid.NewGuid():N}{ext}";
                        using var stream = licenseFile.InputStream;
                        var licenseObj = await _storageService.UploadFileAsync(stream, fileName, licenseFile.ContentType, "licenses");
                        company.BusinessLicenseUrl = "/media/" + licenseObj.TrimStart('/');
                    }
                    else
                    {
                        TempData["Error"] = "Định dạng giấy phép không hỗ trợ. Chỉ chấp nhận PDF, PNG, JPG, JPEG.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Lỗi khi tải lên giấy phép kinh doanh: " + ex.Message;
                }
            }

            _unitOfWork.Companies.Update(company);
            _unitOfWork.Complete();

            TempData["Success"] = "Cập nhật hồ sơ doanh nghiệp thành công!";
            return RedirectToAction(nameof(Index));
        }

        private (int userId, int companyId, string currentRole) GetUserCompanyContext()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId) || userId == 0) return (0, 0, null);

            var member = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.UserId == userId);
            if (member == null) return (userId, 0, null);

            return (userId, member.CompanyId, member.CompanyRole);
        }

        private Company GetCurrentCompany()
        {
            var (_, companyId, _) = GetUserCompanyContext();
            if (companyId == 0) return null;
            return _unitOfWork.Companies.GetById(companyId);
        }
    }
}
