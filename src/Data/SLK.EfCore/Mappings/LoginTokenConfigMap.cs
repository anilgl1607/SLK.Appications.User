using Core.Data;
using Core.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SLK.EfCore.Entities;

namespace SLK.EfCore.Mappings
{
    public class LoginTokenConfigMap : BaseConfiguration<LoginTokenEntity>
    {
        public override void Configure(EntityTypeBuilder<LoginTokenEntity> builder)
        {
            base.Configure(builder);
            if (builder != null)
            {
                builder.ToTable("logintokens").HasKey(x => x.Id);
                builder.Property(x => x.Id).HasColumnName("tokenid");
                builder.Property(x => x.UserId).HasColumnName("userid");
                builder.Property(x => x.Token).HasColumnName("tokenhash");
                builder.Property(x => x.RefreshToken).HasColumnName("refreshtoken");
                builder.Property(x => x.RefreshTokenExpiry).HasColumnName("refreshtokenexpiry").HasColumnType(DbConstants.TimeStamp_Without_Time_Zone);
                builder.Property(x => x.IpAddress).HasColumnName("loginipaddress");
                builder.Property(x => x.LoginDate).HasColumnName("loggedinat").HasColumnType(DbConstants.TimeStamp_Without_Time_Zone);
                builder.Property(x => x.LogoutDate).HasColumnName("loggedoutat").HasColumnType(DbConstants.TimeStamp_Without_Time_Zone);
            }
        }
    }
}