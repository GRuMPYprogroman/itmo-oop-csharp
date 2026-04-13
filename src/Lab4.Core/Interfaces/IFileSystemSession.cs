using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

public interface IFileSystemSession
{
    bool IsConnected { get; }

    string Root { get; }

    UnixPath LocalPath { get; }

    IFileSystemProvider? Provider { get; }

    ConnectionResult Connect(string root, IFileSystemProvider provider);

    void Disconnect();

    void ChangeDirectory(UnixPath path);

    string? ResolveFilePath(UnixPath path);

    string? ResolveDirectoryPath(UnixPath path);
}