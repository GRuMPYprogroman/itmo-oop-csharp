using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites;

namespace Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Repositories.UserRepository;

public interface IUserRepository
{
    Task<User> AddAsync(string username, int pincode);

    Task RemoveAsync(int userId);

    Task UpdateAsync(User user);

    Task<User?> GetByIdAsync(int userId);
}