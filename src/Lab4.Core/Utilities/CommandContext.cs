using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Utilities;

public class CommandContext
{
    public IFileSystemSession Session { get; }

    public IFileSystemProviderFactory ProviderFactory { get; }

    public IDirectoryTreePrinter TreePrinter { get; }

    public IFileContentPrinter FilePresenter { get; }

    public IOutput Output { get; }

    public CommandContext(
        IFileSystemSession session,
        IFileSystemProviderFactory providerFactory,
        IDirectoryTreePrinter treePrinter,
        IFileContentPrinter filePresenter,
        IOutput output)
    {
        Session = session;
        ProviderFactory = providerFactory;
        TreePrinter = treePrinter;
        FilePresenter = filePresenter;
        Output = output;
    }
}