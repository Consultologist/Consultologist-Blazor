# specVersion 32 the Web's corpus and proof Implementation Plan (Milestone 40, area 19b: the second pull request of area 19)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 19 in one plan. The owner ruled its eleven points (R787 to R797), and R787 cut the area into two pull requests; this is the second. An independent reviewer, who did not write the draft, then read it against the sources; its findings are applied, and the owner ruled the five points it raised (R798 to R802) and three the revision left (R807 to R809). A second independent reader, who wrote no plan and saw no earlier review, read this plan on 2026-12-27; its findings are applied, and the owner ruled its points (R865 to R868, then R882). A third independent reader read this plan the same day; its findings are applied, and the owner ruled its points (R909, R910). A fourth independent reader read this plan on 2026-12-28; its findings are applied, and the owner ruled its points (R937 to R939). A fifth independent reader read this plan on 2027-01-02; its findings are applied, and the owner ruled its points (R1042, R1047), with the area's id (R1012). The five sections *Revisions* at the end list what changed.

## Context

Area 19 is "Create and History at 32" (`milestone-size.md`, row 19; slice 6, #1610), in two pull requests (R787): `plan-42-picker-check-and-notes.md`, and this plan.

Plans 01 to 38 each proved their own Web change on a hand-made fixture, and each said "expected: pass with no change to the Web". No plan lays them together. **This plan is the proof that the Web holds over every fixture at once:** a corpus of the 25 fixtures at 32, made by the engine's own tests and kept in the repository (R792), and Web tests that open every package, draw every Create, open every record, check every record in the browser, and find no screen that says 31 (R793).

The build is run by factoryctl into `m40-build`, as area `19b` on branch `m40-area-19b`, after `plan-42`'s area `19` (R1012: the second plan of an area takes the area's id with a `b`). The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Not this plan's:** any new behaviour of the Web (`plan-42`); every History line R25 leaves to Milestone 41; the Profile card's letter preview (area 20, R757); applying the ruled wordings (area 20, R760); a run on dev (the owner's agent, R771).

**Goal:** one command proves that the Web opens, draws and checks every 32 fixture's package and record, from files in the repository that the engine's own tests make and guard.

**Architecture:** one engine test class writes six files for each fixture into a golden folder beside the engine's other 32 goldens, under `GOLDEN_UPDATE_V32=1`, and otherwise compares and fails. The Web's bUnit project and the browser project link that folder, as they link 31's goldens today. The record's header and the job answer come from one fictional job state, which only the job entity's own operations write (R1042), through the engine's own code, and the record holds the delivery rows 32's delivery runner writes on a fake host (R939). Eight bUnit tests run over all 25; the browser tests read two fixtures from the same folder. Every test that draws a 32 job's History gives the page an empty log (R910).

**Tech Stack:** xUnit, bUnit, Playwright browser tests (`.github/scripts/run-e2e.sh`, run and never edited). No new package.

**Spec:** `design-32/08-record-and-patient-data.md` § 11; `design-32/09-migration-and-switch.md` §§ 3, 7; `design-rulings.md` R25, R404, R662, R751, R792, R793, R795, R802, R807 to R809, R867, R909 (which replaces R882 and the scenario half of R868), R910, R918, R919, R937 (the captures are 30's; what a 32 scenario file pins), R938 (`edge-flag`), R939 (the record's header, the job file and the delivery rows); `plan-01-scaffold.md` (D13); `plan-35-release-and-log-screens.md` (a 32 job's page reads a log); `plan-30-record-names.md` (D8, the header's 32 arm); `plan-37-delivery-row-and-messages.md` (32's delivery runner); `plan-38-grid-tables.md` ("The Web's three call sites"); `plan-39-last-steps-and-proof.md` (the scenario table, the 32 copies of the scenarios, and the offline run of every fixture); `plan-42-picker-check-and-notes.md`; `plan-01-scaffold.md`, D4 (V32 calls the shared job entity's operations under their 31 names); `plan-19-concept-nodes-replaced.md`, Global Constraints (an invented concept id). Also `design-rulings.md`, R969, R1012, R1042 (the fictional job state is written only by the entity's own operations) and R1047 (its one exception, the clock members).

## Facts

| Fact | Basis |
|---|---|
| 25 fixtures, as folders of `tests/Fixtures/ByteEquivalence/migrated/` (`test/general` among them) | counted |
| Goldens are written when `GOLDEN_UPDATE_V31=1`, and a missing golden fails with a sentence; it never skips | read, `tests/V31Diagram/DiagramGoldenTests.cs:29-36` |
| 32's goldens regenerate with `GOLDEN_UPDATE_V32=1`, in V32's own folders | read, `plan-01-scaffold.md`, D13 |
| The Web's test project links the engine's goldens; so does the browser project. No engine test writes into either project's folder | read, `tests/Consultologist.Web.Tests/Consultologist.Web.Tests.csproj:35`; `tests/Consultologist.Web.E2E.Tests/Consultologist.Web.E2E.Tests.csproj:32, 38` |
| The browser's check gives no true line for a deliverable whose text it was not given | read, `Web/Services/Provenance/V31/RecordCheck31.cs:82-85, 99-103` |
| The check is green only when something was compared and nothing failed | read, the same file, `:112` |
| The job answer is built from the durable entity's state, which an offline run does not have. The state is a public class with setters, and builds both the answer (`ToResponse()`) and the record's header (`ToRecordHeader()`, 28 members at 31) | read, `ConsultGenerationTransport.cs:944-996`; `Jobs/ConsultGenerationState.cs:2166, 2661-2699, 2792` |
| **A real job's state is filled by the entity's operations,** in this order: `Initialize`, `RecordV31Header` (twice: the second call carries `versionsRan` and the run facts), `MarkRunning`, `RecordV31Rows` for each round of rows, `FinalizeJob`, `RecordV31Seal`. The seal sets three members together: `RecordHash`, `RecordBytes`, `RecordRows`. V32 calls the same shared operations under the same names | read by the fifth reader and again by the reviser, `Jobs/ConsultGenerationState.cs` (`ConsultGenerationJobEntity`); `plan-01-scaffold.md`, D4 |
| The entity is built in a test over substitute stores, and its state is reached by reflection. 31's harness **seeds** that state by hand before a run (`ConsultGenerationJobState.Create`, then setters) | read, `tests/V31Engine/V31Job.cs` (the constructor) |
| The start's `Initialize` is built in a private method of the starter that takes a `ConsultGenerationRequest`; `FixtureRun.Request` is an `OfflineRequest`, whose inputs are read forms. The starter's `EffectiveInputHash(readForms)` is `internal static`. Each input's own hash is one line of the start: `CanonicalJson.Hash` of the read form's `value` | read, `V31/V31JobStarter.cs` (`Header`, `EffectiveInputHash`, and the `InputHashes` line of `StartAsync`) |
| **The header holds seven members of the engine and its contracts:** `engineCommit`, `engineRelease`, `apiHost`, `packageFormatRef`, `provenanceRef`, `formatsRef`, `catalogRef`. A real start takes them from the build and the vendored contracts, and hands them to `Initialize`, which writes each once | read, `ConsultGenerationState.cs` (`ToRecordHeader`, `Seed`); `V31JobStarter.cs` (`Header`) |
| The engine's other goldens hold a fixed test toolchain, not the vendored contract's version: `"package-format@v2026.12.1"` while the vendored file says `v2026.12.2` | read by the fifth reader, `tests/V31Resolve/CompiledGoldenTests.cs` (`Toolchain Fixed`) |
| **The entity reads the wall clock itself for three kinds of time, and no operation takes them as an input:** `createdAtUtc` (`ConsultGenerationJobState.Create`, called by `Initialize`), `completedAtUtc` (`FinalizeJob`) and the time of each History event the job answer carries. A fourth member follows the first: `Initialize` copies `decidedAtUtc` from `createdAtUtc` for a job that does not start deciding (`Seed`), and the job answer carries it (R1050). `startedAtUtc` is different: the header's operation takes it as an input and writes it once | read by the reviser, 2027-01-02, `ConsultGenerationState.cs` (`Create`, `FinalizeJob`, `MarkRunning`, `RecordV31Header`, `ToResponse`) |
| At 32 a pin of a concept node is dropped from the scenario and the nodes that replace it take generated replies; an id those plans invent starts `999` and fails SNOMED's check digit | read, `plan-39-last-steps-and-proof.md`, "The fixtures' scenarios at 32"; `plan-19-concept-nodes-replaced.md`, Global Constraints; `plan-16-detect.md`, D13 |
| **Nine** real SNOMED CT ids are in the public fixtures already, not two (R867). Two are in what a run reads: `44054006` in 21 files and `372567009` in 20, under `captures/` and `scenarios/` of `composer-gates` and `example-v12-constructs`. Seven more are only in `renderers/concept-renderers.json`: `73211009`, `75367002`, `254837009`, `195967001`, `87522002`, `404684003`, `38341003`; that file also holds `44054006` | counted by script over `tests/Fixtures/ByteEquivalence/` |
| The concept renderers print a concept inside text as "<term> - <id>", as in "Diabetes mellitus (disorder) - 73211009" | read, `renderers/concept-renderers.json:54-55` |
| A stub reply holds an all-digit run that is not a concept id, as in "Stub reply for section_draft:overview (41745024)." | read, `captures/example-problem-list/default.json:21` |
| The 25 fixtures have 88 scenario files between them; 20 fixtures have more than one, and 11 have no `default.json` | counted by script over `scenarios/` (the second reader counted 85 and 19) |
| History's rows each carry `id="row-<key>"`: node, check, deliverable, delivery and decision rows | read, `Web/Shared/History31/NodeRow31.razor:15`, `CheckRow31.razor:13`, `DeliverableRow31.razor:17`, `DeliveryRow31.razor:11`, `Decision31.razor:9` |
| A decision row and a delivery row have no title of their own | read by the second reader, the same two files |
| No record or row schema exists in either contract, and plans 01 to 42 add only the event's | read by the reviewer |
| Create's markup holds `input31__…` class names, and Help's holds `applies-31-note` | read, `Web/Shared/Create31/Input31.razor`; `Web/Pages/Help.razor:89` |
| `plan-38` makes two call sites pass the job's or the package's own version to the preview | read, `plan-38-grid-tables.md`, "The Web's three call sites (R751)" and D10 |
| `plan-39` lists the run diagram and the Markdown preview on 32 for area 19 | read, `plan-39-last-steps-and-proof.md`, "What outside the engine reads the format (R60)", the row for the Web |
| **A row's body is in the markup only while the row is open.** The decisions and the child rows of a node row are inside that body, and nothing is open when the page is first drawn. So a loop's item rows, an inner node's row and every decision are absent until each ancestor is opened | read, `Web/Shared/History31/NodeRow31.razor:44`, `:148-164`; `Disclosure31.cs` |
| Opening a row asks the row route for its text | read, `Web/Shared/History31/DisclosureRow31.cs:44-63` |
| **The run diagram is the package's drawing with an overlay:** no box, frame or edge is added, removed or renamed. A loop's item rows share one box, which shows a tally; a decision and a delivery row have no box | read, `Web/Services/Provenance/V31/RunDiagram31.cs:9-31` |
| `example-v12-constructs`' `default` scenario ends `Failed` with both deliverables failed and no text; its description says so. `followup-chosen`, the first by name that composes, ends `Completed` with 2 of 2 composed | read, `captures/example-v12-constructs/default.json`, `followup-chosen.json`; `scenarios/example-v12-constructs/default.json` |
| **The files under `captures/` are 30's output,** held in 31's fixture set (R937 corrects "31's captures" in R909 and R919). By them, R909's rule gives a scenario that composes at least one deliverable for every one of the 25: the 13 other fixtures with a `default` compose on it, and each of the 11 with none composes on its first by name | counted by script over `captures/`, 2026-12-27 and again 2026-12-28; `tests/Fixtures/ByteEquivalence/README.md` |
| **`edge-flag`'s one scenario, `reply-does-not-fit`, completes at 30 and fails at 31,** with `deliverable.note` not composed. Part 04 keeps `retry` then fail at 32. So its 32 record holds no composed deliverable | read, `tests/V31Migration/EdgeCasePackagesTests.cs:451-453`; the fourth read of area 18 |
| `plan-35` makes `RecordView31` draw the log for a 32 job, and says any render test that builds a 32 job must give the page a log, empty where the test has none | read, `plan-35-release-and-log-screens.md`, Task 3 ("The switch") and its "Earlier plans' tests this task turns" |
| `plan-37` records a failed job's message and each delivery's hashes as `delivery` entries in the log; an offline run sends nothing | read, `plan-37-delivery-row-and-messages.md`, "The hashes" and "A failed 32 job's message" |
| `test/general` is a nested fixture name: its folder is `test/general/` | read, `tests/Fixtures/ByteEquivalence/migrated/test/general/` |
| Two of the named scenarios pin an un-numbered marker, which `plan-28` makes a fault at 32: `edge-missing-marker`'s `reply-holds-macro` and `edge-unruled-whitespace`'s `default`. They also pin a key `plan-26` re-keys | read by area 14's third reader, `scenarios/` and `plan-28-numbered-placements.md`; not re-read here |
| The 31 fixtures weigh 329 KB as packages, 874 KB as captures and 109 KB as scenarios; six 31 record goldens average 18.7 KB | measured by the reviewer |
| **An offline run's result holds no delivery row and no header.** `OfflineResult` has `Rows`, `Decisions`, `Deliverables`, `Prompts`, `Renders` and `Outputs`; the run never calls the delivery runner | read, `V31/Harness/OfflineRun.cs:64-76` |
| 31's record goldens get their delivery rows another way: a `ListRecorder`, then `DeliveryRunner` on the test project's `FakeDeliveryHost` over the run's deliverables. Their header is a four-member test header | read, `tests/V31Run/RecordRuns.cs:18-24, 76-88` |
| The record document holds no `recordHash`; the hash is of the record's bytes | read by the fourth reader, `V31/Run/RecordDocument.cs`; `RecordRoutesTests.cs:50` reads it from the state |
| A row's settled text is on the run's row (`RunRow.Text`: `content`, `value`, `itemName`, `spots`, `uncovered`, `untested`); an agent row's sent prompt is in `Result.Prompts`, by row key | read by the fourth reader, `V31/Run/IRunRecorder.cs:37-45`; `OfflineRun.cs:67` |
| The row route answers an object for a row's text, `RecordRowText(Key, Section, Row, Text, TextDeleted)`, whose `Text` is what `RecordRoutes.OfferedText(section, row, text)` gives (`internal static`; the Api's tests see internals) | read, `Web/Services/AI/AIEndpointService.cs:686`; `Api/V31/RecordRoutes.cs:167` |
| The rows listing is four lines inside the route's function (`{ key, section, row }`, ordered by key); there is no separate "rows builder" | read, `Api/V31/RecordRoutes.cs:65-75` |
| The engine's tests already hold a 31 job end to end, with a real entity, real row and text stores and the real sealer (`V31Job`), and `plan-01` copies that folder. R807 was ruled without this fact; R939 keeps R807's cost and does not use the harness | read, `tests/V31Engine/V31Job.cs:21-31`; R939 |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md`, `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen** in the format library and the Api (`tests/V31FrozenTests.cs`). Every existing Web test stays green unchanged.
- **The corpus is fictional and holds nothing licensed beyond the two ids of R802 and R867.** An invented id in `plan-19`'s form is not licensed content and may be in it. It is made only from a fixture's own files, its test inputs and its stub replies, by the engine's offline run. No patient text, no address, no token, no real account id.
- **The scenario files under `tests/Fixtures/ByteEquivalence/scenarios/` are 31's and are not edited.** A scenario is run at 32 from the 32 copy `plan-39` makes of it, with numbered markers and `plan-26`'s keys.
- **A test never skips for a missing file.** A missing corpus file fails with a sentence that names the variable (`AGENTS.md`, the trap of #1229).
- **What a builder may fix in the Web** when a proof fails is only a crash, a false statement on screen, or a wrongly blocked Start, each listed in the pull request. Anything else is a **block** (R795).
- **Every sentence this plan adds is a draft** and is appended to `plan-41`'s list in the task that adds it (R760). None is planned.
- Commits are signed by the build user's key; nothing is merged, tagged, released or deployed by the session (`plan-03`'s Global Constraints).
- Every task ends with `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` green (R331, R332). Commit subjects as the runbook gives them.

## What is built

### 1. The corpus (R792)

`tests/V32WebCorpus/WebCorpusGoldenTests.cs`, in the engine's test project, makes for each of the 25 fixtures at 32 a folder `tests/V32WebCorpus/Golden/<fixture>/` with six files. A nested fixture name keeps its path: `test/general` is `Golden/test/general/`, `Corpus32.Of("test/general")` reads it, and the folder-list test compares names with their path.

| File | Holds | Made from |
|---|---|---|
| `description.json` | the package description the Api answers, which Create reads | the code the description route uses, on the published fixture |
| `content.json` | the content answer Templates reads, its manifest and `resolve.json` inside it | the code the content route uses |
| `record.json` | the sealed record's bytes | `CorpusJob.RecordOf` on the run `FixtureScenarios.RunAsync` makes, with the fixture's stub replies: the header is the fictional job state's own `ToRecordHeader()`, and the rows are the run's rows and decisions and the delivery rows 32's runner writes on a fake host (R939) |
| `rows.json` | the rows answer History reads | the listing the rows route makes (`{ key, section, row }`, ordered by key), over the same rows `record.json` holds, the delivery rows among them |
| `texts.json` | **for each row key the run holds a text for, the object the row route answers as that row's text** (R910): what V32's `RecordRoutes.OfferedText(section, row, text)` gives, with `text` the run's `RunRow.Text` for that row and, on an agent row, `sent` from `Result.Prompts`. A deliverable row's object holds its composed `content`. All of it is stub text or text the engine composed from it | that run's rows and prompts, through `OfferedText` |
| `job.json` | the job answer | **the fictional job state's own `ToResponse()`** (R939), written with the serialiser the worker uses. An offline run has no durable entity, so the test builds one (`CorpusJob.StateOf`) and runs its operations itself, with no host (R1042) |

- **One named scenario for each fixture, by one rule for all 25** (R909, which replaces R882 and the scenario half of R868): **`default` where it composes a deliverable, otherwise the first scenario by ordinal name that does.** `record.json`, `rows.json` and `texts.json` come from one run of that scenario.
- **The table has one home, and it is `plan-39`'s,** since `plan-39`'s walk over the fixtures is built first and needs it: the constant `FixtureScenarios.Table` in `tests/V32Scaffold/FixtureScenarios.cs` (an earlier text of this plan kept a table of its own in `WebCorpusGoldenTests`; that one is withdrawn). This plan keeps no second copy. `WebCorpusGoldenTests` reads that constant, and runs each scenario through `plan-39`'s helper `FixtureScenarios.RunAsync(string fixture) : Task<FixtureRun>`, which reads the 32 copy of the scenario file, `tests/Fixtures/V32Scenarios/<fixture>.json`.
- **The record is assembled here, not by the helper (R939, refining R807).** `FixtureRun(Published, Plan, Request, Result)` holds the run and no record (`plan-39`, *The helper `plan-43` calls*), and `Result` holds no header and no delivery row (*Facts*). `CorpusJob` makes both, in three steps:
  1. **The delivery rows.** `CorpusJob.DeliveredAsync(FixtureRun)` drives V32's `DeliveryRunner` on the test project's fake delivery host over `Result.Deliverables`, with a list recorder, as 31's record goldens do (`tests/V31Run/RecordRuns.cs`, `Delivered`). It is run for a completed run only; a run that failed (`edge-flag`) delivers nothing, as a failed job does. The V32 copy of `FakeDeliveryHost` and `ListRecorder` is `plan-01`'s (`tests/V32Run`).
  2. **One fictional job state, written only by the entity's own operations (R1042, R969).** `CorpusJob.StateOf(FixtureRun, deliveries) : ConsultGenerationJobState` builds a real `ConsultGenerationJobEntity` over substitute stores, as `tests/V32Engine/V32Job.cs` (`plan-01`'s copy of `V31Job`) builds one, and fills its state **only by calling the entity's operations, in a job's order:**
     1. `Initialize`, with a `ConsultGenerationJobInitialize` the test writes: the fixed fictional job id and account id; the package's reference; spec version 32 (from which the entity stamps storage 13); the package's title and tags from `Plan`; each input's origin as `Request` gives it; **`EffectiveInputHash` from the V32 starter's own `internal static EffectiveInputHash`** over `Request`'s read forms, and each input's hash by the library function the V32 starter's own line calls for it (at 31, `CanonicalJson.Hash` of the read form's `value`); and the seven engine members as fixed fictional values (below).
     2. The header's two calls (`RecordV31Header`, the shared operation V32 calls, `plan-01` D4): the first with `resolveHash` and `lockHash` from `Published`, the limits the run used and the fixed fictional start time; the second with `versionsRan`, built from the fixed test toolchain (below), and the run facts.
     3. `MarkRunning`.
     4. The rows' recording (`RecordV31Rows`): the key and state of each row and decision of `Result` and of each delivery row of step 1, with the tokens, in the order recorded. So the progress members (row count, decision count, row states, token sums) are counted by the engine's code and not by the test's.
     5. `FinalizeJob`, with the status the run ended with.
     6. `RecordV31Seal`, in step 3 below.

     **The test writes each operation's input and never a member of the state, with the one exception R1047 rules, the clock members (below).** Outside `FixClock`, `CorpusJob` calls no setter of `ConsultGenerationJobState`, writes no member as raw JSON, and does not seed the state as `V31Job`'s constructor does (`Create` and setters, then reflection to put it in the entity): that part of the harness is not copied. The state is only **read** from the entity by reflection, after the operations.
  3. **The record and the job file, from that one state.** `CorpusJob.RecordOf(FixtureRun) : string` is V32's `RecordDocument.Assemble` over `state.ToRecordHeader()` (its 32 arm, `plan-30` D8), read after `FinalizeJob`, and `RecordDocument.Of` of each row and decision of `Result` and each delivery row of step 1. The job is then sealed by the entity's own `RecordV31Seal`, given the hash of those bytes, their length in bytes and the row count, which sets `RecordHash`, `RecordBytes` and `RecordRows` together, as a sealed job holds them. `job.json` is `state.ToResponse()`, read after the seal. Both are in the engine's shapes and agree by construction.
- **The engine's own members are fixed fictional values (D13).** The state's seven engine members (`engineCommit`, `engineRelease`, `apiHost`, `packageFormatRef`, `provenanceRef`, `formatsRef`, `catalogRef`) and the toolchain behind `versionsRan` are constants written in `CorpusJob` and handed to `Initialize` and to the header's second call. They are never read from the running build or from a vendored contract. Otherwise the corpus's bytes would move at every commit, and again when the owner moves a pin by hand at the switch (`plan-46`'s runbook, the steps that move the contracts' pins), where no session is there to remake 150 files. The engine's other 32 goldens fix their toolchain the same way (*Facts*). Each constant is plainly fictional: a commit of forty zeros, a release and refs that name no real tag, and a host under `.invalid`.
- **The one exception to R1042: the clock members (R1047).** `startedAtUtc` is fixed, since the header's operation takes it. The entity reads the wall clock itself for `createdAtUtc`, `completedAtUtc` and each History event's time (*Facts*), and no operation takes them. So after the entity's operations through `FinalizeJob` have run, and before the record is assembled and the job sealed, `CorpusJob.FixClock(ConsultGenerationJobState)` sets **exactly those members** to fixed fictional values: `CreatedAtUtc`, with `DecidedAtUtc` where `Initialize` copied it from `CreatedAtUtc` (R1050), `CompletedAtUtc`, and the time of each History event, in the events' order. It sets nothing else, and it is the only place `CorpusJob` writes a member of the state. The shared entity gets no clock. `ToRecordHeader()` is read from a state so fixed: `StateOf` runs the operations through `FinalizeJob` and calls `FixClock` before `RecordOf` reads the header, and the seal's operation, run after, stamps no time (*Facts*: it sets the three sealed members). `DecidedAtUtc`, which `Initialize` copies from `CreatedAtUtc` for a job that does not start deciding (`Seed`), is set with it, to the same fixed value (R1050, extending R1047). Any other member of the header or the job answer that differs between two runs is a **block**: the builder names it and stops, and does not widen the helper.
- **How the files are written and read.** Each file is written with the serialiser the worker uses for that answer, and `Corpus32` reads it through the Web services' own reading code, not through a reader of its own. Otherwise a drift of casing between the Api and the Web would pass unseen (`AGENTS.md`, the casing trap).
- **If an operation cannot be run without a host, or a member the state needs is written by no operation's input,** that is a **block**; the builder does not write that member by hand (R969, R1042).
- **What the table holds,** as the rule gives it on 30's captures (R937):

  | Fixture | Scenario | Fixture | Scenario |
  |---|---|---|---|
  | `composer-gates` | `clinician-checks-pass` | `example-conditional-sections` | `default` |
  | `composer-macros` | `empty-body` | `example-macros` | `default` |
  | `composer-sources` | `awkward-texts` | `example-macros-warnings` | `default` |
  | `edge-answer-outside-set` | `answer-in-set` | `example-nested-note` | `default` |
  | `edge-flag` | `reply-does-not-fit` | `example-prior-letters` | `default` |
  | `edge-gated-leaf` | `branch-taken` | `example-problem-list` | `default` |
  | `edge-items-not-run` | `third-problem-not-run` | `example-structured-intake` | `default` |
  | `edge-missing-marker` | `reply-holds-macro` | `example-two-documents` | `default` |
  | `edge-no-branch` | `plan-included` | `example-v12-constructs` | **`followup-chosen`** |
  | `edge-source-no-branch` | `branch-taken` | `general` | `default` |
  | `edge-unruled-whitespace` | `default` | `test/general` | `default` |
  | `edge-unset-object` | `intake-unset` | | |
  | `example-classifier-scope` | `default` | | |
  | `example-conditional-documents` | `default` | | |

  **Read on 2026-12-27 from the stored captures, which are 30's output** (`captures/<fixture>/<scenario>.json`, a `deliverables` entry with `state: composed` and a `text`): thirteen of the fourteen fixtures with a `default` compose on it; `example-v12-constructs`' `default` fails with nothing composed, so it takes `followup-chosen`, the first by name that composes (2 of 2); each of the eleven with no `default` composes on its first by name. `composer-macros`' `empty-body` composes 10 of 11. That is 30's run. **At 31 and at 32 `edge-flag`'s one scenario fails and composes nothing** (*Facts*); every other chosen scenario is expected to compose at 32, and a test holds it.
- **A builder does not change a choice.** Where the scenario the rule names cannot be run at 32, or composes nothing at 32, that is a **block**, and the owner picks (R909). The builder does not move to the next scenario by name. The choice is made on 30's captures and confirmed at 32 (R919, as R937 words it), and the 32 files are `plan-39`'s, written by hand (R918, R937). **`edge-flag` is the one exception (R938):** its scenario composes nothing, by the fixture's own purpose, and that is no block.
- So that the check's proof is not empty, the corpus test writes down, as a floor it asserts, how many of the 25 records hold at least one composed deliverable. **By the rule and R938 it is 24:** every fixture but `edge-flag`, which is the one name in `plan-39`'s `FixtureScenarios.ComposesNothing`; the tests here read the exception from that set and name no fixture themselves. A lower number is the block above. A higher one (25) means `edge-flag` composed at 32, which is reported to the owner, since the fixture would then not show what it is for.
- **The corpus holds no log and shows no delivery entry** (R910). Nothing is sent: the delivery rows of the record come from a fake host (R939), and no log is written, so `plan-37`'s `delivery` **entries** (a failed job's message, a release's send) are never made. The record's delivery **rows** are in the corpus; the log's entries are not. Every test of this plan that draws a 32 job gives the page **an empty log**: `GetJobRecordEventsAsync` is stubbed to answer no entries, by name, and is never left to a substitute's auto-value (`AGENTS.md`, the NSubstitute trap). The log's own drawing is proved by `plan-35`'s tests, not here.
- **As goldens are:** with `GOLDEN_UPDATE_V32=1` the test writes; without it the test compares bytes and fails on a difference, and fails when a file is missing, with "…is missing: run with GOLDEN_UPDATE_V32=1, then read it."
- **The Web's test project and the browser project link the folder** (`LinkBase="Golden\V32WebCorpus"`), as line 35 of the first links 31's resolve goldens. Nothing is written into either project's folder.
- **The reader** is `Corpus32` in the Web's test project: `Corpus32.All`, `Corpus32.Of(name)`, each fixture's six files as the Web's own response types.
- **Its size is read in Task 1 and written in the pull request.** The reviewer's estimate from 31's sizes is 2.5 to 5.5 MB in about 150 files; it is not a measurement.

**What guards the corpus:**

| Test | Asserts |
|---|---|
| `TheCorpus_HoldsAll25_WithSixFilesEach` | the folder list equals the fixture list, a nested name such as `test/general` compared with its path; no file is missing or extra |
| `SixFiles_AreWhatTheEnginesCodeMakes` | the byte compare, for every file. `job.json` is compared too: it is the fictional state's `ToResponse()` and is the same at every run, since every input of the entity's operations is a fixed value or comes from the run, and the clock members are fixed by `FixClock` (R1047) |
| `TheJobFile_AndTheRecord_ComeFromOneState` | `job.json`'s spec version, storage version, job id, status, `resolveHash` and `lockHash` equal the record header's; **its `recordHash` is the hash of `record.json`'s bytes** (the record holds no such member), and the sealed size the state holds is those bytes' length and the record's row count; its row and decision counts are the record's; the job id and account id are the fixed fictional ones |
| `FixClock_ChangesTheClockMembers_AndNoOther` | on one fixture's state, serialised before and after `CorpusJob.FixClock`: `CreatedAtUtc`, `DecidedAtUtc`, `CompletedAtUtc` and each History event's time are the fixed values after it, and every other member of the state is the same as before, a History event's other members among them (R1047) |
| `NoCorpusFile_NamesTheBuildsCommit_OrAVendoredContractsVersion` | in every `record.json` and `job.json`, each of the seven engine members equals its constant in `CorpusJob`, and `versionsRan` is built from the fixed test toolchain; none equals the running build's commit or release, or the `version` of a vendored contract as the test reads it at that run (D13) |
| `NoCorpusFile_HoldsAnAddressATokenOrARealAccount` | no string of any file matches an email address, a bearer token's shape (`eyJ…`) or a JWT; every account id is the one fixed fictional id |
| `TheOnlyConceptIds_AreTheTwoAlreadyPublic` | two scans of every file, `texts.json` and each composed text inside the others among them (R802, R867). **Whole values:** every JSON string value that is 6 to 18 digits and nothing else is `44054006` or `372567009`, **or an invented id in `plan-19`'s form: it starts `999` and fails SNOMED's check digit.** **Printed ids:** inside any string value, every run of 6 to 18 digits that follows " - " (space, hyphen, space), which is how a concept renderer prints a concept, is one of the two or such an invented id. Any other id fails, with the file and the value: a real id beyond the two, and an id that starts `999` and passes the check digit. A digit run in another place, such as a stub reply's "(41745024)", is not read as a concept id |
| `TheConceptScan_FindsAPrintedId_AndPassesAStubReply` | on two hand-written strings: "Metformin - 372567009; Asthma - 195967001" fails for `195967001`; "Stub reply for x (41745024)." passes; an invented id taken from one of `plan-19`'s files passes as a whole value and printed after " - ". It shows the scan above can fail |
| `TheScenarioTable_HasItsTwentyFive_EachWithIts32Copy` | `plan-39`'s table has 25 entries, each a file that exists under `scenarios/<fixture>/` and has its 32 copy `tests/Fixtures/V32Scenarios/<fixture>.json`. For each fixture **but `edge-flag`** the run's own 32 record holds a composed deliverable; `edge-flag`'s holds none and its job's status is failed (R938). The test runs no second scenario and does not derive the rule again: no 32 copy exists of any scenario but the 25 (`plan-39`, "The fixtures' scenarios at 32"), and the rule itself is held by `plan-39`'s own tests of the table |
| `TheCorpus_HoldsComposedDeliverables_InAtLeastTheCountWritten` | the number of records with at least one composed deliverable is not below the floor the builder wrote in Task 1, which is 24 (R938) |
| `EveryComposedDeliverable_HasItsText` | for each deliverable row with a `composedHash`, `texts.json` holds an object under the row's key whose `content` hashes to it |
| `EveryRowWithAText_HasItInTheCorpus` | for each node and check row whose run held a text, `texts.json` holds under the row's key the object `OfferedText` gives for it (R910), an agent row's with its `sent`; a row the run held no text for has no entry |
| `EveryCompletedRecord_HoldsItsDeliveryRows` | for each record whose job completed, a delivery row for each destination of each deliverable the runner was given, as V32's `DeliveryRunner` writes them on the fake host (R939); `edge-flag`'s record holds none |

The fixture-text test of the draft is gone: a corpus is mostly hashes, engine sentences and composed text, none of which is a fixture's own string.

### 2. The Web's proof

Eight bUnit tests, each over all 25 fixtures unless it says otherwise.

**What the page is given in every one of them:** the corpus's job, rows and record; **an empty log** (R910); and, for the row route `GetJobRowAsync`, **a `RecordRowText` whose `Text` is the row's object from `texts.json` where the corpus holds one, and the route's "not available" answer where it holds none.** Each is stubbed by name.

| Test | Proves |
|---|---|
| `EveryFixture_OpensInTemplates_ReadOnly` | the package view draws with its publish report and its diagram; nothing throws; no edit control is enabled |
| `EveryFixture_DrawsOnCreate` | every input has a widget or the "cannot be filled in here" sentence; Start is blocked exactly where an input is unsupported or a required one is empty; a default is shown (R404) |
| `EveryFixturesRecord_OpensInHistory` | nothing throws, and **every row of the record is drawn once every row is open.** The test first opens every row, **parents before children**, until no closed row is left (a child row and a decision are in the markup only while their parent is open). Then, for each row key of `rows.json`, History's markup holds one element whose id is `row-<key>`. Its title is asserted inside that element **only where the row's kind has one**: a node, check or deliverable row. A decision row and a delivery row have none, and are found by the id alone. Where `texts.json` holds the row's text, the opened body holds that text, so a node's body is drawn with its text and not only with its "not available" line (R910) |
| `EveryRowKind_IsDrawnByItsOwnComponent` | `RowDrawings32` maps each row kind and each status word to the CSS class its component writes, or to "plain row until Milestone 41" (R25). For every row of the corpus, a delivery row among them (R939), the element found above carries the class its kind maps to. The test fails for a kind or a status the table lacks, and names each table entry that no fixture exercises |
| `EveryFixturesRecord_ChecksInTheBrowser` | `RecordCheck31.Check(recordHash, record, texts)` is Ok, with `texts` each deliverable's `content` taken from its object in `texts.json`, **and** for every composed deliverable the `composedHash` line and the `replay` line are each `true`. Without the texts the check would pass having compared one hash. A record with no composed deliverable is asserted Ok on its `recordHash` line alone: that is `edge-flag`'s and no other (R938), and the floor of § 1 holds it to one |
| `ATamperedCorpusText_FailsTheCheck` | on one fixture, one changed character of one text makes the check not Ok. It shows the test above can fail |
| `NoScreenText_Says31_ForA32Job` | with an engine that admits 32 and not 31: the **text content** of Create, History, Help and Profile on each fixture holds no whole word `31` once job ids, `sha256:` hashes, dates and times are removed (R793). Class names, element ids and attributes are not read. A bare number that is a count the page prints (rows, a tally, tokens) and happens to be 31 is no naming of the version: where one is met, the builder removes that count from the text read, by the element that holds it, and lists it in the pull request, as for a date |
| `TheRunDiagram_DrawsEveryFixturesRecord` | for each record, `RunDiagram31.Build` does not throw; its text holds **one box for each entry of `nodes` and `checks` in the fixture's `resolve.json`**, no more and no fewer; and **every node row's and check row's key maps to a box**. It does not ask for a box for each row: a loop's item rows share their loop's box, and a decision and a delivery row have none, by the diagram's own design |

And one test on a hand-written fictional text, since no fixture is known to hold a grid table:

| Test | Proves |
|---|---|
| `ThePreview_IsGivenTheJobsOwnVersion` | the same well-formed grid table is drawn as a table by the run view of a 32 job and by Create's Markdown input on a 32 package, and as plain text by both at 31 (R751; `plan-38`'s two call sites) |

**Browser tests** (`.github/scripts/run-e2e.sh`), on `general` and `example-nested-note` read from the corpus: fill Create and start against the mock; open History on the record, with the mock answering the log route with no entries; press Verify and read a green result; open the run diagram. The picker's browser test is `plan-42`'s, on `Fixtures32`'s `release` run.

### 3. Sentences

This plan adds no sentence. If a fix R795 allows needs one, it is a draft and is appended to `plan-41`'s list in that task.

## Security and patient data

| Question | Answer |
|---|---|
| Is anything real in the corpus? | no: fixture files, test inputs and stub replies, all fictional by `tests/Fixtures/ByteEquivalence/`'s own rule; the job state behind `job.json` and the record's header is written by the entity's operations from the test's inputs, with fixed fictional ids, a fixed start time and fixed fictional engine members (no real commit, release or host), and the fake delivery host's destinations are fictional and hold no address |
| Licensed content | two SNOMED CT ids with their terms, already public in the fixtures, are accepted (R802, R867). Nine are public in the fixtures today; the seven others sit only in the renderers file, which no run of the corpus reads. The test fails on a third real id, as a whole value or printed inside a text. An invented id in `plan-19`'s form (`999`, failing the check digit) is no SNOMED CT content and passes. A licensed **term** with no id beside it cannot be found by a test; the corpus adds no source of text beyond the fixtures. The licence's terms for the two were not read |
| A secret | a test fails on an address, a token's shape or an account id other than the fictional one |
| Where the corpus lives | in the public repository, under `tests/`; the Static Web App's deploy ignores `tests/**` |

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The corpus is a golden folder of the engine's tests, under `GOLDEN_UPDATE_V32`, linked by the two Web test projects. | R792; `plan-01`, D13; the goldens' precedent |
| D2 | Six files for each fixture, the texts among them, each row's text as the object the row route answers. | the check's rule at `RecordCheck31.cs:82-85`; R910 |
| D3 | `job.json` and the record's header come from one fictional `ConsultGenerationJobState`, through its own `ToResponse()` and `ToRecordHeader()`; a test holds the two to each other. **That state is written only by a real entity's own operations, in a job's order; the test writes their inputs and never a member of the state, but for the clock members the operations stamp from the wall clock (`createdAtUtc`, `completedAtUtc`, each History event's time, and `decidedAtUtc`, copied from the first, R1050), which one helper sets to fixed values after the operations; a test holds the helper to those members.** | R939, refining R807; R969; R1042; R1047; R1050 |
| D4 | The proof runs over all 25 fixtures in bUnit and over two in a browser. | judgement: the browser suite's time |
| D5 | The row-kinds test proves a drawing from the corpus's own rows; no schema is read, since none exists. | the reviewer's finding 9 |
| D6 | The "31" test reads text content only, and covers Profile. | R793 |
| D7 | Exactly two real concept ids are allowed, as a whole value or printed after " - " inside a text. An invented id in `plan-19`'s form (it starts `999` and fails SNOMED's check digit) is allowed too: it is what the replaced concept nodes' replies hold at 32, and it is not licensed. | R802, R867; `plan-19`, Global Constraints; `plan-39`, "The fixtures' scenarios at 32" |
| D8 | A builder fixes in the Web only what R795 allows. | R795 |
| D9 | One named scenario for each fixture, by one rule for all 25: `default` where it composes a deliverable, otherwise the first by name that does. The table is `plan-39`'s; this plan reads it. A choice that composes nothing at 32 is a block, and the owner picks, but for `edge-flag`, which composes nothing by its purpose; the floor is 24. The choice is read on 30's captures. | R909, replacing R882 and the scenario half of R868; R919; R937; R938 |
| D10 | `texts.json` holds every row's text the run holds; every test gives the page an empty log; the corpus shows no delivery entry. | R910, widening R808 |
| D11 | The run diagram is asserted box by entry, and each row key to a box, never a box for each row. | `RunDiagram31.cs:9-31` |
| D12 | The record holds the delivery rows V32's delivery runner writes on a fake host over the run's deliverables; the corpus is not made by the copied job harness (`V31Job`'s copy), which R939 names and does not take. Only the way that harness constructs an entity over substitute stores is followed (D3); no orchestration is run. | R939; `tests/V31Run/RecordRuns.cs` |
| D13 | The state's seven engine members and the toolchain behind `versionsRan` are fixed fictional constants in `CorpusJob`, never read from the build or a vendored contract; a test holds it. | the fifth read, finding 2; the fixed toolchain of `tests/V31Resolve/CompiledGoldenTests.cs` |

## Owner actions (not tasks)

1. **Read the corpus's size** in the pull request, the list of row kinds that no fixture exercises, and the scenario table as `plan-39` holds it: the twelve fixtures that do not run `default` (eleven have none; `example-v12-constructs`' fails) are listed in the pull request with the scenario each runs (R909). **A scenario that composes nothing at 32 comes to the owner as a block,** and the owner picks; `edge-flag` is the one that is meant to (R938).
2. **After the dev deploy** (R771): the owner's agent, with a fictional account, opens one 32 package in Templates, fills Create, reads the run and opens History.
3. **Before the build, and so first in time:** approve the plan once it is on `main`: `sudo factoryctl add area m40 19b`, then `sudo factoryctl add plan m40 19b <this file's path>`. The id is `19b` (R1012); `add plan` on `19` would replace `plan-42`'s pin. Create its issue (`M40 build, area 19b: the Web's corpus and proof`, label `m40-area`).

## Review Focus

1. **A proof that passes having checked nothing** → `EveryFixturesRecord_ChecksInTheBrowser`'s two true lines for each composed deliverable; `ATamperedCorpusText_FailsTheCheck`; `EveryComposedDeliverable_HasItsText`; `TheCorpus_HoldsComposedDeliverables_InAtLeastTheCountWritten` (Tasks 1, 2).
2. **A corpus that drifts from what the engine makes, or goes missing** → `SixFiles_AreWhatTheEnginesCodeMakes`; the missing-file failure; `TheJobFile_AndTheRecord_ComeFromOneState`; `EveryCompletedRecord_HoldsItsDeliveryRows`; `NoCorpusFile_NamesTheBuildsCommit_OrAVendoredContractsVersion`, so that a commit or a moved pin does not turn the corpus red (Task 1). **And a state written by hand (R1042):** the reviewer reads `CorpusJob.cs` and finds no setter of `ConsultGenerationJobState` called outside `FixClock` and no state put into the entity; `FixClock_ChangesTheClockMembers_AndNoOther` holds the helper (R1047).
3. **Something real or licensed entering a public repository** → `NoCorpusFile_HoldsAnAddressATokenOrARealAccount`; `TheOnlyConceptIds_AreTheTwoAlreadyPublic`, with `TheConceptScan_FindsAPrintedId_AndPassesAStubReply` (Task 1).
4. **A row the Web has never seen, drawn as nothing; or a nested row never looked at** → `EveryFixturesRecord_OpensInHistory`, which opens every row first; `EveryRowKind_IsDrawnByItsOwnComponent` (Task 2).
5. **A screen that names 31 on a 32 job** → `NoScreenText_Says31_ForA32Job`, on Profile too (Task 2).

Also held by a test each: a History drawn with no log stubbed (`ACorpusPage_IsGivenAnEmptyLog_ByName`, Task 2) and a node's body drawn without its text (`EveryRowWithAText_HasItInTheCorpus`, Task 1).

---

### Task 1: The corpus

**Files:**
- Create: `tests/V32WebCorpus/WebCorpusGoldenTests.cs`, `tests/V32WebCorpus/CorpusJob.cs` (the fixed fictional job id, account id and start time, and the fixed clock values with `FixClock`, R1047; the seven fixed fictional engine members and the fixed test toolchain (D13); `DeliveredAsync`, `StateOf` and `RecordOf`, as § 1 gives them; the writers of the six files), `tests/V32WebCorpus/Golden/` (25 folders, six files each)
- Create: `tests/Consultologist.Web.Tests/V32/Corpus32.cs`, `Corpus32Tests.cs` (the reader, and one test that it reads all 25)
- Modify: `tests/Consultologist.Web.Tests/Consultologist.Web.Tests.csproj` and `tests/Consultologist.Web.E2E.Tests/Consultologist.Web.E2E.Tests.csproj` (one `<None Include="..\V32WebCorpus\Golden\**" LinkBase="Golden\V32WebCorpus" CopyToOutputDirectory="PreserveNewest" />` each)

**Interfaces:**
- Consumes, from `plan-39`: **the scenario table** (`FixtureScenarios.Table`), **the 32 copy of each named scenario file** (`tests/Fixtures/V32Scenarios/<fixture>.json`, with numbered markers and `plan-26`'s keys), **the offline-run helper** (`FixtureScenarios.RunAsync(string fixture) : Task<FixtureRun>`, with `FixtureRun(IReadOnlyDictionary<string, byte[]> Published, RunPlan Plan, OfflineRequest Request, OfflineResult Result)`; it assembles no record, which `CorpusJob.RecordOf` does here), and its published packages. If `plan-39` as built gives no such helper, table or copies, that is a **block**: none is written a second time here. Also, from the V32 copies `plan-01` makes and later plans change: the description (31's is the static `V31PackageDescription.Describe(RunPlan)`) and the content reader over a fake registry holding `Published` (31's is `V31PackageContent.ReadAsync`), both callable without a host at 31; `RecordRoutes.OfferedText`; `RecordDocument.Assemble` and `Of`; `DeliveryRunner`, with the test project's fake delivery host and list recorder; `ConsultGenerationJobState.ToRecordHeader()` and `ToResponse()`; the shared `ConsultGenerationJobEntity` with its operations `Initialize`, `RecordV31Header`, `MarkRunning`, `RecordV31Rows`, `FinalizeJob` and `RecordV31Seal` and their input records (`plan-01`, D4), built over substitute stores as `tests/V32Engine/V32Job.cs` builds it; the V32 starter's `internal static EffectiveInputHash`. No source file is changed to reach any of them.
- Produces:
  ```csharp
  public sealed record Corpus32Fixture(string Name, WorkflowPackageDescriptionResponse Description,
      WorkflowPackageContentResponse Content, ConsultGenerationJobResponse Job, JobRowsResponse Rows,
      byte[] Record, IReadOnlyDictionary<string, JsonElement> Texts);
  public static class Corpus32
  {
      public static IReadOnlyList<Corpus32Fixture> All { get; }
      public static Corpus32Fixture Of(string name);
  }
  ```
  The response type names are the Web's own as built; the builder uses those it finds. `Texts` holds, for each row key, the object a `RecordRowText.Text` carries. `CorpusJob`'s four members: `FixClock(ConsultGenerationJobState) : void`, `DeliveredAsync(FixtureRun) : Task<IReadOnlyList<DeliveryRow>>`, `StateOf(FixtureRun, IReadOnlyList<DeliveryRow>) : ConsultGenerationJobState`, `RecordOf(FixtureRun) : string`.

- [ ] **Step 1:** Failing tests: the thirteen of *What guards the corpus*, and `Corpus32_ReadsAll25` (`test/general` among them, by its nested name).
- [ ] **Step 2:** Implement; make the corpus with `GOLDEN_UPDATE_V32=1`; read the diff once, file by file for one fixture; write its size and file count in the task's notes, and write the floor of records with a composed deliverable into its test (24, R938). **A named scenario that cannot be run at 32, or composes nothing, is a block for the owner (R909);** the builder does not pick another. **If a route's builder cannot be called, or an operation of the entity cannot be run, without a host, or a member the state needs is written by no operation's input, that is a block,** not a hand-written file or member (R1042). **So is a member that differs between two runs and is not one of R1047's clock members** (§ 1): the builder names it and stops.
- [ ] **Step 3:** The suite, with the variable unset. Commit.

### Task 2: The proof

**Files:**
- Create: `tests/Consultologist.Web.Tests/V32/Corpus32TemplatesTests.cs`, `Corpus32CreateTests.cs`, `Corpus32HistoryTests.cs`, `Corpus32CheckTests.cs`, `Corpus32WordsTests.cs`, `Corpus32DiagramTests.cs`, `PreviewVersion32Tests.cs`, `RowDrawings32.cs`
- Modify, only as R795 allows: files under `src/Consultologist.Web/`

- [ ] **Step 1:** Write the nine tests of § 2, and `ACorpusPage_IsGivenAnEmptyLog_ByName` (the shared arrangement of these tests stubs `GetJobRecordEventsAsync` to no entries and `GetJobRowAsync` as § 2 says; the test fails if either is left unstubbed). Run. Expected: pass with no change to the Web.
- [ ] **Step 2:** For each failure: if it is a crash, a false statement on screen or a wrongly blocked Start, fix it in the Web, add a test that names it, and list it for the pull request. **Anything else is a block.** A row kind that History draws as a plain row is not a failure when `RowDrawings32` says "plain row until Milestone 41".
- [ ] **Step 3:** Read the bUnit run's time for the nine tests and write it in the task's notes. The suite. Commit.

### Task 3: The browser run, the documents and the pull request

**Files:**
- Modify: `tests/Consultologist.Web.E2E.Tests/Create32E2ETests.cs`, `History32E2ETests.cs`, `RunDiagram32E2ETests.cs`, `Fixtures32.cs` (`general` and `example-nested-note` read from the linked corpus), `ApiMock.cs` only if `plan-35` and `plan-42` have not already made it answer the log route: it must answer `…/RecordEvents` with no entries for these two jobs, and no 31 browser test may change for it
- Modify: `docs/customizable-workflow/engine-v32.md`, `docs/customizable-workflow/package-format-v32/index.md` (the corpus, how to remake it, what the proof covers, and the row kinds drawn plainly until Milestone 41)

- [ ] **Step 1:** The browser tests of § 2. Full build and suite; `.github/scripts/run-e2e.sh`.
- [ ] **Step 2:** Write the two documents.
- [ ] **Step 3:** Open the pull request into `m40-build` with: the corpus's size and file count; `RowDrawings32` as a table, with the kinds no fixture exercises; each Web source change made under R795 (none is expected); the two concept ids and where they come from, and that nine are public in the fixtures; the scenario table, and the twelve fixtures that do not run `default`; the floor of records with a composed deliverable (24) and `edge-flag` named as the one that composes nothing; each count removed from the "31" test's text; the bUnit time; Owner actions.

---

## Verification

1. `dotnet build Consultologist.sln`; the suite without the browser tests; `.github/scripts/run-e2e.sh`: all green.
2. With `GOLDEN_UPDATE_V32` unset, `WebCorpusGoldenTests` passes; after a hand change to one corpus file it fails; after one file is deleted it fails with the sentence that names the variable.
3. After one character of one `texts.json` value is changed by hand, `EveryFixturesRecord_ChecksInTheBrowser` fails.
4. `git diff --stat` shows no file under a V31 source folder or a protected path, and no existing Web test changed.
5. On dev, by the owner's agent (R771): Owner action 2.

## Not verified while planning (the builder reports, and stops where noted)

- Anything of 32's code or of plans 01 to 42 as built: none exists.
- Whether each of the 25 named scenarios runs at 32, and that 24 of their records hold a composed deliverable and `edge-flag`'s holds none. Any other outcome is a block for the owner (R909, R938).
- That `plan-39`'s names are as built: `FixtureScenarios.Table`, `FixtureScenarios.RunAsync`, `FixtureRun` and `tests/Fixtures/V32Scenarios/`. They are filled in here from `plan-39` as revised on 2026-12-27 (it is revised again for the fourth read; its section "The fixtures' scenarios at 32" is the source); a different name as built is followed, a missing piece is a block.
- ~~Whether the offline run exposes each node and check row's text.~~ **Answered for 31's shape (the fourth read):** a row's settled text is `RunRow.Text` and an agent row's sent prompt is in `Result.Prompts`. The other members of a stored text, which an Api activity writes at a real job, are not in an offline run and are not in the corpus. Whether V32's `OfflineResult` keeps that shape after plans 02 to 42 is not known; a missing piece is a block.
- Whether `ApiMock` can serve the log route without touching the 31 browser tests.
- **Profile's usage card holds the date "2026-08-31" in its empty state** (`Pages/Profile.razor:1407`, read). `NoScreenText_Says31_ForA32Job` removes dates before it looks for the word `31`; whether its date removal covers that written form is not tried. If it does not, the test's removal is widened; the screen is not changed.
- **Whether the offline run's record or rows hold a delivery address.** If one does, `NoCorpusFile_HoldsAnAddressATokenOrARealAccount` fails on fictional data, and the builder brings it to the owner. No fixture file holds an address today (the third reader searched `migrated/`, `scenarios/` and `captures/`).
- What the opened body of a row draws at 32 for a row with a text and for one with none; the History test is written from V32's markup then.
- ~~Whether the description, content and rows builders can be called from a test without a host.~~ **Answered for 31's shape:** the description is a static over the plan, the content is read through a fake registry, and the rows listing is a few lines of the route written again in `CorpusJob`. Whether V32's copies keep those signatures is not known (Task 1 blocks on it).
- Whether every operation of § 1's step 2 runs on an entity over substitute stores with no host, and whether their inputs reach every member the header and the job answer hold. At 31 the operations and their input records are as *Facts* say; V32's are not built. `FinalizeJob` also writes an outputs blob and a usage row through the stores, which are substitutes here; what it does with their auto-values was not read. A member no input reaches is a **block** (R1042).
- **Whether V32's starter still has `EffectiveInputHash` as an `internal static`,** and which function its own line calls for each input's hash. If neither can be called from a test without a source change, that is a **block**; this plan changes no source for it.
- Whether V32's entity as built stamps from the wall clock any member beyond R1047's three kinds (`createdAtUtc`, `completedAtUtc`, each History event's time) and `decidedAtUtc`, which is copied from the first (R1050), read at 31 on 2027-01-02. One that reaches the header or the job answer is a **block**; `FixClock` is not widened further.
- Whether V32's `DeliveryRunner` runs on the test project's fake host for every fixture's deliverables as 31's does for six goldens, and what rows it writes for a deliverable with no destination.
- **Whether every decision of a record is drawn under some row.** A decision is drawn only inside its owner's body (`NodeRow31.razor:153`, `CheckRow31.razor:127`, `DeliverableRow31.razor:157`). A decision whose owner has no row would have no element, and `EveryFixturesRecord_OpensInHistory` would fail with no fault it can name; the builder brings it to the owner.
- **Two of the 25 fixtures have no 31 request** (`example-macros`, `example-macros-warnings`), so their 32 scenario files cannot come from one; R937 has `plan-39` write them from the 30 files. Three fixtures do not publish at 31, but the third, `example-nested-note`, one of this plan's two browser fixtures, still runs offline at 31 as migrated and is compared (`tests/V31Migration/HandEditsTests.cs`, `ComparedAsMigrated`; it has a report under `reports/`), so it has a 31 request and is not one of the two. A missing 32 copy is the block the *Interfaces* line already names.
- The corpus's size, its file count, and the bUnit time over 25 records.
- Whether any fixture's text holds a grid table; the preview test uses its own text for that reason.
- Whether every row kind 32 adds (an extraction row, a `retrieve` or `detect` row, a macro row for each placement) carries `id="row-<key>"` as 31's five do; if one does not, `EveryFixturesRecord_OpensInHistory` needs an attribute the Web lacks, which is a **block** and not an R795 fix.
- Which row kinds and status words 32 has when built; `RowDrawings32` is written from V32's code then.
- Whether the 32 scenarios keep the two concept ids, and what ids the generated replies of the nodes that replace a concept node hold. By `plan-39` and `plan-19` they are invented (`999`, failing the check digit), which the scan allows. **A generated reply whose id is neither one of the two nor such an invented id is a block.** Whether any composed text holds " - " followed by a digit run that is not a concept id (a date range or a dose written that way), which the printed-id scan would then report and the builder would bring to the owner.
- ~~factoryctl's branch names.~~ **Answered (R1012):** an id such as `19b` is valid, the branch is `m40-area-19b`, and `add plan` on the first plan's id would replace that plan's pin (read by the fifth read's readers, factoryctl's `04-commands.md` and `05-configuration.md`).

## Names invented

`tests/V32WebCorpus/`, `WebCorpusGoldenTests`, `CorpusJob` and its `DeliveredAsync`, `StateOf`, `RecordOf` and `FixClock`, the six file names, `Corpus32`, `Corpus32Fixture`, `RowDrawings32`, the seven test classes of Task 2, every test name, the link base `Golden\V32WebCorpus`, and `CorpusJob`'s fixed fictional constants. The area id `19b` and the branch `m40-area-19b` are R1012's.

## Revisions (2026-12-27, after the owner's rulings and the independent review)

| Source | Change |
|---|---|
| R787 | Cut from the one draft; this is the second of two plans, with its own constraints, browser run, documents and pull request |
| R792 | The corpus as a golden folder under `GOLDEN_UPDATE_V32`, linked by the Web's test projects; fails when missing |
| R793 | The "31" test on text content only, with Profile |
| R795 | What a builder may fix, cited |
| R802 | Two concept ids allowed, and a test that fails on a third |
| The check, finding 2 | `texts.json`; two true lines asserted for each composed deliverable; a tampered text shown to fail |
| The check, finding 8 | The fixture-text test replaced by the address, token and account test and the concept-id test |
| The check, finding 9 | The schema test replaced by one that finds each row's own element and class |
| The check, finding 10 | The place and the variable follow the goldens; `job.json` said to be the test's own; the browser project links the folder |
| The check, finding 11 | This plan's own browser run, documents and verification |
| The check, finding 12 | Tests for the preview's version and the run diagram |
| R807 to R809 | Ruled after the revision, as the plan already had them: `job.json` is the test's own, held to the record by a second test; six files for each fixture, the size read in the pull request; the grid-table preview test uses its own fictional text |

## Revisions (2026-12-27, after the second independent read)

| Source | Change |
|---|---|
| The second read, finding 5; R867 | The fact corrected: nine real ids are public in the fixtures, seven of them only in the renderers file. The allow-list stays at two; the test also scans text for an id printed after " - ", and a test shows the scan can fail and passes a stub reply |
| The second read, finding 6; R868 | One named scenario for each of the 25 fixtures, in a table held by a test; a floor on records with a composed deliverable |
| The second read, finding 11 | A row is found by `id="row-<key>"`; its title is asserted only where the kind has one |
| The second read, finding 12 | The header note and the Spec line name R807 to R809 and R867, R868; "plans 01 to 41" is "01 to 42" |
| R882 | The eleven fixtures with no `default` take the first scenario by name that composes a deliverable. Read from 31's captures: the first by name already does for all eleven, so the table is unchanged; the test holds the rule on 32's records; the eleven are listed in the pull request |

## Revisions (2026-12-27, after the third independent read)

| Source | Change |
|---|---|
| The third read, finding 1; R910 | `EveryFixturesRecord_OpensInHistory` opens every row, parents first, before it looks for ids. What the row route answers in the proof is stated. `texts.json` holds every row's text the run holds, with a test, so a node's body is drawn with its text |
| The third read, finding 2 | The run diagram's test asserts one box for each `nodes` and `checks` entry of `resolve.json` and that every node and check row's key maps to a box; it no longer asks for a box for each row. D11 |
| The third read, finding 3; R909 | One rule for all 25: `default` where it composes a deliverable, otherwise the first by name that does. `example-v12-constructs` takes `followup-chosen`. Counted on 31's captures: all 25 then compose |
| The third read, finding 4; R910 | Every test gives the page an empty log, stubbed by name; the corpus shows no delivery entry, and the plan says so; the browser mock answers the log route |
| The third read, finding 9 | The guard table held nine tests where Task 1 said ten; with `EveryRowWithAText_HasItInTheCorpus` it holds ten. The contradiction between "a builder does not change a choice" and the rule is settled: a choice that composes nothing at 32 is a block and the owner picks (R909). The table has one home, `plan-39`'s; `CorpusScenarios` is withdrawn |
| Area 14's third read, finding 2 | A scenario is run at 32 from the 32 copy `plan-39` makes (numbered markers, `plan-26`'s keys); 31's scenario files are not edited |
| The third read, finding 12 | Citations moved to `plan-38` lines 183-184 and `plan-39` line 228 (both stale again by the fourth read, and now given by section); the Spec line and the header note name R882, R909 and R910; D8 stands before D9; `test/general`'s nested path is stated for the folder, the reader and the folder-list test |
| The third read, finding 13 | Two guesses kept as *Not verified* lines: the date in Profile's usage card, and a delivery address in the offline run's record |
| The cross-plan pass after the third read | `plan-39`'s names are filled in: `FixtureScenarios.Table`, `FixtureScenarios.RunAsync` and `FixtureRun`, and the files `tests/Fixtures/V32Scenarios/<fixture>.json`. The helper assembles no record, so `CorpusJob.RecordOf(FixtureRun)` does it here, as 31's record goldens are assembled. The Spec line names R909 as the live rule |
| R918, R919 | Ruled after the revision: the scenario files this plan reads are `plan-39`'s 25 hand-written 32 files; the scenario is chosen on 31's captures and confirmed at 32 |

## Revisions (2026-12-28, after the fourth independent read)

| Source | Change |
|---|---|
| The fourth read, finding 1 | The scenario-table test no longer runs a second scenario or derives R909's rule again; it asserts the 25 entries, their 32 copies and each record's composed deliverable. It is renamed. The rule is held by `plan-39`'s own tests of the table |
| The fourth read, finding 2; R939 | The record holds delivery rows: `CorpusJob` drives V32's `DeliveryRunner` on the test project's fake host over the run's deliverables, as 31's record goldens do. A test holds them. The log's `delivery` entries are still not in the corpus |
| The fourth read, finding 3 | `texts.json` holds, for each row key, the object V32's `OfferedText` gives, an agent row's with its `sent`; `Corpus32Fixture.Texts` is a `JsonElement` for each key; the row route's stub answers a `RecordRowText`; the browser check is given each deliverable's `content` |
| The fourth read, finding 4; R939 | The record's header and `job.json` come from one fictional `ConsultGenerationJobState`, through `ToRecordHeader()` and `ToResponse()`; the files are written with the worker's serialiser and read through the Web services' own reading code; `recordHash` is the hash of the record's bytes; all six files are byte-compared. The copied job harness is named and not used (D12) |
| The fourth read, finding 5 | Not this plan's (`plan-39`'s): three fixtures have no 31 request. Kept here as a *Not verified* line, with the block already in *Interfaces* |
| The fourth read, finding 6 | `plan-35`, `plan-37`, `plan-38` and `plan-39` are cited by section or decision, not by line |
| The fourth read, finding 10; R937 | "31's captures" is "30's captures, held in 31's fixture set", in the facts, the table and D9 |
| The fourth read, finding 11 | A bare count that is 31 is removed from the text the "31" test reads, by its element, and listed in the pull request |
| The fourth read, finding 13 | A *Not verified* line: a decision whose owner has no row |
| R938 | `edge-flag` is the one fixture whose scenario composes nothing; the floor is 24; each test that asserts a composed deliverable for every fixture allows exactly it |
| The fourth read's answers | Two *Not verified* lines are answered for 31's shape: what an offline run's result holds, and that the description and content can be had without a host |
| Cross-plan pass after the fourth read (2026-12-28) | Two fixtures, not three, have no 31 request (`example-nested-note` has one); the exception to "composes a deliverable" is read from `plan-39`'s `FixtureScenarios.ComposesNothing` |
| R969 | The fictional job state is filled by the engine's own operations and never by hand: ruled |

## Revisions (2027-01-02, the fifth read)

| Source | Change |
|---|---|
| The fifth read, finding 1; R1042 | `StateOf` builds a real entity over substitute stores and fills the state only by the entity's operations, in a job's order; the test writes their inputs, with fixed fictional values and the starter's own `EffectiveInputHash`. The seal is the entity's, so the three sealed members are set together. § 1, D3, D12, Task 1, *Review Focus* 2, *Not verified* |
| The fifth read, finding 2 | The seven engine members and the toolchain behind `versionsRan` are fixed fictional constants (D13), with the guard `NoCorpusFile_NamesTheBuildsCommit_OrAVendoredContractsVersion`; the guards are twelve |
| The fifth read, finding 3 | The concept scan and D7 allow an invented id in `plan-19`'s form; a generated reply with any other id is a block |
| Found by the reviser while checking finding 1 | The entity stamps `createdAtUtc`, `completedAtUtc` and History event times from the wall clock, with no input. Ruled since (R1047): one helper, `CorpusJob.FixClock`, sets exactly those members to fixed values after the operations, and `FixClock_ChangesTheClockMembers_AndNoOther` holds it; the shared entity gets no clock; the block at Task 1 is gone, and the guards are thirteen. Ruled since (R1050): `DecidedAtUtc` is set with `CreatedAtUtc`; `FixClock` runs after `FinalizeJob` and before the record is assembled |
| R1012 | Area `19b`, its branch, its issue title and its two commands (Owner action 3) |
| The fifth read of plans 39 to 42, outside its group | The withdrawn line "commits signed with the owner's key" and the plan's own commit-subject form are replaced by `plan-03`'s wording and the runbook's subjects |
