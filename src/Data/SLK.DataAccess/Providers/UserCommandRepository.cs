using Core.Data;
using Core.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SLK.DataAccess.MappingProfiles;
using SLK.DataAccess.Repositories.Contracts;
using SLK.Dto;
using SLK.EfCore;

namespace SLK.DataAccess.Repositories.Providers
{
    public class UserCommandRepository : CommonContext<UserContext>, IUserCommandRepository
    {
        private readonly IEntityMapper _entityMapper;

        public UserCommandRepository(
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

        public async Task<UserDto> AddUserAsync(UserDto userDto, CancellationToken cancellationToken = default)
        {
            await UseWriterContextAsync(async ctx =>
            {
                var userLoginDto = userDto.UserLogin;
                var userEntity = _entityMapper.ToEntity(userDto);

                await ctx.Users.AddAsync(userEntity, cancellationToken);
                await ctx.SaveChangesAsync(cancellationToken);
                userDto = _entityMapper.ToDto(userEntity);

                // Save child login entry if present
                if (HasUserLogin(userLoginDto))
                {
                    var userLoginEntity = _entityMapper.ToEntity(userLoginDto!);
                    userLoginEntity.Id = 0;
                    userLoginEntity.UserId = userEntity.Id;

                    await ctx.UserLogins.AddAsync(userLoginEntity, cancellationToken);
                    await ctx.SaveChangesAsync(cancellationToken);

                    userDto.UserLogin = _entityMapper.ToDto(userLoginEntity);
                }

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

                userEntity.FirstName = userDto.FirstName;
                userEntity.LastName = userDto.LastName;
                userEntity.Email = userDto.Email;
                userEntity.Dob = userDto.Dob;
                userEntity.ContactNumber = userDto.ContactNumber;
                userEntity.Address = userDto.Address;
                userEntity.Status = userDto.Status;
                userEntity.BranchId = userDto.BranchId;

                await ctx.SaveChangesAsync(cancellationToken);

                updatedUserDto = _entityMapper.ToDto(userEntity);
            }, true);

            return updatedUserDto ?? userDto;
        }

        public async Task<bool> DeleteUserAsync(long id, CancellationToken cancellationToken = default)
        {
            var isDeleted = false;

            await UseWriterContextAsync(async ctx =>
            {
                var userEntity = await ctx.Users
                    .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);

                if (userEntity == null)
                {
                    throw new KeyNotFoundException($"User with id {id} was not found.");
                }

                userEntity.IsDeleted = true;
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
                var user = await ctx.Users.FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted, cancellationToken);
                if (user != null)
                {
                    user.Status = status;
                    ctx.Users.Update(user);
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
                && !string.IsNullOrWhiteSpace(userLoginDto.LoginUserId)
                && !string.IsNullOrWhiteSpace(userLoginDto.HashedPassword)
                && userLoginDto.PasswordExpiry != default;
        }
    }
}
