using System;
using System.IO;
using System.Threading.Tasks;

using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.Core.Interfaces;

namespace RMS.Web.Controllers
{
    [AllowAnonymous]
    public class MediaController : Controller
    {
        private readonly IStorageService _storageService;
        private static readonly string[] AllowedPrefixes = { "logos/", "avatars/", "licenses/", "cvs/", "resumes/", "offers/" };

        public MediaController(IStorageService storageService)
        {
            _storageService = storageService;
        }

        [HttpGet]
        public async Task<ActionResult> Get(string objectName)
        {
            if (string.IsNullOrWhiteSpace(objectName) || objectName.Contains(".."))
            {
                return new HttpStatusCodeResult(400);
            }

            var normalized = objectName.TrimStart('/');
            bool isAllowed = false;
            foreach (var prefix in AllowedPrefixes)
            {
                if (normalized.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    isAllowed = true;
                    break;
                }
            }

            if (!isAllowed)
            {
                return new HttpStatusCodeResult(403);
            }

            try
            {
                var stream = await _storageService.GetFileStreamAsync(normalized);
                var ext = Path.GetExtension(normalized).ToLowerInvariant();
                var contentType = ext switch
                {
                    ".png" => "image/png",
                    ".jpg" or ".jpeg" => "image/jpeg",
                    ".webp" => "image/webp",
                    ".svg" => "image/svg+xml",
                    ".gif" => "image/gif",
                    ".pdf" => "application/pdf",
                    _ => "application/octet-stream"
                };

                Response.Headers["Cache-Control"] = "public, max-age=86400";
                return File(stream, contentType);
            }
            catch
            {
                return HttpNotFound();
            }
        }
    }
}
