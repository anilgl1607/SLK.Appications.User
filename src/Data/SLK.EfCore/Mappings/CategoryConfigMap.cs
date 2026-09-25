using Core.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SLK.EfCore.Entities;

namespace SLK.EfCore.Mappings
{
    public class CategoryConfigMap : BaseConfiguration<CategoryEntity>
    {
        public override void Configure(EntityTypeBuilder<CategoryEntity> builder)
        {
            base.Configure(builder);
            if (builder != null)
            {
                builder.ToTable("category");
                builder.HasKey(x => x.Id);
                builder.Property(x => x.Id).HasColumnName("categoryid");
                builder.Property(x => x.Name).HasColumnName("name");
                builder.Property(x => x.Description).HasColumnName("description");
                builder.Property(x => x.Status).HasColumnName("status");
            }
        }
    }
}
