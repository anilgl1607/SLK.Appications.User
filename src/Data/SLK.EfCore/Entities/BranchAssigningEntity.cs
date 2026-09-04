
using Core.Data.Entity;

namespace SLK.EfCore.Entities
{
    public class BranchAssigningEntity:BaseEntity
    {
        public long BranchId { get; set; }
        public long UserId { get; set; }
        public DateTime AssignedOn { get; set; }
    }
}
