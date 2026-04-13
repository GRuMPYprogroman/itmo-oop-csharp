using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab2.External;

public abstract class Formatter
{
    public abstract void WriteHeader(Message message);

    public abstract void WriteBody(Message message);

    protected string FormatToMarkdown(string message)
    {
        var sb = new StringBuilder();
        sb.AppendLine("# " + message);
        sb.AppendLine("---");
        return sb.ToString();
    }
}