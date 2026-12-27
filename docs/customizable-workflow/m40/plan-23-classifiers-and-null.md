# specVersion 32 classifiers with a `question`, and a `judgement` that may answer `null` Implementation Plan (Milestone 40, area 12, second pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 12 in one plan. The owner ruled its fifteen open points (R604 to R618), and R604 cut the area into two pull requests; this is the second. The words a model reads for `null` were tried on the stand-in model (R612; `model-trials.md`). An independent reviewer, who did not write the draft, then read it against the sources and counted the fixtures with scripts of its own; its findings are applied, and the owner's rulings R619 to R623 are in place of the points it raised. The section *Revisions* at the end lists what changed. A second independent reader, who had seen neither the draft nor the first review, read it on 2026-12-27; its findings are applied and the owner ruled its points (R846 and R847).

## Context

Area 12 opens slice 3 (#1607), after area 10. It is two pull requests (R604). The first, `plan-22-leaves.md`, builds the record of each leaf and `FormatLeaves`, which this plan reads. This plan holds #1416 and rewriter steps 47, 47b, 57, 57a and 57b, and step 57c for templates (R621; the number is in part 09 § 4.9 by R770).

**Not this plan's:** everything in `plan-22`; a macro's `question` and its `classifier` struct, and steps 51 to 53a, which are area 13's (R618); an input's `leaves` (area 15); `x-patientData` (slice 5); History's line for a question (Milestone 41, R25); the switch that combines classifiers (not built, P3).

The build is run by factoryctl as area 12 of build `m40`, into `m40-build`. This plan's branch is written as `m40-area-12b`, a name not checked against factoryctl. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a classifier holds its question in a `question` member that the engine places after the body; a `judgement` may answer `null` when the text does not settle the question; and every read of that answer, in a rule or a template, is held to four forms, so that "could not tell" is never counted as a yes or as a no by accident.

**Architecture:** only `V32` code changes, and no shared file. "Is a classifier" is one function over `plan-22`'s `FormatLeaves`. The question is joined to the composed body before anything else is added to a prompt (the copy of `V31/Templates/AgentTurn.cs:74-78`), so `plan-17-quoted-and-evidence.md`'s trailing schema (R486, R547) and the retry text still come last. The four forms are checked where the checker types a comparison, with the read marked by `FormatReads` as a `judgement`'s `answer`; a second check holds a template's condition to the same forms (R615). The registry's `judgement` and a third version of the `judgement` agent carry the nullable answer (R549). The new pieces are written and tested before anything calls them; one switch task wires them, moves the pins and regenerates the goldens (R331, R332).

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/04-nodes-and-producers.md` §§ 7, 8.1 and 13; `01-files-and-members.md` § 7.2; `03-rule-language.md` §§ 5.1 and 7; `06-templates-and-macros.md` § 2.4 and the dialect's § 4; `08-record-and-patient-data.md` §§ 5.6 and 12.2; `09-migration-and-switch.md` §§ 4.7 and 4.9 (steps 47, 47b, 57, 57a, 57b); `producers.md`, round 8, read in full; `design-rulings.md`, R12, R18, R29, R33, R49, R64, R65, R67, R71, R78, R120, R199, R276, R527, R547, R549, R579, R580 and R604 to R626 (of which this plan applies R609 to R621 and R623), R770, R846 and R847; `open-decisions-proposals.md`, E1, E41, E42, E44 and E80; `package-questions.md`, P1, P9 and P32; `model-trials.md`, the trial of 2026-12-26 for R611.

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
| **The join of R610 gives the three migrated `judgement` nodes the bytes they send today only when the last value the body places does not end in a line ending.** If it does, two line endings stand before the question where today there are three | computed by the reviewer on the three bodies, with `\n` and with `\r\n` |
| No fixture scenario value ends in a line ending. `test/general`'s classifier places an agent's reply last, and no trim of an agent's text reply was found in `V31/Run/PlanRunner.Agents.cs`, `MacroReply.cs` or `RunAgentNodeV31Activity.cs` | checked; read |
| The deployed `judgement` agent's instructions read: "Answer in the `answer` field: true for yes, false for no. Choose the single best-supported answer from the text given; if the text does not settle the question, answer false and say so in the reason." Its built-in schema is strict, with `answer` a boolean | read, `external/consultologist-agents/agents/judgement.yaml` |
| At 31 an object is never empty on an agent node; `plan-15-retrieve.md` (D7) and `plan-20-list-operations.md` (D13) apply `EmptyValue` to `retrieve`, `detect`, `computed` and `call` only | read, `V31/Run/PlanRunner.Agents.cs:247-253` |
| **A placed boolean writes `true` or `false`, and a placed `null` writes nothing.** Placing a leaf that is not text is allowed: text, a date, a boolean and a number are written; only an object or a list is refused (A07-007) | read, `external/consultologist-package-format/v31/scriban-dialect.md` § 3, lines 109 and 114 to 117; `V31/Templates/TemplateValues.cs:85-91`; part 06, line 71 ("A `null` output renders as nothing") |
| A body's `if` may test recorded facts only. A data value is refused there, except the guard, tested bare or with `!= null`. A renderer's body may test its own `value` | read, the dialect's § 4, lines 133 to 160 |
| **31's guard accepts only a read whose format is an object, or a union of objects and `null`.** A `boolean \| null` answer is not one, so `{{ if node.x.value.answer != null }}` outside a renderer is refused by the copied code, with the sentence for a test of a data value. The first revision of this plan, and the fact given for R626, called it reachable; it is not until the guard is widened (R846) | read by the second reader and by the planning agent, `V31/Templates/SourceTemplates.cs:603-629` and `:652-662` (`IsPresence`) |
| `sent-before.json` holds only the 22 fixtures that publish | read, `plan-13-catalogues-and-using.md`, D13 |
| Under today's words every question a note does not settle is answered `false` (48 of 48). Under R619's words it is answered `null` (48 of 48), and no settled question is (0 of 96) | measured on the stand-in, 288 fictional calls, `model-trials.md` |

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
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.

## What is built, and what is not

| Thing | Before this plan | After | Ruling |
|---|---|---|---|
| A classifier | an agent node like any other; `judgement` alone is checked for a question | an agent node whose format is flat with a closed leaf: `question` required, and refused on any other node | R609; round 8; R12; P1 |
| Where the question is sent | in the body, wherever the author wrote it | after the body and one blank line | R610; E41 |
| The rendered question | not recorded apart from the prompt's hash | `question` on the row, kept for life | R613; R33 |
| `judgement`'s `answer` | boolean | `boolean \| null`; `null` when the text does not settle the question | round 8; R527 |
| The `judgement` agent | version 2 (`plan-17`) | version 3, with R619's instructions; versions 1 and 2 stay listed | R549, R617, R619 |
| A rule on a `judgement`'s `answer` | any form | `=== true`, `=== false`, `=== null`, `!== null`; every other read refused, inside a list operation too | R65, R78, R620 |
| A template's condition on that answer | as the dialect's § 4 | the same four forms, spelled `==` and `!=` | R615 |
| An empty object on an agent node | never empty (as 31) | empty by `EmptyValue`'s one rule, on every agent node on an object format | R623 |
| A macro's `question` and `classifier` | none | none: area 13 | R618 |

### A classifier and its question

- **`Classifiers.IsClassifier`:** an agent node whose format is an object, every member a leaf that is not a list, at least one of them kept by its type (a boolean, an enum, a constant), every other one text; and at most one member that is the evidence list, narrowed or not. A number or a date leaf makes it no classifier. `concept_choice` and `proposed_terms` (`plan-19`) hold a list and are not classifiers.
- **`question`** is an array of lines beside `prompt`, after it in the stored order (part 01 § 7.2). It is required on a classifier and refused on any other node. Publish refuses one that is `[]`, or whose text outside its placements is only white space and which cannot be rendered in full at publish; one that places only snippets is rendered at publish and refused when blank.
- **What it may place** (round 8; P9; E42, E44; R64): a snippet with `"if": null` that itself places only what a question may place, spelled `{{ snippet.<id>.content }}` or `{{ snippet.<folder>.<id>.content }}` (R614: `"if": null` and nothing more of M20's); inside a loop over a snippet folder, `item` and `{{ item.title }}`; a kept leaf of an input or of a node (`{{ input.visit_kind.value.title }}`, `{{ node.triage.value.value }}`).
- **A snippet folder's item read in a question is checked as a placed snippet is:** its header's `if` is `null` and its body places only what a question may. An item whose body places `{{ input.consult_draft.content }}` would put patient text in a string kept for life, and is refused.
- **Refused in a question:** a template `if` or loop, a renderer pipe, **the trimming form `{{~ … }}` or `{{ … ~}}` (R614)**, a bare snippet, text of an input or a node, `profile.*`, `run.*`, a macro, a part.
- **A value that can be `null`** needs a guard in the node's own `if`; publish refuses the question otherwise, with round 8's sentence naming the two fixes.
- **The join (R610).** The prompt's text is the composed body with every trailing line ending dropped, then one blank line, then the question's lines joined by `LineEndings.Join` (R199), then one line ending. The blank line and the final ending are `LineEndings.Stored`. `plan-17`'s trailing schema (R486, R547) and the retry text follow as they do today. **This is byte-equal to a body that ended with a blank line and the question only when the last placed value does not end in a line ending**; where it does, two line endings stand before the question and not three. A test pins the new bytes.
- **`resolve.json`** holds `question` on every node entry: the lines on a classifier, `null` on every other. The question's reads join the entry's `reads`; no separate list is written.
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
- **The agent's definition,** `agents/v32/definitions/judgement@3.yaml`, is a copy of `judgement@2.yaml` with **four changes**: `version` (the number the other agent gives; Owner action 1); the built-in schema's `answer` type; its description, as above; and the instructions' second paragraph, which becomes, word for word (R619):

  > Answer in the `answer` field: true for yes, false for no, null when the text does not settle the question. Choose the single best-supported answer from the text given. If the text does not settle the question, answer null and say so in the reason. Answer false only when the text shows the answer is no.

  Version 2's sentence about `evidence` (R548) follows unchanged. `agents.json` gains version 3 with its `definitionHash`, and `current` becomes 3. Versions 1 and 2 stay listed (R617, R71).
- **If the service's strict mode refuses the type array** in a built-in schema, the agent's file alone writes `anyOf` of the two types; the registry format stays a type array. If both are refused, a **block**.
- **Measured** (R612; `model-trials.md`): on the stand-in, with this paragraph and this schema as a strict schema, `null` on 48 of 48 unsettled questions and on none of 96 settled ones; no settled answer moved. **Not shown:** the deployed agent, whose schema is built in; any open-weight model; a real note, a long note or one in French; an answer that is only implied, or a note that contradicts itself; a quoting judgement; more than three runs.

### An empty object on an agent node (R623)

`EmptyValue.IsEmpty` (`plan-15`, D7; `plan-20`, D13) decides for every agent node on an object format: `null` as a whole, or every member `null`, blank text or an empty list; a boolean, a number and a choice never are. So a `judgement` is empty only when `answer` is `null`, `reason` is blank and `evidence` is `null` or `[]`. This replaces the copy of `V31/Run/PlanRunner.Agents.cs:247-253`, which `plan-15` left as at 31. No fixture changes: no object-format agent node has an `onEmpty` of `fail` once `plan-19` has replaced the concept nodes (counted). `plan-19`'s `…_choice` and `…_terms` agent nodes can now be empty (`{ "chosen": [] }`, `{ "terms": [] }`); their `onEmpty` is `accept` (R625).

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
| `!` over `=== false`, as `{ "!": [ { "===": [ answer, false ] } ] }`, which R620 refuses | 57a, extended (R874) | `=== true`, **with a notice for each rewrite**; exact, since at 31 the answer is never `null` |
| `!` over `=== null` or over `!== null`, which R620 refuses | none (R874) | **left as written; publish refuses it** with R620's sentence. At 31 the answer is never `null`, so no fixture or migrated rule is expected to hold it |
| `missing` or `missing_some` naming the answer's path, which R620 refuses | 57a, extended (R847, R874) | **left as written, with a notice** naming the file and the rule and telling the author to write `=== null`. No exact equivalent exists: the operation gives a list, and at 31 it also lists the value of a node that did not run. Publish then refuses the rule until it is edited by hand (R120) |
| in a renderer's body: `{{ if value.answer }}`, `!= false` → `== true`; `!value.answer`, `!= true` → `== false` | 57c (R621, R770) | as shown, **with a notice for each rewrite** |

The steps run in the order 57, 57a, 57b, 57c. `!answer` becomes `=== false`, never `!(answer === true)`. R616's notice says, in draft: "This test was also true at 31 when the text did not settle the question, since the answer was then false. At 32 that answer is null and the test is false." At 31 no body but a renderer's could test an answer, since it was a data value that could not be `null`.

**One more notice, with no rewrite (R847).** At 31 an object is never empty on an agent node, so a `failIfEmpty` sentence on an object-format agent node could never fire (`V31/Run/PlanRunner.Agents.cs:247-253`). Under R623 it can at 32. `EmptyObjectNoticeStep` writes one notice for each object-format agent node whose 31 header held such a sentence (by then `"onEmpty": { "action": "fail", "sentence": "<text>" }`, as `plan-02-renames.md`'s step 18 wrote it), naming the file and saying that the node now fails when its whole value is empty by `EmptyValue`'s rule. It changes no member. No fixture has such a node (0 of 23 object-format agent nodes once `plan-19` has replaced the concept nodes, counted by the second reader); the production store was not read.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | `Classifiers.IsClassifier` reads `plan-22`'s `FormatLeaves.Of`, and a leaf with `IsList` makes a format no classifier. "Kept" in a question's reads is that table's label. **For a closed value that is a whole format** (`{{ input.visit_kind.value.title }}`, part 04 § 7; this plan's `classifier/` package places one), `Of` gives `null`, so this plan adds `FormatLeaves.Single(JsonNode? format, FormatSet formats) : FormatLeaf?`: the one leaf of a format that is not an object, by the same table, or `null` for an object. It is the only other place that says what is kept, and `QuestionCheck` reads it. `plan-31-kept-values.md` reuses it and adds the author's mark as an argument; it does not write a second rule. A number or date marked by the author is slice 5's and cannot be placed until then. | P9; `plan-22`, D1; the second read |
| D2 | The four forms hold wherever the value's format is the registry's `judgement`: nested in a package format, and inside a list operation. | E1; R65, R78 |
| D3 | The template check is `TemplateAnswerForms`, called from the copied `SourceTemplates` where it types a body's `if`; it uses the same mark as the rule checker. **It only adds refusals.** What lets `!= null` on an answer pass outside a renderer is the widening of the copied `IsPresence` in the switch task (R846): a read marked as a `judgement`'s `answer`, with the operator `!=` and the literal `null`, and no pipe. The bare form is not admitted for an answer. A publish-level test holds both. | R615, R626, R846 |
| D4 | The rendered question is in `inputHash` already, since it is part of the text sent. No hash definition changes. | plan |
| D5 | `judgement` versions 1 and 2 stay in the catalogue. A package pinned to one of them never answers `null`; the four forms hold for it all the same. | R617, R71 |
| D6 | The three fixtures that do not publish at 31 stay refused at 32. `APackageRefusedAt31_IsRefusedAt32_WithTheSameSentences` changes in two ways: A11-013 becomes the empty-question sentence on the six `judgement` nodes; and `example-nested-note/nodes/refine/judge.md` (format `verdict`), which A11-013 never refused, gains that sentence as a **new** one. | `plan-01-scaffold.md`, line 235; the review |
| D7 | Ten packages get a hand-edit folder, or an addition to the one `plan-19` made (`test/general`, `example-v12-constructs`): the three `judgement` nodes and the seven package-format classifiers. Each is laid out as `plan-19`'s D4: `files/`, `notices.json` with `{ file, text }`, a `README.md`. **The eight new folders hold no snapshot file:** a classifier's stub is made from its schema, and the generated snapshot is regenerated at the switch. | A2, A10, A14; R561, R579 |
| D8 | Until the switch the hand edits are written under `tests/Fixtures/V32HandEdits/_questions/<package>/`, which `Raised.From31` does not read, as `plan-19` kept `_contracts/`. Task 6 moves them into place. Test-only copies of the pushed contracts are in `tests/Fixtures/V32HandEdits/_questions/_contracts/`, deleted by Task 6. | the review, findings 1 and 15 |
| D9 | New sentences and notices are drafts until slice 6's review, each listed in the pull request. | K44; R339 |
| D10 | The switch is one task. | R331, R332 |

## Owner actions (not tasks)

**Needed before this plan is approved (R580's pattern).** Both are asked of the other agent in `docs/customizable-workflow/m40/message-judgement-version-3.md`:

1. The number a third version of the `judgement` agent would get in the model service. Until it is given, `judgement@3.yaml` carries the marker `JUDGEMENT-VERSION-NOT-GIVEN`, which the catalogue's check refuses.
2. Whether the service's strict mode accepts `"type": ["boolean", "null"]` on `answer` in an agent's built-in schema. The stand-in called directly accepted it (measured); the deployed agent is not shown.

**After approval:**

3. Approve: `sudo factoryctl add plan …` under area 12.
4. After the contracts are merged: have the other agent deploy `judgement` version 3 from `agents/v32/definitions/judgement@3.yaml`. Versions 1 and 2 stay deployed.
5. After the merge and the deployment: deploy dev, publish the raised fixtures again, and read on dev one migrated `judgement` node and one package-format classifier on a fictional note (R609; Task 7's live check).

## Review Focus

1. **A "could not tell" counted as a yes or as a no** → `JudgementAnswerTests.OnlyTheFourForms`, one row for each row of the rule table, at the top of a rule, under `and`, `or`, `!`, `if`, and inside `filter`, `some`, `all` and `none`; and `TemplateAnswerFormsTests`, one row for each row of the template table (Tasks 3, 4).
2. **Patient text in a question** → `QuestionCheckTests.ATextRead_IsRefused`, for an input's `.content`, a node's text leaf, a snippet that places either, and a snippet folder's item that places either; and `AQuestionsRow_HoldsNoMarkerWord` (Tasks 2, 6).
3. **A prompt that changes when only the question was split out** → `plan-13`'s `SentBytesTests` at the switch, where the recorded `inputHash` of each of the three `judgement` nodes that publish must be equal (Task 6); and `QuestionJoinTests.AReplyThatEndsInALineEnding_HasTwoLineEndingsBeforeTheQuestion`, which pins the one case that differs, on strings (Task 2). The proof on the three bodies cannot be made before the switch: the hand-edited bodies come in Task 5, `sent-before.json` holds hashes only, and the copied `AsksNothing` refuses a `judgement` body with no question until Task 6 removes it.
4. **A migrated rule or renderer that silently changes meaning** → `Step57a_WritesItsNotice` and `Step57c_WritesItsNotice`, one notice for each rewrite (Task 5).
5. **A model told something other than what was measured** → `TheJudgementDefinition_Version3_HoldsTheRuledParagraph`, which compares the file's instructions with R619's text byte for byte (Task 6).

---

### Task 1: The contracts, pushed and not pinned

**Files (submodules, on their `m40-build`):**
- `external/consultologist-package-format/v32/`: `formats/judgement.json` (`answer`); `scriban-dialect.md` (§ 4: the guard also takes a `judgement`'s `answer`, with `!= null` only, and the four forms in a renderer's body; R615, R846); schemas `node-agent` (`question`), `resolve` (the entry's `question`), `test` (a `judgement` value's `answer` may be `null`); `sentences.json` (the question's refusals, the trimming form among them; the refused forms on an answer, in a rule and in a template; A11-013's successor; R616's notice); the hand-written instances, edited so each stays valid; `conformance/stored-form/` gains a pair for `question`'s place (`plan-21`, D12); `scripts/check-v32.py`; `package-format-v32.md`
- `external/consultologist-agents/agents/v32/`: `definitions/judgement@3.yaml`; `agents.json` (version 3, `current` 3). **Block** until Owner actions 1 and 2 are answered.
- `external/consultologist-provenance/provenance-record.md` (a row's `question`, kept for life)

- [ ] **Step 1:** Edit; run each check script; push each `m40-build`. Do not move a pin. List the definition's four changes for the pull request.
- [ ] **Step 2:** Copy the pushed files the next tasks' tests need into `tests/Fixtures/V32HandEdits/_questions/_contracts/` (D8). Full suite, otherwise unchanged. Commit and push.

### Task 2: The classifier rule, the question's check and its join, written and not called

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/Classifiers.cs`, `V32/QuestionCheck.cs`, `V32/Templates/QuestionText.cs`; `tests/V32Source/ClassifiersTests.cs`, `QuestionCheckTests.cs`, `tests/V32Templates/QuestionJoinTests.cs`
- Modify: `src/Consultologist.PackageFormat/V32/FormatLeaves.cs` (`Single`, D1), `tests/V32Types/FormatLeavesTests.cs`

**Interfaces:**
- Produces: `Classifiers.IsClassifier(JsonNode? format, FormatSet formats) : bool`; `FormatLeaves.Single(JsonNode? format, FormatSet formats) : FormatLeaf?` (D1); `QuestionCheck.Check(string subject, JsonArray? question, bool isClassifier, QuestionScope scope) : IEnumerable<SourceRefusal>`, where `scope` gives each read's leaf label, whether it can be `null`, whether the subject's `if` guards it, each snippet's header and body, and each snippet folder's items; `QuestionText.Join(string composedBody, IReadOnlyList<string> renderedLines) : string`. Area 13 calls the same three for a macro's `question` (R618). **Who builds `QuestionScope`:** the copied `SourceTemplates`, at the switch, from the scope tree and typed reads it already holds for a body, with each read's label from `FormatLeaves.Of` or `Single`. **Who renders the question's lines at a run:** `AgentTurn.Prepare`, with the composer it uses for the body (Task 6).

- [ ] **Step 1:** Tests: `IsClassifier_OverTheFixturesAsRaised_Finds17`; `AFormatWithAList_OrANumber_OrANestedObject_IsNot`; `AJudgement_NarrowedEitherWay_Is` (P1); `ConceptChoice_And_ProposedTerms_AreNot`; `AQuestion_OnANodeThatIsNoClassifier_IsRefused`; `AClassifier_WithNoQuestion_IsRefused`; `AnEmptyList_OrWhiteSpace_IsRefused` (A11-013's successor); `AQuestionOfOneSnippet_IsRenderedAtPublish_AndRefusedWhenBlank`; one test for each thing a question may place, and one for each it may not, `TheTrimmingForm_IsRefused` among them (R614); `ASnippetWithOnlyIfNull_MayBePlaced` (R614); `AFolderItem_ThatPlacesText_IsRefused` and `AFolderItem_WithAnIf_IsRefused`; *Review Focus* 2's first; `ANullableRead_WithoutAGuard_IsRefused_NamingTheTwoFixes`; `…WithAGuardInTheNodesIf_Passes`; `ProfileInAQuestion_IsRefused` (R64); `Join_DropsTheBodysTrailingLineEndings_AddsOneBlankLine_AndEndsWithOne` (R610); `Join_UsesLineEndingsJoin_AndStoredEndings` (R199); *Review Focus* 3's second, and pure `Join` cases on strings only (no fixture body is composed in this task); `Single_OfAnEnumFormat_IsKept_AndOfATextFormat_IsNot`; `Single_OfAnObjectFormat_IsNull`; `AQuestion_MayPlaceAClosedValueThatIsAWholeFormat` (D1).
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
- Create: `src/Consultologist.PackageFormat/Migration32/ClassifierSteps.cs` (steps 47b, 57, 57a, 57b and 57c, and `EmptyObjectNoticeStep` (R847), each an `IRewriterStep` with `Apply(RewriterPackage package, RewriterReport report)`, `plan-02-renames.md` D7); `tests/V32Renames/RewriterTests.Classifiers.cs`
- Create, **under `tests/Fixtures/V32HandEdits/_questions/<package>/`** (D8), for `edge-missing-marker`, `edge-unruled-whitespace`, `test/general`, `composer-sources`, `edge-answer-outside-set`, `edge-gated-leaf`, `example-classifier-scope`, `example-prior-letters`, `example-problem-list` and `example-v12-constructs` (D7): under `files/`, each classifier's node file with its `question` and its edited body; the `notices.json` entries; a `README.md` for each new folder

- [ ] **Step 1:** Tests: `Step47b_WritesAnEmptyQuestion_OnThe17_AndLeavesEveryBody`; `Step47b_NoticesNameTheFileAndTheMember`; `Step57_57a_57b_57c`, one row for each row of the rewrite table, at the top of a rule and nested; `NotOnTheAnswer_BecomesEqualsFalse_NeverNotOverEqualsTrue`; `Step57a_NotOverEqualsTrue_BecomesEqualsFalse_WithItsNotice`, `Step57a_NotOverEqualsFalse_BecomesEqualsTrue_WithItsNotice`, `NotOverEqualsNull_IsLeftAsWritten_AndPublishRefusesIt` (R874) and `Step57a_MissingNamingAnAnswer_IsLeft_WithANoticeNamingEqualsNull`, the second for `missing` and for `missing_some` (R847); `AFailIfEmptySentence_OnAnObjectFormatAgentNode_GetsOneNotice_AndNoMemberChanges`, `…OnATextFormatNode_GetsNone` and `TheEmptyObjectNotice_OnTheFixtures_IsWrittenNowhere` (R847); *Review Focus* 4; `TheSteps_OnTheFixtures_RewriteNoRuleAndNoTemplate` (all 9 reads are `=== true`; no renderer tests an answer); `EachOfTheTenPendingFolders_HasNoEmptyQuestion`; `TheThreeJudgementBodies_LoseOnlyTheirQuestionAndTheBlankLineBeforeIt`; `RaisedFrom31_DoesNotReadTheQuestionsFolder` (if it does, a **block**: the folder moves outside `V32HandEdits/`).
- [ ] **Step 2:** Implement and write the hand edits. The wording of each package-format classifier's question is the builder's judgement under A14, each a notice (R609). Full suite. Commit and push.

### Task 6: The switch

**Files:**
- Modify, reader and publish: `V32/SourceShapes.cs` and `Format/StoredOrder.cs` (`question`), `SourceParser.Nodes.cs`, `Templates/SourceTemplates.cs` (the copy of `AsksNothing` removed; `QuestionCheck` and `TemplateAnswerForms` called; **the copy of `IsPresence` widened for a `judgement`'s `answer` with `!= null`, R846**; `QuestionScope` built), `SourceTypes.Nodes.cs`, `ResolveCompiler.Entries.cs` (`question` on every entry, and its reads), `ResolveCompiler.Requires.cs` (`judgement` at version 3), `ExpressionChecker.cs` (`judgementForms` on)
- Modify, run: `V32/Templates/AgentTurn.cs` (`Prepare` renders the question and calls `QuestionText.Join` before the trailer; the neutral text likewise), `Run/RecordRows.cs` (`question` on every row), `Run/PlanRunner.Agents.cs` (`objectsCanBeEmpty` on), `Harness/OfflineHost.cs`; `src/Consultologist.Api/V32/` wherever a row is assembled and wherever an agent's turn is prepared (the builder lists each file)
- Modify: `WorkflowPackageMigration31To32.cs` (steps 47b, 57, 57a, 57b, 57c and `EmptyObjectNoticeStep` after step 40 and before `DerivedStep` and step 46); move each folder of `_questions/` into `tests/Fixtures/V32HandEdits/<package>/`, merging into `plan-19`'s two; the pins; `tests/V32Catalogue/sent-before.json`; every inline test package that holds a classifier, converted to carry a `question`: `plan-17`'s `tests/Fixtures/V32/quoted-judgement/` (two classifiers; its prompts and goldens move), every inline `judgement` or enum-format agent node in `tests/V32*`, and the E2E `Fixtures32.cs`; the goldens and snapshots
- Create: `tests/V32Run/ClassifierRunTests.cs`; an example package `tests/Fixtures/V32/classifier/` (a `judgement` with a question that places an enum's title, guarded; a rule with each of the four forms; a renderer that tests `value.answer == null`; a classifier inside a loop over a snippet folder placing `item.title`)
- Not converted: `plan-22`'s `tests/Fixtures/V32/per-leaf/`. Its agent node's format holds a date, so it is no classifier and a `question` there is refused; `ThePerLeafPackage_IsNoClassifier_AndPublishesWithNoQuestion` pins it.
- Delete: `tests/Fixtures/V32HandEdits/_questions/`

**Earlier plans' tests this task turns:**
- `plan-17`'s `TheNineJudgementNodes_ResolveToVersion2`: version 3, and **three, not nine**: `sent-before.json` and `resolve.json` exist only for packages that publish, and six of the nine are in two refused packages. The test becomes `TheThreeJudgementNodesThatPublish_ResolveToVersion3`. `plan-17`'s `TheNineJudgementNodes_StayGenerated_AndGetNoTrailingSchema` is unchanged where it reads source files.
- `plan-13`'s `SentBytesTests`: the recorded entries are replaced for the `sentFormatHash` of the **three** `judgement` nodes that publish, and for the `inputHash` of the seven package-format classifiers; **the `inputHash` of the three `judgement` nodes must be equal** (no fixture value ends in a line ending); every other entry untouched. A change of another kind is a **block**.
- `plan-13`'s `EveryStartingAgent_DeclaresWhatTheTableSays`, if its table pins `current`: the `judgement` row.
- `plan-01`'s and `plan-02`'s `APackageRefusedAt31_IsRefusedAt32_WithTheSameSentences` (D6).
- `plan-15`'s and `plan-16-detect.md`'s `A31Package_RaisedTo32_HasNoNewKind_AndRunsAsBefore`, which runs over the fixtures with no hand-edit folder: its set shrinks from 17 to 9. `plan-19`'s `ARaisedPackageWithHandEdits_HasTheNewKinds` is held to `plan-19`'s five by name, since the eight new folders have no `detect` or `retrieve`.
- `plan-19`'s `EveryHandEditFolder_IsValidAtTheCurrent32`, over the thirteen folders.
- `plan-21`'s `StoredOrderTests.TheOrders_MatchTheSchemas` (`question`'s place), and its `stored-form` family.
- `plan-15`'s test that an agent node's object is never empty, if it has one: changed for R623.
- The copied tests of A11-013.

- [ ] **Step 1:** Write the failing tests. `ABody_TestingAnAnswerNotEqualNull_Publishes` and `ABody_TestingAnAnswerBare_IsRefusedAtPublish`, each a whole package through publish, since `TemplateAnswerForms`' own unit test passes while the copied guard still refuses (R846); `ThePerLeafPackage_IsNoClassifier_AndPublishesWithNoQuestion`; `AClassifiersPrompt_IsBody_BlankLine_Question`; `ACustomJsonClassifier_HasItsSchemaAfterTheQuestion`; `AQuotingJudgement_HasItsNarrowedSchemaAfterTheQuestion` (R547); `ARetry_ComesAfterTheQuestion`; `TheRow_HoldsTheRenderedQuestion_AndEveryOtherRowNull` (R613); `AClassifierThatDidNotRun_HasQuestionNull`; *Review Focus* 2's second and 5; `AnAnswerOfNull_Completes_AndEqualsTrueAndEqualsFalseAreBothFalse`; `AnAnswerOfNull_WithABlankReason_IsEmpty_AndOnEmptyApplies` (R623); `AMacroWhoseIfReadsEqualsTrue_IsNotOffered_OnNull`; `ACheckOverANullAnswer_CountsItAsNotPassed` (part 04 § 7.5); `TheThreeJudgementNodesThatPublish_ResolveToVersion3`; `AClassifierInALoop_HasOneRowForEachItem_WithItsOwnQuestion`.
- [ ] **Step 2:** Move the pins. Change the reader and publish; build. Change the run; build. Wire the steps; move the hand edits into place.
- [ ] **Step 3:** Convert the inline test packages. Regenerate the snapshots and the goldens, and read the diff: `question` on the 17 headers and on the **10** classifier entries, and `question: null` on every other entry and **on every row of every golden**; `judgement`'s `typeHash`, `formatHash`, `sentFormatHash` and the agent's version on the three; `requires.agents`; the seven changed prompts; the three package hashes; each `lock.json` hash that the catalogue's version moves, read from an earlier switch's diff. Export conformance, push, re-pin.
- [ ] **Step 4:** Full suite. Commit and push.

### Task 7: The Web, the documents, the live check and the pull request

- [ ] **Step 1:** Browser and render tests: a record whose row holds `question` opens. Expected: pass with no change to the Web. A failure that needs one is a **block**.
- [ ] **Step 2:** Extend `scripts/live-check-quoted-v32.cs` (`plan-17`), run by the owner on dev and never in CI: for each `judgement` row it also prints the agent's version and whether `answer` came back `true`, `false` or `null`. It prints no text.
- [ ] **Step 3:** Documents: what a classifier is; the question's place and the one case where the bytes differ; what it may place; `null`, the four forms in a rule and in a template; that a migrated package's "could not tell" is now `null`; what a placed `null` answer writes.
- [ ] **Step 4:** Full build and suite; `.github/scripts/run-e2e.sh`; each check script. Open the pull request. Under *Decisions made during build*: every question written by hand with its package, every draft sentence, the seven changed prompts, the Api files changed. Under *Owner actions*: the deployment of version 3 and the reading on dev.

---

## What a model is sent

- **The three migrated `judgement` nodes that publish** are sent the same bytes as before on every fixture (held by a test). On a run whose last placed value ends in a line ending, one line ending fewer stands before the question. What answers them changes: `judgement` version 3, told to answer `null` where versions 1 and 2 were told to answer `false`.
- **The seven package-format classifiers** are sent their question after the text and not before it, with the wording the builder writes. This is new text for a model, and one is read on dev (R609).
- **Measured:** `null` in place of "answer false", on the stand-in (R612). **Not measured:** the question after the body against before it (#1598, a later milestone); the deployed agent; any open-weight model.

## Not in this plan, and carried

- **Area 13:** a macro's `question` and `classifier` struct, the generated classifier, steps 51 to 53a, and step 47b again for a moved classifier (R618). It calls `Classifiers`, `QuestionCheck` and `QuestionText`. **Step 51 removes the three `judgement` nodes that feed one macro; the hand-edit files this plan writes for them would lay them back,** so area 13 deletes those files or marks them `.deleted`.
- **Area 15:** the rerun comparison; an input's `leaves`.
- **Slice 5:** `x-patientData`, `author_claim`, and a marked number or date in a question (P9).
- **Slice 6:** the three packages rewritten by hand (step 62); the sentence review.
- **Milestone 41:** History's line for a question (R25).
- **Later:** combining classifiers (P3).
- **`plan-17`** counts nine `judgement` nodes resolving to version 2 where three publish. That plan is not edited here; the planning agent is told.

## Verification (end to end)

1. The build, the suite and the browser suite are green on each pushed head; `V31FrozenTests` passes with its hash unchanged.
2. `QuestionCheckTests`, `QuestionJoinTests`, `JudgementAnswerTests`, `TemplateAnswerFormsTests` and `ClassifierRunTests` pass; `SentBytesTests` differs only as Task 6 lists.
3. `scripts/migrate-workflow-package.cs --to 32 --hand-edits` on `edge-missing-marker`, then `check-workflow-package-v32.cs`, exits 0.
4. The owner's, on dev, after version 3 is deployed: the live check prints version 3 and an answer on every `judgement` row.

## Not verified while planning (the builder reports, and stops where noted)

- **Whether the deployed agent's strict mode accepts the type array** (Owner action 2).
- **Whether an agent's text reply is trimmed anywhere in the run path.** If it is, the join's one differing case cannot arise from a reply; the test with a stub reply shows it.
- **Whether `Raised.From31` finds folders by existence or from a fixed list** (Task 5's test).
- **Whether the catalogue file's version sits in every package's `lock.json`,** which decides if all 22 lock hashes move in Task 6.
- **Whether a contract test ties an agent's built-in schema to its registry format.** If one does and the agent's file needs `anyOf`, a **block**.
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
