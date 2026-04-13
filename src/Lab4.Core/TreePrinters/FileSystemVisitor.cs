using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.TreePrinters;

public class FileSystemVisitor : IFileSystemVisitor
{
    public required IFileSystemProvider? Provider { get; init; }

    public required IOutput Output { get; init; }

    public required IRenderingOptions Options { get; init; }

    public void VisitFile(HierarchFile file)
    {
        Output.WriteLine(Options.Branch + Options.FilePrefix + file.Name);
    }

    public void VisitDirectory(HierarchyDirectory directory)
    {
        string currentName = directory.UnixPath.Segments.Count == 0
            ? "."
            : directory.UnixPath.Segments.Last();

        Output.WriteLine(Options.DirectoryPrefix + currentName);
    }
}