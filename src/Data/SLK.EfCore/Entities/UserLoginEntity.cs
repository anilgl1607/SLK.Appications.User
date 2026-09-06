

using Core.Data.Entity;

namespace SLK.EfCore.Entities
{
    public class UserLoginEntity : BaseEntity
    {
        public long UserId { get; set; }
        public string? UserLoginName { get; set; }
        public long RoleId { get; set; }
        public string? PasswordHash { get; set; }
        public bool IsLocked { get; set; }
        public DateTime PasswordExpiry { get; set; }
        public int Status { get; set; }
        public int FailedLoginAttempts { get; set; }
    }
}
