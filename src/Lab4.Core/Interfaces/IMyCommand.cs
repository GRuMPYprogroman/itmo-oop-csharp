using Itmo.ObjectOrientedProgramming.Lab4.Core.Utilities;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

public interface IMyCommand
{
    void Execute(CommandContext parameter);
}