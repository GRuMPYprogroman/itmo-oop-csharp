using Itmo.ObjectOrientedProgramming.Lab2.External;

namespace Itmo.ObjectOrientedProgramming.Lab2.Adressees;

public class NotifierAdressee : IAdressee
{
    private readonly INotifierFactory _factory;

    public NotifierAdressee(string title, INotifierFactory factory)
    {
        _factory = factory;
        Name = title;
    }

    public MessageProcessingResult AcceptMessage(Message message)
    {
        INotifier notifier = _factory.CreateNotifier(message);

        notifier.Notify();

        return new MessageProcessingResult.Accepted();
    }

    public string Name { get; }
}