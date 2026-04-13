using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Entitites;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Repositories.UserRepository;
using Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Services.UserServices.Exceptions;

namespace Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Services.UserServices;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<User?> GetByIdAsync(int userId)
    {
        return await _userRepository.GetByIdAsync(userId);
    }

    public async Task<User> CreateAsync(string username, int pincode)
    {
        return await _userRepository.AddAsync(username, pincode);
    }

    public async Task UpdateAsync(User user)
    {
        User? potentialUser = await _userRepository.GetByIdAsync(user.Id);

        if (potentialUser is null)
        {
            throw new UserNotFoundException(user.Id);
        }

        await _userRepository.UpdateAsync(user);
    }

    public async Task DeleteAsync(int userId)
    {
        User? potentialUser = await _userRepository.GetByIdAsync(userId);

        if (potentialUser is null)
        {
            throw new UserNotFoundException(userId);
        }

        await _userRepository.RemoveAsync(userId);
    }
}