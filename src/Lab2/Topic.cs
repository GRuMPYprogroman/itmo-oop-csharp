using Itmo.ObjectOrientedProgramming.Lab2.Adressees;

namespace Itmo.ObjectOrientedProgramming.Lab2;

public class Topic
{
    private readonly ICollection<IAdressee> _adressees;
    private string _title;

    public Topic(string title, ICollection<IAdressee> adressees)
    {
        if (string.IsNullOrEmpty(title)) throw new ArgumentException("Topic must have title");

        _title = title;
        _adressees = adressees;
    }

    // Оставляем системе возможность изменить имя топика, но запрещаем не давать ему имя вообще
    public string Title
    {
        get => _title;
        set
        {
            if (string.IsNullOrEmpty(value)) throw new ArgumentException("Topic must have title");
            _title = value;
        }
    }

    public MessageProcessingResult SendMessage(Message message, string adresseeTitle)
    {
        MessageProcessingResult processingResult = new MessageProcessingResult.Accepted();

        var results = new List<MessageProcessingResult>();

        foreach (IAdressee adressee in _adressees.Where(a => a.Name == adresseeTitle))
            results.Add(adressee.AcceptMessage(message));

        return results.Any(r => r is MessageProcessingResult.Rejected)
            ? results.First(r => r is MessageProcessingResult.Rejected)
            : new MessageProcessingResult.Accepted();
    }
}