using CKL.Apps.SecondBrainTool.Contracts;

namespace CKL.Apps.SecondBrainTool.Environment;

/// <inheritdoc cref="IDefaultBucketNameGenerator" />
public sealed class DefaultBucketNameGenerator : IDefaultBucketNameGenerator
{
    private const string Prefix = "new-bucket-";

    // Never instantiated — the type only exists to carry the static API below.
    private DefaultBucketNameGenerator()
    {
    }

    /// <inheritdoc />
    public static string GenerateDefaultName(string parentFolderPath)
    {
        var existingNames = GetExistingSiblingNames(parentFolderPath);

        for (var number = 1; ; number++)
        {
            var candidate = $"{Prefix}{number:D2}";
            if (!existingNames.Contains(candidate))
            {
                return candidate;
            }
        }
    }

    private static HashSet<string> GetExistingSiblingNames(string parentFolderPath)
    {
        if (!Directory.Exists(parentFolderPath))
        {
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }

        return Directory.GetDirectories(parentFolderPath)
            .Select(Path.GetFileName)
            .OfType<string>()
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }
}
