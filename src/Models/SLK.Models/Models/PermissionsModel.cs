using Core.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SLK.Models
{
    public class PermissionsAssignModel : CommonErrorModel
    {
        public long RoleId { get; set; }
        public long UserId { get; set; }
        public long PermissionAssignmentId { get; set; }
        public IList<RolePermissionsModel> Permissions { get; set; }
        public PermissionsAssignModel()
        {
            Permissions = new List<RolePermissionsModel>();
        }
    }
    public class RolePermissionsModel
    {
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

    public class PermissionsModel : CommonErrorModel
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
        public int Status { get; set; }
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
