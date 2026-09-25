using System;
using Core.Data.Models;

namespace SLK.Models
{
    public class CategoryModel : CommonErrorModel
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int Status { get; set; }
    }

    public class CategoryItemModel : CommonErrorModel
    {
        public long Id { get; set; }
        public long CategoryId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int Status { get; set; }
    }

    public class ItemGroupModel : CommonErrorModel
    {
        public long Id { get; set; }
        public long MainCategoryId { get; set; }
        public long MainCategoryItemId { get; set; }
        public long ChildCategoryId { get; set; }
        public long ChildCategoryItemId { get; set; }
        public int Status { get; set; }
    }
}
