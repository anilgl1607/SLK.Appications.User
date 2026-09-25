using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace SLK.Dto
{
    public class ColumnsDto
    {
        public long Id { get; set; }
        public string? Code { get; set; }
        public int Status { get; set; }
        public JsonDocument? ColumnJson { get; set; }
    }
}
