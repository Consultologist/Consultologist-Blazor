# specVersion 32 renames and regroupings Implementation Plan (Milestone 40, area 01)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-25 in planning. It is not approved.** A first draft was read by an independent reviewer; its twenty findings are applied, and the owner's rulings R307 to R322 are in place of the draft's open points. The section *Revisions* at the end lists what changed.

## Context

Area 00 made specVersion 32 a copy of 31 that behaves exactly as 31. This plan is the second in the order (`migration-round.md`, A16 and A17): it gives 32 its final names, so that every later slice is written once with them. It adds no feature. It is built in two stages, both before the line-ending switch of area 02, which ends every comparison with 31 (`design-rulings.md`, R197).

- **Stage 1** is the pure renames and regroupings: rewriter steps 4, 5a, 6 to 24, 26, 28 (without its part for a folder item), 37a and 43. It is proved by 31's and 32's results being identical once the names are mapped (R197, R307 to R309, R317, R318).
- **Stage 2** changes what a run produces: steps 27, 28 for a folder item, 29, 29a, 29b and 30 (how a loop's items are named, and the heading a loop's `.content` wrote). It is proved by the results being identical except a closed list of eight kinds of difference (R197, R311, R316, R335).

The build is run by factoryctl as area 01 of build `m40`, on branch `m40-area-01`, into `m40-build`, in one pull request for both stages (R315). The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a 32 package is written with 32's names and groups; a 31 package is rewritten to them without asking; and the renamed package publishes, runs and records as its 31 form does, apart from the item names and loop headings stage 2 changes on purpose.

**Architecture:** only `V32` code changes, and one reader in the Web. The source reader, the resolve compiler and the runner under `src/Consultologist.PackageFormat/V32/` read the new members; publish refuses each old name and each old place. `WorkflowPackageMigration31To32.Migrate` gains the steps as an ordered list. The record keeps 31's member names and storage 12: the V32 row writer maps the new header shapes back onto 31's row members, until slice 5 renames the record (R314). The proof is a name map, written by hand as data, applied to 31's results and compared with 32's.

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/01-files-and-members.md` (every 32 name and shape; § 19 lists the changes) and `09-migration-and-switch.md` §§ 4.1 to 4.3, 4.5 (step 43), 5 and 9.2; `names.md`; `design-rulings.md`, R1, R22, R99, R120, R134, R143, R145, R163, R168, R194, R195, R197, R230, R277 and R307 to R322.

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes; `tests/V31FrozenTests.cs` holds it and its recorded hash is never changed. No file under `external/…/v31/` changes. A test under `tests/V31*` changes only where it tests shared code that this plan changes (the scaffold's D14); this plan expects none.
- **32 stays a preview**, admitted only through `WorkflowPackages__PreviewSpecVersions`.
- **No rename that no ruling names.** Every changed name is a row of the table below. A name found in the code that the table lacks is a **block**, not a judgement call.
- **Publish refuses an old name and an old place; there are no aliases** (`names.md`, ruling 2). No 32 reader accepts both spellings.
- **No placeholder for a struct a later plan fills** (R168): after this plan `entry` holds `required` alone, `source` holds `channel` alone, `prompt` holds `parts` and `ordered`, and `expect` holds `reproducible` alone, as a boolean.
- **Only what a 31 package could say** (R321). The reader accepts the values in the rows of steps 16 to 20 and 43 and no other: `onEmpty` with `retry`, `onFailure` with `fail`, and an author's own string on `onInvalid` are refused until the slice that builds each.
- **The record's shape does not change** (R314). Storage stays 12 (R27), and every row keeps 31's member names. Stage 2 changes values only.
- **Line endings are not touched.** The rewriter writes `\n`, as the stored form still is; R142's `\r\n` arrives with area 02.
- **Fictional inputs only.** Commits are signed by the build user's key; nothing is merged, tagged, released or deployed by the session.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**. Commit subjects as the runbook says.

## The renames and regroupings

"Step" is the rewriter step of part 09 § 4. "Kinds" are the file kinds touched. Every row is mechanical and reported as one line for each name with its count (`names.md`, ruling 3; R320), unless it says otherwise.

| Step | Stage | 31 | 32 | Kinds | Ruling |
|---|---|---|---|---|---|
| 4 | 1 | the manifest's `"title": null` | `"title": ""` | manifest | `names.md`, H15, H22; R307 |
| 5a | 1 | an id `title`, `titles`, `instruction`, `instructions`, `text` or `texts` | reserved; a clashing id is renamed and every reference rewritten, with a notice. A format's field named `title` or `text` stays | every id | E21; R309 |
| 6 | 1 | `label` | `title` | every kind that has one; a function's parameter; a profile field | `names.md`, H8 |
| 7 | 1 | `ret` | `returns`; the rooted key it holds is unchanged | `if`, `case` bodies and branches; bodies of step 8 | `names.md`, ruling 6 |
| 8 | 1 | `nodes`, `ret` flat | `body: { nodes, returns }` | `for`, `while`, function | `names.md`, G5, H3 |
| 9 | 1 | `until`, `max` flat | `stop: { until, max }`, values unchanged | `for`, `while` | `names.md`, G12, ruling 20 |
| 10 | 1 | `parallel` (boolean), `maxParallel` | `parallel`, an integer from 1 to 15: `1` for `false`; for `true` the old `maxParallel`, or `15` where it was `null` | `for` | `names.md`, G3, G13; #1474 (R29); R197 |
| 11 | 1 | the `if` kind's decision member `if` | `condition` | `if` | `names.md`, ruling 5 |
| 12 | 1 | `when` on a branch | `values` | `case` | `names.md`, ruling 7 |
| 13 | 1 | `reproducible` flat | `expect: { reproducible }` | every node, check | `names.md`, G7 |
| 14 | 1 | `modelDerived`, `runDependent`, `profileCarrying` | `dependsOn: { model, run, profile }` | every node, check | `names.md`, G6 |
| 15 | 1 | `parts`, `ordered` flat | `prompt: { parts, ordered }` | `agent` | `names.md`, G4 |
| 16 | 1 | `"onInvalid": "retry"` or `"fail"` | `{ "action": …, "sentence": true }` | `agent` | `names.md`, ruling 25 |
| 17 | 1 | `"failIfEmpty": null` | `"onEmpty": { "action": "accept", "sentence": false }` | `agent` | `names.md`, rulings 21, 25 |
| 18 | 1 | `"failIfEmpty": "<text>"` | `"onEmpty": { "action": "fail", "sentence": "<text>" }` | `agent` | the same |
| 19 | 1 | `"whenEmpty": "release"` | `"onEmpty": { "action": "release", "sentence": false }` | deliverable | the same |
| 20 | 1 | `"whenEmpty": "hold"` or `"fail"` | `{ "action": …, "sentence": true }` under `onEmpty` | deliverable | the same |
| 21 | 1 | `required`, `channel` flat | `entry: { required }`, `source: { channel }` | input | `names.md`, H11 |
| 22 | 1 | channel value `ambient-note` | `ambient_note` | input | `names.md`, ruling 24; R195, R312 |
| 23 | 1 | `delivery` (a list), `bundle` | `delivery: { kinds, bundle }` | deliverables folder index | `names.md`, H4 |
| 24 | 1 | a renderer's `input` | `accepts` | renderer | `names.md`, H5 |
| 26 | 1 | a read `input.<id>.title` or `node.<id>.title` of a labelled choice | `input.<id>.value.title`, `node.<id>.value.title` | rules and templates | `names.md`, H32 |
| 28 | 1 | no display name | `"title": ""` on every `index.json`, format file and each field in it (a property of an object, at any depth), and test file | those kinds | `names.md`, H15, H18, H19; R318 |
| 43 | 1 | none | `"onFailure": { "action": "retry", "sentence": true }` | `agent` | `names.md`, G22 |
| 37a | 1 | dialect id `urn:consultologist:spec:31:dialect`; built-in format ids under `spec:31` | the same under `spec:32` | the dialect, every `$schema` and built-in `$ref` target | R308 |
| — | 1 | compiled `ret`, `nodes` in `resolve.json`; `requires.features` values `macro-markers`, `run-spots`, `check-loops`; `documentVersion` 1 | `returnsKey`, `children`, the entry mirroring the groups above; `macro_markers`, `run_spots`, `check_loops`; `documentVersion` 2 in `resolve.json` and `lock.json` | `resolve.json`, `lock.json` | `names.md`, ruling 6, H1; R195, R312; R277, R319 |
| — | 1 | agents `test-json`, `concept-extraction`, `custom-json` | `text_writer`, `concept_extraction`, `custom_json`; every entry gains `deployedName`, the name it has in the model service | `agents/v32/agents.json`, `bindings.json` | R56, R82, R134, R230, R310 |
| — | 1 | built-in and catalogue formats and their fields with no `title` | a title written from the id ("Markdown block"), never `""`; `profile.json`'s field `label`s as `title`, and its top `title` | `v32/formats/`, `agents/v32/formats/`, `v32/profile.json` | part 01 § 3.1 (P34), § 15 (E20); R322 |
| 27 | 2 | a read of `label` on an element of a loop's `.items` | `title` | rules and templates | `names.md`, H23; R143 |
| 28 | 2 | a folder item with no named field | `"title": ""` in its new header | snippet folder item | `names.md`, H22; R318 |
| 29 | 2 | a folder item's header is its fields | `{ "title": …, "value": { … } }`; the field the loops' `itemLabel` named is copied into `title` and stays under `value` | snippet folder item | `names.md`, H21, H22 |
| 29a | 2 | a loop's `.content` writes `## <item name>` over each item | it writes none; a `rendered` node `<loop id>_text` after the loop writes it, and readers of the loop's `.content` read the node | `for`; templates | R1, R99, R163 |
| 29b | 2 | two loops over one folder name different fields | `"title": ""` on each item; a hand edit, with a notice | snippet folder item | E84; R163 |
| 30 | 2 | `itemLabel` | removed, after 29, 29a and 29b read it; each loop over data that named a field is listed | `for` | `names.md`, H16, H31 |

**Not renamed, though they stand beside the above:** `until` and `max` keep their names inside `stop` (rulings 4 and 20); `while`, `checkFirst`, `if`, `description` stay flat (G8 to G10); macros, snippets and index files keep their members apart from `title` (H7); a deliverable's `if` and `check` stay flat (H10).

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | Two stages in one area and one pull request. Stage 2 starts only when stage 1's proof is green on the pushed head; the pull request names that commit. | R197, R315 |
| D2 | The record keeps 31's member names and storage 12. `V32/Run/RecordRows.cs` writes `label` from `title`, `modelDerived` and its two fellows from `dependsOn`, and on a `for` row `parallel` as `parallel > 1` and `maxParallel` as the integer. 31 wrote `maxParallel: null` for an uncapped loop, so the name map's value rule for step 10 is applied to 31's rows as well as to its headers. R173 to R180 are slice 5's. | R314; R197 ("the map carries `true` with no maximum as 15"); `names.md`, H1 |
| D3 | `resolve.json` mirrors the authored groups, with `returnsKey` and `children`. Both documents get `documentVersion` 2 here and no later plan bumps it while 32 is a preview. `resolve.json` keeps `bindings` in 31's shape, `via` included, with the agents' new names, until slice 2 removes it with `bindings.json`. `lock.json` keeps its shape. | R277, R319, R310, R337 |
| D4 | The name map is data, `tests/V32Renames/name-map.json`, written by hand from the table above and never produced by the rewriter. | R323 |
| D5 | Under the map a hash that covers renamed text is compared by presence only. The closed list: `sourceHash`, `resolveHash`, `lockHash`, a format's full hash (`formatHashes` in `resolve.json`, `formatHash` on a row), and a template's body hash where step 26 rewrote a read in it. Every other hash must be equal: `typeHash` and `sentFormatHash` (both drop `title`), node, prompt, render, output and deliverable hashes (a node hash does not cover the header). | R313; `hash-definitions.md` §§ 7.1, 7.7, 7.10 |
| D6 | The scaffold's `IdenticalTo31Tests` and `Migration31To32Tests.OnlyTheManifestChanges` are deleted in Task 3; `Stage1IdentityTests` asserts everything the first did, under the map. `ScaffoldDifferences.Allowed` stays as the first three entries of `RenamesDifferences.Stage1`. | R324 |
| D7 | The rewriter is an ordered list of named steps, each returning its report lines. Final order: 3, 1, 2 (scaffold); 5a; then (from `plan-24-flow-node-if.md`, which builds them; R848) steps 54 and 55, on 31's names, before 29a; then stage 2's 29, 28 for a folder item, 29b, 29a, 27, 30, which read 31's names; then 4, 6 to 24, 26, 28, 43; 37a; then the derived members of added nodes (D8). **Every step a later plan adds runs after 37a and before the derived-members step,** which with `plan-03-line-endings.md`'s 59a, 59b and last write is the rewriter's tail and stays last (R960). Until Task 7 wires stage 2 in, the list is the same without the stage 2 steps. | A18; R325 |
| D8 | Step 29a writes its node in 31's names, since it runs before the renames, and without derived members. The last step works out `dependsOn` and `expect.reproducible` for each added node with the derivation publish itself uses (`V32/SourceDerived.Flags.cs`), and writes them in 32's names. (From `plan-21` on, `DerivedStep` calls the one function that plan adds, `SourceDerived.Derive`, which sets written derived members aside; `plan-21` makes that change, and a test there holds the step and the formatter to the same members.) They are not copied from the loop: publish refuses a written value that differs from the derived one, and part 09 § 6.2's example shows a loop and its node differing. (From `plan-24` on, step 29a also writes a state guard on the node of a loop that carries an `if`, R967; `plan-24` makes that change to `HeadingNodeStep.cs`, in its Task 3, and no loop has an `if` before then.) | R163; R326 |
| D9 | The source reader refuses each old name and each old place with one sentence pattern, a draft until slice 6's review (K44, K46): "'<old>' is not a member at specVersion 32: write '<new>'." One sentence id; the pairs come from one table, `V32/RenamedMembers.cs`, each with its kind and whether the name is gone or only moved. H33's and H34's refusals use the same table. | `names.md`, ruling 2; R312; R327 |
| D10 | Tests copied from 31 (`tests/V32*`) are converted in Task 3: by the rewriter where they hold a package folder, by hand where a package is written inline. About 200 of 834 files hold an old name, by a word search; `tests/V32Templates` has 106. | R328 |
| D11 | The Web changes in one place: its 31-and-later input reader shows a field's or a choice's name where its `title` is `""` (H24). The 32 package description the Api writes does the same in five places: the copy of `V31PackageDescription.cs`, lines 32, 36, 47, 110 and 133 at 31, where `?? key` lets `""` through. Record pages already fall back to the key on an empty `label`. Browser tests cover that and what stage 2 changes on screen. | `names.md`, H24; R329, R333 |
| D12 | Sentences in `v32/sentences.json` that name a renamed member have that word changed and nothing else; ids stay. 21 of 382 name one as a quoted word (read 2026-12-25). Ten of them state a rule 32 does not have (S04-004, S04-019 to S04-023, S04-028 to S04-030, S04-073): they are removed from `v32/sentences.json` in Task 2 and their ids are never reused (R336).  `NoRemovedSentenceId_IsUsed` in `V32ContractsTests` holds it. The reviewed wording is slice 6's. | `names.md`, ruling 19; R330, R336 |
| D13 | The 32 migration report gains `names: [{ "from", "to", "count" }]`, one entry for each renamed name. `options.renames` keeps 31's meaning, a map from an old id to a new id, and holds step 5a's renames. | R320 |
| D14 | Stage 1's switch is one task (Task 3). The schemas, the reader, the compiler, the runner and the converted tests name the same members, and the solution does not build with half of them renamed. Its steps are ordered so that `dotnet build` passes after each, and the suite at its end. Contracts are pushed first and pinned in the switch task. | R331, R332 |

## Owner actions (not tasks)

1. Approve the plan, with plans 01 and 03, by the one list in `plan-01-scaffold.md`, "Owner actions" (R993): `sudo factoryctl add area m40 01`, then `sudo factoryctl add plan m40 01 docs/customizable-workflow/m40/plan-02-renames.md`. Once pinned, this file changes only on the owner's word (R994).
2. Create area 01's issue (`M40 build, area 01: the renames and regroupings`, label `m40-area`), in that list's step 4.
3. After the merge: deploy dev, publish the raised fixtures again (A15), and read one run.

## Review Focus

1. **A stage 2 change hiding inside stage 1's check** → `Stage1IdentityTests.NothingOutsideTheMap_Differs` fails on any difference the map and `RenamesDifferences.Stage1` do not name; the map holds no entry for `itemName`, `itemLabel` or a loop's `outputHash` (Task 3).
2. **A rename reaching 31's code or a shared name** → `V31FrozenTests.TheV31Sources_AreAsFrozen`; `RenamedMembersTests.NoSharedNameIsInTheTable` (the scaffold's keep list and the row members of D2 are absent from the table) (Task 3).
3. **An old name or an old place still accepted** → `OldNamesTests.EachGoneName_IsRefused_WithItsNewName` and `EachMovedMember_IsRefusedInItsOldPlace`, one row for each pair of the table on each kind that had it (Task 3).
4. **A fixture's hand edits lost, or a notice read as done** → `Raised.From31` lays `tests/Fixtures/ByteEquivalence/hand-edits/<package>/` over before raising; `RewriterTests.AHandEditNotice_DoesNotStopPublish` and `…_IsInTheReport` (R120) (Task 1).
5. **A heading that changes** where the naming field is empty, padded or over 120 characters → `HeadingNodeTests.TheThreeCases_AreTheOnlyHeadingsThatDiffer` (Task 7).

---

### Task 1: The name map and the rewriter's stage 1 steps

Nothing is wired yet: `Migrate` keeps the scaffold's behaviour, so the suite stays as it was.

**Files:**
- Create: `tests/V32Renames/name-map.json`, `tests/V32Renames/NameMap.cs`, `tests/V32Renames/RewriterTests.cs`
- Create: `src/Consultologist.PackageFormat/Migration32/` — `IRewriterStep.cs`, `RewriterPackage.cs`, `RewriterReport.cs`, and one file for each group: `PackageSteps.cs` (4, 5a, 37a), `RenameSteps.cs` (6 to 15, 21 to 24), `OutcomeSteps.cs` (16 to 20, 43), `ReadSteps.cs` (26), `TitleSteps.cs` (28, stage 1's part), `DerivedStep.cs` (D8) `RewriterReport` holds each step's report lines here; `plan-23` (its Task 5) adds `Notices`, a list of `RewriterNotice(File, Rule, Text)`, which `plan-26`'s step 51 re-keys (R950). **Not defined by any plan:** the members of `RewriterPackage`; the builder of this plan chooses them and lists them in the pull request.

**Interfaces:**
- Produces:
  ```csharp
  internal interface IRewriterStep
  {
      string Number { get; }                      // "6", "29a"
      void Apply(RewriterPackage package, RewriterReport report);
  }
  public sealed record NameMap(
      IReadOnlyList<MemberRename> Members,     // { kinds, from, to }: "label" -> "title"
      IReadOnlyList<MemberMove> Moves,         // { kinds, from, to } as JSON pointers: "/until" -> "/stop/until"
      IReadOnlyList<ValueRewrite> Values,      // { kinds, at, from, to }: onInvalid "retry" -> the struct; parallel; features
      IReadOnlyList<MemberAddition> Additions, // { kinds, at, value }: "title": "" (step 28), onFailure (step 43)
      IReadOnlyList<PathRewrite> Reads,        // "input.<id>.title" -> "input.<id>.value.title"
      IReadOnlyDictionary<string, string> Agents,
      IReadOnlyList<string> PresenceOnly)      // D5's hashes
  {
      public static NameMap Load();
      public JsonNode Apply(string fileKind, JsonNode thirtyOne);   // file kinds, "resolve", "row"
      public string ApplyToText(string templateOrRule);
  }
  ```
  `Values` carries step 10 as R197 has it, for a header and for a row (D2): `parallel: true` with `maxParallel: null` maps to `15`, `false` to `1`.

- [ ] **Step 1:** Write the map from the table, one entry for each stage 1 row, each with its step number. Stage 2's rows are not in it.
- [ ] **Step 2:** Write `RewriterTests`, one test for each step, each on a small 31 package written inline: the file before, the file after, and the report's line. Also `ARenamedPackage_HoldsNoGoneName`; `TheReport_ListsEachName_WithItsCount` (D13); `Step5a_RenamesAClashingId_AndEveryReference`, `Step5a_LeavesAFormatsFieldNamedTitle`; `Step37a_MovesTheDialectAndBuiltInIds`; and the two of *Review Focus* 4. Run: fail.
- [ ] **Step 3:** Implement the steps. Each notice is one plain draft sentence naming the step's subject, listed in the pull request under *Decisions made during build* and reviewed in slice 6 (R339).
- [ ] **Step 4:** Run `--filter "FullyQualifiedName~RewriterTests"`, then the full suite. Commit.

### Task 2: Contracts for stage 1, pushed and not yet pinned

**Files (submodules, on their `m40-build`):**
- `external/consultologist-package-format/v32/schemas/`: every schema that holds a member of steps 4 to 24, 28 and 43 (`common`, `manifest`, `node-agent`, `node-call`, `node-computed`, `node-rendered`, `flow-for`, `flow-while`, `flow-if`, `flow-case`, `function-index`, `check`, `deliverable`, `deliverables-index`, `renderer`, `profile`, `test`, `index`, `macro`, `macro-folder-index`, `snippet`, `snippet-folder-index`, `resolve`, `lock`); `flow-for` keeps `itemLabel` until Task 5; `dialect.schema.json` (`title` required on every field; step 37a's id); `migration-report.schema.json` (D13); `constants.json` (the six reserved ids); `v32/formats/*.json` (a title on each file and field, R322); `v32/renderers/*.md` (`label`, `input`); `v32/profile.json`; `sentences.json` (D9's sentence, D12's words); `scripts/check-v32.py`.
- `external/consultologist-agents/agents/v32/`: `agents.json`, `bindings.json` and their schemas (`deployedName`, the three names); `formats/*.json` (titles, R322). `concept_list`'s two fields are not renamed (R317).

- [ ] **Step 1:** Edit, and run each repository's `check-v32.py`. Commit and push each `m40-build`. List the commits and every title written under R322 for the pull request.
- [ ] **Step 2:** Do not move the pins: the engine still reads the scaffold's contracts, so the suite is unchanged. Run it to show so. Nothing is committed in this repository by this task.

### Task 3: The switch to 32's names (stage 1)

One task, by D14. The order of its steps keeps `dotnet build` passing after each.

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/RenamedMembers.cs`; `tests/V32Source/OldNamesTests.cs`, `tests/V32Source/RenamedMembersTests.cs`; `tests/V32Renames/Stage1IdentityTests.cs`, `tests/V32Renames/RenamesDifferences.cs`
- Delete: `tests/V32Scaffold/IdenticalTo31Tests.cs`, and `OnlyTheManifestChanges` in `tests/V32Scaffold/Migration31To32Tests.cs` (D6)
- Modify, reader: `V32/SourceMembers.cs`, `SourceModel.cs`, `SourceShapes.cs`, `SourceTypes*.cs`, `SourceParser.cs`, `SourceParser.Nodes.cs`, `SourceParser.Flow.cs`, `SourceParser.Functions.cs`, `SourceDeliverables.cs`, `SourceChecks.cs`, `SourceIntake.cs`, `SourceDerived.Flags.cs`, `SourceDerived.Graph.cs`, `SourceScopes.cs`, `SourceExpressions.cs`, `SourceResolve.Functions.cs`, `SourceResolve.Loops.cs`, `SourceBounds.cs`, `LineageFlags.cs`, `SourceIds.cs`, `FormatDialect.cs`, `SourceSentences.cs`
- Modify, compiler: `V32/ResolveCompiler.cs`, `ResolveCompiler.Entries.cs`, `ResolveCompiler.Requires.cs`, `ResolveCompiler.Graph.cs`, `CompiledFormats.cs`, `PublishNotes.cs`, `LockCompiler.cs`, `ResolveSentences.cs`, `ScopeTree.cs`, `ScopeTree.Items.cs`, `ScopeTree.Branches.cs`, `Diagram/DiagramModel.Uses.cs`, `Diagram/DiagramModel.Production.cs`
- Modify, runner and Api: `V32/Run/PlanRunner.cs`, `PlanRunner.Loops.cs`, `PlanRunner.Flow.cs`, `PlanRunner.Agents.cs`, `PlanRunner.Deliverables.cs`, `Run/PlanEntry.cs`, `Run/RunPlan.cs`, `Run/RunInputsBuilder.cs`, `Run/RecordRows.cs`, `Run/PlanFormats.cs`, `Run/RecordDocument.cs`, `Run/RuleTurn.cs`, `Run/IRunHost.cs`, `Harness/SnapshotTest.cs`, under `V32/Templates/` `AgentTurn`, `BodyComposer.Units`, `DialectRules`, `MacroReply`, `SiteReads` and `SourceTemplates` with its five part files, `V32/AgentBindings.cs`; `src/Consultologist.Api/V32/V32JobStarter.cs`, `V32PackageDescription.cs`, `V32AgentsCatalogue.cs`, `RunAgentNodeV32Activity.cs`, `EngineCapabilitiesFactory.cs`, `V32StartChecks.cs`
- Modify: `src/Consultologist.PackageFormat/WorkflowPackageMigration31To32.cs` (`Steps`, D7's order without stage 2), `Migration32Script.cs`; the submodule pins; `tests/V32ContractsTests.cs`; every `tests/V32*` folder and `tests/V32BuiltInRenderersTests.cs` (D10), with their goldens

**Interfaces:**
- Produces: `RenamedMembers.All : IReadOnlyList<(string Kind, string Old, string New, bool Gone)>`; the source model's typed members under their 32 names (R338): `SourceBlock.Returns` (was `Ret`), `SourceIf.Condition` (was `If`), `SourceBranch.Values` (was `When`), `SourceFor.Parallel : int` (was a boolean, with `MaxParallel`, which goes); `Until` and `Max` keep their names. Every other member is read by string from the header, as at 31, under its 32 name and place; `WorkflowPackageMigration31To32.Steps`; `RenamesDifferences.Stage1` (`ScaffoldDifferences.Allowed`, `documentVersion`, D5's list, then `uncapped_loop_notes` (R334): in `resolve.json`'s `warnings`, on a loop with no cap at 31, S04-073 absent and S04-072 present where the caps' product passes 16) and `RenamesDifferences.Stage2` (empty until Task 7).
- Consumes: Task 1's steps and `NameMap`; Task 2's pushed commits.

- [ ] **Step 1:** Write the failing tests.
  - `Stage1IdentityTests`, over the 22 fixtures that publish, each taken as `Raised.From31` takes it:
    1. every file of the raised package equals `NameMap.Apply` of the 31 file. This shows only that the rewriter and the hand-written map agree; both come from one table. The proof of behaviour is 2 to 4;
    2. both publish; `NameMap.Apply("resolve", resolve31)` equals `resolve32` outside `RenamesDifferences.Stage1`; `lock.json` and `publish.json` differ only at their hashes, `specVersion` and `documentVersion`; `dag.mmd` is byte-equal;
    3. both run offline on the same request; `State`, `Sentence`, `Prompts`, `Renders`, `Deliverables`, `Outputs` and `Decisions` are equal; each row's JSON equals `NameMap.Apply("row", row31)`;
    4. the two record documents differ at exactly `RenamesDifferences.Stage1`.
    And `NothingOutsideTheMap_Differs`; `TheNotesThatDiffer_AreOnlyThoseOfUncappedLoops` (R334); and `APackageRefusedAt31_IsRefusedAt32_WithTheSameSentenceIds` for the other three.
  - Reader: the tests of *Review Focus* 2 and 3; `ATitle_IsRequired_AndMayBeEmpty`; `ATitleOfOnlySpaces_IsRefused` (H24); `AFieldWithoutTitle_IsRefused` (H19); `Parallel_Outside1To15_IsRefused` (G13); `OnlyThe31Outcomes_AreAccepted` (R321: one row for each refused value); `ASentence_IsNeverNull` (ruling 29); `AReservedId_IsRefused` for each of the six; `ReadOfAChoicesTitle_BeforeValue_IsRefused` (H33); `AFolderItem_KeepsIts31Header` (R318).
  - Compiler: `AnEntry_MirrorsTheAuthoredGroups`; `ACompiledBody_Writes_returnsKey_And_children`; `DocumentVersion_Is2_InBothDocuments`; `Features_AreSnakeCase`; `Bindings_IsKept_WithTheNewAgentNames`.
  - Runner and Api: `ARow_KeepsThe31MemberNames` (D2); `Parallel1_RunsOneAtATime`; `AnAgentIsCalled_ByItsDeployedName`; `OnEmptyAccept_Release_Hold_Fail_ActAs31s`; `OnFailureRetry_IsThe31Behaviour`; `TheDescription_ShowsAnEmptyTitleAsTheId` (H24).
  - Contracts: in `V32ContractsTests`, `NoV32Schema_HasAGoneName` (from `RenamedMembers.All` where `Gone`; `itemLabel` is not yet in the table), `TheReservedIds_HoldTheSix`, `EveryAgentEntry_HasADeployedName`, `EveryBuiltInFormatAndField_HasATitle`.
- [ ] **Step 2:** Move the pins to Task 2's commits. Change the reader; build.
- [ ] **Step 3:** Change the compiler; build. Change the runner, the row writer and the Api; build.
- [ ] **Step 4:** Wire the steps into `Migrate`. Convert the test folders (D10). Regenerate the goldens with `GOLDEN_UPDATE_V32=1` and read the diff: names, `documentVersion`, the features' spellings and D5's hashes only.
- [ ] **Step 5:** Full suite. A difference outside the map and `RenamesDifferences.Stage1` is a **block**: nothing is added to either without the owner. Commit and push.

### Task 4: Stage 1's proof on the pushed head

- [ ] **Step 1:** Export conformance with `CONFORMANCE_EXPORT_V32`, push the package-format checkout's `m40-build`, re-pin.
- [ ] **Step 2:** Full suite, then `.github/scripts/run-e2e.sh`. Push.
- [ ] **Step 3:** Record this commit's hash in `docs/customizable-workflow/package-format-v32/index.md` as stage 1's proof, with the count of fixtures and of differences found (none outside the lists). Commit. **Stage 1 ends here.**

### Task 5: The rewriter's stage 2 steps, and their contracts

Not wired, and not pinned, as Tasks 1 and 2.

**Files:**
- Create: `src/Consultologist.PackageFormat/Migration32/ItemNameSteps.cs` (27, 28 for a folder item, 29, 29b, 30), `HeadingNodeStep.cs` (29a); `tests/V32Renames/RewriterTests.Stage2.cs`
- Submodule, pushed: `v32/schemas/flow-for.schema.json` (no `itemLabel`), `snippet.schema.json` (the item's `{ title, value }`)

- [ ] **Step 1:** Tests: `Step29_CopiesTheNamedField_IntoTitle_AndLeavesItUnderValue`; `Step28_WritesAnEmptyTitle_OnAnItemNoLoopNamed`; `Step29b_WritesEmptyTitles_AndAHandEditNotice` (a folder with two loops naming different fields); `Step29a_AddsANodeAfterTheLoop` — id `<loop>_text`, the loop's `if` copied, a loop inside a loop gets its node inside the same body, readers of `.content` moved and readers of `.value` and `.items` left, one notice naming the node and the count of reads moved (R163); `Step29a_ATakenId_IsAHandEdit`; `Step29a_HeadingField` — `item.value.<field>` where `itemLabel` named a field, the element's `title` for a folder's item or no field; `TheAddedNodesDerivedMembers_AreThosePublishDerives` (D8, on a loop with `reproducible: false` whose node derives `true`); `Step30_RemovesItemLabel_AndListsEachDataLoopThatNamedAField` (H31); `Steps29_29a_29b_RunBefore30`. Run: fail.
- [ ] **Step 2:** Implement. Push the two schemas to the package-format `m40-build`; do not pin.
- [ ] **Step 3:** Run the class, then the full suite. Commit.

### Task 6: What the Web draws

**Files:**
- Modify: `src/Consultologist.Web/Services/Workflow/V31/InputShape.cs` (lines 81, 194 and 230: a `title` that is absent or `""` gives the property's or the value's name)
- Modify: `tests/Consultologist.Web.E2E.Tests/Fixtures32.cs`, `Create32E2ETests.cs`; `tests/Consultologist.Web.Tests/` (beside the 32 render tests)

- [ ] **Step 1:** Add to `Fixtures32` a package description with an input whose title is `""`, an object input with a field whose title is `""`, and a choice whose title is `""`. Browser test `AnEmptyTitle_ShowsTheIdOrName`, and render tests of the three. Run: fail on the field and the choice.
- [ ] **Step 2:** Make the change. The file is the Web's reader for 31 and later, so a 31 package is read by it too; 31 never writes `""` there, and `A31Field_IsDrawnAsBefore` pins that.
- [ ] **Step 3:** Full suite and `.github/scripts/run-e2e.sh`. Commit.

### Task 7: Item names in the engine, and stage 2's proof

One task, for D14's reason: the reader, the runner and the converted fixtures change together.

**Files:**
- Modify: `V32/SourceParser.Flow.cs`, `SourceShapes.cs`, `ScopeTree.Items.cs`, `Run/PlanRunner.Loops.cs` (item names, and the loop's `.content`), `Run/RecordRows.cs`, `V32/RenamedMembers.cs` (`itemLabel`, gone); `WorkflowPackageMigration31To32.cs` (D7's full order); the pin; the remaining test packages and goldens
- Create: `tests/V32Run/ItemNamesTests.cs`, `tests/V32Renames/Stage2DifferencesTests.cs`, `tests/V32Renames/HeadingNodeTests.cs`
- Delete: `tests/V32Renames/Stage1IdentityTests.cs`, folded into `Stage2DifferencesTests`

**Interfaces:**
- Produces: `RenamesDifferences.Stage2 : IReadOnlyList<Stage2Difference>`, `Stage2Difference(string Id, string Ruling)`, with exactly eight entries:

| Id | What differs | Ruling |
|---|---|---|
| `item_name` | `itemName` on the rows of a loop whose names were drawn from data | R197 |
| `value_that_read_a_name` | a value that read such a name, an `.items` element's name among them | R197 |
| `heading_node_rows` | the rows, and the `resolve.json` entry, of each node step 29a adds | R197 |
| `item_label_on_for_row` | `itemLabel` is `null` on a `for` row | R311 |
| `item_name_hash_and_position` | beside `itemName`: `itemNameHash` `null`, `positionName` `true` | R311 |
| `reads_moved_to_heading_node` | the path of each read moved from a loop's `.content` to its node: a deliverable's or a template's reads, `resolve.json`'s edges, `dag.mmd` | R311 |
| `for_row_output_hash` | `outputHash` on every `for` row, since its `.content` holds no heading | R316 |
| `hashes_of_bodies_with_a_moved_read` | by presence only: `bodyHash` in `resolve.json`, `templateHash` on a row or a render, a rule's `expressionHash` and `inputHash`, wherever step 29a moved a read | R335 |

  A folder item's new header changes package files and `sourceHash`, `resolveHash`, `lockHash` only, which D5 already lists. Reads of a folder item's fields do not change: they are `item.value.<field>` at 31 already, and the fields now sit under `value` (part 05 § 3; all 67 item reads of a field in the fixtures have that form).

- [ ] **Step 1:** Write the failing tests.
  - `ItemNamesTests`: `ItemLabel_IsRefused`; `AFolderLoop_NamesItsItems_ByEachFilesTitle` (H16); `ALoopOverData_NamesItsItems_ByItsTitleAndPosition` (H29, H30); `ALoopWithAnEmptyTitle_UsesItsId` (H20); `ALoopOverAnotherLoopsItems_KeepsThatElementsTitle` (R22); `AnItemsElement_HasTitle_NotLabel`; `ItemTitle_IsReadInsideALoop` (H23); `AFolderItemsFields_AreUnderValue` (H21); `ALoopsContent_WritesNoHeading` (R1); `ASnippetItemsTitle_ReadFromOutside_IsRefused` (H34); `AWhileAtItsMax_CompletesWithStoppedBound` (R194, unchanged from 31).
  - `Stage2DifferencesTests`, over the same 22 fixtures: stage 1's four comparisons, where each difference must be in `Stage1`, in the map, or classified as exactly one `Stage2` entry. Each entry has its own test of its exact shape: `ItemName_ChangesOnlyOnLoopsNamedFromData` (in the 22: the 6 loops over data that named a field change; the 14 unnamed loops over data and the 15 folder loops do not); `ForRowOutputHash_ChangesOnEveryLoop_AndNoOtherRowsDoes`; `HeadingNodeRows_AreOneRenderedRowForEachLoopWhoseContentIsRead`; `ABodyHash_DiffersOnlyWhereAReadWasMoved` (R335); `AValueThatReadAName_Differs`, on an inline package, since no fixture loops over `.items` or reads an element's `label`.
  - `HeadingNodeTests`: `EveryDeliverable_IsByteEqualTo31s` over the fixtures; `TheThreeCases_AreTheOnlyHeadingsThatDiffer`, on three inline packages (the field empty, padded with spaces, 121 characters long).
- [ ] **Step 2:** Move the pin. Change the reader and the runner; build. The cap of 120 characters stays in the shared `WorkflowItemNames`, which is not changed.
- [ ] **Step 3:** Wire stage 2's steps into `Migrate`. Convert the remaining test packages; regenerate goldens and read the diff.
- [ ] **Step 4:** Full suite. A difference in no list is a **block**. Commit and push. **Stage 2 ends here.**

### Task 8: Stage 2 on screen, documentation and the pull request

**Files:**
- Modify: `tests/Consultologist.Web.E2E.Tests/Fixtures32.cs`, `History32E2ETests.cs`, `Create32E2ETests.cs`; `docs/customizable-workflow/engine-v32.md` (the rewriter's steps so far; that packages on dev are published again); `docs/customizable-workflow/package-format-v32/index.md` (what area 01 changed); `external/consultologist-package-format/package-format-v32.md`

- [ ] **Step 1:** Add to `Fixtures32` a job whose record has a loop named by position and a heading node's row. Browser tests `ALoopOverData_ShowsItsTitleAndPosition` (History and the run rail show "Section 2") and `AHeadingNode_IsShownAsARenderedRow`, with render tests of both. Expected: pass with no further change to the Web; a failure that needs one is a **block**.
- [ ] **Step 2:** Write the documents. Export conformance and re-pin. Full build and suite; `.github/scripts/run-e2e.sh`; each `check-v32.py`.
- [ ] **Step 3:** Open the pull request with the runbook's body. Under *Goldens to review*: each kind with its count, and for each stage what the difference is. Under *Decisions made during build*: stage 1's proof commit, every notice's wording, every title written under R322, and each test package converted by hand.

---

## Not in this plan

- **Step 25,** the two fields of `concept_list`: slice 2, in the plan that replaces the four concept nodes (R317). It moves `typeHash`, `sentFormatHash`, output hashes and two renderers' hashes, and needs a new version of `terms_subset`.
- **The record's names and storage 13:** R173 to R180, R195's values on a row, R174's `loops`, `itemNameHash` removed. Slice 5 (R314; `names.md`, H1).
- **Line endings** and R142's `\r\n` in the rewriter: area 02.
- **New values and members that are not renames** (R321, R168): `onEmpty` with `retry`, `onFailure` with `fail`, an author's string on `onInvalid`; `entry.default`, `source.extract` (slice 1); `using`, `prompt.format`, `expect.reads`, named formats, the formatter, the catalogue's other members, the end of `bindings` (slice 2); `question`, `onEmpty` on `computed` and `call`, per-leaf `reproducible` (slice 3); `alwaysRun`, flow nodes' `if` (slice 4); `prompt.markers`, the placement forms (slice 5).
- **The reviewed wording of any sentence or title:** slice 6.

## Verification (end to end)

1. The build, the suite and the browser suite are green on the pushed head.
2. `Stage2DifferencesTests` and `HeadingNodeTests` pass, and `V31FrozenTests` passes with its hash unchanged. `Stage1IdentityTests` passed at the commit Task 4 records, and its comparisons live on inside `Stage2DifferencesTests`.
3. `dotnet run -v q --file scripts/migrate-workflow-package.cs -- --to 32 <a 31 fixture with its hand edits>` then `scripts/check-workflow-package-v32.cs` on the result exits 0, and no name that `RenamedMembers.All` marks as gone is found in it as a member.
4. The owner's, after the dev deploy: one raised fixture with a loop over data is published and run; its record shows position names and a heading node's row, and its document's headings are those of the same package's 31 run.

## Not verified while planning (the builder reports, and stops where noted)

- Every file under `V32/` that reads an old name: the lists in Tasks 3 and 7 were checked against a search of 31's tree on 2026-12-25 and eighteen files were added. `"if"` and `"nodes"` appear in about 50 files and were not sorted by meaning.
- Ruled since (R334), and in stage 1's list: the publish notes. An uncapped loop with an agent beneath gives note S04-073 in `resolve.json`'s `warnings` at 31 (`PublishNotes.cs`, 59 to 62, 337 to 350). With step 10's `15` that note goes, and S04-072 appears on a data loop nested in another. 40 of the 41 fixture loops are uncapped.
- Ruled since (R335), and stage 2's eighth entry: the body hashes at stage 2. Step 29a rewrites reads of a loop's `.content` in deliverables (23 of 25 fixtures) and node bodies (13), so `bodyHash` in `resolve.json` and `templateHash` on those rows change.
- Ruled since (R338): the source model gains no typed member. At 31 most of the members Task 3's *Interfaces* name are read by string from a JSON header; the typed ones are `Ret`, `Until`, `Max`, `Parallel`, `MaxParallel`, `If`, `When`, `ItemLabel` and the manifest's `Title` (`V31/SourceModel.cs`).
- Read on 2026-12-25 and no longer open: a template's body hash is its own member (`bodyHash`, `templateHash`); step 26 touches no fixture, so D5's entry for it is tested on an inline package; no in-package test snapshot holds a heading, an item name or `.content` as text; the Web reads no authored name by string, and its record pages read row names, which stay; `resolve.json`'s `bindings` entries hold `agentName`, `agentVersion` and `via`, and `via` is read for the prompt and the row.
- Whether `ScaffoldDifferences`, `Fixtures32.cs` and the 32 browser test files are as the scaffold plan describes; this plan was written before area 00 was built.
- Whether the deployed agent definitions need a change for the three new catalogue names; R134's `deployedName` is meant to make none needed. If one is needed, that is a **block**.
- Whether a node's hash covers its body, and whether a rule reads a loop's `.content`.

## Revisions (2026-12-25, after the independent review)

| What | Change |
|---|---|
| The open points N1 to N7 | ruled: R307 to R313; the record's names and one pull request, R314 and R315 |
| Stage 2's closed list | eight entries, with every `for` row's `outputHash` (R316) and the hashes of bodies with a moved read (R335) |
| Step 25 | out of this plan (R317) |
| Step 28 | split: a folder item's part is stage 2 (R318) |
| `documentVersion`, the report, new values, formats' titles | R319 to R322 |
| The heading node's derived members | derived as publish derives them, not copied (D8) |
| `maxParallel` on a row | the map's value rule is applied to rows (D2) |
| The task order | every task ends green: steps and contracts first, unwired and unpinned; then one switch for each stage |
| Stage 1's proof | recorded at its own commit, then folded into stage 2's test |
| The Web | one change, for a title of `""` (D11) |
| The plan's own decisions | ruled as written: R323 to R333 |
| Read in 31's code | eighteen files added to the lists; the Api's five places for an empty title; three points found (publish notes, body hashes, sentences whose rule is gone), ruled with three more as R334 to R339 |
| Counts | with hand edits laid over: 41 loops in the 25 fixtures (17 over a folder, 7 over data naming a field, 17 unnamed); in the 22 that publish, 15, 6 and 14 |
| Cross-plan, after the second read of plans 20 to 47 (2026-12-27) | D7's order gains steps 54 and 55 after 5a and before 29a, on 31's names (R848); `plan-24-flow-node-if.md` builds them |

## Revisions (2026-12-27, cross-plan pass after the third read)

| Source | Change |
|---|---|
| Area 11's third read, finding 3 | D8 notes that `plan-21` later has `DerivedStep` call `SourceDerived.Derive`; nothing this plan builds changes |

## Revisions (2026-12-28, after the fourth independent read, across the plans)

| Source | Change |
|---|---|
| The across-plans read, finding 1; R960 | D7 says where every later plan's step goes: after 37a and before the derived-members step. Nothing this plan builds changes |
| Cross-plan pass after the fourth read (2026-12-28) | `RewriterReport` gains `Notices` in `plan-23`, consumed by `plan-26` (R950); `RewriterPackage`'s members are said to be this plan's builder's to choose, since no plan defines them |
| R967 | D8 notes that `plan-24` later has step 29a write a guard on the heading node of a loop that carries an `if`; nothing this plan builds changes |
| R993, R994 (2026-12-28) | Owner actions point to plan 01's one list; once pinned, this file changes only on the owner's word |
