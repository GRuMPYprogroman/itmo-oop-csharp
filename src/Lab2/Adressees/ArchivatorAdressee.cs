using Itmo.ObjectOrientedProgramming.Lab2.External;

namespace Itmo.ObjectOrientedProgramming.Lab2.Adressees;

public class ArchivatorAdressee : IAdressee
{
    private readonly Archivator _archivator;

    public ArchivatorAdressee(string name, Archivator archivator)
    {
        _archivator = archivator;
        Name = name;
    }

    public string Name { get; }

    public MessageProcessingResult AcceptMessage(Message message)
    {
        _archivator.Archive(message);

        return new MessageProcessingResult.Accepted();
    }
}