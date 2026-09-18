using System;
using System.Collections.Generic;
using System.Text;

namespace SLK.Dto
{
    public class SearchUserResultDto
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
    }
}
