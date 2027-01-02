# specVersion 32 classifiers with a `question`, and a `judgement` that may answer `null` Implementation Plan (Milestone 40, area 12, second pull request; area id `12b`)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 12 in one plan. The owner ruled its fifteen open points (R604 to R618), and R604 cut the area into two pull requests; this is the second. The words a model reads for `null` were tried on the stand-in model (R612; `model-trials.md`). An independent reviewer, who did not write the draft, then read it against the sources and counted the fixtures with scripts of its own; its findings are applied, and the owner's rulings R619 to R623 are in place of the points it raised. The section *Revisions* at the end lists what changed. A second independent reader, who had seen neither the draft nor the first review, read it on 2026-12-27; its findings are applied and the owner ruled its points (R846 and R847). A third independent reader read the plan as revised on 2026-12-27; its findings are applied, each checked against the source first, and the owner ruled its points (R896, R898). A fourth independent reader read the plan as revised on 2026-12-28; its findings are applied, each checked against the source first, and the owner ruled its points (R950, R951). **Changed 2027-01-02** after the fifth read (R1012, R1022, R1024): the area's id; version 3 written outright; how step 57e counts; what a held notice's `text` holds.

## Context

Area 12 opens slice 3 (#1607), after area 10. It is two pull requests (R604). The first, `plan-22-leaves.md`, builds the record of each leaf and `FormatLeaves`, which this plan reads. This plan holds #1416, the hand edit that part 09 numbers 47 (a hand edit: it has no class and no entry of the rewriter's step list), and rewriter steps 47b, 57, 57a and 57b, step 57c for templates (R621; the number is in part 09 § 4.9 by R770), step 57d (the notice on an object that can now be empty, R847; part 09 § 4.9) and two notice steps of R898, steps 57e and 57f (part 09 § 4.9 has a row for each, marked there as this plan's working numbers).

**Not this plan's:** everything in `plan-22`; a macro's `question` and its `classifier` struct, and steps 51 to 53a, which are area 13's (R618); an input's `leaves` (area 15); `x-patientData` (slice 5); History's line for a question (Milestone 41, R25); the switch that combines classifiers (not built, P3).

The build is run by factoryctl as area `12b` of build `m40`, on branch `m40-area-12b`, into `m40-build` (R1012: the second plan of an area takes the area's id with a `b`; area 12's own plan is `plan-22-leaves.md`). The issue is titled `M40 build, area 12b: classifiers with a question, and a judgement that may answer null`. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a classifier holds its question in a `question` member that the engine places after the body; a `judgement` may answer `null` when the text does not settle the question; and every read of that answer, in a rule or a template, is held to four forms, so that "could not tell" is never counted as a yes or as a no by accident.

**Architecture:** only `V32` code changes, and no shared file. "Is a classifier" is one function over `plan-22`'s `FormatLeaves`. The question is joined to the composed body before anything else is added to a prompt (the copy of `V31/Templates/AgentTurn.cs:74-78`), so `plan-17-quoted-and-evidence.md`'s trailing schema (R486, R547) and the retry text still come last. The four forms are checked where the checker types a comparison, with the read marked by `FormatReads` as a `judgement`'s `answer`; a second check holds a template's condition to the same forms (R615). The registry's `judgement` and a third version of the `judgement` agent carry the nullable answer (R549). The new pieces are written and tested before anything calls them; one switch task wires them, moves the pins and regenerates the goldens (R331, R332).

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/04-nodes-and-producers.md` §§ 7, 8.1 and 13; `01-files-and-members.md` § 7.2; `03-rule-language.md` §§ 5.1 and 7; `06-templates-and-macros.md` § 2.4 and the dialect's § 4; `08-record-and-patient-data.md` §§ 5.6 and 12.2; `09-migration-and-switch.md` §§ 4.7 and 4.9 (steps 47, 47b, 57, 57a, 57b, 57c, 57d, 57e, 57f); `producers.md`, round 8, read in full; `design-rulings.md`, R12, R18, R29, R33, R49, R64, R65, R67, R71, R78, R120, R199, R276, R527, R547, R549, R579, R580 and R604 to R626 (of which this plan applies R609 to R621 and R623), R770, R846, R847, R874, R896 and R898; `open-decisions-proposals.md`, E1, E41, E42, E44 and E80; `package-questions.md`, P1, P9 and P32; `model-trials.md`, the trial of 2026-12-26 for R611, and the earlier trial of the question's place (320 calls). Also `design-rulings.md`, R920 and R930 (ruled after the third read's revisions), and R950 and R951 (the fourth read). Also `design-rulings.md`, R969. Also R1012, R1022 and R1024 (the fifth read).

## Counted and read for this plan

Counted by script over the 25 fixtures (`/home/factory/Projects/M40/scratch-area12/count.py`, `flow.py`), and counted again by the reviewer with its own scripts (`/home/factory/Projects/M40/scratch-area12-review/`). `plan-19-concept-nodes-replaced.md`'s hand-written folders do not exist yet and are not in these counts.

| Fact | Basis |
|---|---|
| 17 agent nodes are classifiers by round 8's rule as `Raised.From31` takes the fixtures (16 on `migrated/` alone): 9 on `judgement`, 8 on a package's own format (`verdict` twice, `triage_answer` twice, `scope_answer`, `letter_check`, `follow_up_answer`, `tone_answer`). All are `generated`, `onInvalid: fail`, `failIfEmpty: null`, with no parts. The rule is decidable on every fixture format | counted twice |
| 7 of the 17 are in the three packages that do not publish at 31: 6 `judgement` nodes in `example-macros` and `example-macros-warnings`, and `example-nested-note/nodes/refine/judge.md` (format `verdict`). 10 are in packages that publish: 3 `judgement`, 7 package formats | counted twice |
| Only 3 of the 9 `judgement` nodes hold a question: each ends with one blank line and then one question line. The other 6 have a body of one placement and a blank line | counted twice |
| In all 8 package-format classifiers the instruction comes **before** the text read, which is the last line. In `tone` both are on one line | counted |
| The fixtures hold 9 reads of a `judgement`'s `answer`, all `=== true`, each in a macro's `if` (one under an `and`). No template, renderer or deliverable reads one | counted twice |
| 31 checks that a `judgement` node's prompt asks something, on the format name `judgement` only | read, `V31/Templates/SourceTemplates.cs:273-292` (A11-013) |
| A prompt is the composed body, then for a custom route a trailer and the schema, then any retry text | read, `V31/Templates/AgentTurn.cs:74-78, 129-141` |
| A body is everything after the closing fence's line end, its last line ending included | read, `V31/FrontMatter.cs:34` |
| **The join of R610 gives the three migrated `judgement` nodes the bytes they send today only when the last value the body places does not end in a line ending and is not empty.** If it ends in one, two line endings stand before the question where today there are three. If it is empty (a loop with no items, a placed `null`), two stand where today there are four, since every trailing line ending of the composed body is dropped | computed by the reviewer on the three bodies, with `\n` and with `\r\n` |
| No fixture scenario value ends in a line ending. `test/general`'s classifier places an agent's reply last, and no trim of an agent's text reply was found in `V31/Run/PlanRunner.Agents.cs`, `MacroReply.cs` or `RunAgentNodeV31Activity.cs` | checked; read |
| The deployed `judgement` agent's instructions read: "Answer in the `answer` field: true for yes, false for no. Choose the single best-supported answer from the text given; if the text does not settle the question, answer false and say so in the reason." Its built-in schema is strict, with `answer` a boolean | read, `external/consultologist-agents/agents/judgement.yaml` |
| At 31 an object is never empty on an agent node; `plan-15-retrieve.md` (D7) and `plan-20-list-operations.md` (D13) apply `EmptyValue` to `retrieve`, `detect`, `computed` and `call` only | read, `V31/Run/PlanRunner.Agents.cs:247-253` |
| **A placed boolean writes `true` or `false`, and a placed `null` writes nothing.** Placing a leaf that is not text is allowed: text, a date, a boolean and a number are written; only an object or a list is refused (A07-007) | read, `external/consultologist-package-format/v31/scriban-dialect.md` § 3, lines 109 and 114 to 117; `V31/Templates/TemplateValues.cs:85-91`; part 06, line 71 ("A `null` output renders as nothing") |
| A body's `if` may test recorded facts only. A data value is refused there, except the guard, tested bare or with `!= null`. A renderer's body may test its own `value` | read, the dialect's § 4, lines 133 to 160 |
| **31's guard accepts only a read whose format is an object, or a union of objects and `null`.** A `boolean \| null` answer is not one, so `{{ if node.x.value.answer != null }}` outside a renderer is refused by the copied code, with the sentence for a test of a data value. The first revision of this plan, and the fact given for R626, called it reachable; it is not until the guard is widened (R846) | read by the second reader and by the planning agent, `V31/Templates/SourceTemplates.cs:603-629` and `:652-662` (`IsPresence`) |
| `sent-before.json` holds only the 22 fixtures that publish | read, `plan-13-catalogues-and-using.md`, D13 |
| Under today's words every question a note does not settle is answered `false` (48 of 48). Under R619's words it is answered `null` (48 of 48), and no settled question is (0 of 96). **That trial put the question before the note** (`/home/factory/Projects/M40/scratch-trials/null_answer.py`, line 49), and this plan sends it after | measured on the stand-in, 288 fictional calls, `model-trials.md`; the script read by the third reader and by the planning agent |
| The question's place was tried once, under earlier words: 320 calls, the question after the note against before it. No difference was shown; the one pair that differed answered `false` twice with the question after, where `null` was expected | read, `model-trials.md`, lines 176 to 193 |
| **R619's words with the question after the note,** which is what 32 sends. Run 2026-12-27 (R896; `model-trials.md`): 288 calls, the question after the note in this plan's join; `null` on 48 of 48 unsettled questions, `false` on none, no settled answer of 96 moved, and no question differed from the order tried first. The sample is 16 unsettled questions | R896 |
| 16 of the 22 `concept_list` agent nodes hold a 31 `failIfEmpty` sentence, and no other object-format agent node does (0 of 23). The rewriter runs before the hand-edit folders are laid over, so its steps still meet those 22 nodes | counted by the third reader; read, `plan-19-concept-nodes-replaced.md`, *The nodes, counted* and D4 |
| 31's `AsksNothing` returns `false` unless the header's `format` is the string `judgement`. `plan-17`'s step 37 writes that format as an object on every node | read, `V31/Templates/SourceTemplates.cs:273-276`; `plan-17`, D16 |
| 31 holds a test that ties the `judgement` agent's built-in schema to the registry format | read, `tests/V31ContractsTests.cs:299-318` |
| At 31 a second templated member of an agent node, `parts`, is wired in the graph, the scopes, the expression sites, the function resolver, the bounds and the composer | read, `V31/SourceDerived.Graph.cs:310`, `SourceScopes.cs:244`, `SourceExpressions.cs:235`, `SourceResolve.Functions.cs:490`, `SourceBounds.cs:99`, `Templates/SiteReads.cs`, `Templates/TemplateSite.cs`; `Templates/AgentTurn.cs:68` composes one entry's body |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under the two `V31/` source folders or `external/…/v31/` changes; `tests/V31FrozenTests.cs` holds it. `external/consultologist-agents/agents/judgement.yaml`, which 31 attests, is not touched.
- **Shared code is not changed by this plan.** A change the builder finds it needs there is a **block**. `WorkflowStubOutputs`, which is shared, reads a type array and has no `anyOf` branch, so the registry's `judgement` stays a type array whatever the agent's own file needs.
- **32 stays a preview**, admitted only through `WorkflowPackages__PreviewSpecVersions`.
- **A rendered question is kept for life, so it holds no patient text** (R33; part 08 § 5.6). Whatever a question may place is checked at publish, a snippet folder's item included.
- **The words a model reads are fixed by ruling** (R619) and are not the builder's to change. A change is a **block**.
- **A judgement change in content is made by the agent doing the work, and the author is told** (A14). Each is an entry of the package's `notices.json`, as `{ file, text }` (`plan-19`, D7), and is listed in the pull request.
- **No placeholder for a struct a later plan fills** (R168). A macro gains no member here.
- **Storage stays 13,** changing in place while 32 is a preview.
- **Every hand-written file is in the stored form** with its derived members (`plan-21-formatter.md`; R596), under its folder's `files/` (`plan-19`, D4), and `plan-19`'s folders are edited by hand (R579).
- **Fictional inputs only.** Tests call no live service and no model. The session deploys no agent. Commits are signed by the build user's key; nothing is merged, tagged, released or deployed by the session.
- **No agent definition is published by the session** (R1024). `judgement@3` reaches the public `agent-definitions` registry at the contracts' release, published by the other agent through a script change made in `plan-46`.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.

## What is built, and what is not

| Thing | Before this plan | After | Ruling |
|---|---|---|---|
| A classifier | an agent node like any other; `judgement` alone is checked for a question | an agent node whose format is flat with a closed leaf: `question` required, and refused on any other node | R609; round 8; R12; P1 |
| Where the question is sent | in the body, wherever the author wrote it | after the body and one blank line | R610; E41 |
| The rendered question | not recorded apart from the prompt's hash | `question` on the row, kept for life | R613; R33 |
| `judgement`'s `answer` | boolean | `boolean \| null`; `null` when the text does not settle the question | round 8; R527 |
| The `judgement` agent | version 2 (`plan-17`) | version 3, with R619's instructions; versions 1 and 2 stay listed as they are | R549, R617, R619, R1022 |
| A rule on a `judgement`'s `answer` | any form | `=== true`, `=== false`, `=== null`, `!== null`; every other read refused, inside a list operation too | R65, R78, R620 |
| A template's condition on that answer | as the dialect's § 4 | the same four forms, spelled `==` and `!=` | R615 |
| An empty object on an agent node | never empty (as 31) | empty by `EmptyValue`'s one rule, on every agent node on an object format | R623 |
| A macro's `question` and `classifier` | none | none: area 13 | R618 |

### A classifier and its question

- **`Classifiers.IsClassifier`:** an agent node whose format is an object, every member a leaf that is not a list, at least one of them kept by its type (a boolean, an enum, a constant: a leaf whose `keptBecause` is `closed_type`, never one kept by an author's mark, `plan-31`), every other one text; and at most one member that is the evidence member, narrowed or not. **The evidence member is found on the format before its keywords are applied, by `plan-17`'s `EvidenceShape.IsNullableEvidence`;** under `"x-evidence": "quoted"` it is a list and under `none` a member that can only be `null`, and in both it is left out of the test of the other members. Any other list leaf, a number (with an `enum` or not, R902) or a date leaf makes it no classifier. `concept_choice` and `proposed_terms` (`plan-19`) hold a list and are not classifiers.
- **`question`** is an array of lines beside `prompt`, after it in the stored order (part 01 § 7.2). It is required on a classifier and refused on any other node. Publish refuses one that is `[]`, or whose text outside its placements is only white space and which cannot be rendered in full at publish; one that places only snippets is rendered at publish and refused when blank.
- **What it may place** (round 8; P9; E42, E44; R64): a snippet with `"if": null` that itself places only what a question may place, spelled `{{ snippet.<id>.content }}` or `{{ snippet.<folder>.<id>.content }}` (R614: `"if": null` and nothing more of M20's); inside a loop over a snippet folder, `item` and `{{ item.title }}`; a kept leaf of an input or of a node (`{{ input.visit_kind.value.title }}`, `{{ node.triage.value.value }}`).
- **A snippet folder's item read in a question is checked as a placed snippet is:** its header's `if` is `null` and its body places only what a question may. An item whose body places `{{ input.consult_draft.content }}` would put patient text in a string kept for life, and is refused.
- **Refused in a question:** a template `if` or loop, a renderer pipe, **the trimming form `{{~ … }}` or `{{ … ~}}` (R614)**, a bare snippet, text of an input or a node, `profile.*`, `run.*`, a macro, a part.
- **A value that can be `null`** needs a guard in the node's own `if`; publish refuses the question otherwise, with round 8's sentence naming the two fixes.
- **The join (R610).** The prompt's text is the composed body with every trailing line ending dropped, then one blank line, then the question's lines joined by `LineEndings.Join` (R199), then one line ending. The blank line and the final ending are `LineEndings.Stored`. `plan-17`'s trailing schema (R486, R547) and the retry text follow as they do today. **This is byte-equal to a body that ended with a blank line and the question only when the last placed value does not end in a line ending and is not empty**; where it ends in one, two line endings stand before the question and not three, and where it is empty, two and not four. A test pins each.
- **`resolve.json`** holds `question` on every node entry: the lines on a classifier, `null` on every other. The question's reads join the entry's `reads`; no separate list is written. **A question's reads are body reads for the graph and for the derived flags:** a classifier whose question alone reads a node runs after it, and its `dependsOn`, `expect.reads` and (area 13) a derived gate count the read. Task 6 lists the files.
- **A row** holds `question` on every node row (R613): the rendered text on a classifier's row that composed its prompt; `null` on every other row, and on a classifier's row that did not run or failed before its prompt was composed.

**Step 47b, then step 47.** The rewriter writes `"question": []` on every classifier and leaves the body alone (E80), with a notice naming the file. Publish then refuses the package, by what it holds (R120). The hand edit (step 47) writes the question. For the three `judgement` nodes that have one, the last line moves into `question` and the blank line before it goes. For example `edge-missing-marker/nodes/follow_up_applies.md`:

```text
body, before                                 body, after                   question, after
{{ input.consult_draft.content }}            {{ input.consult_draft.content }}      ["Does the draft book a follow-up visit?"]

{{ node.problem_loop.content }}              {{ node.problem_loop.content }}

Does the draft book a follow-up visit?
```

For the seven package-format classifiers in packages that publish, the question stands before the text today, so the edit changes what is sent (R609). The agent doing the work writes each question, with a notice for each. For example `example-v12-constructs/nodes/tone.md`:

```text
before, one line:   Is this referral's tone formal or friendly? {{ input.consult_draft.content }}
after, body:        {{ input.consult_draft.content }}
after, question:    ["Is this referral's tone formal or friendly?"]
sent after:         <the referral>, a blank line, the question, the trailer and the schema
```

For a long prompt such as `scope` (fifteen lines), the builder writes a one-line question and leaves the definitions in the body.

### `judgement` version 3

- **The registry format,** `v32/formats/judgement.json`: `answer` becomes `{ "type": ["boolean", "null"] }` with the description **"true for yes, false for no, null when the text does not settle the question."**
- **The agent's definition,** `agents/v32/definitions/judgement@3.yaml`, is a copy of `judgement@2.yaml` with **four changes**: `version`, written `"3"` (Owner action 1); the built-in schema's `answer` type; its description, as above; and the instructions' second paragraph, which becomes, word for word (R619):

  > Answer in the `answer` field: true for yes, false for no, null when the text does not settle the question. Choose the single best-supported answer from the text given. If the text does not settle the question, answer null and say so in the reason. Answer false only when the text shows the answer is no.

  Version 2's sentence about `evidence` (R548) follows unchanged. **Nothing else differs from version 2.** The built-in schema's `evidence` member is `plan-17`'s D5 as it stands: `quote` is a plain string whose description is R252's sentence alone, word for word, without `plaintext`'s line (R1022). A test holds the copy to the four changes (Task 6). `agents.json` gains version 3 with its `definitionHash`; its `producers` and `formats` are version 2's (`plan-17`, D4: the two narrowed references); `current` becomes 3. **Versions 1 and 2 stay listed, each entry byte for byte as it is** (R617, R71, R1022; D5).
- **The service's strict mode takes the type array** in a built-in schema (shown 2026-12-28, Owner action 2), so the agent's file writes it. The `anyOf` form was accepted too and is not used.
- **Measured** (R612; `model-trials.md`): on the stand-in, with this paragraph and this schema as a strict schema, `null` on 48 of 48 unsettled questions and on none of 96 settled ones; no settled answer moved. **The question stood before the note in that trial; 32 sends it after. The same trial was run again with the question after the note.** Run 2026-12-27 (R896; `model-trials.md`): 288 calls, the question after the note in this plan's join; `null` on 48 of 48 unsettled questions, `false` on none, no settled answer of 96 moved, and no question differed from the order tried first. The sample is 16 unsettled questions. **Not shown:** the deployed agent, whose schema is built in; any open-weight model; a real note, a long note or one in French; an answer that is only implied, or a note that contradicts itself; a quoting judgement; more than three runs.

### An empty object on an agent node (R623)

`EmptyValue.IsEmpty` (`plan-15`, D7; `plan-20`, D13) decides for every agent node on an object format: `null` as a whole, or every member `null`, blank text or an empty list; a boolean, a number and a choice never are. So a `judgement` is empty only when `answer` is `null`, `reason` is blank and `evidence` is `null` or `[]`. This replaces the object arm of the copy of `V31/Run/PlanRunner.Agents.cs:247-253`, which `plan-15` left as at 31; that function's rule for a text value, with the Markdown blank test, is unchanged (Task 4). No fixture changes: no object-format agent node has an `onEmpty` of `fail` once `plan-19` has replaced the concept nodes (counted). `plan-19`'s `…_choice` and `…_terms` agent nodes can now be empty (`{ "chosen": [] }`, `{ "terms": [] }`); their `onEmpty` is `accept` (R625).

### The four forms

`FormatReads` marks a read whose last member is `answer` of a value whose format is the registry's `judgement`, narrowed or not, at any depth: a member of a package's own format that references `judgement` counts, and so does a list operation's `item.value.answer`. A nullable boolean of any other format keeps the plain rules (E1). A macro choice's bare read stays allowed (R65).

| Read of an answer, in a rule | At 32 | Ruling |
|---|---|---|
| `=== true`, `=== false`, `=== null`, `!== null`, the literal on either side | accepted | R65 |
| `!== true`, `!== false`; the answer alone as a condition or as an operand of `and`, `or`, `!`; any other operation over it | refused, naming `=== true` and `=== false` | R65, R78 |
| `!` over an accepted form, as `{ "!": [ { "===": [ answer, true ] } ] }` | refused: it means the same as a refused form | R620 |
| `missing` or `missing_some` naming the answer's path | refused; the author writes `=== null` | R620 |
| the else side of `if(answer === true, a, b)`; `none(list, item.value.answer === true)` | allowed: a condition is false on `null` (part 03 § 5.1) | R620 |
| the answer passed by a `with` reference to a function parameter of format `boolean` | refused by typing: a value that may be `null` does not fit `boolean`. A test pins it; if the copied `Fits` lets it through, a **block** | read; plan |
| a gate or a check over a `null` answer | nothing special: the condition is false | part 03 § 5.1; part 04 § 7.5 |

**In a template** (R615; the dialect's § 4), spelled `==` and `!=`:

| Where | Reachable | At 32 |
|---|---|---|
| A renderer's body, on its own `value` (`value.answer`, or a member that references `judgement`) | every test | `== true`, `== false`, `== null`, `!= null` accepted; bare, `!`, `!= true`, `!= false` and `!( … == true)` refused; `{{ else }}` allowed (R620) |
| Any other body | nothing today: the copied guard (`IsPresence`) takes only an object. **V32's guard is widened (R846) to take a read marked as a `judgement`'s `answer`, with `!= null` only** | `!= null` accepted; **the bare guard `{{ if node.x.value.answer }}` is refused**, since it reads `false` and `null` alike, and the widening does not admit it. `== true` and `== false` stay refused there as tests of a data value (§ 4, unchanged) |
| A placement, `{{ node.x.value.answer }}` | allowed, as at 31 | writes `true` or `false`, and nothing for `null` (the dialect's § 3; part 06). R624 |

**The rewriter:**

| Written at 31 | Step | Written at 32 |
|---|---|---|
| `!== false` | 57 | `=== true` |
| `!` on the answer; `!== true` | 57a | `=== false`, **with a notice for each rewrite** (R616) |
| the answer alone as a condition, or as an operand of `and`, `or` | 57b | `=== true` |
| `!` over `=== true`, as `{ "!": [ { "===": [ answer, true ] } ] }`, which R620 refuses | 57a, extended (R847) | `=== false`, **with a notice for each rewrite**; exact, since at 31 the answer is never `null` |
| `!` over `=== false`, as `{ "!": [ { "===": [ answer, false ] } ] }`, which R620 refuses | 57a, extended (R874) | `=== true`, **with a notice for each rewrite, the plain one** (below); exact, since at 31 the answer is never `null` |
| `!` over `=== null` or over `!== null`, which R620 refuses | none (R874) | **left as written; publish refuses it** with R620's sentence. At 31 the answer is never `null`, so no fixture or migrated rule is expected to hold it |
| `missing` or `missing_some` naming the answer's path, which R620 refuses | 57a, extended (R847, R874) | **left as written, with a notice** naming the file and the rule and telling the author to write `=== null`. No exact equivalent exists: the operation gives a list, and at 31 it also lists the value of a node that did not run. Publish then refuses the rule until it is edited by hand (R120) |
| in a renderer's body: `{{ if value.answer }}`, `!= false` → `== true`; `!value.answer`, `!= true` → `== false` | 57c (R621, R770) | as shown, **with a notice for each rewrite:** the plain one for a rewrite to `== true`, R616's for a rewrite to `== false` (below) |
| `=== false` on an answer, written so by the author, in a rule; `== false` in a renderer's body | 57e (R898) | **left as written, with R616's notice** naming the file and the rule. It is an accepted form, and it was also true at 31 for "could not tell" |
| any other read of an answer that 32 refuses and no step above rewrote: the answer as a value (a `computed` node's expression, an `if` operation's branch value), `===` against something that is not a literal, `in`, the answer passed by a `with` reference to a `boolean` parameter | 57f (R898) | **left as written, with one notice for each**, naming the file and the rule and saying that 32 refuses the read and names `=== true` and `=== false`. Publish then refuses the rule until it is edited by hand (R120) |
| **in a renderer's body: any other test of `value.answer` that 32 refuses and step 57c did not rewrite,** such as `!( value.answer == true )` or a comparison with something that is not `true`, `false` or `null` (the template table's first row) | 57f (R898, R951) | **left as written, with one notice for each**, naming the renderer's file and the test, and naming `== true`, `== false`, `== null` and `!= null`. Publish then refuses the body until it is edited by hand |

The steps run in the order 57, 57a, 57b, 57c, 57d, 57e, 57f. `plan-26`'s steps (51, 51a and those after) stand after 57f (R920, which changes R864's "after 57c"). Step 57e writes no notice for a `=== false` that step 57a wrote in the same run, nor for a `== false` that step 57c wrote: each has its writer's own notice. It tells them apart by count (*How a notice is held*, below). Step 57f runs last of them, on the reads still marked that are not the operand of one of the four forms, and on the tests of `value.answer` in a renderer's body that are none of the template table's accepted forms (R951). **Part 09 § 4.9 has a row for 57e and for 57f,** each marked as this plan's working number. `!answer` becomes `=== false`, never `!(answer === true)`.

**Two notices, by what the rewrite does to the meaning.** A rewrite to `=== false` (57a's `!` on the answer, `!== true` and `!` over `=== true`; 57c's `!value.answer` and `!= true`) and an author's own `=== false` (57e) take R616's notice. A rewrite to `=== true` that carries a notice (57a's `!` over `=== false`; 57c's bare test and `!= false`) takes **the plain notice**, in draft: "This test was rewritten to the form 32 accepts. Its meaning is unchanged: it is true only for a yes." R616's sentence would be false there, since such a test was false at 31 for "could not tell" and is false at 32 too. Both are drafts for the sitting (D9). R616's notice says, in draft: "This test was also true at 31 when the text did not settle the question, since the answer was then false. At 32 that answer is null and the test is false." At 31 no body but a renderer's could test an answer, since it was a data value that could not be `null`.

**How a notice is held, and what step 51 does with it (R950).** Each notice of steps 47b and 57a to 57f is held on the report as three members, `{ file, rule, text }`, until the report is written: `file` is the package file the notice names, `rule` is where in that file (R969: a rule's JSON pointer in the header, such as `/if` or `/prompt/parts/<p>/if`; `/onEmpty` for 57d; `/question` for 47b; the words `the body` for a renderer's test), and `text` is the sentence. **`Text` holds the sentence only.** It names neither the file, the node's id nor the rule; where the rewrite table says a notice names the file and the rule, the two are its `File` and `Rule`, and the written line is made from the three members. So a notice whose `File` is changed later names the old file nowhere. `plan-02`'s `RewriterReport` holds lines of text and names no structure, so this plan adds the list to it (`RewriterReport.Notices`, a list of `RewriterNotice(string File, string Rule, string Text)`; Task 5), and the report writes each as one line when it is written, in the order the steps added them. Two things rest on it. **Step 57e counts,** and so needs no other channel between steps. One rule can hold several reads (`and(!(a === false), b === false)`; every test of a renderer's body shares the rule `the body`). At one `file` and `rule` step 57e counts the reads `=== false` (`== false` in a renderer's body) on an answer that stand there, and the held notices of 57a (57c) there whose `Text` is R616's sentence; it writes R616's notice once for each read beyond that number. A plain notice of 57a or 57c never stands for an author's `=== false`. **`plan-26`'s step 51 re-keys:** it runs after 57f (R920), moves a hand-wired classifier into its macro and removes the node's file, and a notice of 57a, 57d, 57e or 57f can name that file (a part's `if` on the node that reads another answer; a 31 `failIfEmpty` sentence on the node). Step 51 then sets `file` to the macro's file and `rule` to the struct's path (`/classifier/prompt/parts/<p>/if`, `/classifier/onEmpty`) on every held notice whose `file` is the node it removes, and leaves as it is a held notice about a term it has itself taken out of the macro's `if` (R969); its own notice says which term it took out. That edit is `plan-26`'s; this plan gives it the list. No fixture has the case: all nine `judgement` nodes have `parts: null` and `failIfEmpty: null`, and all nine reads are `=== true` (counted by the fourth reader).

**One more notice, with no rewrite (R847; step 57d, part 09 § 4.9).** At 31 an object is never empty on an agent node, so a `failIfEmpty` sentence on an object-format agent node could never fire (`V31/Run/PlanRunner.Agents.cs:247-253`). Under R623 it can at 32. `EmptyObjectNoticeStep` writes one notice for each object-format agent node whose 31 header held such a sentence (by then `"onEmpty": { "action": "fail", "sentence": "<text>" }`, as `plan-02-renames.md`'s step 18 wrote it), naming the file and saying that the node now fails when its whole value is empty by `EmptyValue`'s rule. It changes no member. **It leaves out an agent node whose format is the registry's `concept_list`, however the format is written:** step 39 has marked that node for replacement by hand (`plan-19`, D10), and the nodes that replace it take `onEmpty: accept` (R576), so a notice there would be false. The step is an `IRewriterStep` and runs before the hand-edit folders are laid over (`plan-19`, D4), so it still meets the 22 `concept_list` agent nodes, 16 of which hold such a sentence; without the exception it would write 16 notices on the fixtures. With it, no fixture gets one (0 of the 23 other object-format agent nodes, counted by the second and third readers); the production store was not read.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | `Classifiers.IsClassifier` reads `plan-22`'s `FormatLeaves.Of`, and a leaf with `IsList` **other than the evidence member** makes a format no classifier. The evidence member is named by `plan-17`'s `EvidenceShape` on the format before narrowing, so `IsClassifier` is given the node's format as written and narrows it itself for `Of`. "Kept" in a question's reads is that table's label. **For a closed value that is a whole format** (`{{ input.visit_kind.value.title }}`, part 04 § 7; this plan's `classifier/` package places one), `Of` gives `null`, so this plan adds `FormatLeaves.Single(JsonNode? format, FormatSet formats) : FormatLeaf?`: the one leaf of a format that is not an object, by the same table, or `null` for an object. It is the only other place that says what is kept, and `QuestionCheck` reads it. `plan-31-kept-values.md` reuses it and adds the author's mark as an argument; it does not write a second rule. A number or date marked by the author is slice 5's and cannot be placed until then. | P9; `plan-22`, D1; the second read |
| D2 | The four forms hold wherever the value's format is the registry's `judgement`: nested in a package format, and inside a list operation. | E1; R65, R78 |
| D3 | The template check is `TemplateAnswerForms`, called from the copied `SourceTemplates` where it types a body's `if`; it uses the same mark as the rule checker. **It only adds refusals.** What lets `!= null` on an answer pass outside a renderer is the widening of the copied `IsPresence` in the switch task (R846): a read marked as a `judgement`'s `answer`, with the operator `!=` and the literal `null`, and no pipe. The bare form is not admitted for an answer. A publish-level test holds both. | R615, R626, R846 |
| D4 | The rendered question is in `inputHash` already, since it is part of the text sent. No hash definition changes. | plan |
| D5 | `judgement` versions 1 and 2 stay in the catalogue, each entry as it is. **The catalogue's keyword check runs on each name's `current` version only** (R1022; `plan-13`, D8; `plan-17`, D4), in the agents repository's script and at startup, and the contract test compares `current` only (R930). So version 1's bare `judgement` and version 2's entry are no fault once `answer` changes, and this plan edits neither. A package pinned to version 2 never answers `null`; the four forms hold for it all the same. Version 1 gives no valid reply at 32 since `plan-17`'s switch, and a 32 package pinned to it is published again (`plan-17`, D4). Test, in Task 6: `JudgementVersions1And2_StayListedAsTheyAre_AndTheCataloguesCheckPasses`. | R617, R71, R930, R1022 |
| D6 | The three fixtures that do not publish at 31 stay refused at 32. After this plan the six `judgement` nodes and `example-nested-note/nodes/refine/judge.md` (format `verdict`) are each refused with the empty-question sentence. `plan-17` keeps A11-013 alive through its switch (its Task 6 makes V32's `AsksNothing` read the format's name from the narrowed reference, since the cross-plan pass of 2026-12-27), so `APackageRefusedAt31_IsRefusedAt32_WithTheSameSentences` still expects A11-013 on the six when this plan starts, and here it becomes the empty-question sentence; `judge.md` gains the sentence as a new one. If the test as built does not expect A11-013 on the six, the builder says so in the pull request. | `plan-01-scaffold.md`, Task 11 Step 1; the review |
| D7 | Ten packages get a hand-edit folder, or an addition to the one `plan-19` made (`test/general`, `example-v12-constructs`): the three `judgement` nodes and the seven package-format classifiers. Each is laid out as `plan-19`'s D4: `files/`, `notices.json` with `{ file, text }`, a `README.md`. **The eight new folders hold no snapshot file:** a classifier's stub is made from its schema, and the generated snapshot is regenerated at the switch. | A2, A10, A14; R561, R579 |
| D8 | Until the switch the hand edits are written under `tests/Fixtures/V32HandEdits/_questions/<package>/`, which `Raised.From31` does not read, as `plan-19` kept `_contracts/`. Task 6 moves them into place. Test-only copies of the pushed contracts are in `tests/Fixtures/V32HandEdits/_questions/_contracts/`, deleted by Task 6. | the review, findings 1 and 15 |
| D9 | New sentences and notices are drafts until slice 6's review, each listed in the pull request. | K44; R339 |
| D10 | The switch is one task. | R331, R332 |

## Owner actions (not tasks)

**Needed before this plan is approved (R580's pattern).** Both are asked of the other agent in `docs/customizable-workflow/m40/message-judgement-version-3.md`:

1. The number a third version of the `judgement` agent would get in the model service. **Answered 2026-12-28:** only version 1 is deployed, and the service numbers versions itself, in sequence. So this plan's file becomes 3 only if `plan-17`'s version is deployed first and became 2; deployed before it, this file would become 2. The number is therefore 3 **on the condition that `plan-17`'s Owner action 2 is done first**. **The builder writes `version: "3"` in `judgement@3.yaml` and in `agents.json`, and no marker.** The order of the two deployments is the owner's (Owner action 4). If the service gives another number, nothing is patched by hand: the catalogue's entry takes the number given in a change of its own, by a build session on the owner's word, as `plan-17`'s Owner action 2 says of version 2.
2. Whether the service's strict mode accepts `"type": ["boolean", "null"]` on `answer` in an agent's built-in schema. The stand-in called directly accepted it (measured); the deployed agent is not shown. **Answered 2026-12-28** (`other-agent-replies-2026-12-28.md`): the other agent tried both forms on a separate throwaway agent, a copy of `judgement` version 1's strict schema, on fictional text. The type array and the `anyOf` were each accepted at creation and honoured at run time: `true` where the text settled the question, `null` where it did not. So the agent's file writes the type array, as the registry format does, and the `anyOf` fallback is not needed.

**After approval:**

3. Approve the plan once it is on `main`: `sudo factoryctl add area m40 12b`, then `sudo factoryctl add plan m40 12b <this file's path>`. The id is `12b` (R1012); `add plan` on `12` would replace `plan-22`'s pin. Create the area's issue (`M40 build, area 12b: classifiers with a question, and a judgement that may answer null`, label `m40-area`).
4. Once area 12b's pull request is merged into `m40-build`, **and after `plan-17`'s version 2 is deployed**: have the other agent deploy `judgement` version 3 from `agents/v32/definitions/judgement@3.yaml`, from the commit of `consultologist-agents` that merge pins, and say which service version it became and the SHA-256 of the file deployed. **The owner then compares that SHA-256 with `agents.json`'s `definitionHash` for version 3; a difference stops the live check** (action 5). Between the merge and this deployment a live 32 run of a `judgement` node on dev calls version 3 and fails. Versions 1 and 2 stay deployed. Not done by this plan or by any build session: `judgement@3` reaches the public `agent-definitions` registry at the contracts' release, published by the other agent (R1024). The check of point 2 used a separate throwaway agent, not a version of `judgement`, so its numbering is untouched: the next version made is 2 (the other agent, 2026-12-28).
5. After the merge and the deployment: deploy dev, publish the raised fixtures again, and read on dev one migrated `judgement` node and one package-format classifier on a fictional note (R609; Task 7's live check).

## Review Focus

1. **A "could not tell" counted as a yes or as a no** → `JudgementAnswerTests.OnlyTheFourForms`, one row for each row of the rule table, at the top of a rule, under `and`, `or`, `!`, `if`, and inside `filter`, `some`, `all` and `none`; and `TemplateAnswerFormsTests`, one row for each row of the template table (Tasks 3, 4).
2. **Patient text in a question** → `QuestionCheckTests.ATextRead_IsRefused`, for an input's `.content`, a node's text leaf, a snippet that places either, and a snippet folder's item that places either; and `AQuestionsRow_HoldsNoMarkerWord` (Tasks 2, 6).
3. **A prompt that changes when only the question was split out** → `plan-13`'s `SentBytesTests` at the switch, where the recorded `inputHash` of each of the three `judgement` nodes that publish must be equal (Task 6); and `QuestionJoinTests.AReplyThatEndsInALineEnding_HasTwoLineEndingsBeforeTheQuestion`, which pins the one case that differs, on strings (Task 2). The proof on the three bodies cannot be made before the switch: the hand-edited bodies come in Task 5 and `sent-before.json` holds hashes only. (The copied `AsksNothing` also refuses a `judgement` body with no question until Task 6: `plan-17`'s switch task keeps the check alive on the narrowed reference, see D6.)
4. **A migrated rule or renderer that silently changes meaning** → `Step57a_WritesItsNotice` and `Step57c_WritesItsNotice`, one notice for each rewrite; and, for a rule the rewriter does not touch, `AnAuthorsEqualsFalse_IsLeft_WithR616sNotice` and `ARefusedReadNoStepRewrites_IsLeft_WithOneNotice`, the second with a row for a renderer's body (R898, R951; Task 5); and `ARewriteToEqualsTrue_TakesThePlainNotice_NeverR616s`; and, for a rule that holds a rewritten term beside an author's own, `AnAuthorsEqualsFalse_BesideATermStep57aRewrote_StillGetsR616sNotice` (Task 5).
5. **A model told something other than what was measured** → `TheJudgementDefinition_Version3_HoldsTheRuledParagraph`, which compares the file's instructions with R619's text byte for byte (Task 6). What was measured had the question before the note; the arrangement 32 sends was then tried too, with the same answers (R896).

---

### Task 1: The contracts, pushed and not pinned

**Files (submodules, on their `m40-build`):**
- `external/consultologist-package-format/v32/`: `formats/judgement.json` (`answer`); `scriban-dialect.md` (§ 4: the guard also takes a `judgement`'s `answer`, with `!= null` only, and the four forms in a renderer's body; R615, R846); schemas `node-agent` (`question`), `resolve` (the entry's `question`), `test` (a `judgement` value's `answer` may be `null`); `sentences.json` (the question's refusals, the trimming form among them; the refused forms on an answer, in a rule and in a template; A11-013's successor; R616's notice); the hand-written instances, edited so each stays valid; `conformance/stored-form/` gains a pair for `question`'s place (`plan-21`, D12); `scripts/check-v32.py`; `package-format-v32.md`
- `external/consultologist-agents/agents/v32/`: `definitions/judgement@3.yaml`, with `version: "3"`; `agents.json` (version 3, `current` 3; the entries of versions 1 and 2 are not edited, D5). Owner actions 1 and 2 are answered (2026-12-28); nothing here waits. The repository's `scripts/check-v32.py` holds the keyword check to `current` versions already (`plan-17`, Task 1; R1022); if it still reads every listed version, a **block**.
- `external/consultologist-provenance/provenance-record.md` (a row's `question`, kept for life)

- [ ] **Step 1:** Edit; run each check script; push each `m40-build`. Do not move a pin. List the definition's four changes for the pull request.
- [ ] **Step 2:** Copy the pushed files the next tasks' tests need into `tests/Fixtures/V32HandEdits/_questions/_contracts/` (D8). Full suite, otherwise unchanged. Commit and push.

### Task 2: The classifier rule, the question's check and its join, written and not called

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/Classifiers.cs`, `V32/QuestionCheck.cs`, `V32/Templates/QuestionText.cs`; `tests/V32Source/ClassifiersTests.cs`, `QuestionCheckTests.cs`, `tests/V32Templates/QuestionJoinTests.cs`
- Modify: `src/Consultologist.PackageFormat/V32/FormatLeaves.cs` (`Single`, D1), `tests/V32Types/FormatLeavesTests.cs`

**Interfaces:**
- Produces: `Classifiers.IsClassifier(JsonNode? format, FormatSet formats) : bool`; `FormatLeaves.Single(JsonNode? format, FormatSet formats) : FormatLeaf?` (D1); `QuestionCheck.Check(string subject, JsonArray? question, bool isClassifier, QuestionScope scope) : IEnumerable<SourceRefusal>`, where `scope` gives each read's leaf label, whether it can be `null`, whether the subject's `if` guards it, each snippet's header and body, and each snippet folder's items; `QuestionText.Join(string composedBody, IReadOnlyList<string> renderedLines) : string`. Area 13 calls the same three for a macro's `question` (R618). **Who builds `QuestionScope`:** the copied `SourceTemplates`, at the switch, from the scope tree and typed reads it already holds for a body, with each read's label from `FormatLeaves.Of` or `Single`. **Who renders the question's lines at a run:** `AgentTurn.Prepare`, through a second entry point of the composer. 31's `BodyComposer.Compose` takes an entry key and composes that entry's body (`V31/Templates/AgentTurn.cs:68`), so Task 6 adds `BodyComposer.ComposeQuestion(RunPlan plan, ComposeRequest request) : Composition` to the V32 copy, which renders the entry's `question` lines with the same scope and step limit, and gives the lines one by one for `QuestionText.Join`. **Until `plan-28`'s switch it is called with the body's own request,** the `ComposeRequest` that `Prepare` has just made for `Compose`. **It reads the request's entry key, function, scope and step limit, and never its `Placed` map (R1049):** a question's snippets are not entries of the entry's `placements`, so the runner's map holds no site of theirs, and every snippet a question may place has `"if": null` (R614), so each is placed. Where the copied `Composing.Place` reads `Request.Placed` for a snippet's site (`V31/Templates/BodyComposer.cs`, `Place`), a question's snippet, and a snippet that one places, is rendered without that read. The row's `units` stays the body's: `UnitRows` is given the body's `Composition`, and the question's `Composition` gives its lines and nothing to `units`. **`plan-28`'s switch changes the request** (its Task 5): the site-keyed `ComposeRequest` goes from this entry point, which becomes `BodyComposer.ComposeQuestion(RunPlan plan, QuestionComposeRequest request) : Composition`, with `QuestionComposeRequest(string EntryKey, string? Function, JsonObject Scope, int StepLimit)`; what it renders does not change.

- [ ] **Step 1:** Tests: `IsClassifier_OverTheFixturesAsRaised_Finds17`; `AFormatWithAList_OrANumber_OrANestedObject_IsNot`; `AJudgement_NarrowedEitherWay_Is` (P1), with `"x-evidence": "quoted"`, where the evidence member is a list leaf, and with `none`; `AFormatWithAListThatIsNotTheEvidenceMember_IsNot`; `ANumberWithAnEnum_MakesItNoClassifier` (R902); `ConceptChoice_And_ProposedTerms_AreNot`; `AQuestion_OnANodeThatIsNoClassifier_IsRefused`; `AClassifier_WithNoQuestion_IsRefused`; `AnEmptyList_OrWhiteSpace_IsRefused` (A11-013's successor); `AQuestionOfOneSnippet_IsRenderedAtPublish_AndRefusedWhenBlank`; one test for each thing a question may place, and one for each it may not, `TheTrimmingForm_IsRefused` among them (R614); `ASnippetWithOnlyIfNull_MayBePlaced` (R614); `AFolderItem_ThatPlacesText_IsRefused` and `AFolderItem_WithAnIf_IsRefused`; *Review Focus* 2's first; `ANullableRead_WithoutAGuard_IsRefused_NamingTheTwoFixes`; `…WithAGuardInTheNodesIf_Passes`; `ProfileInAQuestion_IsRefused` (R64); `Join_DropsTheBodysTrailingLineEndings_AddsOneBlankLine_AndEndsWithOne` (R610); `Join_UsesLineEndingsJoin_AndStoredEndings` (R199); *Review Focus* 3's second, `Join_AfterAnEmptyLastValue_HasTwoLineEndingsBeforeTheQuestion` (today's bytes have four), and pure `Join` cases on strings only (no fixture body is composed in this task); `Single_OfAnEnumFormat_IsKept_AndOfATextFormat_IsNot`; `Single_OfAnObjectFormat_IsNull`; `AQuestion_MayPlaceAClosedValueThatIsAWholeFormat` (D1).
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 3: The four forms in a rule, written and not called

**Files:**
- Modify: `src/Consultologist.PackageFormat/V32/FormatReads.cs` (the mark), `ExpressionChecker.cs` and `ExpressionChecker.Operations.cs` (the check, behind the parameter `judgementForms`, `false` until Task 6), `ExpressionSentences.cs`
- Create: `tests/V32Logic/JudgementAnswerTests.cs` (its formats read from D8's contract copy, which holds the nullable `answer`)

- [ ] **Step 1:** Tests: *Review Focus* 1's first; `NotOverAnAcceptedForm_IsRefused`, `Missing_And_MissingSome_NamingTheAnswer_AreRefused`, `TheElseSide_And_None_AreAllowed` (R620); `AWithReference_ToABooleanParameter_IsRefusedByTyping`; `ANestedJudgement_InAPackageFormat_IsHeld` (D2); `TheMark_PassesThroughAListOperationsFrame` (`plan-20`, D3; if it cannot, a **block**); `ANullableBoolean_OfAnotherFormat_KeepsThePlainRules` (E1); `AMacroChoicesBareRead_IsAllowed` (R65); `TheRefusal_NamesEqualsTrueAndEqualsFalse`; `WithTheParameterOff_NothingIsRefused`.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 4: The four forms in a template, and the empty-object rule, written and not called

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/Templates/TemplateAnswerForms.cs`; `tests/V32Templates/TemplateAnswerFormsTests.cs`
- Modify: `V32/Templates/DialectSentences.cs`; `V32/Run/PlanRunner.Agents.cs` (the copy of 31's "an object is never empty" calls `EmptyValue.IsEmpty` behind the parameter `objectsCanBeEmpty`, `false` until Task 6); `tests/V32Run/EmptyValueTests.cs`

**Interfaces:**
- Produces: `TemplateAnswerForms.Check(string subject, TemplateSite site, bool isRendererBody) : IEnumerable<SourceRefusal>` (D3), not called until Task 6.

- [ ] **Step 1:** Tests: *Review Focus* 1's second, with a body, a renderer's body, `else if`, `&&`, `||`, `!` and parentheses; `InARenderersBody_TheFourFormsPass_AndABareTestIsRefused`; `InAnotherBody_NotEqualNullPasses_AndTheBareGuardIsRefused`; `InAnotherBody_EqualsTrue_IsStillRefusedAsADataValue` (the dialect's § 4, unchanged); `AnElse_IsAllowed` (R620); `APlacedAnswer_WritesTrue_False_AndNothingForNull` (R624); `AJudgement_IsEmpty_OnlyWhenAnswerIsNull_ReasonBlank_AndNoEvidence`; `AnAnswerOfNull_WithAReason_IsNotEmpty` (P32); `AnyAgentNodesObject_OfBlanksAndEmptyLists_IsEmpty_WithTheParameterOn` and `…IsNeverEmpty_WithItOff` (R623).
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 5: The rewriter's steps and the hand edits, not yet wired

**Files:**
- Create: `src/Consultologist.PackageFormat/Migration32/ClassifierSteps.cs` (`EmptyQuestionStep`, whose `Number` is `"47b"`, and the steps for 57, 57a, 57b and 57c, one class for each number; step 47 is a hand edit and has no class; `EmptyObjectNoticeStep`, whose `Number` is `"57d"` (R847; part 09 § 4.9); `AuthorsEqualsFalseNoticeStep`, `"57e"`, and `RefusedAnswerReadNoticeStep`, `"57f"` (R898; part 09 § 4.9), each an `IRewriterStep` with `Apply(RewriterPackage package, RewriterReport report)`, `plan-02-renames.md` D7); `tests/V32Renames/RewriterTests.Classifiers.cs`
- Modify: `src/Consultologist.PackageFormat/Migration32/RewriterReport.cs` (`plan-02`'s): `Notices`, a list of `RewriterNotice(string File, string Rule, string Text)` (**this plan is its one owner; `plan-26`'s step 51 consumes it and changes neither type**), written as one line each when the report is written (R950). No line an earlier plan's step writes changes; if an earlier plan's test of the report's text would change, a **block**
- Create, **under `tests/Fixtures/V32HandEdits/_questions/<package>/`** (D8), for `edge-missing-marker`, `edge-unruled-whitespace`, `test/general`, `composer-sources`, `edge-answer-outside-set`, `edge-gated-leaf`, `example-classifier-scope`, `example-prior-letters`, `example-problem-list` and `example-v12-constructs` (D7): under `files/`, each classifier's node file with its `question` and its edited body; the `notices.json` entries; a `README.md` for each new folder

- [ ] **Step 1:** Tests: `Step47b_WritesAnEmptyQuestion_OnThe17_AndLeavesEveryBody`; `Step47b_NoticesNameTheFileAndTheMember`; `Step57_57a_57b_57c`, one row for each row of the rewrite table, at the top of a rule and nested; `NotOnTheAnswer_BecomesEqualsFalse_NeverNotOverEqualsTrue`; `Step57a_NotOverEqualsTrue_BecomesEqualsFalse_WithItsNotice`, `Step57a_NotOverEqualsFalse_BecomesEqualsTrue_WithItsNotice`, `NotOverEqualsNull_IsLeftAsWritten_AndPublishRefusesIt` (R874) and `Step57a_MissingNamingAnAnswer_IsLeft_WithANoticeNamingEqualsNull`, the second for `missing` and for `missing_some` (R847); `AFailIfEmptySentence_OnAnObjectFormatAgentNode_GetsOneNotice_AndNoMemberChanges`, `…OnATextFormatNode_GetsNone`, `…OnAConceptListAgentNode_GetsNone` and `TheEmptyObjectNotice_OnTheFixtures_IsWrittenNowhere`, which runs the step where the rewriter runs it, before any hand-edit folder is laid over, and so passes only by the `concept_list` exception (R847); `AnAuthorsEqualsFalse_IsLeft_WithR616sNotice`, in a rule and as `== false` in a renderer's body, `AnEqualsFalseThatStep57aWrote_GetsOnlyStep57asNotice`, `AnEqualsFalseThatStep57cWrote_GetsOnlyStep57csNotice`, and `ARefusedReadNoStepRewrites_IsLeft_WithOneNotice`, one row for each read the rewrite table's last two rows name, a renderer's `!( value.answer == true )` among them (R898, R951); `ARewriteToEqualsTrue_TakesThePlainNotice_NeverR616s`, for 57a's `!` over `=== false` and for 57c's bare test and `!= false`; `AnAuthorsEqualsFalse_BesideATermStep57aRewrote_StillGetsR616sNotice`, on `and(!(a === false), b === false)` (one plain notice and one of R616's) and on `and(!a, b === false)` (two of R616's), and the same two shapes in a renderer's body with 57c; `ANotice_IsHeldAsFileRuleAndText_AndWrittenAsOneLine`, which also asserts that the `Text` of every notice of steps 47b and 57a to 57f holds no file path, no node id and no rule, and that 57d's `Rule` is `/onEmpty`; and `TheReportsLines_OfEarlierSteps_AreUnchanged` (R950); `TheNoticeSteps_OnTheFixtures_WriteNothing` (all 9 reads are `=== true`); *Review Focus* 4; `TheSteps_OnTheFixtures_RewriteNoRuleAndNoTemplate` (all 9 reads are `=== true`; no renderer tests an answer); `EachOfTheTenPendingFolders_HasNoEmptyQuestion`; `TheThreeJudgementBodies_LoseOnlyTheirQuestionAndTheBlankLineBeforeIt`; `RaisedFrom31_DoesNotReadTheQuestionsFolder` and `EveryHandEditFolder_IsValidAtTheCurrent32_DoesNotMeetTheQuestionsFolder` (`plan-19`'s D4 gives the rule: a folder whose name begins with `_` is no package's, and both skip it; if either reads `_questions/`, a **block**).
- [ ] **Step 2:** Implement and write the hand edits. The wording of each package-format classifier's question is the builder's judgement under A14, each a notice (R609). Full suite. Commit and push.

### Task 6: The switch

**Files:**
- Modify, reader and publish: `V32/SourceShapes.cs` and `Format/StoredOrder.cs` (`question`), `SourceParser.Nodes.cs`, `Templates/SourceTemplates.cs` (the copy of `AsksNothing` removed; `QuestionCheck` and `TemplateAnswerForms` called; **the copy of `IsPresence` widened for a `judgement`'s `answer` with `!= null`, R846**; `QuestionScope` built), `SourceTypes.Nodes.cs`, `ResolveCompiler.Entries.cs` (`question` on every entry, and its reads), `ResolveCompiler.Requires.cs` (`judgement` at version 3), `ExpressionChecker.cs` (`judgementForms` on); **and, so that a question's reads count as a body's do, the V32 copies of each place that wires `parts` at 31:** `SourceDerived.Graph.cs` (the vertex's reads; 31's line 310), `SourceScopes.cs` (244), `SourceExpressions.cs` (235, only if a question gains a site there; it has no `if`, so most likely none), `SourceResolve.Functions.cs` (490), `SourceBounds.cs` (99), `Templates/SiteReads.cs` and `Templates/TemplateSite.cs` (a site for a question). The builder lists each file changed and each left alone, with the reason
- Modify, run: `V32/Templates/BodyComposer.cs` (`ComposeQuestion`, Task 2's interface note; a question's snippet is placed without a read of `Placed`, R1049), `V32/Templates/AgentTurn.cs` (`Prepare` renders the question through it and calls `QuestionText.Join` before the trailer; the neutral text likewise), `Run/RecordRows.cs` (`question` on every row), `Run/PlanRunner.Agents.cs` (`objectsCanBeEmpty` on), `Harness/OfflineHost.cs`; `src/Consultologist.Api/V32/` wherever a row is assembled and wherever an agent's turn is prepared (the builder lists each file)
- Modify: `WorkflowPackageMigration31To32.cs` (steps 47b, 57, 57a, 57b, 57c, 57d, 57e and 57f after step 40 and before `DerivedStep` and step 46); move each folder of `_questions/` into `tests/Fixtures/V32HandEdits/<package>/`, merging into `plan-19`'s two; the pins; `tests/V32Catalogue/sent-before.json`; every inline test package that holds a classifier, converted to carry a `question`: `plan-17`'s `tests/Fixtures/V32/quoted-judgement/` (its `quoted` `judgement` is a classifier; whether its `quoted` package format is one depends on that format's leaves, which `plan-17` does not print, so the builder decides with `IsClassifier` and says the count; its prompts and goldens move), every inline `judgement` or enum-format agent node in `tests/V32*`, and the E2E `Fixtures32.cs`; the goldens and snapshots
- Create: `tests/V32Run/ClassifierRunTests.cs`; an example package `tests/Fixtures/V32/classifier/` (a `judgement` with a question that places an enum's title, guarded; a rule with each of the four forms; a renderer that tests `value.answer == null`; a classifier inside a loop over a snippet folder placing `item.title`)
- Not converted: `plan-22`'s `tests/Fixtures/V32/per-leaf/`. Its agent node's format holds a date, so it is no classifier and a `question` there is refused; `ThePerLeafPackage_IsNoClassifier_AndPublishesWithNoQuestion` pins it.
- Delete: `tests/Fixtures/V32HandEdits/_questions/`

**Earlier plans' tests this task turns:**
- `plan-17`'s `TheThreeJudgementNodesThatPublish_ResolveToVersion2` (its *Review Focus* 4): version 3. The test becomes `TheThreeJudgementNodesThatPublish_ResolveToVersion3`. It is three and not nine in `plan-17` already: `sent-before.json` and `resolve.json` exist only for packages that publish, and six of the nine are in two refused packages. `plan-17`'s `TheNineJudgementNodes_StayGenerated_AndGetNoTrailingSchema` is unchanged where it reads source files.
- `plan-13`'s `SentBytesTests`: the recorded entries are replaced for the `sentFormatHash` of the **three** `judgement` nodes that publish, and for the `inputHash` of the seven package-format classifiers; **the `inputHash` of the three `judgement` nodes must be equal** (no fixture value ends in a line ending); every other entry untouched. A change of another kind is a **block**.
- `plan-13`'s `EveryStartingAgent_DeclaresWhatTheTableSays`, if its table pins `current`: the `judgement` row.
- `plan-13`'s `AnOlderVersionsFormatsItem_IsNotHeldToTheKeywordCheck` and `plan-17`'s `JudgementVersion1_StaysListed_AndTheCataloguesCheckPasses` pass **unchanged** (R1022); one that fails is a **block**.
- `plan-01`'s and `plan-02`'s `APackageRefusedAt31_IsRefusedAt32_WithTheSameSentences` (D6).
- `plan-15`'s and `plan-16-detect.md`'s `A31Package_RaisedTo32_HasNoNewKind_AndRunsAsBefore`, which runs over the fixtures with no hand-edit folder: its set shrinks from 17 to 9. `plan-19`'s `ARaisedPackageWithHandEdits_HasTheNewKinds` is held to `plan-19`'s five by name, since the eight new folders have no `detect` or `retrieve`.
- `plan-19`'s `EveryHandEditFolder_IsValidAtTheCurrent32`, over the thirteen folders.
- `plan-21`'s `StoredOrderTests.TheOrders_MatchTheSchemas` (`question`'s place), and its `stored-form` family.
- `plan-15`'s test that an agent node's object is never empty, if it has one: changed for R623.
- The copied tests of A11-013, which `plan-17` keeps green through its switch (D6): here A11-013 becomes the empty-question sentence.
- The V32 copy of `TheJudgementAgent_EmbedsWhatSentFormatPrepares` (`tests/V31ContractsTests.cs:299-318`), if `plan-01`, `plan-13` or `plan-17` made one: it compares an agent's built-in schema with the registry format. After this task the registry's `judgement` has a nullable `answer` and a new description, so versions 1 and 2 no longer match it by design (D5). **The rule (R930):** the test compares the catalogue's `current` version (3) with the registry format, and versions 1 and 2 are not compared with it. If the agent's file needs `anyOf` (Owner action 2), the comparison is made on the type set and not on the bytes; if that cannot be said in the test without changing shared code, a **block**.

- [ ] **Step 1:** Write the failing tests. `ABody_TestingAnAnswerNotEqualNull_Publishes` and `ABody_TestingAnAnswerBare_IsRefusedAtPublish`, each a whole package through publish, since `TemplateAnswerForms`' own unit test passes while the copied guard still refuses (R846); `ThePerLeafPackage_IsNoClassifier_AndPublishesWithNoQuestion`; `AClassifiersPrompt_IsBody_BlankLine_Question`; `ACustomJsonClassifier_HasItsSchemaAfterTheQuestion`; `AQuotingJudgement_HasItsNarrowedSchemaAfterTheQuestion` (R547); `ARetry_ComesAfterTheQuestion`; `TheRow_HoldsTheRenderedQuestion_AndEveryOtherRowNull` (R613); `AClassifierThatDidNotRun_HasQuestionNull`; *Review Focus* 2's second and 5; `TheJudgementDefinition_Version3_DiffersFromVersion2_InTheFourChangesOnly` (the two files parsed: `version`, `answer`'s type, its description and the instructions' second paragraph differ, and nothing else, the `evidence` member and its `quote` description among what is equal); `JudgementVersions1And2_StayListedAsTheyAre_AndTheCataloguesCheckPasses` (the bundled catalogue loads; the entries of versions 1 and 2 equal what `plan-17` left; D5, R1022); `AnAnswerOfNull_Completes_AndEqualsTrueAndEqualsFalseAreBothFalse`; `AnAnswerOfNull_WithABlankReason_IsEmpty_AndOnEmptyApplies` (R623); `AMacroWhoseIfReadsEqualsTrue_IsNotOffered_OnNull`; `ACheckOverANullAnswer_CountsItAsNotPassed` (part 04 § 7.5); `TheThreeJudgementNodesThatPublish_ResolveToVersion3`; `AClassifierInALoop_HasOneRowForEachItem_WithItsOwnQuestion`; `AQuestionsSnippet_IsPlaced_ThoughTheBodyPlacesNone_AndIsNoPlacementsEntry` (a classifier whose question places a snippet its body does not: the rendered question on the row holds the snippet's text, the entry's `placements` in `resolve.json` has no entry for it, and the row's `units` has none; R1049); `AClassifierWhoseQuestionAloneReadsANode_RunsAfterIt` and `…_HasDependsOnModelTrue_WhenThatNodeIsAnAgent`, each a whole package through publish and an offline run, on a classifier whose body reads no node.
- [ ] **Step 2:** Move the pins. Change the reader and publish; build. Change the run; build. Wire the steps; move the hand edits into place.
- [ ] **Step 3:** Convert the inline test packages. Regenerate the snapshots and the goldens, and read the diff: `question` on the 17 headers and on the **10** classifier entries, and `question: null` on every other entry and **on every row of every golden**; `judgement`'s `typeHash`, `formatHash`, `sentFormatHash` and the agent's version on the three; `requires.agents`; the seven changed prompts; the three package hashes; each `lock.json` hash that the catalogue's version moves, read from an earlier switch's diff. Export conformance, push, re-pin.
- [ ] **Step 4:** Full suite. Commit and push.

### Task 7: The Web, the documents, the live check and the pull request

- [ ] **Step 1:** Browser and render tests: a record whose row holds `question` opens. Expected: pass with no change to the Web. A failure that needs one is a **block**.
- [ ] **Step 2:** Extend `scripts/live-check-quoted-v32.cs` (`plan-17`), run by the owner on dev and never in CI: for each `judgement` row it also prints whether `answer` came back `true`, `false` or `null`. The agent's version is printed already (`plan-17`, its live-check task). It prints no text.
- [ ] **Step 3:** Documents: what a classifier is; the question's place and the one case where the bytes differ; what it may place; `null`, the four forms in a rule and in a template; that a migrated package's "could not tell" is now `null`; what a placed `null` answer writes.
- [ ] **Step 4:** Full build and suite; `.github/scripts/run-e2e.sh`; each check script. Open the pull request. Under *Decisions made during build*: every question written by hand with its package, every draft sentence, the seven changed prompts, the Api files changed. Under *Owner actions*: the deployment of version 3, the comparison of the two hashes, and the reading on dev.

---

## What a model is sent

- **The three migrated `judgement` nodes that publish** are sent the same bytes as before on every fixture (held by a test). On a run whose last placed value ends in a line ending, one line ending fewer stands before the question. What answers them changes: `judgement` version 3, told to answer `null` where versions 1 and 2 were told to answer `false`.
- **The seven package-format classifiers** are sent their question after the text and not before it, with the wording the builder writes. This is new text for a model, and one is read on dev (R609).
- **Measured:** `null` in place of "answer false", on the stand-in (R612). **Measured once, under earlier words:** the question after the note against before it, 320 calls; no difference was shown, and the one pair that differed answered `false` twice with the question after where `null` was expected (`model-trials.md`). **Measured (R896):** R619's words with the question after the note, which is what 32 sends. Run 2026-12-27 (R896; `model-trials.md`): 288 calls, the question after the note in this plan's join; `null` on 48 of 48 unsettled questions, `false` on none, no settled answer of 96 moved, and no question differed from the order tried first. The sample is 16 unsettled questions. **Not measured:** the deployed agent; any open-weight model.

## Not in this plan, and carried

- **Area 13:** a macro's `question` and `classifier` struct, the generated classifier, steps 51 to 53a, and step 47b again for a moved classifier (R618). It calls `Classifiers`, `QuestionCheck` and `QuestionText`. **Step 51 removes two of the three `judgement` nodes this plan writes a hand-edit file for** (`follow_up_applies` in `edge-missing-marker` and in `edge-unruled-whitespace`; `letrozole_prescription_text_applies` in `test/general` stays, R118; `plan-26`, its facts table); **the two files would lay the nodes back,** so area 13 deletes those files or marks them `.deleted`.
- **Area 15:** the rerun comparison; an input's `leaves`.
- **Slice 5:** `x-patientData`, `author_claim`, and a marked number or date in a question (P9).
- **Slice 6:** the three packages rewritten by hand (step 62); the sentence review.
- **Milestone 41:** History's line for a question (R25).
- **Later:** combining classifiers (P3).
- **`plan-17`** now counts three `judgement` nodes resolving to version 2, and its switch task makes V32's `AsksNothing` read the format's name from a string or from an object's `$ref`, so A11-013 holds through its switch (corrected in the cross-plan pass of 2026-12-27).
- **`plan-26`, step 51 (R950):** it re-keys every held notice whose `file` is a node it removes to the macro's file and the struct's path, as *How a notice is held* says, with one test (a moved node that has a part whose `if` reads another answer as `=== false`, and an `onEmpty` sentence). `plan-39`'s `NoFixture_HasAnOpenHandEdit` reads the notices as written at the end, after the re-key.

## Verification (end to end)

1. The build, the suite and the browser suite are green on each pushed head; `V31FrozenTests` passes with its hash unchanged.
2. `QuestionCheckTests`, `QuestionJoinTests`, `JudgementAnswerTests`, `TemplateAnswerFormsTests` and `ClassifierRunTests` pass; `SentBytesTests` differs only as Task 6 lists.
3. `scripts/migrate-workflow-package.cs --to 32 --hand-edits` on `edge-missing-marker`, then `check-workflow-package-v32.cs`, exits 0.
4. The owner's, on dev, after version 3 is deployed: the live check prints version 3 and an answer on every `judgement` row.

## Not verified while planning (the builder reports, and stops where noted)

- ~~Whether the deployed agent's strict mode accepts the type array.~~ **Shown 2026-12-28** on a throwaway copy of version 1's schema in the model service: both forms are accepted and `null` is answered. Not shown: the deployed `judgement` agent itself with version 3's instructions, which Owner action 4's deployment and the live check show.
- **Whether an agent's text reply is trimmed anywhere in the run path.** If it is, the join's one differing case cannot arise from a reply; the test with a stub reply shows it.
- `Raised.From31` and `EveryHandEditFolder_IsValidAtTheCurrent32` skip a folder whose name begins with `_` (read, `plan-19`, D4, as revised 2027-01-02). Task 5's two tests hold it for `_questions/`.
- **Whether the catalogue file's version sits in every package's `lock.json`,** which decides if all 22 lock hashes move in Task 6.
- **Whether V32 holds a copy of the contract test that ties the `judgement` agent's built-in schema to its registry format.** 31 has it (`tests/V31ContractsTests.cs:299-318`). Task 6 gives the rule for a copy.
- **Which of the places that wire `parts` at 31 a question needs** (Task 6 lists the candidates; the two publish-and-run tests decide).
- **Whether the copied `FormatReads` and typed reads are available to a rewriter step** for steps 57e and 57f as they are for 57 to 57c. If 57f cannot tell a refused read without the checker, it calls **the expression checker on the rule alone** with `judgementForms` on, and the template check on the renderer's body alone, and writes its notices from the refusals. It does not call the package reader: once `plan-26`, `plan-27` and `plan-29` are built, steps that write required members (`classifier`, `prompt.format`) run after 57f, so a whole-package parse at 57f's place would refuse the package for a member not yet written (a guess of the fourth reader; no 32 code exists). If neither is possible, a **block**.
- **Which production packages hold a classifier, or a renderer that tests an answer.** The production store is not read by the planning agent.
- **How many `tests/V32*` files hold a classifier inline.**
- **Whether any hand-written node of `plan-19` is a classifier.** By its formats none is; the builder checks with `IsClassifier` once the folders exist.
- Not read in full: `package-questions.md`, `names.md`, `migration-round.md`, `open-decisions-proposals.md` and `patient-data.md`; parts 05 and 07; part 06 beyond § 2.4 and the passages on a question.

## Points ruled after the revision (R624 to R626, 2026-12-26)

1. **R624.** A placed answer that is `null` writes nothing, as every value that may be `null` does (the dialect's § 3; part 06). `Follow-up booked: {{ node.follow_up.value.answer }}` gives "Follow-up booked: " on a note that does not settle it. A test pins it.
2. **R625.** `plan-19`'s `…_choice` and `…_terms` agent nodes take `onEmpty: accept`, as its final nodes do (R576). `plan-19`'s D9 says so.
3. **R626.** The forms a template may use on an answer: all four in a renderer's body on its own `value`; `!= null` only in any other body. The rewriter of R621 (step 57c) touches renderers' bodies only. **R846 (2026-12-27):** the ruling stands, and V32's presence guard is widened so that `!= null` on an answer does pass outside a renderer; the fact first given for R626 was wrong.

## Revisions (2026-12-26, after the owner's rulings, the trial and the independent review)

| From | Change |
|---|---|
| R604 | The area is two plans; this one is Part B of the draft |
| R609, R610, R613, R614 | Every classifier has a `question`; the join; the row's member; the trimming form refused and a placed snippet's one condition |
| R611, R612, R619 | Version 3's paragraph is printed word for word, the changes are four, and the trial is cited with what it does not show |
| R615, R620, R621 | The four forms in a template, with what is reachable where; three more reads ruled; step 57c for a renderer's body |
| R616, R617, R618 | A notice for each rewrite of 57a; versions 1 and 2 stay; a macro's `question` is area 13's |
| R623 | One rule for an empty object on every agent node; `PlanRunner.Agents.cs` named |
| Finding 1 | The hand edits are written under `_questions/` and moved at the switch |
| Finding 2 | A task builds the template check (Task 4) |
| Finding 3 | "`EmptyValue` already says so" was wrong for agent nodes; corrected under R623 |
| Finding 4 | Three nodes resolve to version 3; ten entries; `question: null` on every row is listed as moving |
| Finding 5 | Six earlier tests are named in Task 6; `judge.md` gains a new sentence (D6) |
| Finding 6 | The inline packages that hold a classifier are converted at the switch |
| Finding 7 | The join's condition is stated, with a test on a reply that ends in a line ending |
| Findings 8, 9 | The trimming form and a snippet folder's item are in the question's rules, with tests |
| Finding 11 | The whole instructions paragraph, not a splice |
| Finding 12 | The steps follow `plan-02`'s `IRewriterStep`; 17 as raised, 16 on `migrated/` alone |
| Finding 14 | The folder layout of `plan-19`'s D4; no snapshot in the new folders; step 51 carried to area 13 |
| Finding 15 | The unpinned contracts are read from `_questions/_contracts/` |
| Finding 16 | The order 57, 57a, 57b, 57c; `!answer` becomes `=== false` |
| Finding 17 | `question` on a row that did not run; `question` on every entry; the Api files; stale open-point text removed |
| Finding 18 | The registry format stays a type array; `anyOf` only in the agent's file |
| Findings 19 to 23 | Ruled as R619 to R623; a `with` reference is refused by typing; a placed `null` is R624 |

## Revisions (2026-12-27, after the second independent read)

| From | Change |
|---|---|
| R846 | The copied `IsPresence` is widened for a `judgement`'s `answer` with `!= null`, in the switch task, with two publish-level tests; the dialect file is in Task 1; the fact row and the template table say what 31's guard takes |
| R847 | Step 57a extended: `!` over `=== true` becomes `=== false` with a notice; `missing` naming an answer is left with a notice. `EmptyObjectNoticeStep` writes a notice for a 31 `failIfEmpty` on an object-format agent node |
| R770 | Step 57c's number is part 09's, not this plan's |
| The second read, finding 2 | `FormatLeaves.Single` is added here for a closed value that is a whole format (D1); `plan-31` reuses it |
| The second read, finding 4 | Task 2 keeps to pure `Join` cases; the proof on the three bodies is `SentBytesTests` at the switch |
| The second read, finding 5 | `plan-22`'s `per-leaf` package is no classifier and is not converted; a test pins it |
| The second read, finding 12 | Who builds `QuestionScope` and who renders the question's lines |
| R874 | The four forms as ruled: `!` over `=== true` → `=== false` and `!` over `=== false` → `=== true`, each with a notice; `missing` naming an answer left, with a notice; `!` over `=== null` left as a refusal. A test for each |

## Revisions (2026-12-27, after the third independent read)

| From | Change |
|---|---|
| The third read, finding 1 | `EmptyObjectNoticeStep` leaves out a `concept_list` agent node: the rewriter runs before the hand-edit folders are laid over, and 16 of the 22 hold a `failIfEmpty` sentence. A test for the exception; the fixtures test runs the step where the rewriter runs it |
| The third read, finding 2; R896 | The trial behind R619 put the question before the note; the earlier 320-call trial of the question's place is cited with its one differing pair; the trial with the question after was run (288 calls) and gave the same answers; its result is written in the plan |
| The third read, finding 3; R898 | Step 57e: R616's notice for each `=== false` on an answer written by the author, and `== false` in a renderer's body, with no rewrite |
| The third read, finding 4; R898 | Step 57f: one notice for each other read of an answer that 32 refuses and no step rewrote |
| The third read, finding 5; R902 | The evidence member is found with `plan-17`'s `EvidenceShape` before narrowing and is the one list leaf a classifier may hold; a number with an `enum` makes a format no classifier. Tests for both |
| The third read, finding 6 | A question's reads are body reads for the graph and the flags; the V32 copies of the places that wire `parts` are listed in Task 6; `BodyComposer.ComposeQuestion` is named; two publish-and-run tests |
| The third read, finding 7 | The copied `AsksNothing` most likely stopped firing at `plan-17`'s switch. D6 and Review Focus 3 no longer rest on it; the builder reads what the test expects. `plan-17` is the planning agent's to correct |
| The third read, finding 8 | The join also differs from today's bytes when the last placed value is empty; a `Join` test for it |
| The third read, finding 10 | 31's contract test for the `judgement` agent is cited; the rule for a V32 copy (the `current` version only) is in Task 6 |
| The third read, finding 13 | `EmptyObjectNoticeStep` is step 57d; the Spec line names 57c and 57d |
| The third read, finding 15 | Task 5 also tests that `plan-19`'s folder test does not meet `_questions/` |
| The third read, area 13's finding 14 | Step 51 removes two of the three hand-edited `judgement` nodes, not three |
| The cross-plan pass after the third read | `IsClassifier` counts a leaf only where `keptBecause` is `closed_type` (area 15's finding 9; this plan's own "kept by its type"); D6 follows `plan-17`, which now keeps A11-013 alive through its switch |
| R920, R930 | Ruled after the revision: `plan-26`'s steps stand after this plan's last step, 57f (R920). A V32 copy of the `judgement` contract test compares the catalogue's current version only, as ruled (R930) |

## Revisions (2026-12-28, after the fourth independent read)

| From | Change |
|---|---|
| The fourth read, finding 1; R950 | A notice is held as `{ file, rule, text }` on the report until it is written (`RewriterReport.Notices`, added in Task 5); `plan-26`'s step 51 re-keys the held notices of a node it removes. The cases are named; the edit to step 51 is `plan-26`'s and is listed under *carried* |
| The fourth read, finding 2 | Step 57e writes no notice for a `== false` that step 57c wrote either; it finds 57a's and 57c's rewrites by their held notices at the same file and rule. One test |
| The fourth read, finding 3; R951 | Step 57f covers a renderer's body: a new row of the rewrite table, a row of its test |
| The fourth read, finding 4 | A rewrite to `=== true` that carries a notice takes a plain "rewritten, same meaning" notice, a draft for the sitting; R616's sentence is kept for a rewrite to `=== false` and for 57e. One test |
| The fourth read, finding 5 | Part 09 § 4.9 holds rows for 57e and 57f (three passages said it did not); *Review Focus* 3, D6's tests and the *carried* line follow `plan-17` as it now stands (A11-013 kept alive; three nodes); the *Not verified* line on `AsksNothing` is removed; `plan-17`'s test is named as it is; the live check does not print the agent's version twice |
| The fourth read, finding 8 | Step 57f's fallback calls the expression checker on the rule alone, and the template check on the body alone, never the package reader |
| The fourth read, finding 11 | `quoted-judgement`'s count of classifiers is the builder's to state, with `IsClassifier` |
| The fourth read, finding 12 | "The object arm of" the copied empty test is what is replaced |
| Cross-plan pass after the fourth read (2026-12-28) | `RewriterReport.Notices` and `RewriterNotice(File, Rule, Text)` have one owner, this plan; `plan-26` consumes them |
| R969 | The `rule` of a held notice as a JSON pointer, or "the body" for a renderer's test, is ruled |
| The other agent's replies (2026-12-28) | Owner action 1 is answered: only version 1 of `judgement` is deployed and the service numbers in sequence, so this plan's version is 3 only after `plan-17`'s is deployed. Owner action 2's check is being run on the owner's word. Owner action 4 names the order |

## Revisions (2027-01-02, after the fifth read)

| From | Change |
|---|---|
| R1012 | The area's id is `12b`: the branch, the issue's title and the two commands of Owner action 3 |
| Finding 23-1 | `judgement@3.yaml` and `agents.json` write `version: "3"` outright; the marker `JUDGEMENT-VERSION-NOT-GIVEN` and Task 1's block are gone. Another number from the service is a change of its own, as `plan-17`'s Owner action 2 says |
| Finding 23-2 | Step 57e counts the `=== false` reads at one file and rule against the R616 notices 57a and 57c hold there; a plain notice never stands for an author's `=== false`. One test, four shapes |
| Finding 23-3; R969 | A held notice's rule for 57d is `/onEmpty`; step 51 leaves a notice about a term it took out, and does not drop it |
| Finding 23-4 | A notice's `Text` is the sentence only and names no file, node or rule; the held-notice test asserts it |
| Finding 23-5 | No change: R963 scopes R877 to plans 24 and 26, and Owner action 5 has the fixtures published again |
| `report-17-19.md`, outside its group; R1022 | D5: the catalogue's keyword check runs on `current` versions only, so versions 1 and 2 stay listed as they are; a test. Version 3 is a copy of version 2 and carries R252's `quote` description; a test holds the copy to the four changes. Owner action 4: the moment of the deployment and the comparison of the two hashes |
| R1024 | No build session publishes `judgement@3` to the public registry (Global Constraints, Owner action 4) |
| R1049 | `ComposeQuestion` is called with the body's request until `plan-28`'s switch and never reads its `Placed` map: a question's snippets are no entries of `placements` and each is placed; the signature `plan-28` gives it is named; one test in Task 6. Opened: `V31/Templates/BodyComposer.cs` (`Place`), `Composition.cs` (`ComposeRequest`), `AgentTurn.cs` (`Prepare`), `V31/Run/PlanRunner.Placements.cs` |
| `report-39-42.md`, outside its group | Step 47b's class is named (`EmptyQuestionStep`); step 47 is a hand edit with no class and no entry of the step list |
| `report-04-08.md`, outside its group; R1015 | No change: this plan cites nothing of `plan-08`'s deleted D3, and "a nullable boolean of any other format keeps the plain rules" stands |
| `plan-19`, D4, as revised | The rule for a folder whose name begins with `_` is read there; two *Not verified* lines become one fact |

## Revisions (2026-12-28, after the strict-mode check)

| Source | Change |
|---|---|
| The other agent's reply to `message-judgement-version-3.md`, point 2 | Both schema forms are accepted and `null` is answered; the agent's file writes the type array; the `anyOf` fallback and its block go; `judgement`'s numbering is untouched, so versions 2 and 3 stand |
