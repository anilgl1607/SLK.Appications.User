namespace SLK.Dto
{
    public class UserDto
    {
        public long Id { get; set; }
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
        public UserLoginDto? UserLogin { get; set; }
    }

    public class UserLoginDto
    {
        public long Id { get; set; }
        public string? LoginUserId { get; set; }
        public long UserLoginId { get; set; }
        public long RoleId { get; set; }
        public string? HashedPassword { get; set; }
        public bool IsLocked { get; set; }
        public DateTime PasswordExpiry { get; set; }
    }

    public class ChangeStatusDto
    {
        public int Status { get; set; }
    }

    public class ChangePasswordDto
    {
        public string? HashedPassword { get; set; }
    }
}
