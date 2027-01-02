# specVersion 32 the rerun comparison Implementation Plan (Milestone 40, area 15c: the third pull request of area 15)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 15 in one plan. The owner ruled its fourteen open points (R669 to R682), and R669 cut the area into three pull requests; this is the third. An independent reviewer, who did not write the draft, then read it against the rulings, part 08, the earlier plans and the code. It found that three of the draft's comparison rules could not give the outcomes they promised. Its findings are applied here, and the points that needed the owner are ruled (R683 to R694). The points the revision raised are ruled (R695 to R697, R700). A second independent reader, who wrote no plan and saw no earlier review, read the three plans of area 15 on 2026-12-27 and found this one not buildable as written: the engine's version is not known at the start, and the verdict's stamp could break the record's rebuild. Its findings are applied, and the owner ruled the area's points (R852 to R854), and then the three points that revision left (R878). A third independent reader read the three plans as revised on 2026-12-27 and found this one sound with corrections and not safe on one point: a rerun's seal could hold the seven-day sweep. Its findings are applied, with the owner's rulings R904 to R906. The section *Revisions* lists what changed.

## Context

Area 15 is three pull requests (R669). This plan is built on `plan-30-record-names.md` and `plan-31-kept-values.md`.

**What this plan holds:** the rerun comparison (#1596; `producers.md`, rounds 7 and 11; `package-questions.md`, P26): `rerunOfJobId` on the start request and in the record's header, an outcome on each row and each leaf, and the job's verdict. **No rewriter step.**

**Not this plan's:** Create's screen for a rerun, and History's line for the comparison (Milestone 41; R25, R159); the `events` log (area 16); the seed (Milestone 43, R186).

The build is run by factoryctl into `m40-build`, as area `15c` on branch `m40-area-15c` (R1012: the third plan of an area takes the area's id with a `c`). The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a 32 job started as a rerun says, row by row and leaf by leaf, whether it matched the job it reran, says why where it cannot tell, and carries one verdict that is true to those rows.

**Architecture:** the comparison is one pure class in the format library over two rows as JSON. A row's outcome is computed where the row is written to storage, in the row-writing activity, by a point read of the source job's row of the same key; nothing of the source enters the orchestration's history beyond its id and one word. The job-level reason needs the versions that ran, which only the run knows, so one activity works it out after the header's second call and gives the orchestration one word. The verdict is worked out at the seal, put in the header before the record is assembled, and stamped on the job's entity in the same operation as the record's hash; so it is in the sealed record's header and in the Api's job response (R693), and a rebuilt record hashes as the sealed one. Everything sits behind one parameter, off until the switch (R331, R332).

**Tech Stack:** .NET 10, xUnit, NSubstitute. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/08-record-and-patient-data.md` §§ 3, 5, 10 and 13; `04-nodes-and-producers.md` § 8; `design-rulings.md`, R155 to R159, R186, R203, R212, R232, R331, R332, R410, R415, R606 to R608, R622, R677 to R682, R684 to R687, R690, R691, R693, R695 to R697, R700, R852 to R854, R878, R904 to R906; the provenance contract's `hash-definitions.md` §§ 7.1, 7.9, 7.10; `plan-07-extraction-rows.md`, `plan-22-leaves.md`, `plan-25-derived-gates.md`, `plan-26-generated-classifier.md`, `plan-28-numbered-placements.md`, `plan-30-record-names.md`, `plan-31-kept-values.md`. Also `design-rulings.md`, R924 and R930 (ruled after the third read's revisions), and R957 and R958 (after the fourth read); R1012 and R1029 (the fifth read).

## Counted and read for this plan

On 31's six record goldens and on 31's and shared code. Nothing of 32 exists.

| Fact | Basis |
|---|---|
| The rerun door is `POST ConsultGenerationJobs/{jobId}/Rerun`. It replays the source's held inputs under the record's exact package version, and refuses a job that is not completed or whose held inputs were dropped | read, `Jobs/ConsultGenerationTransport.cs:562-655, 718-727` |
| The door answers 404 for another account's job | read, `ConsultGenerationTransport.cs:603-610` |
| A rerun of a 31 job carries a baseline that names the source and holds no hashes, so nothing is compared. The response's `RerunOf` is `RerunBaseline?.SourceJobId`, and the lineage link is written from `origin.RerunOfJobId` | read, `ConsultGenerationTransport.cs:703-710`; `Jobs/ConsultGenerationState.cs:2916`; `Api/V31/V31JobStarter.cs:232, 419-420` |
| Versions up to 30 judged only a completed rerun, in shared code, and said `no-reproducible-stages` with a count when nothing was reproducible | read, `ConsultGenerationState.cs:1260-1391` |
| **A job that ran is sealed at the end of its orchestration, on every path,** best-effort and with no retry. Only a failed seal, and a job that never reached that point, is sealed later: by the first read of its record or by the sweep | read, `Api/V31/ConsultGenerationOrchestratorV31.cs:233-234, 304-305`; `SealRecordV31Activity.cs:13-17`; `RecordSealer.cs:120-128`. The first revision said "sealed lazily"; the second reader corrected it |
| **The new job's `versionsRan` is written by the orchestration,** in the header's second call, from the worker that runs it ("assembly versions can differ between workers"). The starter does not hold it | read, `ConsultGenerationOrchestratorV31.cs:143-154` |
| **The sealer assembles the document from `job.ToRecordHeader()`, writes it, and then stamps the hash;** the stamp, `RecordV31Seal`, is write-once, and a second seal changes nothing. A rebuild assembles from `ToRecordHeader()` again and must hash to `recordHash` | read, `RecordSealer.cs:88-104, 131-160`; `Jobs/ConsultGenerationState.cs:60-90` |
| The seal's operation and its payload, `RecordV31Seal` and `ConsultGenerationV31Seal`, are shared code that a 32 job uses under 31's names (`plan-01`, D4). `IRecordJobs.StampAsync` is in the copied sealer, so 32 has its own | read, `ConsultGenerationState.cs:67, 1987`; `RecordSealer.cs:56, 192-194` |
| The row-writing activity's input holds the job, the account, the rows and their settled text, and nothing of a source | read, `Api/V31/WriteRecordRowsV31Activity.cs:14-19` |
| The sealed header is built at the seal by `ToRecordHeader()` and holds `status`, `completedAtUtc`, `error` and `tokens` | read, `RecordSealer.cs:141`; `ConsultGenerationState.cs:2676-2700` |
| The job response is built by the entity's `ToResponse()`, which holds no rows | read, `ConsultGenerationState.cs:2916-2917` |
| Rows are one table entity each, up to 1 MiB, listed whole for a job; a job may have 10,000 instances; 31's budget is "the history stays under 10 MB" | read, `Api/V31/RecordRowStore.cs:96-101, 164`; `V31/Run/RunLimits.cs:33`; `package-format-v31/index.md:257` |
| An agent row's `inputHash` is the hash of the text sent, and its `runNeutralHash` the hash of the run-neutral prompt | read, `V31/Templates/AgentTurn.cs:262-264`; contract § 7.1 |
| A `rendered` row's `inputHash` is the hash of its own output text, and its `runNeutralHash` the hash of the neutral output text | read, `V31/Templates/RenderTurn.cs:50-51` |
| A computed or check row's `inputHash` covers its rule and the hashes of its reads; its `runNeutralHash` is the same without the run-dependent reads | read, `V31/Run/PlanRunner.cs:757-758`; contract § 7.10 |
| 33 of the 36 agent rows in 31's goldens hold `inputHash: null`; every flow row holds `null` | counted by the reviewer |
| One golden holds 6 `Skipped` rows; a loop that stops writes not-run rows for the items beyond | counted; read, `V31/Run/PlanRunner.Loops.cs:677-680` |
| An agent row has `profileReads` | read, `AgentTurn.cs:265` |
| `versionsRan` holds the package format release and the dialect the build vendors, the libraries, the evaluator, the operations, the built-ins, the culture, the .NET and Unicode versions and the three catalogue references, and no engine build | read, `V31/Run/VersionsRan.cs:37-51`; `Api/V31/EngineToolchain.cs:33-57` |
| **The seven-day sweep seals first, and a failed seal fails that purge with the text kept, for the next pass.** 31's seal reads the job's own rows and nothing else | read, `Jobs/TextRetentionSweep.cs:99-104`; `Api/V31/RecordSealer.cs:69, 88-104` |
| 31's sealer holds a job reader, a row store and a blob store, and no package store. It runs from three places: the seal activity, the record route and the sweep | read, `RecordSealer.cs:69, 201-207` |
| The plan is loaded by package name, version, `resolveHash` and `lockHash`, through the compiled package store; all four are in the record's header | read, `ConsultGenerationOrchestratorV31.cs:122-124`; `LoadPlanV31Activity.cs:27-33`; `ConsultGenerationState.cs:2682-2683` |
| A row's key begins with its entry's key, up to the first `:` or `#` | read, `V31/Harness/ExpectedDifferences.cs:671`, a file the scaffold does not copy |
| **A run spot is of two kinds.** A `marker` spot (a run fact, or a run-dependent `computed` value or `for`) is shown as a marker in the run-neutral text. A `text` spot (a run-dependent `rendered` node's own text) puts that node's run-neutral text there. A run-dependent value whose producer is an agent is no run spot: its text stands in the output and in the run-neutral text | read, `V31/Templates/SourceTemplates.RunSpots.cs:6-12`; `V31/TemplateReads.cs:31-40` |
| `origin.RerunOfJobId` "makes the starter stamp a rerun origin on every effective input", and `plan-07`'s rerun path (its D11 to D14) is keyed on it | read, `Jobs/ConsultGenerationJobStarter.cs:35-38`; `plan-07-extraction-rows.md`, D11 to D14 |
| The job response's `RerunVerdict` is a string, in the response record | read, `Models/ConsultGenerationRequest.cs:430-432` |
| The Rerun door takes a completed source only | read, `Jobs/ConsultGenerationTransport.cs:718-720` |
| 31's orchestrator guards a call its older histories do not hold by a member of its start input | read, `ConsultGenerationOrchestratorV31.cs:264-269` |
| On the header, only `effectiveInputHashVersion` and `schemaVersion` are written; the node and deliverable definition numbers are each row's `hashVersion` | read by the reviewer |
| For a text input filled from a document, `effectiveInputHash` 8 covers the extracted text; for a file input it covers `{ media_type, size, sha256 }` | read, `plan-05`, `plan-06` and `plan-04`, each in *What is built, and what is not*, the row on `effectiveInputHash` 8; `plan-07`, *An extraction row, member by member*, `textHash` |
| An extraction row has no member for the file's hash; it is `fileSha256` on the input's entry. On an input of several elements it is on each element and not on the entry: the entry then holds `elements`, one object for each element in order, each `{ origin, fileSha256 }`, as at 31. An image element also holds `uploadedSha256` beside it (R1029) | read, `plan-07`, *The input's entry*, the rows `fileSha256` and `elements`, and its test `AListInputsEntry_HoldsEachElementsOriginAndFileHash`; `plan-12-images.md`, *What is built, and what is not*, the rows on `uploadedSha256` |
| The row store has a point read, `IRecordRowStore.ReadAsync(jobId, key, ct)`, and no keys-only query of its own; the table under it has one, `IRecordTable.ListRowKeysAsync(partitionKey, ct)`, which selects `RowKey` alone and answers an empty list where the table is not there | read, `Api/V31/RecordRowStore.cs`, the two interfaces and `AzureRecordTable`; the scaffold copies the file |
| The node hash definition for a 32 job is 8, and "changes in place while 32 is on dev" | read, R203; `plan-03-line-endings.md`, D1 |
| The Web's `DescribeVerdict` answers nothing for `matches`, `differs` or `cannot_compare` | read, `Web/Services/Provenance/RerunComparison.cs:43-52` |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md`, the whole `docs/customizable-workflow/package-format-v31/` folder.
- **The freeze:** nothing under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes. `V31FrozenTests` holds it.
- **One account never learns anything of another account's job.** The source's owner is tested before its state, its seal, its package or its rows are looked at, and before any lineage link is written. The answer for another account's job is byte-equal to the answer for an id that does not exist.
- **Nothing of the source enters the orchestration's history** beyond its id and one word, the job-level reason, and the comparison reads only what the source record keeps for life: hashes, statuses and kept values. It reads no text blob, so the seven-day sweep changes nothing it needs.
- **The comparison adds no information.** A row's outcome can be derived from two hashes already kept for life; a leaf has an outcome only where its value or hash is already on the row (R682).
- **Shared code changes only where this plan names it, each for a job of spec version 32 alone:**
  - `Models/ConsultGenerationRequest.cs`: `RerunOfJobId` on the request, optional; and on the response record `ConsultGenerationJobResponse`, two optional members appended last, `RerunCounted : int?` and `RerunMissing : int?`, beside the existing string `RerunVerdict`;
  - `Jobs/ConsultGenerationJobStarter.cs`: passes it to the V32 starter, refuses it for a package below 32, and builds for a 32 start the same empty `ConsultRerunBaseline` the Rerun door builds, so the response's `RerunOf` and the lineage link are as the door's; the record `ConsultGenerationJobOrigin` (`:34-46`) gains one optional member, `RerunInputsGiven`, `false` by default and server-side only, which the shared starter sets for a start that named a source in its request (D6);
  - `Jobs/ConsultGenerationState.cs`: the entity's state gains `RerunVerdict32` (the verdict, the number counted and the number of counted rows the rerun lacks). The shared seal payload `ConsultGenerationV31Seal` gains one optional member, `Rerun`, `null` from every 31 caller; the shared operation `RecordV31Seal` writes it **in the same operation as `recordHash`**, under the same write-once rule, and never on its own. The 32 arm of `ToRecordHeader` writes `rerunOfJobId` and `rerun`, and has an overload that takes the verdict, for the one assemble that comes before the stamp. `ToResponse()` carries the verdict in `RerunVerdict` and fills `RerunCounted` and `RerunMissing` for a 32 job. One activity-name constant, `compare-rerun-start-v32`, beside 31's at lines 3201 and 3207;
  - the shared `ConsultRerunBaseline`'s hashes and the 30 verdict code are not used for a 32 job and are not changed.
  - **The guard:** `SharedRecordTests.A31Header_IsByteEqualToTodays` passes at every task; `DurablePayloadReplayTests` passes with the new optional request member.
- **This plan adds no log line that holds a hash** (R683, R854): the new activity and the new seal code log a job's id, counts and a verdict's word, and no hash of a value. `plan-31`'s `V32LogLinesTests` runs one scenario and does not see this plan's code, so Task 4 has its own test.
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

1. **Before the source is looked at:** the package named by the start is at spec version 32. A `rerunOfJobId` on a start below 32 is refused by the shared starter, which never reaches the V32 starter for such a package. So for a start on a 31 package that names another account's job, the answer is this refusal and not the 404. Nothing of the source has been read at that point, so the answer is the same for any id, and nothing is learned.
2. The source's entity is read. A job that does not exist, and a job of another account, both answer **404 with the same bytes**. Nothing else of the source is read before this.
3. The source is **terminal** (not "sealed": a seal is best-effort and may come later). If it is not, the start is refused.
4. The source's storage version is 13. **A source of storage 12 or below is refused** (R687).

**The two doors differ on the source's state, and it is ruled (R924).** The Rerun door takes a completed source only, since it replays held inputs (`ConsultGenerationTransport.cs:718-720`). A start that names a source gives its inputs again, so check 3 takes any terminal source: a failed or cancelled source has rows, and a row the source lacks is `cannot_compare`.

**How the V32 starter tells the two doors apart.** Both set `origin.RerunOfJobId`, which the lineage link needs. `plan-07`'s rerun path (its D11 to D14: copy the source's files, take a file input's value from the source's held inputs) is for the Rerun door alone. So the shared starter sets `origin.RerunInputsGiven` for a start that named a source in its request, and the V32 starter takes `plan-07`'s path only where `RerunOfJobId` is set and `RerunInputsGiven` is `false`. A named start uses the inputs it was given, copies no file and reads none of the source's held inputs.

**While the parameter is off** (`Rerun32.On`, D10; from Task 3 to Task 5), a start request's `rerunOfJobId` is not read by the shared starter, for a package of any spec version: the job starts as one that names no source, none of the four checks is made and nothing is refused for the member. The Rerun door is as it was.

The header then writes `rerunOfJobId`, the earlier job's id, or `null` on a job that is not a rerun (R159, R212). A replayed input keeps the origin R212 and R415 give it; no origin `rerun` exists.

### The job-level reason

Worked out once, from the two headers, **in the run and not at the start.** Test 2 needs the new job's `versionsRan`, which the orchestration writes in the header's second call; the starter does not hold it. So right after that call the orchestration calls one activity, `compare-rerun-start-v32`, which reads the two headers and returns one word or `null`. The orchestration holds that word and passes it to the row-writing activity. The starter makes the four checks above and works out nothing else.

**A read made only for the comparison that fails, fails the job (R957).** Two pieces read the source for the comparison before the seal: this activity (the source's header) and the row-writing activity (a point read of the source's row for each row, and a load of the compiled plan). Where such a read **throws**, the activity fails as any row write does at 31 ("a text or a row that cannot be written fails the activity, and the job with it", `Api/V31/WriteRecordRowsV31Activity.cs:31-39`; no Durable retry policy), and the job ends failed with that activity's sentence. No fallback outcome is written: a row is inserted if absent and a row that differs from the stored one is a conflict, so a `cannot_compare` written after a failed read would conflict with the row a second execution wrote after a good read. **`compare-rerun-start-v32` never answers `null` for a read that failed:** `null` means "no job-level reason", and would let rows be compared across what may not be the same. A source row that is simply **absent** is not a failed read: it is `cannot_compare` with `reads`, as the row table says. The seal is the one place that does not fail for the comparison (R904, below), since a failed seal would hold the text.

| Order | Test | Reason when it fails |
|---|---|---|
| 1 | the two jobs' package name and version are the same, **and so are their `resolveHash` and `lockHash`** | `package_version` |
| 2 | the two headers' `versionsRan` are equal, and so are `effectiveInputHashVersion` and `schemaVersion` (R679) | `engine_version` |
| 3 | the two headers' `effectiveInputHash` are the same | `input_hash` |

- **R679's real effect (R690).** `versionsRan` holds the package format release the build vendors and its dialect, the evaluator, the operations, the built-ins, the libraries, the culture, the .NET and Unicode versions and the three catalogue references, and no engine build. So any release of the package format, of the agents or formats catalogue, a library update or a runtime patch makes every later rerun `cannot_compare` for `engine_version`, also for a package that pins its own agent. On dev that is every pin move. A new engine build with the same references counts as the same engine version.
- **A row's own `hashVersion` is compared row by row,** since the node and deliverable definition numbers are not on the header: two rows whose `hashVersion` differ are `cannot_compare` with `engine_version`.
- **Extraction rows are compared before test 3 is applied (R691).** Where tests 1 and 2 pass, each extraction row gets its own outcome from its own rule below. Test 3 then applies to every other row. Where test 1 or 2 fails, every row, extraction rows included, gets that reason.
- Where a job-level reason stands, every row it covers is `cannot_compare` with it, and nothing else of that row is compared.
- **A rerun's extraction rows are written by that same activity,** since their outcome needs test 2. `plan-07` has the starter write the extraction rows before the orchestration is scheduled (its D5); for a job that names a source, the starter builds them, puts them on the orchestration's start input, and does not write them. They are the new job's own facts (names, numbers and hashes), with nothing of the source. The activity gives each its `rerun` and writes it, once, with the store every row uses. A job that is not a rerun is as `plan-07` has it, with `rerun: null`. A rerun that ends before the activity ran has no extraction rows; it did not complete, so its verdict is `cannot_compare` (R697). This is ruled (R878): the extraction rows of a rerun are written by the run, and R691 stays as it is.
- **The header of a job that is still running.** The activity reads the new job's header while the job is `Running`. `plan-30`'s `RecordWords.Status` knows every entity status for that reason (its D8); a map that threw on `Running` would fail every rerun here.
- **An orchestration started before the switch does not gain the call.** A door rerun started before this plan's switch names a source already (the shared baseline), and its replay after the deploy would meet an activity its history does not hold. So the orchestrator calls `compare-rerun-start-v32` only where its start input's new member `CompareRerun` is `true`, and the V32 starter sets it only with `Rerun32.On`; it is `false` in every input written before the switch. 31 guards its link-only send the same way (`ConsultGenerationOrchestratorV31.cs:264-269`). Dev only, since 32 is a preview.

### A row's outcome

Written with the row, so the seal covers it (R156). Rows are matched by key. Each line says what the precondition hash covers and what is compared.

| Row | Precondition: both rows hold it, and it is equal | Covers | Else | Compared on |
|---|---|---|---|---|
| an extraction row (never counted, R906) | the file's hash on the two input entries (`fileSha256`; for an element's row, that element's, below); the rows' `converter`, `parser`, `method`, and the service with its version | the file's bytes and what read them | `input_hash` where the file's hash differs; `service_version` where anything else does | `textHash` |
| an agent row | `inputHash` (R852) | the text sent, as it was sent, the run's facts in it | `profile` where the two rows' `profileReads` differ; else `reads` | `outputHash`; each leaf's entry |
| a `rendered` row | `inputHash` as R685 defines it at 32 (R905) | the template's body and the hash of each value it read; a marker spot by its path only, a text spot by the read node's run-neutral text | `profile`; else `reads` | `runNeutralHash` where both hold one (the text with run facts left as markers), else `outputHash` |
| a `computed` or check row | `inputHash` | the rule and the hash of every value it read, run facts included | `profile`; else `reads` | `outputHash`; each leaf's entry |
| a `detect` or `retrieve` row | every `arguments[].hash`, and the service or detector with its version | what was sent | `service_version` where the version the row records differs; else `reads` | `outputHash`; each leaf's entry |
| a flow node's or a `call`'s row | every row it returns has the outcome `matches` | the values it gathers | `reads` | `outputHash` where both hold one; else `status`, and for a loop `count`, `stopped` and `reason` |

- **A `null` precondition on either side is `cannot_compare` with `reads`.** An agent row whose prompt was never hashed is never compared on its output.
- **An agent row's output is compared only when the sent text was the same (R852).** Its `runNeutralHash` is a hash of the prompt with run facts left as markers, and an agent row has no run-neutral output. Were it the precondition, a prompt that places today's date would pass on another day, the two outputs would be compared, and a counted node could show `differs` with no fault. So on another day such a row is `cannot_compare` with `reads`, as a run-dependent computed row is (R696) and as part 08 § 10.3 says ("the same sent text"). `runNeutralHash` is not read on an agent row.
- **A run-dependent `computed` or check row** is compared only when its run facts were equal too: its `inputHash` covers them, and it has no run-neutral output. On another day it is `cannot_compare` with `reads` (R696; part 08 § 10.3 says so).
- **A row that did not run (R684, which amends R680).** Where neither row is `completed`: equal `status`, `skipReason` and `notNeededBy` give `matches`; a difference in any gives `cannot_compare` with `reads`. Where one is `completed` and the other is not: `cannot_compare` with `reads`. A node that was `not_needed` on one run and ran on the next is named this way (`plan-25`, *Not in this plan, and carried*, "Area 15").
- **A row with no row of the same key in the source** is `cannot_compare` with `reads` (R680).
- **`service_version` on a `detect` or `retrieve` row.** R155 defines the reason for an extraction; it is used here in the same sense. A change of the catalogue's pinned version is caught first by test 1 or 2, so this arm is reached only where the version a row records for its service differs under the same pins (a detector's reported model version, `plan-16`). If 32's `detect` and `retrieve` rows hold no such member, the arm cannot be reached; the builder then drops it and says so in the pull request.
- **An element's extraction row** (`extraction.<id>:<n>`) is compared on that element's file hash, not on the input's. `plan-07`'s entry table states where it is: an input of several elements has `elements` on its entry, one object for each element in order, each `{ origin, fileSha256 }`, and no `fileSha256` on the entry itself. So `Extraction` reads the element's number from the row's key and takes the `fileSha256` of that element of `elements`, the elements numbered as `plan-07`'s `ExtractionRows.KeyOf` numbers them; where the entry has no `elements` (an input of one element), it takes the entry's own `fileSha256`. A hash it cannot find on either side is a `null` precondition: `cannot_compare` with `reads`. **`uploadedSha256` is not read:** `plan-12` writes it beside an image element's `fileSha256` (R1029), and the comparison is on the stored file's hash, the one `effectiveInputHash` covers.
- **Sub-rows are not compared on their own.** A row's `macros`, `renders` and `units` are matched by id and number (`plan-28`, *Not in this plan, and carried*, "Area 15") only to read `profileReads`; their text is covered by the row's precondition hash.
- **A row's or a leaf's outcome is `matches`, `differs` or `cannot_compare`,** with a `reason` beside `cannot_compare` and `null` beside the other two (R155, R232: six reasons, `package_version`, `engine_version`, `input_hash`, `service_version`, `profile`, `reads`).

### R685: what a `rendered` row's `inputHash` is at 32

At 31 it is the hash of the row's own output text, so "compare the outputs when the inputs match" compares the output with itself. At 32 it becomes a hash of what the node read:

> the hash of the RFC 8785 JSON of `{ "body": <the entry's `bodyHash`>, "reads": [ { "path": <path>, "hash": <hash of the read value, § 7.9> } … ] }`, the reads in ordinal order of their `path`, covering every value the composition read in a placement or in a condition. **The hash is left out only for a `marker` run spot (R905):** a run fact, or a run-dependent `computed` value or `for`, which the run-neutral text shows as a marker. For a `text` run spot, a run-dependent `rendered` node's own text, the hash is of the read node's **run-neutral** text. Every other read is hashed as it is, a run-dependent value whose producer is an agent included.

- It is written like a computed value's (§ 7.10), with what the run-neutral text leaves out left out here too, so one hash serves as the precondition on any day, and it passes only where the run-neutral texts could be equal. **Why not "every run-dependent read":** a run-dependent value made by an agent, and a `text` spot, both stand in the run-neutral text. Were their hashes left out, the precondition would pass on another day, the texts would differ, and a counted `rendered` row would show `differs` with no fault, which R852 and R696 were ruled to stop. With the hash in, such a row is `cannot_compare` with `reads`.
- **Read from 31's composer;** 32's does not exist. If the V32 composer no longer tells a `marker` spot from a `text` spot, that is a **block**.
- `runNeutralHash` and `outputHash` on a `rendered` row keep their meaning.
- **It changes no hash-definition number.** It is part of node hash definition 8, which is 32's own and changes in place while 32 is on dev (R203; `plan-03`, D1). `hash-definitions.md` gains the paragraph above under definition 8. It is (R695), so the owner sees it.
- It moves every `rendered` row's `inputHash` in every 32 golden.

### Leaves, and what is counted

- **On an object format the comparison is leaf by leaf:** a kept leaf by its value, a claimed leaf by its hash (`plan-22`'s `leaves`). A leaf that is neither kept nor claimed has an outcome of `null` (R682); the row's `outputHash` is still compared and written.
- **A single closed value** is compared by its `whole` (`plan-31`), and by `outputHash` otherwise.
- **Counted** is a row or a leaf whose `expect.reproducible` is `true` in `resolve.json`. One expected `false` gets its outcome and never counts (R158).
- **On an object format the row is never counted; only its leaves are** (R2, R158). So a text leaf expected `false` that differs does not move the verdict, although the row's `outputHash` differs.
- **A row is "counted for the verdict" when it is counted itself or any of its leaves is.** The verdict's rule 3 uses this for a row the rerun lacks: a missing object-format row whose leaves count is a counted row that is missing, though the row itself never counts.
- **An extraction row gets its outcome and is never counted (R906).** It has no entry in `resolve.json`; its own `reproducible: true` is a member of the row and is not an `expect`. Its `rerun.counted` is always `false`, and it is never a "counted row the rerun lacks". So a door rerun of a text input that was filled from a document, which has no extraction row (`plan-07`, D12), can still be `matches`.
- **Deliverable and delivery rows are not compared:** neither has an `expect`.
- **A node that expects `true` and carries the `not_repeatable` note** (R186, R608) is counted like any other; a `differs` on it is expected on the stand-in until the seed (Milestone 43).

### The verdict

Worked out at the seal, by one rule, from the new job's rows and the source's row keys:

1. `cannot_compare` if the rerun is not `completed` (R697);
2. else `differs` if a counted row or leaf differs;
3. else `cannot_compare` if a counted row or leaf could not be compared, **or if the source holds a counted row that the rerun lacks** (R686);
4. else `matches`. A rerun with nothing counted is `matches` (R681), and `counted` is then `0`.

It is in the header before the record is assembled, and stamped on the entity with the record's hash (R693), and so written:

```json
"rerunOfJobId": "<the earlier job's id>",
"rerun": { "verdict": "differs", "counted": 7, "missing": 0 }
```

- in the sealed record's header, `rerun: null` on a job that is not a rerun;
- in the Api's job response: the word in `RerunVerdict`, the string member that carries 30's verdict today, and the two numbers in `RerunCounted` and `RerunMissing`, new and optional. All three are `null` on a job that is not a rerun and on a 32 rerun that is not sealed yet. `RerunDivergence` is not used for a 32 job.

`counted` is summed from the `rerun.counted` each of the rerun's own rows and leaves already holds. `missing` is the number of counted rows of the source that the rerun lacks; it is `null`, and only then, where the seal could not work it out because a read threw (below). For a source with no rows it is `0` (R958).

The provenance contract gives the rule, so a holder of two downloaded records can check the verdict against the rows.

**How the seal holds it, in this order.** 31's sealer assembles from `ToRecordHeader()`, writes the document, then stamps the hash. A verdict stamped by a second signal would give a header that differs from the sealed bytes, and the rebuild of a deleted document would answer 500 for the life of the record. So for a 32 job that is a rerun:

1. The sealer reads the rerun's rows and the source's keys, loads the compiled plan to know which of the source's keys are counted, and works out the verdict.
2. It assembles the document from `ToRecordHeader(verdict)`, the overload, so the bytes hold `rerun`.
3. It writes the document. **If one is there already** (another sealer was first), it reads that document and takes the verdict from its header, never its own.
4. It stamps `recordHash`, the bytes and the verdict in **one** entity operation, `RecordV31Seal` with `ConsultGenerationV31Seal.Rerun`. The operation is write-once for all three.
5. From then `ToRecordHeader()` reads the stamped verdict, so a rebuild gives the sealed bytes.

A job that is not a rerun passes `Rerun: null` and its header writes `rerun: null`.

**The seal never fails for the comparison (R904).** The seven-day sweep seals first, and a seal that fails keeps the job's text for the next pass (`TextRetentionSweep.cs:99-104`). 31's seal reads only the job's own rows; a rerun's seal now also reads the source's keys and the compiled plan. Were a failure of either read to fail the seal, a rerun's patient text could be held past seven days with no alert. So:

- Where the source's keys cannot be read (**the query throws**), or the compiled plan cannot be loaded, the sealer does **not** throw. It seals with `{ "verdict": "cannot_compare", "counted": <as summed from the rerun's own rows>, "missing": null }`, and logs the job's id and which read failed, with no hash.
- **A source with no rows is an answer, not a failed read (R958).** R924 lets a start name any finished source, and a job cancelled before it ran, or one that failed at its start, has no row. The keys query then returns an empty list: `missing` is `0`, nothing is logged as failed, and the verdict's four rules apply as they stand (a rerun with nothing counted is `matches`, R681). Only a thrown error is "cannot be read".
- That verdict is then the record's, by steps 3 to 5: it is in the sealed bytes and is never worked out again.
- Nothing else of the seal changes: a fault in the rerun's own rows fails the seal as at 31.
- `ASealThatCannotReadTheSource_StillSeals_AndTheSweepDropsTheText` and `ASealThatCannotLoadThePlan_StillSeals_WithCannotCompare` hold it (Task 4).

**Where the pieces get the compiled plan.** Two pieces need each entry's `expect`, and neither holds a plan at 31:

- **The row-writing activity.** Its input gains, for a rerun, `RerunOfJobId`, `JobReason` and the four values the plan is loaded by: `PackageName`, `PackageVersion`, `ResolveHash` and `LockHash`. All four are the new job's own and are in the orchestration's start input already. It loads the plan through V32's compiled package store, the one `load-plan-v32` uses, once for each call. For a job that is not a rerun the six members are `null` and no plan is read.
- **The sealer.** V32's `RecordSealer` gains one dependency, `IRerunPlans`, with `Task<Func<string, bool>?> CountedAsync(JsonObject header, CancellationToken ct)`: it reads the package's name, version, `resolveHash` and `lockHash` from the job's own header, loads the plan through the same store, and returns the function `Verdict` takes, or `null` where the plan cannot be loaded (R904). `RecordSealers` is given it, so the three places a seal runs from (the activity, the record route, the sweep) need no change of their own. It is asked only for a job that names a source.
- **From a row's key to its entry:** `RerunComparison.EntryKeyOf(string rowKey)`, the key up to its first `:` or `#` (as 31's harness reads it, `ExpectedDifferences.cs:671`, which the scaffold does not copy). A key with no entry in the plan, an extraction row's among them, is not counted.

**When the response has the verdict (R700, its ground corrected).** A job that ran is sealed at the end of its orchestration already, so a rerun that ran has its verdict in the job response when it turns terminal, with no change to when the seal runs. The seal is best-effort and is not retried. **If it fails, the response's `RerunVerdict`, `RerunCounted` and `RerunMissing` are `null`** until the record is next read or the sweep seals it; either then stamps the verdict. So a `null` verdict on a terminal job that names a source means "not sealed yet", and the response's `recordHash` is `null` beside it. Nothing writes a verdict without a seal. The seal of a rerun is not retried (R878).

### On a row

```json
{ "rerun": { "outcome": "differs", "reason": null, "counted": false,
             "leaves": { "urgent": { "outcome": "matches", "reason": null, "counted": true },
                         "weeks_until_review": { "outcome": "differs", "reason": null, "counted": true },
                         "reason": null } } }
```

- `rerun` is on every node row, check row and extraction row: `null` on a job that is not a rerun. **It is each row's last member, and the writer of the row writes it:** `RecordRows.Node` and `Check` for a node and a check row, `plan-07`'s `ExtractionRows.Build` for an extraction row, each with `null`. For a rerun the activity that stores the row replaces the `null` before the write.
- `rerun.leaves` is `null` for a format that is not an object; a leaf with no entry in the row's `leaves` is `null` there.
- The example is an object format: the row's own `counted` is `false`, and its leaves count.

### What the Web shows

Nothing new. `DescribeVerdict` answers nothing for the three 32 words, so History shows no line for a 32 rerun; the row's `rerun` member is drawn by no view. The Web's `RerunComparisonTests`, for versions up to 30, are unchanged. History's line is Milestone 41's (R25).

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The comparison is `RerunComparison`, a pure class in the format library over two rows as JSON, the entry's `expect`, and for an extraction row the two input entries. | R156; `producers.md`, round 11 |
| D2 | A node, check or loop row's `rerun` is computed in the row-writing activity (`write-record-rows-v32`), by a point read of the source row of the same key, before the row is stored. Its input gains the source job's id, the job-level reason, one word, and the four values the plan is loaded by; it reads each entry's `expect` from the job's compiled plan, loaded through V32's compiled package store, and finds a row's entry by `RerunComparison.EntryKeyOf`. For a flow node's or a `call`'s row it reads the outcomes of the rows it returns from the same round, or by point reads of the job's own rows; a flow row handed over before a row it returns is a **block**. A rerun's extraction rows get theirs in `compare-rerun-start-v32`, which writes them. No baseline is loaded into the orchestration. **A point read or a plan load that throws fails the activity and the job, as any row write does; no outcome is written in its place (R957).** | finding 16; the second read, findings 1 and 5; R957 |
| D3 | The job-level reason is one word, returned by `compare-rerun-start-v32` after the header's second call and held by the orchestration. It is not worked out at the start: the versions that ran are not known there. A read of the source's header that throws fails the activity and the job; `null` is never its answer for a failed read (R957). | the second read, finding 1; R957 |
| D4 | The verdict needs the source's row keys. The sealer reads them by a keys-only query, `IRecordRowStore.KeysAsync` (Task 4), never the rows, and counts the counted keys the rerun lacks, with `IRerunPlans` saying which keys are counted. Where either cannot be read (a thrown error), it seals with `cannot_compare` and `missing: null`, and never fails for it. An empty list of keys is an answer: `missing` is `0` (R958). | R686, R904, R958; `missing: null` by R930 |
| D5 | The verdict is in the header before the assemble and stamped with `recordHash` in one operation (R693). A second sealer takes it from the document already there. A rerun that ran is sealed at its end, as every job that ran is; where that seal fails, the response's verdict is `null` until the next seal. | R693, R700; the second read, findings 2 and 3 |
| D6 | A start through `rerunOfJobId` builds the same empty shared baseline the Rerun door builds, so `RerunOf` and the lineage link are the same for both doors. It also sets `origin.RerunInputsGiven`, so the V32 starter does not take `plan-07`'s replay path for it. | finding 15; the third read, finding 5 |
| D7 | **Withdrawn (the fourth read, finding 4).** It spoke of a start refused "where the source's entity can be read and its record cannot". No step of the start reads the source's record: the four checks read the source's entity and nothing else, and *Review Focus* 5 asserts that no row store and no package store is called. It was left from the draft that loaded a baseline at the start. A fault in reading the entity is the shared starter's own failure, as for any start. | the fourth read |
| D8 | R685's hash is part of node hash definition 8. No number moves. | R203 |
| D9 | New sentences are drafts until slice 6's review. | K44 |
| D10 | The parameter is passed, not set: each piece takes `bool rerun` (the composer's R685 hash, the starter's doors, the two activities, the sealer), and one V32 constant, `Rerun32.On`, `false` until Task 5, is read in one place for each. The constant is in the format library, `src/Consultologist.PackageFormat/V32/Run/Rerun32.cs`: the composer reads it there, and the Api reads it through the library's `InternalsVisibleTo` for `Consultologist.Api`. With `false`, the starter does not read a request's `rerunOfJobId` (*What makes a job a rerun*). No test sets it; a test passes the parameter. A static that tests flip would be seen by other classes running at the same time. | the second read, finding 9; the fifth read, finding 3 |
| D11 | The new activity is called only where the start input's `CompareRerun` is `true`, which the V32 starter sets only after the switch. | the third read, finding 14 |

## Owner actions (not tasks)

1. Nothing of this plan waits for a ruling. The first revision's points are R695 to R697 and R700; the second read's are R852 and R878; the third read's are R904 to R906; the fourth read's are R957 and R958.
2. After the deploy on dev: start one fictional job, rerun it through the door, and read the two records. It is the first comparison on a real model; the stand-in is not expected to repeat.
3. After the switch: delete the dev 32 records written before it, and publish the dev packages again (as `plan-30`).
4. **Before the build, and so first in time:** approve the plan once it is on `main`: `sudo factoryctl add area m40 15c`, then `sudo factoryctl add plan m40 15c <this file's path>`. The id is `15c` (R1012); `add plan` on `15` or `15b` would replace that plan's pin. Create its issue (`M40 build, area 15c: the rerun comparison`, label `m40-area`).

## Review Focus

1. **A comparison made across what was not the same** → `RerunComparisonTests.ADifferentPackage_ComparesNothing` (name, version, `resolveHash` and `lockHash`), `…EngineVersion…`, `…InputHash…`, and `ARowThatReadSomethingElse_IsCannotCompare_AndNeverDiffers` (Task 2).
2. **A rendered row that could never differ** → `ARenderedRow_WithTheSameReads_AndADifferentText_Differs`, and `…WithDifferentReads_IsCannotCompare` (Task 2).
3. **A faithful rerun that is not `matches`** → `RerunRunTests.AFaithfulRerun_WithACountedNodeBehindAGate_Matches`: a fixture with a skipped branch, a loop that stops early, and a text input filled from a document (so the door's rerun has no extraction row, R906), rerun with the same stubs (Task 5).
4. **A `matches` that hides a difference** → `ACountedRowTheRerunLacks_MakesTheVerdictCannotCompare` (a loop of five items that now has three, on a format that is one value; *Review Focus* 10 is the same on an object format); `NothingCounted_IsMatches_WithCountedZero`; `ATextLeafExpectedFalse_ThatDiffers_DoesNotMoveTheVerdict` (Tasks 2 and 4).
5. **Another account's job named as the source** → `RerunStartTests.AnotherAccountsJob_AnswersTheSameBytesAsAMissingOne_AndNothingIsRead`: the two responses are compared byte for byte, and a substitute row store and package store record no call (Task 3).
6. **A document read differently that shows as nothing** → `ADocumentReadDifferently_ShowsOnItsExtractionRow` (the same file, another service version: `service_version` on that row, and `input_hash` on the rows after it) (Tasks 2 and 5).
7. **The source in the history** → `NothingOfTheSource_IsInAnActivityResultOrAnOrchestrationInput`, beyond the source's id and the one word of D3 (Task 4).
8. **A rerun's record that can never be rebuilt** → `ARerunsSealedDocument_Deleted_IsRebuiltToItsRecordHash`: seal a rerun, delete its document, read the record; the rebuild hashes to `recordHash` and its header holds the verdict. `ASecondSealer_TakesTheVerdictFromTheDocumentAlreadyThere` (Task 4).
9. **A prompt with today's date compared on another day** → `AnAgentRow_WhosePromptPlacedTheDate_OnAnotherDay_IsCannotCompare_Reads`, and it never shows `differs` (R852; Task 2).
10. **A missing row with counted leaves that counts as nothing** → `AMissingObjectFormatRow_WithACountedLeaf_MakesTheVerdictCannotCompare` (Tasks 2 and 4).
11. **A rerun's text held past seven days because the comparison could not be made** → `ASealThatCannotReadTheSource_StillSeals_AndTheSweepDropsTheText`: the source's key query throws at every call; the rerun is sealed with `cannot_compare` and `missing: null`, and a sweep pass then drops its text (R904; Task 4).
12. **A rendered row that shows `differs` with no fault** → `ARenderedRow_ThatReadsARunDependentAgentValue_OnAnotherDay_IsCannotCompare_Reads`, and the same for a `text` spot whose read node's run-neutral text differs; neither ever shows `differs` (R905; Tasks 2 and 3).
13. **A named start that takes the source's files** → `AStartThatNamesAnEarlierJob_UsesTheInputsItWasGiven_AndCopiesNoFile` (Task 3).

---

### Task 1: The contract, pushed and not pinned

**Files:** `external/consultologist-provenance` (`m40-build`): `provenance-record.md` § 7 (`rerunOfJobId`; the header's `rerun`; a row's `rerun`; the job-level tests in their order; the row table; the rule of the verdict, written so a holder of two downloaded records can apply it, with `missing: null` for a seal that could not read the source or the plan (R904), and an extraction row never counted (R906); the six reasons); `hash-definitions.md` (under node hash definition 8, a `rendered` row's `inputHash`, R685 as R905 words it: the hash left out for a marker spot only).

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
      public static JsonObject Row(JsonObject? sourceRow, JsonObject row, JsonNode? expect, string? jobReason, IReadOnlyList<string>? returned = null);
      // `returned`: for a flow node's or a `call`'s row, the outcome of each row it returns; null for every other row
      public static JsonObject Extraction(JsonObject? sourceRow, JsonObject row, JsonObject? sourceEntry, JsonObject entry, string? jobReason);
      public static bool CountedForTheVerdict(JsonNode? expect);                           // true when the row, or any of its leaves, is counted
      public static string EntryKeyOf(string rowKey);                                      // the key up to its first ':' or '#'
      public static JsonObject Verdict(IEnumerable<JsonObject> rows, IReadOnlySet<string>? sourceKeys, Func<string, bool>? counted, string status);
      // Verdict gives { verdict, counted, missing }; `counted` answers CountedForTheVerdict for a key of the source, from the plan's entry.
      // With `sourceKeys` null (the query threw), or `counted` null (R904): { verdict: cannot_compare, counted: as summed from `rows`, missing: null }
      // With `sourceKeys` empty (a source with no rows, R958): the four rules as they stand, with missing 0
      // `status` is the record header's word, as `plan-30`'s D8 writes it (`completed`, lower case); rule 1 tests that word
  }
  ```
  `Extraction` ignores a job reason of `input_hash` (R691), and always writes `counted: false` (R906). `Row` takes `expect` as `resolve.json` holds it for the entry: a boolean, or per-leaf.

- [ ] **Step 1:** Tests: *Review Focus* 1, 2, 4 and 6's first half; one for each row of the row table, each with a match, a difference and a failed precondition; `ANullPrecondition_OnEitherSide_IsCannotCompare_Reads`; *Review Focus* 9 and 10's first half; `AnAgentRow_IsNeverComparedOnItsRunNeutralHash`; `ARunDependentComputedRow_OnAnotherDay_IsCannotCompare_Reads`; `AChangedProfile_IsCannotCompare_Profile`, for an agent row and a rendered row; `ANewServiceVersion_IsCannotCompare_ServiceVersion`; `TwoRowsNotRunTheSameWay_Match`, `…WithADifferentSkipReason_CannotCompare`, `OneCompletedAndOneNot_CannotCompare` (R684); `ARowTheSourceLacks_IsCannotCompare_Reads`; `ARowsHashVersionDiffers_IsEngineVersion`; `AKeptLeaf_IsComparedByValue`; `AClaimedLeaf_IsComparedByItsHash`; `ALeafNeitherKeptNorClaimed_IsNull`; `AWhole_IsComparedByValue`; `OnAnObjectFormat_TheRowIsNotCounted`; `ALeafExpectedFalse_HasAnOutcome_AndIsNotCounted` (R158); `TheVerdict_IsDiffers_ThenCannotCompare_ThenMatches` (R157); `ARerunThatDidNotComplete_IsCannotCompare`; `AFlowRow_WhoseChildrenMatch_IsComparedOnItsOutput`, `…WithNoOutput_OnItsStatusCountAndStop`, and `AFlowRow_WithAChildThatDiffers_IsCannotCompare_Reads` (the `returned` list); `AnExtractionRow_HasAnOutcome_AndIsNeverCounted`, and `AMissingExtractionRow_DoesNotMoveTheVerdict` (R906); `AnElementsExtractionRow_IsComparedOnThatElementsFileHash_FromElements` (two entries with `elements`: the row of the element whose `fileSha256` differs is `input_hash`, the other element's row is compared on `textHash`; an entry with no `elements` is read at its own `fileSha256`; a differing `uploadedSha256` changes nothing); `TheVerdict_WithNoSourceKeys_OrNoPlan_IsCannotCompare_WithMissingNull` (R904); `EntryKeyOf_StopsAtTheFirstColonOrHash`; *Review Focus* 12's first half, as two rows whose R685 hashes differ.
- [ ] **Step 2:** Implement. Suite. Commit.

### Task 3: R685 and the doors, behind a parameter

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/Run/Rerun32.cs`
- Modify: `src/Consultologist.PackageFormat/V32/Templates/RenderTurn.cs` and the composer where it gathers what a body read (`inputHash` by R685 when the parameter is on); `Models/ConsultGenerationRequest.cs`; `Jobs/ConsultGenerationJobStarter.cs`; `src/Consultologist.Api/V32/V32JobStarter.cs` (the checks in their order; D6; `plan-07`'s replay path only where `RerunInputsGiven` is `false`; for a job that names a source, the extraction rows built and handed on the start input, not written, and `CompareRerun` set with `Rerun32.On`, D11)
- Test: `tests/V32Templates/RenderedInputHashTests.cs`, `tests/V32Engine/RerunStartTests.cs`

**Interfaces:**
- Produces: `internal static class Rerun32 { public const bool On = false; }`, in `src/Consultologist.PackageFormat/V32/Run/Rerun32.cs`, set to `true` in Task 5 and set by no test (D10); `RenderTurn`'s `inputHash` by R685 when its `rerun` parameter is `true`; `V32JobStarter.CheckSourceAsync(string accountId, string sourceJobId, CancellationToken ct) : Task<SourceCheck>` (not found, not terminal, storage too old, or accepted; it reads the source's entity, so it is not synchronous, and it returns nothing of the source: the job-level reason is `compare-rerun-start-v32`'s, D3).

- [ ] **Step 1:** Tests: *Review Focus* 5; `ARenderedRowsInputHash_CoversItsBodyAndItsReads`, `…LeavesOutAMarkerSpotsHash`, `…HashesATextSpotsRunNeutralText`, `…HashesARunDependentAgentValue` (R905), `…IsTheSame_ForTheSameReads_OnAnotherDay`, `…Covers_AReadInACondition`; *Review Focus* 13; `TheRerunDoor_StillCopiesTheSourcesFiles` (`plan-07`'s path, unchanged for the door); `A31PackageNamingAnotherAccountsJob_IsRefusedForItsVersion_AndNothingOfTheSourceIsRead`; `TheRerunDoor_NamesItsSource`; `AStartThatNamesAnEarlierJob_IsARerun`, with `RerunOf` and the lineage link as the door's; `ASourceThatIsNotTerminal_IsRefused`; `ASourceOfStorage12_IsRefused` (R687); `A31Package_WithRerunOfJobId_IsRefused`; `ADifferentPackageVersion_Starts` (the reason is Task 4's); `ARerunsExtractionRows_AreOnTheStartInput_AndNotWritten`, and `AJobThatIsNotARerun_WritesThemAsBefore`; `TheOwner_IsTestedBeforeAnythingElseIsRead`; `WithTheParameterOff_ARequestsRerunOfJobId_IsNotRead` (a 32 start and a 31 start that each name a source, the parameter `false`: each starts as a job that names no source, nothing is refused and no entity of the source is read).
- [ ] **Step 2:** Implement behind the parameter (D10). If the composer does not expose every value a body read, with a hash for each, that is a **block**: report what it exposes. `DurablePayloadReplayTests` and `SharedRecordTests.A31Header_IsByteEqualToTodays` pass. Suite. Commit.

### Task 4: The rows' outcomes and the verdict, behind the parameter

**Files:**
- Create: `src/Consultologist.Api/V32/CompareRerunStartV32Activity.cs` (reads the two headers; `RerunComparison.JobReason`; gives each extraction row on its input its `rerun` and writes it; returns the one word)
- Modify: `src/Consultologist.Api/V32/ConsultGenerationOrchestratorV32.cs` (for a job that names a source: the new activity right after the header's second call; the word and the source's id passed to every row-writing call); `src/Consultologist.Api/V32/WriteRecordRowsV32Activity.cs` (its input gains `RerunOfJobId`, `JobReason`, `PackageName`, `PackageVersion`, `ResolveHash` and `LockHash`, each `null` on a job that is not a rerun; for each row it is given, a point read of the source row of the same key, the entry's `expect` from the compiled plan it loads through V32's compiled package store, the `returned` outcomes for a flow or `call` row, then `RerunComparison.Row`, then the write); the orchestration's start input (`CompareRerun`, D11); `src/Consultologist.Api/V32/SealRecordV32Activity.cs` and `RecordSealer.cs` (the five steps of *How the seal holds it*, and R904's rule; V32's `IRecordJobs.StampAsync` gains the verdict; the sealer's new dependency `IRerunPlans`, given by `RecordSealers`); `src/Consultologist.Api/V32/RerunPlans.cs` (new: `IRerunPlans` and its one implementation over the compiled package store); `src/Consultologist.Api/ApiServices.cs` (its registration); `Models/ConsultGenerationRequest.cs` (the response's two members); `src/Consultologist.Api/V32/RecordRowStore.cs` (`IRecordRowStore.KeysAsync(string jobId, CancellationToken ct) : Task<IReadOnlySet<string>>`, new: a keys-only query over the table's existing `ListRowKeysAsync`, empty for a job with no rows; the point read is the existing `ReadAsync(jobId, key, ct)`, and no second one is added); `Jobs/ConsultGenerationState.cs` (`RerunVerdict32`; `ConsultGenerationV31Seal.Rerun`; `RecordV31Seal` writes it with the hash; `ToRecordHeader`'s overload and its two members; `ToResponse()`; the activity's name)
- Test: `tests/V32Engine/RerunRowsTests.cs`, `RerunVerdictTests.cs`

- [ ] **Step 1:** Tests: *Review Focus* 4's second, 7, 8 and 10's second half; `ASourceRowReadThatThrows_FailsTheRowWrite_AndTheJob_AndWritesNoOutcome` and `AStartComparisonThatCannotReadTheSourcesHeader_Fails_AndNeverAnswersNull` (R957); `ASourceWithNoRows_IsAnAnswer_MissingIsZero_AndNothingIsLoggedAsFailed`, for a source cancelled before it ran (R958); `TheJobReason_IsWorkedOutAfterTheHeadersSecondCall` (a source whose `versionsRan` differs gives `engine_version` on every row, extraction rows included); `ADifferentPackageVersion_GivesPackageVersion`; `ARerunsExtractionRows_AreWrittenOnce_WithTheirOutcome`; `ARowIsStored_WithItsOutcome`; `AJobThatIsNotARerun_HasRerunNull_OnEveryRow_AndInTheHeader`; `TheSeal_CoversEveryOutcome_AndTheVerdict`; `TheVerdict_IsStampedWithTheRecordHash_InOneOperation` (the entity never holds one without the other); `A31Seal_CarriesNoVerdict_AndItsPayloadIsAsToday`; `TheJobResponse_CarriesTheVerdictAndTheNumberCounted` (`RerunVerdict`, `RerunCounted` and `RerunMissing`, and all three `null` on a job that is not a rerun); *Review Focus* 11, and `ASealThatCannotLoadThePlan_StillSeals_WithCannotCompare`; `TheSealOfAJobThatIsNotARerun_ReadsNoPlanAndNoSource`; `AnOrchestrationStartedBeforeTheSwitch_DoesNotCallTheNewActivity` (D11); `ARerunThatRan_IsSealedAtItsEnd` (a guard: it is expected green before this task, since every job that ran is sealed at its end); `AFailedSeal_LeavesTheResponsesVerdictNull_AndTheNextReadStampsIt`; `TheVerdict_OfAFailedRerun_IsCannotCompare`; `NoLineThisPlansCodeWrites_HoldsAHashOfAValue` (a capturing logger over the new activity and the seal of a rerun); `TenThousandRows_AddNothingToTheHistory` (the harness, a substitute row store that counts point reads).
- [ ] **Step 2:** Implement behind the parameter (D10). `DurablePayloadReplayTests` passes with the seal payload's new optional member and the row-writing input's six. **`ConsultGenerationJobResponse` gains `RerunCounted` and `RerunMissing` in this task, for every spec version:** the worker writes every member of a record, nulls included (`AGENTS.md`, the casing trap), so from this task a 31 job's and a 30 job's response holds two more members, both `null`. That is the one change this plan makes to a job below 32. The builder lists every test that pins a job response's bytes and turns each here, not at the switch. Suite. Commit.

### Task 5: The switch

**Files:** `Rerun32.On` set to `true`, the one edit that turns every piece on; the pin; `tests/V32Run/RerunRunTests.cs`; record goldens; documents.

**The conformance families that move:** the provenance contract's record examples; `compiled-documents` only if it holds a `rendered` row's `inputHash` (the builder says).

**Earlier plans' tests this task turns, each named:**
- every 32 row golden gains `rerun: null`, and every `rendered` row's `inputHash` moves (R685): `plan-17`'s, `plan-22`'s, `plan-25`'s, `plan-28`'s, `plan-30`'s and `plan-31`'s goldens;
- every 32 header golden gains `rerunOfJobId: null` and `rerun: null`: `plan-07`'s, `plan-08`'s, `plan-30`'s and `plan-31`'s;
- `plan-30`'s `ANodeRow_HasExactlyTheseMembers_InThisOrder` (one more member);
- `plan-07`'s extraction row goldens, and its `ARerun_WithTheSourcesFilesHeld_Starts_AndCopiesEachFile` (its record now holds outcomes);
- `plan-07`'s `ADocumentInputWithExtract_IsReadAgain_AndHasANewRow`: it is a starter test, and after the switch a rerun's extraction rows are written by the run and not by the starter, so it asserts the row on the start input and, through the activity, in the store;
- `plan-07`'s `Build_WritesExactlyTheMembersOfTheTable`, which holds an extraction row's members as a set with none extra: `rerun` is one more, written last;
- `plan-13`'s `SentBytesTests`, **if** `sent-before.json` holds a `rendered` row's `inputHash`: then those entries are replaced and listed; no prompt and no render's text may move, and a change in either is a **block**.

- [ ] **Step 1:** Failing tests: *Review Focus* 3 and 6; a fictional job and its rerun through the offline harness in a mode that composes prompts, with the same stubs: every counted row `matches` and the verdict is `matches`; the same with one stub changed: that row `differs`, each row that read it `cannot_compare` with `reads`, the verdict `differs`; `TheRecordOfARerun_HashesToItsRecordHash`.
- [ ] **Step 2:** Switch; regenerate; read the diff. **What moves:** `rerun` on every node, check and extraction row; `rerunOfJobId` and `rerun` on every header; every `rendered` row's `inputHash`; every `recordHash`. **What must not move:** any `outputHash`, `runNeutralHash`, `composedHash`, `formatHash`, `typeHash`, `resolveHash` or `lockHash`; an agent, computed or check row's `inputHash`; any prompt; any 31 golden; the Api's response for a job that is not a rerun, beyond the two new members, `RerunCounted` and `RerunMissing`, both `null`. Anything else is a **block**.
- [ ] **Step 3:** Documents: `package-format-v32/index.md`, `engine-v32.md` (the two doors; what each reason means; R690's effect in plain words). Full suite; `.github/scripts/run-e2e.sh`. Open the pull request, with the count of rows compared and counted on the example run.

---

## Not in this plan, and carried

- **Area 16:** the `events` log; whether a rerun's verdict is an event.
- **Slice 6:** the sentence review, over the refusals of the four checks; the provenance contract's verdict rule joins the list of what reads the record (R60); node hash definition 8 is fixed at the production switch, R685's paragraph in it.
- **Milestone 41:** Create's screen for a rerun (R159); History's line for the comparison, and whether the model is open or closed weight beside an outcome (R25; K33).
- **Milestone 43:** the seed (R186). Until then a counted agent node carries the `not_repeatable` note, and a `differs` on it is expected on the stand-in.
- **A moved classifier or a re-keyed row** (`plan-26`, *Not in this plan, and carried*, "Area 15"; `plan-24`'s unwrap): two jobs across such a change differ in `resolveHash`, so they report `package_version` and no row is compared.

## Verification (end to end)

1. The suite and `.github/scripts/run-e2e.sh` are green after the switch.
2. `RerunComparisonTests`, `RerunStartTests`, `RerunRowsTests`, `RerunVerdictTests` and `RerunRunTests` pass; `V31FrozenTests`, `DurablePayloadReplayTests` and `SharedRecordTests.A31Header_IsByteEqualToTodays` pass.
3. On dev, after the owner's deploy: a fictional job's rerun holds an outcome on every row, a verdict in its header and in the job response, and the same verdict when the contract's rule is applied by hand to the downloaded record.

## Not verified while planning (the builder reports, and stops where noted)

- Everything on 32's shape.
- **Whether the composer exposes every value a body read, with a hash for each,** conditions included. R685 needs it; Task 3 blocks without it.
- Whether a flow node's row at 32 has an `outputHash` or an `expect`. If it has neither, it is never counted and its line in the table is only informative.
- Why only `macros.record.json`'s agent rows hold an `inputHash`, and which harness mode composes prompts. Task 5's run tests need that mode.
- Whether a 32 row's key still begins with its entry's key up to the first `:` or `#`, after plans 24, 26 and 28 changed keys. If not, `EntryKeyOf` needs the rule those plans left, and the builder reports it.
- Whether V32's compiled package store can be read from the sealer's three callers (the activity, the record route, the sweep) with the header's four values alone. If it cannot, R904's rule still holds (the seal gives `cannot_compare`), and the builder reports it as a **block** on the verdict's rule 3.
- Whether an element's number in an extraction row's key is the element's place in `elements` counted from 0 or from 1. `plan-07` gives the key's form (`extraction.prior_notes:2`) and `ExtractionRows.KeyOf`, and does not say the base; the builder reads it from `plan-07`'s built code and `Extraction` follows it. A key whose number names no element of `elements` on a well-formed entry is a **block**.
- Whether 32's `detect` and `retrieve` rows record a version that can differ under the same pins (the `service_version` arm).
- Whether the V32 composer still tells a `marker` spot from a `text` spot (R905).
- **A guess, not confirmed on code:** a run-dependent `computed` value is a marker spot whatever made it change. If it also reads an agent's value and that value differs on the rerun, the rendered row's precondition still passes and the run-neutral texts are equal, so the row says `matches`; the computed row itself says `cannot_compare`, so the verdict is wrong only where that computed node is not counted. It follows from 31's `SourceTemplates.RunSpots.cs:6-12` and `TemplateReads.cs:33-38`. If the builder finds it holds at 32, the contract text of R685 states it as a known limit, and it is reported for the owner.
- What the shared starter answers when the read of the source's entity itself faults (D7 is withdrawn; no test of this plan stubs such a fault).
- Whether any test pins a job response's bytes (Task 4).
- Whether the V32 orchestrator still makes the header's second call where 31's does, and still seals at its end on every path, after plans 01 to 31. If either moved, the place of `compare-rerun-start-v32` or the seal's order is a **block** to report.
- Whether a flow node's row is always handed to the row-writing activity after the rows it returns (D2).
- Whether the start input may carry a rerun's extraction rows within Durable's payload size for a job of many files.
- Whether `sent-before.json` holds a `rendered` row's `inputHash`.
- Durable Functions' own payload limits; this plan puts nothing of the source in a payload.
- `producers.md` rounds 7 and 11 and `package-questions.md` P26 at source.
- Production records were not read.

## Points ruled after the revision (R695 to R700, 2026-12-26)

1. **R695.** R685's new `inputHash` of a `rendered` row is part of node hash definition 8, with no new number (R203).
2. **R696.** A run-dependent `computed` or check row is compared only when its run facts were equal; otherwise it is `cannot_compare` with `reads`. "Days since referral" on a later day never shows `differs`. Part 08 § 10.3 says so.
3. **R697.** A rerun that failed or was cancelled has the verdict `cannot_compare`.
4. **R700.** A rerun is sealed when it finishes, so the job response has the verdict straight away. **Its ground was corrected on 2026-12-27:** a job that ran is sealed at its end already; only a failed seal, or a job that never reached its end, is sealed later. The ruling stands, and what was missing is said under *The verdict*: the response's verdict is `null` after a failed seal, until the next one.
5. **R852** (2026-12-27). A rerun compares an agent node's output only when the sent text is the same. Another day's prompt gives `cannot_compare` with `reads`.

## Three points of the revision, ruled 2026-12-27 as written (R878)

1. **A rerun's extraction rows are written by the run,** in the step after the header. They need test 2, which only the run can make. R691 stays as ruled.
2. **A failed seal of a rerun is not retried.** 31's seal has no retry by design. The response's verdict shows `null` until the record is next read, which seals it.
3. **A row's hash in the conflict line stays** (`RecordRowStore.cs:244`, copied to 32). It is the hash of a whole row and not of a value, and R854 covers it.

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

## Revisions (2026-12-27, after the second independent read and the owner's rulings R852 to R854)

| Finding or ruling | Handled |
|---|---|
| Finding 1 | The job-level reason is worked out by an activity after the header's second call, and a rerun's extraction rows are written there with their outcome; D2, D3 and Tasks 3 and 4 follow |
| Finding 2 | The verdict is in the header before the assemble, stamped with `recordHash` in one operation, and a second sealer takes it from the document; the shared seal payload and operation are in the shared-change list; a test deletes a rerun's document and rebuilds it |
| Finding 3; R700's ground | The fact row is corrected; what a failed seal leaves is stated; the test that was green on arrival is labelled a guard |
| Finding 4; R852 | An agent row's precondition is `inputHash` alone |
| Finding 5 | `Row` takes the outcomes of the rows a flow node returns; the row-writing input and where `expect` is read are stated; a missing row counts when it or any leaf does, with a test on an object format |
| Finding 8 | The sentence that this plan adds no log line holding a hash of a value, with its own test |
| Finding 9 | `Rerun32.On` is a constant that no test sets; each piece takes a parameter (D10) |
| Finding 12 | The preamble; the constants' lines (3201, 3207); "a run-dependent value" in both places, as R685's definition has it |
| R878 | The three points the revision left are ruled as written: extraction rows by the run; no retry of a rerun's seal; the conflict line's row hash stays |

## Revisions (2026-12-27, after the third independent read and the owner's rulings R904 to R906)

| Finding or ruling | Handled |
|---|---|
| Finding 1; R904 | The seal never fails for the comparison: where the source's keys or the plan cannot be read it seals with `cannot_compare` and `missing: null`; a fact row on the sweep; two tests, one with a sweep pass |
| Finding 2; R905 | R685's hash is left out only for a marker spot; a text spot hashes the read node's run-neutral text; a run-dependent agent value is hashed; the row table and the tests follow; read from 31's composer, with a block |
| Finding 3 | Where each piece gets the compiled plan: the row-writing input's four values, the sealer's `IRerunPlans`, and `EntryKeyOf` |
| Finding 4; R906 | An extraction row has an outcome and is never counted; the faithful-rerun test has a text input filled from a document |
| Finding 5 | `origin.RerunInputsGiven` tells a named start from the Rerun door; `plan-07`'s replay path is the door's alone; a test |
| Finding 6 | The response: the word in `RerunVerdict`, and `RerunCounted` and `RerunMissing`, named in the shared-change list |
| Finding 8 | The activity reads the header of a running job; `plan-30`'s D8 makes that safe |
| Finding 11 | The three sentences that said a point was with the owner; the Spec line and the preamble name R878; "narrower than part 08" removed |
| Finding 12 | The version check comes first and is the shared starter's; the two doors differ on the source's state, and it is said |
| Finding 13 | Two more of `plan-07`'s tests are named; `rerun` is each row's last member and its writer is named |
| Finding 14 | D11: the new activity is called only where the start input says so |
| Finding 20 | What `versionsRan` holds, in full; when the `service_version` arm can be reached on a `detect` or `retrieve` row |
| Finding 21 | An element's file hash: stated as not verified, with a block |
| Area 14's finding 8 | The three citations into plans 25, 26 and 28 name the passage and not a line, since those plans are revised too |
| R924, R930 | Ruled after the revision: a named start takes any finished source, where the Rerun door takes a completed one (R924); a rerun sealed without its comparison has `missing: null` (R930) |

## Revisions (2026-12-28, after the fourth independent read)

| Finding or ruling | Handled |
|---|---|
| Finding 1; R957 | A read made only for the comparison that throws fails the activity and the job, as any row write does; no outcome is written in its place; `compare-rerun-start-v32` never answers `null` for a failed read. D2, D3, a paragraph under *The job-level reason* and two tests. The seal alone does not fail for the comparison (R904) |
| Finding 3; R958 | A source with no rows is an answer: `missing` is `0` and the four rules apply; only a thrown error is unreadable. The seal's bullet, D4, `Verdict`'s comment and a test |
| Finding 4 | D7 is withdrawn with its test: no step of the start reads the source's record |
| Finding 5 | The row-writing input's members are six, in both places |
| Finding 11 | Task 4 says the two new response members reach every version's response there, and has the builder list any test that pins a response's bytes |
| Finding 12 | Kept as a guess: a *Not verified* line, with what is done if it holds |
| Finding 15 | `Verdict`'s `status` is the header's word as `plan-30`'s D8 writes it |
| Cross-plan pass after the fourth read (2026-12-28) | Citations of other plans by line number are replaced by the decision, task or section they name |

## Revisions (2027-01-02, the fifth read)

| Finding or ruling | Handled |
|---|---|
| R1012 | Area `15c`, its branch, its issue title and its two commands (Owner action 4) |
| 1 | The point read is the existing `ReadAsync`; `KeysAsync` is new, over the table's existing keys query; a fact row replaces the *Not verified* line |
| 2 | `CheckSourceAsync`, asynchronous, returning nothing of the source |
| 3 | `Rerun32` has its file in the format library (D10, Task 3); while the parameter is off a request's `rerunOfJobId` is not read, with a test |
| `report-04-08`, outside its group; R1029 | Where an element's file hash sits is stated from `plan-07`'s entry table (`elements`, each `{ origin, fileSha256 }`); `uploadedSha256` of `plan-12` is not compared; the fact row, the row table, the bullet and a test in Task 2. What is left unverified is only the base of the element's number |
