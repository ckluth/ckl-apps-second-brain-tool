namespace CKL.Apps.SecondBrainTool.Environment;

/// <summary>
/// One folder in the tree collected by <see cref="TargetFolderCollector"/>: its display name, its
/// path relative to root (root itself is <c>"."</c>), and its immediate subfolders — already in
/// alphabetical order — for <see cref="Menu.FolderTreeSelector"/> to navigate.
/// </summary>
public sealed record FolderNode(string Name, string RelativePath, IReadOnlyList<FolderNode> Children);
