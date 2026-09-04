

using Core.Data.Entity;

namespace SLK.EfCore.Entities
{
    public class LoginTokenEntity:BaseEntity
    {
        public string? LoginId { get; set; }
        public string? Token { get; set; }
        public string? IpAddress { get; set; }
        public DateTime LoginDate { get; set; }
        public DateTime LogoutDate { get; set; }
        public bool IsLogout { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
