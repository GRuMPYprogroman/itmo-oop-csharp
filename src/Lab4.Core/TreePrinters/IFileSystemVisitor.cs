namespace Itmo.ObjectOrientedProgramming.Lab4.Core.TreePrinters;

public interface IFileSystemVisitor
{
    void VisitFile(HierarchFile file);

    void VisitDirectory(HierarchyDirectory directory);
}