using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Utilities;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class TreeGotoCommand : BasicCommand
{
    private readonly string rawPath;

    public TreeGotoCommand(string pathRaw)
    {
        rawPath = pathRaw;
    }

    public override void Execute(CommandContext parameter)
    {
        if (!parameter.Session.IsConnected)
        {
            Result = new CommandResult.Fail("Not connected.");

            return;
        }

        var unixPath = new UnixPath(false, new List<string>());

        UnixPath path = unixPath.Parse(rawPath);

        try
        {
            parameter.Session.ChangeDirectory(path);
            Result = new CommandResult.Success($"Current directory: {parameter.Session.LocalPath}");
        }
        catch (Exception ex)
        {
            Result = new CommandResult.Fail(ex.Message);
        }
    }
}