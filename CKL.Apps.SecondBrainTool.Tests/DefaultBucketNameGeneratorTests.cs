using CKL.Apps.SecondBrainTool.Environment;
using NUnit.Framework;

namespace CKL.Apps.SecondBrainTool.Tests;

[TestFixture]
public class DefaultBucketNameGeneratorTests
{
    private string _sandboxPath = "";

    [SetUp]
    public void SetUp()
    {
        _sandboxPath = Path.Combine(Path.GetTempPath(), "sbt-default-name-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_sandboxPath);
    }

    [TearDown]
    public void TearDown()
    {
        Directory.Delete(_sandboxPath, recursive: true);
    }

    [Test]
    public void GenerateDefaultName_NoSiblingBuckets_ReturnsNewBucket01()
    {
        var name = DefaultBucketNameGenerator.GenerateDefaultName(_sandboxPath);

        Assert.That(name, Is.EqualTo("new-bucket-01"));
    }

    [Test]
    public void GenerateDefaultName_OneCollision_ReturnsNewBucket02()
    {
        Directory.CreateDirectory(Path.Combine(_sandboxPath, "new-bucket-01"));

        var name = DefaultBucketNameGenerator.GenerateDefaultName(_sandboxPath);

        Assert.That(name, Is.EqualTo("new-bucket-02"));
    }

    [Test]
    public void GenerateDefaultName_SeveralCollisions_ReturnsNextFreeNumber()
    {
        Directory.CreateDirectory(Path.Combine(_sandboxPath, "new-bucket-01"));
        Directory.CreateDirectory(Path.Combine(_sandboxPath, "new-bucket-02"));
        Directory.CreateDirectory(Path.Combine(_sandboxPath, "new-bucket-03"));

        var name = DefaultBucketNameGenerator.GenerateDefaultName(_sandboxPath);

        Assert.That(name, Is.EqualTo("new-bucket-04"));
    }

    [Test]
    public void GenerateDefaultName_ParentFolderDoesNotExistYet_ReturnsNewBucket01()
    {
        var notYetCreatedParent = Path.Combine(_sandboxPath, "does-not-exist");

        var name = DefaultBucketNameGenerator.GenerateDefaultName(notYetCreatedParent);

        Assert.That(name, Is.EqualTo("new-bucket-01"));
    }
}
