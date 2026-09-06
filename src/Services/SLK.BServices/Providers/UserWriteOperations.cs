using Core.Security.Interfaces;
using Microsoft.AspNetCore.Http;
using SLK.BServices.Contracts;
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
        private readonly IAuthOperations _authOperations;

        public UserWriteOperations(
            IDtoMappers dtoMappers, IAuthService authService,
            IUserCommandRepository userCommandRepository, IAuthOperations authOperations)
        {
            _dtoMappers = dtoMappers;
            _userCommandRepository = userCommandRepository;
            _authService = authService;
            _authOperations = authOperations;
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
                userDto?.PasswordHash = _authService.HashPassword(userDto?.PasswordHash ?? string.Empty);
                userDto?.PasswordExpiry = DateTime.Now.AddDays(60);
                // Save via UserCommandRepository (which maps UserDto -> UserEntity using IEntityMapper)
                if (userDto != null && userDto.LoginUserName != null)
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

        public async Task<(bool isSuccess, ChangePasswordModel model)> ChangePasswordAsync(long id, ChangePasswordModel model, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(model.NewPassword)) return (false, model);
            var loginData = await _authOperations.GetLoginDataAsync(model.UserLoginName??string.Empty, cancellationToken);

            if (loginData == null || string.IsNullOrWhiteSpace(loginData.PasswordHash))
            {
                model.ErrorCode = 404;
                model.ErrorMessage = $"User Not Found with {model.UserLoginName}.";
                return (false, model);
            }
            if (!_authService.VerifyPassword(model.OldPassword ?? string.Empty, loginData.PasswordHash))
            {
                model.ErrorCode = 401;
                model.ErrorMessage = "Invalid credentials or Old Password is incorrect.";
                return (false, model);
            }

            var hashedPassword = _authService.HashPassword(model.NewPassword);
            bool isChanged = await _userCommandRepository.ChangePasswordAsync(id, hashedPassword, cancellationToken);

            return (isChanged, model);
        }
    }
}
