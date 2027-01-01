# specVersion 32 scaffold Implementation Plan (Milestone 40, slice 1, plan 1)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Revised 2026-12-25** for the rulings made since it was written on 2026-12-13
> (`design-rulings.md`; `SESSION-LOG.md`, session 15; `migration-round.md`), and for how
> factoryctl 0.3.0 runs a build. What changed: the build is run by factoryctl, as area 00; the
> design folder's `index.md` and the runbook are written already, so the old Task 1 is gone;
> the content repositories are pushed to directly; the Web gets browser tests as well; the
> fixtures are raised with their hand edits laid over; the re-render script is made (R171) and
> the renaming rule has rules 2a and 2b (R172); and the provenance contract's `version` is set
> (R216). The task numbers are those of the first writing, less Task 1.

## Context

Milestone 40 builds specVersion 32 in six slices (`docs/customizable-workflow/m40/triage.md`, parent issues #1605 to #1610). Before any slice can add behaviour, 32 has to exist. This plan is that first step and adds no feature: after it, 32 is a preview version on the dev app, and a 31 package raised to 32 behaves exactly as it did at 31. The next plan is the renames and regroupings, then the line-ending switch, then the converter (`migration-round.md`, A16 and A17).

The owner ruled the shape on 2026-12-13:

- 31's code is **copied to V32 and then strictly frozen**: after the freeze commit nothing under the two V31 source folders is ever edited, fixes included. All later work happens in V32.
- 32 gets its own copy of 31's tests; 31's tests keep running.
- The build is run by factoryctl, as build `m40`: branch `m40-build`, one area per approved plan, each area on its own branch `m40-area-NN` with one pull request. This plan is area 00. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; a session follows it, and where this plan and the runbook's standing rules differ, the runbook wins.

**Goal:** specVersion 32 exists as a preview version that publishes, runs and records exactly as 31 does, in its own frozen-from-31 code lineage.

**Architecture:** `src/Consultologist.PackageFormat/V31/` and `src/Consultologist.Api/V31/` are copied to `V32/` by a fixed renaming rule, leaving out the 30→31 migration and the weekly summary. Shared doors outside those folders ask the 32 store first, then 31, then 5–30, and choose by the job's `PackageSpecVersion`. 32 is admitted only where `WorkflowPackages__PreviewSpecVersions` lists it.

**Tech Stack:** .NET 10, Azure Functions isolated worker, Durable Functions, xUnit, NSubstitute, bUnit. No new package.

**Spec:** the owner's rulings above and the decisions table below. `docs/customizable-workflow/package-format-v32/index.md` states what the scaffold changes from 31 and what it does not; it is on `main` already, and Task 13 adds the freeze commit to it. Background: `docs/customizable-workflow/m40/triage.md`, `docs/customizable-workflow/package-format-v31/plans/area-19-turn-on-specversion-31.md` (the precedent for a preview version).

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, this plan's own file, `scripts/m39-build/`, and `docs/customizable-workflow/package-format-v31/` (the whole folder). The driver refuses a pull request that touches one.
- **The freeze:** after Task 3's commit, no file under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes. `tests/V31FrozenTests.cs` enforces it.
- **Commits are signed with the build user's own key,** which the server's git configuration sets; a session never changes that configuration and never commits unsigned (`SESSION-LOG.md`, session 15, ruling 1).
- **Nothing is merged, tagged, released or deployed by the session.** The pull request targets `m40-build`, and the driver merges it.
- **No 32 version is published to a public registry** while 32 is a preview (dev and production share the public registries, `docs/CONFIGURATION.md:33`).
- **Fictional inputs only** in every test and fixture.
- **Never a blanket `31`→`32` replace, and never `V31`→`V32` inside a longer name.** Only the renaming rule in Task 5, whose rules 2a and 2b change the whole words `V31` and `v31` and nothing else.
- Every task ends with `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` green, and is pushed.
- Commit subjects: `Docs|Api|PackageFormat|Tests|Web (#<area issue>): …`, as the runbook says.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The copy leaves out the 30→31 migration (`PackageFormat/V31/Migration/`, 20 files; `Harness/ByteEquivalence.cs`, `ChoiceClassifiers.cs`, `ExpectedDifferences.cs`, `KeyMap.cs`, `MigrationReport.cs`), the Api's `MigratePackage.cs`, `RestorePin.cs`, `OutstandingHandEdits.cs`, and `OperatorWeeklySummary.cs`. 165 format-library files and 35 Api files are copied. | owner |
| D2 | One last V31 edit before the freeze: the endpoint attributes come off three methods in `V31/RecordRoutes.cs` and `V31/V31StartChecksRoute.cs`; the same function names and routes move to shared shells. | owner |
| D3 | 32 has its own Durable names: `ConsultGenerationOrchestratorV32` and nine activities `…-v32`. 31's are untouched. | owner (own function names) |
| D4 | V32 calls the shared job entity's existing operations (`RecordV31Header`, `RecordV31Progress`, `RecordV31Rows`, `RecordV31Seal`); those names are serialised state and are not renamed. | plan |
| D5 | A 32 job is stored as record storage 12, `effectiveInputHash` definition 7, node hash 7, deliverable hash 4. **For the scaffold only:** storage becomes 13 at the first change to the record, and each hash list gains one number with the line-ending switch (`design-rulings.md`, R27 and R203). | owner (storage); plan (the rest) |
| D6 | Dialect and built-in format ids stay `urn:consultologist:spec:31:…`; contract schema ids move to `spec:32:schema:…`. | owner |
| D7 | Seven sentences that name the package's own version say 32 (A02-004, S02-023, S02-010, S02-046, `AgentBindings.cs:99`, `PackagePublishSentences.cs:112,115`). No other sentence changes. | plan |
| D8 | Dispatch: for a package, the 32 store, then 31, then 5–30. For a job, by `PackageSpecVersion`. Code that only reads or deletes rows and blobs by job id keeps using V31's stores for both versions. | plan |
| D9 | `SpecVersionAdmission.Implemented = [32]`; the V32 agents catalogue is resolved at startup only when 32 is admitted. | plan |
| D10 | The Web's source is not changed: its gates are `>= 31`, so a 32 package already opens read-only and Create draws its inputs. It gets render tests and version-32 copies of the five version-31 browser test files (`SESSION-LOG.md`, session 15, ruling 11). | plan; owner (the browser tests) |
| D11 | The 31→32 raise is a library function plus a `--to 32` form of the existing script. No new HTTP door here; a bulk publish door is built in slice 6 (`migration-round.md`, A9; `design-rulings.md`, R170). The function is the first form of a rewriter that each later plan adds its steps to (`migration-round.md`, A1 and A15). | plan |
| D12 | Contract repositories carry 32 as preview on their own `m40-build` branches, which the session pushes to directly (`SESSION-LOG.md`, session 15, ruling 8); `agents/v32/` is a copy of `agents/v31/`, its two agents with the tool included, until slice 2 (`design-rulings.md`, R249). In the provenance contract only `version` changes, to the version 32 will be released as, so that a preview job is never stamped with 31's (`design-rulings.md`, R216); its lists and its `preview` block stay as they are until the line-ending switch (R203). | plan; owner (R216) |
| D15 | The provenance contract's `version` on `m40-build` is `v2027.01.1`. It need only be of the form `vYYYY.MM.N` and not yet published; the owner may name another before the release. The engine has one vendored copy of the contract, so from this task a 31 job run by a build of `m40-build` is stamped with that version too; that is so on dev until the release, and in production the contract is released before the engine is deployed (`design-rulings.md`, R203). The owner kept the value (R262). | owner |
| D13 | Goldens regenerate with `GOLDEN_UPDATE_V32=1` and conformance with `CONFORMANCE_EXPORT_V32`, in V32's own folders. | plan |
| D14 | Tests of shared code that live in `tests/V31Engine` (such as `SpecVersionAdmissionTests.cs`) may change when the shared code does. | plan |

## Owner actions (not tasks)

Before the area starts. **This one list approves areas 00, 01 and 02 together** (R993), in this order; plans 02 and 03 point to it. Nothing is run while a build runs.

1. **Merge `m40-planning` into `main`** with a merge commit. It changes only `docs/`, so it deploys nothing (R987 to R992). `add plan` reads a plan from the base branch, `main`, and the runbook must be there before the first run.
2. **Add `m40-build` to `.github/workflows/tests.yml` on `main`,** beside `m39-build` (the `push` and `pull_request` branch lists). A session cannot: `.github/` is protected. Without it an area's pull request into `m40-build` gets no `test` or `e2e`, and the gate never passes.
3. **Install the build on factoryctl 0.5.0,** in the order `factoryctl setup m40` prints (`/usr/share/doc/factoryctl/docs/08-distribution.md`, "Installing a build"; R998). The server accounts are `factory-build-1` and `factory-driver-1` (R999), a pair later builds reuse one after another:
   - the config, with its ntfy topic set: `sudo factoryctl init config file m40 docs/customizable-workflow/m40/factoryctl-m40.toml` (the server's copy holds the topic; it carries `claude_version` 2.1.330 and `effort` `high`, R995, R996; 0.5.0 needs no change to it), then `sudo factoryctl init accounts m40`;
   - the admin's steps `setup` prints as its steps 4 to 7: sudo, SSH, `safe.bareRepository`, and Claude Code 2.1.330 unpacked under `/opt/factoryctl/claude/`;
   - `sudo factoryctl init credentials m40`, and the tokens and keys it lists. Both tokens are fine-grained, on the machine account `Consultologist-Factory` (R266), with **Only select repositories**: `Consultologist-Blazor`, `consultologist-package-format`, `consultologist-agents` and `consultologist-provenance`, and an expiry. The session token: Contents and Metadata read; Issues and Pull requests read and write. The driver token: Contents, Issues and Pull requests read and write; Metadata read; Administration, Secrets, Actions and Environments read. The organisation approves both;
   - `sudo factoryctl init checkouts m40`, which clones the four repositories and gives the driver read access;
   - `sudo factoryctl init settings m40`, `sudo factoryctl init units m40` (it reloads systemd), then `sudo systemctl enable --now factoryctl-session-m40.socket`; `init tool` and the journald socket only if `doctor` says they are missing (the test builds installed them);
   - as `factory-driver-1`, `factoryctl stage config m40`, then `<name>`, `<email>`, `<signing key>` and `<model>` filled in the staged copy, then `factoryctl accept config m40`;
   - as the owner, the `gh api -X POST repos/<repo>/rulesets` commands `setup` prints;
   - `BUILD-RUNBOOK.md`'s step 2 on `main`, by the owner's hand: the worktree path `/home/m40-build/Projects/Consultologist-Blazor-worktrees/m40-area-{area}` becomes `/home/factory-build-1/Projects/Consultologist-Blazor-worktrees/m40-area-{area}` (R999);
   - `sudo factoryctl doctor m40` until every row passes; it also shows whether the three submodules pass the tamper check;
   - `factoryctl runbook m40`, compared with `BUILD-RUNBOOK.md`: a name that differs is corrected in the runbook before the first run.
   `factoryctl run` is not started in this step: steps 4 to 7 come first. The config's `[content_repositories]` names the three contract repositories, each with its own deploy key.
4. **Create the parent issue and the three area issues** (`M40 build, area 00: the scaffold`, `… area 01: the renames and regroupings`, `… area 02: the line-ending switch`; label `m40-area`).
5. **Approve this plan:** `sudo factoryctl add plan m40 00 docs/customizable-workflow/m40/plan-01-scaffold.md`.
6. **Approve plan 02:** `sudo factoryctl add area m40 01`, then `sudo factoryctl add plan m40 01 docs/customizable-workflow/m40/plan-02-renames.md`.
7. **Approve plan 03:** `sudo factoryctl add area m40 02`, then `sudo factoryctl add plan m40 02 docs/customizable-workflow/m40/plan-03-line-endings.md`.

**Once pinned, an approved plan's file changes only on the owner's word** (R994), and `add plan` is run again to replace the pin, since `stop_on_plan_change` stops the build on any change. A later ruling that bears on this plan is written into the later plan that builds it.

After the area merges:

4. Deploy dev by `workflow_dispatch` with `WorkflowPackages__PreviewSpecVersions=32`, and make check 4 of *Verification* below.

At the production switch, not now: merge each contract repository's `m40-build` into its `main` with a merge commit, never a squash, so the pinned commits stay reachable.

## Review Focus

1. **A 31 job in flight across the deploy** must replay unchanged → `V31FrozenTests.TheV31Sources_AreAsFrozen`, the three preserved function names and routes (Task 3).
2. **A defective `agents/v32` must not stop a production host** → `AHostNotAdmitting32_DoesNotReadTheV32Catalogue` (Task 6).
3. **A 32 package must not reach production** by publish, import or pin → the not-admitted rows of `PackageDoorsTests` answer S09-001 and write nothing (Task 8).
4. **31 code must not interpret a 32 record, and a drain must not strand 32 jobs** → `A32JobsRecord_IsSealedByThe32Sealer`, `AParked32Job_IsScheduledOnItsOwnOrchestrator` (Task 9).
5. **A rename must not reach a shared name or a format id** → the inverse-rename diff (Task 5), `IdenticalTo31Tests` (Task 11).

---

### Task 2: Pin the three endpoints before moving them

**Files:**
- Modify: `tests/FunctionRegistrationTests.cs`

- [ ] **Step 1:** Add `TheRecordAndStartCheckFunctions_KeepTheirNamesAndRoutes`. It asserts function names `GetConsultGenerationJobRows`, `GetConsultGenerationJobRecord`, `WorkflowPackageStartChecks` exist once each with routes `ConsultGenerationJobs/{jobId}/Rows`, `ConsultGenerationJobs/{jobId}/Record`, `WorkflowPackages/Current/StartChecks`, and that their declaring types are **not** in namespace `Consultologist.Api.V31`.
- [ ] **Step 2:** Run `dotnet test tests/Consultologist.Api.Tests.csproj --filter "FullyQualifiedName~FunctionRegistrationTests"`. Expected: the new test fails on the namespace assertion.
- [ ] **Step 3:** Commit.

### Task 3: The seam, and the freeze

**Files:**
- Modify (last time): `src/Consultologist.Api/V31/RecordRoutes.cs` (`:47`, `:112`), `src/Consultologist.Api/V31/V31StartChecksRoute.cs` (`:32`) — remove `[Function]`, `[HttpTrigger]`, `[DurableClient]` attributes only; methods and signatures stay.
- Create: `src/Consultologist.Api/Jobs/ConsultGenerationRecordFunctions.cs`, `src/Consultologist.Api/Workflow/WorkflowPackageStartChecksFunction.cs`
- Modify: `src/Consultologist.Api/ApiServices.cs` (registrations beside lines 242 and 254)
- Create: `tests/V31FrozenTests.cs`

**Interfaces:**
- Produces: `ConsultGenerationRecordFunctions.GetRowsAsync` / `GetRecordAsync` and `WorkflowPackageStartChecksFunction.GetStartChecksAsync`, carrying the three function names and routes and, for now, delegating to the V31 methods. Tasks 8 and 9 add the 32 arm here.

- [ ] **Step 1:** Make the edit and the two shells. Apply `FunctionCors` in the shells exactly as the V31 methods do today.
- [ ] **Step 2:** Run Task 2's filter plus `FullyQualifiedName~RecordRoutesTests|FullyQualifiedName~V31StartChecks`. Expected: pass.
- [ ] **Step 3:** Write `V31FrozenTests.TheV31Sources_AreAsFrozen`: SHA-256 over the sorted relative paths and bytes of every file under the two V31 source folders, compared with a constant recorded now. Its failure message: "specVersion 31's source is frozen (Milestone 40). Make the change in V32."
- [ ] **Step 4:** Full build and test. Commit: this is **the freeze commit**. Task 13 records its hash in `index.md`.

### Task 4: Contract repositories, first pass

**Files (in the submodules, on their `m40-build` branches):**
- `external/consultologist-package-format`: create `v32/` from `v31/`; `specVersion` 32 in `bounds.json`, `constants.json`, `profile.json`, `sentences.json`, `conformance/index.json`; `const 31`→32 and `$id`/`$ref` to `spec:32:schema:*` in `v32/schemas/`; dialect and format ids untouched (D6); the D7 sentences; `scripts/check-v32.py`; `package-format-v32.md` (a short delta document); `spec-versions.json` gains only `"preview": { "32": { "document": "package-format-v32.md", "directory": "v32" } }`.
- `external/consultologist-agents`: `agents/v32/` as a copy of `agents/v31/`; `scripts/check-v32.py`.
- `external/consultologist-provenance`: one paragraph in `provenance-record.md` (a preview 32 job is storage 12 with `packageSpecVersion` 32); `provenance-versions.json`'s `version` becomes D15's value and nothing else in that file changes; `scripts/check-v32.py`, from `check-v31.py` without its two holds that `version` equals `main`'s and that `preview` is four empty lists (`design-rulings.md`, R216 and the note under it).
- Create: `tests/V32ContractsTests.cs`

- [ ] **Step 1:** Write `V32ContractsTests`: `ThePreview_Holds32`, `ThirtyTwo_IsNotSupportedYet` (`supported` ends at 31), `TheV32Folders_Exist`, `TheEngineAt31_StillSeesItsOwnSets` (`directories.31 == "v31"`, last storage version 12), `TheProvenanceVersion_Is32s` (the vendored file's `version` is D15's value, and `EngineAttestationTests`'s form check still passes). Run: fails.
- [ ] **Step 2:** Make the three content commits, each on that repository's `m40-build` (created from its default branch if missing), and push each directly. Then move the three submodule pins to the pushed commits. The driver merges a pin only when its new commit is on that repository's `m40-build` and its old commit is an ancestor, so pin nothing else.
- [ ] **Step 3:** Run `--filter "FullyQualifiedName~V32ContractsTests|FullyQualifiedName~SpecVersionSetTests|FullyQualifiedName~ProvenanceVersionSetTests|FullyQualifiedName~V31ContractsTests"`. Expected: pass. Commit.

### Task 5: Copy the format library

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/` (165 files; D1's 25 left out)

**Interfaces:**
- Produces: namespaces `Consultologist.PackageFormat.V32`, `.Run`, `.Templates`, `.Harness`, `.Publish`, `.Diagram`; `V32.PublishedStamp.SpecVersion == 32`.

**The renaming rule (copied files only, in this order):**
1. Namespaces `Consultologist.PackageFormat.V31` → `.V32`.
2. Identifiers by whole word: `\b(I?)V31(?=[A-Z])` → `$1V32`, and a trailing `V31` on a type name → `V32`; file names likewise.
2a. A bare `V31` as a whole word, `\bV31\b` → `V32`: a qualifier such as `V31.Templates.BodyComposer`, an enum member, and the word in a comment or a message ("V31 record sealed."). 66 lines in what is copied (`design-rulings.md`, R172).
2b. The whole token `v31`, `\bv31\b` → `v32`, in strings, paths and comments: a contract folder (`"v31"`, `v31/conformance/…`, `agents/v31`), a script's file name (`-v31.cs`) and a Durable activity's name (`deliver-v31`, by D3). 141 lines in what is copied. It does not match `v31Branch`. By hand afterwards: `bulk-publish-v31.cs` and `restore-pins-v31.cs` are changed back wherever a copied file names them, since those scripts are not copied (`design-rulings.md`, R172).
3. **Keep, never rename** (shared names): `RecordV31Header`, `RecordV31Progress`, `RecordV31Rows`, `RecordV31Seal`, `ConsultGenerationV31Header|Progress|Rows|Tokens|Seal`, `ConsultV31ProgressState`, `V31Progress`, `ConsultMarkdown.Pipeline31`, `Extensions31`, `EffectiveInputHashVersionAt31`, `NodeHashVersionAt31`, `WorkflowOutputHashVersionAt31`, `DeclaredInput31`.
4. Literals by hand (a number written as `31` is never changed by a rule): `ResolveCompiler.cs:37` `SpecVersion = 32`; `PublishedStamp.cs:21` → 32; `SourceParser.cs:159` `number == 32`; `PublishedTypeRegistry.cs:20` `"package-format/v32"`.
5. The D7 sentences say 32.
6. Not changed: `FormatDialect.DialectId`, `PlanFormats.TextIds`, the date `9999-12-31` in `JsonLogicFunctions.cs:71`.

- [ ] **Step 1:** Copy and apply the rule.
- [ ] **Step 2:** `dotnet build Consultologist.sln`. Expected: success.
- [ ] **Step 3:** The inverse-rename check: in a scratch directory apply the inverse of rules 1, 2, 2a and 2b to the V32 tree and `diff -r` it against V31. Expected: the only differing lines are those of rules 4–5 and the two script names 2b changes back, and the only missing files are D1's. Paste the diff into the pull request.
- [ ] **Step 4:** `--filter "FullyQualifiedName~V31FrozenTests"` passes. Commit.

### Task 6: Copy the Api and admit 32 as preview

**Files:**
- Create: `src/Consultologist.Api/V32/` (35 files, same rule, namespace `Consultologist.Api.V32`; by hand: `V32PackagePublisher` `specVersion == 32`, `V32AgentsCatalogue.Folder = "v32"`, `admission.Runs32`, `WorkflowPackages.NotLoadedAt32`, and the log and exception strings that say 31)
- Modify: `src/Consultologist.Api/Jobs/ConsultGenerationState.cs` (`ConsultGenerationActivityNames`, nine `…V32` constants beside 3165–3207: `run-agent-node-v32`, `render-node-v32`, `evaluate-rule-v32`, `deliver-v32`, `alert-operator-v32`, `load-plan-v32`, `load-run-inputs-v32`, `write-record-rows-v32`, `seal-record-v32`)
- Modify: `src/Consultologist.Api/Workflow/SpecVersionAdmission.cs` (`Implemented = [32]`; `Runs32 => Admits(32)`)
- Modify: `src/Consultologist.Api/ApiServices.cs` (`ResolveAtStartup`; V32 twins of the V31 registrations at 140–260, minus D1's four)
- Modify: `src/Consultologist.Api/Consultologist.Api.csproj` (four `<None Include>` links beside 76–81 for `agents\v32\*.json`, `agents\v32\formats\*.json`, `package-format\v32\formats\*.json`, `package-format\v32\renderers\*`)
- Modify: `src/Consultologist.Api/Agents/AgentAttempt.cs` seam (it returns `V31.Run` kinds; `RunAgentNodeV32Activity` maps them at the call)
- Modify: `tests/V31Engine/SpecVersionAdmissionTests.cs` (D14), `tests/FunctionRegistrationTests.cs`, `docs/CONFIGURATION.md:493`

**Interfaces:**
- Produces: `SpecVersionAdmission.Runs32`; `V32.V32JobStarter`, `V32.V32PackagePublisher` (`IsV32`), `V32.ICompiledPackageStore`, `V32.RecordSealers`, `V32.RecordRoutes`, `V32.V32StartChecksRoute`, `ConsultGenerationOrchestratorV32`.

- [ ] **Step 1:** Write the tests: `ASettingListing32_AdmitsIt`, `WithNoSetting_32IsNotAdmitted`, `AHostNotAdmitting32_DoesNotReadTheV32Catalogue`, `AHostAdmitting32_WithABadCatalogue_DoesNotStart`; extend `EveryFunctionName_IsRegisteredOnce` expectations with the ten V32 names. Run: fail.
- [ ] **Step 2:** Copy, wire, fix what the compiler lists at shared seams.
- [ ] **Step 3:** Run the filter for those classes, then the full suite. Commit.

### Task 7: Copy the tests

**Files:**
- Create: `tests/V32Source`, `V32Types`, `V32Logic`, `V32Resolve`, `V32Templates`, `V32Run`, `V32Engine`, `V32Publish`, `V32Diagram` with their goldens and fixtures; `tests/V32BuiltInRenderersTests.cs` (namespaces `Consultologist.Api.Tests.V32<Area>`)
- Not copied: `tests/V31Migration/` and any file that references D1's types; list each in the pull request.
- `tests/V32Publish/ScriptsTests.cs` is copied in part: the tests of the publish pipeline come over (31's lines 62 to 123, and 179). The tests that read a script's file (31's lines 151 to 259) are left for Task 10, which makes the 32 scripts. The bulk publish tests (31's line 291 to the end) are not copied: `BulkPublishScript` is shared code that 31's tests already cover, and 32 has no bulk publish script (`migration-round.md`, A9).

- [ ] **Step 1:** Copy by the same rule. Where a test built its package by migrating a 30 one, a new helper `tests/V32Scaffold/Raised.cs` (`Raised.From31(string fixtureName)`) raises the 31 fixture instead: the package under `tests/Fixtures/ByteEquivalence/migrated/` with its folder under `hand-edits/` laid over it, as `MigrationFixture.Edited` lays it. `migrated/` alone is the 30-to-31 migration's raw output, and twelve of its packages do not publish without their hand edits (uses Task 10's function; until then the helper reads the 31 files and rewrites `specVersion` itself, and Task 10 replaces that body).
- [ ] **Step 2:** Regenerate V32 goldens with `GOLDEN_UPDATE_V32=1` and read the diff against V31's goldens: expected differences are only the version number and the two hashes. Export conformance with `CONFORMANCE_EXPORT_V32` into the package-format checkout, push, re-pin.
- [ ] **Step 3:** Check that nothing was missed: `grep -rn -i "v31" tests/V32* tests/V32BuiltInRenderersTests.cs`. Rules 2a and 2b change the whole words; a copied test that still named a 31 file, folder or script would read it and pass. Expected: only the keep list's names (rule 3), `v31Branch`, and any line listed in the pull request with the reason it is meant to name 31. The same search over `src/Consultologist.PackageFormat/V32` and `src/Consultologist.Api/V32` is run in Tasks 5 and 6.
- [ ] **Step 4:** `--filter "FullyQualifiedName~Tests.V32"` green; the count of `FullyQualifiedName~Tests.V31` tests is unchanged from before this task. Commit.

### Task 8: Package doors

**Files:**
- Modify: `Workflow/WorkflowPackagePublisher.cs` (`:81`, `:318`; add `PublishV32Async`), `Workflow/WorkflowPackageIngestor.cs` (`:69`, `:127`), `Workflow/WorkflowPackages.cs` (`:94`, `:113`, `:151`, `:428`, `:472`, `:552`, `:592`), `Workflow/AccountPackageListing.cs:146` (`IsUnstamped31` widened to 31 or 32), `Workflow/CatalogStrandSweeper.cs:73` and `CatalogStrands.cs:29` (`Spec32`, appended last), `scripts/check-catalog-strands-packages.cs`, `Workflow/PinHealthReporter.cs:72-110`, `Workflow/WorkflowPackageStartChecksFunction.cs` (32 arm)
- Test: `tests/V32Scaffold/PackageDoorsTests.cs`

- [ ] **Step 1:** Write `PackageDoorsTests`, each door twice (32 admitted; 32 not admitted): `Publish_A32Package_IsStored` / `…_AnswersS09001AndWritesNothing`; `Import_…`; `Describe_…`; `Content_…`; `Diagram_…`; `PinHealth_A32Pin_IsHealthy`; `StrandSweep_Counts32`; `StartChecks_A32Package_AreAnswered`. Run: fail.
- [ ] **Step 2:** Implement by D8.
- [ ] **Step 3:** Run the class, then the full suite. Commit.

### Task 9: Job doors

**Files:**
- Modify: `Jobs/ConsultGenerationJobStarter.cs` (`:209`, `:237`, `:356`, `:378`: an optional `V32.V32JobStarter? v32`, appended last, tried first; `:2053`, `:2180`: a `>= 32` arm calling V32's `RecordRoutes.OfferedText`), `Email/EmailIntakeProcessor.cs:498-502`, `Forms/FormsIntake.cs:236`, `Jobs/EngineDrain.cs:205`, `Jobs/AdminDrain.cs:28-32`, `Jobs/ConsultGenerationTransport.cs` (`:111`, `:872`: sealer by the job's version), `Jobs/TextRetentionSweep.cs` (`:87`, `:106`, `:279`), `Jobs/ConsultGenerationRecordFunctions.cs` (32 arm)
- Test: `tests/V32Scaffold/JobDoorsTests.cs`

- [ ] **Step 1:** Write the tests: `A32Package_StartsOnTheV32Orchestrator`, `A31Package_StillStartsOnTheV31Orchestrator`, `AParked32Job_IsScheduledOnItsOwnOrchestrator`, `A32JobsRecord_IsSealedByThe32Sealer`, `Cancel_A32Job_SealsWithThe32Sealer`, `TextRetention_A32Job_DropsItsText`, `Rows_And_Record_OfA32Job_AreServed`, `APreviousRunAt32_IsOfferedAsAnInput`, `EmailIntake_And_Forms_AtA32Pin_Start`. Run: fail.
- [ ] **Step 2:** Implement by D8. Left as they are: `ConsultGenerationState.cs` ladders (`:46`, `:353`), `ConsultMarkdown.For`, `ConsultDocumentPdf`, `AccountClosure`, the 31-only operator doors.
- [ ] **Step 3:** Run the class, `DurablePayloadReplayTests`, then the full suite. Commit.

### Task 10: The 31→32 raise, and the check and re-render scripts

**Files:**
- Create: `src/Consultologist.PackageFormat/WorkflowPackageMigration31To32.cs`, `src/Consultologist.PackageFormat/Migration32Script.cs`, `scripts/check-workflow-package-v32.cs` (from `-v31.cs`, V32 namespaces, the `v32` contract folder)
- Create: `scripts/rerender-workflow-packages-v32.cs` (from `-v31.cs` by Task 5's renaming rule. `PublishedStamp.SpecVersion`, which the script compares a stamp's `specVersion` with at 31's line 225, is V32's 32 with no edit of that line. Rules 2a and 2b change the contract folder `"v31"` at line 64, the enum member `StampKind.V31`, and the file name in the usage line. By hand, since no rule changes a number: the header and the four messages that say "31" say 32). No new behaviour (`design-rulings.md`, R171)
- Not copied: `scripts/bulk-publish-v31.cs`, `scripts/restore-pins-v31.cs` (D1; `migration-round.md`, A9)
- Modify: `scripts/migrate-workflow-package.cs` (a `to == 32` block beside `:123`)
- Test: `tests/V32Scaffold/Migration31To32Tests.cs`

**Interfaces:**
- Produces:
  ```csharp
  public static class WorkflowPackageMigration31To32
  {
      public const int Source = 31;
      public const int Target = 32;
      public static Migration32Result Migrate(IReadOnlyDictionary<string, byte[]> files);
  }
  public sealed record Migration32Result(
      IReadOnlyDictionary<string, byte[]> Files, IReadOnlyList<string> Refusals, JsonObject Report);
  ```
  `Migrate` rewrites only `manifest.json`'s `specVersion`; drops `resolve.json`, `lock.json`, `publish.json`; leaves every other file's bytes; refuses a manifest that `WorkflowPackageManifestJson.TryReadSpecVersion` does not read as 31 (a package below 31 is told to run `--to 31` first). `Report` fits `v32/schemas/migration-report.schema.json`: `oldVersion`, `newVersion`, no hand edits, one notice. This is the rewriter's first form: each later plan adds its own steps to `Migrate` (D11).

- [ ] **Step 1:** Tests `OnlyTheManifestChanges`, `ANon31Package_IsRefused`, `A32Package_IsRefusedAsAlreadyThere`, `TheReport_FitsItsSchema`, and script tests beside `tests/V32Publish/ScriptsTests.cs`. Run: fail.
- [ ] **Step 2:** Add to `tests/V32Publish/ScriptsTests.cs` the tests Task 7 left out, 31's lines 151 to 259, each `Script("…-v31.cs")` naming the `-v32` file by rule 2b: the four `TheCheckScript_…` tests, `TheRerenderScript_ListsItsUsage_ItsExits_AndComparesBothHashes`, `TheRerenderScript_WalksNestedNames_ToEveryFolderWithAStamp`, and both `[InlineData]` rows of `TheScripts_SkipLinks_FilesAndFolders_AndSaySo`. Add `The32Scripts_NameNo31Target`: neither 32 script's text holds `"v31"`, `V31` or `-v31.cs`. Run: fail, since neither file exists.
- [ ] **Step 3:** Implement; replace the temporary body of `Raised.From31` (Task 7).
- [ ] **Step 4:** Run the class, `FullyQualifiedName~Tests.V32Publish.ScriptsTests` and `FullyQualifiedName~Tests.V32`. Then publish one raised fixture into a scratch folder laid out as `<name>/<version>/` and run `dotnet run -v q --file scripts/rerender-workflow-packages-v32.cs -- <that folder>`. Expected: exit 0, no difference. Commit.

### Task 11: The proof that 32 behaves as 31

**Files:**
- Create: `tests/V32Scaffold/IdenticalTo31Tests.cs`, `tests/V32Scaffold/ScaffoldDifferences.cs`

**Interfaces:**
- Consumes: `WorkflowPackageMigration31To32.Migrate`; `V31.Publish.PackagePublish.RunAsync` and `V32.…`; `V31.Harness.OfflineRun.RunAsync(RunPlan, OfflineRequest)` and `V32.…`; `SnapshotTest.Fictional`.
- Produces: `ScaffoldDifferences.Allowed = ["packageSpecVersion", "resolveHash", "lockHash"]`, the same set `index.md` lists.

- [ ] **Step 1:** Write the theory over the 22 fixture packages that publish at 31, each taken as `Raised.From31` takes it (with its hand edits laid over). The other three, `example-macros`, `example-macros-warnings` and `example-nested-note`, do not publish at 31: for them a second test, `APackageRefusedAt31_IsRefusedAt32_WithTheSameSentences`, raises each and asserts that 32's publish refuses it with 31's refusals, the version in a sentence apart. For each of the 22:
  1. raise; assert every file but `manifest.json` is byte-equal;
  2. publish both offline with the same name, version and toolchain;
  3. assert `resolve.json` differs only at `/specVersion` and `/requires/spec`; `lock.json` and `publish.json` only at their hashes and `specVersion`; `dag.mmd` byte-equal;
  4. run both offline on the same request;
  5. assert `State`, `Sentence`, `Prompts`, `Renders`, `Deliverables`, `Outputs`, `Decisions` and each row's JSON are equal;
  6. assemble both record documents; assert their JSON difference is exactly `ScaffoldDifferences.Allowed`.
- [ ] **Step 2:** Run. If a member outside `Allowed` differs, **stop and report it to the owner**; it is not added to the list without a ruling.
- [ ] **Step 3:** Commit.

### Task 12: The Web shows a 32 package as it shows a 31 one

**Files:**
- Test: `tests/Consultologist.Web.Tests/` (beside the existing 31 tests of Templates, Consults, History)
- Create: `tests/Consultologist.Web.E2E.Tests/Fixtures32.cs`, and `Create32E2ETests.cs`, `History32E2ETests.cs`, `Profile32E2ETests.cs`, `Help32E2ETests.cs`, `RunDiagram32E2ETests.cs`: copies of the five version-31 files, each fixture with `specVersion` 32. The version-31 files stay as they are.
- Modify: `tests/Consultologist.Web.E2E.Tests/ApiMock.cs` only as far as it must be told which fixtures to serve; it serves `Fixtures31` by default today.

- [ ] **Step 1:** Add the render tests `A32Package_OpensReadOnly`, `A32Input_IsDrawnFromItsFormat`, `A32Run_ShowsItsRecord`, each the 31 test's fixture with `specVersion` 32. Run `dotnet test tests/Consultologist.Web.Tests`. Expected: pass with no source change (D10).
- [ ] **Step 2:** Add `Fixtures32.cs` and the five browser test files. Run `.github/scripts/run-e2e.sh`. Expected: the 32 tests pass with no change to the Web's source, and every 31 browser test still passes.
- [ ] **Step 3:** A failure in either step that needs a change to the Web's source is a **block**: it is reported, not patched.
- [ ] **Step 4:** Commit.

### Task 13: Operator documentation and the pull request

**Files:**
- Create: `docs/customizable-workflow/engine-v32.md` (the preview setting, the dev deploy steps, raising and uploading a package on dev, D14's no-public-version rule, the freeze)
- Modify: `docs/customizable-workflow/package-format-v32/index.md` (the freeze commit's hash, and the full list of what was left out of the copy, in its section "The freeze")

- [ ] **Step 1:** Write the two documents.
- [ ] **Step 2:** Full build and suite; then `.github/scripts/run-e2e.sh`.
- [ ] **Step 3:** Open the pull request into `m40-build` with the runbook's body. Include the inverse-rename diff, the list of files not copied, and the owner's action that remains (the dev deploy).

---

## Verification (end to end)

1. `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` are green; `.github/scripts/run-e2e.sh` is green.
2. `V31FrozenTests`, `IdenticalTo31Tests` and the inverse-rename diff show 31 untouched and 32 identical apart from the three listed members.
3. `dotnet run -v q --file scripts/migrate-workflow-package.cs -- --to 32 <a 31 folder>` then `dotnet run -v q --file scripts/check-workflow-package-v32.cs -- <the raised folder>` exits 0. `scripts/rerender-workflow-packages-v32.cs` over a folder holding one published 32 version exits 0.
4. The owner's, after the merge and the dev deploy with `WorkflowPackages__PreviewSpecVersions=32`: upload one raised fixture package, run it with fictional inputs, and compare its record with the same package's 31 run. A host without the setting answers S09-001 to the same upload.

## Not verified while planning (the builder reports, and stops where noted)

- That the solution compiles after the copy, and the full list of shared seams typed over `V31.Run`.
- Which `tests/V31*` files depend on D1's types.
- Whether any row or `versionsRan` carries a version-dependent hash (Task 11 stops on it).
- Whether Corvus keeps a process-wide schema registry keyed by `$id` (two lineages register the same `spec:31` dialect id; Task 6's suite would show it).
- Whether trimming drops V32 from the Web bundle.
- Whether a content repository's own checks pass on its `m40-build`: `consultologist-package-format`'s workflow runs `scripts/check-v31.py`, on pull requests and on `main` only, so nothing runs it on a direct push; the session runs each `check-v32.py` itself and reports what `check-v31.py` says.
- Whether `ApiMock` can serve a second fixture set without a change that touches the 31 browser tests (Task 12).
- Whether factoryctl's tamper check accepts the three submodules, each of which has a `.github/` folder of its own; `sudo factoryctl doctor m40` shows it, before the first run.

## Revisions (2026-12-25)

| Point | Was | Is | Source |
|---|---|---|---|
| How the build is run | Milestone 39's scripts; the session copied the plan into the 32 folder | factoryctl, area 00; the plan is approved by `factoryctl add plan` and handed to the session, which never copies or changes it | factoryctl 0.3.0; `SESSION-LOG.md`, session 15 |
| Task 1 | wrote `index.md` and copied the plan | removed: `index.md` and the runbook are written in planning | session 15, ruling 5 |
| Attribution and signing | no attribution; the owner's key | the build user's own key; the runbook says nothing against attribution | session 15, ruling 1 |
| Content repositories | three pull requests the owner merged first | pushed directly to each `m40-build`; merged by the owner at the switch | session 15, ruling 8 |
| The provenance contract | not changed | `version` set to 32's (D15) | `design-rulings.md`, R216 |
| The Web | render tests only | render tests and five browser test files | session 15, ruling 11 |
| The fixtures | the 25 under `migrated/` | 22 with their hand edits laid over; 3 asserted refused | `audit.md`, facts of 2026-12-21 |
| The scripts | the check script | the check script and the re-render script | `design-rulings.md`, R171 |
| The renaming rule | rules 1 to 6 | rules 2a and 2b added | `design-rulings.md`, R172 |
| What follows | the converter | the renames, the line-ending switch, then the converter | `migration-round.md`, A16 and A17 |
| The owner's actions (2026-12-28) | three steps for area 00 | one ordered list approving areas 00 to 02: the merge into `main`, `tests.yml`, the install on factoryctl 0.4.0, the issues, three `add plan`; a pinned plan changes only on the owner's word | R993 to R996 |
| The install (2027-01-01) | factoryctl 0.4.0's steps; accounts `m40-build` and `m40-driver` | factoryctl 0.5.0's order as `setup` prints it (accounts, credentials with the two tokens, checkouts, the session socket, the template, the rulesets); accounts `factory-build-1` and `factory-driver-1`; the runbook's worktree path by the owner's hand | R998, R999 |
