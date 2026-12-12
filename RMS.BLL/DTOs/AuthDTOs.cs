namespace RMS.BLL.DTOs
{
    public class LoginDto 
    { 
        public string Email { get; set; } 
        public string Password { get; set; } 
    }

    public class RegisterDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // "CANDIDATE", "EMPLOYER", "ADMIN"
        public string FullName { get; set; }
        public string Phone { get; set; }
        // For Employer:
        public string CompanyName { get; set; }
        public string TaxCode { get; set; }
        public string Address { get; set; }
        public string Website { get; set; }
        public string BusinessLicenseUrl { get; set; }
    }

    public class VerifyOtpDto 
    { 
        public string Email { get; set; } 
        public string OtpCode { get; set; } 
    }

    public class ForgotPasswordDto 
    { 
        public string Email { get; set; } 
    }

    public class ResetPasswordDto 
    { 
        public string Email { get; set; } 
        public string OtpCode { get; set; } 
        public string NewPassword { get; set; } 
    }

    public class ChangePasswordDto 
    { 
        public string OldPassword { get; set; } 
        public string NewPassword { get; set; } 
        public string OtpCode { get; set; } 
    }

    public class AuthResultDto 
    { 
        public bool Success { get; set; } 
        public string Message { get; set; } 
        public string AccessToken { get; set; } 
        public string RefreshToken { get; set; } 
        public object UserInfo { get; set; } 
        public bool RequireOtp { get; set; }
    }
}
