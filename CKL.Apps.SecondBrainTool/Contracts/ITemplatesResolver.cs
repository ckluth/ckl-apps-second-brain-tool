using CKL.Libs.ResultPattern;

namespace CKL.Apps.SecondBrainTool.Contracts;

/// <summary>
/// Resolves the "templates" folder that must exist as a sibling of the "root" folder, per the
/// templates concept: its absence is a startup failure, checked before any command runs.
/// </summary>
public interface ITemplatesResolver
{
    /// <summary>
    /// Given the resolved "root" folder's full path, returns the full path of the sibling
    /// "templates" folder on success; a plain-message <see cref="Result{TValue}"/> failure when
    /// it doesn't exist.
    /// </summary>
    static abstract Result<string> Resolve(string rootFolderPath);
}
