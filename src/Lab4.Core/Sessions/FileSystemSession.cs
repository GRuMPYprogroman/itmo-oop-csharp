using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Sessions;

public class FileSystemSession : IFileSystemSession
{
    public FileSystemSession(IFileSystemProvider? provider = null)
    {
        Provider = provider;
    }

    public IFileSystemProvider? Provider { get; private set; }

    public bool IsConnected => Provider != null;

    public string Root { get; private set; } = string.Empty;

    public UnixPath LocalPath { get; private set; } = new(true, new List<string>());

    public ConnectionResult Connect(string root, IFileSystemProvider provider)
    {
        if (!provider.DirectoryExists(root))
        {
            return new ConnectionResult.Fail("Directory does not exist");
        }

        Provider = provider;
        Root = root;

        return new ConnectionResult.Success("Connected to '" + Root);
    }

    public void Disconnect()
    {
        Provider = null;

        Root = string.Empty;

        LocalPath = new(true, new List<string>());
    }

    public void ChangeDirectory(UnixPath path)
    {
        UnixPath resolved = ResolveUnixPath(path);

        string? full = ToFullPath(resolved);

        if (full == null || (Provider != null && !Provider.DirectoryExists(full)))
            return;

        LocalPath = resolved;
    }

    public string? ResolveFilePath(UnixPath path)
    {
        UnixPath resolved = ResolveUnixPath(path);

        return ToFullPath(resolved);
    }

    public string? ResolveDirectoryPath(UnixPath path)
    {
        UnixPath resolved = ResolveUnixPath(path);

        return ToFullPath(resolved);
    }

    private UnixPath ResolveUnixPath(UnixPath path)
    {
        UnixPath basePath = path.IsAbsolute ? new UnixPath(true, new List<string>()) : LocalPath;

        return basePath.Combine(path);
    }

    private string? ToFullPath(UnixPath path)
    {
        if (!IsConnected)
            return null;

        var segments = path.Segments.ToList();

        // В случае, если просто передали "..", чтобы перейти на папку выше
        if (segments.Count > 0 && segments.Last() == "..")
        {
            segments.RemoveAt(segments.Count - 1);
        }

        string full = Root;

        foreach (string segment in segments)
            full = Path.Combine(full, segment);

        return full;
    }
}