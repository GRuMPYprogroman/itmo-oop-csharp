using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Utilities;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Handlers;

public class DeleteFileCommandHandler : AbstractHandler
{
    public override IMyCommand? Handle(ParsedCommand parsed)
    {
        if (parsed.Verb.Equals("file", StringComparison.OrdinalIgnoreCase)
            && parsed.SubVerb?.Equals("delete", StringComparison.OrdinalIgnoreCase) == true
            && parsed.Positionals.Count >= 1)
        {
            string path = parsed.Positionals[0];

            return new DeleteFileCommand(path);
        }

        return base.Handle(parsed);
    }
}