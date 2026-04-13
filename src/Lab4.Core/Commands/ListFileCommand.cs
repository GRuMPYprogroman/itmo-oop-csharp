using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Utilities;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class ListFileCommand : BasicCommand
{
    private readonly string _rawPath;

    private readonly string _mode;

    public ListFileCommand(string rawPath, string mode)
    {
        _rawPath = rawPath;
        _mode = mode;
    }

    public bool CanExecute(object? parameter)
    {
        if (parameter is CommandContext context)
        {
            return context.Session.Provider != null;
        }

        return false;
    }

    public override void Execute(CommandContext parameter)
    {
        if (parameter.Session.Provider != null)
        {
            if (!parameter.Session.IsConnected)
            {
                Result = new CommandResult.Fail("Not connected.");

                return;
            }

            UnixPath unixPath = new UnixPath(false, new List<string>()).Parse(_rawPath);

            string? path = parameter.Session.ResolveFilePath(unixPath);

            if (path == null)
            {
                Result = new CommandResult.Fail($"File not found: {_rawPath}");

                return;
            }

            string? content = parameter.Session.Provider?.ReadAllText(path);

            if (content == null)
            {
                Result = new CommandResult.Fail($"File is empty");
                return;
            }

            parameter.FilePresenter.ShowContent(content, _mode);

            Result = new CommandResult.Success();
        }
    }
}