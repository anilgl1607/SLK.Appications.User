using Core.Data.Entity;

namespace SLK.EfCore.Entities
{
    public class ItemGroupEntity : BaseEntity
    {
        public long MainCategoryId { get; set; }
        public long MainCategoryItemId { get; set; }
        public long ChildCategoryId { get; set; }
        public long ChildCategoryItemId { get; set; }
        public int Status { get; set; }
    }
}
