using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab2.External;

public class ConsoleFormatter : Formatter
{
    public override void WriteHeader(Message message)
    {
        Console.WriteLine(FormatToMarkdown(message.Header));
    }

    public override void WriteBody(Message message)
    {
        var markdown = new StringBuilder();

        markdown.AppendLine("# " + message.Body);
        markdown.AppendLine("---");

        Console.WriteLine(FormatToMarkdown(message.Body));
    }
}