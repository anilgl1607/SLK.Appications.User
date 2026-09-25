using Core.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace SLK.Models
{
    public class ColumnsModel:CommonErrorModel
    {
        public long Id { get; set; }
        public string? Code { get; set; }
        public int Status { get; set; }
        public JsonDocument? ColumnJson { get; set; }
    }
}
