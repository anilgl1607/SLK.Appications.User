using SLK.Dto;
using SLK.EfCore.Entities;

namespace SLK.DataAccess.MappingProfiles
{
    public interface IEntityMapper
    {
        UserDto ToDto(UserEntity userEntity);
        UserLoginDto ToDto(UserLoginEntity userLoginEntity);
        UserEntity ToEntity(UserDto userDto);
        UserLoginEntity ToEntity(UserLoginDto userLoginDto);

        RoleEntity ToEntity(RoleDto roleDto);
        RoleDto ToDto(RoleEntity roleEntity);
        RolePermissionsEntity ToEntity(RolePermissionsDto rolePermissionsDto);
        RolePermissionsDto ToDto(RolePermissionsEntity rolePermissionsEntity);
        IList<RolePermissionsEntity> ToEntityList(IList<RolePermissionsDto> list);
        IList<RolePermissionsDto> ToDtoList(IList<RolePermissionsEntity> list);

        PermissionsEntity ToEntity(PermissionsDto permissionsDto);
        PermissionsDto ToDto(PermissionsEntity permissionsEntity);
        IList<PermissionsEntity> ToEntityList(IList<PermissionsDto> list);
        IList<PermissionsDto> ToDtoList(IList<PermissionsEntity> list);

        BranchEntity ToEntity(BranchDto branchDto);
        BranchDto ToDto(BranchEntity branchEntity);
        BranchAssigningEntity ToEntity(AssigningDto assigningDto);
        AssigningDto ToDto(BranchAssigningEntity branchAssigningEntity);
        IList<BranchAssigningEntity> ToEntityList(IList<AssigningDto> list);
        IList<AssigningDto> ToDtoList(IList<BranchAssigningEntity> list);

        SystemConfigEntity ToEntity(SystemConfigDto dto);
        SystemConfigDto ToDto(SystemConfigEntity entity);

        LoginTokenEntity ToEntity(LoginTokenDto dto);
        LoginTokenDto ToDto(LoginTokenEntity entity);

        CategoryEntity ToEntity(CategoryDto dto);
        CategoryDto ToDto(CategoryEntity entity);

        CategoryItemEntity ToEntity(CategoryItemDto dto);
        CategoryItemDto ToDto(CategoryItemEntity entity);

        ItemGroupEntity ToEntity(ItemGroupDto dto);
        ItemGroupDto ToDto(ItemGroupEntity entity);

        ColumnConfigEntity ToEntity(ColumnsDto dto);
        ColumnsDto ToDto(ColumnConfigEntity entity);
    }
}
