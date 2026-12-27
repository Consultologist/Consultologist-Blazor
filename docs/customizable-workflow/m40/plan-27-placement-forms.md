# specVersion 32 the named placement forms and the prompt's format Implementation Plan (Milestone 40, area 14, first pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 14 in one plan. The owner ruled its twelve open points (R650 to R661), and R650 cut the area into three pull requests; this is the first. An independent reviewer, who did not write the draft, then read it against the sources and counted the fixtures with its own scripts; its findings are applied, and the three points it left for the owner are ruled (R662 to R664). **A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27; its findings are applied and the owner ruled its points (R850, R851).** The section *Revisions* at the end lists what changed.

## Context

Area 14 opens slice 5 (#1609). By `milestone-size.md` it is "Placements: parts, snippets, numbered markers, the marker sentences". It is three pull requests (R650):

| Pull request | Plan | Holds | Rewriter steps |
|---|---|---|---|
| First | this one | The named placement forms; `prompt.format`; the dialect's new version | 44, 48 |
| Second | `plan-28-numbered-placements.md` | A part or a macro placed more than once; nesting; the numbered marker; one record row and one diagram box for each placement | none |
| Third | `plan-29-marker-sentences.md` | `prompt.markers`; the engine's two sentences and an author's own; the old wording taken out of each instruction | 45, 49 |

**Not this area's:** the record's other members at storage 13, an input's `leaves` and the rerun comparison (area 15); review, release, the copy and the log (area 16); delivery (area 17); the two example packages' instructions and deliverables (step 62, slice 6); History's words beyond R662's two lines (Milestone 41, R25).

The build is run by factoryctl as area 14 of build `m40`, into `m40-build`. This plan's branch is written as `m40-area-14`; the name is not checked against factoryctl. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a part and a macro's instruction are each placed by naming the member placed, every agent prompt says its format, and nothing a model is sent changes.

**Architecture:** only `V32` code changes, and no shared file. The reader, the checks and the two rewriter steps are written behind one parameter, `placementForms`, off until the switch task, which moves the pin, edits the static tables and the dialect's version constant, and regenerates the goldens (R331, R332). The proof is `plan-13`'s sent-bytes test passing unchanged.

**Tech Stack:** .NET 10, xUnit, NSubstitute. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/06-templates-and-macros.md` §§ 2.5, 4 to 8 and 16.3; `01-files-and-members.md` §§ 7.2 and 12.1; `09-migration-and-switch.md` §§ 4.5, 4.6, 5 and 9.3 (steps 44, 48); `macros-round.md`, M2, M8, M9; `formats.md`, #1546; `design-rulings.md`, R19, R148, R153, R168, R331, R332, R432, R482, R561, R579, R596, R634 as corrected by R651, R650, R661; `plan-26-generated-classifier.md`, `plan-21-formatter.md`, `plan-13-catalogues-and-using.md`, `plan-02-renames.md`.

## Counted and computed for this plan

Counted by the planning scripts (`/home/factory/Projects/M40/scratch-area14/`) and again by the reviewer's own (`/home/factory/Projects/M40/scratch-area14-review/`), over the 25 fixtures **in 31's shape with 31's hand edits laid over**. Nothing of 32 exists. Where a number matters to a test it goes in a data file the builder writes at the step's place, never in a test's name.

| Fact | Basis |
|---|---|
| 120 agent nodes; 10 have parts, 14 parts in all | counted twice |
| 43 bare tags: 14 `{{ part.<id> }}` and 29 `{{ macro.<id> }}`. 41 are in node bodies and 2 in snippet bodies. None is in a raw block, a header string, a part's text or a deliverable | counted twice |
| Each of the 43 is exactly `{{ x }}` or `{{~ x }}` | computed by the reviewer |
| 15 agent nodes place a macro; 5 are in packages that publish (`composer-macros`, `edge-missing-marker`, `edge-unruled-whitespace` twice, `test/general`) | counted |
| A tag that follows a rewritten placement on the same line moves 5 columns (`.text`) or 12 (`.instruction`). On the fixtures only other placements follow one, on 5 lines, so no recorded position moves | computed by the reviewer |
| The dialect's version is the constant `scriban-dialect@1.0.0`, tied to `constants.json` and written in `lock.json` | read, `V31/Toolchain.cs:27`; `v31/constants.json:5` |
| No plan before this one writes `prompt.format`. A `classifier` struct's `prompt` holds `parts` and `ordered` when `plan-26` is built | read, R482; R651; `plan-26-generated-classifier.md`, *The struct* |
| At 31 the contract's conformance holds bare forms in 23 `refusal-packages` cases, 3 `dialect-goldens` cases (`part`, `macro-block`, `macro-inline`) and `compiled-documents/macros`; about 300 refusal cases carry an agent header | counted by the reviewer in `external/consultologist-package-format/v31/conformance/` |
| A decision site of a macro folder is spelled `macro-folder.<id>` at 31. R195's `macro_folder.<id>` is area 15's, with the record's other names | read, `plan-07-extraction-rows.md` line 111; `plan-02-renames.md` line 269 |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** `tests/V31FrozenTests.cs` holds it.
- **Shared code is not changed.** A change the builder finds it needs in shared code is a **block**.
- **32 stays a preview**, admitted only through `WorkflowPackages__PreviewSpecVersions`.
- **No placeholder for a struct a later plan fills** (R168): `prompt` holds `parts` and `ordered` before this plan and gains `format` here. `markers` is `plan-29`'s.
- **A static table or a constant changes only in the switch task:** `SourceShapes.cs`, `Format/StoredOrder.cs` and `Toolchain.cs`. Before it, tests use a shape overlay, as `plan-24` does.
- **The rewriter never rewrites an author's test** (R153).
- **Every hand-written file is in the stored form** (`plan-21-formatter.md`; R596). The hand-edit folders of `plan-19`, `plan-23` and `plan-26` are edited by hand, since they are laid over after the rewriter (R561, R579).
- **Explicit over default:** `prompt.format` is always written; nothing is filled in.
- **Fictional inputs only.** Tests call no live service and no model. Commits are signed by the build user's key; nothing is merged, tagged, released or deployed by the session.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.

## What is built

| Thing | Before | After | Ruling |
|---|---|---|---|
| Placing a part | `{{ part.<id> }}` | `{{ part.<id>.text }}`; the bare form is refused | M9 |
| Placing a macro's instruction | `{{ macro.<id> }}` | `{{ macro.<id>.instruction }}`, with the folder where it has one; the bare form is refused | M2, M8 |
| `prompt` on an agent node, and in a `classifier` struct | `parts`, `ordered` | `format`, `parts`, `ordered` | #1546; R482; R651 |
| `prompt.format` | none | required: `plaintext`, or `{ "$ref": "markdown", "x-layout": "block" }`; `inline` is refused | #1546 |
| A Markdown prompt | never warned | the single-line-ending warning and the hard-break rule, on the body and on each part's text; nothing else is judged | part 06 § 16.3; E48 |
| The dialect's version | `scriban-dialect@1.0.0` | `scriban-dialect@2.0.0` | D1 |

- **The rules on the tag itself do not change:** the block form, the inline form, and what is refused on a placement (part 06 § 2.5; R19).
- **The marker in an instruction does not change here:** it stays `macro.<id>.content` until `plan-28`.
- **A part follows its prompt's format,** and a prompt takes a snippet or a part of any text format with nothing escaped (#1546).
- **Nothing a model is sent changes.** A named form renders what the bare form rendered, and step 44 writes `plaintext` everywhere, which judges nothing.
- **What may move in a record, and does not on the fixtures:** the column `at` of an entry in `escapes` or `runSpots` for a tag that stands after a rewritten placement on the same line. It is listed in the pull request if the builder's diff shows one.

### The rewriter

| Step | What it does | On the fixtures (31's shape) |
|---|---|---|
| 44 | `"format": "plaintext"` in every agent node's `prompt` and in every `classifier` struct's | 120 nodes |
| 48 | Each bare `{{ macro.<id> }}` becomes `{{ macro.<id>.instruction }}` and each bare `{{ part.<id> }}` becomes `{{ part.<id>.text }}`, the `~` kept, wherever a template may hold one: a node's body, a part's text, a snippet's body, **and a `classifier` struct's body and its parts' text** | 29 and 14; none in a struct |

- **Where they run:** after `plan-26`'s steps 50 to 53a, so a struct exists when step 44 looks for it, and before `DerivedStep`.
- **A struct is a site because step 51 moves a classifier's body and its parts into it unchanged** (part 09, step 51a; part 06 § 13.2; `plan-26`'s `APart_MayBePlacedInTheBody`), and steps 44 and 48 run after it. No fixture classifier has parts, so the fixtures show nothing there; a production package with one would otherwise be refused for a bare form the rewriter should have named.
- **Neither writes a notice** (R661). They change nothing a model is sent, and 163 notices on the fixtures would hide the others.
- **Step 48 does not touch** `macro.<id>.content`, nor a read that is neither form, such as `macro.<id>.fixed_text`: publish refuses that as it does today.
- **The counts above are on 31's shape.** What each step meets after `plan-19`, `plan-23` and `plan-26` is counted by the builder into `tests/V32Renames/data/placement-steps.json`.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The dialect's version becomes `scriban-dialect@2.0.0` here, the first plan that changes the dialect: the bare forms are refused. `plan-28` and `plan-29` change the dialect in place, as storage 13 changes in place; packages are published again after each slice. | R148, R432; part 09 § 5; judged sound by the reviewer |
| D2 | Before this plan a struct's `prompt` holds `parts` and `ordered`; step 44 and the reader add `format` to a node and a struct alike. | R168, R482, R651 |
| D3 | Steps 44 and 48 write no notice. | R661 |
| D4 | New sentences are drafts until slice 6's review, each listed in the pull request. | K44; R339 |
| D5 | `example-macros` and `example-macros-warnings` stay refused. The steps run over them as over any package. | part 09, step 62 |
| D6 | A macro folder's site stays `macro-folder.<id>` in everything this plan writes. Area 15 renames it with the record's other values. | R195; `plan-07`, line 111 |
| D7 | The switch is one task. | R331, R332 |

## Owner actions (not tasks)

1. Approve the plan: `sudo factoryctl add plan …` under area 14.
2. Nothing is needed from the other agent: no agent's version or instructions change.

## Review Focus

1. **A model sent something else when only a form was renamed** → `SentBytesTests` passes unchanged at the switch (Task 4). It sees only what the stubbed run places, so `TheNamedForms_PlaceWhatTheBareFormsPlaced` (Task 2) also composes each of the ten nodes that have parts with every part's `if` held true, and the five nodes that place a macro.
2. **A bare form left in a place the rewriter does not look** → `Step48_NamesEveryBareForm_AndKeepsTheTilde` over a node's body, a part's text, a snippet's body, a struct's body and a struct's part's text; `ABareForm_InAStructsBody_OrItsPart_IsRefused` (Task 2); and `EveryFixture_PublishesWithTheNamedForms` (Tasks 2, 3 and 4).
3. **A marker or another read mistaken for a bare form** → `Step48_LeavesAMarker_AndAReadThatIsNeitherForm` (Task 3).
4. **A hand-written 32 package refused after the switch for want of `prompt.format`** → each is named in Task 4 and published by `EveryHandWritten32Package_PublishesAfterTheSwitch`.
5. **An inline format on a prompt** → `PromptFormat_Inline_IsRefused` (Task 2).

---

### Task 1: The contracts, pushed and not pinned

**Files (`external/consultologist-package-format`, on `m40-build`):** `v32/scriban-dialect.md` (§ 2.6's placement table, version 2.0.0); `v32/constants.json` (`dialects.templates`); schemas `node-agent` and `macro` (`prompt.format`); `sentences.json` (the two bare-form refusals; `inline` on a prompt; a missing `prompt.format`); the hand-written schema instances (every valid agent-node and macro instance gains `prompt.format`; an invalid one for `inline`); a `stored-form` pair for a node with `prompt.format`; `package-format-v32.md`. Conformance folders are exported in Task 4, with their index entries.

Draft sentences (D4): "Node '<id>' places macro '<m>' as `{{ macro.<m> }}`. Write `{{ macro.<m>.instruction }}`." and "Node '<id>' places part '<p>' as `{{ part.<p> }}`. Write `{{ part.<p>.text }}`." The subject is the snippet or the part where the tag stands there.

- [ ] **Step 1:** Edit; run the contract repository's check script; push. Do not move the pin. Copy what Tasks 2 and 3 need into `tests/Fixtures/V32Placements/_contracts/`. Full suite unchanged. Commit and push.

### Task 2: The reader and the checks, behind a parameter

**Files:**
- Modify: `src/Consultologist.PackageFormat/V32/SourceParser.Nodes.cs`, `SourceParser.cs` (a macro's struct), `SourceModel.cs`, `Templates/TemplateSyntax.cs`, `Templates/TagRoles.cs`, `Templates/SourceTemplates.Parts.cs`, `SourceTemplates.Macros.cs`, `SourceTemplates.Snippets.cs`, `SourceTemplates.LineEndings.cs`, `Templates/MarkdownLineEndings.cs`, `Templates/BodyComposer.Units.cs`; behind `placementForms`, `false` until Task 4. **Not** `SourceShapes.cs`, `Format/StoredOrder.cs` or `Toolchain.cs`.
- Create: `tests/V32Templates/PlacementFormTests.cs`, `PromptFormatTests.cs`

**Interfaces:**
- Consumes: `SourcePrompt`, the record of a `classifier` struct's `prompt`, which `plan-26` Task 2 defines with the struct (it holds `Parts` and `Ordered` there, R651). The copy has **no** prompt record for a node: a node's header is a `JsonObject` (`V31/SourceModel.cs:109`; its parts are read at `V31/SourceParser.Nodes.cs:129`), and it stays one.
- Produces: `SourcePrompt.Format : JsonNode`, a new member of that record; on a node the reader and the checks read `header["prompt"]["format"]`, and no record is added. `PromptFormat.Of(JsonObject prompt) : JsonNode?` is the one reader both call. `PlacementForms.Named(string unit) : string?`, which gives `part.<id>.text` or `macro.<id>.instruction` (the folder kept) for a bare unit and `null` otherwise. The check's sentence and step 48 both call it.

- [ ] **Step 1:** Tests: `ABarePart_IsRefused_AndTheSentenceGivesTheNamedForm`; `ABareMacro_IsRefused`, alone and in a folder; `TheNamedForms_PlaceWhatTheBareFormsPlaced`, comparing the composed text, before and after, of each of the five placing nodes that publish and of each of the ten nodes that have parts (14 parts), the second group composed with every part's `if` held true so no part is skipped by chance; `ABareForm_InAStructsBody_OrItsPart_IsRefused`, with the named form in the sentence; `TheBlockForm_IsKept`; `AMarker_IsStillMacroContent`; `AReadThatIsNeitherForm_IsRefusedAsToday`; `PromptFormat_IsRequired`, on a node and in a struct; `PromptFormat_Inline_IsRefused`; `PromptFormat_AnInlineSchema_IsRefused`; `AMarkdownPrompt_WarnsOnASingleLineEnding_InTheBodyAndInAPart`; `AMarkdownPrompt_IsNotJudgedForABlockRead` (E48); `APlaintextPrompt_GetsNoWarning`.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 3: Steps 44 and 48, and the hand edits, not wired

**Files:**
- Create: `src/Consultologist.PackageFormat/Migration32/PlacementSteps.cs` (`PromptFormatStep` for 44, `NamedFormsStep` for 48; each an `IRewriterStep` over `RewriterPackage`, as `plan-02` D7 defines them); `tests/V32Renames/RewriterTests.Placements.cs`; `tests/V32Renames/data/placement-steps.json`
- Create, under `tests/Fixtures/V32HandEdits/_forms/<package>/files/`: a copy of every agent node file and macro file of the hand-edit folders, with `prompt.format` written and each bare form named, in the stored form. The builder lists them; by `plan-19`, `plan-23` and `plan-26` they are the `…_choice` and `…_terms` nodes, the classifier nodes that stay, and the two `macros/follow_up.md` with their `classifier` structs.

- [ ] **Step 1:** Tests: `Step44_WritesPlaintext_OnEveryAgentNode_AndEveryStruct`; *Review Focus* 2's first and 3; `Step48_NamesABareForm_InAStructsBody_AndInAStructsPartsText`, on a package built in the test whose classifier has a part (no fixture has one); `TheStepsWriteNoNotice` (R661); `RaisedFrom31_DoesNotReadTheFormsFolder` (if it does, a **block**: the folder moves outside `V32HandEdits/`). The counts of each step over the fixtures as raised go in the data file.
- [ ] **Step 2:** Implement and write the hand edits. Full suite. Commit and push.

### Task 4: The switch

**Files:** `V32/SourceShapes.cs` and `V32/Format/StoredOrder.cs` (`prompt.format`, first in `prompt`, on a node and in a struct); `V32/Toolchain.cs` (the dialect constant); `ResolveCompiler.Entries.cs` (the entry's `prompt` mirrors the header; a generated classifier's entry takes its struct's); `LockCompiler.cs`; `WorkflowPackageMigration31To32.cs` (the two steps wired); `placementForms` on; the pin; goldens, snapshots and conformance; the files of `_forms/` moved into their folders; `tests/Fixtures/V32Placements/_contracts/` deleted.

**The hand-written 32 packages this task edits by hand** (each needs `prompt.format` on every agent node and struct, and each bare form named): `tests/Fixtures/V32/quoted-judgement/` (`plan-17`), `per-leaf/` (`plan-22`), `classifier/` (`plan-23`), `gates/` (`plan-25`), `macro-classifier/` (`plan-26`, which also holds bare macro placements); the E2E `Fixtures32.cs`; and every `tests/V32*` test that builds a package with an agent node in code, which the builder converts and lists.

**The conformance families that move:** `schemas` (the instances of Task 1); `refusal-packages` (every case with an agent header gains `prompt.format`; the cases that place a part or a macro take the named form; two new cases for the bare forms and one for `inline`); `dialect-goldens` (`part`, `macro-block` and `macro-inline` take the named forms; their expected prompts do not change); `compiled-documents` (`macros` and every document with an agent entry); `stored-form`; `migration-vectors`.

**Earlier plans' tests this task turns:**
- `plan-26`: `ThePromptHoldsPartsAndOrdered_AndNoFormat_AndNoMarkers`. The struct now has `format`; the test is renamed `ThePromptHoldsFormatPartsAndOrdered_AndNoMarkers` and asserts it.
- `plan-19`: `EveryHandEditFolder_IsValidAtTheCurrent32`. `plan-21`: `StoredOrderTests.TheOrders_MatchTheSchemas` and the `stored-form` family.
- The copied 31 tests in `tests/V32Templates/` that write a bare form in a package built in code: the builder converts each and lists them.
- `plan-13`: `SentBytesTests` **must pass unchanged**. A difference is a **block**.

- [ ] **Step 1:** Failing tests: *Review Focus* 1 and 4; `EveryFixture_PublishesWithTheNamedForms`; `TheDialect_IsVersion2`; `TheLock_NamesDialect2`.
- [ ] **Step 2:** Move the pin; edit the two static tables and the constant; turn the parameter on; wire the steps; move the hand edits; edit the hand-written packages. Regenerate, and read the diff. **What moves:** `prompt.format` on every agent node header and entry and in every struct; the text of every file step 48 changed; `toolchain` in every `lock.json`; `sourceHash`, `resolveHash` and `lockHash` of every package. **What must not move:** any `inputHash`, `sentFormatHash`, render, output or deliverable hash; any row; any stub reply. A moved `at` in `escapes` or `runSpots` is listed, not a block. Anything else is a **block**. Export conformance with `CONFORMANCE_EXPORT_V32`, push, re-pin.
- [ ] **Step 3:** Documents: `package-format-v32/index.md`, `engine-v32.md`. Full suite; `.github/scripts/run-e2e.sh`. Open the pull request into `m40-build`, listing the draft sentences and every converted test.

---

## Not in this plan, and carried

- **`plan-28`:** a part or a macro placed more than once, nesting, the numbered marker, the rows.
- **`plan-29`:** `prompt.markers`, the marker sentences, steps 45 and 49.
- **Area 15:** the site `macro_folder.<id>` (R195) with the record's other names.
- **Slice 6:** step 62 for the two example packages; the review of the three sentences drafted here.
- **Every later plan** edits the hand-edit folders by hand (R579).

## Verification (end to end)

1. The build, the suite and the browser suite are green on each pushed head; `V31FrozenTests` passes with its hash unchanged.
2. `SentBytesTests` is unchanged.
3. `scripts/migrate-workflow-package.cs --to 32 --hand-edits` on `edge-missing-marker`, then `check-workflow-package-v32.cs`, exits 0; its node `letter` places `{{ macro.follow_up.instruction }}` and has `prompt.format` `plaintext`.

## Not verified while planning (the builder reports, and stops where noted)

- **Every count is on 31's shape.** The builder counts on `Raised.From31`'s output into the data file.
- `Raised.From31` does not read a folder whose name begins with `_`: `plan-23` D8 and `plan-39` rest on it, and Task 3's test holds it for `_forms`.
- **Whether a node with parts can be composed with every part's `if` held true through the copy's composer,** for Task 2's test. If it needs a seam the copy lacks, the builder adds it in `V32` and lists it.
- **How many test files build a package with an agent node in code.** The builder lists each it converts.
- **Whether the contract repository's check refuses a schema instance or an index entry before its folder exists.** If so, the entry moves to Task 4's export.
- **Production packages** were not read: how many hold a bare form in a place the three kinds of template do not cover.
- Not read in full: parts 02, 03, 05 and 07 of the design; `plan-13`, `plan-17`, `plan-21` and `plan-23`, read by search.

## Revisions (2026-12-26, after the owner's rulings and the independent review)

| Source | Change |
|---|---|
| R650 | The area is three plans; this is the first |
| R651 | A struct's `prompt` holds `parts` and `ordered` before this plan; `plan-26` is corrected, and its shape test is cited by its final name |
| R661 | Steps 44 and 48 write no notice |
| Finding 7 | The switch names each hand-written 32 package and each conformance family that moves |
| Finding 10 | `Toolchain.cs` and `TheDialect_IsVersion2` are in the switch task, since the version is a constant tied to a pinned file |
| Finding 14 | A macro folder's site stays `macro-folder` until area 15 (D6); the contracts folder is deleted at the switch |
| Finding 15 | "Nothing sent changes" is confirmed by the reviewer's computation on all 43 tags; the one thing that may move, a column in `escapes` or `runSpots`, is stated |
| The unruled choice | The dialect's version 2.0.0 here and changed in place after is kept (D1); the reviewer judged it to need no ruling |

## Revisions (2026-12-27, after the second independent read)

| Source | Change |
|---|---|
| Finding 5 | A `classifier` struct's body and its parts' text are sites of step 48, of Task 2's check and of the tests |
| Finding 7 | `SourcePrompt` is `plan-26`'s record of a struct's `prompt`; a node has no prompt record and its `prompt` is read from the header |
| Finding 9 | The proof that nothing sent changes is extended to the ten nodes with parts, each part's `if` held true |
| Finding 12 | `Raised.From31` and a folder beginning `_` is settled by `plan-23` D8 and `plan-39` |
