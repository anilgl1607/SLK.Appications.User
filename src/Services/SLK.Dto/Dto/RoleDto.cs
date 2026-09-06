namespace SLK.Dto
{
    public class RoleDto
    {
        public long Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Rank { get; set; }
        public int Status { get; set; }
    }

    public class SearchRoleResultDto
    {
        public long Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Rank { get; set; }
        public int Status { get; set; }
    }
}

