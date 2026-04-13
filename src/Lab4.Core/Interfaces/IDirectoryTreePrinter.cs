namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

public interface IDirectoryTreePrinter
{
    void PrintTree(IFileSystemSession session, int depth);
}