# specVersion 32 the migration's last steps and the proof over the fixtures Implementation Plan (Milestone 40, area 18, first pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 18 in one plan. The owner ruled its thirteen points (R759 to R771), and R759 cut the area into three pull requests; this is the first. An independent reviewer, who did not write the draft, then read it against the sources; its findings are applied, and the owner ruled the eight points it raised (R772 to R779). The section *Revisions* at the end lists what changed. A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27; its findings are applied, and the owner ruled its points (R861 to R864; R864 is the one that touches this plan).

## Context

Slices 1 to 5 are planned (`plan-01` to `plan-38`). Each added its own steps to the 31-to-32 rewriter and left three fixture packages refused. Slice 6 (#1610) is areas 18 to 20. Area 18 is "the migration's last steps, the bulk publish door, and the proof over the fixtures" (`milestone-size.md`), in three pull requests (R759):

| Pull request | Plan | Holds |
|---|---|---|
| First | this plan | Step 62: three packages rewritten by hand; all 25 fixtures publishing at 32; the report's `review` entry; one test that runs every rewriter step over every fixture |
| Second | `plan-40-republish-door.md` | The bulk publish door for operators, its listing route, its script and its record |
| Third | `plan-41-sentence-list.md` | One list of every sentence drafted in slices 1 to 5, for the owner's sitting |

Area 19 has Create and History at 32. Area 20 has turning 32 on: the content releases, the drain, the switch with its pin record (R161), how a pin is set back (R768), applying the ruled wordings (R760), R683's condition and R250's last step.

Its branch is written as `m40-area-18`, into `m40-build`; the name is not checked against factoryctl. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Not this plan's:** the door (`plan-40`); the sentence list (`plan-41`); any screen (area 19); any tag, deploy or pull request in `consultologist-workflows` (area 20); the reading of runs on dev, which is the work of an agent the owner starts (R771).

**Goal:** all 25 fixture packages are 32 packages that publish and run offline, each with its one snapshot; and a reader of a migrated package's first run has a list of what to look for, with a place to write what was seen.

**Architecture:** no engine behaviour is added. The three packages are content, kept as hand-edit folders beside those plans 19 and 23 already hold, and laid over the rewriter's output by the library's `HandEdits.LayOver` (`plan-19`, D4, D5). The reading list is a pure class over a package's files. Its entry is not written into any report that a published version holds (R777): it is written to a file by the migrate script, on request, and filled there by a reader.

**Tech Stack:** .NET 10, xUnit. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/09-migration-and-switch.md` §§ 1 to 5, 7 and 14; `migration-round.md` (A7, A8, A10, A18, A21); `design-rulings.md` R16, R53, R80, R85, R118, R120, R135, R136, R145, R153, R200, R201, R211, R217, R331, R332, R561, R579, R621, R664, R731, R759, R762, R763, R766, R770, R771, R776, R777, R779; `plan-02-renames.md` (D7, D8); `plan-19-concept-nodes-replaced.md` (D4 to D7); `plan-21-formatter.md` (D10); `plan-23-classifiers-and-null.md` (D6, Task 5); `plan-25-derived-gates.md`; `plan-26-generated-classifier.md` (D8); `plan-29-marker-sentences.md` (D8); `plan-36-publish-rules-and-empty.md`.

## Counted and read for this plan (2026-12-27)

Counts are on 31's shape, with 31's hand edits laid over. Nothing of 32 exists.

| Fact | Basis |
|---|---|
| 25 fixture packages: 13 public, 3 composer, 9 edge. 22 publish at 31; `example-macros`, `example-macros-warnings` and `example-nested-note` do not | counted by the planning script and again by the reviewer; `HandEditsTests.NotEdited` has three entries |
| `example-macros` holds 14 macros and `example-macros-warnings` 15. In each, 7 instructions hold no marker of their own (one is `wrap_up`'s, which holds another macro's) and 3 say "otherwise nothing" (`house_style`, `notes/red_flags`, `notes/safety_net`) | counted twice |
| `example-macros` has 16 open hand edits from 31 and `example-macros-warnings` has 18. `example-nested-note` has 1 | counted from each `migrated/<package>/notices.json`, member `handEdits` |
| The 16: 1 template using `case` (`header_line`); 1 macro placed under two conditions (`counselling`); 5 macros the 30 engine placed before or after the reply (`counselling`, `section_caveat`, `table_note`, `preamble`, `sign_off`); 3 classifier questions (`house_style_applies`, `red_flags_applies`, `safety_net_applies`); 2 instructions that were templates (`silent_reminder`, `wrap_up`); 4 macros placed on a deliverable with a condition (`header_line`, `followup_only`, `brief_plan`, `follow_up_reminder`) | read, the same file |
| The 2 more in `example-macros-warnings`: `snippets/kept_note.md`, whose body's `if` decides what a macro body shows; and `macros/self_read.md`, a third instruction that was a template | read, the same file |
| 31's note for `counselling` has its split inside `nodes/standing_sections/standing_draft.md`: one macro for the place the 30 engine wrote after the reply, one for the prompt's offer when `include_counselling`, and the `patient_line` placement apart | read, `hand-edits/example-macros/README.md` |
| `example-nested-note`'s one open edit is a loop bound: 120,814 steps against 10,000. R136 rules 16 and 16 | read; R136 |
| `example-nested-note/nodes/refine/judge.md` is a classifier (format `verdict`). `plan-23`'s step 47b writes it `"question": []`, and its question is written as a new sentence | read, `plan-23`, the facts table and D6 |
| 6 more classifiers, all on `judgement`, are in the two macro packages, 3 in each | read, `plan-23`, the facts table |
| The rewriter's order, as the plans state it: steps that change which nodes exist first (5a, 54, 29a, 34, with 54 before 29a by R848); then the rest by number; steps 47b and 57 to 57c after step 40; `plan-26`'s steps after 57c, **step 51 among them** (R864: part 09 § 5 named 51 in the first group, and is corrected by the planning agent; where `plan-26`'s revision moves 47b after its step 51a, that plan's statement is the order); step 63 (`EmailAndPdfStep`); then `DerivedStep`; 59a; 59b; step 46, the formatter; `plan-25`'s steps 56 to 59; the last `\r\n` write | read, `plan-02` D7, `plan-21` D10, `plan-23` Task 5, `plan-25` "Where they run", `plan-26` "Where they run", `plan-36` Task 4 |
| Steps 57c and 63 are in part 09 § 4.9 | read; R770 |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `scripts/m39-build/`, the runbook, every approved plan's file, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes; `tests/V31FrozenTests.cs` holds it. `tests/Fixtures/ByteEquivalence/` is 31's fixture set and is not edited.
- **32 stays a preview.** No 32 version is published to a public registry. Nothing in this plan pushes a tag or opens a pull request in `consultologist-workflows`.
- **A builder does not edit the design.** Part 09's tables were changed by the planning agent (R770).
- **Nothing is claimed that an author did not claim.** No `"x-patientData": false`, no `expect.reproducible: true` on an agent node, no `alwaysRun` is written by the rewriter (part 09 § 1.3). The agent making a hand edit may write `alwaysRun` only in the closed list of part 09 § 4.9, with its reason in the notice (R16, R53).
- **The agent doing a hand edit chooses and tells the author** (A10): each choice is one entry of the package's `notices.json` and one line of the pull request.
- **No stored report moves.** `review` is optional in the schema and is never written into a report that the rewriter returns or a version holds (R777). A null `Review` is omitted when a report is written.
- **Patient data.** The fixtures and their snapshots hold fictional text only. A `review` entry holds ids, R211's words, the job id of a fictional run and a reader's lines about a fictional note.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. New pieces are written and tested unwired; contract files are pushed and not pinned; one switch task (R331, R332). A task that cannot be brought green is a **block**.
- **Fictional inputs only.**

## The three packages, by hand (step 62)

Each is a folder `tests/Fixtures/V32HandEdits/<package>/` in `plan-19`'s layout: `files/`, `<path>.deleted` marks, `notices.json` as a list of `{ file, text }`, and a `README.md`. Every file is in the formatter's stored form with its derived members (`plan-21`). `Raised.From31` lays the folder over the rewriter's output, as for every other hand-edit folder.

**Before writing anything, the builder lists every notice the rewriter writes for each of the three packages at 32.** The tables below are from 31's notices; plans 23, 26 and 29 change what the rewriter leaves. A notice at 32 that no row below answers is added to the pull request's list with the agent's choice (A10). A choice a clinician would read, or one the builder cannot make, is a **block**.

### `example-nested-note`

| File (the path as the rewriter leaves it) | Edit | Ruling |
|---|---|---|
| `nodes/sections/index.json` | the loop's bound, `max` 16, as part 05 § 2.3 writes it | R136 |
| `nodes/sections/paragraphs/index.json` | the same, 16 | R136 |
| `nodes/refine/judge.md` | its `question`, one sentence written by the agent; the same sentence leaves the body if the body holds it | `plan-23` D6; R763 |

One notice names both bounds and the count of steps publish reports at 32. If 16 and 16 do not publish at 32, it is a **block** and returns to the owner (R136).

### `example-macros` and `example-macros-warnings`

| 31's open edit | What the agent writes at 32 | Where | Ruling |
|---|---|---|---|
| A macro the 30 engine placed before or after the reply (`preamble`, `table_note`, `counselling`, `section_caveat`, `sign_off`) | an instruction that names the place in words, then the macro's marker alone on the last line (the shape measured valid, 24 of 24; `model-trials.md`) | `macros/<id>.md` | R657, R658 |
| `counselling`, placed under two conditions | two macros in `standing_draft`, one for each condition, as 31's note describes; the `patient_line` placement keeps the first. The migrated file has `instruction: []`, so both instructions are written new | `macros/counselling.md`, a new `macros/counselling_offered.md`, `nodes/standing_sections/standing_draft.md` | A10 |
| A classifier's question (`house_style`, `notes/red_flags`, `notes/safety_net`) | the `question` in the macro's `classifier` struct where step 51 moved it, or on the node where it stayed (R118, R135); "otherwise nothing" taken out of the macro's instruction (R664) | `macros/…`, `nodes/…` | R763 |
| `house_style`'s classifier | asks its question of the draft alone; the style's text is not given to it | `macros/house_style.md` | R762 |
| `silent_reminder`, an instruction that was a template | the macro is dropped, with its placements | `macros/silent_reminder.md.deleted`, the nodes that placed it | R762 |
| `wrap_up`, an instruction that was a template and held `sign_off`'s marker | loses the other macro's marker and names its own place, after `sign_off`'s | `macros/wrap_up.md` | R762 |
| `self_read`, an instruction that was a template (`example-macros-warnings` only) | the agent chooses, by the same reasoning as the two rows above, and says which in the notice | `macros/self_read.md` | R776 |
| `header_line`, whose body uses `case` | two snippets, each with an `if` | `snippets/…`, `macros/header_line.md.deleted` | A10 |
| A macro placed on a deliverable with a condition (4) | a snippet with that `if`, placed where 30 placed the macro | `snippets/…`, `deliverables/consult_note.md` | A10 |
| `snippets/kept_note.md`, whose body's `if` decides what a macro body shows (`example-macros-warnings` only) | each text as a snippet with its own `if`, placed where the text was | `snippets/…` | A10 |

- **No instruction says "otherwise nothing"** after the edit, and none is a lone conditional sentence with no marker (the shape that failed 13 of 24; `model-trials.md`).
- **Each question the agent writes is listed in the pull request,** seven in all if the rewriter leaves what 31 left: three in each macro package and one in `example-nested-note`. The owner reads them with the run on dev; no ruling is taken for each (R763).
- **The owner is told, not asked,** of R762's three choices and R776's one, in the pull request.
- **`example-macros-warnings` is not a copy of `example-macros`.** The builder edits both. A test compares the two folders' notices and the differences are listed in the pull request; the expected ones are `kept_note`, `self_read` and the package's own warnings.

## The reading list and its entry (R201, R211, R217, R766, R777, R779)

A reader of a migrated package's first run on dev is told what to look for. The entry:

```json
{ "outcome": null, "jobId": null, "readAtUtc": null,
  "changes": {
    "numbered_markers": "not_in_this_package",
    "generated_classifiers": "not_in_this_package",
    "judgement_evidence": null,
    "derived_gates": null,
    "concept_nodes": "not_in_this_package",
    "transcript_reading": "not_in_this_package",
    "converter": null,
    "item_names": null,
    "empty_object_deliverable": "not_in_this_package" },
  "wrong": [] }
```

- **The ids are ten: R217's nine and `text_written_twice`** (R850: a letter that holds a marker and also writes that macro's text in its own words; `not_in_this_package` where no node places a macro). **The nine are R217's.** `ReadingList.For(files)` writes `not_in_this_package` where the package cannot show the line (no macro placed; no macro with a `classifier`; no `judgement`; no node with an `if` and no reader with one; no `detect` or `retrieve`; no transcript input; no input with `source.extract`; no loop; no object-format deliverable) and `null` elsewhere.
- **A value in `changes` is one of R211's three words, or `null`.** `null` means not read yet, or the run could not be read (R779). `ReadingList.For` never writes `seen` or `wrong`: those are a reader's words.
- **`outcome` is one of 31's three words,** `close enough`, `needs a hand edit` or `ask the owner`, and `null` until a run is read (E92). A line marked `wrong` that a hand edit cannot put right makes it `ask the owner` (R201).
- **Where it is kept (R777).** A published version cannot change (R145), so the entry is not in the report a version holds. It is kept in a file in the reader's folder, `migration-reviews.json`: a list of `{ "package", "version", "review" }`. `scripts/migrate-workflow-package.cs --to 32 … --review-out <file>` adds the package's starting entry to that file; the reader fills it. The file is outside this repository: it holds job ids of runs on dev. **It is the one record of the reading** (R864): area 20's dev-run checklist (`plan-46`) is filled from this file, entry by entry, and holds no second copy of an outcome.
- **In the contract,** `v32/schemas/migration-report.schema.json` gains `review` as an optional member, so one schema describes the entry; a new `v32/schemas/migration-reviews.schema.json` describes the file. No stored report gains the member, so no report golden and no vector of an earlier plan moves.

## The proof over the fixtures (part 09 § 7, § 14.3)

- **`EveryFixture_RunsEveryStep_Publishes_AndRuns`:** for each of the 25, `Raised.From31` (every step in the rewriter's order, then the hand-edit folder, then the stored form), publish offline, run offline on the fixture's scenario (the one `plan-43-web-corpus-and-proof.md`'s table names for that fixture, R868: `default` where the fixture has one), and compare with its snapshot. This is the one walk part 09 § 14.3 says was never made.
- **`TheOrderOfTheSteps_IsTheRewritersOwn`** pins the order as a data file, `tests/V32Renames/data/step-order.json`. **The file is written in Task 3, from the facts table's row and before the builder reads the rewriter's step list,** so the test compares the plans' statement with the code and not the code with itself. A difference found then is reported in the pull request, with the plan each side rests on, and is a **block** only where two plans' statements cannot both hold. The file pins; it proves no order right.
- **`NoFixture_HasAnOpenHandEdit`:** after the lay-over, each of the rewriter's notices that needs an edit names a file the folder holds.
- **`EveryNumberedStep_IsBuilt`:** each step number of part 09 § 4 that is a rewriter step has a class in the step list, read from a data file, `step-numbers.json`, that the builder writes in Task 3 from part 09 § 4's tables alone (the numbers of every row whose kind is Mechanical or Hand edit, 57c and 63 among them), with the count of rows in the commit message. This is R60's "whatever rewriter steps the earlier slices left"; by the reviewer's search every numbered step is named in some plan.
- **`TheTwentyTwo_AreAsPinned`:** `tests/V32Renames/data/published-22.json` holds, for each of the 22 fixtures that publish before this plan, the SHA-256 of each published file, of its snapshot and of its migration report. The file is written in Task 3, before anything is laid over, and the test is green there. It must stay green through Task 4 with the file unchanged, whatever `GOLDEN_UPDATE_V32=1` regenerates. This is the baseline that "what must not move" is read against.
- **`EveryHandEditFolder_IsValidAtTheCurrent32`** (`plan-19`) covers the three new folders.
- **What the proof does not show,** said in the pull request: nothing about a model's replies; nothing about 31 (A7).

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The three packages are hand-edit folders in `plan-19`'s layout, laid over the rewriter's output. 31's fixture folders are not edited. | R561, R579; the freeze |
| D2 | `example-nested-note`'s bounds are 16 and 16; not publishing at 32 is a block. Its classifier's question is written here. | R136; `plan-23` D6 |
| D3 | The agent's four choices stand and are told: `silent_reminder`, `wrap_up`, `house_style`, `self_read`. | R762, R776 |
| D4 | The agent writes each classifier's question; each is a notice and a line of the pull request. | R763; A10 |
| D5 | The rewriter's order is pinned as data and tested. | A18; `plan-02` D7 |
| D6 | `review` is optional, is never in a stored report, and is kept in `migration-reviews.json` in the reader's folder. | R766, R777 |
| D7 | A value of `changes` may be `null`. | R779 |
| D8 | New notices and sentences are drafts, each listed in the pull request and in `plan-41`'s list. | R339, R760 |

## Owner actions (not tasks)

1. **After this plan's merge and a dev deploy** (dev's 32 records deleted and the raised fixtures published again, as after every slice): the owner starts an agent, with a fictional account, that reads one run of each of the 13 public packages on dev and fills each entry of `migration-reviews.json` (R201, R771). Area 20's dev-run checklist is filled from that file (R864). This is R201's once-on-dev run, and the reading R60 puts before go or no-go. It is not a task of the build.
2. **The owner reads** the entries marked `ask the owner`, and the questions of D4, with those runs (R763).
3. **Not this area's, listed so they are not lost** (area 20): the content releases; the pin record before the switch (R161) and how a pin is set back (R768); R683's condition confirmed before R250's step is called done; telling each account's owner by email (R61).

## Review Focus

1. **A hand edit that tells a model to write nothing** → `NoInstruction_TellsTheModelToWriteNothing`, over the instructions of every 32 fixture and nothing else (Task 3).
2. **A package of the 22 that moves** → `TheTwentyTwo_AreAsPinned`, against hashes pinned in Task 3 (Tasks 3, 4).
3. **A stored report that gains a member** → `AReportWithNoReview_WritesNoReviewMember`; `TheTwentyTwo_AreAsPinned`, whose pinned hashes include each report's (Tasks 2, 3, 4).
4. **A notice of the rewriter left with no edit** → `NoFixture_HasAnOpenHandEdit` (Task 4).
5. **A step in the wrong place, or never built** → `TheOrderOfTheSteps_IsTheRewritersOwn`, `EveryNumberedStep_IsBuilt` (Task 4).

---

### Task 1: The contracts, pushed and not pinned

**Files:**
- Submodule, pushed and not pinned: `external/consultologist-package-format` on `m40-build`: `v32/schemas/migration-report.schema.json` gains `review`, optional, with its ten ids (R217's nine and `text_written_twice`, R850), R211's three words or `null`, and 31's three words for `outcome`; a new `v32/schemas/migration-reviews.schema.json`; `v32/conformance/migration-vectors/` gains two reviews files, one for a package with a macro and one without.
- Create: `tests/Fixtures/V32HandEdits/_review_contracts/` (the pushed schemas, for Task 2's tests; deleted in Task 4).

- [ ] **Step 1:** Write the schema change, the new schema and the two vectors; run `scripts/check-v32.py` in the submodule; confirm every existing report vector still fits. Push. Do not move the pin.
- [ ] **Step 2:** Build and full suite: green, since nothing reads the new files. Commit.

### Task 2: The reading list, written and not called

**Files:**
- Create: `src/Consultologist.PackageFormat/Migration32/ReadingList.cs`
- Modify: `src/Consultologist.PackageFormat/Migration32/RewriterReport.cs` (a `Review` member, `null` by default and omitted when `null`; nothing sets it)
- Test: `tests/V32Renames/ReadingListTests.cs`

**Interfaces:**
- Produces: `ReadingList.For(IReadOnlyDictionary<string, byte[]> files) : JsonObject` (the entry above); `ReadingList.Ids` (R217's nine in its order, then `text_written_twice`, R850); `ReadingList.AddTo(JsonArray reviews, string package, string version, JsonObject review)`, which refuses a second entry for the same package and version.

- [ ] **Step 1:** Tests: one pair for each id, on an inline package that can show the line and one that cannot (`NumberedMarkers_AreNull_WhenANodePlacesAMacro`, `…NotInThisPackage_WhenNone`, and so on for the ten); `For_NeverWritesSeenOrWrong`; `TheEntry_FitsItsSchema` and `TheFile_FitsItsSchema` against `_review_contracts/`; `AReportWithNoReview_WritesNoReviewMember`. Run: fail.
- [ ] **Step 2:** Implement from the parsed headers; no publish, no run.
- [ ] **Step 3:** Run the class, then the full suite. Commit.

### Task 3: The three packages, written and not laid over

**Files:**
- Create: `tests/V32Renames/data/published-22.json`, `step-order.json`, `step-numbers.json` (Step 4).
- Create: `tests/Fixtures/V32HandEdits/_step62/example-nested-note/`, `…/example-macros/`, `…/example-macros-warnings/` (each `files/`, marks, `notices.json`, `README.md`). `Raised.From31` does not read a folder whose name begins `_` (as `plan-19`'s `_contracts` and `plan-23`'s `_questions` rest on; if it does, **block**).
- Test: `tests/V32Run/Step62Tests.cs`

- [ ] **Step 1:** List the rewriter's notices for the three packages at 32 and put the list in the commit message.
- [ ] **Step 2:** Tests, each laying a `_step62` folder over the rewriter's output itself: `ExampleNestedNote_PublishesWith16And16`, which asserts that the number in the folder's notice equals the count publish reports; `ExampleNestedNote_ItsClassifierHasAQuestion`; `ExampleMacros_Publishes`; `ExampleMacrosWarnings_Publishes_WithItsWarnings`; `NoInstruction_TellsTheModelToWriteNothing`, which reads each macro's `instruction` member only (a manifest's description may hold the phrase: `edge-missing-marker`'s does) and fails on the phrase or on an instruction whose only sentence begins "If" and holds no marker; `EveryNotice_NamesAFileInTheFolder`; `TheTwoMacroPackages_DifferOnlyWhereListed`. Run: fail.
- [ ] **Step 3:** Write the three folders by the tables above, in the stored form (`scripts/format-workflow-package.cs --write` on a scratch copy, then copied in). Every choice is a notice.
- [ ] **Step 4:** Write `tests/V32Renames/data/published-22.json`, `step-order.json` and `step-numbers.json` as *The proof over the fixtures* says, each before reading what it will be compared with, and the test `TheTwentyTwo_AreAsPinned`.
- [ ] **Step 5:** Run the class and the full suite: green, the 22 as pinned. Commit, with the notices and every question listed for the pull request.

### Task 4: The switch

**Files:**
- Move: the three `_step62` folders to `tests/Fixtures/V32HandEdits/<package>/`; delete `_step62/` and `_review_contracts/`.
- Modify: `scripts/migrate-workflow-package.cs` (`--to 32 --review-out <file>` adds the package's starting entry through `ReadingList.AddTo`, and prints the lines a reader must look for). `WorkflowPackageMigration31To32.Migrate` is not changed: it sets no `Review`.
- Create: three snapshots through `scripts/snapshot-workflow-package-v32.cs`.
- Modify, tests: every test that holds the three as refused is turned to "all 25 publish"; `tests/V32Scaffold/Raised.cs`'s list of fixtures that publish.
- Modify, docs: `docs/customizable-workflow/engine-v32.md` (the reviews file and the script's option).
- Submodule: export conformance with `CONFORMANCE_EXPORT_V32` (the three packages join `compiled-documents` and `migration-vectors`), push, move the pin.

**Earlier plans' tests this task turns.** The builder finds each by search, since not every name is given: `APackageRefusedAt31_IsRefusedAt32_WithTheSameSentences` (`plan-23`; its set becomes empty and the test is deleted, with a line in the pull request); `EveryFixture_PublishesWithItsGates` (`plan-25`), `EveryMigratedFixture_IsFormatted` (`plan-21`), `EveryHandEditFolder_IsValidAtTheCurrent32` (`plan-19`) and `SentBytesTests` (`plan-13`) each take three more packages; what `plan-26` D8, `plan-27` D5, `plan-29` D8 and `plan-30` rest on for the two macro packages.

**What moves:** three new snapshots; three new `resolve.json`, `lock.json` and diagram goldens; `sent-before.json` gains the three. **What must not:** any byte of the 22 fixtures' published files, snapshots or reports, held by `TheTwentyTwo_AreAsPinned`; `published-22.json` is not edited in this task. A moved one is a **block**.

- [ ] **Step 1:** Write the failing tests: `EveryFixture_RunsEveryStep_Publishes_AndRuns` over 25; `TheOrderOfTheSteps_IsTheRewritersOwn`; `EveryNumberedStep_IsBuilt`; `NoFixture_HasAnOpenHandEdit`; `ReviewOut_AddsOneEntry_AndRefusesASecond`. `TheTwentyTwo_AreAsPinned` is already green and stays so.
- [ ] **Step 2:** Make the moves and edits; make the three snapshots and the goldens with `GOLDEN_UPDATE_V32=1`; read the diff against "what must not".
- [ ] **Step 3:** Full build and suite; `.github/scripts/run-e2e.sh`. Open the pull request into `m40-build` with: every notice of the three packages; R762's three choices and R776's one, as told; every question written (D4); the steps `example-nested-note` counts at 32; any difference found in the step order; what the proof does not show; Owner actions 1 and 2.

---

## What outside the engine reads the format (R60)

Each is released before the engine, in step 1 of the switch (area 20). Listed here as R60 asks of slice 6's plans:

| Reader | What it reads | Where its 32 form is built |
|---|---|---|
| `consultologist-package-format` | the contract: schemas, sentences, constants, conformance | every plan, on its `m40-build` branch |
| `consultologist-agents` | the four catalogues, definitions, formats | plans 13, 15, 16, 17, 19, 23 |
| `consultologist-provenance` | the record at storage 13, the hash definitions, the log | plans 03, 07, 22, 30 to 34, 37 |
| `consultologist-workflows` | the thirteen public packages; its CI, which runs this repository's check script with `--write` and uploads; its README | area 20's content pull request; the script is `scripts/check-workflow-package-v32.cs` (`plan-01`) |
| The Web | Templates (read-only at 32), Create, History, the run diagram, the Markdown preview | plans 28, 30, 35, 38; area 19 |
| This repository's scripts | `check-`, `rerender-` and `snapshot-workflow-package-v32.cs`, `format-workflow-package.cs`, `migrate-workflow-package.cs --to 32`, `republish-packages-v32.cs` | plans 01, 03, 21, 39, 40 |
| The author's documents | the workflows repository's README, the app's Help page, the spec's own examples | area 20, with the content release |
| The MCP app | nothing of the format; it serves 31's two agents with the tool | stopped in R250's step |

Not checked: whether anything else outside these reads a package or a record (a saved query, a notebook, a client's script).

## Verification (end to end)

1. `dotnet build Consultologist.sln` and the suite are green; `.github/scripts/run-e2e.sh` is green; `V31FrozenTests` holds.
2. `dotnet run -v q --file scripts/migrate-workflow-package.cs -- --to 32 <the 31 form of example-macros> --hand-edits tests/Fixtures/V32HandEdits/example-macros --review-out <a scratch file>`, then `scripts/check-workflow-package-v32.cs` on the result, exits 0, and the scratch file holds one entry.
3. Not the build's: the runs on dev and their reading (Owner action 1).

## Not verified while planning (the builder reports, and stops where noted)

- Anything on 32's shape: every count is on 31's fixtures.
- What `example-nested-note` counts at 32 with 16 and 16. **Block** if it does not publish (R136).
- What the rewriter leaves in each of the three packages after plans 23, 26 and 29. Task 3 lists it first.
- Whether `Raised.From31` skips a folder whose name begins `_`.
- Whether the step order of the facts table is the order the plans' builds produced; `plan-25`'s and `plan-26`'s statements were read as one order and not run.
- Whether an existing report vector has `additionalProperties: false` at its top, so that an optional `review` needs the schema's change and no vector's.
- `open-decisions-proposals.md` (E92) at source: read through part 09's citation.

## Names this plan invents

`ReadingList`, `ReadingList.AddTo`, `--review-out`, `migration-reviews.json`, `migration-reviews.schema.json`, `_step62`, `_review_contracts`, `step-order.json`, `step-numbers.json`, `macros/counselling_offered.md`, `published-22.json`, every test name, and the branch `m40-area-18`. None is checked against factoryctl or against what earlier plans' builds named.

## Revisions

| Source | Change |
|---|---|
| R759 | Area 18 cut into three plans; this one holds Part A |
| R762, R776 | The four choices written as the agent's, told and not asked |
| R763 | The questions listed in the pull request and read with the dev run; `example-nested-note`'s among them |
| R766, R777, R779 | `review` optional, kept in a file beside the reader's records, never in a stored report; `changes` may be `null` |
| R770 | Steps 57c and 63 cited from part 09 § 4.9; the builder writes nothing into the design |
| R771 | The reading on dev is an owner action, done by an agent the owner starts |
| The check, finding 7 | `example-nested-note` needs a third file, its classifier's question |
| The check, finding 8 | 18 open hand edits in `example-macros-warnings`; `kept_note` and `self_read` named; `counselling`'s split as 31's note has it |
| The check, finding 12 | No report golden moves: `Migrate` sets no `Review`, and a null one is omitted |
| The check, finding 13 | The step order as plans 21, 23, 25, 26 and 36 state it |
| The check, finding 20 | `wrap_up` is one of the seven, not two; no count of hand-edit folders is given; the bound's test asserts the notice's number; the "otherwise nothing" test reads instructions only; `EveryNumberedStep_IsBuilt` added; R201's run in the owner actions |
| R864 | Step 51 is in `plan-26`'s place, after 57c, in the order row; `migration-reviews.json` is the one record of the reading, and area 20's checklist is filled from it |
| R848 | Step 54 before 29a in the order row |
| The second read, finding 10 | Hashes of the 22 fixtures' published files, snapshots and reports are pinned in Task 3; `TheTwentyTwo_AreAsPinned` is Review Focus 2's test and replaces `NoGoldenReport_Moved`, which had no baseline; the two step files are written before the code they are compared with, and are said to pin, not prove |
| R850, R868, after the second read | The reading list has ten ids, with `text_written_twice`; the proof's scenario for each fixture is the one `plan-43`'s table names |
