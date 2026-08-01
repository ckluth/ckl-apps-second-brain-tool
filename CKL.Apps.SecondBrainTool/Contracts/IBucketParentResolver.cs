using CKL.Libs.ResultPattern;

namespace CKL.Apps.SecondBrainTool.Contracts;

/// <summary>
/// Resolves the parent folder a new bucket should be created under, per the bucket concept: if
/// <c>source-file-path</c> resolves directly inside "root", the new bucket is a subfolder of
/// "root" itself; otherwise it is a sub-bucket of the bucket <c>source-file-path</c> already
/// lives in.
/// </summary>
public interface IBucketParentResolver
{
    /// <summary>
    /// Given the already-resolved <paramref name="sourceFilePath"/> and "root" folder path,
    /// returns the full path of the folder a new bucket should be created under.
    /// </summary>
    static abstract Result<string> Resolve(string sourceFilePath, string rootFolderPath);
}
