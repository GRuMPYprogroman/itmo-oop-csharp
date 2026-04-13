namespace Itmo.ObjectOrientedProgramming.Lab2.Adressees;

public interface IAdressee
{
    string Name { get; }

    MessageProcessingResult AcceptMessage(Message message);
}