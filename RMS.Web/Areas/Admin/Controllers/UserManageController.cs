using System;
using System.Linq;
using System.Security.Claims;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.Core.Entities;
using RMS.Core.Interfaces;
using RMS.Web.Areas.Admin.Models;
using RMS.Web.Helpers;

using RMS.Web.Security;

namespace RMS.Web.Areas.Admin.Controllers
{
        [Authorize(Roles = "ADMIN,Admin")]
    [RequirePermission("USER.VIEW")]
    public class UserManageController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserManageController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public ActionResult Index(string role = null, string search = null, int page = 1)
        {
            var users = _unitOfWork.Users.GetAll().Where(u => !u.IsDeleted).ToList();

            if (!string.IsNullOrEmpty(role))
            {
                users = users.Where(u => u.Role.Equals(role, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                users = users.Where(u => u.Email != null && u.Email.ToLower().Contains(term)).ToList();
            }

            users = users.OrderByDescending(u => u.CreatedAt).ToList();
            var (pagedUsers, pagination) = PaginationHelper.Paginate(users, page, 12, "indigo");

            ViewBag.CurrentRole = role;
            ViewBag.Search = search;
            ViewBag.TotalCount = users.Count;
            ViewBag.Pagination = pagination;

            return View(pagedUsers);
        }

        [HttpGet]
        public ActionResult Employers(string status = null, string search = null, int page = 1)
        {
            var employerUsers = _unitOfWork.Users.GetAll()
                .Where(u => !u.IsDeleted && string.Equals(u.Role, "EMPLOYER", StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(u => u.CreatedAt)
                .ToList();

            var members = _unitOfWork.CompanyMembers.GetAll().ToList();
            var companies = _unitOfWork.Companies.GetAll().Where(c => !c.IsDeleted).ToDictionary(c => c.Id, c => c);
            var jobCountsByCompany = _unitOfWork.Jobs.GetAll()
                .Where(j => !j.IsDeleted)
                .GroupBy(j => j.CompanyId)
                .ToDictionary(g => g.Key, g => g.Count());

            var items = employerUsers.Select(u =>
            {
                var mem = members.FirstOrDefault(m => m.UserId == u.Id);
                var comp = (mem != null && companies.ContainsKey(mem.CompanyId)) ? companies[mem.CompanyId] : null;
                return new AdminEmployerListItemDto
                {
                    UserId = u.Id,
                    Email = u.Email,
                    UserStatus = u.Status,
                    IsEmailVerified = u.IsEmailVerified,
                    CreatedAt = u.CreatedAt,
                    CompanyId = comp?.Id,
                    CompanyName = comp?.CompanyName ?? "Chưa liên kết công ty",
                    TaxCode = comp?.TaxCode,
                    CompanyStatus = comp?.Status ?? "N/A",
                    LogoUrl = comp?.LogoUrl,
                    Phone = comp?.Phone,
                    Address = comp?.Address,
                    CompanyRole = mem?.CompanyRole,
                    TotalJobs = comp != null && jobCountsByCompany.ContainsKey(comp.Id) ? jobCountsByCompany[comp.Id] : 0
                };
            }).ToList();

            if (!string.IsNullOrWhiteSpace(status))
            {
                items = items.Where(i => string.Equals(i.CompanyStatus, status, StringComparison.OrdinalIgnoreCase)
                                         || string.Equals(i.UserStatus, status, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                items = items.Where(i =>
                    (!string.IsNullOrEmpty(i.Email) && i.Email.ToLower().Contains(term)) ||
                    (!string.IsNullOrEmpty(i.CompanyName) && i.CompanyName.ToLower().Contains(term)) ||
                    (!string.IsNullOrEmpty(i.TaxCode) && i.TaxCode.ToLower().Contains(term))
                ).ToList();
            }

            var (pagedItems, pagination) = PaginationHelper.Paginate(items, page, 12, "indigo");

            ViewBag.CurrentStatus = status;
            ViewBag.Search = search;
            ViewBag.TotalCount = items.Count;
            ViewBag.Pagination = pagination;
            return View(pagedItems);
        }

        [HttpGet]
        public ActionResult Candidates(string status = null, string search = null, int page = 1)
        {
            var candidateUsers = _unitOfWork.Users.GetAll()
                .Where(u => !u.IsDeleted && string.Equals(u.Role, "CANDIDATE", StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(u => u.CreatedAt)
                .ToList();

            var candidatesByUserId = _unitOfWork.Candidates.GetAll()
                .Where(c => !c.IsDeleted)
                .GroupBy(c => c.UserId)
                .ToDictionary(g => g.Key, g => g.First());

            var appliedCounts = _unitOfWork.Applications.GetAll()
                .Where(a => !a.IsDeleted)
                .GroupBy(a => a.CandidateId)
                .ToDictionary(g => g.Key, g => g.Count());

            var cvCounts = _unitOfWork.CandidateCvs.GetAll()
                .Where(cv => !cv.IsDeleted)
                .GroupBy(cv => cv.CandidateId)
                .ToDictionary(g => g.Key, g => g.Count());

            var items = candidateUsers.Select(u =>
            {
                var cand = candidatesByUserId.ContainsKey(u.Id) ? candidatesByUserId[u.Id] : null;
                return new AdminCandidateListItemDto
                {
                    UserId = u.Id,
                    Email = u.Email,
                    UserStatus = u.Status,
                    IsEmailVerified = u.IsEmailVerified,
                    CreatedAt = u.CreatedAt,
                    CandidateId = cand?.Id,
                    FullName = cand?.FullName ?? u.Email?.Split('@')[0],
                    Phone = cand?.Phone,
                    AvatarUrl = cand?.AvatarUrl,
                    Headline = cand?.Headline,
                    JobSearchStatus = cand?.JobSearchStatus ?? false,
                    AppliedCount = cand != null && appliedCounts.ContainsKey(cand.Id) ? appliedCounts[cand.Id] : 0,
                    CvsCount = cand != null && cvCounts.ContainsKey(cand.Id) ? cvCounts[cand.Id] : 0
                };
            }).ToList();

            if (!string.IsNullOrWhiteSpace(status))
            {
                items = items.Where(i => string.Equals(i.UserStatus, status, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                items = items.Where(i =>
                    (!string.IsNullOrEmpty(i.Email) && i.Email.ToLower().Contains(term)) ||
                    (!string.IsNullOrEmpty(i.FullName) && i.FullName.ToLower().Contains(term)) ||
                    (!string.IsNullOrEmpty(i.Headline) && i.Headline.ToLower().Contains(term))
                ).ToList();
            }

            var (pagedItems, pagination) = PaginationHelper.Paginate(items, page, 12, "indigo");

            ViewBag.CurrentStatus = status;
            ViewBag.Search = search;
            ViewBag.TotalCount = items.Count;
            ViewBag.Pagination = pagination;
            return View(pagedItems);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("USER.MANAGE")]
        public ActionResult ToggleBlock(int id, string returnUrl = null)
        {
            var user = _unitOfWork.Users.GetById(id);
            if (user == null || user.IsDeleted)
            {
                TempData["Error"] = "Người dùng không tồn tại.";
                return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl) : RedirectToAction(nameof(Index));
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentEmail = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name;
            if ((currentUserId != null && user.Id.ToString() == currentUserId) ||
                (!string.IsNullOrEmpty(currentEmail) && string.Equals(user.Email, currentEmail, StringComparison.OrdinalIgnoreCase)))
            {
                TempData["Error"] = "Không thể tự khóa tài khoản của chính mình.";
                return RedirectToAction(nameof(Index));
            }

            if (string.Equals(user.Role, "ADMIN", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "Không thể khóa tài khoản Quản trị viên hệ thống.";
                return RedirectToAction(nameof(Index));
            }

            if (user.Status == "BLOCKED")
            {
                user.Status = "ACTIVE";
                TempData["Success"] = $"Đã mở khóa tài khoản {user.Email}.";
            }
            else
            {
                user.Status = "BLOCKED";
                TempData["Success"] = $"Đã khóa tài khoản {user.Email}.";
            }

            user.UpdatedAt = DateTime.Now;
            _unitOfWork.Users.Update(user);
            _unitOfWork.Complete();

            return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl) : RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("USER.MANAGE")]
        public ActionResult VerifyEmail(int id)
        {
            var user = _unitOfWork.Users.GetById(id);
            if (user == null || user.IsDeleted)
            {
                TempData["Error"] = "Người dùng không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            user.IsEmailVerified = true;
            user.Status = "ACTIVE";
            user.UpdatedAt = DateTime.Now;
            _unitOfWork.Users.Update(user);
            _unitOfWork.Complete();

            TempData["Success"] = $"Đã xác thực email thủ công cho {user.Email}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public ActionResult Detail(int id)
        {
            var user = _unitOfWork.Users.GetById(id);
            if (user == null || user.IsDeleted)
            {
                TempData["Error"] = "Không tìm thấy tài khoản người dùng.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new AdminUserDetailViewModel { User = user };

            if (string.Equals(user.Role, "CANDIDATE", StringComparison.OrdinalIgnoreCase))
            {
                var candidate = _unitOfWork.Candidates.GetAll()
                    .FirstOrDefault(c => c.UserId == user.Id && !c.IsDeleted);
                vm.Candidate = candidate;

                if (candidate != null)
                {
                    vm.Expectation = _unitOfWork.CandidateCareerExpectations.GetAll()
                        .FirstOrDefault(e => e.CandidateId == candidate.Id);

                    if (vm.Expectation?.DesiredLocationId.HasValue == true)
                    {
                        vm.DesiredLocationName = _unitOfWork.Locations.GetById(vm.Expectation.DesiredLocationId.Value)?.Name;
                    }
                    if (vm.Expectation?.DesiredCategoryId.HasValue == true)
                    {
                        vm.DesiredCategoryName = _unitOfWork.Categories.GetById(vm.Expectation.DesiredCategoryId.Value)?.Name;
                    }

                    vm.Skills = _unitOfWork.CandidateSkills.GetAll()
                        .Where(s => s.CandidateId == candidate.Id)
                        .ToList();
                    vm.Experiences = _unitOfWork.CandidateExperiences.GetAll()
                        .Where(e => e.CandidateId == candidate.Id)
                        .OrderByDescending(e => e.StartDate)
                        .ToList();
                    vm.Educations = _unitOfWork.CandidateEducations.GetAll()
                        .Where(e => e.CandidateId == candidate.Id)
                        .OrderByDescending(e => e.StartDate)
                        .ToList();
                    vm.Cvs = _unitOfWork.CandidateCvs.GetAll()
                        .Where(c => c.CandidateId == candidate.Id && !c.IsDeleted)
                        .OrderByDescending(c => c.IsDefault)
                        .ThenByDescending(c => c.CreatedAt)
                        .ToList();

                    vm.AppliedJobsCount = _unitOfWork.Applications.GetAll()
                        .Count(a => a.CandidateId == candidate.Id && !a.IsDeleted);
                    vm.SavedJobsCount = _unitOfWork.SavedJobs.GetAll()
                        .Count(s => s.CandidateId == candidate.Id);
                    vm.FollowedCompaniesCount = _unitOfWork.CandidateFollowedCompanies.GetAll()
                        .Count(f => f.CandidateId == candidate.Id);
                }
            }
            else if (string.Equals(user.Role, "EMPLOYER", StringComparison.OrdinalIgnoreCase))
            {
                var member = _unitOfWork.CompanyMembers.GetAll()
                    .FirstOrDefault(m => m.UserId == user.Id);
                if (member != null)
                {
                    vm.CompanyRole = member.CompanyRole;
                    vm.Company = _unitOfWork.Companies.GetById(member.CompanyId);
                    if (vm.Company != null && !vm.Company.IsDeleted)
                    {
                        vm.TotalCompanyMembers = _unitOfWork.CompanyMembers.GetAll()
                            .Count(m => m.CompanyId == vm.Company.Id);

                        var jobs = _unitOfWork.Jobs.GetAll()
                            .Where(j => j.CompanyId == vm.Company.Id && !j.IsDeleted)
                            .OrderByDescending(j => j.CreatedAt)
                            .ToList();
                        vm.TotalCompanyJobs = jobs.Count;
                        vm.CompanyJobs = jobs.Take(10).ToList();
                    }
                }
            }

            return View(vm);
        }
    }
}
