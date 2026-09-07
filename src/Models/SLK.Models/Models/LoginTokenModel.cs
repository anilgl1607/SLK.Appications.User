using System;
using Core.Data.Models;

namespace SLK.Models
{
    public class LoginTokenModel : CommonErrorModel
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string? Token { get; set; }
        public string? IpAddress { get; set; }
        public DateTime LoginDate { get; set; }
        public DateTime? LogoutDate { get; set; }
    }
}
