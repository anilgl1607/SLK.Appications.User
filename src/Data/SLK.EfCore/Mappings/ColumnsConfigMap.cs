using Core.Data;
using Microsoft.EntityFrameworkCore;
using SLK.EfCore.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SLK.EfCore.Mappings
{
    public class ColumnsConfigMap:BaseConfiguration<ColumnConfigEntity>
    {
        public override void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<ColumnConfigEntity> builder)
        {
            base.Configure(builder);
            if (builder != null)
            {
                builder.ToTable("columnconfigs");
                builder.HasKey(x => x.Id);
                builder.Property(x => x.Id).HasColumnName("configid");
                builder.Property(x => x.Code).HasColumnName("code");
                builder.Property(x => x.ColumnsJson).HasColumnName("jsondata")
                    .HasColumnType("jsonb");
                builder.Property(x => x.Status).HasColumnName("status");
            }
        }
    }
}
