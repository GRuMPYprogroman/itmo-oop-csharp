using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab2.External;

public class FileFormatter : Formatter
{
    private readonly string _filePath;

    public FileFormatter(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Invalid file path", nameof(filePath));

        _filePath = filePath;
    }

    public override void WriteHeader(Message message)
    {
        File.AppendAllText(_filePath, FormatToMarkdown(message.Header), Encoding.UTF8);
    }

    public override void WriteBody(Message message)
    {
        File.AppendAllText(_filePath, FormatToMarkdown(message.Body), Encoding.UTF8);
    }
}
