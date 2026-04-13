using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemProviders;

public class FileSystemProviderFactory : IFileSystemProviderFactory
{
    public IFileSystemProvider Create(string mode)
    {
        mode = mode.ToLowerInvariant();

        return mode switch
        {
            _ => new LocalFileSystemProvider(),
        };
    }
}