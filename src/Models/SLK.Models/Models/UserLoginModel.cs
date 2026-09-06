using Core.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SLK.Models
{
    public class AuthUserModel : CommonErrorModel
    {
        public string? LoginUserName { get; set; }
        public string? Password { get; set; }
    }

    public class RefreshTokenModel
    {
        public string? LoginUserName { get; set; }
        public string? Token { get; set; }
        public string? RefreshToken { get; set; }
    }

    public class ForgotPasswordModel
    {
        public string? LoginUserName { get; set; }
    }

    public class ResetPasswordModel
    {
        public string? Token { get; set; }
        public string? NewPassword { get; set; }
    }
}
