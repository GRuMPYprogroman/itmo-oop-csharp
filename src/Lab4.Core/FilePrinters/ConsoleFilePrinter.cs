using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FilePrinters;

public class ConsoleFilePrinter : IFileContentPrinter
{
    private readonly IOutput _output;

    public ConsoleFilePrinter(IOutput output)
    {
        _output = output;
    }

    public void ShowContent(string content, string mode)
    {
        mode = mode.ToLowerInvariant();

        if (mode != "console")
            return;

        _output.WriteLine(content);
    }
}