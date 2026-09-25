using System;

namespace SLK.Dto
{
    public class LoginTokenDto
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string? Token { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiry { get; set; }
        public string? IpAddress { get; set; }
        public DateTime LoginDate { get; set; }
        public DateTime? LogoutDate { get; set; }
    }
}
