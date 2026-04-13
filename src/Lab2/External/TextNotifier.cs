namespace Itmo.ObjectOrientedProgramming.Lab2.External;

public class TextNotifier : INotifier
{
    public void Notify()
    {
        Console.WriteLine("5 minutes fly is good");
    }
}