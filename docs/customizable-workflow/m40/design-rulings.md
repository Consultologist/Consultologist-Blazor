# Milestone 40 planning: rulings on the design's open entries

The rulings that answer the entries of `design-32/10-open-and-unmeasured.md`. The first round
takes the 37 that could not wait: 28 places where two texts in force disagree (D1 to D28) and
9 on patient data (D29 to D37). Each ruling names its entry. Nothing here is built.

**State: all 37 are ruled (2026-12-21), R1 to R37.** The design's parts are being changed to
match. Nothing is committed or posted.

## Found while preparing the round

**A correction to what the owner was told at H30** (`names.md`): the agent said that naming a
loop's items by position changes only the rail and History, since "a template prints
`item.value.title`". That is wrong where a document uses the loop's standard `.content`, which
at 31 writes `## <item name>` over each item (31 part 04 § 2.5). Counted with hand edits
applied: 6 loops over data are named by a data field and have that `.content` read by a
deliverable, two of them in public packages (`example-conditional-sections`,
`example-nested-note`). 16 unnamed data loops and 17 folder loops also have it read.

## Ruled by the owner (2026-12-21), each as the agent recommended

- **R1 (D16). A loop's `.content` writes no heading at 32.** Each heading is written by a node
  inside the loop, for example a `rendered` node that is the loop's `returns`:
  `## {{ item.value.title }}`, a blank line, then the item's text. The migration writes that
  node by rule, from the field the loop's `itemLabel` named (or `item.title` where it named
  none or a folder's item), so no document changes. This keeps H30.
- **R2 (D1). `expect.reproducible` on an object format always names every leaf,** a classifier
  included. A leaf inside a nested object is named by its path (`plan.dose`); a list is one
  leaf (round 7: "a list leaf has one hash over its values in order"). P2's example with a
  bare `false` was the agent's shorthand and is wrong; it reads
  `{ "answer": false, "reason": false, "evidence": false }`.
- **R3 (D2). On an input whose value is the file itself, `extract.format` names the text format
  its `.content` is given in:** `plaintext` or block Markdown on a `document`, `plaintext` only
  on an `image`. P15 ("the input's own format") holds where the input's value is the extracted
  thing: text, a list of text, a transcript, rows.
- **R4 (D8). A `detect` node's text is an argument in `with`,** under the name the detector's
  entry declares; each value is a reference string or the literal `null`, as on a `call`. A
  `detect` or a `retrieve` node has no body.
- **R5 (D3). The migration writes** `{ "format": "transcript", "ocr": false }` on an input it
  makes a `transcript` input, and the input's own format with `ocr: true` on a text input that
  had `channel: image`. `channel` is `null` on both.
- **R6 (D4). An input may not be inline Markdown,** as at 31. P16's clause on it has nothing to
  act on.
- **R7 (D5). `ambient_note` may sit on a list of a text format,** as at 31.
- **R8 (D6). The new catalogue formats' fields follow the case rule:** `media_type`,
  `start_ms`, `end_ms`.
- **R9 (D7). Audio fills a `transcript` input** (P18 confirmed). There is still no audio input
  type.
- **R10 (D9). The health detector's entry is `health_text` and its format `health_findings`.**
- **R11 (D10). A `detect` node's output is model-derived; a `retrieve` node's is not** ("no
  model made it"), though the flag still flows in from what its arguments read.
- **R12 (D11). A classifier's format is still flat:** leaves only, plus the one `evidence`
  member.
- **R13 (D12). `reduce` and `item.accumulator` are in 32 only if round 10's type-check test
  passes.** The test was never run; the agent runs it before slice 3's plan.
- **R14 (D13). `transcript_text` writes `\r\n` between turns,** as every stored text.
- **R15 (D14). Publish derives a `some` gate only when the per-item condition reads
  `item.value` and values outside the loop.** One that reads `item.id` or `item.content` is
  refused, and `alwaysRun` is the way out.
- **R16 (D15). The agent making a hand edit in the migration may write `alwaysRun` with its
  reason,** recorded in the notice. "Never written by a migration" meant the rewriter.
- **R17 (D17). A classifier generated for a macro placed in a part, or in a folder with an
  `if`, is asked only when every `if` above it holds,** as P4 rules for a macro inside a
  macro.
- **R18 (D18). The guard for a nullable value in a macro's question sits in the macro's own
  `if`,** which gates its classifier. Publish refuses the question otherwise.
- **R19 (D19). A placement inside a template `if` or `for` stays refused,** as at 31.

- **R20 (D29). A retry after a quote fails its check is fixed engine text** that names which
  quote failed and in which source, and never carries the quote or the nearby passage. Where
  the quote differed is still recorded on the row, under the seven-day rule. 31's rule that a
  retry never quotes the reply stands; round 2's "the retry message carries that" is amended.
- **R21 (D30). An argument that can hold patient text is sent in the request's body, never in
  the address; a service entry may only use a route that takes it there.** The agent checks,
  before slice 2's plan, that the SNOMED service has such a search route, and comes back to
  the owner if it has none.
- **R22 (D22). A loop over another loop's `.items` names each item by that element's `title`,**
  which is the production item's name. It is the engine's own value, never patient data.
- **R23 (D20). A copy is an event kind of its own,** `copy` and `copy_partial`, and is not
  listed among a deliverable's deliveries.
- **R24 (D21). An object-format deliverable can be empty, by P32,** and its `onEmpty` then
  acts. This changes 31.
- **R25 (D23). The History work in Milestone 40 is the smallest:** the Release button, Copy,
  the log and the hashes. What other rounds said History would show waits for Milestone 41
  and is in the downloaded record meanwhile.
- **R26 (D24). The log sits beside the sealed record,** and its name is `events`. "Download
  record" gives both.
- **R27 (D25). 32's record storage version is 13.** The scaffold keeps 12 until the first
  change.
- **R28 (D26). Naming a new format file and removing the marker wording are not hand edits.**
  The rewriter does both by rule, names a format file from the input's or node's id, and
  writes a notice for each. This narrows A1 for these two steps.
- **R29 (D27). The `using` and `question` steps are built in the slice that changes each, and
  #1474 with the renames.** `triage.md`'s slice 6 row is corrected.
- **R30 (D28). Retiring 31 (#1450) starts once 32 is in production with the public packages
  migrated and every other owner has been told, with a date.**
- **R31 (D31). The patient-data mark is written on the leaf in the package's own format file,**
  `{ "type": "number", "x-patientData": false }`. A package cannot mark a leaf of a catalogue
  format. The mark is in `formatHash` and not in `typeHash`.
- **R32 (D32). The built-in `check_result` marks `passed` and `total`,** so both stay for life.
- **R33 (D33). A classifier's rendered question is kept for life.**
- **R34 (D34). A list is kept for life only when its elements are a closed type;** a list of
  objects or text is dropped after seven days, with its hash kept.
- **R35 (D35). A release does not change how long the text is kept:** seven days from the job.
- **R36 (D36). A log entry for an account with no email holds the account's id and `null`.**
- **R37 (D37). Only the job's owning account may copy a note.**

**All 37 are ruled (2026-12-21).**

- **R38. The patient-data mark may be written in both places the patient data round allowed**
  (`patient-data.md`, ruling 9): on a leaf in a format file, and in the narrowing where a
  named format is used, as on an input that is one number. R31 answered only the case that
  ruling left open, a leaf inside an object format; the agent's wording of R31 named one
  place, and the design's revisers read it both ways. The owner answered by quoting the
  question with its recommendation, which the agent read as "yes". Part 08 § 7.2 is corrected
  to state both.

**Not checked:** whether documents outside the fixtures rely on a loop's automatic heading;
whether anything reads the three renamed field names today; the SNOMED search route (R21);
whether any package has an object-format deliverable that R24 would now hold or fail.
