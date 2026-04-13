using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.TreePrinters;

public class DirectoryTreePrinter : IDirectoryTreePrinter
{
    private readonly IOutput _output;
    private readonly IRenderingOptions _options;

    public DirectoryTreePrinter(IOutput output, IRenderingOptions options)
    {
        _output = output;
        _options = options;
    }

    public void PrintTree(IFileSystemSession session, int depth)
    {
        if (!session.IsConnected)
            return;

        if (depth < 1) depth = 1;

        UnixPath rootUnix = session.LocalPath;

        string? root = session.ResolveDirectoryPath(rootUnix.Parse("."));
        if (string.IsNullOrEmpty(root))
            return;

        PrintDirectoryRecursive(session.Provider, root, rootUnix, depth, string.Empty);
    }

    private void PrintDirectoryRecursive(
        IFileSystemProvider? provider,
        string path,
        UnixPath unixPath,
        int depth,
        string prefix)
    {
        string currentName = unixPath.Segments.Count == 0
            ? "."
            : unixPath.Segments.Last();

        _output.WriteLine(prefix + _options.DirectoryPrefix + currentName);

        if (depth <= 1)
            return;

        var directories = provider?.EnumerateDirectories(path)
            .Select(p => new
            {
                Path = p,
                Name = Path.GetFileName(p),
                Unix = unixPath.Combine(unixPath.Parse(Path.GetFileName(p))),
            })
            .OrderBy(d => d.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var files = provider?.EnumerateFiles(path)
            .Select(p => new
            {
                Path = p,
                Name = Path.GetFileName(p),
                Unix = unixPath.Combine(unixPath.Parse(Path.GetFileName(p))),
            })
            .OrderBy(f => f.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var entries = new List<(bool IsDirectory, string Name, string Path, UnixPath Unix)>();

        if (directories != null)
            entries.AddRange(directories.Select(d => (true, d.Name, d.Path, d.Unix)));

        if (files != null)
            entries.AddRange(files.Select(f => (false, f.Name, f.Path, f.Unix)));

        for (int i = 0; i < entries.Count; i++)
        {
            (bool IsDirectory, string Name, string Path, UnixPath Unix) entry = entries[i];

            bool isLast = i == entries.Count - 1;

            string branch = isLast ? _options.LastBranch : _options.Branch;
            string childPrefix = prefix + (isLast ? _options.Indent : _options.Vertical);

            if (entry.IsDirectory)
            {
                _output.WriteLine(prefix + branch + _options.DirectoryPrefix + entry.Name);

                if (depth > 2)
                {
                    PrintDirectoryRecursive(
                        provider,
                        entry.Path,
                        entry.Unix,
                        depth - 1,
                        childPrefix);
                }
            }
            else
            {
                _output.WriteLine(prefix + branch + _options.FilePrefix + entry.Name);
            }
        }
    }
}