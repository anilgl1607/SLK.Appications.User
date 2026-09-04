using Core.Data.Models;
using System.ComponentModel.DataAnnotations;

namespace SLK.Models
{
    public class UserModel : CommonErrorModel
    {
        public long Id { get; set; }

        [Required]
        public string? FirstName { get; set; }

        [Required]
        public string? LastName { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        public DateTime Dob { get; set; }

        public long RoleId { get; set; }

        [Required]
        [Phone]
        public string? ContactNumber { get; set; }

        public string? Address { get; set; }

        [Range(0, int.MaxValue)]
        public int Status { get; set; }

        [Range(1, long.MaxValue)]
        public long BranchId { get; set; }

        public UserLoginModel? UserLogin { get; set; }
    }

    public class UserLoginModel
    {
        public long Id { get; set; }

        [Required]
        public string? LoginUserId { get; set; }

        public long UserLoginId { get; set; }

        [Range(1, long.MaxValue)]
        public long RoleId { get; set; }

        [Required]
        public string? HashedPassword { get; set; }

        public bool IsLocked { get; set; }

        [Required]
        public DateTime PasswordExpiry { get; set; }
    }

    public class ChangeStatusModel
    {
        [Range(0, int.MaxValue)]
        public int Status { get; set; }
    }

    public class ChangePasswordModel
    {
        [Required]
        public string? NewPassword { get; set; }
    }
}
