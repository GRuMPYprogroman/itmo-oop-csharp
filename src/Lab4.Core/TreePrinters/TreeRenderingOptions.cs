using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.TreePrinters;

public class TreeRenderingOptions : IRenderingOptions
{
    public string DirectoryPrefix => "[D] ";

    public string FilePrefix => "[F] ";

    public string Indent => "    ";

    public string Branch => "|-- ";

    public string LastBranch => "'-- ";

    public string Vertical => "|    ";
}