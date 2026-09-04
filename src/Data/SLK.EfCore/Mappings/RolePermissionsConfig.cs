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
                builder.Property(x => x.Id).HasColumnName("id");
                builder.Property(x => x.RoleId).HasColumnName("roleid");
                builder.Property(x => x.UserId).HasColumnName("userid");
                builder.Property(x => x.PermissionId).HasColumnName("permissionid");
                builder.Property(x => x.CreatedOn).HasColumnName("createdat");
                builder.Property(x => x.UpdatedOn).HasColumnName("updatedat");
                builder.Ignore(x => x.CreatedBy);
                builder.Ignore(x => x.UpdatedBy);
            }
        }
    }
}