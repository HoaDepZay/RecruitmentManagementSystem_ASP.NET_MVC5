using System;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.Services;
using RMS.Core.Interfaces;

namespace RMS.Web.Controllers
{
    [Authorize]
    public class ReportEvidenceController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEvidenceStorageService _evidenceStorage;
        private readonly IPermissionService _permissionService;

        public ReportEvidenceController(
            IUnitOfWork unitOfWork,
            IEvidenceStorageService evidenceStorage,
            IPermissionService permissionService)
        {
            _unitOfWork = unitOfWork;
            _evidenceStorage = evidenceStorage;
            _permissionService = permissionService;
        }

        [HttpGet]
        public async Task<ActionResult> View(int id)
        {
            var evidence = _unitOfWork.ReportEvidences.GetById(id);
            if (evidence == null) return HttpNotFound();

            var report = _unitOfWork.JobReports.GetById(evidence.ReportId);
            if (report == null) return HttpNotFound();

            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int.TryParse(userIdStr, out int currentUserId);

            bool isReporter = report.ReporterUserId.HasValue && report.ReporterUserId.Value == currentUserId;
            bool isModerator = false;
            if (User.IsInRole("ADMIN") || User.IsInRole("Admin"))
            {
                isModerator = currentUserId > 0 && _permissionService.HasPermission(currentUserId, "REPORT.VIEW");
            }

            if (!isReporter && !isModerator)
            {
                return new HttpStatusCodeResult(403);
            }

            var contentType = string.IsNullOrWhiteSpace(evidence.ContentType) ? "image/png" : evidence.ContentType;

            if (!string.IsNullOrWhiteSpace(evidence.FileUrl) && evidence.FileUrl.StartsWith("local:", StringComparison.OrdinalIgnoreCase))
            {
                var safeName = evidence.FileUrl.Substring("local:".Length);
                var localPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "evidences", safeName);
                if (!System.IO.File.Exists(localPath)) return HttpNotFound();
                var bytes = System.IO.File.ReadAllBytes(localPath);
                return File(bytes, contentType);
            }

            try
            {
                var stream = await _evidenceStorage.GetEvidenceStreamAsync(evidence.FileUrl);
                return File(stream, contentType);
            }
            catch
            {
                return HttpNotFound();
            }
        }
    }
}
