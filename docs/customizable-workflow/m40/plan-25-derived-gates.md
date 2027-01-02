# specVersion 32 the gate publish derives, `alwaysRun`, and why a node was skipped Implementation Plan (Milestone 40, area 13b: the second pull request of area 13)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 13 in one plan. The owner ruled its twelve open points (R627 to R638), and R627 cut the area into three pull requests; this is the second. An independent reviewer, who did not write the draft, then read it against the sources, wrote its own gate deriver from the draft's rule table and ran it over all 25 fixtures; its findings are applied, and the owner's rulings R639 to R646 are in place of the points it raised. The section *Revisions* at the end lists what changed. A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27; its findings are applied, and the owner ruled its points (R848, R849, R864, R876). A third independent reader read it the same day; its findings are applied, with the owner's ruling R903. A fourth independent reader read it on 2026-12-28, wrote a deriver of its own from the rule table and ran it over the fixtures; its findings are applied, with the owner's rulings R940 and R954. A fifth reader read it on 2027-01-02 and judged it ready; its two notes and the other readers' points that name this plan are applied, with R1012.

## Context

Area 13 is slice 4 (#1608), in three pull requests (R627): `plan-24-flow-node-if.md` (every flow node's own `if`, the unwrap), **this plan** (#1547), and `plan-26-generated-classifier.md` (#1534). This plan is built on plan 24.

| Holds | Issue | Rewriter steps |
|---|---|---|
| The gate publish derives for every node; `alwaysRun`; why a node was skipped | #1547 | 38 (the `alwaysRun` half), 56, 58, 58a, 59 |

**Not this plan's:** a generated classifier as a node and as a reader (plan 26, which extends the rule table here by one row); History's words for `not_needed` and `alwaysRun` (Milestone 41, R25); the Editor's preview of a gate (#1558, Milestone 41); body `if`s moved into headers (#1428).

The build is run by factoryctl as area `13b` of build `m40`, on branch `m40-area-13b`, into `m40-build` (R1012: the second plan of an area takes the area's id with a `b`; `plan-24` is area `13` and `plan-26` is `13c`). The issue is titled `M40 build, area 13b: the derived gate, alwaysRun, and why a node was skipped`. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a node runs only when its own `if` holds and something that reads it needs its result. Publish works that out once for each node and writes it in `resolve.json`; the record says why a node did not run.

**Architecture:** only `V32` code changes, and no shared file. One class in the format library, `GateDeriver`, works a gate out from the parsed package, its scope tree and a public read model, `GateGraph` (R849), made from the vertices of the copied derived graph, **which hold every read: content, conditions, and the reads of placement rules** (`Vertex.Placed`). The vertices and the graph are `internal` in the copy and stay so. The graph's edges alone are not enough (the note under R53). It walks backwards from the deliverables and the checks, readers before what they read. Its result is written to each entry's `gate` (R233, R281) and in no author's file. The runner decides a node's own `if` first (R640), then each reader's `needs`, and waits for whatever those rules read. The pieces are written and tested behind one parameter, `gates`, which the switch task turns on with the pin and the goldens (R331, R332).

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/05-loops-functions-gates.md` §§ 1, 2.4, 2.5, 4, 6, 7 and 8, read in full; `01-files-and-members.md` § 6.3; `03-rule-language.md` §§ 5.1, 7 and 12; `08-record-and-patient-data.md` §§ 5.4 and 5.5; `09-migration-and-switch.md` §§ 4.6 to 4.8, 5 and 9.3; `gates.md`, read in full, with the body of #1547 in its appendix; `design-rulings.md`, R15 to R18, R25, R47, R53 and its note, R63, R69, R102, R115, R117, R118, R144, R153, R168, R175, R202, R208, R233, R242, R256, R281, R331, R332, R579, R627 to R649, R848, R849, R876, R903; `plan-20-list-operations.md` (D2, D3, D12: `some`, frames, `requires`); `plan-21-formatter.md` (D10: where the comparison runs); `plan-24-flow-node-if.md`. Also `design-rulings.md`, R877, R918, R925, R930, R940 and R954. Also `design-rulings.md`, R968, R969. Also R1012.

## Counted and derived for this plan

Counted by the planner (`/home/factory/Projects/M40/scratch-area13/count.py`) and derived by the reviewer's own deriver (`/home/factory/Projects/M40/scratch-area13-review/derive2.py`, output `out_dedupe.txt`), over the 25 fixtures **in 31's shape**, 31's hand edits laid over, step 54's unwrap applied, reads found by text search. `plan-02`'s `<loop>_text` nodes and the hand-written files of `plan-19` and `plan-23` are not in these numbers; the builder recounts on `Raised.From31`'s output and reports a difference, which is not a block unless a node loses a value.

| Fact | Basis |
|---|---|
| 58 nodes carry an `if` of their own after the unwrap: 52 leaves and the 6 an unwrap wrote | counted twice |
| Of the 58: 41 are a `…_stripped` node's guard, `node.X.state === "completed"`, and 6 were written by an unwrap; step 56 never removes these 47. 9 are a loop-body agent leaf that carries its deliverable's condition. 1 is `cover_note` in `edge-gated-leaf`; 1 is `letrozole_prescription_text_applies` in `test/general` | derived |
| **Step 56 removes 9 and leaves 49**, with the normal form of R643. The nine: `problem_draft` in `edge-answer-outside-set`; `decline_letter`, `information_request` and `plan_section` in `example-classifier-scope`; `consult_note_section` and `progress_note_section` in `example-conditional-documents`; `index_note`, `long_stay_section` and `senior_review_section` in `example-structured-intake` | derived |
| 39 nodes have a derived half that is not `null` | derived |
| **No node runs less often than today in a way that loses a value, and no set of calls changes.** This is derived from the gates, not run: no 32 code exists, and no fixture scenario can be run at 32 before `plan-39` (R918). One leaf, `summary` in `edge-flag`, is gated `some(input.problems.value, true)` and is skipped only when its sole reader has no item; the fixture's one scenario has two problems, so `summary` runs there | derived; the scenario read by the fourth reader |
| **Nine loops are skipped whole on a run where they ran at 31,** so rows change though no call does. Each has `"if": null` and one outside reader, a deliverable with an `if`; by row 1 its derived half is that `if`. At 31 the loop's row said `completed` and each item's leaf was skipped by its own `if`; at 32 the loop's row and its `<loop>_text` row say `skipped`, `not_needed`, and no item row opens (`plan-24`). The nine: `problem_loop` in `edge-answer-outside-set`; `letter_decline_letter`, `letter_information_request` and `plan_sections` in `example-classifier-scope`; `sections_consult_note_section` and `sections_progress_note_section` in `example-conditional-documents`; `prior_notes_index_note`, `sections_long_stay_section` and `sections_senior_review_section` in `example-structured-intake`. They are the loops that hold the nine leaves of the next row | read by the third reader, counted again by the planner over `migrated/` (each loop's `index.json` and its one reader's `if`), and confirmed by the fourth reader's deriver: each has a body of two nodes and gets a `<loop>_text` node by step 29a's rule |
| The largest `gate.rule` is `index_note_stripped`'s in `example-structured-intake`: **11 expression nodes** by part 03 § 12's definition (operations, `var`s and literals) and **7 JSON levels**. Far under both bounds. An earlier figure here, "about 32 nodes and 11 levels", is not reproduced and is withdrawn | derived by the fourth reader's deriver (`/home/factory/Projects/M40/scratch-fourth-read/area13/gates4.py`; its printed count of 14 takes in the JSON arrays too) |
| **How many nodes need R630 depends on which need is worked first, and the gates are the same either way.** Counted under this plan's own rule (a reader that reads N in its `if` and its body gives row 4's need, the weaker): **3** nodes have a conjunct replaced, `triage` in `edge-gated-leaf` and in `edge-answer-outside-set`, and `scope` in `example-classifier-scope`. If row 3 were worked first for every guard, as the worked example below writes it for `problem_draft`, the count would be 44 (the 41 guarded nodes and those 3); that figure is by reasoning and was not run. An earlier figure here, 12, comes from neither rule and is withdrawn | derived by the fourth reader's deriver |
| 14 gates read another node's output. **For a call, one wait is new:** `cover_note` in `edge-gated-leaf` waits for `urgent_plan`. Of the other 13, 5 read that node themselves at 31, and 8 reach it only through a chain; four of the 8 are loops (`problem_loop`, `letter_decline_letter`, `letter_information_request`, `plan_sections`) whose own row opened at 31 without waiting for the classifier, since only their body leaf waited. At 32 such a loop's row opens after `triage` or `scope` settles. No call is delayed by that | derived; the split by the fourth reader's deriver |
| Four nodes are read only through a placement rule (a macro's or a snippet's `if`) **in the 22 fixtures that publish**: `follow_up_applies` in `edge-missing-marker` and in `edge-unruled-whitespace`, `letrozole_prescription_text_applies` in `test/general`, and one node two snippets' `if` read. Over all 25 it is ten: three more in each of `example-macros` and `example-macros-warnings` (counted by the fourth reader) | read, the note under R53; `V31/SourceDerived.Graph.cs:55-62` |
| No fixture reads `.nodes.` of a loop's items or `.history`. **Two read `pass.previous`:** `composer-sources` and `example-nested-note`, each in `nodes/refine/draft_summary.md`, which reads `pass.previous.node.judge.value.feedback` inside a part's text; `example-nested-note`'s file also reads `pass.previous.node.draft_summary.content`, the node's own earlier pass. So row 14 together with row 5 is met on fixtures. **In both, `draft_summary` reads `judge` of the earlier pass and `judge` reads `draft_summary` of this pass**, a pair of readers the graph's order does not rank (R954 rules it, below) | searched again by the second reader, and by the planner (`grep` over `migrated/` and `hand-edits/`); the pair found by the fourth reader's deriver, which stopped on it |
| No fixture defines a function or has a `call` | counted |
| At 31 a `case` whose subject matches no branch, with no `else`, **fails the node** (A06-007, "which no branch lists, and it has no else"); a matched branch that is empty settles `skipped` | read, `V31/Run/PlanRunner.Flow.cs:385-398` |
| **The copy tells a read of an earlier pass no key.** For `pass.previous.node.<id>` and `pass.history` the copy's `GraphRead` has `Key` `null` and names the node in `Id` only; the read is kept in `Vertex.Other`, and is "no edge of the order or a circle" | read, `V31/SourceDerived.Graph.cs:5-13, 425, 548-554` |
| The copied graph's read model is not public: `SourceDerived` is a `public static partial class`; a vertex is `internal sealed class Vertex`, with `Content`, `Conditions`, `Other`, `Contains` and `Placed`; the graph is `internal sealed class DerivedGraph`, built by `DerivedGraph.Build(SourcePackage, Resolution, ITemplateReads?, PackageTemplates?)` | read, `V31/SourceDerived.cs:68`; `V31/SourceDerived.Graph.cs:19, 28, 62, 80, 174` |
| A `Resolution` comes from `SourceResolve.Check(package, types)` and needs the type step's `PackageTypes`; the template reads of a package that refuses something come from `SourceTemplates.Readable(package, types, resolution, registry)`, which is `internal` and leaves a refused file's body **not known** | read, `V31/SourceResolve.cs:55`; `V31/SourceCheck.cs:49-100`; `V31/Templates/SourceTemplates.cs:128-144` |
| At 31 a leaf's `if` is decided in `GateAsync`; a false or `null` result settles the row `skipped` with the printed rule as its reason | read, `V31/Run/PlanRunner.cs:384-402` |
| A decision keeps the printed rule and the hashes of what it read, and no value | read, `V31/Run/PlanRunner.cs:480-495` |
| The 30-to-31 migration replaced state reads with decisions so that no gate waits; that code works on a 30 manifest and was not copied | read, `V31/Migration/Migrate.Gates.cs:44-51`; `plan-01-scaffold.md`, D1 |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** `tests/V31FrozenTests.cs` holds it.
- **Shared code is not changed by this plan.** A change the builder finds it needs there is a **block**.
- **32 stays a preview**, admitted only through `WorkflowPackages__PreviewSpecVersions`.
- **A derived gate may make a node run more often than its readers need. It never makes one run less.** Every coarsening in this plan weakens a need; none strengthens one. A row that ran while a node it reads was `not_needed` is the fault this plan exists to prevent, and *Review Focus* 1 tests it as a property.
- **A gate is never written in an author's file, and never by the rewriter as `alwaysRun`** (#1547, § 2; `gates.md`, ruling 10). The agent making a hand edit may write `alwaysRun` with its reason, recorded in the notice (R16, R53).
- **A derived gate never makes a node one that may not run.** Only a node's own `if` does (`gates.md`, ruling 6).
- **Publish refuses a gate over a bound and never shortens one** (`gates.md`, ruling 8; R644). Flattening and merging equal operands (R643) is not shortening: it changes no meaning.
- **Nothing kept for a skipped node holds patient text:** a decision keeps a printed rule and hashes; `notNeededBy` holds keys.
- **Every hand-written file is in the stored form** (`plan-21`; R596), and the hand-edit folders of `plan-19` and `plan-23` are edited by hand (R579).
- **Fictional inputs only.** Tests call no live service and no model. Commits are signed by the build user's key; nothing is merged, tagged, released or deployed by the session.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.

## What is built

| Thing | Before | After | Ruling |
|---|---|---|---|
| A node whose readers do not need it | runs | does not run; its row says `not_needed` and who did not need it | #1547; `gates.md`, rulings 6 and 11 |
| `resolve.json`, each node entry | `if` | `if`, and `gate { rule, readers }`, always written | R233, R281 |
| A skipped row | the printed reason | also `skipReason` (`own_if`, `not_needed`, `nothing_to_run`) and `notNeededBy`; both `null` on a row that ran | R175 |
| A node that nothing reads | runs | refused at publish unless it carries `alwaysRun` with its reason | R53, R117 |
| `alwaysRun` | none | `null` or `{ "reason" }` on every node but a check and a check loop | `gates.md`, ruling 10; R47, R53, R63 |

## The rule

### Readers

For a node N, **a reader is every entry that reads N**: a node, a check, a check loop or a deliverable. A read is found in the scope tree and in `GateGraph`'s entries, in any of these places:

- the entry's body, its rule, its `with`, its loop source, its `returns`;
- its own `if`, its `condition`, its `case` subject;
- **the `if` of a part, a snippet, a macro or a macro folder that the entry places** (`Vertex.Placed`);
- **the body of a part, a snippet, a macro or a renderer that the entry places.**

A gate's own reads (`needs` edges, below) are **not** reads: a node read only by another node's gate is read by nothing.

### What reader R needs of N

A need is a rule or `null`. `null` means "always". "R's whole gate" is R's own `if` and R's derived half joined by `and`. A flow node's own `if` (plan 24) counts as an own `if`.

| # | R, and how it reads N | `needs` |
|---|---|---|
| 1 | a deliverable, a check or a check loop, in its body or its rule | its own `if`; `null` when that is `null` |
| 2 | the same, in its own `if` | `null`: a read by a condition is a use |
| 3 | a node, in its body, its rule, its `with` or its loop source | R's whole gate |
| 4 | a node, in its own `if`, its `condition` or its `case` subject | R's derived half alone. The condition N feeds cannot gate N; the conditions above R can. For a `condition` or a `case` subject the flow node's own `if` could gate too and is left out; this is chosen, and coarser |
| 5 | an entry, in the `if` of a part, snippet, macro or macro folder it places, or in the body of one it places | R's whole gate. The placed thing's own `if` is not joined: a node read only inside a part whose `if` is false still runs when R does. This is chosen, and coarser |
| 6 | a flow node that returns N from a body | the flow node's whole gate, joined by `and` with that body's branch decision (row 7) where the body is a branch |
| 7 | a node inside a branch of an `if` or `case`, N outside that flow node | row 3 or 4 as fits, joined by `and` with the branch's decision: the `condition`; its negation for `else`; `in` over the branch's `values`; for a `case`'s `else`, the negation of `in` over every listed value |
| 8 | a node inside a `for` over data, N outside the loop | *Lifting through a loop*, below |
| 9 | a node inside a `for` over a snippet folder, N outside the loop | one condition for each item of the folder, joined by `or`, with `item.id`, `item.title` and each field of `item.value` written in as that item's constants (R115, R202, R208). `null` when the reader has no condition that reads the item (R242). `false` when the folder is empty: N is never needed by that reader. A conjunct that reads no `item` of the folder loop is written once, outside the `or`, as the data lift keeps it outside the `some`; the meaning is the same either way and this fixes the form `gate.readers` holds |
| 10 | a node inside a `for` over another loop's `.items`, N outside | the coarse gate (R631) |
| 11 | a node inside nested loops | a `some` inside a `some` where the inner list is a field of the outer item; else the coarse gate over the outer list (R69) |
| 12 | a node inside a `while`, in its body or its check, N outside | the `while`'s whole gate (P5) |
| 13 | a check inside a check loop | the check loop's `if` (R102) |
| 14 | any entry, through a loop's `.items[].nodes.<id>`, its `.history`, or `pass.previous.node.<id>`, where N is the body node reached | R's whole gate, lifted to the loop: N is needed for every item and every pass whenever R's gate holds. Nothing is refused (R641). **Where R reaches N only through a read of an earlier pass** (`pass.previous…`, `pass.history`), the need is R's own `if` alone, lifted the same way (R954, below) |
| 15 | a `call` node, of a node its `with` names | row 3 |
| 16 | inside a function: an inner node read by an inner node | this table, with the function's body as the whole package; `returns` is a reader whose need is `null` (the returned node is needed whenever the call runs). One function called twice has the same inner gates (part 05 § 6; R256) |

- **A reader with `alwaysRun`, or one for which no gate could be derived, has a derived half of `null`** when a need is computed from it. So it needs what it reads whenever its own `if` holds.
- **A reader that reads N in both its `if` and its body** gives one need, the weaker (row 4's).
- **Reads of an earlier pass (R954).** Three rules, each of which can only make a node run more:
  - **A node is never its own reader.** `example-nested-note`'s `draft_summary` reads its own earlier pass; that read lists no reader and gives no need.
  - **A reader that reaches N only through a read of an earlier pass gives its own `if` as the need,** and not its whole gate. Its derived half is left out, because it may not be fixed yet: in the two fixtures `draft_summary` reads `judge` of the earlier pass while `judge` reads `draft_summary` of this pass, and each one's whole gate would need the other's. A reader that also reaches N by a read of this pass gives that read's own row.
  - **Those reads stay out of the order and out of the circle check,** as the copy's graph leaves them out (the facts table), **and they count in R630's "depends"**: a conjunct that reads a node which reads N from an earlier pass is replaced by "always".
  - **`GateGraph` fills `Key` for such a read** from the vertex the copy names in `Id`, so the deriver can find N; `Earlier` stays `true` on it (Task 2).
- **The coarse gate** for a reader inside loop L is `some(L's list, true)`: N is needed whenever the list has an item.
- **A need carried inwards across a `for`** (rows 6, 12 and 14, and any row where N sits inside a loop that the need was written outside of). The need was written in the reader's frame; N evaluates it in its own, which is deeper. For each `for` crossed going in, every read in the need that reaches an `item` of the frame it was written in, or of a frame outside that, **gains one `parent`** (part 05 § 2.4: `item.parent` is the enclosing loop's item). An author's own list operation inside the need keeps its own `item`; the count is by depth, as in the lift. A `while` adds no `item` frame and adds no `parent`. Without this a gate written on an outer item would read the inner loop's item in N's frame, and N could be skipped while its loop runs. No fixture has the shape (no gate that reads an outer `item` goes into an inner loop; listed by the third reader).

### A term that would make N wait on itself (R630)

Before a need is joined, it is put in the normal form (below) and read as a list of **conjuncts**: the operands of its top-level `and`, or the need itself as one conjunct.

- **A conjunct is replaced by "always"** when it reads N, or reads any node that depends on N. "Depends" is over reads **and over the `needs` edges of every gate already fixed**, taken together.
- **A whole conjunct goes, never part of one.** An `or`'s operand is never dropped and nothing is replaced under a `!`: both would make N run less. Where the offending read sits inside an `or` or a `!`, the conjunct that holds it goes whole.
- **It applies at any depth:** to terms that arrive through a reader's derived half as well as to the reader's own `if`.
- **It runs before the R15 check and before a need is lifted through a loop.** So a `…_stripped` node's guard, `node.X.state === "completed"`, is not a per-item condition on a sibling; it is a self-read, and it goes.
- **It runs again on what a lift or a coarse gate adds.** A lift wraps the need in `some(L's list, …)`, and the coarse gate is `some(L's list, true)`; either reads L's list. Where that list is a node's output and that node reads N, or depends on N, the `some` is a conjunct that would make N wait on itself: it is replaced by "always", whole, by the same rule (R630: "where a gate would wait on its own node, publish leaves that term out"). The ordinary shape: A makes a list from N; a loop runs over A's list; a body node also reads N.
- **The order is fixed.** Gates are fixed readers first, in the reverse of the graph's order, ties broken by key in ordinal order. When N's gate is fixed, its `needs` edges join the relation the next node is tested against. With the second pass above, no circle of reads and `needs` edges can form, and the same source gives the same gates. A read of an earlier pass is no edge of this order (R954): a pair that read each other across passes, as `draft_summary` and `judge` do, is ranked by the reads of this pass alone, and the reader reached only through the earlier pass gives its own `if`, which needs no gate to be fixed first.

### Lifting through a loop (rows 8 and 11)

R is inside loop L over data, N is outside. R's need, after R630, is split by frame:

1. **Conjuncts that read no `item` of L** stay outside the `some`, unchanged. An outer loop's `item` in them stays that outer item, since N sits in that outer frame.
2. **Conjuncts that read `item.value` of L, and nothing else of L,** go inside as the inner rule of `some(L's list, …)`. A read of an outer loop's item inside it gains one `parent` (part 05 § 7.4; `plan-20`, D2 and D3). An author's own list operation inside a conjunct keeps its own `item`; substitution is by depth.
3. **The inner rule is `true`** when no conjunct goes inside (R281).
4. The need is the `and` of 1 and the `some`.

Refused and coarsened:

| Case | Result |
|---|---|
| R's **own `if`** has a conjunct that reads a node inside L, or `item.id`, `item.content`, `item.title` or any member of `item` but `value` | no gate can be derived: publish refuses (R15), naming the node, the reader and the reason, and the two fixes |
| R's **derived half** has such a conjunct (a sibling read that came down from R's own readers) | the coarse gate, `some(L's list, true)`, in place of that conjunct. Nothing is refused (R645) |

**A loop over a snippet folder (row 9)** has the same two cases, with its own list of what may be read (part 05 § 7.4; R202, R208; `gates.md`, ruling 9):

| Case | Result |
|---|---|
| R's **own `if`** has a conjunct that reads `item.content`, or a node inside the loop | no gate can be derived: publish refuses (R15), as above |
| R's **derived half** has such a conjunct | the coarse need for that conjunct: "always" for a folder with an item, and the whole need `false` for an empty folder, as row 9 says. Nothing is refused (R645) |

The lift does not join L's own gate again: L's gate reaches R's derived half through row 6, and where it does not, the result is coarser, which is safe.

### The derived half, the rule, and the normal form (R643)

- **N's derived half** is the `or` of its readers' needs, and `null` when any reader's need is `null`. For a root (a deliverable, a check, a check loop) it is `null` and `gate.readers` is `[]`.
- **`gate.rule`** is N's own `if` and the derived half joined by `and`; the one that is not `null` alone; `null` when both are.
- **`gate.readers`** lists every reader as `{ "reader", "needs" }` in key order (ordinal), each `needs` in the normal form.
- **The normal form:** nested `and` inside `and`, and `or` inside `or`, are flattened; operands equal in canonical JSON are merged, keeping the first; an `and` or `or` left with one operand is that operand; `and` with a `null` (always) operand drops it; `or` with a `null` operand is `null`. Nothing else is rewritten: no operand is reordered, no comparison simplified.
- **Bounds (E59, R644).** A `gate.rule` over 1,000 expression nodes, or deeper than part 03 § 12's bound for a rule (`jsonDepth`, 32 levels, counted from the root of `gate.rule` itself and not from the root of `resolve.json`; each reader's `needs` is counted the same way from its own root), is refused at publish, naming the two ways out: restructure, or `alwaysRun` with a reason.
- **A gate's reads are graph edges of the kind `needs`,** from what the rule reads to N. The runner waits for them, and `graph.order` takes them into account. They are in the circle check; they are left out of "who reads this node" and of R53's "nothing reads".
- **`requires`.** `some`, `in`, `and`, `or` and `!` are standard operations, and `plan-20` D12 lists none of those in `requires.operations`. A gate adds nothing there; `requires.evaluator` is already written.
- **A derived rule is the engine's, not an author's.** Three checks on an author's rule are not applied to it: the four forms on a `judgement`'s answer (a negated `condition` may read one, and R620 allows the else side); the formatter's rule rewrites (the formatter acts on package files only); and the null-guard check (a derived gate asks no author for a guard).

### `alwaysRun`, and the refusals

| Case | Publish |
|---|---|
| a per-item condition a `some` cannot carry, in a reader's own `if` (R15) | refuses, naming the node, the reader, the reason and the two fixes |
| a gate over a bound (E59, R644) | refuses, naming the two ways out |
| a node no entry reads, outside a `while` body | refuses, unless it carries `alwaysRun` (R53) |
| a `while` body node neither returned nor read | refuses as at 31; `alwaysRun` is refused there (R117) |
| `alwaysRun` on a node whose gate publish can derive and which something reads | refuses |
| `alwaysRun` with a reason that is `""` or only white space, or on a check, a check loop or a deliverable | refuses |

A node with `alwaysRun` has `gate.rule` equal to its own `if`, and `gate.readers` as derived, each with its `needs`, so the report still shows who reads it. **A reader for which no need could be derived (the R15 case) is written with `"needs": null`** (D12); where the gate was over a bound, each reader's `needs` is as derived. **The runner evaluates no need on an entry that carries `alwaysRun`** (step 2 below): such a node runs whenever its own `if` holds (part 05 § 7.6). Publish's report lists every `alwaysRun` with its reason and every node with a derived half, printed, and ends with the statement of R635:

> A gate is worked out at publish from the package alone. It cannot know what happens during a job: a step that fails, a loop that stops early, or a check that holds a finished deliverable. In those cases a node may have run although nothing used its result.

### At run time, and the record

When an instance is ready:

1. **Its own `if` is decided first** (site `self`; `gates.md`, ruling 11; R640). False or `null`: the row settles `skipped` with `skipReason: "own_if"` and the printed rule as its reason.
2. **If it holds, `gate.readers` is not empty and the entry carries no `alwaysRun`,** each reader's `needs` is evaluated in the instance's own frame (a need carried inwards was given its `parent`s at publish, so it reads the right item there). An entry with `alwaysRun` goes straight to running: its listed needs are for the report and are never evaluated. The runner builds the derived half from `gate.readers` with the same normal-form function publish uses; its printed form and hash are worked out once when the plan is loaded. `resolve.json` gains no third member under `gate` (R233).
3. **If no need holds, and none failed to evaluate,** the row settles `skipped` with `skipReason: "not_needed"` and `notNeededBy` the readers whose need was false, in key order. One decision with the site `needed` records the derived half, the hashes of what it read, and `false`.
4. **If one holds,** the decision records `true` and the node runs. The `needed` decision is written only where the derived half is not `null` and the own `if` held (R175).
5. **A reader's `needs` that fails to evaluate counts as holding (R903).** The node runs, and the `needed` decision records `true`; nothing of the failure is written on N's row. The failure is reported once, on the reader's own row, when the reader's own `if` meets the same fault. **Not said by R903:** a need is the reader's rule moved to N's frame (lifted, or carried inwards), so it can fail where the reader's own `if`, in its own frame, does not; then nothing reports it, and N has only run more than it had to. That is safe by the first constraint, and R930 rules that no log line or notice is written for it. So one reader's broken condition never fails or skips a node that another reader needs, and a check's broken `if` still fails the check and not the job, as at 31 (`V31/Run/PlanRunner.cs:379-381`). The node's **own** `if` that fails to evaluate still fails the node (step 1; 31 part 03 § 11.3).
6. A flow node whose own choice left nothing to run says `nothing_to_run`, in three cases and no other (R175; part 05 § 7.9): an `if` whose chosen branch is empty, a `case` whose matched branch is empty, a `while` false before pass one. **A `case` whose subject matches no branch, with no `else`, is not one of them: it fails the node, as at 31** (A06-007; `V31/Run/PlanRunner.Flow.cs:385-398`). A value outside its set is a fault, never a silent skip.

- **What R640 means for a reader of the record.** A node's own `if` may read a node that was skipped as `not_needed`. It then reads `null`, comes out false (part 03 § 5.1), and the row says `own_if`, although nothing needed the node either. Nothing fails. `provenance-record.md` says so in these words.
- **What R642 means.** A reader's `if` that tests `node.<flow>.state` is copied into a gate whole, so the gated node waits for that flow node to finish. It is not rewritten to the flow's decision in Milestone 40. Such gates are counted for the pull request (R636).
- **Draft sentences** for a row's reason, reviewed in slice 6 (D7): `not_needed`, "Nothing that reads this step needed it on this job."; `nothing_to_run`, "The choice made here left no step to run."

### The rewriter

| Step | What it does | On the fixtures |
|---|---|---|
| 38, the `alwaysRun` half | `"alwaysRun": null` on every node but a check and a check loop | every node the rewriter sees |
| 56 | Derives each node's gate with the node's own `if` set aside, in reader-first order, **each removal feeding the next derivation**; removes the `if` (writes `"if": null`) only when it equals the derived half, both in the normal form, in canonical JSON. One notice for every `if` on a node, saying removed or left (R144) | 9 removed, 49 left (derived on 31's shape) |
| 58 | A node for which no gate can be derived is left, with a hand-edit notice | none expected |
| 58a | A node nothing reads is left, with a hand-edit notice | none: with 31's hand edits and placement-rule reads counted |
| 59 | A gate over a bound is left, with a hand-edit notice | none expected |

- **Where they run** (`plan-21`, D10; part 09 § 5): steps 56, 58, 58a and 59 run after `DerivedStep`, steps 59a and 59b and the formatting step 46, and before the final line-ending write. Step 38's `alwaysRun` half does not: it runs beside its `if` half (`plan-24`, D5), **directly after it, after step 42 and before step 40**, as part 09 § 5's one order has it (`… 37, 41; 42; 38 (both halves); 40 …`; `plan-20` registers 42 directly after 41, and `plan-22` registers 40 after 42 and before `DerivedStep`). Task 5 registers it there. Two steps then carry the number 38, side by side: `plan-24`'s `FlowIfStep` first, then this plan's `AlwaysRunStep`, whose `Number` is `"38"`. A removal writes `"if": null`, so the file stays in the stored form.
- **What they run on.** The rewriter's output, **before** the hand-edit folders are laid over (R561). At that point several packages do not publish (an empty `question`, a node with no `using`), so step 56 cannot ask for a published package. It builds `GateGraph` by the copied check's own stages, stopping before the derived step: `SourceParser.Parse`, the type step (`SourceTypes.Check`), `SourceResolve.Check` for the `Resolution` and its scope tree, then `SourceTemplates.Readable` for the template reads (`GateGraph.ForRewriter`, Task 2).
  - **Where the parser, the type step or the resolve step gives nothing** for a package, no graph can be built: step 56 removes nothing there and writes one notice for each `if`, "not compared".
  - **Where `Readable` leaves a body not known** (its file is refused), the entry that owns or places that body is listed in `GateGraph.Unknown`. A reader with unknown reads could read any node, so the deriver gives every node of that package a derived half of `null`, and step 56 removes nothing there; each `if` gets "not compared", naming the file. This errs towards leaving an author's `if`, which changes no behaviour.
  - **If the copied stages cannot be called this way at 32** (a stage needs something only a publishing package has), it is a **block**; the builder does not fall back to a text search.
  - **The comparison by hand is a step of the switch task (R876).** The builder reports, for each of the nine expected removals, whether it was made or "not compared". One lost to an unknown body is repeated by hand after the hand edits, as the next bullet says, and listed in the pull request.
- **Hand-edit files.** The comparison is against the graph before the hand edits. The builder repeats it by hand on every hand-edit file that carries an `if`, and on every `if` step 56 marked "not compared"; of the first kind today there is `letrozole_prescription_text_applies` alone, and its `if` stays (R118). An `if` removed by hand is a hand edit with its notice.
- **Why the third rule of step 56 matters:** A is read by B, and B by a deliverable with condition C; both carry `if: C`. Computed all at once, A's derived half is `and(C, C)`, merged to `C`, and both are removed. Computed without merging or without feeding, A's `if` stays.

## A worked derivation: `edge-gated-leaf`

A builder's deriver must give this on 31's shape, and the second table on the shape the rewriter raises it to, which is the one Task 2 can parse and the one the data file holds. Names in the first table are 31's (`label`, `ret`, `when`). The package has two deliverables, `summary_note` (`if` `null`; places `problem_loop` and `summary`) and `urgent_letter` (`if`: `node.urgent_plan.state === "completed"`; places `urgent_plan` and `cover_note`).

| Node | Own `if` | Readers, and each need | Derived half | Step 56 |
|---|---|---|---|---|
| `summary` | `null` | `summary_note`, body, row 1: `null` | `null` | |
| `cover_note` | `triage.value.value === "urgent"` | `urgent_letter`, body, row 1: `urgent_plan.state === "completed"` | `urgent_plan.state === "completed"` | left: the `if` differs from the derived half |
| `urgent_plan` (a `case` on `triage.value.value`) | `null` | `urgent_letter`, in its `if` (row 2: `null`) and its body; the weaker is `null` | `null` | |
| `urgent_plan.urgent_plan_text` | `null` | `urgent_plan`, returns it from the branch `urgent` (rows 6 and 7): `triage.value.value in ["urgent"]` | `triage.value.value in ["urgent"]` | |
| `problem_loop` (a `for` over `input.problems.value`) | `null` | `summary_note`, body: `null`; `summary`, body; `cover_note`, body | `null` (one reader always needs it) | |
| `problem_loop.problem_draft_stripped` | `problem_draft.state === "completed"` | `problem_loop`, returns it (row 6): the loop's whole gate, `null` | `null` | left: one of the 41 guards |
| `problem_loop.problem_draft` | `null` | `problem_draft_stripped`, in its body (row 3: its whole gate, which is its guard) and in its `if` (row 4). The guard reads `problem_draft`'s own state, so R630 replaces it with "always" | `null` | |
| `triage` | `null` | `urgent_plan`, as its `case` subject (row 4): `urgent_plan`'s derived half, `null`. `cover_note`, in its `if` (row 4): `cover_note`'s derived half, `urgent_plan.state === "completed"`; `urgent_plan` depends on `triage`, so R630 replaces it with "always" | `null` | |

- `gate.rule` of `cover_note` is `and(triage.value.value === "urgent", urgent_plan.state === "completed")`. It has a `needs` edge from `urgent_plan`, so `cover_note` now runs after `urgent_plan_text`, where 31 ran them side by side. This is the one new wait on the fixtures (R642).
- `urgent_plan_text` waits for `triage`, as it already did.
- `triage` shows why R630 is needed: without it, `triage` would wait for `urgent_plan`, which waits for `triage`.

**On the raised shape.** `plan-02`'s step 29a adds a `rendered` node `problem_loop_text` after the loop, with the loop's `if` (`null`), and moves each read of `node.problem_loop.content` to it. All three readers of the loop read `.content` (`summary_note`, `summary` and `cover_note`; read, the fixture's files), so two rows differ and one is new. Every other row is as above.

| Node | Own `if` | Readers, and each need | Derived half |
|---|---|---|---|
| `problem_loop_text` | `null` | `summary_note`, body, row 1: `null`; `summary`, body, row 3: its whole gate, `null`; `cover_note`, body, row 3: its whole gate | `null` (one reader always needs it) |
| `problem_loop` | `null` | `problem_loop_text`, body, row 3: its whole gate, `null` | `null` |

`tests/Fixtures/V32Gates/expected/edge-gated-leaf.json` holds the raised shape: every row of the first table with these two in place of its `problem_loop` row, keys and member names as `Raised.From31` writes them. Verification 3 compares against that file.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | `GateDeriver` is in `src/Consultologist.PackageFormat/V32/Gates/`, with no engine dependency, so Milestone 41's preview can call it. | #1547, § 4 |
| D2 | Readers are found from the scope tree and `GateGraph`, a public read model over the copied graph's vertices, `Placed` included; the graph's edges alone are not used. The vertices stay `internal`. | the note under R53; the review; R849 |
| D3 | A gate's reads are graph edges of the kind `needs`; the diagram draws them as it draws `if` edges. They are not reads. | #1547, § 2; K17 |
| D4 | R630's order: readers first, ties by key; fixed `needs` edges join the dependency relation. | plan; R630 says the term goes and gives no order |
| D5 | The derived half is not stored in `resolve.json`; the runner builds it from `gate.readers` with publish's own function. | R233 fixes `gate`'s two members |
| D6 | The record gains `skipReason`, `notNeededBy` and the site `needed` in slice 4, not slice 5, for the reason `plan-24` D2 gives. Storage stays 13. | R175; `plan-22-leaves.md` |
| D7 | New sentences and notices are drafts until slice 6's review, each listed in the pull request. | K44; R339 |
| D8 | Step 38's `alwaysRun` half is here. | R628 |
| D9 | Rows 4 and 5 are coarser than they could be, by choice: a flow node's own `if` is not joined for its subject, and a placed thing's `if` is not joined for what its body reads. | plan; safe by the first constraint |
| D10 | In-package tests gain nothing: a test still pins a state. A test's `expect.decisions` lists a `needed` decision only where the test names it; an unnamed `needed` decision does not fail a test. | K17 |
| D11 | The switch is one task. | R331, R332 |
| D12 | A reader for which no need could be derived is listed with `"needs": null`, and the runner evaluates no need on an entry with `alwaysRun`. The first is ruled (R930); the second is part 05 § 7.6. | R930; part 05 § 7.6; the third read |
| D13 | A need that fails to evaluate counts as holding; the failure is the reader's row's. | R903 |
| D14 | Reads of an earlier pass: a node is never its own reader; a reader reached only through such a read gives its own `if`; the reads are out of the order and the circle check and in R630's "depends". `GateGraph` fills such a read's `Key`. A reader that reaches a node through an earlier pass and also through this pass follows the ordinary row for this pass's read (R969). | R954; R969; `V31/SourceDerived.Graph.cs:5-13, 548-554` |
| D15 | The run properties and the row list are held over what can run when this plan is built: each publishing fixture's snapshot run, the nine edge tests and the example package. The two safety properties are written as a helper, `GateProperties`, which `plan-39` runs again over the 32 scenarios. `plan-26`, Task 5, makes one change to it (the offer read of a generated classifier is left out of the first property). | R940; R918; the fifth read, finding 26-6 |
| D16 | A 32 package published on dev before this plan's switch holds entries with no `gate`. A job on it is refused at its start, with a draft sentence that says to publish the package again; an entry with no `gate` is never run as "always". | R877 |

## Owner actions (not tasks)

1. Approve this plan once it is on `main`: `sudo factoryctl add area m40 13b`, then `sudo factoryctl add plan m40 13b docs/customizable-workflow/m40/plan-25-derived-gates.md` (R1012). The id is its own: `add plan` on `13` would replace `plan-24`'s pin.
2. After the merge (R636; R877): deploy dev, **publish every 32 package on dev again** (a job on one published before this switch is refused at its start, D16), publish the raised fixtures again, and read one job where a node is skipped as `not_needed` and one where it runs; read job times once for one package before and after.
3. Nothing is needed from the other agent.

## Review Focus

1. **A node skipped although something needed it** → three tests. The fixtures do hold `not_needed` rows (the nine loops of the facts table and their `<loop>_text` nodes), but each is a loop whose one reader is skipped with it, so the first property alone could pass on a deriver that is wrong elsewhere:
   - `GateRunTests.NoReaderRan_WhileANodeItReads_WasNotNeeded`, a property over **every run that exists when this plan is built** (R940; D15): the snapshot run of each of the 22 fixtures that publish (`plan-03`, D7), the nine edge tests of `tests/Fixtures/V32EdgeTests/`, and the example package. No fixture scenario can be run at 32 before `plan-39` (R918). For each row that ran, every node it reads, by any of the reads listed under *Readers*, has a row that is not `not_needed` (Task 5).
   - `GateRunTests.NoOwnIfWasDecided_OnANodeThatWasNotNeeded_UnlessTheRowWasNotNeededToo`, over the same runs: for every row whose own `if` was decided, each node that `if` reads is not `not_needed`, unless the row's own derived half is false on that run. Under R640 a wrongly skipped node read by an `if` shows only as `own_if`, and the first property does not see it (Task 5).
   - `GateRunTests.TheProperties_FailOnAGateMadeTooStrong`: both properties are run over the example package with one gate replaced by `false` in the loaded plan, and each must fail. A property that cannot fail is not a proof (Task 4).
   - **Both properties are one helper,** `GateProperties.Violations(RunPlan plan, OfflineResult result) : IReadOnlyList<string>` in `tests/V32Gates/GateProperties.cs`, which names each row that breaks either. The two tests above call it for each run. **`plan-39` calls it again for each of its 25 scenarios at 32** (`FixtureScenarios.RunAsync`'s `FixtureRun.Plan` and `.Result`), which is where a scenario first runs; until then a fixture's scenario is not proved against either property. **`plan-26` makes one change to this helper** (its Task 5, with its test `TheProperties_LeaveOutTheOfferRead`): the first property leaves out the offer read of a generated classifier, which by that plan's row 17 may be `not_needed` while its placing node runs. Nothing of that is built here, the signature does not change, and no other plan edits the helper.
2. **A gate that waits on what waits on it** → `GateDeriverTests.NoCircle_OverReadsAndNeedsEdges`, over the fixtures and a hand-made circle across three nodes, reads of an earlier pass left out as the copy's own circle check leaves them (R954); `TheSameSource_GivesTheSameGates` (Task 2).
3. **A reader that runs under `alwaysRun` while what it reads is skipped, or a node with `alwaysRun` that is itself skipped** → `AReaderWithAlwaysRun_NeedsWhatItReads_WheneverItsOwnIfHolds` (Task 2); `GateRunTests.ANodeWithAlwaysRun_RunsWheneverItsOwnIfHolds_WhateverItsListedNeedsSay`, on a plan whose entry lists a need that is false (Task 4).
4. **A lifted or carried need that reads the wrong item** → `AnOuterLoopsItem_InTheReadersGate_StaysTheOuterItem`, `AnAuthorsOwnSome_InsideAFolderCondition_KeepsItsItem`, and `ANeedCarriedIntoAnInnerLoop_GainsOneParent_ForEachLoopCrossed`: loop L0 over sections, inside it loop L with an own `if` on `item.value.kind`, N in L's body; N's need from L reads `item.parent.value.kind`, and N runs on a section of that kind (Task 2, and run in Task 4).
5. **An author's `if` removed by mistake** → `Step56Tests.AnIfThatDiffersByOneTerm_IsLeft`; `TheFixtures_MakeTheSameCalls_AfterStep56`, which compares the set of calls of each run before and after, over the same runs as *Review Focus* 1 (R940) (Tasks 4 and 5).

---

### Task 1: The contracts, pushed and not pinned

**Files (`external/consultologist-package-format`, `external/consultologist-provenance`, on `m40-build`):** schemas for every node kind (`alwaysRun`), `resolve` (`gate` and `alwaysRun` on an entry, whose definition is closed and so must name both; the edge kind `needs`), `record` (`skipReason`, `notNeededBy`, the site `needed`), `publish-report` (the gates, the `alwaysRun` list, R635's statement); `sentences.json` (each refusal of the table; steps 56 to 59's notices, "not compared" among them; the two row reasons; R635's statement); the hand-written instances, which gain `alwaysRun`; `conformance/` gains a family `gates`: for each row of the rule table, R630, each coarse case and each refusal, a package, its `resolve.json` gates, and a run's rows; `package-format-v32.md`; `provenance-record.md` (R640's and R642's paragraphs).

- [ ] **Step 1:** Edit; run the check script; push. Do not move the pin. Index entries for the new family are added with the export in Task 5. Copy what Tasks 2 to 4 need into `tests/Fixtures/V32Gates/_contracts/`. Full suite unchanged. Commit and push.

### Task 2: `GateDeriver`, written and not called

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/Gates/GateDeriver.cs`, `GateReaders.cs` (who reads a node, and how), `GateNeeds.cs` (one reader's need, by row), `SelfReads.cs` (R630 and the circle check), `LoopNeeds.cs` (the lift, the folder expansion, nesting, the coarse gate), `GateForm.cs` (the normal form, the counts), `GateSentences.cs`; `tests/V32Gates/GateDeriverTests.cs`, `LoopNeedsTests.cs`, `GateFormTests.cs`, `tests/Fixtures/V32Gates/expected/edge-gated-leaf.json` (the table above), `tests/Fixtures/V32Gates/edge-gated-leaf-unraised/` (the fixture on 32's names without step 29a, by hand, for the first table)

**Interfaces:**
- Produces:
  - `GateGraph`, the public read model (R849), in `V32/Gates/GateGraph.cs`:
    - `GateGraph.Build(SourcePackage package, Resolution resolution, ITemplateReads? templates, PackageTemplates? dialect) : GateGraph`. It calls the copy's `DerivedGraph.Build` with the same four arguments and copies out what a gate needs. Publish calls it with what `SourceCheck.Run` already holds.
    - `GateGraph.ForRewriter(IReadOnlyDictionary<string, byte[]> files, TypeRegistry registry) : GateGraph?`, for step 56: the stages named under *The rewriter*; `null` when the parser gives no package (`SourceParser.Parse`'s `Package` is `null`, as `V31/SourceCheck.cs:54-56` meets it), or when the type step or the resolve step gives nothing. Step 56 treats all three alike: nothing removed, each `if` "not compared".
    - `GateGraph.Scopes : ScopeTree`; `GateGraph.Entries : IReadOnlyList<GateEntry>`, in key order; `GateGraph.Of(string key) : GateEntry?`; `GateGraph.Unknown : IReadOnlySet<string>`, the keys of entries with a body or a placed unit that is not known.
    - `GateEntry(string Key, GateEntryKind Kind, string? FunctionId, IReadOnlyList<GateRead> Content, IReadOnlyList<GateRead> Conditions, IReadOnlyList<GateRead> Placed, IReadOnlyList<GateRead> Other, IReadOnlyList<string> Contains)`; `GateEntryKind` is `Node`, `Check`, `CheckLoop` or `Deliverable`. Renderers, snippets, macros and what is no entry are not listed; their reads are already on the entry that places them.
    - `GateRead(string Path, string? Key, bool Pass, bool Earlier)`: the read as written, the key of the entry it reaches (`null` for an input, a profile field or an item), and the two flags the copy's `GraphRead` carries for `pass` reads. **For a read of an earlier pass the copy's `Key` is `null` and its `Id` names the node; `GateGraph` writes that node's key in `Key`** and keeps `Earlier` `true` (D14). Such a read is listed under `Other`, where the copy keeps it.
  - `GateDeriver.Derive(SourcePackage package, GateGraph graph) : GateResult`
  - `GateResult.Of(string key) : NodeGate`
  - `NodeGate(JsonNode? OwnIf, JsonNode? DerivedHalf, JsonNode? Rule, IReadOnlyList<GateReader> Readers, IReadOnlyList<string> NeedsEdges, GateFault? Fault)`
  - `GateReader(string Reader, JsonNode? Needs)`
  - `GateFault` is `NoGate(string Reader, string Reason)`, `OverBound(int Nodes, int Depth)` or `NothingReads`
  - `GateForm.Normal(JsonNode? rule) : JsonNode?`, `GateForm.Or(IEnumerable<JsonNode?> needs) : JsonNode?`, `GateForm.And(JsonNode? a, JsonNode? b) : JsonNode?`
- Plan 26 adds one row to the table and one overload; it does not change these signatures. It also makes one change to Task 4's `GateProperties` (D15).
- `GateGraph.cs` and `tests/V32Gates/GateGraphTests.cs` are created by this task. `Vertex`, `GraphRead` and `DerivedGraph` stay `internal`; nothing outside the format library's assembly names them.

- [ ] **Step 1:** Tests, one for each row of the rule table and each test #1547 lists:
  - `GateGraphTests`: `Build_GivesEveryEntryItsContentConditionsAndPlacedReads` on the example of row 5; `ForRewriter_OnAPackageWithAnEmptyQuestion_BuildsAGraph_AndListsItsUnknownEntries`; `ForRewriter_WhereTheTypeStepRefuses_IsNull`; `NoPublicMember_NamesAnInternalType` (reflection over `GateGraph`, `GateEntry` and `GateRead`);
  - `AnEntryWithUnknownReads_MakesEveryDerivedHalfNull`;
  - `TheWorkedExample_EdgeGatedLeaf_GivesTheTable`, against the data file on the raised shape, and `…OnThe31Shape_GivesTheFirstTable`, against `tests/Fixtures/V32Gates/edge-gated-leaf-unraised/`, a hand-made copy of the fixture on 32's names with step 29a not applied, which this task creates. The test reads it through V32's source reader, as any package is read, so it must stay a valid 32 package: `plan-27` adds `prompt.format` to it and `plan-29` adds `prompt.markers`, each at its own switch, and each lists this folder among the hand-written packages it edits;
  - `ARead_OfPassPrevious_InsideAPart_IsAUse_OnTheTwoFixtures`: in `composer-sources` and `example-nested-note`, `judge` has `draft_summary` among its readers, with `draft_summary`'s own `if` as the need (R954; it is `null` in both, so the test shows that the reader is listed and that the deriver ends), and in `example-nested-note` `draft_summary` is not among its own readers. `composer-sources` publishes and its graph is `GateGraph.Build`'s. `example-nested-note` does not publish before `plan-39`, so its graph is `GateGraph.ForRewriter`'s; where that graph's `Unknown` is not empty the test asserts the `null` halves of *The rewriter* and the listing is proved on `composer-sources` alone, which the builder reports;
  - `AReaderReachedOnlyThroughAnEarlierPass_GivesItsOwnIf_AndNotItsWholeGate`, `ANodeIsNeverItsOwnReader`, `AnEarlierRead_IsNoEdgeOfTheOrder_AndIsInR630sDepends`, and `TwoNodesThatReadEachOtherAcrossPasses_GetTheirGates_AndTheDeriverEnds`, each on a hand-made `while` whose reader has an own `if` that is not `null` (R954); `GateGraphTests.AnEarlierRead_HasItsNodesKey_AndEarlierTrue`;
  - several readers, one always needing and all gated; a `case` with and without `else`, an `if` with `else`, a node two branches read;
  - `ABranchDecision_IsReadFromWhatTheFlowNodeReads`; `AReadersIfThatTestsAFlowNodesState_IsCopiedWhole_AndWaits` (R642);
  - a node a deliverable's `if` reads; a check as a root (R47); a check loop (R102); a `while` (P5);
  - `ANodeReadOnlyByAMacrosIf_HasThatPlacingNodeAsItsReader`, and the same for a snippet's `if`, a macro folder's `if`, and a placed part's body (row 5);
  - `AGuardOnTheNodesOwnState_IsReplacedByAlways` (R630), `ATermThroughAReadersDerivedHalf_IsReplaced`, `ATermUnderAnOr_TakesItsWholeConjunct`, `NothingIsReplacedUnderANot`; *Review Focus* 2 and 3's first; `ASomeOverAListThatDependsOnTheNode_IsReplacedByAlways_AfterTheLift` and `…AfterTheCoarseGate` (R630's second pass), each on the shape A-from-N, loop over A, body node reads N, with `NoCircle_OverReadsAndNeedsEdges` passing on it;
  - `ALoopOverData_GivesSome`; `ConjunctsThatReadNoItem_StayOutsideTheSome`; *Review Focus* 4;
  - `APerItemConditionOnASibling_InTheReadersOwnIf_IsNoGate` (R15); `…InItsDerivedHalf_IsTheCoarseGate` (R645); `ItemId_Content_Title_AreNoGate_OverData`; `InAFolderLoop_ItemContent_OrANodeInsideTheLoop_InTheReadersOwnIf_IsNoGate`, and `…InItsDerivedHalf_IsTheCoarseNeed`;
  - `AFolderLoop_IsExpanded_OneConditionForEachItem_WithItsConstants` (R115, R202, R208); `AFolderLoopReaderWithNoCondition_NeedsNull` (R242); `AnEmptyFolder_NeedsFalse`; `InAFolderExpansion_AConjunctThatReadsNoItem_IsWrittenOnce_OutsideTheOr`;
  - `ALoopOverAnotherLoopsItems_IsTheCoarseGate` (R631); the two nested cases (R69);
  - `AReadThroughItemsNodes_History_OrPassPrevious_IsAUse_AndRefusesNothing` (R641);
  - `InAFunction_ReturnsIsNeededWheneverTheCallRuns`, `OneFunctionCalledTwice_HasTheSameInnerGates`, `ACallsWith_NeedsTheCallsGate`, on a hand-made package (R256);
  - `AMigratedPackage_ThatGainsANewReader_RunsForThatReader` (#1547's test);
  - `GateFormTests`: flatten, merge, one operand, `null` in `and` and in `or`, and `NothingElseIsRewritten`;
  - `AGateOverTheNodeBound_OrTheDepthBound_IsOverBound_AndIsNeverShortened` (R644); `ADiamondOfReaders_DoesNotDouble`;
  - `ANodeNothingReads_IsNothingReads`, and `ANodeReadOnlyByAGate_IsNothingReads`; `AReaderWithNoDerivableNeed_IsListedWithNeedsNull` (D12); `ForRewriter_WhereTheParserGivesNoPackage_IsNull`;
  - `Readers_AreInKeyOrder`.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 3: `alwaysRun`, the refusals, `resolve.json` and the report, behind a parameter

**Files:**
- Modify: `V32/SourceParser.Nodes.cs`, `SourceParser.Flow.cs`, `SourceTypes.Nodes.cs`, `ResolveCompiler.Entries.cs`, `ResolveCompiler.Graph.cs`, `Publish/PublishReport.cs`, `Diagram/`; behind the parameter `gates`, `false` until Task 5. **Not** `SourceShapes.cs` or `Format/StoredOrder.cs` (a shape overlay in tests, as `plan-24`).
- Create: `tests/V32Gates/AlwaysRunTests.cs`, `GateResolveTests.cs`

- [ ] **Step 1:** Tests: one for each row of the refusal table, `AlwaysRun_InsideAWhileBody_IsRefused` (R117) and `…OnACheck_ACheckLoop_OrADeliverable_IsRefused` among them; `TheNoGateSentence_NamesTheNodeTheReaderTheReason_AndBothFixes`; `EveryEntry_HasAGate_RuleAndReaders_AndNoThirdMember` (R233); `AReaderInALoop_IsOneReadersEntry_WithSome` (R281); `ANodeWithAlwaysRun_HasItsOwnIfAsTheRule_AndStillListsItsReaders`; `AGatesReads_AreNeedsEdges_AndAreInTheOrder`; `ANeedsEdge_IsNotARead`; `AGate_AddsNothingToRequiresOperations` (`plan-20`, D12); `ADerivedRule_IsNotHeldToTheFourForms_TheRewrites_OrTheNullGuard`; `TheReport_ListsEveryGate_EveryAlwaysRunWithItsReason_AndTheStatement` (R635); `TheDiagram_DrawsANeedsEdge`.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 4: The runner and the rewriter's steps, not wired

**Files:**
- Modify: `V32/Run/RunPlan.cs`, `Run/PlanEntry.cs`, `Run/PlanRunner.cs`, `Run/PlanRunner.Flow.cs`, `Run/RecordRows.cs`, behind `gates`
- Create: `src/Consultologist.PackageFormat/Migration32/GateSteps.cs` (`AlwaysRunStep`, `CompareIfStep`, `NoGateNoticeStep`, `UnreadNoticeStep`, `OverBoundNoticeStep`; each an `IRewriterStep`); `tests/V32Gates/GateRunTests.cs`, `tests/V32Gates/GateProperties.cs` (D15), `tests/V32Renames/RewriterTests.Gates.cs`, `tests/Fixtures/V32Gates/expected/step56.json` (the nine removed and the 49 left, by package and key)

- [ ] **Step 1:** Tests:
  - `ANodeNoReaderNeeds_IsSkipped_NotNeeded_AndMakesNoCall`; `NotNeededBy_NamesTheReadersWhoseNeedWasFalse_InKeyOrder`;
  - `TheOwnIf_IsDecidedFirst`; `AnOwnIfThatReadsANotNeededNode_ReadsNull_AndTheRowSaysOwnIf` (R640);
  - `TheNeededDecision_IsWrittenOnlyWithADerivedHalf_AndAnOwnIfThatHeld` (R175); `TheRunnersDerivedHalf_EqualsPublishs`; `ARowThatRan_HasBothMembersNull`;
  - `NothingToRun_OnAnEmptyChosenBranch_AnEmptyCaseBranch_AndAWhileFalseBeforePassOne`; `ACaseThatMatchesNoBranch_WithNoElse_FailsTheNode_AsAt31`, which asserts the failure's sentence id and that no row says `nothing_to_run`;
  - *Review Focus* 1's third;
  - `ANodeWaitsForWhatItsGateReads`; `ASomeGate_IsFalse_OnAnEmptyOrNullList`; `ANeedThatFailsToEvaluate_CountsAsHolding_TheNodeRuns_AndTheReadersRowCarriesTheFailure` (R903), with two readers, one whose need fails and one whose need is false, and with a check as the failing reader (the check fails, the job does not); `AnOwnIfThatFailsToEvaluate_StillFailsTheNode`; *Review Focus* 3's second and 4's run;
  - `ASkippedRow_KeepsNoValue_OnlyAPrintedRuleHashesAndKeys`; `AnEntryWithNoGate_IsRefusedWhenThePlanIsLoaded_AndIsNeverRunAsAlways` (R877, D16);
  - `Step38_WritesAlwaysRunNull_AndNoneOnACheckOrACheckLoop`;
  - *Review Focus* 5's first; `AnIfWrittenByAnUnwrap_IsCompared`; `Step56_OnTheFixtures_RemovesAndLeavesWhatTheDataFileSays`; `Step56_FeedsEachRemovalToTheNext` (the A, B, C case); `Step56_WritesOneNoticeForEveryIf` (R144); `WhereNoGraphCanBeBuilt_NothingIsRemoved_AndEachIfIsNotCompared`; `WhereABodyIsNotKnown_NothingIsRemovedInThatPackage_AndTheNoticeNamesTheFile`; `ARemoval_LeavesTheFileInTheStoredForm`;
  - `Steps58_58a_59_LeaveTheNode_WithAHandEditNotice`; `TheRewriter_NeverWritesAlwaysRunWithAReason`.
- [ ] **Step 2:** Implement. If the builder's count for step 56 on `Raised.From31`'s output differs from the data file, the builder reads each difference: one explained by 32's shape (a `<loop>_text` node, a renamed member), or by a body not known, which gives "not compared" and is made by hand in Task 5 as *The rewriter* says, is recorded in the file and the pull request; one that removes an `if` whose node then runs on a run (R940) where it did not is a **block**. Full suite. Commit and push.

### Task 5: The switch

**Files:**
- Modify: `V32/SourceShapes.cs` and `V32/Format/StoredOrder.cs` (`alwaysRun`, in the schema's order); `WorkflowPackageMigration31To32.cs` (step 38's second half directly after its first, between step 42 and step 40; steps 56, 58, 58a and 59 after step 46 and before the final line-ending write); `gates` on; `src/Consultologist.Api/V32/` wherever a row is assembled (the builder lists each file); the pin; every node file of `plan-19`'s and `plan-23`'s hand-edit folders, by hand, in the stored form (`alwaysRun`; and the comparison of step 56 by hand on each that carries an `if`), and a new hand-edit file, with its notice, for each removal made by hand on a node that had none (a removal step 56 marked "not compared"); the inline test packages; goldens, snapshots, conformance
- Create: `tests/Fixtures/V32Gates/expected/rows-that-change.json`; an example package `tests/Fixtures/V32/gates/` holding each row of the rule table, the nested loop of *Review Focus* 4 and a node with `alwaysRun` among them; a record fixture with a `not_needed` row for the Web's render and browser tests
- Delete: `tests/Fixtures/V32Gates/_contracts/`

**Earlier plans' tests this task turns:**
- `plan-19`'s `EveryHandEditFolder_IsValidAtTheCurrent32` (every node gains `alwaysRun`).
- `plan-21`'s `StoredOrderTests.TheOrders_MatchTheSchemas` and its `stored-form` family.
- `plan-13`'s `SentBytesTests`: it must pass **unchanged**. A gate changes whether a prompt is sent and never its bytes, and no fixture's set of calls changes (derived). A changed entry is a **block**.
- `plan-15-retrieve.md`'s and `plan-16-detect.md`'s call-count tests, if a `retrieve` or `detect` node of `plan-19` gains a gate that skips it on a run. On the reviewer's derivation none does (the four packages' derived halves are `null`); a difference is listed, not a block.
- Any test of plans 01 to 24 whose `expect.decisions` is exact and now meets a `needed` decision (D10). The builder lists each.
- `plan-20`'s `TheStepList_Runs42_After41_AndBeforeTheDerivedStep` and `plan-22`'s `TheStepList_Runs40_After42_AndBeforeTheDerivedStep` and `plan-24`'s `TheStepList_Runs38_After42_AndBefore40` must pass **unchanged**: step 38's second half goes between 42 and 40 and next to neither 41 nor the derived step. One that does not is a **block**.
- **`plan-03`'s `TheStepList_EndsWithTheDerivedStep_59a_59b_AndTheWrite`** (its Task 4), which `plan-21` rewrote under its own name when step 46 went in (`plan-21`, Task 4's list of earlier tests). Steps 56, 58, 58a and 59 now stand between step 46 and the write, so it turns again. It is rewritten here and **keeps its name**, so that a later plan finds it. Afterwards it asserts that the step list ends, in this order and with nothing between, with the derived-members step, 59a, 59b, 46, 56, 58, 58a and 59, and that the write follows 59. `plan-03`'s file is approved and is not edited; only the test is. `plan-21`'s `TheStepList_Runs46_After59b_AndBeforeTheWrite` must pass unchanged where it asserts that 46 follows 59b and stands before the write; if it asserts that nothing stands between 46 and the write, it is turned the same way and listed.
- `plan-24`'s `EveryRaisedFlowNode_HasAnIf` does **not** turn: step 56 writes `"if": null`, so the member stays, and the nine it removes are leaves.
- **Tests that pin a row of one of the nine loops:** any test of plans 01 to 24, the browser fixtures (`Fixtures32.cs`) and `plan-22`'s leaf-row tests among them, that pins such a loop's `count`, its row's state, or an item row, on a run where its reader's `if` is false. The builder lists each; each is turned to the new rows, and none is a block.

- [ ] **Step 1:** Failing tests: *Review Focus* 1 and 5's second; `TheStepList_Runs38sAlwaysRunHalf_DirectlyAfterItsIfHalf_After42_AndBefore40`, which asserts that in the step list `AlwaysRunStep` is the step directly after `FlowIfStep`, that both stand after step 42 and before step 40, and that steps 56, 58, 58a and 59 stand in that order after step 46 with the write directly after 59; `EveryFixtureThatPublishes_PublishesWithItsGates` and `NoFixtureThatPublishes_NeedsAlwaysRun`, each over the 22 that publish (`example-macros`, `example-macros-warnings` and `example-nested-note` do not publish before `plan-39`, which holds them to both then; if a fixture needs `alwaysRun`, the hand edit is made, with its notice, and listed); `ARecordWithANotNeededRow_Opens` (render and browser; expected: no change to the Web, and a failure that needs one is a **block**).
- [ ] **Step 2:** Move the pin; edit the two static tables; turn the parameter on; wire the steps; edit the hand-edit folders. Regenerate, and read the diff against this list. **What moves:**
  - `alwaysRun` on every node header; `gate` on every entry; `needs` edges, and `graph.order` where one changes it; the diagram goldens;
  - the `if` of each node step 56 removed, with its notice, and one "left" notice for each other;
  - `skipReason` and `notNeededBy` on every row of every golden; a `needed` decision on each row with a derived half whose own `if` held;
  - every row whose state changed, held in a data file this task creates, `tests/Fixtures/V32Gates/expected/rows-that-change.json`, by package, key and **run** (R940): the package's snapshot run, an edge test by its file name, or the example package. A fixture scenario is not a run here; `plan-39` adds to the file, when it first runs its 25 scenarios, each of their rows that ends skipped as `not_needed`; each must be one of the expected kinds below, and that plan has nothing to compare a scenario's rows with before this switch. Expected kinds, and no other:
    - `summary` in `edge-flag` on a run whose `problems` is empty (the fixture's one scenario has two, so this may be met on no run here; the builder says so);
    - the nine loops of the facts table, on each run where their one reader's `if` is false: the loop's row goes from `completed` to `skipped` with `not_needed`, its `<loop>_text` row the same, and **its item rows and its body rows are gone** (a skipped flow node opens no body, `plan-24`). Where the reader's `if` holds, nothing changes;
    - no call is added or removed anywhere (`SentBytesTests`, below).
  - **A row change outside that list is a block,** unless it is explained by 32's shape and changes no call, in which case it is added to the file and listed in the pull request;
  - the publish report of every package;
  - `sourceHash`, `resolveHash` and `lockHash` of every package.

  Export conformance, push, re-pin.
- [ ] **Step 3:** Count, for the pull request (R636): nodes with a derived half (39 derived on 31's shape); gates that read another node's output (14), how many of those waits are new (1: `cover_note` in `edge-gated-leaf`), and the longest chain of such waits in each package. Full suite; `.github/scripts/run-e2e.sh`. Documents: `package-format-v32/index.md`, `engine-v32.md`, with R635's statement. Open the pull request into `m40-build`.

---

## Not in this plan, and carried

- **Plan 26:** a generated classifier as a node and a reader; its need is R639's.
- **Area 14:** nothing of gates. The marker work reads `prompt`, not `gate`.
- **Area 15:** the rerun comparison meets `skipReason` and `needed` decisions; a node that was `not_needed` on one run and ran on the next is a difference it must name.
- **Slice 6:** the review of this plan's draft sentences and of R635's statement; the bulk publish door, which publishes packages whose gates are derived then.
- **Milestone 41:** History's words for `not_needed` and `alwaysRun` (R25); the Editor's preview (#1558), which calls `GateDeriver`; whether a state read in a gate is rewritten to the flow's decision (R642 is for Milestone 40).
- **Every later plan** writes `alwaysRun` on a new node, in its own files and in the hand-edit folders (R579), and repeats step 56's comparison by hand on a hand-written `if`.

## Verification (end to end)

1. The build, the suite and the browser suite are green on each pushed head; `V31FrozenTests` passes with its hash unchanged.
2. `GateDeriverTests`, `LoopNeedsTests`, `GateFormTests`, `AlwaysRunTests`, `GateResolveTests`, `GateRunTests` and `RewriterTests.Gates` pass; `SentBytesTests` passes unchanged.
3. `scripts/migrate-workflow-package.cs --to 32 --hand-edits` on `edge-gated-leaf`, then `check-workflow-package-v32.cs`, exits 0, and its `resolve.json` gates are the worked example's.
4. The owner's, on dev: Owner action 2.

## Not verified while planning (the builder reports, and stops where noted)

- **The 32-shape fixtures.** Every derived number here is on 31's shape with text-search reads. The real scope tree may find a read the search missed; Task 4's rule says what is a block.
- **Whether the copied check's stages can be called one by one at 32** as `GateGraph.ForRewriter` needs (the type step, the resolve step, `Readable`), after plans 13 to 24 changed them. If not, a **block** (see *The rewriter*).
- **How many of the nine removals survive `GateGraph.Unknown`.** Several of the four packages hold a classifier whose `question` step 47b left empty; if its refusal makes its body not known, step 56 compares nothing in that package and the removals are made by hand after the hand edits. The count is reported.
- **Where a function's inner entries are written in `resolve.json`,** which is where an inner `gate` goes. No fixture has a function; the test is on a hand-made package.
- **Whether anything outside the engine switches on the graph's edge kinds** (the Web's diagram, a script). If so, the kind `needs` is a **block** until it is handled.
- **Part 03 § 12's depth bound for a rule** is `jsonDepth`, 32 levels for any JSON value in a file (read, part 03 § 12, the bounds table); the evaluator declines a rule deeper than 64. This plan counts a gate from its own root. **Not checked:** whether `resolve.json` as a whole is held to `jsonDepth`; if it is, a `needs` near the bound could put the file over it, and the builder says so.
- **A need that fails in N's frame and not in the reader's own** (R903's last case): nothing reports it, and no log line or notice is written (R930). The node has only run more than needed.
- **The run properties on a fixture's scenario.** They are held here on snapshot runs, edge tests and the example package (R940). A fixture's scenario first runs at 32 in `plan-39`, which calls `GateProperties` on each; a violation found there is that plan's **block**.
- **A gate of `false`.** An empty folder gives a reader the need `false` (row 9), and a node whose every reader needs `false` gets `gate.rule` `false`: it publishes, never runs, and is listed in the report as any node with a derived half. That cost is ruled to stand (R968). The normal form rewrites nothing for a literal `false`. Not checked: whether the copied checker takes a bare `false` as a rule; if it refuses one, that is a **block**. On no fixture.
- **A folder expansion with an item condition** is on no fixture: of the six reads through a folder loop to a node outside, none has a condition that reads the item (the fourth reader's deriver). It is proved on hand-made packages only.
- **A node that reads its own earlier pass, and a reader with an own `if` reached only through an earlier pass:** the fixtures' two cases all have `null` needs, so R954's rules are proved on hand-made packages.
- **The inward carry and R630's second pass** are on no fixture; both are proved on hand-made packages only.
- **A check loop's body leaf whose rule reads `item.value` of `check.<l>.items`** is refused (R925, built in `plan-36`); nothing here depends on it.
- **Whether `plan-19`'s hand-written nodes get a gate that skips a `retrieve` or `detect`.** The folders do not exist.
- **How a package's own test treats an unnamed decision today** (D10). If 31's `expect.decisions` is exact, D10 needs the copied harness changed; say so in the pull request.
- **Production packages** were not read: how many nodes nothing reads, how many R15 refusals, and what step 56 removes there.
- Not read in full: parts 02, 04 and 07; part 06 beyond §§ 7 and 13; `producers.md`, `macros-round.md`, `names.md`, `migration-round.md`, `package-questions.md` and `open-decisions-proposals.md`, read through the design parts' citations; the Web.

## Revisions (2026-12-26, after the owner's rulings and the independent review)

| Source | Change |
|---|---|
| R627, R628 | The area is three plans; this is the second, with step 38's `alwaysRun` half |
| R630; finding 2 | Written in full: what a term is, how far it reaches, when it runs, the circle check over reads and `needs` edges, the fixed order |
| R631, R641, R645; findings 5 and 23 | Three coarse cases as rows 10 and 14 and in the lift's table; nothing is refused for them |
| R635, R636 | The statement in the report and the documents; the counts, with the reviewer's numbers as expected values |
| R640, R642; findings 9 and 18 | The own `if` first, said in the record's document; a state read kept and counted; the false sentence "a gate never waits for a flow node" removed |
| R643; findings 12 and 16 | The normal form, reader-first removal with each feeding the next; expected 9 removed and 49 left |
| R644 | A depth bound beside the node bound |
| Finding 1 | Readers come from the scope tree and `SourceDerived`'s vertices, placement rules included; row 5 added |
| Finding 3 | A reader with `alwaysRun` has a derived half of `null` |
| Finding 4 | The lift is split by frame; two tests |
| Finding 7 | Steps 56 to 59 run after the formatting step |
| Finding 8 | Nothing is added to `requires.operations`; the test is reversed |
| Finding 11 | `SourceShapes.cs` and `StoredOrder.cs` are edited only in the switch task |
| Finding 13 | What the deriver needs, what step 56 writes when it cannot compare, and the comparison by hand on hand-edit files |
| Finding 14 | Numbers are stated with their shape and are in data files, not test names |
| Finding 15 | Rows 15 and 16 and three tests for functions |
| Finding 17 | The `not_needed` render and browser test is in this plan's switch; `expect.decisions` is D10 |
| Finding 18 | The derived half is built by the runner (D5); two draft sentences; the record's members in slice 4 as a decision (D6); no patient text |
| Finding 19 | `needs` edges are not reads, and are in the circle check |
| Findings 20 to 22 | Rows 4 and 5 and the lift say where they are coarser by choice (D9) |
| Findings 27 and 28 | An empty folder gives `false`; #1547's "gains a new reader" test added |
| Finding 29 | `Derive`'s signature takes the scope tree and the vertices; plan 26 adds an overload and changes none (replaced on 2026-12-27 by the read model, below) |
| The unruled choices | A derived rule's three exemptions stated; `needs` edges with their two rules |
| A worked derivation | `edge-gated-leaf`, node by node, with a data file a builder's deriver is tested against |

**Ruled after the revision (2026-12-26):** when a circle could form, gates are fixed readers first, ties by key, each new gate tested against those already fixed, and the gate fixed last loses its term (R647); the derived half is not stored in `resolve.json`, and the runner builds it from `readers` with publish's own function (R648); a package's own test still passes when a `needed` decision it did not name appears, and the builder reads how the copied harness compares decisions first and stops if it compares the whole list (R649).

## Revisions (2026-12-27, after the second independent read)

| Source | Change |
|---|---|
| Finding 1; R175 | The clause that gave `nothing_to_run` to a `case` matching no branch with no `else` is deleted: it fails the node, as at 31. A fact row and a test hold it |
| Finding 2; R849 | `GateGraph`, a public read model, with its exact shape; `Derive` takes it. Where step 56 gets a `Resolution` and template reads for a package that does not publish; what it does where a body is not known; a block if the stages cannot be called |
| Finding 5 | *Review Focus* 1 is three tests: the first property, one for a decided own `if` (R640), and one showing both can fail |
| Finding 6 | The worked example has a second table on the raised shape (`problem_loop_text`), and the data file holds that shape |
| Finding 7 | The fact about `pass.previous` is corrected: two fixtures read it inside a part. A fixture test for rows 5 and 14 |
| Finding 12 | "Whether a `some` gate's inner rule may read outside values and `item.parent`" is no longer listed as unverified: `plan-20-list-operations.md`, D2 and D3, settle it |
| R848, R864 | Nothing here: step 54's place is `plan-24`'s, step 51's is `plan-26`'s. Steps 56 to 59 stay after step 46 |
| R876 | Ruled: in a package with a file whose body cannot be read until its hand edits are made, step 56 removes no `if`; the builder repeats the comparison by hand after the hand edits, as a step, and lists each result in the pull request |

## Revisions (2026-12-27, after the third independent read)

| Source | Change |
|---|---|
| Finding 1 | A need carried inwards across a `for` gains one `parent` for each loop crossed (rows 6, 12, 14); a test on a nested loop, in the deriver and in a run; the example package holds the shape |
| Finding 2 | The runner evaluates no need on an entry with `alwaysRun`; a run test. A reader with no derivable need is listed with `"needs": null` (D12) |
| Finding 3 | R630 runs a second time, on the `some` a lift or a coarse gate adds; two tests on the A-from-N shape |
| Finding 4 | The fact "no stored scenario has a `not_needed` row" is withdrawn: nine loops are skipped whole where their one reader's `if` is false. The loops are named; *What moves* lists them, in a data file; a row change outside the list is a block; the tests that pin such rows are named as turning. No call changes |
| Finding 5; R903 | A reader's need that fails to evaluate counts as holding; the failure is the reader's row's (D13). The test `ANeedsRuleThatFails_FailsTheNode` is replaced |
| Finding 6 | A folder loop's two refusals (`item.content`, a node inside the loop) and their coarse case are stated, with tests |
| Finding 9 | The sentence for a rule that fails to evaluate is cited as 31 part 03 § 11.3 |
| Finding 13 | The fact about `pass.previous` names both reads; the hand-made unraised fixture has a path and a creating task; `ForRewriter` is `null` when the parser gives no package; the depth bound is counted from the gate's own root |
| The preamble | R876 and the third read are named |
| R930 | Ruled after the revision: a reader with no derivable need is written `"needs": null`; a need that fails only in the node's frame writes no log line |

## Revisions (2026-12-28, after the fourth independent read)

| Source | Change |
|---|---|
| Finding 1; R940 | The two run properties, `TheFixtures_MakeTheSameCalls_AfterStep56` and `rows-that-change.json` are over each publishing fixture's snapshot run, the nine edge tests and the example package, not "every scenario"; the file is keyed by run. The properties are a helper, `GateProperties`, that `plan-39` runs again over its 25 scenarios (D15) |
| Finding 2; R954 | Reads of an earlier pass: `GateGraph` fills the read's `Key`; a node is never its own reader; a reader reached only through such a read gives its own `if`; the reads are out of the order and the circle check and in R630's "depends" (D14). Row 14, the order paragraph, the fixture test and five new tests follow |
| Finding 4 | Task 1 names `alwaysRun` on a `resolve.json` entry, whose definition is closed |
| Finding 5 | Four facts corrected to the fourth reader's deriver: R630 is needed by 3 nodes under this plan's rule (not 12); the largest gate is 11 expression nodes and 7 levels (not 32 and 11); of the 14 gates that read a node, the 13 old waits are split 5 and 8, with four loops whose row now opens later; the four placement-rule nodes are of the 22 that publish, ten over all 25. No gate changes |
| Finding 6 | The two fixture tests of the switch are over the 22 that publish; the `pass.previous` test says which graph each fixture has and what it shows |
| Finding 7 | In a folder expansion a conjunct that reads no item is written once, outside the `or`; a test. The expansion with an item condition is listed as on no fixture |
| Finding 8 (a guess) | A gate of `false` is listed under *Not verified*, with a block if the checker refuses a bare `false` |
| Finding 11 | Two stale sentences: R930 rules the silent case, and R925 the check loop's leaf |
| Finding 14; R877 | A job on a 32 package published before this switch, whose entries hold no `gate`, is refused at its start; publishing again is in Owner action 2 (D16); a test |
| The preamble and the Spec line | The fourth read, R877, R918, R925, R940 and R954 are named |
| Cross-plan pass after the fourth read (2026-12-28) | Step 38's `alwaysRun` half has one place, beside its `if` half; the hand-made `edge-gated-leaf-unraised` folder is read through the source reader, and `plan-27` and `plan-29` keep it valid |
| R968, R969 | A gate of `false` for an empty folder is a ruled cost; whether the checker takes a bare `false` stays not verified, with its block. A reader that reaches a node through an earlier pass and through this pass follows the ordinary row: ruled (D14) |

## Revisions (2027-01-02, after the fifth read)

| Source | Change |
|---|---|
| R1012 | The area id is `13b`: the branch, the issue's title and the two commands of Owner action 1. The note that the branch name is not checked against factoryctl is gone |
| Finding 25-1 | Task 4 Step 2 names the third kind of difference from `step56.json`, a body not known, which gives "not compared" and is made by hand in Task 5; Task 5's *Modify* line names the new hand-edit file such a removal needs |
| Finding 25-2 | `plan-24`'s `EveryRaisedFlowNode_HasAnIf` is no longer listed as turning: step 56 writes `"if": null` and removes leaves only |
| The report on plans 20 to 22, outside its group | Task 5 names `plan-03`'s `TheStepList_EndsWithTheDerivedStep_59a_59b_AndTheWrite` among the tests it turns, after `plan-21` turned it first, with what it asserts afterwards |
| The coordinating agent's note from the revisers of plans 20 to 22 | Step 38's `alwaysRun` half is registered directly after its `if` half, between step 42 and step 40, as part 09 § 5's one order has it; `AlwaysRunStep.Number` is `"38"`; one test holds both places, and `plan-20`'s and `plan-22`'s step-list tests pass unchanged |
| Finding 26-6 | A note in *Review Focus* 1, D15 and Task 2: `plan-26`, Task 5, makes one change to `GateProperties`, the offer read of a generated classifier left out of the first property |
| The report on plans 39 to 42, finding 39-5 | Task 5 says what `plan-39` adds to `rows-that-change.json`: each `not_needed` row of a scenario run, held to the expected kinds |
