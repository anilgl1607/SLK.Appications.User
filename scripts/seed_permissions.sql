-- Seed permissions table for Sidebar Navigation and API Action authorizations
-- Generated based on developed API endpoints in SLK.User.Api

BEGIN;

-- 1. Modules (Root level navigation)
INSERT INTO commondb.permissions (code, name, description, path, icon, sortorder, type, isdeleted)
VALUES
('MOD_USER_ACCESS', 'User & Access Management', 'Module for managing users, roles, and permissions', '', 'users-cog', 100, 'MODULE', false),
('MOD_ORG_MNG', 'Organization Management', 'Module for managing branches and organizational structure', '', 'building', 200, 'MODULE', false),
('MOD_SYSTEM_ADMIN', 'System Administration', 'Module for system-level configurations and administrative settings', '', 'settings', 300, 'MODULE', false);

-- 2. Menus (Sidebar navigation items under modules)
INSERT INTO commondb.permissions (parentid, code, name, description, path, icon, sortorder, type, isdeleted)
VALUES
-- Under User & Access Management
((SELECT id FROM commondb.permissions WHERE code = 'MOD_USER_ACCESS'), 'MENU_USERS', 'Users', 'User accounts and profile management', '', 'user', 110, 'MENU', false),
((SELECT id FROM commondb.permissions WHERE code = 'MOD_USER_ACCESS'), 'MENU_ROLES', 'Roles', 'Role definitions and access rights', '', 'shield', 120, 'MENU', false),
((SELECT id FROM commondb.permissions WHERE code = 'MOD_USER_ACCESS'), 'MENU_PERMISSIONS', 'Permissions', 'Permission definitions and role/user assignments', '', 'key', 130, 'MENU', false),

-- Under Organization Management
((SELECT id FROM commondb.permissions WHERE code = 'MOD_ORG_MNG'), 'MENU_BRANCHES', 'Branches', 'School branch management and user branch assignments', '', 'git-branch', 210, 'MENU', false),

-- Under System Administration
((SELECT id FROM commondb.permissions WHERE code = 'MOD_SYSTEM_ADMIN'), 'MENU_SYSTEM_CONFIG', 'System Configuration', 'System-wide settings and parameters', '', 'sliders', 310, 'MENU', false);

-- 3. Actions (Granular actions under each menu)
INSERT INTO commondb.permissions (parentid, code, name, description, path, icon, sortorder, type, isdeleted)
VALUES
-- Actions under MENU_USERS
((SELECT id FROM commondb.permissions WHERE code = 'MENU_USERS'), 'ACT_USER_VIEW', 'View Users', 'View user listing and user profile details', '', 'eye', 111, 'ACTION', false),
((SELECT id FROM commondb.permissions WHERE code = 'MENU_USERS'), 'ACT_USER_CREATE', 'Create User', 'Create new user accounts', '', 'plus', 112, 'ACTION', false),
((SELECT id FROM commondb.permissions WHERE code = 'MENU_USERS'), 'ACT_USER_EDIT', 'Edit User', 'Update existing user profile information', '', 'edit', 113, 'ACTION', false),
((SELECT id FROM commondb.permissions WHERE code = 'MENU_USERS'), 'ACT_USER_DELETE', 'Delete User', 'Delete / deactivate user accounts', '', 'trash', 114, 'ACTION', false),
((SELECT id FROM commondb.permissions WHERE code = 'MENU_USERS'), 'ACT_USER_STATUS', 'Change User Status', 'Activate or deactivate user accounts', '', 'toggle-right', 115, 'ACTION', false),
((SELECT id FROM commondb.permissions WHERE code = 'MENU_USERS'), 'ACT_USER_CHANGE_PASSWORD', 'Change Password', 'Change user password directly', '', 'lock', 116, 'ACTION', false),
((SELECT id FROM commondb.permissions WHERE code = 'MENU_USERS'), 'ACT_USER_UNLOCK', 'Unlock User Account', 'Unlock locked user accounts', '', 'unlock', 117, 'ACTION', false),

-- Actions under MENU_ROLES
((SELECT id FROM commondb.permissions WHERE code = 'MENU_ROLES'), 'ACT_ROLE_VIEW', 'View Roles', 'View roles and role details', '', 'eye', 121, 'ACTION', false),
((SELECT id FROM commondb.permissions WHERE code = 'MENU_ROLES'), 'ACT_ROLE_CREATE', 'Create Role', 'Create new user roles', '', 'plus', 122, 'ACTION', false),
((SELECT id FROM commondb.permissions WHERE code = 'MENU_ROLES'), 'ACT_ROLE_EDIT', 'Edit Role', 'Update role details', '', 'edit', 123, 'ACTION', false),
((SELECT id FROM commondb.permissions WHERE code = 'MENU_ROLES'), 'ACT_ROLE_DELETE', 'Delete Role', 'Delete roles', '', 'trash', 124, 'ACTION', false),

-- Actions under MENU_PERMISSIONS
((SELECT id FROM commondb.permissions WHERE code = 'MENU_PERMISSIONS'), 'ACT_PERM_VIEW', 'View Permissions', 'View permissions list and sidebar trees', '', 'eye', 131, 'ACTION', false),
((SELECT id FROM commondb.permissions WHERE code = 'MENU_PERMISSIONS'), 'ACT_PERM_CREATE', 'Create Permission', 'Create new permission entries', '', 'plus', 132, 'ACTION', false),
((SELECT id FROM commondb.permissions WHERE code = 'MENU_PERMISSIONS'), 'ACT_PERM_EDIT', 'Edit Permission', 'Update permission details', '', 'edit', 133, 'ACTION', false),
((SELECT id FROM commondb.permissions WHERE code = 'MENU_PERMISSIONS'), 'ACT_PERM_DELETE', 'Delete Permission', 'Delete permission entries', '', 'trash', 134, 'ACTION', false),
((SELECT id FROM commondb.permissions WHERE code = 'MENU_PERMISSIONS'), 'ACT_PERM_ASSIGN', 'Assign Permissions', 'Assign permissions to roles or users', '', 'user-check', 135, 'ACTION', false),
((SELECT id FROM commondb.permissions WHERE code = 'MENU_PERMISSIONS'), 'ACT_PERM_REVOKE', 'Revoke Permissions', 'Revoke permissions from roles or users', '', 'user-x', 136, 'ACTION', false),

-- Actions under MENU_BRANCHES
((SELECT id FROM commondb.permissions WHERE code = 'MENU_BRANCHES'), 'ACT_BRANCH_VIEW', 'View Branches', 'View branch list and branch details', '', 'eye', 211, 'ACTION', false),
((SELECT id FROM commondb.permissions WHERE code = 'MENU_BRANCHES'), 'ACT_BRANCH_CREATE', 'Create Branch', 'Create new school branches', '', 'plus', 212, 'ACTION', false),
((SELECT id FROM commondb.permissions WHERE code = 'MENU_BRANCHES'), 'ACT_BRANCH_EDIT', 'Edit Branch', 'Update branch information', '', 'edit', 213, 'ACTION', false),
((SELECT id FROM commondb.permissions WHERE code = 'MENU_BRANCHES'), 'ACT_BRANCH_DELETE', 'Delete Branch', 'Delete school branches', '', 'trash', 214, 'ACTION', false),
((SELECT id FROM commondb.permissions WHERE code = 'MENU_BRANCHES'), 'ACT_BRANCH_ASSIGN', 'Assign Branch', 'Assign school branches to users', '', 'user-plus', 215, 'ACTION', false),

-- Actions under MENU_SYSTEM_CONFIG
((SELECT id FROM commondb.permissions WHERE code = 'MENU_SYSTEM_CONFIG'), 'ACT_SYSCONFIG_VIEW', 'View System Config', 'View system configuration parameters', '', 'eye', 311, 'ACTION', false),
((SELECT id FROM commondb.permissions WHERE code = 'MENU_SYSTEM_CONFIG'), 'ACT_SYSCONFIG_CREATE', 'Create System Config', 'Create system configuration entry', '', 'plus', 312, 'ACTION', false),
((SELECT id FROM commondb.permissions WHERE code = 'MENU_SYSTEM_CONFIG'), 'ACT_SYSCONFIG_EDIT', 'Edit System Config', 'Update system configuration parameters', '', 'edit', 313, 'ACTION', false);

COMMIT;

