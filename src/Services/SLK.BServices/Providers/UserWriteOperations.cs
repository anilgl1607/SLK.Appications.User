using Core.Security.Interfaces;
using SLK.DataAccess.Repositories.Contracts;
using SLK.Dto.Interfaces;
using SLK.Models;
using SLK.Services.Operations.Contracts;

namespace SLK.Services.Operations.Providers
{
    public class UserWriteOperations : IUserWriteOperations
    {
        private readonly IDtoMappers _dtoMappers;
        private readonly IUserCommandRepository _userCommandRepository;
        private readonly IAuthService _authService;

        public UserWriteOperations(
            IDtoMappers dtoMappers, IAuthService authService,
            IUserCommandRepository userCommandRepository)
        {
            _dtoMappers = dtoMappers;
            _userCommandRepository = userCommandRepository;
            _authService = authService;
        }

        public async Task<UserModel> AddUserAsync(UserModel user, CancellationToken cancellationToken = default)
        {
            if (user == null)
            {
                return new UserModel
                {
                    ErrorCode = 400,
                    ErrorMessage = "User or User Login request should not null"
                };
            }

            try
            {
                // Map UserModel -> UserDto
                var userDto = _dtoMappers.ToDto(user);
                userDto?.UserLogin?.HashedPassword = _authService.HashPassword(userDto?.UserLogin?.HashedPassword ?? string.Empty);
                userDto?.UserLogin?.PasswordExpiry = DateTime.Now.AddDays(60);
                // Save via UserCommandRepository (which maps UserDto -> UserEntity using IEntityMapper)
                if (userDto != null && userDto.UserLogin != null)
                {
                    var savedUserDto = await _userCommandRepository.AddUserAsync(userDto, cancellationToken);
                    // Map returned UserDto -> UserModel
                    return _dtoMappers.ToModel(savedUserDto);
                }
                else
                {
                    user.ErrorMessage = "User or User Login request should not null";
                    user.ErrorCode = 400;
                    return user;
                }
            }
            catch (InvalidOperationException ex)
            {
                user.ErrorCode = 400;
                user.ErrorMessage = ex.Message;
                return user;
            }
        }

        public async Task<UserModel> UpdateUserAsync(UserModel user, CancellationToken cancellationToken = default)
        {
            if (user == null)
            {
                return new UserModel
                {
                    ErrorCode = 400,
                    ErrorMessage = "User or User Login request should not null"
                };
            }

            try
            {
                var userDto = _dtoMappers.ToDto(user);
                var updatedUserDto = await _userCommandRepository.UpdateUserAsync(userDto, cancellationToken);
                return _dtoMappers.ToModel(updatedUserDto);
            }
            catch (InvalidOperationException ex)
            {
                user.ErrorCode = 400;
                user.ErrorMessage = ex.Message;
                return user;
            }
        }

        public async Task<bool> DeleteUserAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _userCommandRepository.DeleteUserAsync(id, cancellationToken);
        }

        public async Task<bool> ChangeStatusAsync(long id, ChangeStatusModel model, CancellationToken cancellationToken = default)
        {
            return await _userCommandRepository.ChangeStatusAsync(id, model.Status, cancellationToken);
        }

        public async Task<bool> ChangePasswordAsync(long id, ChangePasswordModel model, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(model.NewPassword)) return false;
            var hashedPassword = _authService.HashPassword(model.NewPassword);
            return await _userCommandRepository.ChangePasswordAsync(id, hashedPassword, cancellationToken);
        }
    }
}
