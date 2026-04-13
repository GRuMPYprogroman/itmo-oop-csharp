namespace Itmo.ObjectOrientedProgramming.Lab2.Adressees;

// Композит из адресатов
public class GroupAdressee : IAdressee
{
    private readonly ICollection<IAdressee> _adressees;

    public GroupAdressee(string name, ICollection<IAdressee> adressees)
    {
        _adressees = adressees;
        Name = name;
    }

    public string Name { get; }

    public MessageProcessingResult AcceptMessage(Message message)
    {
        var results = new List<MessageProcessingResult>();

        foreach (IAdressee adressee in _adressees) results.Add(adressee.AcceptMessage(message));

        return results.Any(r => r is MessageProcessingResult.Rejected)
            ? results.First(r => r is MessageProcessingResult.Rejected)
            : new MessageProcessingResult.Accepted();
    }

    public void Add(IAdressee adressee) => _adressees.Add(adressee);

    public void Remove(IAdressee adressee) => _adressees.Remove(adressee);
}