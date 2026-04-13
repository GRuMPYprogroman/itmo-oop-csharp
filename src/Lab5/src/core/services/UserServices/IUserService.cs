using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites;

namespace Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Services.UserServices;

public interface IUserService
{
    Task<User?> GetByIdAsync(int userId);

    Task<User> CreateAsync(string username, int pincode);

    Task UpdateAsync(User user);

    Task DeleteAsync(int userId);
}