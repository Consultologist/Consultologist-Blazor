# specVersion 32 a macro's `classifier` and the classifier publish generates Implementation Plan (Milestone 40, area 13, third pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 13 in one plan. The owner ruled its twelve open points (R627 to R638), and R627 cut the area into three pull requests; this is the third. An independent reviewer, who did not write the draft, then read it against the sources, wrote its own gate deriver and ran it over all 25 fixtures, and computed the stub answers this plan moves; its findings are applied, and the owner's rulings R639 to R646 are in place of the points it raised. The section *Revisions* at the end lists what changed. A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27; its findings are applied, and the owner ruled its points (R848, R849, R864).

## Context

Area 13 is slice 4 (#1608), in three pull requests (R627): `plan-24-flow-node-if.md`, `plan-25-derived-gates.md`, and **this plan** (#1534). This plan is built on plan 25: a generated classifier is gated by the derived gate.

| Holds | Issue | Rewriter steps |
|---|---|---|
| A macro's `classifier` struct, and the classifier publish generates from it | #1534 | 50, 51, 51a, 52, 53, 53a, and 47b again |

**Not this plan's:** `prompt.markers` on the struct, the placement forms and the marker wording (area 14; steps 45, 48, 49); a classifier node's own `question` and the four forms (`plan-23-classifiers-and-null.md`); the two example packages' questions (step 62, slice 6); a classifier for each placement of one macro (#1614); the switch that combines classifiers (P3, not built); a macro with a classifier inside a function (refused, R256, R272).

The build is run by factoryctl as area 13 of build `m40`, into `m40-build`. This plan's branch is written as `m40-area-13c`, the first third plan of one area; the name is not checked against factoryctl. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a macro may carry the question that decides whether it is offered, and publish makes the classifier that asks it, in each node that places the macro. The author no longer wires a `judgement` node by hand for one macro.

**Architecture:** only `V32` code changes, and no shared file. A generated classifier is an ordinary agent entry that publish adds beside the node that places the macro. It has no node file; its members come from the macro's struct. The macro's placement rule gains a read of its answer (R633), so the composer needs no new path. Its gate is plan 25's, with one more row (R639). The struct's reader and the generator are written behind one parameter, `macroClassifier`, which the switch task turns on with the pin and the goldens (R331, R332). The static tables `V32/SourceShapes.cs` and `V32/Format/StoredOrder.cs` are edited only in the switch task.

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/06-templates-and-macros.md` §§ 7, 10 and 13; `01-files-and-members.md` § 12.1 (**the table there is the source of the struct's stored order**; § 13.6's example in part 06 differs and is not followed); `05-loops-functions-gates.md` §§ 7.8 and 7.10, with R639's amendment; `08-record-and-patient-data.md` § 5.5; `09-migration-and-switch.md` §§ 4.7, 4.10 and 9.3 (steps 47b, 50 to 53a); `gates.md`, ruling 15; `design-rulings.md`, R17, R18, R33, R49, R68, R103, R135, R153, R168, R187, R256, R272, R281, R331, R332, R579, R604 to R626, R632 to R634, R638, R639, R646, R849, R864; `plan-23-classifiers-and-null.md`, read in full; `plan-25-derived-gates.md`.

## Counted and computed for this plan

Counted by the planner (`/home/factory/Projects/M40/scratch-area13/count.py`) and again by the reviewer (`/home/factory/Projects/M40/scratch-area13-review/macros.py`), over the 25 fixtures in 31's shape with 31's hand edits laid over.

| Fact | Basis |
|---|---|
| 39 macros; 24 have an `if` (2 of the 24 are 30-style strings, `counselling`, in the two refused packages) | counted twice |
| 9 macros are gated by a hand-wired `judgement` node, each by exactly one, each as `=== true`. **Six move** by step 51's rule: `follow_up` in `edge-missing-marker` and in `edge-unruled-whitespace`; `notes.red_flags` and `notes.safety_net` in `example-macros` and in `example-macros-warnings`. **Three stay** (R135): `house_style` in those two (placed through a snippet), and `letrozole_prescription_text` in `test/general` (its classifier node has an `if` of its own, R118; that alone keeps it) | counted twice |
| Four of the six are in the two packages that do not publish at 31 and are rewritten by hand in slice 6. **Two macros in two publishing packages get a generated classifier here** | counted; part 09, step 62 |
| All 9 classifier nodes have `failIfEmpty: null`, `ordered: false` and no parts | counted |
| Four of the six moving macros sit in a macro folder (`notes`), so their id has a dot. 31 already names a folder macro with its folder in its macro row id | counted; read, `V31/Templates/AgentTurn.cs:388` |
| A macro row has a `classifier` member at 31: the row key of the node its `if` reads, **only when that rule reads exactly one node** | read, `V31/Templates/AgentTurn.cs:386-429` |
| At 31 a macro's `if` is decided where the placing node composes its prompt, after its dependencies have settled | read, `V31/Run/PlanRunner.Placements.cs:20-49` |
| **A stub's answer is seeded by its row key.** `node.follow_up_applies` gives `answer: false`; `node.letter.follow_up` gives `answer: true`. So in both publishing packages the macro, not offered in the snapshot today, becomes offered | read, `src/Consultologist.PackageFormat/WorkflowStubOutputs.cs:9-26`; computed by the reviewer from 31's algorithm, not from a run |
| The generated classifier's prompt is byte-equal to the hand-wired node's after `plan-23`: the same body, R610's join, the same `using`, `judgement` version 3. Its `inputHash` is equal | computed by the reviewer |
| `tests/Fixtures/ByteEquivalence/edge-tests/edge-missing-marker.json` and `edge-unruled-whitespace.json` pin `outputs["node.follow_up_applies"]` and `expect.ran`. The first pins `answer: false` and expects the decision `node.letter/if:macro.follow_up` to be `false`; the second pins `answer: true`. `plan-17-quoted-and-evidence.md` copies the folder to `tests/Fixtures/V32EdgeTests/` and edits the copies; 31's frozen test reads the originals | read, the two files; `tests/V31Migration/EdgeCasePackagesTests.cs:45` |
| A macro is a `SourceText` (`Id`, `Path`, `Header` as a `JsonObject`, `Body`). `macros/` holds `SourceTextEntry` members: a `SourceSingleText` wrapping one `SourceText`, or a `SourceTextFolder` whose `Items` are `SourceText`s. A node's header is a `JsonObject` too; the copy has no typed record for `prompt` or `using` | read, `V31/SourceModel.cs:66-82`; `V31/SourceParser.Nodes.cs:129` |
| The copy's registries are `TypeRegistry` (the built-in names) and `PackageTypes`, whose `Formats` is a `FormatSet` | read, `V31/SourceCheck.cs:49-63`; `V31/FormatSet.cs:38`; `V31/SourceTypes.cs:13` |
| `=== true` is false on `null`, on `false`, and on a classifier that did not run, as today's macro `if` | read, part 03 § 5.1 |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** `tests/V31FrozenTests.cs` holds it.
- **Shared code is not changed by this plan.** `WorkflowStubOutputs` is shared and is not changed; the stub answers that flip are accepted (R646). A change the builder finds it needs in shared code is a **block**.
- **32 stays a preview**, admitted only through `WorkflowPackages__PreviewSpecVersions`.
- **No placeholder for a struct a later plan fills** (R168): the struct's `prompt` holds what an agent node's `prompt` holds when this is built (R634).
- **A rendered question is kept for life, so it holds no patient text** (R33). A macro's `question` is checked by `plan-23`'s `QuestionCheck`.
- **The rewriter never rewrites an author's test** (R153): where step 51 removes a node a package's own test names, the test gets a hand-edit notice.
- **Every hand-written file is in the stored form** (`plan-21-formatter.md`; R596), under its folder's `files/` (`plan-19-concept-nodes-replaced.md`, D4), and the hand-edit folders of `plan-19` and `plan-23` are edited by hand (R579).
- **Fictional inputs only.** Tests call no live service and no model. The session deploys no agent. Commits are signed by the build user's key; nothing is merged, tagged, released or deployed by the session.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.

## What is built

| Thing | Before | After | Ruling |
|---|---|---|---|
| A macro | `if`, `instruction`, a body | also `classifier`: `null`, or the struct of part 01 § 12.1 | P2; R68, R103 |
| A macro with a `classifier` | none | one generated `judgement` entry in each node that places it, with `generatedFrom` | `gates.md`, ruling 15; R187 |
| `resolve.json`, each node entry | | also `generatedFrom`: `{ "macro": "<id>" }` on a generated entry, `null` on every other | R187 |

### The struct

- **Members, in part 01 § 12.1's stored order:** `producer`, `format`, `using`, `body`, `question`, `prompt`, `onInvalid`, `onEmpty`, `onFailure`, `expect`. No other member.
- **`format`** is `judgement`, narrowed with `x-evidence` `none` or `quoted`, and nothing else (P8).
- **`prompt`** holds exactly what an agent node's `prompt` holds when this is built: `parts` and `ordered` (R634, as corrected by R651; no plan before area 14 writes `prompt.format`). Area 14's step 44 adds `format` and its step 45 turns `ordered` into `markers`, on both.
- **`expect.reproducible`** is per leaf (`plan-22-leaves.md`).
- **A `classifier` on a macro that no node places** is checked for shape and generates nothing (R638).

### What publish generates

For each node P that places macro M, where M has a `classifier`: **one agent entry.**

- **Its key** is `node.<P's path>.<M's id>`. A folder macro's id keeps its folder: `node.summary.notes.red_flags`. Two folders may hold one item id, and 31's macro row id already keeps the folder.
- **Its members** are the struct's. **Its `title` is the macro's** (R632), and its `description` is `null`.
- **Its own `if`** is the macro's `if`, joined by `and` with its folder's `if` where the folder has one. So a generated classifier with an `if` is a node that may not run; the one rule that reads it, the offer below, is the engine's and needs no guard (`plan-25`, the exemptions of a derived rule, which apply to the offer read too).
- **`generatedFrom`** is `{ "macro": "<M's id>" }`.
- **A macro placed twice in one node has one** (`gates.md`, ruling 15). It is listed in `graph.order` before P.
- **It has no node file.** Wherever the engine prepares an agent's turn from a node file, a generated entry takes its body, question and prompt from the macro's struct.

### Its gate (R639)

This adds one row to `plan-25`'s rule table:

| # | R, and how it reads N | `needs` |
|---|---|---|
| 17 | P, the placing node, of its generated classifier for M | P's whole gate, joined by `and` with the `or` of the `if`s above each placement of M in P (a part's, a snippet's, an outer macro's offer). P's whole gate alone when a placement sits in the body itself |

- So the classifier is not asked when P is skipped, nor when no placement of M can be reached, nor when the macro's own `if` is false (its own `if`).
- **A macro inside another macro's instruction** (P4): the `if` above the inner placement is the outer macro's offer rule, so the inner classifier waits for the outer answer. **32 refuses that nesting until area 14's second plan (A07-003), so it is built and tested there** (`plan-28-numbered-placements.md`; R652), not here. What this plan builds is an element of `IfsAbove` that can hold such a rule.
- What the classifier's body and question read are ordinary reads by a node, row 3 of `plan-25`'s table.

### The offer (R633)

- **M's placement rule in P** becomes the macro's `if` joined by `and` with `{ "===": [ <the generated entry's answer>, true ] }`, or that read alone when the macro's `if` is `null`. The macro is offered only on `true`; `false`, `null` and a classifier that did not run leave it unoffered.
- **How the read is spelled.** It is written by publish, in `resolve.json`'s placement rule only, never in the author's file. It names the generated entry by its key and is resolved in P's own frame: where P sits inside a loop, the classifier has one instance for each item, and the read reaches the instance of the same item, as a read of a sibling does.
- **The record shows one decision for the macro,** whose printed rule names the generated node.
- **The macro row's `classifier` member** holds the generated row's key. 31's code returns a key only when the rule reads exactly one node, so with R633 a macro whose own `if` reads another node would get `null`. The copy is changed: `Classifier` prefers the entry whose `generatedFrom.macro` is this macro and whose placing key is this node, and falls back to 31's rule for a hand-wired classifier.

### Checks

- **Its body** is checked at each placing node as a prompt body there: what P may read, `item` and `pass` of the loops around P. A read not available at a placement refuses that placement, naming the macro and the node. `profile.*` and a macro placement are refused in it (R49, E43). It may place a snippet and its own parts (R103).
- **Its question** is checked by `QuestionCheck` with the macro's `if` as the guard (R18), joined by `QuestionText.Join`, and recorded on its row (`plan-23`). A question that reads `item` makes every placement of M outside a loop over a snippet folder a refusal (M15).
- **It is a node like any other:** a row for each instance, retries, `leaves`, the four forms on its answer wherever an author reads it, the quote check when `quoted` (`plan-17`), the diagram, the call estimates (one call for each placing node, times the loops around it).
- **Refused:** a macro with a `classifier` placed inside a function, with R272's sentence.
- **A hand-wired classifier read by a macro's `if` stays allowed** (E46).

### The rewriter

| Step | What it does | On the fixtures |
|---|---|---|
| 51 | Moves a hand-wired classifier into its macro when **all** hold: its format is `judgement`; one macro's `if` reads its answer as `=== true`, as the whole `if` or one term of an `and` at its top; that `if` reads no other classifier; nothing else reads the node; the node's own `if` is `null`; exactly one node places the macro, in its body or a part; the classifier is that node's sibling. The node's file and its `nodes` entry go; the read is taken out of the macro's `if` (`null` when nothing is left). A notice names the move. The rewriter follows no snippet (R135) | 6 |
| 51a | The struct takes the node's `producer`, `format`, `using`, body, `prompt`, the three `on…` structs and `expect`, as the earlier steps wrote them | 6 |
| 47b | `"question": []` in the struct, the body left whole, a notice. **`plan-23`'s step 47b notice for the node file that step 51 removed is not written:** at this plan's switch step 47b moves to after step 51a (below), so it sees the struct, not the node | 6 |
| 50 | `"classifier": null` on every macro step 51 left | 33 |
| 52 | The agent writes the question and takes it off the body's last line (hand edit) | 2 here; 4 wait for step 62 |
| 53, 53a | A classifier that stays is left, with a notice saying why | 3 |

- **Where they run (R864):** after `plan-23`'s step 57c and before `DerivedStep`, so before the formatting step and before `plan-25`'s step 56. The order is 57, 57a, 57b, 57c, **51, 51a, 47b, 50, 53, 53a**.
  - **Step 47b moves.** `plan-23` registered it before step 57 (its line 251). This plan's switch moves that one registration to after step 51a, and the step then writes `"question": []` on every classifier node that is left and in every struct. Steps 57 to 57c read no `question`, so nothing else changes for them. Step 51 gains from running after step 57, which has already written a `!== false` read as `=== true`.
  - Part 09 § 5 lists step 51 in its first group, with step 54. R864 places it here; the design's text is corrected by the planning agent, not by a builder.
  - `plan-39-last-steps-and-proof.md`'s `step-order.json` follows this order.
- **A package's own test** that names the removed node, in `outputs` or in `expect`, gets a hand-edit notice naming the new key (R153; part 09 § 4.10). The rewriter does not re-key it.

### What changes in the two publishing packages

For `edge-missing-marker` and `edge-unruled-whitespace`:

- `nodes/follow_up_applies.md` goes; `macros/follow_up.md` gains the struct; the generated entry is `node.letter.follow_up`.
- **The classifier's prompt does not change:** its `inputHash` equals `follow_up_applies`'s after `plan-23`.
- **Its stub answer flips from `false` to `true`** (R646), since the stub is seeded by the row key. So in the regenerated snapshot the macro is offered: `node.letter`'s prompt gains the instruction, and its `inputHash`, its stub reply, its output and the deliverable that places it move. These are accepted and listed.
- **The two edge-test files are re-keyed by hand,** in `tests/Fixtures/V32EdgeTests/` (the 32 copies `plan-17` makes): `outputs["node.follow_up_applies"]` becomes `outputs["node.letter.follow_up"]` with the same pinned answer, and `expect.ran` names the new key. Their meaning does not change: `edge-missing-marker.json`, "reply-leaves-macro-out", still pins `answer: false` and still expects `node.letter/if:macro.follow_up` to be `false`, so the macro is not offered; `edge-unruled-whitespace.json` still pins `answer: true`. A pinned output overrides the stub, so the stub flip above does not reach these two tests.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The offer is written into the macro's placement rule in `resolve.json`. | R633 |
| D2 | The generated entry's `title` is the macro's. | R632 |
| D3 | A folder macro's generated key keeps the folder. | R187; `AgentTurn.cs:388`; the review |
| D4 | The struct's stored order is part 01 § 12.1's table. | part 01; the review |
| D5 | The macro row's `classifier` is found by `generatedFrom`, with 31's rule as the fallback. | the review; R187 |
| D6 | In-package tests gain nothing: a generated classifier is stubbed and pinned by its key. | K17; R187 |
| D7 | New sentences and notices are drafts until slice 6's review, each listed in the pull request. | K44; R339 |
| D8 | `example-macros` and `example-macros-warnings` stay refused: the rewriter moves four classifiers there and writes `"question": []`; step 62 writes the questions in slice 6. | part 09, step 62; `plan-23`, D6 |
| D9 | The switch is one task. | R331, R332 |

## Owner actions (not tasks)

1. Approve this plan: `sudo factoryctl add plan …` under area 13.
2. After the merge: on dev, read one job of `edge-missing-marker` on a fictional note where the macro is offered and one where it is not.
3. Nothing is needed from the other agent: the generated classifier is answered by the `judgement` agent of `plan-23`, and no agent version changes.

## Review Focus

1. **A classifier asked when its macro cannot be offered** → `GeneratedClassifierRunTests.WithTheMacrosIfFalse_NoCallIsMade`, `…WithThePlacingNodeSkipped_NoCallIsMade`, `…WithEveryPlacementsIfFalse_NoCallIsMade` (Task 5).
2. **A prompt that changes when a classifier only moved** → `Step51Tests.TheMovedClassifier_SendsTheSameBytes`: the generated entry's `inputHash` equals the removed node's recorded one, in both packages (Task 5).
3. **A macro offered on anything but `true`** → `TheMacro_IsOffered_OnlyOnTrue`, with `false`, `null` and a classifier that did not run (Task 5).
4. **Patient text in a question kept for life** → `MacroClassifierTests.AQuestion_IsHeldToQuestionCheck`, with a question that places an input and one that reads a snippet folder item whose body places one (Task 2).
5. **A classifier moved that should have stayed** → one test for each condition of step 51 that fails (Task 4).

---

### Task 1: The contracts, pushed and not pinned

**Files (`external/consultologist-package-format`, `external/consultologist-provenance`, on `m40-build`):** schemas `macro` (`classifier`) and `resolve` (`generatedFrom`; the placement rule's offer read); `sentences.json` (R272's sentence; a body read not available at a placement; M15's refusal; the notices of steps 51, 53 and 53a; the notice for a test that names a moved node); the hand-written instances, which gain `"classifier": null`; a `stored-form` pair for the struct; `conformance/gates/` gains a macro with a classifier; `package-format-v32.md`; `provenance-record.md` (a generated classifier's row, and the macro row's `classifier`).

- [ ] **Step 1:** Edit; run the check script; push. Do not move the pin. Copy what Tasks 2 to 4 need into `tests/Fixtures/V32Gates/_contracts/`. Full suite unchanged. Commit and push.

### Task 2: The struct's reader and checks, behind a parameter

**Files:**
- Modify: `V32/SourceParser.cs` (a macro's header), `SourceModel.cs`, `Templates/SourceTemplates.Macros.cs`; behind `macroClassifier`, `false` until Task 5. **Not** `SourceShapes.cs` or `Format/StoredOrder.cs` (a shape overlay in tests, as `plan-24`).
- Create: `src/Consultologist.PackageFormat/V32/MacroClassifiers.cs`; `tests/V32Source/MacroClassifierTests.cs`

**Interfaces:**
- Consumes: `Classifiers.IsClassifier(JsonNode? format, FormatSet formats)`, `QuestionCheck.Check`, `QuestionText.Join` (`plan-23`, Task 2); `FormatLeaves.Of` (`plan-22`); the copy's `SourceText`, `SourceSingleText`, `SourceTextFolder`, `ScopeTree`, `ScopeFrame`, `PackageTypes` and `TypeRegistry`, as they stand. **No member is added to the copy's model records:** a macro's `classifier` is read from its `SourceText.Header`, as every other header member is.
- Produces:
  - `MacroRef(string Id, SourceText Text, SourceTextFolder? Folder)`: one macro, single or a folder's item. `Id` is the id a placement names, the folder's id and a dot first for a folder item (`notes.red_flags`).
  - `MacroClassifiers.Macros(SourcePackage package) : IReadOnlyList<MacroRef>`, every macro of the package and of each function, in listed order.
  - `SourcePrompt(JsonArray? Parts, bool Ordered)`, with `SourcePrompt.Read(JsonObject? prompt) : SourcePrompt`. **It is defined here**, in `V32/SourcePrompt.cs`, as a typed view of a `prompt` object, read the same way from a node's header and from a struct. `plan-27-placement-forms.md` adds `Format` to it and `plan-29-marker-sentences.md` adds `Markers`; neither needs to create it.
  - `SourceClassifier(string Producer, JsonNode Format, JsonNode? Using, string Body, IReadOnlyList<string> Question, SourcePrompt Prompt, JsonNode OnInvalid, JsonNode OnEmpty, JsonNode OnFailure, JsonNode Expect)`. `Using` is the member as written, a `JsonNode`, checked by `plan-13-catalogues-and-using.md`'s own check of a node's `using`; this plan adds no type for it.
  - `MacroClassifiers.Read(SourceText macro) : SourceClassifier?`, from `macro.Header["classifier"]`; `null` when the member is `null`.
  - `MacroPlacing(string NodeKey, ScopeFrame Frame, IReadOnlyList<JsonNode?> IfsAbove, bool InBody, bool InFunction, bool InFolderLoop)`
  - `MacroClassifiers.Placings(SourcePackage package, ScopeTree scopes, string macroId) : IReadOnlyList<MacroPlacing>`
  - `MacroClassifiers.Check(MacroRef macro, SourceClassifier classifier, IReadOnlyList<MacroPlacing> placings, ScopeTree scopes, PackageTypes types, TypeRegistry registry) : IEnumerable<SourceRefusal>`

- [ ] **Step 1:** Tests: `Macros_ListsASingleMacro_AndEachItemOfAFolder_WithItsFolderInTheId`; `Read_OnAFolderItem_GivesItsStruct` (four of the six moving macros are folder items); `SourcePrompt_ReadsTheSameFromANodeHeaderAndAStruct`; `TheStruct_HasItsTenMembers_InPartOnesOrder_AndNoOther`; `AFormatOtherThanJudgement_IsRefused` (P8); `AnEmptyQuestion_IsRefused`; `AQuestionsNullableRead_NeedsAGuardInTheMacrosIf` (R18); *Review Focus* 4; `ProfileInTheBody_OrTheQuestion_IsRefused` (R49); `AMacroPlacedInTheBody_IsRefused` (E43); `APart_MayBePlacedInTheBody` (R103); `ABodyRead_NotAvailableAtOnePlacement_RefusesThatPlacement`; `AQuestionThatReadsItem_RefusesAPlacementOutsideAFolderLoop` (M15); `InsideAFunction_IsRefused_WithTheRuledSentence` (R272); `AMacroWithAClassifier_ThatNoNodePlaces_IsCheckedForShape_AndGeneratesNothing` (R638); `ThePromptHoldsPartsAndOrdered_AndNoFormat_AndNoMarkers` (R634, R651).
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 3: The generated entry and its gate, written and not called

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/Gates/GeneratedClassifiers.cs`; `tests/V32Gates/GeneratedClassifiersTests.cs`
- Modify: `V32/Gates/GateDeriver.cs`, `GateReaders.cs`, `GateNeeds.cs` (row 17; a generated classifier as a node)

**Interfaces:**
- Consumes: `GateDeriver.Derive(SourcePackage, GateGraph) : GateResult`, `GateGraph`, `GateForm` (`plan-25`, Task 2; R849).
- Produces:
  - `GeneratedClassifier(string Key, string PlacingKey, string MacroId, SourceClassifier Struct, string Title, JsonNode? If, JsonNode OfferRead, IReadOnlyList<JsonNode?> IfsAbove, bool PlacedInBody)`
  - `GeneratedClassifiers.For(SourcePackage package, ScopeTree scopes) : IReadOnlyList<GeneratedClassifier>`, over `MacroClassifiers.Macros`
  - `GateDeriver.Derive(SourcePackage package, GateGraph graph, IReadOnlyList<GeneratedClassifier> generated) : GateResult`, an overload; the two-argument form is unchanged and passes an empty list. A generated classifier is no entry of `GateGraph` (it has no node file); the deriver adds it from the list, with the reads of its body and question taken from the placing node's entry, where the copy's graph already puts a placed unit's reads.

- [ ] **Step 1:** Tests: `OneForEachMacroWithAClassifier_InEachNodeThatPlacesIt`; `ItsKey_IsThePlacingNodesKey_ADot_AndTheMacrosId`, and `AFolderMacro_KeepsItsFolderInTheKey` (D3); `ItsTitle_IsTheMacros` (R632); `ItsIf_IsTheMacrosIf_AndItsFoldersIf`; `ItsOneReader_IsThePlacingNode_WithItsGateAndTheOrOfTheIfsAbove` (R639), for a part, a snippet with an `if`, and `APlacementInTheBody_NeedsThePlacingNodesGateAlone`; `WithThePlacingNodeGated_TheClassifierIsGatedToo` (the case R281's words missed); `WhatItsBodyReads_IsAUse`, on a struct whose body reads a node that nothing else reads (if the copy's graph does not put a struct's body reads on the placing node, the test fails and the read is added in `GateReaders.cs`); `TheOfferRead_IsEqualsTrue_OnItsAnswer`; `TheOfferRead_IsNotHeldToTheNullGuard`.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 4: Steps 50 to 53a and 47b, and the hand edits, not wired

**Files:**
- Create: `src/Consultologist.PackageFormat/Migration32/MacroClassifierSteps.cs` (`MoveClassifierStep` for 51 and 51a, `MacroQuestionStep` for 47b, `ClassifierNullStep` for 50, `StayingClassifierNoticeStep` for 53 and 53a; each an `IRewriterStep`); `tests/V32Renames/RewriterTests.MacroClassifiers.cs`
- Create, under `tests/Fixtures/V32HandEdits/_macro_questions/<package>/files/` for `edge-missing-marker` and `edge-unruled-whitespace`: `macros/follow_up.md`, in the stored form, with the struct's `question` written and the question line and the blank line before it taken off its body; the `notices.json` entries as `{ file, text }`

- [ ] **Step 1:** Tests: `Step51_MovesEveryClassifierTheRuleNames_AndNoOther` (the six and the three are in a data file beside the test); *Review Focus* 5 (a second classifier, another reader, an `if` on the node, two placing nodes, a placement through a snippet, a read under an `or`, a read of `=== false`); `TheRead_IsTakenOutOfTheMacrosIf_AndWhatIsLeft_Stays`; `Step51a_CarriesTheNodesMembers`, with a node that has parts and an `onEmpty` sentence; `Step47b_WritesAnEmptyQuestion_InTheStruct_AndLeavesTheBody`, and `…WritesNoNoticeForTheRemovedNodeFile`, both run with the steps in the order 51, 51a, 47b; `Step51_AfterStep57_MovesAClassifierReadAsNotEqualFalse`; `Step50_WritesNull_OnEveryMacroLeft`; `Steps53_53a_WriteTheirNotices_ForEachThatStays`; `ATestThatNamesAMovedNode_GetsAHandEditNotice_AndIsNotRewritten` (R153); `RaisedFrom31_DoesNotReadTheMacroQuestionsFolder` (if it does, a **block**: the folder moves outside `V32HandEdits/`).
- [ ] **Step 2:** Implement and write the two hand edits. Full suite. Commit and push.

### Task 5: The switch

**Files:**
- Modify: `V32/SourceShapes.cs` and `V32/Format/StoredOrder.cs` (`classifier` and the struct, in the schema's order); `ResolveCompiler.Entries.cs` and `ResolveCompiler.Graph.cs` (the generated entries; `generatedFrom` on every entry; the placement rule's offer read); `V32/Templates/AgentTurn.cs` (`Classifier`, D5; a turn prepared from a struct); `V32/CallEstimates.cs`; `Run/RunPlan.cs`; `Diagram/`; `Harness/OfflineHost.cs` (a stub by the generated key); `src/Consultologist.Api/V32/` wherever an agent's turn is prepared from a node file (the builder lists each, as `plan-23` did); `WorkflowPackageMigration31To32.cs` (the steps, where *The rewriter* says; `plan-23`'s registration of step 47b moves to after step 51a); `macroClassifier` on; the pin; `tests/V32Catalogue/sent-before.json`; `tests/Fixtures/V32EdgeTests/edge-missing-marker.json` and `edge-unruled-whitespace.json`, **by hand**; goldens, snapshots, conformance
- Move: the two folders of `_macro_questions/` into `tests/Fixtures/V32HandEdits/<package>/`
- Delete: `plan-23`'s `files/nodes/follow_up_applies.md` from both hand-edit folders, with its `notices.json` entry replaced by the move's; `tests/Fixtures/V32Gates/_contracts/`; `tests/Fixtures/V32HandEdits/_macro_questions/`
- Create: `tests/V32Gates/GeneratedClassifierRunTests.cs`; an example package `tests/Fixtures/V32/macro-classifier/` (a macro with a `quoted` classifier; one placed in a part with an `if`; one whose own `if` reads another node; one in a placing node inside a loop; one inside a loop over a snippet folder whose question places `item.title`). A macro inside another macro's instruction is a member of `plan-28`'s example package, not this one (R652)

**Earlier plans' tests this task turns:**
- `plan-23`: `IsClassifier_OverTheFixturesAsRaised_Finds17` (six are structs now), `Step47b_WritesAnEmptyQuestion_OnThe17_AndLeavesEveryBody` (eleven nodes and six structs), any test of its that pins step 47b's place before step 57, `TheThreeJudgementNodesThatPublish_ResolveToVersion3` (one node and two generated entries), `EachOfTheTenPendingFolders_HasNoEmptyQuestion`, `TheThreeJudgementBodies_LoseOnlyTheirQuestionAndTheBlankLineBeforeIt` (two of its three files are deleted; the two macro files take their place), and `QuestionJoinTests.TheThreeJudgementNodes_SendTheSameBytes` (keyed by the old nodes; re-keyed to the generated entries, with the same bytes).
- `plan-17`: `TheNineJudgementNodes_StayGenerated_AndGetNoTrailingSchema` (nine source nodes become three nodes and six structs).
- `plan-13`: `SentBytesTests`, for the two packages only. The two classifiers' entries move to their new keys with **equal** `inputHash`; `node.letter`'s entry is replaced in both (the stub flip, R646). Any other changed entry is a **block**.
- `plan-01`: `APackageRefusedAt31_IsRefusedAt32_WithTheSameSentences` (the two example packages are refused for four structs and two nodes).
- `plan-19`'s `EveryHandEditFolder_IsValidAtTheCurrent32`; `plan-21`'s `StoredOrderTests.TheOrders_MatchTheSchemas` and its `stored-form` family.
- `plan-25`'s expected data file for step 56, where a moved node carried no `if` nothing changes; the builder confirms.

- [ ] **Step 1:** Failing tests: *Review Focus* 1 to 3; `TheMacroRowsClassifier_HoldsTheGeneratedRowsKey`, and `…WhenTheMacrosOwnIfReadsAnotherNode` (D5); `InALoop_ThereIsOneRowForEachItem_AndEachOfferReadsItsOwn`; `AQuotedClassifier_HasItsQuotesChecked`; `TheGeneratedRow_HoldsItsQuestion_ItsLeaves_AndTheMacrosTitle`; `AGeneratedEntry_HasNoNodeFile_AndItsTurnIsPreparedFromTheStruct`; `ItCounts_InTheCallEstimates`; `ATestStubsIt_ByItsKey`; `TheTwoEdgeTests_PassWithTheirPinsReKeyed`, which also asserts that in `edge-missing-marker` the macro is not offered and in `edge-unruled-whitespace` it is; `TheStepList_Runs51_51a_47b_After57c_AndBeforeTheDerivedStep`; `ARecordWithAGeneratedClassifiersRow_Opens` (render and browser; expected: no change to the Web, and a failure that needs one is a **block**).
- [ ] **Step 2:** Move the pin; edit the two static tables; turn the parameter on; wire; move the hand edits; re-key the two edge tests. Regenerate, and read the diff against this list. **What moves:**
  - `classifier` on every macro header (`null` on 33, a struct on 6);
  - `generatedFrom` on every entry;
  - in `edge-missing-marker` and `edge-unruled-whitespace`: one node gone and one entry added; the macro's placement rule; `graph.edges`, `graph.order` and the diagram; the classifier's row key and stub key, with its output hash (the answer is `true` where it was `false`); `node.letter`'s prompt, `inputHash`, stub reply and output; the deliverable that places `node.letter`; the macro row's `classifier` and `decisions`;
  - in `example-macros` and `example-macros-warnings`: the source files only (four structs, four node files gone); neither publishes;
  - `sourceHash`, `resolveHash` and `lockHash` of every package.

  Anything else is a **block**. Export conformance, push, re-pin.
- [ ] **Step 3:** Documents: `package-format-v32/index.md`, `engine-v32.md`. Full suite; `.github/scripts/run-e2e.sh`. Open the pull request into `m40-build`, listing every notice, the flipped stub answers and each prompt they changed.

---

## Not in this plan, and carried

- **Area 14:** `prompt.markers` on an agent node and on a classifier struct (step 45), the placement forms (48), the marker wording (49). **The two hand-written `macros/follow_up.md` files in `tests/Fixtures/V32HandEdits/` must be edited by hand there** (R579), with every other hand-edit file.
- **Area 15:** the rerun comparison sees a moved classifier as one row gone and one new, across a rerun that crosses this change; it must say so and not report a difference in the answer.
- **Slice 6:** step 62, which writes the four questions in the two example packages; the sentence review; the bulk publish door.
- **Milestone 41:** History's words for a generated classifier's row (R25); the Editor.
- **Later:** #1614, the combining switch (P3, K18), a macro with a classifier inside a function (R256).

## Verification (end to end)

1. The build, the suite and the browser suite are green on each pushed head; `V31FrozenTests` passes with its hash unchanged.
2. `MacroClassifierTests`, `GeneratedClassifiersTests`, `GeneratedClassifierRunTests` and `RewriterTests.MacroClassifiers` pass; `SentBytesTests` differs only for the two packages, as listed.
3. `scripts/migrate-workflow-package.cs --to 32 --hand-edits` on `edge-missing-marker`, then `check-workflow-package-v32.cs`, exits 0, and its `resolve.json` holds the entry `node.letter.follow_up` with `generatedFrom`.
4. The owner's, on dev: Owner action 2.

## Not verified while planning (the builder reports, and stops where noted)

- **The stub flip at 32.** It is computed from 31's algorithm in shared code, not from a run. If the regenerated snapshot shows the macro not offered, the list of what moves is shorter; that is reported, not a block.
- **What 31 does with a macro that nothing places.** R638 rules 32; the copied code may refuse or warn first. A refusal there is a **block**.
- **Whether the copied composer can decide a placement rule that reads an entry with no node file.** The offer read is an ordinary read of an entry; if the composer resolves reads through node files, the builder lists the change in the pull request.
- **Which V32 tests read the edge tests.** `plan-17` points each at `tests/Fixtures/V32EdgeTests/`; the copies there are what is edited.
- **Whether the copied derived graph puts a struct's body and question reads on the placing node.** It does so for a macro's instruction and body today; a struct is new. Task 3's `WhatItsBodyReads_IsAUse` decides, and says where the read is added if not.
- **Whether `plan-13`'s check of a node's `using` can be called on a `JsonNode` taken from a struct.** If it takes a node, the builder lists the change; it is in V32 code.
- **Production packages** were not read: how many hand-wired classifiers would move.
- Not read in full: parts 02, 03, 04 and 07; part 06 beyond §§ 7, 10 and 13; `producers.md` round 8 beyond a search; `macros-round.md`, `package-questions.md` and `open-decisions-proposals.md`, read through the design parts' citations; the Web.

## Revisions (2026-12-26, after the owner's rulings and the independent review)

| Source | Change |
|---|---|
| R627 | The area is three plans; this is the third |
| R632, R633, R634, R638 | The entry's `title`; the offer in the placement rule; the struct's `prompt`; an unplaced macro's classifier |
| R639 | The classifier's need is the placing node's whole gate joined with the `or` of the `if`s above; R281 is cited only as amended |
| R646; finding 6 | The stub flip is stated, with what it moves; the two edge tests are re-keyed by hand; step 51 does not rewrite a test (R153) |
| Finding 10 | The macro row's `classifier` is found by `generatedFrom`; the offer read's spelling and its resolution inside a loop are stated; two tests |
| Finding 11 | `SourceShapes.cs` and `StoredOrder.cs` are edited only in the switch task |
| Finding 14 | Counts are in data files, not test names |
| Finding 17 | The switch names the two `plan-23` tests and the `plan-17` test it turns, and the Api files that prepare a turn; the `not_needed` render test moved to plan 25 |
| Finding 24 | `letrozole_prescription_text` stays for one reason: its classifier node's own `if` |
| Finding 25 | The struct's order is part 01 § 12.1's table |
| Finding 26 | No stale step 47b notice; the two macro files carried to area 14; the rerun comparison carried to area 15 |
| Finding 27 | "A failed classifier" is out of the offer test: a failed node fails the job |
| Finding 29 | `MacroClassifiers.Check` has its full signature; a macro's type is the copy's `SourceTextEntry`; `Derive` gains an overload and changes none |
| The unruled choices | The folder is kept in the key (D3); the offer read shares a derived rule's exemptions |
| R651, R652 (2026-12-26, after area 14's draft and its independent review) | The struct's `prompt` holds `parts` and `ordered` before area 14, and the shape test is renamed `ThePromptHoldsPartsAndOrdered_AndNoFormat_AndNoMarkers`; the test `AnInnerMacro_WaitsForTheOuterAnswer` and the example package's macro inside a macro's instruction move to `plan-28-numbered-placements.md`, since that nesting is refused until then |
| R668 (2026-12-26) | The test `AMacroPlacedTwiceInOneNode_HasOne` is built in `plan-28`, Task 4: 32 refuses a macro placed twice in one node until that plan's switch, so it cannot be made through a package here |

## Revisions (2026-12-27, after the second independent read)

| Source | Change |
|---|---|
| Finding 3; R849 | Task 2's types fit the copy's model: a macro is a `SourceText`, reached through `MacroRef` for a single macro or a folder's item, and its struct is read from its header. `SourceUsing` and `FormatRegistry` are gone (`JsonNode`; `PackageTypes` and `TypeRegistry`). `SourcePrompt` is defined here, and plans 27 and 29 add to it. `Derive`'s overload takes `GateGraph` |
| Finding 8; R864 | The order is 57 to 57c, then 51, 51a, 47b, 50, 53, 53a; `plan-23`'s registration of step 47b moves to after 51a at this plan's switch; a test pins it |
| Finding 9 | `edge-missing-marker.json` pins `answer: false` and expects the macro not offered; the false sentence is corrected, and the re-keyed test asserts both files' outcomes |
| Finding 10 | The edge tests are edited in `tests/Fixtures/V32EdgeTests/`, which `plan-17` creates |
| Finding 12 | The `plan-23` test is cited by its full name |
