# specVersion 32 the marker sentences Implementation Plan (Milestone 40, area 14, third pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 14 in one plan. The owner ruled its twelve open points (R650 to R661), and R650 cut the area into three pull requests; this is the third. A trial of the instructions the rewriter leaves was run on the stand-in model (R658; `model-trials.md`). An independent reviewer, who did not write the draft, then read it against the sources and applied the rewriter's rule by hand to all 22 instructions; its findings are applied, and the three points it left for the owner are ruled (R662 to R664). **A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27; its findings are applied and the owner ruled its points (R850, R851).** A baseline with the old wording was then run (R850; `model-trials.md`). The section *Revisions* at the end lists what changed.

## Context

Area 14 opens slice 5 (#1609) and is three pull requests (R650). The first is `plan-27-placement-forms.md`, the second `plan-28-numbered-placements.md`. This is the third: the macros round's M1, M4 to M7, M10 to M14 and M16 to M20, with rewriter steps 45 and 49.

**Not this plan's:** the instructions of the two example packages that hold no marker, the six that say "otherwise nothing", and those packages' deliverables (step 62, slice 6); the review of sentences (slice 6); History's words for a marker sentence (Milestone 41, R25); the record's other members (area 15).

The build is run by factoryctl as area 14 of build `m40`, into `m40-build`. This plan's branch is written as `m40-area-14c`; the name is not checked against factoryctl. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** how to write a marker is said once for each prompt, by the node, in the engine's words or the author's; an ordered node is told the order; and the old fixed wording is out of every migrated instruction, with its marker left where it stood.

**Architecture:** only `V32` code changes, and no shared file. `prompt.markers` replaces `prompt.ordered` on an agent node and in a macro's `classifier` struct. The sentence is joined to the composed body by one function, before a route's schema and before retry text. Everything is written behind one parameter, `markerSentences`, off until the switch task (R331, R332). No agent's version or instructions change: no deployed agent's instructions mention a marker.

**Tech Stack:** .NET 10, xUnit, NSubstitute. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/06-templates-and-macros.md` §§ 10 to 12, 17 and 19 to 21; `01-files-and-members.md` §§ 7.2, 12.1 and 18; `08-record-and-patient-data.md` §§ 6 and 12.2; `09-migration-and-switch.md` §§ 4.6, 4.10 and 5 (steps 45, 49, 60, 62); `macros-round.md`, in full; `model-trials.md`, Trial 1, "Do the instructions step 49 leaves still get their marker?" and "A baseline with the old wording"; `design-rulings.md`, R20, R28, R33, R49, R68, R153, R193, R201, R215, R254, R255, R259 to R261, R290, R331, R332, R486, R547, R561, R579, R610, R650, R653, R656 to R658, R661, R663, R664, R850, R851; `plan-28-numbered-placements.md`, `plan-27-placement-forms.md`, `plan-26-generated-classifier.md`, `plan-23-classifiers-and-null.md`, `plan-17-quoted-and-evidence.md`, `plan-13-catalogues-and-using.md`, `plan-02-renames.md`.

## Counted, read and measured for this plan

On the 25 fixtures **in 31's shape with 31's hand edits laid over**, by the planning scripts and again by the reviewer's own, which also applied R653 by hand to all 22 instructions. Nothing of 32 exists.

| Fact | Basis |
|---|---|
| 120 agent nodes, every one `ordered: false` | counted twice |
| 39 macros. 24 instructions hold their own marker once; 2 (`wrap_up`, in the two refused packages) hold only another macro's; 12 hold none; 1 (`self_read`) holds its own twice | counted by the reviewer |
| 28 marker occurrences: 25 inline and 3 block | counted by the reviewer |
| **22 instructions carry the 30-to-31 wording, each as one whole line, exact to the byte, the em dash included:** "If so, write `{{ macro.<id>.content }}` verbatim and nothing else at that place; do not write that content yourself — it is filled in afterward." | counted twice; read, `src/Consultologist.PackageFormat/WorkflowMacroMechanics.cs:18-19` |
| In 21 of the 22 the macro's only marker is inside that line; `self_read` has a second on another line | worked by hand by the reviewer |
| Four of the 22 are folder macros (`notes.red_flags` and `notes.safety_net`, in two packages): the line matches only with the qualified id `notes.<id>` | worked by hand |
| `letrozole_prescription_text` has a blank first line and a blank line after the wording | read |
| In 5 of the 22 the wording line is the whole instruction (3 in `composer-macros`, `header_line` in the two refused packages) | counted twice |
| 7 of the 22 are in packages that publish; 3 of those 7 are placed by a node (`follow_up` twice, `letrozole_prescription_text`) | counted twice |
| No near match, no wording split over two lines, and no block-form marker inside the wording, on the fixtures | searched by the reviewer |
| With 31's hand edits laid over, the two `follow_up` files and `letrozole_prescription_text` hold no "otherwise nothing", and each is offered only when its classifier answers yes | read, the three files |
| "otherwise nothing" survives in six files of the two refused packages: `house_style`, `notes.red_flags` and `notes.safety_net` in each | searched |
| A prompt is the composed body, then a custom route's trailer and schema, then retry text | read, `V31/Templates/AgentTurn.cs:74-78, 129-141`; `WorkflowCustomPrompt.Compose` |
| A retry after a marker fault lists each fault's sentence and ends "Write the reply again, with each marker exactly as given above." | read, `AgentTurn.cs:129-135` |
| On the fixtures no node both offers a macro and ends with a schema; a classifier's format is an object, so it places no macro and a question and a marker sentence never meet | counted by the reviewer; read, `plan-23` |
| No deployed agent's instructions mention a marker or a macro | read, `external/consultologist-agents/agents/*.yaml` |
| **Measured, Trial 1 (the stand-in, fictional, 416 calls):** with the engine's sentence a numbered marker was copied exactly in 400 of 400 replies outside one scenario; the order sentence for one marker did no harm; where the prompt's order goes against the places the instructions give, 0 of 16 | `model-trials.md`, Trial 1; R254, R255 |
| **Measured, the R658 trial (the stand-in, fictional, 72 calls, none failed):** an instruction that names a place and then holds the marker alone, 24 of 24 valid; an instruction that is the marker alone, 24 of 24 valid, the marker on the reply's first line; an instruction that says "If …; otherwise nothing", 9 of 9 where its condition held and 2 of 15 where it did not. **"Valid" means the marker check passed and nothing more** | `model-trials.md` |
| **Text written twice, the same trial** (one letter for each note and shape, read by hand): with the first shape one letter of eight held the marker and also wrote the follow-up in its own words; with the third, one of four valid letters also wrote the side effects itself | `model-trials.md`, "Text written twice" |
| **Measured, the baseline of 2026-12-27 (R850; the stand-in, fictional, 32 calls, none failed), with 31's wording line kept:** no letter wrote the content twice, 0 of 7 and 0 of 3 as a 31 prompt was, and 0 of 7 and 0 of 3 with the numbered marker and the engine's sentence. A small sample: one run, ten letters with a marker in each arm. With the old wording too, the marker is left out when the instruction's "If" is false | `model-trials.md`, "A baseline with the old wording" |

**What the two measurements say together:** step 49 takes "do not write that content yourself" out from beside the marker, and the engine's sentence says the same once, at the end of the prompt. In this small sample the content was written twice only with the new wording (1 of 8, 1 of 4, against none). It shows a direction and no rate. So a reader of a migrated package's first run on dev looks for it (Owner action 2; R201's reading list).

**Closed (R871, R886).** The larger trial ran: 144 calls to the stand-in on fictional notes. With the sentence as drafted, text was written twice in 4 of 40 letters by the rule (3 of 40 by reading); with 31's line, in none of 35, but that line leaves the marker out whenever the instruction's own condition is false (5 of 5), and 32 refuses a reply that lacks an offered macro's marker (R664). A further trial of two stronger wordings of the engine's sentence gave 0 of 40 each, with the marker written every time. The owner ruled the shorter one (R886): the engine's first sentence ends "Say nothing else in the reply about what a marker stands for." Step 49 removes 31's line as ruled, and the reading-list line stays. Not tried: `ordered: true`, more than one marker, the third shape beyond one run, another model, a real note (`model-trials.md`).

**What the R658 trial does not show:** the deployed drafting agent; any open-weight model; a real note; more than one macro; an ordered node; whether a retry makes the model place the marker after all. Its test of a false condition for the first shape is thin, one note of eight; in a real job that case does not arise for the three placed instructions, since each macro is offered only when its classifier answers yes.

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** `tests/V31FrozenTests.cs` holds it.
- **Shared code is not changed.** `WorkflowMacroMechanics` is shared and is read, not changed. A change the builder finds it needs in shared code is a **block**.
- **32 stays a preview.**
- **No placeholder for a struct a later plan fills** (R168): `markers` replaces `ordered` here, on a node and in a struct alike.
- **`prompt.markers.sentence` is never `false` and never `null`.** It is `true` or a string. (`onEmpty.sentence` is another member and may be `false`.)
- **The engine's two sentences are R254's, word for word.** A test compares them byte for byte with the contract's text.
- **No phrase of the engine's is written into an author's instruction** (R653).
- **A retry never quotes the reply** (R20).
- **The rewriter never rewrites an author's test** (R153).
- **A static table changes only in the switch task.**
- **Every hand-written file is in the stored form,** and the hand-edit folders are edited by hand (R561, R579, R596).
- **Fictional inputs only.** Tests call no live service and no model. The session deploys no agent.
- **Every task ends green,** on its last commit, which is pushed. A task that cannot be brought green is a **block**.

## What is built

| Thing | Before | After | Ruling |
|---|---|---|---|
| `prompt` on an agent node, and in a `classifier` struct | `format`, `parts`, `ordered` | `format`, `parts`, `markers: { ordered, sentence }` | M10; R68 |
| `prompt.markers.sentence` | none | `true` for the engine's words, or a string for the author's | M10 |
| How to write a marker | in each instruction, by the author | once for each prompt, when a marker is offered | M4, M11, M13 |
| An ordered node | checked only | also told | M1; R254 |
| The publish report | | a note `own_marker_sentence` for each sentence that is the author's, with the sentence in full | M12, M20; R657 |
| An agent node's row | | `markerSentence`: `engine`, `author` or `not_sent` | R260 |
| `resolve.json` | | `prompt.markers` as the header writes it, and nothing more | R259 |

### The engine's sentences (R254 and R886, word for word)

> Each marker above is text in double braces. Write each one exactly as it is shown, braces included, once, at the place its instruction gives. Do not write the text a marker stands for; it is filled in afterwards. Say nothing else in the reply about what a marker stands for.

With `ordered: true`, in the same paragraph, one space after: "Write the markers in the order in which they are shown above." It is sent with one marker offered too. "The order in which they are shown" is `plan-28`'s order: the position of each offered marker in the text sent.

### The end of a prompt (R656)

A prompt is, in this order, on every route:

1. the body, composed;
2. the marker sentence, when a marker is offered in this run;
3. a route's schema with its trailer, where R486 or R547 asks for one;
4. the retry text, on a retry.

- **The join is R610's:** the body with its trailing line endings dropped, one blank line, the sentence, one line ending, each `LineEndings.Stored`.
- **It is left out when no marker is offered in the run,** and the row says `not_sent`.
- **A classifier never gets it:** its format is an object, so it places no macro. A classifier's question (`plan-23`) therefore never stands beside a marker sentence. Its struct still writes `markers`, as every agent node does (M10, R68), and its row says `not_sent`.
- **A retry keeps the sentence** and adds its own text after the schema.

### An author's sentence

- **One string, with no line break** (R193). It may hold plain text and `{{ snippet.<id>.content }}` placements of a snippet that has no tag in its body, `"if": null` and the format `plaintext` (M19, M20). Nothing else: no other placement, no read, no pipe, no `profile.*` (R49).
- **It replaces both of the engine's sentences,** the order sentence included. Publish cannot check its words against `ordered`; the report prints it so a reviewer can (M10, M12).
- **The report's note (R657):** `{ "node": "node.draft_plan", "note": "own_marker_sentence", "reasons": [ "<the sentence as every run sends it>" ] }`. For a sentence written in a macro's `classifier` struct the note is given once, with `node` the macro, `macro.<id>`, and not once for each generated classifier: the struct is one text, and no classifier sends it.
- **A snippet placed in it is listed under the node's `placements`** like any other (R259), **last, after the whole of the body** (`plan-28`, *Numbers*, point 3), with its number and `within` `[]`. Its `units` entry on the row has `placed` `true` and its hash when the sentence was sent, and `placed` `false`, `hash` `null`, `sent` `false` when it was not. **The row's `markerSentence` of `not_sent` is the reason R290 asks for, and no entry is written in `decisions` for it** (R851): no `if` was decided.

### The rewriter

| Step | What it does | On the fixtures (31's shape) |
|---|---|---|
| 45 | `"markers": { "ordered": <the value today>, "sentence": true }` in every agent node's `prompt` and every struct's; `prompt.ordered` is removed | 120 nodes, all `false` |
| 49 | Takes the 30-to-31 wording out of each macro's `instruction` (below), with a notice for each file it changes and for each near match it leaves | 22 files |

**Step 49, exactly (R653, R663).** "The wording line" is one line of the instruction equal, byte for byte, to the published sentence of `WorkflowMacroMechanics.Sentence` with **the macro's qualified id** in its marker (`notes.red_flags` for a macro in a folder). "A near match" is a line that holds the macro's marker and either of these fragments, and is not the wording line: "verbatim and nothing else at that place", or "it is filled in afterward".

| The instruction | What step 49 writes | On the fixtures |
|---|---|---|
| holds the wording line, and its marker nowhere else | the line becomes the marker alone, `{{ macro.<id>.content }}`, inline as it is today; every other line, a blank line before or after included, stays | 21 |
| holds the wording line, and the same marker on another line too | the whole line is removed, with one blank line before it where there is one (R663) | 1 (`self_read`) |
| holds a near match | nothing; the notice says the wording was changed by hand and is left | 0 |
| holds its own marker, no wording line and no near match | nothing, and **no notice** (R851) | 3: `section_intro` and `section_close` in `composer-macros`, `problem_close` in `edge-unruled-whitespace`, each placed by a node in a package that publishes |
| after the edit, is the marker alone | as the first row; the notice adds that the instruction names no place, so the marker will stand where the model puts it | 5 |

Before and after, for `macros/follow_up.md`:

```json
"instruction": [
  "If the draft books a follow-up visit, the follow-up line goes after the first paragraph.",
  "",
  "If so, write {{ macro.follow_up.content }} verbatim and nothing else at that place; do not write that content yourself — it is filled in afterward."
]
```

```json
"instruction": [
  "If the draft books a follow-up visit, the follow-up line goes after the first paragraph.",
  "",
  "{{ macro.follow_up.content }}"
]
```

**Every notice of step 49 carries this warning, in full (R664):**

> If this instruction tells the model to write nothing in some case, the reply will be refused in that case: a macro that is offered must have its marker in the reply. Decide whether the macro is offered with its `if` or its question.

- **Step 45 writes no notice** (R851). It changes nothing a model is sent by itself; the added sentence is in part 09 § 4.12 and in R201's reading list.
- **Why every notice:** a rewriter cannot tell such wording from any other, and the trial measured what it does: 2 valid replies of 15.
- **The marker's form does not change:** it stays inline, so the reply check asks what it asked before.
- **Steps 45 and 49 run where steps 44 and 48 run** (`plan-27`): after `plan-26`'s steps 50 to 53a and before `DerivedStep`.
- **An instruction with no marker of its own** (12 files, and `wrap_up`'s two) is left, with no notice: it is step 62's.
- **The six "otherwise nothing" files are among the 22** (counted by the second reader and again by the planner: each holds the wording line). So step 49 does edit them: the wording line becomes the marker alone, with a notice. Their "otherwise nothing" clause is not reworded here; that is step 62's (R664).
- **What a model is sent after this plan,** for a node that offers `follow_up`: the instruction's first line, a blank line, `{{ macro.follow_up.1.content }}`, and after the body the engine's sentence. The R658 trial measured this shape: 24 of 24.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The marker sentence stands after the body and before a route's schema and retry text, joined as R610 joins a question. | R656 |
| D2 | An author's sentence is listed in the publish report as the note `own_marker_sentence`; for a struct, once, under the macro. | R657; the struct's `node` is the plan's own |
| D3 | Step 49 takes out only the exact wording line; a near match, as defined above, is left and reported. | M16; R28; judged sound by the reviewer |
| D4 | Where the wording line holds a marker that also stands elsewhere, the whole line goes. | R663 |
| D5 | Every notice of step 49 carries R664's warning. The six "otherwise nothing" files are among the 22, so their wording line is edited; their "otherwise nothing" clause is not reworded here. | R664 |
| D6 | A snippet a marker sentence places is numbered last and has a `units` entry whether or not the sentence was sent. When it was not, `markerSentence: not_sent` is its reason and no decision is written. | R259, R290; R851 |
| D9 | Step 45 writes no notice; an instruction step 49 leaves unchanged, with no near match, gets none. | R851 |
| D10 | A stored plan that holds `prompt.ordered` and no `prompt.markers` is refused at a job's start, never run with a guessed sentence. | R877; `plan-28`'s rule for `number` |
| D7 | New sentences and notices are drafts until slice 6's review, each listed in the pull request. | K44; R339 |
| D8 | `example-macros` and `example-macros-warnings` stay refused. | part 09, step 62 |

## Owner actions (not tasks)

1. Approve the plan: `sudo factoryctl add plan …` under area 14.
2. After this plan's merge, on dev: read one job of `edge-missing-marker` on a fictional note where the macro is offered. The prompt shows the numbered marker and the engine's sentence after the body; the letter holds the macro's text once, **and does not also say the same thing in the model's own words** (R850: the trial saw that once in eight letters with the new wording, and never with the old). This is R201's line "numbered markers and the marker sentence", with a line added for text written twice.
3. **After this plan's merge, publish again every 32 package on dev.** A package published before it holds `prompt.ordered` and no `markers` in its stored `resolve.json`, and its next job is refused at the start with a sentence that says so.
4. Nothing is needed from the other agent: no agent's version or instructions change.

## Review Focus

1. **Patient text, or the clinician's details, sent in a sentence the report prints in full** → `MarkerSentenceTests.AnAuthorsSentence_PlacesOnlyPlainSnippets`, with a snippet that has an `if`, one with a tag in its body, one that is Markdown, a read of an input and a read of `profile.*` (Task 2).
2. **An instruction left with no marker by step 49** → `Step49Tests.EveryInstructionItChanges_StillHoldsItsMarkerExactlyOnce`, over all 22, `self_read` included (Task 4).
3. **A folder macro's wording missed because its id is qualified** → `Step49_MatchesAFolderMacro_ByItsQualifiedId` (Task 4).
4. **A node that offers no macro sent something new** → `ANodeThatOffersNone_SendsWhatItSentBefore`, over every fixture node (Task 5).
5. **The engine's words drifting from the ruled words** → `TheEnginesWords_AreTheRuledWords_ByteForByte` (Task 3).
6. **The sentence standing after a schema, or twice on a retry** → `TheSentence_StandsAfterTheBody_AndBeforeASchema_AndBeforeRetryText` and `ARetry_KeepsTheSentence_Once` (Tasks 3 and 5).

---

### Task 1: The contracts, pushed and not pinned

**Files (`external/consultologist-package-format`, `external/consultologist-provenance`, on `m40-build`):** schemas `node-agent` and `macro` (`prompt.markers`; `prompt.ordered` gone), `resolve`, `publish-report` (the note); `sentences.json` (the engine's two sentences as engine text; a missing `markers`; `sentence` `false` or `null`; a line break in a sentence; what a sentence may not place; `profile.*` in a sentence; step 49's notices, with R664's warning); the hand-written schema instances; a `stored-form` pair; `scriban-dialect.md` (the marker-sentence site); `provenance-record.md` (`markerSentence`); `package-format-v32.md`. Conformance folders are exported in Task 5.

- [ ] **Step 1:** Edit; check; push. Do not move the pin. Copy what Tasks 2 to 4 need into `tests/Fixtures/V32Placements/_contracts/`. Full suite unchanged. Commit and push.

### Task 2: The reader and the checks, behind a parameter

**Files:**
- Modify: `V32/SourceParser.Nodes.cs`, `SourceParser.cs` (a macro's struct), `SourceModel.cs`, `Templates/SourceTemplates.cs`, `Templates/SiteReads.cs` and `TemplateSite.cs` (the site `MarkerSentence`); behind `markerSentences`, `false` until Task 5. **Not** `SourceShapes.cs` or `Format/StoredOrder.cs`.
- Create: `src/Consultologist.PackageFormat/V32/Templates/MarkerSentenceCheck.cs`; `tests/V32Templates/MarkerSentenceTests.cs`

**Interfaces:**
- Consumes: `SourcePrompt`, `plan-26`'s record of a struct's `prompt`, with `plan-27`'s `Format`; a node has no prompt record and its `prompt` is read from the header (`plan-27`, Task 2). The package's snippets as the copy holds them, `SourceIndex<SourceTextEntry>` (`SourcePackage.Snippets`, `V31/SourceModel.cs:68`); no new lookup type.
- Produces: `SourceMarkers(bool Ordered, JsonNode Sentence)`, as `SourcePrompt.Markers` on a struct and read by `SourceMarkers.Of(JsonObject prompt)` on a node; `MarkerSentenceCheck.Check(string subject, SourceMarkers markers, SourceIndex<SourceTextEntry> snippets, string path) : IEnumerable<SourceRefusal>`; `MarkerSentenceCheck.Known(SourceMarkers markers, SourceIndex<SourceTextEntry> snippets) : string?`, the author's sentence as every run sends it, `null` for `true`; `MarkerSentenceCheck.Placed(SourceMarkers markers) : IReadOnlyList<string>`, the snippet sites the sentence places, which `plan-28`'s list takes last.

- [ ] **Step 1:** Tests: `Markers_IsRequired_OnEveryAgentNode_AndInEveryStruct`; `PromptOrdered_IsRefused_AsAGoneName`; `Sentence_False_IsRefused`, `…_Null_IsRefused`, `…_AnEmptyString_IsRefused`; `ASentence_WithALineBreak_IsRefused` (R193); *Review Focus* 1; `ASentence_MayNotPipe_OrPlaceAPart_OrAMacro` (M19); `Known_GivesTheSentenceWithItsSnippetsFilledIn`; `ASnippetInASentence_IsListedLast_WithAnEmptyWithin`.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 3: The sentence in the prompt, the row and the report, written and not called

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/Templates/MarkerSentence.cs`; `tests/V32Templates/MarkerSentenceJoinTests.cs`
- Modify: `V32/Templates/AgentTurn.cs` (an overload of `Prepare`), `Publish/PublishReport.cs` (the note, behind the parameter)

**Interfaces:**
- Consumes: `QuestionText.Join`'s rule for trailing line endings (`plan-23`), restated here and not called.
- Produces: `MarkerSentence.Engine(bool ordered) : string`; `MarkerSentence.Join(string body, string sentence) : string`; `MarkerSentence.Sent(SourceMarkers markers, int offered) : string`, one of `engine`, `author`, `not_sent`.

- [ ] **Step 1:** Tests: *Review Focus* 5, with and without the order sentence; `TheOrderSentence_IsSentForOneMarker`; *Review Focus* 6's first; `Join_DropsTheBodysTrailingLineEndings_AndWritesOneBlankLine`, on `\r\n`; `WithNoMarkerOffered_NothingIsAdded_AndTheRowSaysNotSent`; `AnAuthorsSentence_ReplacesBoth`; `AClassifier_NeverGetsIt`; `TheNeutralText_HoldsTheSentenceToo`; `TheReport_ListsEachAuthorsSentence_InFull`; `AStructsSentence_IsNotedOnce_UnderTheMacro`; `ASentencesSnippet_HasAUnitsEntry_SentOrNot` (D6).
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 4: Steps 45 and 49, and the hand edits, not wired

**Files:**
- Modify: `src/Consultologist.PackageFormat/Migration32/PlacementSteps.cs` (`MarkersStep` for 45, `MarkerWordingStep` for 49, each an `IRewriterStep`); `tests/V32Renames/RewriterTests.Placements.cs`; `tests/V32Renames/data/placement-steps.json`
- Create, under `tests/Fixtures/V32HandEdits/_markers/<package>/files/`: every agent node file and struct of the hand-edit folders with `markers` in place of `ordered`, and the two `macros/follow_up.md` with the wording line made the marker alone; their `notices.json` entries, `{ file, text }`, with R664's warning. In the stored form.

- [ ] **Step 1:** Tests: `Step45_WritesMarkers_FromTheNodesOrdered_AndRemovesIt`, with a node that is `true`; `Step45_ActsOnAStruct`; *Review Focus* 2 and 3; one test for each row of step 49's table; `Step49_KeepsABlankLineBeforeAndAfter` (`letrozole_prescription_text`); `Step49_RemovesTheWholeLine_WhereASecondMarkerStands` (R663); `ANearMatch_IsLeft_AndReported`, for each of the two fragments; `Step49_WritesANotice_ForEachFileItChanges_AndEachNearMatchItLeaves_WithTheWarning`; `Step49_LeavesAnInstructionWithItsOwnMarkerAndNoWording_Unchanged_WithNoNotice` (the three files named in the table); `Step45_WritesNoNotice` (R851); `Step49_EditsTheSixOtherwiseNothingFiles_AndLeavesTheirClause`; `Step49_LeavesAnInstructionWithNoMarkerOfItsOwn_WithNoNotice`; `Step49_ReadsTheWordingFromTheSharedConstant`; `RaisedFrom31_DoesNotReadTheMarkersFolder`. The files each row meets, on the fixtures as raised, go in the data file.
- [ ] **Step 2:** Implement and write the hand edits. Full suite. Commit and push.

### Task 5: The switch

**Files:** `V32/SourceShapes.cs` and `V32/Format/StoredOrder.cs` (`markers`, and `ordered` out of `prompt`); `ResolveCompiler.Entries.cs` (`prompt.markers`; a sentence's snippets last in `placements`); `V32/Templates/AgentTurn.cs` (the caller), `Run/RecordRows.cs` (`markerSentence` on every agent row); `Harness/OfflineHost.cs`; `WorkflowPackageMigration31To32.cs` (the two steps wired); `src/Consultologist.Api/V32/` wherever a turn is prepared (the builder lists each); `markerSentences` on; the pin; `tests/V32Catalogue/sent-before.json`; goldens, snapshots, conformance; the files of `_markers/` moved into their folders; `tests/Fixtures/V32Placements/_contracts/` deleted.

**The hand-written 32 packages this task edits by hand** (each needs `prompt.markers` in place of `prompt.ordered` on every agent node and struct): `tests/Fixtures/V32/quoted-judgement/`, `per-leaf/`, `classifier/`, `gates/`, `macro-classifier/`, `placements/` (which also gains a node with an author's sentence that places a plain snippet, and an ordered node that is told); the E2E `Fixtures32.cs`; and every `tests/V32*` test that builds a package with an agent node in code, which the builder converts and lists.

**The conformance families that move:** `schemas`; `refusal-packages` (every case with an agent header; new cases for each refusal of Task 2); `dialect-goldens` (the expected prompt of every case that offers a marker gains the sentence); `compiled-documents`; `placements` (a node with each kind of sentence); `stored-form`; `migration-vectors`.

**Earlier plans' tests this task turns:**
- `plan-02`: the tests that pin `prompt.ordered` (step 15's, and the reader's).
- `plan-26` as `plan-27` left it: `ThePromptHoldsFormatPartsAndOrdered_AndNoMarkers`, renamed for `markers`.
- `plan-19`'s folder test; `plan-21`'s `StoredOrderTests` and `stored-form` family.
- `plan-13`: `SentBytesTests`. The `inputHash` of each node that offers a macro in the stubbed run is replaced again: the sentence is added and, for `follow_up` and `letrozole_prescription_text`, the wording goes. A changed `inputHash` on a node that offers no macro, or any moved output or deliverable hash, is a **block**.
- `plan-23`: `QuestionJoinTests` **must pass unchanged**. `plan-13`'s route test **must pass unchanged**.

- [ ] **Step 1:** Failing tests: `AStoredPlanWithOrderedAndNoMarkers_IsRefusedAtItsStart` (D10); `AnUnsentSentencesSnippet_HasNoDecision_AndTheRowSaysNotSent` (R851); `ANodeThatOffersAMacro_SendsTheSentenceAfterItsBody`; *Review Focus* 4; `AnOrderedNode_IsTold`; `EveryAgentRow_HasMarkerSentence`; `ARetry_KeepsTheSentence_Once`; `TheMigratedInstructions_StillPublishAndPlace`; `EveryHandWritten32Package_PublishesAfterTheSwitch`.
- [ ] **Step 2:** Move the pin; edit the two static tables; turn the parameter on; wire; move the hand edits; edit the hand-written packages. Regenerate, and read the diff. **What moves:** `prompt` on every agent node header and entry and in every struct; 22 macro files' `instruction`; the `inputHash` and the seven-day text of each node that offers a macro; `markerSentence` on every agent row; the publish report's schema, with no note on any fixture; `sourceHash`, `resolveHash` and `lockHash` of every package. **What must not move:** a stub reply (the marker is unchanged since `plan-28`, and a stub is seeded by its row key); any output or deliverable hash; the `inputHash` of a node that offers no macro. Anything else is a **block**. Export conformance, push, re-pin.
- [ ] **Step 3:** Documents: `package-format-v32/index.md`, `engine-v32.md` (an ordered node's macros must be placed in the order of the places their instructions give, R255; R664's warning). Full suite; `.github/scripts/run-e2e.sh`. Open the pull request into `m40-build`, listing every notice of step 49 and each prompt whose bytes changed, shown before and after; what the trial and the baseline found on text written twice, with their sizes; and Owner actions 2 and 3.

---

## Not in this plan, and carried

- **Step 62, slice 6:**
  - the six files that say "otherwise nothing" (`house_style`, `notes.red_flags` and `notes.safety_net`, in each of the two example packages) are reworded by hand (R664);
  - the 12 instructions that hold no marker, and `wrap_up`'s two, are written;
  - the two example packages' deliverables.
- **Slice 6's review of sentences:** every sentence and notice drafted here; that a retry speaks of "placement <n> of macro '<id>'", a word the model never sees; that no trial has measured a retry.
- **R201's reading list:** on each migrated public package, an instruction that tells the model to write nothing in some case; **and a letter that holds a macro's text and also says the same thing in the model's own words** (R850). The list's data is `plan-39`'s and the dev-run checklist is `plan-46`'s; each takes the line.
- **Area 15:** the record's other members and names at storage 13.
- **Milestone 41:** how History words a marker sentence (R25).
- **Every later plan** edits the hand-edit folders by hand (R579).
- **Later:** a repeat of the trials when an open-weight model is chosen (P29); a trial of a retry.

## Verification (end to end)

1. The build, the suite and the browser suite are green on each pushed head; `V31FrozenTests` passes with its hash unchanged.
2. `SentBytesTests` differs only on nodes that offer a macro, as listed; `QuestionJoinTests` is unchanged.
3. `scripts/migrate-workflow-package.cs --to 32 --hand-edits` on `edge-missing-marker`, then `check-workflow-package-v32.cs`, exits 0; its node `letter` has `prompt.markers` `{ "ordered": false, "sentence": true }`, and its `macros/follow_up.md` ends with the marker alone.
4. The owner's, on dev: Owner actions 2 and 3.

## Not verified while planning (the builder reports, and stops where noted)

- **Every count is on 31's shape.** What steps 45 and 49 meet after `plan-19`, `plan-23`, `plan-26` and `plan-27` is counted by the builder into the data file.
- **Which fixture nodes offer a macro in the stubbed run.** The bound is the five placing nodes.
- `Raised.From31` does not read a folder whose name begins with `_` (`plan-23` D8; `plan-39`); Task 4's test holds it for `_markers`.
- **How often a model writes a macro's content twice.** Two small measurements point one way; neither gives a rate, and neither is on the deployed agent.
- **Whether any 32 package is published on dev** when this plan merges. If none is, Owner action 3 is empty.
- **Whether a model places the marker on a retry** after it left one out. Not measured.
- **Production packages** were not read: how many carry the wording changed by hand, how many say "otherwise nothing", how many are ordered.
- Not read in full: parts 02 to 05 and 07 of the design; `plan-02`, `plan-13`, `plan-17` and `plan-23`, read by search; the trial's replies beyond the 24 read by hand.

## Revisions (2026-12-26, after the owner's rulings, the trial and the independent review)

| Source | Change |
|---|---|
| R650 | The area is three plans; this is the third |
| R653 | The wording line becomes the marker alone; no phrase of the engine's is written into an instruction |
| R656, R657 | Where the sentence stands; the note's name |
| R658 | The trial is run and cited as measured, with what it does not show, as corrected: the first shape is the real wording of the three placed instructions |
| R663; finding 11 | The whole line goes where a second marker stands; the qualified id; blank lines kept; "a near match" defined by two fragments; the marker counts corrected |
| R664 | Every notice carries the warning, printed in full; the six files are step 62's |
| Finding 5 | A sentence's snippet is numbered last and has a `units` entry whether or not the sentence was sent |
| Finding 7 | The switch names each hand-written 32 package and each conformance family |
| Finding 14 | A stub reply does not move here; the constraint names `prompt.markers.sentence`; the contracts folder is deleted at the switch; the note's `node` for a struct is stated |
| Finding 16 | The trial's result replaces the draft's proposal; the "otherwise nothing" shape is carried to step 62 and R201's reading list |
| Finding 19 | The retry's wording is carried to slice 6's review |
| The unruled choice | Step 49 takes out only an exact match (D3); the reviewer judged it to need no ruling |

**Ruled after the revision (2026-12-26):** the publish note for an author's sentence in a macro's `classifier` struct is given once, naming the macro, and not once for each generated classifier (R666).

## Revisions (2026-12-27, after the second independent read and the baseline)

| Source | Change |
|---|---|
| Finding 2; R850 | "24 of 24 valid" is said to mean the marker check only; the trial's "text written twice" and the baseline with the old wording are stated with their sizes; Owner action 2 and R201's reading list gain the line |
| Finding 3 | A stored plan with `prompt.ordered` and no `markers` is refused at a job's start (D10); publishing again on dev is Owner action 3 |
| Finding 6; R851 | Step 49's table gains the row for an instruction with its own marker and no wording, three files, no notice; step 45 writes no notice (D9) |
| Finding 7 | `SnippetLookup` is replaced by the copy's `SourceIndex<SourceTextEntry>`; `SourcePrompt` is `plan-26`'s, and a node's `prompt` is read from the header |
| Finding 10; R851 | `markerSentence: not_sent` is the reason for an unsent sentence's snippet; no decision is written (D6) |
| Finding 12 | The six "otherwise nothing" files are among the 22, so step 49 edits their wording line and leaves their clause (D5); `Raised.From31` and `_` folders is settled |
| R871, R877 | The larger trial ran (144 calls): text written twice in 4 of 40 letters with the sentence as drafted, none in 35 with 31's line, which leaves the marker out when its own condition is false and so would be refused at 32 (R664). D10's refusal at a job's start is ruled (R877) |
| R886 | The engine's first sentence gains "Say nothing else in the reply about what a marker stands for." after a further trial (0 of 40 written twice). Step 49 removes 31's line as ruled; the reading-list line stays |
