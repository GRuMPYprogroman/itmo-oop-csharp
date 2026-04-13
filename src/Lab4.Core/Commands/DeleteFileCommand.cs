using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Utilities;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class DeleteFileCommand : BasicCommand
{
    private readonly string _rawPath;

    public DeleteFileCommand(string rawPath)
    {
        _rawPath = rawPath;
    }

    public override void Execute(CommandContext parameter)
    {
        if (!parameter.Session.IsConnected)
        {
            Result = new CommandResult.Fail("Not connected.");

            return;
        }

        UnixPath uPath = new UnixPath(false, new List<string>()).Parse(_rawPath);

        string? path = parameter.Session.ResolveFilePath(uPath);

        if (path != null && parameter.Session.Provider != null)
        {
            try
            {
                parameter.Session.Provider.DeleteFile(path);
                Result = new CommandResult.Success("File deleted.");

                return;
            }
            catch (Exception ex)
            {
                Result = new CommandResult.Fail(ex.Message);

                return;
            }
        }

        Result = new CommandResult.Fail($"File not found: {_rawPath}");
    }
}