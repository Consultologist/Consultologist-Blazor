# specVersion 32 the Web's corpus and proof Implementation Plan (Milestone 40, area 19, second pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 19 in one plan. The owner ruled its eleven points (R787 to R797), and R787 cut the area into two pull requests; this is the second. An independent reviewer, who did not write the draft, then read it against the sources; its findings are applied, and the owner ruled the five points it raised (R798 to R802) and three the revision left (R807 to R809). A second independent reader, who wrote no plan and saw no earlier review, read this plan on 2026-12-27; its findings are applied, and the owner ruled its points (R865 to R868). The two sections *Revisions* at the end list what changed.

## Context

Area 19 is "Create and History at 32" (`milestone-size.md`, row 19; slice 6, #1610), in two pull requests (R787): `plan-42-picker-check-and-notes.md`, and this plan.

Plans 01 to 38 each proved their own Web change on a hand-made fixture, and each said "expected: pass with no change to the Web". No plan lays them together. **This plan is the proof that the Web holds over every fixture at once:** a corpus of the 25 fixtures at 32, made by the engine's own tests and kept in the repository (R792), and Web tests that open every package, draw every Create, open every record, check every record in the browser, and find no screen that says 31 (R793).

Its branch is written as `m40-area-19b`, into `m40-build`, after `plan-42`'s; the name is not checked against factoryctl. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Not this plan's:** any new behaviour of the Web (`plan-42`); every History line R25 leaves to Milestone 41; the Profile card's letter preview (area 20, R757); applying the ruled wordings (area 20, R760); a run on dev (the owner's agent, R771).

**Goal:** one command proves that the Web opens, draws and checks every 32 fixture's package and record, from files in the repository that the engine's own tests make and guard.

**Architecture:** one engine test class writes six files for each fixture into a golden folder beside the engine's other 32 goldens, under `GOLDEN_UPDATE_V32=1`, and otherwise compares and fails. The Web's bUnit project and the browser project link that folder, as they link 31's goldens today. Eight bUnit tests run over all 25; the browser tests read two fixtures from the same folder.

**Tech Stack:** xUnit, bUnit, Playwright browser tests (`.github/scripts/run-e2e.sh`, run and never edited). No new package.

**Spec:** `design-32/08-record-and-patient-data.md` § 11; `design-32/09-migration-and-switch.md` §§ 3, 7; `design-rulings.md` R25, R404, R662, R751, R792, R793, R795, R802, R807 to R809, R867, R868; `plan-01-scaffold.md` (D13); `plan-38-grid-tables.md` ("The Web's three call sites"); `plan-39-last-steps-and-proof.md` (the offline run of every fixture); `plan-42-picker-check-and-notes.md`.

## Facts

| Fact | Basis |
|---|---|
| 25 fixtures, as folders of `tests/Fixtures/ByteEquivalence/migrated/` (`test/general` among them) | counted |
| Goldens are written when `GOLDEN_UPDATE_V31=1`, and a missing golden fails with a sentence; it never skips | read, `tests/V31Diagram/DiagramGoldenTests.cs:29-36` |
| 32's goldens regenerate with `GOLDEN_UPDATE_V32=1`, in V32's own folders | read, `plan-01-scaffold.md`, D13 |
| The Web's test project links the engine's goldens; so does the browser project. No engine test writes into either project's folder | read, `tests/Consultologist.Web.Tests/Consultologist.Web.Tests.csproj:35`; `tests/Consultologist.Web.E2E.Tests/Consultologist.Web.E2E.Tests.csproj:32, 38` |
| The browser's check gives no true line for a deliverable whose text it was not given | read, `Web/Services/Provenance/V31/RecordCheck31.cs:82-85, 99-103` |
| The check is green only when something was compared and nothing failed | read, the same file, `:112` |
| The job answer is built from the durable entity, which an offline run does not have | read by the reviewer; `ConsultGenerationTransport.cs:944-996` |
| **Nine** real SNOMED CT ids are in the public fixtures already, not two (R867). Two are in what a run reads: `44054006` in 21 files and `372567009` in 20, under `captures/` and `scenarios/` of `composer-gates` and `example-v12-constructs`. Seven more are only in `renderers/concept-renderers.json`: `73211009`, `75367002`, `254837009`, `195967001`, `87522002`, `404684003`, `38341003`; that file also holds `44054006` | counted by script over `tests/Fixtures/ByteEquivalence/` |
| The concept renderers print a concept inside text as "<term> - <id>", as in "Diabetes mellitus (disorder) - 73211009" | read, `renderers/concept-renderers.json:54-55` |
| A stub reply holds an all-digit run that is not a concept id, as in "Stub reply for section_draft:overview (41745024)." | read, `captures/example-problem-list/default.json:21` |
| The 25 fixtures have 88 scenario files between them; 20 fixtures have more than one, and 11 have no `default.json` | counted by script over `scenarios/` (the second reader counted 85 and 19) |
| History's rows each carry `id="row-<key>"`: node, check, deliverable, delivery and decision rows | read, `Web/Shared/History31/NodeRow31.razor:15`, `CheckRow31.razor:13`, `DeliverableRow31.razor:17`, `DeliveryRow31.razor:11`, `Decision31.razor:9` |
| A decision row and a delivery row have no title of their own | read by the second reader, the same two files |
| No record or row schema exists in either contract, and plans 01 to 42 add only the event's | read by the reviewer |
| Create's markup holds `input31__…` class names, and Help's holds `applies-31-note` | read, `Web/Shared/Create31/Input31.razor`; `Web/Pages/Help.razor:89` |
| `plan-38` makes two call sites pass the job's or the package's own version to the preview | read, `plan-38-grid-tables.md`, lines 151-152 |
| `plan-39` lists the run diagram and the Markdown preview on 32 for area 19 | read, `plan-39-last-steps-and-proof.md`, line 225 |
| The 31 fixtures weigh 329 KB as packages, 874 KB as captures and 109 KB as scenarios; six 31 record goldens average 18.7 KB | measured by the reviewer |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md`, `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen** in the format library and the Api (`tests/V31FrozenTests.cs`). Every existing Web test stays green unchanged.
- **The corpus is fictional and holds nothing licensed beyond the two ids of R802 and R867.** It is made only from a fixture's own files, its test inputs and its stub replies, by the engine's offline run. No patient text, no address, no token, no real account id.
- **A test never skips for a missing file.** A missing corpus file fails with a sentence that names the variable (`AGENTS.md`, the trap of #1229).
- **What a builder may fix in the Web** when a proof fails is only a crash, a false statement on screen, or a wrongly blocked Start, each listed in the pull request. Anything else is a **block** (R795).
- **Every sentence this plan adds is a draft** and is appended to `plan-41`'s list in the task that adds it (R760). None is planned.
- **No AI attribution**; commits signed with the owner's key; nothing merged, tagged or deployed by the builder.
- Every task ends with `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` green (R331, R332). Commit subjects: `Tests|Web|Docs (M40 area 19): …`.

## What is built

### 1. The corpus (R792)

`tests/V32WebCorpus/WebCorpusGoldenTests.cs`, in the engine's test project, makes for each of the 25 fixtures at 32 a folder `tests/V32WebCorpus/Golden/<fixture>/` with six files:

| File | Holds | Made from |
|---|---|---|
| `description.json` | the package description the Api answers, which Create reads | the code the description route uses, on the published fixture |
| `content.json` | the content answer Templates reads, its manifest and `resolve.json` inside it | the code the content route uses |
| `record.json` | the sealed record's bytes | the offline run `plan-39` makes, with the fixture's stub replies |
| `rows.json` | the rows answer History reads | the code the rows route uses, on that run's rows |
| `texts.json` | each composed deliverable's text, by row key | that run's composed texts, in the stored form |
| `job.json` | the job answer | **written by the test itself,** from the run's header and a fixed fictional job id, account id and times. An offline run has no durable entity, so this file is not what a host made |

- **One named scenario for each fixture** (R868). `record.json`, `rows.json` and `texts.json` come from one run, of the scenario the table below names. The table is a constant in `WebCorpusGoldenTests` (`CorpusScenarios`), and a test holds it to the folders. The rule that made it: `default.json` where the fixture has one, otherwise the first scenario file by ordinal name. A builder does not change a choice; a choice that cannot be run at 32 is a **block**.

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
  | `edge-no-branch` | `plan-included` | `example-v12-constructs` | `default` |
  | `edge-source-no-branch` | `branch-taken` | `general` | `default` |
  | `edge-unruled-whitespace` | `default` | `test/general` | `default` |
  | `edge-unset-object` | `intake-unset` | | |
  | `example-classifier-scope` | `default` | | |
  | `example-conditional-documents` | `default` | | |

  **The eleven are chosen by R882: the first scenario by name that composes a deliverable.** Read on 2026-12-27 from 31's stored captures (`captures/<fixture>/<scenario>.json`, a `deliverables` entry with `state: composed` and a `text`): for each of the eleven, the first scenario by name already holds one, so the table above is unchanged. `edge-flag`'s one scenario, `reply-does-not-fit`, completes with its deliverable composed; `composer-macros`' `empty-body` composes 10 of 11. That is 31's run; the test holds the rule on 32's. An earlier text of this plan said some of the eleven fail or compose nothing; the captures do not bear that out. So that the check's proof is not empty, the corpus test writes down, as a floor it asserts, how many of the 25 records hold at least one composed deliverable.
- **As goldens are:** with `GOLDEN_UPDATE_V32=1` the test writes; without it the test compares bytes and fails on a difference, and fails when a file is missing, with "…is missing: run with GOLDEN_UPDATE_V32=1, then read it."
- **The Web's test project and the browser project link the folder** (`LinkBase="Golden\V32WebCorpus"`), as line 35 of the first links 31's resolve goldens. Nothing is written into either project's folder.
- **The reader** is `Corpus32` in the Web's test project: `Corpus32.All`, `Corpus32.Of(name)`, each fixture's six files as the Web's own response types.
- **Its size is read in Task 1 and written in the pull request.** The reviewer's estimate from 31's sizes is 2.5 to 5.5 MB in about 150 files; it is not a measurement.

**What guards the corpus:**

| Test | Asserts |
|---|---|
| `TheCorpus_HoldsAll25_WithSixFilesEach` | the folder list equals the fixture list; no file is missing or extra |
| `FiveFiles_AreWhatTheEngineMakes` | the byte compare, for every file but `job.json` |
| `TheJobFile_IsTheTestsOwn_AndAgreesWithTheRecord` | `job.json`'s spec version, storage version, job id and `recordHash` equal the record's; every other member is one of the test's fixed fictional values |
| `NoCorpusFile_HoldsAnAddressATokenOrARealAccount` | no string of any file matches an email address, a bearer token's shape (`eyJ…`) or a JWT; every account id is the one fixed fictional id |
| `TheOnlyConceptIds_AreTheTwoAlreadyPublic` | two scans of every file, `texts.json` and each composed text inside the others among them (R802, R867). **Whole values:** every JSON string value that is 6 to 18 digits and nothing else is `44054006` or `372567009`. **Printed ids:** inside any string value, every run of 6 to 18 digits that follows " - " (space, hyphen, space), which is how a concept renderer prints a concept, is one of the two. A third fails, with the file and the value. A digit run in another place, such as a stub reply's "(41745024)", is not read as a concept id |
| `TheConceptScan_FindsAPrintedId_AndPassesAStubReply` | on two hand-written strings: "Metformin - 372567009; Asthma - 195967001" fails for `195967001`; "Stub reply for x (41745024)." passes. It shows the scan above can fail |
| `TheScenarioTable_NamesOneScenarioOfEachFixture` | `CorpusScenarios` has 25 entries, each a file that exists under `scenarios/<fixture>/`; each is `default` where the fixture has one; **each of the other eleven is the first by name whose 32 record holds a composed deliverable (R882)**, checked against the run's own record |
| `TheCorpus_HoldsComposedDeliverables_InAtLeastTheCountWritten` | the number of records with at least one composed deliverable is not below the floor the builder wrote in Task 1 |
| `EveryComposedDeliverable_HasItsText` | for each deliverable row with a `composedHash`, `texts.json` holds a text that hashes to it |

The fixture-text test of the draft is gone: a corpus is mostly hashes, engine sentences and composed text, none of which is a fixture's own string.

### 2. The Web's proof

Eight bUnit tests, each over all 25 fixtures unless it says otherwise.

| Test | Proves |
|---|---|
| `EveryFixture_OpensInTemplates_ReadOnly` | the package view draws with its publish report and its diagram; nothing throws; no edit control is enabled |
| `EveryFixture_DrawsOnCreate` | every input has a widget or the "cannot be filled in here" sentence; Start is blocked exactly where an input is unsupported or a required one is empty; a default is shown (R404) |
| `EveryFixturesRecord_OpensInHistory` | nothing throws, and **every row of the record is drawn:** for each row key of `rows.json`, History's markup holds one element whose id is `row-<key>`. Its title is asserted inside that element **only where the row's kind has one**: a node, check or deliverable row. A decision row and a delivery row have none, and are found by the id alone |
| `EveryRowKind_IsDrawnByItsOwnComponent` | `RowDrawings32` maps each row kind and each status word to the CSS class its component writes, or to "plain row until Milestone 41" (R25). For every row of the corpus the element found above carries the class its kind maps to. The test fails for a kind or a status the table lacks, and names each table entry that no fixture exercises |
| `EveryFixturesRecord_ChecksInTheBrowser` | `RecordCheck31.Check(recordHash, record, texts)` is Ok, **and** for every composed deliverable the `composedHash` line and the `replay` line are each `true`. Without the texts the check would pass having compared one hash. A record with no composed deliverable is asserted Ok on its `recordHash` line alone, and the floor of § 1 keeps that from being every record |
| `ATamperedCorpusText_FailsTheCheck` | on one fixture, one changed character of one text makes the check not Ok. It shows the test above can fail |
| `NoScreenText_Says31_ForA32Job` | with an engine that admits 32 and not 31: the **text content** of Create, History, Help and Profile on each fixture holds no whole word `31` once job ids, `sha256:` hashes, dates and times are removed (R793). Class names, element ids and attributes are not read |
| `TheRunDiagram_DrawsEveryFixturesRecord` | the run diagram's text is made for each record with one node for each row the record view draws, and nothing throws |

And one test on a hand-written fictional text, since no fixture is known to hold a grid table:

| Test | Proves |
|---|---|
| `ThePreview_IsGivenTheJobsOwnVersion` | the same well-formed grid table is drawn as a table by the run view of a 32 job and by Create's Markdown input on a 32 package, and as plain text by both at 31 (R751; `plan-38`'s two call sites) |

**Browser tests** (`.github/scripts/run-e2e.sh`), on `general` and `example-nested-note` read from the corpus: fill Create and start against the mock; open History on the record; press Verify and read a green result; open the run diagram. The picker's browser test is `plan-42`'s, on `Fixtures32`'s `release` run.

### 3. Sentences

This plan adds no sentence. If a fix R795 allows needs one, it is a draft and is appended to `plan-41`'s list in that task.

## Security and patient data

| Question | Answer |
|---|---|
| Is anything real in the corpus? | no: fixture files, test inputs and stub replies, all fictional by `tests/Fixtures/ByteEquivalence/`'s own rule; `job.json` is the test's own, with fixed fictional ids |
| Licensed content | two SNOMED CT ids with their terms, already public in the fixtures, are accepted (R802, R867). Nine are public in the fixtures today; the seven others sit only in the renderers file, which no run of the corpus reads. The test fails on a third id, as a whole value or printed inside a text. A licensed **term** with no id beside it cannot be found by a test; the corpus adds no source of text beyond the fixtures. The licence's terms for the two were not read |
| A secret | a test fails on an address, a token's shape or an account id other than the fictional one |
| Where the corpus lives | in the public repository, under `tests/`; the Static Web App's deploy ignores `tests/**` |

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The corpus is a golden folder of the engine's tests, under `GOLDEN_UPDATE_V32`, linked by the two Web test projects. | R792; `plan-01`, D13; the goldens' precedent |
| D2 | Six files for each fixture, the composed texts among them. | the check's rule at `RecordCheck31.cs:82-85` |
| D3 | `job.json` is written by the test and held to the record by its own test. | the job answer comes from the durable entity |
| D4 | The proof runs over all 25 fixtures in bUnit and over two in a browser. | judgement: the browser suite's time |
| D5 | The row-kinds test proves a drawing from the corpus's own rows; no schema is read, since none exists. | the reviewer's finding 9 |
| D6 | The "31" test reads text content only, and covers Profile. | R793 |
| D7 | Exactly two concept ids are allowed, as a whole value or printed after " - " inside a text. | R802, R867 |
| D9 | One named scenario for each fixture: `default` where there is one, otherwise the first by name that composes a deliverable. | R868, changed by R882 |
| D8 | A builder fixes in the Web only what R795 allows. | R795 |

## Owner actions (not tasks)

1. **Read the corpus's size** in the pull request, the list of row kinds that no fixture exercises, and the scenario table: eleven fixtures have no `default`; each takes the first scenario by name that composes a deliverable (R882), and the eleven are listed in the pull request.
2. **After the dev deploy** (R771): the owner's agent, with a fictional account, opens one 32 package in Templates, fills Create, reads the run and opens History.

## Review Focus

1. **A proof that passes having checked nothing** → `EveryFixturesRecord_ChecksInTheBrowser`'s two true lines for each composed deliverable; `ATamperedCorpusText_FailsTheCheck`; `EveryComposedDeliverable_HasItsText`; `TheCorpus_HoldsComposedDeliverables_InAtLeastTheCountWritten` (Tasks 1, 2).
2. **A corpus that drifts from what the engine makes, or goes missing** → `FiveFiles_AreWhatTheEngineMakes`; the missing-file failure; `TheJobFile_IsTheTestsOwn_AndAgreesWithTheRecord` (Task 1).
3. **Something real or licensed entering a public repository** → `NoCorpusFile_HoldsAnAddressATokenOrARealAccount`; `TheOnlyConceptIds_AreTheTwoAlreadyPublic`, with `TheConceptScan_FindsAPrintedId_AndPassesAStubReply` (Task 1).
4. **A row the Web has never seen, drawn as nothing** → `EveryFixturesRecord_OpensInHistory`; `EveryRowKind_IsDrawnByItsOwnComponent` (Task 2).
5. **A screen that names 31 on a 32 job** → `NoScreenText_Says31_ForA32Job`, on Profile too (Task 2).

---

### Task 1: The corpus

**Files:**
- Create: `tests/V32WebCorpus/WebCorpusGoldenTests.cs`, `tests/V32WebCorpus/CorpusJob.cs` (the fixed fictional job, account and times; `job.json`'s writer), `tests/V32WebCorpus/Golden/` (25 folders, six files each)
- Create: `tests/Consultologist.Web.Tests/V32/Corpus32.cs`, `Corpus32Tests.cs` (the reader, and one test that it reads all 25)
- Modify: `tests/Consultologist.Web.Tests/Consultologist.Web.Tests.csproj` and `tests/Consultologist.Web.E2E.Tests/Consultologist.Web.E2E.Tests.csproj` (one `<None Include="..\V32WebCorpus\Golden\**" LinkBase="Golden\V32WebCorpus" CopyToOutputDirectory="PreserveNewest" />` each)

**Interfaces:**
- Consumes: `plan-39`'s offline run of a fixture at 32 on a named scenario (`plan-39` speaks of one run for each fixture and names no scenario; this plan's table does) and its published packages; the description, content and rows builders the Api's routes use.
- Produces:
  ```csharp
  public sealed record Corpus32Fixture(string Name, WorkflowPackageDescriptionResponse Description,
      WorkflowPackageContentResponse Content, ConsultGenerationJobResponse Job, JobRowsResponse Rows,
      byte[] Record, IReadOnlyDictionary<string, string> Texts);
  public static class Corpus32
  {
      public static IReadOnlyList<Corpus32Fixture> All { get; }
      public static Corpus32Fixture Of(string name);
  }
  ```
  The response type names are the Web's own as built; the builder uses those it finds.

- [ ] **Step 1:** Failing tests: the ten of *What guards the corpus*, and `Corpus32_ReadsAll25`.
- [ ] **Step 2:** Implement; make the corpus with `GOLDEN_UPDATE_V32=1`; read the diff once, file by file for one fixture; write its size and file count in the task's notes, and write the floor of records with a composed deliverable into its test. **If a route's builder cannot be called without a host, that is a block,** not a hand-written file: only `job.json` is the test's own.
- [ ] **Step 3:** The suite, with the variable unset. Commit.

### Task 2: The proof

**Files:**
- Create: `tests/Consultologist.Web.Tests/V32/Corpus32TemplatesTests.cs`, `Corpus32CreateTests.cs`, `Corpus32HistoryTests.cs`, `Corpus32CheckTests.cs`, `Corpus32WordsTests.cs`, `Corpus32DiagramTests.cs`, `PreviewVersion32Tests.cs`, `RowDrawings32.cs`
- Modify, only as R795 allows: files under `src/Consultologist.Web/`

- [ ] **Step 1:** Write the nine tests of § 2. Run. Expected: pass with no change to the Web.
- [ ] **Step 2:** For each failure: if it is a crash, a false statement on screen or a wrongly blocked Start, fix it in the Web, add a test that names it, and list it for the pull request. **Anything else is a block.** A row kind that History draws as a plain row is not a failure when `RowDrawings32` says "plain row until Milestone 41".
- [ ] **Step 3:** Read the bUnit run's time for the nine tests and write it in the task's notes. The suite. Commit.

### Task 3: The browser run, the documents and the pull request

**Files:**
- Modify: `tests/Consultologist.Web.E2E.Tests/Create32E2ETests.cs`, `History32E2ETests.cs`, `RunDiagram32E2ETests.cs`, `Fixtures32.cs` (`general` and `example-nested-note` read from the linked corpus)
- Modify: `docs/customizable-workflow/engine-v32.md`, `docs/customizable-workflow/package-format-v32/index.md` (the corpus, how to remake it, what the proof covers, and the row kinds drawn plainly until Milestone 41)

- [ ] **Step 1:** The browser tests of § 2. Full build and suite; `.github/scripts/run-e2e.sh`.
- [ ] **Step 2:** Write the two documents.
- [ ] **Step 3:** Open the pull request into `m40-build` with: the corpus's size and file count; `RowDrawings32` as a table, with the kinds no fixture exercises; each Web source change made under R795 (none is expected); the two concept ids and where they come from, and that nine are public in the fixtures; the scenario table; the floor of records with a composed deliverable; the bUnit time; Owner actions.

---

## Verification

1. `dotnet build Consultologist.sln`; the suite without the browser tests; `.github/scripts/run-e2e.sh`: all green.
2. With `GOLDEN_UPDATE_V32` unset, `WebCorpusGoldenTests` passes; after a hand change to one corpus file it fails; after one file is deleted it fails with the sentence that names the variable.
3. After one character of one `texts.json` value is changed by hand, `EveryFixturesRecord_ChecksInTheBrowser` fails.
4. `git diff --stat` shows no file under a V31 source folder or a protected path, and no existing Web test changed.
5. On dev, by the owner's agent (R771): Owner action 2.

## Not verified while planning (the builder reports, and stops where noted)

- Anything of 32's code or of plans 01 to 42 as built: none exists.
- Whether each of the 25 named scenarios runs at 32, and how many of their records hold a composed deliverable.
- Whether the description, content and rows builders can be called from a test without a host (Task 1 blocks on it).
- Whether `plan-39`'s offline run exposes each composed text and the sealed bytes to another test class.
- The corpus's size, its file count, and the bUnit time over 25 records.
- Whether any fixture's text holds a grid table; the preview test uses its own text for that reason.
- Whether every row kind 32 adds (an extraction row, a `retrieve` or `detect` row, a macro row for each placement) carries `id="row-<key>"` as 31's five do; if one does not, `EveryFixturesRecord_OpensInHistory` needs an attribute the Web lacks, which is a **block** and not an R795 fix.
- Which row kinds and status words 32 has when built; `RowDrawings32` is written from V32's code then.
- Whether the 32 scenarios keep the two concept ids; whether any composed text holds " - " followed by a digit run that is not a concept id (a date range or a dose written that way), which the printed-id scan would then report and the builder would bring to the owner.
- factoryctl's branch names.

## Names invented

`tests/V32WebCorpus/`, `WebCorpusGoldenTests`, `CorpusJob`, the six file names, `Corpus32`, `Corpus32Fixture`, `RowDrawings32`, `CorpusScenarios`, the seven test classes of Task 2, every test name, the link base `Golden\V32WebCorpus`, the branch `m40-area-19b`. None is checked against factoryctl.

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
