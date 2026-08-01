using CKL.Libs.ResultPattern;

namespace CKL.Apps.SecondBrainTool.Contracts;

/// <summary>
/// Resolves the "root" folder a given <c>source-file-path</c> lives under, per the
/// root-folder-concept: Visual Studio is opened on a folder that has a subfolder named
/// "root" by convention, and every command must be rejected before it runs when
/// <c>source-file-path</c> does not resolve inside it.
/// </summary>
public interface IRootResolver
{
    /// <summary>
    /// Walks up from <paramref name="sourceFilePath"/>'s containing folder looking for an
    /// ancestor directory literally named "root". Returns its full path on success; a
    /// plain-message <see cref="Result{TValue}"/> failure when no such ancestor exists.
    /// </summary>
    static abstract Result<string> Resolve(string sourceFilePath);
}
