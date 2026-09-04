using Core.Data;
using Core.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SLK.EfCore.Entities;

namespace SLK.EfCore.Mappings
{
    public class UserConfigMap : BaseConfiguration<UserEntity>
    {
        public override void Configure(EntityTypeBuilder<UserEntity> builder)
        {
            base.Configure(builder);
            if (builder != null)
            {
                builder.ToTable("users");
                builder.HasKey(x=>x.Id);
                builder.Property(x=>x.Id).HasColumnName("id");
                builder.Property(x=>x.Address).HasColumnName("address");
                builder.Property(x=>x.BranchId).HasColumnName("branchid");
                builder.Property(x=>x.ContactNumber).HasColumnName("contactnumber");
                builder.Property(x=>x.Email).HasColumnName("email");
                builder.Property(x => x.RoleId).HasColumnName("roleid");
                builder.Property(x=>x.LastName).HasColumnName("lastname");
                builder.Property(x=>x.FirstName).HasColumnName("firstname");
                builder.Property(x=>x.Status).HasColumnName("status");
                builder.Property(x => x.Dob).HasColumnName("dob").HasColumnType(DbConstants.TimeStamp_Without_Time_Zone);
                builder.Property(x => x.IsDeleted).HasColumnName("isdeleted");
            }
        }
    }
}