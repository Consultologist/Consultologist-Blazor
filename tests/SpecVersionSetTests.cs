using System.Text.Json.Nodes;
using Consultologist.Api.Workflow;

using Consultologist.PackageFormat;
namespace Consultologist.Api.Tests;

/// <summary>
/// #376: the set of specVersions this engine deals in was written out four
/// times — an array in the store, a pattern match plus an English sentence in
/// the validator, a floor in WorkflowPackagePicker and a ceiling in
/// Templates — with no compiler anywhere that would notice them drifting.
///
/// It is now also a published artifact: consultologist-package-format's
/// spec-versions.json, vendored here as a submodule. These hold the two
/// in-engine copies against each other and against that document.
///
/// Read off the submodule rather than fetched from the registry on purpose: a
/// network call here would make the suite that gates every merge fail when the
/// network does, to learn a fact that is checked into this very tree.
/// </summary>
public class SpecVersionSetTests
{
    private static JsonNode PublishedSpecVersions()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "Consultologist.sln")))
        {
            dir = dir.Parent;
        }

        var path = Path.Combine(
            dir!.FullName, "external", "consultologist-package-format", "spec-versions.json");

        Assert.True(
            File.Exists(path),
            $"{path} is missing — the submodule is not checked out (git submodule update --init).");

        return JsonNode.Parse(File.ReadAllText(path))!;
    }

    private static int[] PublishedSupported() =>
        PublishedSpecVersions()["supported"]!.AsArray().Select(v => (int)v!).ToArray();

    [Fact]
    public void WhatTheEngineRuns_IsWhatTheRegistryPublishes()
    {
        // The whole point of publishing the set. If this fails, either the
        // engine moved and the document has not been republished, or the
        // submodule pin was bumped to a document this engine cannot honour.
        Assert.Equal(PublishedSupported(), WorkflowPackageStore.SupportedSpecVersions);
    }

    [Fact]
    public void EveryPublishedVersion_HasADocumentThatDefinesIt()
    {
        // A number in `supported` with no document is a version an author is
        // told to conform to with nothing to conform to.
        var documents = PublishedSpecVersions()["documents"]!.AsObject();

        foreach (var version in WorkflowPackageStore.SupportedSpecVersions)
        {
            Assert.True(
                documents.ContainsKey(version.ToString()),
                $"spec-versions.json names no document for specVersion {version}.");
        }
    }

    [Fact]
    public void WhatRuns_IsAlwaysASubsetOfWhatPublishes()
    {
        // Not equality. The validator's gate moves FIRST on purpose, so a
        // format can be published and validated against while running it still
        // refuses with SpecVersionNotYetExecutable — that staging is how v8
        // shipped. Accepted may lead; Supported may never.
        Assert.Empty(
            WorkflowPackageStore.SupportedSpecVersions
                .Except(WorkflowPackageValidator.AcceptedSpecVersions));
    }

    [Fact]
    public void TheReader_Reads5To30()
    {
        Assert.Equal(Enumerable.Range(5, 26), WorkflowPackageManifestJson.ReaderSpecVersions);
    }

    [Fact]
    public void WhatTheReaderReads_IsAlwaysAdmitted()
    {
        Assert.Empty(WorkflowPackageManifestJson.ReaderSpecVersions.Except(WorkflowPackageStore.SupportedSpecVersions));
        Assert.Empty(WorkflowPackageManifestJson.ReaderSpecVersions.Except(WorkflowPackageValidator.AcceptedSpecVersions));
    }

    [Fact]
    public void TheRefusalSentence_StillReadsAsASentence()
    {
        // The set became a constant and the prose became generated; this pins
        // the wording so that refactor cannot quietly reword a message an
        // author reads. Note it is NOT the store's phrasing — see below.
        Assert.Equal("5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30 or 31", WorkflowPackageValidator.DescribeAcceptedSpecVersions());
    }

    [Fact]
    public void TheEngineAdmits5To31()
    {
        Assert.Equal(Enumerable.Range(5, 27), WorkflowPackageValidator.AcceptedSpecVersions);
        Assert.Equal(Enumerable.Range(5, 27), WorkflowPackageStore.SupportedSpecVersions);
    }

    [Fact]
    public void TheValidator_HandedA31Manifest_RunsNo5To30Rule()
    {
        // A while node is refused below 30 and checked at 30; a 31 manifest meets neither, nor the templating check.
        var manifest = new WorkflowPackageManifest(
            "general", "v2026.12.1", 31,
            Nodes: [new WorkflowNodeSpec("refine", "Refining the summary", While: "node.judge.value.verdict != \"good\"", Max: 3)]);

        var result = WorkflowPackageValidator.Validate(
            manifest, new Dictionary<string, string>(), new Dictionary<string, string>());

        Assert.Equal(["specVersion 31 is not checked by the specVersion 5 to 30 validator."], result.Errors);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    public void TheTwoRefusals_AreAllowedToWordItDifferently()
    {
        // The store builds its own sentence with string.Join(" or "), giving
        // "5 or 6 or 7 or 8". Deliberately not unified: they are asserted
        // verbatim in different tests, and one generator producing both would
        // silently change whichever it did not match.
        var store = new WorkflowPackageSpecVersionException(
            "general@v2026.08.1", 3, WorkflowPackageManifestJson.ReaderSpecVersions);

        Assert.Contains("5 or 6 or 7 or 8 or 9 or 10 or 11 or 12 or 13 or 14 or 15 or 16 or 17", store.Message);
        Assert.DoesNotContain(WorkflowPackageValidator.DescribeAcceptedSpecVersions(), store.Message);
    }

    [Fact]
    public void A31Manifest_ReachingTheReader_SaysTheReaderDoesNotReadIt()
    {
        // A 31 package is admitted and read by the 31 store; the 5 to 30 reader
        // meeting one says so rather than that the engine runs 5 to 30.
        var at31 = Assert.Throws<WorkflowPackageSpecVersionException>(() => WorkflowPackageManifestJson.Read(
            """{"specVersion":31}""", "general@v2026.12.1", WorkflowPackageManifestJson.ReaderSpecVersions, WorkflowPackageValidator.AcceptedSpecVersions));

        Assert.Equal(31, at31.SpecVersion);
        Assert.Equal(
            "Workflow package general@v2026.12.1 is specVersion 31, which the specVersion 5 to 30 reader does not read.",
            at31.Message);
    }

    [Theory]
    [InlineData(4)]
    [InlineData(32)]
    public void AVersionTheEngineDoesNotAdmit_ReachingTheReader_ListsWhatTheEngineRuns(int specVersion)
    {
        // #1571: the reader reads 5 to 30, and its refusal lists what the engine admits and runs, 5 to 31
        var refused = Assert.Throws<WorkflowPackageSpecVersionException>(() => WorkflowPackageManifestJson.Read(
            $$"""{"specVersion":{{specVersion}}}""", "general@v2026.12.1", WorkflowPackageManifestJson.ReaderSpecVersions, WorkflowPackageValidator.AcceptedSpecVersions));

        Assert.Equal(specVersion, refused.SpecVersion);
        Assert.Equal(
            $"Workflow package general@v2026.12.1 is specVersion {specVersion}; this engine runs specVersion "
            + "5 or 6 or 7 or 8 or 9 or 10 or 11 or 12 or 13 or 14 or 15 or 16 or 17 or 18 or 19 or 20 "
            + "or 21 or 22 or 23 or 24 or 25 or 26 or 27 or 28 or 29 or 30 or 31. Pre-v5 packages are archived and not executable.",
            refused.Message);
    }

    [Fact]
    public void WithNoAdmittedList_TheRefusalListsTheVersionsPassed()
    {
        var at3 = Assert.Throws<WorkflowPackageSpecVersionException>(() => WorkflowPackageManifestJson.Read(
            """{"specVersion":3}""", "general@v2026.12.1", WorkflowPackageManifestJson.ReaderSpecVersions));

        Assert.Equal(3, at3.SpecVersion);
        Assert.Equal(
            "Workflow package general@v2026.12.1 is specVersion 3; this engine runs specVersion "
            + "5 or 6 or 7 or 8 or 9 or 10 or 11 or 12 or 13 or 14 or 15 or 16 or 17 or 18 or 19 or 20 "
            + "or 21 or 22 or 23 or 24 or 25 or 26 or 27 or 28 or 29 or 30. Pre-v5 packages are archived and not executable.",
            at3.Message);
    }
}
