using CKL.Apps.SecondBrainTool.Environment;
using NUnit.Framework;

namespace CKL.Apps.SecondBrainTool.Tests;

[TestFixture]
public class TargetFolderCollectorTests
{
    private string _sandboxPath = "";
    private string _rootPath = "";

    [SetUp]
    public void SetUp()
    {
        _sandboxPath = Path.Combine(Path.GetTempPath(), "sbt-target-folder-tests-" + Guid.NewGuid().ToString("N"));
        _rootPath = Path.Combine(_sandboxPath, "root");
        Directory.CreateDirectory(_rootPath);
    }

    [TearDown]
    public void TearDown()
    {
        Directory.Delete(_sandboxPath, recursive: true);
    }

    [Test]
    public void CollectFolderTree_RootWithNoSubfolders_ReturnsRootNodeWithNoChildren()
    {
        var result = TargetFolderCollector.CollectFolderTree(_rootPath);

        Assert.That(result.RelativePath, Is.EqualTo("."));
        Assert.That(result.Name, Is.EqualTo("root"));
        Assert.That(result.Children, Is.Empty);
    }

    [Test]
    public void CollectFolderTree_NestedBuckets_BuildsTreeWithChildrenInAlphabeticalOrder()
    {
        Directory.CreateDirectory(Path.Combine(_rootPath, "bucket-01", "sub-02", "bbb"));
        Directory.CreateDirectory(Path.Combine(_rootPath, "bucket-01", "sub-02", "aaa"));
        Directory.CreateDirectory(Path.Combine(_rootPath, "bucket-01", "sub-01"));
        Directory.CreateDirectory(Path.Combine(_rootPath, "bucket-02", "sub-04"));
        Directory.CreateDirectory(Path.Combine(_rootPath, "bucket-03", "sub-01"));

        var root = TargetFolderCollector.CollectFolderTree(_rootPath);

        Assert.That(root.Children.Select(c => c.Name), Is.EqualTo(new[] { "bucket-01", "bucket-02", "bucket-03" }));

        var bucket01 = root.Children[0];
        Assert.That(bucket01.RelativePath, Is.EqualTo("bucket-01"));
        Assert.That(bucket01.Children.Select(c => c.Name), Is.EqualTo(new[] { "sub-01", "sub-02" }));

        var sub02 = bucket01.Children[1];
        Assert.That(sub02.RelativePath, Is.EqualTo(Path.Combine("bucket-01", "sub-02")));
        Assert.That(sub02.Children.Select(c => c.Name), Is.EqualTo(new[] { "aaa", "bbb" }));
        Assert.That(sub02.Children[0].RelativePath, Is.EqualTo(Path.Combine("bucket-01", "sub-02", "aaa")));

        var bucket02 = root.Children[1];
        Assert.That(bucket02.Children.Select(c => c.RelativePath), Is.EqualTo(new[] { Path.Combine("bucket-02", "sub-04") }));

        var bucket03 = root.Children[2];
        Assert.That(bucket03.Children.Select(c => c.RelativePath), Is.EqualTo(new[] { Path.Combine("bucket-03", "sub-01") }));
    }

    [Test]
    public void CollectFolderTree_WithExcludeFolderNames_SkipsMatchingFolders_AndDoesNotRecurseIntoThem()
    {
        Directory.CreateDirectory(Path.Combine(_rootPath, "bucket-01"));
        Directory.CreateDirectory(Path.Combine(_rootPath, ".vs", "nested"));
        Directory.CreateDirectory(Path.Combine(_rootPath, "ref", "nested"));

        var root = TargetFolderCollector.CollectFolderTree(_rootPath, [".vs", "ref"]);

        Assert.That(root.Children.Select(c => c.Name), Is.EqualTo(new[] { "bucket-01" }));
    }

    [Test]
    public void CollectFolderTree_WithExcludeFolderNames_MatchesCaseInsensitively()
    {
        Directory.CreateDirectory(Path.Combine(_rootPath, ".VS"));

        var root = TargetFolderCollector.CollectFolderTree(_rootPath, [".vs"]);

        Assert.That(root.Children, Is.Empty);
    }

    [Test]
    public void CollectFolderTree_WithoutExcludeFolderNames_ReturnsEveryFolder()
    {
        Directory.CreateDirectory(Path.Combine(_rootPath, ".vs"));
        Directory.CreateDirectory(Path.Combine(_rootPath, "bucket-01"));

        var root = TargetFolderCollector.CollectFolderTree(_rootPath);

        Assert.That(root.Children.Select(c => c.Name), Is.EqualTo(new[] { ".vs", "bucket-01" }));
    }
}
