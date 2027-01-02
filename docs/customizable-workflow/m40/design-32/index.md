# specVersion 32: the design

This folder is the design of specVersion 32 of the workflow package format, as one set of
documents. It was written on 2026-12-21 from the planning notes in the folder above
(`docs/customizable-workflow/m40/`), which stay the record of how each decision was made.

**State: a first draft, revised for the owner's rulings R1 to R1106, and read once by
independent reviewers (2026-12-22, `../design-review.md`).** Nothing in it is built. It states
only what the notes rule, with the ruling cited beside each statement, and says "Not ruled"
wherever the notes are silent. Part 10 gathers every such gap. Read `CONVENTIONS.md` for the
rules each part follows.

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
| [`03-rule-language.md`](03-rule-language.md) | The rule language: operations, `null`, lists, why pairing stays refused, the formatter |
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
(`plan-01-scaffold.md`) was revised on 2026-12-25. The renames plan (`plan-02-renames.md`) is
written, checked by an independent reader, and not approved, and so are the line-ending plan
(`plan-03-line-endings.md`) and the file-inputs plan for area 03 (`plan-04-file-inputs.md`), and the
two plans of area 04, the converter (`plan-05-converter-word.md`, `plan-06-converter-service.md`),
and the two plans of area 05 (`plan-07-extraction-rows.md`, `plan-08-entry-and-doors.md`),
and the locale plan for area 06 (`plan-09-locale.md`), and the three that close slice 1:
`plan-10-transcripts.md`, `plan-11-spreadsheets.md` and `plan-12-images.md` (R361, R372, R445).
Every plan of slice 1 is then written. Slice 2 is opened by the two plans of area 07
(`plan-13-catalogues-and-using.md`, `plan-14-formats-always-named.md`) and continued by the
two plans of area 08 (`plan-15-retrieve.md`, `plan-16-detect.md`) and the plan of area 09
(`plan-17-quoted-and-evidence.md`) and the two plans of area 10
(`plan-18-concept-fields.md`, `plan-19-concept-nodes-replaced.md`) and the two plans of area 11,
which is built before area 10 (`plan-20-list-operations.md`, `plan-21-formatter.md`). Slice 3 is
opened by the two plans of area 12 (`plan-22-leaves.md`, `plan-23-classifiers-and-null.md`). Slice 4
is the three plans of area 13 (`plan-24-flow-node-if.md`, `plan-25-derived-gates.md`,
`plan-26-generated-classifier.md`). Slice 5 is opened by the three plans of area 14
(`plan-27-placement-forms.md`, `plan-28-numbered-placements.md`, `plan-29-marker-sentences.md`)
and continued by the three plans of area 15 (`plan-30-record-names.md`,
`plan-31-kept-values.md`, `plan-32-rerun-comparison.md`) and the three of area 16
(`plan-33-events-log-and-copy.md`, `plan-34-release.md`, `plan-35-release-and-log-screens.md`),
and closed by the three of area 17 (`plan-36-publish-rules-and-empty.md`,
`plan-37-delivery-row-and-messages.md`, `plan-38-grid-tables.md`). Every plan of slices 1 to 5
is then written. Slice 6 is opened by the three plans of area 18
(`plan-39-last-steps-and-proof.md`, `plan-40-republish-door.md`, `plan-41-sentence-list.md`)
and continued by the two of area 19 (`plan-42-picker-check-and-notes.md`,
`plan-43-web-corpus-and-proof.md`) and closed by the four of area 20
(`plan-44-public-pins-and-packages.md`, `plan-45-wordings-and-profile-preview.md`,
`plan-46-lists-contracts-and-release.md`, which holds the owner's runbook for the switch,
and `plan-47-refusal-below-32.md`). Every plan of the milestone is then written; none is approved. Slice 1 is four areas: 03 file inputs, 04 the converter, 05 the doors
and extraction rows, 06 the locale (`../milestone-size.md`).

## What is not in 32

Moved out by the triage and the rounds: confidence measures, imports and namespaces, format
features with no user in 32, the evaluator and standard-component swaps, the switch that
combines classifiers (designed, measured later), in-app editing of a deliverable (#1616,
Milestone 41), the Editor and every screen beyond the smallest (Milestone 41), retiring 31
(#1450, Milestone 41), a packaged PDF converter (#1565), and the pairing of two lists (#1485,
which is in Milestone 44 on GitHub (read 2026-12-25); `design-rulings.md`, R116).
`triage.md` lists the issues and the milestone GitHub holds each in.

## How far to trust this draft

- **Each part was written by a separate writer** from the notes, the 31 design and part 01,
  which was written first. No writer read the whole of every notes file; each part says at its
  end what it read in full and what it only searched.
- **Checked across the parts by script:** every JSON example parses or is a marked fragment;
  the main structs have the same members in every example; old names appear only in examples
  labelled "At 31".
- **An independent review was made on 2026-12-22** (`../design-review.md`, with the five
  reports in `../design-review/`). Five reviewers who wrote none of the design reported 81
  findings, 70 of them distinct. 36 were corrections that the sources decide, and they are
  made. 28 needed the owner's ruling, and all are ruled (`design-rulings.md`, R98 to R120,
  with three left to slice 5's plan). 5 need a check, of which one is done (1-F6). 1 is a
  plan's matter. Corrected in parts 01, 02, 03, 05 and 06 and in this file: 1-F1, 1-F12,
  1-F16, 1-F17, 2-F3, 2-F9, 2-F10, 2-F11, 2-F12, 2-F14, 2-F16, 2-F17 and 4-F10 (with the
  findings other reviewers made of the same faults), and in part 1-F9, 3-F3 and 4-F12. The
  corrections that touch parts 04 and 07 to 10 and `clinician-sentences.md` are not listed
  here; `../design-review.md` has them. The notes were audited the same way on 2026-12-21
  (`audit.md`), and that audit found two clashes and about forty-five gaps.
- **Not measured:** nearly everything a model will see at 32. Part 10 lists each item.
- **Since the first draft the owner ruled 38 points** (`design-rulings.md`, R1 to R38): the 28
  places where two texts in force disagreed, the 9 on patient data, and one that the rulings
  themselves raised. Parts 01 to 09 were revised to state them, and part 10 was rewritten
  from the revised parts. Two more followed the agent's two checks: R39 (a SNOMED search by
  term is two requests) and R40 (`reduce` is in, limited to a number).
- **On 2026-12-22 the owner ruled 21 more,** R41 to R61: the 20 of part 10's 95 decisions
  that were the owner's to rule. R62 to R64 are three gaps the revisers found. Of the other 56
  decisions, the owner accepted 45 proposed answers as a batch (`open-decisions-proposals.md`)
  and ruled the other 11: 10 as R65 to R70, and E29 as R71 to R76. The parts state all of them.
  So 76 of the 95 were settled, with nineteen left to a slice's plan.
- **On 2026-12-23 the owner ruled thirteen of those nineteen, and other points,** as R121
  to R163; two of the nineteen were found already ruled, and R163 closed E86. None is
  left (E76 was ruled on 2026-12-24, R203, and E18 and E26 on 2026-12-25, R267 to R270 and R275), and none of the 95 waits on the owner.
- **R77 to R85 followed the same day:** six points left over (stated in the parts), and three
  on how things are settled later: the SNOMED server's write routes (R83), the pairing
  operation's own round (R84) and the 63 clinician sentences (R85).
- **R86 to R95 followed, also that day:** four points on timing (R86 to R89), under which the
  extraction check over days started, and the pairing round, which ruled the operations `pair`
  and `join` (R90 to R95). R116 later took both out of 32.
- **R96 and R97 followed, also that day.** R96: the answer to an email with an attachment that
  matches no input never writes the file's name. It narrows R54. R97: a `join` names its two
  folders as plain reference strings. It corrects the example under R90. R97 is kept with R90
  to R95 as a starting design and is not in force (R116).
- **R98 to R103 followed the independent review, also that day:** the owner ruled on its high
  findings, and the parts state them. R103 withdraws R77.
- **R104 to R120 followed, also that day,** in two rounds: patient data (R104 to R110), then
  inputs, rules and the migration (R111 to R120). Among them: every argument of a `detect` or
  `retrieve` node goes in the request's body (R104); an input whose extraction gives Markdown
  is model-derived (R110); the email door keeps numbered files and the rule that a named file
  wins over the body (R111); `pair` and `join` leave 32, pairing stays refused as at 31, and
  #1485 moves to Milestone 44 (R116; it is there on GitHub, read 2026-12-25). With them all 28 findings
  that needed a ruling are ruled. **The rulings then ran from R1 to R120; they now run to R1106.**
- **Part 10 lists 215 entries, and they are not all open.** As first counted it holds 95
  decisions (one of them a contradiction, none on patient data), 58 items left to a slice's
  plan, 50 to measure or check, 7 owed by an earlier ruling, and 5 disagreements between the
  parts or with part 01, one of them closed. Of the 95 decisions, all are settled and their rows
  say so. E26 was the last (R275, 2026-12-25). E76 was ruled on 2026-12-24
  (R203) and E18 on 2026-12-25 (R267 to R270). The other four counts are those of the register as first written.
  Its § 6 maps each entry of the first version to the ruling that settled it.
- **The counts** are those of `audit.md`'s corrected table. The fixture packages are the
  thirteen public packages and twelve test packages; packages owned by accounts were not read.
