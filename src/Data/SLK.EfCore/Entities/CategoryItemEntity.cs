using Core.Data.Entity;

namespace SLK.EfCore.Entities
{
    public class CategoryItemEntity : BaseEntity
    {
        public long CategoryId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int Status { get; set; }
    }
}
