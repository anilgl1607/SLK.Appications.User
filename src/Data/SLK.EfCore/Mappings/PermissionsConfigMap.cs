using Core.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SLK.EfCore.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SLK.EfCore.Mappings
{
    public class PermissionsConfigMap : BaseConfiguration<PermissionsEntity>
    {
        public override void Configure(EntityTypeBuilder<PermissionsEntity> builder)
        {
            base.Configure(builder);
            if (builder != null)
            {
                builder.ToTable("permissions");
                builder.HasKey(x => x.Id);

                builder.Property(x => x.ParentId).HasColumnName("parentid");
                builder.Property(x => x.Code).HasColumnName("code");
                builder.Property(x => x.Name).HasColumnName("name");
                builder.Property(x => x.Description).HasColumnName("description");
                builder.Property(x => x.Path).HasColumnName("path");
                builder.Property(x => x.Icon).HasColumnName("icon");
                builder.Property(x => x.Order).HasColumnName("sortorder");
                builder.Property(x => x.PermissionType)
                    .HasColumnName("type")
                    .HasConversion(
                        v => v.ToString().ToUpper(),
                        v => (PermissionTypes)Enum.Parse(typeof(PermissionTypes), v, true)
                    );
                builder.Property(x => x.IsDeleted).HasColumnName("isdeleted");
                builder.Property(x => x.CreatedOn).HasColumnName("createdat");
                builder.Property(x => x.UpdatedOn).HasColumnName("updatedat");
                builder.Ignore(x => x.CreatedBy);
                builder.Ignore(x => x.UpdatedBy);
            }
        }
    }
}
