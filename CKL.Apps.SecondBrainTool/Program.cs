using CKL.Apps.SecondBrainTool.Commands;
using CKL.Apps.SecondBrainTool.Environment;
using CKL.Apps.SecondBrainTool.Menu;
using CKL.Libs.ResultPattern;

namespace CKL.Apps.SecondBrainTool;

internal static class Program
{
    private static int Main(string[] args)
    {
        // Enables the tree-glyph/emoji rendering FolderTreeSelector's interactive picker uses
        // (mirroring its prior art's Program.cs); harmless when redirected — the encoded bytes
        // just flow through the pipe instead of a real console.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var sourceFilePath = args.Length > 0 ? args[0] : "";
        var currentLine = args.Length > 1 ? args[1] : "";
        var selectedText = args.Length > 2 ? args[2] : "";

        var environment = ValidateEnvironment(sourceFilePath);
        if (!environment.Succeeded)
        {
            Console.Error.WriteLine(environment.ErrorMessage);
            return 1;
        }

        PrintArguments(sourceFilePath, currentLine, selectedText);

        var commands = BuildCommands();
        PrintMenu(commands);

        var key = ConsoleKeyReader.ReadMenuKey();
        var command = MenuDispatcher.ResolveCommand(key, commands);
        if (command is null)
        {
            return 0;
        }

        var exitCode = RunCommand(command, sourceFilePath, currentLine, selectedText);
        Pause();
        return exitCode;
    }

    private static Result<(string RootPath, string TemplatesPath)> ValidateEnvironment(string sourceFilePath)
    {
        var rootResult = RootResolver.Resolve(sourceFilePath);
        if (!rootResult.Succeeded)
        {
            return rootResult.ToResult<(string RootPath, string TemplatesPath)>();
        }

        var templatesResult = TemplatesResolver.Resolve(rootResult.Value);
        if (!templatesResult.Succeeded)
        {
            return templatesResult.ToResult<(string RootPath, string TemplatesPath)>();
        }

        return (rootResult.Value, templatesResult.Value);
    }

    private static IReadOnlyList<MenuCommand> BuildCommands() =>
    [
        new MenuCommand(1, "Create new bucket", CreateNewBucketCommand.Execute),
    ];

    private static int RunCommand(MenuCommand command, string sourceFilePath, string currentLine, string selectedText)
    {
        Console.WriteLine();
        var result = command.Execute(sourceFilePath, currentLine, selectedText);
        if (!result.Succeeded)
        {
            Console.Error.WriteLine(result.ErrorMessage);
            Console.Error.WriteLine(result.CallStackAsString);
            return 1;
        }

        return 0;
    }

    private static void PrintArguments(string sourceFilePath, string currentLine, string selectedText)
    {
        Console.Write("source-file-path: ");
        WriteCyanLine(sourceFilePath);
        Console.Write("currentLine: ");
        WriteCyanLine(currentLine);
        Console.Write("selectedText: ");
        WriteCyanLine(selectedText);
        Console.WriteLine();
    }

    private static void PrintMenu(IReadOnlyList<MenuCommand> commands)
    {
        foreach (var command in commands)
        {
            Console.WriteLine($"{command.Number}. {command.Title}");
        }

        Console.WriteLine();
        Console.WriteLine("Cancel with ESC");
    }

    private static void WriteCyanLine(string text)
    {
        var previous = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(text);
        Console.ForegroundColor = previous;
    }

    private static void Pause()
    {
        // Keeps the console window open after a dispatched command runs (e.g. when launched from
        // Visual Studio External Tools, which closes the window the instant the process exits) —
        // mirroring mark-flow.cs's Pause(). Skipped when input is redirected so tests/scripts don't
        // block waiting for a key that will never come.
        if (Console.IsInputRedirected)
        {
            return;
        }

        Console.WriteLine();
        Console.Write("[PRESS ANY KEY FOR EXIT]");
        Console.ReadKey(intercept: true);
    }
}
