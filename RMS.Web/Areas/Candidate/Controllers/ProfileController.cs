using System;
using System.Collections.Generic;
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
using RMS.Web.Areas.Candidate.ViewModels;
using CandidateProfileViewModel = RMS.Web.Areas.Candidate.ViewModels.CandidateProfileViewModel;
using LocationSelectItem = RMS.Web.ViewModels.LocationSelectItem;
using CategorySelectItem = RMS.Web.ViewModels.CategorySelectItem;

namespace RMS.Web.Areas.Candidate.Controllers
{
        [Authorize(Roles = "CANDIDATE,Candidate")]
    public class ProfileController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStorageService _storageService;

        public ProfileController(IUnitOfWork unitOfWork, IStorageService storageService)
        {
            _unitOfWork = unitOfWork;
            _storageService = storageService;
        }

        [HttpGet]
        public ActionResult Index()
        {
            var email = ((User as System.Security.Claims.ClaimsPrincipal)?.Claims ?? Enumerable.Empty<System.Security.Claims.Claim>()).FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var user = _unitOfWork.Users.GetAll().FirstOrDefault(u => u.Email == email && !u.IsDeleted);
            if (user == null) return HttpNotFound();

            var candidate = _unitOfWork.Candidates.GetAll().FirstOrDefault(p => p.UserId == user.Id && !p.IsDeleted);
            if (candidate == null)
            {
                candidate = new RMS.Core.Entities.Candidate
                {
                    UserId = user.Id,
                    FullName = user.Email.Split('@')[0],
                    JobSearchStatus = true,
                    IsPublicProfile = false,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                _unitOfWork.Candidates.Add(candidate);
                _unitOfWork.Complete();
            }

            var skills = _unitOfWork.CandidateSkills.GetAll().Where(s => s.CandidateId == candidate.Id).ToList();
            var exps = _unitOfWork.CandidateExperiences.GetAll().Where(e => e.CandidateId == candidate.Id).ToList();
            var edus = _unitOfWork.CandidateEducations.GetAll().Where(e => e.CandidateId == candidate.Id).ToList();
            var cvs = _unitOfWork.CandidateCvs.GetAll().Where(c => c.CandidateId == candidate.Id && !c.IsDeleted).ToList();
            var expectation = _unitOfWork.CandidateCareerExpectations.GetAll().FirstOrDefault(ce => ce.CandidateId == candidate.Id);

            // Calculate Profile Completion %
            int completion = 0;
            var missing = new List<ProfileMissingItem>();

            if (!string.IsNullOrWhiteSpace(candidate.FullName) && !string.IsNullOrWhiteSpace(candidate.Phone))
                completion += 15;
            else
                missing.Add(new ProfileMissingItem { Label = "Họ tên & Số điện thoại", TargetId = "field-phone" });

            if (!string.IsNullOrWhiteSpace(candidate.Headline))
                completion += 10;
            else
                missing.Add(new ProfileMissingItem { Label = "Tiêu đề nghề nghiệp", TargetId = "field-headline" });

            if (!string.IsNullOrWhiteSpace(candidate.AvatarUrl))
                completion += 10;
            else
                missing.Add(new ProfileMissingItem { Label = "Ảnh đại diện", TargetId = "field-avatar" });

            if (expectation != null && (expectation.DesiredSalaryMin.HasValue || expectation.DesiredSalaryMax.HasValue))
                completion += 15;
            else
                missing.Add(new ProfileMissingItem { Label = "Mức lương mong muốn", TargetId = "field-salary-min" });

            if (expectation != null && !string.IsNullOrWhiteSpace(expectation.DesiredJobType) && expectation.DesiredCategoryId.HasValue && !string.IsNullOrWhiteSpace(expectation.DesiredProvince))
                completion += 15;
            else
                missing.Add(new ProfileMissingItem { Label = "Địa điểm, Ngành nghề & Hình thức", TargetId = "field-province" });

            if (expectation != null && !string.IsNullOrWhiteSpace(expectation.Summary))
                completion += 10;
            else
                missing.Add(new ProfileMissingItem { Label = "Mục tiêu nghề nghiệp", TargetId = "field-summary" });

            if (skills.Any())
                completion += 10;
            else
                missing.Add(new ProfileMissingItem { Label = "Kỹ năng chuyên môn", TargetId = "field-skills" });

            if (cvs.Any())
                completion += 15;
            else
                missing.Add(new ProfileMissingItem { Label = "CV đính kèm", ActionUrl = "/Candidate/Resume" });

            var vm = new CandidateProfileViewModel
            {
                Id = candidate.Id,
                UserId = user.Id,
                FullName = candidate.FullName,
                Phone = candidate.Phone,
                Email = user.Email,
                AvatarUrl = candidate.AvatarUrl,
                Headline = candidate.Headline,
                JobSearchStatus = candidate.JobSearchStatus,
                IsPublicProfile = candidate.IsPublicProfile,
                Skills = skills,
                Experiences = exps,
                Educations = edus,
                Cvs = cvs,
                SkillsString = string.Join(", ", skills.Select(s => s.SkillName)),
                Locations = _unitOfWork.Locations.GetAll().Select(l => new LocationSelectItem { Id = l.Id, Name = l.Name }).OrderBy(l => l.Name).ToList(),
                Categories = _unitOfWork.Categories.GetAll().Select(c => new CategorySelectItem { Id = c.Id, Name = c.Name }).OrderBy(c => c.Name).ToList(),
                DesiredSalaryMin = expectation?.DesiredSalaryMin,
                DesiredSalaryMax = expectation?.DesiredSalaryMax,
                DesiredJobType = expectation?.DesiredJobType,
                DesiredLocationId = expectation?.DesiredLocationId,
                DesiredProvince = expectation?.DesiredProvince,
                DesiredWard = expectation?.DesiredWard,
                DesiredCategoryId = expectation?.DesiredCategoryId,
                DesiredSubCategoryId = expectation?.DesiredSubCategoryId,
                CareerSummary = expectation?.Summary,
                ProfileCompletionPercent = completion,
                MissingFields = missing,
                SubCategories = _unitOfWork.SubCategories.GetAll().OrderBy(s => s.CategoryId).ThenBy(s => s.Name).ToList()
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<ActionResult> UploadAvatar(HttpPostedFileBase avatarFile)
        {
            if (avatarFile == null || avatarFile.ContentLength == 0)
                return Json(new { success = false, message = "Vui lòng chọn file ảnh hợp lệ." }, JsonRequestBehavior.AllowGet);

            var ext = Path.GetExtension(avatarFile.FileName).ToLowerInvariant();
            var allowedExts = new[] { ".png", ".jpg", ".jpeg", ".webp" };
            if (!allowedExts.Contains(ext))
                return Json(new { success = false, message = "Định dạng ảnh không hỗ trợ. Chỉ chấp nhận PNG, JPG, JPEG, WEBP." }, JsonRequestBehavior.AllowGet);

            var email = ((User as System.Security.Claims.ClaimsPrincipal)?.Claims ?? Enumerable.Empty<System.Security.Claims.Claim>()).FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var user = _unitOfWork.Users.GetAll().FirstOrDefault(u => u.Email == email && !u.IsDeleted);
            if (user == null) return Json(new { success = false, message = "Không tìm thấy tài khoản." }, JsonRequestBehavior.AllowGet);

            var candidate = _unitOfWork.Candidates.GetAll().FirstOrDefault(p => p.UserId == user.Id && !p.IsDeleted);
            if (candidate == null) return Json(new { success = false, message = "Không tìm thấy hồ sơ ứng viên." }, JsonRequestBehavior.AllowGet);

            try
            {
                var fileName = $"avatar_{candidate.Id}_{Guid.NewGuid():N}{ext}";
                using var stream = avatarFile.InputStream;
                var uploadedObj = await _storageService.UploadFileAsync(stream, fileName, avatarFile.ContentType, "avatars");
                var resolvedUrl = "/media/" + uploadedObj.TrimStart('/');

                candidate.AvatarUrl = resolvedUrl;
                candidate.UpdatedAt = DateTime.Now;
                _unitOfWork.Candidates.Update(candidate);
                _unitOfWork.Complete();

                return Json(new { success = true, url = resolvedUrl, message = "Đã tải ảnh đại diện lên thành công!" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi khi tải ảnh lên: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<ActionResult> Update(CandidateProfileViewModel model, HttpPostedFileBase avatarFile)
        {
            var email = ((User as System.Security.Claims.ClaimsPrincipal)?.Claims ?? Enumerable.Empty<System.Security.Claims.Claim>()).FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var user = _unitOfWork.Users.GetAll().FirstOrDefault(u => u.Email == email && !u.IsDeleted);
            if (user == null) return HttpNotFound();

            var candidate = _unitOfWork.Candidates.GetAll().FirstOrDefault(p => p.UserId == user.Id && !p.IsDeleted);
            if (candidate != null)
            {
                candidate.FullName = model.FullName ?? candidate.FullName;
                candidate.Phone = model.Phone;
                candidate.Headline = model.Headline;
                candidate.JobSearchStatus = model.JobSearchStatus;
                candidate.IsPublicProfile = model.IsPublicProfile;
                candidate.UpdatedAt = DateTime.Now;

                // Handle direct Avatar file upload to MinIO
                if (avatarFile != null && avatarFile.ContentLength > 0)
                {
                    var ext = Path.GetExtension(avatarFile.FileName).ToLower();
                    var allowedExts = new[] { ".png", ".jpg", ".jpeg", ".webp" };
                    if (allowedExts.Contains(ext))
                    {
                        try
                        {
                            var fileName = $"avatar_{candidate.Id}_{Guid.NewGuid():N}{ext}";
                            using var stream = avatarFile.InputStream;
                            var uploadedObj = await _storageService.UploadFileAsync(stream, fileName, avatarFile.ContentType, "avatars");
                            candidate.AvatarUrl = "/media/" + uploadedObj.TrimStart('/');
                        }
                        catch (Exception ex)
                        {
                            TempData["ErrorMessage"] = "Lỗi khi tải ảnh đại diện lên: " + ex.Message;
                        }
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Định dạng ảnh không hỗ trợ. Chỉ chấp nhận PNG, JPG, JPEG, WEBP.";
                    }
                }
                else if (!string.IsNullOrEmpty(model.AvatarUrl))
                {
                    candidate.AvatarUrl = model.AvatarUrl;
                }

                _unitOfWork.Candidates.Update(candidate);

                // Update Skills
                if (model.SkillsString != null)
                {
                    var oldSkills = _unitOfWork.CandidateSkills.GetAll().Where(s => s.CandidateId == candidate.Id).ToList();
                    _unitOfWork.CandidateSkills.RemoveRange(oldSkills);

                    var skillNames = model.SkillsString.Split(',')
                        .Select(s => s.Trim())
                        .Where(s => !string.IsNullOrEmpty(s))
                        .Distinct();

                    foreach (var sName in skillNames)
                    {
                        _unitOfWork.CandidateSkills.Add(new CandidateSkill
                        {
                            CandidateId = candidate.Id,
                            SkillName = sName
                        });
                    }
                }

                // Match DesiredLocationId if DesiredProvince matches an existing Location
                int? matchedLocId = model.DesiredLocationId;
                if (!string.IsNullOrWhiteSpace(model.DesiredProvince))
                {
                    var cleanProv = model.DesiredProvince
                        .Replace("Thành phố ", "")
                        .Replace("Tỉnh ", "")
                        .Trim()
                        .ToLower();
                    var matchedLoc = _unitOfWork.Locations.GetAll()
                        .FirstOrDefault(l => l.Name.ToLower().Contains(cleanProv) || cleanProv.Contains(l.Name.ToLower()));
                    if (matchedLoc != null) matchedLocId = matchedLoc.Id;
                }

                // Upsert Career Expectation
                var existingExp = _unitOfWork.CandidateCareerExpectations.GetAll().FirstOrDefault(ce => ce.CandidateId == candidate.Id);
                if (existingExp != null)
                {
                    existingExp.DesiredSalaryMin = model.DesiredSalaryMin;
                    existingExp.DesiredSalaryMax = model.DesiredSalaryMax;
                    existingExp.DesiredJobType = model.DesiredJobType;
                    existingExp.DesiredLocationId = matchedLocId;
                    existingExp.DesiredProvince = model.DesiredProvince;
                    existingExp.DesiredWard = model.DesiredWard;
                    existingExp.DesiredCategoryId = model.DesiredCategoryId;
                    existingExp.DesiredSubCategoryId = model.DesiredSubCategoryId;
                    existingExp.Summary = model.CareerSummary;
                    existingExp.UpdatedAt = DateTime.Now;
                    _unitOfWork.CandidateCareerExpectations.Update(existingExp);
                }
                else if (model.DesiredSalaryMin.HasValue || model.DesiredSalaryMax.HasValue ||
                         !string.IsNullOrEmpty(model.DesiredJobType) || matchedLocId.HasValue ||
                         !string.IsNullOrEmpty(model.DesiredProvince) || model.DesiredCategoryId.HasValue || model.DesiredSubCategoryId.HasValue ||
                         !string.IsNullOrEmpty(model.CareerSummary))
                {
                    var newExp = new CandidateCareerExpectation
                    {
                        CandidateId = candidate.Id,
                        DesiredSalaryMin = model.DesiredSalaryMin,
                        DesiredSalaryMax = model.DesiredSalaryMax,
                        DesiredJobType = model.DesiredJobType,
                        DesiredLocationId = matchedLocId,
                        DesiredProvince = model.DesiredProvince,
                        DesiredWard = model.DesiredWard,
                        DesiredCategoryId = model.DesiredCategoryId,
                        DesiredSubCategoryId = model.DesiredSubCategoryId,
                        Summary = model.CareerSummary,
                        UpdatedAt = DateTime.Now
                    };
                    _unitOfWork.CandidateCareerExpectations.Add(newExp);
                }

                _unitOfWork.Complete();
                TempData["SuccessMessage"] = "Đã cập nhật hồ sơ cá nhân và kỳ vọng sự nghiệp thành công!";
            }

            return RedirectToAction("Index");
        }
    }
}
