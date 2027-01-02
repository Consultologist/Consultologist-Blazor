# specVersion 32 the record of each leaf Implementation Plan (Milestone 40, area 12, first pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 12 in one plan. The owner ruled its fifteen open points (R604 to R618), and R604 cut the area into two pull requests; this is the first. An independent reviewer, who did not write the draft, then read it against the sources and counted the fixtures with scripts of its own; its findings are applied, and the owner's rulings R619 to R623 are in place of the points it raised. The section *Revisions* at the end lists what changed. A second independent reader, who had seen neither the draft nor the first review, read it on 2026-12-27; its findings are applied and the owner ruled its points (R846 and R847, of which R847's first part is this plan's). A third independent reader read the plan as revised on 2026-12-27; its findings are applied, each checked against the source first, and the owner ruled its one point (R902). A fourth independent reader read the plan as revised on 2026-12-28; its findings are applied, each checked against the source first, and none needed a ruling. A fifth independent reader read it on 2027-01-02; its findings are applied, each checked against the source first, with the area ids of R1012, and none needed a ruling.

## Context

Area 12 opens slice 3 (#1607). It is built after area 10, which is built after area 11 (R551). It is two pull requests (R604):

| Pull request | Plan | Holds | Issue | Rewriter steps |
|---|---|---|---|---|
| First | this plan | `expect.reproducible` for each leaf on every node kind; `leaves` in `resolve.json` and on a node's row | #1415 | 40 (R169, R588) |
| Second | `plan-23-classifiers-and-null.md` | a classifier's `question`; `judgement`'s `answer` as `true`, `false` or `null`; the four forms on that answer | #1416 | 47, 47b, 57 to 57f |

**Not this plan's:** step 42 (`onEmpty` on `computed` and `call`), built in `plan-20-list-operations.md` (R583, R587); everything in `plan-23`; an input's `leaves` and `equalsDefault` (area 15, R407, R605); the rerun comparison (area 15; R155 to R159); `x-patientData` and `author_claim` (slice 5); History's lines for a leaf (Milestone 41, R25).

The build is run by factoryctl as area 12 of build `m40`, into `m40-build`. This plan is area `12`, and its branch is `m40-area-12`. The second plan is an area of its own, `12b`, with the branch `m40-area-12b` and its own `add area` and `add plan` (R1012). The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** every node whose format is an object says, leaf by leaf, what it expects to repeat; `resolve.json` labels each leaf; and a node's row keeps each kept leaf's value and each claimed leaf's hash.

**Architecture:** only `V32` code changes, and no shared file. One pure function in the format library, `FormatLeaves.Of`, lists a format's leaves with their class and whether each is kept. Publish, the formatter, the resolve compiler, the run's rows and rewriter step 40 all read it. `plan-15-retrieve.md`'s per-leaf reader for two kinds (`CallNodeExpect`) is widened to every kind. The new pieces are written and tested before anything calls them; one switch task wires them, moves the pins and regenerates the goldens (R331, R332). **Nothing a model is sent changes in this plan.**

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/04-nodes-and-producers.md` §§ 8.1, 10.3 and 13; `01-files-and-members.md` §§ 6 and 7.2; `08-record-and-patient-data.md` §§ 5.5, 7.1 to 7.3, 7.5 and 12.2; `09-migration-and-switch.md` § 4.5 (step 40); `producers.md`, rounds 7 and 11; `design-rulings.md`, R2, R34, R119, R167, R168, R169, R179, R186, R215, R239, R278, R407, R517, R579, R588, R604 to R623 (of which this plan applies R604 to R608 and R622), R847 and R875 (the note on a `detect` node) and R902 (a number with an `enum`; a labelled choice). Also R960 and R962 (the one order of the rewriter's steps, part 09 § 5) and R1012 (area ids).

## Counted and read for this plan

Counted by script over the 25 fixtures (`/home/factory/Projects/M40/scratch-area12/count.py`, `leaves.py`), and counted again by the reviewer with its own scripts (`/home/factory/Projects/M40/scratch-area12-review/`). `plan-19`'s hand-written folders do not exist yet and are not in these counts.

| Fact | Basis |
|---|---|
| 120 agent nodes, 44 `rendered`, 2 `computed`, 4 checks, 55 flow nodes. Every agent node has `reproducible: false`; every `rendered`, `computed` and check has `true` | counted twice |
| 45 agent nodes have an object format: 22 `concept_list` (one leaf, a list), 9 `judgement`, 14 on a package's own format (19 leaves). No format nests an object in an object, and none holds a union. **On 31's shape that is 59 leaves** (a `judgement` has two, `answer` and `reason`). **As step 40 meets them it is 68:** `plan-17`'s step 37 has run, so each of the 9 `judgement` nodes has three leaves, the narrowed `evidence` among them (22 + 27 + 19) | the 59 counted three times; the 68 by arithmetic from the row below on `plan-17`, since no 32 format exists to count |
| No `rendered`, `computed` or flow node has an object format. The 4 checks have `check_result`, 6 leaves | counted twice |
| Step 40 changes 49 headers as `Raised.From31` takes the fixtures (31's `hand-edits/` laid over): 45 agent nodes and 4 checks. On `migrated/` alone it is 48: 44 agent nodes and 4 checks | counted by the reviewer |
| At 31 the member is the flat `reproducible`; `expect.reproducible` exists only after `plan-02-renames.md`'s steps | read |
| 31 refuses any `reproducible` but `false` on an agent node, and any but `true` on a `computed` or `rendered` one | read, `V31/SourceTypes.Nodes.cs:94-105` |
| A node's row holds `outputHash` and no value; a check's row holds its verdict's members by name | read, `V31/Run/RecordRows.cs:61-80, 137-200` |
| The row writer is handed a `RunRow` with a value hash, a detail object and the seven-day text, and no value, entry or format. It writes "every other member" from the detail, by a fixed list of names with defaults | read, `V31/Run/IRunRecorder.cs:45`; `V31/Run/RecordRows.cs:69-85` |
| A whole value of `null` has no content and no hash; a text format's value is hashed as its text, every other value as canonical JSON | read, `V31/Run/PlanRunner.cs:955-963` |
| 31 shapes a string with a `oneOf` of constants as an enum, as it does one with `enum`; and it allows an `enum` on a `number` or an `integer` | read, `V31/FormatTypes.cs:206-212`; `V31/FormatDialect.Enums.cs:192-200` |
| Every migrated `judgement` is `{ "$ref": "judgement", "x-evidence": "none" }`, which narrows `evidence` to a member that can only be `null` | read, `plan-17-quoted-and-evidence.md`, D2 |
| No plan before this one lets an agent node expect `true`, or writes the `not_repeatable` note | searched `plan-01` to `plan-21` |
| `plan-07-extraction-rows.md` listed `leaves` under area 15 citing R407, which names an input's only. Corrected there on 2026-12-26 (R605) | read |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under the two `V31/` source folders or `external/…/v31/` changes; `tests/V31FrozenTests.cs` holds it.
- **Shared code is not changed by this plan.** A change the builder finds it needs there is a **block**.
- **32 stays a preview**, admitted only through `WorkflowPackages__PreviewSpecVersions`.
- **A kept value is patient data, and so is a hash of a short value** (part 08 §§ 7.1 and 7.3). Nothing this plan writes on a row goes to a log, telemetry, an exception's message or a publish report.
- **Nothing is claimed that an author did not claim.** Step 40 writes the 31 value on every leaf of an agent node, which is `false` (A11). The migration writes no `true` on a model's output.
- **No placeholder for a struct a later plan fills** (R168).
- **Storage stays 13,** changing in place while 32 is a preview (P37, R27, R362).
- **Every hand-written file is in the stored form** with its derived members (`plan-21-formatter.md`; R596), and each of `plan-19-concept-nodes-replaced.md`'s hand-edit folders is edited by hand here, under its `files/` folder (R579; `plan-19`, D4).
- **Fictional inputs only.** Tests call no live service and no model. Commits are signed by the build user's key; nothing is merged, tagged, released or deployed by the session.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.

## What is built, and what is not

| Thing | Before this plan | After | Ruling |
|---|---|---|---|
| `expect.reproducible` on an object format | a bare boolean, except on `retrieve` and `detect` (R517) | an object naming every leaf, on every kind; a bare boolean on any other format | R2; round 7 |
| An agent node's expectation | `false`, or publish refuses (the copy of `V31/SourceTypes.Nodes.cs:94-105`) | the author's `true` or `false`, bare or for each leaf, with a publish note where any is `true` | R608; round 11; R186, R215 |
| `leaves` on a `resolve.json` entry | none | each leaf's `class`, `kept` and `keptBecause`; `null` for a format that is not an object and for a check | R607; round 7; R119, R167, R278 |
| `leaves` on a node's row | none | a kept leaf's value; a claimed leaf's hash | R605, R606, R622 |
| An input's `leaves` | none | none: area 15 | R407, R605 |

### The leaves of a format

`FormatLeaves.Of(format, formats)` is given **the node's format as the node declares it, with its keywords applied** (so a `judgement` narrowed by `"x-evidence": "none"` is read in its narrowed form). **The caller narrows, with `plan-17`'s keyword application, and `Of` does not:** each of its callers (publish, the formatter, the resolve compiler, the run, step 40, and `CallNodeExpect.Read`, which is handed a `FormatReference`) narrows first. It gives `null` for a format that is not an object, a format whose root is a union among them, and otherwise one entry for each leaf, in the format's own order:

| In the format | Leaf | Class | Kept | Ruling |
|---|---|---|---|---|
| a boolean; a string with an `enum`; a `const` **as a branch of a labelled choice** (the next row) | itself | `exact` | yes, `closed_type` | round 7 |
| **a labelled choice: a string with a `oneOf` of constants,** which 31 shapes as an enum | itself | `exact` | yes, `closed_type`. It is not the union row below | R902; `V31/FormatTypes.cs:206-212` |
| a number, an integer, a date | itself | `exact` | no (the author's mark is slice 5's) | `patient-data.md`, ruling 4 |
| **a number or an integer with an `enum`** | itself | `exact` | **no, until the owner rules otherwise** | R902 |
| a plain `string`; any text format | itself | `open` | no | round 7 |
| a member that may be `null` beside another type | as its other arm | | | round 7 |
| **a member that can only be `null`** (the narrowed `evidence`) | itself | `open` | no. It is never read as a constant | R119; part 08 § 12.2 |
| a list | one leaf, named by the member | `exact` when its element is exact (for a list of objects, when every member is); else `open` | only when its element is a closed type | R2, R34, R119, R167 |
| an object inside the object | each of its leaves, named by path (`plan.dose`) | | | R2 |
| a member that references a named object format | as an object inside the object | | | R2 |
| a union of two formats, as a member (an `anyOf` that is not one type beside `null`, and not a labelled choice) | one leaf, `open`, not kept. No fixture has one; stated so the function is total | | | plan |

`expect.reproducible` on an object format is `{ "<leaf>": true | false, … }`, with exactly the leaves above, written in the format's order. A missing leaf, an unknown leaf, a bare boolean on an object format, an object on any other format, and a value that is not a boolean are each refused.

| Kind | Who writes it | Value |
|---|---|---|
| `agent`, `detect` | the author | each leaf `true` or `false` (R608). A `true` gets the publish note of D3 |
| `retrieve` | the formatter | each leaf `true` (P27; built in `plan-15`) |
| `computed`, `rendered`, a check | the formatter | each leaf `true` |
| a flow node, `call` | the formatter | the derived value (R239), written on each leaf where its format is an object |

### The row's `leaves`

`leaves` is on every node row. It is `null` where the node's format is not an object, where the row has no value (not run, failed), and on a check's row (R607). Otherwise it nests as the format nests (round 8), and holds:

- for a kept leaf, `{ "value": <the value> }`, whether or not the leaf is claimed;
- for a leaf that is not kept and is claimed `true`, `{ "hash": "<its hash>" }`;
- for a leaf that is not kept and not claimed, nothing (R606);
- for a nested object that is `null` at the run, `null` under that member's name, **whether or not anything beneath it is kept or claimed:** the row records that the object was absent;
- for a nested object that is not `null` and has no entry beneath it, `{}` under that member's name;
- for an object format none of whose leaves is kept or claimed (the 14 migrated package-format nodes with text leaves only), `{}` for `leaves` itself, never `null`. `RowLeaves.Of` answers `null` only for the three cases of the paragraph above.

`plan-32` reads these shapes when it compares two rows, so they are fixed here, with a test for each (Task 2).

**A bare `const`.** At 31 `const` lives only in a labelled enum's branches (`V31/FormatDialect.cs:46`), and this plan does not widen the dialect. So the leaf table has no row for a member that is a bare `const`: publish refuses one before `FormatLeaves.Of` is asked. If a later plan admits a bare `const`, that plan says whether a numeric one is kept; by R902 a number with an `enum` is not.

**Where the member sits:** `leaves` is the last member of a node row and of a check row, after every member 31 writes. The copy of `RecordRows.Check` writes a fixed list of members; `leaves` (always `null` there, D4) is added to the end of that list, and the contract's member list for a check row says so (Task 1).

**"Claimed" includes what the formatter writes** (R622; part 08 § 7.3). So every leaf of a `computed`, `rendered` and `retrieve` node has an entry: a value where kept, a hash otherwise. `plan-19`'s four `match` nodes therefore keep for life a plain hash of each concept's `id`, `term`, `type`, `source` and `support`; the owner ruled this knowing that an id's hash can be reversed by trying the dictionary.

A leaf's hash is the hash the row's `outputHash` would be if the leaf were the node's whole value: `CanonicalJson`'s text hash for a text leaf, its value hash otherwise; a list is hashed as one value, in order. **A text leaf is a leaf whose own format is a text format, as `Formats.IsText` says of a whole format** (`FormatLeaf.IsText`); a date, an enum's string and a plain `string` are not, and are hashed as canonical JSON, quotes included. **A claimed leaf that is not kept and is `null` at the run is `{ "hash": null }`,** as a whole value of `null` has no `outputHash` at 31 (`V31/Run/PlanRunner.cs:955-959`); it is not the hash of JSON `null`. A kept leaf whose value is `null` is `{ "value": null }`. The rerun comparison of area 15 reads these hashes, so the two rules are fixed here.

An example, a migrated `judgement` node after this plan (every leaf `false`, as the migration writes; `reason` and `evidence` have no entry):

```json
{ "outputHash": "sha256:…", "leaves": { "answer": { "value": true } } }
```

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | `FormatLeaves` is one pure class in the format library, `V32/FormatLeaves.cs`, and the only place that names a format's leaves. Its table above is the whole rule. | round 7; plan |
| D2 | `ExpectReproducible.Read` replaces `CallNodeExpect.Read`'s own walk; `CallNodeExpect` calls it, so `plan-15`'s and `plan-16-detect.md`'s tests pass unchanged. | R517; plan |
| D3 | The copy of 31's rule that an agent node's `reproducible` is `false` is removed for `agent`; the rule for `computed` and `rendered` stays, per leaf. The publish note is one entry for each agent node that expects `true`, **bare on a text format or on any leaf**: `{ node, note: "not_repeatable", reasons }`. In Milestone 40 `reasons` always holds `no_seed` and `no_decoding_settings`, since no definition holds either, and `closed_weight` when the pinned model entry's `weights.open` is `false`. **A `detect` node that claims `true` on any leaf (its format is an object, so it is never bare; `plan-16-detect.md`, the node table) gets the same entry when its detector's pinned model entry has `weights.open` `false`, with `reasons` holding `closed_weight` alone;** on an open-weight model it gets none (R847; `producers.md`, round 11; part 04 § 8.1). `plan-16-detect.md`'s `health_text_model` has `weights.open` `false`, so its fixture node gets the note if it claims `true`. **Which sentence a fault of `ExpectReproducible.Read` gets follows who writes the member.** On a kind whose `expect.reproducible` the formatter writes (`computed`, `rendered`, `retrieve`, a check, a flow node, `call`), each of `Read`'s five faults is said with `plan-21`'s sentence for the derived case of S01-027 (its D6), which names the script: the script repairs each of them there, a bare boolean on an object format among them, which every 32 package published before this plan holds on its checks. Task 1 reads that sentence's draft and widens its words if they name `computed` and `rendered` only. On `agent` and `detect` each of the five has its own draft sentence (D9), without the script's name. | R608; R186, R215; R847; round 11 |
| D4 | A check's `expect.reproducible` is per leaf, six leaves, all `true`. A check has `leaves: null` on its row **and on its `resolve.json` entry**: its verdict's members are on the row by name, as at 31, and the leaf table's labels would misstate what that row keeps. | R607; part 08 § 7.2; the review |
| D5 | `resolve.json`'s `leaves` is on every node entry: `null` where the format is not an object, else nested as the format nests, each leaf `{ "class", "kept", "keptBecause" }` with `keptBecause` `closed_type` or `null`. `author_claim` arrives with slice 5's mark. | round 7; R119, R278, R607 |
| D6 | Step 40 is `PerLeafStep : IRewriterStep`, with `Apply(RewriterPackage package, RewriterReport report)` as `plan-02-renames.md` (D7) gives every step. It runs after step 39 and before `DerivedStep` and step 46, on a package whose member is already `expect.reproducible` (`plan-02`'s steps have run). **Its place in the step list is exact: immediately after step 42** (`plan-20`, D14) **and immediately before the derived-members step,** which is its place in the one order of part 09 § 5, `… 37, 41; 42; 38 (both halves); 40; 57, …` (R960; 42 and 38 against 40 are by step number, R962). Step 38 is `plan-24`'s and `plan-25`'s and is not there yet; it is registered between 42 and 40, and every step that order puts after 40 is registered after it. `TheStepList_Runs40_After42_AndBeforeTheDerivedStep` holds the order (Task 4). It reports one line with its count. | R169, R602; `plan-02`, D7 |
| D7 | The formatter orders a per-leaf `expect.reproducible` by the format's own order, and writes the per-leaf `true` on `computed`, `rendered`, checks, and the derived value on flow nodes and `call`. On `agent` and `detect` it reorders and changes no value. `StoredOrder` treats the per-leaf object as a map ordered by the format, not by the schema. **The stand-in of `plan-21` D4 follows the reader.** That stand-in is what the formatter puts in place of a written `expect.reproducible` before it parses, and it must be a value the types step accepts. It stays the bare value while the reader takes one (Tasks 1 to 3, whatever `perLeaf` is). From Task 4, on a node or check whose format is an object, it is an object that names every leaf `FormatLeaves.Of` gives, each with the value the bare stand-in has for that kind (`true` on `computed`, `rendered` and a check; the flow node's and the `call`'s own stand-in value on those). On any other format it stays bare. Where the format does not resolve, so that `Of` cannot be asked, the written value is left: that package does not type, and `Derive` gives `null` for it either way. `perLeaf` governs what is written; the stand-in turns with the reader in Task 4. Without this, from Task 4 the bare stand-in is refused on every check, the copy does not type, and no derived member is written for any package that has a check. | `plan-21`, D4; R588 |
| D8 | Until the switch, tests that need the pushed contracts read a test-only copy in `tests/Fixtures/V32Leaves/_contracts/`, which Task 4 deletes. | `plan-19`, Task 4's pattern |
| D9 | New sentences are drafts until slice 6's review, each listed in the pull request. | K44; R339 |
| D10 | The switch is one task. | R331, R332 |

## Owner actions (not tasks)

1. Approve this plan once it is on `main`: `sudo factoryctl add area m40 12`, then `sudo factoryctl add plan m40 12 <this file's path>`. The second plan is added on its own, as area `12b` (R1012).
2. Nothing is deployed for this pull request beyond the usual dev deploy.

## Review Focus

1. **A leaf's value kept for life that should not be** → `FormatLeavesTests.TheTable`, one row for each row of the leaf table, the null-only member among them, and `RowLeavesTests.ANumber_ADate_AndAText_AreNeverAValue` (Task 2).
2. **A migrated package claiming more than its author did** → `RewriterTests.Step40_AnAgentNode_GetsFalse_OnEveryLeaf` (the partial class of `tests/V32Renames/RewriterTests.PerLeaf.cs`) over the 45 fixture nodes, and `NoMigratedAgentNode_GetsTheNote` (Tasks 3, 4).
3. **A hash kept where R606 keeps none** → `RowLeavesTests.AnUnclaimedLeafThatIsNotKept_HasNoEntry`, for a text, a number and a date (Task 2).
4. **A kept value or a short value's hash leaking off the row** → `NoLog_NoReport_NoException_HoldsAMarkerWord_OrALeafsHash`, with a kept enum whose value is a marker word and a claimed text leaf: the test computes that leaf's hash string and asserts that neither the word nor the hash string is in any log line, publish report or exception message (Task 4). A hash never holds the marker word, so the word alone would not show a hash leaking.
5. **Something sent to a model changing** → `plan-13-catalogues-and-using.md`'s `SentBytesTests`, which must pass unchanged (Task 4).

---

### Task 1: The contracts, pushed and not pinned

**Files (submodules, on their `m40-build`):**
- `external/consultologist-package-format/v32/`: schemas `common` (`expect.reproducible` as a boolean or an object of booleans), every node kind's schema and `check`, `resolve` (the entry's `leaves`), `publish-report` (the note `not_repeatable` in `notes`, the member `plan-17`, D14, built; R215); `constants.json` (the classes, `closed_type`, the note's name and its three reasons); `sentences.json` (D9; and `plan-21`'s sentence for the derived case of S01-027, widened if its words name `computed` and `rendered` only, D3); the hand-written schema instances that hold an object-format node, edited in this task so each stays valid, with one invalid instance for each fault of `ExpectReproducible.Read`; `conformance/stored-form/` gains one pair for the per-leaf order (`plan-21`, D12); `scripts/check-v32.py`; `package-format-v32.md`
- `external/consultologist-provenance/provenance-record.md` (§ 7: a node row's `leaves`; that a kept value and a short value's hash are patient data)

- [ ] **Step 1:** Edit; run each repository's check script; push each `m40-build`. Do not move a pin. List the commits and each draft sentence for the pull request.
- [ ] **Step 2:** Copy the pushed contract files the next tasks' tests need into `tests/Fixtures/V32Leaves/_contracts/` (D8). Full suite in this repository, otherwise unchanged. Commit and push.

### Task 2: The leaves, the reader and the row's member, written and not called

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/FormatLeaves.cs`, `V32/ExpectReproducible.cs`, `V32/Run/RowLeaves.cs`; `tests/V32Types/FormatLeavesTests.cs`, `ExpectReproducibleTests.cs`, `tests/V32Run/RowLeavesTests.cs`
- Modify: `src/Consultologist.PackageFormat/V32/CallNodeExpect.cs` (calls `ExpectReproducible.Read`, D2; takes the format set), its two call sites, and `tests/V32Types/CallNodeExpectTests.cs` with `plan-16`'s tests that call it (the added argument only)

**Interfaces:**
- Produces:
  ```csharp
  public enum LeafClass { Exact, Open }
  public sealed record FormatLeaf(string Path, LeafClass Class, bool Kept, string? KeptBecause, bool IsText, bool IsList);
  public static class FormatLeaves
  {
      public static IReadOnlyList<FormatLeaf>? Of(JsonNode? format, FormatSet formats);   // null: not an object
      public static JsonObject? Labels(IReadOnlyList<FormatLeaf>? leaves);                // resolve.json's `leaves`, nested
  }
  public static class ExpectReproducible
  {
      public static ExpectReproducibleResult Read(JsonNode? written, IReadOnlyList<FormatLeaf>? leaves);
  }
  public sealed record ExpectReproducibleResult(bool? Bare, IReadOnlyDictionary<string, bool>? ByLeaf, IReadOnlyList<string> Faults);
  public static class RowLeaves
  {
      public static JsonObject? Of(JsonNode? value, IReadOnlyList<FormatLeaf>? leaves, IReadOnlyDictionary<string, bool>? claimed);
  }
  ```
  `Faults` names each of: a missing leaf, an unknown leaf, a bare boolean on an object format, an object on another format, a value that is not a boolean. `IsList` is `true` for a list's one leaf: a list of enums and an enum are both `Exact`, kept and `closed_type`, and a reader must tell them apart without walking the format again. `IsText` is `true` when the leaf's own format is a text format (see *The row's `leaves`*). `plan-23` and area 13 read `FormatLeaves.Of` for "is a classifier" (a list leaf other than the evidence member makes a format no classifier; `plan-23`, D1), and `plan-26` and `plan-31` consume the record. `plan-23` adds `FormatLeaves.Single` for a closed value that is a node's or an input's whole format; this plan's `Of` gives `null` for it.
  `CallNodeExpect.Read` gains the format set: `Read(JsonNode? reproducible, FormatReference format, FormatSet formats)`. `plan-15` gave it no `FormatSet`, and `FormatLeaves.Of` needs one. Its two call sites (the `retrieve` and `detect` publish checks) pass the set they already hold, and `plan-15`'s `CallNodeExpectTests` and `plan-16`'s tests pass the set too: an added argument and no changed assertion.

- [ ] **Step 1:** Tests: *Review Focus* 1 and 3; `ANullableMember_FollowsItsOtherArm`; `AMemberThatIsOnlyNull_IsOpen_AndNotKept`; `ALabelledChoice_IsKept_AsAnEnumIs` and `ANumberWithAnEnum_IsExact_AndNotKept` (R902); `AnEnumsString_AndADate_AreNotTextLeaves`; `AJudgementNarrowedToNoEvidence_HasThreeLeaves_AndEvidenceIsNotKept` (R119); `AFormatWhoseRootIsAUnion_GivesNull`; `AList_IsOneLeaf_AndNothingInsideItIsNamed` (R119); `AListOfEnums_IsKept_AndAListOfObjects_IsNot` (R34); `AListOfObjects_IsOpen_WhenAnyMemberIs` (R167); `ANestedObject_IsNamedByPath`; `AReferencedObjectFormat_IsWalkedInto`; `ATextFormat_IsNotAnObject_AndGivesNull`; `TheLeaves_OfEveryFixtureFormat_AreThe68` (the counts of *Counted*: 22, 27 and 19. **It takes each package where the rewriter runs step 40,** after `plan-02`'s steps and before any hand-edit folder of `plan-19` is laid over, as `Step40_OnTheFixturesAsRaised_Changes49Headers` does: with `plan-19`'s folders laid over, the 22 `concept_list` agent nodes are `computed` nodes and twelve new agent nodes are on object formats, and the count is another); `AnObjectFormat_WithNoKeptOrClaimedLeaf_HasAnEmptyLeavesObject`, `ANestedObject_WithNoEntryBeneathIt_IsAnEmptyObject` and `ANestedObject_ThatIsNull_IsNull_EvenWithNothingClaimed`; `AList_IsMarkedIsList_AndAnEnumIsNot`; `Labels_WriteKeptBecause_AlwaysAndNullWhenNotKept` (R278); the five faults of `Read`, one test each; `Read_OnRetrieveAndDetect_IsAsPlan15Had`; `RowLeaves_AKeptLeaf_IsItsValue_ClaimedOrNot`; `…AClaimedTextLeaf_IsItsHash`; `…AKeptNull_IsValueNull`; `…AClaimedLeafThatIsNull_IsHashNull`; `…AClaimedDate_IsHashedAsJson_WithItsQuotes`; `…ANestedObjectThatIsNull_IsNullUnderItsName`; `…AList_HasOneHash_OverItsValuesInOrder`; `…TheHash_EqualsTheOutputHash_OfThatLeafAlone`; `…NoValue_GivesNull`.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 3: Step 40, the formatter's per-leaf form and the note, not yet wired

**Files:**
- Create: `src/Consultologist.PackageFormat/Migration32/PerLeafStep.cs`; `tests/V32Renames/RewriterTests.PerLeaf.cs`
- Modify: `src/Consultologist.PackageFormat/V32/Format/DerivedMembers.cs` and `StoredOrder.cs` (D7), behind the parameter `perLeaf`, `false` until Task 4; `V32/PublishNotes.cs` (`NotRepeatable`, not called); `tests/V32Format/DerivedMembersTests.cs`

**Interfaces:**
- Produces: `internal sealed class PerLeafStep : IRewriterStep` (D6), constructed and called only by its tests until Task 4; `PublishNotes.NotRepeatable(string node, ModelEntry model) : JsonObject` for an agent node, and `PublishNotes.NotRepeatableDetect(string node, ModelEntry model) : JsonObject?` for a `detect` node (`null` when the model is open weight; R847).

- [ ] **Step 1:** Tests: *Review Focus* 2's first; `Step40_OnTheFixturesAsRaised_Changes49Headers` (45 agent nodes, 4 checks; the package taken after `plan-02`'s steps, with 31's hand edits) and `Step40_OnMigratedAlone_Changes48`; `Step40_ACheck_GetsSixLeaves_AllTrue`; `Step40_ANodeOnATextFormat_IsUntouched`; `Step40_ReportsOneLine_WithItsCount` (R169); `TheFormatter_WithPerLeaf_WritesTrueOnEveryLeaf_OfAComputedAndARenderedNode`; `…WritesTheDerivedValue_OnEachLeaf_OfAFlowNodeAndACall`; `…ReordersAnAgentNodesLeaves_AndChangesNoValue`; `…WithPerLeafOff_IsAsPlan21Had`; `TheNote_HoldsNoSeed_AndNoDecodingSettings_AndClosedWeight_ForTheStandIn`; `TheNote_ForADetectNode_HoldsClosedWeightAlone` (R847).
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 4: The switch

**Files:**
- Modify, reader and publish: `V32/SourceShapes.cs` (`expect.reproducible` a boolean or an object), `SourceTypes.Nodes.cs` (the shape by `ExpectReproducible.Read`; D3), `SourceChecks.cs`, `SourceDerived.Flags.cs` (a flow node's and a call's derived value against each leaf), `ResolveCompiler.Entries.cs` (the per-leaf `expect.reproducible`; `leaves`, D4, D5), `Publish/PackagePublish.cs` (the note, for an agent node and for a `detect` node), `FormatSentences.cs`, `ResolveSentences.cs`, `Format/DerivedMembers.cs` (`perLeaf` on; the stand-in per leaf on an object format, D7)
- Modify, run: `V32/Run/PlanRunner.cs` and the `PlanRunner.*.cs` file of each node kind, where a node's value is settled and its `RunRow` is made: `RowLeaves.Of` is called there, with the value, the entry's leaves and its claims, and its result is put in the row's detail under `leaves`. **The row writer is handed no value, entry or format** (`V31/Run/IRunRecorder.cs:45`), and the row's seven-day text is not the source, since it is dropped. `V32/Run/RecordRows.cs` (`leaves` joins the node members it copies from the detail, last, with `null` as its default; a check's row writes `null`), `Harness/OfflineHost.cs`; `src/Consultologist.Api/V32/` wherever a row is assembled (the builder lists each file in the pull request)
- Modify: `WorkflowPackageMigration31To32.cs` (step 40 at D6's place, held by `TheStepList_Runs40_After42_AndBeforeTheDerivedStep` in `tests/V32Renames/RewriterTests.PerLeaf.cs`); the pins; `tests/V32ContractsTests.cs`; under `files/` in `plan-19`'s five hand-edit folders (R579), every hand-written node on an object format: the 22 final `concept_list` nodes and the 4 `match` nodes (each leaf `true`), the 8 `…_choice` and 4 `…_terms` agent nodes (each leaf `false`), kept in the stored form; every `tests/V32*` folder that writes an object-format node inline, `plan-17`'s `tests/Fixtures/V32/quoted-judgement/` among them, their goldens and the 22 snapshots
- Create: `tests/V32Run/LeavesRunTests.cs`; an example package `tests/Fixtures/V32/per-leaf/` (an agent node on a format with an enum, a date and a text, claiming the enum; a check)
- Delete: `tests/Fixtures/V32Leaves/_contracts/`

**Earlier plans' tests this task turns:**
- The copied test of 31's refusal of `true` on an agent node (`ReproducibleNotTheKinds`): changed to the per-leaf rule and D3.
- `plan-21`'s `DerivedMembersTests` rows for `computed` and `rendered` on an object format, `EveryMigratedFixture_IsFormatted`, and `StoredOrderTests.TheOrders_MatchTheSchemas` (the per-leaf object is ordered by the format, D7).
- `plan-19`'s `EveryHandEditFolder_IsValidAtTheCurrent32`: red until the files above are edited.
- `plan-13`'s `SentBytesTests` must pass **unchanged**: nothing sent moves. A change there is a **block**.
- `plan-21`'s `TheStandIn_LetsAComputedAndARenderedNodeType` must pass **unchanged**: on a format that is not an object the stand-in stays bare (D7).
- A test of `plan-15` or `plan-21` that holds a fault of a `retrieve`, `computed`, `rendered`, flow or `call` node's `expect.reproducible`, or of a check's, to another sentence than D3 now gives: it asserts D3's sentence, and is listed.
- The earlier tests of the step list (`plan-03`, `plan-04`, `plan-08`, `plan-09`, `plan-17`, `plan-18`, `plan-20`, `plan-21`) hold an order and must pass **unchanged** (D6).

- [ ] **Step 1:** Write the failing tests. `ABareBoolean_OnAnObjectFormat_IsRefused_OnEveryKind`; `AnObject_OnATextFormat_IsRefused`; `AnAgentNode_MayExpectTrue_AndGetsTheNote`, per leaf and bare on a text format (D3); `ADetectNode_ClaimingTrue_OnAClosedWeightModel_GetsTheNote_WithClosedWeightAlone` and `…OnAnOpenWeightModel_GetsNone` (R847); *Review Focus* 2's second and 4; `AComputedNode_WithAnyOfTheFiveFaults_IsRefused_NamingTheFormatter` (a leaf `false`, a missing leaf, an unknown leaf, a bare boolean on an object format, an object on a text format: each gets `plan-21`'s derived-case sentence with the script's name), with one row each for a check and a `retrieve` node holding a bare boolean; `AnAgentNode_WithEachOfTheFiveFaults_GetsItsOwnSentence_WithoutTheScriptsName` (D3); `TheStandIn_OnAnObjectFormat_IsPerLeaf_AndACheckStillTypes`, on a fictional package with a check and a `computed` node on an object format, each written with a wrong value: `Derive` gives values and the formatter writes the per-leaf `true` on both (D7); `TheStepList_Runs40_After42_AndBeforeTheDerivedStep`, which asserts that step 40 stands after step 42 and before the derived-members step (D6); `TheEntry_HoldsLeaves_NestedAsTheFormat`; `ACheckEntry_And_ACheckRow_HaveLeavesNull` (D4); `ARow_KeepsItsKeptLeafsValue` and `…AfterTheSevenDaySweep` (the sweep leaves the row alone); `ARow_OfAFailedNode_HasLeavesNull`; `ARetrieveRow_HasItsCandidatesHash` and `AMatchRow_HasAHashForEachLeaf` (R622).
- [ ] **Step 2:** Move the pins. Change the reader and publish; build. Change the run; build. Wire step 40. Edit the hand-written files.
- [ ] **Step 3:** Convert the inline test packages. Regenerate the snapshots, then the goldens with `GOLDEN_UPDATE_V32=1`, and read the diff: the per-leaf `expect.reproducible` on each object-format header and entry; `leaves` on every entry and every row; the three package hashes, and each record's own hash (`leaves` joins every row, so every record golden's `recordHash` moves). **Does not move:** any `inputHash`, `sentFormatHash`, `outputHash`, render or deliverable hash. A change of another kind is a **block**.
- [ ] **Step 4:** Export conformance with `CONFORMANCE_EXPORT_V32`, push, re-pin. Full suite. Commit and push.

### Task 5: The Web, the documents and the pull request

- [ ] **Step 1:** Browser test `ARowWithLeaves_OpensInHistory` and a render test: a record whose rows hold `leaves` opens. Expected: pass with no change to the Web (R25). A failure that needs a Web change is a **block**.
- [ ] **Step 2:** Documents: `engine-v32.md` and `package-format-v32/index.md` (the per-leaf form; what a row keeps for life, the formatter's claims and their hashes included; that History does not show it yet).
- [ ] **Step 3:** Full build and suite; `.github/scripts/run-e2e.sh`; each check script. Open the pull request into `m40-build`. Under *Decisions made during build*: each draft sentence, the hand-written files edited, the Api files changed, and the hashes that moved.

---

## Not in this plan

- **`plan-23`:** a classifier's `question`, `judgement` version 3, the four forms, and a row's `question`.
- **Area 15:** an input's `leaves` and `equalsDefault` (R407, R605); keeping a single closed value that is a node's whole format (R607); the rerun comparison, which reads `leaves` (R155 to R159); what the seven-day sweep drops.
- **Slice 5:** `x-patientData`, `author_claim`.
- **Milestone 41:** History's line for a leaf (R25).
- **Later:** the seed and decoding settings (Milestone 43, R186).

## Verification (end to end)

1. The build, the suite and the browser suite are green on each pushed head; `V31FrozenTests` passes with its hash unchanged.
2. `FormatLeavesTests`, `RowLeavesTests` and `LeavesRunTests` pass; `SentBytesTests` passes unchanged.
3. `scripts/migrate-workflow-package.cs --to 32` on `example-classifier-scope`, then `check-workflow-package-v32.cs`, exits 0, and its `scope` header holds a per-leaf `expect.reproducible` of `false`.

## Not verified while planning (the builder reports, and stops where noted)

- **How many `tests/V32*` files write an object-format node inline.**
- **Whether `Raised.From31` finds a hand-edit folder by its existence or from a fixed list.** If by existence, `tests/Fixtures/V32Leaves/` is outside its folder and is not read either way.
- **Which Api files assemble a row.**
- `plan-19`'s hand-written folders are not built, so the files to edit are listed from `plan-19`'s text.
- **Whether Task 3's `TheFormatter_WithPerLeaf_…ReordersAnAgentNodesLeaves_AndChangesNoValue` can go green before Task 4.** Its input is an agent node with a per-leaf object, which `SourceShapes.cs` and `SourceTypes.Nodes.cs` accept on an agent node only from Task 4, and `plan-21`'s D4 does not format a header the reader refuses. `plan-24` and `plan-26` use a shape overlay in their tests for the same case. If the test cannot pass in Task 3 without the reader's change, the builder gives it the overlay those plans use and says so; if no overlay is to be had, the test moves to Task 4 and Task 3 still ends green. A guess of the fourth reader; no 32 code exists. **The same doubt holds for `TheFormatter_WithPerLeaf_WritesTrueOnEveryLeaf_OfAComputedAndARenderedNode` and `…WritesTheDerivedValue_OnEachLeaf_OfAFlowNodeAndACall`.** They are safe in Task 3 because the stand-in stays bare until Task 4 (D7), so the copy the formatter types still holds a value the reader takes; if either cannot go green in Task 3, the builder does for it what this line says for the first.
- **What `plan-19`'s ten `detect` nodes claim.** They are written "as area 08 built them" (`plan-19`, D9), and their values are not stated there. If any claims `true`, the switch adds a `not_repeatable` note to that package's publish report (D3), which Task 4's list of what moves does not hold; the builder lists each such note, and it is not a block.
- Not read in full: `patient-data.md`, `names.md`, `migration-round.md`; parts 05, 06 and 07.

## Revisions (2026-12-26, after the owner's rulings and the independent review)

| From | Change |
|---|---|
| R604 | The area is two plans; this one is Part A of the draft |
| R605 | A node row's `leaves` is here; `plan-07`'s line is corrected |
| R606, R622 | Which leaves get an entry on a row; the formatter's claims count, and the plan says what that keeps for `plan-19`'s `match` nodes |
| R607 | `leaves: null` for a format that is not an object and for a check |
| R608 | An agent node may expect `true`, with the note; a bare `true` on a text format gets it too |
| Finding 10 | A row of the leaf table for a member that is only `null`; `Of` takes the narrowed format; a root union gives `null`; a nested object that is `null` at the run |
| Finding 12 | Step 40 follows `plan-02`'s `IRewriterStep`; 49 headers as raised, 48 on `migrated/` alone; the member is `expect.reproducible` by then |
| Finding 13 | A check's `leaves` is `null` on its `resolve.json` entry too |
| Finding 5 | `plan-21`'s `StoredOrderTests.TheOrders_MatchTheSchemas` and its `stored-form` family are named |
| Findings 6, 14 | `quoted-judgement` is among the inline packages converted; hand-written files sit under `files/` |
| Finding 15 | The unpinned contracts are read from `tests/Fixtures/V32Leaves/_contracts/` until the switch |
| Finding 17 | "after area 10"; the Api files are listed by the builder; stale open-point text removed |

## Revisions (2026-12-27, after the second independent read)

| From | Change |
|---|---|
| R847 | A `detect` node that claims `true` on a closed-weight model gets the `not_repeatable` note, with `closed_weight` alone (D3, Tasks 3 and 4) |
| The second read, finding 3 | The leaves are 68 as step 40 meets them, since step 37 has run; 59 is 31's shape. The test is renamed |
| The second read, finding 7 | `FormatLeaf` gains `IsList`; `CallNodeExpect.Read` takes the format set, and its tests gain the argument |
| The second read, finding 2 | `Of` gives `null` for a closed value that is a whole format; `plan-23` adds `FormatLeaves.Single` for it, and `plan-31` reuses that |
| The second read, finding 10 | Review Focus 4's test also asserts that a leaf's hash string is nowhere off the row |
| The second read, finding 12 | Where `leaves` sits on a node row and on a check row; the test class is `RewriterTests`, in `RewriterTests.PerLeaf.cs` |
| R875 | Confirmed: the `not_repeatable` note on a `detect` node is written only on a closed-weight model, with `closed_weight` alone; none on an open-weight one (D3) |

## Revisions (2026-12-27, after the third independent read)

| From | Change |
|---|---|
| The third read, finding 9; R902 | The leaf table gains a row for a labelled choice (kept, as an enum) and one for a number with an `enum` (not kept); the union row says what it is not. Two tests |
| The third read, finding 11 | The runner computes `leaves` where a node's value is settled and carries it in the row's detail; the runner's files are in Task 4; the row writer has no value to read |
| The third read, finding 12 | A claimed leaf that is `null` is `{ "hash": null }`; a text leaf is one whose own format is a text format. Two tests |
| The third read, finding 5 | "A list leaf other than the evidence member" makes a format no classifier (`plan-23`, D1) |
| The third read, finding 14 | A `detect` node is never bare (D3) |
| The third read, finding 15 | Who narrows a format for `Of` is said; what `plan-19`'s `detect` nodes claim is listed as not verified |

## Revisions (2026-12-28, after the fourth independent read)

| From | Change |
|---|---|
| The fourth read, finding 6 | `TheLeaves_OfEveryFixtureFormat_AreThe68` takes each package where the rewriter runs step 40, before `plan-19`'s folders are laid over |
| The fourth read, finding 7 | Three shapes of a row's `leaves` are fixed: `{}` for an object format with no kept or claimed leaf; `{}` for a nested object with no entry beneath it; `null` for a nested object that is `null` at the run, whatever is claimed. A test for each |
| The fourth read, finding 9 | A *Not verified* line for Task 3's formatter test on an agent node's per-leaf form, with what the builder does |
| The fourth read, finding 10 | The contents table names `plan-23`'s steps 57 to 57f; a bare `const` has no row, since 31's dialect admits `const` only in a labelled choice's branches |

## Revisions (2027-01-02, after the fifth read)

The reader's report is `/home/factory/Projects/M40/scratch-fifth-read/report-20-22.md`. Each finding's source was opened before the change.

| From | Change |
|---|---|
| The fifth read, finding 22.1 | D7: `plan-21`'s stand-in follows the reader, bare until Task 4 and per leaf on an object format from then; `DerivedMembers.cs` in Task 4 carries it; one test; `plan-21`'s stand-in test is named as passing unchanged |
| The fifth read, finding 22.2 | D3: on a kind whose value the formatter writes, each of `Read`'s five faults gets `plan-21`'s derived-case sentence, which names the script; on `agent` and `detect` each has its own. The test is widened to the five, and has a twin for an agent node |
| The fifth read, finding 22.3 | Task 4 Step 3 names each record's own hash among what moves; Task 1 puts the `not_repeatable` note under the `publish-report` schema |
| The fifth read, finding 22.4 | The *Not verified* line names the two other formatter tests of Task 3 |
| R960, R962; `report-39-42.md` on steps placed loosely | D6 names step 40's neighbours in the one order of part 09 § 5, with `TheStepList_Runs40_After42_AndBeforeTheDerivedStep` |
| R1012 | This plan is area `12`; the second plan is area `12b`. Owner action 1 gives the whole command |
