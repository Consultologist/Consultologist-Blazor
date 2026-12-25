# Milestone 40 planning: the triage of 2026-12-13

Every open issue of the milestone sorted, after the three grilling groups (inputs; extraction and
production; the critique). Settled with the owner in one round. The placements were the planning
agent's judgement from the issue titles, the notes and `reconciliation.md`; the issue bodies were
not re-read for it.

**Corrected on 2026-12-14.** That shortcut misplaced two issues the owner had already decided
(`input-kinds.md`): #1545 was listed in the formats round and #1456 among the quick rulings. Both
are now listed as designed. #1426 was checked at the same time, with its issue body and comment
read, and stays in the formats round: the decision of 2026-12-01 added a third way to write a
`format` (a named format narrowed where it is used) but did not answer the issue's own question,
which is whether inline schemas stay as they are, are narrowed, or go.

**Corrected again on 2026-12-17,** when the first batch of quick rulings was read in full
(`quick-rulings.md`). #1471 was listed among the quick rulings and was already decided (round 6,
2026-12-08); it is designed, in slice 3. The batch's rulings are also entered below: three issues
are designed in a slice, two go to a new grilling round, two move to Milestone 42 and three
close. GitHub was updated the same day.

**Batch 2 was ruled on 2026-12-17 as well,** which finishes the quick rulings: two issues join a
grilling round, four are designed in a slice and two move to Milestone 42. GitHub was updated the
same day.

## The buckets

- **32:** part of specVersion 32, in a named slice. An issue not yet designed gets a grilling
  round.
- **Rule:** settled by a one-line ruling, brought in batches of about ten, each with a recommended
  ruling. The outcome is a small change in 32 or a closed issue.
- **Fix:** an engine fault or tool that does not depend on 32. Built in Milestone 40 on its own
  track, without grilling.
- **Moved:** to Milestone 41 or 42.

## One specVersion 32, in six slices

32 is publishable on the dev app from the first slice and refused in production until the last
(round 10). Each slice has a parent issue; sub-issues are linked when the slice is planned.

| # | Slice | Parent | Designed | Still to grill |
|---|---|---|---|---|
| 1 | Files and the converter | #1605 | the locale, as a plan of its own after the converter (`design-rulings.md`, R210); the narrowing mechanism of #1545 (keywords beside a reference to a named format; `design-rulings.md`, R182); #1442, #1430, #1431, #1432, #1434, #1435, #1436, #1437, #1438, #1452, #1456 (an input's `default` member, a prefill only), #1465 (`\r\n` as the one form; its own plan after the scaffold) | nothing |
| 2 | Producers, and the nodes that name what answers them | #1606 | #1439, #1440, #1586, #1415, #1601 (`test-json` without its tool; the four concept nodes, after `retrieve` and `detect`; then the catalogue refusing agents with tools, moved here from slice 6 by `design-rulings.md`, R249), #1545 (one `markdown` format with a required `x-layout`; its mechanism is built in slice 1, R182); #1602, #1466, #1478 (round 11, 2026-12-17: the models catalogue, `reproducible` as an expectation, requiring what a read may carry); #1426 (a format is always named), #1546 (a prompt's format), #1522 (the join stays a newline; the inline description reworded), all from the formats round of 2026-12-17 (`formats.md`) | nothing |
| 3 | The rule language and classifiers | #1607 | the operations (rounds 5 and 10); #1416's `question`, `answer` as `boolean \| null`, the nested per-leaf record; #1471 (the operation set, round 6); #1485 (pairing lists, proved at publish; **moved to Milestone 44 on 2026-12-22**, `design-rulings.md`, R116); #1533 (an absent list stays distinct; `blank` accepts a list); #1593 (`failIfEmpty` on `computed` and `call` nodes) | nothing as a round |
| 4 | Gates | #1608 | #1547, #1592, #1534 (the gates round, `gates.md`) | none |
| 5 | Record, review and delivery | #1609 | #1596; #1542 (a `form` origin); #1550 (the full chain of `for`s in the record); #1457 and #1476 (placements, 2026-12-17, `placements.md`: its own plan, first in the slice); #1448 (patient data, 2026-12-17, `patient-data.md`); #1446, #1524, #1443 (the review, release and delivery round, 2026-12-18, `review-delivery.md`) | none |
| 6 | Names, migration and the production switch | #1610 | after the switch and on the owner's word, a last step: no job starts below 32, the two agents with the tool are deleted and the MCP app is stopped (`design-rulings.md`, R250; the second stage of #1450, brought forward); the migration's last steps (its `using` and `question` steps are built in slices 2 to 4, and #1474 with the renames: `design-rulings.md`, R29); #1595, #1523, #1483 (the names and grouping rounds, 2026-12-18, `names.md`, with the round on grouping outside nodes) | none |

Slice 1 is planned first, and building starts on the owner's word. ~~Renames go last so they
happen once.~~ **Changed on 2026-12-21** (`migration-round.md`, A16 and A17): the renames and
regroupings are a plan of their own, built straight after the scaffold and before the
line-ending switch, so every later slice is written once with the final names. Slice 6 keeps
the migration's last steps and the production switch.

**#1545 sits in slice 2, and slice 1 builds its mechanism** (ruled 2026-12-24,
`design-rulings.md`, R182). The mechanism (keywords beside a reference to a named format)
also carries the media-type lists on `document` and `image` and an input's `extract.format`,
which are slice 1 work (#1442), so slice 1 builds it and slice 2 adds its own keywords to it.
Until that ruling this paragraph said the slice would be settled when the converter plan was
written. #1545's decision also says the agent binding stays keyed by the base
format's name; round 10 removed `bindings.json`, so that sentence is read as "the layout does not
choose the agent".

**The switch that combines classifiers (round 8) is not built in Milestone 40.** Its design is
kept. The measurements that decide whether it survives are in Milestone 42 (#1598, #1599,
#1600), #1599's caching may replace it, and a hand-written combined classifier already works for
measuring.

## The grilling rounds left: none

All seven were held by 2026-12-18. The names round (`names.md`) was the last, with a round on
grouping members into structs added to it. A further round on grouping outside nodes was held
the same day (`names.md`, H1 to H35); it renames `label` to `title` and removes a loop's
`itemLabel`. A round on macros was held on 2026-12-21 on the owner's word (`macros-round.md`,
M1 to M20); it is built in slice 5's placements plan.

**An audit of the notes on 2026-12-21 (`audit.md`) found about forty-five open decisions.**
Those about the package itself were ruled the same day (`package-questions.md`, P1 to P45).
**The migration and the production switch** (the audit's round A) **were ruled the same day**
(`migration-round.md`, A1 to A19). No round is left. What remains of the audit is the
agent's work: the stale notes and six facts to find.

#1448's round was held on 2026-12-17 (`patient-data.md`), before the delivery round: it settled
the permanence of numbers, dates and inputs' kept values, which rounds 7 and 8 had left to it.

## Quick rulings (18, all ruled)

**Batch 1, ruled on 2026-12-17** (`quick-rulings.md`): #1453 and #1477 move to Milestone 42;
#1455, #1461 and #1484 close; #1465, #1474 and #1485 are designed and listed in their slices
above (#1485 later left slice 3 for Milestone 44, R116); #1457 and #1476 get a grilling round of their own.

**Batch 2, ruled on 2026-12-17** (`quick-rulings.md`): #1522 joins the formats round and #1534
the gates round; #1533, #1542, #1550 and #1593 are designed and listed in their slices above;
#1527 and #1594 move to Milestone 42.

Each was placed in a slice when it was ruled. (The round's table held 20: #1456 left it on
2026-12-14 and #1471 on 2026-12-17, both being decided already.)

## Engine fixes, built without grilling

#1578 a malformed pin silently runs the default package; #1589 a completed 31 job reports
`Success: false`; #1582 forms run-at-once at a 31 pin; #1537 a reaper for dead orchestrations;
#1591 a live-model test suite on fictional inputs; #1553 Milestone 39's deferred minors (the list
itself still needs sorting).

## Moved to Milestone 42 (22, done 2026-12-13)

| Group | Issues |
|---|---|
| Format features with no user in 32 | #1402, #1403, #1405, #1467, #1468 |
| Rule and template extensions | #1472, #1475, #1554 |
| Confidence | #1444 |
| Library swaps and standards | #1458, #1459, #1540, #1391, #1422, #1487 |
| Imports and namespaces | #1420, #1469, #1417 |
| Engine questions that need data | #1536, #1493 |
| Diagrams | #1399, #1454 |

The agent was least sure of two, and the owner moved both: **#1444** (the milestone's title says
"verifiable"; the producer classes already give each value a class, and the typed measures are a
large design with nothing measured) and **#1458 with #1459** (swapping the evaluator in the
version that grows the rule language would hide which change broke a result).

## Moved to Milestone 41 (done 2026-12-13)

- **#1473,** author documentation for "compute it in a node, then name it".
- **#1450,** retiring the old spec versions (the owner). It starts once slice 6 has 32 in
  production with every package and pin migrated, and it is done before any UI work. Part of it
  is engine work.
- **#1604, new:** remove the screens for spec versions before 32, after #1450 and before every
  other UI issue, so the Editor and the pages are built once. History keeps opening records of
  every version.

## The count

85 issues were open in the milestone before the triage: 36 in slices, 19 quick rulings, 6
fixes, 22 moved to Milestone 42 and 2 to Milestone 41. With the six parents, 67 were open in it
after the triage.

After batch 1 (2026-12-17), of the same 85: 42 in slices (37 with #1471, then #1465, #1474,
#1485, #1457 and #1476), 8 quick rulings left, 6 fixes, 24 for Milestone 42 (with #1453 and
#1477), 2 in Milestone 41, and 3 to close (#1455, #1461, #1484). #1612 is new, in Milestone 42.

After batch 2: 48 in slices (with #1522, #1533, #1534, #1542, #1550 and #1593), no quick rulings
left, 6 fixes, 26 for Milestone 42 (with #1527 and #1594), 2 in Milestone 41, and 3 closed.

After the formats round: 46 in slices (#1404 and #1552 left), 6 fixes, 27 for Milestone 42 (with
#1552), 3 for Milestone 41 (with #1404), and 3 closed. #1613 is new, in Milestone 42.

After the gates round: 45 in slices (#1428 left), 6 fixes, 28 for Milestone 42 (with #1428), 3
for Milestone 41, and 3 closed. #1614 is new, in Milestone 42.

After the review, release and delivery round (2026-12-18) the counts are unchanged: #1446 stays
in slice 5 with its recorded copy. #1615 (Milestone 44) and #1616 (Milestone 41) are new.
After the names round (2026-12-18) the counts are unchanged.
Issues added to the milestone since the triage are not counted here.

**The owner later split Milestone 42 on GitHub into three.** Wherever these notes say
"Milestone 42", GitHub holds the current milestone. Read on 2026-12-21 (open issues):

| Milestone | Issues |
|---|---|
| 42: deferred from Milestone 40 | #1422, #1428, #1453, #1458, #1459, #1467, #1475, #1477, #1487, #1493, #1527, #1540, #1554 |
| 43: measured in the beta, before XML | #1405, #1417, #1444, #1536, #1565, #1566, #1585, #1598, #1599, #1600, #1612, #1614 |
| 44: built after the move to XML | #1391, #1399, #1402, #1403, #1420, #1433, #1454, #1468, #1469, #1472, #1552, #1594, #1603, #1613, #1615 |

**Slice 2 tracks `retrieve` through no open issue:** #1441, which designed it, is closed. Its
rulings are in `producers.md` (rounds 4 and 10) and `package-questions.md` (P24, P27).

**Moved out on 2026-12-25, with no issue opened:** four of the five groups of new rules for
functions (a folder as an argument, a loop over such a parameter, a macro's classifier inside
a function, `detect` and `retrieve` inside a function). Publish refuses each inside a function
in Milestone 40 (`design-rulings.md`, R256). `reduce` stays (R257). The working list of 21
plans is `milestone-size.md` (R258).

## The order of work from here

1. The plan for slice 1.
2. The two batches of quick rulings (done 2026-12-17).
3. The seven grilling rounds, in the order of the table above. Models and reproducibility was
   held on 2026-12-17 (`producers.md`, round 11), and formats and placements the same day (`formats.md`, `placements.md`),
   and gates and patient data the same day (`gates.md`, `patient-data.md`). Review, release
   and delivery was held on 2026-12-18 (`review-delivery.md`); names (`names.md`), with
   grouping, was held the same day. None is left.
