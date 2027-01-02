# specVersion 32 the record's names and values Implementation Plan (Milestone 40, area 15, first pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 15 in one plan. The owner ruled its fourteen open points (R669 to R682), and R669 cut the area into three pull requests; this is the first. An independent reviewer, who did not write the draft, then read it against the rulings, part 08, the earlier plans and 31's code, and re-counted the goldens by its own script. Its findings are applied here, and the twelve points that needed the owner are ruled (R683 to R694). The section *Revisions* at the end lists what changed. A second independent reader, who wrote no plan and saw no earlier review, read the three plans of area 15 on 2026-12-27; its findings on this plan are applied, and the owner ruled the area's points (R852 to R854). A third independent reader read the three plans as revised on 2026-12-27; its findings on this plan are applied, with R877 and R907. A fifth reader read plans 04 to 47 on 2027-01-02; its findings on this plan are applied (the last *Revisions* table), with R1012 and R1032.

## Context

Area 15 is the second area of slice 5 (#1609). By `milestone-size.md` it is "The record at storage 13, and what is kept of patient text". Storage 13 began in area 05 (R362, R422; `plan-07-extraction-rows.md`, D1). The area is three pull requests (R669):

| Pull request | Plan | Holds |
|---|---|---|
| first | this plan | the record's names and values at storage 13 |
| second | `plan-31-kept-values.md` | what is kept of a value; the author's mark; telemetry |
| third | `plan-32-rerun-comparison.md` | the rerun comparison |

**What this plan holds:** R173, R174, R177's `limits` and `empty`, R195 with the delivery values (R670), `format` on every row, `loops`, `previous_run`, `macro_folder`, and the record header's `status` (R672). Issues: `names.md`, G21 and H1; #1550. **No rewriter step falls in this area** (part 09 § 9.3).

**Not this plan's:** everything in plans 31 and 32; the `events` log, release, the copy and the record as a zip (area 16); a delivery row's `bodyHash` and `attachments` (area 17); step 62 and the sentence review (slice 6).

The build is run by factoryctl as area `15` of build `m40`, on branch `m40-area-15`, into `m40-build` (R1012: this is the area's first plan and keeps the area's own id; `plan-31` is `15b` and `plan-32` is `15c`). The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a 32 job's record is written in 32's own names and values, and the Web's History and Create's run rail read a record in either set of names and show today's words (R959, R1032).

**Architecture:** the V32 row writers stop mapping 32's names back onto 31's (`plan-02-renames.md`, D2; R314) and write them as they are, behind one parameter that is off until the switch (R331, R332). The Web's reader learns both sets of names first, in a task of its own, so the switch finds it ready. The entity's state and the Api's job response keep the shared words; only the record changes, and with it the one event that carries a stored row's word, `row-finished`.

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/08-record-and-patient-data.md` §§ 1 to 6 and 13; `01-files-and-members.md` § 17; `design-rulings.md`, R25, R173 to R181, R195, R213, R314, R331, R332, R362, R422, R490, R514, R579, R662, R669 to R672, R692, R877, R907; `plan-02-renames.md`, `plan-07-extraction-rows.md`, `plan-13-catalogues-and-using.md`, `plan-15-retrieve.md`, `plan-16-detect.md`, `plan-22-leaves.md`, `plan-25-derived-gates.md`, `plan-27-placement-forms.md`, `plan-28-numbered-placements.md`. Also `design-rulings.md`, R926 (ruled after the third read's revisions), R959 (after the fourth read), and R1012 and R1032 (the fifth read).

## Counted and read for this plan

On 31's six record goldens (`tests/V31Run/Golden/*.record.json`), **in 31's shape**, by the planning script and again by the reviewer's own. Nothing of 32 exists; the builder counts again on `tests/V32Run/Golden/` at the switch and writes the numbers in the pull request.

| Fact | Basis |
|---|---|
| The six goldens hold 77 node rows, 16 check rows, 8 deliverable rows, 6 delivery rows and 23 decisions | counted twice |
| In them: 101 `label`; 124 `modelDerived`, 124 `runDependent`, 101 `profileCarrying` (349 flag members); 93 `itemNameHash` (43 not `null`); 8 `maxParallel`, 8 `itemLabel`; 36 `binding`; 8 site `loop` (2 not `null`); 2 `sent link-only`; 1 site `macro-folder.<id>` | counted twice |
| 99 `status` strings: 87 `Completed` and 6 `Skipped` on rows, and 6 header statuses, all `Completed` | counted by the reviewer |
| No golden holds an input, a failure kind, or an attempt written `failed: <kind>` | counted |
| 31's row writer writes each member from three fixed lists with a default for each | read, `V31/Run/RecordRows.cs:25-56, 101-127, 205-229` |
| A row's status is written `Completed`, `Skipped`, `Failed`, `NotRun`, `Cancelled` | read, `RecordRows.cs:354-362` |
| The header's status is the entity's shared word | read, `Jobs/ConsultGenerationState.cs:2677` |
| A loop row writes `parallel`, `maxParallel`, `itemLabel`, `count`, `stopped`, `reason` | read, `V31/Run/PlanRunner.Loops.cs:667-683` |
| A site's `loop` is one string | read, `V31/Templates/BodyComposer.Substitutions.cs:132` |
| Delivery's result words are `sent`, `not sent` and `failed`, and an attempt's outcome word for a link-only send is `sent link-only` | read, `V31/Run/Delivery.cs:198-203` |
| **An attempt's outcome `failed: <kind>` is built by the runner,** with the error kinds `timeout`, `unreachable` and `error` | read, `V31/Run/DeliveryRunner.cs:218-219` |
| **A delivery row's reason is another string, and a sentence:** `not sent: the job failed`, `not sent: … isn't set up for this account`, and `failed: <send kind>` such as `failed: email` (`FailedKind`, whose argument is the send's kind, not an error). The Web reads the reason by its prefix `failed: ` | read, `Delivery.cs:214-224`; `Web/Services/Provenance/V31/HistorySentences31.cs:41` |
| A delivery row is written by its own `DeliveryRow.ToJson()`, a public method: `key`, `deliverable`, `kind`, `result`, `reason`, `atUtc`, `attempts` | read, `Delivery.cs:82-104` |
| History shows a row's status and a delivery's result as stored: `@Node.Status`, `@Row?.Text("result")`; the deliverables tree takes a delivery's `result` as its node's status | read, `Shared/History31/NodeRow31.razor:26`, `CheckRow31.razor:20`, `DeliveryRow31.razor:13`, `Deliverables31.razor:72` |
| The site `macro-folder.<id>` is written by the compiler and read in two more places: `placed.GetValueOrDefault($"macro-folder.{folder}")` and `PlacementRoots = [… "macro-folder."]` | read, `V31/ResolveCompiler.Entries.cs:439`; `V31/Run/PlanRunner.Placements.cs:66`; `V31/Run/RunPlan.cs:617`; `V31/Templates/AgentTurn.cs:376-377` |
| **A placement whose site has a root the plan reader does not know makes the whole entry unreadable:** `Placements` returns `null` and the entry is not built, so the plan is not loaded. It is never read as "not placed" | read, `V31/Run/RunPlan.cs:551, 582-591, 617` |
| The entity's status words are eight: `Queued`, `Scheduled`, `Running`, `Completed`, `Failed`, `Cancelled`, `Waiting for an update to finish` and `delivering`. `ToRecordHeader()` is called today only by the sealer, on a terminal job | read, `Jobs/ConsultGenerationState.cs:3121-3145`; `Api/V31/RecordSealer.cs:91, 141` |
| The entity's progress key for a delivery is built from the row's result word, `delivery:<result>` | read, `Api/V31/StoredRunRecorder.cs:87, 176` |
| `RunDecision` is a public record with a public `ToJson()` | read, `V31/Run/IRunRecorder.cs:78, 97` |
| An input's origin word is compared in shared code and read by the Web from the typed job response, not from the record | read, `Jobs/ConsultGenerationTransport.cs:696`; `ConsultGenerationState.cs:2760-2772`; `Web/Pages/History.razor:1082-1086` |
| `OfferedText` offers a row's vouched text only when `status` equals `"Completed"` exactly; the starter calls it for a previous-run input | read, `Api/V31/RecordRoutes.cs:194-196`; `Jobs/ConsultGenerationJobStarter.cs:2053, 2180` |
| A sealed document that was deleted is rebuilt from the rows and `ToRecordHeader()`, and must hash to `recordHash` | read, `Api/V31/RecordSealer.cs:91-103` |
| The Web reads a record's members in twelve places outside its row reader: five in its services and seven lines in six views (Task 4). The seventh line is Create's, `LabelOf` in `Shared/Create31/RunView31.razor`, which reads `label` from a deliverable row's bytes | read by the reviewer, by the second reader and by the fifth, file and line in Task 4 |
| **Create's run rail prints a node row's stored status:** `@block.Status` and `@child.Status`, built by `RunRail31.Build` from each `RowFinished.Status`. The word comes by two paths, neither through `Row31.Text`: the `row-finished` event, whose `status` shared code reads from the stored row's JSON (`ConsultGenerationRowEvents.StatusOf`), and the `Rows` listing, read by `RunRail31.StatusOf` in `LoadRows31Async` | read, `Shared/Create31/RunView31.razor`; `Services/Provenance/V31/RunRail31.cs`; `Jobs/ConsultGenerationTransport.cs`; `Pages/Consults.razor` |
| **A failure's kind is one of eleven words when this plan is built:** 31's ten (`capacity`, `server-error`, `timeout`, `connection`, `access`, `not-found`, `filtered`, `too-long`, `rejected`, `cut-off`) and `redirected`, which `plan-15` added. `plan-16` adds none: its detector's kind is `too-long`. No other plan from 04 to 29 adds one | read, `V31/Run/ModelFailure.cs` (`ModelFailureKinds.All`); `plan-15`, *Failures*; searched, plans 04 to 29 |
| The Web reads a failure's kind from the raw row, `row.failure.kind`, in `ModelFailure31.KindOf`, and asks `IsKnown` against the hyphenated list; `Row31.Text("kind")` is a node's kind or a delivery's | read, `Services/Provenance/V31/ModelFailure31.cs` |
| `OriginOf` and `DocumentMembers` are private static and take no job. **Both are called by `RecordInputs`,** an instance method, and not by `ToRecordHeader` itself. `RecordInputs` has two callers: `ToRecordHeader` (`["inputs"] = RecordInputs()`) and the job response (`Inputs: v31 ? RecordInputs() : null`) | read, `ConsultGenerationState.cs` |
| `IdenticalTo31Tests`, `NameMap`, `name-map.json`, `RenamesDifferences` and `Stage2DifferencesTests` no longer exist when this plan is built | read, `plan-02`, D6 and Task 3; `plan-04`, D1 and Task 1 |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md`, the whole `docs/customizable-workflow/package-format-v31/` folder.
- **The freeze:** nothing under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes. `V31FrozenTests` holds it.
- **Shared code changes only where this plan names it, each for a job of spec version 32 alone:** in `Jobs/ConsultGenerationState.cs`, the 32 arm of `ToRecordHeader` (the header's `status` in lower case, R672), of `OriginOf` as the header writes it (`previous_run`), and of `DocumentMembers` (`dependsOn` on an input entry from an earlier run). Each arm is chosen by the job's `PackageSpecVersion` and by a V32 constant, `RecordNames32.On`, that is `false` until the switch. The constant is `public const bool On` of `public static class RecordNames32`, in `src/Consultologist.PackageFormat/V32/Run/RecordNames32.cs`, created in Task 2; beside it is `public static RecordNames Current => On ? RecordNames.As32 : RecordNames.As31`, which the V32 runner, starter and sealer pass to every writer. **The three arms are written in Task 2,** behind the constant, so the guard below proves something at every task from there, and the switch is one edit: `On` becomes `true`. `OriginOf` and `DocumentMembers` are private static and see no job today, and `RecordInputs` calls them. So `RecordInputs` gains a `RecordNames` parameter and hands it to both; `ToRecordHeader` passes the value it works out from the job's spec version and the constant, and **the job response's own call of `RecordInputs` passes `As31`, always,** since the response keeps the shared words (the next constraint). With `As31` each writes exactly what it writes today. The constant is read in that one place and no test sets it: a test of the 32 arm calls the function with `As32`. **The guard:** `SharedRecordTests.A31Header_IsByteEqualToTodays` (`plan-07`) passes at every task.
- **The entity's state, the Api's job response and its events keep the shared words, except `row-finished`:** the job's status with a capital, an origin `previous-run`, `modelDerived` on an input, a failure's `kind` with a hyphen. Create reads them in 32 places and `Help.razor:233` reads a kind. Only the record changes spelling (R672). **`row-finished` carries the stored row's own `status`,** read from the row's JSON by shared code that this plan does not change, so for a 32 job it is the row's new spelling after the switch, and the Web maps it (R1032; D6).
- **Explicit over default.** Every member this plan adds is always written; `null` only where the member cannot apply, and never as an action.
- **Development records are not kept valid** (P37; `plan-07`). After the switch a 32 record written before it does not open: see *A record an earlier 32 build wrote*. Deleting them is an owner action.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**: the builder stops and reports.
- **Contracts are pushed and not pinned until the switch.** The static tables `SourceShapes.cs` and `StoredOrder.cs`, and any constant tied to a pinned file, change only in the switch task.
- **The hand-edit folders** of `plan-19`, `plan-23`, `plan-26` and area 14 hold source files. This plan changes no source member, so none is edited; `EveryHandEditFolder_IsValidAtTheCurrent32` stays green (R579).
- **This plan adds no log line that holds a hash,** and changes none (R683, R854; the log lines are `plan-31`'s).
- **Fictional inputs only.** No AI attribution in commits, pull requests or files.

## What is built

Every member below is on a 32 job's record only. A 31 record is as it was.

| Where | 31, and 32 until this plan | After | Ruling |
|---|---|---|---|
| node, check and deliverable rows | `label` | `title` | R173 |
| a row | `modelDerived`, `runDependent`, `profileCarrying` | `dependsOn: { model, run, profile }` | R173 |
| a decision | `runDependent`, `modelDerived` | `dependsOn: { model, run }` | R173 |
| a renderer sub-row | `runDependent` | `dependsOn: { run }` | R173 |
| an input entry that came from an earlier run | `modelDerived: true` | `dependsOn: { model: true }` | R173 |
| a `for` row | `parallel` (boolean), `maxParallel`, `itemLabel` | `parallel`, the one whole number; the other two gone | R174 |
| node and check rows | `itemName` (`null` for a drawn name), `itemNameHash` | `itemName` always the name; `itemNameHash` gone; `positionName` stays | R174 |
| a site, on a deliverable row | `loop`, the nearest `for` | `loops`, every `for` around the site, outermost first, `[]` for none | R174; #1550 |
| every row that has a format | hashes only; a name on a deliverable row | `format`, as the source wrote it: a name, or a narrowed reference | R174; part 08 § 5.1 |
| a flow node's row | `formatHash` and `typeHash` `null` | both copied from its `resolve.json` entry | R213 |
| agent, `detect` and `retrieve` rows | none | `limits: { capacityWaitMinutes, serviceAttempts }`, the numbers in force; `null` on every other kind | R177, R514 |
| every node row | none | `empty: { action, attempts }` when the value was empty; `null` otherwise | R177, R514 |
| a row's `status` | `Completed`, `Skipped`, `Failed`, `NotRun`, `Cancelled` | `completed`, `skipped`, `failed`, `not_run`, `cancelled` | R195 |
| **the record header's `status`** | the entity's word, `Completed` | the same word in lower case, snake_case | R672 |
| a failure's `kind`, on a row | `not-found`, `too-long`, `cut-off`, `server-error`; the other seven of the eleven hold no hyphen | `not_found`, `too_long`, `cut_off`, `server_error`; `capacity`, `timeout`, `connection`, `access`, `filtered`, `rejected` and `redirected` as they are | R195; `names.md`, G21 |
| a decision site and its id; `resolve.json`'s placements; the run's placement roots | `macro-folder.<id>` | `macro_folder.<id>` | R195; `plan-27`, D6 |
| an input's origin, in the record's header | `previous-run` | `previous_run` | `names.md`, G21; `plan-07`, *The record*, the origin values |
| a delivery row | `not sent`, `sent link-only`; an attempt `failed: <kind>` | `not_sent`, `sent_link_only`; an attempt `outcome: "failed"` with `error: "<kind>"` | R195, R670 |

- **A sentence stays a sentence:** `stateReason`, `reason`, `effect`, and a delivery row's reason are not respelled (R195). **A delivery row's reason is left whole, whatever it begins with.** So a 32 row holds `result: "not_sent"` beside `reason: "not sent: the job failed"`, and `reason: "failed: email"` stays one string; it is not an attempt's outcome and is never split into `outcome` and `error`. The Web's `HistorySentences31` reads the reason by its prefix and stays right only because the reason is not touched.
- **The failure kinds are eleven, and each is respelled once, where a row is written.** Earlier plans write the kinds as the code has them, hyphenated (`plan-15`, *Failures*; `plan-16`), and leave the respelling to this plan. V32's `ModelFailureKinds`, a `ModelFailure` in memory, the entity, the response and the events keep the hyphenated words: no constant is renamed. The row writer passes a failure's kind through `RecordWords.FailureKind`, and that is the one place. The map knows all eleven, `redirected` included, and changes four. `RecordWords_FailureKind_KnowsEveryKindOfV32sSet` reads V32's `ModelFailureKinds.All`, so a kind this list lacks fails the test; the builder then adds it to the map, a hyphen becoming an underscore, and names it in the pull request.
- **`format` on a row is the reference, never a schema:** `"plaintext"`, or `{ "$ref": "markdown", "x-layout": "block" }`. It is read from the entry's own `format` in `resolve.json`; the row writer does not rebuild it.
- **`limits` holds the catalogue entry's own retry numbers where it has them, else the engine's.** In Milestone 40 no entry may write its own (R490, R514), so the two numbers equal the header's on every row.
- **`empty`** is written by the one place that applies `onEmpty` for each kind (`plan-15`'s `EmptyValue`; `plan-20`; `plan-23`'s R623). For a `computed` or `call` node, `plan-20`'s `ComputedEmpty.Decide` answers `Keep` both for a value that is not empty and for an empty one that was accepted, so the row writer asks `EmptyValue.IsEmpty` itself to tell `empty: null` from `{ action: "accept", … }`. `action` is the action taken; `attempts` is how many attempts gave an empty value.
- **`macro_folder` moves `resolve.json`** of a package with a macro folder. The two fixtures that hold one stay refused until step 62; the example package `tests/Fixtures/V32/placements/` (`plan-28`) has one, and its goldens move. **A package published on dev before the switch holds the old spelling in its stored `resolve.json`, and its next job fails when its plan is loaded, before any node runs, and is never run with the folder macro read as "not placed" (R877; the ruling's "refused at its start" is this: 31's orchestration loads the plan as its first step and ends the job failed when it cannot, the orchestrator's *plan not loaded* ending).** After the switch `PlacementSites.Roots(As32)` is `part.`, `snippet.`, `macro.` and `macro_folder.`, and holds no `macro-folder.`. 31's reader returns no entry for a site with an unknown root (`RunPlan.cs:582-591`) and says nothing of why. **Under `As32` the V32 reader names the old root:** a placement whose site begins `macro-folder.` is refused with a sentence that says to publish the package again, before the ending for any other unreadable entry, as `plan-27`'s D8 refuses an entry with no `prompt.format`. So the plan is not loaded and the job fails before any node runs, with that sentence (a draft until slice 6's review, as `plan-28`'s for a missing `number` and `plan-29`'s D10; it is in Task 1's `sentences.json`). `AStoredPlanWithTheOldFolderSite_IsRefusedAtAJobsStart` holds it (Task 5). Publishing again is an owner action.
- **The 32 copy of `OfferedText` tests `completed`** after the switch, and that word only.

**A record an earlier 32 build wrote.** Storage 13 changes in place on dev (P37), and no member says which area's shape a 13 record has (`plan-07`).

- It is **not** kept readable. Once its sealed document is deleted by the lifecycle policy, the rebuild no longer hashes to `recordHash` and `GET …/Record` answers 500; `OfferedText` offers none of its text.
- So after the switch the owner deletes the dev 32 records written before it (Owner action 2), as `plan-07` asks after its own.
- History can still draw one that is served, since the Web reads both sets of names (Task 4).
- Nothing rewrites a row.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The record's names change in one switch. From it `V32/Run/RecordRows.cs` has its own member lists, and the mapping code `plan-02` left there is deleted. | R314; `plan-02`, D2 |
| D2 | `macro_folder.<id>` is written everywhere the site is and read everywhere it is read: the compiler's placements, a decision's `site` and id, the diagram's key, the run's `PlacementRoots` and the folder lookup in `PlanRunner.Placements`. One function spells it. The source file kind `macro-folder-index` is a file kind, not a record value, and is not touched. | R195; `plan-27`, D6 |
| D3 | A row's `format` is the entry's own `format` as `resolve.json` holds it. | part 08 § 5.1 |
| D4 | `dependsOn` on an input entry from an earlier run is `{ "model": true }`: the one key that place had. | R173 |
| D5 | The provenance contract's `provenance-record.md` § 7 is extended on `m40-build`. `hash-definitions.md` § 7.13 says `itemNameHash` is not written at storage 13. No hash definition and no storage number moves. | R203; `plan-07`, D2 |
| D6 | The Web reads both sets of names through two maps in its provenance services, a names map and a values map. Five History views change, by the six lines listed in Task 4, and one Create view by one line, and no more (R671 as amended by R692; R907 rules that R692 covers the fifth, `RecordView31`'s line; R1032 allows Create's). No view gains a new line of text for a clinician. **History shows today's words for a respelled value until Milestone 41 (R959):** the values map gives 31's word for either spelling (`completed` and `Completed` both give `Completed`; `not_sent` gives `not sent`; `server_error` gives `server-error`), and `Row31.Text` applies it for `status` and `result`; `ModelFailure31.KindOf` applies it to `failure.kind` before it asks `IsKnown`. So `@Node.Status` and `@Row?.Text("result")` show a 32 record's words as they show a 31 record's, with no change to those lines. **R959 covers Create's run rail (R1032):** `RunRail31.Build` passes each node row's status through `RecordNames31.Status`, so the rail shows today's word for either spelling, from the `row-finished` event and from the listing alike; and `RunView31.razor`'s `LabelOf` reads `title`, then `label`. | R671, R692, R907, R959, R1032 |
| D7 | The delivery values are respelled here (R670), **only where a row is written (R926).** In memory 32's delivery code keeps the shared words: `DeliveryChannels`, `DurableDeliveryHost` and the runner compare and carry today's words, and the row writer respells them as it writes a row, by `RecordWords`. **The one writer of a delivery's members is `DeliveryRow.ToJson(RecordNames)`,** and it respells there; its inner part, `DeliveryRow.DeliveryStruct(RecordNames)` (`kind`, `result`, `reason`, `attempts`), is what a log entry's `delivery` holds (`plan-33`, `plan-34`, `plan-37`). **So a delivery struct is respelled wherever it is written, a log entry's included:** no code builds one from the in-memory words by hand. **The entity's progress keys are built from the in-memory words** (`delivery:<result>`, `StoredRunRecorder.cs:87, 176`), and a row's state from the runner's state word, so they stay today's: `TheJobResponse_KeepsTheSharedWords` asserts that the entity's progress keys for a 32 job are today's. No V32 delivery code that compares a word changes in the switch. No reader of the keys was found in the Web. | R670, R926; the constraint on the entity's words |
| D8 | The header's `status` is computed from the entity's word by one function, `RecordWords.Status`, in the 32 arm of `ToRecordHeader`. The entity is not changed. **The map knows all eight words of `ConsultGenerationJobStatuses`,** not only the terminal ones: `plan-32`'s activity reads the header of a job that is still `Running`, and a map that threw there would fail every rerun. A sealed record holds only `completed`, `failed` or `cancelled`. For the five words a sealed record never holds, the value is the constant's own name in snake_case (`queued`, `scheduled`, `running`, `waiting_for_update`, `delivering`); they reach no record and no screen. `RecordWords_Status_KnowsEveryEntityStatus` reads the constants by reflection. | R672; `plan-32` |

## Owner actions (not tasks)

1. After the pull request merges and dev is deployed: **publish the dev 32 packages again.** A job on a package whose stored `resolve.json` holds `macro-folder` fails when its plan is loaded, before any node runs, with a sentence that says so (R877). **Dev is drained before the deploy of the switch:** a 32 job in flight would replay with a plan reader its history did not meet, and would get rows in two sets of names. 32 is a preview on dev only.
2. **Delete the dev 32 records written before the switch.** They no longer rebuild to their `recordHash`.

## Review Focus

1. **A 31 name left on a 32 record** → `A32Record_HoldsNoneOfThe31Names`, a scan of every 32 golden (Task 5).
2. **A 31 record changed** → `A31Record_IsAsItWas` and `SharedRecordTests.A31Header_IsByteEqualToTodays` (Task 5).
3. **A folder macro that reads as not placed** → `AFolderMacro_IsPlaced_ForBothValuesOfTheParameter`, a run test (Task 3); `AStoredPlanWithTheOldFolderSite_IsRefusedAtAJobsStart`, which also asserts that no node ran (R877; Task 5).
4. **A record History draws wrongly** → the render tests of Task 4, on a row in the new names and on one in the old: a title, a status, a loop, a delivery attempt's error, a failure's sentence, the two flags; the line of `RecordView31.razor:268`. **And one Create draws wrongly** → `ARailRowStoredAsCompleted_InLowerCase_ShowsTodaysWord` and `ADeliverablesHeading_OnCreate_IsItsTitle` (Task 4).
5. **A word changed where it is compared** → `TheJobResponse_KeepsTheSharedWords` (status, origin, `modelDerived` on an input from an earlier run, a failure's kind, and the entity's progress keys for a delivery and for a row's state, D7), `TheRowFinishedEvent_CarriesTheStoredRowsWord` and `A32PreviousRunInput_IsOfferedItsText` (Task 5).

---

### Task 1: The contracts, pushed and not pinned

**Files:**
- `external/consultologist-provenance` (`m40-build`): `provenance-record.md` § 7: every row of the table above, with the member lists of a node, check, deliverable, delivery row and decision at storage 13 written in full, and the header's `status`; `hash-definitions.md` § 7.13.
- `external/consultologist-package-format/v32/`: `schemas/resolve.schema.json` (the placement site's pattern, `macro_folder`); `sentences.json` (the start refusal of a stored plan whose placement site begins `macro-folder.`, a draft). In `provenance-record.md` the failure kinds are the eleven, as the table spells them. The `compiled-documents` conformance entry is exported in Task 5.

- [ ] **Step 1:** Edit, run each repository's check script, push. Do not move a pin.
- [ ] **Step 2:** Build and suite pass unchanged. Commit.

### Task 2: The row writers, behind a parameter

**Files:**
- Modify: `src/Consultologist.PackageFormat/V32/Run/RecordRows.cs`, `IRunRecorder.cs` (`RunDecision.ToJson`), `PlanRunner.Loops.cs` (`LoopDetail`, `NameDetail`), `PlanRunner.cs` (a flow row's two hashes; a row's `format`), `Delivery.cs`, `V32/Templates/BodyComposer.Substitutions.cs` (`loops`), `AgentTurn.cs` and `RenderTurn.cs` (a sub-row's `dependsOn`)
- Create: `src/Consultologist.PackageFormat/V32/Run/RecordWords.cs`, `src/Consultologist.PackageFormat/V32/Run/RecordNames32.cs`
- Modify, shared: `src/Consultologist.Api/Jobs/ConsultGenerationState.cs`: the three 32 arms named in *Global Constraints*, behind `RecordNames32.On`, which is `false`; `RecordInputs(RecordNames names)`, with its two callers (the header's passes the value worked out, the job response's passes `As31`)
- Test: `tests/V32Run/RecordNamesTests.cs`
- Test data: a test-only copy of the member lists Task 1 pushed, `tests/Fixtures/V32Names/_contracts/record-members.json`, deleted in Task 5 (as `plan-31` does). The pinned contract does not hold the new lists until the switch, so the order tests read this copy until then.

**Interfaces:**
- Produces: `public enum RecordNames { As31, As32 }`, a parameter of each writer, `As31` until Task 5. **It is public:** `RunDecision` is a public record, and a public `ToJson(RecordNames)` over an internal enum does not compile (CS0051); `RecordRows`' writers and `PlacementSites` (Task 3) take it too, and the Api's shared `ToRecordHeader` works one out. `RecordRows.Node(RunRow, RecordNames)`, `Check(…)`, `Deliverable(…)`; `RunDecision.ToJson(RecordNames)`, beside the parameterless `ToJson()`, which stays and passes `As31` until Task 5; `public static class RecordWords { string Status(string sharedWord); string FailureKind(string hyphenated); string DeliveryResult(string sharedResult); (string Outcome, string? Error) DeliveryAttempt(string sharedOutcome); }` (`DeliveryResult` takes a row's result word, `sent`, `not sent` or `failed`; `DeliveryAttempt` takes an attempt's outcome, and gives `("failed", "timeout")` for `failed: timeout`, `("failed", null)` for `failed`, `("sent_link_only", null)` for `sent link-only`: two word sets, two functions); `DeliveryRow.ToJson(RecordNames)` beside the parameterless `ToJson()`, and `DeliveryRow.DeliveryStruct(RecordNames) : JsonObject`, the four members a log entry's `delivery` holds (D7); `public static class RecordNames32 { public const bool On = false; public static RecordNames Current { get; } }` in `V32/Run/RecordNames32.cs`, each a closed map that throws on a word it does not know. `Status` knows all eight entity words (D8).

- [ ] **Step 1:** Tests, each for both values of the parameter: one for each row of the table but `limits`, `empty`, `macro_folder` and the header; `ANodeRow_HasExactlyTheseMembers_InThisOrder` for a node, a check, a deliverable, a delivery row and a decision, against the lists in the `_contracts` copy; `ASentence_IsNotRespelled`; `LoopsIsOutermostFirst_AndEmptyOutsideALoop`; `AFlowRow_CarriesItsEntrysTwoHashes` (R213); `RecordWords_KnowsEveryWordTheEngineWrites_AndThrowsOnAnother`; `RecordWords_FailureKind_KnowsEveryKindOfV32sSet` (over V32's `ModelFailureKinds.All`: eleven words, four changed, `redirected` and the six others as they are); `AFailuresKind_IsRespelledOnTheRow_AndNowhereElse` (with `As32` the row holds `server_error` and the `ModelFailure` still holds `server-error`); `ADeliveryRowsReason_IsLeftWhole_ForFailedEmailAndForNotSent`; `AnAttemptsOutcome_IsSplitIntoOutcomeAndError`; `ADeliveryStruct_IsTheRowsFourMembers_Respelled`; `TheThree32Arms_WriteTodaysBytes_WhileTheConstantIsOff` (the header of a 32 job, with `RecordNames32.On` `false`, is byte-equal to today's) and `…_Write32s_WhenCalledWithAs32`; `RecordWords_Status_KnowsEveryEntityStatus`, over the constants of `ConsultGenerationJobStatuses` by reflection, the five that are not terminal included (D8).
- [ ] **Step 2:** Implement. Run the class and the suite. Commit.

### Task 3: `limits`, `empty` and `macro_folder`, written and not called

**Files:**
- Modify: `V32/Run/PlanRunner.Agents.cs`, `PlanRunner.Calls.cs` and wherever `onEmpty` is applied (the builder lists each); `V32/ResolveCompiler.Entries.cs`, `V32/Templates/AgentTurn.cs`, `BodyComposer.Units.cs`, `V32/Diagram/DiagramModel.Uses.cs`, **`V32/Run/PlanRunner.Placements.cs`** (the folder lookup) and **`V32/Run/RunPlan.cs`** (`PlacementRoots`; under `As32`, the refusal of a site that begins `macro-folder.`, with its own sentence)
- Create: `V32/PlacementSites.cs`
- Test: `tests/V32Run/RowLimitsTests.cs`, `RowEmptyTests.cs`, `tests/V32Resolve/MacroFolderSiteTests.cs`

**Interfaces:**
- Produces: `public static class PlacementSites`, with `MacroFolder(string id, RecordNames names) : string` and `Roots(RecordNames names) : IReadOnlyList<string>`; every writer and reader of the site calls them. `Roots(As31)` is 31's four (`part.`, `snippet.`, `macro.`, `macro-folder.`); `Roots(As32)` is `part.`, `snippet.`, `macro.`, `macro_folder.`, with no `macro-folder.`, so a stored plan in the old spelling is not loaded (R877).

- [ ] **Step 1:** Tests: `AnAgentRow_StatesTheTwoNumbersInForce`, and the same for `detect` and `retrieve`; `ARowOfAnotherKind_HasLimitsNull`; `AnEmptyValueAccepted_IsRecorded`, `…Retried…WithItsAttempts`, `…Failed…`; `AValueThatWasNotEmpty_HasEmptyNull`; `AnInvalidReply_IsNotAnEmptyOne` (R67); `TheFolderSite_IsSpelledOneWay_InThePlacement_TheDecision_TheDiagram_AndTheRoots`; *Review Focus* 3.
- [ ] **Step 2:** Implement behind the parameter. Suite. Commit.

### Task 4: The Web reads both sets of names

This task changes the Web and nothing else. It is safe before the switch: the Web still receives only the old names and words, and reads them as before.

**Files:**
- Create: `src/Consultologist.Web/Services/Provenance/V31/RecordNames31.cs` (the two maps)
- Modify, services: `Record31.cs` (`Row31`'s accessors read through the names map), `TemplateReads31.cs:59`, `Banners31.cs:45`, `ModelFailure31.cs:41`, `RunDiagram31.cs:344-356`, `NodeTree31.cs:104`, `RunRail31.cs` (`Build`: each node row's status through `RecordNames31.Status`, R1032). Of these, `Banners31.cs`, `RunDiagram31.cs` and `NodeTree31.cs` take their word from `Row31.Text("status")` or `Text("result")` and need no edit once `Row31.Text` maps it (R959); the builder confirms it and says so.
- Modify, views, by these lines only (R692, which R907 rules covers the fifth view too; R1032 allows the sixth, Create's):

| View | Line today | Reads today | After |
|---|---|---|---|
| `Shared/History31/Inputs31.razor` | 83 | `node["modelDerived"]` on an entry of the job response's `Inputs` (`RecordView31` gives the view `Detail.Inputs`), which keeps `modelDerived` | `RecordNames31.Flag(node, "model")`, so that the line also reads a header's entry; in Milestone 40 only the old name reaches it |
| `Shared/History31/SubRows31.razor` | 30 | `Flag(render, "runDependent")` | `RecordNames31.Flag(render, "run")` |
| `Shared/History31/DeliveryRow31.razor` | 44 | an attempt's `outcome` | `RecordNames31.AttemptKind(attempt)`: `outcome` with `error`, or the old `failed: <kind>` |
| `Shared/History31/NodeRow31.razor` | 206, 215 | the member lists with `itemNameHash`, `maxParallel`, `itemLabel` | the lists through `RecordNames31.Members` |
| `Shared/History31/RecordView31.razor` | 268 | `row["label"]`, read straight from the record's bytes for the line that names a deliverable the check could not read | `title`, then `label` |
| `Shared/Create31/RunView31.razor` | `LabelOf` | `Member(fetched.Row, "label")`, a deliverable row's heading, which falls back to the package's declared results and then to the key | `title`, then `label` |

The fifth row is a sixth line in a fifth view, and the last a seventh line in a sixth view, Create's (R1032). R692 listed four views; this one reads the record's bytes itself and was missed, and **R907 rules that R692 covers it.** It is changed here, so that no build between this plan and `plan-42` shows a key where a title belongs; `plan-42`, which names the same line, then finds it done.

- Test: `tests/Consultologist.Web.Tests/V31/RecordNames31Tests.cs`; `Record31Fixtures.cs` gains a storage 13 fixture in the new names and keeps one in the old

**Interfaces:**
- Produces:
  ```csharp
  public static class RecordNames31
  {
      public static JsonElement? Member(JsonElement row, string name);          // `title` or `label`; `loops` or `loop` as a list
      public static bool Flag(JsonElement row, string key);                      // `dependsOn.<key>`, or modelDerived / runDependent / profileCarrying
      public static string Status(string word);                                   // `completed` and `Completed` both give 31's `Completed` (R959)
      public static string DeliveryResult(string word);                           // `not_sent` and `not sent` both give 31's `not sent`
      public static string FailureKind(string word);                              // `server_error` and `server-error` both give 31's `server-error`
      public static string AttemptKind(JsonElement attempt);                      // the 31 string: `failed: timeout` for { outcome: "failed", error: "timeout" }; `sent link-only` for `sent_link_only`
  }
  ```
  The row flags are a path alias (`modelDerived` to `dependsOn.model`), not a rename. **Each values function answers 31's word (R959),** and `Row31.Text(member)` passes `status` and `result` through it, `ModelFailure31.KindOf` passes `failure.kind` through `FailureKind` before `IsKnown`, so it answers 31's word (`redirected`, which `plan-15` put in the Web's own list, is the same in both spellings), and `RunRail31.Build` passes a node row's status through `Status`, so every place that shows or compares one of the three (`NodeRow31.razor:26`, `CheckRow31.razor:20`, `DeliveryRow31.razor:13`, `Deliverables31.razor:72`, the banners, the diagram, the tree and Create's rail) sees today's word for either record. A word neither map knows is shown as stored.

- [ ] **Step 1:** bUnit and unit tests, each on both fixtures: `ATitle_IsShown`; `AStatus_IsKnown` (all five words, both spellings); `ALoop_IsShown_FromLoopAndFromLoops`; `ADeliveryAttemptsError_IsShown`; `AFailuresSentence_IsShown_ForAnUnderscoredKind`; `TheBanner_ForNotSent_IsShown`; `ADeliveryRowStoredAsNotSent_WithAnUnderscore_ShowsNotSent` (a render of `DeliveryRow31` on the new-names fixture shows "not sent"); `ARowStoredAsCompleted_InLowerCase_ShowsTodaysWord`; `AnAttemptStoredAsOutcomeAndError_ShowsTheOldString`; `TheDiagramAndTheTree_ReadEitherStatus`; `AComputedRow_IsNotCalledModelDerived` and the reverse; `ARenderSubRow_ReadsItsRunFlag`; `TheLineForADeliverableThatCouldNotBeChecked_NamesItsTitle`, on both fixtures; `ARailRowStoredAsCompleted_InLowerCase_ShowsTodaysWord` (a render of `RunView31` with a `RowFinished` as the event gives it and one as `RunRail31.StatusOf` reads it from a listed row, each in both spellings, all five words: the rail shows 31's word); `ADeliverablesHeading_OnCreate_IsItsTitle`, on both fixtures; `AFailuresKind_IsKnown_InEitherSpelling` (`ModelFailure31.KindOf` on a row with `server_error` and on one with `server-error` answers `server-error`, and `redirected` answers itself).
- [ ] **Step 2:** Implement. **Earlier plans' Web tests that must stay green here, unchanged:** `plan-02`'s `ALoopOverData_ShowsItsTitleAndPosition`; `plan-16`'s test that a `detect` row is never called computed from model text; `plan-22`'s `ARowWithLeaves_OpensInHistory`; `plan-28`'s two R662 render tests; `plan-13`'s browser test of `RunView31` on a 32 job; `plan-15`'s `ARedirectedFailure_HasItsWords`. A change in any is a **block**.
- [ ] **Step 3:** `dotnet test tests/Consultologist.Web.Tests`; the suite. Commit.

### Task 5: The switch

**Files:**
- Engine: `RecordNames32.On` set to `true`, the one edit of the switch (the V32 runner, starter and sealer already pass `RecordNames32.Current`, Task 2); the mapping code `plan-02` left in `V32/Run/RecordRows.cs` deleted; the row writer's respelling of a delivery word (D7, R926). The V32 delivery code that compares a delivery word is not changed.
- Api: `src/Consultologist.Api/V32/RecordRoutes.cs` (`OfferedText` tests `completed`); every other V32 Api file that reads a row or a header by member name (the builder lists each: the sealer, `StoredRunRecorder`, the diagram's model). `Jobs/ConsultGenerationState.cs` is not edited here: its three 32 arms were written in Task 2 and come on with the constant.
- Pins: the provenance and package-format submodules. `tests/Fixtures/V32Names/_contracts/` is deleted, and the order tests read the pinned contract; `TheContractCopy_IsGone` holds it.
- Tests and data: `tests/V32Run/Golden/*.record.json` and every golden that holds a row; the copied `tests/V32Engine/RecordRoutesTests.cs` where it pins `"Completed"`; `tests/Consultologist.Web.E2E.Tests/Fixtures32.cs`.

**The conformance families that move:** `compiled-documents` (the placement site, in the example package with a folder macro only), exported with `CONFORMANCE_EXPORT_V32`, pushed and re-pinned; the provenance contract's record examples.

**Earlier plans' tests this task turns, each named:**
- `plan-07`'s tests that pin a row's status, and its header goldens (`previous_run`, the header's `status`);
- `plan-13`'s `AnAgentRow_ShowsItsAgentAndVersion`;
- `plan-15`'s and `plan-16`'s row tests that pin a failure kind, and the failure kinds `plan-15` wrote into `Fixtures32` as the engine wrote them then (`not-found` becomes `not_found`; `redirected` stays);
- this plan's own `TheThree32Arms_WriteTodaysBytes_WhileTheConstantIsOff` (Task 2), which is deleted: `TheHeadersStatus_IsLowerCase_ForA32Job` replaces it;
- `plan-17`'s, `plan-22`'s, `plan-25`'s and `plan-28`'s row goldens;
- `plan-25`'s decision ids on a folder macro, and `plan-28`'s diagram keys on one;
- the copied `RecordRoutesTests` that pin `"Completed"`;
- every copied 31 test in `tests/V32Run/` and `tests/V32Engine/` that names a renamed member. The builder lists them in the pull request.

- [ ] **Step 1:** Failing tests: *Review Focus* 1, 2 and 5; `AStoredPlanWithTheOldFolderSite_IsRefusedAtAJobsStart` (R877: a stored `resolve.json` with `macro-folder.<id>` is not loaded, no node runs, and the job's failure is the publish-again sentence); `ARecordInTheOldNames_IsStillDrawn_ByHistory`; `TheSealedBytes_HashToRecordHash`; `TheHeadersStatus_IsLowerCase_ForA32Job`; `TheHeaderOfARunningJob_CanBeRead` (the 32 arm of `ToRecordHeader` on a `Running` job does not throw, D8); `TheRowFinishedEvent_CarriesTheStoredRowsWord` (for a 32 job the event's `status` is `completed`, for a 31 job `Completed`, and no shared file changed for it); `CreatesRail_ShowsTodaysWords_ForA32Job`, a browser test on `Fixtures32`.
- [ ] **Step 2:** Move the pins; switch; regenerate; export conformance; read the diff. **What moves:** every row and decision of every 32 record golden; every 32 header golden (`status`, and `previous_run` where an input came from an earlier run); every `recordHash`; `resolveHash` and `lockHash` of a package with a folder macro; the `status` of a 32 job's `row-finished` event. **What must not move:** any `inputHash`, `outputHash`, `composedHash`, `formatHash`, `typeHash` or `sentFormatHash`; any prompt; any 31 golden; `sent-before.json`; the Api's job response for any job, its `Inputs` included; any other event. Anything else is a **block**.
- [ ] **Step 3:** Documents: `package-format-v32/index.md`, `engine-v32.md`. Full suite; `.github/scripts/run-e2e.sh`. Open the pull request into `m40-build`, listing the Web's changed lines one by one, the counts on 32's goldens, and the two owner actions.

---

## Not in this plan, and carried

- **`plan-31-kept-values.md`:** the author's mark, an input's `leaves`, `whole` and `equalsDefault`, telemetry.
- **`plan-32-rerun-comparison.md`:** `rerunOfJobId` and the comparison.
- **Area 16:** the `events` log, release, the recorded copy, "Download record" as a zip, the log on account closure (part 08 § 9).
- **Area 17:** a delivery row's `bodyHash` and `attachments` (R188). The delivery values are already respelled here.
- **Slice 6:** the list of anything outside the engine that reads the record (R60): this plan adds the Web's two maps and the provenance contract to it. The bulk publish door republishes with `macro_folder`.
- **Milestone 41:** History's line for a row's `format`, `limits` and `empty` (R25).
- **Not built by any plan, and noted:** an entry's own retry numbers (R490), which `limits` is ready for.

## Verification (end to end)

1. The suite and `.github/scripts/run-e2e.sh` are green after the switch.
2. `A32Record_HoldsNoneOfThe31Names`, `A31Record_IsAsItWas`, `SharedRecordTests.A31Header_IsByteEqualToTodays` and the Web's `RecordNames31Tests` pass.
3. On dev, after the owner's deploy and the two owner actions: a fictional job's downloaded record holds the new names, and History shows its titles, statuses, loops and a delivery attempt's error; Create's run rail shows `Completed` for its rows, as it does for a 31 job, and a deliverable's heading is its title.

## Not verified while planning (the builder reports, and stops where noted)

- Everything on 32's shape. The counts are on 31's goldens.
- Which V32 Api files read a row by member name. A reader outside the engine, the Api and the Web that this plan did not foresee is a **block**.
- How many copied 31 tests pin a renamed member.
- Whether `lock.json` holds a reference that moves `lockHash` at every pin, which would widen the list of what moves. `plan-31`'s switch says no fixture's `lockHash` may move "beyond what a pin's own move changes", so the two plans agree whatever the answer.
- How the copied V32 plan reader words the failure of a plan it cannot build. At 31 it is the hash-mismatch sentence, and 31's reader cannot tell an old-spelling site from any other unreadable entry (read, `V31/Run/RunPlan.cs`, `Placements`). R877 needs the publish-again sentence for this case, so under `As32` the V32 reader names the old root by its prefix `macro-folder.` (Task 3). Not read: where in the copied reader, as plans 24 to 29 leave it, the refusals of a stored plan stand; this one goes beside them.
- Whether the Api-side diagram and account closure read a status word; only the Web's `RunDiagram31.cs` and `DiagramModel.Uses.cs:149` were read.
- `names.md` at source beyond a search.

## Revisions (2026-12-26, after the owner's rulings and the independent review)

| Finding or ruling | Handled |
|---|---|
| R669 | The area is three plans; this is the first |
| R670 | The delivery values are in this plan's table and D7 |
| R671, R692; findings 9 and 24 | The Web's reader is Task 4, before the switch: a names map and a values map; the four views' lines are listed; earlier plans' Web tests are named |
| R672; finding 2 | The header's `status` is in the table, D8, the shared-code list and a test |
| Finding 10 | The entity, the response and events keep the shared words; `History.razor` does not change |
| Finding 11 | "It still opens" is dropped; `OfferedText` tests `completed`; Owner action 2 |
| Finding 12 | The claim about `engine_version` on an old-names source is removed (it was Part C's) |
| Finding 20 | The 99 statuses are stated as 93 on rows and 6 header statuses |
| Finding 21 | `PlanRunner.Placements.cs` and `RunPlan.cs` are in Task 3; a run test for both values of the parameter; Owner action 1 |
| Finding 22 | The lines about `IdenticalTo31Tests` and a name map are removed; only the mapping code in `RecordRows.cs` is deleted |
| Finding 23 | Every shared-code change is listed, with how an arm is off before the switch and the guard test |
| Finding 26 | The two owner actions |

## Revisions (2026-12-27, after the second independent read; the area's points are R852 to R854)

| Finding | Handled |
|---|---|
| 8 | The sentence that this plan adds no log line holding a hash |
| 9 | The member-order tests read a test-only copy of the pushed lists until the pin, then the pinned contract; `RecordNames32.On` is read in one place and set by no test |
| 11 | `RecordView31.razor:268` is in Task 4, with a test; the count of places is eleven; `OriginOf` and `DocumentMembers` take a `RecordNames` value |

## Revisions (2026-12-27, after the third independent read)

| Finding or ruling | Handled |
|---|---|
| Finding 7; R877 | A stored plan with `macro-folder` is refused at a job's start and never read as "not placed": the bullet, Owner action 1, what `PlacementSites.Roots(As32)` holds, a fact row on 31's plan reader, and a test in Task 5 |
| Finding 8 | `RecordWords.Status` knows all eight entity words, with a reflection test; a header can be read on a running job (D8), which `plan-32`'s activity does |
| Finding 15 | `RecordNames` and `PlacementSites` are public, so `RunDecision.ToJson(RecordNames)` compiles; the parameterless `ToJson()` stays |
| Finding 17 | Then not decided; since ruled by R926 (the next row but one). D7 no longer states two ways |
| Finding 18; R907 | D6 says five views and six lines; R692 covers `RecordView31`'s line |
| Finding 22, first point | The unverified line on `lockHash` is made to agree with `plan-31`'s switch |
| R926 | Ruled after the revision: the delivery words are respelled only where a row is written; in memory and in the entity's progress keys they stay the shared words; D7, the switch's file list and the *Not verified* line follow |

## Revisions (2026-12-28, after the fourth independent read)

| Finding or ruling | Handled |
|---|---|
| Finding 2; R959 | History shows today's words for a respelled value until Milestone 41: each values function answers 31's word, `Row31.Text` applies it for `status`, `result` and a failure's `kind`, `AttemptKind` answers the 31 string; three render tests, one on `DeliveryRow31` |
| Finding 7 | The fact rows separate a delivery's result words, an attempt's outcome (built at `DeliveryRunner.cs:218-219`) and a row's reason (a sentence, `Delivery.cs:214-224`); the reason is left whole; `RecordWords.DeliveryAttempt` is its own function |
| Area 16's finding 2 | `DeliveryRow.ToJson(RecordNames)` is the one writer of a delivery's members and `DeliveryRow.DeliveryStruct(RecordNames)` is what a log entry's `delivery` holds, so a delivery struct is respelled wherever it is written |
| Finding 8 | `RecordNames32` has a file, an access level and a `Current` value; the three shared arms are written in Task 2 behind the constant, and the switch is one edit |
| Finding 13 | Owner action 1 says dev is drained before the switch's deploy |
| Finding 14 | The Revisions row for finding 17 is marked as overtaken; the leftover *Not verified* line is removed; `ConsultGenerationState.cs:2677`; one wording for the old folder site ("fails when its plan is loaded, before any node runs") |
| Finding 14, two line numbers | Not applied: `OriginOf` is at `ConsultGenerationState.cs:2751` and `DocumentMembers` at `:2769` today, as the plan says |
| Cross-plan pass after the fourth read (2026-12-28) | A `computed` or `call` row's `empty` asks `EmptyValue.IsEmpty` again, since `plan-20`'s `ComputedEmpty.Decide` answers `Keep` in two cases |

## Revisions (2027-01-02, after the fifth read)

| Finding or ruling | Handled |
|---|---|
| Finding 30.1; R1032 | Create's run rail shows today's words for a 32 job: `RunRail31.Build` maps a node row's status, and `RunView31.razor`'s `LabelOf` reads `title` then `label`. The constraint on events is corrected for `row-finished`. Two fact rows, D6, Task 4's files, table and counts (seven lines in six views), three tests, a browser test at the switch. Opened: `Shared/Create31/RunView31.razor`; `RunRail31.cs`; `ConsultGenerationTransport.cs` (`StatusOf`); `Consults.razor` |
| Finding 30.2; R1032 | `RecordInputs` is named: it takes the `RecordNames` value and hands it on; the job response's call passes `As31`; the response test asserts `modelDerived`. Opened: `ConsultGenerationState.cs` |
| Finding 30.3 | `Inputs31.razor`'s line reads the job response's `Inputs`; the row says so |
| Finding 30.4 | A failure's kind is mapped in `ModelFailure31.KindOf`, not in `Row31.Text`. Opened: `ModelFailure31.cs` |
| Finding 30.5 | `Banners31.cs`, `RunDiagram31.cs` and `NodeTree31.cs` need no edit once `Row31.Text` maps |
| Finding 30.6 | The V32 plan reader names the old root `macro-folder.` with its own sentence; the block is gone; the draft is in Task 1. Opened: `V31/Run/RunPlan.cs` |
| Finding 30.7 | This plan's own `TheThree32Arms_WriteTodaysBytes_WhileTheConstantIsOff` is deleted at the switch |
| `report-13-16` and `report-04-08`, outside their groups | The failure kinds are listed in full, eleven with `plan-15`'s `redirected`; each is respelled once, where a row is written, and no constant is renamed; two tests, and `Fixtures32`'s kinds turn at the switch |
| R1012 | The area id is `15`, the area's own: this is its first plan |
