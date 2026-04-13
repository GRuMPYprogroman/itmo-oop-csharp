namespace Itmo.ObjectOrientedProgramming.Lab2.Adressees;

public class ConsoleLogger : ILogger
{
    public void Log(string message) => Console.WriteLine(message);
}