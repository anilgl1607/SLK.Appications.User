using System.Collections.Generic;
using SLK.Dto;
using SLK.Models;

namespace SLK.Dto.Interfaces
{
    public interface IDtoMappers
    {
        UserModel ToModel(UserDto userDto);
        UserDto ToDto(UserModel userModel);

        SearchUserResultModel ToModel(SearchUserResultDto dto);
        SearchUserResultDto ToDto(SearchUserResultModel model);

        RoleModel ToModel(RoleDto roleDto);
        RoleDto ToDto(RoleModel roleModel);
        RolePermissionsModel ToModel(RolePermissionsDto rolePermissionsDto);
        RolePermissionsDto ToDto(RolePermissionsModel rolePermissionsModel);
        IList<RolePermissionsModel> ToModelList(IList<RolePermissionsDto> list);
        IList<RolePermissionsDto> ToDtoList(IList<RolePermissionsModel> list);

        PermissionsAssignModel ToModel(PermissionAssignDto permissionAssignDto);
        PermissionAssignDto ToDto(PermissionsAssignModel permissionsAssignModel);

        PermissionsModel ToModel(PermissionsDto permissionsDto);
        PermissionsDto ToDto(PermissionsModel permissionsModel);
        IList<PermissionsModel> ToModelList(IList<PermissionsDto> list);
        IList<PermissionsDto> ToDtoList(IList<PermissionsModel> list);

        BranchModel ToModel(BranchDto branchDto);
        BranchDto ToDto(BranchModel branchModel);
        BranchAssignInfo ToModel(BranchAssignDto branchAssignDto);
        BranchAssignDto ToDto(BranchAssignInfo branchAssignInfo);
        IList<BranchAssignInfo> ToModelList(IList<BranchAssignDto> list);
        IList<BranchAssignDto> ToDtoList(IList<BranchAssignInfo> list);

        SearchBranchResultModel ToModel(SearchBranchResultDto dto);
        SearchBranchResultDto ToDto(SearchBranchResultModel model);

        SearchRoleResultModel ToModel(SearchRoleResultDto dto);
        SearchRoleResultDto ToDto(SearchRoleResultModel model);

        SidebarMenuModel ToModel(SidebarMenuDto dto);
        SidebarMenuDto ToDto(SidebarMenuModel model);
        IList<SidebarMenuModel> ToModelList(IList<SidebarMenuDto> list);
        IList<SidebarMenuDto> ToDtoList(IList<SidebarMenuModel> list);

        SystemConfigModel ToModel(SystemConfigDto dto);
        SystemConfigDto ToDto(SystemConfigModel model);

        CategoryModel ToModel(CategoryDto dto);
        CategoryDto ToDto(CategoryModel model);

        CategoryItemModel ToModel(CategoryItemDto dto);
        CategoryItemDto ToDto(CategoryItemModel model);

        ItemGroupModel ToModel(ItemGroupDto dto);
        ItemGroupDto ToDto(ItemGroupModel model);



        UserBranchAssignmentOverviewModel ToModel(UserBranchAssignmentOverviewDto dto);
        UserBranchAssignmentOverviewDto ToDto(UserBranchAssignmentOverviewModel model);

        UserBranchAssignmentItemModel ToModel(UserBranchAssignmentItemDto dto);
        UserBranchAssignmentItemDto ToDto(UserBranchAssignmentItemModel model);

        BranchSummaryModel ToModel(BranchSummaryDto dto);
        BranchSummaryDto ToDto(BranchSummaryModel model);

        SearchBranchUserResultModel ToModel(SearchBranchUserResultDto dto);
        SearchBranchUserResultDto ToDto(SearchBranchUserResultModel model);

        ColumnsModel ToModel(ColumnsDto dto);
        ColumnsDto ToDto(ColumnsModel model);
    }
}
