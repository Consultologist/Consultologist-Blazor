# specVersion 32 placements repeated, nested and numbered Implementation Plan (Milestone 40, area 14, second pull request; area id `14b`)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 14 in one plan. The owner ruled its twelve open points (R650 to R661), and R650 cut the area into three pull requests; this is the second. An independent reviewer, who did not write the draft, then read it against the sources, worked the numbering by hand on two fixtures and on the draft's example, and read the Web's code for a macro's row; its findings are applied, and the three points it left for the owner are ruled (R662 to R664). **A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27; its findings are applied and the owner ruled its points (R850, R851).** **A third independent reader read the plans as revised, on 2026-12-27; its findings for this plan are applied, each after its source was opened.** **It was read again in the fifth read (2027-01-02); that read's findings and R1012 are applied.** The section *Revisions* at the end lists what changed.

## Context

Area 14 opens slice 5 (#1609) and is three pull requests (R650). The first is `plan-27-placement-forms.md` (the named forms, `prompt.format`, the dialect's version 2.0.0). This is the second: #1457 and #1476 (`placements.md`). The third is `plan-29-marker-sentences.md`.

**Not this plan's:** `prompt.markers` and telling a model how to write a marker (`plan-29`); the record's other members and names, the rerun comparison (area 15); History's words beyond R662's two lines, and the Editor showing a placement's number (Milestone 41); a classifier for each placement of one macro (#1614, Milestone 43).

The build is run by factoryctl as area `14b` of build `m40`, on branch `m40-area-14b`, into `m40-build` (R1012: area 14's plan is `plan-27-placement-forms.md`; this is the second plan of the area, and `plan-29` is `14c`). The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a part and a macro may be placed any number of times and may nest; every marker a model sees is numbered; the record has one row, and the run diagram one box, for each placement of a macro; and History says nothing false about a placement that was not made.

**Architecture:** only `V32` code changes, apart from two lines in the Web (R662). Publish numbers every placement once, in one new class, and writes the numbers into `resolve.json`; the composer, the reply check, the record and the diagram read them from the entry and never count again. The reply is still never rendered: the engine scans it for the exact numbered marker and replaces that string. Everything is written behind one parameter, `numberedPlacements`, off until the switch task (R331, R332).

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/06-templates-and-macros.md` §§ 4 to 12; `08-record-and-patient-data.md` §§ 1.2, 6, 11 and 12.2 (its `placements` example as corrected 2026-12-26); `placements.md`, in full; `design-rulings.md`, R19, R20, R25, R153, R192, R282, R290, R291, R298, R331, R332, R561, R579, R633, R639, R650, R652, R654, R655, R659, R660, R662, R665, R667, R668, R877, R918, R937, R1012, R1049 (with R614); `model-trials.md`, Trial 1; `plan-27-placement-forms.md`, `plan-26-generated-classifier.md`, `plan-25-derived-gates.md`, `plan-21-formatter.md`, `plan-13-catalogues-and-using.md`.

## Counted and read for this plan

On the 25 fixtures **in 31's shape with 31's hand edits laid over**, by the planning scripts and again by the reviewer's own. Nothing of 32 exists.

| Fact | Basis |
|---|---|
| No fixture places one macro twice in a node, places a part twice, or nests a part in a part or a macro in a macro. 31 refuses each | counted twice; read, `V31/Templates/SourceTemplates.Parts.cs:66-84` (S05-040), `SourceTemplates.Macros.cs:193-203` (S05-048), `:83-104` (the guard, A07-001), `DialectSentences.cs:325` (A07-003) |
| So every fixture placement has number 1. The node with the most placements has 9 (`example-macros-warnings`, `nodes/summary.md`, one macro inside a snippet) | worked by hand by the reviewer |
| 39 macros. 28 marker occurrences in instructions: 25 inline and 3 block (`section_intro` and `section_close` in `composer-macros`, `problem_close` in `edge-unruled-whitespace`) | counted by the reviewer |
| 31's placements list is pre-order: the outer unit, then what it places | read, `SourceTemplates.Macros.cs:76-77` |
| 31 lists the snippets a macro's body places right after the macro's entry, before the instruction's units | read, `V31/ResolveCompiler.Entries.cs:449-456` |
| 31 writes one `macro-folder` entry for each pair of a folder and the unit that places from it | read, `ResolveCompiler.Entries.cs:434-439` |
| 31's composer and runner key a placement by its site alone: `Request.Placed.TryGetValue(site, …)`, and `placed[placement.Site]` | read, `V31/Templates/BodyComposer.Units.cs:130`; `V31/Run/PlanRunner.Placements.cs:31, 44` |
| The copied composer renders an outer macro's instruction before it adds the outer macro to `Offered`, so an inner macro is recorded first | read, `V31/Templates/BodyComposer.Units.cs:140, 167` |
| The reply is scanned once for two exact marker shapes; a segment that starts with a digit is refused by the scanner. Each fault is said once for each id | read, `V31/Templates/MacroReply.cs:23-91, 178-217`, `:61-65`, `:193` |
| A unit's rule is decided once for each site of a node instance, and only when the unit that places it is placed | read, `V31/Run/PlanRunner.Placements.cs:19-47` |
| A template places at most 1,000 units | read, `SourceTemplates.Snippets.cs:19, 110-113` (A07-011) |
| A pinned reply in a test is served exactly as written. One exception in the same file: a pinned text reply is given the marker of each macro that 30's engine placed, through `OfflineRequest.EnginePlaced`. Its only setter is `Harness/ByteEquivalence.cs`, which `plan-01` D1 leaves out of the copy, so at 32 nothing sets it | read, `V31/Harness/OfflineStubs.cs:13-19`; `OfflineRun.cs:34`; `ExpectedDifferences.cs:1979`; `plan-01-scaffold.md`, D1 |
| `edge-tests/edge-unruled-whitespace.json` pins three replies with un-numbered markers: `node.letter` (`{{ macro.follow_up.content }}`) and `node.problem_loop.problem_draft:1` and `:2` (`{{~ macro.problem_close.content }}`). `edge-missing-marker.json` pins a reply with no marker | read by the reviewer |
| Four more pinned un-numbered markers sit in three files under `ByteEquivalence/scenarios/`: `edge-missing-marker/reply-holds-macro.json`, `edge-unruled-whitespace/default.json` and `test/general/letrozole-placeholder-in-reply.json`. The two edge scenarios pin their replies under 30's keys (`letter`, `problem_draft:0`) and hold `macroChoices` | searched by the reviewer; read again 2026-12-27 |
| The engine draws one diagram box for each macro, keyed `<entry>#macro:<id>`; the Web finds the row by `id == "<row key>/macro:<id>"` | read, `V31/Diagram/DiagramModel.Uses.cs:54`; `src/Consultologist.Web/Services/Provenance/V31/RunDiagram31.cs:296` |
| History prints "substituted, not sent" whenever a unit's `sent` is `false`, and prints a macro row's site, not its id | read, `src/Consultologist.Web/Shared/History31/SubRows31.razor:86-89, 44` |
| Two more places in the Web read a macro row, and neither needs a change: `RunDiagram31.cs:250` takes the prefix of the id before its last `/macro:` to find the macro's own decision, which still works with `:<n>` appended, and two rows of one macro give it the same answer; `RunFacts31.razor:154` lists each macro row under its node's row. Beyond these, `RowKey31.Parse` calls a macro sub-row's id unparseable today, and the Api passes `macros` through by name | read, `src/Consultologist.Web/Services/Provenance/V31/RunDiagram31.cs:250`; `Shared/History31/RunFacts31.razor:154`; `RecordRoutes.cs:45` |
| A macro body's seven-day text is kept in the job's blob only | read, `V31/Templates/AgentTurn.cs:330-339` |
| `plan-25`'s row 5: a node read inside a placed unit is needed under the reader's whole gate; the placed thing's own `if` is not joined. Only `plan-26`'s row 17 reads the `if`s above a placement | read, `plan-25-derived-gates.md`, the readers table, row 5 |
| **Measured (Trial 1, the stand-in, fictional):** a numbered marker was copied exactly in 400 of 400 replies outside one scenario; a macro placed twice came back as 1 then 2; a lone number 2 stayed 2. No reply in 416 wrote a marker without its number. No retry was measured | `model-trials.md`, Trial 1 |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** `tests/V31FrozenTests.cs` holds it. The files under `tests/Fixtures/ByteEquivalence/` are 31's and are not edited: 31's own test reads its `edge-tests/` folder (`tests/V31Migration/EdgeCasePackagesTests.cs:45`). **The 32 copies of the edge tests are in `tests/Fixtures/V32EdgeTests/`, which `plan-17` creates;** this plan edits its file there.
- **Shared code is not changed,** except the two Web lines R662 names. Any other change in shared code is a **block**.
- **32 stays a preview.**
- **The reply is never rendered.** A numbered marker is found by an exact scan and replaced as a string.
- **A retry never quotes the reply, and no member of a fault carries anything a model wrote,** a number or an unknown id included (R20; `MacroReply.cs:68`). That is every member of the fault record, not its reason alone.
- **Nothing kept for life holds patient text.** A placement's row, `units` and a fault's reason hold only ids, numbers fixed at publish, hashes and package text.
- **A static table changes only in the switch task.**
- **The rewriter never rewrites an author's test** (R153). This plan has no rewriter step.
- **Every hand-written file is in the stored form,** and the hand-edit folders are edited by hand (R561, R579, R596).
- **A macro folder's site stays `macro-folder.<id>`** until area 15 (R195; `plan-27`, D6).
- **Fictional inputs only.** Tests call no live service and no model.
- **Every task ends green,** on its last commit, which is pushed. A task that cannot be brought green is a **block**.

## What is built

| Thing | Before | After | Ruling |
|---|---|---|---|
| A part in one node | placed exactly once | any number of times; a declared part that is not in the node's placements list is still refused | `placements.md` |
| A macro in one node | at most once | any number of times; one `if`, one classifier | `placements.md`; `gates.md`, ruling 15 |
| A part's text | places a macro and snippets | also another part of the same node | `placements.md` |
| A macro's instruction | places snippets | also another macro; never a part | `placements.md` |
| A snippet | under the guard, places no part and no macro | places whatever its host may place | `placements.md` |
| What stops endless nesting | the guard, and a cycle check for snippets and macros | one cycle check over parts, snippets and macros (S05-023, with the chain), and a cap of 15 (S05-013) | `placements.md` |
| The marker a model sees and writes | `macro.<id>.content` | `macro.<id>.<n>.content`, every placement, a macro placed once included | `placements.md`, "Numbers"; R192 |
| `resolve.json`, a `placements` entry | `{ site, within, if, plainConverts, form }` | also `number`; `within` is the whole chain of `{ site, number }`, outermost first, `[]` for the body | R282 |
| A macro's row | one for each macro, `…/macro:<id>` | one for each placement, `…/macro:<id>:<n>`, placed or not | `placements.md`, "The record"; R660 |
| `units`, on agent, `rendered` and deliverable rows | `{ site, hash, sent }` for each unit placed | one entry for every placement of a part or snippet, placed or not: `{ site, number, placed, hash, sent }` | R290, R291 |
| A macro body's seven-day text | one for each macro | one for each placement, keyed `<macro id>:<n>` | R659 |
| The run diagram | one box for each macro | one box for each placement, keyed `<entry>#macro:<id>:<n>` | finding 8 |
| History | "substituted, not sent" for any unit with `sent` `false`; a macro row shows its site | "not placed" for a unit with `placed` `false`; a macro row shows its placement's number | R662 |

"A declared part never placed" means: the part's site appears nowhere in the node's placements list, whether in the body or inside another part or a snippet.

### Numbers

`PlacementNumbers` gives every entry of a node's placements list its number. **A number counts one site's entries in one node, from 1, in the order of the list** (R192, R282). The list's order is one depth-first reading of the node's text:

1. The body's placements, in the order they are written.
2. On meeting a part, a snippet or a macro, its entry, and then at once what it places, before anything written after it:
   - for a part, what its text places;
   - for a snippet, what its body places;
   - for a macro, **first the snippets its body places, then what its instruction places** (31's order);
   - for a macro in a folder, the folder's `macro-folder` entry stands before the macro's, **once for each pair of the folder and one placement of the unit that places from it.** 31 keys this on the placing site (`V31/ResolveCompiler.Entries.cs:434-438`); at 32 the key is the placing unit's own entry in the list, so a part placed twice that places a folder macro gives two `macro-folder` entries, one under each placement of the part.
3. Last, after the whole of the body, what the node's marker sentence places (`plan-29`); nothing until then.

- **What is an entry of the list (R1049).** The placements of the node's body and of everything reached from it (points 1 and 2), and then the marker sentence's (point 3). **A snippet that a classifier's `question` places (`plan-23`) is no entry, and has no number, no `within` and no `units` entry,** whether or not the body places the same snippet. `PlacementList.Of` is given the body's units and never the question's. A question's snippet needs no entry because it has nothing to decide: every snippet a question may place has `"if": null` (R614), so each is placed.
- **Every kind of entry is numbered the same way,** a `macro-folder` entry and a body snippet included. A folder macro placed in the body and in a part gives two `macro-folder` entries of one site, numbered 1 and 2.
- **A unit reached twice is listed twice.** A part placed twice with a macro inside gives the macro numbers 1 and 2, and the snippets of that macro's body are listed once for each. The same holds for a folder's entry, as above.
- **A chain names the numbered ancestor, not only its site.** Each list entry carries the positions, in the same list, of the entries above it; the numbering reads the ancestors' numbers from those positions and never matches by site.
- **A number is fixed at publish** and is the same in every run, placed or not. The prompt of a run may show a gap; the rows never do.
- **A macro's number is at most 1,000** (A07-011 bounds the units one template places), so a marker's number has at most four digits and no new bound is added. No bound is stated for another site's number; it is never written in a marker.
- **How the composer finds the entry of the tag it is rendering.** 31 keys a placement by its site, which no longer names one placement. At 32 the key is the position in the list, found by this rule and no other:
  - The composer knows the entry of the unit whose text it is rendering: none for the body, the part's, snippet's or macro's own entry otherwise.
  - **The k-th placement tag of that text, in source order, is the k-th entry, in the list's order, whose `within` ends at that unit's entry (an empty `within` for the body) and whose site is not a `macro-folder`.** Placement tags stand outside any template `if` or `for` (R19), so source order is the same in every run.
  - A macro has two texts under one entry. **Its body's tags are counted first, then its instruction's,** as the list orders them (point 2). An entry does not say which of the two texts its tag stands in, so the index cannot tell them apart by itself: **the caller passes the number of placement tags in the macro's body** (`bodyTags`), which the composer counts once from the macro's stored body, the text it renders for an offered placement. The instruction's k-th tag is then the entry at count `bodyTags + k` under the macro's entry.
  - A folder macro's `macro-folder` entry is the nearest entry before it, in the list, with the same `within` and that folder's site.
  - `PlacementIndex` (Task 3) holds this rule; the composer, the runner's `placed` map and `units` all go through it, and none keeps a map by site.
- **A number is not an id** (an id starts with a letter), so `macro.<id>.<n>.content` cannot be read as a folder's macro.

The table below is part 06 § 9's example, and part 08 § 12's as corrected (part 08 names its part `short_visit`; the shape is the same): the body places the macro and then the part, and the part's text places the macro again.

| Placement | `site` | `number` | `within` |
|---|---|---|---|
| the macro, in the body | `macro.follow_up_advice` | 1 | `[]` |
| the part, in the body | `part.patient_copy` | 1 | `[]` |
| the macro, in that part's text | `macro.follow_up_advice` | 2 | `[ { "site": "part.patient_copy", "number": 1 } ]` |

### What a model is sent

- **Each placement of a macro renders the instruction on its own,** with that placement's number in the marker: `{{~ macro.follow_up_advice.2.content }}`. The macro's body is rendered for each offered placement, in that placement's scope, and escaped as today.
- **The order of the offered placements is the order of their markers in the text sent:** the position of the first character of each offered marker's literal in the composed prompt. It is not the placements list's order and not the order the composer records them in. For a macro inside a macro the two instruction shapes differ: where the outer instruction writes its own marker before `{{ macro.inner.instruction }}` the outer comes first, and where it writes it after, the inner does. The stub and an ordered node's check both use this order.
- The model is not told how to write a marker by the engine until `plan-29`; each migrated instruction still says so itself.

### The reply check

The scan reads exactly these shapes, and nothing else is a marker. `<n>` is `[1-9][0-9]{0,3}`: `0`, a leading zero and five digits are not numbers.

| Shape | Inline | Block |
|---|---|---|
| numbered | `{{ macro.<id>.<n>.content }}` | `{{~ macro.<id>.<n>.content }}` |
| with no number | `{{ macro.<id>.content }}` | `{{~ macro.<id>.content }}` |

`<id>` may hold a folder, as at 31. Each marker found is judged in this order, and the first row that fits decides it:

| # | Found in the reply | Fault | Reason kept | Sentence (drafts, R654, R655) |
|---|---|---|---|---|
| 1 | an id that is no macro of the package | S05-056 | `macro: unknown` | 31's, unchanged |
| 2 | a package macro's marker with no number | new | `macro <id>: no number` | "The reply has the marker for macro '<id>' without its number." |
| 3 | a package macro with a number this node gives it no placement for, a macro this node never places included | new | `macro <id>: unknown number` | "The reply has a marker for macro '<id>' with a number it was not given." |
| 4 | a placement of this node that was not offered | S05-055 | `macro <id>:<n>: not offered` | "The reply has a marker for placement <n> of macro '<id>', which wasn't offered." |

Then, for each offered placement:

| # | Found | Fault | Reason kept | Sentence |
|---|---|---|---|---|
| 5 | no marker of it | S05-053 | `macro <id>:<n>: missing` | "The reply has no marker for placement <n> of macro '<id>'." |
| 6 | its marker more than once | S05-054 | `…: repeated` | "The reply has the marker for placement <n> of macro '<id>' <k> times." |
| 7 | the wrong form; text after a block marker | S05-057, S05-058 | `…: altered` | 31's, with "placement <n> of" |

Then, on an ordered node with no fault above:

| # | Found | Fault | Reason kept | Sentence |
|---|---|---|---|---|
| 8 | markers not in the order sent | S05-059 | `…: out of order` | "The reply has the markers out of order: placement <n> of '<id>' before placement <m> of '<other>'." |

- **Rows 2 and 3 have ids of their own:** the next two free ids of the `S05` series, as `sentences.json` stands on `m40-build` when Task 1 runs, row 2 the lower. `ReplyFault.Id` holds them; the builder lists the two ids in the pull request.
- **Rows 1 to 3 are said once for each id,** as 31 says each fault once for each id. Their reasons and sentences never hold the number the reply wrote (R20).
- **Row 2 stands in place of row 5 for that macro:** when a macro's marker came without its number, its offered placements are not also reported missing. The retry then says one thing about that macro.
- **A package macro this node never places** moved from S05-055 at 31 to row 3, or to row 2 when written without a number.
- **The retry text keeps its last line,** "Write the reply again, with each marker exactly as given above."
- **A stub reply holds the numbered marker** of each offered placement it lacks, in the order above (A13).

### At run time

- **A unit's `if` is decided once for the node instance, at the first of its placements that can be reached, and not at all when none can** (31's behaviour, `PlanRunner.Placements.cs:27`; R298; R639). It has one decision, `<row key>/if:<site>`, as at 31. Each placement is placed when that decision holds and every `if` above that placement holds.
- **A stored plan from before this plan is refused, never read as "not placed" (R877).** A 32 package published on dev before the switch holds placements entries with no `number` and `within` as a string. A run that loads such an entry fails at its start with a sentence that says to publish the package again (a draft, D10); it does not treat the placement as not made. Publishing again is an owner action.
- **A macro row** keeps 31's members. Its `decisions` lists the whole chain: the macro's own, its folder's, and every part's, snippet's and outer macro's above this placement. `offered` and `placed` are this placement's. `classifier` is the same key on each of a macro's rows.
- **`units`** matches the list's part and snippet entries one for one. An entry not placed has `placed` `false`, `hash` `null`, `sent` `false`. A snippet in a macro's body keeps 31's `sent` `false` when placed.
- **`UnitRows` writes from the list, not from the units it is handed.** 31's writes one entry for each composed unit and nothing else (`V31/Templates/AgentTurn.cs`, `UnitRows(Composition)`). At 32 it is `AgentTurn.UnitRows(IReadOnlyList<NumberedPlacement> placements, IReadOnlyList<ComposedUnit> units) : JsonArray` (Task 5): it walks every part and snippet entry of `placements`, in the list's order, and writes the placed entry where a unit's `Position` names that entry and the not-placed entry where none does. So an entry that nothing composed, whatever the reason, still has its `units` entry. `plan-29` rests on this for the snippets of a sentence that was not sent.
- **Two placements of one macro in one node instance render the same body:** the data is the same, the `if`s are shared (R298), and a placement inside a template `for` is refused (R19). So the test that each marker is replaced by its own placement's body hands `NumberedReply` two hand-built bodies.

### Gates and the generated classifier

- **A node read inside a placed unit** is needed under the placing node's whole gate, whatever stands above the placement (`plan-25`, the readers table, row 5). Nesting adds nothing there.
- **A generated classifier** (`plan-26`) is still one for each macro and placing node, with two or more placements: every list entry of the macro carries R633's one rule, with one decision, and the classifier's need is the placing node's gate joined with the `or` over the placements (R639).
- **An element of `IfsAbove`** (`plan-26`'s `MacroPlacing` and `GeneratedClassifier`) is, for one placement, the `and` of every `if` above it, outermost first, read from `NumberedPlacement.Within`; for a macro inside a macro's instruction the outer macro's offer rule is one of them, so the inner classifier waits for the outer answer (P4). `null` stands for a placement with nothing above it. `MacroClassifiers.Placings` computes them.
- **`plan-26`'s test `AnInnerMacro_WaitsForTheOuterAnswer` and its example's macro inside a macro's instruction are built here** (R652), since 32 refuses that nesting until this plan's switch. `plan-26`'s `AMacroPlacedTwiceInOneNode_HasOne` can be made through a package only from here too, so **it is built here only, in Task 4 (R668)**, under the name `AMacroPlacedTwiceInOneNode_HasOneClassifier_AndOneDecision`; `plan-26` holds no test of that name.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | Publish numbers placements once, in `V32/Templates/PlacementNumbers.cs`, and `resolve.json` holds the numbers. | `placements.md`, "Numbers"; R282 |
| D2 | The numbering order is the list's pre-order as written above, body snippets and `macro-folder` entries included. | R192, R282; `ResolveCompiler.Entries.cs:434-456`; finding 5 |
| D3 | "In order" is the position of each offered marker in the text sent. | R254's words "in the order in which they are shown above"; finding 2 |
| D4 | A unit's `if` is decided at the first of its placements that can be reached. | `PlanRunner.Placements.cs:27`; R298; judged sound by the reviewer |
| D5 | The fault table's order, and that a marker with no number stands in place of "missing" for that macro. | R654; finding 4; the second half is the plan's own |
| D6 | The placement rows are built here and storage stays 13. | R660 |
| D7 | A macro body's seven-day text is kept once for each placement, keyed `<macro id>:<n>`. | R659 |
| D8 | The diagram has one box for each placement, keyed so the Web matches it with no change to its matching code. | finding 8 |
| D9 | The Web gains two one-line changes and nothing else. | R662, an exception to R25 |
| D10 | New sentences are drafts until slice 6's review, each listed in the pull request. | K44; R339; R655 |
| D11 | The composer, the runner and `units` find a placement's entry by its position in the list, through `PlacementIndex`, by the rule under *Numbers*. | third read, finding 5; `BodyComposer.Units.cs:130`; the plan's own |
| D12 | In `NumberedReplyResult`'s faults the member `Macro` is empty for row 1 (an id that is no macro of the package) and the package's own id for every other row. | R20; third read, finding 9 |
| D13 | The numbered composer is an overload that takes `NumberedComposeRequest`: the entry's numbered list and a `placed` map keyed by list position. It never reads the entry's own `placements`. Until Task 5 a test makes the list with `PlacementNumbers.Of`; from Task 5 the caller reads it from the entry. | fifth read, finding 28.1; `V31/Templates/Composition.cs` (`ComposeRequest`); `V31/Templates/BodyComposer.cs` (`Compose`); D11 |
| D14 | A question's snippets are no entries of the list. From Task 5 the question's composer takes `QuestionComposeRequest`, which holds no `Placed` map and no list, and places every snippet it meets. | R1049; R614; `plan-23`, Task 2's Interfaces |

## Owner actions (not tasks)

1. Approve the plan once it is on `main`: `sudo factoryctl add area m40 14b`, then `sudo factoryctl add plan m40 14b <this file's path>`. The id is `14b` (R1012); `add plan` on `14` would replace `plan-27`'s pin.
2. Nothing is needed from the other agent.
3. **After this plan's merge, publish again every 32 package on dev.** A package published before it has no numbers in its stored `resolve.json`, and its next job is refused at the start with a sentence that says so. **Dev is drained before the deploy** (as `plan-37` says for its own switch): the refusal is made when the plan is read for a run, so a 32 job in flight across the deploy would fail part-way with rows written, and not at its start.

## Review Focus

1. **A marker replaced at the wrong placement** → `NumberedReplyTests.EachMarker_IsReplacedByItsOwnPlacementsBody`, with two hand-built bodies (Task 3).
2. **A placement offered when an `if` above it was false** → `PlacementRunTests.ANestedPlacement_IsOfferedOnlyWhenEveryIfAboveHolds`, for a macro in a part, a part in a part, a macro in a macro, and a macro in a snippet with an `if` (Task 5).
3. **Something a model wrote kept for life** → `NumberedReplyTests.NoMemberOfAFault_HoldsANumberTheReplyWrote` and `NoMemberOfAFault_HoldsAnUnknownId`, each asserting over `Id`, `Macro`, `Sentence` and `Reason` of every fault (Task 3; D12).
4. **A tag rendered with another placement's number** → `NumberedComposeTests.EachRenderedMarker_HasTheNumberResolveJsonGivesItsEntry`, over the example package `placements` (Task 5, where `resolve.json` first holds a number), and `ASitePlacedTwiceInOneText_IsFoundByPosition` (Task 3, against the list the test makes; D11, D13).
5. **An ordered node failing on every run because two orders disagree** → `Ordered_IsTheOrderOfTheMarkersInTheTextSent`, with the outer marker before the inner instruction and after it (Tasks 3 and 5).
6. **A diagram box that silently shows "not run"** → `APlacedMacrosBox_ShowsOfferedAndPlaced` (Task 5).
7. **History saying text was substituted when it was never placed** → `AnUnplacedUnit_SaysNotPlaced` (Task 5).

---

### Task 1: The contracts, pushed and not pinned

**Files (`external/consultologist-package-format`, `external/consultologist-provenance`, on `m40-build`):** `scriban-dialect.md` (nesting, repeats, the numbered marker, the two shapes the scan reads); the `resolve` schema (`number`, `within` as a list); `sentences.json` (the fault table, its two new faults under the next two free ids of the `S05` series, which the builder lists; the start refusal of a stored plan with no `number`, D10; S05-040, S05-048 and A07-001 retired; A07-003 narrowed to a part; S05-023 with the kind `part`); `provenance-record.md` (the macro row's id, `units`, the diagram box's key); the hand-written schema instances; `package-format-v32.md`. Conformance folders are exported in Task 5.

- [ ] **Step 1:** Edit; check; push. Do not move the pin. Copy what Tasks 2 to 4 need into `tests/Fixtures/V32Placements/_contracts/`. Full suite unchanged. Commit and push.

### Task 2: Publish: nesting, repeats and numbers, behind a parameter

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/Templates/PlacementNumbers.cs`, `PlacementList.cs`; `tests/V32Templates/PlacementNumbersTests.cs`, `NestingTests.cs`
- Modify: `V32/Templates/SourceTemplates.Parts.cs`, `SourceTemplates.Macros.cs`, `SourceTemplates.Snippets.cs`, `SourceTemplates.PlacedRules.cs`, `SourceTemplates.cs`; behind `numberedPlacements`, `false` until Task 5.

**Interfaces:**
- Produces: `PlacementRef(string Site, int Number)`; `ListedPlacement(string Site, IReadOnlyList<int> Within, JsonNode? If, string? Form)`, one entry of the list before numbering, in the list's order, body snippets and `macro-folder` entries included, `Within` the positions in the same list of the entries above this one, outermost first; `NumberedPlacement(string Site, int Number, IReadOnlyList<PlacementRef> Within, JsonNode? If, string? Form)`; `PlacementNumbers.Of(IReadOnlyList<ListedPlacement> list) : IReadOnlyList<NumberedPlacement>`, in the same order; **`PlacementList.Of(IReadOnlyList<PlacedUnit> units, Func<string, bool> isFolderMacro) : IReadOnlyList<ListedPlacement>`,** the one producer of the list, from the units the copied `SourceTemplates.Units(declaration, function)` gives for a node. At 31 the list is put together in the compiler (`V31/ResolveCompiler.Entries.cs`, `Templated`): the `macro-folder` entry before a folder's macro and the snippets a macro's body places are added there. `PlacementList.Of` carries that logic out of `Templated`, with the folder keyed on the placing unit's own entry (the rule under *Numbers*), so Task 2's tests have the list from a package before the compiler is touched. **`If` is the unit's rule as written.** Rooting it for the entry's place and working out `plainConverts` stay the compiler's (`Placement(...)` in the same file), which from Task 5 reads this list and writes `number` and `within` beside them; neither is a member of the two records.

- [ ] **Step 1:** Tests: the example table above; `APartPlacedTwice_HasNumbers1And2`; `AMacroReachedThroughAPartPlacedTwice_HasTwoNumbers`; `ASnippetInAMacrosBody_IsListedAfterTheMacro_AndOnceForEachPlacement`; `AFolderMacroPlacedInTheBodyAndInAPart_HasTwoFolderEntries_Numbered1And2`; `AFolderMacroInAPartPlacedTwice_HasAFolderEntryUnderEachPlacementOfThePart`; `AChain_NamesItsAncestorsNumbers_WhenTheAncestorIsPlacedTwice` (the inner entry under the part's second placement has `within` `[ { part, 2 } ]`); `ASharedSnippet_GivesEachPlacingNodeItsOwnNumbers`; `NumbersCountOneSitesPlacements_NotTheNodes` (R192); `EveryFixturePlacement_HasNumber1`, over the fixtures as raised; `APartNeverPlaced_IsStillRefused`, and `APartPlacedOnlyInsideAnotherPart_IsPlaced`; `APartMayPlaceAPart_AMacroMayPlaceAMacro_ASnippetWhatItsHostMay`; `AMacrosInstruction_MayNotPlaceAPart`, `AMacrosBody_PlacesOnlySnippets`, `ARenderedNode_AndADeliverable_PlaceNoMacro`; `APartThatReachesItself_IsRefused_WithTheChain`, also through a snippet and through a macro; `NestingPast15_IsRefused`; `APlacementInsideATemplateIf_IsStillRefused` (R19); `ABareMacro_InAMacrosInstruction_AndABarePart_InAPartsText_AreRefused_WithTheNamedForm` (the two places this plan opens, which `plan-27`'s tests of the bare forms could not reach: 31 refused both for another reason, and that reason goes here); `TheNumbersAreTheSame_OnEveryPublish`.
- [ ] **Step 2:** Implement. If the copied checker's expansion drops a unit reached a second time, change it here and list the change. Full suite. Commit and push.

### Task 3: The composer, the reply check and the stub, written and not called

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/Templates/NumberedReply.cs`, `PlacementIndex.cs`; `tests/V32Templates/NumberedReplyTests.cs`, `NumberedComposeTests.cs`, `PlacementIndexTests.cs`
- Modify: `V32/Templates/BodyComposer.Units.cs`, `BodyComposer.cs`, `Composition.cs`, `Harness/OfflineStubs.cs`: new overloads only, and the new method `ReplyNumbered`. It takes no `enginePlaced`: nothing sets it at 32 (the fact row above), and a pinned reply is served exactly as written. `MacroReply.cs` and `MacroReplyResult` are not changed, and the callers keep the old path until Task 5.

**Interfaces:**
- Produces:
  - `OfferedPlacement(string MacroId, int Number, string Form, string Body, int SentAt)`, `SentAt` the position of the marker's literal in the composed prompt;
  - `NumberedReplyResult(string Text, IReadOnlyList<PlacementRef> Placed, IReadOnlyList<ReplyFault> Faults)`, its own record; a fault's `Macro` is as D12 says;
  - `enum PlacementText { Body, Instruction, Text }` (a macro's body, a macro's instruction, the one text of the node's body, a part or a snippet; the name is not `PlacedText`, which the copied `BodyComposer` already holds as a nested record, `BodyComposer.RunSpots.cs`); `PlacementIndex.Of(IReadOnlyList<NumberedPlacement> list) : PlacementIndex`; `PlacementIndex.Find(int? unit, PlacementText text, int ordinal, int bodyTags = 0) : int`, the list position of the `ordinal`-th tag (from 0) of that text of the unit at position `unit` (`null` for the body), by the rule under *Numbers*; `bodyTags` is read only for `Instruction` and is the count of placement tags in that macro's body; `PlacementIndex.Folder(int position) : int?`, the position of a folder macro's `macro-folder` entry;
  - `NumberedReply.Process(string reply, IReadOnlyList<OfferedPlacement> offered, IReadOnlyList<PlacementRef> nodePlacements, IReadOnlyCollection<string> packageMacros, bool ordered) : NumberedReplyResult`.
  - **The composer's overload (D13).** `NumberedComposeRequest(string EntryKey, string? Function, JsonObject Scope, IReadOnlyList<NumberedPlacement> Placements, IReadOnlyDictionary<int, bool> Placed, int StepLimit)`, in `Composition.cs` beside the copied `ComposeRequest(string EntryKey, string? Function, JsonObject Scope, IReadOnlyDictionary<string, bool> Placed, int StepLimit)`, which is not changed. `Placements` is the entry's whole list, numbered, in the list's order. `Placed` is keyed by a position in `Placements`, from 0; a position absent from it is not placed, as a site absent from 31's map is not.
  - `BodyComposer.Compose(RunPlan plan, NumberedComposeRequest request) : Composition`, beside the copied `Compose(RunPlan plan, ComposeRequest request)`, which is not changed. It finds each tag's entry through `PlacementIndex.Of(request.Placements)`. A placement's number, a macro's `Form` and a folder macro's folder entry it reads from `request.Placements`, and whether each is placed from `request.Placed` at that position. **It never reads the entry's own `placements` member,** by site or otherwise. The texts, `names`, `escapes`, `runSpots` and `renders` it reads from the `RunPlan`, as the copied overload does.
  - **What its `Composition` holds.** Two additions to the copied records, each with a default so that no existing construction changes: `Composition` gains the member `IReadOnlyList<OfferedPlacement> OfferedPlacements { get; init; } = []`, and `ComposedUnit` gains a last parameter `int? Position = null`. From the new overload, `OfferedPlacements` holds each offered placement in the order sent (ascending `SentAt`, D3); `Macros` holds one `OfferedMacro` for each, index for index with `OfferedPlacements`, its `Marker` the numbered `macro.<id>.<n>.content`; and each `ComposedUnit.Position` is the list position of its entry. From the copied overload `OfferedPlacements` is empty and `Position` is `null`. `SentAt` is an offset into `Composition.Text`; it orders the offered placements and is never recorded.
  - `OfflineStubs.WithMarkers(string reply, IReadOnlyList<OfferedPlacement> offered) : string`, beside the copied `WithMarkers(string reply, IReadOnlyList<OfferedMacro> offered)`: the numbered marker of each offered placement the reply lacks, in the order of the list it is given.
  - `OfflineStubs.ReplyNumbered(RunPlan plan, AgentCall call, PreparedPrompt prepared, bool given, JsonNode? pinned, string seed) : (JsonNode? Value, string Reply)`, beside the copied `Reply`, which is not changed and keeps its callers. It is the copied `Reply` less `enginePlaced`: a pinned reply is served exactly as written, and a generated text reply gets `WithMarkers` over `prepared.Composition.OfferedPlacements`. It has its own name because an overload of `Reply` that only dropped the optional `enginePlaced` would be chosen by every existing call that leaves it out. `Harness/OfflineHost.cs` calls it from Task 5.
  - **Where the numbers in this task's tests come from.** Before Task 5 the compiler writes 31's `placements` and the plan reader reads no `number` (`ResolveCompiler.Entries.cs` and `Run/RunPlan.cs` are Task 5's). So a compose test of this task publishes its package with `numberedPlacements` on, reads the `RunPlan` from what that gives, and makes `request.Placements` itself: `PlacementNumbers.Of(PlacementList.Of(units, isFolderMacro))` over the same package's units (Task 2). It writes `request.Placed` by hand. The numbers it expects in the composed text are that list's. From Task 5 the caller makes the request from the entry: each `NumberedPlacement` from a stored `placements` entry's `site`, `number`, `within`, `if` and `form`, and `Placed` from the runner's map. `EachRenderedMarker_HasTheNumberResolveJsonGivesItsEntry` is therefore Task 5's: it compares each marker in the composed text with `number` in `resolve.json`.
  - `plan-29` takes this request for its own entry point, `BodyComposer.ComposeSentence`, and finds the sentence's entries, last in `Placements`, through the same index. **`plan-29` adds two things to this plan's types,** by addition: an optional third argument to the list's producer, `PlacementList.Of(units, isFolderMacro, IReadOnlyList<string>? sentenceSites = null)` (Task 2's), and the value `Sentence` to `PlacementText`. Neither is built here.

- [ ] **Step 1:** Tests: *Review Focus* 1, 3, 4's second and 5; `PlacementIndexTests`: `TheKthTagOfTheBody_IsTheKthEntryWithAnEmptyWithin`, `AMacrosBodyTags_AreCountedBeforeItsInstructions` (a macro whose body places two snippets and whose instruction places one: `Find(m, Instruction, 0, bodyTags: 2)` is the third entry under the macro, and with `bodyTags` 0 it is the first), `AFolderEntry_IsSkippedInTheCount_AndFoundForItsMacro`, `TheSameSiteUnderAPartPlacedTwice_GivesTwoPositions`; `APinnedReply_IsServedAsWritten_AndGainsNoMarker`; one test for each of the eight rows of the fault table; `TheFirstRowThatFits_Decides`, for a marker that fits rows 2 and 3; `AMarkerWithNoNumber_StandsInPlaceOfMissing_ForThatMacro`; `RowsOneToThree_AreSaidOnceForEachId`; `ANearMiss_IsNotAMarker` (no spaces, another case, `0`, a leading zero, five digits); `ABlockMarker_LosesItsIndentation_AndKeepsItsLineEnding`, on `\r\n`; `AGapInTheNumbers_IsValid` (only number 2 offered); `TheSameMacro_OfferedAt1_AndNotAt2`, where a marker for 2 is row 4; `AnInnerMacro_WhoseOuterWasNotOffered_IsNotOffered`; `TheInstructionsMarker_RendersWithItsPlacementsNumber`; `ABody_IsRenderedForEachOfferedPlacement`; `TheNumberedComposer_ReadsTheRequestsList_AndNotTheEntrysPlacements` (the request's list gives a macro number 2 where the entry's stored `placements` has no number: the marker rendered is `.2.`); `OfferedPlacements_AreInTheOrderSent_AndMacrosMatchThemIndexForIndex`; `APlacedUnit_CarriesItsListPosition`, on a part placed twice; `TheCopiedCompose_IsUnchanged` (a 31-shaped request gives an empty `OfferedPlacements` and no `Position`); `TheStub_WritesTheNumberedMarkers_InTheOrderSent`, for both instruction shapes.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 4: Gates and the generated classifier over the new chains

**Files:** `V32/Gates/GateReaders.cs`, `GateNeeds.cs`, `GeneratedClassifiers.cs`; `V32/MacroClassifiers.cs` (`Placings`, each element of `IfsAbove` as defined above); `tests/V32Gates/PlacementChainTests.cs`

- [ ] **Step 1:** Tests: `AReadInAPartInsideAPart_IsNeededUnderThePlacingNodesWholeGate` (`plan-25`, row 5); `AnInnerMacro_WaitsForTheOuterAnswer` (moved from `plan-26`, R652); `AMacroPlacedTwiceInOneNode_HasOneClassifier_AndOneDecision`; `AClassifierForAMacroPlacedTwice_NeedsThePlacingNodesGate_AndTheOrOfTheTwoChains` (R639; E45); `AMacroPlacedOnlyThroughASnippetWithAnIf_IsNeededUnderThatIf`; `AnElementOfIfsAbove_IsTheAndOfOnePlacementsChain`.
- [ ] **Step 2:** Implement over `NumberedPlacement.Within`. Full suite. Commit and push.

### Task 5: The switch

**Files:**
- Engine: `ResolveCompiler.Entries.cs` (`placements`); `Run/RunPlan.cs`, `Run/PlanRunner.Placements.cs`, `Run/RecordRows.cs`; `Run/IRunHost.cs` (`AgentCall.Placed` and `RenderCall.Placed` become the map keyed by list position, `IReadOnlyDictionary<int, bool>?`, from which the turn makes a `NumberedComposeRequest`, D13); `V32/Templates/AgentTurn.cs` (`Macros`, `UnitRows` with the signature under *At run time*, `Produced`, the reply through `NumberedReply`, the seven-day text's key; `Prepare` makes the question's request, below), `V32/Templates/BodyComposer.cs` and `Composition.cs` (`ComposeQuestion`'s request, D14), `RenderTurn.cs`, the deliverable composer's `units`; `Harness/OfflineHost.cs`; `V32/Diagram/DiagramModel.Uses.cs` (one box for each placement, keyed `<entry>#macro:<id>:<n>`); `src/Consultologist.Api/V32/` wherever a turn is prepared or a row written (the builder lists each); `numberedPlacements` on; the pin.
- The browser suite's `Fixtures32.cs`, where a record it holds has a macro row (`plan-26`'s `ARecordWithAGeneratedClassifiersRow_Opens`): that row's id gains `:1`, and the record placed twice for `ARecordWithNumberedRows_Opens` is added there. How that fixture is built was not read; listed under *Not verified*.
- Web (R662), two lines and no more: `src/Consultologist.Web/Shared/History31/SubRows31.razor`: a unit whose `placed` is `false` prints "not placed" in place of "substituted, not sent"; a macro row prints its placement's number after its site. **The number is read from the row's `id`,** whose last segment is `macro:<id>:<n>` at 32: the digits after the last `:`. A row whose id ends `macro:<id>`, as every 31 record's does, a folder macro's `macro:<folder>.<id>` included, prints no number, so a 31 record's macro line is drawn exactly as today. A record with no `placed` member reads as before. Tests in `tests/Consultologist.Web.Tests/`.
- **The question's composer (D14, R1049).** `plan-23`'s `BodyComposer.ComposeQuestion(RunPlan plan, ComposeRequest request)` is called with the body's site-keyed request, which no caller can make once `AgentCall.Placed` is keyed by list position. This task replaces that signature with `BodyComposer.ComposeQuestion(RunPlan plan, QuestionComposeRequest request) : Composition`, and adds `QuestionComposeRequest(string EntryKey, string? Function, JsonObject Scope, int StepLimit)` to `Composition.cs`, beside `NumberedComposeRequest`: the same members less `Placements` and `Placed`. `AgentTurn.Prepare` makes it from the call's entry key, function and scope and its own step limit. Where the copied code reads `Request.Placed` for a site (`Composing.Place`), the question's composer reads nothing: it places every snippet a question's line names, and every snippet that one places, and goes through no `PlacementIndex`. A question places no part and no macro (`plan-23`), so `PlaceMacro` is never reached from it. Its `Composition` has an empty `OfferedPlacements`, and it is not handed to `UnitRows`, so a question's snippet writes no `units` entry. What a question renders is what `plan-23` built; only the request changes.
- Tests and data: `tests/V32Run/PlacementRunTests.cs`; `tests/V32Catalogue/sent-before.json`; goldens, snapshots, conformance; `tests/Fixtures/V32Placements/_contracts/` deleted.
- `tests/Fixtures/V32EdgeTests/edge-unruled-whitespace.json`, the 32 copy that `plan-17` creates and `plan-26` re-keys, **edited by hand:** its three pinned markers gain `.1`. `tests/Fixtures/V32EdgeTests/edge-missing-marker.json` is not touched. Nothing under `tests/Fixtures/ByteEquivalence/edge-tests/` is edited.
- An example package `tests/Fixtures/V32/placements/`: a macro placed in the body and in a part; a part placed twice; a part in a part; a macro in a macro's instruction, in both shapes; a snippet with an `if` that places a part and a macro; a macro in a folder placed in the body and in a part; an ordered node. `tests/Fixtures/V32/macro-classifier/` gains the macro inside a macro's instruction that `plan-26` left out (R652), and its macro row ids take their numbers.

**The conformance families that move:** `refusal-packages` (the cases of the retired S05-040, S05-048 and A07-001 become packages that publish, kept as pairs with a case that is still refused; new cases for a part that reaches itself and for nesting past 15); `dialect-goldens` (every expected prompt that holds a marker, now numbered); `compiled-documents` (`placements` on every entry that has one); a new family `placements` (a package for each row of *What is built*, and reply vectors for each of the eight faults); `schemas`.

**Earlier plans' tests this task turns:**
- `plan-26`: `TheTwoEdgeTests_PassWithTheirPinsReKeyed` (the hand edit above keeps it green); `TheMacroRowsClassifier_HoldsTheGeneratedRowsKey` and its fellow (the row's id).
- The copied 31 tests of S05-040, S05-048, A07-001 and A07-003 in `tests/V32Templates/`, each now a case that publishes; the copied `MacroReplyTests`; the copied diagram tests that key a macro's box; any copied test that pins a macro row's id or a `units` entry. The builder lists them.
- `plan-23`: any test that calls `ComposeQuestion` with a `ComposeRequest` directly is changed to make a `QuestionComposeRequest`; the builder lists them. `plan-23` names none: its question tests go through `AgentTurn.Prepare` or a whole run (`AClassifiersPrompt_IsBody_BlankLine_Question`, `TheRow_HoldsTheRenderedQuestion_AndEveryOtherRowNull`, `AQuestionsSnippet_IsPlaced_ThoughTheBodyPlacesNone_AndIsNoPlacementsEntry` and their fellows), and each passes unchanged. One that fails is a **block**.
- `plan-25`: the expected data files, where a placement rule's reader is named by its chain; expected unchanged, the builder confirms.
- `plan-13`: `SentBytesTests`. The `inputHash` of a node that offers a macro in the stubbed run is replaced, in at most the five placing nodes of the four packages. A moved output or deliverable hash is a **block**: the marker is replaced by the same body.
- `plan-19`'s folder test, if a hand-written file's `resolve.json` golden is pinned.
- Any V32 test that reads `tests/Fixtures/ByteEquivalence/scenarios/` directly: the builder confirms there is none **when this plan is built**. If one does, its four pinned un-numbered markers need 32 copies, edited by hand, and the builder lists them. **Later plans do run those files at 32** (`plan-39`'s proof over the fixtures, `plan-43`'s corpus); what they need is under *Not in this plan, and carried*.

- [ ] **Step 1:** Failing tests: *Review Focus* 2, 4's first, 5, 6 and 7; the three cases of a unit's `if` (a part placed twice, both under one decision; a macro whose first placement sits in a part that is not placed and whose second is in the body, decided at the second; a macro whose every placement sits in a part that is not placed, not decided, no classifier asked, each row "not offered"); `ThereIsOneMacroRow_ForEachPlacement_PlacedOrNot`; `ARowsDecisions_ListTheWholeChain`; `Units_MatchTheListsPartAndSnippetEntries_OneForOne`, on an agent row, a `rendered` row and a deliverable row (R291); `UnitRows_WritesANotPlacedEntry_ForAListEntryNoComposedUnitNames` (a list with a last snippet entry and units that name every position but that one: the entry is written with `placed` `false`, `hash` `null`, `sent` `false`); `ASnippetInAMacrosBody_IsNotSent`; `AQuestionsSnippets_AreNotInTheList_AndAreAlwaysPlaced` (R1049; a classifier whose body places snippet `a` and whose question places `a` and snippet `b`, through publish and an offline run: the entry's `placements` holds one entry, `snippet.a` with `number` 1, and none for `b`; the row's `units` has that one entry; the row's `question` holds the text of both; and `QuestionComposeRequest` has no member named `Placed`); `TheSevenDayText_IsKeptForEachPlacement` (R659); `AMacroPlacedTwice_ShowsItsTwoNumbers` (bUnit, R662); `A31RecordsMacroLine_IsDrawnAsToday`, for a macro and for a folder macro (bUnit; no number, the same markup as before the change); `AStoredPlanWithoutNumbers_IsRefusedAtItsStart_AndNotReadAsNotPlaced`; `ARecordWithNumberedRows_Opens` (render and browser), on a record whose macro is placed twice and has a classifier, so the run diagram's answer link (`RunDiagram31.cs:250`) and the run's list of rows (`RunFacts31.razor:154`) are drawn for two rows of one macro.
- [ ] **Step 2:** Move the pin; turn the parameter on; wire. Regenerate, and read the diff. **What moves:** `placements` on every entry that has one (`number`, `within` as a list); every macro row's id; every `units` list; every diagram box of a macro; the `inputHash`, the stub reply and the seven-day text's key of a node that offers a macro; **`tests/migration_snapshot.json` of each package whose node offers a macro in the snapshot's run, which is made again (R153) and holds that node's prompt hash and stub reply, and so that package's `sourceHash`, since `tests/` is source (`V31/SourceHash.cs:13-14`);** `resolveHash` and `lockHash` of every package whose entries hold a placement. **What must not move:** any other source file of a migrated fixture; the `sourceHash` of a package whose snapshot did not move; any output or deliverable hash. The builder lists each snapshot that moved. Anything else is a **block**. Export conformance, push, re-pin.
- [ ] **Step 3:** Documents: `package-format-v32/index.md`, `engine-v32.md`. Full suite; `.github/scripts/run-e2e.sh`. Open the pull request into `m40-build`, listing each prompt whose bytes changed, each snapshot and `sourceHash` that moved, each draft sentence, the two Web lines, and Owner action 3.

---

## Not in this plan, and carried

- **`plan-29`:** `prompt.markers`; the engine telling a model the order; what the marker sentence places, last in the numbering.
- **Every later plan that runs a 31 scenario file at 32** (`plan-39`, `plan-43`): after this plan a pinned reply that holds `{{ macro.<id>.content }}` without its number is row 2 of the fault table, so the node is invalid and composes nothing. The scenario files under `tests/Fixtures/ByteEquivalence/scenarios/` are 31's and are not edited. `plan-39` writes the 32 scenario files by hand, in `tests/Fixtures/V32Scenarios/` (R918, R937); each marker it pins is numbered, and a later plan runs a fixture through that plan's files. Three files hold such a marker today (the fact row above); two of them are scenarios those plans name, `edge-missing-marker/reply-holds-macro.json` and `edge-unruled-whitespace/default.json`. `edge-unruled-whitespace` has no other scenario, and `edge-missing-marker`'s other scenario leaves the marker out.
- **Area 15:** the record's other members and names at storage 13, the site `macro_folder.<id>` among them; the rerun comparison, which must compare macro rows by `<id>:<n>` and say so when a rerun crosses this change.
- **Slice 6:** the review of every sentence drafted here, and of the three 31 sentences this plan retires. **For that review:** a retry speaks of "placement <n> of macro '<id>'", a word the model never sees, since the prompt shows only `macro.<id>.<n>.content`; and no trial has measured a retry.
- **Milestone 41:** History's words beyond R662's two lines (R25); the Editor showing each placement's number.
- **Every later plan** edits the hand-edit folders by hand (R579).
- **Later:** #1614 (a classifier for each placement); a repeat of Trial 1 when an open-weight model is chosen (P29).

## Verification (end to end)

1. The build, the suite and the browser suite are green on each pushed head; `V31FrozenTests` passes with its hash unchanged.
2. `SentBytesTests` differs only on nodes that offer a macro, as listed.
3. `scripts/migrate-workflow-package.cs --to 32 --hand-edits` on `edge-missing-marker`, then `check-workflow-package-v32.cs`, exits 0; its `resolve.json` lists `macro.follow_up` with `number` 1 and `within` `[]`.
4. The example package `placements` publishes and runs offline; its record has two rows for the macro placed twice, and its diagram two boxes.

## Not verified while planning (the builder reports, and stops where noted)

- **Anything on 32's shape.** No V32 code, fixture or contract folder exists.
- **Which fixture nodes offer a macro in the stubbed run.** It decides how many `sent-before.json` entries move; the bound is the five placing nodes. `plan-26`'s computed stub flip was read, not recomputed.
- **Whether the copied compiler writes an entry the plan reader takes for a package that places one unit twice,** before Task 5 changes it. The reader was read and takes a repeated site (`V31/Run/RunPlan.cs`, `Placements`); the compiler's `Templated` was read and adds one entry for each unit it is given. If a Task 3 compose test cannot get its `RunPlan` by publishing, it reads one from a `resolve.json` written in the test, with 31's `placements`, and the builder says so. The request's list is made the same way either way (D13).
- **Whether a stub's output depends on its prompt.** Read as not (`OfflineStubs.cs`); if it does, outputs move and the builder lists them, not a block.
- **How the copied checker expands a unit placed twice** (`SourceTemplates.Macros.cs` checks a macro once for each frame). Task 2 says what to do.
- **Whether a folder item's body can place units,** and how those would be numbered. If it can, a **block**: the numbering order needs a line for it.
- **Whether any 32 package is published on dev** when this plan merges. If none is, Owner action 3 is empty.
- **Whether the snapshot of each macro-offering package holds a prompt hash.** Read by the second reader, not by the planner; if a snapshot does not move, its `sourceHash` does not either, and the builder says which.
- **How 32's offline run reads a scenario's `macroChoices` and 30-keyed `outputs`** (the two edge scenarios hold both). It is the later plans' question, with their 32 copies.
- **How the browser suite's `Fixtures32.cs` builds its records,** and so whether `ARecordWithNumberedRows_Opens`' browser half needs more than a new record there. A guess of the fourth read; the builder reports.
- **Whether a bUnit fixture for `SubRows31` exists to extend.**
- **Production packages** were not read.
- Not read in full: parts 02 to 05, 07 and 10 of the design; `plan-02`, `plan-17`, `plan-19`, `plan-21` and `plan-23`, read by search.

## Revisions (2026-12-26, after the owner's rulings and the independent review)

| Source | Change |
|---|---|
| R650 | The area is three plans; this is the second |
| R652 | `plan-26`'s nesting test and its example's member are built here |
| R654, R655 | A marker with no number is a fault of its own; the other sentences are the table's drafts |
| R659, R660 | The seven-day text's key; the rows built here at storage 13 |
| R662; finding 17 | Two one-line changes in the Web, with their tests |
| Finding 1 | The 32 copy of `edge-unruled-whitespace.json` is named and edited by hand; `scenarios/` is checked |
| Finding 2 | "In order" is the position of each offered marker in the text sent; both instruction shapes are tested |
| Finding 3 | `NumberedReply` has its own result record; `MacroReplyResult` is not changed before the switch |
| Finding 4 | One table of the two shapes the scan reads, one order of faults, `0` not a number, each new fault said once for each id |
| Finding 5 | The numbering order in full, with body snippets, `macro-folder` entries and the marker sentence; "placed" defined; the bound of 1,000 said of a macro's number only |
| Finding 6 | The gates section follows `plan-25`'s row 5; one test replaced; an element of `IfsAbove` defined; `MacroClassifiers.cs` in Task 4 |
| Finding 7 | The switch names each hand-written 32 package and each conformance family |
| Finding 8 | One diagram box for each placement, with a render test |
| Finding 12 | Part 08 § 12's example is corrected in the design; this plan's table agrees with it |
| Finding 13 | The test of *Review Focus* 1 hands the check two hand-built bodies |
| Finding 14 | The contracts folder is deleted at the switch; `macro-folder` is kept until area 15 |
| Finding 19 | The retry's wording is carried to slice 6's review |
| The unruled choices | A unit's `if` at the first reachable placement is kept (D4); the Web is changed by two lines (D9) |

**Ruled after the revision (2026-12-26):** a marker with no number gives only its own sentence, and the macro's placements are not also reported missing (R665); a marker for a macro this node never places is told as "a number it was not given", or "without its number" when it has none, which changes 31's "not offered" for that case (R667); `plan-26`'s test `AMacroPlacedTwiceInOneNode_HasOne` is built here only, in Task 4 (R668).

## Revisions (2026-12-27, after the second independent read)

| Source | Change |
|---|---|
| Finding 1 | The 32 copies of the edge tests are in `tests/Fixtures/V32EdgeTests/`, created by `plan-17`; this plan names the file it edits there |
| Finding 3 | A stored plan with no `number` is refused at a job's start, with a draft sentence; publishing again on dev is Owner action 3 |
| Finding 4 | "What moves" lists the regenerated snapshot and the `sourceHash` of each package whose node offers a macro |
| Finding 8 | One `macro-folder` entry for each placement of the placing unit; a list entry carries the positions of the entries above it, so a chain names its numbered ancestors; two tests |
| Finding 11 | The Web reads a placement's number from the row's id; a test that a 31 record's macro line is unchanged, a folder macro included |
| Finding 12 | The placed-twice test is built here only (R668), under this plan's name |
| R877 | Ruled: a job on a 32 package published on dev before this plan changed the stored form is refused at its start; "publish again" is the owner's action on dev (Owner action 3) |

## Revisions (2026-12-27, after the third independent read)

| Source | Change |
|---|---|
| Finding 2 | A later plan that runs a 31 scenario at 32 needs a 32 copy with numbered markers and `plan-26`'s keys; said under *carried* and beside the switch's check. Opened: the three scenario files. The reader's second half, that the two edge scenarios pin `node.follow_up_applies`, was not found: they pin 30's keys and `macroChoices`, and the plan says that instead |
| Finding 5 | The composer's key from a tag to its list entry is stated (D11), with `PlacementIndex`, its signatures and tests. Opened: `BodyComposer.Units.cs:130`; `PlanRunner.Placements.cs:31, 44` |
| Finding 8 | Row 5 of `plan-25` is cited by its row, not its line; `Offered.Add` is at line 167; the two more Web readers of a macro row are named and covered by a test; the stub's `enginePlaced` is not carried into the new overload |
| Finding 9 | No member of a fault holds what a model wrote (D12); the two tests of Review Focus 3 cover every member. Opened: `MacroReply.cs:60-69` |
| Spec | R665, R667, R668 and R877, which the body uses, are listed |

## Revisions (2026-12-28, after the fourth independent read)

| Source | Change |
|---|---|
| Finding 2 | `PlacementIndex.Find` takes `bodyTags`, the count of placement tags in a macro's body, passed by the composer; the rule under *Numbers* says so and the test pins it. The enum is `PlacementText`, since the copy's `BodyComposer` already holds a record `PlacedText`. Opened: `V31/Templates/BodyComposer.RunSpots.cs` (the nested record); `V31/ResolveCompiler.Entries.cs`, `Templated` |
| Finding 3 | `PlacementList.Of` is the one producer of the list, in `V32/Templates/PlacementList.cs`, created in Task 2; it carries the folder and body-snippet logic out of the compiler's `Templated`. `If` is as written; rooting and `plainConverts` stay the compiler's. Opened: the same function and `Placement(...)` |
| Finding 11 | The browser suite's `Fixtures32.cs` is in Task 5's files; how it builds a record is a *Not verified* line (a guess, not decided) |
| Finding 12 | Owner action 3 says dev is drained before the deploy, since the refusal is made when a plan is read for a run |
| Finding 13 | Part 08's example names its part `short_visit`; said beside the table |

## Revisions (2027-01-02, after the fifth read)

| Source | Change |
|---|---|
| R1012 | The area id is `14b`, with its branch and the owner's two commands. The "not checked against factoryctl" note is gone |
| Finding 28.1 | The composer's overload has its signature (D13): `NumberedComposeRequest`, `BodyComposer.Compose(RunPlan, NumberedComposeRequest)`, `Composition.OfferedPlacements`, `ComposedUnit.Position`, and where Task 3's tests get their numbers; four tests; `Run/IRunHost.cs` in Task 5's files; two *Not verified* lines. Opened: `V31/Templates/Composition.cs`; `BodyComposer.cs`, `Compose`; `BodyComposer.Units.cs`, `PlaceMacro`; `Run/IRunHost.cs`, `AgentCall` and `RenderCall`; `Run/RunPlan.cs`, `Placements`; `Harness/OfflineStubs.cs` |
| Finding 28.2 | A test in Task 2 that a bare form is refused in a macro's instruction and in a part's text |
| Finding 28.3 | Task 1's `sentences.json` list holds the start refusal (D10) and the two new reply faults, which take the next two free `S05` ids |
| Finding 28.4 | The carried paragraph says `plan-39` writes the 32 scenario files by hand (R918, R937) |
| After `plan-29`'s revision | `UnitRows` writes from the list, with its signature and a test in Task 5, so an entry no composed unit names is written not placed. Opened: `V31/Templates/AgentTurn.cs`, `UnitRows`; `plan-29`, D13 and its *Not verified* line. The Interfaces note `plan-29`'s third argument of `PlacementList.Of` and `PlacementText.Sentence`. The stub for a pinned reply is `OfflineStubs.ReplyNumbered`; its *Not verified* line is gone. Opened: `V31/Harness/OfflineStubs.cs`, `Reply` |
| R1049 | A question's snippets are no entries of the list and have no number (*Numbers*; D14). Task 5 gives `ComposeQuestion` the request `QuestionComposeRequest(EntryKey, Function, Scope, StepLimit)`, with no `Placed` map; `BodyComposer.cs` and `Composition.cs` are in its Files; `plan-23`'s tests pass unchanged; one test. Opened: `V31/Templates/BodyComposer.cs` (`Place`), `BodyComposer.Units.cs` (`PlaceMacro`), `Composition.cs`, `AgentTurn.cs` (`Prepare`); `plan-23`, Task 2's Interfaces and Task 6 |
| `report-04-08`, on a letter or Roman numeral read as a list | Checked, no change: this plan writes no text that it reads back under a Markdig pipeline. A marker is found by an exact scan and replaced as a string, and a macro body is escaped by the copied code as today |
