# specVersion 32 the migration's last steps and the proof over the fixtures Implementation Plan (Milestone 40, area 18, first pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 18 in one plan. The owner ruled its thirteen points (R759 to R771), and R759 cut the area into three pull requests; this is the first. An independent reviewer, who did not write the draft, then read it against the sources; its findings are applied, and the owner ruled the eight points it raised (R772 to R779). The section *Revisions* at the end lists what changed. A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27; its findings are applied, and the owner ruled its points (R861 to R864; R864 is the one that touches this plan). A third independent reader read the plan as revised, on 2026-12-27; its findings are applied, each after its source was opened, and the owner's rulings R895 and R909 touch this plan.

## Context

Slices 1 to 5 are planned (`plan-01` to `plan-38`). Each added its own steps to the 31-to-32 rewriter and left three fixture packages refused. Slice 6 (#1610) is areas 18 to 20. Area 18 is "the migration's last steps, the bulk publish door, and the proof over the fixtures" (`milestone-size.md`), in three pull requests (R759):

| Pull request | Plan | Holds |
|---|---|---|
| First | this plan | Step 62: three packages rewritten by hand; all 25 fixtures publishing at 32; the report's `review` entry; one test that runs every rewriter step over every fixture; each fixture's one scenario in 32's form |
| Second | `plan-40-republish-door.md` | The bulk publish door for operators, its listing route, its script and its record |
| Third | `plan-41-sentence-list.md` | One list of every sentence drafted in slices 1 to 5, for the owner's sitting |

Area 19 has Create and History at 32. Area 20 has turning 32 on: the content releases, the drain, the switch with its pin record (R161), how a pin is set back (R768), applying the ruled wordings (R760), R683's condition and R250's last step.

Its branch is written as `m40-area-18`, into `m40-build`; the name is not checked against factoryctl. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Not this plan's:** the door (`plan-40`); the sentence list (`plan-41`); any screen (area 19); any tag, deploy or pull request in `consultologist-workflows` (area 20); the reading of runs on dev, which is the work of an agent the owner starts (R771).

**Goal:** all 25 fixture packages are 32 packages that publish and run offline, each with its one snapshot and its one named scenario; and a reader of a migrated package's first run has a list of what to look for, with a place to write what was seen.

**Architecture:** no engine behaviour is added. The three packages are content, kept as hand-edit folders beside those plans 19 and 23 already hold, and laid over the rewriter's output by the library's `HandEdits.LayOver` (`plan-19`, D4, D5). The reading list is a pure class over a package's files. Its entry is not written into any report that a published version holds (R777): it is written to a file by the migrate script, on request, and filled there by a reader.

**Tech Stack:** .NET 10, xUnit. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/09-migration-and-switch.md` §§ 1 to 5, 7 and 14; `migration-round.md` (A7, A8, A10, A18, A21); `design-rulings.md` R16, R53, R80, R85, R118, R120, R135, R136, R145, R153, R200, R201, R211, R217, R331, R332, R561, R579, R621, R664, R731, R759, R762, R763, R766, R770, R771, R776, R777, R779, R786, R848, R850, R864, R895, R897, R909 (which replaces R882 and the scenario half of R868), R918, R919, R920, R937, R938, R940, R960, R962; `plan-01-scaffold.md` (D1); `plan-02-renames.md` (D7, D8); `plan-17-quoted-and-evidence.md` (the 32 copies of the edge tests); `plan-19-concept-nodes-replaced.md` (D4 to D7); `plan-21-formatter.md` (D10); `plan-23-classifiers-and-null.md` (D6, Task 5); `plan-25-derived-gates.md`; `plan-26-generated-classifier.md` (D8); `plan-29-marker-sentences.md` (D8); `plan-36-publish-rules-and-empty.md`.

## Counted and read for this plan (2026-12-27)

Counts are on 31's shape, with 31's hand edits laid over. Nothing of 32 exists.

| Fact | Basis |
|---|---|
| 25 fixture packages: 13 public, 3 composer, 9 edge. 22 publish at 31; `example-macros`, `example-macros-warnings` and `example-nested-note` do not | counted by the planning script and again by the reviewer; `HandEditsTests.NotEdited` has three entries |
| `example-macros` holds 14 macros and `example-macros-warnings` 15. In each, 7 instructions hold no marker of their own (one is `wrap_up`'s, which holds another macro's) and 3 say "otherwise nothing" (`house_style`, `notes/red_flags`, `notes/safety_net`) | counted twice |
| `example-macros` has 16 open hand edits from 31 and `example-macros-warnings` has 18. `example-nested-note` has 1 | counted from each `migrated/<package>/notices.json`, member `handEdits` |
| The 16: 1 template using `case` (`header_line`); 1 macro placed under two conditions (`counselling`); 5 macros the 30 engine placed before or after the reply (`counselling`, `section_caveat`, `table_note`, `preamble`, `sign_off`); 3 classifier questions (`house_style_applies`, `red_flags_applies`, `safety_net_applies`); 2 instructions that were templates (`silent_reminder`, `wrap_up`); 4 macros placed on a deliverable with a condition (`header_line`, `followup_only`, `brief_plan`, `follow_up_reminder`) | read, the same file |
| The 2 more in `example-macros-warnings`: `snippets/kept_note.md`, whose body's `if` decides what a macro body shows; and `macros/self_read.md`, a third instruction that was a template | read, the same file |
| 31's note for `counselling` has its split inside `nodes/standing_sections/standing_draft.md`: one macro for the place the 30 engine wrote after the reply, one for the prompt's offer when `include_counselling`, and the `patient_line` placement apart. **The offered one left the choice to the model:** 30's instruction is "If the plan starts or continues a hormone therapy, …; otherwise nothing.", and 31's note says it "would get a `judgement` node before `standing_draft` (R13), asking *Does the plan start or continue a hormone therapy?*". The migrated file has `instruction: []`, so the phrase is not in it | read, `hand-edits/example-macros/README.md`; `vendored/example-macros/macros/counselling.md:3`; `migrated/example-macros/macros/counselling.md` |
| `example-nested-note`'s one open edit is a loop bound: 120,814 steps against 10,000. R136 rules 16 and 16 | read; R136 |
| `example-nested-note/nodes/refine/judge.md` is a classifier (format `verdict`). `plan-23`'s step 47b writes it `"question": []`, and its question is written as a new sentence | read, `plan-23`, the facts table and D6 |
| 6 more classifiers, all on `judgement`, are in the two macro packages, 3 in each | read, `plan-23`, the facts table |
| The rewriter's order is stated by the plans as pairs, not as one list: `plan-02` D7 has 3, 1, 2; then 5a; 54 and 55 before 29a (R848); then 29, 28 for a folder item, 29b, 29a, 27, 30; then 4, 6 to 24, 26, 28, 43; 37a; then the derived members. That is not "by number". Later plans add: 47b and 57 to 57f after step 40 (57d, 57e and 57f each have a row in part 09 § 4.9; 57e and 57f are R898's two notice steps); `plan-26`'s steps after 57f, `plan-23`'s last step (R920, which changes R864's "after 57c"), **step 51 among them** (R864, R920; where `plan-26`'s revision moves 47b after its step 51a, that plan's statement is the order); step 63 (`EmailAndPdfStep`) before `DerivedStep`; then 59a; 59b; step 46, the formatter; `plan-25`'s steps 56 to 59; the last `\r\n` write. Earlier plans place steps too: `plan-10` D10 puts 34 after 33d and before 33a; `plan-23` Task 5 gives 57, 57a, 57b, 57c, 57d, 57e, 57f; `plan-04` D6, `plan-08` D1, `plan-09` D12, `plan-13`, `plan-17` D16, `plan-20` D14 and `plan-22` D6 each state where their steps stand. **The tail stays last (R960):** every plan's steps stand before `DerivedStep`, and after it come only 59a, 59b, step 46, `plan-25`'s steps and the last write. The fourth read found that plans 03, 04, 08, 09, 10 and 17 were worded so that their steps stood after 59b, which made a cycle with plans 13, 20 and 22; R960 corrects those plans. Only 55 against 54 has no stated pair | read, `plan-02` D7, `plan-10` D10, `plan-21` D10, `plan-23` Task 5, `plan-25` "Where they run", `plan-26` "Where they run", `plan-36` Task 4; the fourth read across the plans, finding 1 |
| Part 09 § 4 has ten tables of numbered rows (§§ 4.1 to 4.10). § 4.2, the 22 renames (steps 6 to 27), has no Kind column; the other tables' kinds are Mechanical, "Mechanical (nothing changes)", Hand edit, Refusal (step 3), "Regenerated, after the hand edits" (step 60) and one blank (47a). § 4.11 is work by hand (61, 62) | read, the tables' heads; the fourth reader counted 84 numbered rows in §§ 4.1 to 4.10 (6, 22, 5, 15, 12, 3, 5, 3, 11, 2) and 2 more in § 4.11 |
| `IRewriterStep.Number` is one string, and `plan-26` gives one class two numbers (`MoveClassifierStep` for 51 and 51a, `StayingClassifierNoticeStep` for 53 and 53a) | read, `plan-02` (Task 2's interfaces, `IRewriterStep`); `plan-26` (Task 4's files) |
| **The scenario files are in 30's form.** Each of the 88 files under `tests/Fixtures/ByteEquivalence/scenarios/` holds `description`, `inputs`, `profile`, `macroChoices` and `outputs`, with outputs keyed by 30's instance keys (`problem_draft:0`). 31 turns one into a run's request with `V31.Harness.ByteEquivalence.RequestFor(scenario30, capture30, migrated, plan)` and `KeyMap`, which need the 30-to-31 migration's result and the 31 package's `RunPlan` (`Equivalence` is only a `using` alias in four test files). `plan-01` D1 leaves all of it out of the V32 copy. So no 32 code can run a scenario file as it is | read, `scenarios/edge-missing-marker/reply-holds-macro.json`; `V31/Harness/ByteEquivalence.cs` (`RequestFor`); `V31/Harness/KeyMap.cs`; `plan-01` D1 |
| **What a 31 request holds, and for whom there is none.** `RequestFor` copies every reply of the **capture** into the request's `Outputs`, stub-generated ones included: 208 replies over the 25 chosen scenarios, where the 25 scenario files themselves pin 53, in 12 files (13 pin nothing). `example-macros` and `example-macros-warnings` do not publish at 31, have no report and no `RunPlan`, so `RequestFor` cannot be called for them; `example-nested-note` is compared as migrated and has one. A request also holds three things the scenario file has no member for: `EnginePlaced` (at 31 a pinned reply gets an engine-placed macro's marker at run time; nothing sets it at 32, `plan-28`), `StartedAtUtc` (`ByteEquivalence.CapturedAtUtc`, 2026-11-10 12:00 UTC) and `run.package` | the fourth read of area 18, findings 2, 4 and 5, counted by its script; `V31/Harness/ByteEquivalence.cs` (the loop over `capture30["outputs"]`, read by the planning agent); `tests/V31Migration/HandEditsTests.cs` (`NotEdited`, `ComparedAsMigrated`); `V31/Harness/OfflineRun.cs` (`OfflineRequest`) |
| Three of the 88 scenario files pin three un-numbered macro markers (`edge-missing-marker/reply-holds-macro`, `edge-unruled-whitespace/default`, `test/general/letrozole-placeholder-in-reply`), a fault at 32 (`plan-28`); the first two are among the 25. They pin outputs under 30's keys. `composer-sources/awkward-texts`, also chosen, pins `{{ 3 * 2 }}`, `{{ "{{" }}` and `{{ "}}`, which are text and not markers | the fourth read of area 18, finding 12, counted over the 88; the first two files read |
| **R909's table, from 30's captures** (the files under `captures/` are what the specVersion 30 engine produced, held in 31's fixture set; R937 corrects "31's")**:** `default` composes at least one deliverable in 13 of the 14 fixtures that have one; `example-v12-constructs`' `default` ends `Failed` with none, and its first scenario by name that composes one is `followup-chosen`. The eleven with no `default` take: `composer-gates` `clinician-checks-pass`; `composer-macros` `empty-body`; `composer-sources` `awkward-texts`; `edge-answer-outside-set` `answer-in-set`; `edge-flag` `reply-does-not-fit`; `edge-gated-leaf` `branch-taken`; `edge-items-not-run` `third-problem-not-run`; `edge-missing-marker` `reply-holds-macro`; `edge-no-branch` `plan-included`; `edge-source-no-branch` `branch-taken`; `edge-unset-object` `intake-unset`. **`edge-flag`'s one scenario composes a deliverable at 30 and nothing at 31:** the run is `Failed`, since a reply that does not fit is retried and then fails, and 32 keeps that. It is the one fixture whose scenario composes nothing (R938). For the other 22 with a 31 report the chosen scenario's status is the same at 31 and a deliverable has text | computed by the reviser's script over `captures/`, 2026-12-27, and again by the fourth reader; `tests/V31Migration/EdgeCasePackagesTests.cs` (the `edge-flag` test asserts `("Completed", RunState.Failed)`), read by the planning agent; `tests/Fixtures/ByteEquivalence/README.md` |
| The two macro packages differ at 31 in: `macros/header_line.md`, `macros/index.json`, `macros/self_read.md` (in `-warnings` only), `manifest.json`, `nodes/summary.md`, `notices.json` and `snippets/kept_note.md` | `diff -rq` over `migrated/`, run by the reviser |
| `v31/schemas/migration-report.schema.json` has `additionalProperties: false` at its top, with seven members | read |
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
| `counselling`, placed under two conditions | two macros in `standing_draft`, one for each condition, as 31's note describes; the `patient_line` placement keeps the first. The migrated file has `instruction: []`, so both instructions are written new. **The offered one, `counselling_offered`, gets a `classifier` struct** with the question 31's note gives, "Does the plan start or continue a hormone therapy?" (R895), so the model's choice at 30 is a classifier's answer at 32 and no instruction says "otherwise nothing" | `macros/counselling.md`, a new `macros/counselling_offered.md` with its `classifier`, `nodes/standing_sections/standing_draft.md` | A10; R895 |
| A classifier's question (`house_style`, `notes/red_flags`, `notes/safety_net`) | the `question` in the macro's `classifier` struct where step 51 moved it, or on the node where it stayed (R118, R135); "otherwise nothing" taken out of the macro's instruction (R664) | `macros/…`, `nodes/…` | R763 |
| `house_style`'s classifier | asks its question of the draft alone; the style's text is not given to it | `nodes/house_style_applies.md`: the classifier stays on its node, since the macro is placed through a snippet (R135; `plan-26`, the facts table) | R762 |
| `silent_reminder`, an instruction that was a template | the macro is dropped, with its placements | `macros/silent_reminder.md.deleted`, the nodes that placed it | R762 |
| `wrap_up`, an instruction that was a template and held `sign_off`'s marker | loses the other macro's marker and names its own place, after `sign_off`'s | `macros/wrap_up.md` | R762 |
| `self_read`, an instruction that was a template (`example-macros-warnings` only) | the agent chooses, by the same reasoning as the two rows above, and says which in the notice | `macros/self_read.md` | R776 |
| `header_line`, whose body uses `case` | two snippets, each with an `if` | `snippets/…`, `macros/header_line.md.deleted` | A10 |
| A macro placed on a deliverable with a condition (4) | a snippet with that `if`, placed where 30 placed the macro | `snippets/…`, `deliverables/consult_note.md` | A10 |
| `snippets/kept_note.md`, whose body's `if` decides what a macro body shows (`example-macros-warnings` only) | each text as a snippet with its own `if`, placed where the text was | `snippets/…` | A10 |

- **No instruction says "otherwise nothing"** after the edit, and none is a lone conditional sentence with no marker (the shape that failed 13 of 24; `model-trials.md`).
- **Each question the agent writes is listed in the pull request,** nine in all if the rewriter leaves what 31 left (R895): four in each macro package (`house_style`, `notes/red_flags`, `notes/safety_net`, and `counselling_offered`'s) and one in `example-nested-note`. The owner reads them with the run on dev; no ruling is taken for each (R763).
- **The owner is told, not asked,** of R762's three choices and R776's one, in the pull request.
- **`example-macros-warnings` is not a copy of `example-macros`.** The builder edits both. A test compares the two folders' notices and the differences are listed in the pull request; the expected ones are `kept_note`, `self_read`, `macros/header_line.md` (a `when "triage"` arm in one), `nodes/summary.md`, the manifest, the macro index and the package's own warnings, as the facts table lists them at 31.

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
    "empty_object_deliverable": "not_in_this_package",
    "text_written_twice": "not_in_this_package",
    "macro_text_where_condition_false": "not_in_this_package" },
  "wrong": [] }
```

- **The ids are eleven: R217's nine, `text_written_twice`** (R850: a letter that holds a marker and also writes that macro's text in its own words) **and `macro_text_where_condition_false`** (R897: a macro's text placed in a letter although the condition its instruction once held is false for the patient). Both are `not_in_this_package` where no node places a macro. **The nine are R217's.** `ReadingList.For(files)` writes `not_in_this_package` where the package cannot show the line (no macro placed; no macro with a `classifier`; no `judgement`; no node with an `if` and no reader with one; no `detect` or `retrieve`; no transcript input; no input with `source.extract`; no loop; no object-format deliverable) and `null` elsewhere.
- **A value in `changes` is one of R211's three words, or `null`.** `null` means not read yet, or the run could not be read (R779). `ReadingList.For` never writes `seen` or `wrong`: those are a reader's words.
- **`outcome` is one of 31's three words,** `close enough`, `needs a hand edit` or `ask the owner`, and `null` until a run is read (E92). A line marked `wrong` that a hand edit cannot put right makes it `ask the owner` (R201).
- **Where it is kept (R777).** A published version cannot change (R145), so the entry is not in the report a version holds. It is kept in a file in the reader's folder, `migration-reviews.json`: a list of `{ "package", "version", "review" }`. `scripts/migrate-workflow-package.cs --to 32 … --review-out <file>` adds the package's starting entry to that file; the reader fills it. **`version` starts as `null`:** the script runs offline on a folder, and the version the reader's run used is the one dev's publish assigns. The reader writes it with the job id. `AddTo` refuses a second entry for a package that still has one with `version` `null`. The file is outside this repository: it holds job ids of runs on dev. **It is the one record of the reading** (R864): area 20's dev-run checklist (`plan-46`) is filled from this file, entry by entry, and holds no second copy of an outcome.
- **In the contract,** `v32/schemas/migration-report.schema.json` gains `review` as an optional member, so one schema describes the entry; a new `v32/schemas/migration-reviews.schema.json` describes the file. No stored report gains the member, so no report golden and no vector of an earlier plan moves.

## The proof over the fixtures (part 09 § 7, § 14.3)

- **`EveryFixture_RunsEveryStep_Publishes_AndRuns`:** for each of the 25, `Raised.From31` (every step in the rewriter's order, then the hand-edit folder, then the stored form), then publish offline. **Publish itself runs the package's one stored test, its snapshot** (`tests/migration_snapshot.json`, with its own generated inputs; part 09 § 4.10, step 60), so the snapshot is compared there and nowhere else. Then the fixture's one named scenario is run offline through `FixtureScenarios.RunAsync` (below), and the test asserts that the run ends and composes at least one deliverable, **except `edge-flag`, whose run must end failed with no deliverable composed** (R938). A scenario's run is not compared with the snapshot: they are two runs on different inputs. This is the one walk part 09 § 14.3 says was never made.
- **`TheOrderOfTheSteps_IsTheRewritersOwn`** pins the order as a data file, `tests/V32Renames/data/step-order.json`: **a list of pairs `{ "before", "after", "source" }`,** one for each order **any plan from 01 to 39 states**, and not only the later ones ("54 before 29a", `plan-02` D7 and R848; "34 after 33d and before 33a", `plan-10` D10; "36 after 33a and before 39", `plan-13`; "42 after 34 and before `DerivedStep`", `plan-20` D14; "40 after 39", `plan-22` D6; "51 after 57f", `plan-26` and R920; "every step before `DerivedStep`, then 59a, 59b, 46", R960), with the plan and decision it rests on. The builder reads every plan's statement of where its steps stand; a file made from six plans alone would not have held the pairs in which the fourth read found a cycle. **One order satisfies every stated pair,** assembled in the fourth read from the plans' own statements: 3, 1, 2; 5a; 54, 55; 29, 28 (folder item), 29b, 29a, 27, 30; 4, 6 to 24, 26, 28, 43; 37a; 31, 32, 32a, 32b, 33d; 34; 33a, 33b, 33c; 5, 60a; 25; 35, 35a, 35b; 36; 39; 37, 41; 42; 38 (both halves); 40; 47, 57, 57a to 57f; 51, 51a, 47b, 50, 53, 53a; 44, 48, 45, 49; 63; `DerivedStep`; 59a; 59b; 46; 56, 58, 58a, 59; the write. **The file also holds that list in full, as `order` (R962):** a place no plan fixes is filled by step number. Six places are so filled, each marked in the file with `"source": "R962, by number"`: 5 and 60a against 25 and the 35s; 25 against the 35s and 36; 37 and 41 against 42; 42 and 38 against 40; 47 against 57; 63 against 49. Step 52 is a hand edit and has no class in the rewriter (`plan-26`'s `_macro_questions`); by its number it stands between 50 and 53, and the file says so in a note and holds no entry of the step list for it. A second test, `TheStepList_IsTheOneOrder`, asserts that the rewriter's step list equals `order`. The pull request names any by-number place that the builder finds to matter (a step that reads what the other writes), and that is a **block** until the owner rules it. The test asserts that each pair holds in the rewriter's step list. **The file is written in Task 3, from the plans' statements and before the builder reads the rewriter's step list,** so the test compares the plans with the code and not the code with itself. A pair that does not hold is reported in the pull request, with the plan each side rests on, and is a **block** only where two plans' statements cannot both hold. A step no pair places is listed in the pull request as unplaced by the plans; 34 and 57d are placed (`plan-10` D10, `plan-23` Task 5), and only 55 against 54 is known to lack a pair. The file pins; it proves no order right.
- **`NoFixture_HasAnOpenHandEdit`:** after the lay-over, each of the rewriter's notices that needs an edit names a file the folder holds. The notices are read as the report holds them when it is written, which is after step 51 has re-keyed every notice for a node it removed to the macro's file (R950; `plan-26`, Task 4), so a notice never names a node file that step 51 took away.
- **`EveryNumberedStep_IsBuilt`** (R786): a data file, `step-numbers.json`, that the builder writes in Task 3 from part 09 § 4's tables and the plans' own file lists, before reading the step list. It holds three lists. `steps`: every numbered row of §§ 4.1 to 4.10, the 22 renames of § 4.2 and step 3 among them (the rewriter runs it first, `plan-02` D7), 57c, 57d, 57e, 57f and 63 among them (57e and 57f are `plan-23`'s, R898, and have rows in part 09 § 4.9). Steps 59a and 59b have no row in § 4, only a sentence under § 4.10; they are in the code and not in this data, and the test does not mind a step in the list that the data lacks. `answeredBy`: a number whose class answers another number too, with that number and the plan's line (`51a` with `51`, `53a` with `53`; `plan-26`). `noStep`: each numbered row that is no rewriter step, with its reason in the row's own words (60, regenerated after the hand edits; a row whose kind says nothing changes, where the plan that owns it builds no class). The test asserts that each entry of `steps` is the `Number` of a step in the list or is in `answeredBy` beside one that is, and that every numbered row of § 4.1 to § 4.10 is in exactly one of `steps` and `noStep`. The count of rows in each list is in the commit message. A row the builder cannot place from part 09 and the plans is listed in the pull request and not guessed. This is R60's "whatever rewriter steps the earlier slices left".
- **`TheTwentyTwo_AreAsPinned`:** `tests/V32Renames/data/published-22.json` holds, for each of the 22 fixtures that publish before this plan, the SHA-256 of each published file, of its snapshot and of its migration report. The file is written in Task 3, before anything is laid over, and the test is green there. It must stay green through Task 4 with the file unchanged, whatever `GOLDEN_UPDATE_V32=1` regenerates. This is the baseline that "what must not move" is read against.
- **`EveryHandEditFolder_IsValidAtTheCurrent32`** (`plan-19`) covers the three new folders.
- **What the proof does not show,** said in the pull request: nothing about a model's replies; nothing about 31 (A7).

## The fixtures' scenarios at 32 (R909)

**The rule (R909, which replaces R882 and the scenario half of R868; R919; R937; R938).** Each fixture has one named scenario: `default` where it composes a deliverable, otherwise the first scenario by name that does. The choice is made on 30's captures, which are the files under `captures/` and exist now (R937 corrects R919's "31's"), and confirmed at 32, and is the table of the facts section: 13 fixtures take `default`, `example-v12-constructs` takes `followup-chosen`, and the eleven with no `default` take the ones listed there. **`edge-flag` is the one fixture whose scenario composes nothing (R938):** it has one scenario, the fixture exists to show a reply that does not fit failing the node, and its run at 32 must end failed with no deliverable. **For each of the other 24, a named scenario whose run at 32 composes no deliverable is a block,** and the owner picks (R909, R919).

**Where the table lives: one place.** `tests/V32Scaffold/FixtureScenarios.cs`, `FixtureScenarios.Table`, from a fixture's name (`test/general` among them) to its scenario's name, and `FixtureScenarios.ComposesNothing`, the set that holds `edge-flag` and nothing else. `plan-43`'s corpus reads both and holds no copy of either.

**The 32 form of a scenario (R918, R937).** No 32 code can run a 30-form scenario file (the facts table). So each named scenario has a 32 copy, written by hand by the builder, `tests/Fixtures/V32Scenarios/<fixture>.json` (`tests/Fixtures/V32Scenarios/test/general.json` for the nested one), as `plan-17` made `tests/Fixtures/V32EdgeTests/` for the edge tests. Nothing under `tests/Fixtures/ByteEquivalence/` is edited. A file holds:

```json
{ "scenario": "reply-holds-macro",
  "description": ["…"],
  "inputs": { }, "profile": { }, "run": { "date": "2026-11-10" },
  "outputs": { "node.letter": "…\n{{ macro.follow_up.1.content }}\n…" } }
```

- **`inputs` and `profile`.** For the 23 fixtures that have a 31 request, they are what 31's own code gives: the builder calls `V31.Harness.ByteEquivalence.RequestFor` on the 31 fixture (31's code stays in the solution and a test may call it) and writes the request's two members out. **For `example-macros` and `example-macros-warnings`, which have no 31 request,** the builder writes them from the 30 scenario file's `inputs` and `profile`, in 31's input ids, one README line for each id that changed. Where an earlier plan changed how an input's value is given at 32 (a file input, `plan-04`; a default, `plan-08`), the builder writes the value in 32's form and lists it.
- **`run`** holds `date` only, the date of 31's fixed clock. `run.package` is not in the file: the helper sets it from the 32 plan it runs.
- **`outputs` holds only what the 30 scenario file itself pins (R937),** 53 replies in 12 of the 25 files, each under 32's row key. The other 155 replies of a 31 request are the capture's, most of them stub-generated at 30; they are not pinned, and V32's stub generates them. A scenario file whose 30 form pins nothing has `"outputs": {}`. To each pinned reply the builder adds, by hand, what it needs to be valid at 32, and nothing more:
  - **its 32 key:** each key an earlier plan changed is re-keyed (`plan-24`'s unwrapped loops, `plan-26`'s moved classifiers, as that plan re-keyed the two edge tests);
  - **each pinned marker's number** (`plan-28`). `composer-sources/awkward-texts` pins `{{ 3 * 2 }}`, `{{ "{{" }}` and `{{ "}}`; they are text and stay as written;
  - **each engine-placed macro's marker.** At 31 the run adds it to a pinned reply (`OfflineRequest.EnginePlaced`); at 32 nothing does, and a reply without an offered macro's marker is refused (R664). So where a pinned reply's node places a macro the 30 engine placed (`composer-macros/empty-body`, two macros; `edge-unruled-whitespace/default`, one), the builder writes the numbered marker into the pinned reply, on the line the hand-edited instruction names;
  - **each classifier's answer the pinned reply depends on.** Where a macro in a pinned reply's prompt is offered by a classifier (`edge-missing-marker`, `edge-unruled-whitespace`), the classifier's answer is pinned too, under its 32 key, so that the macro is offered and the pinned marker is valid. At 31 `RequestFor` took that answer from the capture;
  - **`"evidence": null`** on a pinned `judgement` (`plan-17`).
  - **A pin whose node is gone at 32** (a concept node `plan-19` replaced) is dropped, and the nodes that replace it take generated replies.
- **Every change is one line of `tests/Fixtures/V32Scenarios/README.md`:** the fixture, the 30 key, the 32 key or "dropped" or "added", what was added (a number, a marker, an answer), and the plan or ruling that asks for it.
- **Not the 88.** Only the 25 named scenarios are copied. No other scenario is run at 32 by any plan, `example-v12-constructs`' `default` among them.

**The helper `plan-43` calls.** `FixtureScenarios.RunAsync(string fixture) : Task<FixtureRun>`, with `FixtureRun(IReadOnlyDictionary<string, byte[]> Published, RunPlan Plan, OfflineRequest Request, OfflineResult Result)`: it raises the fixture (`Raised.From31`), publishes it offline, reads the fixture's file under `V32Scenarios/`, and runs it with V32's `OfflineRun.RunAsync`, generating a reply where none is pinned. **Its clock is a constant of its own,** `FixtureScenarios.StartedAtUtc`, 2026-11-10 12:00 UTC, the value of 31's `ByteEquivalence.CapturedAtUtc`, which is not in the V32 copy; `run.package` is the published 32 package's name and version. It takes no scenario name: one fixture, one scenario. It assembles no record: `plan-43` does that from `Result`.

**`plan-25`'s two safety properties, run again here (R940).** `plan-25` runs `NoReaderRan_WhileANodeItReads_WasNotNeeded` and `NoOwnIfWasDecided_OnANodeThatWasNotNeeded_UnlessTheRowWasNotNeededToo` over what can run in its own area: each publishing fixture's snapshot run, the nine edge tests and its example package. The 32 scenarios exist only from this plan. So `FixtureScenariosTests.TheGateProperties_HoldOnEveryScenarioRun` calls `plan-25`'s helper `GateProperties.Violations(RunPlan plan, OfflineResult result)` (`tests/V32Gates/GateProperties.cs`; `plan-25`, D15), which holds both properties, with each of the 25 `FixtureRun`s' `Plan` and `Result`, and asserts no violation. That is the one test of it here. A failure is a **block**: it is the fault `plan-25` exists to prevent. **Two more duties `plan-25` hands this plan** (its D15 and Task 5): the rows of the 25 scenario runs whose state changed join `tests/Fixtures/V32Gates/expected/rows-that-change.json`, keyed by package, key and scenario run, under `plan-25`'s rule of expected kinds, and a row change outside it is a block; and the packages that first publish in this plan are held to `plan-25`'s `EveryFixtureThatPublishes_PublishesWithItsGates` and `NoFixtureThatPublishes_NeedsAlwaysRun`, which then run over all 25.

**Tests.** `TheScenarioTable_IsR909sRuleOver30sCaptures` (the table equals the rule worked over `captures/`: `default` where its capture holds a composed deliverable, otherwise the first by ordinal name whose capture does; `ComposesNothing` is `edge-flag` alone); `EveryFixture_HasItsScenarioFile_NamedAsTheTableSays`; `EveryPinnedOutput_IsForAKeyItsRunAsksFor` (no dead pin: each key of `outputs` is a row key the run asks a reply for); `NoPinnedMarker_IsWithoutItsNumber`, which looks for the macro-marker form `macro.<id>.content` only and not for any text in double braces; `EveryOfferedMacrosMarker_IsInItsPinnedReply` (for each pinned reply, each macro its node's prompt offers on that run has its numbered marker in the reply: this is what sees a missing engine-placed marker, which the test before it cannot); `NoScenarioFile_PinsAReplyItsThirtyFormDidNot` (each key of `outputs` is the 32 key of a reply the 30 scenario file pins, or a classifier's answer the README lists as added); `EveryNamedScenario_ComposesADeliverableAt32` (over the 24; a failure is a **block**, R909); `EdgeFlag_EndsFailed_AndComposesNothing` (R938); `TheGateProperties_HoldOnEveryScenarioRun` (R940).

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The three packages are hand-edit folders in `plan-19`'s layout, laid over the rewriter's output. 31's fixture folders are not edited. | R561, R579; the freeze |
| D2 | `example-nested-note`'s bounds are 16 and 16; not publishing at 32 is a block. Its classifier's question is written here. | R136; `plan-23` D6 |
| D3 | The agent's four choices stand and are told: `silent_reminder`, `wrap_up`, `house_style`, `self_read`. | R762, R776 |
| D4 | The agent writes each classifier's question, nine in all; each is a notice and a line of the pull request. | R763, R895; A10 |
| D5 | The rewriter's order is pinned as data and tested. | A18; `plan-02` D7 |
| D6 | `review` is optional, is never in a stored report, and is kept in `migration-reviews.json` in the reader's folder. | R766, R777 |
| D7 | A value of `changes` may be `null`. | R779 |
| D8 | New notices and sentences are drafts, each listed in the pull request and in `plan-41`'s list. | R339, R760 |
| D9 | Each fixture's one scenario is named by R909's rule over 30's captures and confirmed at 32 (R919, as R937 corrects it), in one table, `FixtureScenarios.Table`; `edge-flag` alone composes nothing (R938); each has a 32 copy under `tests/Fixtures/V32Scenarios/`, written by hand, that pins only what its 30 scenario file pins, with each key, marker and answer those replies need, every change listed (R918, R937). A named scenario of the other 24 that composes nothing at 32 is a block. `FixtureScenarios.RunAsync` is the one way a later plan runs a fixture on its scenario. | R909, R918, R919, R937, R938; R331 |
| D10 | The step order is pinned as pairs, each with its source; the step numbers as three lists. | the third read, findings 5 and 6; R786 |
| D11 | `counselling_offered` has a classifier and its question; the questions written are nine. | R895 |
| D12 | A reviews entry starts with `version: null`, which the reader fills. | the third read, finding 15 |
| D13 | `plan-25`'s two safety properties are run again over the 25 scenario runs; a failure is a block. | R940 |

## Owner actions (not tasks)

1. **After this plan's merge and a dev deploy** (dev's 32 records deleted and the raised fixtures published again, as after every slice): the owner starts an agent, with a fictional account, that first runs `scripts/migrate-workflow-package.cs --to 32 <the package's 31 folder> --review-out <its folder>/migration-reviews.json` once for each of the 13 public packages, which writes the 13 starting entries; then reads one run of each on dev and fills each entry, with the version dev's publish gave and the job id (R201, R771). Area 20's dev-run checklist is filled from that file (R864). This is R201's once-on-dev run, and the reading R60 puts before go or no-go. It is not a task of the build.
2. **The owner reads** the entries marked `ask the owner`, and the questions of D4, with those runs (R763).
3. **Not this area's, listed so they are not lost** (area 20): the content releases; the pin record before the switch (R161) and how a pin is set back (R768); R683's condition confirmed before R250's step is called done; telling each account's owner by email (R61).

## Review Focus

1. **A hand edit that tells a model to write nothing** → `NoInstruction_TellsTheModelToWriteNothing`, over the instructions of every 32 fixture and nothing else (Task 3).
2. **A package of the 22 that moves** → `TheTwentyTwo_AreAsPinned`, against hashes pinned in Task 3 (Tasks 3, 4).
3. **A stored report that gains a member** → `AReportWithNoReview_WritesNoReviewMember`; `TheTwentyTwo_AreAsPinned`, whose pinned hashes include each report's (Tasks 2, 3, 4).
4. **A notice of the rewriter left with no edit** → `NoFixture_HasAnOpenHandEdit` (Task 4).
5. **A step in the wrong place, or never built** → `TheOrderOfTheSteps_IsTheRewritersOwn`, `EveryNumberedStep_IsBuilt` (Task 4).
6. **A scenario run at 32 on 30's keys, with a marker that has no number, or without the marker the 30 engine used to place** → `EveryPinnedOutput_IsForAKeyItsRunAsksFor`, `NoPinnedMarker_IsWithoutItsNumber`, `EveryOfferedMacrosMarker_IsInItsPinnedReply` (Tasks 3, 4).
7. **A node skipped although a reader needed it, on a run `plan-25` could not make** → `TheGateProperties_HoldOnEveryScenarioRun` (R940; Tasks 3, 4).

---

### Task 1: The contracts, pushed and not pinned

**Files:**
- Submodule, pushed and not pinned: `external/consultologist-package-format` on `m40-build`: `v32/schemas/migration-report.schema.json` gains `review`, optional, with its eleven ids (R217's nine, `text_written_twice`, R850, and `macro_text_where_condition_false`, R897), R211's three words or `null`, and 31's three words for `outcome`; a new `v32/schemas/migration-reviews.schema.json`, in which an entry's `version` is a string or `null`; `v32/conformance/migration-vectors/` gains two reviews files, one for a package with a macro and one without.
- Create: `tests/Fixtures/V32HandEdits/_review_contracts/` (the pushed schemas, for Task 2's tests; deleted in Task 4).

- [ ] **Step 1:** Write the schema change, the new schema and the two vectors; run `scripts/check-v32.py` in the submodule; confirm every existing report vector still fits (31's schema has `additionalProperties: false` at its top, so the schema must gain the member; no vector needs it). Push. Do not move the pin.
- [ ] **Step 2:** Build and full suite: green, since nothing reads the new files. Commit.

### Task 2: The reading list, written and not called

**Files:**
- Create: `src/Consultologist.PackageFormat/Migration32/ReadingList.cs`
- Modify: `src/Consultologist.PackageFormat/Migration32/RewriterReport.cs` (a `Review` member, `null` by default and omitted when `null`; nothing sets it)
- Test: `tests/V32Renames/ReadingListTests.cs`

**Interfaces:**
- Produces: `ReadingList.For(IReadOnlyDictionary<string, byte[]> files) : JsonObject` (the entry above); `ReadingList.Ids` (R217's nine in its order, then `text_written_twice`, R850, then `macro_text_where_condition_false`, R897); `ReadingList.AddTo(JsonArray reviews, string package, JsonObject review)`, which writes the entry with `version: null` and refuses when the package already has an entry whose `version` is `null`.

- [ ] **Step 1:** Tests: one pair for each id, on an inline package that can show the line and one that cannot (`NumberedMarkers_AreNull_WhenANodePlacesAMacro`, `…NotInThisPackage_WhenNone`, and so on for the eleven); `AddTo_WritesVersionNull_AndRefusesASecondUnfilledEntry`; `AddTo_AfterTheReaderFilledTheVersion_AddsAnother`; `For_NeverWritesSeenOrWrong`; `TheEntry_FitsItsSchema` and `TheFile_FitsItsSchema` against `_review_contracts/`; `AReportWithNoReview_WritesNoReviewMember`. Run: fail.
- [ ] **Step 2:** Implement from the parsed headers; no publish, no run.
- [ ] **Step 3:** Run the class, then the full suite. Commit.

### Task 3: The three packages, written and not laid over

**Files:**
- Create: `tests/V32Renames/data/published-22.json`, `step-order.json`, `step-numbers.json` (Step 4).
- Create: `tests/Fixtures/V32Scenarios/` (25 files and `README.md`), `tests/V32Scaffold/FixtureScenarios.cs`, `tests/V32Scaffold/FixtureScenariosTests.cs` (Step 5).
- Create: `tests/Fixtures/V32HandEdits/_step62/example-nested-note/`, `…/example-macros/`, `…/example-macros-warnings/` (each `files/`, marks, `notices.json`, `README.md`). `Raised.From31` does not read a folder whose name begins `_`: `plan-19`'s `_contracts` and `plan-23`'s `_questions` (its D8, with a test) settle it.
- Test: `tests/V32Run/Step62Tests.cs`

- [ ] **Step 1:** List the rewriter's notices for the three packages at 32 and put the list in the commit message.
- [ ] **Step 2:** Tests, each laying a `_step62` folder over the rewriter's output itself: `ExampleNestedNote_PublishesWith16And16`, which asserts that the number in the folder's notice equals the count publish reports; `ExampleNestedNote_ItsClassifierHasAQuestion`; `ExampleMacros_Publishes`; `ExampleMacrosWarnings_Publishes_WithItsWarnings`; `NoInstruction_TellsTheModelToWriteNothing`, which reads each macro's `instruction` member only (a manifest's description may hold the phrase: `edge-missing-marker`'s does) and fails on the phrase or on an instruction whose only sentence begins "If" and holds no marker; `EveryNotice_NamesAFileInTheFolder`; `TheTwoMacroPackages_DifferOnlyWhereListed`, whose list is the facts table's seven paths as they stand at 32 and what the tables above add (`counselling_offered` is in both); `CounsellingOffered_HasAClassifierWithItsQuestion`, in both macro packages (R895). Run: fail.
- [ ] **Step 3:** Write the three folders by the tables above, in the stored form (`scripts/format-workflow-package.cs --write` on a scratch copy, then copied in). Every choice is a notice.
- [ ] **Step 4:** Write `tests/V32Renames/data/published-22.json`, `step-order.json` and `step-numbers.json` as *The proof over the fixtures* says, each before reading what it will be compared with, and the test `TheTwentyTwo_AreAsPinned`.
- [ ] **Step 5:** Write `FixtureScenarios` with its table and helper, the 25 scenario files and their `README.md` (*The fixtures' scenarios at 32*), and the tests of that section. `EveryNamedScenario_ComposesADeliverableAt32`, `EdgeFlag_EndsFailed_AndComposesNothing`, `EveryPinnedOutput_IsForAKeyItsRunAsksFor`, `EveryOfferedMacrosMarker_IsInItsPinnedReply` and `TheGateProperties_HoldOnEveryScenarioRun` run here over the 22 that publish; the three packages' files are written here and first run in Task 4, where the tests run over all 25.
- [ ] **Step 6:** Run the classes and the full suite: green, the 22 as pinned. Commit, with the notices, every question and every re-keyed pin listed for the pull request.

### Task 4: The switch

**Files:**
- Move: the three `_step62` folders to `tests/Fixtures/V32HandEdits/<package>/`; delete `_step62/` and `_review_contracts/`.
- Modify: `scripts/migrate-workflow-package.cs` (`--to 32 --review-out <file>` adds the package's starting entry through `ReadingList.AddTo`, and prints the lines a reader must look for). `WorkflowPackageMigration31To32.Migrate` is not changed: it sets no `Review`.
- Create: three snapshots through `scripts/snapshot-workflow-package-v32.cs`.
- Modify, tests: every test that holds the three as refused is turned to "all 25 publish"; `tests/V32Scaffold/Raised.cs`'s list of fixtures that publish.
- Modify, docs: `docs/customizable-workflow/engine-v32.md` (the reviews file and the script's option).
- Submodule: export conformance with `CONFORMANCE_EXPORT_V32` (the three packages join `compiled-documents` and `migration-vectors`), push, move the pin.

**Earlier plans' tests this task turns.** The builder finds each by search, since not every name is given: `APackageRefusedAt31_IsRefusedAt32_WithTheSameSentences` (`plan-23`; its set becomes empty and the test is deleted, with a line in the pull request); `EveryFixtureThatPublishes_PublishesWithItsGates` and `NoFixtureThatPublishes_NeedsAlwaysRun` (`plan-25`, Task 5), `EveryMigratedFixture_IsFormatted` (`plan-21`), `EveryHandEditFolder_IsValidAtTheCurrent32` (`plan-19`) and `SentBytesTests` (`plan-13`) each take three more packages; what `plan-26` D8, `plan-27` D5, `plan-29` D8 and `plan-30` rest on for the two macro packages.

**What moves:** nothing under `tests/Fixtures/V32Scenarios/` unless a pin's key was wrong, which is listed; three new snapshots; three new `resolve.json`, `lock.json` and diagram goldens; `sent-before.json` gains the three. **What must not:** any byte of the 22 fixtures' published files, snapshots or reports, held by `TheTwentyTwo_AreAsPinned`; `published-22.json` is not edited in this task. A moved one is a **block**.

- [ ] **Step 1:** Write the failing tests: `EveryFixture_RunsEveryStep_Publishes_AndRuns` over 25; `TheOrderOfTheSteps_IsTheRewritersOwn`; `EveryNumberedStep_IsBuilt`; `NoFixture_HasAnOpenHandEdit`; `ReviewOut_AddsOneEntry_AndRefusesASecond`; the scenario tests of Task 3 over all 25. `TheTwentyTwo_AreAsPinned` is already green and stays so.
- [ ] **Step 2:** Make the moves and edits; make the three snapshots and the goldens with `GOLDEN_UPDATE_V32=1`; read the diff against "what must not".
- [ ] **Step 3:** Full build and suite; `.github/scripts/run-e2e.sh`. Open the pull request into `m40-build` with: every notice of the three packages; R762's three choices and R776's one, as told; every question written (D4), nine if the rewriter leaves what 31 left; the steps `example-nested-note` counts at 32; the scenario table and every line of `V32Scenarios/README.md`; any pair of the step order that did not hold, and each step no pair places; what the proof does not show; Owner actions 1 and 2.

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
- What `example-nested-note` counts at 32 with 16 and 16. A count on paper under 32's rules gave 864 instances of 10,000 (`design-rulings.md`, "R136's values counted again", 2026-12-26); it was not a publish. **Block** if it does not publish (R136).
- What the rewriter leaves in each of the three packages after plans 23, 26 and 29. Task 3 lists it first.
- Whether the pairs of the facts table are every order the plans' builds rest on; `plan-25`'s and `plan-26`'s statements were read and not run.
- Whether V32's `OfflineRun` asks for a pinned reply by the same row keys 31's did, and what it does with a pin no node asks for; `EveryPinnedOutput_IsForAKeyItsRunAsksFor` is written against what the builder finds, and a run that silently ignores a dead pin is said in the pull request.
- How many of the 53 pins need a new key or are dropped at 32. Counted on 30's files by the fourth reader: 53 pins in 12 files, 26 of them keyed with a loop instance, 2 macro markers to number, 3 engine-placed markers to add in two files, and the classifier answers of two edge fixtures. Not counted: how many keys change at 32, since no 32 key exists yet. If the hand work is more than the 25 files can carry with each change listed, that is reported, not cut short.
- Whether a pinned reply in a scenario of `example-macros`, `example-macros-warnings` or `test/general` needs a marker or an answer added. Their chosen 30 scenario files (`default` for each) pin nothing, read by the reviser, so none should; `EveryOfferedMacrosMarker_IsInItsPinnedReply` shows it.
- Whether any named scenario but `edge-flag`'s composes no deliverable at 32 (a **block**, R909). `edge-missing-marker`'s other scenario leaves the marker out, and `edge-unruled-whitespace` has only `default`, so neither has a second choice. `edge-flag` has one scenario and is ruled (R938).
- ~~Whether `plan-25`'s two properties can be called on a `FixtureRun`.~~ Answered in the plans: `plan-25` (D15) writes them as `GateProperties.Violations(RunPlan plan, OfflineResult result)`, which takes exactly a `FixtureRun`'s `Plan` and `Result`. If the helper as built needs more, that is reported and `FixtureRun` gains the member.
- Whether `counselling_offered`'s classifier moves anything `plan-26`'s goldens pin for the two macro packages (they are among the three that do not publish before this plan, so none should).
- `open-decisions-proposals.md` (E92) at source: read through part 09's citation.

## Names this plan invents

`ReadingList`, `ReadingList.AddTo`, `--review-out`, `migration-reviews.json`, `migration-reviews.schema.json`, `_step62`, `_review_contracts`, `step-order.json` and its members `before`, `after`, `source`; `step-numbers.json` and its lists `steps`, `answeredBy`, `noStep`; `macros/counselling_offered.md`; `published-22.json`; `tests/Fixtures/V32Scenarios/` and its `README.md`; `FixtureScenarios`, `FixtureScenarios.Table`, `FixtureScenarios.ComposesNothing`, `FixtureScenarios.StartedAtUtc`, `FixtureScenarios.RunAsync`, `FixtureRun`; the reading-list id `macro_text_where_condition_false`; every test name, and the branch `m40-area-18`. None is checked against factoryctl or against what earlier plans' builds named.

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

## Revisions (2026-12-27, after the third independent read)

| Source | Change |
|---|---|
| Finding 4; R909 | The proof's test publishes (publish runs the snapshot) and then runs the named scenario, asserting it completes; the two runs are no longer compared. R909's one rule replaces R868 and R882, worked over 31's captures: `example-v12-constructs` takes `followup-chosen`. The table lives in `FixtureScenarios.Table`, and `FixtureScenarios.RunAsync` is the helper `plan-43` calls |
| Finding 4, and area 14's finding 2 | The scenario files are in 30's form and the code that reads them is left out of V32; each named scenario gets a 32 copy under `tests/Fixtures/V32Scenarios/`, re-keyed by hand, markers numbered, every change listed |
| Finding 5 | `step-numbers.json` is three lists, with the renames and step 3 in `steps`, shared classes in `answeredBy`, and rows with no step in `noStep` |
| Finding 6 | `step-order.json` is a list of pairs, each with its source; the facts row says the plans state no one full order |
| Finding 7; R895 | `counselling_offered` gets a classifier with 31's question; nine questions, four in each macro package |
| Finding 14; R897 | The example entry holds every id; the ids are eleven, with `macro_text_where_condition_false` |
| Finding 15 | A reviews entry starts with `version: null`; `AddTo` loses its version argument; Owner action 1 names the script run |
| Finding 17 | `house_style`'s classifier is in `nodes/house_style_applies.md` |
| Finding 18 | The two macro packages' expected differences gain `macros/header_line.md` and `nodes/summary.md` |
| Finding 21 | The Spec line gains R786, R848, R850, R864, R895, R897 and R909; the `_` folder line is settled by `plan-23` D8; R136's paper count is cited; the schema's `additionalProperties` is answered |
| The cross-plan pass after the third read | `plan-23`'s steps are 57 to 57f (R898); the step-number data holds 57e and 57f. `plan-26`'s steps stand after 57f (R920) |
| R918, R919, R920 | Ruled after the revision: the 25 scenario files for 32 are written by hand, every change listed (R918); the scenario is chosen on 31's captures and confirmed at 32, a block otherwise (R919); `plan-26`'s steps stand after 57f, and the order pair reads "51 after 57f" (R920) |

## Revisions (2026-12-28, after the fourth independent read)

| Source | Change |
|---|---|
| Finding 1; R938 | The captures are 30's, not 31's (R937 corrects R919's word). `edge-flag`'s one scenario fails at 31 and at 32; it is the one fixture whose scenario composes nothing, held by `FixtureScenarios.ComposesNothing` and `EdgeFlag_EndsFailed_AndComposesNothing`; the block stands for the other 24 |
| Findings 2, 4 and 5; R937 | A 32 scenario file pins only what the 30 scenario file pins (53 replies in 12 files, not the 208 of 31's requests), with each key, marker number, engine-placed marker and classifier answer those replies need, written by hand and listed; the two macro packages, which have no 31 request, take `inputs` and `profile` from the 30 file; `run` holds `date` only; the helper's clock is its own constant. Two tests added: `EveryOfferedMacrosMarker_IsInItsPinnedReply`, `NoScenarioFile_PinsAReplyItsThirtyFormDidNot` |
| Finding 11 | `V31.Harness.ByteEquivalence`, not `Equivalence` |
| Finding 12 | Three files, three macro markers; `composer-sources/awkward-texts`' double braces are text, and the marker test looks for the macro form only |
| Finding 13; the fourth read across the plans, findings 3 and 4 | 57e and 57f have rows in part 09; 34 and 57d are placed by `plan-10` and `plan-23`; 84 numbered rows; 59a and 59b have no row |
| The fourth read across the plans, finding 1; R960 | `step-order.json` takes its pairs from every plan from 01 to 39 that states an order; the tail stays last |
| R940 | `plan-25`'s two safety properties are run again over the 25 scenario runs: `TheGateProperties_HoldOnEveryScenarioRun`, Review Focus 7 |
| Citations | Other plans are cited by decision, task or section, not by line |
| Cross-plan pass after the fourth read (2026-12-28) | The one order that satisfies every stated pair is written out, with the six places and step 52 that no plan fixes marked not ruled; `plan-25`'s helper `GateProperties.Violations` is named and its two further duties taken (the scenarios' changed rows; the two gate tests over all 25, by their present names); the notices are read after step 51's re-key (R950) |
| R962 | `step-order.json` holds the one full order beside the pairs: the six places no plan fixes are filled by step number and marked so, step 52 is noted between 50 and 53 as the hand edit it is, and `TheStepList_IsTheOneOrder` holds the rewriter's list to it. The "not ruled" wording is gone; a by-number place that matters is a block |
