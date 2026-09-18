namespace SLK.Dto
{
    public class UserDto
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
        public int Status { get; set; }
        public string? PasswordHash { get; set; }
        public DateTime PasswordExpiry { get; set; }
    }

    public class UserLoginDto
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string? UserLoginName { get; set; }
        public long RoleId { get; set; }
        public string?  RoleName { get; set; }
        public string? PasswordHash { get; set; }
        public string? Email { get; set; }
        public bool IsLocked { get; set; } = false;
        public DateTime PasswordExpiry { get; set; }
        public int Status { get; set; }
    }

    public class ChangeStatusDto
    {
        public string? UserLoginName { get; set; }
        public int Status { get; set; }
    }

    public class ChangePasswordDto
    {
        public string? UserLoginName { get; set; }
        public string? HashedPassword { get; set; }
    }
}
