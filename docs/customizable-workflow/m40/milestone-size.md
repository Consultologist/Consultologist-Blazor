# The size of Milestone 40

**Date: 2026-12-25.** Ordered by the owner. It measures Milestone 39 as it was built, counts
what Milestone 40 holds, and sets the two side by side. The list of plans in it is the
agent's proposal; the owner took it as the working order (`design-rulings.md`, R258). Nothing
here is a date or a promise. Ruled after it: R256 (four groups of function rules move out)
and R257 (`reduce` stays).

## Milestone 39, as built (measured)

Read from GitHub and the repository on 2026-12-25.

| Measure | Value |
|---|---|
| Areas | 21: 14 that built features (00 to 13), 1 that turned 31 on (19), 6 rounds of end-of-build fixes (14 to 18, 20) |
| Pull requests merged into `m39-build` | 25 |
| First and last merge | 2026-11-20 and 2026-12-04: 15 days |
| Commits in those pull requests | 1,399 |
| Lines added, lines removed | 256,358 and 10,078, goldens and fixtures included |
| The six fix rounds | 24,367 lines added: a tenth of the lines, from 6 of the 21 areas |
| The largest areas | migration 33,752; registry and publish 27,272; the frozen fixtures 26,993; Create and History 23,015; prompts and macros 20,328 |
| 31's code today | 229 source files, 58,229 lines; 254 test files, 90,163 lines |
| 31's design | 10,479 lines; its 21 plans, 10,068 lines |

## Milestone 40, as designed (counted)

| Measure | Value |
|---|---|
| The design | 15,289 lines in ten parts: 1.46 times 31's |
| Rulings | R1 to R255 when this was counted (R261 since), and the rounds before them |
| Issues in the six slices | 45 (`triage.md`) |
| Outside services a job will call | four: the document converter, the reader for scans, the language detector, the SNOMED lookup. 31 called none but the model |
| Catalogues | four: agents, models, services, detectors. 31 had one |
| Left to a plan by the design | 58 items (`design-32/10`) |
| To measure or check | 50 items; nine wait on a model, twelve on building |
| Statements "not tried on any package" | functions (five groups, R70; four moved out by R256) and `reduce` (R40): no fixture and no file of the fictional package uses either |
| Sentences for a clinician to be ruled | 112, in one sitting in slice 6 |
| Packages to migrate at the switch | 11 versions at 31 in production, 3 pins (read 2026-12-25 by the other agent) |

## A list of plans (proposed, not ruled)

One plan is one area. The first four are in the runbook. The rest is the agent's split of
the six slices, by what can be proved on its own.

| # | Plan | Slice | Like which of 31's areas |
|---|---|---|---|
| 00 | The scaffold | 1 | none: a copy. About 150,000 lines move, almost none are written |
| 01 | The renames and regroupings, in two stages | 6 | migration, in part |
| 02 | The line-ending switch | 1 | a fix round, with every golden regenerated |
| 03 | File inputs, `mediaTypes`, and the narrowing of a named format | 1 | types |
| 04 | The converter and its two outside services | 1 | new |
| 05 | The doors for a file (Create, email, forms) and the extraction rows | 1 | Create and History, in part |
| 06 | The locale | 1 | small |
| 07 | The catalogues and `using` | 2 | registry and publish, in part |
| 08 | `retrieve` and `detect`, with the lookup and the detector | 2 | new |
| 09 | `quoted`, the evidence list and `expect` | 2 | new |
| 10 | The four concept nodes replaced, and the catalogue refusing agents with tools | 2 | migration, in part |
| 11 | The rule language's operations, and the formatter script | 3 | JSON Logic |
| 12 | Classifiers: `question`, `answer` with `null`, the record of each leaf | 3 | prompts and macros, in part |
| 13 | Gates derived at publish, and the generated classifier | 4 | resolver and lock |
| 14 | Placements: parts, snippets, numbered markers, the marker sentences | 5 | prompts and macros |
| 15 | The record at storage 13, and what is kept of patient text | 5 | the record |
| 16 | Review, release, the recorded copy and the log | 5 | new |
| 17 | Delivery: email, PDF, the `form` origin | 5 | checks and deliverables |
| 18 | The migration's last steps, the bulk publish door, and the proof over the fixtures | 6 | migration |
| 19 | Create and History at 32 | 6 | Create and History |
| 20 | Turning 32 on: the dev run, the switch, the last step | 6 | turning 31 on |

**Ruled 2026-12-25** (`design-rulings.md`, R359 to R361): area 03 holds the narrowing of a
named format, `source.extract`, file values with their store and limits, `mediaTypes` and
rewriter steps 33a to 33c; area 05 also holds steps 31, 32, 32a, 32b and 33d (`entry.default`,
macro choices, `email_body`); and transcripts and the spreadsheet door get a plan of their
own after area 05, which makes twenty-two plans. Area 04 is two pull requests, each with its own plan (R384),
which makes twenty-three. Area 05 is two pull requests as well (R403), which makes
twenty-four, and the plan for transcripts, spreadsheets and images is three (R445), which
makes twenty-six, placed after area 06 (R444), and area 07 is two (R492, R493: the catalogues, `using` and step 36;
then steps 35 to 35b), which makes twenty-seven, and area 08 is two (R503), which makes
twenty-eight, and area 10 is two (R552), which makes twenty-nine, and area 11 is two (R584:
the list operations with `onEmpty`; then the formatter), which makes thirty, and area 12 is two (R604: the leaves; then classifiers
and the `null` answer), which makes thirty-one, and area 13 is three (R627: the flow nodes' `if`;
the derived gate; the generated classifier), which makes thirty-three, and area 14 is three (R650:
the placement forms; repeated placements and the numbered marker; the marker sentences), which
makes thirty-five, and area 15 is three (R669: the record's names; what is kept; the rerun
comparison), which makes thirty-seven, and area 16 is three (R701: the log, the copy and the zip;
the release; the Web's screens), which makes thirty-nine, and area 17 is three (R729: the publish
rules; the delivery row and messages; grid tables), which makes forty-one, and area 18 is three (R759:
step 62 and the proof; the bulk publish door; the sentence list), which makes forty-three, and area 19
is two (R787: the picker, the record check and the notes; the corpus and the proof), which makes
forty-four, and area 20 is four (R813: the pins and the public packages' source; the wordings and
the Profile preview; the lists, contracts and release document; the refusal below 32), which makes
forty-seven (the three totals before these two were each one too high until 2026-12-27: three were added
for area 17 where two were due); area 11 is built before
area 10 (R551); it builds nothing for a file on Create, so its title is "the doors for a file
(email, forms) and the extraction rows" (R412). The table above is as first written.

**21 plans, against 31's 15 that were not fix rounds.** That is 1.4 times, and the design's
length says 1.46 times. Fix rounds come on top; 31 needed six.

## What the comparison says, and what it cannot

- **By plans and by design length, Milestone 40 is about one and a half times Milestone 39.**
  Both measures are rough. Neither counts how hard a plan is.
- **Three things make it harder than the ratio shows.** Four outside services where 31 had
  none. Models: the design prefers open-weight models and none is chosen, so every
  measurement so far is on a stand-in. And a production migration at the end, with real
  accounts' packages.
- **Two things make it easier.** The scaffold is a copy. And each area starts from a plan the
  owner approved, where 31's sessions wrote their own.
- **The planning is itself work that 31 did not have:** 20 plans still to write, each read and
  approved by the owner before its area starts. The scaffold plan is 300 lines.
- **Not estimated: time.** 31 took 15 days of building. Nothing here says Milestone 40 takes
  one and a half times that; the outside services and the approvals set its pace, not the
  line count.

## What has no user

| Thing | State | Cost if kept |
|---|---|---|
| Four of the five groups of new rules for functions (R70: a whole snippet folder as an argument; a loop over a parameter; a macro's classifier inside a function; `detect` and `retrieve` inside a function). The fifth, gates across a call, has to stay: every node gets a gate at 32 | 31's functions are built and are carried by the copy. No fixture defines a function or has a `call`, and no stored version in production does (read 2026-12-25 by the other agent: 182 versions, none) | publish rules, sentences and tests for each group, in plans 08, 12, 13 and 14, with no package to prove them on |
| `reduce`, limited to a number (R40) | asked for by the owner. No fixture uses it | one operation in plan 11 |
