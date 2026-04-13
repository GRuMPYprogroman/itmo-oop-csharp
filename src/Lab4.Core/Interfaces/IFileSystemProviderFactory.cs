namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

public interface IFileSystemProviderFactory
{
    IFileSystemProvider Create(string mode);
}