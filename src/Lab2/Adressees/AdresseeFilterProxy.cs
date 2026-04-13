namespace Itmo.ObjectOrientedProgramming.Lab2.Adressees;

public class AdresseeFilterProxy : IAdressee
{
    private readonly IAdressee _adressee;
    private readonly MessageLevel _minumumLevel;

    public AdresseeFilterProxy(IAdressee adressee, MessageLevel minumumLevel)
    {
        _adressee = adressee;
        _minumumLevel = minumumLevel;
    }

    public string Name { get; } = string.Empty;

    public MessageProcessingResult AcceptMessage(Message message)
    {
        if (message.Level >= _minumumLevel)
        {
            _adressee.AcceptMessage(message);
            return new MessageProcessingResult.Accepted();
        }

        return new MessageProcessingResult.Rejected(MessageProcessingResult.RejectReason.LevelTooLow);
    }
}