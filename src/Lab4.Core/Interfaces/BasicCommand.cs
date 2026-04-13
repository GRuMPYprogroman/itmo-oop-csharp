using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Utilities;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

public abstract class BasicCommand : IMyCommand
{
    public CommandResult Result { get; protected set; } = new CommandResult.Success();

    public abstract void Execute(CommandContext parameter);
}