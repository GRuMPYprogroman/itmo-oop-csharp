using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Utilities;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class RenameFileCommand : BasicCommand
{
    private readonly string _rawPath;
    private readonly string _newName;

    public RenameFileCommand(string pathRaw, string newName)
    {
        _rawPath = pathRaw;
        _newName = newName;

        if (newName.Contains('/', StringComparison.Ordinal) ||
            newName.Contains('\\', StringComparison.Ordinal))
        {
            throw new ArgumentException("New name must not contain path separators", nameof(newName));
        }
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
                parameter.Session.Provider.RenameFile(path, _newName);

                Result = new CommandResult.Success("File renamed.");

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