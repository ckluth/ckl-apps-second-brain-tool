using CKL.Apps.SecondBrainTool.Contracts;
using CKL.Libs.ResultPattern;

namespace CKL.Apps.SecondBrainTool.Environment;

/// <inheritdoc cref="ITemplatesResolver" />
public sealed class TemplatesResolver : ITemplatesResolver
{
    // Never instantiated — the type only exists to carry the static, Result-native API below.
    private TemplatesResolver()
    {
    }

    /// <inheritdoc />
    public static Result<string> Resolve(string rootFolderPath)
    {
        var rootParent = new DirectoryInfo(rootFolderPath).Parent;
        if (rootParent is null)
        {
            return Result<string>.Fail("'root' folder has no parent folder to hold a sibling 'templates' folder.");
        }

        var templatesPath = Path.Combine(rootParent.FullName, "templates");
        return Directory.Exists(templatesPath)
            ? Result<string>.Success(templatesPath)
            : Result<string>.Fail("'templates' folder must exist as a sibling of 'root'.");
    }
}
