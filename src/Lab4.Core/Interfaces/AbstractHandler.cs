using Itmo.ObjectOrientedProgramming.Lab4.Core.Utilities;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

public class AbstractHandler : ICommandHandler
{
    private ICommandHandler? _nextHandler;

    public ICommandHandler SetNext(ICommandHandler nextHandler)
    {
        _nextHandler = nextHandler;

        return nextHandler;
    }

    public virtual IMyCommand? Handle(ParsedCommand parsed)
    {
        if (_nextHandler != null)
        {
            return _nextHandler.Handle(parsed);
        }

        return null;
    }
}