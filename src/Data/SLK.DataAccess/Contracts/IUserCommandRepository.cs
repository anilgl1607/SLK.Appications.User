using SLK.Dto;

namespace SLK.DataAccess.Repositories.Contracts
{
    public interface IUserCommandRepository
    {
        Task<UserDto> AddUserAsync(UserDto userDto, CancellationToken cancellationToken = default);
        Task<UserDto> UpdateUserAsync(UserDto userDto, CancellationToken cancellationToken = default);
        Task<bool> DeleteUserAsync(long id, CancellationToken cancellationToken = default);
        Task<bool> ChangeStatusAsync(long id, int status, CancellationToken cancellationToken = default);
        Task<bool> ChangePasswordAsync(long id, string hashedPassword, CancellationToken cancellationToken = default);
    }
}
