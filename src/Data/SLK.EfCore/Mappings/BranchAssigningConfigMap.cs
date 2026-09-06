using Core.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SLK.EfCore.Entities;

namespace SLK.EfCore.Mappings
{
    public class BranchAssigningConfigMap: BaseConfiguration<BranchAssigningEntity>
    {
        public override void Configure(EntityTypeBuilder<BranchAssigningEntity> builder)
        {
            base.Configure(builder);
            if (builder!=null)
            {
                builder.ToTable("branchassignments");
                builder.HasKey(x => x.Id);
                builder.Property(x => x.Id).HasColumnName("assignmentid");
                builder.Property(x => x.BranchId).HasColumnName("branchid");
                builder.Property(x => x.UserId).HasColumnName("userid");
                builder.Property(x=>x.AssignedOn).HasColumnName("assignedat");
            }
        }
    }
}
