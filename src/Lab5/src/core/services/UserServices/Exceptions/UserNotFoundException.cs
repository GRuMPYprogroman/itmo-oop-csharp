namespace Itmo.ObjectOrientedProgramming.Lab5.Src.Core.Services.UserServices.Exceptions;

public class UserNotFoundException : Exception
{
    public UserNotFoundException(int userId)
        : base($"user with id: {userId} not found") { }
}