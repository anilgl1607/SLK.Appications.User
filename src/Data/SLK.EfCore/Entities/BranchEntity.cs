
using Core.Data.Entity;

namespace SLK.EfCore.Entities
{
    public class BranchEntity:BaseEntity
    {
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? ContactNumber { get; set; }
        public bool IsParent { get; set; }
        public long ParentBranchId { get; set; }
        public string? BranchHead { get; set; }
        public string? HeadEmail { get; set; }
        public string? HeadContactNumber { get; set; }
        public bool IsDeleted { get; set; }
    }
}
