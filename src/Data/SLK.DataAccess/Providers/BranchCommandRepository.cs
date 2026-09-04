using Core.Data;
using Core.Data.Interfaces;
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

        public BranchCommandRepository(
            IConnectionStringProvider connectionStringProvider,
            ILoggerFactory loggerFactory,
            IEntityMapper entityMapper) : base(connectionStringProvider, loggerFactory, "UserWriteOnly")
        {
            _entityMapper = entityMapper;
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
                var branchEntity = _entityMapper.ToEntity(branchDto);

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
                var existingBranch = await ctx.Branches.FirstOrDefaultAsync(b => b.Id == branchDto.Id && !b.IsDeleted, cancellationToken);
                if (existingBranch != null)
                {
                    existingBranch.Code = branchDto.Code;
                    existingBranch.Name = branchDto.Name;
                    existingBranch.Address = branchDto.Address;
                    existingBranch.Email = branchDto.Email;
                    existingBranch.ContactNumber = branchDto.ContactNumber;
                    existingBranch.IsParent = branchDto.IsParent;
                    existingBranch.BranchHead = branchDto.BranchHead;
                    existingBranch.HeadEmail = branchDto.HeadEmail;
                    existingBranch.HeadContactNumber = branchDto.HeadContactNumber;

                    ctx.Branches.Update(existingBranch);
                    await ctx.SaveChangesAsync(cancellationToken);

                    result = _entityMapper.ToDto(existingBranch);
                }
                else
                {
                    throw new KeyNotFoundException($"Branch with ID {branchDto.Id} not found or is deleted.");
                }
            }, true);
            return result;
        }

        public async Task<bool> DeleteBranchAsync(long branchId, CancellationToken cancellationToken)
        {
            bool result = false;
            await UseWriterContextAsync(async (ctx) =>
            {
                var branchEntity = await ctx.Branches.FirstOrDefaultAsync(b => b.Id == branchId && !b.IsDeleted, cancellationToken);
                if (branchEntity != null)
                {
                    branchEntity.IsDeleted = true;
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
                var entities = _entityMapper.ToEntityList(assignDto.Branches);

                var userLogin = await ctx.UserLogins.FirstOrDefaultAsync(u => u.UserId == userId || u.Id == userId, cancellationToken);
                if (userLogin == null)
                {
                    throw new KeyNotFoundException($"User not found with ID: {userId}");
                }

                foreach (var entity in entities)
                {
                    var branchEntity = await ctx.Branches.SingleOrDefaultAsync(b => b.Id == entity.BranchId, cancellationToken);
                    if (branchEntity == null)
                    {
                        throw new KeyNotFoundException($"Branch not found with Branch Id: {entity.BranchId}");
                    }
                    entity.Id = 0;
                    entity.UserId = userLogin.Id;
                    if (entity.AssignedOn == default)
                    {
                        entity.AssignedOn = DateTime.Now;
                    }
                }
                await ctx.BranchAssignings.AddRangeAsync(entities, cancellationToken);
                await ctx.SaveChangesAsync(cancellationToken);

                assignDto.Branches = _entityMapper.ToDtoList(entities);

            }, true);

            assignDto.UserId = userId;
            return assignDto;
        }
    }
}
