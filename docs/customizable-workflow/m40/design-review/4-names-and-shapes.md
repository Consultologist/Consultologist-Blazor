# Review 4: names and shapes. Is the design one design?

## What was read

- **Read in full, top to bottom:** `01-files-and-members.md` (2,283 lines), `index.md`, `CONVENTIONS.md`,
  and the brief.
- **Read by script, then by eye:** every fenced `json` block of parts 02 to 09 (104 blocks; all were printed
  and read, with the lines before each). A read-only script checked each block against part 01: the member
  set of every node kind, the three `on…` structs and their `action` and `sentence` pairs, `expect`,
  `dependsOn`, `alwaysRun`, `stop`, `body`, `prompt`, `markers`, an input's `entry` and `source`, `delivery`,
  `retry`, what sits beside a `$ref`, bare `markdown`, old 31 keys and old 31 values, and camelCase keys.
  A second script listed every backticked identifier of parts 02 to 10 that part 01 does not hold (200), and
  a third compared the status of each part 10 row with the numbered item it cites in a part's last section.
- **Read in context, in sections:** part 02 §§ 1.2 to 1.6, 2.4 to 2.6, 6.3; part 03 §§ 3, 4.7; part 04 §§ 2.1,
  3, 4.2 to 4.6, 7.1 to 7.6, 8.1, 10, 11.4; part 05 §§ 1 to 4; part 06 §§ 11.2, 15; part 07 §§ 1.1 to 1.4;
  part 08 §§ 1.3 to 3.2, 5.3, 7.3, 12; part 09 §§ 4 (steps 9 to 12, 27 to 33, 39), 6.1 to 6.3, 14.1;
  part 10 opening, § 1 rows E13, E36, E82, E87 to E91 and the nineteen left open, § 5.
- **Sources opened:** `design-rulings.md` (R52, R56, R60, R77, R96, R97 and the list R77 to R97);
  31 `04-loops-and-functions.md` §§ 2.1, 2.4, 3.2, 4; 31 `05-templates-and-macros.md` § 7.
- **Only searched:** the rest of parts 02 to 10.
- **Not opened:** `src/`, the 33 schemas of 31, `open-decisions-proposals.md` (searched for two ids only),
  the other notes files.

What the scripts found clean: no JSON example of parts 02 to 09 uses a 31 key or value outside a block
labelled "At 31"; every full node header has exactly part 01's members for its kind; every `on…` struct
has a legal `action` and `sentence` pair; the catalogue examples of part 04 are part 01's, key for key;
every "(part 01 § x)" reference from parts 02 to 09 that I tested points at a section on the stated topic
(one small miss is in F12). The faults below are what the scripts could not see.

## Counts

| Class | High | Medium | Low | Total |
|---|---|---|---|---|
| contradiction | 1 | 1 | 2 | 4 |
| wrong against its source | 0 | 1 | 0 | 1 |
| gap | 0 | 0 | 0 | 0 |
| cannot work | 0 | 0 | 0 | 0 |
| example breaks rules | 0 | 1 | 1 | 2 |
| stale | 0 | 2 | 4 | 6 |
| **Total** | **1** | **5** | **7** | **13** |

## Findings

### F1. An email-door example tells the sender the file's name, which R96 forbids

- **Class:** contradiction
- **Severity:** high (a file's name can hold a patient's name)
- **Where:** part 02 § 6.3, the worked example (line 1249), against the table of the same section
  (line 1212) and `design-rulings.md`, R96.
- **Quotes:**
  - Part 02 § 6.3, example: "`scan0001` equals no input's id, so the whole message is refused and no job
    starts. The sender is told that `scan0001.pdf` matched no input (`design-rulings.md`, R54)."
  - Part 02 § 6.3, table: "the whole message is refused, and the sender is told the count and each file's
    kind, never its name".
  - R96: "The answer to an email with an attachment that matches no input never writes the file's name, in
    the reply or in the record: a file's name is the sender's text and can hold a patient's name. ... This
    narrows R54's 'is told which file'."
- **Why it is a fault:** The example shows the reply naming the file. A builder who writes the refusal from
  the example sends the sender's own file name back, and may record it. R96 was made to stop exactly this.
- **What would settle it:** a correction. The example should say the sender is told "one attachment, a PDF,
  matched no input" and should cite R96. R96 is the later ruling.
- **Confidence:** sure.

### F2. Three examples read a body node by its loop-qualified path; the rule is the bare id

- **Class:** example breaks rules
- **Severity:** medium (one of the three is in the reference part)
- **Where:** part 01 § 8.2 (line 980); part 06 § 15 (line 1181); part 09 § 6.2 (line 776). Against part 05
  §§ 1, 2.3, 2.6 and 4, and 31 part 04 §§ 2.1, 2.4, 3.2 and 4.
- **Quotes:**
  - Part 01 § 8.2: `"while": { "===": [ { "var": "node.refine.judge.value.verdict" }, "revise" ] }`, in the
    `while` whose body is `["draft_summary", "judge"]`.
  - Part 06 § 15, "In a `rendered` node inside the loop over `snippet.standards`":
    `{{ node.sections.draft.content }}`.
  - Part 09 § 6.2, the heading node inside the loop `sections`: `{{ node.sections.draft.content }}`.
  - Part 05 § 2.3: "It reads that item's body nodes by bare id". Part 05 § 4: "this pass's nodes by bare
    id". Part 05 § 1: "A node inside a body is read from outside through its flow node, never directly".
  - Part 05 § 2.6, the conforming example:
    `"until": { "===": [ { "var": "node.read_letter.value.answer" }, true ] }` with
    `"returns": "node.letters.letter_summary"`.
  - 31 part 04 § 3.2: `"while": { "!==": [ { "var": "node.judge.value.verdict" }, "good" ] }` beside
    `"ret": "node.refine.draft_summary"`. 31 part 04 § 2.1: "references elsewhere still resolve outward by
    bare id".
- **Why it is a fault:** Only `returns` is a rooted key. A read inside a body names its sibling by bare id.
  `node.refine.judge` is a read of a body node through the `while`, which the scope rule refuses, and
  `node.sections.draft` read from inside `sections` has the same form. The three examples would not publish,
  or a builder would take them as proof that both forms are allowed.
- **What would settle it:** a correction of the three examples to `node.judge.value.verdict` and
  `{{ node.draft.content }}`. Part 05 and 31 agree. No ruling changes the scope rule.
- **Confidence:** sure of the rule at 31 and in part 05. Not checked: the code's resolver.

### F3. Part 08 still says "Not ruled" for the call limit that R52 ruled

- **Class:** stale
- **Severity:** medium
- **Where:** part 08 § 5.3 (lines 299 to 301) and § 15.1 item 10 (lines 1060 to 1063), against part 04
  § 11.4 (line 1578), part 04 § 12 (line 1639), part 10 row E36 and R52.
- **Quotes:**
  - Part 08 § 5.3: "**Not ruled:** ... and whether a `detect` or `retrieve` call counts against
    `jobAgentCalls` (`reconciliation.md`, point 19)."
  - Part 08 § 15.1 (10): "whether `detect` and `retrieve` calls count against `jobAgentCalls`".
  - Part 04 § 11.4: "**`detect` and `retrieve` calls count against the job's one limit of 500 calls,** with
    every agent call. There is no second limit."
  - Part 10, E36: "**Ruled 2026-12-22 (`design-rulings.md`, R52).**" Its "Where" column cites
    "08 § 15.1 (10); body 08 § 5.3".
- **Why it is a fault:** The part that owns the record says the point is open. Part 04 and part 10 say it is
  ruled, and part 10 points at the very lines that still say open.
- **What would settle it:** a correction of part 08 §§ 5.3 and 15.1 (10) to state R52.
- **Confidence:** sure.

### F4. Part 08 names a leaf inside a list; R2 says a list is one leaf and nothing inside it is named

- **Class:** contradiction
- **Severity:** medium
- **Where:** part 08 § 12.2 (line 909), against part 01 § 6.4, part 04 § 8.1 (lines 1252 and 1253) and
  part 08 § 7.3.
- **Quotes:**
  - Part 08 § 12.2: "The member is named `leaves` in round 7, and 'the name is the plan's'. A leaf inside a
    list is one path, `findings[].certainty`."
  - Part 01 § 6.4: "**A list is one leaf,** whatever its elements are: it has one hash over its values in
    order (`design-rulings.md`, R2; `producers.md`, round 7)."
  - Part 04 § 8.1: "**A list is one leaf,** with one hash over its values in order. Nothing inside a list is
    named".
  - Part 08 § 7.3: "A list of objects or of text has its one hash and no kept value: no leaf inside it is
    kept on its own (`design-rulings.md`, R34)."
- **Why it is a fault:** `resolve.json`'s `leaves` carries each leaf's class and its `kept` flag. Under R2
  and R34 the list `findings` is one leaf with one hash and no kept value, so a `kept` flag on
  `findings[].certainty` has nothing to act on. A builder must choose between two leaf sets for one format:
  `{ findings, relations }` (part 01 § 7.6) or one that walks into the list.
- **A second point in the same place:** the example under it gives the `leaves` of a generated `judgement`
  classifier as `answer` and `reason` only. Parts 01 § 12.1, 06 § 13.6 and 09 § 6.4 name three leaves,
  `answer`, `reason` and `evidence`.
- **What would settle it:** a ruling, or a correction if R2 is taken to cover `leaves` too. R2 and R34 are
  later than round 7.
- **Confidence:** fairly sure. Not checked: round 7 of `producers.md` itself, and whether the owner meant
  the labels in `resolve.json` to be finer than `expect.reproducible`.

### F5. The reason given for R77 does not fit the shape of a part

- **Class:** wrong against its source
- **Severity:** medium (the rule stands, but its stated ground is false in the design)
- **Where:** part 01 § 12.1 (lines 1297 to 1300); part 04 § 7.6 (line 1083); part 06 § 13.2 (line 918); all
  from `design-rulings.md`, R77. Against part 01 §§ 6 and 7.2 and 31 part 05 § 7.
- **Quotes:**
  - Part 01 § 12.1: "A part's text is a file in its node's folder, and a macro is one file with no folder to
    hold it."
  - Part 01 § 7.2: "`prompt.parts.<id>.text` | array of strings | no | the part's lines".
  - Part 01 § 6: "A leaf node is `nodes/<id>.md`: a JSON header between two `---` lines, then a body."
  - 31 part 05 § 7: "`parts`, in an agent node's header".
- **Why it is a fault:** A part's text is an array in the agent node's header. An agent node is one file
  and has no folder. So a macro, which is also one file with a header, could hold `prompt.parts` in its
  `classifier` struct exactly as a node does. The ruling was accepted on a ground that the design itself
  contradicts.
- **What would settle it:** a ruling by the owner: keep `parts: null` in a macro's `classifier` for another
  reason, or allow parts there. Then the sentence is corrected in the three parts.
- **Confidence:** sure that the stated reason is wrong. Not checked: `open-decisions-proposals.md`, E43,
  for a second reason.

### F6. Part 10 lists E88 and E91 as open; part 09 says both are ruled

- **Class:** stale
- **Severity:** low
- **Where:** part 10 § 1 opening and rows E88 and E91, against part 09 § 14.1 items 10 and 17.
- **Quotes:**
  - Part 10 § 1: "Nineteen are a plan's matter, and they are all that is left of the 95: E6, E16, E18, E26,
    E27, E49, E62, E76 to E79, E81 and E85 to E91."
  - Part 10, E88: "Decide the map from 31's bindings to 32's catalogue entry names, for step 39. ... It
    waits on E29." Where: "09 § 14.1 (10)".
  - Part 09 § 14.1 (10): "**Ruled:** the 32 catalogue starts with 31's five agents under snake_case names,
    so step 39 writes each 31 agent's name in snake_case (`design-rulings.md`, R56; § 4.5)."
  - Part 10, E91: "Decide when step 62 ... is done, and in which slice." Where: "09 § 14.1 (17)".
  - Part 09 § 14.1 (17): "**Ruled:** step 62 is among the migration's last steps, in slice 6
    (`design-rulings.md`, R60; §§ 4.11 and 9.3)."
- **Why it is a fault:** Two of the nineteen "left" are stated as ruled by the part they cite. E29, which
  E88 "waits on", is itself ruled (R71 to R76). The count of nineteen in part 10 and in `index.md` is then
  seventeen, or part 09 claims too much.
- **What would settle it:** a check of R56 and R60 against the two questions, then a correction on one
  side. R56 does name the five entries, and R60 point 5 does place the hand rewrites in slice 6.
- **Confidence:** fairly sure. Step 39 also writes `text_writer` "after the one check of R82", which is
  still not made; that part of E88 is truly open.

### F7. Part 10's E82 row says "Answered" and "stay open" at once; parts 02 and 09 state the rule

- **Class:** stale
- **Severity:** low
- **Where:** part 10 row E82, against part 09 § 4.4 (line 299) and § 14.1 (7), and part 02 § 2.4 (line 625).
- **Quotes:**
  - Part 10, E82: "**Answered 2026-12-22: the proposal ... was accepted by the owner.** ... The rewriter's
    rule and how it tells a macro choice stay open."
  - Part 09 § 4.4: "**How step 32 tells a macro choice.** An input is a macro choice when it is an optional
    `boolean`, a macro's or macro folder's `if` reads it, and every read of it in the package is
    `=== true`, or every read is `!== false` (`open-decisions-proposals.md`, E82)."
  - Part 09 § 14.1 (7): "**Answered:** the comparison is replaced by the bare read".
- **Why it is a fault:** The row's sentence "stay open" was written before the answer and was left in. A
  reader of part 10 cannot tell whether the rewriter's test is settled.
- **What would settle it:** a correction of the row in part 10.
- **Confidence:** sure.

### F8. Part 10 § 5.2 says `ocr` on an `image` input is open; parts 01 and 02 state the rule

- **Class:** stale
- **Severity:** low
- **Where:** part 10 § 5.2, against part 01 §§ 5 and 5.3, part 02 § 2.6 and § 8.1 (9), and part 10's own
  row E13.
- **Quotes:**
  - Part 10 § 5.2: "**`ocr` on an `image` input.** Only part 02 speaks of it, and leaves it open (E13).
    Part 01 § 5 gives the general meaning of `ocr` and no rule for an `image`."
  - Part 01 § 5: "On an `image` input it must be `true`". Part 01 § 5.3: "**`ocr` must be `true` on an
    `image` input that sets `extract`.** `false` is refused at publish".
  - Part 10, E13: "**Answered 2026-12-22**".
- **Why it is a fault:** § 5.2 is the list of checks "with no disagreement found". This entry describes
  parts 01 and 02 as they were before E13 was answered.
- **What would settle it:** a correction of the entry.
- **Confidence:** sure.

### F9. Part 08 lists what `requires.operations` holds and leaves out `pair` and `join`

- **Class:** stale
- **Severity:** medium (part 08 is where a builder reads the shape of `resolve.json`)
- **Where:** part 08 § 12.2 (the row `requires.operations`) and § 14 (line 1039), against part 03 § 4.7 and
  R95.
- **Quotes:**
  - Part 08 § 12.2: "`requires.operations` | lists `first` and `last` when used, and `transcript_text` when
    used; `missing_some` is standard JSON Logic and is not listed".
  - Part 03 § 4.7: "**It lists `pair` and `join` when used.** Both are versioned, as `first`, `last` and
    `transcript_text` are (`design-rulings.md`, R95; § 9.4)."
- **Why it is a fault:** A package that uses `join` must carry it in `requires.operations`, and the engine
  checks `requires` before a job starts. Part 08's list would let such a package run on an engine that has
  no `join`.
- **What would settle it:** a correction of the two rows in part 08. A search finds no `pair` or `join` in
  parts 08 or 09 at all.
- **Confidence:** sure.

### F10. Part 05's item-name example redefines `snippets/standards` and its items break part 01's format

- **Class:** example breaks rules
- **Severity:** low
- **Where:** part 05 § 3, "Example" (lines 272 to 300), against part 01 §§ 8.1, 13.2, 13.3 and 14.1, and
  part 06 § 6.5.
- **Quotes:**
  - Part 05: "`snippets/standards/index.json`, lists three items: `history`, `exam` and `plan`", with the
    header `{ "title": "History", "value": { "heading": "History of the present illness" } }`, then "The
    loop of part 01 § 8.1 runs over `snippet.standards`".
  - Part 01 § 13.2: `"items": ["history", "plan"], "format": "standard_section"`.
  - Part 01 § 14.1, `standard_section`: `"required": ["heading", "standard_year", "opening"]`.
  - Part 01 § 13.3 and part 06 § 6.5 write the same item as
    `{ "heading": ..., "standard_year": 2026, "opening": null }`.
- **Why it is a fault:** The example calls on part 01's loop, so its folder is part 01's folder. Under
  part 01 that folder has two items and each `value` must hold three members. The three headers of part 05
  would be refused at publish.
- **What would settle it:** a correction: give the folder another name in part 05, or write the full
  `value`.
- **Confidence:** sure.

### F11. Part 01 § 5.3 says two things about `extract.format` on a list input

- **Class:** contradiction
- **Severity:** low
- **Where:** part 01 § 5.3, bullets 3 and 5, against part 02 § 2.6 and § 5.
- **Quotes:**
  - Part 01 § 5.3: "**Where the input's value is the extracted thing, `format` names the input's own
    format:** text, a list of text, a transcript, rows."
  - Part 01 § 5.3, two bullets on: "**For a list input, `format` names the element's format**".
  - Part 02 § 2.6: "`format` names the input's own format: text, a transcript, rows ... For a list input it
    names the element's format". Part 02 § 5: the input `"format": "lab_rows"` with
    `"extract": { "format": "lab_row", "ocr": false }`.
- **Why it is a fault:** "A list of text" and "rows" are list inputs. By the first bullet their `extract`
  names the list format, by the second the element's. Part 02's examples follow the second. A `transcript`
  is a list of turns too and names itself, so the reader cannot tell which lists are the exception.
- **What would settle it:** a correction of the first bullet in part 01, and one sentence that a
  `transcript` names itself although its value is a list.
- **Confidence:** fairly sure. Not checked: P15 and P16 in `package-questions.md`.

### F12. Small mismatches between an example and the part it points at

- **Class:** contradiction
- **Severity:** low
- **Where and quotes:**
  - Part 04 § 4.6: "The header of `nodes/note_findings.md` is the one in part 01 § 7.6." Part 01 § 7.6 gives
    a header and no file name; nothing in part 01 is called `note_findings`.
  - Part 02 § 2.6: "the `referral_letter` input of § 2.3 gives its text as block Markdown ... `"ocr":
    false`". Part 01 § 5.3 has an input of the same id, "A `document` input whose text is read as block
    Markdown", with `"ocr": true`, and part 02 § 2.3's own has `"extract": null`. Three shapes share one id.
  - Part 01 § 12.1 cites "part 06 § 11.2" for "The author writes `prompt.markers` although it has no effect
    on a classifier". Part 06 § 11.2 is the `sentence` member of a node; the classifier's settings are
    part 06 § 13.4.
- **Why it is a fault:** Each sends the reader to a place that does not hold what is promised. None changes
  a rule.
- **What would settle it:** corrections.
- **Confidence:** sure of the quotes.

### F13. `index.md` stops at R95; R96 and R97 exist and three parts state them

- **Class:** stale
- **Severity:** low
- **Where:** `index.md`, "How far to trust this draft"; `design-rulings.md`, R96 and R97; parts 02 § 6.3,
  03 § 3.1 and 07 § 11.
- **Quotes:**
  - `index.md`: "**R86 to R95 followed, also that day:** four points on timing (R86 to R89) ... and the
    pairing round, which ruled the operations `pair` and `join` (R90 to R95)."
  - R96: "The answer to an email with an attachment that matches no input never writes the file's name".
    R97: "A `join` names its two folders as plain reference strings".
- **Why it is a fault:** The index is the list of what the parts state. It does not say that R96 and R97
  were ruled, nor that the parts were revised for them. F1 is a place where that revision is half done.
- **What would settle it:** a correction of `index.md`, and of the opening of part 10 § 1, which also stops
  at R95.
- **Confidence:** sure.

## The five that matter most

1. **F1.** The email-door example sends the file's name back to the sender, against R96. Patient data.
2. **F2.** Three examples, one in the reference part, read a body node by a path the scope rule refuses.
3. **F4.** Part 08 names leaves inside a list; R2 and R34 say a list is one leaf. Two leaf sets for one
   format.
4. **F5.** R77's stated ground, "a part's text is a file in its node's folder", is false in this design, so
   the limit on a macro's `classifier` rests on nothing stated.
5. **F3 and F9 together.** Part 08 lags the rulings of 2026-12-22 in at least two places (the call limit,
   `requires.operations`). It is the part a builder of the record and of `resolve.json` reads first.

## The design as a whole

- Part 01 does hold the member shapes, and parts 02 to 07 follow it closely. The examples were kept in
  step by script, and it shows. The drift is in parts 08 and 10, and in prose reasons, not in JSON keys.
- Part 01 is not the reference for three kinds of name that other parts define: the built-in and catalogue
  formats and their members (part 02, part 04 § 4.3), the read paths beyond `.value`, `.content` and
  `.title` (part 03 § 3.1: `.items`, `.state`, `.passes`, `.stopped`, `.history`, `item.parent`,
  `item.nodes`), and the record's values (part 08). The index's claim "every name and shape" is wider than
  the part.
- Each rule is stated three or four times (parts 01, 04 and 06 on a macro's `classifier`; parts 01, 02 and
  09 on `extract`). Every late ruling must then be applied in each place, and F1, F3 and F9 are what
  happens when one place is missed.
- Part 10 mixes current status and old question text in one cell ("Answered ... Was: Decide ..."). Rows
  E82, E88 and E91 show that the two halves can disagree. A status column would make this checkable.
- The parts' own last sections and part 10 agree on the other sixteen entries still open; I checked each
  against the item it cites.
