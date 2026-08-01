using CKL.Apps.SecondBrainTool.Commands;
using CKL.Apps.SecondBrainTool.Menu;
using CKL.Libs.ResultPattern;

namespace CKL.Apps.SecondBrainTool;

internal static class Program
{
    private static int Main(string[] args)
    {
        var sourceFilePath = args.Length > 0 ? args[0] : "";
        var currentLine = args.Length > 1 ? args[1] : "";
        var selectedText = args.Length > 2 ? args[2] : "";

        PrintArguments(sourceFilePath, currentLine, selectedText);

        var commands = BuildCommands();
        PrintMenu(commands);

        var key = ConsoleKeyReader.ReadMenuKey();
        var command = MenuDispatcher.ResolveCommand(key, commands);
        if (command is null)
        {
            return 0;
        }

        return RunCommand(command, sourceFilePath, currentLine, selectedText);
    }

    private static IReadOnlyList<MenuCommand> BuildCommands() =>
    [
        new MenuCommand(1, "Echo", EchoCommand.Execute),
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
}
