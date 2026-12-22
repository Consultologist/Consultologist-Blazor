# specVersion 32: the design

This folder is the design of specVersion 32 of the workflow package format, as one set of
documents. It was written on 2026-12-21 from the planning notes in the folder above
(`docs/customizable-workflow/m40/`), which stay the record of how each decision was made.

**State: a first draft, not yet reviewed.** Nothing in it is built. It states only what the
notes rule, with the ruling cited beside each statement, and says "Not ruled" wherever the
notes are silent. Part 10 gathers every such gap. Read `CONVENTIONS.md` for the rules each
part follows.

## What 32 is

32 is specVersion 31 with the work of Milestone 40 ("inputs to delivery, typed and
verifiable"): files as inputs, a document converter, producers that say how each value was
obtained and can be checked, a wider rule language, gates worked out at publish, the release of
a blocked deliverable, a recorded copy, and one consistent set of names. There is one
specVersion 32; it is built in slices, publishable on the dev app from the first and refused in
production until the last (`triage.md`).

## The principles the rulings share

- **Explicit over default.** Every member is written; `null` is allowed only where a member can
  go unused, and never stands for an action. Nothing is filled in silently.
- **One way to do each thing.** One question for a macro; one way to name a loop's items; one
  way to place text the engine writes.
- **One word, one meaning.** `title` is the name people see, everywhere. `sentence` is what a
  person or a model is told. `.title` before `.value` is a thing's own name, and after it
  belongs to the data.
- **Members grouped by topic** into small structs: `expect`, `dependsOn`, `prompt`, `stop`,
  `body`, `entry`, `source`, `markers`, `classifier`, `retry`.
- **Keys the format defines are camelCase; values and names an author chooses are snake_case.**
- **The package says what it needs,** and the engine records what it did: what answered each
  node, in which version, and what was kept.
- **Patient text is never kept past seven days** and never sent where it is not needed; a value
  is kept for life only when it cannot hold free text, or the author has claimed so.

## The parts

| Part | Covers |
|---|---|
| [`01-files-and-members.md`](01-files-and-members.md) | The package's files, the case rule, `title`, and every member of every file kind. **The reference for every name and shape** |
| [`02-formats-and-inputs.md`](02-formats-and-inputs.md) | Formats and their keywords; inputs, files, extraction, the converter, the doors |
| [`03-rule-language.md`](03-rule-language.md) | The rule language: operations, `null`, lists, pairing, the formatter |
| [`04-nodes-and-producers.md`](04-nodes-and-producers.md) | Node kinds, producers, `using` and the catalogues, classifiers, `expect`, the `on…` structs, retries |
| [`05-loops-functions-gates.md`](05-loops-functions-gates.md) | Loops, functions, item names, the gate model |
| [`06-templates-and-macros.md`](06-templates-and-macros.md) | Prompts, parts, snippets, macros, markers, a macro's classifier |
| [`07-checks-deliverables-delivery.md`](07-checks-deliverables-delivery.md) | Checks, deliverables, delivery, release, copy, the log |
| [`08-record-and-patient-data.md`](08-record-and-patient-data.md) | The record, what is kept, hashes, the log, reruns |
| [`09-migration-and-switch.md`](09-migration-and-switch.md) | The rewriter and its steps, the proof, the order of plans, turning 32 on |
| [`10-open-and-unmeasured.md`](10-open-and-unmeasured.md) | Every decision still owed, everything left to a plan, everything not measured |

Each part ends with a table of what changed from 31 for its topic, and a section of what is
not ruled.

## The slices and the order of plans

The slices are `triage.md`'s, as changed by `migration-round.md` (A15 to A17). Part 09 has the
detail.

| Order | Plan | Slice | Parent issue |
|---|---|---|---|
| 1 | The scaffold: 32 exists as a copy of 31 and behaves exactly as it | 1 | #1605 |
| 2 | The renames and regroupings, proved by an identity check with the names mapped | a plan of its own | #1595 |
| 3 | The line-ending switch (`\r\n` as the one stored form) | 1 | #1465 |
| 4 | Files and the converter | 1 | #1605 |
| 5 | Producers, and the nodes that name what answers them | 2 | #1606 |
| 6 | The rule language and classifiers | 3 | #1607 |
| 7 | Gates | 4 | #1608 |
| 8 | Record, review and delivery, with placements first in the slice | 5 | #1609 |
| 9 | The migration's last steps and the production switch | 6 | #1610 |

Each slice adds its own steps to the 31-to-32 rewriter (A15). The scaffold plan
(`plan-01-scaffold.md`) is written and is stale in the places its first lines list. No other
plan is written.

## What is not in 32

Moved out by the triage and the rounds: confidence measures, imports and namespaces, format
features with no user in 32, the evaluator and standard-component swaps, the switch that
combines classifiers (designed, measured later), in-app editing of a deliverable (#1616,
Milestone 41), the Editor and every screen beyond the smallest (Milestone 41), retiring 31
(#1450, Milestone 41), and a packaged PDF converter (#1565). `triage.md` lists the issues and
the milestone GitHub holds each in.

## How far to trust this draft

- **Each part was written by a separate writer** from the notes, the 31 design and part 01,
  which was written first. No writer read the whole of every notes file; each part says at its
  end what it read in full and what it only searched.
- **Checked across the parts by script:** every JSON example parses or is a marked fragment;
  the main structs have the same members in every example; old names appear only in examples
  labelled "At 31".
- **Not yet done:** a reading of the whole by reviewers who did not write it. The notes were
  audited that way on 2026-12-21 (`audit.md`), and that audit found two clashes and about
  forty-five gaps.
- **Not measured:** nearly everything a model will see at 32. Part 10 lists each item.
- **Since the first draft the owner ruled 38 points** (`design-rulings.md`, R1 to R38): the 28
  places where two texts in force disagreed, the 9 on patient data, and one that the rulings
  themselves raised. Parts 01 to 09 were revised to state them, and part 10 was rewritten
  from the revised parts. Two more followed the agent's two checks: R39 (a SNOMED search by
  term is two requests) and R40 (`reduce` is in, limited to a number).
- **On 2026-12-22 the owner ruled 21 more,** R41 to R61: the 20 of part 10's 95 decisions
  that were the owner's to rule. Of the other 56, the owner accepted 45 proposed answers
  as a batch (`open-decisions-proposals.md`) and ruled 11 as R65 to R76. The parts state all
  of them. Nineteen decisions are left, each to a slice's plan.
- **R77 to R85 followed the same day:** six points left over (stated in the parts), and three
  on how things are settled later: the SNOMED server's write routes (R83), the pairing
  operation's own round (R84) and the 63 clinician sentences (R85).
- **R86 to R95 followed, also that day:** four points on timing (R86 to R89), under which the
  extraction check over days started, and the pairing round, which ruled the operations `pair`
  and `join` (R90 to R95).
- **Part 10 now holds 215 open entries:** 95 decisions for the owner (one of them a
  contradiction, none on patient data), 58 left to a slice's plan, 50 to measure or check, 7
  owed by an earlier ruling, and 5 disagreements between the parts or with part 01, one of
  them closed. Its § 6 maps each entry of the first version to the ruling that settled it.
- **The counts** are those of `audit.md`'s corrected table. The fixture packages are the
  thirteen public packages and twelve test packages; packages owned by accounts were not read.
