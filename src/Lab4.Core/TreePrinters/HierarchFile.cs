using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.TreePrinters;

public class HierarchFile : IFileHierarchy
{
    public required string Path { get; init; }

    public required string Name { get; init; }

    public required UnixPath UnixPath { get; init; }

    public void AcceptVisitor(IFileSystemVisitor visitor)
    {
        visitor.VisitFile(this);
    }
}