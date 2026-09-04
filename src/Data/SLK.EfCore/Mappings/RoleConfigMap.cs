using Core.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SLK.EfCore.Entities;

namespace SLK.EfCore.Mappings
{
    public class RoleConfigMap : BaseConfiguration<RoleEntity>
    {
        public override void Configure(EntityTypeBuilder<RoleEntity> builder)
        {
            base.Configure(builder);
            if (builder != null)
            {
                builder.ToTable("roles").HasKey(x=>x.Id);
                builder.Property(x=>x.Id).HasColumnName("id");
                builder.Property(x=>x.Code).HasColumnName("code");
                builder.Property(x=>x.Name).HasColumnName("name");
                builder.Property(x=>x.Description).HasColumnName("description");
                builder.Property(x=>x.Rank).HasColumnName("rank");
                builder.Property(x=>x.IsDeleted).HasColumnName("isdeleted");
            }
        }
    }
}