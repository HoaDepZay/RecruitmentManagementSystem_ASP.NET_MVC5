using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.Core.Interfaces;
using RMS.Web.Areas.Employer.ViewModels;
using RMS.Web.Helpers;

namespace RMS.Web.Areas.Employer.Controllers
{
        [Authorize(Roles = "EMPLOYER,Employer")]
    public sealed class FollowersController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public FollowersController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public ActionResult Index(int page = 1)
        {
            var companyId = GetCurrentCompanyId();
            if (companyId == 0)
            {
                ViewBag.Error = "Tài khoản chưa được liên kết với doanh nghiệp.";
                return View(new List<EmployerFollowerViewModel>());
            }

            var follows = _unitOfWork.CandidateFollowedCompanies.GetAll()
                .Where(follow => follow.CompanyId == companyId)
                .OrderByDescending(follow => follow.FollowedAt)
                .ToList();
            var candidateIds = follows.Select(follow => follow.CandidateId).ToHashSet();
            var candidates = _unitOfWork.Candidates.GetAll()
                .Where(candidate => candidateIds.Contains(candidate.Id) && !candidate.IsDeleted)
                .ToDictionary(candidate => candidate.Id);
            var userIds = candidates.Values.Select(candidate => candidate.UserId).ToHashSet();
            var users = _unitOfWork.Users.GetAll()
                .Where(user => userIds.Contains(user.Id))
                .ToDictionary(user => user.Id);

            var followers = follows
                .Where(follow => candidates.ContainsKey(follow.CandidateId))
                .Select(follow =>
                {
                    var candidate = candidates[follow.CandidateId];
                    users.TryGetValue(candidate.UserId, out var user);
                    return new EmployerFollowerViewModel
                    {
                        CandidateId = candidate.Id,
                        FullName = candidate.FullName,
                        Headline = candidate.Headline,
                        Email = user?.Email,
                        Phone = candidate.Phone,
                        AvatarUrl = candidate.AvatarUrl,
                        JobSearchStatus = candidate.JobSearchStatus,
                        IsPublicProfile = candidate.IsPublicProfile,
                        FollowedAt = follow.FollowedAt
                    };
                })
                .ToList();

            var (pagedFollowers, pagination) = PaginationHelper.Paginate(followers, page, 12, "blue");
            ViewBag.TotalCount = followers.Count;
            ViewBag.Pagination = pagination;
            return View(pagedFollowers);
        }

        [HttpGet]
        public ActionResult Profile(int candidateId)
        {
            var companyId = GetCurrentCompanyId();
            var followsCompany = companyId > 0 && _unitOfWork.CandidateFollowedCompanies.GetAll()
                .Any(follow => follow.CompanyId == companyId && follow.CandidateId == candidateId);
            if (!followsCompany) return HttpNotFound();

            var candidate = _unitOfWork.Candidates.GetById(candidateId);
            if (candidate == null || candidate.IsDeleted) return HttpNotFound();

            var user = _unitOfWork.Users.GetById(candidate.UserId);
            var expectation = _unitOfWork.CandidateCareerExpectations.GetAll()
                .FirstOrDefault(item => item.CandidateId == candidateId);

            return View(new EmployerFollowerProfileViewModel
            {
                CandidateId = candidate.Id,
                FullName = candidate.FullName,
                Headline = candidate.Headline,
                Email = user?.Email,
                Phone = candidate.Phone,
                AvatarUrl = candidate.AvatarUrl,
                JobSearchStatus = candidate.JobSearchStatus,
                IsPublicProfile = candidate.IsPublicProfile,
                FollowedAt = _unitOfWork.CandidateFollowedCompanies.GetAll()
                    .First(follow => follow.CompanyId == companyId && follow.CandidateId == candidateId).FollowedAt,
                DesiredSalaryMin = expectation?.DesiredSalaryMin,
                DesiredSalaryMax = expectation?.DesiredSalaryMax,
                DesiredJobType = expectation?.DesiredJobType,
                DesiredProvince = expectation?.DesiredProvince,
                DesiredWard = expectation?.DesiredWard,
                DesiredLocationName = expectation?.DesiredLocationId is int locationId
                    ? _unitOfWork.Locations.GetById(locationId)?.Name
                    : null,
                DesiredCategoryName = expectation?.DesiredCategoryId is int categoryId
                    ? _unitOfWork.Categories.GetById(categoryId)?.Name
                    : null,
                CareerSummary = expectation?.Summary,
                Skills = _unitOfWork.CandidateSkills.GetAll().Where(skill => skill.CandidateId == candidateId).ToList(),
                Experiences = _unitOfWork.CandidateExperiences.GetAll()
                    .Where(experience => experience.CandidateId == candidateId)
                    .OrderByDescending(experience => experience.StartDate)
                    .ToList(),
                Educations = _unitOfWork.CandidateEducations.GetAll()
                    .Where(education => education.CandidateId == candidateId)
                    .OrderByDescending(education => education.StartDate)
                    .ToList(),
                DefaultCv = _unitOfWork.CandidateCvs.GetAll()
                    .Where(cv => cv.CandidateId == candidateId && !cv.IsDeleted && cv.IsDefault)
                    .OrderByDescending(cv => cv.CreatedAt)
                    .FirstOrDefault()
            });
        }

        private int GetCurrentCompanyId()
        {
            var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdValue, out var userId)) return 0;

            return _unitOfWork.CompanyMembers.GetAll()
                .FirstOrDefault(member => member.UserId == userId)?.CompanyId ?? 0;
        }
    }
}
