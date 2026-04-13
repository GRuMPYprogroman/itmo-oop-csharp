using Itmo.ObjectOrientedProgramming.Lab2.External;

namespace Itmo.ObjectOrientedProgramming.Lab2.Adressees;

public interface INotifierFactory
{
    INotifier CreateNotifier(Message message);
}