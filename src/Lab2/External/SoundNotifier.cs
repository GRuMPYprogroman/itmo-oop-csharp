namespace Itmo.ObjectOrientedProgramming.Lab2.External;

public class SoundNotifier : INotifier
{
    public void Notify()
    {
        Console.Beep();
    }
}