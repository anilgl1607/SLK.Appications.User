using Core.Data;
using Core.Data.Entity;
using Core.Data.Interfaces;
using Core.Security.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SLK.DataAccess.Contracts;
using SLK.DataAccess.MappingProfiles;
using SLK.Dto;
using SLK.EfCore;
using SLK.EfCore.Entities;

namespace SLK.DataAccess.Providers
{
    public class BranchCommandRepository : CommonContext<UserContext>, IBranchCommandRepository
    {
        private readonly IEntityMapper _entityMapper;
        private readonly HttpContext _httpContext;

        public BranchCommandRepository(
            IConnectionStringProvider connectionStringProvider,
            ILoggerFactory loggerFactory,
            IHttpContextAccessor contextAccessor,
            IEntityMapper entityMapper) : base(connectionStringProvider, loggerFactory, "UserWriteOnly")
        {
            _entityMapper = entityMapper;
            _httpContext = contextAccessor.HttpContext ?? throw new ArgumentNullException(nameof(contextAccessor.HttpContext));

        }

        protected override UserContext GetContext(string connectionString, ILoggerFactory loggerFactory)
        {
            return new UserContext(connectionString, loggerFactory);
        }

        public async Task<BranchDto> AddBranchAsync(BranchDto branchDto, CancellationToken cancellationToken)
        {
            BranchDto result = null!;
            await UseWriterContextAsync(async (ctx) =>
            {
                var trimmedName = branchDto.Name?.Trim() ?? string.Empty;
                var trimmedCode = branchDto.Code?.Trim() ?? string.Empty;

                var conflictingBranches = await ctx.Branches.AsNoTracking()
                    .Where(b => b.Status == 0 &&
                        ((!string.IsNullOrEmpty(trimmedCode) && b.Code != null && b.Code.ToLower() == trimmedCode.ToLower()) ||
                         (!string.IsNullOrEmpty(trimmedName) && b.Name != null && b.Name.ToLower() == trimmedName.ToLower())))
                    .ToListAsync(cancellationToken);

                if (!string.IsNullOrEmpty(trimmedCode) &&
                    conflictingBranches.Any(b => !string.IsNullOrEmpty(b.Code) && string.Equals(b.Code.Trim(), trimmedCode, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new InvalidOperationException("Already branch exists with same code");
                }

                if (!string.IsNullOrEmpty(trimmedName) &&
                    conflictingBranches.Any(b => !string.IsNullOrEmpty(b.Name) && string.Equals(b.Name.Trim(), trimmedName, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new InvalidOperationException("Already branch exists with same name");
                }

                var branchEntity = _entityMapper.ToEntity(branchDto);

                await DbUtility.ApplyAuditInfo(branchEntity, true, _httpContext);

                await ctx.Branches.AddAsync(branchEntity, cancellationToken);
                await ctx.SaveChangesAsync(cancellationToken);

                result = _entityMapper.ToDto(branchEntity);

            }, true);
            return result;
        }

        public async Task<BranchDto> UpdateBranchAsync(BranchDto branchDto, CancellationToken cancellationToken)
        {
            BranchDto result = null!;
            await UseWriterContextAsync(async (ctx) =>
            {
                var existingBranch = await ctx.Branches.FirstOrDefaultAsync(b => b.Id == branchDto.Id, cancellationToken);
                if (existingBranch == null)
                {
                    throw new KeyNotFoundException($"Branch with ID {branchDto.Id} not found or is deleted.");
                }

                var trimmedName = branchDto.Name?.Trim() ?? string.Empty;
                var trimmedCode = branchDto.Code?.Trim() ?? string.Empty;

                var conflictingBranches = await ctx.Branches.AsNoTracking()
                    .Where(b => b.Status == 0 && b.Id != branchDto.Id &&
                        ((!string.IsNullOrEmpty(trimmedCode) && b.Code != null && b.Code.ToLower() == trimmedCode.ToLower()) ||
                         (!string.IsNullOrEmpty(trimmedName) && b.Name != null && b.Name.ToLower() == trimmedName.ToLower())))
                    .ToListAsync(cancellationToken);

                if (!string.IsNullOrEmpty(trimmedCode) &&
                    conflictingBranches.Any(b => !string.IsNullOrEmpty(b.Code) && string.Equals(b.Code.Trim(), trimmedCode, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new InvalidOperationException("Already branch exists with same code");
                }

                if (!string.IsNullOrEmpty(trimmedName) &&
                    conflictingBranches.Any(b => !string.IsNullOrEmpty(b.Name) && string.Equals(b.Name.Trim(), trimmedName, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new InvalidOperationException("Already branch exists with same name");
                }

                await DbUtility.ApplyAuditInfo(existingBranch, false, _httpContext);

                existingBranch.Code = branchDto.Code;
                existingBranch.Name = branchDto.Name;
                existingBranch.Address = branchDto.Address;
                existingBranch.Email = branchDto.Email;
                existingBranch.ContactNumber = branchDto.BranchContactNumber;
                existingBranch.IsParent = branchDto.IsParent;
                existingBranch.BranchHead = branchDto.BranchHeadName;
                existingBranch.HeadEmail = branchDto.HeadEmail;
                existingBranch.HeadContactNumber = branchDto.HeadContactNumber;
                existingBranch.UpdatedOn = DateTime.Now;
                existingBranch.Status = branchDto.Status;

                ctx.Branches.Update(existingBranch);
                await ctx.SaveChangesAsync(cancellationToken);

                result = _entityMapper.ToDto(existingBranch);
            }, true);
            return result;
        }

        public async Task<bool> ChangeBranchStatusAsync(long branchId, int? status, CancellationToken cancellationToken)
        {
            bool result = false;
            await UseWriterContextAsync(async (ctx) =>
            {
                var branchEntity = await ctx.Branches.FirstOrDefaultAsync(b => b.Id == branchId, cancellationToken);
                if (branchEntity != null)
                {
                    branchEntity.Status = status.HasValue ? status.Value : (branchEntity.Status == 0 ? 1 : 0);
                    branchEntity.UpdatedOn = DateTime.Now;
                    await DbUtility.ApplyAuditInfo(branchEntity, false, _httpContext);
                    ctx.Branches.Update(branchEntity);
                    await ctx.SaveChangesAsync(cancellationToken);
                    result = true;
                }
                else { throw new KeyNotFoundException($"Branch not found with Id: {branchId}"); }
            }, true);
            return result;
        }

        public async Task<BranchAssignDto> AssignBranch(long userId, BranchAssignDto assignDto, CancellationToken cancellationToken)
        {
            await UseWriterContextAsync(async (ctx) =>
            {
                var userLogin = await ctx.UserLogins.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == userId || u.Id == userId, cancellationToken);
                if (userLogin == null)
                {
                    throw new KeyNotFoundException($"User not found with ID: {userId}");
                }

                if (assignDto.Branches == null || !assignDto.Branches.Any())
                {
                    return;
                }

                var distinctBranches = assignDto.Branches
                    .GroupBy(b => b.BranchId)
                    .Select(g => g.Last())
                    .ToList();

                var branchIds = distinctBranches.Select(b => b.BranchId).ToList();
                var existingBranches = await ctx.Branches.AsNoTracking()
                    .Where(b => branchIds.Contains(b.Id) && b.Status == 0)
                    .Select(b => b.Id)
                    .ToListAsync(cancellationToken);

                foreach (var branchId in branchIds)
                {
                    if (!existingBranches.Contains(branchId))
                    {
                        throw new KeyNotFoundException($"Branch not found with Branch Id: {branchId}");
                    }
                }

                var existingAssignments = await ctx.BranchAssignings
                    .Where(b => b.UserId == userLogin.Id)
                    .ToListAsync(cancellationToken);

                // Unassign / remove any branches not present in the incoming request
                var toRemove = existingAssignments.Where(ea => !branchIds.Contains(ea.BranchId)).ToList();
                if (toRemove.Count > 0)
                {
                    ctx.BranchAssignings.RemoveRange(toRemove);
                }

                var resultEntities = new List<BranchAssigningEntity>();

                foreach (var branchItem in distinctBranches)
                {
                    var existing = existingAssignments.FirstOrDefault(b => b.BranchId == branchItem.BranchId);
                    if (existing != null)
                    {
                        existing.AssignedOn = branchItem.AssignedOn == default ? DateTime.Now : branchItem.AssignedOn;
                        existing.UpdatedOn = DateTime.Now;
                        resultEntities.Add(existing);
                    }
                    else
                    {
                        var newEntity = new BranchAssigningEntity
                        {
                            UserId = userLogin.Id,
                            BranchId = branchItem.BranchId,
                            AssignedOn = branchItem.AssignedOn == default ? DateTime.Now : branchItem.AssignedOn,
                            CreatedOn = DateTime.Now,
                            UpdatedOn = DateTime.Now
                        };
                        await DbUtility.ApplyAuditInfo(newEntity, true, _httpContext);
                        await ctx.BranchAssignings.AddAsync(newEntity, cancellationToken);
                        resultEntities.Add(newEntity);
                    }
                }

                await ctx.SaveChangesAsync(cancellationToken);

                assignDto.Branches = resultEntities.Select(e => new AssigningDto
                {
                    AssignmentId = e.Id,
                    BranchId = e.BranchId,
                    AssignedOn = e.AssignedOn
                }).ToList();

            }, true);

            assignDto.UserId = userId;
            return assignDto;
        }

    }
}
