# specVersion 32 every flow node's own `if`, and the unwrap of a one-child wrapper Implementation Plan (Milestone 40, area 13, first pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 13 in one plan. The owner ruled its twelve open points (R627 to R638), and R627 cut the area into three pull requests; this is the first. An independent reviewer, who did not write the draft, then read it against the sources, wrote its own gate deriver and ran it over all 25 fixtures; its findings are applied, and the owner's rulings R639 to R646 are in place of the points it raised. The section *Revisions* at the end lists what changed.

## Context

Area 13 is slice 4 (#1608): gates derived at publish, and the generated classifier (`milestone-size.md`). It is three pull requests (R627), built after area 12:

| Pull request | Plan | Holds | Issue | Rewriter steps |
|---|---|---|---|---|
| first | **this plan** | every flow node's own `if`; the unwrap of a one-child `if` wrapper | #1592 | 38 (the `if` half), 54, 55 |
| second | `plan-25-derived-gates.md` | the gate publish derives; `alwaysRun`; why a node was skipped | #1547 | 38 (the `alwaysRun` half), 56, 58, 58a, 59 |
| third | `plan-26-generated-classifier.md` | a macro's `classifier` struct and the classifier publish generates | #1534 | 50 to 53a, 47b again |

**Not this plan's:** the derived gate and `alwaysRun` (plan 25); a macro's classifier (plan 26); `prompt.markers` and the marker work on macros (area 14; steps 45, 48, 49); History's words for a skipped node (Milestone 41, R25).

The build is run by factoryctl as area 13 of build `m40`, into `m40-build`. This plan's branch is written as `m40-area-13`; the name is not checked against factoryctl. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a `for`, `while`, `if`, `case` or `call` node can be skipped by an `if` of its own, as a leaf can, so an author no longer wraps one node in an `if` node to gate it; the rewriter unwraps the wrappers 31 needed.

**Architecture:** only `V32` code changes, and no shared file. The reader, the scope tree and the runner learn a flow node's `if` behind one parameter, `flowIf`, which is off until the switch task. The static tables `V32/SourceShapes.cs` and `V32/Format/StoredOrder.cs` are edited only in the switch task, because `plan-21-formatter.md`'s `StoredOrderTests.TheOrders_MatchTheSchemas` reads the pinned schemas; before the switch a test passes the new member to the parser as a shape overlay, as `plan-23-classifiers-and-null.md` did. The rewriter's three steps are written and tested on their own, then wired in the switch with the pin and the goldens (R331, R332).

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/05-loops-functions-gates.md` §§ 1, 5 and 8; `01-files-and-members.md` § 6.3; `08-record-and-patient-data.md` § 5.5; `09-migration-and-switch.md` §§ 4.6 and 9.3 (steps 38, 54, 55); `gates.md`, rulings 1, 3 and 4; `design-rulings.md`, R120, R153, R168, R175, R331, R332, R579, R627 to R629, R637; `plan-02-renames.md` (D7, the step interface; lines 51 and 271, the site `condition`).

## Counted and read for this plan

Counted by the planner's script (`/home/factory/Projects/M40/scratch-area13/count.py`) and again by the reviewer's (`/home/factory/Projects/M40/scratch-area13-review/`), over the 25 fixtures of `tests/Fixtures/ByteEquivalence/migrated/` **in 31's shape**, with 31's hand edits laid over. Where a step runs the shape differs, and the second column says how.

| Fact | Where the step runs | Basis |
|---|---|---|
| 221 nodes; 55 flow nodes: 41 `for`, 2 `while`, 6 `if`, 6 `case` | Step 54 runs before step 38, so step 38 sees 49 flow nodes. `plan-19`'s hand-written loops are laid over after the rewriter and are edited by hand | counted |
| All 6 `if` flow nodes have one child and no `else`: 2 in `composer-sources`, 1 in `edge-no-branch`, 2 in `example-conditional-sections`, 1 in `example-problem-list`. No child's id clashes with a sibling; no child has an `if` of its own; four of the six sit inside a loop | the same six | counted twice |
| The wrappers are read from outside: two deliverables test `node.plan_gate.state` and place `node.plan_gate.content`; four loop bodies place the wrapper's `.content` through a `…_stripped` node | | read, the fixture files |
| A stub reply's text holds its row key, so an unwrap changes six stub replies and every prompt, render and document that places one | | read, `example-conditional-sections/tests/migration_snapshot.json`; `src/Consultologist.PackageFormat/WorkflowStubOutputs.cs:9-26` |
| `tests/Fixtures/ByteEquivalence/edge-tests/edge-no-branch.json` pins `node.plan_gate`, `node.plan_gate.plan_note` and the decision `node.plan_gate/if:self` | | read by the reviewer |
| At 31 an `if` flow node's decision is its `if`, recorded with the site `self`; a loop, a `while`, a `case` and a `call` have no `if` | | read, `V31/Run/PlanRunner.Flow.cs:333-352`; `PlanRunner.cs:347-376` |
| The renames plan already renamed the `if` kind's decision member to `condition`, and left flow nodes' own `if` to slice 4 | | read, `plan-02-renames.md`, lines 51 and 271 |
| No fixture defines a function or has a `call` | | counted |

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
| A `for`, `while`, `if`, `case` or `call` node, a check loop included | no `if` of its own | `if`, always written, `null` for always | `gates.md`, rulings 1 and 3; R629; part 07 § 1.4 |
| An `if` flow node's choice in the record | the site `self` | the site `condition`; `self` is a node's own `if` only | R175; D2 |
| A one-child `if` wrapper with no `else` | the way to gate one node | unwrapped by the rewriter | `gates.md`, ruling 4 |

- **Where `if` sits.** In a flow node's header after `format`, where a leaf has it. Its stored order is the schema's, which Task 1 writes.
- **A flow node whose `if` is false or `null` settles `skipped`** before it opens any body, with the printed rule as its reason, and opens no body row. Its `.value`, `.items`, `.content`, `.stopped`, `.passes` and `.history` read `null` (E50). A rule that fails to evaluate fails the node with part 03 § 11.3's sentence, as on a leaf.
- **Sites.** The decision of a flow node's own `if` has the site `self`. An `if` flow node's choice has the site `condition`, read from `condition`.
- **Typing.** A flow node with an `if` is a node that may not run, exactly as a leaf with one is: a reader guards it as at 31 (A11-009). A flow node whose `if` is `null` changes nothing.
- **Step 38, the `if` half:** `"if": null` on every flow node the rewriter sees (49 on the fixtures where it runs, after step 54).
- **Step 54** unwraps an `if` flow node with exactly one child in `then` and `"else": null`.
  - The child's file or folder moves up one level and keeps its id.
  - The child's `if` becomes the wrapper's own `if`, the wrapper's `condition` and the child's own `if`, joined by `and` in that order, leaving out each that is `null` (D3). On a migrated package the first is always `null`.
  - The parent's `nodes` list names the child where it named the wrapper; a `returns` that named the wrapper names the child.
  - Every read of the wrapper's key, and of the child's old key, **in a rule, a template and a reference string of the package's source** becomes the child's new key.
  - **Not rewritten:** a package's own test file gets a hand-edit notice naming each key (R153). The snapshot is regenerated by step 60, not rewritten.
  - The wrapper's `title` and `description` are dropped, and one notice names each unwrap.
- **Step 55** (R637). Where the child's id is already a sibling's, the rewriter unwraps nothing there and leaves the wrapper, with a hand-edit notice; the package still publishes. The agent then renames and unwraps by hand. No fixture has the case.
- **What changes for the six:** the wrapper's row and its `condition` decision go; the child's row key loses one segment (`node.standing_sections.applies.standing_draft:billing` becomes `node.standing_sections.standing_draft:billing`); the child's skip is by its own `if`, site `self`. A reader that tested `node.plan_gate.state` tests `node.draft_plan.state`, with the same values.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | Step 38 is split: the `if` half here, the `alwaysRun` half in plan 25. | R628 |
| D2 | **The record's site name changes in slice 4, not slice 5.** `plan-02-renames.md` D2 and R314 keep the record's names until slice 5; the site `condition` is needed here, because from this plan a flow node has two decisions that must not share a name. It follows `plan-22-leaves.md`, which added `leaves` to a row before slice 5. Storage stays 13, changing in place while 32 is a preview. | R175; `plan-22` |
| D3 | The unwrap joins the wrapper's own `if`, its `condition` and the child's `if`, in that order. | part 05 § 8 |
| D4 | A `call` node takes `if` as the other four flow kinds do. | R629 |
| D5 | Steps 54 and 55 run first among the steps that change which nodes exist, then step 38; all before `DerivedStep` and step 46. | A18; `plan-21`, D10 |
| D6 | The new sentences and notices are drafts until slice 6's review, each listed in the pull request. | K44; R339 |

## Owner actions (not tasks)

1. Approve this plan: `sudo factoryctl add plan …` under area 13.
2. Nothing is needed from the other agent, and nothing is read on dev for this pull request.

## Review Focus

1. **A skipped flow node that still opens body rows** → `FlowIfTests.AFlowNodeOfEachKind_WithAFalseIf_IsSkipped_AndOpensNoBodyRow` (Task 2).
2. **A reader left without a guard** → `FlowIfTests.AReaderOfAFlowNodeWithAnIf_NeedsAGuard_AndOfOneWithout_DoesNot` (Task 2).
3. **A read of an unwrapped path left behind** → `RewriterTests.Flow.EveryReadOfTheWrapper_AndOfTheChildsOldKey_IsRewritten`, and `NoHandEditFile_NamesAnUnwrappedPath` (Tasks 3 and 4).
4. **An unwrap that changes what runs** → `TheSixWrappers_AreGone_AndTheirChildrenRunAsBefore`: the same states and the same set of calls on every scenario (Task 4).
5. **Two nodes with one id** → `Step55_AClash_LeavesTheWrapper_WithAHandEditNotice` (Task 3).

---

### Task 1: The contracts, pushed and not pinned

**Files (`external/consultologist-package-format` and `external/consultologist-provenance`, on `m40-build`):** `v32/schemas/` for the five flow kinds (`if`); the `resolve` schema (a flow entry's `if`); the `record` schema (the decision site `condition`); `sentences.json` (a flow node's `if` that fails; the unwrap's notice, step 55's, and the notice for a test that names an unwrapped key); the hand-written valid and invalid instances; `conformance/stored-form/` (a flow header with `if`); `package-format-v32.md`; `provenance-record.md` (the site `condition`, and that `self` is a node's own `if`).

- [ ] **Step 1:** Edit; run the contract repository's check script; push. Do not move the pin. Index entries for any folder a later task creates are added in Task 4 with the export. Copy what Tasks 2 and 3 need into `tests/Fixtures/V32Gates/_contracts/`. Full suite unchanged. Commit and push.

### Task 2: The reader, the scope tree and the runner, behind a parameter

**Files:**
- Modify: `src/Consultologist.PackageFormat/V32/SourceParser.Flow.cs`, `SourceModel.cs`, `ScopeTree.cs` (a flow node with an `if` may not run), `ResolveCompiler.Entries.cs`, `Run/RunPlan.cs`, `Run/PlanRunner.cs`, `Run/PlanRunner.Flow.cs`, `Run/PlanRunner.Loops.cs`, `Run/PlanRunner.Calls.cs`; all behind the parameter `flowIf`, `false` until Task 4. **Not** `SourceShapes.cs` or `Format/StoredOrder.cs`: a test passes the member as a shape overlay.
- Create: `tests/V32Gates/FlowIfTests.cs`

**Interfaces:**
- Produces: `SourceFlow.If : JsonNode?` on each of the five flow kinds; `PlanEntry.If` set for a flow entry; the decision site constants `DecisionSite.Self` and `DecisionSite.Condition`.

- [ ] **Step 1:** Tests: *Review Focus* 1 and 2; `…WithANullResult_IsSkipped`; `ItsValueItemsContentStoppedPassesAndHistory_ReadNull` (E50); `AnIfNodesChoice_HasTheSiteCondition_AndItsOwnIf_TheSiteSelf`; `ACheckLoop_TakesAnIf`; `ACallNode_TakesAnIf` (R629), on a hand-made package; `AFlowIfThatFails_FailsTheNode`; `WithTheParameterOff_AFlowHeaderWithIf_IsRefused` (R168).
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 3: Steps 38 (the `if` half), 54 and 55, not wired

**Files:**
- Create: `src/Consultologist.PackageFormat/Migration32/FlowSteps.cs` (`FlowIfStep`, `UnwrapStep`; each an `IRewriterStep` over `RewriterPackage`, `plan-02-renames.md` D7); `tests/V32Renames/RewriterTests.Flow.cs`

- [ ] **Step 1:** Tests: `Step38_WritesIfNull_OnEveryFlowNode_AndOnNoLeaf`; `Step54_UnwrapsEveryOneChildWrapperOfTheFixtures_AndNoOther` (the six are named in a data file beside the test, not in its name); `AWrapperWithAnElse_OrTwoChildren_Stays`; `TheChildsIf_IsTheCondition_JoinedWithItsOwn` (D3); *Review Focus* 3's first, in a rule, a body, a `returns`, a `nodes` list and a reference string; `ATestThatNamesAnUnwrappedKey_GetsAHandEditNotice_AndIsNotRewritten` (R153); `AChildThatIsAFolder_MovesWhole`; *Review Focus* 5; `EachUnwrap_HasOneNotice`.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 4: The switch

**Files:**
- Modify: `V32/SourceShapes.cs` and `V32/Format/StoredOrder.cs` (the member, in the schema's order); `WorkflowPackageMigration31To32.cs` (D5); `flowIf` on; the pin; every inline test package with a flow node; `plan-19`'s hand-written loop headers (`<id>_lookup`), by hand, in the stored form; the E2E `Fixtures32.cs`; the 32 copy of `edge-tests/edge-no-branch.json` and any in-package test of the four packages that pins a wrapper's key or the decision id `…/if:self`, **by hand** (R153); `tests/V32Catalogue/sent-before.json`; goldens, snapshots, conformance
- Delete: `tests/Fixtures/V32Gates/_contracts/`

**Earlier plans' tests this task turns:**
- `plan-13-catalogues-and-using.md`'s `SentBytesTests`, for the four unwrapped packages only: each unwrapped child's stub reply holds its new row key, so its entry and the entry of whatever places it are replaced and listed. Every other package's entries pass unchanged.
- `plan-19`'s `EveryHandEditFolder_IsValidAtTheCurrent32` (the loop headers gain `if`).
- `plan-21`'s `StoredOrderTests.TheOrders_MatchTheSchemas` and its `stored-form` family.
- `plan-02`'s rewriter count tests, where one counts nodes or steps.
- Any test of plans 01 to 23 that names one of the six wrappers' keys, or the decision site `self` on an `if` node's choice. The builder lists each.

- [ ] **Step 1:** Failing tests: *Review Focus* 4; `NoHandEditFile_NamesAnUnwrappedPath`; `EveryRaisedFlowNode_HasAnIf`.
- [ ] **Step 2:** Move the pin; edit the two static tables; turn the parameter on; wire the steps; edit `plan-19`'s folders and the tests listed above. Regenerate, and read the diff against this list. **What moves:**
  - `if` on every flow header and flow entry;
  - six wrapper folders gone and six files moved; the parents' `nodes` lists and `returns`;
  - the six children's `if`, and the rewritten reads in `…_stripped` nodes' and deliverables' headers and bodies;
  - the row keys, the decisions (six `condition` decisions gone, six `self` decisions new) and the stub replies of the six;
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
- **Whether a V32 test reads `edge-tests/` or `scenarios/` of the 31 fixtures.** If one does, its 32 copy is what is edited; the 31 files are frozen.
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
