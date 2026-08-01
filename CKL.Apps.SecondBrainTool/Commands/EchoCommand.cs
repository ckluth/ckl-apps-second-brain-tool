using CKL.Apps.SecondBrainTool.Contracts;
using CKL.Libs.ResultPattern;

namespace CKL.Apps.SecondBrainTool.Commands;

/// <inheritdoc cref="IEchoCommand" />
public sealed class EchoCommand : IEchoCommand
{
    // Never instantiated — the type only exists to carry the static, Result-native API below.
    private EchoCommand()
    {
    }

    /// <inheritdoc />
    public static Result Execute(string sourceFilePath, string currentLine, string selectedText)
    {
        Console.WriteLine($"source-file-path: {sourceFilePath}");
        Console.WriteLine($"currentLine: {currentLine}");
        Console.WriteLine($"selectedText: {selectedText}");
        return Result.Success;
    }
}
