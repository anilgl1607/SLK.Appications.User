using Riok.Mapperly.Abstractions;
using SLK.Dto;
using SLK.EfCore.Entities;
using System.Collections.Generic;

namespace SLK.DataAccess.MappingProfiles
{
    [Mapper]
    public partial class EntityMapper : IEntityMapper
    {
        [MapperIgnoreTarget(nameof(UserDto.RoleId))]
        [MapperIgnoreTarget(nameof(UserDto.RoleName))]
        [MapperIgnoreTarget(nameof(UserDto.Status))]
        [MapperIgnoreTarget(nameof(UserDto.PasswordHash))]
        [MapperIgnoreTarget(nameof(UserDto.PasswordExpiry))]
        [MapperIgnoreSource(nameof(UserEntity.CreatedBy))]
        [MapperIgnoreSource(nameof(UserEntity.CreatedOn))]
        [MapperIgnoreSource(nameof(UserEntity.UpdatedBy))]
        [MapperIgnoreSource(nameof(UserEntity.UpdatedOn))]
        public partial UserDto ToDto(UserEntity userEntity);

        [MapperIgnoreSource(nameof(UserDto.RoleId))]
        [MapperIgnoreSource(nameof(UserDto.RoleName))]
        [MapperIgnoreSource(nameof(UserDto.Status))]
        [MapperIgnoreSource(nameof(UserDto.PasswordHash))]
        [MapperIgnoreSource(nameof(UserDto.PasswordExpiry))]
        [MapperIgnoreTarget(nameof(UserEntity.CreatedBy))]
        [MapperIgnoreTarget(nameof(UserEntity.CreatedOn))]
        [MapperIgnoreTarget(nameof(UserEntity.UpdatedBy))]
        [MapperIgnoreTarget(nameof(UserEntity.UpdatedOn))]
        public partial UserEntity ToEntity(UserDto userDto);

        [MapProperty(nameof(UserLoginEntity.UserLoginName), nameof(UserLoginDto.UserLoginName))]
        [MapperIgnoreSource(nameof(UserLoginEntity.CreatedBy))]
        [MapperIgnoreSource(nameof(UserLoginEntity.CreatedOn))]
        [MapperIgnoreSource(nameof(UserLoginEntity.UpdatedBy))]
        [MapperIgnoreSource(nameof(UserLoginEntity.UpdatedOn))]
        [MapperIgnoreSource(nameof(UserLoginEntity.FailedLoginAttempts))]
        [MapperIgnoreTarget(nameof(UserLoginDto.Email))]
        [MapperIgnoreTarget(nameof(UserLoginDto.RoleName))]
        public partial UserLoginDto ToDto(UserLoginEntity userLoginEntity);

        [MapProperty(nameof(UserLoginDto.UserLoginName), nameof(UserLoginEntity.UserLoginName))]
        [MapperIgnoreTarget(nameof(UserLoginEntity.CreatedBy))]
        [MapperIgnoreTarget(nameof(UserLoginEntity.CreatedOn))]
        [MapperIgnoreTarget(nameof(UserLoginEntity.UpdatedBy))]
        [MapperIgnoreTarget(nameof(UserLoginEntity.UpdatedOn))]
        [MapperIgnoreTarget(nameof(UserLoginEntity.FailedLoginAttempts))]
        [MapperIgnoreSource(nameof(UserLoginDto.Email))]
        [MapperIgnoreSource(nameof(UserLoginDto.RoleName))]
        public partial UserLoginEntity ToEntity(UserLoginDto userLoginDto);

        [MapperIgnoreTarget(nameof(RoleEntity.CreatedBy))]
        [MapperIgnoreTarget(nameof(RoleEntity.CreatedOn))]
        [MapperIgnoreTarget(nameof(RoleEntity.UpdatedBy))]
        [MapperIgnoreTarget(nameof(RoleEntity.UpdatedOn))]
        public partial RoleEntity ToEntity(RoleDto roleDto);

        [MapperIgnoreSource(nameof(RoleEntity.CreatedBy))]
        [MapperIgnoreSource(nameof(RoleEntity.CreatedOn))]
        [MapperIgnoreSource(nameof(RoleEntity.UpdatedBy))]
        [MapperIgnoreSource(nameof(RoleEntity.UpdatedOn))]
        public partial RoleDto ToDto(RoleEntity roleEntity);

        [MapperIgnoreTarget(nameof(RolePermissionsEntity.Id))]
        [MapperIgnoreTarget(nameof(RolePermissionsEntity.CreatedBy))]
        [MapperIgnoreTarget(nameof(RolePermissionsEntity.CreatedOn))]
        [MapperIgnoreTarget(nameof(RolePermissionsEntity.UpdatedBy))]
        [MapperIgnoreTarget(nameof(RolePermissionsEntity.UpdatedOn))]
        [MapperIgnoreTarget(nameof(RolePermissionsEntity.RoleId))]
        [MapperIgnoreTarget(nameof(RolePermissionsEntity.UserId))]
        public partial RolePermissionsEntity ToEntity(RolePermissionsDto rolePermissionsDto);

        [MapperIgnoreSource(nameof(RolePermissionsEntity.Id))]
        [MapperIgnoreSource(nameof(RolePermissionsEntity.CreatedBy))]
        [MapperIgnoreSource(nameof(RolePermissionsEntity.CreatedOn))]
        [MapperIgnoreSource(nameof(RolePermissionsEntity.UpdatedBy))]
        [MapperIgnoreSource(nameof(RolePermissionsEntity.UpdatedOn))]
        [MapperIgnoreSource(nameof(RolePermissionsEntity.RoleId))]
        [MapperIgnoreSource(nameof(RolePermissionsEntity.UserId))]
        public partial RolePermissionsDto ToDto(RolePermissionsEntity rolePermissionsEntity);

        public partial IList<RolePermissionsEntity> ToEntityList(IList<RolePermissionsDto> list);
        public partial IList<RolePermissionsDto> ToDtoList(IList<RolePermissionsEntity> list);

        [MapperIgnoreTarget(nameof(PermissionsEntity.CreatedBy))]
        [MapperIgnoreTarget(nameof(PermissionsEntity.CreatedOn))]
        [MapperIgnoreTarget(nameof(PermissionsEntity.UpdatedBy))]
        [MapperIgnoreTarget(nameof(PermissionsEntity.UpdatedOn))]
        public partial PermissionsEntity ToEntity(PermissionsDto permissionsDto);

        [MapperIgnoreSource(nameof(PermissionsEntity.CreatedBy))]
        [MapperIgnoreSource(nameof(PermissionsEntity.CreatedOn))]
        [MapperIgnoreSource(nameof(PermissionsEntity.UpdatedBy))]
        [MapperIgnoreSource(nameof(PermissionsEntity.UpdatedOn))]
        public partial PermissionsDto ToDto(PermissionsEntity permissionsEntity);

        public partial IList<PermissionsEntity> ToEntityList(IList<PermissionsDto> list);
        public partial IList<PermissionsDto> ToDtoList(IList<PermissionsEntity> list);

        [MapProperty(nameof(BranchDto.BranchContactNumber), nameof(BranchEntity.ContactNumber))]
        [MapProperty(nameof(BranchDto.BranchHeadName), nameof(BranchEntity.BranchHead))]
        [MapperIgnoreTarget(nameof(BranchEntity.CreatedBy))]
        [MapperIgnoreTarget(nameof(BranchEntity.CreatedOn))]
        [MapperIgnoreTarget(nameof(BranchEntity.UpdatedBy))]
        [MapperIgnoreTarget(nameof(BranchEntity.UpdatedOn))]
        public partial BranchEntity ToEntity(BranchDto branchDto);

        [MapProperty(nameof(BranchEntity.ContactNumber), nameof(BranchDto.BranchContactNumber))]
        [MapProperty(nameof(BranchEntity.BranchHead), nameof(BranchDto.BranchHeadName))]
        [MapperIgnoreSource(nameof(BranchEntity.CreatedBy))]
        [MapperIgnoreSource(nameof(BranchEntity.CreatedOn))]
        [MapperIgnoreSource(nameof(BranchEntity.UpdatedBy))]
        [MapperIgnoreSource(nameof(BranchEntity.UpdatedOn))]
        public partial BranchDto ToDto(BranchEntity branchEntity);

        [MapProperty(nameof(AssigningDto.AssignmentId), nameof(BranchAssigningEntity.Id))]
        [MapperIgnoreTarget(nameof(BranchAssigningEntity.CreatedBy))]
        [MapperIgnoreTarget(nameof(BranchAssigningEntity.CreatedOn))]
        [MapperIgnoreTarget(nameof(BranchAssigningEntity.UpdatedBy))]
        [MapperIgnoreTarget(nameof(BranchAssigningEntity.UpdatedOn))]
        [MapperIgnoreTarget(nameof(BranchAssigningEntity.UserId))]
        public partial BranchAssigningEntity ToEntity(AssigningDto assigningDto);

        [MapProperty(nameof(BranchAssigningEntity.Id), nameof(AssigningDto.AssignmentId))]
        [MapperIgnoreSource(nameof(BranchAssigningEntity.CreatedBy))]
        [MapperIgnoreSource(nameof(BranchAssigningEntity.CreatedOn))]
        [MapperIgnoreSource(nameof(BranchAssigningEntity.UpdatedBy))]
        [MapperIgnoreSource(nameof(BranchAssigningEntity.UpdatedOn))]
        [MapperIgnoreSource(nameof(BranchAssigningEntity.UserId))]
        public partial AssigningDto ToDto(BranchAssigningEntity branchAssigningEntity);

        public partial IList<BranchAssigningEntity> ToEntityList(IList<AssigningDto> list);
        public partial IList<AssigningDto> ToDtoList(IList<BranchAssigningEntity> list);

        [MapperIgnoreTarget(nameof(SystemConfigEntity.CreatedBy))]
        [MapperIgnoreTarget(nameof(SystemConfigEntity.CreatedOn))]
        [MapperIgnoreTarget(nameof(SystemConfigEntity.UpdatedBy))]
        [MapperIgnoreTarget(nameof(SystemConfigEntity.UpdatedOn))]
        public partial SystemConfigEntity ToEntity(SystemConfigDto dto);

        [MapperIgnoreSource(nameof(SystemConfigEntity.CreatedBy))]
        [MapperIgnoreSource(nameof(SystemConfigEntity.CreatedOn))]
        [MapperIgnoreSource(nameof(SystemConfigEntity.UpdatedBy))]
        [MapperIgnoreSource(nameof(SystemConfigEntity.UpdatedOn))]
        public partial SystemConfigDto ToDto(SystemConfigEntity entity);

        [MapperIgnoreTarget(nameof(LoginTokenEntity.CreatedBy))]
        [MapperIgnoreTarget(nameof(LoginTokenEntity.CreatedOn))]
        [MapperIgnoreTarget(nameof(LoginTokenEntity.UpdatedBy))]
        [MapperIgnoreTarget(nameof(LoginTokenEntity.UpdatedOn))]
        public partial LoginTokenEntity ToEntity(LoginTokenDto dto);

        [MapperIgnoreSource(nameof(LoginTokenEntity.CreatedBy))]
        [MapperIgnoreSource(nameof(LoginTokenEntity.CreatedOn))]
        [MapperIgnoreSource(nameof(LoginTokenEntity.UpdatedBy))]
        [MapperIgnoreSource(nameof(LoginTokenEntity.UpdatedOn))]
        public partial LoginTokenDto ToDto(LoginTokenEntity entity);

        [MapperIgnoreTarget(nameof(CategoryEntity.CreatedBy))]
        [MapperIgnoreTarget(nameof(CategoryEntity.CreatedOn))]
        [MapperIgnoreTarget(nameof(CategoryEntity.UpdatedBy))]
        [MapperIgnoreTarget(nameof(CategoryEntity.UpdatedOn))]
        public partial CategoryEntity ToEntity(CategoryDto dto);

        [MapperIgnoreSource(nameof(CategoryEntity.CreatedBy))]
        [MapperIgnoreSource(nameof(CategoryEntity.CreatedOn))]
        [MapperIgnoreSource(nameof(CategoryEntity.UpdatedBy))]
        [MapperIgnoreSource(nameof(CategoryEntity.UpdatedOn))]
        public partial CategoryDto ToDto(CategoryEntity entity);

        [MapperIgnoreTarget(nameof(CategoryItemEntity.CreatedBy))]
        [MapperIgnoreTarget(nameof(CategoryItemEntity.CreatedOn))]
        [MapperIgnoreTarget(nameof(CategoryItemEntity.UpdatedBy))]
        [MapperIgnoreTarget(nameof(CategoryItemEntity.UpdatedOn))]
        public partial CategoryItemEntity ToEntity(CategoryItemDto dto);

        [MapperIgnoreSource(nameof(CategoryItemEntity.CreatedBy))]
        [MapperIgnoreSource(nameof(CategoryItemEntity.CreatedOn))]
        [MapperIgnoreSource(nameof(CategoryItemEntity.UpdatedBy))]
        [MapperIgnoreSource(nameof(CategoryItemEntity.UpdatedOn))]
        public partial CategoryItemDto ToDto(CategoryItemEntity entity);

        [MapperIgnoreTarget(nameof(ItemGroupEntity.CreatedBy))]
        [MapperIgnoreTarget(nameof(ItemGroupEntity.CreatedOn))]
        [MapperIgnoreTarget(nameof(ItemGroupEntity.UpdatedBy))]
        [MapperIgnoreTarget(nameof(ItemGroupEntity.UpdatedOn))]
        public partial ItemGroupEntity ToEntity(ItemGroupDto dto);

        [MapperIgnoreSource(nameof(ItemGroupEntity.CreatedBy))]
        [MapperIgnoreSource(nameof(ItemGroupEntity.CreatedOn))]
        [MapperIgnoreSource(nameof(ItemGroupEntity.UpdatedBy))]
        [MapperIgnoreSource(nameof(ItemGroupEntity.UpdatedOn))]
        public partial ItemGroupDto ToDto(ItemGroupEntity entity);

        [MapperIgnoreTarget(nameof(ColumnConfigEntity.CreatedBy))]
        [MapperIgnoreTarget(nameof(ColumnConfigEntity.CreatedOn))]
        [MapperIgnoreTarget(nameof(ColumnConfigEntity.UpdatedBy))]
        [MapperIgnoreTarget(nameof(ColumnConfigEntity.UpdatedOn))]
        [MapProperty(nameof(ColumnsDto.ColumnJson), nameof(ColumnConfigEntity.ColumnsJson))]
        public partial ColumnConfigEntity ToEntity(ColumnsDto dto);

        [MapperIgnoreSource(nameof(ColumnConfigEntity.CreatedBy))]
        [MapperIgnoreSource(nameof(ColumnConfigEntity.CreatedOn))]
        [MapperIgnoreSource(nameof(ColumnConfigEntity.UpdatedBy))]
        [MapperIgnoreSource(nameof(ColumnConfigEntity.UpdatedOn))]
        [MapProperty(nameof(ColumnConfigEntity.ColumnsJson), nameof(ColumnsDto.ColumnJson))]
        public partial ColumnsDto ToDto(ColumnConfigEntity entity);

        private static string? MapIpToString(System.Net.IPAddress? ip) => ip?.ToString();
        private static System.Net.IPAddress? MapStringToIp(string? ip) => System.Net.IPAddress.TryParse(ip, out var parsed) ? parsed : null;
    }
}
