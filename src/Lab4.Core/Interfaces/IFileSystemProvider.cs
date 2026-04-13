namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

// Абстракция конкретной ФС
public interface IFileSystemProvider
{
    bool DirectoryExists(string path);

    bool FileExists(string path);

    IEnumerable<string> EnumerateDirectories(string path);

    IEnumerable<string> EnumerateFiles(string path);

    string ReadAllText(string file);

    void MoveFile(string sourceFile, string destinationDirectory);

    void CopyFile(string sourceFile, string destinationDirectory);

    void DeleteFile(string file);

    void RenameFile(string file, string newName);
}