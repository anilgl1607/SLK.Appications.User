namespace SLK.Dto
{
    public class RoleDto
    {
        public long Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Rank { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class PermissionAssignDto
    {
        public long RoleId { get; set; }
        public long UserId { get; set; }
        public IList<RolePermissionsDto> Permissions { get; set; }
        public PermissionAssignDto()
        {
            Permissions=new List<RolePermissionsDto>();
        }
    }

    public class RolePermissionsDto
    {
        public long Id { get; set; }
        public long PermissionId { get; set; }
    }

    public enum PermissionTypes
    {
        Module,
        Menu,
        Submenu,
        Action
    }

    public class PermissionsDto
    {
        public long Id { get; set; }
        public long ParentId { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Path { get; set; }
        public string? Icon { get; set; }
        public long Order { get; set; }
        public PermissionTypes PermissionType { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class SearchRoleResultDto
    {
        public long Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Rank { get; set; }
    }

    public class SidebarMenuDto
    {
        public long Id { get; set; }
        public long ParentId { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Path { get; set; }
        public string? Icon { get; set; }
        public long Order { get; set; }
        public PermissionTypes PermissionType { get; set; }
        public List<SidebarMenuDto> Children { get; set; } = new List<SidebarMenuDto>();
    }
}

