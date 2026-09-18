using System;
using System.Collections.Generic;

namespace SLK.Dto
{
    public class UserBranchAssignmentOverviewDto
    {
        public int TotalAssigned { get; set; }
        public int TotalUnassigned { get; set; }
        public IList<UserBranchAssignmentItemDto> AssignedUsers { get; set; } = new List<UserBranchAssignmentItemDto>();
        public IList<UserBranchAssignmentItemDto> UnassignedUsers { get; set; } = new List<UserBranchAssignmentItemDto>();
    }

    public class UserBranchAssignmentItemDto
    {
        public long Id { get; set; }
        public string? LoginUserName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? ContactNumber { get; set; }
        public long RoleId { get; set; }
        public string? Role { get; set; }
        public int Status { get; set; }
        public bool IsBranchAssigned { get; set; }
        public IList<BranchSummaryDto> AssignedBranches { get; set; } = new List<BranchSummaryDto>();
    }

    public class BranchSummaryDto
    {
        public long BranchId { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
    }
}

