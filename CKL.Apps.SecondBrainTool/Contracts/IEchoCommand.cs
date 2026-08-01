using CKL.Libs.ResultPattern;

namespace CKL.Apps.SecondBrainTool.Contracts;

/// <summary>
/// A stub command proving the argument-plumbing and dispatch mechanism end to end: it prints the
/// three fixed invocation arguments and always succeeds.
/// </summary>
public interface IEchoCommand
{
    /// <summary>Prints <paramref name="sourceFilePath"/>, <paramref name="currentLine"/>, and <paramref name="selectedText"/>.</summary>
    static abstract Result Execute(string sourceFilePath, string currentLine, string selectedText);
}
