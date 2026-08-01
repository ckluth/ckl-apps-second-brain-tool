using CKL.Apps.SecondBrainTool.Contracts;
using CKL.Libs.ResultPattern;

namespace CKL.Apps.SecondBrainTool.Environment;

/// <inheritdoc cref="IBucketParentResolver" />
public sealed class BucketParentResolver : IBucketParentResolver
{
    // Never instantiated — the type only exists to carry the static, Result-native API below.
    private BucketParentResolver()
    {
    }

    /// <inheritdoc />
    public static Result<string> Resolve(string sourceFilePath, string rootFolderPath)
    {
        var containingFolder = Path.GetDirectoryName(Path.GetFullPath(sourceFilePath));
        if (containingFolder is null)
        {
            return Result<string>.Fail("source-file-path has no containing folder.");
        }

        var liesDirectlyInRoot = string.Equals(containingFolder, rootFolderPath, StringComparison.OrdinalIgnoreCase);
        return Result<string>.Success(liesDirectlyInRoot ? rootFolderPath : containingFolder);
    }
}
