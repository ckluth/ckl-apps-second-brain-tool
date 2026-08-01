using CKL.Apps.SecondBrainTool.Environment;
using NUnit.Framework;

namespace CKL.Apps.SecondBrainTool.Tests;

[TestFixture]
public class BucketParentResolverTests
{
    private string _sandboxPath = "";

    [SetUp]
    public void SetUp()
    {
        _sandboxPath = Path.Combine(Path.GetTempPath(), "sbt-bucket-parent-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_sandboxPath);
    }

    [TearDown]
    public void TearDown()
    {
        Directory.Delete(_sandboxPath, recursive: true);
    }

    [Test]
    public void Resolve_FileDirectlyInRoot_ReturnsRootAsParent()
    {
        var rootPath = Path.Combine(_sandboxPath, "root");
        Directory.CreateDirectory(rootPath);
        var filePath = Path.Combine(rootPath, "note.md");

        var result = BucketParentResolver.Resolve(filePath, rootPath);

        Assert.That(result.Succeeded, Is.True);
        Assert.That(result.Value, Is.EqualTo(rootPath));
    }

    [Test]
    public void Resolve_FileInNestedBucket_ReturnsThatBucketAsParent()
    {
        var rootPath = Path.Combine(_sandboxPath, "root");
        var bucketPath = Path.Combine(rootPath, "projects");
        Directory.CreateDirectory(bucketPath);
        var filePath = Path.Combine(bucketPath, "index.md");

        var result = BucketParentResolver.Resolve(filePath, rootPath);

        Assert.That(result.Succeeded, Is.True);
        Assert.That(result.Value, Is.EqualTo(bucketPath));
    }

    [Test]
    public void Resolve_FileInDeeplyNestedBucket_ReturnsImmediateBucketAsParent_NotRoot()
    {
        var rootPath = Path.Combine(_sandboxPath, "root");
        var bucketPath = Path.Combine(rootPath, "projects", "ckl-builder");
        Directory.CreateDirectory(bucketPath);
        var filePath = Path.Combine(bucketPath, "index.md");

        var result = BucketParentResolver.Resolve(filePath, rootPath);

        Assert.That(result.Succeeded, Is.True);
        Assert.That(result.Value, Is.EqualTo(bucketPath));
        Assert.That(result.Value, Is.Not.EqualTo(rootPath));
    }
}
