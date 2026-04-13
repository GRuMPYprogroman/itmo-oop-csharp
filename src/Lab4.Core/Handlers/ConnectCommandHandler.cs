using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Utilities;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Handlers;

public class ConnectCommandHandler : AbstractHandler
{
    public override IMyCommand? Handle(ParsedCommand parsed)
    {
        if (parsed.Verb.Equals("connect", StringComparison.OrdinalIgnoreCase)
            && parsed.Positionals.Count >= 1)
        {
            string address = parsed.Positionals[0];
            string mode = parsed.GetFlagValue("m") ?? "local";

            return new ConnectCommand(address, mode);
        }

        return base.Handle(parsed);
    }
}