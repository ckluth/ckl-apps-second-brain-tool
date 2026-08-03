using CKL.Libs.ResultPattern;

namespace CKL.Apps.SecondBrainTool.Contracts;

/// <summary>
/// The tool's first real command: creates a new bucket (a folder under "root", nestable) with
/// <c>_index.md</c> and <c>_main.md</c>, copied from <c>templates\index.template.md</c> and
/// <c>templates\main.template.md</c>, and inserts a back-link to the new bucket's <c>_main.md</c>
/// at the invoking line in <c>source-file-path</c>.
/// </summary>
public interface ICreateNewBucketCommand
{
    /// <summary>
    /// Resolves the bucket-creation environment from <paramref name="sourceFilePath"/>, lets the
    /// user pick the target folder (any folder under "root", including root itself; preselecting
    /// the bucket <paramref name="sourceFilePath"/> already lives in, or root when it doesn't live
    /// in one), prompts interactively for the new bucket's name (defaulting to the next free
    /// <c>new-bucket-NN</c> under the chosen target), then creates the folder and its
    /// <c>_index.md</c>/<c>_main.md</c>. On confirmation, inserts a back-link to the new bucket
    /// into <paramref name="sourceFilePath"/> at <paramref name="currentLine"/> and copies it to
    /// the clipboard. Cancelling either prompt (Escape) is a no-op success, per the menu's
    /// cancel-with-no-side-effect convention.
    /// </summary>
    static abstract Result Execute(string sourceFilePath, string currentLine, string selectedText);
}
