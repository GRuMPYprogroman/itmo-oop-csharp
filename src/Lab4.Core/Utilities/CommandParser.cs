namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Utilities;

public class CommandParser
{
    public ParsedCommand? Parse(string line)
    {
        List<string> tokens = Tokenize(line);

        if (tokens.Count == 0)
            return null;

        string verb = tokens[0];
        string? subVerb = null;

        var positionals = new List<string>();

        // StringComparer.OrdinalIgnoreCase игнорирует капсом или нет написан ключ + игнор character expansion
        var flags = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);

        int index = 1;

        // подкоманда (tree GOTO, tree LIST, file SHOW и т.д.)
        if (index < tokens.Count && tokens[index].Length > 0 && tokens[index].All(char.IsLetter))
        {
            subVerb = tokens[index];
            index++;
        }

        bool parsingFlags = false;

        string? currentFlag = null;

        for (; index < tokens.Count; index++)
        {
            string token = tokens[index];

            if (tokens[index].Length > 0 && tokens[index][0] == '-')
            {
                parsingFlags = true;
                currentFlag = token.TrimStart('-');

                flags.TryAdd(currentFlag, null);
            }
            else if (!parsingFlags)
            {
                positionals.Add(token);
            }
            else
            {
                if (currentFlag == null)
                    return null;

                flags[currentFlag] = token;
                currentFlag = null;
            }
        }

        return new ParsedCommand(verb, subVerb, positionals, flags);
    }

    // Разбиваем строку на токены по пробелам, исключая пустые строки
    private List<string> Tokenize(string line)
    {
        return line
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .ToList();
    }
}