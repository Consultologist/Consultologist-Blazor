# specVersion 32 the named placement forms and the prompt's format Implementation Plan (Milestone 40, area 14, first pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 14 in one plan. The owner ruled its twelve open points (R650 to R661), and R650 cut the area into three pull requests; this is the first. An independent reviewer, who did not write the draft, then read it against the sources and counted the fixtures with its own scripts; its findings are applied, and the three points it left for the owner are ruled (R662 to R664). **A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27; its findings are applied and the owner ruled its points (R850, R851).** **A third independent reader read the plans as revised, on 2026-12-27; its findings for this plan are applied, each after its source was opened.** **It was read again in the fifth read (2027-01-02); that read's findings and R1012 are applied.** The section *Revisions* at the end lists what changed.

## Context

Area 14 opens slice 5 (#1609). By `milestone-size.md` it is "Placements: parts, snippets, numbered markers, the marker sentences". It is three pull requests (R650):

| Pull request | Plan | Holds | Rewriter steps |
|---|---|---|---|
| First | this one | The named placement forms; `prompt.format`; the dialect's new version | 44, 48 |
| Second | `plan-28-numbered-placements.md` | A part or a macro placed more than once; nesting; the numbered marker; one record row and one diagram box for each placement | none |
| Third | `plan-29-marker-sentences.md` | `prompt.markers`; the engine's two sentences and an author's own; the old wording taken out of each instruction | 45, 49 |

**Not this area's:** the record's other members at storage 13, an input's `leaves` and the rerun comparison (area 15); review, release, the copy and the log (area 16); delivery (area 17); the two example packages' instructions and deliverables (step 62, slice 6); History's words beyond R662's two lines (Milestone 41, R25).

The build is run by factoryctl as area `14` of build `m40`, on branch `m40-area-14`, into `m40-build` (R1012: this is area 14's first plan and keeps the area's id; `plan-28` is area `14b` and `plan-29` area `14c`). The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a part and a macro's instruction are each placed by naming the member placed, every agent prompt says its format, and nothing a model is sent changes.

**Architecture:** only `V32` code changes, and no shared file. The reader, the checks and the two rewriter steps are written behind one parameter, `placementForms`, off until the switch task, which moves the pin, edits the static tables and the dialect's version constant, and regenerates the goldens (R331, R332). The proof is `plan-13`'s sent-bytes test passing unchanged.

**Tech Stack:** .NET 10, xUnit, NSubstitute. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/06-templates-and-macros.md` §§ 2.5, 4 to 8 and 16.3; `01-files-and-members.md` §§ 7.2 and 12.1; `09-migration-and-switch.md` §§ 4.5, 4.6, 5 and 9.3 (steps 44, 48); `macros-round.md`, M2, M8, M9; `formats.md`, #1546; `design-rulings.md`, R19, R148, R153, R168, R331, R332, R432, R482, R561, R579, R596, R634 as corrected by R651, R650, R661, R877, R1012; `plan-26-generated-classifier.md`, `plan-21-formatter.md`, `plan-13-catalogues-and-using.md`, `plan-02-renames.md`.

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
| At 31 the contract's conformance holds bare forms in 22 `refusal-packages` cases (counted again 2026-12-27; a 23rd, `S03-022`, holds only a `.content` marker, which a pattern that does not leave markers out counts too), 3 `dialect-goldens` cases (`part`, `macro-block`, `macro-inline`) and `compiled-documents/macros`; about 300 refusal cases carry an agent header | counted by the reviewer in `external/consultologist-package-format/v31/conformance/` |
| No run-time code compares a stored lock's dialect with the engine's: the constant is used only where the toolchain is written | read, `V31/Toolchain.cs:27, 55` (the only two uses in `src/`) |
| A decision site of a macro folder is spelled `macro-folder.<id>` at 31. R195's `macro_folder.<id>` is area 15's, with the record's other names | read, `plan-07-extraction-rows.md`, *Not here*; `plan-02-renames.md`, *Not in this plan* |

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
| A 32 plan stored before this plan | run | refused at a job's start, never read with a placement dropped | R877; D8 |

- **The rules on the tag itself do not change:** the block form, the inline form, and what is refused on a placement (part 06 § 2.5; R19).
- **The marker in an instruction does not change here:** it stays `macro.<id>.content` until `plan-28`.
- **A part follows its prompt's format,** and a prompt takes a snippet or a part of any text format with nothing escaped (#1546).
- **Nothing a model is sent changes.** A named form renders what the bare form rendered, and step 44 writes `plaintext` everywhere, which judges nothing.
- **A stored plan from before this plan is refused (R877).** A 32 package published on dev before the switch holds bare tags in its stored templates and no `prompt.format`. Step 44 writes `prompt.format` on every agent node, and only an agent node's text can place a part or a macro, so the mark of such a plan is an agent entry with no `prompt.format`. A run that loads one fails at its start with a sentence that says to publish the package again (a draft, D4); the composer is never asked what a bare tag means. Publishing again is Owner action 3. `plan-28` and `plan-29` have the same rule for their own members.
- **What may move in a record, and does not on the fixtures:** the column `at` of an entry in `escapes` or `runSpots` for a tag that stands after a rewritten placement on the same line. It is listed in the pull request if the builder's diff shows one.

### The rewriter

| Step | What it does | On the fixtures (31's shape) |
|---|---|---|
| 44 | `"format": "plaintext"` in every agent node's `prompt` and in every `classifier` struct's | 120 nodes |
| 48 | Each bare `{{ macro.<id> }}` becomes `{{ macro.<id>.instruction }}` and each bare `{{ part.<id> }}` becomes `{{ part.<id>.text }}`, the `~` kept, wherever a template may hold one: a node's body, a part's text, a snippet's body, **and a `classifier` struct's body and its parts' text** | 29 and 14; none in a struct |

- **Where they run (D9):** step 44 directly after `plan-26`'s last step, 53a (its steps run 51, 51a, 47b, 50, 53, 53a; R920), so a struct exists when step 44 looks for it; step 48 directly after 44; and both before `DerivedStep`. When this plan is built nothing of a later plan stands between 48 and `DerivedStep`.
- **The one order with `plan-29`'s steps is 53a, 44, 48, 45, 49, then 63** (part 09 § 5's block). It is not the order of the numbers: 48 runs before 45. So step 44's neighbours are 53a and 48, and step 48's are 44 and, once `plan-29` is built, 45; `plan-29` places 45 directly after 48 and 49 directly after 45, and step 63 (`plan-36`'s `EmailAndPdfStep`) stands after 49 in that block. No plan stated 44 and 48 against 45 and 49 before the fifth read; this line and `plan-29`'s own are the statement `plan-39`'s order file cites.
- **A struct is a site because step 51 moves a classifier's body and its parts into it unchanged** (part 09, step 51a; part 06 § 13.2; `plan-26`'s `APart_MayBePlacedInTheBody`), and steps 44 and 48 run after it. No fixture classifier has parts, so the fixtures show nothing there; a production package with one would otherwise be refused for a bare form the rewriter should have named.
- **Neither writes a notice** (R661). They change nothing a model is sent, and 163 notices on the fixtures would hide the others.
- **Step 48 does not touch** `macro.<id>.content`, nor a read that is neither form, such as `macro.<id>.fixed_text`: publish refuses that as it does today.
- **Step 48 rewrites parsed placement tags, never text.** `PlacementForms.Named` is given a unit the dialect's parser found. A bare form written inside an escape (raw) block is text a model is sent, and it stays as written: changing it would break "nothing a model is sent changes". No fixture has one.
- **The counts above are on 31's shape.** What each step meets after `plan-19`, `plan-23` and `plan-26` is counted by the builder into `tests/V32Renames/data/placement-steps.json`.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The dialect's version becomes `scriban-dialect@2.0.0` here, the first plan that changes the dialect: the bare forms are refused. `plan-28` and `plan-29` change the dialect in place, as storage 13 changes in place; packages are published again after each slice. | R148, R432; part 09 § 5; judged sound by the reviewer |
| D2 | Before this plan a struct's `prompt` holds `parts` and `ordered`; step 44 and the reader add `format` to a node and a struct alike. | R168, R482, R651 |
| D3 | Steps 44 and 48 write no notice. | R661 |
| D4 | New sentences are drafts until slice 6's review, each listed in the pull request. | K44; R339 |
| D5 | `example-macros` and `example-macros-warnings` stay refused. The steps run over them as over any package. | part 09, step 62 |
| D6 | A macro folder's site stays `macro-folder.<id>` in everything this plan writes. Area 15 renames it with the record's other values. | R195; `plan-07`, *Not here* |
| D7 | The switch is one task. | R331, R332 |
| D8 | A stored plan whose agent entry has no `prompt.format` is refused at a job's start, with a draft sentence that says to publish again. | R877; `plan-28`'s rule for `number`; `plan-29` D10 |
| D9 | Step 44 runs directly after step 53a and step 48 directly after 44, before `DerivedStep`. `plan-29`'s 45 and 49 follow 48: the one order is 53a, 44, 48, 45, 49, 63. | part 09 § 5, the one order; R920; the fifth read (`report-39-42`, finding 39-2) |

## Owner actions (not tasks)

1. Approve the plan once it is on `main`: `sudo factoryctl add area m40 14`, then `sudo factoryctl add plan m40 14 <this file's path>`. `plan-28` and `plan-29` are areas `14b` and `14c`, each added with its own plan (R1012): `add plan` on `14` for either would replace this plan's pin.
2. Nothing is needed from the other agent: no agent's version or instructions change.
3. **After this plan's merge, publish again every 32 package on dev.** A package published before it has no `prompt.format` in its stored `resolve.json` and bare tags in its stored templates, and its next job is refused at the start with a sentence that says so (R877). **Dev is drained before the deploy:** the refusal is made when the plan is read for a run, so a 32 job in flight across the deploy would fail part-way, and not at its start.

## Review Focus

1. **A model sent something else when only a form was renamed** → `SentBytesTests` passes unchanged at the switch (Task 4). It sees only what the stubbed run places, so `TheNamedForms_PlaceWhatTheBareFormsPlaced` (Task 2) also composes each of the ten nodes that have parts with every part's `if` held true, and the five nodes that place a macro.
2. **A bare form left in a place the rewriter does not look** → `Step48_NamesEveryBareForm_AndKeepsTheTilde` over a node's body, a part's text, a snippet's body, a struct's body and a struct's part's text; `ABareForm_InAStructsBody_OrItsPart_IsRefused` (Task 2); and `EveryFixture_PublishesWithTheNamedForms` (Task 4, the first task in which a fixture is raised with the forms on).
3. **A marker or another read mistaken for a bare form** → `Step48_LeavesAMarker_AndAReadThatIsNeitherForm` (Task 3).
4. **A hand-written 32 package refused after the switch for want of `prompt.format`** → each is named in Task 4 and published by `EveryHandWritten32Package_PublishesAfterTheSwitch`.
5. **An inline format on a prompt** → `PromptFormat_Inline_IsRefused` (Task 2).
6. **A plan stored before the switch run with a placement silently dropped** → `AStoredPlanWithoutPromptFormat_IsRefusedAtItsStart_AndNoPlacementIsDropped` (Task 4).

---

### Task 1: The contracts, pushed and not pinned

**Files (`external/consultologist-package-format`, on `m40-build`):** `v32/scriban-dialect.md` (§ 2.6's placement table, version 2.0.0); `v32/constants.json` (`dialects.templates`); schemas `node-agent` and `macro` (`prompt.format`); `sentences.json` (the two bare-form refusals; `inline` on a prompt; a missing `prompt.format`; the start refusal of a stored plan with no `prompt.format`, D8); the hand-written schema instances (every valid agent-node and macro instance gains `prompt.format`; an invalid one for `inline`); a `stored-form` pair for a node with `prompt.format`; `package-format-v32.md`. Conformance folders are exported in Task 4, with their index entries.

Draft sentences (D4): "Node '<id>' places macro '<m>' as `{{ macro.<m> }}`. Write `{{ macro.<m>.instruction }}`." and "Node '<id>' places part '<p>' as `{{ part.<p> }}`. Write `{{ part.<p>.text }}`." The subject is the snippet or the part where the tag stands there.

- [ ] **Step 1:** Edit; run the contract repository's check script; push. Do not move the pin. Copy what Tasks 2 and 3 need into `tests/Fixtures/V32Placements/_contracts/`. Full suite unchanged. Commit and push.

### Task 2: The reader and the checks, behind a parameter

**Files:**
- Modify: `src/Consultologist.PackageFormat/V32/SourceParser.Nodes.cs`, `SourceParser.cs` (a macro's struct), `SourceModel.cs`, `SourcePrompt.cs` (`plan-26`'s record, created in its Task 2; it gains the member `Format`), `Templates/TemplateSyntax.cs`, `Templates/TagRoles.cs`, `Templates/SourceTemplates.Parts.cs`, `SourceTemplates.Macros.cs`, `SourceTemplates.Snippets.cs`, `SourceTemplates.LineEndings.cs`, `Templates/MarkdownLineEndings.cs`, `Templates/BodyComposer.Units.cs`; behind `placementForms`, `false` until Task 4. **Not** `SourceShapes.cs`, `Format/StoredOrder.cs` or `Toolchain.cs`.
- Create: `src/Consultologist.PackageFormat/V32/Templates/PlacementForms.cs`; `tests/V32Templates/PlacementFormTests.cs`, `PromptFormatTests.cs`

**Interfaces:**
- Consumes: `SourcePrompt` and `SourcePrompt.Read(JsonObject? prompt) : SourcePrompt`, the typed view of a `prompt` object that `plan-26` Task 2 defines, **read the same way from a node's header and from a `classifier` struct** (`plan-26`'s `SourcePrompt_ReadsTheSameFromANodeHeaderAndAStruct`). It holds `Parts` and `Ordered` there (R651); `Parts` is the object keyed by part id, as the header writes it (part 01 § 7.2; `V31/SourceParser.Nodes.cs:129` reads `header["parts"] is JsonObject`). A node's header stays a `JsonObject` (`V31/SourceModel.cs:109`); no member is added to the node's model record.
- Produces: `SourcePrompt.Format : JsonNode?`, a new member of that record, `null` where the member is absent. **There is one reader:** on a node the checks call `SourcePrompt.Read(header["prompt"] as JsonObject).Format`, and on a struct they read `SourceClassifier.Prompt.Format`. No `PromptFormat` class is added. `PlacementForms.Named(string unit) : string?`, in the new file `src/Consultologist.PackageFormat/V32/Templates/PlacementForms.cs`, which this task creates, which gives `part.<id>.text` or `macro.<id>.instruction` (the folder kept) for a bare unit and `null` otherwise. The check's sentence and step 48 both call it.

- [ ] **Step 1:** Tests: `ABarePart_IsRefused_AndTheSentenceGivesTheNamedForm`; `ABareMacro_IsRefused`, alone and in a folder; `TheNamedForms_PlaceWhatTheBareFormsPlaced`, comparing the composed text, before and after, of each of the five placing nodes that publish and of each of the ten nodes that have parts (14 parts), the second group composed with every part's `if` held true so no part is skipped by chance; `ABareForm_InAStructsBody_OrItsPart_IsRefused`, with the named form in the sentence; `TheBlockForm_IsKept`; `AMarker_IsStillMacroContent`; `AReadThatIsNeitherForm_IsRefusedAsToday`; `PromptFormat_IsRequired`, on a node and in a struct; `PromptFormat_Inline_IsRefused`; `PromptFormat_AnInlineSchema_IsRefused`; `AMarkdownPrompt_WarnsOnASingleLineEnding_InTheBodyAndInAPart`; `AMarkdownPrompt_KeepsTheHardBreakRule_ForALineEndingWithABackslash_InTheBodyAndInAPart` (part 06 § 16.3: such a line gets no warning); `AMarkdownPrompt_InAStruct_IsWarnedInItsBodyAndInItsPart`; `AMarkdownPrompt_IsNotJudgedForABlockRead` (E48); `APlaintextPrompt_GetsNoWarning`.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 3: Steps 44 and 48, and the hand edits, not wired

**Files:**
- Create: `src/Consultologist.PackageFormat/Migration32/PlacementSteps.cs` (`PromptFormatStep` for 44, `NamedFormsStep` for 48; each an `IRewriterStep` over `RewriterPackage`, as `plan-02` D7 defines them); `tests/V32Renames/RewriterTests.Placements.cs`; `tests/V32Renames/data/placement-steps.json`
- Create, under `tests/Fixtures/V32HandEdits/_forms/<package>/files/`: a copy of every agent node file and macro file of the hand-edit folders, with `prompt.format` written and each bare form named, in the stored form. The builder lists them; by `plan-19`, `plan-23` and `plan-26` they are the `…_choice` and `…_terms` nodes, the classifier nodes that stay, and the two `macros/follow_up.md` with their `classifier` structs.

- [ ] **Step 1:** Tests: `Step44_WritesPlaintext_OnEveryAgentNode_AndEveryStruct`; *Review Focus* 2's first and 3; `Step48_NamesABareForm_InAStructsBody_AndInAStructsPartsText`, on a package built in the test whose classifier has a part (no fixture has one); `Step48_LeavesABareFormInAnEscapeBlock`, on a package built in the test (the text a model is sent does not change); `TheStepsWriteNoNotice` (R661); `RaisedFrom31_DoesNotReadTheFormsFolder` (if it does, a **block**: the folder moves outside `V32HandEdits/`). The counts of each step over the fixtures as raised go in the data file.
- [ ] **Step 2:** Implement and write the hand edits. Full suite. Commit and push.

### Task 4: The switch

**Files:** `V32/SourceShapes.cs` and `V32/Format/StoredOrder.cs` (`prompt.format`, first in `prompt`, on a node and in a struct); `V32/Toolchain.cs` (the dialect constant); `ResolveCompiler.Entries.cs` (the entry's `prompt` mirrors the header; a generated classifier's entry takes its struct's); `LockCompiler.cs`; `Run/RunPlan.cs` (D8: an agent entry with no `prompt.format` is refused when the plan is read for a run); `WorkflowPackageMigration31To32.cs` (the two steps wired); `placementForms` on; the pin; goldens, snapshots and conformance; the files of `_forms/` moved into their folders; `tests/Fixtures/V32Placements/_contracts/` deleted.

**The hand-written 32 packages this task edits by hand** (each needs `prompt.format` on every agent node and struct, and each bare form named): `tests/Fixtures/V32/quoted-judgement/` (`plan-17`), `per-leaf/` (`plan-22`), `classifier/` (`plan-23`), `gates/` (`plan-25`), `macro-classifier/` (`plan-26`, which also holds bare macro placements); `plan-25`'s `tests/Fixtures/V32Gates/edge-gated-leaf-unraised/`, a hand-made copy of a fixture on 32's names, which its test reads through V32's source reader as any package is read (`plan-25`, the task that creates it, which names this plan for the edit), so it is edited here; the E2E `Fixtures32.cs`; and every `tests/V32*` test that builds a package with an agent node in code, which the builder converts and lists. **Not edited:** the three packages under `tests/Fixtures/Packages32/` (`lookup-only/`, `findings-only/`, `lookup-and-findings/`), which hold no agent node (`plan-15` D16; `plan-16` D17). If the builder finds an agent node in one, it edits that package and lists it.

**The conformance families that move:** `schemas` (the instances of Task 1); `refusal-packages` (every case with an agent header gains `prompt.format`; the cases that place a part or a macro take the named form; two new cases for the bare forms and one for `inline`); `dialect-goldens` (`part`, `macro-block` and `macro-inline` take the named forms; their expected prompts do not change); `compiled-documents` (`macros` and every document with an agent entry); `stored-form`; `migration-vectors`.

**Earlier plans' tests this task turns:**
- `plan-26`: `ThePromptHoldsPartsAndOrdered_AndNoFormat_AndNoMarkers`. The struct now has `format`; the test is renamed `ThePromptHoldsFormatPartsAndOrdered_AndNoMarkers` and asserts it.
- `plan-19`: `EveryHandEditFolder_IsValidAtTheCurrent32`. `plan-21`: `StoredOrderTests.TheOrders_MatchTheSchemas` and the `stored-form` family.
- The copied 31 tests in `tests/V32Templates/` that write a bare form in a package built in code: the builder converts each and lists them.
- `plan-13`: `SentBytesTests` **must pass unchanged**. A difference is a **block**.

- [ ] **Step 1:** Failing tests: *Review Focus* 1, 4 and 6 (the stored plan is a `resolve.json` written in the test without `prompt.format`, with a bare tag in a stored template; the run fails at its start with the draft sentence and writes no row); `EveryFixture_PublishesWithTheNamedForms`; `TheDialect_IsVersion2`; `TheLock_NamesDialect2`; `TheStepList_Runs44Then48_DirectlyAfter53a_AndBeforeTheDerivedStep` (D9), beside the earlier plans' step-list tests, each of which stays green.
- [ ] **Step 2:** Move the pin; edit the two static tables and the constant; turn the parameter on; wire the steps; move the hand edits; edit the hand-written packages. Regenerate, and read the diff. **What moves:** `prompt.format` on every agent node header and entry and in every struct; the text of every file step 48 changed; `toolchain` in every `lock.json`; `sourceHash`, `resolveHash` and `lockHash` of every package. **What must not move:** any `inputHash`, `sentFormatHash`, render, output or deliverable hash; any row; any stub reply. A moved `at` in `escapes` or `runSpots` is listed, not a block. Anything else is a **block**. Export conformance with `CONFORMANCE_EXPORT_V32`, push, re-pin.
- [ ] **Step 3:** Documents: `package-format-v32/index.md`, `engine-v32.md`. Full suite; `.github/scripts/run-e2e.sh`. Open the pull request into `m40-build`, listing the draft sentences, every converted test, and Owner action 3.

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
- **How the V32 composer would treat a bare tag in a stored plan** was not read: no V32 code exists. D8 makes the question moot, since such a plan never reaches the composer.
- **Whether any 32 package is published on dev** when this plan merges. If none is, Owner action 3 is empty.
- **Read in the fifth read:** `plan-25`'s test reads `tests/Fixtures/V32Gates/edge-gated-leaf-unraised/` through V32's source reader, so Task 4 edits the folder; the three `Packages32` packages hold no agent node (`plan-15` D16; `plan-16` D17).
- **The words of D8's start refusal** are the builder's draft (D4). `plan-24` to `plan-30` each draft a sentence that says to publish the package again; whether they become one sentence is for slice 6's review, and nothing here rests on it.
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

## Revisions (2026-12-27, after the third independent read)

| Source | Change |
|---|---|
| Finding 1; R877 | A stored plan whose agent entry has no `prompt.format` is refused at a job's start (D8), with a test in Task 4, `Run/RunPlan.cs` in its files, a draft sentence in Task 1 and Owner action 3. Opened: R877; `V31/Toolchain.cs:27, 55`, the only uses of the dialect constant |
| Finding 6 | One reader of a `prompt`: `SourcePrompt.Read`, for a node and a struct. `PromptFormat.Of` is gone. `Parts` is the object keyed by part id. Opened: `plan-26`, Task 2; `V31/SourceParser.Nodes.cs:129` |
| Finding 7 | 22 refusal cases hold a bare form, not 23; counted again. The 23rd, `S03-022`, holds only a marker |
| Finding 10 | Two tests added: the hard-break rule on a Markdown prompt, and a struct's Markdown body and part. Review Focus 2 names Task 4 alone for the fixtures' test |
| Finding 11 | Step 48 rewrites parsed tags and leaves an escape block's text, with a test. The reader gave it as a guess; the plan's own constraint that nothing sent changes decides it |

## Revisions (2026-12-28, after the fourth independent read)

| Source | Change |
|---|---|
| Finding 8 | `plan-25`'s `V32Gates/edge-gated-leaf-unraised/` joins the hand-written packages, with a *Not verified* line |
| Finding 9 | `PlacementForms` has its file, `V32/Templates/PlacementForms.cs`, created in Task 2 |
| Finding 10 | Steps 44 and 48 run after `plan-26`'s last step, 53a, with its order as R920 leaves it |
| Finding 12 | Owner action 3 says dev is drained before the deploy |
| Cross-plan pass after the fourth read (2026-12-28) | Citations of other plans by line number are replaced by the decision, task or section they name |

## Revisions (2027-01-02, after the fifth read)

| Source | Change |
|---|---|
| R1012 | The area id is `14`, with its branch and the owner's two commands; `plan-28` is `14b` and `plan-29` `14c`. The "not checked against factoryctl" note is gone |
| Finding 27.1 | `V32/SourcePrompt.cs` is in Task 2's files. Opened: `plan-26`, Task 2 |
| Finding 27.2 | `edge-gated-leaf-unraised` is edited in Task 4, as `plan-25` says; the *Not verified* line is replaced by the fact |
| Finding 27.3 | The three `Packages32` packages hold no agent node and are not edited. Opened: `plan-15` D16; `plan-16` D17 |
| Finding 27.4 | Not applied as a change to the build: D8's sentence stays the builder's draft; the seven drafts of one meaning are noted for slice 6's review |
| `report-39-42`, finding 39-2 | D9: each step's neighbours in part 09 § 5's one order, 53a, 44, 48, 45, 49, 63, with a step-list test in Task 4. Opened: part 09 § 5's block |
| `report-04-08`, on a letter or Roman numeral read as a list | Checked, no change: this plan writes no text that it reads back under a Markdig pipeline. Steps 44 and 48 write a member and a tag; the Markdown warning only parses what an author wrote, and has no guard of its own |
