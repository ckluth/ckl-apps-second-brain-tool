using CKL.Apps.SecondBrainTool.Environment;

namespace CKL.Apps.SecondBrainTool.Contracts;

/// <summary>
/// Enumerates every folder under "root" as a candidate bucket-creation target.
/// </summary>
public interface ITargetFolderCollector
{
    /// <summary>
    /// Recursively collects every folder under <paramref name="rootFolderPath"/> into a
    /// <see cref="FolderNode"/> tree — root itself is the returned node (<c>RelativePath</c>
    /// <c>"."</c>), its subfolders are its <c>Children</c>, each in alphabetical order — for
    /// <see cref="Menu.FolderTreeSelector"/> to navigate as a candidate bucket-creation target.
    /// Equivalent to calling <see cref="CollectFolderTree(string, IEnumerable{string})"/> with an
    /// empty exclude set.
    /// </summary>
    static abstract FolderNode CollectFolderTree(string rootFolderPath);

    /// <summary>
    /// As <see cref="CollectFolderTree(string)"/>, but a folder whose name (case-insensitive)
    /// matches an entry in <paramref name="excludeFolderNames"/> is skipped entirely — neither
    /// listed as a child nor recursed into (e.g. <c>".git"</c>, <c>".vs"</c>). A folder that can't
    /// be listed (access denied, or removed between being listed and recursed into) is treated as
    /// childless rather than failing the whole scan.
    /// </summary>
    static abstract FolderNode CollectFolderTree(string rootFolderPath, IEnumerable<string> excludeFolderNames);
}
