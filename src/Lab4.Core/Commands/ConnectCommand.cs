using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Utilities;

/*
using System.Windows.Input;
*/

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class ConnectCommand : BasicCommand
{
    private readonly string _address;
    private readonly string _mode;

    public ConnectCommand(string address, string mode)
    {
        _address = address;
        _mode = string.IsNullOrWhiteSpace(mode) ? "local" : mode;
    }

    public override void Execute(CommandContext parameter)
    {
        IFileSystemProvider provider = parameter.ProviderFactory.Create(_mode);

        ConnectionResult result = parameter.Session.Connect(_address, provider);

        if (result is ConnectionResult.Success)
        {
            Result = new CommandResult.Success($"Connected to '{_address}' in mode '{_mode}'.");
        }
        else if (result is ConnectionResult.Fail fail)
        {
            Result = new CommandResult.Fail(fail.Message);
        }
    }
}