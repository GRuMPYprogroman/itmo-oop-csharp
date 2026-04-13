namespace Itmo.ObjectOrientedProgramming.Lab4.Core.TreePrinters;

public interface IFileHierarchy
{
    void AcceptVisitor(IFileSystemVisitor visitor);
}