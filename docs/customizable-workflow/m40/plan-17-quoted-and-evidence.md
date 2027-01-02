# specVersion 32 `quoted`, the evidence list and `expect.reads` Implementation Plan (Milestone 40, area 09)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft was read by an independent reviewer, who ran a script on .NET's text handling; its sixteen findings are applied, and the owner's rulings R526 to R549 are in place of the draft's open points. The section *Revisions* at the end lists what changed. **Changed 2026-12-27** after the second independent read of plans 20 to 47: the edge tests are edited in a 32 copy, `tests/Fixtures/V32EdgeTests/`, not in place. **Changed 2027-01-02** after the fifth read (R1022, R1024): the `quote` description is R252's; what version 1's entry is; when version 2 is deployed.

## Context

Areas 07 and 08 gave 32 its catalogues, `using`, and the two node kinds that call no writing model. This plan is the third of slice 2 (#1606), in one pull request (R528). It builds the one producer an author chooses beside `generated`: `quoted`, an `agent` node whose reply quotes what it read, with each quote checked by the engine on every run (`producers.md`, rounds 2, 4, 9 and 10). It also builds `expect.reads`, the one member of `expect` that can stop a publish (`producers.md`, round 11).

| Area | Holds |
|---|---|
| 07 | the catalogues, `using`, one `markdown`, a format always named (`plan-13`, `plan-14`) |
| 08 | `retrieve` and `detect` (`plan-15`, `plan-16`) |
| **09** | **this plan** |
| 10 | the four concept nodes replaced; the catalogue refusing agents with tools |
| 11 | the rule language's operations; the formatter (step 46, P42; R481) |
| 12 | classifiers: `question`, `answer` with `null` (R527), the record of each leaf (steps 40, 42) |

The build is run by factoryctl as area 09 of build `m40`, on branch `m40-area-09`, into `m40-build`. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** an author may write `"producer": "quoted"` on an agent node whose format holds an evidence list; the engine finds every quote in what the node was shown, records where, and treats a quote it cannot find as an invalid reply; the registry's `judgement` carries the evidence member, answered by a second version of the `judgement` agent; and a node, a check or a deliverable may forbid a kind of read with `expect.reads`.

**Architecture:** only `V32` code changes, and no shared file. The matching rule is one pure class in the format library, `V32/Run/QuoteCheck.cs`. It runs in the runner's reply path **after** the reply fits its format (the copy of `V31/Run/PlanRunner.Agents.cs:182-186`), so a quote not found is an invalid reply of the same call (R51). The keyword `x-evidence` is carried by area 03's narrowing, whose registry gains an entry kind that applies to any format by member shape. The deployed `judgement` agent has a strict schema built in and is sent none by the engine (`src/Consultologist.Api/Agents/AgentSectionGenerator.cs:50-54`), so the catalogue gains `judgement` version 2 with a definition whose built-in schema holds `evidence` (R540). `expect.reads` is checked at publish with the lineage flags 31 already derives. The new pieces are written and tested before anything calls them; one switch task wires them, moves the pins and regenerates the goldens (R331, R332).

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright. No new package. The nearest-passage search is own code (R532).

**Spec:** `docs/customizable-workflow/m40/design-32/04-nodes-and-producers.md` §§ 2.1 to 2.3, 7.1, 7.2, 7.5, 8, 10.1, 10.2 and 13; `01-files-and-members.md` §§ 6.1, 6.4, 13, 14 and 17; `02-formats-and-inputs.md` §§ 1.1 and 1.6; `08-record-and-patient-data.md` §§ 5.3, 5.8 and 7.5; `09-migration-and-switch.md` § 4 (steps 37 and 41); `producers.md`, rounds 2, 4, 9, 10 and 11; `model-trials.md`; `design-rulings.md`, R2, R12, R20, R25, R34, R51, R66, R100, R119, R168, R177, R215, R236, R244, R252, R253, R261, R305, R480, R481, R486, R489, R494, R502 and R526 to R549; `open-decisions-proposals.md`, E9, E32 and E38; `package-questions.md`, P8 and P43; `names.md`, G7 and G16.

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes; `tests/V31FrozenTests.cs` holds it. No file under `external/…/v31/` changes, and `external/consultologist-agents/agents/judgement.yaml`, which 31 attests, is not touched.
- **Shared code is not changed by this plan.** A change the builder finds it needs there is a **block**.
- **32 stays a preview**, admitted only through `WorkflowPackages__PreviewSpecVersions`.
- **The match is exact.** Nothing is stripped: not Markdown marks, not typographic forms, not case (R252; `producers.md`, round 2). The nearest-passage search explains a failure and never passes one (R532). No setting, option or keyword loosens the match in this version.
- **A quote and its source are patient text.** Nothing of a quote, a source's text, a nearest passage or where it differed is in a log, telemetry, an exception's message, a publish report or anything sent to a model (R20, R100, R542). **No new place holds a quote:** a reply, quotes included, is an activity's output as at 31, so Durable history holds it for its seven days as it holds every reply; the activity writes the nearest-passage file, and only hashes and numbers cross to the orchestrator beside the reply. A hash of a quote is handled as patient data, as any hash of a short value (part 08 § 7.5).
- **The engine never rewrites a reply.** A match and its place are in the record, not in the value (`producers.md`, round 2).
- **No placeholder for a struct a later plan fills** (R168). After this plan `expect` holds `reproducible` and `reads` on a node and a check, and `reads` alone on a deliverable. `expect.reproducible` keeps the form each kind has today: a bare boolean on an agent node until slice 3's step 40 (R169); the per-leaf form on `retrieve` and `detect` (R517).
- **Storage stays 13,** changing in place while 32 is a preview (P37, R27, R362).
- **Fictional inputs only.** Tests call no live service and no model. Commits are signed by the build user's key; nothing is merged, tagged, released or deployed by the session. The session deploys no agent: `judgement` version 2 is deployed by the other agent (Owner action 2).
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.

## What is built, and what is not

| Thing | At 31, or after area 08 | After this plan | Ruling |
|---|---|---|---|
| `producer` on an agent node | `generated` only; `grounded` reserved and refused (`V31/SourceParser.Nodes.cs:18,119`) | `generated` or `quoted`; `grounded` reserved and refused; `extracted` and `attention` refused as any unknown word | `producers.md`, rounds 2 and 10; E38; R546 |
| The registry format `evidence` | none | a list of `{ source, quote }`; `source` a string; `quote` text with R252's own description | `producers.md`, round 2; E9; R252 |
| The keyword `x-evidence` | none | in `keywords.json`, restricting, values `none` and `quoted`, applying to any format by member shape (D2) | part 02 § 1.6 |
| The registry format `judgement` | `{ answer: boolean, reason }` | gains `evidence`, the list or `null`. `answer` stays a boolean here | part 04 § 7.2; R527 |
| A bare `judgement` | allowed | refused; the rewriter writes `{ "$ref": "judgement", "x-evidence": "none" }` | part 02 § 1.6; R526 |
| The `judgement` agent | one definition, a strict schema of two members built in (`external/consultologist-agents/agents/judgement.yaml`) | a second version, `agents/v32/definitions/judgement@2.yaml`, with `evidence` in its built-in schema; the entry's `current` is 2 | R540, R494, R502 |
| The catalogue's entries | `producers: ["generated"]` on all five; `judgement`'s `formats` a bare `judgement` (plan-13) | `judgement` and `custom_json` gain `quoted`; `judgement`'s `formats` lists both narrowed forms | R236, R480, R538, R540 |
| The producer and the format | no rule | publish refuses `quoted` on a format with no evidence list as narrowed, and `generated` on one with a list, at any depth | `producers.md`, rounds 2 and 4 |
| A quote's check at a run | none | every quote found in one text leaf of the source its `source` names, or the reply is invalid | `producers.md`, rounds 2 and 9; R545 |
| The row of a `quoted` node | none | `evidence: { normalisation, quotes: [ … ] }`, each entry with `leaf`; `null` on every other row | R177, R534, R535 |
| The nearest passage of a missed quote | none | in the job's seven-day text only; never sent to a model | R100, R532, R542 |
| The publish note `several_texts` | none | one entry for a quoted node with more than one source | R253, R261 |
| `expect.reads` | none | on every node, check and deliverable, over every read; `{}` from the rewriter (step 41) | `producers.md`, round 11; G16; E32; R481, R544 |
| A classifier's `question`; `answer: null`; per-leaf `expect.reproducible` on an agent node | none | **not here:** area 12 | R169, R527 |
| Whether a quote supports the answer | not checked | not checked: a person in History, or an author's own node | `producers.md`, round 2 |

### The matching rule, version 1

1. The quote and the source text are each put in Unicode form NFC, with the runtime's tables (R531, R541). A text the runtime cannot normalise (a lone surrogate throws) makes the quote **not found**; the exception's message is never logged.
2. In each, every run of white space becomes one space. White space is Unicode's White_Space property (R529), which `char.IsWhiteSpace` equals on every character of the Basic Multilingual Plane (run by the reviewer). A line ending in the stored `\r\n` form is white space.
3. Leading and trailing white space of the quote is dropped. A quote blank after that is not found (R530).
4. Case, punctuation and Markdown marks are kept: the quote is matched against the source text as stored, not as drawn (R252).
5. The quote is found when the normalised quote occurs in the normalised text of **one** text leaf, compared ordinally, code point by code point. A quote that would need two leaves or two reads is not found (R545).
6. The source is the one the quote's `source` names. Its text leaves are searched in the value's order: an object's members in the format's `propertyOrder`, a list's items by index. A quote found only in another source is not found (`producers.md`, rounds 2 and 9; R253).
7. The match recorded is the first: the first leaf in that order that holds the quote, and the smallest offset in it. `offset` and `length` count Unicode code points of that leaf **as stored**, before normalisation. Where a match starts or ends inside a combining sequence that NFC composed or reordered, `offset` is the start of the stored sequence and the span runs to the end of the last stored sequence touched; so the stored characters at `offset` for `length` normalise to a text that holds the quote. `matches` is the number of start positions at which the quote occurs, overlapping ones counted, summed over every leaf of the source.

| Source as stored | Quote | Found | Why (ruling) |
|---|---|---|---|
| `Start the new tablet at 2.5 mg daily.` | `Start the new tablet at 2.5 mg daily` | yes | exact |
| `Start the new tablet at 2.5 mg daily.` | `Start the new tablet at 25 mg daily` | no | one character differs |
| `chest pain` + `\r\n` + `since Monday` | `chest pain since Monday` | yes | a line ending is white space; runs collapse (R529) |
| `chest  pain` (two spaces); or with U+00A0, U+202F, U+2009, U+0085, U+2028 between | `chest pain` | yes | White_Space (R529) |
| `chest` + U+200B + `pain`; or with U+FEFF | `chest pain` | **no** | neither is white space (R529) |
| `**Allergies.** Sulfa (rash).` | `**Allergies.** Sulfa (rash).` | yes | marks kept on both sides |
| `**Allergies.** Sulfa (rash).` | `Allergies. Sulfa (rash).` | **no** | nothing is stripped (R252; round 2). The same for a dropped `_`, a list's `- `, a table's pipes, a link's brackets, and an escape `\*` |
| `## Plan` + `\r\n` + `Review in 4 weeks.` | `Plan Review in 4 weeks.` | yes | the quote lies after the `#` mark |
| `the patient’s plan`; `3–5 mg` | `the patient's plan`; `3-5 mg` | **no** | typographic forms are kept (round 2) |
| `No fever.` | `no fever.` | no | case is kept (round 2) |
| `ﬁndings` (U+FB01); `ex` + U+00AD + `ample` | `findings`; `example` | **no** | NFC keeps a ligature and a soft hyphen (R531) |
| `hyper-` + `\r\n` + `tension`, a word the converter left broken | `hypertension` | **no** | R305 leaves the break; nothing is joined |
| `café` written with a combining accent | `café` written as one character | yes | NFC on both (R531) |
| `She declined letrozole.` in source A | the same words, with `source` naming source B | no | checked against the source named (R253) |
| one leaf ends `…declined`, the next begins `letrozole.` | `declined letrozole.` | no | one leaf (R545) |
| any | `   ` or `` | no | R530 |

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | `evidence` is a built-in format of the package-format registry, `v32/formats/evidence.json`, beside `judgement.json`: an array of objects, each `{ "source": string, "quote": text }`, both required, no other member. **The descriptions a model reads** are the wording the trials measured (`scratch-trials/classifier.py:13-14, 16` for the list, `source` and the `null` member; `scratch-trials/follow.py:7` for `quote`): the list, "Quotes from what you were given that the answer rests on. An empty list when nothing can be quoted."; `source`, "The name of the text the quote is copied from."; `quote`, R252's own description, word for word, "A passage copied from the source exactly, character for character, with any markup characters it holds, such as asterisks: no changed spelling, no added or dropped words, no ellipsis."; a member narrowed to `null`, "Always null.". **`quote` is written `{ "$ref": "plaintext", "description": <R252's sentence> }`, so the member stays text, and for this one member a model receives the member's description alone:** `plaintext`'s line "Plain text, with no markup." is not sent (R252, R1022). 31's join puts a referenced text format's description first (part 02 § 1.11; the copy of `FormatTypes.cs`, `Site`). V32's copy of `Site` leaves the target's description out at exactly one site, the member `quote` of the registry format `evidence`, so the full form, `formatHash` and the sent copy all hold R252's sentence alone; every other site joins as before. The built-in schema of `judgement@2.yaml` is written the same way (D5). `judgement.evidence` carries no description of its own: the narrowing supplies the list's or the `null`'s. | `producers.md`, round 2; E9; R252, R1022 |
| D2 | **The keyword registry gains a second entry kind.** Area 03's `KeywordEntry` is keyed by one format name and found by `Find(format, keyword)` (`plan-04`, Task 3, Interfaces). `x-evidence` applies to any format, a package's own included. So `KeywordEntry.Format` becomes `string?`, and an entry gains `AppliesTo`: `path` (the three entries that exist: two `media_type` and `x-layout`) or `member_shape`. `Find(format, keyword)` returns the entry for that format, else the `member_shape` entry of that keyword. `keywords.schema.json` and `FormatNarrowing.Check` and `Apply` change with it, and their callers are listed in the pull request. `x-evidence` is the fourth entry: restricting, values `none` and `quoted`, written beside a `$ref` as `{ "$ref": "judgement", "x-evidence": "none" }`. It applies to every member that is `{ "anyOf": [ { "$ref": "evidence" }, { "type": "null" } ] }`, in either order, in the referenced format **and in any format it references, at any depth**, stopping at a nested reference that carries its own `x-evidence`. `none` makes the member `{ "type": "null" }`; `quoted` makes it `{ "$ref": "evidence" }`. A format with such a member and no keyword at its use is refused; the keyword on a format with no such member is refused. **Fit:** two references to one format fit only when their `x-evidence` values are equal; `none` and `quoted` are different types. | part 02 § 1.6; `producers.md`, rounds 2 and 4; plan |
| D3 | A node's format "has an evidence list" when, after narrowing, any member at any depth is `{ "$ref": "evidence" }`, a member inside a list's items included. Publish refuses `quoted` without one and `generated` with one, on an agent node only. | `producers.md`, rounds 2 and 4 |
| D4 | **The catalogue.** `judgement` gains version 2 (R540): `producers` `["generated", "quoted"]`; `formats` lists `{ "$ref": "judgement", "x-evidence": "none" }` and `{ "$ref": "judgement", "x-evidence": "quoted" }`, since the catalogue's own check refuses a bare item that needs the keyword (plan-13, D8) and plan-13's D6 matches a narrowed reference with the same narrowed reference; `definitionHash` is that of `definitions/judgement@2.yaml` (R494, R502); every other member is as version 1's; `current` becomes 2. **Version 1 stays listed as it is, its `formats` the bare `judgement` (R71).** The catalogue's keyword check runs on each name's `current` version only (R1022; `plan-13`, D8), in the agents repository's script and at startup, so a bare item on an older version is not a fault. Version 1 stays deployed for 31. It cannot give a valid reply at 32, since its built-in schema has two members and every narrowed `judgement` has three; a 32 package pinned to it is published again (R1022). `custom_json` gains `quoted` and keeps its version (R538). The catalogue file's own version moves. The check of R72 reads the entry's `producers`: a `quoted` node whose pinned entry does not list `quoted` is refused. | R71, R72, R236, R480, R538, R540, R1022 |
| D5 | **The definition `judgement@2.yaml`** is a copy of `agents/judgement.yaml` with three changes: `version: "2"`; the built-in schema gains `"evidence": { "anyOf": [ <the evidence list, with D1's descriptions, `source` a plain string, and `quote` a plain string whose description is R252's sentence alone, without `plaintext`'s line> , { "type": "null" } ] }` and lists it in `required`; the instructions gain one sentence: "Write `evidence` as null unless the prompt ends with a schema that asks for quotes." (R548). `answer` stays a boolean (R549). Nothing else changes: the header comment is kept as it is, though it still speaks of version 1 and of 31's bindings, as `plan-19` keeps the comment of `text_writer@49.yaml`; the pull request says so. The engine's own format check holds each node to its narrowing. | R252, R540, R1022; `agents/judgement.yaml` |
| D6 | **The sources of a node** are its body reads placed as stored: a read placed in the prompt's body with no renderer, holding text from an input, a node, a parameter or `item` (R244), spelled as `reads` spells it (R537), in ordinal order. A read made only in the node's `if`, a read passed through a renderer (R543), a snippet, a macro, a profile field, a run fact and a file read as `.value` (P43) are never a source. A read of an object is a source when it has a text leaf. `resolve.json` writes them as `sources` on a quoted entry, and `null` on every other (R536). A quoted node with no source is refused at publish. | R244, R536, R537, R543; P43; `producers.md`, rounds 2 and 9 |
| D7 | **What a quoting node is sent.** The node's own copy of its format narrows `source` to an `enum` of its sources, so its `sentFormatHash` is its own. That copy is written at the end of the prompt, as R486's schema is, so the `enum` reaches the model (R540). R486's rule has a second case for this: the prompt also ends with the schema when the producer is `quoted` (R547). A reply whose `source` is outside the list fails the format check, as any value outside an `enum` does. | E9; R540; `producers.md`, round 9 |
| D8 | **Where the check runs.** `AgentTurn.Finish` only unwraps a reply (`V31/Templates/AgentTurn.cs:103-124`); the format is checked later, in the runner (`V31/Run/PlanRunner.Agents.cs:182-186`), and an outcome that already has faults skips that (`:93-96`). So the quote check is called by the runner, straight after the format check passes, and never from `Finish`. A reply with any quote not found is an invalid reply: it goes to `onInvalid` and shares the node's one second try (R51). Under `fail` there is no second try. **A quote fault is its own kind:** `AgentCall` carries `FaultKind`, `marker` or `quote`; the retry's closing words "with each marker exactly as given above" (`AgentTurn.cs:133`) follow marker faults only. | `producers.md`, round 2; P8; R51 |
| D9 | **The retry's text** is fixed engine text, a draft until slice 6's review: in the form of 31's retry (a header, one `- ` line for each fault, a closing sentence): `Your last reply could not be used:`, then one line for each quote not found, `- quote <n> was not found in <source>`, then `A quote must be copied from its text exactly. Write the reply again.` Two misses give one header, two lines and one closing sentence. **`<n>` is the same number in the retry, in D10's reason and in the `index` of D12's file:** the quote's place from 1, counting every evidence list of the value in the value's order. The text holds no quote, no passage and no offset. | R20, R542; part 04 § 10.2 |
| D10 | **The row.** A `quoted` node's row has `evidence: { "normalisation": 1, "quotes": [ { source, leaf, quoteHash, found, offset, length, matches, nearestHash } ] }`, one entry for each quote in the value's order, **for the last attempt**: the reply the node accepted or failed on. `leaf` names the text leaf that matched, relative to the source: members joined by `.`, a list's item as `[n]` from 0 (`history[2].note`); it is `null` where the source is itself one text, and `null` when not found. `offset` and `length` are `null` and `matches` is 0 when not found; `nearestHash` is `null` when found or when no passage was worked out. `evidence` is `null` on every other row (R535). A failed node's `invalid.reason` is `quote <n>: not found in <source>`, for the first miss, with D9's `<n>` and no text; its failure sentence is a draft: "A quote in the reply was not found in the text it names." | R177, R534, R535; part 08 § 5.8 |
| D11 | **The nearest passage (R532, R542).** For a missed quote, over each text leaf of the source named: the substring of the normalised leaf with the smallest edit distance to the normalised quote (insert, delete and substitute each cost 1; Sellers' method). **Ties:** the smaller distance; then the earlier leaf; then the smaller start; then the shorter passage. **Bounds:** a quote over 2,000 code points, or a leaf over 200,000, gets none; the work of one reply is capped at 50,000,000 cell steps (quote length times leaf length, summed), and once passed the remaining missed quotes get none, so unlimited quotes (R533) cannot run long. With none, `nearestHash` is `null`. The passage is mapped back to stored offsets as a match is. `nearestHash` is `CanonicalJson`'s text hash of the stored passage; the method is deterministic, so it can be worked out again. | R100, R532, R533, R542; plan for the constants |
| D12 | **The file in the job's text.** The activity writes `text/evidence/<the row's key>.json` beside the row's other text (`V31/RecordBlobStore.cs`, `text/`), deleted by the seven-day sweep and by account closure: `{ "normalisation": 1, "quotes": [ { "index": <n>, "source": …, "quote": <as replied>, "nearest": { "leaf": …, "offset": …, "length": …, "text": <the stored passage>, "differences": [ { "offset": …, "length": … } ] } \| null } ] }`, one entry for each missed quote. It is written only when a quote was missed. It is read by a person; nothing sends it to a model and nothing logs it. | R100, R542; part 08 § 5.8; plan for the shape |
| D13 | **The composed form on this host (R541).** At start-up the engine checks that `e` followed by U+0301 normalises to one character. Where it does not (the runtime's invariant mode returns text unchanged and reports success, run on .NET 10), a job whose plan has a `quoted` node is refused at its start with a draft sentence, and the offline harness refuses the same. The starter and the harness are each handed the answer as `Func<bool> composes`, registered as `QuoteNormalisation.ComposesOnThisHost`; a test hands in `() => false`, and the probe project shows that the answer is `false` in invariant mode (Task 3). Nothing else changes on such a host. | R531, R541 |
| D14 | The publish note of R261 is written for a quoted node with more than one source. `reasons` lists the sources. | R253, R261, R215 |
| D15 | **`expect.reads`.** An object whose keys are among `model`, `run` and `profile`, each holding `false`. `{}` constrains nothing, which is ruled and explicit (E32). `true`, `null` and any other key are refused. Publish refuses a node, a check or a deliverable when **any** of its reads carries a flag it names: every path in `reads`, one read only in its `if` included (R544). A deliverable gains `expect`, holding `reads` alone. The refusal is E32's draft sentence. | part 04 § 8.2; E32; G7, G16; R50, R110, R544 |
| D16 | **The rewriter** gains step 37 (R526) and step 41 (R481), after area 07's steps (after step 39) and before the derived-members step (`DerivedStep`, `plan-02-renames.md`, D8), then 59a, 59b and the `\r\n` write (`plan-03-line-endings.md`, D4) (R960). Earlier this row said "before the final write", which put them after 59b. **Step 37** writes `{ "$ref": "judgement", "x-evidence": "none" }` at every place a format is written: a node's, an input's and a deliverable's `format`, a function's parameter and return formats, a renderer's `accepts`, an input's `extract.format`, a nested `$ref` inside a package's format files, and a catalogue-style `formats` list if a package holds one. It also writes `"evidence": null` into each `judgement` value a package's tests stub or expect. **Step 41** writes `"reads": {}` in `expect` on every node, check and deliverable. Each reports one line with its count. | part 09 § 4; R436's pattern; R481, R526 |
| D17 | A type string shows `"x-evidence": "none"` as `{no evidence}`. | R66 |
| D18 | New sentences and the note's sentence are drafts until slice 6's review, each listed in the pull request. | K44; plan |
| D19 | The switch is one task (Task 6): `judgement` changes shape and version, so the reader, the rewriter, the fixtures and the goldens change together. | R331, R332 |

## Owner actions (not tasks)

1. (Done: the three open points are ruled, R547 to R549.)
2. **Have the other agent deploy `judgement` version 2** in the model service from `agents/v32/definitions/judgement@2.yaml`, once area 09's pull request is merged into `m40-build`, from the commit of `consultologist-agents` that merge pins (R1022), and say which service version it became and the SHA-256 of the file deployed. **The owner then compares that SHA-256 with `agents.json`'s `definitionHash` for version 2; a difference stops the live check** (action 5). Version 1 stays deployed for 31; a 32 package pinned to it is published again (D4). Between the merge and this deployment a live 32 run of a `judgement` node on dev calls version 2 and fails. The planning agent writes the message (`message-judgement-version-2.md`). Not done by this plan or by any build session: `judgement@2` reaches the public `agent-definitions` registry at the contracts' release, published by the other agent through a script change made in `plan-46` (R1024). **The order matters** (the other agent's read, 2026-12-28): only version 1 is deployed today, and the service numbers an agent's versions itself, in sequence. So this plan's file becomes 2 only if it is deployed before `plan-23`'s, which then becomes 3. This deployment comes first. If the service gives another number, nothing is patched by hand: the catalogue's entry takes the number given in a change of its own, by a build session on the owner's word, before `plan-23` is approved.
3. Approve the plan once it is on `main`: `sudo factoryctl add area m40 09`, then `sudo factoryctl add plan m40 09 <this file's path>`.
4. Create area 09's issue (`M40 build, area 09: quoted, the evidence list and expect.reads`, label `m40-area`).
5. After the merge and the deployment: deploy dev, publish the raised fixtures again, start one job of `quoted-judgement` and one of a raised fixture with a `judgement` node, each on a fictional note, and run the live check of Task 7 with the two job ids.

## Review Focus

1. **A quote that is not in the source being recorded as found** → `QuoteCheckTests.TheTable`, one row for each row of the matching table, and `AQuoteInAnotherSource_IsNotFound` (Task 3).
2. **Patient text leaving its place** → `QuotedRunTests.NoRetry_NoLog_NoException_NoRow_HoldsAMarkerWord`: the source, the quote and the nearest passage each hold a marker word, and no retry text, captured log line, exception message or row holds it; and `TheActivitysOutput_BesideTheReply_HoldsOnlyHashesAndNumbers` (Task 6).
3. **A node claiming `quoted` with no check behind it** → `ProducerAndFormatTests.Quoted_WithNoEvidenceList_IsRefused`, `Generated_WithAnEvidenceList_IsRefused` and `AnEvidenceMember_InsideAList_Counts`, in Task 5, which owns the refusing code; Task 2 tests the shape functions they call.
4. **A raised package gaining a claim it has not shown, or failing on a live run** → `RewriterTests.Step37_WritesNone_AndTheNodeStaysGenerated`, over the nine fixture judgement nodes (Task 5); `TheThreeJudgementNodesThatPublish_ResolveToVersion2` (Task 6; six of the nine are in two packages that do not publish, so they have no `resolve.json`); and the live check (Task 7), since no offline test can show what a deployed agent returns.
5. **An offset that points at the wrong place** → `QuoteCheckTests.Offsets_CountCodePointsOfTheStoredLeaf`: a source with `\r\n`, a combining sequence and a character outside the Basic Multilingual Plane before the match, and a match that starts inside a combining sequence; the stored characters at `offset` for `length` normalise to a text that holds the quote (Task 3).

---

### Task 1: The contracts, pushed and not pinned

**Files (submodules, on their `m40-build`):**
- `external/consultologist-package-format/v32/`: `formats/evidence.json` (D1); `formats/judgement.json` (the `evidence` member, with a title); `formats/index.json`; `keywords.json` (`x-evidence`, and `appliesTo` on all four entries, D2); schemas `keywords` (D2), `node-agent` (`producer` gains `quoted`), `common` (`expect.reads`), `deliverable` (`expect`), `check`, every node kind's schema (`expect.reads`), `resolve` (the entry's `expect.reads` and `sources`, the publish report's note), `test` (a `judgement` value's `evidence`); `constants.json` (the producers' list, the note name `several_texts`, the normalisation version 1, D11's three bounds); `sentences.json` (D18); `scripts/check-v32.py`
- `external/consultologist-agents/agents/v32/`: `definitions/judgement@2.yaml` (D5); `agents.json` (D4); `scripts/check-v32.py` only where area 07 left its keyword check over every listed version: it is narrowed to each name's `current` version (D4, R1022), so that version 1's bare `judgement` passes
- `external/consultologist-provenance/provenance-record.md` (the row's `evidence` with `leaf`, R177, R534; that a quote's hash is handled as patient data)

- [ ] **Step 1:** Edit; run each repository's check script; push each `m40-build`. Do not move a pin. List the commits, each draft sentence and the definition's three changes for the pull request.
- [ ] **Step 2:** Full suite in this repository, unchanged. Nothing is committed here by this task.

### Task 2: The keyword's new kind and the evidence shape, written and not yet called

**Files:**
- Modify: `src/Consultologist.PackageFormat/V32/FormatNarrowing.cs`, `KeywordRegistry.cs` (D2; the existing three entries read as `path` and behave as before)
- Create: `src/Consultologist.PackageFormat/V32/EvidenceShape.cs`; `tests/V32Types/EvidenceShapeTests.cs`, `tests/V32Types/KeywordKindsTests.cs`

**Interfaces:**
- Produces:
  ```csharp
  public sealed record KeywordEntry(string? Format, string Keyword, KeywordKind Kind, KeywordAppliesTo AppliesTo,
      IReadOnlyList<string> Values, IReadOnlyDictionary<string, string>? Descriptions);
  public enum KeywordAppliesTo { Path, MemberShape }
  internal static class EvidenceShape
  {
      public static bool IsNullableEvidence(JsonNode? member);                      // the anyOf of D2, in either order
      public static bool HasEvidenceList(JsonNode? narrowedFormat, FormatSet formats);   // D3, at any depth
      public static bool NeedsKeyword(JsonNode? format, FormatSet formats);         // a nullable evidence member at any depth, through nested references
      public static IReadOnlyList<string> EvidencePaths(JsonNode? narrowedFormat, FormatSet formats); // each list's path in a value
  }
  ```
- Tests read the contract files from test copies, since the pin has not moved.

- [ ] **Step 1:** Tests: `ThePathEntries_BehaveAsBefore` (area 03's and area 07's narrowing tests pass unchanged); `Find_GivesTheFormatsEntry_ElseTheMemberShapeEntry`; `IsNullableEvidence_TakesEitherOrder_AndNothingElse`; `XEvidenceNone_MakesTheMemberNull_WithItsDescription` ("Always null."); `XEvidenceQuoted_MakesTheMemberTheList`; `TheKeyword_AppliesAtAnyDepth` (a member inside a nested object, inside a list's items, and inside a format reached by a nested `$ref`); `ANestedReferenceWithItsOwnKeyword_IsNotOverridden`; `AFormatThatNeedsTheKeyword_WithoutIt_IsAFault`; `TheKeyword_OnAFormatWithNoSuchMember_IsAFault`; `AValueOutsideNoneAndQuoted_IsAFault`; `NoneAndQuoted_DoNotFitEachOther_AndEachFitsItself`; `APlainEvidenceMember_NeedsNoKeyword_AndIsAList` (part 02 § 1.6); `ATypeString_ShowsNoEvidence` (D17). Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 3: The quote check, written and not yet called

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/Run/QuoteCheck.cs`, `QuoteNormalisation.cs`, `NearestPassage.cs`; `tests/V32Run/QuoteCheckTests.cs`, `QuoteNormalisationTests.cs`, `NearestPassageTests.cs`
- Modify: area 06's probe project `tests/LocaleProbe/` (one more mode: the composed-form probe)

**Interfaces:**
- Produces:
  ```csharp
  public static class QuoteCheck
  {
      public const int NormalisationVersion = 1;
      public static IReadOnlyList<QuoteResult> Check(JsonNode value, IReadOnlyList<string> evidencePaths,
          IReadOnlyDictionary<string, IReadOnlyList<QuoteSourceLeaf>> sources);
  }
  public sealed record QuoteSourceLeaf(string? Leaf, string StoredText);  // Leaf as D10 spells it; null for a source that is one text.
                                                                          // Not named SourceLeaf: the copied model already has a public record of that name
                                                                          // (V32/SourceModel.cs, a node's file), which plan-15's CallNodes.Check takes
  public sealed record QuoteResult(string Source, string QuoteHash, bool Found, string? Leaf, int? Offset, int? Length,
      int Matches, NearestPassage? Nearest);
  public sealed record NearestPassage(string? Leaf, int Offset, int Length, IReadOnlyList<(int Offset, int Length)> Differences, string Hash);
  public static class QuoteNormalisation
  {
      public static bool ComposesOnThisHost();                             // D13's probe
      public static bool TryNormalise(string stored, out NormalisedText text);   // false for a text the runtime cannot normalise
  }
  ```
  `QuoteHash` is `CanonicalJson`'s text hash of the quote as the reply wrote it, before normalisation. `Nearest.Hash` is the hash of the stored passage. A quote whose `source` is no key of `sources` is not found, with no nearest passage; nothing throws.

- [ ] **Step 1:** Tests: the two of *Review Focus* 1 and 5; `Normalise_IsIdempotent`; `AStoredSpan_NormalisesToATextHoldingTheQuote` (across a collapsed run, a composition and a reordered pair of marks); `ALoneSurrogate_MakesTheQuoteNotFound_AndNothingThrows`; `AQuoteFoundTwice_KeepsTheFirst_AndCountsTwo`; `OverlappingMatches_AreCounted` (`aaa` holds `aa` twice); `Matches_SumOverTheLeaves`; `AQuoteAcrossTwoLeaves_IsNotFound` (R545); `AQuoteWhoseSourceHasNoEntry_IsNotFound_AndNothingThrows`; `TheFirstLeaf_IsTheFormatsOrder_NotTheReplysOrder`; `ALeafInsideAList_IsSpelledWithItsIndex` (D10); `AnEmptyEvidenceList_GivesNoResult`; `EveryEvidenceList_AtEveryDepth_IsChecked`; `ANotFoundQuote_HasANearestPassage_AndItsDifferences` ("25 mg" against "2.5 mg": the passage is the stored span `2.5 mg` within its nearest window, at edit distance 1, with one difference of one character; the test pins the span's offset and length, not a sentence); `NearestPassage_Ties_AreBrokenInD11sOrder`; `AQuoteOver2000_OrALeafOver200000_GetsNone`; `TheWorkOfOneReply_IsCapped` (a reply of many missed quotes stops at 50,000,000 cell steps and the rest get none); `NearestHash_IsTheSame_OnASecondRun`; `ComposesOnThisHost_IsTrueUnderIcu`; and, through the probe project in a process with `DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1`, `ComposesOnThisHost_IsFalse_InInvariantMode` (R541). Run: fail.
- [ ] **Step 2:** Implement. The search is ordinal on the normalised strings.
- [ ] **Step 3:** Full suite. Commit and push.

### Task 4: Sources, the sent schema, the fault kind and the row, written and not yet wired

**Files:**
- Modify: `src/Consultologist.PackageFormat/V32/Templates/AgentTurn.cs` (`AgentCall.FaultKind`; D9's retry text beside the existing two at the copy of `AgentTurn.cs:128-141`, with the marker tail kept for marker faults only; not yet reached by a run); `V32/SentFormat.cs` (an overload that narrows `source` to an `enum`, D7); `V32/FormatTypes.cs` (`Site` leaves `plaintext`'s description out for `evidence`'s `quote`, D1); `V32/Run/RecordRows.cs` (`EvidenceOf`, not called)
- Create: `src/Consultologist.PackageFormat/V32/Run/NodeSources.cs`, `V32/Run/QuotedReply.cs`, `V32/Run/EvidenceText.cs` (D12's file); `tests/V32Run/QuotedReplyTests.cs`, `NodeSourcesTests.cs`, `SourceEnumTests.cs`, `EvidenceTextTests.cs`

**Interfaces:**
- Produces: `NodeSources.Of(DerivedEntry derived) : IReadOnlyList<string>` (D6), for the compiler, which has no `PlanEntry` yet: the reads of the body (`derived.Body.Reads`) less those in its `Renders` and its `Substituted`, then D6's other exclusions, in ordinal order. At the run the list is the entry's `sources` in `resolve.json`, read into `PlanEntry.Sources` (Task 6), and is not worked out again; `NodeSources.Leaves(string source, JsonNode? readValue, JsonNode? format, FormatSet formats) : IReadOnlyList<QuoteSourceLeaf>`; `QuotedReply.Check(PlanEntry entry, JsonNode validReply, IReadOnlyDictionary<string, IReadOnlyList<QuoteSourceLeaf>> sources) : QuotedOutcome`, with `Faults` (D9's lines, `FaultKind.Quote`), `Evidence` (D10's object) and `Text` (D12's object, or `null`); `RecordRows.EvidenceOf(JsonObject? evidence) : JsonObject?`; `EvidenceText.Path(string rowKey) : string`.

- [ ] **Step 1:** Tests: `Sources_AreTheBodyReadsPlacedAsStored_InOrdinalOrder` (an input's `.content`, a node's `.value` object with one text leaf, `item`, a parameter); `AReadOnlyInTheIf_IsNotASource`; `AReadThroughARenderer_IsNotASource` (R543); `ASnippet_AMacro_AProfileField_ARunFact_AndAFilesValue_AreNotSources` (R244, P43); `TheSentSchema_NarrowsSourceToAnEnum`; `ASourceOutsideTheEnum_FailsTheFormatCheck`; `AllQuotesFound_GivesEvidence_AndNoFault`; `AQuoteNotFound_GivesOneFaultLineForEachMiss_OfKindQuote`; `TheFaultLine_NamesTheNumberAndTheSource_AndNoText` (D9); `TwoMissedQuotes_GiveOneHeader_TwoLines_AndOneClosingSentence`; `TheNumber_IsTheSame_InTheRetry_TheReason_AndTheFilesIndex`, on a value with two evidence lists; `TheQuoteDescription_IsR252s_WordForWord`; `TheQuoteDescription_IsSentWithoutPlaintextsLine`, which also shows that `reason`, another `plaintext` member, keeps the line; `ARetryAfterAQuoteFault_DoesNotSpeakOfMarkers`; `ARetryAfterAMarkerFault_StillDoes`; `TheEvidenceObject_HasR177sNames_WithLeaf_AndNearestHash`; `TheTextObject_HoldsOnlyMissedQuotes_AndIsNullWhenNoneMissed` (D12). Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 5: Publish's rules and the rewriter's two steps, not yet wired

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/ExpectReads.cs`, `V32/QuotedChecks.cs`; `src/Consultologist.PackageFormat/Migration32/EvidenceSteps.cs` (steps 37 and 41); `tests/V32Source/ExpectReadsTests.cs`, `QuotedChecksTests.cs`, `tests/V32Types/ProducerAndFormatTests.cs`, `tests/V32Renames/RewriterTests.Evidence.cs`

**Interfaces:**
- Produces: `ExpectReads.Check(string subject, JsonObject? expect, IReadOnlyList<string> reads, Func<string, LineageFlags> flagsOf) : IEnumerable<SourceRefusal>`, where `reads` is every path the subject reads, its `if` included (R544); `QuotedChecks.Check(PlanEntry entry, AgentEntry pinned, FormatSet formats, IReadOnlyList<string> sources) : QuotedFindings`, holding D3's and D4's refusals, the refusal of a quoted node with no source (D6), and the note of D14. Both checks are called by publish after `RunPlan.Build`, which is where a `PlanEntry` first exists (Task 6).

- [ ] **Step 1:** Tests: `Reads_HoldsOnlyFalse_UnderTheThreeKeys` (`true`, `null` and a fourth key refused); `ModelFalse_RefusesAReadOfAnAgentNode`, `…OfAnOcrInput`, `…OfATranscript`, `…OfAMarkdownExtraction` (R50, R110); `RunFalse_And_ProfileFalse_RefuseTheirReads`; `AReadOnlyInTheIf_Counts` (R544); `EmptyReads_RefusesNothing` (E32); `ADeliverablesExpect_HoldsReadsAlone` (G16); `TheRefusal_IsE32sSentence`; the three of *Review Focus* 3; `AQuotedNode_WithNoSource_IsRefused`; `AQuotedNode_OnAnEntryThatListsGeneratedOnly_IsRefused` (D4); `AQuotedNode_PinnedToJudgementVersion1_IsRefused`; `AQuotedNode_WithTwoSources_GetsTheNote_WithBoth` (R261); `AQuotedNode_WithOneSource_GetsNoNote`; *Review Focus* 4's first; `Step37_OnTheFixtures_Rewrites9` (on the raw 31 fixtures; `"judgement"` occurs nine times in all, counted twice on 2026-12-26); `Step37_WritesEvidenceNull_InAPackagesTestValues`; `Step37_ReachesEveryPlaceAFormatIsWritten`, one row for each place of D16 on an inline package; `Step41_WritesEmptyReads_OnEveryNodeCheckAndDeliverable` (on the raw 31 fixtures: 221 nodes, 4 checks, 64 deliverables); `EachStep_ReportsOneLine_WithItsCount`. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 6: The switch

One task, by D19.

**Files:**
- Modify, reader and publish: `V32/Templates/SourceTemplates.cs` (`AsksNothing` reads the format's name from a string or from an object's `$ref`); `V32/SourceParser.Nodes.cs` and `SourceParser.Flow.cs` (`quoted` accepted on an agent node; the reserved list is `grounded` alone, R546), `SourceMembers.cs`, `SourceShapes.cs` (`expect.reads` required on every node, check and deliverable), `SourceDeliverables.cs`, `SourceChecks.cs`, `SourceTypes.Nodes.cs` (D2's keyword required), `ResolveCompiler.Entries.cs` (`expect.reads` on each entry; `sources` from `NodeSources.Of(derived)`, R536; a quoting entry's `sentFormatHash` from D7's copy), `ResolveCompiler.Requires.cs` (`judgement` at version 2), `Publish/PackagePublish.cs` (after `RunPlan.Build` it calls `QuotedChecks.Check` and `ExpectReads.Check` for each entry, so D3's, D4's and D15's refusals and D14's note come from there), `Run/RunPlan.cs` (`PlanEntry.Sources`, read from the entry's `sources`), `ResolveSentences.cs`, `FormatSentences.cs`, `Catalogue/AgentCatalogue.cs` (R547's second case: `EndsWithSchema(AgentEntry entry, FormatReference nodeFormat, string producer)`, true also when `producer` is `quoted`; and the keyword check held to `current` versions where area 07 left it wider, D4)
- Modify, run: `V32/Run/PlanRunner.Agents.cs` (after the format check at the copy of `:186`, a `quoted` entry's reply goes to `QuotedReply.Check`; a miss follows `onInvalid` as any invalid reply; the read values the composer already holds are handed over), `V32/Templates/AgentTurn.cs` (`Prepare` builds a quoting node's sent format with D7's `enum` and ends its prompt with it), `Run/RecordRows.cs` (`evidence` on every row, R535), `Harness/OfflineHost.cs`, `OfflineStubs.cs` (a stub for a quoted node writes quotes copied from its first source, R196's rule; the harness refuses as D13 says, by the `Func<bool> composes` it is handed), `src/Consultologist.Api/V32/RunAgentNodeV32Activity.cs` (writes D12's file; its output beside the reply holds hashes and numbers only), `V32JobStarter.cs` (D13's refusal, by the `Func<bool> composes` it is handed)
- Modify: `WorkflowPackageMigration31To32.cs` (steps 37 and 41 in D16's order, held by the test `TheStepList_Runs37And41_After39_AndBeforeTheDerivedStep` in `tests/V32Renames/RewriterTests.Evidence.cs`), `tests/V32Scaffold/Raised.cs`; the three pins; `tests/V32ContractsTests.cs`; `tests/V32Catalogue/sent-before.json` (regenerated, see Step 3); **a new folder `tests/Fixtures/V32EdgeTests/`, a copy of the nine files of `tests/Fixtures/ByteEquivalence/edge-tests/`,** in which `edge-missing-marker.json` (lines 17 to 20) and `edge-unruled-whitespace.json`, which pin `{ answer, reason }`, gain `"evidence": null`. The originals are **not edited**: 31's frozen test reads them (`tests/V31Migration/EdgeCasePackagesTests.cs:45`). Every V32 test that reads an edge test reads the copy; the builder lists each and points it there, with a test `The31EdgeTests_AreAsCopied` that pins a hash of the nine originals. Later plans edit the copy (`plan-24`, `plan-26`, `plan-28`); every `tests/V32*` folder that writes a node, a check or a deliverable inline (`expect.reads`), their goldens and the 22 snapshots
- Create: `tests/V32Run/QuotedRunTests.cs`; an example package `tests/Fixtures/V32/quoted-judgement/` (a `quoted` `judgement` on one text; a `quoted` package format on two texts; a check that reads `.evidence`)

- [ ] **Step 1:** Write the failing tests.
  - Run: *Review Focus* 2; `AQuotedNode_WithEveryQuoteFound_Completes_AndItsRowHoldsEvidence`; `AMissedQuote_UnderRetry_AsksOnce_AndTheSecondReplyIsChecked`; `ARetriedRow_HoldsTheLastAttemptsEvidence`; `AMissedQuote_UnderFail_FailsTheNode_WithD10sReason`; `AMissedQuote_ThenAnEmptyReply_FailsTheNode` (R51); `AReplyThatFailsItsFormat_IsNotQuoteChecked` (D8); `ANoAnswer_WithNoQuotes_Completes` (P8); `TheNearestPassage_IsInTheJobsText_AndTheRowHoldsItsHash` (R100, R542); `TheJobsTextFile_IsDeletedByTheSweep_AndByAccountClosure`; `AGeneratedJudgement_WritesEvidenceNull`; `AGeneratedJudgement_ThatRepliesWithAList_IsInvalid`; `AQuotingNodesPrompt_EndsWithItsNarrowedSchema_AndTheEnum`; `AJobWithAQuotedNode_IsRefused_WhereTheHostDoesNotCompose` (D13: the starter is handed `() => false`); `TheOfflineHarness_RefusesAQuotedPlan_WhereTheHostDoesNotCompose`; `AReplyNamingASourceOutsideTheList_IsInvalid_AndNothingThrows` (the run's format check uses the narrowed copy, D7); `ALaterNode_ReadingEvidence_KnowsAtPublish_WhichItGets`.
  - Publish: `ABareJudgement_IsRefused`; `Grounded_IsStillRefused_AsReserved`; `Extracted_And_Attention_AreRefused_AsUnknownWords` (E38, R546); `ExpectReads_IsRequired_OnANode_ACheck_AndADeliverable`; `TheEntry_MirrorsExpectReads_AndAQuotedEntry_ListsItsSources`; `JudgementVersion1_StaysListed_AndTheCataloguesCheckPasses` (the bundled catalogue loads with version 1's `formats` a bare `judgement`, D4, R1022); `ABareJudgement_OnTheCurrentVersion_IsRefusedByTheCataloguesCheck`; *Review Focus* 4's second.
  - Fixtures: `TheNineJudgementNodes_StayGenerated_AndGetNoTrailingSchema`; `NoFixturesPromptBytes_Change` (against area 07's recorded file: every `inputHash` equal).
- [ ] **Step 2:** Move the pins. Change the reader and publish; build. Change the run and the Api; build. Wire the two steps.
- [ ] **Step 3:** Convert the inline test packages. Regenerate the snapshots, then the goldens with `GOLDEN_UPDATE_V32=1`, and read the diff: `expect.reads` on every header and entry; `evidence: null` on rows (R535); on the nine judgement nodes `format`, `typeHash`, `formatHash`, `sentFormatHash` and the agent's version (2); `requires.agents`; the three package hashes. Regenerate `sent-before.json`: **its difference must be exactly the three `sentFormatHash` values of the three judgement nodes in packages that publish** (the file holds only the 22 fixtures that publish, `plan-13` D13; the other six of the nine are in `example-macros` and `example-macros-warnings`, which stay refused), with every `inputHash` and every render, output and deliverable hash equal. A change of another kind is a **block**.
- [ ] **Step 4:** Full suite. Commit and push.

### Task 7: The Web, the documents, the live check and the pull request

**Files:**
- Create: `scripts/live-check-quoted-v32.cs` (run by the owner on dev, never in CI. It takes `--host` and two job ids, of a job of `quoted-judgement` and of a raised fixture with a `judgement` node, each started by the owner on a fictional note; it reads each job's record with the caller's own token in `$TOKEN`, as `scripts/verify-job-hashes.cs` does with `--host`, and starts nothing. It prints for each judgement row the agent's version, whether `evidence` came back, and each quote's `found`; it prints no text)
- Modify: `tests/Consultologist.Web.E2E.Tests/Fixtures32.cs`, `History32E2ETests.cs`; `tests/Consultologist.Web.Tests/`; `docs/customizable-workflow/engine-v32.md`, `package-format-v32/index.md`; `external/consultologist-package-format/package-format-v32.md`

- [ ] **Step 1:** Browser test `ARowWithEvidence_OpensInHistory` and a render test: a record whose row has `evidence` opens, and its producer reads `quoted` wherever a producer is shown today. Expected: pass with no change to the Web (R25: History shows a quote's place from Milestone 41; until then it is in the downloaded record). A failure that needs a Web change is a **block**.
- [ ] **Step 2:** Write the documents: what `quoted` promises and does not; the matching rule with its table, and that Markdown marks, typographic forms and case are never loosened; what a model is sent; that a host without the composed form refuses a quoting job; that History does not yet show a quote's place.
- [ ] **Step 3:** Export conformance and re-pin. Full build and suite; `.github/scripts/run-e2e.sh`; each check script. Open the pull request with the runbook's body. Under *Decisions made during build*: every draft sentence, D11's constants, the callers of the keyword registry that changed, and each test package converted by hand. Under *Owner actions*: the deployment of `judgement` version 2, the comparison of the two hashes and the live check.

---

## What a model is sent

- **The engine sends a bound agent no schema.** The service refuses one on such a call (`Agents/AgentSectionGenerator.cs:50-54`); the agent's own definition holds its schema. A schema reaches a model from the engine only as text at the end of a prompt (R486).
- **The nine fixture `judgement` nodes** (five packages, all `generated`, all `onInvalid: fail`): their prompt bytes do not change, and every `inputHash` is equal. What changes is the agent that answers: `judgement` version 2, whose built-in schema has a third member. Their `sentFormatHash`, `typeHash` and `formatHash` move, and their rows name version 2; these are recorded, in `sent-before.json` and the goldens, only for the three in packages that publish.
- **A `judgement` node that asks nothing stays refused, with 31's sentence.** The copied check reads the header's `format` as a string and compares it with `judgement` (`V31/Templates/SourceTemplates.cs:273-276`, `AsksNothing`); step 37 writes an object there (D16), so unchanged it would stop firing at this plan's switch and a `judgement` node with an empty prompt would lose A11-013. `plan-01`'s `APackageRefusedAt31_IsRefusedAt32_WithTheSameSentences` forbids that. So Task 6 changes V32's copy to read the format's name from the reference, a string or an object with `$ref`, and adds `AJudgementThatAsksNothing_IsStillRefused_AfterStep37`, over the six nodes of the two macro packages. `plan-23` then replaces A11-013 with its empty-question sentence.
- **A quoting node** is sent, at the end of its prompt, its own narrowed schema with `source` as an `enum` of its sources. No fixture has one; the example package does.
- **Measured** (`model-trials.md`, the stand-in model called directly with a schema, eight fictional notes): quoting against none gave the same answer in 64 of 64; with R252's description 29 of 29 quotes were found; a member whose only type is `null`, and an `enum` of dotted strings, were accepted under strict mode (`scratch-trials/classifier.py:14-16,23`; R252's words are `scratch-trials/follow.py:7`).
- **Not measured:** the deployed agent path, which the trials did not use; version 2's instructions; any open-weight model. The live check of Task 7 is the first time.

## Not in this plan

- **Area 10:** the four concept nodes, and the catalogue refusing an agent with a tool (R249).
- **Area 11:** the formatter and step 46 (R481); the rule language's operations.
- **Area 12:** a classifier's `question`; `answer` as `boolean | null` (R527) and the rewrites of R65; the per-leaf form of `expect.reproducible` on an agent node and the row's `leaves` (step 40, R169); step 42.
- **Area 14:** `prompt.format` (R482) and placements.
- **Area 15:** the row's other names; what of a leaf is kept (R34, R119).
- **Milestone 41:** History showing a quote's place (#1414); the Editor.
- **Later:** `grounded`, a check that a quote supports its answer (`producers.md`, round 10).

## Verification (end to end)

1. The build, the suite and the browser suite are green on the pushed head; `V31FrozenTests` passes with its hash unchanged.
2. `QuoteCheckTests`, `QuotedRunTests`, `ExpectReadsTests`, `ProducerAndFormatTests` and `SentBytesTests` pass.
3. `scripts/migrate-workflow-package.cs --to 32` on a 31 fixture with a `judgement` node, then `check-workflow-package-v32.cs`, exits 0; the node's format is `{ "$ref": "judgement", "x-evidence": "none" }` and every header has `"reads": {}`.
4. The owner's, on dev, after `judgement` version 2 is deployed and its reported SHA-256 equals the catalogue's `definitionHash`: the live check prints `evidence` returned on every judgement row, `null` on the `none` nodes and every quote `found` on `quoted-judgement`.

## Not verified while planning (the builder reports, and stops where noted)

**Ruled since (R547 to R549), each as the plan built it:** a prompt also ends with its schema when the node's producer is `quoted` (R547, which amends R486); one sentence in the agent's instructions keeps an ordinary judgement's `evidence` at `null` (R548), measured on the stand-in: `null` in 96 of 96 with the sentence and in none of 96 without it, and a quoting judgement gave a list in 96 of 96 with 88 of 92 quotes found (`design-rulings.md`, "Measured for R548"), which was with the older `quote` words (`scratch-trials/evidence_null.py:12`), not R252's; the answer stays a boolean in version 2 (R549).

## Revisions (2026-12-26, after the independent review)

| What | Change |
|---|---|
| The open points N1 to N14 | ruled: R526 to R539, with R532, R538 and R539 corrected or amended by R540 and R542 |
| The `judgement` agent | a second version of its definition and of its entry; the plan no longer says the agent is unchanged (finding 1; R540) |
| The entry's `formats` | both narrowed forms (finding 2) |
| The composed form | a start-up probe and a refusal where it fails; a lone surrogate (finding 3; R541) |
| The nearest passage | never sent to a model; its algorithm, ties, bounds, file and hash stated (findings 4 and 11; R542) |
| Where the check runs | in the runner after the format check; a quote fault told apart from a marker fault (finding 5) |
| Stored test values | `"evidence": null` written by step 37 and in two named files (finding 6) |
| Area 07's recorded file | regenerated, with exactly nine differences (finding 7) |
| The keyword registry | a second entry kind; fit; nested references; the `null` member's description (finding 8) |
| Sources | body reads placed as stored, in ordinal order; a rendered read left out (finding 9; R543) |
| `expect.reads` | every read, the `if` included; `Check`'s parameters (finding 10; R544) |
| Durable history | the constraint reworded to "no new place" (finding 12) |
| Descriptions a model reads | the trials' wording (finding 13) |
| Small gaps | `leaf`'s spelling, leaf order, `matches`, one leaf, the last attempt, the reason and sentence, the offset inside a combining sequence, the tests' tasks (finding 14; R534, R545) |
| `extracted` | refused, not reserved (finding 15; R546) |
| The matching table | six rows added, each with its ruling (finding 16) |
| The second read of plans 24, 26 and 28 (2026-12-27) | Task 6 copies `edge-tests/` to `tests/Fixtures/V32EdgeTests/` and edits the copy; 31's frozen `EdgeCasePackagesTests` reads the originals, which stay as they are |

## Revisions (2026-12-27, cross-plan pass after the third read)

| Source | Change |
|---|---|
| Area 12's third read, findings 7 and 14 | Three `judgement` nodes publish, not nine: the resolve test and `sent-before.json`'s expected difference are three. V32's copy of `AsksNothing` reads the format's name from the narrowed reference, so A11-013 holds through this plan's switch, as `plan-01`'s refusal test requires; one test |

## Revisions (2026-12-28, after the fourth independent read, across the plans)

| Source | Change |
|---|---|
| The across-plans read, finding 1; R960 | D16: steps 37 and 41 run after step 39 and before the derived-members step, not after 59b; a test of the step list holds it |
| The across-plans read, finding 7 | The record `SourceLeaf` is renamed `QuoteSourceLeaf`: the copied model has a public `SourceLeaf` (`V31/SourceModel.cs:112`), and two public types of one name in the format library would not compile in one namespace and would be ambiguous across two. No other plan names this record |

## Revisions (2026-12-28, after the other agent's replies)

| Source | Change |
|---|---|
| The reply to `message-judgement-version-3.md`, point 1 | Only version 1 of `judgement` is deployed and the service numbers versions in sequence: Owner action 2 says this plan's version is deployed before `plan-23`'s |

## Revisions (2027-01-02, the fifth read)

| Source | Change |
|---|---|
| The fifth read, finding 17-1; R252, R1022 | D1 and D5: the `quote` description is R252's, word for word, and `plaintext`'s line is not sent for it; V32's `Site` makes the one exception; two tests in Task 4 |
| Finding 17-2; R1022 | D4: version 1 stays listed with a bare `judgement`, the catalogue's keyword check running on `current` versions only; a 32 package pinned to it is published again; two tests in Task 6 |
| Finding 17-3; R1022, R1024 | Owner action 2: version 2 is deployed once area 09's pull request is merged into `m40-build`; the owner compares the two hashes; another number is a change of its own; the public registry is the other agent's at the release |
| Finding 17-4 | `NodeSources.Of(DerivedEntry)` for the compiler and `PlanEntry.Sources` at the run; `PackagePublish` named as the caller of the two checks; D6's gloss removed |
| Finding 17-5 | D9, D10: the retry's form for several misses, the reason, and one `<n>` in three places |
| Findings 17-6, 17-7 | A `source` with no entry; the harness's refusal and `Func<bool> composes`; `EndsWithSchema`'s third parameter; version 2's other members; the definition's header comment; the live check's inputs |
