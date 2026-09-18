using System.Collections.Generic;
using Core.Data.Models;

namespace SLK.Models
{
    public class RoleModel : CommonErrorModel
    {
        public long Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Rank { get; set; }
        public bool IsDeleted { get; set; }
    }



    public class SearchRoleResultModel
    {
        public long Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Rank { get; set; }
        public int Status { get; set; }
    }


}
