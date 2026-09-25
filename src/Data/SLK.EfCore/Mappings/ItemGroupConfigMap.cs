using Core.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SLK.EfCore.Entities;

namespace SLK.EfCore.Mappings
{
    public class ItemGroupConfigMap : BaseConfiguration<ItemGroupEntity>
    {
        public override void Configure(EntityTypeBuilder<ItemGroupEntity> builder)
        {
            base.Configure(builder);
            if (builder != null)
            {
                builder.ToTable("itemsgroup");
                builder.HasKey(x => x.Id);
                builder.Property(x => x.Id).HasColumnName("id");
                builder.Property(x => x.MainCategoryId).HasColumnName("maincategoryid");
                builder.Property(x => x.MainCategoryItemId).HasColumnName("maincategoryitemid");
                builder.Property(x => x.ChildCategoryId).HasColumnName("childcategoryid");
                builder.Property(x => x.ChildCategoryItemId).HasColumnName("childcategoryitemid");
                builder.Property(x => x.Status).HasColumnName("status");
            }
        }
    }
}
