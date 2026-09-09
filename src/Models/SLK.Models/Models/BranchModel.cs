using System;
using System.Collections.Generic;
using Core.Data.Models;

namespace SLK.Models
{
    public class BranchModel : CommonErrorModel
    {
        public long Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? ContactNumber { get; set; }
        public bool IsParent { get; set; }
        public long ParentBranchId { get; set; }
        public string? BranchHead { get; set; } // Note: keeping spelling as per entity
        public string? HeadEmail { get; set; }
        public int Status { get; set; }
        public string? HeadContactNumber { get; set; }
    }

    public class BranchAssignInfo : CommonErrorModel
    {
        public long UserId { get; set; }
        public IList<AssigningModel> Branches { get; set; }

        public BranchAssignInfo()
        {
            Branches = new List<AssigningModel>();
        }
    }

    public class AssigningModel
    {
        public long AssignmentId { get; set; }
        public long BranchId { get; set; }
        public DateTime AssignedOn { get; set; }
    }

    public class SearchBranchResultModel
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

