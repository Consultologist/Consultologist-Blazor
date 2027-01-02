# specVersion 32 what is kept of a value, the author's mark, and telemetry Implementation Plan (Milestone 40, area 15b: the second pull request of area 15)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 15 in one plan. The owner ruled its fourteen open points (R669 to R682), and R669 cut the area into three pull requests; this is the second. An independent reviewer, who did not write the draft, then read it against the rulings, part 08, the earlier plans and the code. Its first charge was patient data. Its findings are applied here, and the twelve points that needed the owner are ruled (R683 to R694). The section *Revisions* at the end lists what changed. A second independent reader, who wrote no plan and saw no earlier review, read the three plans of area 15 on 2026-12-27; its findings on this plan are applied, and the owner ruled the area's points (R852 to R854). A third independent reader read the three plans as revised on 2026-12-27; its findings on this plan are applied (the last *Revisions* table).

## Context

Area 15 is three pull requests (R669). This plan is built on `plan-30-record-names.md` and before `plan-32-rerun-comparison.md`.

**What this plan holds:** the author's mark `"x-patientData": false` and `author_claim` (`patient-data.md`, rulings 3, 4, 7 to 12); an input's `leaves`, `whole` and `equalsDefault` (R179, R407, R605, R673, R674); a single closed value on a node's row (R607, R673); and telemetry: the reply's hash out of the shared line for every version (ruling 14), the prompt's hash out of it for a 32 job (R108, R676), and every hash of a value out of the 32 engine's own three log lines (R683, R854). **No rewriter step:** the migration writes no mark.

**Not this plan's:** the rerun comparison (`plan-32`); the `events` log and release (area 16); the seed (Milestone 43).

The build is run by factoryctl into `m40-build`, as area `15b` on branch `m40-area-15b` (R1012: the second plan of an area takes the area's id with a `b`). The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a 32 job's record keeps for life exactly the values that cannot hold free text or that the author claimed, on inputs as on outputs, and nothing that could give a value back reaches telemetry from a 32 job.

**Architecture:** `FormatLeaves` (`plan-22-leaves.md`) gains the author's mark and stays the one place that says what is kept. The header's input entries are filled by the V32 starter, which holds each validated value; the shared header writer copies them. The mark, the input entries and `whole` sit behind one parameter, off until the switch (R331, R332). The 32 engine's own log lines lose their hashes in a task of their own, with no parameter: a log line is not a contract.

**Tech Stack:** .NET 10, xUnit, NSubstitute. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/08-record-and-patient-data.md` §§ 3, 7, 8, 12.2 and 13; `02-formats-and-inputs.md` § 1.7; `01-files-and-members.md` §§ 14.1 and 17; `patient-data.md`; `design-rulings.md`, R27, R31 to R34, R38, R106, R108, R109, R119, R164, R179, R180, R215, R261, R331, R332, R407, R579, R605 to R608, R622, R673 to R676, R683, R688, R689, R694, R698, R699, R852 to R854, R902, R1012; `plan-07-extraction-rows.md`, `plan-08-entry-and-doors.md`, `plan-13-catalogues-and-using.md`, `plan-21-formatter.md`, `plan-22-leaves.md`, `plan-23-classifiers-and-null.md`, `plan-30-record-names.md`.

## Counted and read for this plan

On the 25 fixtures **in 31's shape**. Nothing of 32 exists; the builder counts again at the switch.

| Fact | Basis |
|---|---|
| The fixtures hold 77 inputs: 14 booleans and 10 enums (24 single closed values), 2 numbers and 2 dates (unmarked), 3 objects, 6 lists of objects, 14 lists of text, 26 texts | counted twice |
| An input's entry is written by shared code from origins and hashes; it holds `id`, `origin`, `hash` and the origin's members, and no value | read, `Jobs/ConsultGenerationState.cs:2717-2790` |
| The shared writer writes `elements` only when an input has more than one origin; a typed list of objects has no `elements` array | read, `ConsultGenerationState.cs:2742-2751` |
| `format: "date"` is asserted on a reply: `"28/02/2026"` and `"soon"` are invalid | read, `tests/V31Types/FormatValuesTests.cs:120-133`; the input path was not read |
| One line serves the prompt and the reply in telemetry, with `Length` and `Sha256`, written by the shared model caller | read, `Agents/PromptDiagnostics.cs:32-37`; `Agents/AgentSectionGenerator.cs:70, 98, 131, 150` |
| The 32 activity reaches that caller through `IAgentAttempts.TryPromptOnceAsync` | read, `Agents/AgentAttempt.cs:235`; `Api/V31/RunAgentNodeV31Activity.cs:81` |
| **Three of the engine's own log lines write hashes for every job:** "agent attempt" (`PromptHash`, `RunNeutralHash`, `ReplyHash`, `ValueHash`), "row" (`ValueHash`, `InputHash`, `RunNeutralHash`), "render" (`Hash`, `NeutralHash`). The scaffold copies all three to `Api/V32/` | read, `Api/V31/RunAgentNodeV31Activity.cs:93-112`, `StoredRunRecorder.cs:46-54`, `RenderNodeV31Activity.cs:47-55`; `plan-01-scaffold.md:151` |
| **31 logs four more hashes, none of a value:** `RecordHash` at the seal and at a restore, a row's `StoredHash` and `WrittenHash` at a conflict, and `ResolveHash` at the start. The scaffold copies them too | read, `Api/V31/RecordSealer.cs:103, 115, 160`, `RecordRowStore.cs:244`, `ConsultGenerationOrchestratorV31.cs:119`, `V31JobStarter.cs:287` |
| **Engines at 30 and below log `InputHash` and `OutputHash` of a node from shared code,** which is not frozen | read, `Jobs/RunComputedNodeActivity.cs:80`, `Jobs/RunPromptNodeActivity.cs:328-331, 358, 409, 417` |
| `IAgentAttempts` is implemented by two hand-written fakes in 31's tests, which the scaffold copies, and by one NSubstitute substitute, which stubs no call | read, `tests/V31Engine/RunAgentNodeV31ActivityTests.cs:329`, `AgentTurnActivityTests.cs:557`, `PlanRefusalLogTests.cs:44` |
| **A substitute does not run a default interface method.** On NSubstitute 5.3.0, with the old member stubbed, the new overload returns a task whose result is `null`; a hand-written fake does fall through to the old member | measured by the third reader in a scratch project and run again by the reviser, 2026-12-27 |
| `plan-23` says a classifier's member is "kept by its type (a boolean, an enum, a constant: a leaf whose `keptBecause` is `closed_type`, never one kept by an author's mark, `plan-31`)" or text | read, `plan-23-classifiers-and-null.md`, *The rules*, the `Classifiers.IsClassifier` bullet |
| The shared startup line says today, with text logging off, "prompt and response lines carry length and SHA-256 only" | read, `Agents/PromptDiagnostics.cs:41-43` |
| `plan-22`'s leaf table keeps a labelled choice (a string with a `oneOf` of constants) as an enum is kept, and does not keep a number with an `enum` (R902) | read, `plan-22-leaves.md`, the leaf table |
| A test can capture the shared line by setting `Console.Error` | read, `tests/V31Engine/AgentSectionGeneratorSendTests.cs:337-345` |
| Every log record reaches Application Insights twice, and traces are excluded from sampling | read, `docs/CONFIGURATION.md:836-850`; `Api/host.json` |
| The row recorder logs under the plain category `StoredRunRecorder`, which 32's copy shares | read, `StoredRunRecorder.cs:35` |
| No test pins the engine's three lines; one pins the shared line | searched; `tests/PromptDiagnosticsTests.cs:17, 27` |
| A value typed `check_result` on a node "may carry model-written text" | read, `V31/Run/RecordRows.cs:193-195` |
| No fixture has a node typed `check_result` that is not a check | searched by the reviewer |
| `"whole"` collides with no member in `src/` | searched by the reviewer |
| The seven-day sweep drops the record's text blobs, signals `DropText`, purges the orchestration instance and never the entity | read, `Jobs/TextRetentionSweep.cs:99-113` |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md`, the whole `docs/customizable-workflow/package-format-v31/` folder.
- **The freeze:** nothing under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes. `V31FrozenTests` holds it.
- **The log lines below 32 stay as they are, on one condition (R683, worded as R250 words it):** real patient data is not processed until R250's step is done and **no job below 32 can start** (part 08 §§ 8 and 13; part 09 § 10). The lines are 31's three, in frozen code, and the node lines of engines at 30 and below, in shared code this plan does not change: `Jobs/RunComputedNodeActivity.cs:80` and `Jobs/RunPromptNodeActivity.cs:328-331, 358, 409, 417`, each with `InputHash` and `OutputHash`; and the shared line's prompt hash for a job below 32 (R108). Under the condition they only ever hold hashes of fictional values. This plan removes the hashes of values from 32's copies only. Confirming the condition is the owner's (Owner action 2).
- **Which hashes a 32 log line may hold (R854):** a record's hash, a row's hash at a conflict, and a package's `resolveHash` and `lockHash` stay. A hash of a value does not: of a prompt, a reply, a node's value, a render's text, a leaf.
- **What is kept, from part 08, word for word:**
  - "`kept` means 'the value cannot hold free text'. It does not mean 'the value says nothing about the patient'." (§ 7.1)
  - "The record as a whole is handled as patient data for its life." (§ 7.1)
  - "Retained text is never in a row: it is in the job's text blobs, and the row holds a hash." (§ 1.1)
  - "The sweep deletes text blobs and never rewrites a row." (§ 7.5)
  - "A hash of a small value is patient data. A hash of a boolean, a date, a number or an enum can be reversed by trying every value." (§ 7.3)
  - "No kept value and no per-leaf hash is sent to telemetry." (§ 8)
  - "The migration writes no mark. Nothing is claimed that an author did not claim." (§ 7.2)
- **Kept for the life of the record, and nothing else of a value:** a boolean; a string with an enum; a labelled choice, which is a string with a `oneOf` of constants (R902); a constant; a number or a date marked `"x-patientData": false`; a list whose elements are one of those (R34, R688). **Dropped seven days after the job, with only a hash kept:** every text, every plain `string`, an unmarked number or date, **a number with an `enum` that carries no mark (R902)**, a list of objects or of text.
- **A kept value is taken only from a value that passed validation.** A date is a string; an unvalidated "marked date" would be free text kept for life.
- **Shared code changes only where this plan names it:**
  - `Agents/PromptDiagnostics.cs` and `Agents/AgentSectionGenerator.cs`: the reply's hash leaves the line **for every version** (ruling 14); the prompt's hash is written unless the caller says the job is a 32 job (R676);
  - `Agents/AgentAttempt.cs:235`, the interface `IAgentAttempts.TryPromptOnceAsync`: an overload that carries "this is a 32 job"; the new member is a **default interface method** that calls the existing one, and `AgentSectionGenerator` overrides it. So no 31 call changes, and the two hand-written fakes (and their V32 copies) compile unedited and fall through to the old member. **A substitute does not:** NSubstitute does not run a default interface method, so a test that stubs the old member on a substitute and then runs the 32 activity gets a `null` result from the overload and fails far from the stub (the `AGENTS.md` trap). Today's one substitute stubs nothing, so it is unchanged; **a V32 test that stubs `TryPromptOnceAsync` on a substitute must stub the overload**, and the builder lists any it meets;
  - `Jobs/ConsultGenerationJobStarter.cs:38-44`, the record `ConsultGenerationJobOrigin`: one optional member, server-side only;
  - `Jobs/ConsultGenerationState.cs`: the 32 arm of the header's input entries copies three members the starter passed. The arm is chosen by `PackageSpecVersion` and writes nothing when the starter passed nothing, which is the case until the switch.
  - **The guard:** `SharedRecordTests.A31Header_IsByteEqualToTodays` passes at every task.
- **The sweep's code does not change.** An input's kept members are entity state for life; nothing else of an input's value survives `DropInputs` and `DropText`. Two tests pin it.
- **Explicit over default.** Every member this plan adds is always written; `null` only where it cannot apply.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.
- **Contracts are pushed and not pinned until the switch.** `SourceShapes.cs`, `StoredOrder.cs` and any constant tied to a pinned file change only in the switch task.
- **The hand-edit folders** of `plan-19`, `plan-23`, `plan-26` and area 14 gain no mark: this plan writes the keyword into no fixture and no hand-edit folder (R579).
- **Fictional inputs only.** New sentences are drafts until slice 6's review. No AI attribution.

## What is built

### The author's mark

`"x-patientData": false` is a keyword of kind `mark` in `keywords.json` (R164). It changes nothing about which values fit.

| Written | Accepted | Refused, with a sentence |
|---|---|---|
| on a number, an integer or a date leaf in the package's own format file, `{ "type": "number", "x-patientData": false }` | yes (R31) | |
| in a narrowing, `{ "$ref": "number", "x-patientData": false }` or `"$ref": "date"` | yes (R38) | |
| on the `items` of a list whose items are a number, an integer or a date | yes (R688) | |
| on a boolean, a string with an enum, a labelled choice (a string with a `oneOf` of constants, R902), a constant | | "already kept" |
| on a number or an integer with an `enum` | yes: by R902 it is not kept by its type, so the mark is what keeps it, `keptBecause: "author_claim"` | |
| on a plain `string`, on any text format, on a list itself, on an object | | "may hold free text" |
| inside the built-in `number.json` or `date.json`; on a leaf of a catalogue format, by a package | | "a package cannot mark a catalogue format" (R31) |
| with any value but `false` | | "only `false` exists" |

- **`FormatLeaves`' table gains one row:** a number, an integer or a date that carries the mark is `exact`, kept, `keptBecause: "author_claim"`. `plan-22`, D5, left this value for this plan. A list of marked elements follows its element (R688).
- **The mark is in `formatHash` and not in `typeHash`** (R31). The contract's `hash-definitions.md` § 7.7 names what `typeHash` drops; the mark is added there.
- **Publish lists every claim** (R675): one note, `{ "node": "<where the mark is written>", "note": "patient_data_claim", "reasons": ["<the leaf's path>"] }`, for each place. For a narrowing on a value that is one number or date, the path is the empty string.
- **A node typed `check_result` that is not a check keeps neither `passed` nor `total`** (R689). The built-in `check_result.json` is left unmarked (D3): a check's own row keeps both by name already (`plan-22`, D4; R32), so no `formatHash` moves and no node inherits a claim no author wrote.
- **A classifier's question may place a marked number or date** (P9): `plan-23`'s `Classifiers` reads `FormatLeaves`' "kept"; a test pins it.
- **A mark never makes a format a classifier.** `plan-23` counts a member toward a classifier only when it is kept by its type, "a leaf whose `keptBecause` is `closed_type`, never one kept by an author's mark", or text (its `Classifiers.IsClassifier` bullet); a marked number is kept by the author's claim and is neither. So `Classifiers.IsClassifier` counts a leaf only where `keptBecause` is `closed_type`, and a format of one boolean and one marked number is no classifier, as it was before the switch turned marks on for the two-argument form (R164: a mark changes nothing about which values fit). `AFormatWithAMarkedNumber_IsStillNoClassifier` holds it; `plan-23` states the same rule itself, so this plan changes nothing there and keeps only the test.
- **The migration writes no mark.**

### An input's entry

The V32 starter holds each input's validated value and its format at the start. It fills three members on the header's entry for the input, and nothing on an element of a list (R853):

| Member | Holds | Null rule |
|---|---|---|
| `leaves` | for an object format: one entry for each **kept** leaf, nested as the format nests, `{ "value": … }`; a leaf that is not kept has no entry (R606; `plan-22`'s `RowLeaves`), and an input has no claimed leaf. A file's value gives `{ "media_type": { "value": "image/png" } }` | `null` for a format that is not an object |
| `whole` (R673) | for a format that is one closed value, or a list of one: `{ "value": … }` | `null` for an object format, and for a value that is not kept |
| `equalsDefault` | `true` or `false`: whether the value equals the package's `entry.default`, by canonical JSON | `null` where the input has no default (R674), and **unless every leaf of the value is kept** (R109) |

- **`whole` has two forms and no third.** `{ "value": <the value> }` for a kept value, and that includes `{ "value": null }` for a kept value that is `null`. `whole: null` means "not kept". It never holds a hash.
- **An input has no claimed leaf,** so no entry holds a per-leaf hash: an input's whole hash is on the entry already (`hash`).
- **A list input.** A list of a closed type is one input: `whole: { "value": [ … ] }` (R34, R688). A list of objects or of text keeps nothing: `leaves: null`, `whole: null`. No member is written on an element; `equalsDefault` has no meaning there, and a typed list has no `elements` array. **This is R853, and it changes R179,** which gave each element of a list input its own `leaves`. The cost is stated: an input of several files does not record each file's `media_type`; one file's value still does, on the input's own entry.
- **An object input with a text member and a default has `equalsDefault: null`.** `true` there would say, for life, that its free-text member equals a public default.
- **`equalsDefault: true` does not mean the clinician left the prefill alone:** Create does not say whether a field was touched (part 08 § 3.3).
- **The origin `default` on a text input stays as R180 ruled** (R694). It says for life that the value was the package's default; the owner was told that R109 is stricter for `equalsDefault`.

### A single closed value on a node's row

A node whose whole format is a boolean, an enum, a constant, a marked number or date, or a list of one of those, has `whole: { "value": … }` on its row; `leaves` stays `null` (R607). An unmarked number, a date or a text has `whole: null`: its `outputHash` is kept as at 31 (`patient-data.md`, ruling 6).

**Which sections carry `whole`:** every node row, and every input entry of the header. Check, deliverable, delivery and extraction rows do not have the member: a check keeps `passed` and `total` by name, and the others have no value of a format. The evidence entry's `leaf` (R534), `leaves`, and `plan-22`'s type `FormatLeaf` are not renamed.

### Telemetry

| Line | Before | After | Ruling |
|---|---|---|---|
| the shared line, a reply, every spec version | `Length` and `Sha256` | `Length` only | `patient-data.md`, ruling 14 |
| the shared line, a prompt, a 32 job | `Length` and `Sha256` | `Length` only | R108, R676 |
| the shared line, a prompt, a 31 job or older | `Length` and `Sha256` | unchanged | R108 |
| 32's "agent attempt" line | four hashes and the lengths | the lengths and every other field; no hash | R683; part 08 § 8 |
| 32's seal, restore, row-conflict and start lines | a record's, a row's or a package's hash | **unchanged** | R854 |
| the node lines of engines at 30 and below, in shared code | `InputHash` and `OutputHash` | **unchanged, on R683's condition** | R683, R250 |
| 32's "row" line | three hashes | key, kind and state; no hash | R683 |
| 32's "render" line | two hashes and two lengths | the two lengths; no hash | R683 |
| 31's three lines | as above | **unchanged, in frozen code, on R683's condition** | R683 |

- The 32 activity says the job is a 32 job; a caller that says nothing keeps the hash (R676).
- 32's row recorder logs under a category of its own, `StoredRunRecorderV32`, so a rule set for one version never silences the other.
- A reply is still matched by job, node and attempt. The record keeps each prompt's hash under its own rules.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | `FormatLeaves` stays the only place that says what is kept. The input entries and `whole` are built by `RowLeaves`, which gains `Single`. | `plan-22`, D1 |
| D2 | `FormatLeaves.Of(format, formats)` keeps its two-argument form, and it is the one every earlier caller uses: plans 22, 23 and 26, the formatter and step 40 call it and are not edited. It calls the three-argument form with one V32 constant, `KeptMarks.On`, which is `false` until Task 5 sets it. So before the switch the two-argument form reads no mark, and after it every caller reads marks with no edit. Tests of the mark call the three-argument form with `marks: true`; no test sets the constant. | finding 25; the second read, finding 9 |
| D3 | `check_result.json` is not marked. A check's row keeps `passed` and `total` by its member list. | R32, R689 |
| D4 | The header's input members are computed by the V32 starter from validated values and passed to the shared writer as data, beside the origins `plan-07`'s D9 passes. The shared writer copies and computes nothing. | `plan-07`, D6 and D9 |
| D5 | The shared line's two changes are made in `PromptDiagnostics.Describe`, by a parameter that says whether to write the hash. | ruling 14; R108, R676 |
| D6 | The 32 engine's three log lines lose their hash fields in Task 4, with no parameter and no switch. The message templates keep every other field. | R683 |
| D7 | New sentences are drafts until slice 6's review. | K44 |
| D8 | **The parameter is passed, not set, piece by piece** (as `plan-32`'s D10). Each of these takes `bool marks`, and its one production call site passes `KeptMarks.On`: `FormatLeaves.Of` and `Single` (D2); the publish check of the mark's four refusals, which with `marks: false` is not run; the note `PublishNotes.PatientDataClaim`, written only with `marks: true`; the compiler's `keptBecause`, which reads `FormatLeaves` and so writes `author_claim` only with `marks: true`; the format hasher, which with `marks: true` keeps the keyword in `formatHash` and drops it from `typeHash`; the row writer, `RecordRows.Node` in `V32/Run/RecordRows.cs`, which writes the member `whole` on a node row only with `marks: true`, straight after `leaves` (R1045), and with `false` writes no such member, so no row golden moves before Task 5; and the V32 starter, which passes `InputKept` on the origin only where `KeptMarks.On`. **A boolean's `whole` depends on no mark,** so reading `FormatLeaves` with `marks: false` does not switch it off: the row writer's own parameter does. Task 2's tests pass `true` and read the `_contracts` copy. **Before the switch a package that writes the keyword is treated as the pinned `keywords.json` has it,** which does not hold the keyword yet; what publish then says is the copied code's own answer for a keyword it does not know, and is not changed here. No test sets the constant. | the third read, finding 10; the fifth read, finding 1 |

## Owner actions (not tasks)

1. `AGENTS.md` says "telemetry has their lengths and SHA-256s". It is a protected path; after this plan it is true of a 31 job and false of a 32 job. Correcting the sentence is the owner's.
2. **Before R250's step is called done, confirm that no real patient data has been processed while a job below 32 could start** (R683, R250): 31's three lines, and the node lines of 30 and below named in *Global Constraints*.
3. After the switch: delete the dev 32 records written before it, and publish the dev packages again (as `plan-30`). **Dev is drained before the switch's deploy,** as `plan-30`'s Owner action 1 says of its own: a 32 job in flight would get input entries and rows of two shapes.
4. **Before the build, and so first in time:** approve the plan once it is on `main`: `sudo factoryctl add area m40 15b`, then `sudo factoryctl add plan m40 15b <this file's path>`. The id is `15b` (R1012); `add plan` on `15` would replace the first plan's pin. Create its issue (`M40 build, area 15b: what is kept of a value, the author's mark and telemetry`, label `m40-area`).

## Review Focus

1. **A value kept for life that could hold free text** → `KeptValuesTests.OnlyAClosedValue_IsEverAValue`, over every format in the fixtures and the catalogue: a `value` appears only under a boolean, an enum, a labelled choice (R902), a constant, a marked number or date, or a list of those; and never under a number with an `enum` that carries no mark (Task 2).
2. **A mark that should have been refused** → `PatientDataMarkTests`, one case for each refused row, a text format, a plain `string` and a catalogue format's leaf among them; with `ALabelledChoice_IsKept_AndAMarkOnItIsRefusedAsAlreadyKept` and `ANumberWithAnEnum_IsNotKept_AndAMarkOnItIsAccepted_AsAnAuthorsClaim` (R902) (Task 2).
3. **A kept input value taken before validation** → `AnInputsKeptValue_IsTakenAfterValidation`: a marked date input given `"soon"` is refused at the start and no entry holds it (Task 3).
4. **`equalsDefault` on a value with free text** → `AnObjectInputWithATextMember_HasEqualsDefaultNull`; `ATextInput_HasEqualsDefaultNull` (Task 3).
5. **A hash that reaches telemetry from a 32 job** → `V32LogLinesTests.NoLineAV32ActivityOrRecorderWrites_HoldsAHashOfAValue`, over a capturing logger: a job with a kept enum whose value is a marker word, an agent attempt, a computed boolean row and a render. The test computes the hash of each value in the run (each prompt, reply, node value, render text and leaf) and asserts that none of those strings, and not the marker word, is in any captured line. A line's `RecordHash`, `ResolveHash` or row hash is allowed (R854), and `TheSealLine_KeepsItsRecordHash` pins that it stays (Task 4). `TelemetryLineTests.AReply_HasNoHash_AtAnyVersion`, `A32Prompt_HasNoHash`, `A31Prompt_StillHasItsHash`, each run **through `AgentSectionGenerator` with `Console.Error` captured**, as `AgentSectionGeneratorSendTests.cs:337-345` does, so a call that forgets to pass the flag fails; `PromptDiagnosticsTests` covers `Describe` alone (Task 3).
6. **A kept value in a log, a report or an exception** → `NoLogReportOrException_HoldsAnInputsKeptValue`, as `plan-22`'s Review Focus 4 does for a leaf (Task 3).

---

### Task 1: The contracts, pushed and not pinned

**Files:**
- `external/consultologist-package-format/v32/`: `keywords.json` (`x-patientData`, kind `mark`, the one value `false`, applying to a number, an integer or a date); `schemas/` (a leaf may carry the mark; `resolve.schema.json`'s `keptBecause` gains `author_claim`; the publish report's note `patient_data_claim`); `sentences.json` (the four refusals). `formats/check_result.json` is **not** changed (D3). Conformance: a `refusal-packages` case for each refused row, exported in Task 5.
- `external/consultologist-provenance` (`m40-build`): `provenance-record.md` § 7 (an input's `leaves`, `whole` and `equalsDefault`; a node row's `whole`); `hash-definitions.md` § 7.7 (the mark is dropped from `typeHash`) and § 7.14 (telemetry holds no hash of a reply, and none from a 32 job).

- [ ] **Step 1:** Edit, check, push; no pin moves. Suite passes unchanged. Commit.

### Task 2: The mark and what is kept, behind a parameter

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/KeptMarks.cs`
- Modify: `V32/FormatLeaves.cs`, `V32/Run/RowLeaves.cs`, `V32/Run/RecordRows.cs` (`Node` takes `bool marks`, and each call site passes `KeptMarks.On`; only with `true` does it write `whole`, D8), `V32/FormatTypes.cs` (the mark is read, and is not part of the type), the format hasher (in `formatHash`, not `typeHash`), `V32/Publish/` (the refusals and the note), `V32/ResolveCompiler.Entries.cs` (`author_claim`)
- Test: `tests/V32Types/PatientDataMarkTests.cs`, `tests/V32Run/KeptValuesTests.cs`
- Test data: a test-only copy of the pushed contracts in `tests/Fixtures/V32Kept/_contracts/`, deleted in Task 5

**Interfaces:**
- Produces (each new piece takes `bool marks`, D8): `FormatLeaves.Of(JsonNode? format, FormatSet formats, bool marks)`, and the two-argument overload, which passes `KeptMarks.On` (D2); `internal static class KeptMarks { public const bool On = false; }`, in `src/Consultologist.PackageFormat/V32/KeptMarks.cs` (the Api's starter reads it through the library's `InternalsVisibleTo` for `Consultologist.Api`), set to `true` in Task 5; `FormatLeaves.Single(JsonNode? format, FormatSet formats, bool marks) : FormatLeaf?` (the one leaf of a format that is not an object, or `null`; the two-argument `Single` is `plan-23`'s, D1 there, and this plan adds only the `marks` argument, with the two-argument form passing `KeptMarks.On`); `RowLeaves.Single(JsonNode? value, FormatLeaf? leaf) : JsonObject?` (the `whole` member, or `null`); `PublishNotes.PatientDataClaim(string where, string leafPath) : JsonObject`; `RecordRows.Node` with `bool marks` (D8).

- [ ] **Step 1:** Tests: *Review Focus* 1 and 2; `AMarkedNumber_IsKept_BecauseOfTheAuthorsClaim`, and the same for an integer and a date; `TheMark_InANarrowing_IsRead` (R38); `AListOfMarkedNumbers_IsKept_AsTheAuthorsClaim` (R688); `TheMark_MovesFormatHash_AndNotTypeHash` (R31); `AMarkedNumber_FitsWhereANumberIsExpected_AndTheReverse` (R164); `AFormatWithAMarkedNumber_IsStillNoClassifier` (a boolean and a marked number, with `marks: true`); `ACheck_KeepsPassedAndTotal`, and `ANodeTypedCheckResult_KeepsNeither` (R689); `PublishListsEveryClaim`, and `AClaimOnAWholeNumber_HasTheEmptyPath`; `AQuestion_MayPlaceAMarkedNumber` (P9); `ASingleBoolean_HasAWhole`, `…Enum…`, `…ListOfEnums…`; `AKeptNull_IsWholeWithValueNull_AndNotWholeNull`; `Whole_NeverHoldsAHash`; `ASingleUnmarkedNumber_ADate_AndAText_HaveWholeNull`; `AListOfObjects_IsNeverAValue` (R34); `ANodeRow_HasTheMemberWhole_OnlyWithMarksOn` (a single boolean node: with `marks: false` the row has no member `whole`, with `true` it has `{ "value": … }`; `plan-30`'s `ANodeRow_HasExactlyTheseMembers_InThisOrder` stays green until Task 5).
- [ ] **Step 2:** Implement. Suite. Commit.

### Task 3: The input entries and the shared telemetry line

**Files:**
- Modify: `src/Consultologist.Api/V32/V32JobStarter.cs` (computes each input's `leaves`, `whole` and `equalsDefault` from the validated value, and passes them as `InputKept` on the origin only where `KeptMarks.On`, D8: so none of them until Task 5); `Jobs/ConsultGenerationJobStarter.cs` (the record `ConsultGenerationJobOrigin`); `Jobs/ConsultGenerationState.cs` (the 32 arm copies the three members); `Agents/PromptDiagnostics.cs` (`Describe(tag, stage, text, includeText, includeHash)`), `Agents/AgentSectionGenerator.cs` (the reply's line passes `false`; the prompt's passes what its caller says), `Agents/AgentAttempt.cs` (the overload), `src/Consultologist.Api/V32/RunAgentNodeV32Activity.cs` (calls the overload)
- Documents: `docs/CONFIGURATION.md`, `docs/DOCUMENT_INPUT.md:975`, `docs/model-service-errors.md:145`
- Test: `tests/V32Engine/InputEntryTests.cs`, `tests/TelemetryLineTests.cs`, `tests/PromptDiagnosticsTests.cs`, `tests/V32Engine/KeptAcrossTheSweepTests.cs`

**Interfaces:**
- Produces: `public sealed record InputKept(JsonObject? Leaves, JsonObject? Whole, bool? EqualsDefault)`, in namespace `Consultologist.Api.Jobs`, in `Jobs/ConsultGenerationJobStarter.cs` beside `ConsultGenerationJobOrigin`; `ConsultGenerationJobOrigin.InputKept : IReadOnlyDictionary<string, InputKept>?` (one for each input; server-side only, never read from a request); the entity's state member that holds them for life, `ConsultGenerationJobState.InputKept`, of the same type, set once at `Initialize` from the origin, `null` for every job below 32 and until the switch, and appended last in the state record (it is serialised state); `IAgentAttempts.TryPromptOnceAsync(…, bool hashFreeTelemetry, …)` beside the existing member, as a default interface method that calls it; `AgentSectionGenerator` overrides it.

- [ ] **Step 1:** Tests: *Review Focus* 3, 4, 5's three shared-line tests, and 6; `ABooleanInput_KeepsItsValue`; `AnEnumInput…`; `AMarkedNumberInput…`; `AnUnmarkedNumber_ADate_AndAText_KeepNothing`; `AFileInput_KeepsItsMediaType_AndNothingElse`; `AnObjectInput_KeepsOnlyItsClosedMembers`; `AListOfEnumsInput_IsOneWhole`; `AListOfObjectsInput_KeepsNothing_AndHasNoMemberOnAnElement`; `EqualsDefault_IsTrue_False_OrNull` (a kept value equal; a kept value not equal; a text; an input with no default; an object with a text member); `EqualsDefault_ComparesCanonicalJson`; `A31Job_HasNoneOfTheThree`; `TheKeptMembers_SurviveDropInputsAndDropText`; `NothingElseOfAnInputsValue_SurvivesTheSweep`; `TheStartupLine_SaysWhatTheLinesCarry` (the sentence below, word for word).
- [ ] **Step 2:** Implement. **`PromptDiagnostics.StartupLine(false)` changes too:** today's sentence is false once a reply's line carries no hash, so with text logging off it reads "[Diagnostics] Prompt text logging OFF — a response line carries its length only; a prompt line carries its length, and its SHA-256 for a job below specVersion 32" (a draft for an operator, not a clinician; `Agents/PromptDiagnostics.cs:41-43`). The line with text logging on is unchanged. The reply's hash leaves the shared line in this task, for every version: it is ruling 14's and needs no switch. The three documents are corrected. `SharedRecordTests.A31Header_IsByteEqualToTodays` passes. Suite. Commit.

### Task 4: The 32 engine's own log lines carry no hash

**Files:**
- Modify: `src/Consultologist.Api/V32/RunAgentNodeV32Activity.cs` (the "agent attempt" line: `PromptHash`, `RunNeutralHash`, `ReplyHash` and `ValueHash` removed; the lengths, the tokens and every other field kept), `src/Consultologist.Api/V32/StoredRunRecorder.cs` (the "row" line: the three hashes removed; the category becomes `StoredRunRecorderV32`). The seal, restore, row-conflict and start lines are not touched (R854), `src/Consultologist.Api/V32/RenderNodeV32Activity.cs` (the "render" line: `Hash` and `NeutralHash` removed; the two lengths kept)
- Test: `tests/V32Engine/V32LogLinesTests.cs`

- [ ] **Step 1:** Tests: *Review Focus* 5's first and `TheSealLine_KeepsItsRecordHash`; `TheAttemptLine_KeepsItsLengthsAndTokens`; `TheRowLine_KeepsKeyKindAndState`; `TheRenderLine_KeepsItsLengths`; `TheRowRecorder_LogsUnderItsOwnCategory`; `NoFileUnderTheV31Folders_Changed` is `V31FrozenTests`, unchanged.
- [ ] **Step 2:** Implement. The builder searches `src/Consultologist.Api/V32/` and `src/Consultologist.PackageFormat/V32/` for any other log call that formats a hash **of a value**, and removes each; the record, row and package hashes of R854 stay. A hash of a value logged from shared code for a 32 job that this plan did not name is a **block**. Suite. Commit.

### Task 5: The switch

**Files:** the parameter on: `KeptMarks.On` set to `true`, the one edit, and by D8 the starter then passes `InputKept` and `whole` is written on every node row; the pins; `SourceShapes.cs` and `StoredOrder.cs` where a format file's leaf gains a member; `tests/Fixtures/V32Kept/_contracts/` deleted; an example package `tests/Fixtures/V32/kept/` (a marked number and a marked date, in a format file and in a narrowing, on an input and on a node; a list of marked numbers; a single boolean node; a list of enums; an object input with a text member and a default); goldens.

**The conformance families that move:** `refusal-packages` (four new cases); `compiled-documents` (`keptBecause: "author_claim"` in the example); `schemas`; `stored-form` (`plan-21`'s family, for a marked leaf's order). Exported with `CONFORMANCE_EXPORT_V32`, pushed and re-pinned.

**Earlier plans' tests this task turns, each named:** `plan-22`'s `FormatLeavesTests.TheTable` (one more row) and its `resolve.json` goldens for the example package only; `plan-07`'s and `plan-08`'s header goldens (three members on every input entry); `plan-30`'s `ANodeRow_HasExactlyTheseMembers_InThisOrder` (one more member, `whole`, after `leaves`); every 32 row golden; `plan-21`'s `StoredOrderTests.TheOrders_MatchTheSchemas`. `plan-13`'s `SentBytesTests` is expected **unchanged**; a change is a **block**. `EveryHandEditFolder_IsValidAtTheCurrent32` stays green with no edit.

- [ ] **Step 1:** Failing tests: `EveryFixtureInput_HasItsThreeMembers`; `NoFixture_AndNoHandEditFolder_HoldsAMark`; `TheExamplePackage_PublishesWithItsClaimsListed`; `EveryNodeRow_HasWhole`.
- [ ] **Step 2:** Switch; regenerate; export conformance; read the diff. **What moves:** every 32 header golden (the three members on each input entry); `whole` on every node row; every `recordHash`. **What must not move:** `formatHash`, `typeHash` or `resolveHash` of any fixture (no fixture holds a mark, and `check_result.json` is unchanged), and `lockHash` beyond what a pin's own move changes (`plan-30` lists as not verified whether `lock.json` holds a reference that moves at every pin; if it does, that move alone is expected); any prompt; any `inputHash` or `outputHash`; a source file of a fixture; any 31 golden. Anything else is a **block**.
- [ ] **Step 3:** Documents: `package-format-v32/index.md`, `engine-v32.md` (what a 32 job's log lines hold, and R683's condition for 31). Full suite; `.github/scripts/run-e2e.sh`. Open the pull request, listing each refusal sentence, the shared line's change (which reaches 31 jobs too), the three 32 log lines, and Owner actions 1 to 3.

---

## Not in this plan, and carried

- **`plan-32-rerun-comparison.md`:** reads `leaves` and `whole` to compare a kept value.
- **Area 16:** the `events` log; what account closure does to it.
- **Slice 6:** the sentence review, over the four refusals; R683's condition, worded "below 32", in the checklist for turning 32 on in production (part 09 § 10).
- **Milestone 41:** History's line for a kept value, a leaf's class and its "claimed" mark (R25).
- **Milestone 43:** the seed (R186).
- **Not built:** a logging filter for 31's three lines. It was read and not chosen (R683).

## Verification (end to end)

1. The suite and `.github/scripts/run-e2e.sh` are green after the switch.
2. `KeptValuesTests`, `PatientDataMarkTests`, `InputEntryTests`, `V32LogLinesTests` and `TelemetryLineTests` pass; `V31FrozenTests` and `SharedRecordTests.A31Header_IsByteEqualToTodays` pass.
3. On dev, after the owner's deploy: a fictional job's downloaded record holds a boolean input's value in `whole` and no text; a telemetry query over that job's window finds no hash of a value in a line a 32 activity wrote: the only hashes are the record's at the seal and the package's at the start (R854).

## Not verified while planning (the builder reports, and stops where noted)

- Everything on 32's shape.
- Whether the validator asserts `format: date` on the input path as it does on a reply. If it does not, Review Focus 3 fails and the start must validate before the starter keeps anything: a **block** until it does.
- Whether the format hasher can keep a keyword in `formatHash` and out of `typeHash` with the code `plan-04` and `plan-13` built for `x-layout`, which is in both.
- What the copied publish says of a keyword the pinned `keywords.json` does not hold, which is the mark's case before the switch (D8).
- Whether a V32 test copied from 31 or added by plans 13 to 30 stubs `TryPromptOnceAsync` on a substitute; each such stub must name the overload.
- What `AgentSectionGenerator`'s callers know of the job's spec version.
- Whether any other 32 log call formats a hash (Task 4's search).
- Whether the row recorder's category is the plain name passed to `CreateReplaySafeLogger`; the Durable library was not opened.
- How long telemetry is kept and who reads it; whether real patient data is processed at 31 today. Both are the owner's facts.
- `patient-data.md` beyond the passages part 08 cites.

## Revisions (2026-12-26, after the owner's rulings and the independent review)

| Finding or ruling | Handled |
|---|---|
| Finding 1; R683 | Task 4 removes every hash from 32's three log lines, with a capturing-logger test; 31's lines stay on R683's condition, stated in the constraints and as Owner action 2 |
| Finding 3; R673 | `whole` throughout; `{ "value": null }` for a kept null; never a hash; which sections carry it |
| Finding 4 | `equalsDefault` is `null` unless every leaf is kept; nothing on a list's elements; kept values only from a validated value; two tests |
| Finding 19 | The sweep's code does not change; two tests pin what survives it |
| Finding 23 | Every shared-code change is listed: `AgentAttempt.cs`'s overload and `ConsultGenerationJobOrigin` among them |
| Finding 25 | The two-argument overload; an integer; a list's `items`; `hash-definitions.md` § 7.7; the empty path; the marker-word test for an input's kept value |
| Finding 26 | The two more documents; `AGENTS.md` as an owner action |
| R674, R675, R676 | In the tables and tests |
| R688 | A list of marked numbers or dates is kept, `author_claim` |
| R689 | A node typed `check_result` keeps nothing; the built-in file is left unmarked (D3) |
| R694 | Stated under *An input's entry* |

**Ruled after the revision (2026-12-26):** the built-in `check_result` format's file is left unmarked: a check's row keeps `passed` and `total` by name, and a node of that type keeps neither (R698, meeting R32 and R689); `whole` is carried by node rows and input entries only (R699).

## Revisions (2026-12-27, after the second independent read and the owner's rulings R852 to R854)

| Finding or ruling | Handled |
|---|---|
| R853; finding 6 | An element of a list keeps nothing; R179 is changed, and the cost for an input of several files is stated |
| R854; finding 7 | A record's, a row's and a package's hash stay in a 32 log line; Task 4 and Review Focus 5 are of hashes of values, and the test computes those hashes instead of searching for `sha256:` |
| Finding 8 | R683's condition says "below 32" and names the shared node lines of 30 and below; Owner action 2 follows |
| Finding 9 | D2 no longer contradicts itself: the two-argument form passes one constant that the switch sets |
| Finding 10 | The new interface member is a default method, so the hand-written fakes compile; the telemetry tests run through the generator with `Console.Error` captured |
| Cross-plan, after the second read | `FormatLeaves.Single` in its two-argument form is `plan-23`'s; this plan adds the `marks` argument only |

## Revisions (2026-12-27, after the third independent read)

| Finding | Handled |
|---|---|
| 9 | A mark never makes a format a classifier: `IsClassifier` counts a leaf only where `keptBecause` is `closed_type`, by `plan-23`'s own words; a test in Task 2, and an unverified line on `plan-23`'s built code |
| 10 | D8: the parameter is named for each piece (the leaves, the refusals, the note, the compiler, the hasher), and what holds before the switch is said |
| 16 | A substitute does not run a default interface method (measured, NSubstitute 5.3.0): the constraint is corrected, and a V32 test that stubs the call must stub the overload |
| 22 | `lockHash` agrees with `plan-30`'s unverified line; `leaves` holds one entry for each kept leaf (R606); `InputKept` has its file, namespace and the entity's state member |

## Revisions (2026-12-28, after the fourth independent read)

| Finding | Handled |
|---|---|
| 6; R902 | A labelled choice is kept for life as an enum is, and a mark on it is refused as "already kept"; a number with an `enum` is not kept by its type, so a mark on it is accepted and makes it an author's claim: the constraint, the mark table, Review Focus 1 and two tests |
| 9 | `PromptDiagnostics.StartupLine(false)` is named as changed, with its new sentence and a fact row for today's |
| 10 | `plan-23` is cited by its `Classifiers.IsClassifier` bullet, not by line; the conditional and the *Not verified* line about how `plan-23` tells "kept by its type" are removed, since `plan-23` now states the rule; the test stays |
| 13 (the reader's guess for plans 30 and 31) | Not decided here: this plan's switch changes only what the starter passes and what a row writes, and Owner action 3 says dev is drained before the switch's deploy, as `plan-30`'s Owner action 1 |

## Revisions (2027-01-02, the fifth read)

| Finding or ruling | Handled |
|---|---|
| R1012 | Area `15b`, its branch, its issue title and its two commands (Owner action 4) |
| 1 | D8 names the two pieces it left out: the row writer, which writes `whole` only with `marks: true`, and the V32 starter, which passes `InputKept` only where `KeptMarks.On`; `KeptMarks` has its file in the format library; `V32/Run/RecordRows.cs` is in Task 2's files with a test; Tasks 3 and 5 say the same |

