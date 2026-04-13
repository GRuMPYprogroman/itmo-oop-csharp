using Itmo.ObjectOrientedProgramming.Lab2.External;

namespace Itmo.ObjectOrientedProgramming.Lab2.Adressees;

public class BannedWordsNotifierFactory
{
    private readonly IReadOnlyCollection<string> _bannedWords = new[]
    {
        "NoAbstraction",
        "LGBTQ+",
    };

    public INotifier CreateNotifier(Message message)
    {
        if (_bannedWords.Contains(message.Body) || _bannedWords.Contains(message.Header))
            return new SoundNotifier();

        return new TextNotifier();
    }
}