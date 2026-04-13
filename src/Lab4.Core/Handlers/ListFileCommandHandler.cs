using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Utilities;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Handlers;

public class ListFileCommandHandler : AbstractHandler
{
    public override IMyCommand? Handle(ParsedCommand parsed)
    {
        if (parsed.Verb.Equals("file", StringComparison.OrdinalIgnoreCase)
            && parsed.SubVerb?.Equals("show", StringComparison.OrdinalIgnoreCase) == true
            && parsed.Positionals.Count >= 1)
        {
            string path = parsed.Positionals[0];
            string mode = parsed.GetFlagValue("m") ?? "console";

            return new ListFileCommand(path, mode);
        }

        return base.Handle(parsed);
    }
}