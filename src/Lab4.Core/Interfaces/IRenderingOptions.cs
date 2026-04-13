namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

public interface IRenderingOptions
{
    string DirectoryPrefix { get; }

    string FilePrefix { get; }

    string Indent { get; }

    string Branch { get; }

    string LastBranch { get; }

    string Vertical { get; }
}