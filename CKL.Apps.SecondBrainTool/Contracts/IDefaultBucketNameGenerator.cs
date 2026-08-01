namespace CKL.Apps.SecondBrainTool.Contracts;

/// <summary>
/// Computes the default name offered when prompting for a new bucket's folder name: a
/// <c>new-bucket-NN</c>-style name, using the next free number when a sibling bucket already
/// has that name.
/// </summary>
public interface IDefaultBucketNameGenerator
{
    /// <summary>
    /// Given the folder a new bucket will be created under, returns the default name to offer:
    /// <c>new-bucket-01</c>, or the next free <c>new-bucket-NN</c> number if that name is
    /// already taken by a sibling folder.
    /// </summary>
    static abstract string GenerateDefaultName(string parentFolderPath);
}
