using CKL.Libs.ResultPattern;

namespace CKL.Apps.SecondBrainTool.Contracts;

/// <summary>
/// The tool's first real command: creates a new bucket (a folder under "root", nestable) with an
/// <c>index.md</c> copied from <c>templates\index.template.md</c>.
/// </summary>
public interface ICreateNewBucketCommand
{
    /// <summary>
    /// Resolves where the new bucket belongs from <paramref name="sourceFilePath"/>, prompts
    /// interactively for its name (defaulting to the next free <c>new-bucket-NN</c>), then
    /// creates the folder and its <c>index.md</c>. Cancelling the name prompt (Escape) is a
    /// no-op success, per the menu's cancel-with-no-side-effect convention.
    /// </summary>
    static abstract Result Execute(string sourceFilePath, string currentLine, string selectedText);
}
