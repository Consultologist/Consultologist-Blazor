using Consultologist.Api.Tests.V31Source;
using Consultologist.Api.Workflow;
using Consultologist.PackageFormat;
using Consultologist.PackageFormat.V31;
using Microsoft.Extensions.Configuration;

namespace Consultologist.Api.Tests.V31Engine;

/// <summary>
/// #1503 (specVersion 31, area 06; part 09 §§ 1.3, 2.1), #1571: which spec versions the engine admits. The compiled-in
/// lists are 5–31 and this build has no preview versions, so any value of <c>WorkflowPackages__PreviewSpecVersions</c>
/// stops the host at startup, naming the setting and the value.
/// </summary>
public class SpecVersionAdmissionTests
{
    internal static SpecVersionAdmission With(string? preview) =>
        new(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["WorkflowPackages:PreviewSpecVersions"] = preview })
            .Build());

    private const string AlreadyAdmits =
        "WorkflowPackages__PreviewSpecVersions lists '{0}', which this build already admits; this build has no preview versions, so remove the setting.";

    private const string DoesNotImplement =
        "WorkflowPackages__PreviewSpecVersions lists '{0}', which this build doesn't implement; this build has no preview versions, so remove the setting.";

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void WithNoSetting_TheEngineAdmits5To31(string? preview)
    {
        foreach (var admission in new[] { With(preview), new SpecVersionAdmission(new ConfigurationBuilder().Build()) })
        {
            Assert.True(admission.Admits(5));
            Assert.True(admission.Admits(30));
            Assert.True(admission.Admits(31));
            Assert.True(admission.Runs31);
            Assert.False(admission.Admits(4));
            Assert.False(admission.Admits(32));
            Assert.Empty(admission.Preview);
        }
    }

    [Theory]
    [InlineData("31", "31")]
    [InlineData(" 31 ", "31")]
    [InlineData("30", "30")]
    [InlineData("30,31", "30")]
    public void AListedVersionTheBuildAdmits_StopsTheHost_AndSaysToRemoveTheSetting(string preview, string offending)
    {
        var thrown = Assert.Throws<InvalidOperationException>(() => With(preview));

        Assert.Equal(string.Format(System.Globalization.CultureInfo.InvariantCulture, AlreadyAdmits, offending), thrown.Message);
    }

    [Fact]
    public void AListedVersionTheBuildDoesNotImplement_StopsTheHost()
    {
        var thrown = Assert.Throws<InvalidOperationException>(() => With("32"));

        Assert.Equal(string.Format(System.Globalization.CultureInfo.InvariantCulture, DoesNotImplement, "32"), thrown.Message);
    }

    [Theory]
    [InlineData("x", "x")]
    [InlineData("31;", "31;")]
    [InlineData("-1", "-1")]
    public void AMalformedOrUnimplementedValue_StopsTheHost(string preview, string offending)
    {
        var thrown = Assert.Throws<InvalidOperationException>(() => With(preview));

        Assert.Contains("WorkflowPackages__PreviewSpecVersions", thrown.Message, StringComparison.Ordinal);
        Assert.Contains($"'{offending}'", thrown.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("3.1")]
    public void AnEntryThatIsNotASpecVersion_StopsTheHost_AndSaysToRemoveTheSetting(string preview)
    {
        var thrown = Assert.Throws<InvalidOperationException>(() => With(preview));

        Assert.Equal(
            $"WorkflowPackages__PreviewSpecVersions lists '{preview}', which is not a spec version; this build has no preview versions, so remove the setting.",
            thrown.Message);
    }

    [Theory]
    [InlineData(32)]
    [InlineData(4)]
    public void NotSupported_ListsTheVersionsTo31(int specVersion)
    {
        // S09-001's row names 31, the version it was written for; the version refused here is 4 or 32
        var sentence = With(null).NotSupported(specVersion);

        Assert.Equal(
            $"specVersion {specVersion} is not supported: this engine accepts specVersion {WorkflowPackageValidator.DescribeAcceptedSpecVersions()} (pre-v5 packages are archived; see registry-operations.md).",
            sentence);
        Assert.StartsWith($"specVersion {specVersion} is not supported: this engine accepts specVersion 5, 6, ", sentence, StringComparison.Ordinal);
        Assert.EndsWith(", 28, 29, 30 or 31 (pre-v5 packages are archived; see registry-operations.md).", sentence, StringComparison.Ordinal);
    }

    [Fact]
    public void NotSupported_IsS09001sRow()
    {
        // The row's template is written for 31 ("specVersion 31 is not supported: … <list> …"): only <list> is a placeholder
        V31Contract.AssertSentence(new SourceRefusal("S09-001", With(null).NotSupported(31), ""));
    }

    [Fact]
    public void TheCompiledInSets_Hold31_AndNoVersionIsAPreview()
    {
        Assert.Contains(31, WorkflowPackageValidator.AcceptedSpecVersions);
        Assert.Contains(31, WorkflowPackageStore.SupportedSpecVersions);
        Assert.Empty(SpecVersionAdmission.Implemented);
    }
}
