using Core.Data.Models;
using System.ComponentModel.DataAnnotations;

namespace SLK.Models
{
    public class SystemConfigModel : CommonErrorModel
    {
        public long Id { get; set; }
        public long IdleLogoutMin { get; set; }
        public long MaxFailedLoginAttempts { get; set; }
        public long PasswordLength { get; set; }
        public string? Prefix1 { get; set; }
        public string? Prefix2 { get; set; }
        public string? Prefix3 { get; set; }
        public string? Prefix4 { get; set; }
    }
}

