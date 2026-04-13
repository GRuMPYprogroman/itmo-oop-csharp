using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Utilities;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class CopyFileCommand : BasicCommand
{
    private readonly string _sourcePathRaw;
    private readonly string _destinationPathRaw;

    public CopyFileCommand(string sourcePathRaw, string destinationPathRaw)
    {
        _sourcePathRaw = sourcePathRaw;
        _destinationPathRaw = destinationPathRaw;
    }

    public override void Execute(CommandContext parameter)
    {
        if (!parameter.Session.IsConnected)
        {
            Result = new CommandResult.Fail("Not connected.");

            return;
        }

        var uPath = new UnixPath(false, new List<string>());

        UnixPath sourceDir = uPath.Parse(_sourcePathRaw);
        UnixPath destDir = uPath.Parse(_destinationPathRaw);

        string? sourcePath = parameter.Session.ResolveFilePath(sourceDir);
        string? destDirPath = parameter.Session.ResolveDirectoryPath(destDir);

        if (sourcePath != null
            && destDirPath != null
            && parameter.Session.Provider != null
            && parameter.Session.Provider.FileExists(sourcePath)
            && parameter.Session.Provider.DirectoryExists(destDirPath))
        {
            parameter.Session.Provider.CopyFile(sourcePath, destDirPath);

            Result = new CommandResult.Success("File copied.");
        }
        else
        {
            Result = new CommandResult.Fail("No source or destination path found.");
        }
    }
}