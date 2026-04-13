using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Utilities;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Handlers;

public class ListCatalogCommandHandler : AbstractHandler
{
    public override IMyCommand? Handle(ParsedCommand parsed)
    {
        if (parsed.Verb.Equals("tree", StringComparison.OrdinalIgnoreCase)
            && parsed.SubVerb?.Equals("list", StringComparison.OrdinalIgnoreCase) == true)
        {
            string? depthValue = parsed.GetFlagValue("d");
            int depth = 1;

            if (depthValue != null && !int.TryParse(depthValue, out depth))
                return base.Handle(parsed);

            if (depth < 1) depth = 1;

            return new ListCatalogCommand(depth);
        }

        return base.Handle(parsed);
    }
}