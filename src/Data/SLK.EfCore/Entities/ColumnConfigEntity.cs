using Core.Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace SLK.EfCore.Entities
{
    public class ColumnConfigEntity : BaseEntity
    {
        public string? Code { get; set; }
        public JsonDocument? ColumnsJson { get; set; }
        public int Status { get; set; }
    }
}
