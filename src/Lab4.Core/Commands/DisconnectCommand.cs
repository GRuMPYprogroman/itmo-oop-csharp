using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Utilities;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class DisconnectCommand : BasicCommand
{
    public override void Execute(CommandContext parameter)
    {
        if (!parameter.Session.IsConnected)
        {
            Result = new CommandResult.Fail("Not connected.");

            return;
        }

        parameter.Session.Disconnect();

        Result = new CommandResult.Success("Disconnected.");
    }
}