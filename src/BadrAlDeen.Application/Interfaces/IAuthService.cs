using BadrAlDeen.Domain.Entities;

namespace BadrAlDeen.Application.Interfaces;

public interface IAuthService
{
    Task<User?> AuthenticateAsync(string username, string password);
    Task<User?> AuthenticateByPinAsync(string pin);
    Task<IEnumerable<User>> GetAllUsersAsync();
    Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword);
}
