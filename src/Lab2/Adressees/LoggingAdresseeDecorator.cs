namespace Itmo.ObjectOrientedProgramming.Lab2.Adressees;

public class LoggingAdresseeDecorator : IAdressee
{
    private readonly IAdressee _innerAdressee;
    private readonly ILogger _logger;

    public LoggingAdresseeDecorator(IAdressee inner, ILogger logger)
    {
        _innerAdressee = inner;
        _logger = logger;
    }

    public string Name => _innerAdressee.Name;

    public MessageProcessingResult AcceptMessage(Message message)
    {
        _logger.Log(Name + ": " + message.Body);

        return _innerAdressee.AcceptMessage(message);
    }
}