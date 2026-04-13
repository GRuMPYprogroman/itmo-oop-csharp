namespace Itmo.ObjectOrientedProgramming.Lab2.External;

public class InMemoryArchivator : Archivator
{
    private readonly ICollection<Message> _messages;

    public InMemoryArchivator(ICollection<Message> messages)
    {
        _messages = messages;
    }

    public override void Archive(Message message)
    {
        _messages.Add(message);
    }
}