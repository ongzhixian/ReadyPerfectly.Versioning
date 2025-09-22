namespace ReadyPerfectly.Versioning.Tests;

[TestClass]
public class SemanticVersionTests
{
    [TestMethod]
    public void Parse_ValidVersionWithoutPreReleaseOrBuild()
    {
        var version = SemanticVersion.Parse("1.2.3");

        Assert.AreEqual(1, version.Major);
        Assert.AreEqual(2, version.Minor);
        Assert.AreEqual(3, version.Patch);
        Assert.IsNull(version.PreRelease);
        Assert.IsNull(version.BuildMetadata);
    }

    [TestMethod]
    public void Parse_ValidVersionWithPreRelease()
    {
        var version = SemanticVersion.Parse("1.2.3-alpha.1");

        Assert.AreEqual("alpha.1", version.PreRelease);
        Assert.IsNull(version.BuildMetadata);
    }

    [TestMethod]
    public void Parse_ValidVersionWithBuildMetadata()
    {
        var version = SemanticVersion.Parse("1.2.3+build.456");

        Assert.AreEqual("build.456", version.BuildMetadata);
        Assert.IsNull(version.PreRelease);
    }

    [TestMethod]
    public void Parse_ValidVersionWithPreReleaseAndBuild()
    {
        var version = SemanticVersion.Parse("1.2.3-beta+exp.sha.5114f85");

        Assert.AreEqual("beta", version.PreRelease);
        Assert.AreEqual("exp.sha.5114f85", version.BuildMetadata);
    }

    [TestMethod]
    [ExpectedException(typeof(FormatException))]
    public void Parse_InvalidVersion_ThrowsFormatException()
    {
        SemanticVersion.Parse("invalid.version");
    }

    [TestMethod]
    public void CompareTo_ReleaseVsPreRelease()
    {
        var release = SemanticVersion.Parse("1.0.0");
        var prerelease = SemanticVersion.Parse("1.0.0-alpha");

        Assert.IsTrue(release.CompareTo(prerelease) > 0);
    }

    [TestMethod]
    public void CompareTo_PreReleaseOrdering()
    {
        var alpha = SemanticVersion.Parse("1.0.0-alpha");
        var beta = SemanticVersion.Parse("1.0.0-beta");

        Assert.IsTrue(alpha.CompareTo(beta) < 0);
    }

    [TestMethod]
    public void CompareTo_NumericPreReleaseOrdering()
    {
        var v1 = SemanticVersion.Parse("1.0.0-alpha.1");
        var v2 = SemanticVersion.Parse("1.0.0-alpha.2");

        Assert.IsTrue(v1.CompareTo(v2) < 0);
    }

    [TestMethod]
    public void ToString_FormatsCorrectly()
    {
        var version = new SemanticVersion(1, 2, 3, "rc.1", "build.789");

        Assert.AreEqual("1.2.3-rc.1+build.789", version.ToString());
    }
}
