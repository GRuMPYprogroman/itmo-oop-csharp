namespace Itmo.ObjectOrientedProgramming.Lab2.Adressees;

public class UserAdressee : IAdressee
{
    private readonly User _user;

    public UserAdressee(User user)
    {
        _user = user;
    }

    public string Name => _user.Name;

    public MessageProcessingResult AcceptMessage(Message message)
    {
        _user.ReceiveMessage(message);

        return new MessageProcessingResult.Accepted();
    }
}