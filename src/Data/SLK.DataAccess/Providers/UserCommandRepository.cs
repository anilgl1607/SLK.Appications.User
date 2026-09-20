using Core.Data;
using Core.Data.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SLK.DataAccess.MappingProfiles;
using SLK.DataAccess.Repositories.Contracts;
using SLK.Dto;
using SLK.EfCore;
using SLK.EfCore.Entities;

namespace SLK.DataAccess.Repositories.Providers
{
    public class UserCommandRepository : CommonContext<UserContext>, IUserCommandRepository
    {
        private readonly IEntityMapper _entityMapper;
        private readonly HttpContext _httpContext;

        public UserCommandRepository(
            IConnectionStringProvider connectionStringProvider,
            ILoggerFactory loggerFactory,
            IHttpContextAccessor httpContextAccessor,
            IEntityMapper entityMapper) : base(connectionStringProvider, loggerFactory, "UserWriteOnly")
        {
            _entityMapper = entityMapper;
            _httpContext = httpContextAccessor.HttpContext!;
        }

        protected override UserContext GetContext(string connectionString, ILoggerFactory loggerFactory)
        {
            return new UserContext(connectionString, loggerFactory);
        }

        public async Task<UserDto> AddUserAsync(UserDto userDto, CancellationToken cancellationToken = default)
        {
            await UseWriterContextAsync(async ctx =>
            {
                var trimmedEmail = userDto.Email?.Trim() ?? string.Empty;
                var trimmedContactNumber = userDto.ContactNumber?.Trim() ?? string.Empty;
                var trimmedUsername = userDto.LoginUserName?.Trim() ?? string.Empty;

                if (!string.IsNullOrEmpty(trimmedEmail) &&
                    await ctx.Users.AsNoTracking().AnyAsync(u => u.Email != null && u.Email.ToLower() == trimmedEmail.ToLower(), cancellationToken))
                {
                    throw new InvalidOperationException("Already user exists with same email");
                }

                if (!string.IsNullOrEmpty(trimmedContactNumber) &&
                    await ctx.Users.AsNoTracking().AnyAsync(u => u.ContactNumber != null && u.ContactNumber == trimmedContactNumber, cancellationToken))
                {
                    throw new InvalidOperationException("Already user exists with same contact number");
                }

                if (!string.IsNullOrEmpty(trimmedUsername) &&
                    await ctx.UserLogins.AsNoTracking().AnyAsync(ul => ul.UserLoginName != null && ul.UserLoginName.ToLower() == trimmedUsername.ToLower(), cancellationToken))
                {
                    throw new InvalidOperationException("Already user exists with same username");
                }

                var userEntity = _entityMapper.ToEntity(userDto);

                await DbUtility.ApplyAuditInfo(userEntity, isNew: true, _httpContext);

                await ctx.Users.AddAsync(userEntity, cancellationToken);
                await ctx.SaveChangesAsync(cancellationToken);

                var userLoginDto = new UserLoginDto
                {
                    UserId=userEntity.Id,
                    RoleId = userDto.RoleId,
                    Status=0, // Set status to active
                    UserLoginName = userDto.LoginUserName,
                    PasswordHash = userDto.PasswordHash,
                    PasswordExpiry = userDto.PasswordExpiry
                };

                // Save child login entry if present
                var userLoginEntity = _entityMapper.ToEntity(userLoginDto!);

                if (HasUserLogin(userLoginDto))
                {
                    await ctx.UserLogins.AddAsync(userLoginEntity, cancellationToken);
                    await ctx.SaveChangesAsync(cancellationToken);
                }

                userDto = _entityMapper.ToDto(userEntity);
                userDto.RoleId = userLoginEntity.RoleId;
                userDto.LoginUserName = userLoginEntity.UserLoginName;

            }, true);

            return userDto;
        }

        public async Task<UserDto> UpdateUserAsync(UserDto userDto, CancellationToken cancellationToken = default)
        {
            UserDto? updatedUserDto = null;

            await UseWriterContextAsync(async ctx =>
            {
                var userEntity = await ctx.Users
                    .FirstOrDefaultAsync(x => x.Id == userDto.Id, cancellationToken);

                if (userEntity == null)
                {
                    throw new KeyNotFoundException($"User with id {userDto.Id} was not found.");
                }

                var trimmedEmail = userDto.Email?.Trim() ?? string.Empty;
                var trimmedContactNumber = userDto.ContactNumber?.Trim() ?? string.Empty;
                var trimmedUsername = userDto.LoginUserName?.Trim() ?? string.Empty;

                if (!string.IsNullOrEmpty(trimmedEmail) &&
                    await ctx.Users.AsNoTracking().AnyAsync(u => u.Id != userDto.Id && u.Email != null && u.Email.ToLower() == trimmedEmail.ToLower(), cancellationToken))
                {
                    throw new InvalidOperationException("Already user exists with same email");
                }

                if (!string.IsNullOrEmpty(trimmedContactNumber) &&
                    await ctx.Users.AsNoTracking().AnyAsync(u => u.Id != userDto.Id && u.ContactNumber != null && u.ContactNumber == trimmedContactNumber, cancellationToken))
                {
                    throw new InvalidOperationException("Already user exists with same contact number");
                }

                if (!string.IsNullOrEmpty(trimmedUsername) &&
                    await ctx.UserLogins.AsNoTracking().AnyAsync(ul => ul.UserId != userDto.Id && ul.UserLoginName != null && ul.UserLoginName.ToLower() == trimmedUsername.ToLower(), cancellationToken))
                {
                    throw new InvalidOperationException("Already user exists with same username");
                }

                userEntity.FirstName = userDto.FirstName;
                userEntity.LastName = userDto.LastName;
                userEntity.Email = userDto.Email;
                userEntity.Dob = userDto.Dob;
                userEntity.ContactNumber = userDto.ContactNumber;
                userEntity.Address = userDto.Address;
                    
                await DbUtility.ApplyAuditInfo(userEntity, isNew: false, _httpContext);

                ctx.Update(userEntity);
                await ctx.SaveChangesAsync(cancellationToken);

                var userLoginEntity=await ctx.UserLogins.AsNoTracking().FirstOrDefaultAsync(ul => ul.UserId == userDto.Id, cancellationToken);
                if (userLoginEntity!=null)
                {
                    userLoginEntity.RoleId = userDto.RoleId;
                    
                    ctx.Update(userLoginEntity);
                    await ctx.SaveChangesAsync(cancellationToken);
                }

                updatedUserDto = _entityMapper.ToDto(userEntity);
                updatedUserDto.RoleId = userDto.RoleId;
            }, true);

            return updatedUserDto ?? userDto;
        }

        public async Task<bool> DeleteUserAsync(long id, CancellationToken cancellationToken = default)
        {
            var isDeleted = false;

            await UseWriterContextAsync(async ctx =>
            {
                var userEntity = await ctx.UserLogins.AsNoTracking().FirstOrDefaultAsync(u=>u.Status==0 && u.UserId == id, cancellationToken);

                if (userEntity == null)
                {
                    throw new KeyNotFoundException($"User with id {id} was not found.");
                }

                userEntity.Status = 1;
                await DbUtility.ApplyAuditInfo(userEntity, isNew: false, _httpContext);
                await ctx.SaveChangesAsync(cancellationToken);
                isDeleted = true;
            }, true);

            return isDeleted;
        }

        public async Task<bool> ChangeStatusAsync(long id, int status, CancellationToken cancellationToken = default)
        {
            bool isChanged = false;
            await UseWriterContextAsync(async ctx =>
            {
                var user = await ctx.UserLogins.FirstOrDefaultAsync(u=>u.UserId == id, cancellationToken);
                if (user != null)
                {
                    user.Status = status;
                    await DbUtility.ApplyAuditInfo(user, isNew: false, _httpContext);
                    ctx.UserLogins.Update(user);
                    await ctx.SaveChangesAsync(cancellationToken);
                    isChanged = true;
                }
            }, true);
            return isChanged;
        }

        public async Task<bool> ChangePasswordAsync(long id, string hashedPassword, CancellationToken cancellationToken = default)
        {
            bool isChanged = false;
            await UseWriterContextAsync(async ctx =>
            {
                var userLogin = await ctx.UserLogins.FirstOrDefaultAsync(u => u.UserId == id, cancellationToken);
                if (userLogin != null)
                {
                    userLogin.PasswordHash = hashedPassword;

                    await DbUtility.ApplyAuditInfo(userLogin, isNew: false, _httpContext);
                    ctx.UserLogins.Update(userLogin);
                    await ctx.SaveChangesAsync(cancellationToken);
                    isChanged = true;
                }
            }, true);
            return isChanged;
        }

        private static bool HasUserLogin(UserLoginDto? userLoginDto)
        {
            return userLoginDto is not null
                && !string.IsNullOrWhiteSpace(userLoginDto.UserLoginName)
                && !string.IsNullOrWhiteSpace(userLoginDto.PasswordHash)
                && userLoginDto.PasswordExpiry != default;
        }
    }
}
