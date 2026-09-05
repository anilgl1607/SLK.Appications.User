using Core.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SLK.EfCore.Entities;

namespace SLK.EfCore.Mappings
{
    public class BranchConfigMap : BaseConfiguration<BranchEntity>
    {
        public override void Configure(EntityTypeBuilder<BranchEntity> builder)
        {
            base.Configure(builder);
            if (builder!=null)
            {
                builder.ToTable("branches");
                builder.HasKey(x => x.Id);
                builder.Property(x => x.Id).HasColumnName("id");
                builder.Property(x=>x.Name).HasColumnName("name");
                builder.Property(x=>x.Code).HasColumnName("code");
                builder.Property(x=>x.Address).HasColumnName("address");
                builder.Property(x => x.Email).HasColumnName("branchemail");
                builder.Property(x => x.ContactNumber).HasColumnName("branchnumber");
                builder.Property(x => x.IsDeleted).HasColumnName("isdeleted");
                builder.Property(x => x.IsParent).HasColumnName("isparent");
                builder.Property(x=>x.ParentBranchId).HasColumnName("parentbranchid");
                builder.Property(x => x.BranchHead).HasColumnName("branchhead");
                builder.Property(x => x.HeadEmail).HasColumnName("contactemail");
                builder.Property(x => x.HeadContactNumber).HasColumnName("contactnumber");
            }
        }
    }
}
