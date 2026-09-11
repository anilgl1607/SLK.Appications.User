using Riok.Mapperly.Abstractions;
using SLK.Dto;
using SLK.Dto.Interfaces;
using SLK.Models;

namespace SLK.Dto.Implementation
{
    [Mapper]
    public partial class DtoMappers : IDtoMappers
    {
        [MapperIgnoreTarget(nameof(UserModel.ErrorMessage))]
        [MapperIgnoreTarget(nameof(UserModel.ErrorCode))]
        [MapperIgnoreSource(nameof(UserDto.Status))]
        [MapperIgnoreSource(nameof(UserDto.PasswordExpiry))]
        public partial UserModel ToModel(UserDto userDto);

        [MapperIgnoreSource(nameof(UserModel.ErrorMessage))]
        [MapperIgnoreSource(nameof(UserModel.ErrorCode))]
        [MapperIgnoreTarget(nameof(UserDto.Status))]
        [MapperIgnoreTarget(nameof(UserDto.PasswordExpiry))]
        public partial UserDto ToDto(UserModel userModel);

        public partial SearchUserResultModel ToModel(SearchUserResultDto dto);

        public partial SearchUserResultDto ToDto(SearchUserResultModel model);

        [MapperIgnoreTarget(nameof(RoleModel.ErrorMessage))]
        [MapperIgnoreTarget(nameof(RoleModel.ErrorCode))]
        [MapperIgnoreTarget(nameof(RoleModel.IsDeleted))]
        [MapperIgnoreSource(nameof(RoleDto.Status))]
        public partial RoleModel ToModel(RoleDto roleDto);

        [MapperIgnoreSource(nameof(RoleModel.ErrorMessage))]
        [MapperIgnoreSource(nameof(RoleModel.ErrorCode))]
        [MapperIgnoreSource(nameof(RoleModel.IsDeleted))]
        [MapperIgnoreTarget(nameof(RoleDto.Status))]
        public partial RoleDto ToDto(RoleModel roleModel);

        [MapperIgnoreTarget(nameof(RolePermissionsModel.PermissionsName))]
        public partial RolePermissionsModel ToModel(RolePermissionsDto rolePermissionsDto);

        [MapperIgnoreSource(nameof(RolePermissionsModel.PermissionsName))]
        public partial RolePermissionsDto ToDto(RolePermissionsModel rolePermissionsModel);

        public partial IList<RolePermissionsModel> ToModelList(IList<RolePermissionsDto> list);
        public partial IList<RolePermissionsDto> ToDtoList(IList<RolePermissionsModel> list);

        [MapperIgnoreTarget(nameof(PermissionsAssignModel.ErrorMessage))]
        [MapperIgnoreTarget(nameof(PermissionsAssignModel.ErrorCode))]
        public partial PermissionsAssignModel ToModel(PermissionAssignDto permissionAssignDto);

        [MapperIgnoreSource(nameof(PermissionsAssignModel.ErrorMessage))]
        [MapperIgnoreSource(nameof(PermissionsAssignModel.ErrorCode))]
        public partial PermissionAssignDto ToDto(PermissionsAssignModel permissionsAssignModel);

        [MapperIgnoreTarget(nameof(PermissionsModel.ErrorMessage))]
        [MapperIgnoreTarget(nameof(PermissionsModel.ErrorCode))]
        public partial PermissionsModel ToModel(PermissionsDto permissionsDto);

        [MapperIgnoreSource(nameof(PermissionsModel.ErrorMessage))]
        [MapperIgnoreSource(nameof(PermissionsModel.ErrorCode))]
        public partial PermissionsDto ToDto(PermissionsModel permissionsModel);

        public partial IList<PermissionsModel> ToModelList(IList<PermissionsDto> list);
        public partial IList<PermissionsDto> ToDtoList(IList<PermissionsModel> list);

        [MapProperty(nameof(BranchDto.BranchContactNumber), nameof(BranchModel.ContactNumber))]
        [MapProperty(nameof(BranchDto.BranchHeadName), nameof(BranchModel.BranchHead))]
        [MapperIgnoreTarget(nameof(BranchModel.ErrorMessage))]
        [MapperIgnoreTarget(nameof(BranchModel.ErrorCode))]
        public partial BranchModel ToModel(BranchDto branchDto);

        [MapProperty(nameof(BranchModel.ContactNumber), nameof(BranchDto.BranchContactNumber))]
        [MapProperty(nameof(BranchModel.BranchHead), nameof(BranchDto.BranchHeadName))]
        [MapperIgnoreSource(nameof(BranchModel.ErrorMessage))]
        [MapperIgnoreSource(nameof(BranchModel.ErrorCode))]
        public partial BranchDto ToDto(BranchModel branchModel);

        public partial BranchAssignInfo ToModel(BranchAssignDto branchAssignDto);
        public partial BranchAssignDto ToDto(BranchAssignInfo branchAssignInfo);
        public partial IList<BranchAssignInfo> ToModelList(IList<BranchAssignDto> list);
        public partial IList<BranchAssignDto> ToDtoList(IList<BranchAssignInfo> list);

        public partial SearchBranchResultModel ToModel(SearchBranchResultDto dto);
        public partial SearchBranchResultDto ToDto(SearchBranchResultModel model);

        public partial SearchRoleResultModel ToModel(SearchRoleResultDto dto);
        public partial SearchRoleResultDto ToDto(SearchRoleResultModel model);

        public partial SidebarMenuModel ToModel(SidebarMenuDto dto);
        public partial SidebarMenuDto ToDto(SidebarMenuModel model);
        public partial IList<SidebarMenuModel> ToModelList(IList<SidebarMenuDto> list);
        public partial IList<SidebarMenuDto> ToDtoList(IList<SidebarMenuModel> list);

        [MapperIgnoreTarget(nameof(SystemConfigModel.ErrorMessage))]
        [MapperIgnoreTarget(nameof(SystemConfigModel.ErrorCode))]
        public partial SystemConfigModel ToModel(SystemConfigDto dto);

        [MapperIgnoreSource(nameof(SystemConfigModel.ErrorMessage))]
        [MapperIgnoreSource(nameof(SystemConfigModel.ErrorCode))]
        public partial SystemConfigDto ToDto(SystemConfigModel model);

        [MapperIgnoreTarget(nameof(LoginTokenModel.ErrorMessage))]
        [MapperIgnoreTarget(nameof(LoginTokenModel.ErrorCode))]
        public partial LoginTokenModel ToModel(LoginTokenDto dto);

        [MapperIgnoreSource(nameof(LoginTokenModel.ErrorMessage))]
        [MapperIgnoreSource(nameof(LoginTokenModel.ErrorCode))]
        public partial LoginTokenDto ToDto(LoginTokenModel model);

        public partial UserBranchAssignmentOverviewModel ToModel(UserBranchAssignmentOverviewDto dto);
        public partial UserBranchAssignmentOverviewDto ToDto(UserBranchAssignmentOverviewModel model);

        public partial UserBranchAssignmentItemModel ToModel(UserBranchAssignmentItemDto dto);
        public partial UserBranchAssignmentItemDto ToDto(UserBranchAssignmentItemModel model);

        public partial BranchSummaryModel ToModel(BranchSummaryDto dto);
        public partial BranchSummaryDto ToDto(BranchSummaryModel model);

        public partial SearchBranchUserResultModel ToModel(SearchBranchUserResultDto dto);
        public partial SearchBranchUserResultDto ToDto(SearchBranchUserResultModel model);
    }
}
