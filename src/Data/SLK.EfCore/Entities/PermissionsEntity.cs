using Core.Data.Entity;

namespace SLK.EfCore.Entities
{
    public enum PermissionTypes
    {
        Module,
        Menu,
        Submenu,
        Action
    }
    public class PermissionsEntity : BaseEntity
    {
        public long? ParentId { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Path { get; set; }
        public string? Icon { get; set; }
        public long Order { get; set; }
        public PermissionTypes PermissionType { get; set; }
        public bool IsDeleted { get; set; }

    }
}
