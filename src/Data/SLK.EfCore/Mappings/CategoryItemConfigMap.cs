using Core.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SLK.EfCore.Entities;

namespace SLK.EfCore.Mappings
{
    public class CategoryItemConfigMap : BaseConfiguration<CategoryItemEntity>
    {
        public override void Configure(EntityTypeBuilder<CategoryItemEntity> builder)
        {
            base.Configure(builder);
            if (builder != null)
            {
                builder.ToTable("categoryitems");
                builder.HasKey(x => x.Id);
                builder.Property(x => x.Id).HasColumnName("id");
                builder.Property(x => x.CategoryId).HasColumnName("categoryid");
                builder.Property(x => x.Name).HasColumnName("name");
                builder.Property(x => x.Description).HasColumnName("description");
                builder.Property(x => x.Status).HasColumnName("status");
            }
        }
    }
}
