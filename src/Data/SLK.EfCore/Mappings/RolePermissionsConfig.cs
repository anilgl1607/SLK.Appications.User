using Core.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SLK.EfCore.Entities;

namespace SLK.EfCore.Mappings
{
    public class RolePermissionsConfig : BaseConfiguration<RolePermissionsEntity>
    {
        public override void Configure(EntityTypeBuilder<RolePermissionsEntity> builder)
        {
            base.Configure(builder);
            if (builder != null)
            {
                builder.ToTable("rolepermissions");
                builder.HasKey(x => x.Id);
                builder.Property(x => x.Id).HasColumnName("rolepermissionsid");
                builder.Property(x => x.RoleId).HasColumnName("roleid");
                builder.Property(x => x.UserId).HasColumnName("userid");
                builder.Property(x => x.PermissionId).HasColumnName("permissionid");
            }
        }
    }
}