using System.Security.Cryptography;
using System.Text;
using BadrAlDeen.Application.Interfaces;
using BadrAlDeen.Domain.Entities;
using BadrAlDeen.Domain.Interfaces;

namespace BadrAlDeen.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;

    public AuthService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<User?> AuthenticateAsync(string username, string password)
    {
        var users = await _unitOfWork.Users.FindAsync(u => u.Username == username && u.IsActive);
        var user = users.FirstOrDefault();
        if (user == null) return null;

        var hash = HashPassword(password);
        return user.PasswordHash == hash ? user : null;
    }

    public async Task<User?> AuthenticateByPinAsync(string pin)
    {
        var users = await _unitOfWork.Users.FindAsync(u => u.PinCode == pin && u.IsActive);
        return users.FirstOrDefault();
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return await _unitOfWork.Users.FindAsync(u => u.IsActive);
    }

    public async Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null) return false;

        var oldHash = HashPassword(oldPassword);
        if (user.PasswordHash != oldHash) return false;

        user.PasswordHash = HashPassword(newPassword);
        await _unitOfWork.Users.UpdateAsync(user);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }
}
