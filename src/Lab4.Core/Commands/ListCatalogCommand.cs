using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Utilities;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class ListCatalogCommand : BasicCommand
{
    private readonly int _depth;

    public ListCatalogCommand(int depth)
    {
        _depth = depth < 1 ? 1 : depth;
    }

    public override void Execute(CommandContext parameter)
    {
        if (!parameter.Session.IsConnected)
        {
            Result = new CommandResult.Fail("Not connected.");

            return;
        }

        try
        {
            parameter.TreePrinter.PrintTree(parameter.Session, _depth);
            Result = new CommandResult.Success();
        }
        catch (Exception ex)
        {
            Result = new CommandResult.Fail(ex.Message);
        }
    }
}