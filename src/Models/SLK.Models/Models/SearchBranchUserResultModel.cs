using System;

namespace SLK.Models
{
    public class SearchBranchUserResultModel
    {
        public long Id { get; set; }
        public string? LoginUserName { get; set; }
        public long RoleId { get; set; }
        public string? Role { get; set; }
        public string? RoleName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? ContactNumber { get; set; }
        public DateTime Dob { get; set; }
        public int Status { get; set; }
        public bool IsBranchUser { get; set; }
        public long? BranchId { get; set; }
        public string? BranchName { get; set; }
    }
}

