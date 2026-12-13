using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.Services;
using RMS.Core.Entities;
using RMS.Core.Interfaces;
using RMS.Web.Areas.Admin.Models;

namespace RMS.Web.Areas.Admin.Controllers
{
        [Authorize(Roles = "ADMIN,Admin")]
    [RequirePermission("COMPANY.VIEW")]
    public class EmployerRequestController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;
        private readonly ITaxCodeLookupService _taxLookupService;

        public EmployerRequestController(
            IUnitOfWork unitOfWork,
            IEmailService emailService,
            ITaxCodeLookupService taxLookupService)
        {
            _unitOfWork = unitOfWork;
            _emailService = emailService;
            _taxLookupService = taxLookupService;
        }

        [HttpGet]
        public ActionResult Index(string status = "PENDING", string q = "", int page = 1)
        {
            var allCompanies = _unitOfWork.Companies.GetAll()
                .Where(c => !c.IsDeleted)
                .ToList();

            var allMembers = _unitOfWork.CompanyMembers.GetAll().ToList();
            var allUsers = _unitOfWork.Users.GetAll().ToList();
            var allJobs = _unitOfWork.Jobs.GetAll().Where(j => !j.IsDeleted).ToList();

            var pendingCount = allCompanies.Count(c => string.Equals(c.Status, "PENDING", StringComparison.OrdinalIgnoreCase));
            var approvedCount = allCompanies.Count(c => string.Equals(c.Status, "APPROVED", StringComparison.OrdinalIgnoreCase));
            var rejectedCount = allCompanies.Count(c => string.Equals(c.Status, "REJECTED", StringComparison.OrdinalIgnoreCase));
            var blockedCount = allCompanies.Count(c => string.Equals(c.Status, "BLOCKED", StringComparison.OrdinalIgnoreCase));
            var allCount = allCompanies.Count;

            var filtered = allCompanies.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                filtered = filtered.Where(c => string.Equals(c.Status, status, StringComparison.OrdinalIgnoreCase));
            }

            var items = filtered.Select(c =>
            {
                var member = allMembers.FirstOrDefault(m => m.CompanyId == c.Id && m.CompanyRole == "ADMIN")
                             ?? allMembers.FirstOrDefault(m => m.CompanyId == c.Id);
                var user = member != null ? allUsers.FirstOrDefault(u => u.Id == member.UserId) : null;
                var jobCount = allJobs.Count(j => j.CompanyId == c.Id);
                var (riskLevel, riskNotes) = AssessCompanyRisk(c, user, allCompanies);

                return new EmployerRequestItemDto
                {
                    Id = c.Id,
                    CompanyName = c.CompanyName,
                    TaxCode = c.TaxCode,
                    Address = c.Address,
                    Website = c.Website,
                    Phone = c.Phone,
                    ContactName = c.ContactName,
                    LogoUrl = c.LogoUrl,
                    BusinessLicenseUrl = MediaUrlHelper.Resolve(c.BusinessLicenseUrl) ?? c.BusinessLicenseUrl,
                    Status = c.Status ?? "PENDING",
                    RejectionReason = c.RejectionReason,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    OwnerUserId = user?.Id,
                    OwnerEmail = user?.Email,
                    OwnerEmailVerified = user?.IsEmailVerified ?? false,
                    OwnerStatus = user?.Status ?? "INACTIVE",
                    TotalJobs = jobCount,
                    RiskLevel = riskLevel,
                    RiskNotes = riskNotes
                };
            }).ToList();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var query = q.Trim().ToLower();
                items = items.Where(i =>
                    (!string.IsNullOrEmpty(i.CompanyName) && i.CompanyName.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(i.TaxCode) && i.TaxCode.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(i.OwnerEmail) && i.OwnerEmail.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(i.ContactName) && i.ContactName.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(i.Phone) && i.Phone.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(i.Address) && i.Address.ToLower().Contains(query))
                ).ToList();
            }

            // Order: PENDING first, then by CreatedAt DESC
            items = items.OrderByDescending(i => i.CreatedAt).ToList();
            var (pagedItems, pagination) = PaginationHelper.Paginate(items, page, 12, "indigo");
            ViewBag.Pagination = pagination;

            var viewModel = new EmployerRequestIndexViewModel
            {
                Companies = pagedItems,
                PendingCount = pendingCount,
                ApprovedCount = approvedCount,
                RejectedCount = rejectedCount,
                BlockedCount = blockedCount,
                AllCount = allCount,
                CurrentStatus = status?.ToUpper() ?? "PENDING",
                SearchQuery = q
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("COMPANY.APPROVE")]
        public async Task<ActionResult> Approve(int id)
        {
            var company = _unitOfWork.Companies.GetById(id);
            if (company == null || company.IsDeleted)
            {
                TempData["Error"] = "Không tìm thấy doanh nghiệp cần duyệt.";
                return RedirectToAction("Index");
            }

            company.Status = "APPROVED";
            company.UpdatedAt = DateTime.Now;
            company.RejectionReason = null;
            _unitOfWork.Companies.Update(company);

            // Kích hoạt tài khoản Employer đại diện và gửi email chúc mừng
            var member = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.CompanyId == id && m.CompanyRole == "ADMIN")
                         ?? _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.CompanyId == id);
            if (member != null)
            {
                var user = _unitOfWork.Users.GetById(member.UserId);
                if (user != null)
                {
                    user.Status = "ACTIVE";
                    user.UpdatedAt = DateTime.Now;
                    _unitOfWork.Users.Update(user);

                    // Gửi email thông báo
                    try
                    {
                        var emailBody = $@"
                            <div style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                                <h2 style='color: #047857;'>Hồ sơ Doanh nghiệp đã được phê duyệt!</h2>
                                <p>Xin chào <b>{company.CompanyName}</b>,</p>
                                <p>Hồ sơ đăng ký doanh nghiệp và thông tin pháp lý (Mã số thuế: <b>{company.TaxCode}</b>) của Quý công ty đã được Ban Quản trị hệ thống kiểm duyệt và kích hoạt thành công.</p>
                                <p>Tài khoản đại diện <b>{user.Email}</b> hiện đã có thể đăng nhập vào hệ thống để bắt đầu đăng tin tuyển dụng và tìm kiếm ứng viên tiềm năng.</p>
                                <div style='margin: 25px 0;'>
                                    <a href='https://localhost:50992/Auth/Login' style='background-color: #047857; color: #ffffff; padding: 12px 24px; text-decoration: none; border-radius: 6px; font-weight: bold;'>Đăng nhập Cổng Doanh nghiệp</a>
                                </div>
                                <p style='color: #64748b; font-size: 13px; border-top: 1px solid #e2e8f0; padding-top: 16px; margin-top: 24px;'>Trân trọng,<br>Ban Quản trị Hệ thống RMS</p>
                            </div>";
                        await _emailService.SendEmailAsync(user.Email, $"[RMS] Chúc mừng! Hồ sơ Doanh nghiệp '{company.CompanyName}' đã được phê duyệt", emailBody);
                    }
                    catch
                    {
                        // Log hoặc bỏ qua nếu dịch vụ gửi mail lỗi cấu hình
                    }
                }
            }

            _unitOfWork.Complete();
            TempData["Success"] = $"Đã phê duyệt thành công doanh nghiệp '{company.CompanyName}'.";

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true, message = $"Đã phê duyệt thành công doanh nghiệp '{company.CompanyName}'." }, JsonRequestBehavior.AllowGet);
            }

            return RedirectToAction("Index", new { status = "APPROVED" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("COMPANY.APPROVE")]
        public async Task<ActionResult> Reject(int id, string rejectionReason)
        {
            var company = _unitOfWork.Companies.GetById(id);
            if (company == null || company.IsDeleted)
            {
                TempData["Error"] = "Không tìm thấy doanh nghiệp.";
                return RedirectToAction("Index");
            }

            if (string.IsNullOrWhiteSpace(rejectionReason))
            {
                rejectionReason = "Thông tin đăng ký hoặc giấy phép kinh doanh không hợp lệ.";
            }

            company.Status = "REJECTED";
            company.RejectionReason = rejectionReason.Trim();
            company.UpdatedAt = DateTime.Now;
            _unitOfWork.Companies.Update(company);

            // Gửi email giải trình lý do từ chối cho người đại diện
            var member = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.CompanyId == id && m.CompanyRole == "ADMIN")
                         ?? _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.CompanyId == id);
            if (member != null)
            {
                var user = _unitOfWork.Users.GetById(member.UserId);
                if (user != null)
                {
                    try
                    {
                        var emailBody = $@"
                            <div style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                                <h2 style='color: #b91c1c;'>Thông báo từ chối phê duyệt hồ sơ Doanh nghiệp</h2>
                                <p>Kính gửi Quý đại diện doanh nghiệp <b>{company.CompanyName}</b> (MST: {company.TaxCode}).</p>
                                <div style='background-color:#fef2f2;border-left:4px solid #dc2626;padding:14px 16px;margin:20px 0;border-radius:4px;'>
                                    <p style='margin:0 0 6px 0;color:#991b1b;font-weight:bold;'>Lý do chưa được phê duyệt:</p>
                                    <p style='margin:0;color:#7f1d1d;'>{rejectionReason}</p>
                                </div>
                                <p>Quý Doanh nghiệp có thể phản hồi lại email này hoặc liên hệ bộ phận hỗ trợ khách hàng để được hướng dẫn bổ sung hồ sơ hợp lệ.</p>
                                <p style='color:#64748b;font-size:13px;border-top:1px solid #e2e8f0;padding-top:16px;margin-top:24px;'>Trân trọng,<br>Ban Quản trị Hệ thống RMS</p>
                            </div>";
                        await _emailService.SendEmailAsync(user.Email, $"[RMS] Kết quả kiểm duyệt hồ sơ Doanh nghiệp - {company.CompanyName}", emailBody);
                    }
                    catch
                    {
                    }
                }
            }

            _unitOfWork.Complete();
            TempData["Success"] = $"Đã từ chối hồ sơ doanh nghiệp '{company.CompanyName}'.";

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true, message = $"Đã từ chối hồ sơ Doanh nghiệp '{company.CompanyName}'." }, JsonRequestBehavior.AllowGet);
            }

            return RedirectToAction("Index", new { status = "REJECTED" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("COMPANY.APPROVE")]
        public ActionResult BlockCompany(int id)
        {
            var company = _unitOfWork.Companies.GetById(id);
            if (company == null || company.IsDeleted)
            {
                TempData["Error"] = "Không tìm thấy doanh nghiệp.";
                return RedirectToAction("Index");
            }

            company.Status = "BLOCKED";
            company.UpdatedAt = DateTime.Now;
            _unitOfWork.Companies.Update(company);
            _unitOfWork.Complete();

            TempData["Success"] = $"Đã khóa hoạt động doanh nghiệp '{company.CompanyName}'.";
            return RedirectToAction("Index", new { status = "BLOCKED" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("COMPANY.APPROVE")]
        public ActionResult UnblockCompany(int id)
        {
            var company = _unitOfWork.Companies.GetById(id);
            if (company == null || company.IsDeleted)
            {
                TempData["Error"] = "Không tìm thấy doanh nghiệp.";
                return RedirectToAction("Index");
            }

            company.Status = "APPROVED";
            company.UpdatedAt = DateTime.Now;
            _unitOfWork.Companies.Update(company);
            _unitOfWork.Complete();

            TempData["Success"] = $"Đã mở khóa doanh nghiệp '{company.CompanyName}'.";
            return RedirectToAction("Index", new { status = "APPROVED" });
        }

        [HttpGet]
        public ActionResult Detail(int id)
        {
            var company = _unitOfWork.Companies.GetById(id);
            if (company == null || company.IsDeleted)
            {
                { Response.StatusCode = 404; return Json(new { success = false, message = "Không tìm thấy doanh nghiệp." }, JsonRequestBehavior.AllowGet); }
            }

            var member = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.CompanyId == id);
            var user = member != null ? _unitOfWork.Users.GetById(member.UserId) : null;
            var jobs = _unitOfWork.Jobs.GetAll().Where(j => j.CompanyId == id && !j.IsDeleted).ToList();

            var data = new
            {
                id = company.Id,
                companyName = company.CompanyName,
                taxCode = company.TaxCode,
                address = company.Address,
                website = company.Website,
                phone = company.Phone,
                contactName = company.ContactName,
                logoUrl = company.LogoUrl,
                businessLicenseUrl = MediaUrlHelper.Resolve(company.BusinessLicenseUrl) ?? company.BusinessLicenseUrl,
                status = company.Status,
                rejectionReason = company.RejectionReason,
                createdAt = company.CreatedAt.ToString("dd/MM/yyyy HH:mm"),
                updatedAt = company.UpdatedAt.ToString("dd/MM/yyyy HH:mm"),
                owner = user == null ? null : new
                {
                    id = user.Id,
                    email = user.Email,
                    isEmailVerified = user.IsEmailVerified,
                    status = user.Status
                },
                totalJobs = jobs.Count
            };

            return Json(new { success = true, data }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public async Task<ActionResult> VerifyTaxCode(string taxCode, string companyName = null)
        {
            var r = await _taxLookupService.LookupAsync(taxCode, companyName);
            return Json(new
            {
                success = r.Success,
                matchStatus = r.MatchStatus,
                message = r.Message,
                taxCode = r.TaxCode,
                companyName = r.CompanyName,
                address = r.Address
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("COMPANY.APPROVE")]
        public async Task<ActionResult> BulkApprove(List<int> ids)
        {
            if (ids == null || !ids.Any())
            {
                TempData["Error"] = "Vui lòng chọn ít nhất 1 doanh nghiệp để phê duyệt.";
                return RedirectToAction("Index", new { status = "PENDING" });
            }

            int approvedCount = 0;
            foreach (var id in ids.Distinct())
            {
                var company = _unitOfWork.Companies.GetById(id);
                if (company == null || company.IsDeleted || string.Equals(company.Status, "APPROVED", StringComparison.OrdinalIgnoreCase))
                    continue;

                company.Status = "APPROVED";
                company.RejectionReason = null;
                company.UpdatedAt = DateTime.Now;
                _unitOfWork.Companies.Update(company);

                var member = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.CompanyId == id && m.CompanyRole == "ADMIN")
                             ?? _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.CompanyId == id);
                if (member != null)
                {
                    var user = _unitOfWork.Users.GetById(member.UserId);
                    if (user != null)
                    {
                        user.Status = "ACTIVE";
                        user.UpdatedAt = DateTime.Now;
                        _unitOfWork.Users.Update(user);

                        try
                        {
                            var emailBody = $@"
                                <div style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                                    <h2 style='color: #047857;'>Hồ sơ Doanh nghiệp đã được phê duyệt!</h2>
                                    <p>Xin chào <b>{company.CompanyName}</b>,</p>
                                    <p>Hồ sơ doanh nghiệp (MST: <b>{company.TaxCode}</b>) của Quý công ty đã được phê duyệt. Tài khoản <b>{user.Email}</b> hiện có thể đăng nhập ngay.</p>
                                </div>";
                            await _emailService.SendEmailAsync(user.Email, $"[NexusTalent] Hồ sơ Doanh nghiệp '{company.CompanyName}' đã được phê duyệt", emailBody);
                        }
                        catch { }
                    }
                }
                approvedCount++;
            }

            _unitOfWork.Complete();
            TempData["Success"] = $"Đã phê duyệt hàng loạt thành công {approvedCount} doanh nghiệp.";
            return RedirectToAction("Index", new { status = "APPROVED" });
        }

        private static (string RiskLevel, List<string> RiskNotes) AssessCompanyRisk(Company company, User owner, List<Company> allCompanies)
        {
            var notes = new List<string>();
            int score = 0;

            if (owner != null && owner.IsEmailVerified)
            {
                score += 1;
                notes.Add("Đã xác thực OTP");
            }
            else
            {
                notes.Add("Chưa xác thực Email OTP");
            }

            bool hasRealLicense = !string.IsNullOrWhiteSpace(company.BusinessLicenseUrl)
                                  && company.BusinessLicenseUrl.IndexOf("pending.pdf", StringComparison.OrdinalIgnoreCase) < 0;
            if (hasRealLicense)
            {
                score += 1;
                notes.Add("Đã tải lên Giấy phép KD");
            }
            else
            {
                notes.Add("Chưa có file GPKD thật");
            }

            var emailDomain = (owner?.Email ?? "").Split('@').LastOrDefault()?.Trim().ToLowerInvariant() ?? "";
            var freeDomains = new[] { "gmail.com", "yahoo.com", "outlook.com", "hotmail.com", "icloud.com" };
            bool isFreeEmail = string.IsNullOrEmpty(emailDomain) || freeDomains.Contains(emailDomain);

            if (!isFreeEmail && !string.IsNullOrWhiteSpace(company.Website))
            {
                if (Uri.TryCreate(company.Website.StartsWith("http") ? company.Website : "https://" + company.Website, UriKind.Absolute, out var uri))
                {
                    var host = uri.Host.Replace("www.", "").ToLowerInvariant();
                    if (host == emailDomain || host.EndsWith("." + emailDomain) || emailDomain.EndsWith("." + host))
                    {
                        score += 2;
                        notes.Add("Email khớp domain Website");
                    }
                }
            }
            else if (isFreeEmail)
            {
                notes.Add("Dùng Email cá nhân");
            }

            if (!string.IsNullOrWhiteSpace(company.TaxCode))
            {
                var taxNorm = company.TaxCode.Trim().ToLowerInvariant();
                bool hasBlockedOrRejectedDup = allCompanies.Any(other =>
                    other.Id != company.Id
                    && !other.IsDeleted
                    && (other.TaxCode ?? "").Trim().ToLowerInvariant() == taxNorm
                    && (string.Equals(other.Status, "BLOCKED", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(other.Status, "REJECTED", StringComparison.OrdinalIgnoreCase)));

                if (hasBlockedOrRejectedDup)
                {
                    notes.Add("Trùng MST với DN từng bị khóa/từ chối");
                    return ("WARNING", notes);
                }
            }

            if (owner == null || !owner.IsEmailVerified)
                return ("WARNING", notes);

            if (score >= 3 || (score >= 2 && hasRealLicense))
                return ("HIGH_TRUST", notes);

            return ("MEDIUM", notes);
        }
    }
}
