namespace Itmo.ObjectOrientedProgramming.Lab2;

public class User
{
    private readonly IDictionary<Message, MessageStatus> _receivedMessages;

    // used for identification of user in corporative system
    public required string Name { get; init; }

    public User(IDictionary<Message, MessageStatus> receivedMessages)
    {
        _receivedMessages = receivedMessages;
    }

    public MarkReadResults MarkRead(Message message)
    {
        Message mes = _receivedMessages.FirstOrDefault(x => x.Key == message).Key;

        if (mes == null) return new MarkReadResults.FailedMarkingMessage(message);

        if (_receivedMessages[mes].IsMarked) return new MarkReadResults.MessageAlreadyMarked(mes);

        _receivedMessages[mes] = new MessageStatus(IsMarked: true);

        return new MarkReadResults.Success();
    }

    public CheckStatusResults CheckStatus(Message message)
    {
        MessageStatus mes = _receivedMessages.FirstOrDefault(x => x.Key == message).Value;

        if (mes == null) return new CheckStatusResults.FailedCheckingStatus(message);

        if (mes.IsMarked) return new CheckStatusResults.IsAlreadyMarked();

        return new CheckStatusResults.IsNotMarked();
    }

    public void ReceiveMessage(Message message) => _receivedMessages[message] = new MessageStatus(IsMarked: false);
}