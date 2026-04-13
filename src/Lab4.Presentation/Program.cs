using Itmo.ObjectOrientedProgramming.Lab4.Core.FilePrinters;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemProviders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Handlers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Sessions;
using Itmo.ObjectOrientedProgramming.Lab4.Core.TreePrinters;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Utilities;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation;

public class Program
{
    public static void Main(string[] args)
    {
        var output = new ConsoleOutput();

        var session = new FileSystemSession();
        var providerFactory = new FileSystemProviderFactory();

        var treeOptions = new TreeRenderingOptions();

        var treePrinter = new DirectoryTreePrinter(output, treeOptions);
        var consolePrinter = new ConsoleFilePrinter(output);

        var context = new CommandContext(session, providerFactory, treePrinter, consolePrinter, output);
        var parser = new CommandParser();

        ICommandHandler commandPipeline = new ChainBuilder()
            .AddHandler(new ConnectCommandHandler())
            .AddHandler(new DisconnectCommandHandler())
            .AddHandler(new DeleteFileCommandHandler())
            .AddHandler(new CopyFileCommandHandler())
            .AddHandler(new MoveFileCommandHandler())
            .AddHandler(new ListCatalogCommandHandler())
            .AddHandler(new ListFileCommandHandler())
            .AddHandler(new TreeGotoCommandHandler())
            .AddHandler(new RenameFileCommandHandler())
            .Build();

        output.WriteLine("File system shell. Type 'connect [system] [-m mode]' to start.");

        while (true)
        {
            string prompt = context.Session.IsConnected
                ? $"{context.Session.LocalPath}$ "
                : "not-connected$ ";

            output.Write(prompt);

            string? line = Console.ReadLine();
            if (line == null)
                break;

            if (string.IsNullOrWhiteSpace(line))
                continue;

            try
            {
                ParsedCommand parsed = parser.Parse(line) ?? new ParsedCommand(" ", " ", new List<string>(), new Dictionary<string, string?>());

                if (!string.IsNullOrEmpty(parsed.Verb))
                {
                    IMyCommand? command = commandPipeline.Handle(parsed);

                    if (command == null)
                        continue;

                    command.Execute(context);

                    if (command is BasicCommand cmd)
                    {
                        CommandResult result = cmd.Result;

                        if (result is CommandResult.Fail fail
                            && !string.IsNullOrEmpty(fail.Message))
                        {
                            output.WriteLine("Error: " + ((CommandResult.Fail)result).Message);
                        }
                        else if (result is CommandResult.Success success
                            && success.Message != null)
                        {
                            output.WriteLine(success.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                output.WriteLine("Error: " + ex.Message);
            }
        }
    }
}