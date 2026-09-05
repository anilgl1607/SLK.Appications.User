using System.Collections.Generic;
using Core.Data.Models;

namespace SLK.Models
{
    public class RoleModel : CommonErrorModel
    {
        public long Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Rank { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class PermissionsAssignModel
    {
        public long RoleId { get; set; }
        public long UserId { get; set; }
        public IList<RolePermissionsModel> Permissions { get; set; }
        public PermissionsAssignModel()
        {
            Permissions = new List<RolePermissionsModel>();
        }
    }
    public class RolePermissionsModel
    {
        public long Id { get; set; }
        public long PermissionId { get; set; }
        public string? PermissionsName { get; set; }
    }

    public enum PermissionTypes
    {
        Module,
        Menu,
        Submenu,
        Action
    }

    public class PermissionsModel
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

    public class SearchRoleResultModel
    {
        public long Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Rank { get; set; }
    }

    public class SidebarMenuModel
    {
        public long Id { get; set; }
        public long ParentId { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Path { get; set; }
        public string? Icon { get; set; }
        public long Order { get; set; }
        public PermissionTypes PermissionType { get; set; }
        public List<SidebarMenuModel> Children { get; set; } = new List<SidebarMenuModel>();
    }

    public class RevokePermissionModel
    {
        public long RoleId { get; set; }
        public long UserId { get; set; }
        public long PermissionId { get; set; }
    }
}
