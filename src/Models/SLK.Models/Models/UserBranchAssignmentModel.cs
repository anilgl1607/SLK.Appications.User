using System;
using System.Collections.Generic;

namespace SLK.Models
{
    public class UserBranchAssignmentOverviewModel
    {
        public int TotalAssigned { get; set; }
        public int TotalUnassigned { get; set; }
        public IList<UserBranchAssignmentItemModel> AssignedUsers { get; set; } = new List<UserBranchAssignmentItemModel>();
        public IList<UserBranchAssignmentItemModel> UnassignedUsers { get; set; } = new List<UserBranchAssignmentItemModel>();
    }

    public class UserBranchAssignmentItemModel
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
        public IList<BranchSummaryModel> AssignedBranches { get; set; } = new List<BranchSummaryModel>();
    }

    public class BranchSummaryModel
    {
        public long BranchId { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
    }
}

