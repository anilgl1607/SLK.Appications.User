using SLK.Models;

namespace SLK.Services.Operations.Contracts
{
    public interface IUserWriteOperations
    {
        Task<UserModel> AddUserAsync(UserModel user, CancellationToken cancellationToken = default);
        Task<UserModel> UpdateUserAsync(UserModel user, CancellationToken cancellationToken = default);
        Task<bool> DeleteUserAsync(long id, CancellationToken cancellationToken = default);
        Task<bool> ChangeStatusAsync(long id, ChangeStatusModel model, CancellationToken cancellationToken = default);
        Task<(bool isSuccess, ChangePasswordModel model)> ChangePasswordAsync(long id, ChangePasswordModel model, CancellationToken cancellationToken = default);
    }
}
