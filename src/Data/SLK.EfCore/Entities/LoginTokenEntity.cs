

using System;
using System.Net;
using Core.Data.Entity;

namespace SLK.EfCore.Entities
{
    public class LoginTokenEntity : BaseEntity
    {
        public long UserId { get; set; }
        public string? Token { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiry { get; set; }
        public IPAddress? IpAddress { get; set; }
        public DateTime LoginDate { get; set; }
        public DateTime? LogoutDate { get; set; }
    }
}
