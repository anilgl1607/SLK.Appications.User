using Core.Data.Models;
using System.ComponentModel.DataAnnotations;

namespace SLK.Models
{
    public class SystemConfigModel : CommonErrorModel
    {
        public long Id { get; set; }

        [Range(1, long.MaxValue, ErrorMessage = "IdleLogoutMin must be greater than 0.")]
        public long IdleLogoutMin { get; set; }

        [Range(1, long.MaxValue, ErrorMessage = "MaxLoginAttempts must be greater than 0.")]
        public long MaxLoginAttempts { get; set; }

        [Range(3, 128, ErrorMessage = "PasswordLength must be between 3 and 128.")]
        public long PasswordLength { get; set; }

        public string? Prefix1 { get; set; }
        public string? Prefix2 { get; set; }
        public string? Prefix3 { get; set; }
        public string? Prefix4 { get; set; }
    }
}

