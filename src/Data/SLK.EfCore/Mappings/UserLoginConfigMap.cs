using Core.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SLK.EfCore.Entities;

namespace SLK.EfCore.Mappings
{
    public class UserLoginConfigMap : BaseConfiguration<UserLoginEntity>
    {
        public override void Configure(EntityTypeBuilder<UserLoginEntity> builder)
        {
            base.Configure(builder);
            if (builder != null)
            {
                builder.ToTable("userlogins");
                builder.HasKey(x => x.Id);
                builder.Property(x => x.Id).HasColumnName("userloginid");
                builder.Property(x => x.UserId).HasColumnName("userid");
                builder.Property(x => x.UserLoginName).HasColumnName("loginusername");
                builder.Property(x => x.RoleId).HasColumnName("roleid");
                builder.Property(x => x.PasswordHash).HasColumnName("passwordhash");
                builder.Property(x => x.IsLocked).HasColumnName("islocked");
                builder.Property(x => x.Status).HasColumnName("status");
                builder.Property(x => x.PasswordExpiry).HasColumnName("passwordexpiresat");
                builder.Property(x => x.FailedLoginAttempts).HasColumnName("failedloginattempts");
            }
        }
    }
}

