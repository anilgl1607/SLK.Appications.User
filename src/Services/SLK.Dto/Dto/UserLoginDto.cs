using System;
using System.Collections.Generic;
using System.Text;

namespace SLK.Dto
{
    public class AuthUserDto
    {
        public string? LoginUserId { get; set; }
        public string? Password { get; set; }
        public long RoleId { get; set; }
    }
}
