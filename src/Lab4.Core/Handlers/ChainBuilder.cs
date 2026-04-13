using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Handlers;

public class ChainBuilder
{
    private ICommandHandler? first;
    private ICommandHandler? last;

    public ChainBuilder AddHandler(ICommandHandler handler)
    {
        if (first == null)
        {
            first = last = handler;
        }
        else
        {
            last?.SetNext(handler);
            last = handler;
        }

        return this;
    }

    public ICommandHandler Build()
    {
        if (first == null)
            throw new InvalidOperationException("ChainBuilder must have first handler");

        return first;
    }
}