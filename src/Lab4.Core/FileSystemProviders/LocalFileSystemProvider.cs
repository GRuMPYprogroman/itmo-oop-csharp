using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemProviders;

public class LocalFileSystemProvider : IFileSystemProvider
{
    public bool DirectoryExists(string path) => Directory.Exists(path);

    public bool FileExists(string path) => File.Exists(path);

    public IEnumerable<string> EnumerateDirectories(string path)
        => Directory.EnumerateDirectories(path);

    public IEnumerable<string> EnumerateFiles(string path)
        => Directory.EnumerateFiles(path);

    public string ReadAllText(string file) => File.ReadAllText(file);

    public void MoveFile(string sourceFile, string destinationDirectory)
    {
        string target = Path.Combine(destinationDirectory, Path.GetFileName(sourceFile));

        if (File.Exists(target))
            return;

        File.Move(sourceFile, target);
    }

    public void CopyFile(string sourceFile, string destinationDirectory)
    {
        string target = Path.Combine(destinationDirectory, Path.GetFileName(sourceFile));

        if (File.Exists(target))
            return;

        File.Copy(sourceFile, target);
    }

    public void DeleteFile(string file)
    {
        if (!File.Exists(file))
            return;

        File.Delete(file);
    }

    public void RenameFile(string file, string newName)
    {
        string? directory = Path.GetDirectoryName(file);

        if (string.IsNullOrEmpty(directory))
            return;

        string target = Path.Combine(directory, newName);

        if (File.Exists(target))
            return;

        File.Move(file, target);
    }
}