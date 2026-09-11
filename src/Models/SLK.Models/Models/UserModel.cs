using Core.Data.Models;
using System.ComponentModel.DataAnnotations;

namespace SLK.Models
{
    public class UserModel : CommonErrorModel
    {
        public long Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? LoginUserName { get; set; }
        public DateTime Dob { get; set; }
        public string? Gender { get; set; }
        public string? ContactNumber { get; set; }
        public string? Address { get; set; }
        public long RoleId { get; set; }
        public string? RoleName { get; set; }
        public string? PasswordHash { get; set; }
    }

    public class ChangeStatusModel
    {
        public string? UserLoginName { get; set; }
        public int Status { get; set; }
    }

    public class ChangePasswordModel: CommonErrorModel
    {
        public string? UserLoginName { get; set; }
        public string? OldPassword { get; set; }
        public string? NewPassword { get; set; }
    }
}
