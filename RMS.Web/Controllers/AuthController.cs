using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.Owin.Security;



using System.Web;
using System.Web.Mvc;
using RMS.Web.Helpers;
using RMS.Web.Security;
using RMS.BLL.DTOs;
using RMS.BLL.Services;
using RMS.Core.Interfaces;

namespace RMS.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthService _authService;
        private readonly ITaxCodeLookupService _taxLookupService;
        private readonly IStaffService _staffService;

        public AuthController(
            IUnitOfWork unitOfWork,
            IAuthService authService,
            ITaxCodeLookupService taxLookupService,
            IStaffService staffService)
        {
            _unitOfWork = unitOfWork;
            _authService = authService;
            _taxLookupService = taxLookupService;
            _staffService = staffService;
        }

        [HttpGet]
        public async Task<ActionResult> LookupTaxCode(string taxCode)
        {
            var result = await _taxLookupService.LookupAsync(taxCode);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult AccessDenied(string returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            ViewBag.IsAdmin = User.IsInRole("ADMIN") || User.IsInRole("Admin");
            ViewBag.CurrentRole = User.FindFirstValue(ClaimTypes.Role) ?? "";
            return View();
        }

        [HttpGet]
        public ActionResult Login(string returnUrl = null, string remoteError = null)
        {
            if (!string.IsNullOrWhiteSpace(remoteError))
            {
                ViewBag.Error = remoteError;
            }
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Login(string email, string password, string returnUrl = null)
        {
            var result = await _authService.LoginAsync(new LoginDto { Email = email, Password = password });
            if (!result.Success)
            {
                ViewBag.Error = result.Message;
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            return await SignInUserAsync(email, result.RefreshToken, returnUrl);
        }

        [HttpGet]
        public ActionResult GoogleLogin(string returnUrl = null)
        {
            var googleClientId = AppConfigHelper.Get("Authentication:Google:ClientId");
            var googleClientSecret = AppConfigHelper.Get("Authentication:Google:ClientSecret");
            if (string.IsNullOrWhiteSpace(googleClientId) || string.IsNullOrWhiteSpace(googleClientSecret))
            {
                ViewBag.Error = "Tính năng đăng nhập bằng Google chưa được cấu hình ClientId/ClientSecret trên máy chủ.";
                ViewBag.ReturnUrl = returnUrl;
                return View("Login");
            }

            var properties = new AuthenticationProperties
            {
                RedirectUri = Url.Action(nameof(GoogleCallback), "Auth", new { returnUrl })
            };
            HttpContext.GetOwinContext().Authentication.Challenge(properties, "Google");
            return new HttpUnauthorizedResult();
        }

        [HttpGet]
        public async Task<ActionResult> GoogleCallback(string returnUrl = null, string remoteError = null)
        {
            if (!string.IsNullOrWhiteSpace(remoteError))
            {
                ViewBag.Error = $"Đăng nhập Google không thành công: {remoteError}";
                ViewBag.ReturnUrl = returnUrl;
                return View("Login");
            }

            var authManager = HttpContext.GetOwinContext().Authentication;
            var externalAuth = await authManager.AuthenticateAsync("ExternalCookie");
            authManager.SignOut("ExternalCookie");

            if (externalAuth == null || externalAuth.Identity == null)
            {
                ViewBag.Error = "Không thể xác thực thông tin từ tài khoản Google. Vui lòng thử lại.";
                ViewBag.ReturnUrl = returnUrl;
                return View("Login");
            }

            var email = externalAuth.Identity.FindFirst(ClaimTypes.Email)?.Value;
            var fullName = externalAuth.Identity.FindFirst(ClaimTypes.Name)?.Value;
            var avatarUrl = externalAuth.Identity.FindFirst("picture")?.Value;
            var userAgent = (Request.Headers["User-Agent"] ?? "");
            var ipAddress = Request.UserHostAddress;

            var result = await _authService.LoginWithGoogleAsync(email, fullName, avatarUrl, userAgent, ipAddress);
            if (!result.Success)
            {
                ViewBag.Error = result.Message;
                ViewBag.ReturnUrl = returnUrl;
                return View("Login");
            }

            return await SignInUserAsync(email, result.RefreshToken, returnUrl);
        }

        [HttpPost]
        public async Task<ActionResult> VerifyLoginOtp(string email, string otpCode)
        {
            var userAgent = (Request.Headers["User-Agent"] ?? "");
            var ipAddress = Request.UserHostAddress;

            var result = await _authService.VerifyLoginOtpAsync(new VerifyOtpDto { Email = email, OtpCode = otpCode }, userAgent, ipAddress);
            if (!result.Success)
            {
                ViewBag.Error = result.Message;
                ViewBag.Email = email;
                ViewBag.Step = "VerifyOtp";
                return View("Login");
            }

            return await SignInUserAsync(email, result.RefreshToken);
        }

        private async Task<ActionResult> SignInUserAsync(string email, string refreshToken, string returnUrl = null)
        {
            var user = _unitOfWork.Users.GetAll().FirstOrDefault(u => u.Email.ToLower() == email.Trim().ToLower() && !u.IsDeleted);
            string displayName = email.Split('@')[0];

            int? companyId = null;
            string companyRole = null;
            string companyName = null;

            if (user != null)
            {
                if (user.Role == "CANDIDATE" || user.Role == "Candidate")
                {
                    var candidate = _unitOfWork.Candidates.GetAll().FirstOrDefault(c => c.UserId == user.Id);
                    if (candidate != null && !string.IsNullOrEmpty(candidate.FullName))
                        displayName = candidate.FullName;

                    var member = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.UserId == user.Id);
                    var memberCompany = member == null ? null : _unitOfWork.Companies.GetById(member.CompanyId);
                    if (member != null && memberCompany != null &&
                        !memberCompany.IsDeleted && string.Equals(memberCompany.Status, "APPROVED", StringComparison.OrdinalIgnoreCase))
                    {
                        companyId = member.CompanyId;
                        companyRole = member.CompanyRole;
                        companyName = memberCompany.CompanyName;
                    }
                }
                else if (user.Role == "EMPLOYER" || user.Role == "Employer")
                {
                    var member = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.UserId == user.Id);
                    if (member != null)
                    {
                        companyId = member.CompanyId;
                        companyRole = member.CompanyRole;
                        var comp = _unitOfWork.Companies.GetById(member.CompanyId);
                        if (comp != null)
                        {
                            if (!string.Equals(comp.Status, "APPROVED", StringComparison.OrdinalIgnoreCase))
                            {
                                ViewBag.Error = string.Equals(comp.Status, "PENDING", StringComparison.OrdinalIgnoreCase)
                                    ? "Email của bạn đang chờ duyệt để trở thành nhà tuyển dụng với NexusTalent."
                                    : "Tài khoản Doanh nghiệp của bạn chưa được cấp quyền đăng nhập.";
                                return View("Login");
                            }
                            companyName = comp.CompanyName;
                            displayName = comp.CompanyName;
                        }
                    }
                }
                else if (user.Role == "ADMIN" || user.Role == "Admin")
                {
                    var staffProfile = _unitOfWork.InternalStaffProfiles.GetAll().FirstOrDefault(p => p.UserId == user.Id);
                    displayName = staffProfile != null && !string.IsNullOrWhiteSpace(staffProfile.FullName)
                        ? staffProfile.FullName
                        : "Administrator";
                }
            }

            var role = user?.Role ?? "CANDIDATE";
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, displayName),
                new Claim(ClaimTypes.Email, email)
            };

            var effectiveRoles = new List<string> { role };
            if (companyId.HasValue && string.Equals(role, "CANDIDATE", StringComparison.OrdinalIgnoreCase))
                effectiveRoles.Add("EMPLOYER");

            foreach (var effectiveRole in effectiveRoles.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                claims.Add(new Claim(ClaimTypes.Role, effectiveRole));
                claims.Add(new Claim(ClaimTypes.Role, effectiveRole.ToLowerInvariant()));
                claims.Add(new Claim(ClaimTypes.Role, char.ToUpperInvariant(effectiveRole[0]) + effectiveRole.Substring(1).ToLowerInvariant()));
            }

            if (companyId.HasValue)
            {
                claims.Add(new Claim("CompanyId", companyId.Value.ToString()));
            }
            if (!string.IsNullOrEmpty(companyRole))
            {
                claims.Add(new Claim("CompanyRole", companyRole));
            }
            if (!string.IsNullOrEmpty(companyName))
            {
                claims.Add(new Claim("CompanyName", companyName));
            }

            var claimsIdentity = new ClaimsIdentity(claims, "ApplicationCookie");

            HttpContext.GetOwinContext().Authentication.SignIn(
                new AuthenticationProperties { IsPersistent = true },
                claimsIdentity);

            if (!string.IsNullOrEmpty(refreshToken))
            {
                Response.Cookies.Add(new HttpCookie("refreshToken", refreshToken)
                {
                    HttpOnly = true,
                    Secure = Request.IsSecureConnection,
                    Expires = DateTime.UtcNow.AddDays(7)
                });
            }

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            if (role.Equals("EMPLOYER", StringComparison.OrdinalIgnoreCase)) return Redirect("/Employer/Dashboard");
            if (role.Equals("ADMIN", StringComparison.OrdinalIgnoreCase)) return Redirect("/Admin/Dashboard");
            return Redirect("/Candidate/Dashboard");
        }

        [HttpGet]
        public ActionResult Register(string role = "Candidate")
        {
            ViewBag.Role = role;
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Register(RegisterDto dto)
        {
            var result = await _authService.RegisterAsync(dto);
            if (!result.Success)
            {
                ViewBag.Error = result.Message;
                ViewBag.Role = dto.Role;
                return View();
            }

            ViewBag.Success = result.Message;
            ViewBag.Email = dto.Email;
            ViewBag.Role = dto.Role;
            ViewBag.Step = "VerifyOtp";
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> VerifyRegisterOtp(string email, string otpCode)
        {
            var result = await _authService.VerifyRegisterOtpAsync(new VerifyOtpDto { Email = email, OtpCode = otpCode });
            if (!result.Success)
            {
                ViewBag.Error = result.Message;
                ViewBag.Email = email;
                ViewBag.Step = "VerifyOtp";
                return View("Register");
            }

            var user = _unitOfWork.Users.GetAll().FirstOrDefault(u => u.Email.ToLower() == email.Trim().ToLower());
            if (user != null && string.Equals(user.Role, "EMPLOYER", StringComparison.OrdinalIgnoreCase))
            {
                var member = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.UserId == user.Id);
                var company = member != null ? _unitOfWork.Companies.GetById(member.CompanyId) : null;
                ViewBag.Step = "EmployerPendingSuccess";
                ViewBag.Email = email;
                ViewBag.Role = "Employer";
                ViewBag.CompanyName = company?.CompanyName ?? "Quý Doanh nghiệp";
                return View("Register");
            }
            else
            {
                ViewBag.Success = result.Message;
            }

            return View("Login");
        }
        
        [HttpGet]
        public ActionResult ForgotPassword() => View();

        [HttpPost]
        public async Task<ActionResult> ForgotPassword(string email)
        {
            var result = await _authService.ForgotPasswordAsync(new ForgotPasswordDto { Email = email });
            ViewBag.Success = "Nếu email tồn tại trong hệ thống, mã OTP khôi phục đã được gửi. Vui lòng kiểm tra hộp thư của bạn.";
            ViewBag.Email = email;
            ViewBag.Step = "VerifyOtp";
            return View();
        }

        [HttpPost]
        public ActionResult ResetPassword(string email, string otpCode, string newPassword)
        {
            var result = _authService.ResetPassword(new ResetPasswordDto 
            { 
                Email = email, 
                OtpCode = otpCode, 
                NewPassword = newPassword 
            });

            if (result.Success)
            {
                ViewBag.Success = "Mật khẩu đã được cập nhật thành công. Vui lòng đăng nhập lại.";
                ViewBag.Step = "Success";
            }
            else
            {
                ViewBag.Error = result.Message;
                ViewBag.Email = email;
                ViewBag.Step = "VerifyOtp";
            }
            return View("ForgotPassword");
        }

        [HttpGet]
        public ActionResult AcceptStaffInvite(string token)
        {
            var inv = _staffService.GetValidInvitationByToken(token);
            if (inv == null)
            {
                ViewBag.Error = "Liên kết mời nhân viên không hợp lệ hoặc đã hết hạn (quá 48 giờ). Vui lòng liên hệ Quản trị viên gửi lại lời mời.";
                return View();
            }

            ViewBag.Token = token;
            ViewBag.Email = inv.Email;
            ViewBag.FullName = inv.FullName;
            ViewBag.ExpiresAt = inv.ExpiresAt;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AcceptStaffInvite(string token, string fullName, string phone, string password, string confirmPassword)
        {
            if (password != confirmPassword)
            {
                var inv = _staffService.GetValidInvitationByToken(token);
                ViewBag.Error = "Mật khẩu xác nhận không khớp.";
                ViewBag.Token = token;
                ViewBag.Email = inv?.Email;
                ViewBag.FullName = fullName;
                ViewBag.ExpiresAt = inv?.ExpiresAt;
                return View();
            }

            var result = _staffService.AcceptInvitation(token, fullName, phone, password);
            if (!result.Success)
            {
                var inv = _staffService.GetValidInvitationByToken(token);
                ViewBag.Error = result.Message;
                ViewBag.Token = token;
                ViewBag.Email = inv?.Email;
                ViewBag.FullName = fullName;
                ViewBag.ExpiresAt = inv?.ExpiresAt;
                return View();
            }

            ViewBag.Success = result.Message;
            return View("Login");
        }

        [HttpGet]
        public ActionResult Logout()
        {
            HttpContext.GetOwinContext().Authentication.SignOut("ApplicationCookie");
            return Redirect("/");
        }
    }
}
