using CKL.Apps.SecondBrainTool.Contracts;

namespace CKL.Apps.SecondBrainTool.Environment;

/// <inheritdoc cref="ITargetFolderCollector" />
public sealed class TargetFolderCollector : ITargetFolderCollector
{
    // Never instantiated — the type only exists to carry the static API below.
    private TargetFolderCollector()
    {
    }

    /// <inheritdoc cref="ITargetFolderCollector.CollectFolderTree(string)" />
    public static FolderNode CollectFolderTree(string rootFolderPath) =>
        CollectFolderTree(rootFolderPath, Enumerable.Empty<string>());

    /// <inheritdoc cref="ITargetFolderCollector.CollectFolderTree(string, IEnumerable{string})" />
    public static FolderNode CollectFolderTree(string rootFolderPath, IEnumerable<string> excludeFolderNames)
    {
        var excludeSet = new HashSet<string>(excludeFolderNames, StringComparer.OrdinalIgnoreCase);
        return BuildNode(rootFolderPath, rootFolderPath, excludeSet);
    }

    private static FolderNode BuildNode(string rootFolderPath, string folderPath, HashSet<string> excludeFolderNames)
    {
        var name = string.Equals(folderPath, rootFolderPath, StringComparison.OrdinalIgnoreCase)
            ? Path.GetFileName(folderPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar))
            : Path.GetFileName(folderPath);
        if (string.IsNullOrEmpty(name))
        {
            name = folderPath; // e.g. a drive root like "C:\"
        }

        var relativePath = Path.GetRelativePath(rootFolderPath, folderPath);
        var children = CollectChildren(rootFolderPath, folderPath, excludeFolderNames);

        return new FolderNode(name, relativePath, children);
    }

    /// <summary>
    /// Lists <paramref name="folderPath"/>'s immediate, non-excluded subfolders as fully built
    /// child nodes. A folder that can no longer be listed — access denied, or removed between
    /// being listed by its parent and enumerated here — is treated as having no children rather
    /// than failing the whole scan; this mirrors the prior-art picker's identical handling and,
    /// like it, isn't further unit-tested, since deterministically simulating an OS-level
    /// access-denied or delete-mid-scan race isn't practical in a portable test.
    /// </summary>
    private static List<FolderNode> CollectChildren(string rootFolderPath, string folderPath, HashSet<string> excludeFolderNames)
    {
        try
        {
            return Directory.EnumerateDirectories(folderPath)
                .Where(subfolderPath => !excludeFolderNames.Contains(Path.GetFileName(subfolderPath)))
                .OrderBy(subfolderPath => subfolderPath, StringComparer.OrdinalIgnoreCase)
                .Select(subfolderPath => BuildNode(rootFolderPath, subfolderPath, excludeFolderNames))
                .ToList();
        }
        catch (UnauthorizedAccessException)
        {
            return [];
        }
        catch (DirectoryNotFoundException)
        {
            return [];
        }
    }
}
