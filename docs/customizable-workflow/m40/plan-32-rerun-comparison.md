# specVersion 32 the rerun comparison Implementation Plan (Milestone 40, area 15, third pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 15 in one plan. The owner ruled its fourteen open points (R669 to R682), and R669 cut the area into three pull requests; this is the third. An independent reviewer, who did not write the draft, then read it against the rulings, part 08, the earlier plans and the code. It found that three of the draft's comparison rules could not give the outcomes they promised. Its findings are applied here, and the points that needed the owner are ruled (R683 to R694). Three points the revision raised are listed at the end for the owner. The section *Revisions* lists what changed.

## Context

Area 15 is three pull requests (R669). This plan is built on `plan-30-record-names.md` and `plan-31-kept-values.md`.

**What this plan holds:** the rerun comparison (#1596; `producers.md`, rounds 7 and 11; `package-questions.md`, P26): `rerunOfJobId` on the start request and in the record's header, an outcome on each row and each leaf, and the job's verdict. **No rewriter step.**

**Not this plan's:** Create's screen for a rerun, and History's line for the comparison (Milestone 41; R25, R159); the `events` log (area 16); the seed (Milestone 43, R186).

The build is run by factoryctl as area 15 of build `m40`, into `m40-build`. This plan's branch is written as `m40-area-15c`; the name is not checked against factoryctl. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a 32 job started as a rerun says, row by row and leaf by leaf, whether it matched the job it reran, says why where it cannot tell, and carries one verdict that is true to those rows.

**Architecture:** the comparison is one pure class in the format library over two rows as JSON. A row's outcome is computed where the row is written to storage, in the row-writing activity, by a point read of the source job's row of the same key; nothing of the source enters the orchestration's history. The verdict is worked out at the seal, stamped on the job's entity, and so written in the sealed record's header and in the Api's job response (R693). Everything sits behind one parameter, off until the switch (R331, R332).

**Tech Stack:** .NET 10, xUnit, NSubstitute. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/08-record-and-patient-data.md` §§ 3, 5, 10 and 13; `04-nodes-and-producers.md` § 8; `design-rulings.md`, R155 to R159, R186, R203, R212, R232, R331, R332, R410, R415, R606 to R608, R622, R677 to R682, R684 to R687, R690, R691, R693; the provenance contract's `hash-definitions.md` §§ 7.1, 7.9, 7.10; `plan-07-extraction-rows.md`, `plan-22-leaves.md`, `plan-25-derived-gates.md`, `plan-26-generated-classifier.md`, `plan-28-numbered-placements.md`, `plan-30-record-names.md`, `plan-31-kept-values.md`.

## Counted and read for this plan

On 31's six record goldens and on 31's and shared code. Nothing of 32 exists.

| Fact | Basis |
|---|---|
| The rerun door is `POST ConsultGenerationJobs/{jobId}/Rerun`. It replays the source's held inputs under the record's exact package version, and refuses a job that is not completed or whose held inputs were dropped | read, `Jobs/ConsultGenerationTransport.cs:562-655, 718-727` |
| The door answers 404 for another account's job | read, `ConsultGenerationTransport.cs:603-610` |
| A rerun of a 31 job carries a baseline that names the source and holds no hashes, so nothing is compared. The response's `RerunOf` is `RerunBaseline?.SourceJobId`, and the lineage link is written from `origin.RerunOfJobId` | read, `ConsultGenerationTransport.cs:703-710`; `Jobs/ConsultGenerationState.cs:2916`; `Api/V31/V31JobStarter.cs:232, 419-420` |
| Versions up to 30 judged only a completed rerun, in shared code, and said `no-reproducible-stages` with a count when nothing was reproducible | read, `ConsultGenerationState.cs:1260-1391` |
| A terminal job is sealed lazily, on the first read of its record | read, `Api/V31/RecordSealer.cs:120-128` |
| The sealed header is built at the seal by `ToRecordHeader()` and holds `status`, `completedAtUtc`, `error` and `tokens` | read, `RecordSealer.cs:141`; `ConsultGenerationState.cs:2676-2700` |
| The job response is built by the entity's `ToResponse()`, which holds no rows | read, `ConsultGenerationState.cs:2916-2917` |
| Rows are one table entity each, up to 1 MiB, listed whole for a job; a job may have 10,000 instances; 31's budget is "the history stays under 10 MB" | read, `Api/V31/RecordRowStore.cs:96-101, 164`; `V31/Run/RunLimits.cs:33`; `package-format-v31/index.md:257` |
| An agent row's `inputHash` is the hash of the text sent, and its `runNeutralHash` the hash of the run-neutral prompt | read, `V31/Templates/AgentTurn.cs:262-264`; contract § 7.1 |
| A `rendered` row's `inputHash` is the hash of its own output text, and its `runNeutralHash` the hash of the neutral output text | read, `V31/Templates/RenderTurn.cs:50-51` |
| A computed or check row's `inputHash` covers its rule and the hashes of its reads; its `runNeutralHash` is the same without the run-dependent reads | read, `V31/Run/PlanRunner.cs:757-758`; contract § 7.10 |
| 33 of the 36 agent rows in 31's goldens hold `inputHash: null`; every flow row holds `null` | counted by the reviewer |
| One golden holds 6 `Skipped` rows; a loop that stops writes not-run rows for the items beyond | counted; read, `V31/Run/PlanRunner.Loops.cs:677-680` |
| An agent row has `profileReads` | read, `AgentTurn.cs:265` |
| `versionsRan` holds the catalogue's release references and the .NET and library versions, and no engine build | read, `V31/Run/VersionsRan.cs:35-50`; `Api/V31/EngineToolchain.cs:33-57` |
| On the header, only `effectiveInputHashVersion` and `schemaVersion` are written; the node and deliverable definition numbers are each row's `hashVersion` | read by the reviewer |
| For a text input filled from a document, `effectiveInputHash` 8 covers the extracted text; for a file input it covers `{ media_type, size, sha256 }` | read, `plan-05`, line 58; `plan-06`, line 65; `plan-07`, line 91; `plan-04`, line 78 |
| An extraction row has no member for the file's hash; it is `fileSha256` on the input's entry | read, `plan-07`'s member table |
| The node hash definition for a 32 job is 8, and "changes in place while 32 is on dev" | read, R203; `plan-03-line-endings.md`, D1 |
| The Web's `DescribeVerdict` answers nothing for `matches`, `differs` or `cannot_compare` | read, `Web/Services/Provenance/RerunComparison.cs:43-52` |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md`, the whole `docs/customizable-workflow/package-format-v31/` folder.
- **The freeze:** nothing under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes. `V31FrozenTests` holds it.
- **One account never learns anything of another account's job.** The source's owner is tested before its state, its seal, its package or its rows are looked at, and before any lineage link is written. The answer for another account's job is byte-equal to the answer for an id that does not exist.
- **Nothing of the source enters the orchestration's history,** and the comparison reads only what the source record keeps for life: hashes, statuses and kept values. It reads no text blob, so the seven-day sweep changes nothing it needs.
- **The comparison adds no information.** A row's outcome can be derived from two hashes already kept for life; a leaf has an outcome only where its value or hash is already on the row (R682).
- **Shared code changes only where this plan names it, each for a job of spec version 32 alone:**
  - `Models/ConsultGenerationRequest.cs`: `RerunOfJobId`, optional;
  - `Jobs/ConsultGenerationJobStarter.cs`: passes it to the V32 starter, refuses it for a package below 32, and builds for a 32 start the same empty `ConsultRerunBaseline` the Rerun door builds, so the response's `RerunOf` and the lineage link are as the door's;
  - `Jobs/ConsultGenerationState.cs`: the entity gains `RerunVerdict32` (the verdict, the number counted and the number of counted rows the rerun lacks), stamped at the seal; the 32 arm of `ToRecordHeader` writes `rerunOfJobId` and `rerun`; `ToResponse()` carries the verdict and the number counted for a 32 job; the activity-name constant beside line 3189;
  - the shared `ConsultRerunBaseline`'s hashes and the 30 verdict code are not used for a 32 job and are not changed.
  - **The guard:** `SharedRecordTests.A31Header_IsByteEqualToTodays` passes at every task; `DurablePayloadReplayTests` passes with the new optional request member.
- **Explicit over default.** Every member this plan adds is always written; `null` only on a job that is not a rerun, or where a member cannot apply.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.
- **Contracts are pushed and not pinned until the switch.** Static tables and constants tied to a pinned file change only in the switch task.
- **The hand-edit folders** hold source files; this plan changes no source member and edits none (R579).
- **Fictional inputs only.** New sentences are drafts until slice 6's review. No AI attribution.

## What is built

### What makes a job a rerun

Only a start that names one earlier job of the same account (P26). Two doors name one:

| Door | Inputs | Built |
|---|---|---|
| `POST ConsultGenerationJobs/{jobId}/Rerun` | the source's held inputs, replayed; a file copied (R415); refused when the inputs or a file are gone (R410) | exists; its 32 path is `plan-07`'s |
| the start request's `rerunOfJobId` (R159, R677) | given again by the caller | here, at the Api only; no screen |

**The checks on a named source, in this order.** Each refusal is a sentence; nothing starts.

1. The source's entity is read. A job that does not exist, and a job of another account, both answer **404 with the same bytes**. Nothing else is read before this.
2. The source is **terminal** (not "sealed": a terminal job is sealed lazily). If it is not, the start is refused.
3. The source's storage version is 13. **A source of storage 12 or below is refused** (R687).
4. The package named by the start is at spec version 32. A `rerunOfJobId` on a start below 32 is refused.

The header then writes `rerunOfJobId`, the earlier job's id, or `null` on a job that is not a rerun (R159, R212). A replayed input keeps the origin R212 and R415 give it; no origin `rerun` exists.

### The job-level reason

Worked out once at the start, from the two headers, and carried on the job's start input as one word or `null`.

| Order | Test | Reason when it fails |
|---|---|---|
| 1 | the two jobs' package name and version are the same, **and so are their `resolveHash` and `lockHash`** | `package_version` |
| 2 | the two headers' `versionsRan` are equal, and so are `effectiveInputHashVersion` and `schemaVersion` (R679) | `engine_version` |
| 3 | the two headers' `effectiveInputHash` are the same | `input_hash` |

- **R679's real effect (R690).** `versionsRan` holds the catalogue's release references and the .NET and library versions, and no engine build. So any release of the agents or formats catalogue, or a runtime patch, makes every later rerun `cannot_compare` for `engine_version`, also for a package that pins its own agent. A new engine build with the same references counts as the same engine version.
- **A row's own `hashVersion` is compared row by row,** since the node and deliverable definition numbers are not on the header: two rows whose `hashVersion` differ are `cannot_compare` with `engine_version`.
- **Extraction rows are compared before test 3 is applied (R691).** Where tests 1 and 2 pass, each extraction row gets its own outcome from its own rule below. Test 3 then applies to every other row. Where test 1 or 2 fails, every row, extraction rows included, gets that reason.
- Where a job-level reason stands, every row it covers is `cannot_compare` with it, and nothing else of that row is compared.

### A row's outcome

Written with the row, so the seal covers it (R156). Rows are matched by key. Each line says what the precondition hash covers and what is compared.

| Row | Precondition: both rows hold it, and it is equal | Covers | Else | Compared on |
|---|---|---|---|---|
| an extraction row | the two input entries' `fileSha256`; the rows' `converter`, `parser`, `method`, and the service with its version | the file's bytes and what read them | `input_hash` where the file's hash differs; `service_version` where anything else does | `textHash` |
| an agent row | `runNeutralHash` where both hold one, else `inputHash` | the text sent, with run facts left as markers where there are any | `profile` where the two rows' `profileReads` differ; else `reads` | `outputHash`; each leaf's entry |
| a `rendered` row | `inputHash` as R685 defines it at 32 | the template's body and the hash of each value it read; a run fact by its path only | `profile`; else `reads` | `runNeutralHash` where both hold one (the text with run facts left as markers), else `outputHash` |
| a `computed` or check row | `inputHash` | the rule and the hash of every value it read, run facts included | `profile`; else `reads` | `outputHash`; each leaf's entry |
| a `detect` or `retrieve` row | every `arguments[].hash`, and the service or detector with its version | what was sent | `service_version` where the version differs; else `reads` | `outputHash`; each leaf's entry |
| a flow node's or a `call`'s row | every row it returns has the outcome `matches` | the values it gathers | `reads` | `outputHash` where both hold one; else `status`, and for a loop `count`, `stopped` and `reason` |

- **A `null` precondition on either side is `cannot_compare` with `reads`.** An agent row whose prompt was never hashed is never compared on its output.
- **A run-dependent `computed` or check row** is compared only when its run facts were equal too: its `inputHash` covers them, and it has no run-neutral output. On another day it is `cannot_compare` with `reads`. This is narrower than part 08 § 10.3's wording; it is (R696).
- **A row that did not run (R684, which amends R680).** Where neither row is `completed`: equal `status`, `skipReason` and `notNeededBy` give `matches`; a difference in any gives `cannot_compare` with `reads`. Where one is `completed` and the other is not: `cannot_compare` with `reads`. A node that was `not_needed` on one run and ran on the next is named this way (`plan-25`, line 349).
- **A row with no row of the same key in the source** is `cannot_compare` with `reads` (R680).
- **Sub-rows are not compared on their own.** A row's `macros`, `renders` and `units` are matched by id and number (`plan-28`, line 268) only to read `profileReads`; their text is covered by the row's precondition hash.
- **A row's or a leaf's outcome is `matches`, `differs` or `cannot_compare`,** with a `reason` beside `cannot_compare` and `null` beside the other two (R155, R232: six reasons, `package_version`, `engine_version`, `input_hash`, `service_version`, `profile`, `reads`).

### R685: what a `rendered` row's `inputHash` is at 32

At 31 it is the hash of the row's own output text, so "compare the outputs when the inputs match" compares the output with itself. At 32 it becomes a hash of what the node read:

> the hash of the RFC 8785 JSON of `{ "body": <the entry's `bodyHash`>, "reads": [ { "path": <path>, "hash": <hash of the read value, § 7.9> } … ] }`, the reads in ordinal order of their `path`, covering every value the composition read in a placement or in a condition. A read of a run-dependent value has its `path` and no `hash`.

- It is written like a computed value's (§ 7.10), with the run facts left out, so one hash serves as the precondition on any day.
- `runNeutralHash` and `outputHash` on a `rendered` row keep their meaning.
- **It changes no hash-definition number.** It is part of node hash definition 8, which is 32's own and changes in place while 32 is on dev (R203; `plan-03`, D1). `hash-definitions.md` gains the paragraph above under definition 8. It is (R695), so the owner sees it.
- It moves every `rendered` row's `inputHash` in every 32 golden.

### Leaves, and what is counted

- **On an object format the comparison is leaf by leaf:** a kept leaf by its value, a claimed leaf by its hash (`plan-22`'s `leaves`). A leaf that is neither kept nor claimed has an outcome of `null` (R682); the row's `outputHash` is still compared and written.
- **A single closed value** is compared by its `whole` (`plan-31`), and by `outputHash` otherwise.
- **Counted** is a row or a leaf whose `expect.reproducible` is `true` in `resolve.json`. One expected `false` gets its outcome and never counts (R158).
- **On an object format the row is never counted; only its leaves are** (R2, R158). So a text leaf expected `false` that differs does not move the verdict, although the row's `outputHash` differs.
- **Deliverable and delivery rows are not compared:** neither has an `expect`.
- **A node that expects `true` and carries the `not_repeatable` note** (R186, R608) is counted like any other; a `differs` on it is expected on the stand-in until the seed (Milestone 43).

### The verdict

Worked out at the seal, by one rule, from the new job's rows and the source's row keys:

1. `cannot_compare` if the rerun is not `completed` (R697);
2. else `differs` if a counted row or leaf differs;
3. else `cannot_compare` if a counted row or leaf could not be compared, **or if the source holds a counted row that the rerun lacks** (R686);
4. else `matches`. A rerun with nothing counted is `matches` (R681), and `counted` is then `0`.

It is stamped on the entity at the seal (R693), and so written:

```json
"rerunOfJobId": "<the earlier job's id>",
"rerun": { "verdict": "differs", "counted": 7, "missing": 0 }
```

- in the sealed record's header, `rerun: null` on a job that is not a rerun;
- in the Api's job response, in the member that carries 30's verdict today, with the number counted beside it.

The provenance contract gives the rule, so a holder of two downloaded records can check the verdict against the rows.

### On a row

```json
{ "rerun": { "outcome": "differs", "reason": null, "counted": false,
             "leaves": { "urgent": { "outcome": "matches", "reason": null, "counted": true },
                         "weeks_until_review": { "outcome": "differs", "reason": null, "counted": true },
                         "reason": null } } }
```

- `rerun` is on every node row, check row and extraction row: `null` on a job that is not a rerun.
- `rerun.leaves` is `null` for a format that is not an object; a leaf with no entry in the row's `leaves` is `null` there.
- The example is an object format: the row's own `counted` is `false`, and its leaves count.

### What the Web shows

Nothing new. `DescribeVerdict` answers nothing for the three 32 words, so History shows no line for a 32 rerun; the row's `rerun` member is drawn by no view. The Web's `RerunComparisonTests`, for versions up to 30, are unchanged. History's line is Milestone 41's (R25).

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The comparison is `RerunComparison`, a pure class in the format library over two rows as JSON, the entry's `expect`, and for an extraction row the two input entries. | R156; `producers.md`, round 11 |
| D2 | A node, check or loop row's `rerun` is computed in the row-writing activity (`write-record-rows-v32`), by a point read of the source row of the same key, before the row is stored. An extraction row's is computed by the starter, which writes that row. No baseline is loaded into the orchestration. | finding 16 |
| D3 | The job-level reason is one word on the job's start input. | finding 15 |
| D4 | The verdict needs the source's row keys. The seal activity reads them by a keys-only query, never the rows, and counts the counted keys the rerun lacks. | R686 |
| D5 | The verdict is stamped on the entity at the seal and written in the header and the response (R693). A rerun's record is sealed when it turns terminal, not lazily, so the response has the verdict without a read of the record. | R693; finding 15 |
| D6 | A start through `rerunOfJobId` builds the same empty shared baseline the Rerun door builds, so `RerunOf` and the lineage link are the same for both doors. | finding 15 |
| D7 | Where the source's entity can be read and its record cannot (a fault), the start is refused with a sentence. | P26 |
| D8 | R685's hash is part of node hash definition 8. No number moves. | R203 |
| D9 | New sentences are drafts until slice 6's review. | K44 |

## Owner actions (not tasks)

1. Nothing to rule: the points the revision left are R695 to R697 and R700, below.
2. After the deploy on dev: start one fictional job, rerun it through the door, and read the two records. It is the first comparison on a real model; the stand-in is not expected to repeat.
3. After the switch: delete the dev 32 records written before it, and publish the dev packages again (as `plan-30`).

## Review Focus

1. **A comparison made across what was not the same** → `RerunComparisonTests.ADifferentPackage_ComparesNothing` (name, version, `resolveHash` and `lockHash`), `…EngineVersion…`, `…InputHash…`, and `ARowThatReadSomethingElse_IsCannotCompare_AndNeverDiffers` (Task 2).
2. **A rendered row that could never differ** → `ARenderedRow_WithTheSameReads_AndADifferentText_Differs`, and `…WithDifferentReads_IsCannotCompare` (Task 2).
3. **A faithful rerun that is not `matches`** → `RerunRunTests.AFaithfulRerun_WithACountedNodeBehindAGate_Matches`: a fixture with a skipped branch and a loop that stops early, rerun with the same stubs (Task 5).
4. **A `matches` that hides a difference** → `ACountedRowTheRerunLacks_MakesTheVerdictCannotCompare` (a loop of five items that now has three); `NothingCounted_IsMatches_WithCountedZero`; `ATextLeafExpectedFalse_ThatDiffers_DoesNotMoveTheVerdict` (Tasks 2 and 4).
5. **Another account's job named as the source** → `RerunStartTests.AnotherAccountsJob_AnswersTheSameBytesAsAMissingOne_AndNothingIsRead`: the two responses are compared byte for byte, and a substitute row store and package store record no call (Task 3).
6. **A document read differently that shows as nothing** → `ADocumentReadDifferently_ShowsOnItsExtractionRow` (the same file, another service version: `service_version` on that row, and `input_hash` on the rows after it) (Tasks 2 and 5).
7. **The source in the history** → `NothingOfTheSource_IsInAnActivityResultOrAnOrchestrationInput`, beyond the one word of D3 (Task 4).

---

### Task 1: The contract, pushed and not pinned

**Files:** `external/consultologist-provenance` (`m40-build`): `provenance-record.md` § 7 (`rerunOfJobId`; the header's `rerun`; a row's `rerun`; the job-level tests in their order; the row table; the rule of the verdict, written so a holder of two downloaded records can apply it; the six reasons); `hash-definitions.md` (under node hash definition 8, a `rendered` row's `inputHash`, R685).

- [ ] **Step 1:** Edit, check, push. No pin moves. Suite unchanged. Commit.

### Task 2: The comparison, written and not called

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/Run/RerunComparison.cs`; `tests/V32Run/RerunComparisonTests.cs`

**Interfaces:**
- Produces:
  ```csharp
  public static class RerunComparison
  {
      public static string? JobReason(JsonObject sourceHeader, JsonObject header);       // null, package_version, engine_version or input_hash, tested in that order
      public static JsonObject Row(JsonObject? sourceRow, JsonObject row, JsonNode? expect, string? jobReason);
      public static JsonObject Extraction(JsonObject? sourceRow, JsonObject row, JsonObject? sourceEntry, JsonObject entry, string? jobReason);
      public static JsonObject Verdict(IEnumerable<JsonObject> rows, IReadOnlySet<string> sourceKeys, Func<string, bool> counted, string status);
      // Verdict gives { verdict, counted, missing }
  }
  ```
  `Extraction` ignores a job reason of `input_hash` (R691). `Row` takes `expect` as `resolve.json` holds it for the entry: a boolean, or per-leaf.

- [ ] **Step 1:** Tests: *Review Focus* 1, 2, 4 and 6's first half; one for each row of the row table, each with a match, a difference and a failed precondition; `ANullPrecondition_OnEitherSide_IsCannotCompare_Reads`; `AnAgentRow_WithRunFacts_IsComparedOnItsNeutralPrompt`; `ARunDependentComputedRow_OnAnotherDay_IsCannotCompare_Reads`; `AChangedProfile_IsCannotCompare_Profile`, for an agent row and a rendered row; `ANewServiceVersion_IsCannotCompare_ServiceVersion`; `TwoRowsNotRunTheSameWay_Match`, `…WithADifferentSkipReason_CannotCompare`, `OneCompletedAndOneNot_CannotCompare` (R684); `ARowTheSourceLacks_IsCannotCompare_Reads`; `ARowsHashVersionDiffers_IsEngineVersion`; `AKeptLeaf_IsComparedByValue`; `AClaimedLeaf_IsComparedByItsHash`; `ALeafNeitherKeptNorClaimed_IsNull`; `AWhole_IsComparedByValue`; `OnAnObjectFormat_TheRowIsNotCounted`; `ALeafExpectedFalse_HasAnOutcome_AndIsNotCounted` (R158); `TheVerdict_IsDiffers_ThenCannotCompare_ThenMatches` (R157); `ARerunThatDidNotComplete_IsCannotCompare`; `AFlowRow_WhoseChildrenMatch_IsComparedOnItsOutput`, and `…WithNoOutput_OnItsStatusCountAndStop`.
- [ ] **Step 2:** Implement. Suite. Commit.

### Task 3: R685 and the doors, behind a parameter

**Files:**
- Modify: `src/Consultologist.PackageFormat/V32/Templates/RenderTurn.cs` and the composer where it gathers what a body read (`inputHash` by R685 when the parameter is on); `Models/ConsultGenerationRequest.cs`; `Jobs/ConsultGenerationJobStarter.cs`; `src/Consultologist.Api/V32/V32JobStarter.cs` (the four checks in their order; the job-level reason; D6, D7)
- Test: `tests/V32Templates/RenderedInputHashTests.cs`, `tests/V32Engine/RerunStartTests.cs`

**Interfaces:**
- Produces: `internal static class Rerun32 { public static bool On; }`, `false` until Task 5; `RenderTurn`'s `inputHash` by R685 when it is on; `V32JobStarter.CheckSource(string accountId, string sourceJobId) : SourceCheck` (not found, not terminal, storage too old, or the source's header).

- [ ] **Step 1:** Tests: *Review Focus* 5; `ARenderedRowsInputHash_CoversItsBodyAndItsReads`, `…LeavesOutARunFactsHash`, `…IsTheSame_ForTheSameReads_OnAnotherDay`, `…Covers_AReadInACondition`; `TheRerunDoor_NamesItsSource`; `AStartThatNamesAnEarlierJob_IsARerun`, with `RerunOf` and the lineage link as the door's; `ASourceThatIsNotTerminal_IsRefused`; `ASourceOfStorage12_IsRefused` (R687); `ASourceWhoseRecordCannotBeRead_IsRefused` (D7); `A31Package_WithRerunOfJobId_IsRefused`; `ADifferentPackageVersion_Starts_WithTheJobReason`; `TheOwner_IsTestedBeforeAnythingElseIsRead`.
- [ ] **Step 2:** Implement behind `Rerun32.On`. If the composer does not expose every value a body read, with a hash for each, that is a **block**: report what it exposes. `DurablePayloadReplayTests` and `SharedRecordTests.A31Header_IsByteEqualToTodays` pass. Suite. Commit.

### Task 4: The rows' outcomes and the verdict, behind the parameter

**Files:**
- Modify: `src/Consultologist.Api/V32/WriteRecordRowsV32Activity.cs` (for each row it is given, a point read of the source row of the same key, then `RerunComparison.Row`, then the write); `src/Consultologist.Api/V32/V32JobStarter.cs` (an extraction row's `rerun`); `src/Consultologist.Api/V32/SealRecordV32Activity.cs` and `RecordSealer.cs` (the source's keys by a keys-only query; `RerunComparison.Verdict`; the stamp; a rerun is sealed when it turns terminal); `src/Consultologist.Api/V32/RecordRowStore.cs` (`GetAsync(jobId, key)` and `KeysAsync(jobId)` if they do not exist); `Jobs/ConsultGenerationState.cs` (`RerunVerdict32`; the header's two members; `ToResponse()`)
- Test: `tests/V32Engine/RerunRowsTests.cs`, `RerunVerdictTests.cs`

- [ ] **Step 1:** Tests: *Review Focus* 4's second and 7; `ARowIsStored_WithItsOutcome`; `AJobThatIsNotARerun_HasRerunNull_OnEveryRow_AndInTheHeader`; `TheSeal_CoversEveryOutcome_AndTheVerdict`; `TheJobResponse_CarriesTheVerdictAndTheNumberCounted`; `ARerun_IsSealedWhenItTurnsTerminal`; `TheVerdict_OfAFailedRerun_IsCannotCompare`; `TenThousandRows_AddNothingToTheHistory` (the harness, a substitute row store that counts point reads).
- [ ] **Step 2:** Implement behind `Rerun32.On`. Suite. Commit.

### Task 5: The switch

**Files:** `Rerun32.On` set to `true`; the pin; `tests/V32Run/RerunRunTests.cs`; record goldens; documents.

**The conformance families that move:** the provenance contract's record examples; `compiled-documents` only if it holds a `rendered` row's `inputHash` (the builder says).

**Earlier plans' tests this task turns, each named:**
- every 32 row golden gains `rerun: null`, and every `rendered` row's `inputHash` moves (R685): `plan-17`'s, `plan-22`'s, `plan-25`'s, `plan-28`'s, `plan-30`'s and `plan-31`'s goldens;
- every 32 header golden gains `rerunOfJobId: null` and `rerun: null`: `plan-07`'s, `plan-08`'s, `plan-30`'s and `plan-31`'s;
- `plan-30`'s `ANodeRow_HasExactlyTheseMembers_InThisOrder` (one more member);
- `plan-07`'s extraction row goldens, and its `ARerun_WithTheSourcesFilesHeld_Starts_AndCopiesEachFile` (its record now holds outcomes);
- `plan-13`'s `SentBytesTests`, **if** `sent-before.json` holds a `rendered` row's `inputHash`: then those entries are replaced and listed; no prompt and no render's text may move, and a change in either is a **block**.

- [ ] **Step 1:** Failing tests: *Review Focus* 3 and 6; a fictional job and its rerun through the offline harness in a mode that composes prompts, with the same stubs: every counted row `matches` and the verdict is `matches`; the same with one stub changed: that row `differs`, each row that read it `cannot_compare` with `reads`, the verdict `differs`; `TheRecordOfARerun_HashesToItsRecordHash`.
- [ ] **Step 2:** Switch; regenerate; read the diff. **What moves:** `rerun` on every node, check and extraction row; `rerunOfJobId` and `rerun` on every header; every `rendered` row's `inputHash`; every `recordHash`. **What must not move:** any `outputHash`, `runNeutralHash`, `composedHash`, `formatHash`, `typeHash`, `resolveHash` or `lockHash`; an agent, computed or check row's `inputHash`; any prompt; any 31 golden; the Api's response for a job that is not a rerun, beyond the two new members. Anything else is a **block**.
- [ ] **Step 3:** Documents: `package-format-v32/index.md`, `engine-v32.md` (the two doors; what each reason means; R690's effect in plain words). Full suite; `.github/scripts/run-e2e.sh`. Open the pull request, with the count of rows compared and counted on the example run.

---

## Not in this plan, and carried

- **Area 16:** the `events` log; whether a rerun's verdict is an event.
- **Slice 6:** the sentence review, over the refusals of the four checks; the provenance contract's verdict rule joins the list of what reads the record (R60); node hash definition 8 is fixed at the production switch, R685's paragraph in it.
- **Milestone 41:** Create's screen for a rerun (R159); History's line for the comparison, and whether the model is open or closed weight beside an outcome (R25; K33).
- **Milestone 43:** the seed (R186). Until then a counted agent node carries the `not_repeatable` note, and a `differs` on it is expected on the stand-in.
- **A moved classifier or a re-keyed row** (`plan-26`, line 245; `plan-24`'s unwrap): two jobs across such a change differ in `resolveHash`, so they report `package_version` and no row is compared.

## Verification (end to end)

1. The suite and `.github/scripts/run-e2e.sh` are green after the switch.
2. `RerunComparisonTests`, `RerunStartTests`, `RerunRowsTests`, `RerunVerdictTests` and `RerunRunTests` pass; `V31FrozenTests`, `DurablePayloadReplayTests` and `SharedRecordTests.A31Header_IsByteEqualToTodays` pass.
3. On dev, after the owner's deploy: a fictional job's rerun holds an outcome on every row, a verdict in its header and in the job response, and the same verdict when the contract's rule is applied by hand to the downloaded record.

## Not verified while planning (the builder reports, and stops where noted)

- Everything on 32's shape.
- **Whether the composer exposes every value a body read, with a hash for each,** conditions included. R685 needs it; Task 3 blocks without it.
- Whether a flow node's row at 32 has an `outputHash` or an `expect`. If it has neither, it is never counted and its line in the table is only informative.
- Why only `macros.record.json`'s agent rows hold an `inputHash`, and which harness mode composes prompts. Task 5's run tests need that mode.
- Whether `RecordRowStore` has a point read and a keys-only query.
- Whether sealing a rerun when it turns terminal fits where the orchestrator ends; if the seal must stay lazy, the response's verdict is `null` until the first read of the record, and that is a **block** to report.
- Whether `sent-before.json` holds a `rendered` row's `inputHash`.
- Durable Functions' own payload limits; this plan puts nothing of the source in a payload.
- `producers.md` rounds 7 and 11 and `package-questions.md` P26 at source.
- Production records were not read.

## Points ruled after the revision (R695 to R700, 2026-12-26)

1. **R695.** R685's new `inputHash` of a `rendered` row is part of node hash definition 8, with no new number (R203).
2. **R696.** A run-dependent `computed` or check row is compared only when its run facts were equal; otherwise it is `cannot_compare` with `reads`. "Days since referral" on a later day never shows `differs`. Part 08 § 10.3 says so.
3. **R697.** A rerun that failed or was cancelled has the verdict `cannot_compare`.
4. **R700.** A rerun is sealed when it finishes, not on first read, so the job response has the verdict straight away. If the builder finds it cannot be done, it is a block.

## Revisions (2026-12-26, after the owner's rulings and the independent review)

| Finding or ruling | Handled |
|---|---|
| R677; finding 17 | `rerunOfJobId` at the Api; the owner tested first; a byte-equal 404; "terminal", not "sealed" |
| R678, R693; findings 15 and 41 | A row's `rerun`; the verdict stamped at the seal, in the header and the response; the false ground is gone |
| R679, R690; finding 38 | The job-level test and its real effect, stated |
| R680, R684; finding 7 | A row not run the same way on both sides matches; `skipReason` and `notNeededBy` compared |
| R681, R686; finding 34 | `matches` with `counted: 0`; a counted row the rerun lacks; the number counted in the response |
| R682; finding 5 | Per-leaf outcomes; on an object format only leaves count |
| R685; finding 6 | A `rendered` row's `inputHash`; no number moves (R695) |
| R687; finding 35 | A source of storage 12 or below is refused |
| R691; findings 8 and 39 | Extraction rows first, with the two input entries; `profile` on an agent row |
| Finding 12 | The claim about an old-names source is removed |
| Finding 13 | A `null` precondition is `cannot_compare` |
| Finding 14 | One line for each kind on what each hash covers |
| Finding 15 | One load removed: point reads in the row-writing activity; the job reason on the start input; the shared baseline built for both doors; a failed rerun (R697); what the Web shows |
| Finding 16 | No baseline in the history; a test with 10,000 rows |
| Finding 18 | Sub-rows by id and number; packages by their two hashes; `not_needed` named |
| Finding 19 | The comparison reads no text blob; the sweep is unchanged |
| Finding 23 | Every shared-code change listed, with the guard tests |
