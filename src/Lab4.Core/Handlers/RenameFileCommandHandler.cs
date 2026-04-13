using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Utilities;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Handlers;

public class RenameFileCommandHandler : AbstractHandler
{
    public override IMyCommand? Handle(ParsedCommand parsed)
    {
        if (parsed.Verb.Equals("file", StringComparison.OrdinalIgnoreCase)
            && parsed.SubVerb?.Equals("rename", StringComparison.OrdinalIgnoreCase) == true
            && parsed.Positionals.Count >= 2)
        {
            string path = parsed.Positionals[0];
            string newName = parsed.Positionals[1];

            return new RenameFileCommand(path, newName);
        }

        return base.Handle(parsed);
    }
}