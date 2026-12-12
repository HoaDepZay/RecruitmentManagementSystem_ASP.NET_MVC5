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

namespace RMS.Web.Areas.Candidate.Controllers
{
        [Authorize(Roles = "CANDIDATE,Candidate")]
    public class ResumeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStorageService _storageService;

        public ResumeController(IUnitOfWork unitOfWork, IStorageService storageService)
        {
            _unitOfWork = unitOfWork;
            _storageService = storageService;
        }

        private RMS.Core.Entities.Candidate GetCurrentCandidate()
        {
            var email = ((User as System.Security.Claims.ClaimsPrincipal)?.Claims ?? Enumerable.Empty<System.Security.Claims.Claim>()).FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            RMS.Core.Entities.User user = null;
            if (int.TryParse(userIdStr, out int userId))
            {
                user = _unitOfWork.Users.GetById(userId);
            }
            if (user == null && !string.IsNullOrEmpty(email))
            {
                user = _unitOfWork.Users.GetAll().FirstOrDefault(u => u.Email == email && !u.IsDeleted);
            }
            if (user == null) return null;

            var candidate = _unitOfWork.Candidates.GetAll().FirstOrDefault(p => p.UserId == user.Id && !p.IsDeleted);
            if (candidate == null)
            {
                candidate = new RMS.Core.Entities.Candidate
                {
                    UserId = user.Id,
                    FullName = user.Email.Split('@')[0],
                    JobSearchStatus = true,
                    CreatedAt = DateTime.Now
                };
                _unitOfWork.Candidates.Add(candidate);
                _unitOfWork.Complete();
            }
            return candidate;
        }

        private bool IsAjaxRequest()
        {
            return Request.Headers["X-Requested-With"] == "XMLHttpRequest" 
                || ((Request.Headers["Accept"] ?? "")?.Contains("application/json") ?? false);
        }

        [HttpGet]
        public ActionResult Index()
        {
            var candidate = GetCurrentCandidate();
            if (candidate == null) return Redirect("/Auth/Login");

            var cvs = _unitOfWork.CandidateCvs.GetAll()
                .Where(c => c.CandidateId == candidate.Id && !c.IsDeleted)
                .OrderByDescending(c => c.IsDefault)
                .ThenByDescending(c => c.CreatedAt)
                .ToList();

            return View(cvs);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Upload(HttpPostedFileBase cvFile, string cvName, bool isDefault = false)
        {
            var candidate = GetCurrentCandidate();
            if (candidate == null)
            {
                if (IsAjaxRequest()) return Json(new { success = false, message = "Phiên làm việc đã hết hạn. Vui lòng đăng nhập lại." }, JsonRequestBehavior.AllowGet);
                return Redirect("/Auth/Login");
            }

            if (cvFile == null || cvFile.ContentLength == 0)
            {
                string msg = "Vui lòng chọn một file CV (PDF, DOC, DOCX) để tải lên.";
                if (IsAjaxRequest()) return Json(new { success = false, message = msg }, JsonRequestBehavior.AllowGet);
                TempData["ErrorMessage"] = msg;
                return RedirectToAction(nameof(Index));
            }

            var extension = Path.GetExtension(cvFile.FileName).ToLower();
            var allowedExtensions = new[] { ".pdf", ".doc", ".docx" };
            if (!allowedExtensions.Contains(extension))
            {
                string msg = $"Định dạng '{extension}' không được hỗ trợ. Vui lòng chọn file .pdf, .docx, .doc.";
                if (IsAjaxRequest()) return Json(new { success = false, message = msg }, JsonRequestBehavior.AllowGet);
                TempData["ErrorMessage"] = msg;
                return RedirectToAction(nameof(Index));
            }

            if (cvFile.ContentLength > 10 * 1024 * 1024) // 10MB limit
            {
                string msg = "Dung lượng file CV vượt quá 10MB.";
                if (IsAjaxRequest()) return Json(new { success = false, message = msg }, JsonRequestBehavior.AllowGet);
                TempData["ErrorMessage"] = msg;
                return RedirectToAction(nameof(Index));
            }

            try
            {
                string displayName = string.IsNullOrWhiteSpace(cvName)
                    ? Path.GetFileNameWithoutExtension(cvFile.FileName)
                    : cvName.Trim();

                using var stream = cvFile.InputStream;
                string objectName = await _storageService.UploadFileAsync(stream, cvFile.FileName, cvFile.ContentType, "cvs");

                var existingCvs = _unitOfWork.CandidateCvs.GetAll()
                    .Where(c => c.CandidateId == candidate.Id && !c.IsDeleted)
                    .ToList();

                bool shouldBeDefault = isDefault || !existingCvs.Any();

                if (shouldBeDefault)
                {
                    foreach (var c in existingCvs)
                    {
                        c.IsDefault = false;
                        _unitOfWork.CandidateCvs.Update(c);
                    }
                }

                var newCv = new CandidateCv
                {
                    CandidateId = candidate.Id,
                    CvName = displayName,
                    FileUrl = objectName,
                    IsDefault = shouldBeDefault,
                    IsDeleted = false,
                    CreatedAt = DateTime.Now
                };

                _unitOfWork.CandidateCvs.Add(newCv);
                _unitOfWork.Complete();

                string successMsg = $"Tải lên CV '{displayName}' thành công lên máy chủ MinIO!";
                if (IsAjaxRequest())
                {
                    return Json(new { 
                        success = true, 
                        message = successMsg,
                        cv = new {
                            id = newCv.Id,
                            name = newCv.CvName,
                            fileUrl = newCv.FileUrl,
                            isDefault = newCv.IsDefault,
                            createdAt = newCv.CreatedAt.ToString("dd/MM/yyyy HH:mm"),
                            isPdf = extension == ".pdf"
                        }
                    }, JsonRequestBehavior.AllowGet);
                }

                TempData["SuccessMessage"] = successMsg;
            }
            catch (Exception ex)
            {
                string errorMsg = "Lỗi khi lưu trữ file lên máy chủ MinIO: " + ex.Message;
                if (IsAjaxRequest()) return Json(new { success = false, message = errorMsg }, JsonRequestBehavior.AllowGet);
                TempData["ErrorMessage"] = errorMsg;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SetDefault(int id)
        {
            var candidate = GetCurrentCandidate();
            if (candidate == null)
            {
                if (IsAjaxRequest()) return Json(new { success = false, message = "Phiên đăng nhập đã hết hạn." }, JsonRequestBehavior.AllowGet);
                return Redirect("/Auth/Login");
            }

            var cvs = _unitOfWork.CandidateCvs.GetAll()
                .Where(c => c.CandidateId == candidate.Id && !c.IsDeleted)
                .ToList();

            var target = cvs.FirstOrDefault(c => c.Id == id);
            if (target == null)
            {
                string msg = "Không tìm thấy CV yêu cầu.";
                if (IsAjaxRequest()) return Json(new { success = false, message = msg }, JsonRequestBehavior.AllowGet);
                TempData["ErrorMessage"] = msg;
                return RedirectToAction(nameof(Index));
            }

            foreach (var c in cvs)
            {
                c.IsDefault = (c.Id == id);
                _unitOfWork.CandidateCvs.Update(c);
            }
            _unitOfWork.Complete();

            string successMsg = $"Đã đặt CV '{target.CvName}' làm CV mặc định!";
            if (IsAjaxRequest()) return Json(new { success = true, message = successMsg }, JsonRequestBehavior.AllowGet);

            TempData["SuccessMessage"] = successMsg;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id)
        {
            var candidate = GetCurrentCandidate();
            if (candidate == null)
            {
                if (IsAjaxRequest()) return Json(new { success = false, message = "Phiên đăng nhập đã hết hạn." }, JsonRequestBehavior.AllowGet);
                return Redirect("/Auth/Login");
            }

            var cv = _unitOfWork.CandidateCvs.GetById(id);
            if (cv == null || cv.IsDeleted || cv.CandidateId != candidate.Id)
            {
                string msg = "Không tìm thấy CV cần xóa.";
                if (IsAjaxRequest()) return Json(new { success = false, message = msg }, JsonRequestBehavior.AllowGet);
                TempData["ErrorMessage"] = msg;
                return RedirectToAction(nameof(Index));
            }

            try
            {
                await _storageService.DeleteFileAsync(cv.FileUrl);
            }
            catch
            {
                // Continue soft-delete
            }

            cv.IsDeleted = true;
            _unitOfWork.CandidateCvs.Update(cv);

            // If deleted CV was default, make the latest one default
            if (cv.IsDefault)
            {
                var remaining = _unitOfWork.CandidateCvs.GetAll()
                    .Where(c => c.CandidateId == candidate.Id && !c.IsDeleted && c.Id != id)
                    .OrderByDescending(c => c.CreatedAt)
                    .FirstOrDefault();

                if (remaining != null)
                {
                    remaining.IsDefault = true;
                    _unitOfWork.CandidateCvs.Update(remaining);
                }
            }

            _unitOfWork.Complete();
            string successMsg = "Đã xóa CV thành công khỏi MinIO và hệ thống!";
            if (IsAjaxRequest()) return Json(new { success = true, message = successMsg }, JsonRequestBehavior.AllowGet);

            TempData["SuccessMessage"] = successMsg;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<ActionResult> ViewCv(int id)
        {
            var cv = _unitOfWork.CandidateCvs.GetById(id);
            if (cv == null || cv.IsDeleted) return HttpNotFound();

            var candidate = GetCurrentCandidate();
            if (candidate == null || cv.CandidateId != candidate.Id)
            {
                if (!User.IsInRole("Employer") && !User.IsInRole("Admin"))
                    return new HttpStatusCodeResult(403);
            }

            try
            {
                var stream = await _storageService.GetFileStreamAsync(cv.FileUrl);
                var extension = Path.GetExtension(cv.FileUrl).ToLower();
                string contentType = extension switch
                {
                    ".pdf" => "application/pdf",
                    ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    ".doc" => "application/msword",
                    _ => "application/octet-stream"
                };

                return File(stream, contentType);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Không thể tải file CV từ MinIO: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<ActionResult> DownloadCv(int id)
        {
            var cv = _unitOfWork.CandidateCvs.GetById(id);
            if (cv == null || cv.IsDeleted) return HttpNotFound();

            var candidate = GetCurrentCandidate();
            if (candidate == null || cv.CandidateId != candidate.Id)
            {
                if (!User.IsInRole("Employer") && !User.IsInRole("Admin"))
                    return new HttpStatusCodeResult(403);
            }

            try
            {
                var stream = await _storageService.GetFileStreamAsync(cv.FileUrl);
                var extension = Path.GetExtension(cv.FileUrl).ToLower();
                string contentType = extension switch
                {
                    ".pdf" => "application/pdf",
                    ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    ".doc" => "application/msword",
                    _ => "application/octet-stream"
                };

                string downloadFileName = cv.CvName;
                if (!downloadFileName.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
                {
                    downloadFileName += extension;
                }

                return File(stream, contentType, downloadFileName);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Không thể tải file CV từ MinIO: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
