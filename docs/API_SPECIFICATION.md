# API Specification Document: School Management User & Security Service (`SLK.User.Api`)

## 1. Overview & Architecture

- **Service Name**: `SLK.Applications.User` (`SLK.User.Api`)
- **Framework**: .NET 10.0 Web API
- **Base Host**:
  - Ingress Host (Kubernetes): `http://api.school.local`
  - Direct Host (Local / Container): `http://localhost:5000` or `http://localhost:8080`
- **Versioning Strategy**: URL Path Segment (`/v1`)
- **Content-Type**: `application/json`

### Route Namespaces

| Domain                    | Route Prefix            | Primary Controller(s)                                                     |
| ------------------------- | ----------------------- | ------------------------------------------------------------------------- |
| **Authentication**        | `/eapi-auth/v1`         | `AuthController`                                                          |
| **Users**                 | `/eapi-user/v1`         | `UserReadController`, `UserWriteController`                               |
| **Roles**                 | `/eapi-role/v1`         | `RoleReadController`, `RoleWriteController`, `PermissionsWriteController` |
| **Permissions & Sidebar** | `/eapi-permissions/v1`  | `PermissionsReadController`                                               |
| **Branches**              | `/eapi-branch/v1`       | `BranchReadController`, `BranchWriteController`                           |
| **System Configuration**  | `/eapi-systemconfig/v1` | `SystemConfigController`                                                  |

---

## 2. Authentication & Authorization

- **Scheme**: Bearer JWT (`Authorization: Bearer <token>`)
- **Login Flow**:
  1. Call `POST /eapi-auth/v1/user/verify` with `loginUserId` and `password`.
  2. The server authenticates against hashed credentials and returns `{ "token": "<jwt-token>" }`.
  3. Include this token in the HTTP `Authorization` header for protected endpoints.
- **Refresh Flow**:
  1. Call `POST /eapi-auth/v1/refresh-token` with the expired token and refreshToken.

---

## 3. Standard Request/Response Conventions

- **Success Responses**:
  - `200 OK`: Resource retrieved or updated successfully.
  - `201 Created`: New resource successfully created.
  - `202 Accepted`: Update request accepted.
  - `204 NoContent`: Resource deleted successfully.
- **Error Responses**:
  - `400 BadRequest`: Validation failed, invalid parameters, or bad payload.
  - `401 Unauthorized`: Invalid credentials, locked account, or expired token.
  - `404 NotFound`: Requested resource does not exist.
  - `499 ClientClosedRequest`: Operation canceled by client.
  - `500 InternalServerError`: Unhandled server-side exception.

---

## 4. Detailed Endpoint Specifications

### 4.1. Authentication API (`/eapi-auth/v1`)

#### 4.1.1 Verify User / Login

- **Endpoint**: `POST /eapi-auth/v1/user/verify`
- **Description**: Authenticates user login credentials, verifies lock status, resolves assigned menu IDs, and issues a JWT token.
- **Request Body**: `AuthUserModel`
  ```json
  {
    "loginUserId": "admin@school.com",
    "password": "Password@123"
  }
  ```
- **Responses**:
  - `200 OK`: Returns JWT token.
    ```json
    {
      "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
    }
    ```
  - `400 BadRequest`: Missing login credentials.
  - `401 Unauthorized`: Invalid credentials or account is locked (`"Account is locked."`).
  - `404 NotFound`: User not found.
  - `500 InternalServerError`: Server error during verification.

#### 4.1.2 Unlock User Account

- **Endpoint**: `POST /eapi-auth/v1/user/unlock/{loginUserId}`
- **Description**: Unlocks an account that was locked due to excessive failed attempts.
- **URL Parameters**:
  - `loginUserId` (string, required): The login ID of the user to unlock.
- **Responses**:
  - `200 OK`: `"User successfully unlocked."`
  - `400 BadRequest`: Missing `loginUserId`.
  - `404 NotFound`: User not found.
  - `500 InternalServerError`: Failed to unlock.

#### 4.1.3 Refresh Token

- **Endpoint**: `POST /eapi-auth/v1/refresh-token`
- **Description**: Refreshes an expired or expiring JWT token using a valid refresh token.
- **Request Body**: `RefreshTokenModel`
  ```json
  {
    "token": "expired_jwt_token_string",
    "refreshToken": "refresh_token_string"
  }
  ```
- **Responses**:
  - `200 OK`: `{ "token": "new_jwt_token_string" }`
  - `400 BadRequest`: Missing token or refresh token.
  - `401 Unauthorized`: Invalid or expired refresh token.

#### 4.1.4 Forgot Password

- **Endpoint**: `POST /eapi-auth/v1/forgot-password`
- **Description**: Initiates password recovery.
- **Request Body**: `ForgotPasswordModel`
  ```json
  {
    "loginUserId": "user@school.com"
  }
  ```
- **Responses**:
  - `200 OK`: `"If the user exists, a password reset link has been sent."`
  - `400 BadRequest`: Missing `loginUserId`.

#### 4.1.5 Reset Password

- **Endpoint**: `POST /eapi-auth/v1/reset-password`
- **Description**: Resets the password using a recovery verification token.
- **Request Body**: `ResetPasswordModel`
  ```json
  {
    "token": "password_reset_token",
    "newPassword": "NewStrongPassword@2026"
  }
  ```
- **Responses**:
  - `200 OK`: `"Password reset successfully."`
  - `400 BadRequest`: Invalid or expired token / invalid request.

---

### 4.2. User Management API (`/eapi-user/v1`)

#### 4.2.1 Get All Users

- **Endpoint**: `GET /eapi-user/v1/user`
- **Description**: Retrieves a list of all active users.
- **Responses**:
  - `200 OK`: Array of `UserModel`

#### 4.2.2 Get User by ID

- **Endpoint**: `GET /eapi-user/v1/user/{id}`
- **Description**: Retrieves a single user by primary key ID.
- **URL Parameters**:
  - `id` (long, required): User ID.
- **Responses**:
  - `200 OK`: `UserModel`
  - `400 BadRequest`: Invalid ID (`id <= 0`).
  - `404 NotFound`: User not found.

#### 4.2.3 Search Users (Paginated & Filtered)

- **Endpoint**: `POST /eapi-user/v1/user/search`
- **Description**: Searches users using server-side pagination, sorting, and dynamic filters.
- **Request Body**: `FilterRequestModel`
  ```json
  {
    "pagination": {
      "pageIndex": 1,
      "pageSize": 10
    },
    "filters": [
      {
        "field": "FirstName",
        "operator": "Contains",
        "value": "John"
      }
    ],
    "sorts": [
      {
        "field": "Id",
        "direction": "Ascending"
      }
    ]
  }
  ```
- **Responses**:
  - `200 OK`: `PaginatedResultModel<SearchUserResultModel>`
  - `404 NotFound`: No users matched the filters.

#### 4.2.4 Create User

- **Endpoint**: `POST /eapi-user/v1/user`
- **Description**: Creates a new user record along with login credentials.
- **Request Body**: `UserModel`
  ```json
  {
    "firstName": "Alice",
    "lastName": "Smith",
    "email": "alice.smith@school.com",
    "dob": "1995-05-15T00:00:00Z",
    "roleId": 1,
    "contactNumber": "+1234567890",
    "address": "123 School Lane",
    "status": 1,
    "branchId": 1,
    "userLogin": {
      "loginUserId": "asmith",
      "roleId": 1,
      "hashedPassword": "PlainOrHashedPassword",
      "isLocked": false,
      "passwordExpiry": "2027-01-01T00:00:00Z"
    }
  }
  ```
- **Responses**:
  - `201 Created`: Created `UserModel`
  - `400 BadRequest`: Validation failure or duplicate email/login ID.

#### 4.2.5 Update User

- **Endpoint**: `PUT /eapi-user/v1/user/{id}`
- **Description**: Updates user profile information.
- **URL Parameters**:
  - `id` (long, required): User ID.
- **Request Body**: `UserModel`
- **Responses**:
  - `200 OK`: Updated `UserModel`
  - `400 BadRequest`: Invalid ID or validation failure.
  - `404 NotFound`: User not found.

#### 4.2.6 Delete User (Soft Delete)

- **Endpoint**: `DELETE /eapi-user/v1/user/{id}`
- **Description**: Marks the user as deleted.
- **URL Parameters**:
  - `id` (long, required): User ID.
- **Responses**:
  - `204 NoContent`: Successfully deleted.
  - `404 NotFound`: User not found.

#### 4.2.7 Change User Status

- **Endpoint**: `PUT /eapi-user/v1/user/{id}/change-status`
- **Description**: Activates or deactivates a user account.
- **URL Parameters**:
  - `id` (long, required): User ID.
- **Request Body**: `ChangeStatusModel`
  ```json
  {
    "status": 1
  }
  ```
- **Responses**:
  - `200 OK`: `"User status changed successfully"`
  - `400 BadRequest`: Invalid parameters.
  - `404 NotFound`: User not found.

#### 4.2.8 Change Password

- **Endpoint**: `PUT /eapi-user/v1/user/{id}/change-password`
- **Description**: Updates user's password directly.
- **URL Parameters**:
  - `id` (long, required): User ID.
- **Request Body**: `ChangePasswordModel`
  ```json
  {
    "newPassword": "UpdatedSecurePassword@2026"
  }
  ```
- **Responses**:
  - `200 OK`: `"User password changed successfully"`
  - `400 BadRequest`: Invalid password or empty request.
  - `404 NotFound`: User login record not found.

---

### 4.3. Role Management API (`/eapi-role/v1`)

#### 4.3.1 Get All Roles

- **Endpoint**: `GET /eapi-role/v1/role`
- **Description**: Retrieves all roles.
- **Responses**:
  - `200 OK`: Array of `RoleModel`

#### 4.3.2 Get Role by ID

- **Endpoint**: `GET /eapi-role/v1/role/{id}`
- **Description**: Retrieves a single role by ID.
- **URL Parameters**:
  - `id` (long, required): Role ID.
- **Responses**:
  - `200 OK`: `RoleModel`
  - `400 BadRequest`: Invalid role ID.
  - `404 NotFound`: Role not found.

#### 4.3.3 Search Roles

- **Endpoint**: `POST /eapi-role/v1/role/search`
- **Description**: Searches roles with pagination and filtering.
- **Request Body**: `FilterRequestModel`
- **Responses**:
  - `200 OK`: `PaginatedResultModel<SearchRoleResultModel>`
  - `404 NotFound`: No roles found.

#### 4.3.4 Create Role

- **Endpoint**: `POST /eapi-role/v1/role`
- **Description**: Creates a new user role.
- **Request Body**: `RoleModel`
  ```json
  {
    "code": "PRINCIPAL",
    "name": "School Principal",
    "description": "Full administrative access over school branch operations",
    "rank": 2.0
  }
  ```
- **Responses**:
  - `201 Created`: Created `RoleModel`
  - `400 BadRequest`: Invalid data or duplicate code.

#### 4.3.5 Update Role

- **Endpoint**: `PUT /eapi-role/v1/role/{id}`
- **Description**: Updates an existing role's details.
- **URL Parameters**:
  - `id` (long, required): Role ID.
- **Request Body**: `RoleModel`
- **Responses**:
  - `202 Accepted`: Updated `RoleModel`
  - `400 BadRequest`: ID mismatch or invalid data.
  - `404 NotFound`: Role not found.

#### 4.3.6 Delete Role

- **Endpoint**: `DELETE /eapi-role/v1/role/{id}`
- **Description**: Soft deletes a role.
- **URL Parameters**:
  - `id` (long, required): Role ID.
- **Responses**:
  - `204 NoContent`: Deleted successfully.
  - `404 NotFound`: Role not found.

---

### 4.4. Permissions & Sidebar Navigation API

#### 4.4.1 Get Assigned Permission IDs for Role

- **Endpoint**: `GET /eapi-permissions/v1/permissions/role/{roleId}` (Alias: `GET /eapi-permissions/v1/sidebar/role/{roleId}`)
- **Description**: Retrieves the list of active permission IDs assigned to the specified role.
- **URL Parameters**:
  - `roleId` (long, required): Role ID.
- **Responses**:
  - `200 OK`: Array of `long` (e.g. `[1, 2, 7, 8, 12]`)
  - `400 BadRequest`: Invalid `roleId`.

#### 4.4.2 Get Assigned Permission IDs for User

- **Endpoint**: `GET /eapi-permissions/v1/permissions/user/{userId}` (Alias: `GET /eapi-permissions/v1/sidebar/user/{userId}`)
- **Description**: Retrieves the list of active permission IDs assigned directly to the specified user.
- **URL Parameters**:
  - `userId` (long, required): User ID.
- **Responses**:
  - `200 OK`: Array of `long` (e.g. `[1, 2, 7, 8, 12]`)
  - `400 BadRequest`: Invalid `userId`.

#### 4.4.3 Get All Permissions

- **Endpoint**: `GET /eapi-permissions/v1/permissions`
- **Description**: Retrieves a flat list of all active permissions (`MODULE`, `MENU`, `SUBMENU`, `ACTION`).
- **Responses**:
  - `200 OK`: Array of `PermissionsModel`

#### 4.4.4 Get Permission by ID

- **Endpoint**: `GET /eapi-permissions/v1/permissions/{id}`
- **Description**: Retrieves a single permission entry by ID.
- **URL Parameters**:
  - `id` (long, required): Permission ID.
- **Responses**:
  - `200 OK`: `PermissionsModel`
  - `404 NotFound`: Permission not found.

#### 4.4.5 Create Permission Entry

- **Endpoint**: `POST /eapi-role/v1/permissions`
- **Description**: Creates a new permission row in `commondb.permissions`.
- **Request Body**: `PermissionsModel`
  ```json
  {
    "parentId": 1,
    "code": "MENU_STUDENTS",
    "name": "Students",
    "description": "Student roster and admission",
    "path": "/students",
    "icon": "graduation-cap",
    "order": 140,
    "permissionType": 1,
    "isDeleted": false
  }
  ```
- **Responses**:
  - `201 Created`: Created `PermissionsModel`
  - `400 BadRequest`: Invalid data or duplicate permission code.

#### 4.4.6 Update Permission Entry

- **Endpoint**: `PUT /eapi-role/v1/permissions/{id}`
- **Description**: Updates an existing permission row.
- **URL Parameters**:
  - `id` (long, required): Permission ID.
- **Request Body**: `PermissionsModel`
- **Responses**:
  - `202 Accepted`: Updated `PermissionsModel`
  - `400 BadRequest`: ID mismatch.
  - `404 NotFound`: Permission not found.

#### 4.4.7 Delete Permission Entry

- **Endpoint**: `DELETE /eapi-role/v1/permissions/{id}`
- **Description**: Soft deletes a permission.
- **URL Parameters**:
  - `id` (long, required): Permission ID.
- **Responses**:
  - `204 NoContent`: Successfully deleted.
  - `404 NotFound`: Permission not found.

#### 4.4.8 Assign Permissions

- **Endpoint**: `POST /eapi-role/v1/permissions/assign`
- **Description**: Assigns one or more permissions to a role or user.
- **Request Body**: `PermissionsAssignModel`
  ```json
  {
    "roleId": 1,
    "userId": 0,
    "permissions": [
      {
        "permissionId": 4,
        "permissionsName": "Users"
      },
      {
        "permissionId": 9,
        "permissionsName": "View Users"
      }
    ]
  }
  ```
- **Responses**:
  - `200 OK`: `true` on success.
  - `400 BadRequest`: Both `roleId` and `userId` are <= 0 or empty list.

#### 4.4.9 Revoke Permission

- **Endpoint**: `DELETE /eapi-role/v1/permissions/revoke`
- **Description**: Removes an assigned permission mapping from a role or user.
- **Request Body**: `RevokePermissionModel`
  ```json
  {
    "roleId": 1,
    "userId": 0,
    "permissionId": 9
  }
  ```
- **Responses**:
  - `200 OK`: `"Permission revoked successfully"`
  - `400 BadRequest`: Mapping not found or invalid request.

---

### 4.5. Branch Management API (`/eapi-branch/v1`)

#### 4.5.1 Get All Branches

- **Endpoint**: `GET /eapi-branch/v1/branch`
- **Description**: Retrieves all school branches.
- **Responses**:
  - `200 OK`: Array of `SearchBranchResultModel`

#### 4.5.2 Get Branch by ID

- **Endpoint**: `GET /eapi-branch/v1/branch/{id}`
- **Description**: Retrieves detailed branch information by branch ID.
- **URL Parameters**:
  - `id` (long, required): Branch ID.
- **Responses**:
  - `200 OK`: `BranchModel`
  - `400 BadRequest`: Invalid branch ID.
  - `404 NotFound`: Branch not found.

#### 4.5.3 Search Branches

- **Endpoint**: `POST /eapi-branch/v1/branch/search`
- **Description**: Searches branches with pagination and filters.
- **Request Body**: `FilterRequestModel`
- **Responses**:
  - `200 OK`: `PaginatedResultModel<SearchBranchResultModel>`
  - `404 NotFound`: No branches found matching filters.

#### 4.5.4 Get Branches by User ID

- **Endpoint**: `GET /eapi-branch/v1/branch/user/{userId}`
- **Description**: Retrieves all branches mapped/assigned to a user.
- **URL Parameters**:
  - `userId` (long, required): User ID.
- **Responses**:
  - `200 OK`: Array of `SearchBranchResultModel`
  - `400 BadRequest`: Invalid user ID.

#### 4.5.5 Create Branch

- **Endpoint**: `POST /eapi-branch/v1/branch`
- **Description**: Creates a new school branch.
- **Request Body**: `BranchModel`
  ```json
  {
    "code": "BR-MAIN",
    "name": "Main Campus",
    "address": "100 Education Blvd, Central City",
    "email": "maincampus@school.com",
    "contactNumber": "+1-800-555-0199",
    "isParent": true,
    "branchHead": "Dr. Eleanor Vance",
    "headEmail": "e.vance@school.com",
    "headContactNumber": "+1-800-555-0198"
  }
  ```
- **Responses**:
  - `201 Created`: Created `BranchModel`
  - `400 BadRequest`: Model validation error.

#### 4.5.6 Update Branch

- **Endpoint**: `PUT /eapi-branch/v1/branch/{id}`
- **Description**: Updates branch details.
- **URL Parameters**:
  - `id` (long, required): Branch ID.
- **Request Body**: `BranchModel`
- **Responses**:
  - `200 OK`: Updated `BranchModel`
  - `400 BadRequest`: Invalid ID or validation error.
  - `404 NotFound`: Branch not found.

#### 4.5.7 Delete Branch (Soft Delete)

- **Endpoint**: `DELETE /eapi-branch/v1/branch/{id}`
- **Description**: Marks branch as deleted.
- **URL Parameters**:
  - `id` (long, required): Branch ID.
- **Responses**:
  - `204 NoContent`: Branch deleted.
  - `404 NotFound`: Branch not found.

#### 4.5.8 Assign Branch to User

- **Endpoint**: `POST /eapi-branch/v1/branch/assign/{userId}`
- **Description**: Assigns a collection of branches to a user.
- **URL Parameters**:
  - `userId` (long, required): User ID.
- **Request Body**: `BranchAssignInfo`
  ```json
  {
    "userId": 1,
    "branches": [
      {
        "branchId": 1,
        "assignedOn": "2026-09-04T00:00:00Z"
      }
    ]
  }
  ```
- **Responses**:
  - `201 Created`: `BranchAssignInfo`
  - `400 BadRequest`: Invalid `userId` or empty branches.
  - `404 NotFound`: User not found.

---

### 4.6. System Configuration API (`/eapi-systemconfig/v1`)

#### 4.6.1 Get Active System Configuration

- **Endpoint**: `GET /eapi-systemconfig/v1/systemconfig`
- **Description**: Retrieves the active system configuration settings (timeout, attempt thresholds, password rules, prefixes).
- **Responses**:
  - `200 OK`: `SystemConfigModel`
  - `404 NotFound`: System configuration has not yet been initialized.

#### 4.6.2 Get System Configuration by ID

- **Endpoint**: `GET /eapi-systemconfig/v1/systemconfig/{id}`
- **Description**: Retrieves a specific system configuration record by ID.
- **URL Parameters**:
  - `id` (long, required): Configuration record ID.
- **Responses**:
  - `200 OK`: `SystemConfigModel`
  - `400 BadRequest`: Invalid ID.
  - `404 NotFound`: Configuration not found.

#### 4.6.3 Create System Configuration

- **Endpoint**: `POST /eapi-systemconfig/v1/systemconfig`
- **Description**: Adds an initial or new system configuration record.
- **Request Body**: `SystemConfigModel`
  ```json
  {
    "idleLogoutMin": 30,
    "maxLoginAttempts": 5,
    "passwordLength": 8,
    "prefix1": "SCH",
    "prefix2": "ADM",
    "prefix3": "STU",
    "prefix4": "EMP"
  }
  ```
- **Responses**:
  - `201 Created`: Created `SystemConfigModel`
  - `400 BadRequest`: Validation failed.

#### 4.6.4 Update System Configuration

- **Endpoint**: `PUT /eapi-systemconfig/v1/systemconfig/{id}`
- **Description**: Updates system configuration settings.
- **URL Parameters**:
  - `id` (long, required): Configuration record ID.
- **Request Body**: `SystemConfigModel`
- **Responses**:
  - `202 Accepted`: Updated `SystemConfigModel`
  - `400 BadRequest`: ID mismatch or invalid data.
  - `404 NotFound`: Configuration record not found.

---

## 5. Schema Reference

### `PermissionTypes` (Enum)

| Integer Value | Name      | Description                       |
| ------------- | --------- | --------------------------------- |
| `0`           | `Module`  | Root category navigation          |
| `1`           | `Menu`    | Sidebar navigable page item       |
| `2`           | `Submenu` | Nested sub-page under menu        |
| `3`           | `Action`  | Granular endpoint / button action |

### `SidebarMenuModel`

```json
{
  "id": 1,
  "parentId": 0,
  "code": "MOD_USER_ACCESS",
  "name": "User & Access Management",
  "path": "",
  "icon": "users-cog",
  "order": 100,
  "permissionType": 0,
  "children": [
    {
      "id": 4,
      "parentId": 1,
      "code": "MENU_USERS",
      "name": "Users",
      "path": "",
      "icon": "user",
      "order": 110,
      "permissionType": 1,
      "children": []
    }
  ]
}
```

### `PaginatedResultModel<T>`

```json
{
  "items": [
    /* List of T */
  ],
  "totalRecords": 100,
  "pageIndex": 1,
  "pageSize": 10,
  "totalPages": 10,
  "hasPreviousPage": false,
  "hasNextPage": true
}
```
