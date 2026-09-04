
using Core.Data.Entity;

namespace SLK.EfCore.Entities
{
    public class UserEntity:BaseEntity
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public DateTime Dob { get; set; }
        public long RoleId { get; set; }
        public string? ContactNumber { get; set; }
        public string? Address { get; set; }
        public int Status { get; set; }
        public long BranchId { get; set; }
        public bool IsDeleted { get; set; }
    }
}
