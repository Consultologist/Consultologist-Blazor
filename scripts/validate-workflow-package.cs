#!/usr/bin/env dotnet
#:project ../src/Consultologist.Api/Consultologist.Api.csproj
// The Functions host publishes trimmed, which turns reflection-based
// System.Text.Json off; this script is neither trimmed nor AOT'd, and the
// manifest model has no source-generated context.
#:property JsonSerializerIsReflectionEnabledByDefault=true

// Runs the registry's own validator over a package directory on disk, before
// anything is tagged (#345).
//
// Usage:
//   dotnet run -v q --file scripts/validate-workflow-package.cs -- <package-dir>
//   dotnet run -v q --file scripts/validate-workflow-package.cs -- <package-dir> --dag > <package-dir>/dag.mmd
//
// The -v q is load-bearing for --dag: MSBuild writes build warnings to stdout,
// so a redirect without it captures them into the diagram. Found the hard way,
// by doing exactly that.
//
// WHY THIS EXISTS. The content repo's CI globs packages/*/manifest.json and
// checks the CalVer regex and that every referenced file exists. It never reads
// specVersion, and never traverses nodes, results or when — so a condition
// naming an undeclared enum value, a deliverable whose node is not an
// aggregator, or a prompt that fails strict rendering all pass CI and publish
// cleanly. The failure then lands at pin resolve, where the store throws and
// the job start answers "Workflow package registry is unavailable" — a message
// that points at the wrong thing entirely. And versions are immutable, so the
// remedy is a new version number rather than a fix.
//
// This is not a second opinion. WorkflowPackageValidator.Validate is the same
// method the registry runs on every account publish, and WorkflowDagDiagram is
// the same generator whose output the packages check in. Its own correctness is
// pinned by tests/WorkflowV8Tests.cs and tests/WorkflowDagDiagramTests.cs.
//
// Read-only: it reads a directory and prints. --dag writes nothing either;
// redirect it yourself, which keeps "check this" and "change this" separate.
//
// A specVersion 25 package names catalogue formats, so the formats catalogue
// is loaded from the same agents directory as the output contracts (#1058's
// follow-on: without it every 25 package fails "the format catalogue is not
// available", and a stamped 25 package reads as stale).

using System.Text.Json;
using Consultologist.Api.Agents;
using Consultologist.Api.Workflow;

using Consultologist.PackageFormat;
var packageDir = args.FirstOrDefault(argument => !argument.StartsWith("--", StringComparison.Ordinal));
var wantsDiagram = args.Contains("--dag", StringComparer.Ordinal);

if (packageDir is null)
{
    Console.Error.WriteLine("usage: dotnet run --file scripts/validate-workflow-package.cs -- <package-dir> [--dag]");
    return 2;
}

var root = Path.GetFullPath(packageDir);
var manifestPath = Path.Combine(root, "manifest.json");

if (!File.Exists(manifestPath))
{
    Console.Error.WriteLine($"error: no manifest.json in {root}");
    return 2;
}

WorkflowPackageManifest? manifest;
try
{
    var manifestText = File.ReadAllText(manifestPath);

    // #1571 (D2): a 31 manifest is admitted, but it is not a 5 to 30 manifest, so it is not read as one: the validator's
    // own sentence says so, after the script that checks a 31 package.
    if (System.Text.Json.Nodes.JsonNode.Parse(manifestText) is System.Text.Json.Nodes.JsonObject declared
        && declared["specVersion"] is System.Text.Json.Nodes.JsonValue value
        && value.TryGetValue<int>(out var at)
        && WorkflowPackageValidator.AcceptedSpecVersions.Contains(at)
        && !WorkflowPackageManifestJson.ReaderSpecVersions.Contains(at))
    {
        var notChecked = WorkflowPackageValidator.Validate(
            new WorkflowPackageManifest("", "", at), new Dictionary<string, string>(), new Dictionary<string, string>()).Errors;
        Console.Error.WriteLine($"error: check a specVersion {at} package with scripts/check-workflow-package-v31.cs.");
        foreach (var error in notChecked)
        {
            Console.Error.WriteLine($"error: {error}");
        }

        return 1;
    }

    manifest = JsonSerializer.Deserialize<WorkflowPackageManifest>(manifestText, WorkflowPackageManifestJson.ReadOptions);
}
catch (JsonException ex)
{
    // The store deserializes with the same options object now (#416), not
    // merely an identical one — so a manifest that fails here fails at pin
    // resolve too, and cannot stop being true by one side being edited.
    Console.Error.WriteLine($"error: manifest.json does not parse: {ex.Message}");
    return 1;
}

if (manifest is null)
{
    Console.Error.WriteLine("error: manifest.json deserialized to null.");
    return 1;
}


// Package-relative, forward-slash keys: the shape Validate and
// WorkflowDataResolver expect, and what the store builds from blob names.
// manifest.json is not a package file, and dag.mmd is a derived artifact the
// manifest never references.
var files = new Dictionary<string, string>(StringComparer.Ordinal);

foreach (var path in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories))
{
    var relative = Path.GetRelativePath(root, path).Replace(Path.DirectorySeparatorChar, '/');

    // The publication stamp (#433) is publish-time evidence, not a package
    // file: skipped here, checked for drift below.
    if (relative is "manifest.json" or "dag.mmd" || relative == WorkflowPackageStamp.FileName)
    {
        continue;
    }

    files[relative] = File.ReadAllText(path);
}

// The bundled catalog, loaded the way tests/TestOutputContracts.cs loads it:
// every declared package schema must canonically match a contract that ships.
var repo = new DirectoryInfo(AppContext.BaseDirectory);
while (repo != null && !File.Exists(Path.Combine(repo.FullName, "Consultologist.sln")))
{
    repo = repo.Parent;
}

if (repo is null)
{
    Console.Error.WriteLine("error: could not find Consultologist.sln above the build output.");
    return 2;
}

var agentsDir = Path.Combine(repo.FullName, "external", "consultologist-agents", "agents");
var catalog = OutputContractCatalog.Load(agentsDir);
var formats = FormatCatalogLoader.Load(agentsDir);

if (wantsDiagram)
{
    // Before validation, so a package that is still being worked on can still
    // have its graph drawn — the diagram is a projection of nodes and, from 25
    // (#1227), of the reads its templates make: the walk the engine runs, over
    // the files and the bundled catalogue. The engine's GET and the editor draw
    // the same picture from the same inputs.
    // #1348: from 28 a node's prompt is implied (prompts/<id>.md, #1286) — resolved before
    // the walk, as migrate-workflow-package's DiagramOf and the engine do, or the walk sees
    // no prompt and the diagram draws none of the reads a prompt makes.
    var drawn = WorkflowImpliedPaths.WithImpliedPrompts(manifest, files);
    var walk = drawn.SpecVersion >= 25 ? WorkflowDerivedEdges.WalkOf(drawn, files, formats) : null;
    Console.Out.Write(WorkflowDagDiagram.Generate(drawn, walk));
    return 0;
}
var catalogSchemas = catalog.Entries.Values
    .Where(entry => entry.SchemaJson != null)
    .ToDictionary(entry => entry.ContractId, entry => entry.SchemaJson!, StringComparer.Ordinal);

var result = WorkflowPackageValidator.Validate(manifest, files, catalogSchemas, formats: formats);

foreach (var warning in result.Warnings)
{
    Console.Out.WriteLine($"warning: {warning}");
}

foreach (var error in result.Errors)
{
    Console.Error.WriteLine($"error: {error}");
}

// #433: a stamp left in a source tree is uploaded as evidence, so a stale one
// is evidence of something false. It must say what this catalog resolves.
var stale = 0;
var stampPath = Path.Combine(root, WorkflowPackageStamp.FileName);

if (result.IsValid && File.Exists(stampPath))
{
    try
    {
        var declared = WorkflowPackageStamp.Read(File.ReadAllText(stampPath), $"{manifest.Name}@{manifest.Version}");
        var expected = WorkflowPackageStamp.Compute(manifest, files, catalog, formats, new List<string>());

        if (!string.Equals(declared.ToJson(), expected.ToJson(), StringComparison.Ordinal))
        {
            Console.Error.WriteLine(
                $"error: {WorkflowPackageStamp.FileName} declares {declared.CatalogRef} with {declared.Contracts.Count} contract(s), "
                    + $"but {catalog.ResolvedRef} resolves differently; delete it and re-stamp.");
            stale = 1;
        }
    }
    catch (WorkflowPackageContentException ex)
    {
        Console.Error.WriteLine($"error: {ex.Message}");
        stale = 1;
    }
}

Console.Out.WriteLine(
    $"{manifest.Name}@{manifest.Version} (specVersion {manifest.SpecVersion}): "
        + $"{files.Count} files, {result.Errors.Count + stale} errors, {result.Warnings.Count} warnings");

return result.IsValid && stale == 0 ? 0 : 1;
