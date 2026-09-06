using Core.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SLK.EfCore.Entities;

namespace SLK.EfCore.Mappings
{
    public class SystemConfigMap : BaseConfiguration<SystemConfigEntity>
    {
        public override void Configure(EntityTypeBuilder<SystemConfigEntity> builder)
        {
            base.Configure(builder);
            if (builder != null)
            {
                builder.ToTable("systemconfig");
                builder.HasKey(x=>x.Id);
                builder.Property(x=>x.Id).HasColumnName("configid");
                builder.Property(x=>x.IdleLogoutMin).HasColumnName("idlelogoutmin");
                builder.Property(x=>x.MaxFailedLoginAttempts).HasColumnName("maxfailedloginattempts");
                builder.Property(x=>x.PasswordLength).HasColumnName("passwordlength");
                builder.Property(x=>x.Prefix1).HasColumnName("prefix1");
                builder.Property(x=>x.Prefix2).HasColumnName("prefix2");
                builder.Property(x=>x.Prefix3).HasColumnName("prefix3");
                builder.Property(x=>x.Prefix4).HasColumnName("prefix4");
            }
        }
    }
}