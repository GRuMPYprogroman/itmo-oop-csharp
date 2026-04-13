using Itmo.ObjectOrientedProgramming.Lab4.Core.Utilities;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

public interface ICommandHandler
{
    ICommandHandler SetNext(ICommandHandler nextHandler);

    IMyCommand? Handle(ParsedCommand parsed);
}