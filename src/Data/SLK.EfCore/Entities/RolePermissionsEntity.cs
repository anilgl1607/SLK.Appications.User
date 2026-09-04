
using Core.Data.Entity;

namespace SLK.EfCore.Entities
{
    public class RolePermissionsEntity:BaseEntity
    {
        public long RoleId { get; set; }
        public long UserId { get; set; }
        public long PermissionId { get; set; }
    }
}
