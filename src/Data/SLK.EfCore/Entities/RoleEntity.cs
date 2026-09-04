
using Core.Data.Entity;

namespace SLK.EfCore.Entities
{
    public class RoleEntity:BaseEntity
    {
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Rank { get; set; }
        public bool IsDeleted { get; set; }
    }
}
