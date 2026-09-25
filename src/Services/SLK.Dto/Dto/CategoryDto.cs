using System;

namespace SLK.Dto
{
    public class CategoryDto
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int Status { get; set; }
    }

    public class CategoryItemDto
    {
        public long Id { get; set; }
        public long CategoryId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int Status { get; set; }
    }

    public class ItemGroupDto
    {
        public long Id { get; set; }
        public long MainCategoryId { get; set; }
        public long MainCategoryItemId { get; set; }
        public long ChildCategoryId { get; set; }
        public long ChildCategoryItemId { get; set; }
        public int Status { get; set; }
    }
}
