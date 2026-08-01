using CKL.Apps.SecondBrainTool.Contracts;
using CKL.Libs.ResultPattern;

namespace CKL.Apps.SecondBrainTool.Environment;

/// <inheritdoc cref="IRootResolver" />
public sealed class RootResolver : IRootResolver
{
    // Never instantiated — the type only exists to carry the static, Result-native API below.
    private RootResolver()
    {
    }

    /// <inheritdoc />
    public static Result<string> Resolve(string sourceFilePath)
    {
        if (string.IsNullOrWhiteSpace(sourceFilePath))
        {
            return Result<string>.Fail("source-file-path must not be empty.");
        }

        var containingFolder = Path.GetDirectoryName(Path.GetFullPath(sourceFilePath));
        var rootFolder = FindRootAncestor(containingFolder);

        return rootFolder is null
            ? Result<string>.Fail("source-file-path must be inside the 'root' folder.")
            : Result<string>.Success(rootFolder.FullName);
    }

    private static DirectoryInfo? FindRootAncestor(string? startFolder)
    {
        for (var directory = startFolder is null ? null : new DirectoryInfo(startFolder);
             directory is not null;
             directory = directory.Parent)
        {
            if (directory.Name == "root")
            {
                return directory;
            }
        }

        return null;
    }
}
