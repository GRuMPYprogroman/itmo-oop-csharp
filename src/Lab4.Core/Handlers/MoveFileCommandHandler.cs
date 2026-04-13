using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Utilities;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Handlers;

public class MoveFileCommandHandler : AbstractHandler
{
    public override IMyCommand? Handle(ParsedCommand parsed)
    {
        if (parsed.Verb.Equals("file", StringComparison.OrdinalIgnoreCase)
             && parsed.SubVerb?.Equals("move", StringComparison.OrdinalIgnoreCase) == true
             && parsed.Positionals.Count >= 2)
        {
            string source = parsed.Positionals[0];
            string destination = parsed.Positionals[1];

            return new MoveFileCommand(source, destination);
        }

        return base.Handle(parsed);
    }
}