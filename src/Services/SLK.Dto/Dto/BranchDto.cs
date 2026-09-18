using Core.Data.Models;

namespace SLK.Dto
{
    public class BranchDto
    {
        public long Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? BranchContactNumber { get; set; }
        public bool IsParent { get; set; }
        public long ParentBranchId { get; set; }
        public string? BranchHeadName { get; set; }
        public string? HeadEmail { get; set; }
        public string? HeadContactNumber { get; set; }
        public int Status { get; set; }
    }

    public class BranchAssignDto : CommonErrorModel
    {
        public long UserId { get; set; }
        public IList<AssigningDto> Branches { get; set; }

        public BranchAssignDto()
        {
            Branches = new List<AssigningDto>();
        }
    }

    public class AssigningDto
    {
        public long AssignmentId { get; set; }
        public long BranchId { get; set; }
        public DateTime AssignedOn { get; set; }
    }

    public class SearchBranchResultDto
    {
        public long Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? BranchContactNumber { get; set; }
        public string? BranchHeadName { get; set; }
        public bool IsParent { get; set; }
        public string? PraentBranchName { get; set; }
        public int Status { get; set; }
    }
}

