namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Utilities;

public struct ParsedCommand
{
    public string Verb { get; }

    public string? SubVerb { get; }

    public IReadOnlyList<string> Positionals { get; }

    public IReadOnlyDictionary<string, string?> Flags { get; }

    public ParsedCommand(
        string verb,
        string? subVerb,
        IReadOnlyList<string> positionals,
        IReadOnlyDictionary<string, string?> flags)
    {
        Verb = verb;
        SubVerb = subVerb;
        Positionals = positionals;
        Flags = flags;
    }

    public string? GetFlagValue(string name)
    {
        return Flags.TryGetValue(name, out string? value) ? value : null;
    }
}