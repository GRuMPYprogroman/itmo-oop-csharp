using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Utilities;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Handlers;

public class TreeGotoCommandHandler : AbstractHandler
{
    public override IMyCommand? Handle(ParsedCommand parsed)
    {
        if (parsed.Verb.Equals("tree", StringComparison.OrdinalIgnoreCase)
             && parsed.SubVerb?.Equals("goto", StringComparison.OrdinalIgnoreCase) == true
             && parsed.Positionals.Count >= 1)
        {
            string path = parsed.Positionals[0];

            return new TreeGotoCommand(path);
        }

        return base.Handle(parsed);
    }
}