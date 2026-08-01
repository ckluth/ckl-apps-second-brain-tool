using CKL.Apps.SecondBrainTool.Environment;
using NUnit.Framework;

namespace CKL.Apps.SecondBrainTool.Tests;

[TestFixture]
public class RootResolverTests
{
    private string _sandboxPath = "";

    [SetUp]
    public void SetUp()
    {
        _sandboxPath = Path.Combine(Path.GetTempPath(), "sbt-root-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_sandboxPath);
    }

    [TearDown]
    public void TearDown()
    {
        Directory.Delete(_sandboxPath, recursive: true);
    }

    [Test]
    public void Resolve_FileDirectlyInRoot_ReturnsRootPath()
    {
        var rootPath = Path.Combine(_sandboxPath, "root");
        Directory.CreateDirectory(rootPath);
        var filePath = Path.Combine(rootPath, "note.md");

        var result = RootResolver.Resolve(filePath);

        Assert.That(result.Succeeded, Is.True);
        Assert.That(result.Value, Is.EqualTo(rootPath));
    }

    [Test]
    public void Resolve_FileInNestedBucketUnderRoot_ReturnsRootPath()
    {
        var rootPath = Path.Combine(_sandboxPath, "root");
        var bucketPath = Path.Combine(rootPath, "projects", "ckl-builder");
        Directory.CreateDirectory(bucketPath);
        var filePath = Path.Combine(bucketPath, "index.md");

        var result = RootResolver.Resolve(filePath);

        Assert.That(result.Succeeded, Is.True);
        Assert.That(result.Value, Is.EqualTo(rootPath));
    }

    [Test]
    public void Resolve_FileOutsideRoot_ReturnsFailure()
    {
        var otherPath = Path.Combine(_sandboxPath, "not-root", "note.md");

        var result = RootResolver.Resolve(otherPath);

        Assert.That(result.Succeeded, Is.False);
        Assert.That(result.ErrorMessage, Does.Contain("'root'"));
    }

    [Test]
    public void Resolve_EmptySourceFilePath_ReturnsFailure()
    {
        var result = RootResolver.Resolve("");

        Assert.That(result.Succeeded, Is.False);
    }
}
