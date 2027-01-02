# specVersion 32 every flow node's own `if`, and the unwrap of a one-child wrapper Implementation Plan (Milestone 40, area 13, first pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 13 in one plan. The owner ruled its twelve open points (R627 to R638), and R627 cut the area into three pull requests; this is the first. An independent reviewer, who did not write the draft, then read it against the sources, wrote its own gate deriver and ran it over all 25 fixtures; its findings are applied, and the owner's rulings R639 to R646 are in place of the points it raised. The section *Revisions* at the end lists what changed. A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27; its findings are applied, and the owner ruled its points (R848, R849, R864, R876). A third independent reader read it the same day; its findings are applied. A fourth independent reader read it on 2026-12-28; its findings are applied, with the owner's ruling R940. **Changed 2027-01-02** after the fifth read (R1012): a `call` node has its `if` at 31 already; the places that wire a rule are listed; step 38's exact place; the file that holds the decision's site.

## Context

Area 13 is slice 4 (#1608): gates derived at publish, and the generated classifier (`milestone-size.md`). It is three pull requests (R627), built after area 12:

| Pull request | Plan | Holds | Issue | Rewriter steps |
|---|---|---|---|---|
| first | **this plan** | every flow node's own `if`; the unwrap of a one-child `if` wrapper | #1592 | 38 (the `if` half), 54, 55 |
| second | `plan-25-derived-gates.md` | the gate publish derives; `alwaysRun`; why a node was skipped | #1547 | 38 (the `alwaysRun` half), 56, 58, 58a, 59 |
| third | `plan-26-generated-classifier.md` | a macro's `classifier` struct and the classifier publish generates | #1534 | 50 to 53a, 47b again |

**Not this plan's:** the derived gate and `alwaysRun` (plan 25); a macro's classifier (plan 26); `prompt.markers` and the marker work on macros (area 14; steps 45, 48, 49); History's words for a skipped node (Milestone 41, R25).

The build is run by factoryctl as area `13` of build `m40`, on branch `m40-area-13`, into `m40-build`. It is the area's first plan and keeps the area's id; `plan-25` and `plan-26` take `13b` and `13c` (R1012). The issue is titled `M40 build, area 13: every flow node's own if, and the unwrap`. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a `for`, `while`, `if` or `case` node can be skipped by an `if` of its own, as a leaf and a `call` node already can, so an author no longer wraps one node in an `if` node to gate it; the rewriter unwraps the wrappers 31 needed.

**Architecture:** only `V32` code changes, and no shared file. The reader, the scope tree and the runner learn a flow node's `if` behind one parameter, `flowIf`, which is off until the switch task. The static tables `V32/SourceShapes.cs` and `V32/Format/StoredOrder.cs` are edited only in the switch task, because `plan-21-formatter.md`'s `StoredOrderTests.TheOrders_MatchTheSchemas` reads the pinned schemas; before the switch a test passes the new member to the parser as a shape overlay, as `plan-23-classifiers-and-null.md` did. The rewriter's three steps are written and tested on their own, then wired in the switch with the pin and the goldens (R331, R332).

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/05-loops-functions-gates.md` §§ 1, 5 and 8; `01-files-and-members.md` § 6.3; `08-record-and-patient-data.md` § 5.5; `09-migration-and-switch.md` §§ 4.6 and 9.3 (steps 38, 54, 55); `gates.md`, rulings 1, 3 and 4; `design-rulings.md`, R120, R153, R168, R175, R331, R332, R579, R627 to R629, R637, R848, R876, R940; `plan-02-renames.md` (D7, the step interface and the order; D8 and its Task 5, step 29a's `HeadingNodeStep`; row 11 of its renames table and its *Not in this plan*, the site `condition`). Also `design-rulings.md`, R963, R967, and R1012 (the fifth read).

## Counted and read for this plan

Counted by the planner's script (`/home/factory/Projects/M40/scratch-area13/count.py`) and again by the reviewer's (`/home/factory/Projects/M40/scratch-area13-review/`), over the 25 fixtures of `tests/Fixtures/ByteEquivalence/migrated/` **in 31's shape**, with 31's hand edits laid over. Where a step runs the shape differs, and the second column says how.

| Fact | Where the step runs | Basis |
|---|---|---|
| 221 nodes; 55 flow nodes: 41 `for`, 2 `while`, 6 `if`, 6 `case` | Step 54 runs before step 38, so step 38 sees 49 flow nodes. `plan-19`'s hand-written loops are laid over after the rewriter and are edited by hand | counted |
| All 6 `if` flow nodes have one child and no `else`: 2 in `composer-sources`, 1 in `edge-no-branch`, 2 in `example-conditional-sections`, 1 in `example-problem-list`. No child's id clashes with a sibling; no child has an `if` of its own; four of the six sit inside a loop | the same six | counted twice |
| The wrappers are read from outside: two deliverables test `node.plan_gate.state` and place `node.plan_gate.content`; four loop bodies place the wrapper's `.content` through a `…_stripped` node | | read, the fixture files |
| A stub reply's text holds its row key, so an unwrap changes six stub replies and every prompt, render and document that places one | | read, `example-conditional-sections/tests/migration_snapshot.json`; `src/Consultologist.PackageFormat/WorkflowStubOutputs.cs:9-26` |
| `tests/Fixtures/ByteEquivalence/edge-tests/edge-no-branch.json` pins `node.plan_gate`, `node.plan_gate.plan_note` and the decision `node.plan_gate/if:self` | | read by the reviewer |
| At 31 an `if` flow node's decision is its `if`, recorded with the site `self`; a loop, a `while` and a `case` have no `if` | | read, `V31/Run/PlanRunner.Flow.cs:333-352`; `PlanRunner.cs:347-376` |
| **A `call` is a leaf file and has an `if` already at 31:** its shape lists the member, its schema requires it, the runner decides it as a leaf's, and the scope tree counts it as a leaf | | read in the fifth read, `V31/SourceShapes.cs` (`NodeCall`); `external/consultologist-package-format/v31/schemas/node-call.schema.json` (`if` in `required`); `V31/Run/PlanRunner.Calls.cs` (`CallAsync` calls `GateAsync`); `V31/SourceParser.Nodes.cs` (`LeafKinds`); `V31/ScopeTree.Branches.cs` (`AlwaysValued`) |
| **At 31 a leaf's `if` is wired in many places besides the parser and the runner:** the rule is typed and held to the checker, it gives the vertex its `Conditions` (the order, the circle check, the flags), and it is read for functions, loops, `requires` and `AlwaysValued` | | read in the fifth read by a search for `Header["if"]` across `V31/`: `SourceExpressions.cs`, `SourceScopes.cs` (`CheckExpression`), `SourceDerived.Graph.cs`, `SourceResolve.Functions.cs`, `SourceResolve.Loops.cs`, `ResolveCompiler.Requires.cs`, `ResolveCompiler.Entries.cs`, `ScopeTree.Branches.cs`. The other hits are a text's, a deliverable's or a check's `if`, or a leaf's body, and a flow node has none of them |
| The renames plan already renamed the `if` kind's decision member to `condition`, and left flow nodes' own `if` to slice 4 | | read, `plan-02-renames.md`, row 11 of the renames table, and *Not in this plan* ("New values and members that are not renames") |
| No fixture defines a function or has a `call` | | counted |
| `plan-02`'s step 29a runs early, on 31's names: it adds `<loop id>_text` after a loop, with the loop's `if` copied (D8 changes what it writes where the loop has an `if`), and moves each read of the loop's `.content` to it | Step 54 runs before it (R848, D5) | read, `plan-02-renames.md`, D7, D8 and Task 5 (`HeadingNodeStep.cs`) |
| On 31's names an `if` flow node's condition is its member `if`; `plan-02`'s step 11 renames it `condition` later. A 31 loop, `while` or `case` has no `if` member | Step 54 reads the wrapper's `if` as its condition | read, `migrated/edge-no-branch/nodes/plan_gate/index.json`; `plan-02-renames.md`, row 11 of the renames table |
| 31 refuses two nodes of one id where one's folder path is a strict prefix of the other's (S01-002). So a child whose id equals a sibling of its wrapper cannot be in a 31 package that publishes. A node of the child's id **deeper, under another sibling folder,** is legal at 31 and becomes that refusal once the child moves up | | read, `V31/SourceScopes.cs:106-126` |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under the two `V31/` source folders or `external/…/v31/` changes; `tests/V31FrozenTests.cs` holds it.
- **Shared code is not changed by this plan.** A change the builder finds it needs there is a **block**.
- **32 stays a preview**, admitted only through `WorkflowPackages__PreviewSpecVersions`.
- **No member before its meaning** (R168): `alwaysRun` is not written by this plan (R628).
- **The rewriter never rewrites an author's test** (R153): where a step changes a key a package's own test names, the test gets a hand-edit notice. The fixtures' own tests are then edited by hand by the builder, in the switch task.
- **Every hand-written file is in the stored form** (`plan-21-formatter.md`; R596), and the hand-edit folders of `plan-19-concept-nodes-replaced.md` and `plan-23-classifiers-and-null.md` are edited by hand (R579).
- **Fictional inputs only.** Tests call no live service and no model. Commits are signed by the build user's key; nothing is merged, tagged, released or deployed by the session.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.

## What is built

| Thing | Before | After | Ruling |
|---|---|---|---|
| A `for`, `while`, `if` or `case` node, a check loop included | no `if` of its own | `if`, always written, `null` for always | `gates.md`, rulings 1 and 3; part 07 § 1.4 |
| A `call` node | an `if` of its own, as a leaf has | the same: it keeps the `if` it has at 31, and nothing is built for it | R629; D4 |
| An `if` flow node's choice in the record | the site `self` | the site `condition`; `self` is a node's own `if` only | R175; D2 |
| A one-child `if` wrapper with no `else` | the way to gate one node | unwrapped by the rewriter | `gates.md`, ruling 4 |

- **Where `if` sits.** In a flow node's header after `format`, where a leaf has it. Its stored order is the schema's, which Task 1 writes.
- **A flow node whose `if` is false or `null` settles `skipped`** before it opens any body, with the printed rule as its reason, and opens no body row. Its `.value`, `.items`, `.content`, `.stopped`, `.passes` and `.history` read `null` (E50). A rule that fails to evaluate fails the node with 31 part 03 § 11.3's sentence (the section of 31's design the copied code cites, `V31/Run/PlanRunner.cs:380`; in `design-32/03-rule-language.md` § 11.3 is the formatter's), as on a leaf.
- **Sites.** The decision of a flow node's own `if` has the site `self`. An `if` flow node's choice has the site `condition`, read from `condition`.
- **Typing.** A flow node with an `if` is a node that may not run, exactly as a leaf with one is: a reader guards it as at 31 (A11-009). A flow node whose `if` is `null` changes nothing.
- **Step 38, the `if` half:** `"if": null` on every flow node the rewriter sees (49 on the fixtures where it runs, after step 54). A `call` node is a leaf and is not touched. Its place in the step list is D5's.
- **Step 54** unwraps an `if` flow node with exactly one child in `then` and `"else": null`. **It runs on 31's names, before `plan-02`'s step 29a** (R848, D5): there the wrapper's condition is its member `if`, and `then.ret` names what it returns.
  - The child's file or folder moves up one level and keeps its id.
  - The child's `if` becomes the wrapper's own `if`, the wrapper's `condition` and the child's own `if`, joined by `and` in that order, leaving out each that is `null` (D3). On a migrated package the first is always `null`, and on 31's names the second is the wrapper's member `if`.
  - **A child that is a loop, a `while` or a `case`** has no `if` member at 31; step 54 writes one. **A `call` child has one, and it is joined as a leaf's is (D3); the author's `if` is never overwritten.** The steps after it carry the member untouched: step 29a writes it, with the state guard of D8, on the loop's `<loop id>_text` node (`plan-02`, D8 and Task 5; this plan's D8), step 11 renames `if` only on an `if` flow node, and step 38 writes `"if": null` only where no `if` is written.
  - **A wrapper inside a wrapper** is unwrapped innermost first.
  - **A child that is itself an `if` flow node and stays** (it has an `else`, or two children) cannot take an own `if` on 31's names, where its member `if` is its condition. Step 54 unwraps nothing there and leaves the wrapper, with a hand-edit notice; the agent unwraps by hand on 32's names. No fixture has the case.
  - The parent's `nodes` list names the child where it named the wrapper; a `returns` that named the wrapper names the child.
  - Every reference that **resolves to** the wrapper, or to the child, **in the scope where it is written**, in a rule, a template and a reference string of the package's source, becomes a reference to the child at its new place. A read is written by id in scope, not by rooted key: in the four loop bodies it is `node.applies.state` and `{{ node.applies.content }}` (`migrated/example-conditional-sections/nodes/standing_sections/applies_stripped.md`), where the rooted key is `node.standing_sections.applies`; a search for the rooted key finds only the two deliverables. The step therefore resolves each reference through the scope tree, with the reference rewriter `plan-02`'s step 5a uses for a renamed id, and does not match text.
  - **Not rewritten:** a package's own test file gets a hand-edit notice naming each key (R153). The snapshot is regenerated by step 60, not rewritten.
  - The wrapper's `title` and `description` are dropped, and one notice names each unwrap.
- **Step 55** (R637). Where the unwrap would give two nodes of one id that 32 refuses, the rewriter unwraps nothing there and leaves the wrapper, with a hand-edit notice; the package still publishes. The agent then renames and unwraps by hand. No fixture has the case. Two shapes:
  - **a cousin:** another node of the child's id in any folder below the wrapper's parent, outside the wrapper. It is legal at 31 and would be S01-002 after the unwrap. This is the shape a publishing 31 package can hold;
  - **a sibling of the wrapper** with the child's id. 31 already refuses it (S01-002), so it is met only in a package that does not publish; the step treats it the same way.
- **Why step 54 comes before step 29a (R848).** For a wrapper W around a loop L, a reader places `node.W.content`. With step 54 first, that read becomes `node.L.content`, L carries the unwrap's `if`, and step 29a then adds `L_text` with that `if` and the guard of D8, and moves the read to it: the headings are kept. In the other order step 29a would find no reader of L's `.content`, step 54 would then point the reader at `node.L.content`, which writes no heading at 32, and the document would lose its headings with no notice. No fixture has a wrapper around a loop (all six children are leaves); the case is tested on a hand-made package.
- **What changes for the six:** the wrapper's row and the decision of its choice go (its site is `self` until this switch); the child's row key loses one segment (`node.standing_sections.applies.standing_draft:billing` becomes `node.standing_sections.standing_draft:billing`); the child's skip is by its own `if`, site `self`. A reader that tested `node.plan_gate.state` tests `node.draft_plan.state`, with the same values.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | Step 38 is split: the `if` half here, the `alwaysRun` half in plan 25. | R628 |
| D2 | **The record's site name changes in slice 4, not slice 5.** `plan-02-renames.md` D2 and R314 keep the record's names until slice 5; the site `condition` is needed here, because from this plan a flow node has two decisions that must not share a name. It follows `plan-22-leaves.md`, which added `leaves` to a row before slice 5. Storage stays 13, changing in place while 32 is a preview. | R175; `plan-22` |
| D3 | The unwrap joins the wrapper's own `if`, its `condition` and the child's `if`, in that order. | part 05 § 8 |
| D4 | A `call` node keeps the `if` it has at 31: it is a leaf file, its `if` is a required member, and it is read from its header and decided as a leaf's, with `flowIf` on or off. Nothing is built for it; one test pins it. R629's "a `call` node takes an `if`, as every kind does" is true of 31 already. | R629; the fifth read, finding 24-2 |
| D5 | **Steps 54 and 55 run after `plan-02`'s step 5a and before its stage 2 steps (29, 28, 29b, 29a, 27, 30), on 31's names** (R848). Step 5a comes first so that step 55 judges ids as renamed. Step 38's `if` half runs after the renames, in 32's names, and writes `"if": null` only where none is written. **Its place in the step list is exact: immediately after step 42** (`plan-20`, D14) **and immediately before step 40** (`plan-22`, D6), which is its place in the one order of part 09 § 5, `… 37, 41; 42; 38 (both halves); 40; …` (R960, R962). `plan-25` registers the `alwaysRun` half directly after this half. `TheStepList_Runs38_After42_AndBefore40` holds it (Task 4). | A18; R848; R960, R962; `plan-02`, D7; `plan-21`, D10 |
| D6 | The new sentences and notices are drafts until slice 6's review, each listed in the pull request. | K44; R339 |
| D7 | A 32 package published on dev before this plan's switch holds flow entries with no `if` member. A job on it is refused at its start, with a draft sentence that says to publish the package again; a flow entry with no `if` is never run as "no condition". The refusal is written where the stored plan is read, `V32/Run/RunPlan.cs`, with `flowIf` on. Test, in Task 4 Step 1: `AStoredPlanWhoseFlowEntryHasNoIf_IsRefusedWhenThePlanIsLoaded`. | R877, R963 |
| D8 | **Step 29a writes the guard on a heading node whose loop carries an `if`** (R967). Where the loop a `<loop id>_text` node is added after has an `if` (at 31 only step 54's unwrap writes one on a loop), `HeadingNodeStep` writes the node's own `if` as the loop's `if` joined by `and` with `node.<loop id>.state === "completed"`, in 31's names, which the renames then carry. A loop with no `if` gets the node as `plan-02` writes it today. The step is `plan-02`'s (its Task 5); the branch is written here, in Task 3, since no loop has an `if` before step 54 exists. The template check is not changed to exempt the node. | R967; part 09 § 4.2, row 29a |

## Owner actions (not tasks)

1. Approve the plan once it is on `main`: `sudo factoryctl add area m40 13`, then `sudo factoryctl add plan m40 13 <this file's path>` (R1012: the first plan keeps the area's id). Create area 13's issue (`M40 build, area 13: every flow node's own if, and the unwrap`, label `m40-area`).
2. Nothing is needed from the other agent, and nothing is read on dev for this pull request.
3. After the merge, on dev: publish every 32 package again. A job on one published before this switch is refused at its start (R877, R963; D7).

## Review Focus

1. **A skipped flow node that still opens body rows** → `FlowIfTests.AFlowNodeOfEachKind_WithAFalseIf_IsSkipped_AndOpensNoBodyRow` (Task 2).
2. **A reader left without a guard** → `FlowIfTests.AReaderOfAFlowNodeWithAnIf_NeedsAGuard_AndOfOneWithout_DoesNot` (Task 2).
3. **A read of an unwrapped path left behind** → `RewriterTests.Flow.EveryReadOfTheWrapper_AndOfTheChildsOldKey_IsRewritten`, and `NoHandEditFile_NamesAnUnwrappedPath` (Tasks 3 and 4).
4. **An unwrap that changes what runs** → `TheSixWrappers_AreGone_AndTheirChildrenRunAsBefore`: the same states and the same set of calls **on every run that exists when this plan is built** (R940): the snapshot run of each of the four packages (`plan-03`, D7; all four publish), the edge test `edge-no-branch` in `tests/Fixtures/V32EdgeTests/`, and this plan's own `wrapped-loop-31`. No fixture scenario can be run at 32 before `plan-39` writes the 32 scenario files (R918), so none is run here; `plan-39` runs every fixture's scenario at 32, the four packages' among them (Task 4).
5. **Two nodes with one id** → `Step55_ACousinOfTheChildsId_LeavesTheWrapper_WithAHandEditNotice`, on a package that publishes at 31 and whose unwrap would be refused by S01-002; `Step55_ASiblingOfTheChildsId_LeavesTheWrapper` (Task 3).
6. **A document that loses its headings** → `Step54_ThenStep29a_OnAWrapperAroundALoop_KeepsTheHeadings` (Task 3) and `AWrappedLoop_RaisedAndRun_WritesTheHeadings31Wrote` (Task 4).

---

### Task 1: The contracts, pushed and not pinned

**Files (`external/consultologist-package-format` and `external/consultologist-provenance`, on `m40-build`):** in `v32/schemas/`, the four flow schemas `flow-for`, `flow-while`, `flow-if` and `flow-case` (`if`, required); `node-call` has it and is not edited; `resolve.schema.json` (a flow entry's `if`); `sentences.json` (a flow node's `if` that fails; the unwrap's notice, step 55's, and the notice for a test that names an unwrapped key; the draft sentence of D7's refusal, which says to publish the package again); the hand-written valid and invalid instances; `conformance/stored-form/` (a flow header with `if`); `package-format-v32.md`; `provenance-record.md` (the site `condition`, and that `self` is a node's own `if`). **There is no `record` schema:** `v31/schemas/` holds no `record.schema.json` and the provenance repository has no `schemas/` folder (read in the fifth read), so the decision's site is written in `provenance-record.md` alone. The passage is the table under "Which decisions, and their sites" (§ 6.5.2 at 31), and the same table in the section for the storage a 32 job writes, where `m40-build` holds one by then: the `self` row reads "a node's, check's, branch's, loop's or flow node's own header `if`", and a new row gives an `if` node's choice the site `condition`, owned by its row key.

- [ ] **Step 1:** Edit; run the contract repository's check script; push. Do not move the pin. Index entries for any folder a later task creates are added in Task 4 with the export. Copy what Tasks 2 and 3 need into `tests/Fixtures/V32Gates/_contracts/`. Full suite unchanged. Commit and push.

### Task 2: The reader, the scope tree and the runner, behind a parameter

**Files:**
- Modify: `src/Consultologist.PackageFormat/V32/SourceParser.Flow.cs`, `SourceModel.cs`, `ScopeTree.cs` (a flow node with an `if` may not run), `ResolveCompiler.Entries.cs`, `Run/RunPlan.cs`, `Run/PlanRunner.cs`, `Run/PlanRunner.Flow.cs`, `Run/PlanRunner.Loops.cs`; **and the V32 copies of each place that wires a leaf's `if` at 31, so that a flow node's `if` is typed, checked and ordered as a leaf's is:** `SourceExpressions.cs` (the rule is typed and held to the checker), `SourceScopes.cs` (`CheckExpression`), `SourceDerived.Graph.cs` (the vertex's `Conditions`: the order, the circle check, the flags), `SourceResolve.Functions.cs`, `SourceResolve.Loops.cs`, `ResolveCompiler.Requires.cs`, `ScopeTree.Branches.cs` (`AlwaysValued`: a flow node with an `if` is not always valued). The builder searches the V32 copy for `Header["if"]` and lists each file changed and each left alone, with the reason. All behind the parameter `flowIf`, `false` until Task 4. `Run/PlanRunner.Calls.cs` is not changed unless the builder finds it must be, and then says why (D4). **Not** `SourceShapes.cs` or `Format/StoredOrder.cs`: a test passes the member as a shape overlay.
- Create: `tests/V32Gates/FlowIfTests.cs`

**Interfaces:**
- Produces: `If : JsonNode?` on `SourceFor`, `SourceWhile`, `SourceIf` (beside `Condition`, `plan-02`'s name for its choice) and `SourceCase`; there is no type `SourceFlow`. A `call` is a `SourceLeaf` and its `if` is read from its header as today. `PlanEntry.If` set for a flow entry. `DecisionSite`, a new static class of two string constants, `Self` (`"self"`) and `Condition` (`"condition"`); 31 writes the string `"self"` inline.

- [ ] **Step 1:** Tests: *Review Focus* 1 and 2; `…WithANullResult_IsSkipped`; `ItsValueItemsContentStoppedPassesAndHistory_ReadNull` (E50); `AnIfNodesChoice_HasTheSiteCondition_AndItsOwnIf_TheSiteSelf`; `ACheckLoop_TakesAnIf`; `ACallNode_TakesAnIf` (R629), on a hand-made package, which pins what 31 already does, with `flowIf` on and with it off (D4); `AFlowIfThatFails_FailsTheNode`; `WithTheParameterOff_AFlowHeaderWithIf_IsRefused` (R168), for `for`, `while`, `if` and `case`; `AFlowNodesIf_ThatReadsANode_RunsAfterIt_AndIsInTheCircleCheck` (a loop whose `if` alone reads a node runs after that node settles, and two flow nodes whose `if`s read each other are refused as a circle); `AFlowNodesIf_IsHeldToTheChecker_AsALeafsIs` (an unknown path and an ill-typed rule are refused at publish; a `judgement` answer read bare is refused, `plan-23`); `AFlowNodesIf_ThatUsesAPackageFunction_IsInRequires`.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 3: Steps 38 (the `if` half), 54 and 55, not wired

**Files:**
- Modify: `src/Consultologist.PackageFormat/Migration32/HeadingNodeStep.cs` (`plan-02`'s step 29a: the guard of D8, R967)
- Create: `src/Consultologist.PackageFormat/Migration32/FlowSteps.cs` (`FlowIfStep`, whose `Number` is `"38"`, and `UnwrapStep`, whose `Number` is `"54"`; each an `IRewriterStep` over `RewriterPackage`, `plan-02-renames.md` D7. **`UnwrapStep` answers for step 55 too:** step 55 is the unwrap leaving a wrapper where the ids would clash, which is a branch of the same class, so no class carries `"55"` and the step list holds no step of that number. `plan-39`'s `step-numbers.json` holds `55` in `answeredBy` beside `54`); `tests/V32Renames/RewriterTests.Flow.cs`; a hand-made 31 package, fictional, `tests/Fixtures/V32Gates/wrapped-loop-31/`: one `if` wrapper with no `else` around a `for` over data that names an `itemLabel`, and a deliverable that places the wrapper's `.content`

- [ ] **Step 1:** Tests: `Step38_WritesIfNull_OnEveryFlowNode_AndOnNoLeaf`; `Step54_UnwrapsEveryOneChildWrapperOfTheFixtures_AndNoOther` (the six are named in a data file beside the test, not in its name); `AWrapperWithAnElse_OrTwoChildren_Stays`; `TheChildsIf_IsTheCondition_JoinedWithItsOwn` (D3); *Review Focus* 3's first, in a rule, a body, a `returns`, a `nodes` list and a reference string; `Step54_RewritesAReadWrittenByIdInScope_InALoopBody`, on the four `…_stripped` readers of the fixtures (each reads `node.applies.state` and `node.applies.content` beside the wrapper, and after the step reads the child by its id in the same scope); `ATestThatNamesAnUnwrappedKey_GetsAHandEditNotice_AndIsNotRewritten` (R153); `AChildThatIsAFolder_MovesWhole`; *Review Focus* 5, both; `EachUnwrap_HasOneNotice`; `AWrapperInsideAWrapper_IsUnwrappedInnermostFirst`; `AChildThatIsAnIfNodeThatStays_LeavesTheWrapper_WithAHandEditNotice`; `Step38_LeavesAnIfThatStep54Wrote`; *Review Focus* 6's first, which runs `UnwrapStep` and then `plan-02`'s `HeadingNodeStep` on `wrapped-loop-31` and asserts that the loop carries the wrapper's condition as its `if`, that `<loop id>_text` exists with the loop's `if` joined by `and` with `node.<loop id>.state === "completed"` (D8), and that the deliverable reads `node.<loop id>_text.content`; and `InTheOtherOrder_TheReadIsLeftOnTheLoop`, the same two steps reversed, which shows the fault the order prevents.
- [ ] **Step 1a (R967):** Tests, on `wrapped-loop-31/`: `Step29a_OnALoopWithAnIf_WritesTheLoopsIfAndTheStateGuard`; `Step29a_OnALoopWithNoIf_WritesTheNodeAsBefore` (every fixture's `<loop>_text` node is byte-equal to what `plan-02` wrote, since no fixture loop has an `if` when step 29a runs unless step 54 unwrapped onto it; the builder lists the fixtures where it did). Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 4: The switch

**Files:**
- Modify: `V32/SourceShapes.cs` and `V32/Format/StoredOrder.cs` (the member, in the schema's order); `WorkflowPackageMigration31To32.cs` (D5: 54 and 55 after 5a; step 38 directly after 42 and directly before 40); `Run/RunPlan.cs` (the refusal of D7, with `flowIf` on); `flowIf` on; the pin; every inline test package with a flow node; `plan-19`'s hand-written loop headers (`<id>_lookup`), by hand, in the stored form; the E2E `Fixtures32.cs`; `tests/Fixtures/V32EdgeTests/edge-no-branch.json`, the 32 copy `plan-17-quoted-and-evidence.md` makes (the original under `ByteEquivalence/edge-tests/` is read by 31's frozen test and is not edited), and any in-package test of the four packages that pins a wrapper's key or the decision id `…/if:self`, **by hand** (R153); `tests/V32Catalogue/sent-before.json`; goldens, snapshots, conformance
- Delete: `tests/Fixtures/V32Gates/_contracts/`

**Earlier plans' tests this task turns:**
- `plan-13-catalogues-and-using.md`'s `SentBytesTests`, for the four unwrapped packages only: each unwrapped child's stub reply holds its new row key, so its entry and the entry of whatever places it are replaced and listed. Every other package's entries pass unchanged.
- `plan-19`'s `EveryHandEditFolder_IsValidAtTheCurrent32` (the loop headers gain `if`).
- `plan-21`'s `StoredOrderTests.TheOrders_MatchTheSchemas` and its `stored-form` family.
- `plan-02`'s rewriter count tests, where one counts nodes or steps, and any test of its that pins the step order (D7), which gains one step after 5a: `UnwrapStep`, number `"54"`, which answers for 55.
- `plan-20`'s `TheStepList_Runs42_After41_AndBeforeTheDerivedStep` and `plan-22`'s `TheStepList_Runs40_After42_AndBeforeTheDerivedStep` hold an order and must pass **unchanged** with step 38 between 42 and 40. If one holds 40 to be the step directly after 42, it is rewritten to hold the order only, and listed.
- Any test of plans 01 to 23 that names one of the six wrappers' keys, or the decision site `self` on an `if` node's choice. The builder lists each.

- [ ] **Step 1:** Failing tests: *Review Focus* 4; *Review Focus* 6's second, which raises `wrapped-loop-31` through the whole rewriter, publishes it and runs it offline on a fictional input, and asserts that the document's text equals the text the 31 package gives on the same input; `TheStepList_Has54And55_After5a_AndBefore29`, which asserts that `UnwrapStep`, whose `Number` is `"54"` and which answers for 55, stands after step 5a and before step 29, and that no step of the list has the `Number` `"55"`; `TheStepList_Runs38_After42_AndBefore40` (D5), which asserts that `FlowIfStep`, whose `Number` is `"38"`, is the step directly after step 42 and stands before step 40; it holds no adjacency with 40, since `plan-25` registers `AlwaysRunStep` between; `AStoredPlanWhoseFlowEntryHasNoIf_IsRefusedWhenThePlanIsLoaded` (D7: a stored plan made with `flowIf` off is refused with the draft sentence when it is loaded with it on, and no entry of it runs); `NoHandEditFile_NamesAnUnwrappedPath`; `EveryRaisedFlowNode_HasAnIf`.
- [ ] **Step 2:** Move the pin; edit the two static tables; turn the parameter on; wire the steps; edit `plan-19`'s folders and the tests listed above. Regenerate, and read the diff against this list. **What moves:**
  - `if` on every flow header and flow entry;
  - six wrapper folders gone and six files moved; the parents' `nodes` lists and `returns`;
  - the six children's `if`, and the rewritten reads in `…_stripped` nodes' and deliverables' headers and bodies;
  - the row keys, the decisions (six wrapper decisions gone, site `self` until this switch; six `self` decisions of the children new; the site `condition` then appears on no fixture) and the stub replies of the six;
  - in the four packages, each prompt, render, output and document that places one of the six;
  - `graph.edges` and `graph.order`, and the diagram goldens (`dag.mmd`) of the four packages;
  - publish notes that count instances (six fewer rows);
  - `sourceHash`, `resolveHash` and `lockHash` of every package (every flow header changed).

  Anything else is a **block**. Export conformance with `CONFORMANCE_EXPORT_V32`, push, re-pin.
- [ ] **Step 3:** Full suite; `.github/scripts/run-e2e.sh`. Documents: `docs/customizable-workflow/package-format-v32/index.md`, `engine-v32.md`. Open the pull request into `m40-build`, listing every notice, every changed hash and every test edited by hand.

---

## Not in this plan, and carried

- **Plan 25:** `alwaysRun`, the derived gate, steps 56 to 59. An `if` an unwrap wrote is one of those step 56 compares.
- **Every later plan** writes `if` on a new flow node, in its own files and in the hand-edit folders (R579).
- **Milestone 41:** History's words for a skipped flow node (R25).

## Verification (end to end)

1. The build, the suite and the browser suite are green on each pushed head; `V31FrozenTests` passes with its hash unchanged.
2. `FlowIfTests` and `RewriterTests.Flow` pass; `SentBytesTests` differs only for the four packages, as listed.
3. `scripts/migrate-workflow-package.cs --to 32 --hand-edits` on `example-conditional-sections`, then `check-workflow-package-v32.cs`, exits 0.

## Not verified while planning (the builder reports, and stops where noted)

- **What 31 does with a flow node's rows when a parent settles it early.** The copied code decides; a difference from "opens no body row" is a **block**.
- **Whether any hand-edit file of `plan-19` or `plan-23` names a wrapper's path.** The folders do not exist yet; the test of Task 4 holds it.
- **How many inline test packages hold a flow node.**
- **Which V32 tests read the edge tests.** `plan-17` copies them to `tests/Fixtures/V32EdgeTests/` and points each reader there; this plan edits that copy. A V32 test found reading `scenarios/` of the 31 fixtures and needing an edit there is a **block**: those files are read by 31's tests.
- **Whether a stage 1 step of `plan-02` drops or refuses a member `if` on a 31-named loop, `while`, `case` or `call`.** `Step38_LeavesAnIfThatStep54Wrote` and the wrapped-loop tests hold it; a step that does is listed, and changing `plan-02`'s step is the builder's edit in `Migration32/`, not shared code.
- **Whether the guard R967 has step 29a write is the form 32's template check accepts** on a `<loop>_text` node whose loop may not run. It is the form 31's readers use and the fixtures' 41 guards have (`node.<id>.state === "completed"`; A11-009, `V31/Templates/DialectSentences.cs:351-357`). `AWrappedLoop_RaisedAndRun_WritesTheHeadings31Wrote` shows it. If 32's check refuses that node with the guard written, that is a **block**; the check is not changed to exempt the node (R967).
- **Production packages** were not read: how many wrappers they hold, and whether any clashes (step 55).

## Revisions (2026-12-26, after the owner's rulings and the independent review)

| Source | Change |
|---|---|
| R627 | The area is three plans; this is the first |
| R628, R629, R637 | Step 38's `if` half is here; a `call` node takes an `if`; a clashing unwrap is not made |
| Finding 6 (step 54 and tests) | A package's own test is not rewritten; it gets a hand-edit notice (R153). The snapshot is regenerated |
| Finding 11 | `SourceShapes.cs` and `StoredOrder.cs` are edited only in the switch task |
| Finding 14 | Counts are stated on the shape where each step runs, and are not in test names |
| Finding 17 | The switch names `edge-no-branch.json`, the diagram goldens, `graph.edges` and `graph.order`, the rewritten headers and the publish notes as moving; Task 1 names the `resolve` schema and `provenance-record.md` |
| Finding 18 | The site `condition` in slice 4 is a stated decision (D2) |
| Finding 29 | The steps are `IRewriterStep`s with named classes |

## Revisions (2026-12-27, after the second independent read)

| Source | Change |
|---|---|
| Finding 4; R848 | Step 54 (and 55) runs after step 5a and before step 29a, on 31's names; why, with a hand-made wrapped loop tested in both orders and run end to end. What step 54 writes on a child that has no `if` member at 31, and the one child it cannot unwrap there |
| Finding 10 | The edge test is edited in `tests/Fixtures/V32EdgeTests/`, which `plan-17` creates |
| Finding 11 | Step 55 covers a cousin of the child's id, the shape a publishing 31 package can hold; the sibling shape is kept as a second test |
| R876 | Ruled: a wrapper whose one child is itself an `if` node that stays is left, with a hand-edit notice (step 54) |

## Revisions (2026-12-27, after the third independent read)

| Source | Change |
|---|---|
| Finding 8 | Step 54 rewrites every reference that resolves to the wrapper or the child in the scope where it is written, through `plan-02`'s reference rewriter of step 5a; the four `…_stripped` readers read by id in scope, not by rooted key. A test holds it |
| Finding 9 | The sentence for a rule that fails to evaluate is cited as 31 part 03 § 11.3 |
| Finding 14 | The preamble and the Spec line name R876. The design's stale passages on a clashing id (part 05 § 8; part 09 § 4.8 and § 14.1) are the planning agent's to correct, not a builder's: R637 rules that the wrapper stays |

## Revisions (2026-12-28, after the fourth independent read)

| Source | Change |
|---|---|
| Finding 1; R940 | *Review Focus* 4's test runs over the four packages' snapshot runs, the edge test `edge-no-branch` and `wrapped-loop-31`, not "every scenario": no scenario can run at 32 before `plan-39` (R918) |
| Finding 12 (a guess) | Listed under *Not verified*, with a block: whether a `<loop>_text` node over a loop that may not run needs a guard at 32 (A11-009) |
| The common instruction, point 8 | `plan-02` is cited by decision, table row, task and section, never by line |
| The preamble and the Spec line | The fourth read and R940 are named |
| Cross-plan pass after the fourth read (2026-12-28) | R877 for a package published before this switch: refused at a job's start, never run as "no condition" (D7, Owner action 3, one test) |
| R963 | R877's refusal for a package published before this switch is ruled, not the pass's reading (D7, Owner action 3) |
| R967 | Step 29a writes the guard on a heading node whose loop carries an `if`: the loop's `if` and `node.<loop>.state === "completed"`. New D8, a change to `plan-02`'s `HeadingNodeStep.cs` in Task 3 with two tests; the *Not verified* line is now only whether 32's check accepts that form, and the check is never changed to exempt the node |

## Revisions (2027-01-02, after the fifth read)

| Source | Change |
|---|---|
| R1012 | The area's id is `13`, the first plan's: the branch, the issue's title and the two commands of Owner action 1 |
| Finding 24-1 | Task 2 lists the V32 copies of each place that wires a leaf's `if` at 31, with a fact row; three tests: a flow `if` that reads a node, one held to the checker, one that uses a package function |
| Finding 24-2 | A `call` node has its `if` at 31 already: the facts table, *What is built*, step 54's bullet on a child with no `if`, D4, Task 1 (four flow schemas) and Task 2 (`PlanRunner.Calls.cs` out of *Modify*; the two tests reworded) |
| Finding 24-3 | The heading test, step 54's bullet and *Why step 54 comes before step 29a* say what D8 has step 29a write, not a copied `if` |
| Finding 24-4 | D7's test is in Task 4 Step 1, its refusal in `Run/RunPlan.cs` in Task 4's *Modify* line, its draft sentence in Task 1 |
| Finding 24-5 | `If` is on `SourceFor`, `SourceWhile`, `SourceIf` and `SourceCase`; no `SourceFlow`; `DecisionSite` is a new class of two constants |
| Finding 24-6 | *What moves*: six wrapper decisions with the site `self` go |
| `report-31-34.md`, outside its group | Task 1: no `record` schema exists; the site is written in `provenance-record.md`, in the table under "Which decisions, and their sites" |
| The check of step numbers against `plan-39` | `UnwrapStep`'s `Number` is `"54"` and the class answers for step 55, which has no class of its own; said in Task 3's files, in `TheStepList_Has54And55_After5a_AndBefore29` and in the earlier tests Task 4 turns. Opened: part 09 § 5's order; `plan-39`, `step-numbers.json` and `TheStepList_IsTheOneOrder` |
| The revisers of plans 20 and 22; R960, R962 | D5: step 38 stands directly after step 42 and directly before step 40, with `TheStepList_Runs38_After42_AndBefore40`; the two earlier step-list tests are named as passing unchanged |
