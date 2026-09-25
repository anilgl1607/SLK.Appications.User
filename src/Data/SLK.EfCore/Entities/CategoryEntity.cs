using Core.Data.Entity;

namespace SLK.EfCore.Entities
{
    public class CategoryEntity : BaseEntity
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int Status { get; set; }
    }
}
