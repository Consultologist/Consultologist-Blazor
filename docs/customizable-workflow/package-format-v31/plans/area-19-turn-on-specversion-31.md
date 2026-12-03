# Area 19: turn on specVersion 31 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build the owner's four rulings on #1571: the engine admits specVersion 31 from its compiled-in lists, the 5–30 reader still reads only 5–30, every refusal, attestation and page says what the engine really admits, and the package format lists 31 as supported on a branch of its own. The PR is built and checked, and **never merged by this build**.

**Architecture:** Five tasks, in order. Task 1 names the 5–30 reader's list and moves every reader use to it, changing no behaviour. Task 2 makes the places a 31 version can still meet the 5–30 reader say the truth (job start, pin health, the catalogue sweep, the fallback sentence), proved while 31 is still admitted by the preview setting. Task 3 is the bump itself: the two compiled-in lists gain 31, the preview setting may list nothing, the package-format branch lists 31 as supported and is pinned, and the tests that turned 31 on through the preview setting turn it on through nothing. Task 4 fills the matrix of doors at 5, 30 and 31. Task 5 is the docs and the release steps.

**Tech Stack:** C# / .NET 10, Blazor WebAssembly, Azure Functions (isolated); xUnit + NSubstitute (`tests/Consultologist.Api.Tests.csproj`), bUnit (`tests/Consultologist.Web.Tests`), Playwright (`tests/Consultologist.Web.E2E.Tests`); file-based C# scripts (`scripts/*.cs`); python3 (`external/consultologist-package-format/scripts/check-v31.py`).

**Spec:** the rulings are **the body of [#1571](https://github.com/Consultologist/Consultologist-Blazor/issues/1571)** (`gh api repos/Consultologist/Consultologist-Blazor/issues/1571 --jq .body`); read your task's ruling there, in full, before you start. The design: `docs/customizable-workflow/package-format-v31/index.md` § 5 (step 4 and the go/no-go gate) and `09-engine-and-pages.md` §§ 1.3, 2 and 8.1. Read `AGENTS.md` first.

**Not this area's:** any deployment, live setting, Azure or Foundry change, package publish, migration run, pin move or model call; merging, tagging or publishing anything in any repository; the package-format repository's `m39-build` and `main`; the agents and provenance repositories.

## Global Constraints

- **Worktree only:** `~/Projects/worktrees/m39-area-19` on `m39-area-19`. Push with `git push origin m39-area-19` (the branch's upstream is not its own name). Never force-push; a pushed commit is never amended.
- **This PR is never merged by the build.** No task merges, closes, tags, publishes or deploys anything, here or in a content repository.
- **The package format:** the change is made in `~/Projects/consultologist-package-format` on a **new branch `m39-area-19`**, created from the commit this worktree's `external/consultologist-package-format` pins (`a6b9cd0`), pushed, with a **draft** PR into that repository's `m39-build`. Nothing is committed to that repository's `m39-build` or `main`. Its `spec-versions.json` `version` stays as it is: the owner approves the new number before release.
- **Never edit** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md` or `BUILD-RUNBOOK.md` in this repository. A shell command that names one of those paths and holds a `>` is refused by the guard: write files with the file tool.
- **This repository is public.** The plan, commits, comments, tests' names and docs describe only what the code does, in the present tense.
- **How 5–30 packages and jobs run does not change.** No 5–30 expectation changes except the list of versions in a sentence (*"… 29, 30 or 31"*). A fix that would change a stored diagram, a published package's files, a byte-equivalence fixture or a 31 golden: stop and report.
- **The Editor authors at most 30.** `Templates.NewestSpecVersion` and `Templates.RunnableSpecVersion` stay 30; a 31 package opens read-only (part 09 § 8.1).
- **Fictional only:** Margaret Okafor, Dr A. Sample, Sample Oncology Clinic; invented clinical text; invented account and storage names (`tests/PublicByDesignTests.cs`).
- **No new numbered sentence,** and no change to a numbered sentence's text. New wording here is plain text.
- **Never show or log an exception's text** where the code around it does not already.
- **Commits:** small, by concern: `PackageFormat (#1571): …`, `Api (#1571): …`, `Web (#1571): …`, `Scripts (#1571): …`, `Tests (#1571): …`, `Docs (#1571): …`, `Build (#1571): …` (a submodule pin). Every message ends with exactly `Co-Authored-By: Claude <noreply@anthropic.com>`. Push after each task.
- **Tests:** library and Api: `dotnet test tests/Consultologist.Api.Tests.csproj --filter "FullyQualifiedName~<Class>"`; Web: `dotnet test tests/Consultologist.Web.Tests --filter "FullyQualifiedName~<Class>"`. Each task ends with `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` green, output read.
- **Each task ticks its own checkboxes in this file** in its last commit, and adds a line to *Recorded in the build* for any choice it took that this plan does not state.
- **A task that cannot be built as written** (the code and the ruling disagree, a stop-and-report holds) stops and reports to the controller with the evidence; it does not invent another form.
- **Subagents are dispatched in the foreground** (an unattended session ends with the controller's turn).

## Decisions this plan takes

Each goes in the PR body under *Decisions made during build*.

| # | Ruling | Choice |
|---|---|---|
| D1 | 1 | **Three lists, two jobs.** `WorkflowPackageValidator.AcceptedSpecVersions` and `WorkflowPackageStore.SupportedSpecVersions` keep their names and their one job: what the engine admits (publish, load), which is what the attestation and S09-001 say. They become 5–31. A new `WorkflowPackageManifestJson.ReaderSpecVersions` (5–30) is the other job: the versions whose package is a `manifest.json` the 5–30 reader reads, the 5–30 validator validates and the 5–30 store materialises. One reader list, not one per project: the Web app and the scripts read the library's. |
| D2 | 1 | **A 31 manifest that reaches the 5–30 reader** (`WorkflowPackageManifestJson.Read` given the reader's list) throws `WorkflowPackageSpecVersionException` saying *"Workflow package \<ref\> is specVersion 31, which the specVersion 5 to 30 reader does not read."* Every other version keeps today's sentence, built from the list passed. The 5–30 validator handed a typed 31 manifest answers *"specVersion 31 is not checked by the specVersion 5 to 30 validator."* and runs no 5–30 rule on it. |
| D3 | 1 | **A job started on a 31 version the compiled store did not start** (no stamp, or the registry could not be read) is answered as the read endpoints answer it (`WorkflowPackages.NotLoadedAt31`): not published is *"Workflow \<name\>@\<version\> isn't published."*, a 400, the new error `VersionNotPublished` (appended last); a registry that could not be read is `RegistryUnavailable`, a 503. |
| D4 | 1 | **Pin health asks the 31 store first,** as a job start does. A loaded plan is Healthy; a refusal is Stranded with the operator's detail (else the sentence); a registry the 31 store could not read falls through to the 5–30 store as a null load does, so a 5–30 pin's outcome is unchanged, and only when that store then meets a 31 manifest is it Unreadable with the operator's detail (a type and a status, never a message); a 31 pin with no stamp is Stranded with the not-published sentence. |
| D5 | 1 | **The catalogue sweep counts a stamped 31 version apart.** A catalogue pin cannot strand it: it runs against the agents catalogue the engine bundles, checked at its load. `CatalogStrandCounts` gains `Spec31`, appended last; such a version is not in `SkippedUnsupportedSpec`. `scripts/check-catalog-strands-packages.cs` counts and prints them apart in the same way. |
| D6 | 2 | **`SpecVersionAdmission.Implemented` is empty.** A setting that lists 31 stops the host: *"WorkflowPackages__PreviewSpecVersions lists '31', which this build already admits; this build has no preview versions, so remove the setting."* A version the build does not implement: *"… lists '32', which this build doesn't implement; this build has no preview versions, so remove the setting."* The sentences for a build that has preview versions are kept for the next one. |
| D7 | 1 | **The `Runs31` guards stay.** `SpecVersionAdmission.Runs31` is now always true, and the branches that answer a 31 door with S09-001 are no longer reachable for 31. They are left as written (a small diff the owner can read and revert as one); the tests of those branches go, since nothing can reach them. Removing the guards belongs with retiring old versions (#1450). |
| D8 | 3 | **`spec-versions.json` at 31:** `supported` and `documents` gain 31; `preview` becomes `{}`; a new member `"directories": { "31": "v31" }` keeps where 31's schemas, constants and conformance live. `schemas` (one schema per 5–30 version) is unchanged. |

## Every use of the two lists

Task 1 moves each *reader* row to `WorkflowPackageManifestJson.ReaderSpecVersions`. An *admits* row keeps its list. Task 1 greps again (`AcceptedSpecVersions|SupportedSpecVersions` in `src`, `scripts`, `tests`) and classifies any use not listed here by the same question: *is a `manifest.json` about to be read, validated or loaded as a 5–30 package?* → reader; *is the question what this engine accepts?* → admits.

| Where | Use | Needs |
|---|---|---|
| `PackageFormat/WorkflowPackageValidator.cs` `AcceptedSpecVersions`, `DescribeAcceptedSpecVersions` | the definition, and S09-001's list | admits |
| `WorkflowPackageValidator.Validate` (the public overload's default `accepted`) | the 5–30 validator's gate | reader |
| `WorkflowPackageValidator.cs` `ProfileFactsFor(AcceptedSpecVersions.Max())` | the newest 5–30 vocabulary | reader |
| `PackageFormat/WorkflowPackageMigrationChain.cs` `Read(json, "migrated", …)` | reads a 5–30 manifest | reader |
| `Api/Workflow/WorkflowPackageStore.cs` `SupportedSpecVersions` | the definition | admits |
| `WorkflowPackageStore.ResolveAsync` `Read(…, SupportedSpecVersions)` | the 5–30 load | reader |
| `WorkflowPackageStore.ReadSource` | whether the 5–30 load is called | reader |
| `WorkflowPackageStore` `Materialise(…, AcceptedSpecVersions, …)` | the 5–30 validator at load | reader |
| `Api/Workflow/WorkflowPackageIngestor.cs` `Read(…)` (after the 31 branch) | a 5–30 import | reader |
| `Api/Workflow/CatalogStrandSweeper.cs` → `CatalogStrands.Check(…, supported, …)` | reads a 5–30 manifest's schemas | reader |
| `Api/V31/RestorePin.cs` `Is5To30` | 5–30 by definition (drop the `< Target`) | reader |
| `Api/Workflow/EngineAttestation.cs` | the public attestation | admits |
| `Api/Workflow/SpecVersionAdmission.cs` (`Admits`, the sentence, the setting's check) | what the engine admits | admits |
| `Web/Pages/Templates.razor` (2 × `Read(ComposeManifest…)`, 2 × `BuildImportedContent`) | the Editor composes and imports 5–30 | reader |
| `Web/Pages/Templates.razor` `NewestSpecVersion`, `RunnableSpecVersion` (doc comments) | what the Editor may author | reader's maximum |
| `Web/Pages/Profile.razor` `Read(package.ManifestJson, …)` | a bundle import of 5–30 packages | reader |
| `Web/Services/Workflow/WorkflowEndpointService.cs` `EngineView.Admits` | reads the attestation | admits |
| `scripts/check-catalog-strands-packages.cs` (2) | reads a 5–30 manifest's schemas and formats | reader |
| `scripts/migrate-workflow-package.cs` (2 × `Read`, the `from` gate and its sentence) | the 5–30 chain | reader |
| `tests/SpecVersionSetTests.cs` | published `supported` = what the engine admits; the sentence | admits |
| `tests/Consultologist.Web.Tests/SpecVersionMirrorTests.cs` (floor, two ceilings) | the Editor's mirrors | reader |
| `tests/ConformanceSuiteTests.cs`, `ConformanceFixtureExport.cs`, `PackageFormatSchemaTests.cs`, `PackageFormatSchemaExport.cs` | the 5–30 suite and schemas | reader |
| `tests/V31ContractsTests.cs`, `tests/EngineAttestationTests.cs` | what is admitted and attested | admits |
| `tests/WorkflowV*Tests.cs` and the rest | each by the question above | — |
| Tests not named above that pass a list to `Read`, `Validate` or `Materialise` (`ManifestUnknownFieldTests`, `WorkflowPackageVersionRaiseTests`, `WorkflowNodeRenameTests`, `WorkflowFileMoveTests`, `ByteEquivalenceFixtures`, `V31Migration/MigrateNodesTests`, the `Templates*` Web tests, the E2E `Fixtures530`), build a list from `AcceptedSpecVersions` for `Validate` (`Accepting26` to `Accepting30`), or build `WorkflowPackageSpecVersionException(…, 31, list)` to stand for a refusal by `Read` (`V31Engine/*`, `SpecVersionSetTests.TheTwoRefusals_…`) | the 5–30 reader's list | reader |
| `tests/WorkflowV*Tests.cs` `Assert.Contains(n, …)` on either list, `WorkflowV8Tests` (the value of `SupportedSpecVersions`), `SpecVersionSetTests` (published `supported`, the subset, the sentence) | what the engine admits | admits |

## Review Focus

1. **A deployment that still sets `WorkflowPackages__PreviewSpecVersions=31`:** the host does not start, and the message names the setting and says to remove it. *(Task 3: `AListedVersionTheBuildAdmits_StopsTheHost_AndSaysToRemoveTheSetting`, `TheHost_WithThePreviewSettingStillListing31_DoesNotStart`.)*
2. **An account pinned to a 31 version whose stamp was never written** (a publish that died partway): the start, `Current` and pin health each say it isn't published; none says the engine runs 5 to 30. *(Task 2: `A31PinWithNoStamp_IsNotPublished_As400`, `A31PinWithNoStamp_IsStranded_AsNotPublished`.)*
3. **A 31 manifest handed to a 5–30 tool** (the validate and migrate scripts, a Profile bundle import, the Editor's fallback import): refused with D2's sentence, and never validated as a 30 package. *(Task 2: `A31Manifest_ReachingTheReader_SaysTheReaderDoesNotReadIt`; Task 3: `TheValidator_HandedA31Manifest_RunsNo5To30Rule`; Task 4: the scripts' rows.)*
4. **A page reading `Public/Engine` after the bump:** `AcceptedSpecVersions` holds 31, `PreviewSpecVersions` is present and empty, and Help and Profile show what they showed under the preview. *(Task 3: `WithTheEngineAccepting31_AndNoPreview_…` in `HelpPageTests` and `LetterDetailsProfileTests`.)*
5. **A package at a version the engine does not admit (4, 32):** S09-001 lists *"… 29, 30 or 31"*, at publish, import and load. *(Task 3: `TheRefusalSentence_StillReadsAsASentence`; Task 4: the matrix's refused rows.)*

---

### Task 1: The 5–30 reader's list

**Files:**
- Modify: `src/Consultologist.PackageFormat/WorkflowPackageManifestJson.cs`, `WorkflowPackageValidator.cs`, `WorkflowPackageMigrationChain.cs`
- Modify: `src/Consultologist.Api/Workflow/WorkflowPackageStore.cs`, `WorkflowPackageIngestor.cs`, `CatalogStrandSweeper.cs`; `src/Consultologist.Api/V31/RestorePin.cs`
- Modify: `src/Consultologist.Web/Pages/Templates.razor`, `Profile.razor`
- Modify: `scripts/check-catalog-strands-packages.cs`, `scripts/migrate-workflow-package.cs`
- Test: `tests/SpecVersionSetTests.cs`, `tests/Consultologist.Web.Tests/SpecVersionMirrorTests.cs`, and each test the table names as *reader*

**Interfaces:**
- Produces: `public static readonly IReadOnlyList<int> WorkflowPackageManifestJson.ReaderSpecVersions` (5 to 30, ascending). Its doc comment says the two jobs (D1) and that it is not what the engine admits.

No behaviour changes in this task: both compiled-in lists still hold 5–30, so every existing test passes unchanged in what it expects.

- [x] **Step 1: Write the failing tests** in `SpecVersionSetTests`:

```csharp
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
```

- [x] **Step 2: Run them; they fail to compile** (`ReaderSpecVersions` does not exist).
- [x] **Step 3: Add `ReaderSpecVersions`** and move every *reader* row of the table to it, in `src` and `scripts`. `RestorePin.Is5To30` becomes `ReaderSpecVersions.Contains(specVersion)`. Update the doc comments on `AcceptedSpecVersions`, `SupportedSpecVersions`, `NewestSpecVersion` and `RunnableSpecVersion` to say which job each does (present tense, no history added).
- [x] **Step 4: Move the *reader* tests** (the mirror tests' two ceilings and floor, the conformance and schema tests and exports, and each `WorkflowV*Tests` use that passes a list to `Read`, `Validate` or `Materialise`) to `ReaderSpecVersions`. Leave the *admits* tests alone.
- [x] **Step 5: Grep again** for both list names in `src`, `scripts` and `tests`; every remaining use is an *admits* row. Add any use the table lacks to the table, with its job.
- [x] **Step 6: Build and run the whole suite** (Global Constraints). Expected: green, with no expectation changed.
- [x] **Step 7: Commit** by concern (`PackageFormat`, `Api`, `Web`, `Scripts`, `Tests`), tick, push.

### Task 2: A 31 version on the 5–30 reader's paths says the truth

**Files:**
- Modify: `src/Consultologist.PackageFormat/WorkflowPackageExceptions.cs`, `WorkflowPackageManifestJson.cs`
- Modify: `src/Consultologist.Api/Jobs/ConsultGenerationJobStarter.cs`, `ConsultGenerationTransport.cs`; `src/Consultologist.Api/V31/V31JobStarter.cs`
- Modify: `src/Consultologist.Api/Workflow/PinHealthReporter.cs`, `CatalogStrands.cs`, `CatalogStrandSweeper.cs`, `ApiServices.cs` (the reporter's registration, if it is built by hand)
- Modify: `scripts/check-catalog-strands-packages.cs`
- Test: `tests/SpecVersionSetTests.cs`, `tests/V31Engine/V31JobStartTests.cs`, `tests/PinHealthTests.cs`, `tests/CatalogStrandsTests.cs`

**Interfaces:**
- Consumes: `WorkflowPackageManifestJson.ReaderSpecVersions`; `WorkflowPackages.NotLoadedAt31(SpecVersionAdmission, WorkflowPackageRef, CompiledLoad?, ILogger)` → `(HttpStatusCode Status, string Error)`; `ICompiledPackageStore.TryLoadAsync`; `SpecVersionAdmissionTests.With("31")` (31 admitted, as it still is only through the preview setting in this task).
- Produces:
  - `WorkflowPackageSpecVersionException`'s message for specVersion 31 when the list passed does not hold 31: D2's sentence. `SpecVersion` is unchanged.
  - `ConsultGenerationJobStartError.VersionNotPublished` (appended last; `StatusFor` → 400).
  - `internal Task<(ConsultGenerationJobStartError Error, string Detail)?> V31JobStarter.NotStartedAsync(WorkflowPackageRef packageRef, int specVersion, CancellationToken ct)`: null unless `specVersion` is 31. Not admitted: `SpecVersionNotAdmitted` with S09-001 (today's `NotAdmitted`, which it replaces). Admitted: it asks the store again; a null load is `VersionNotPublished` with the not-published sentence; anything else (unreadable, or a version that now loads or is refused) is `RegistryUnavailable` with *"Workflow package registry is unavailable."*
  - `PinHealthReporter`'s constructor gains `ICompiledPackageStore compiled` and `SpecVersionAdmission admission` (D4).
  - `CatalogStrandCounts(…, bool PublicRegistryRead, int Spec31)`; `CatalogStrandSkips.Spec31` if the sweep's skip is said by `CatalogStrands.Check` (D5).

- [x] **Step 1: Write the failing tests.**
  - `SpecVersionSetTests.A31Manifest_ReachingTheReader_SaysTheReaderDoesNotReadIt`: `Read("""{"specVersion":31}""", "general@v2026.12.1", ReaderSpecVersions)` throws `WorkflowPackageSpecVersionException` with `SpecVersion == 31` and message `"Workflow package general@v2026.12.1 is specVersion 31, which the specVersion 5 to 30 reader does not read."`; `specVersion` 3 keeps today's sentence, word for word.
  - `V31JobStartTests.A31PinWithNoStamp_IsNotPublished_As400` (31 admitted; a version folder holding a 31 `manifest.json` and no `publish.json`): the outcome's error is `VersionNotPublished`, its detail `"Workflow <name>@<version> isn't published."`, `StatusFor` is 400, no job is recorded. `A31Pin_WhenTheRegistryCouldNotBeRead_IsRegistryUnavailable`: the compiled load is `Unreadable` and the 5–30 store then meets the 31 manifest → `RegistryUnavailable`. The existing `WithoutThePreviewSetting_A31PackageIsS09001_As400` stays green.
  - `PinHealthTests`: `A31Pin_ThatLoads_IsHealthy`, `A31Pin_TheEngineRefuses_IsStranded_WithTheOperatorsDetail`, `A31PinWithNoStamp_IsStranded_AsNotPublished`, `A31Pin_WhenTheRegistryCouldNotBeRead_IsUnreadable`, `A30Pin_IsReadAsBefore` (the 5–30 store is asked, the outcome as today's).
  - `CatalogStrandsTests`: `AStamped31Version_IsCountedApart_AndNeverStranded` (`Spec31 == 1`, `SkippedUnsupportedSpec == 0`, not in `Versions`' strands); `AnUnstamped31Version_IsNotCounted` stays as it is.
- [x] **Step 2: Run them; each fails** for the behaviour it names.
- [x] **Step 3: Implement** the Interfaces above. In `ConsultGenerationJobStarter`, the catch of `WorkflowPackageSpecVersionException` asks `_v31.NotStartedAsync` first; the general catch after it is unchanged. Log lines carry the pin and the kind, as the lines beside them do.
- [x] **Step 4: The script.** `check-catalog-strands-packages.cs` counts a 31 version apart from `skipped` in both passes and prints the count on its summary line; a test beside the scripts' existing tests if its logic is reachable from one, else Task 4's script row covers it.
- [x] **Step 5: Run the named tests, then the whole suite.** Green.
- [x] **Step 6: Commit** by concern, tick, push.

### Task 3: The bump

**Files:**
- Modify: `src/Consultologist.PackageFormat/WorkflowPackageValidator.cs`; `src/Consultologist.Api/Workflow/WorkflowPackageStore.cs`, `SpecVersionAdmission.cs`
- Modify (content repo, branch `m39-area-19`): `spec-versions.json`, `scripts/check-v31.py`, `package-format-v31.md` (its header and § 8.3.1), `README.md`, `conformance/any/invalid-spec-version-unsupported.json`
- Modify: the `external/consultologist-package-format` pin
- Test: `tests/V31Engine/SpecVersionAdmissionTests.cs`, `CompositionTests.cs`, `tests/SpecVersionSetTests.cs`, `tests/V31ContractsTests.cs`, `tests/EngineAttestationTests.cs`, every test that calls `SpecVersionAdmissionTests.With`, `tests/Consultologist.Web.Tests/HelpPageTests.cs`, `LetterDetailsProfileTests.cs`, `EndpointUrlTests.cs`

**Interfaces:**
- Consumes: everything Tasks 1 and 2 produce.
- Produces: `AcceptedSpecVersions` and `SupportedSpecVersions` are 5 to 31 (each the reader's list and 31); `SpecVersionAdmission.Implemented` is empty; `SpecVersionAdmissionTests.With(null).Runs31` is true.

- [x] **Step 1: Write the failing tests.**
  - `SpecVersionAdmissionTests`: `WithNoSetting_TheEngineAdmits5To31` (`Admits(5)`, `Admits(30)`, `Admits(31)`, `Runs31`, `!Admits(4)`, `!Admits(32)`, `Preview` empty; null, `""`, `" "` and no key at all); `AListedVersionTheBuildAdmits_StopsTheHost_AndSaysToRemoveTheSetting` (`"31"`, `" 31 "`, `"30"`, `"30,31"`: `InvalidOperationException` whose message is D6's first sentence for the entry it met first); `AListedVersionTheBuildDoesNotImplement_StopsTheHost` (`"32"`: D6's second sentence); `NotSupported(32)` and `NotSupported(4)` end *"… 28, 29, 30 or 31 (pre-v5 packages are archived; see registry-operations.md)."*
  - `CompositionTests.TheHost_WithThePreviewSettingStillListing31_DoesNotStart`: the host's services built with the setting `31`; `ApiServices.ResolveAtStartup` throws D6's sentence. `TheHost_WithNoPreviewSetting_Resolves31sCatalogueAtStartup`.
  - `SpecVersionSetTests`: `TheRefusalSentence_StillReadsAsASentence` expects *"5, 6, … 29, 30 or 31"* (the whole list written out); `WhatTheEngineRuns_IsWhatTheRegistryPublishes` is unchanged and now needs the pin; add `TheEngineAdmits5To31` (both lists equal `Enumerable.Range(5, 27)`); `TheValidator_HandedA31Manifest_RunsNo5To30Rule` (a `WorkflowPackageManifest` with `SpecVersion = 31` and a `while` node, to `Validate`: the one error is D2's validator sentence).
  - `V31ContractsTests.The31Sets_HaveJoinedTheLadders`: `supported` holds 31, `documents["31"]` is `package-format-v31.md`, `preview` holds no 31, `directories["31"]` is `v31`, both engine lists hold 31; the provenance assertions are unchanged.
  - `EngineAttestationTests`: the attestation's `AcceptedSpecVersions` and `SupportedSpecVersions` end in 31; `PreviewSpecVersions` is present and `[]` in the JSON.
  - Web: `HelpPageTests` and `LetterDetailsProfileTests` each gain `WithTheEngineAccepting31_AndNoPreview_…`: an `EngineView` with `AcceptedSpecVersions` 5 to 31 and an empty `PreviewSpecVersions` shows what the preview case shows. `EndpointUrlTests`: the engine's JSON with 31 accepted and `"PreviewSpecVersions":[]` reads so, and `Admits(31)` is true.
- [x] **Step 2: Run them; they fail** (31 is not in the lists).
- [x] **Step 3: The lists and the setting.** Both lists become the reader's list and 31. `Implemented` becomes empty, with D6's two sentences when it is. `Validate` answers a version that is admitted but not the reader's with D2's validator sentence, before any 5–30 rule.
- [x] **Step 4: The package format** (Global Constraints' branch rules). On the new branch: D8 in `spec-versions.json`; `scripts/check-v31.py` expects it (31 in `supported` and `documents`, `directories["31"] == "v31"`, no 31 under `preview`) and passes (`python3 scripts/check-v31.py`); `package-format-v31.md`'s header and § 8.3.1 say 31 is supported and that the engine's lists hold it, changing no numbered sentence; `README.md` lists 31 in its table and no longer calls it a preview. Then regenerate the `any` case from the engine (`tests/ConformanceFixtureExport.cs` says how its export is run; it writes the sentence ending *"30 or 31"*), copy it to the branch, and fix the README's words about that case if it names the ending. Run that repository's validate checks locally as far as they are plain python (`.github/workflows/validate.yml`'s inline scripts). Commit (`Format spec (Consultologist-Blazor#1571): …`), push the branch, open the **draft** PR into `m39-build` saying: not to be merged, tagged or published until the owner approves the release and a new version number; the engine PR that pins it. Never touch that repository's `m39-build` or `main`.
- [x] **Step 5: Pin it.** In the worktree, move `external/consultologist-package-format` to the pushed commit (`Build (#1571): …`).
- [x] **Step 6: The tests that turned 31 on through the setting.** Every `SpecVersionAdmissionTests.With("31")` becomes `With(null)`; helper parameters named `preview` that only chose on or off go. A test whose subject is a 31 door answering S09-001 because the setting is unset is removed (D7), since nothing reaches that branch; a test that a **30** package is untouched *with 31 on* is kept and renamed for what it now says. `Unset_AdmitsOnlyTheCompiledInList` and its neighbours are replaced by Step 1's. List each removed test in *Recorded in the build*.
- [x] **Step 7: Build and run the whole suite.** Green. Then the browser suite, exactly as CI runs it: `.github/scripts/run-e2e.sh | tail -40` (never redirect its output). Green; a failure that names the browser itself is reported to the controller, not fixed.
- [x] **Step 8: Commit** by concern, tick, push.

### Task 4: Every door at 5, 30 and 31

**Files:**
- Create: `tests/V31Engine/SpecVersionDoorsTests.cs` (only for rows no existing test class owns)
- Modify: the existing test class that owns each row
- Modify: this plan (*The matrix*)

**Interfaces:**
- Consumes: 31 admitted by the compiled-in lists (`SpecVersionAdmissionTests.With(null)`), the fixtures and fakes the existing 31 tests use (`tests/V31Engine`, `tests/V31Publish`, `tests/V31Migration`).

For each row below, at each of 5, 30 and 31 (and a refused 4 or 32 where the door reads a version), find the test that proves it with no preview setting, or write it in the class that owns the door. Fill *The matrix* with the test's name per cell. A cell that cannot be reached (a door that never sees that version) says why.

| Door | What holds |
|---|---|
| Loading | 5 and 30 load through `WorkflowPackageStore`; 31 loads through `CompiledPackageStore`; the 5–30 store refuses a 31 manifest with D2's sentence; `ReadSource` returns a 31 source without calling the 5–30 load; 4 and 32 are refused with the list ending *"30 or 31"* |
| Package lists | `WorkflowPackages/List`, versions and the public registry list 5, 30 and stamped 31 versions with their spec versions; an unstamped 31 is not listed |
| `Current`, `Content`, `Diagram`, `StartChecks` | each answers 5, 30 and 31 |
| Starts | 5 and 30 start on today's path, their durable payload unchanged; 31 starts on the 31 orchestrator; Task 2's two refusals |
| Reruns | a rerun of a 5–30 job and of a 31 job each start as their source ran |
| Import | a 5 and a 30 zip are read as before; a 31 zip opens read-only; a 32 zip is refused with the list |
| Publish | 5 and 30 publish through the 5–30 validator; 31 through the 31 pipeline; 32 is refused with the list |
| Migration | a 30 package migrates; a 31 package answers *"The package is already at specVersion 31."*; `Admin/MigratePackage`'s list holds the 5–30 active packages, never a 31 one, and a 31 active package is not counted in `notRead`; the migrate script (`scripts/migrate-workflow-package.cs`) refuses a 31 folder with a true sentence |
| Pins | the pin resolver resolves a 5, 30 and 31 pin; `Admin/RestorePin` restores to a 5 and a 30 version and refuses a 31 one; pin health (Task 2) at 5, 30 and 31 |
| Catalogue checks | `Operator/CatalogStrands` at 5, 30 and 31 (Task 2); `scripts/check-catalog-strands-packages.cs` and `scripts/validate-workflow-package.cs` at 5 or 30 and at 31, run as the scripts' existing tests run a script (if no test runs these two, extract nothing: run each by hand on an in-repo fixture, and record the command and its output in *Recorded in the build*) |
| The Editor | creates at 30; offers no upgrade to 31; opens a 31 package read-only with the bar's sentence; imports a 31 zip read-only |
| The preview setting | Task 3's tests |

- [ ] **Step 1: Fill the matrix from the existing tests** (read each named test; it must run with no preview setting and assert the cell).
- [ ] **Step 2: Write each missing test,** see it fail only if the behaviour is missing (then fix the door, in the smallest way, and say so in *Recorded in the build*), else see it pass on first run and check it can fail (break its assertion once).
- [ ] **Step 3: Build and run the whole suite.** Green.
- [ ] **Step 4: Commit** (`Tests (#1571): …`, a door's fix under its own concern), tick, push.

### Task 5: The docs and the release steps

**Files:**
- Modify: `docs/customizable-workflow/engine-v31.md`, `registry-operations.md`, `package-format-library.md`; `docs/CONFIGURATION.md`; `docs/customizable-workflow/package-format-v31/09-engine-and-pages.md` (§§ 1.3, 2.1), `10-migration-and-tools.md` (where it says the setting admits 31), `index.md` § 5 step 4 (only if a sentence there is no longer true of this build)

- [ ] **Step 1: What is true now.** Everywhere these docs say 31 runs *only where the preview setting lists it*, or that the compiled-in lists are 5–30, say what this build does: both lists hold 5–31; `WorkflowPackageManifestJson.ReaderSpecVersions` (5–30) is what the 5–30 reader reads; the preview setting may list nothing and a value stops the host (D6's sentences, word for word); `SpecVersionAdmission.Runs31` is always true; a 5–30 host no longer exists, so the 31 agents catalogue is resolved at every startup. Titles that say *(preview)* lose it. The spec parts change only in those statements of fact; no rule and no numbered sentence changes.
- [ ] **Step 2: The release steps.** In `engine-v31.md`, the section *Before 31 leaves preview* is followed by **Releasing 31 (#1571)**, and `registry-operations.md` points to it. It says, in order:
  1. **What must be done first** (`index.md` § 5): the contracts are released and `m39-build` is merged with 31 off; the satellites are updated; the go/no-go gate holds on dev (its five conditions, by reference); the owner's conditions in *Before 31 leaves preview* hold; record storage is set up (`ConsultGenerationRecordStorage__BlobServiceUri`, container `job-records`); the operator has checked that `judgement` version 1 exists in Foundry; the package-format release that lists 31 as supported is approved under a **new version number**, released, and this build's pin moved to the released commit (never the branch's commit, never a reused number).
  2. **The owner tests this build on dev** before it is released: it starts with the preview setting removed; the migration, 31 jobs and 5–30 jobs all work.
  3. **The deployment:** stop new jobs and drain as *The drain* says; **remove `WorkflowPackages__PreviewSpecVersions`** from the app's settings as part of the deployment (with it still listing 31 the host does not start, and says so); deploy; check `Public/Engine` attests 31 under `AcceptedSpecVersions` with an empty `PreviewSpecVersions`.
  4. **Once this build is live, 31 is on for every eligible account, with no separate switch.** What follows is `index.md` § 5 steps 5 to 7.
  5. **Rolling back** is the previous build with the pins restored (`registry-operations.md`, *Restoring the pins*); the preview setting is not put back on production.
  6. **The PR** stays unmerged until the owner approves the release; if `m39-build` is merged or deleted first GitHub may change the PR's base to `main`, so its base is checked before anything is done with it.
- [ ] **Step 3: `docs/CONFIGURATION.md`:** the setting's row says what it does in this build.
- [ ] **Step 4: Check the docs' own tests** (`dotnet test tests/Consultologist.Api.Tests.csproj --filter "FullyQualifiedName~Docs|FullyQualifiedName~PublicByDesign|FullyQualifiedName~V31Contracts"`, and any test that reads these files: grep the tests for each file's name). Then the whole suite. Green.
- [ ] **Step 5: Commit** (`Docs (#1571): …`), tick, push.

## The matrix

*(Task 4 fills this: door × 5, 30, 31, refused → the test's name.)*

## Recorded in the build

*(Each task adds a line for any choice this plan does not state, and Task 3 lists the tests it removed.)*

- Task 1: the uses the table lacked are the two added rows of the table above; no src or scripts use was missing. `scripts/migrate-workflow-package.cs`'s refusal says the specVersion is *"not one the 5 to 30 reader reads (5, 6, …, 30)"* (it said *"the engine accepts"*); no test asserts it.
- Task 2: the catalogue sweep decides a stamped 31 version from the manifest's `specVersion` before `CatalogStrands.Check` (a 31 manifest's object `inputs` do not read as a 5–30 manifest), so `CatalogStrandSkips` gains no `Spec31`. The existing `UnstampedVersionListingTests.TheCatalogStrandSweep_DoesNotCountAnUnstamped31AsAVersion` (the brief's `AnUnstamped31Version_IsNotCounted`) now asserts its stamped 31 in `Spec31`, not `SkippedUnsupportedSpec`; its unstamped assertions are unchanged. Pin health answers a 31 manifest met by the 5–30 store with S09-001 where 31 is not admitted, as `WorkflowPackages.NotLoadedAt31` does. `PinHealthTests.Reporter_ResolvesEachDistinctRefOnce_ThroughTheStore` gives its registry the `general@latest` pointer, so the 31 store resolves the default pin as the 5–30 store does. The script also counts 31 versions in its formats pass, on that pass's line; no test runs the script (Task 4's row).
- Task 2, review round 1 (controller ruling: *How 5–30 packages and jobs run does not change* outranks D4's first wording): pin health answers from an unreadable 31 load only after the 5–30 store meets a 31 manifest; a 5–30 pin on an unreadable registry keeps `PinHealth.Classify`'s outcome (`A30Pin_WhenTheRegistryCouldNotBeRead_IsUnreadable_AsBefore`). D4's row says so.
- Task 3: the package format's branch is `m39-area-19` at `04ec92d` (draft PR Consultologist/consultologist-package-format#46 into `m39-build`); `directories` sits before `conformance` in `spec-versions.json`; `package-format-v31.md` § 8.3.1 keeps S09-001's sentence word for word and says it now names the version refused, its list ending in 31; § 8.3.2 is left as written. `validate.yml`'s link check reports the same five links on the branch as on `m39-build` (directory links under `v31/` in the README, and `url`), none new; its other inline checks pass. The 5–30 validator answers an admitted version the reader does not read before any rule, whatever `accepted` a test passes. `SpecVersionAdmissionTests.NotSupported_ListsTheVersionsTo31` asserts the sentence for 4 and 32 by equality, since S09-001's row names 31. The tests that refused 31 as the version after the set refuse 32: `WorkflowV11GateTests` and `WorkflowV12GateTests` `.ThirtyOneIsRefused_NamingTheSet` are `ThirtyTwoIsRefused_NamingTheSet`, `WorkflowV26Tests` to `WorkflowV30Tests` `.ThePublicEntry_Accepts<N>_SinceTheBump_AndRefuses31` are `…_AndRefuses32`, `WorkflowV8ValidationTests.SpecVersion8_IsAcceptedByTheValidatorGate` refuses 32; `WorkflowV5ValidationTests.Validate_RejectsUnsupportedSpecVersions` and `WorkflowV8Tests`' exact store list change only in the list. A 30 start once compared with the preview off is compared with the starter built without its 31 branch (`V31JobStartTests.Start(v31Branch: false)`): `ARegistryFailure_IsAnsweredAsWithThePreviewOff` is `ARegistryFailure_IsAnsweredAsWithoutThe31Branch`, `A30Package_WithThePreviewSettingOn_StartsExactlyAsBefore` is `A30Package_StartsExactlyAsWithoutThe31Branch`, and `A5To30Start_ResolvesItsRefsExactlyAsBefore` compares the same way. `A30Start_NeverReadsThe31EnginesCapabilities` and `V31PackageContentTests.Ingest_OfA5To30Zip_IsUnchanged` are facts (31 on), no longer theories over the setting. `CompositionTests.WithPreviewUnset_NoRegistrationAndNoFunctionClass_ReadsTheV31Catalogue` is `NoRegistrationAndNoFunctionClass_ReadsTheV31Catalogue_WhenBuilt`. `EngineAttestationTests.Describe_ListsThePreviewVersionsApart` is replaced by `Describe_Attests31_AndNoPreviewVersions`. The Web tests `WithTheEngineAccepting31_AndNoPreview_…` and `EndpointUrlTests.TheEngineView_Binds31AmongTheAcceptedVersions_AndAnEmptyPreview` pass before the bump too: the Web reads whatever the attestation lists.
- Task 3, the tests removed: `SpecVersionAdmissionTests.Unset_AdmitsOnlyTheCompiledInList`, `.Unset_WithNoSettingAtAll_AdmitsOnlyTheCompiledInList`, `.Listed31_IsAdmittedBesideTheList`, `.AnUnimplementedOrMalformedValue_StopsTheHost`, `.NotSupported_IsS09001`, `.TheCompiledInSets_AreUnchanged` (replaced by Step 1's, and `AMalformedOrUnimplementedValue_StopsTheHost` for `x`, `31;` and `-1`); `CompositionTests.TheHostsStartup_LoadsThe31AgentsCatalogue_SoADefectStopsTheHost` and `.WithPreviewAdmitting31_StartupResolvesIt` (replaced by `TheHost_WithNoPreviewSetting_Resolves31sCatalogueAtStartup`), `.WithPreviewUnset_StartupNeverReadsTheV31Catalogue`; `V31JobStartTests.WithoutThePreviewSetting_A31PackageIsS09001_As400`; `PinHealthTests.A31Pin_WhereThirtyOneIsNotAdmitted_IsStranded_WithS09001`; `CompiledPackageStoreTests.WithoutThePreview_ReadsNothing`; `V31PackageContentTests.Content_WithThePreviewUnset_AnswersA31VersionWithS09001_As400`, `.TheDiagramRoute_RefusesWhen31IsNotAdmitted`, `.Ingest_OfA31Zip_WithThePreviewUnset_IsS09001_As400`; `V31PackageDescriptionTests.Current_WithThePreviewUnset_AnswersA31PinWithS09001_As400`; `V31StartChecksRouteTests.A31RefWithThePreviewOff_IsA400_WithS09001`; `V31PackagePublisherTests.WithThePreviewSettingUnset_A31Publish_AnswersS09001_AndReadsAndWritesNothing`; `MigratePackageTests.Where31IsNotAdmitted_TheRouteAnswersS09001As400_AndNothingIsRead`; and the second half of `OperatorWeeklySummaryTests.WithNoSchedule_TheTimerIsOff` (with the setting unset a run reads and sends nothing; the test is kept).
