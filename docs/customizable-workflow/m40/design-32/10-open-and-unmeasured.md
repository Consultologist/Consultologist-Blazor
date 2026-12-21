# 10. Open and unmeasured

This part is the register of everything the design of 32 leaves open. It adds no rule and answers
no question. It was made by reading the last section of each of parts 01 to 09 ("Not ruled, and
left to the plans") in full, with enough of each part's body to understand a short line, and by
merging the items that several parts state in different words into one entry. Each entry names
every part and section where it appears. It holds 243 entries: 130 decisions for the owner
(§ 1), 58 items left to a plan (§ 2), 45 things to measure or to check (§ 3), 6 things
owed to the owner by an earlier ruling (§ 4) and 4 disagreements with the reference part or
between two parts (§ 5). § 6 gives the counts again, and the ten entries most likely to block a
build plan.

How to read an entry:

- **An id is stable inside this part only:** D for a decision, L for a plan item, M for a
  measurement or a check, O for something owed, X for a disagreement between parts.
- **"Where" names the part, the section and the item,** as "04 § 13.1 (5)": part 04, § 13.1,
  item 5. A section with no item number is a list of bullets, or the part's body.
- **Quotes of the notes are copied from the parts,** with the notes file and the lines the parts
  give. This part did not re-read the notes.
- **An entry is in one group only.** Where a decision would be settled by a measurement, or a
  plan item hides a question, the entry says so and points to the other entry.
- **"May be a plan matter"** marks a decision that a slice's plan could perhaps settle without
  the owner. No note says so, and it is listed as a decision for that reason.
- **Nothing here is resolved.** No entry proposes an answer.

## 1. Decisions for the owner

These are the questions a builder would otherwise have to guess, where the guess changes what an
author, a clinician or the record sees.

### 1.1 Contradictions between two texts both in force

Each entry quotes both texts. Where a part says that one side is not a ruling, or that a later
ruling probably wins, the entry says so; the part did not treat the point as settled.

**D1. Decide the form of `expect.reproducible` on a node whose format is an object,
a classifier and a nested format included.**

- `producers.md`, lines 830 to 832: "On a node whose format is an object it is an object naming
  every leaf with `true` or `false`, for example `{ "answer": true, "reason": false }`; otherwise
  it is a bare `true` or `false`."
- `package-questions.md`, line 68, in P2's example of a `judgement` classifier:
  `"expect":    { "reproducible": false }`. `migration-round.md`, A11 (line 97), still writes
  "Per-leaf `expect.reproducible` on an agent node with an object format".
- **Also open:** how the object names a leaf inside a nested object or a list of objects (a
  findings list, a check loop's list of `check_result`), and so the form on a `detect` node.
- **Why:** the author writes this member on every `agent` and `detect` node and the formatter
  writes it everywhere else; its form decides which leaves a rerun compares. See X2
  for how the parts' own examples differ.
- **Where:** 01 § 20.1 (3), 01 § 20.2 (1), 04 § 13.1 (11), 04 § 13.2 (3), 06 § 21.1 (10), 06
  § 21.2 (the note under the list), 07 § 13.1 (6); body 01 §§ 6.4, 7.6 and 12.1, 04 § 8.1, 06
  § 13.6.

**D2. Decide what `extract.format` names on a `document` or `image` input.**

- `package-questions.md`, lines 129 and 130: "**P15. `extract.format` always names the input's
  own format, whatever it is,** as in `{ "format": "transcript", "ocr": false }` on a `transcript`
  input or the rows' format on a list of rows."
- `input-kinds.md`, lines 69 and 70: "**A `document` extracts to `markdown_block`** through the
  converter, or to `plaintext`. An **`image`** may set `extract` with `format: plaintext`, which
  gives its OCR text as `.content`."
- **Why:** a `document` input's own format is not a text format, so P15 read literally gives no
  text to extract to. Parts 01 and 02 state P15 and give no example of `extract` on a file input.
- **Where:** 01 § 20.2 (2), 02 § 8.2 (1); body 01 § 5.3, 02 § 2.6.

**D3. Decide what `source.extract` and `source.channel` hold on an input the
migration turns into a `transcript` input, or takes the `image` channel from.**

- `package-questions.md`, lines 129 and 130 (P15): `{ "format": "transcript", "ocr": false }` on a
  `transcript` input; part 09 reads P15 as requiring `false` where no page is read.
- `input-kinds.md` (the migration sentence; the parts give no line) writes `extract` on text
  inputs, with `ocr: true`. `migration-round.md`, A11, writes `null` on an input that is not text.
- **Also open:** the channel value left when `image` or `transcript` is gone. `names.md` reports
  that every fixture input writes `channel: null`, a count made on `migrated/` alone.
- **Why:** three texts give three values for one member of every migrated transcript input, and
  the value decides whether a scanned transcript is read by OCR.
- **Where:** 02 § 8.1 (17), 09 § 14.1 (11); body 09 § 4.4, steps 33a to 34.

**D4. Decide whether an input may have the inline Markdown format.**

- 31 part 02 § 8.1, lines 759 and 760: "**Any format may be an input's,** since formats are pure
  shape (§ 1.3), **except** `markdown_inline` (no widget, and an inline fragment is not something
  a clinician submits)".
- `package-questions.md`, lines 132 and 133 (P16): "An inline-Markdown input is refused an
  `extract`: a document cannot become one line of inline Markdown."
- **Why:** P16 reads as if such an input can exist and no ruling lifts 31's refusal, so publish
  either refuses the input or refuses only its `extract`. `audit.md` counts no such input in the
  fixtures.
- **Where:** 01 § 20.2 (4), 02 § 8.2 (2).

**D5. Decide whether `ambient_note` may sit on a list of a text format.**

- 31 part 02 § 8.3 allows it (the part gives no quote).
- `package-questions.md`, P11, says "a text input".
- **Why:** an author with a list input either keeps the channel or is refused at publish.
- **Where:** 02 § 8.1 (13).

**D6. Decide whether the camelCase field names of the new catalogue formats stay.**

- `input-kinds.md`, lines 31 and 32: "Each is a closed object of `mediaType`, `size` and
  `sha256`"; and line 159: "`startMs`, `endMs` | integer or `null`".
- `names.md`, lines 99 and 100: "**The two catalogue fields become `is_snomed_concept` and
  `is_active`** (#1523), and the checker's exemption is removed."; and lines 102 and 103: "a
  value, and every name an author chooses (ids, field names), is snake_case."
- **Why:** the names round is later and removes the exemption, but no ruling renames `mediaType`,
  `startMs` or `endMs`; an author reads these names in rules and templates. Parts 01 and 02 keep
  the camelCase names.
- **Where:** 02 § 8.2 (3).

**D7. Confirm that audio fills a `transcript` input, against the kinds table.**

- `input-kinds.md`, line 20: "**Stay outside the engine:** no audio or video input type."
- `package-questions.md`, lines 140 and 141 (P18): "audio fills a `transcript` input when
  speech-to-text is set up".
- **Why:** P18 is later and is what part 02 states, but the kinds table carries no pointer to it,
  so the two texts still read as opposed.
- **Where:** 02 § 8.2 (4).

**D8. Decide how a `detect` node names the text it reads, what a `with` value may be
on a `detect` or `retrieve` node, and whether the body of either must be empty.**

- `producers.md`, lines 388 and 389: `"findings": { "kind": "detect", "producer": "detected",
  "format": "clinical_findings", "text": "note" }`, under "member names illustrative".
- `names.md`, G20 (lines 262 to 264): "A `detect` node passes its arguments in `with`, as `call`
  and `retrieve` do, checked against what the detector's catalogue entry declares."
- **Why:** G20 is later but does not say the text is one of the arguments. Part 01 shows it in
  `with` and marks it as not ruled, so the header of every `detect` node rests on a guess.
- **Where:** 01 § 20.1 (5, 6), 01 § 20.2 (5), 04 § 13.1 (6), 04 § 13.2 (6), 06 § 21.1 (19); body
  01 § 7.6, 04 §§ 4.2 and 5.1.

**D9. Decide the names of the health text detector's entry and of the findings
format.**

- `producers.md`, lines 388 and 393: `"format": "clinical_findings"` and
  `"detected": { "name": "text-analytics-health", "version": 1 }`.
- `producers.md`, line 1183: `{ "kind": "detect", … "using": "health-text", "format":
  "health_findings" }`.
- **Why:** both are examples and neither is a ruling on a name. Parts 01 and 04 use the later
  pair in snake_case (`health_text`, `health_findings`); an author writes both names.
- **Where:** 01 § 20.1 (17), 01 § 20.2 (3), 02 § 8.1 (7), 04 § 13.2 (5); body 04 § 4.3.

**D10. Decide whether the output of a `detect` or a `retrieve` node is model-derived.**

- 31 part 02 § 1.2, lines 74 and 75: model-derived "starts at the output of every node whose
  `producer` isn't `computed`".
- `producers.md`, lines 526 and 527, of a `retrieve` node: "The value is exactly what the service
  returned, and no model made it."
- **Why:** `reconciliation.md`, point 18, says the 31 rule needs rewriting in a round, and no
  round did. The flag flows to every reader and to `expect.reads`; part 01's examples write
  `"model": true` on both kinds and mark it as not ruled.
- **Where:** 01 § 20.1 (7), 04 § 13.2 (4); body 01 §§ 7.6 and 7.7.

**D11. Decide whether a classifier's format must still be flat apart from `evidence`.**

- `producers.md`, lines 885 and 886 (round 8): "a flat object (its members are leaves, none an
  object or a list)".
- `package-questions.md`, lines 29 to 31 (P1), restates the definition without the word and says
  it "amends round 8's definition".
- **Why:** it decides which package formats publish accepts on a classifier.
- **Where:** 04 § 13.1 (9); body 04 § 7.1.

**D12. Decide whether `reduce` and `item.accumulator` are in 32.**

- `producers.md`, line 501: "**32 also accepts `reduce`, `merge` and `missing_some`.**"
- `producers.md`, lines 1151 and 1152 (round 10): "`reduce` and `item.accumulator` go in only if
  they pass it, and otherwise move to an issue."
- **Why:** round 10 is later and conditional, and no note records the result of its type-check
  test. Running the test would settle it; part 03 describes `reduce` as conditional.
- **Where:** 03 § 15.2 (1), 03 § 15.3; body 03 § 4.4.

**D13. Decide the line ending `transcript_text` writes between turns.**

- `input-kinds.md`, lines 169 to 171: "returning `plaintext`: one `Speaker: text` line per turn,
  the same bytes the engine writes today. The exact name is confirmed when the spec text is
  written."
- `quick-rulings.md`, line 49: "**One form and one hash throughout:** stored package files, text
  inside a run, and delivered text."
- **Why:** the engine writes `\n` between lines today, and the dated pointer in `input-kinds.md`
  does not speak of the line ending. The bytes reach a prompt and every hash made from it.
- **Where:** 03 § 15.2 (2); body 03 § 4.5.

**D14. Decide what a per-item condition may read when publish derives a `some` gate.**

- `gates.md`, lines 61 and 62: "Where the per-item condition reads only the item and values
  outside the loop, publish derives the gate with `some` over the loop's own list."
- `producers.md`, line 756: "A list operation's `item` has `.value` only, and `.accumulator` in
  `reduce`."
- **Why:** a per-item condition may read `item.id` or `item.content` (31 part 04 § 5.4 has one
  on `item.id`), which a `some` rule cannot name; publish then cannot derive the gate as written.
- **Where:** 05 § 11.2 (1); body 05 § 7.4.

**D15. Decide whether the agent making a hand edit in the migration may write
`alwaysRun` with its own reason.**

- `gates.md`, lines 66 to 68: "a node member with a required reason, allowed only where publish
  cannot derive a gate, refused anywhere else, never written by the engine or a migration".
- `migration-round.md`, lines 105 and 106: "A node with no derivable gate, and a gate over the
  size bound, are hand edits." With A10 (line 80): "The agent making a hand edit chooses freely
  and records it in the notice".
- **Why:** if the agent may not write it, the agent must restructure the package, and the author
  gets a different package.
- **Where:** 05 § 11.2 (2), 09 § 14.1 (7).

**D16. Decide whether a loop's `.content` still writes a `## <item name>` heading
over each item.**

- 31 part 04 § 2.5: "the standard rendering (`## <item name>`, then the item's text, joined by
  blank lines)".
- `names.md`, lines 395 and 396: "These names are for the rail, progress, History and the record.
  A heading in a document is assembled by a node."
- **Why:** the heading is text a clinician reads in a delivered note, and item names now come
  from `title` or a position.
- **Where:** 05 § 11.1 (1), 05 § 11.2 (4), 06 § 21.1 (16); body 05 § 2.5, 06 § 15.

**D17. Decide the gate of a generated classifier whose macro is placed inside a part,
or sits in a folder with an `if`.**

- `gates.md`, lines 111 and 112: "Its gate is the macro's `if` and the placing node's gate; inside
  a loop it runs once for each item."
- `placements.md`, line 41: "**A nested part or macro is offered only when every `if` above it
  holds.**"
- **Why:** `package-questions.md`, lines 40 and 41 (P4), settles it for a macro inside another
  macro's instruction only. For a macro placed only inside a part whose `if` is false, the first
  text has the question asked, and paid for, and the second has the macro not offered whatever
  the answer.
- **Where:** 05 § 11.1 (19), 06 § 21.2 (1); body 05 § 7.10, 06 § 10.1.

**D18. Decide where the guard for a value that can be `null` sits when a macro's
question reads it.**

- `producers.md`, line 908: "**A value that can be `null` needs a guard in the node's own `if`.**"
- `package-questions.md`, lines 33 to 35 (P2): "`question` moves inside it, beside `using`,
  `onInvalid`, `onFailure` and `expect`."
- **Why:** `gates.md`, line 95, makes round 8's rules hold for a macro's question, but the
  `classifier` struct has no `if`; the guard is either the macro's `if` or the placing node's
  gate, and publish must refuse the other.
- **Where:** 06 § 21.2 (2); body 06 § 13.3.

**D19. Confirm that a placement inside a template `if` or `for` stays refused.**

- `placements.md`, lines 26 to 28: "the `if` is decided once, but the text can render differently
  at each place (inside a template loop it can read the item), and there is nowhere to put a
  second rendering."
- 31 part 05 § 2.6 (line 242): "`{{ x }}` inside an `if` or a `for` | refused (A07-009): a
  placement's decision is recorded once".
- **Why:** the first is a statement of fact in a round's notes, not a ruling, and reads as if
  such a placement can exist. Part 06 keeps 31's refusal, which also keeps every placement's
  number fixed.
- **Where:** 06 § 21.2 (3); body 06 § 2.5.

**D20. Decide whether a copy is one kind of delivery or an event kind of its own.**

- `review-delivery.md`, lines 59 and 60: "**A copy is recorded** as a delivery of kind "copy":
  who, when, and the hash of the copied text."
- `names.md`, lines 80 and 81: "**The log after the seal is the record's `events`,** with the
  kinds `release`, `delivery`, `copy` and `copy_partial`".
- **Why:** it decides whether a copy is also listed among a deliverable's deliveries, which
  History shows. Part 07 writes the entry's kind as `copy`.
- **Where:** 07 § 13.2 (1); body 07 § 7.

**D21. Decide whether an object-format deliverable can be empty, and what `onEmpty`
does on one.**

- 31 part 06, lines 534 and 535: "**An object-format deliverable is never empty** …: its canonical
  JSON is never blank, so `whenEmpty` has no effect there, but is still written".
- `package-questions.md`, lines 224 and 225: "**P32. An object is empty when every member is
  `null`, blank text or an empty list.** A boolean, number or choice is never empty".
- **Why:** P32 answers a question about node replies and does not name deliverables. The answer
  decides whether such a deliverable is released, held or failed.
- **Where:** 07 § 13.1 (9), 07 § 13.2 (2); body 07 § 2.5.

**D22. Decide how the items of a check loop are named now that `itemLabel` is gone.**

- 31 part 06, lines 165 to 167: "**Check items are named with `"itemLabel": "label"`** …: the
  `.items` element's own `label`, which carries the production item's name".
- `names.md`, lines 468 to 470 (H30): "an item is named by its own `title` when it is a file that
  has one, and by the loop's `title` and its position otherwise. No field is copied into a name".
- **Why:** read literally, H30 names a check's items by position and not by the production item
  they check; the name is what a clinician sees beside a failed check.
- **Where:** 07 § 13.1 (5), 07 § 13.2 (3); body 07 § 1.4.

**D23. Decide how much History work Milestone 40 builds.**

- `producers.md`, lines 821 and 822: "It is shown read-only: in History in Milestone 40, in the
  Editor in Milestone 41." With line 848: "the kept values and per-leaf hashes on the row, and
  History's line."
- `review-delivery.md`, lines 70 to 72: "Web work in Milestone 40 is the smallest that lets a
  release be tried on dev: a Release button with its reason, the Copy button calling the Api, and
  the log shown in History. Every other screen waits for Milestone 41."
- **Why:** `package-questions.md`, lines 255 to 257, treats the question as closed, but the later
  ruling may speak only of the review round's screens. See X3 for how parts 07 and 08
  state it.
- **Where:** 08 § 15.2 (1); body 08 § 11, 07 § 10.

**D24. Decide whether the log after the seal sits beside the record or inside it.**

- `review-delivery.md`, line 61: "Events after the seal go into a log beside the sealed record."
- `names.md`, line 80: "The log after the seal is the record's `events`".
- **Why:** the sealed document is hashed once, so `events` cannot be inside the hashed bytes, and
  no ruling says where it is stored or served. Parts 07 and 08 write "beside the sealed record"
  and use the name `events`. It may be a plan matter: the log's storage is slice 5's (L29).
- **Where:** 08 § 15.2 (2); body 08 § 9.3, 07 § 8.

**D25. Decide the number of 32's one record storage version, and the changes to
the provenance contract that go with it.**

- `names.md`, lines 266 and 267: "This changes the record's stored form, so slice 5 has a new
  storage version."
- `plan-01-scaffold.md`, line 64: "A 32 job is stored as record storage 12".
- `reconciliation.md`, lines 126 and 127: "A `detector` member and new kind words make it storage
  13".
- **Why:** P37 settles that there is one version and D5 holds for the scaffold only; the number
  is what every reader of a record switches on. It may be a plan matter.
- **Where:** 08 § 15.1 (2), 08 § 15.2 (3); body 08 § 1.2.

**D26. Decide whether naming a new format file, and rewording a marker instruction,
are hand edits that make publish refuse until they are done.**

- `formats.md`, lines 42 to 45: "The agent doing the migration work uses its judgement to name
  each file, and the author may change the name afterwards (the owner: speed over a hand edit;
  complete exactness is not needed at this time). Each name is reported as a notice."
- `migration-round.md`, lines 47 to 50 (A1): "one rewriter that does every mechanical step, writes
  a notice for each thing it cannot decide, and leaves publish refusing until an agent has made
  each hand edit. Each ruled 'the agent doing the migration decides' is such a hand edit."
- **Why:** A1 is later, so part 09 marks step 35 a hand edit, but both edits leave a valid
  package, and nothing says what makes publish refuse. The same doubt holds for step 49
  (`macros-round.md`, M16). See M25 for how many headers the step reaches.
- **Where:** 09 § 14.1 (3), 09 § 14.2 (1); body 09 § 4.4.

**D27. Confirm that the migration's `using` and `question` steps, and #1474, are built
in the slices that change the format and not in slice 6.**

- `triage.md`, line 47, lists under slice 6: "the migration's `using` and `question` steps".
- `migration-round.md`, lines 112 and 113 (A15): "Each slice adds its own steps to the rewriter
  as it changes the format".
- **Why:** A15 is later, so part 09 puts the steps in slices 2, 3 and 4, but the row in
  `triage.md` was not changed. #1474 is placed in slice 6 "with the migration" by `triage.md` and
  `quick-rulings.md` (line 43), and is a regrouping under A16.
- **Where:** 09 § 14.2 (2); body 09 §§ 4.5 and 9.3.

**D28. Decide when #1450, the retiring of 31, starts.**

- `triage.md`, lines 124 and 125: "It starts once slice 6 has 32 in production with every package
  and pin migrated".
- `migration-round.md`, lines 74 and 75 (A8): "only the public packages and the fixtures are
  migrated. Any other account's package stays at 31 until 31 is retired".
- **Why:** A8 is later, so the old start condition can never be met, and no ruling restates it.
  The start decides when an account package that was not migrated stops running.
- **Where:** 09 § 14.2 (3); body 09 § 12.

### 1.2 Patient data that leaves the engine, or is kept

The first two entries are also contradictions, and quote both texts.

**D29. Decide what a retry message says after a quote fails its check.**

- `producers.md`, lines 85 to 87: "When the exact match fails, the engine finds the nearest
  passage and records where the quote differs; the retry message carries that."
- 31 part 05 § 8.6, lines 846 and 847: "**A retry message never quotes the reply** …: a `retry`
  sends fixed engine text naming each macro and what was wrong, since the reply may hold patient
  text."
- **Why:** `reconciliation.md`, point 20, says the first "must fit" the second and gives no way.
  A message that carries where the quote differs can carry patient text back to the model and
  into what is kept of the attempt.
- **Where:** 04 § 13.2 (1); body 04 §§ 2.3 and 10.2.

**D30. Decide how a `retrieve` node searches by term on a service whose route carries
the term in the address.**

- `producers.md`, lines 649 to 651: "**An argument that can hold patient text is sent in the
  request body, never in the address,** … A search by term is such a case".
- `producers.md`, lines 1125 and 1126, and line 1236: "`browser/{branch}/descriptions?term=…`
  searches every description" and "The `lookup` step can be one request on the descriptions
  route, with a language filter."
- **Why:** the route found for the first service puts the term, which can be patient text, in an
  address that servers and proxies log.
- **Where:** 04 § 13.2 (2); body 04 § 5.3.

| Id | The decision | Why it matters | Where |
|---|---|---|---|
| D31 | Decide how a narrowing writes `x-patientData`, how it marks a leaf inside a named object format, and whether the mark is part of `typeHash` or `formatHash`. | The mark decides which values are kept for life; the notes give no written example. | 02 § 8.1 (4); body 02 § 1.7 |
| D32 | Decide whether the built-in `check_result` marks `passed` and `total` with `"x-patientData": false`. | 31 keeps both for life. At 32 a number leaf is patient data by default, and its value is dropped after seven days unless the format marks it. | 07 § 13.1 (3); body 07 § 1.3 |
| D33 | Decide how long a classifier's rendered question is kept. | A question may place only package text and kept leaves; no ruling says whether that makes the rendered text a kept value. | 08 § 15.1 (13); body 08 § 5.6 |
| D34 | Decide how a kept leaf inside a list is recorded. | It decides which values of a list of objects stay on the record for life. May be a plan matter: the per-leaf entries' names are slice 5's (L27). | 08 § 15.1 (18); body 08 § 7.3 |
| D35 | Decide whether a release changes how long the released text is kept. | A blocked deliverable's text is dropped after seven days with its hash kept; nothing says whether a release changes that. | 08 § 15.1 (21); body 08 § 9.3 |
| D36 | Decide what a log entry holds when the account has no email. | Ruling 13 of `review-delivery.md` says each entry holds the account's email; the code allows it to be absent, and the entry is the proof of who released or copied. | 07 § 13.1 (24), 07 § 13.3, 08 § 15.1 (21) |
| D37 | Decide who may copy a note besides the job's owner. | A copy takes clinical text out of the app, and the log records who did it. | 07 § 13.1 (23); body 07 § 7 |

### 1.3 Formats and inputs

| Id | The decision | Why it matters | Where |
|---|---|---|---|
| D38 | Decide the name, the type and the nullability of the manifest's locale member. | Every manifest carries it, the migration writes it in slice 1, and the parts write no example of it. | 01 § 20.1 (1), 06 § 21.1 (12); body 01 § 4, 02 § 2.9 |
| D39 | Decide what the locale reaches: whether a rule or a template may read `run.locale` and its type; whether `cat` still writes a number in the invariant culture; which built-ins and patterns depend on it; case mapping; and whether a test's `run` gains `locale`. | The same package gives different text in two locales, or does not, by these answers. | 01 § 20.1 (11), 03 § 15.1 (9, 10), 06 § 21.1 (12); body 03 §§ 3.1 and 8, 06 § 2.6 |
| D40 | Decide whether a package may define a scalar format other than an enum file. | Publish either accepts or refuses such a format file. | 02 § 8.1 (1); body 02 § 1.2 |
| D41 | Decide the id of the format dialect at 32, and whether the rewriter rewrites each format file's `$schema`. | Every format file states it. The scaffold keeps 31's id, 32 changes the dialect, and parts 01 and 02 write 31's id in their examples. | 01 § 20.1 (12), 02 § 8.1 (2), 09 § 14.1 (16); body 01 § 14.1, 02 § 1.3 |
| D42 | Decide the name and the members of the registry file of keywords beside a `$ref`, and what the registry's `markdown` format file holds. | An author reads it to know what a narrowing may write; "there is no bare `markdown` whose own description could be sent". May be a plan matter. | 01 § 20.1 (13), 02 § 8.1 (2); body 01 § 1.3 |
| D43 | Decide what counts as a "field" for the required `title`: an array's `items` schema and an entry of `$defs`. | Publish refuses a format file with a missing `title`; the notes mention only a property. | 02 § 8.1 (3); body 02 § 1.8 |
| D44 | Decide how `x-evidence` and `x-patientData` are shown in a type string. | The type string is what an author and the record read; braces are shown only for `x-layout` and the `mediaType` list. | 02 § 8.1 (5); body 02 § 1.4 |
| D45 | Decide the stored type of the `evidence` format's `source` member, and how a read is spelled in it. | The model is sent the reads as a closed list and must answer with one. Round 2 writes `"input.consult_draft"`; round 9 says only "as `resolve.json` lists them". | 02 § 8.1 (6), 04 § 13.1 (2); body 02 § 1.6, 04 § 2.3 |
| D46 | Decide the rules of `transcript_text`: its confirmed name; its answer on `null`; the line for a turn with no speaker; whether it is allowed outside a `computed` node; and whether it is versioned and listed in `requires.operations`. | The migration adds a node that calls it to every package with a transcript input. Its line ending is D13. | 02 § 8.1 (7), 03 § 15.1 (3), 09 § 14.1 (12); body 03 § 4.5, 02 § 4 |
| D47 | Decide the exact media-type strings of the `document` and `image` formats, and whether TIFF can be an `image` value and not only a scan for extraction. | A file of another type is refused at the door. The notes name PDF, DOCX, JPEG and PNG and write only `application/pdf`. | 02 § 8.1 (8); body 02 §§ 2.3 and 2.7 |
| D48 | Decide what a `rendered` node, a deliverable or a rule gets from a `.value` read of a file. | The notes say what a prompt gets and nothing else. | 02 § 8.1 (9); body 02 § 2.3 |
| D49 | Decide what `ocr: false` means on an `image` input, where it would refuse every file, and whether a list of `document` or `image` may carry a `default`. | Publish must accept or refuse both; P19 names only the two formats. | 02 § 8.1 (10); body 02 §§ 2.4 and 2.6 |
| D50 | Decide whether a text input with `"extract": null` still takes an earlier run's deliverable. | A text-format list "with `extract`" takes typed text, documents and earlier runs' deliverables; nothing is said for an input without it. | 02 § 8.1 (11); body 02 § 2.8 |
| D51 | Decide how the spreadsheet door matches a column to an input whose `title` is `""`. | Headers match `title`s, and a `title` may be empty. | 02 § 8.1 (12); body 02 § 5 |
| D52 | Decide what `WorkflowPackages/Current` does at 32, beyond serving the default. | A client reads it to fill Create. | 02 § 8.1 (14); body 02 § 6.2 |
| D53 | Decide the email door's detail: how an attachment's name is matched to an input id; whether one unnamed attachment refuses the whole message or only that file; and whether a `document`, `image`, `transcript` or rows input is treated differently from a text input. | A sender's email either starts a job or is answered with a refusal. | 02 § 8.1 (15); body 02 § 6.3 |
| D54 | Decide the converter's output for each element of a DOCX (links, footnotes, emphasis, a picture, text boxes, tracked changes), and what "the characters written" are for an equation. | It is the text a model reads in place of the document. May be a plan matter: the notes say it "reads everything" and is pinned by golden files. | 02 § 8.1 (16); body 02 § 3.2 |
| D55 | Decide whether a lone `\r` in a package file is refused, as at 31, or converted. | Under the line-ending switch every stored file is `\r\n`; an import either fails or is changed silently. | 01 § 20.1 (18), 06 § 21.1 (14); body 01 § 1.1, 06 § 16.4 |
| D56 | Decide whether `profile.json` carries a `title` at its top. | Every other file kind does, under the `title` rule. | 01 § 20.1 (14), 07 § 13.1 (13); body 01 § 15 |
| D57 | Decide whether `title`, `instruction` and `text` join the reserved ids, and whether the rewriter renames an id that becomes reserved. | At 32 a path reads `.title`, `.instruction` and `.text`, and a macro in a folder could be named `instruction`. 31's migration renamed reserved ids. | 01 § 20.1 (15), 06 § 21.1 (17), 09 § 14.1 (18); body 01 § 18.1 |

### 1.4 The rule language

The task's list of topics has no place for part 03's items, so they have one of their own.

| Id | The decision | Why it matters | Where |
|---|---|---|---|
| D58 | Decide which forms are refused on a `judgement` answer beyond `!== false`: `!== true`, `=== null`, `!== null`, a bare `!`, a bare read, and a read inside `and`, `or` or a list operation; and whether the refusal covers nullable booleans of other classifier formats. | At 32 the answer can be `null`, so each form left allowed can read "not answered" as "no". The two notes agree on `!== false` only; the migration has no side chosen for a bare `!`. | 03 § 15.1 (4), 03 § 15.2 (3), 09 § 14.1 (14); body 03 § 7, 09 § 4.9 |
| D59 | Decide the operands, the typing and the `null` answer of `missing_some`. | 32 accepts the operation and no ruling describes it. | 03 § 15.1 (5); body 03 § 4.4 |
| D60 | Decide what `reduce` gives on a `null` list, and `merge` with one `null` operand among several. | The `null` rules cover the other list operations; a gate built on these two can hold or not by the answer. | 03 § 15.1 (6); body 03 § 5.2 |
| D61 | Decide whether a rule may read a member of what `first` or `last` gives. | An author writes it to read one field of the last item. | 03 § 15.1 (7); body 03 § 4.3 |
| D62 | Decide whether `item.title` in a rule types as data or as text. | It decides which operations accept it. | 03 § 15.1 (8); body 03 § 3.2 |
| D63 | Decide whether list operations have bounds beyond the 1,000 nodes and the 32 levels. | Nothing limits the work one rule can do over a long list. | 03 § 15.1 (12); body 03 § 12 |
| D64 | Confirm the printed form of `first`, `last`, `reduce`, `merge`, `missing_some`, `transcript_text` and pairing. | They follow "every other operation" by 31's rule; no ruling restates it for them. May be a plan matter. | 03 § 15.1 (15) |
| D65 | Decide whether a rule that reads an extracted input, a transcript among them, is model-derived. | Part 03's example writes `dependsOn.model` as `false`; 31 starts the flag only at a node that is not `computed` and at a previous run's deliverable. | 03 § 15.1 (14); body 03 § 4.5 |

### 1.5 Nodes, producers and catalogues

| Id | The decision | Why it matters | Where |
|---|---|---|---|
| D66 | Decide the member names of an agent, a detector and a service catalogue entry, beyond `strictRejects`, `limits` and `retry`; how a release marks the one current version; whether an entry carries a `title`; and whether a service has one current version. | These entries replace `bindings.json`. Their member names "were never listed" (`names.md`, "Not re-read"), and every `using` resolves against them. | 01 § 20.1 (16), 01 § 20.3, 04 § 13.1 (5), 04 § 13.3; body 01 § 17, 04 § 3.4 |
| D67 | Decide which agents `agents/v32/` holds, which formats and producers each declares, and what becomes of `concept-extraction`. | An author can name only what the catalogue holds. | 04 § 13.1 (4); body 04 §§ 3.3 and 6 |
| D68 | Decide the findings format's members: the names of the codes list and the sentence number, the spelling of the enum values taken from the service, and the `length` of a span that crosses a line ending. | Rules and templates read these members, and offsets must point at the right characters. | 04 § 13.1 (7); body 04 §§ 4.3 and 4.4 |
| D69 | Decide the values a key of `expect.reads` may hold beyond `false`, on a node, a deliverable and a macro's `classifier`, and the refusal sentence. | It is the one guard an author writes that can stop a publish. | 01 § 20.1 (4), 04 § 13.1 (11), 06 § 21.1 (10), 07 § 13.1 (7); body 01 § 6.4, 04 § 8.2, 07 § 2.6 |
| D70 | Decide whether a value that is `null` as a whole is empty for `onEmpty`. | It decides whether a `null` reply is tried again, or fails the node. | 04 § 13.1 (12); body 04 § 10.3 |
| D71 | Decide how many calls an agent node may make when one reply is invalid and the next is empty. | Each `retry` "asks once more"; nothing says whether `onInvalid` and `onEmpty` share one second try. It sets cost and the row's retry numbers. | 04 § 13.1 (13) |
| D72 | Decide whether a 3xx answer to an `agent` call is `redirected` or, as at 31, has no kind and ends the job. | It decides whether the node's `onFailure` applies or the whole job ends (`reconciliation.md`, point 15). | 04 § 13.1 (14); body 04 § 11.1 |
| D73 | Decide whether a `detect` or `retrieve` call counts against the 500 agent calls of a job (`jobAgentCalls`) or has its own limit. | A job with many such calls is either refused or not. | 04 § 13.1 (15), 08 § 15.1 (10); body 08 § 5.3 |
| D74 | Decide what reads the order of the producer values. | The values are stated as ordered, and no rule uses the order. | 04 § 13.1 (1); body 04 § 2.1 |
| D75 | Decide whether `attention` stays a reserved producer word. | Round 10 names only `grounded` as reserved; the opening of `producers.md` says `detected` "replaces `attention`". | 04 § 13.1 (17) |
| D76 | Decide whether `alwaysRun.reason` is one string or an array of lines. | The reason is required and is shown in History. | 01 § 20.1 (2), 05 § 11.1 (20); body 01 § 6.3 |

### 1.6 Classifiers and macros

| Id | The decision | Why it matters | Where |
|---|---|---|---|
| D77 | Decide the settings of the classifier a macro generates: whether the `classifier` struct has `onEmpty`; its `prompt.format` and `prompt.markers`, which M10 requires "on every agent node"; and what a hand-wired classifier's `failIfEmpty` becomes when the migration moves it into a macro. | The generated node is a real agent node on the record, and the author has nowhere to write these members. `expect.reads` on it is D69; the form of `expect.reproducible` is D1; its id is L14. | 01 § 20.1 (9), 06 § 21.1 (10), 09 § 14.1 (5); body 01 § 12.1, 06 § 13.4 |
| D78 | Decide how a classifier's question is joined to the body, and its place relative to the marker sentence. | It is the text the model answers; its place has not been tried on a model (M2). | 04 § 13.1 (10); body 04 § 7.4 |
| D79 | Decide whether `item.title` may be placed in a classifier's question. | Round 8 allows "the `item` of a loop over a snippet folder" and predates H23. | 05 § 11.1 (6) |
| D80 | Decide whether a classifier's `body` may place a snippet with an `if`, and the refusal of a part or a macro in it. | Publish must accept or refuse each. | 06 § 21.1 (8); body 06 § 13.2 |
| D81 | Decide how a snippet placement is spelled in a question, and whether a placed snippet may have an `if`. | An author writes the placement by hand. | 06 § 21.1 (9); body 06 § 13.3 |
| D82 | Decide what the migration makes of a macro whose `if` reads more than one hand-wired classifier, one for each placing node. | A macro has one `classifier` struct, and gates ruling 14 speaks of one classifier (31 part 10 § 1.4, A10-078). | 09 § 14.1 (6) |
| D83 | Decide whether `profile.*` may be read in a classifier's `body`, a `question` and a marker `sentence`. | All three are sent to a model, so 31's rule "the clinician's details are not sent to a model" would refuse them; they are new places at 32 and no ruling lists them. | 07 § 13.1 (14); body 07 § 4 |
| D84 | Decide whether the block-read refusal applies on a Markdown prompt. | 31 says "a prompt and a part are not judged"; `formats.md` names only the warning and the hard-break rule. | 06 § 21.1 (15); body 06 § 16.3 |
| D85 | Decide the template dialect's version at 32. | `lock.json` records it. The scaffold keeps 31's ids; no ruling says what the numbered marker, the named placement forms and the locale do to the version. | 06 § 21.1 (18) |

### 1.7 Loops, functions and gates

| Id | The decision | Why it matters | Where |
|---|---|---|---|
| D86 | Decide what `.stopped`, `.passes` and `.history` give on a flow node skipped by its own `if`. | Every flow node may now be gated, and a reader of these members needs a value. | 05 § 11.1 (2); body 05 § 2.5 |
| D87 | Decide how the items of a loop over `.items` are named, and whether `item.title` there is the element's `title` or the loop's own name. | The names are shown on the rail, in progress, in History and on the record. Part 05 states it only as H30's sentence gives it. | 05 § 11.1 (3); body 05 § 3 |
| D88 | Decide how the loop's id and the position are written together for an unnamed item of a loop whose `title` is `""`. | It is the name a clinician sees for that item. | 05 § 11.1 (4); body 05 § 3 |
| D89 | Decide how a whole snippet folder is passed into a function: the argument's spelling, the parameter's format, and `item.content` inside such a loop. | P46 allows it and gives no shape; no fixture defines a function (M24). | 05 § 11.1 (7); body 05 § 6 |
| D90 | Decide whether a loop over a parameter that is passed a snippet folder counts as "a loop over a snippet folder". | M15's refusal and round 8's rule on `item` in a question both turn on it. | 05 § 11.1 (8) |
| D91 | Decide what a generated classifier's body may read inside a function's sealed scope. | The body is written in a macro file outside the function. | 05 § 11.1 (9); body 05 § 6 |
| D92 | Decide how a gate is derived for a node inside a function, and how a `call` counts as a reader. | Without it, nodes inside a function always run or never run. | 05 § 11.1 (10); body 05 § 6 |
| D93 | Decide whether `detect` and `retrieve` nodes are allowed inside a function. | No ruling speaks of them. | 05 § 11.1 (21); body 05 § 6 |
| D94 | Decide how the union format of an `if` or `case` is written where no inline schema is allowed. | Formats are "always named" at 32; the author needs a file or a form to write. | 05 § 11.1 (11); body 05 § 5.3 |
| D95 | Decide the gate for a reader inside nested loops, where the inner list is made for each outer item. | Ruling 9's `some` is over one list. | 05 § 11.1 (12); body 05 § 7.4 |
| D96 | Decide whether `alwaysRun` is allowed on a node whose gate is over the size bound. | Ruling 10 allows it "only where publish cannot derive a gate"; A12 lists "a node with no derivable gate, and a gate over the size bound" as two things. | 05 § 11.1 (13); body 05 § 7.7 |
| D97 | Name every case where publish cannot derive a gate. | The rulings name one, and `alwaysRun` is refused anywhere else. | 05 § 11.1 (14); body 05 § 7.6 |
| D98 | Decide what publish does with a node that nothing reads: refuse it, warn, or leave it with a gate that never holds. | #1547's title says such a node "doesn't run"; no ruling says what the author is told. | 05 § 11.1 (15) |
| D99 | Decide the publish note on calls in flight for a loop that always has a number. | 31 counts a `maxParallel: null` loop by its list's length or as unbounded (31 part 04 § 8). May be a plan matter. | 05 § 11.1 (22) |

### 1.8 Checks, deliverables and delivery

| Id | The decision | Why it matters | Where |
|---|---|---|---|
| D100 | Decide whether a check carries `alwaysRun` and `onEmpty`, and whether it is a root, as a deliverable is, or a reader with a derived gate and a skip reason of its own. | A check that is gated away blocks nothing, and one that always runs costs every job. H2 gives a check "the same structs as every node" and names only `expect` and `dependsOn`. | 01 § 20.1 (8), 05 § 11.1 (16), 07 § 13.1 (1, 2); body 01 § 10, 07 § 1.2 |
| D101 | Decide whether a list of `check_result` is a built-in format or a file in each package. | Every check loop names it, now that formats are always named. | 07 § 13.1 (4); body 07 § 1.4 |
| D102 | Decide where a deliverable's `onEmpty.sentence` is shown and recorded for `hold` and `fail`. | At 31 a held deliverable is recorded as *held: empty* and a failed one fails the job "naming the deliverable"; no ruling says which of those the sentence replaces. | 07 § 13.1 (8); body 07 § 2.5 |
| D103 | Decide whether Milestone 40 builds the account's kind-to-endpoint section. | 31 planned it together with the two channels (31 part 06 § 8), and P39 speaks of the channels only. | 07 § 13.1 (11); body 07 § 3.2 |
| D104 | Decide what the `email` kind sends when the folder does not list `pdf`. | It is what the recipient gets. The 31 design defines the `pdf` kind's message and its link-only fallback, and nothing for `email` alone. | 07 § 13.1 (12); body 07 § 3.2 |
| D105 | Decide whether a 31 job's PDF carries the job id in its footer. | PDFs are made in shared code, and P38 names only the copy, the log and release. The footer's place and wording are slice 5's (L31). | 07 § 13.1 (15) |
| D106 | Decide whether a release reason of only spaces is refused, and any limit on its length. | The reason is required and is the record of why a blocked note went out. | 07 § 13.1 (16) |
| D107 | Decide whether the retries, the window and the operator alert of an ordinary delivery apply to a release's delivery that fails, and whether the release can be tried again. | A clinician who released a note needs to know whether it went. | 07 § 13.1 (17); body 07 § 5.1 |
| D108 | Decide whether a released deliverable can be released again, or its release withdrawn. | Nothing says either; the log is append-only. | 07 § 13.1 (18) |
| D109 | Decide whether a blocked deliverable in a job that failed can be released. | A failed job delivers nothing (31 part 06 § 8), and ruling 11 does not name this case. | 07 § 13.1 (19) |
| D110 | Decide how "sent alone" is formed for a released deliverable where the folder's bundle is `zip`: a plain attachment, or an archive of one. | It is the file the recipient opens. | 07 § 13.1 (20) |
| D111 | Decide what the message after a release says, when the job has already sent "no document could be sent". | The recipient gets two messages about one job. | 07 § 13.1 (21) |
| D112 | Decide whether a manual copy of the whole text is a `copy` or a `copy_partial`. | The two kinds hash different text and read differently in the log. | 07 § 13.1 (23); body 07 § 7 |

### 1.9 The record

Nearly everything about the record's shape is left to slice 5's plan and is in § 2.5. Its storage
version's number is D25, the place of its log is D24, and what is kept is
in § 1.2.

| Id | The decision | Why it matters | Where |
|---|---|---|---|
| D113 | Decide the rerun comparison's open points: the `reason` values, where and when outcomes are stored, how the verdict is derived, a leaf expected `false`, and the member naming the earlier job and the door. | The verdict is what History tells a clinician about a rerun. May be a plan matter; the seed and History's line are L11 and L33. | 08 § 15.1 (22); body 08 § 10 |

### 1.10 The migration

| Id | The decision | Why it matters | Where |
|---|---|---|---|
| D114 | Decide where the migration's report is kept at 32, and what it holds beyond notices, hand edits and renames. | It is all the author sees of the migration. 31's report held `options`, counts and compared texts and was attached to the publish record; 32 compares nothing. | 09 § 14.1 (1); body 09 § 1.2 |
| D115 | Decide where a package's hand edits and the agent's choices are stored, for the fixtures and the public packages. | 31 kept `hand-edits/` and `options.json` beside each package; A10 says only "records it in the notice". The rewriter starts from a package with its hand edits laid over it. | 09 § 14.1 (2) |
| D116 | Decide what the rewriter writes in `question` before the hand edit (steps 47 and 52). | The package must refuse publish until the edit is made, and must still be a readable folder. | 09 § 14.1 (4) |
| D117 | Decide which notice step 56 writes for which `if`. | "A notice for each one it removes or leaves" (`gates.md`, ruling 7) does not say whether every `if` is meant or only the gates the 30-to-31 migration wrote, which the source does not mark. | 09 § 14.1 (8) |
| D118 | Decide the rule a macro's `if` becomes in step 32, and how the rewriter tells a macro-choice input from any other optional boolean. | "Their conditions become plain reads" has no example; a wrong guess changes which macros are offered. | 09 § 14.1 (9) |
| D119 | Decide whether the rewriter writes `email_body` on any input. | At 31 an email's body fills the input named `consult_draft`; P12 and P13 remove that rule, so without the channel a migrated package takes no body. | 09 § 14.1 (10) |
| D120 | Decide what step 29 does with two loops over one snippet folder whose `itemLabel`s name different fields. | One `title` for each folder item cannot serve both loops. | 09 § 14.1 (17) |
| D121 | Decide whether the rewrite of a read of an `.items` element's `label` is a step of its own. | No ruling names it; without it a migrated rule reads a member that no longer exists. May be a plan matter. | 09 § 14.1 (25) |
| D122 | Decide the id and the shape of the `computed` node step 34 adds. | The author finds a node they did not write, and the package's reads are pointed at it. May be a plan matter. | 09 § 14.1 (12) |
| D123 | Decide the map from 31's bindings to 32's catalogue entry names, for step 39. | The entries are written fresh with snake_case names (P33); the notes give examples only. It waits on D66. May be a plan matter. | 09 § 14.1 (13) |
| D124 | Decide whether the rewriter writes `\r\n`, or leaves it to intake. | It decides whether a migrated folder on disk is in the stored form. May be a plan matter. | 09 § 14.1 (15); body 09 § 4.1 |
| D125 | Decide the snapshot's rules: in which plan it is first regenerated, whether each later slice regenerates it when it changes results on purpose, and whether the three hand-rewritten packages get one. | The snapshot is what the fixtures' tests compare against. May be a plan matter. | 09 § 14.1 (19); body 09 § 4.10 |
| D126 | Decide when step 62, the rewriting by hand of the three packages that do not publish at 31, is done, and in which slice. | It needs O2, and the fixtures are raised to "32 so far" at every slice. May be a plan matter. | 09 § 14.1 (20) |
| D127 | Decide what the agent records after reading the run on dev, and who reads its record. | That reading is the whole proof of a migrated package beyond "it publishes at 32". | 09 § 14.1 (21); body 09 § 7 |
| D128 | Decide the bulk publish door: its route under `Operator/`, which packages it takes, whether it moves pins, what it records, what owners are told, and whether the owner approves each run. | At a model swap every package in use must be published again before it runs (P25). 31's republish path moved pins and told owners; no ruling says the 32 door does. | 09 § 14.1 (22); body 09 § 10.1 |
| D129 | Decide the switch beyond A19's four steps: the satellites, the go/no-go gate with its measured conditions, the production and operator pins, whether an account pinned to a public package moves when that package is published at 32, and what "the migration's last steps" in slice 6 are. | The switch is the one step that reaches every clinician. | 09 § 14.1 (23); body 09 §§ 9.3 and 11.2 |
| D130 | Decide when, how and by whom the owner of an account package is told that it stays at 31 and stops when 31 is retired. | Their package stops running on a date they did not choose. | 09 § 14.1 (24); body 09 §§ 2 and 12 |

## 2. Left to a slice's plan

The notes leave these to a plan on purpose. An entry sits under the plan the notes name. Two
groups are added to the eight the slices give, because the notes name them: the line-ending plan
(§ 2.9), and items left to every slice's plan, to the writing of the spec text, or to a later
milestone (§ 2.10).

### 2.1 Slice 1: files and the converter (#1605)

| Id | Left to the plan | Where |
|---|---|---|
| L1 | Which slice builds the narrowing mechanism: #1545 is listed in slice 2, and slice 1 uses it for the `mediaType` lists and `extract.format`. Settled when the converter plan is written (`triage.md`). | 02 § 8.4; body 09 § 4.4, step 36 |
| L2 | The refusal sentences for audio, email, DICOM and archives; for a transcript file on a text input; for an unnamed attachment; and for each file limit (`input-kinds.md`). | 02 § 8.4 |
| L3 | The Create page's widgets for files, how an agent declares the media types it accepts, and the limits' numbers, with their place in the header (`input-kinds.md`, § Open). | 02 § 8.4, 08 § 15.4 |
| L4 | The number of the new `effectiveInputHash` definition (`input-kinds.md`, § The converter). | 02 § 8.4, 08 § 15.4 |
| L5 | The extraction row: its key, its section and its member names; what happens to 31's `kind` and `extractor` on an input's header entry; how the per-account confidence gate is accounted for; and extraction limits, which are outside the header's ten (`reconciliation.md`, points 25, 26 and 28). The row ceiling is M20. | 02 § 8.4, 08 § 15.1 (4, 6), 08 § 15.4 |
| L6 | Where an extraction's pinned text sits in a test file when the input is also read as `.value`. | 01 § 20.1 (11), 02 § 8.4 |

### 2.2 Slice 2: producers, and the nodes that name what answers them (#1606)

| Id | Left to the plan | Where |
|---|---|---|
| L7 | The publish sentences for an inline schema and for a bare `markdown`; the migration's naming notices and its handling of one shape used by several inputs; how "always named" reads with a function's formats (`formats.md`, "Left to the plan"). | 02 § 8.4, 09 § 14.4 |
| L8 | The formatter: the script's name and arguments; the full list of what the stored form covers beyond the four rewrites and the derived members; its writing of the derived members; and which slice adds the rule rewrites, since the formatter is slice 2's and the operations are slice 3's (`package-questions.md`, P42; `producers.md`, round 11). | 03 § 15.1 (11), 03 § 15.4, 04 § 13.4, 09 § 14.4 |
| L9 | The startup check over the new catalogue files; `requires.features` and the closed `resolve.json` schema (`producers.md`, round 5). | 04 § 13.4, 08 § 15.4 |
| L10 | `resolve.json` and `lock.json`: what they show for a model; the `models` list beside `agents`; the `bindings` member; the name and shape of `leaves`; a generated entry's key; `documentVersion` and the schema's new entries; the stand-in's model entry (`producers.md`, round 11). The placement list is L36; the `features` spellings are L43. | 04 § 13.4, 08 § 15.1 (24), 08 § 15.4; body 08 § 12 |
| L11 | The seed's value and who sets it, and the shape of the publish note for a node with no fixed seed (`producers.md`, round 11, "Left to the plan"). | 04 § 13.1 (11), 04 § 13.4, 08 § 15.1 (22), 08 § 15.4 |
| L12 | The migration that writes `using` (`producers.md`, round 11, "Left to the plan"). | 09 § 14.4 |

### 2.3 Slice 3: the rule language and classifiers (#1607)

| Id | Left to the plan | Where |
|---|---|---|
| L13 | The checker, the printer's parser, the conformance vectors and `plainConverts` for the new operations; a conformance vector for each new `null` row (`producers.md`, round 6, "Left for the plan"). | 03 § 15.4 |

The pairing operation is also slice 3's, after the owner is asked; it is O1.

### 2.4 Slice 4: gates (#1608)

| Id | Left to the plan | Where |
|---|---|---|
| L14 | The generated classifier's id and row key (`gates.md`, ruling 15), and so its stub key in a test and what a macro row's `classifier` member holds for it. | 01 § 20.1 (10), 04 § 13.4, 05 § 11.4, 06 § 21.1 (10), 06 § 21.4, 08 § 15.1 (12), 08 § 15.4, 09 § 14.4 |
| L15 | How derived gates use `some` (`gates.md`, "Left to slice 4's plan"). See D14. | 03 § 15.4 |
| L16 | The statement that gates cannot prevent every unused call, a check that blocks a finished deliverable among its cases. | 05 § 11.4, 07 § 13.1 (28) |
| L17 | The other parts that change with gates: scheduling, the diagram, `requires`, the sentences, the in-package tests and the conformance cases. | 05 § 11.4, 09 § 14.4 |
| L18 | Round 8's conditions for combining, checked against macros with different `if`s, for the day the switch exists (`gates.md`, ruling 17). | 05 § 11.4, 06 § 21.1 (11), 06 § 21.4 |
| L19 | The tests #1547 lists, the `case` branch test among them. | 05 § 11.4 |
| L20 | `resolve.json`'s members for the gate and for where each part of it came from. The notes name no plan for this; it is put here with the gates. | 05 § 11.1 (17); body 05 § 7.8 |

The measurement of waiting for a gate is slice 4's too; it is M41.

### 2.5 Slice 5: record, review and delivery (#1609)

| Id | Left to the plan | Where |
|---|---|---|
| L21 | The record's member names and groups (`names.md`, H1): whether a row's `label` becomes `title`; whether the flags regroup as `dependsOn`; what a `for` row writes for `parallel` now that it is one integer; the deliverable row's and the delivery row's names. | 04 § 13.4, 05 § 11.4, 07 § 13.1 (26), 08 § 15.1 (1), 08 § 15.4 |
| L22 | The members of a loop's row, now that `maxParallel` and `itemLabel` are gone; `format` on a flow node's row; whether the row keeps `itemNameHash` and `positionName`, and 31's cap of 120 characters on a name; the member that holds the full chain of `for`s. | 05 § 11.1 (5), 05 § 11.4, 08 § 15.1 (7, 14, 17) |
| L23 | `skipReason` and `notNeededBy`: the shape of `notNeededBy`; their values on a row that ran; the value for a node in an untaken branch or skipped for one of 31's reasons; whether a derived gate's evaluation is a decision row; the decision site of an `if` flow node's `condition`. | 05 § 11.1 (18), 05 § 11.4, 08 § 15.1 (11); body 05 § 7.9, 08 § 5.4 |
| L24 | The row's `binding` object after `bindings.json` was removed, and the `detector` and `service` members. Two passages of `producers.md` differ: lines 429 to 431, "The record needs no rename. … A `detect` node's row has a `detector` member of the same shape"; lines 724 to 726, "What the row's `binding` holds after that is not ruled". | 04 § 13.1 (3), 08 § 15.1 (8), 08 § 15.2 (4), 08 § 15.4; body 04 § 3.2, 08 § 5.2 |
| L25 | The row's member names for the model entry, the service's report, the declared mark, the service and the edition; for evidence (round 2's names are "illustrative"); and for the two retry numbers, with how an `onEmpty` retry and an `onFailure` of `fail` are shown. | 04 § 13.4, 08 § 15.1 (8, 10, 15) |
| L26 | The member that holds a `retrieve` node's query on its row. | 04 § 13.1 (8), 08 § 15.1 (9); body 04 § 5.4 |
| L27 | Per-leaf entries: their member names; how an input's kept values and per-leaf hashes sit on its record (`patient-data.md`, "Left to slice 5's plan"). | 02 § 8.4, 08 § 15.1 (18, 19), 08 § 15.4 |
| L28 | Origins of a file read as `.value`, an email's body and a transcript file; the two default members' names, and whether "the door applied it" is an origin or a flag. | 08 § 15.1 (4, 5); body 08 §§ 3.2 and 3.3 |
| L29 | The log: where `events` is stored and served; its order under two events at once; its storage version; each entry's member names and the bytes its hash covers; what a `delivery` entry holds (`review-delivery.md`). | 07 § 13.1 (24), 08 § 15.1 (21), 08 § 15.4 |
| L30 | The hashed stages: what the plain-text projection is; where each hash sits in the record and what it is called; whether Copy copies the projection or the Markdown. | 07 § 13.1 (23, 25), 08 § 15.1 (20), 08 § 15.4 |
| L31 | The job id in the PDF footer: its place and wording. See D105. | 07 § 13.1 (15) |
| L32 | What an email sender is told when their deliverable is blocked, and after a release (`review-delivery.md`, "Left to slice 5's plan"). | 07 § 13.1 (22); body 07 § 11 |
| L33 | How History orders and draws rows of the new kinds, `detect` and `retrieve` among them, and History's line for the rerun comparison (`reconciliation.md`, point 24; `producers.md`, round 11). | 08 § 15.1 (22, 23), 08 § 15.4; body 08 § 11 |

### 2.6 The placements plan, first in slice 5

| Id | Left to the plan | Where |
|---|---|---|
| L34 | The scope of a placement's number: over one macro's placements, or over every macro placement of the node. | 06 § 21.1 (1), 06 § 21.4; body 06 § 8.3 |
| L35 | The engine's two marker sentences, word for word, and whether the order sentence is sent when exactly one placement is offered (`macros-round.md`, "Left to that plan"). | 01 § 20.3, 06 § 21.1 (2), 06 § 21.4, 09 § 14.4; body 06 § 11.2 |
| L36 | How `resolve.json` and the record show the marker sentence, and the shape of `resolve.json`'s placement list. | 06 § 21.1 (3), 06 § 21.4, 08 § 15.1 (16, 24), 08 § 15.4 |
| L37 | An author's `sentence`: the placement form of a snippet inside the string, and how more than one line is written. | 06 § 21.1 (4), 06 § 21.4; body 06 § 11.3 |
| L38 | The reply check's sentences for a missing or repeated numbered marker, and what the check says about a marker written without its number. | 06 § 21.1 (5), 06 § 21.4; body 06 § 12.3 |
| L39 | How a part's placements appear in the record, in `units`. | 06 § 21.1 (6), 06 § 21.4, 08 § 15.1 (16), 08 § 15.4 |
| L40 | The refusal sentences for a bare `macro.<id>` and a bare `part.<id>`. | 06 § 21.1 (7), 06 § 21.4 |
| L41 | `ordered` over numbered placements, as M14 defines it (`placements.md`, "Left to the plan"). | 06 § 21.4 |

The measurement of the numbered marker is this plan's too; it is M1.

### 2.7 Slice 6: names, migration and the production switch (#1610)

| Id | Left to the plan | Where |
|---|---|---|
| L42 | What a `while` does when it reaches `stop.max`. 31 part 04 § 3.2 says "reaching the bound is a named state: *"stopped at its bound of 3; the check never stopped holding"*; the run continues with the last pass's output"; `names.md`, lines 52 and 53, says "Not checked: … what a `while` does when it reaches its `max`", and leaves it to this plan (line 510). Part 05 quotes 31 and does not state it as 32's rule. | 01 § 20.1 (19), 05 § 11.2 (3), 05 § 11.4, 09 § 14.4; body 01 § 8.2, 05 § 4 |
| L43 | The new spelling of the four hyphenated values outside authored files, of the record's hyphenated values (the full list is not written), and of the `requires.features` values. | 01 § 20.1 (20), 08 § 15.1 (3, 24), 08 § 15.4, 09 § 14.4; body 01 § 2, 08 § 2 |
| L44 | The refusal sentence for each old name, such as `input.<id>.title`. | 03 § 15.4, 05 § 11.4, 09 § 14.4 |
| L45 | The sentences that name a renamed member: about 34 of 382, by word match (`audit.md`, fact 5). | 05 § 11.4, 09 § 14.4 |
| L46 | The review of every sentence, once, after the renames (`names.md`, ruling 19): the engine's fixed sentence for an empty value (#1483; `names.md`, ruling 29); the new failure sentences and their ids; the catalogue's refusal of agents with tools; and the sentence for each new refusal of the rule language (a list operation's rule that is not a boolean, `item.parent` with nothing enclosing, a `merge` operand that is not a list, a `reduce` whose three types differ, `!== false` on a judgement's answer, an unformatted file). The clinician sentences in it are O3. | 03 § 15.1 (13), 04 § 13.4, 06 § 21.4, 07 § 13.1 (10) |

Whether L42, L43 and L44 move to the renames plan is X4.

### 2.8 The renames plan

| Id | Left to the plan | Where |
|---|---|---|
| L47 | The plan for the renames and regroupings, and the name map its identity check uses (`migration-round.md`, "Left to the plans"). | 09 § 14.4; body 09 § 9.2 |
| L48 | Which steps are pure renames, and so inside the identity check. Some of what the names rounds ruled changes behaviour: item naming (step 30), a required `title` (step 28), a new `onFailure` (step 43), and a `parallel` that turns "uncapped" into 15 (step 10). No ruling splits the two; the planning agent's note that "the plan must split the two" is not a ruling. | 09 § 14.1 (26); body 09 § 9.2 |

### 2.9 The line-ending plan

| Id | Left to the plan | Where |
|---|---|---|
| L49 | A `\n` literal in a rule under the line-ending switch: refused, rewritten or left; its meaning in each operation; and the migration's step (`quick-rulings.md`, #1465). | 03 § 15.1 (2), 03 § 15.4, 06 § 21.1 (13), 06 § 21.4, 09 § 14.1 (14), 09 § 14.4; body 03 § 10, 09 § 4.9 |
| L50 | The join of a part's lines, and of the other array members (`text`, `instruction`, `question`, `classifier.body`), at 32. | 03 § 15.4, 06 § 21.1 (13), 06 § 21.4, 09 § 14.4; body 06 § 16.4 |
| L51 | The three hash definitions after the switch. | 08 § 15.4, 09 § 14.4 |

### 2.10 Every slice's plan, the spec text, and later milestones

| Id | Left to | What | Where |
|---|---|---|---|
| L52 | each slice's plan | The wording of each notice, and the exact order of the rewriter's steps beyond A18 (`migration-round.md`, "Left to the plans"). | 09 § 14.4 |
| L53 | the plans | Which in-package tests the fixtures hold. | 09 § 14.4 |
| L54 | each slice's plan | The rewriter's steps each slice adds (`migration-round.md`, A15): the rewrite of `!== false` on a judgement's answer and the hand edit for a gate over the size bound (A12); the rewrite of a 31 `.title` read (`names.md`, H32); the `computed` node that flattens a transcript (`input-kinds.md`, § Transcripts). | 03 § 15.4 |
| L55 | the slices' plans | The stub for a `detect` or `retrieve` node in an in-package test, which makes a call a test cannot make, and the stub keys of the new kinds (`reconciliation.md`, point 23). | 01 § 20.1 (11), 04 § 13.1 (16), 08 § 15.4 |
| L56 | the writing of the spec text | The reviewed sentence for a `detect` or `retrieve` node on a package's own format (`package-questions.md`, "Left where earlier rulings put them"). | 04 § 13.4 |
| L57 | Milestone 41 | The Editor's picker and its controls (`input-kinds.md`, § Text formats); the Editor's preview of each gate (#1558); in-app editing of a composed deliverable, whose whole design is #1616's. | 02 § 8.4, 05 § 11.4, 07 § 13.1 (29) |
| L58 | later milestones, by GitHub's current split (`triage.md`) | A classifier for each placement of one macro (#1614); body `if`s moved into headers (#1428); the combining switch's measurements (#1598 to #1600). | 05 § 11.4 |

## 3. To measure or to check

Each entry is a ruling, or a statement the parts make, that rests on something not measured or
not checked. The last column says what would settle it. Two more are in § 1, because a decision
hangs on them: round 10's type-check test for `reduce` (D12) and an account's absent
email (D36).

### 3.1 On a model

| Id | What rests on it | What would settle it | Where |
|---|---|---|---|
| M1 | The numbered marker, the order sentence, the engine's two sentences and an author's own sentence have not been tried on a model. M1, M4, M10, M13 and M14, the numbering of `placements.md`, and the macro rows' "found once" rest on it. | The measurement on fictional text that slice 5's placements plan makes. | 01 § 20.3, 06 § 21.3, 06 § 21.4, 08 § 15.3, 08 § 15.4, 09 § 14.3 (3), 09 § 14.4 |
| M2 | The classifier rulings of round B, P1 to P9: the `classifier` struct, a `quoted` judgement as a classifier, the generated classifier, `answer: null`, and the question placed after the body. "Not tried on a model: any of it." | A trial of each on a model, on fictional notes. | 01 § 20.3, 03 § 15.3, 04 § 13.3, 05 § 11.3, 06 § 21.3, 09 § 14.3 (3) |
| M3 | The line-ending switch, the marker measurement, and the join and the inline wording (#1522) were measured on one model, the closed-weight stand-in, and one task. | The same measurements again when an open-weight model is chosen (`package-questions.md`, P29; O5). | 02 § 8.3, 03 § 15.3, 06 § 21.3, 09 § 14.3 (3) |
| M4 | The `quoted` check was measured on one closed-weight model and eight fictional notes. | The same measurement on the models clients will use. | 04 § 13.3; body 04 § 2.3 |
| M5 | The replacement of the four concept nodes was measured once, on 2026-12-13, on the stand-in with loose and tight prompts. No match rate is set (`migration-round.md`, A14). | A match rate, and a measurement against it on the model clients will use. | 04 § 13.3, 09 § 14.3 (4); body 04 § 6 |
| M6 | `expect.reproducible` on an agent node has no agent definition with a fixed seed or decoding settings behind it today, and no open-weight model is chosen. | An agent definition that fixes both, and a rerun that compares. | 04 § 13.3; body 04 §§ 3.5 and 8.1 |
| M7 | The rerun comparison on the models clients will use. The stand-in gave the same 16 classifier answers on two runs of eight fictional notes, on one model. | Reruns on the chosen models. | 08 § 15.3 |
| M8 | A hosted model's identity is declared and not verified. | #1613, in a later milestone: a check by behaviour and by the server's own report. | 04 § 13.3, 08 § 15.3; body 04 § 3.5 |
| M9 | The cost of one call for each macro question is reasoned, not measured. | The measurements that decide on combining, #1598 to #1600. | 06 § 21.3 |
| M10 | The list operations were tried once, on the saved replies for eight fictional notes, with a small evaluator written for the trial and not the engine's; only `filter`, `map`, `some` and `last` were used. | The engine's evaluator run on the full set of operations. | 03 § 15.3 |

### 3.2 On a service

| Id | What rests on it | What would settle it | Where |
|---|---|---|---|
| M11 | The converter: its prices, its output over days, heading levels on scans, the processing location, and real Word files and real scans. | The converter slice's measurements on the document service. | 02 § 8.3; body 02 § 3.4 |
| M12 | An extraction is `reproducible: true` by rule (P27). The rule rests on a check over days that the converter slice has not yet made. | That check; if the service varies under one version, O4 follows. | 02 § 8.3, 04 § 13.3, 08 § 15.3 |
| M13 | Characters taken from a PDF's text layer (P22 and P23): the matching by position is not measured, how often the texts differ is not measured, and the one measured file is not on the planning machine. The ruling says what follows if it fails. | A measurement on PDFs with a text layer. | 02 § 8.3, 08 § 15.3 |
| M14 | The four extra file kinds and `source.extract.ocr` (P18): whether anyone uses them, and whether the Markdown service takes TIFF, were not checked. | A count of use, and one TIFF sent to the service. | 01 § 20.3, 02 § 8.3 |
| M15 | The health text detector did not pass its bar, and is built on the owner's ruling. Not checked: its price and limits on a paid tier, and Canada Central (`producers.md`, "Still to do"). | The three checks on the paid service. | 04 § 13.3 |
| M16 | Sending a detector `\n` and converting the offsets back (P20) was not tried on the service. | One call with `\r\n` text, and its offsets compared. | 04 § 13.3 |
| M17 | The line endings of extracted documents were not measured (`quick-rulings.md`, #1465). | A read of what the converter and OCR return. | 02 § 8.3, 03 § 15.3 |
| M18 | Hashing each attachment rests on PDFs made at send time and never stored. Whether two renders of one PDF give the same bytes was not measured, so a holder can check the file that was sent and nobody can yet re-make it; the unencrypted PDF has no hash for this reason. | Two renders of one PDF, compared byte for byte. | 07 § 13.3, 08 § 15.3 |
| M19 | Stopping the save to Sent Items was ruled without checking what the service mailbox holds now, or whether anyone relies on it to trace a sent message. Copies are still made there until slice 5 is built. | A look at the mailbox, and a question to whoever traces messages. | 07 § 13.3, 08 § 15.3 |
| M20 | The 1 MiB ceiling on a row bears on findings lists, retrieved replies and extracted text, and is unmeasured for them (`reconciliation.md`, point 34). | The sizes of real replies and extractions against the ceiling. | 02 § 8.4, 08 § 15.3 |

### 3.3 In the fixtures or the code

| Id | What rests on it | What would settle it | Where |
|---|---|---|---|
| M21 | The live packages were never read. Every count behind the rulings is of the fixtures (`audit.md`, "How it was done"; `names.md`, `gates.md` and `macros-round.md`, "Read and counted"). | A read of the packages in production. | 03 § 15.3, 05 § 11.3, 06 § 21.3, 09 § 14.3 (6) |
| M22 | "No-one is depending on these specific packages" is the ground for A7 to A10. The packages in production and who owns them were not checked; P25's cost, publishing every package in use again at a model swap, was accepted and not sized. | A list of the packages in production, with their owners and pins. | 04 § 13.3, 09 § 14.3 (2) |
| M23 | H32's rewrite of a read at `input.<id>.value.title` (step 26) rests on "No fixture has the old read; the live packages were not read". | M21. | 02 § 8.3, 09 § 14.3 (8) |
| M24 | P46 was not checked against the fixtures: whether any passes a snippet folder into a function. `formats.md` found that no fixture defines a function. | A search of the fixtures. | 05 § 11.3, 09 § 14.3 (9) |
| M25 | Step 35 and its cost. `formats.md`, lines 14 to 16: "Inline formats are used only on inputs. In the 25 migrated fixtures 33 formats are written inline, all on inputs … All 169 nodes name their format." A throwaway script run while part 09 was written found that 41 of the 223 node and check headers under `migrated/` hold an inline `format`, each a `for` node's list. | The count with hand edits applied, and a count of distinct shapes; neither was done. It bears on D26. | 09 § 14.2 (4), 09 § 14.3 (1) |
| M26 | The gates round's counts were made by text search, on the raw migration output. | The counts again on the packages with hand edits applied. | 05 § 11.3; body 05 § 9 |
| M27 | The details part 05 cites from #1547's body are in the issue only; `gates.md` ruling 10 and `SESSION-LOG.md` point to it as decided on 2026-11-30, and the notes files do not repeat them. | A copy of those details into the notes, or a ruling that the issue's body stands. | 05 § 11.3; body 05 §§ 7.1, 7.3, 7.8 and 7.11 |
| M28 | The fixtures have no ordered node, so no existing package exercises `prompt.markers.ordered: true` (`audit.md`, facts of 2026-12-21). | A fixture that has one. | 06 § 21.3 |
| M29 | The template dialect's white-space rules on `\r\n` text, the `~` marker among them, are not recorded as tested. | A test of each rule on `\r\n` text. | 06 § 21.3; body 06 § 16.4 |
| M30 | The `null` rules: how many conditions compare an optional value was not counted (`quick-rulings.md`, #1453). | A count over the fixtures. | 03 § 15.3 |
| M31 | The other roots inside a list operation were read in the evaluator library's documentation for 5.8.12, and not run. | A test in the engine's evaluator. | 03 § 15.3 |
| M32 | The cost for each element of a list operation, under the evaluator's lock, is unmeasured (`reconciliation.md`, point 11). | A timing on a long list. | 03 § 15.3 |
| M33 | The choice of libse rests on the engine's fixtures and three more files. | More real transcript files. | 02 § 8.3 |
| M34 | The fixtures' tags were not checked against the latest public packages (`audit.md`). | A comparison of each tag with the public repository. | 09 § 14.3 (5) |
| M35 | The whole set of the rewriter's steps has not been walked through on one package (`SESSION-LOG.md`, the agent's concerns; not a ruling). | One fixture taken through every step by hand. | 09 § 14.3 (7) |
| M36 | Releasable blocks in a migrated package have no stated check: the proof is "the package publishes at 32, and an agent reads one run on dev", and it compares no 32 package with its 31 version (`audit.md`, round A, item 3). | A named check for each change of behaviour with no step. | 07 § 13.3 |
| M37 | The `null` list from a skipped production loop follows from two rulings read together (`gates.md`, ruling 3; `quick-rulings.md`, #1461). No note states the combined effect on a gated deliverable, and how many fixture packages it reaches was not counted. | The count, and a ruling that states the effect. | 07 § 13.3; body 07 § 1.3 |
| M38 | Keeping a closed account's email in its log entries was ruled without reading what `AccountClosure` does to records today. The reading is left to slice 5's plan, checked against ruling 19. | A read of `AccountClosure`. | 07 § 13.1 (27), 07 § 13.3, 08 § 15.1 (21), 08 § 15.4 |
| M39 | The reply's hash line: readers outside the repository were not checked (`patient-data.md`, "Left to slice 5's plan"). | A search for what reads the line. | 08 § 15.3, 08 § 15.4 |
| M40 | Unnamed attachments are refused (P14); how often they are sent was not counted. | A count over the mailbox's past messages. | 02 § 8.3 |

### 3.4 Other

| Id | What rests on it | What would settle it | Where |
|---|---|---|---|
| M41 | The cost of waiting for a gate (`gates.md`, ruling 12) is reasoned, to be measured in slice 4. | Slice 4's measurement. | 03 § 15.4, 05 § 11.3, 05 § 11.4 |
| M42 | The patient-data mark, and "a number or date cannot be derived as safe", rest on law that the agent recalled and did not re-read (`patient-data.md`, "Read and counted"). | A reading of the law. | 02 § 8.3, 08 § 15.3 |
| M43 | An author's own `sentence` cannot be checked at publish against what the engine checks; the publish report, which lists each one, is the only guard (`macros-round.md`, M10 and M12). | Nothing at publish; only a person reading the report. | 01 § 20.3, 06 § 21.3 |
| M44 | "Download record" rests on the agent's reading of an answer numbered for another question; the owner confirmed the reading (`package-questions.md`, P45). | Nothing more; it is listed because the parts list it. | 07 § 13.3 |
| M45 | The macros round's counts. `macros-round.md`, lines 53 and 54 (M4) and line 92 (M16), say 25 of 42 fixture macro files repeat the wording; `audit.md`, lines 221 to 223, corrects this to 22 of 39 with the hand edits applied. Part 06 uses the audit's numbers. | Nothing more; the notes still carry the old numbers. | 06 § 21.2 (4) |

## 4. Owed to the owner by an earlier ruling

A ruling says the owner is asked, or decides, at a later point. Nothing here is a new question.

| Id | What is owed | When | Where |
|---|---|---|---|
| O1 | The pairing operation (#1485): its name, its typing, and whether pairing by position and joining by key are one operation or two. With it: what the paired element looks like to a rule, how the join's member is named, its sentence for an unmatched item, and whether it is listed in `requires.operations`. | Before slice 3's plan is written (`quick-rulings.md`, #1485). | 03 § 15.1 (1), 03 § 15.4; body 03 § 9.4 |
| O2 | The one `max` that `example-nested-note` needs, which was ruled as not guessed (`migration-round.md`, A21; 31 part 10 § 1.4, A10-081). | Before step 62; when that is, is D126. | body 09 § 3 and § 4.11 |
| O3 | The 63 clinician sentences of the sentence review, which the owner decides and the migrating agent does not (`migration-round.md`, A10; `names.md`, ruling 19). | In slice 6, with L46. | body 09 § 1.1 |
| O4 | Whether an extraction stays `reproducible: true` by rule, if the converter slice's check over days shows that the document service varies under one version: "the owner is asked again" (`package-questions.md`, P27). | After M12, and only if it fails. | body 02 § 2.6, 04 § 8.1, 08 § 4 |
| O5 | The choice of the open-weight models. 32 goes to production on the closed-weight stand-in and the models "are chosen later" (`package-questions.md`, P29); part 09 lists which milestone owns the choice as "not decided". | Not decided. | 09 § 14.4; body 09 §§ 10.1 and 11.2 |
| O6 | The owner's approval of each content release, which is a separate pull request, at the switch (31 part 10 § 1.6, kept where no ruling changes it). | At step 1 of the switch. | body 09 § 11.2 |

## 5. Disagreements with the reference part, and between parts

Parts 02, 03, 05, 06 and 09 each state that they found no disagreement between the notes and
`01-files-and-members.md` on their topic. Parts 04 and 08 make no such statement and report
none. Part 07 reports one, X1. The other three entries are places where two parts state
one thing differently; this part found them while merging.

**X1. `onInvalid` on a deliverable: the notes against part 01.**

- `names.md`, lines 107 and 108: "**`onInvalid` and `onEmpty` each hold a struct, `{ "action": …,
  "sentence": … }`,** on nodes and on deliverables."
- Part 01 § 11.1 gives a deliverable `onEmpty` only, as the 31 schema does and as the same
  ruling's action list ("a deliverable's are `release`, `hold` and `fail`") implies.
- Part 07 keeps to part 01: a deliverable has no `onInvalid`.
- **Where:** 07 § 13.2 (4).

**X2. The form of `expect.reproducible` on an object format: part 01 against part 04,
and part 01 against itself.**

- Part 01 § 7.2 (a classifier on the object format `kind_with_reason`) writes the per-leaf form:
  `"expect": { "reproducible": { "kind": false, "reason": false }, "reads": {} }`.
- Part 04 § 2.3 (an agent node on the object format `finding`, a text `summary` and an `evidence`
  list) writes the bare form: `"expect": { "reproducible": false, "reads": {} }`. Part 04 § 13.2
  (3) says it "writes the bare form in the examples whose format holds an evidence list"; part 01
  § 6.4 has no such exception.
- Part 01 § 7.6 writes a bare boolean on a `detect` node whose findings format is an object, and
  says so beside the example. Parts 01 § 12.1, 06 § 13.6 and 09 § 6 copy P2's bare form in the
  `classifier` struct.
- The question itself is D1.

**X3. What History shows in Milestone 40: part 07 against part 08.**

- Part 07 § 10: "The Web work of Milestone 40 is the smallest that lets a release be tried on
  dev", with a table of four things built: the Release button, the Copy button, the log and the
  hashes shown in History. It marks no disagreement.
- Part 08 § 11: "The rulings name these things as shown in History", with twelve rows, among them
  each leaf's class and `kept` flag, each group of a per-leaf record, the `extracted` producer,
  each row's format, `alwaysRun`, and item names; and "Two notes disagree on how much of this is
  built in Milestone 40".
- The question itself is D23.

**X4. The plan that owns three items of `names.md`: parts 01, 03, 05 and 08 against
part 09.**

- Part 01 § 20.1 (19, 20), part 03 § 15.4, part 05 § 11.4 and part 08 § 15.4 leave to "slice 6's
  plan", with no caution: what a `while` does at its `max`, the hyphenated values outside
  authored files, and the refusal sentence for each old name.
- Part 09 § 14.4 writes "slice 6's plan, as written before A16" for two of them, and adds: "The
  three items that `names.md` leaves "to slice 6's plan" were written when the renames were in
  slice 6. No ruling says whether they move to the renames plan with A16."
- The renames plan is the second plan and slice 6 is the last, so the two readings put the same
  work at opposite ends of the build. The items are L42, L43 and L44.

## 6. Counts, and the entries most likely to block a build plan

| Group | Section | Entries |
|---|---|---|
| Decisions for the owner | § 1 | 130 |
| of them: contradictions between two texts | § 1.1 | 28 |
| of them: patient data that leaves or is kept | § 1.2 | 9 |
| of them: by topic | §§ 1.3 to 1.10 | 93 |
| Left to a slice's plan | § 2 | 58 |
| To measure or to check | § 3 | 45 |
| Owed to the owner by an earlier ruling | § 4 | 6 |
| Disagreements with the reference part, and between parts | § 5 | 4 |
| All | | 243 |

The ten entries below are this part's judgement, not a ruling. They are ordered by the plan they
would stop, in the order of plans of part 09 § 9.1: the renames, the line-ending switch, the
converter, then slices 2 to 6.

| Rank | Entry | Why it is likely to block |
|---|---|---|
| 1 | L48, the pure renames | The renames plan is the next plan after the scaffold, and its identity check covers pure renames only; no ruling says which steps those are. |
| 2 | D2, `extract.format` on a file input | The converter slice cannot write or check `extract` on a `document` or `image` input, which is the converter's own case, while P15 and the kinds table disagree. |
| 3 | D38, the manifest's locale member | Slice 1 adds the locale to every manifest and the rewriter writes it; the member has no name. |
| 4 | D66, the catalogue entries' members | Slice 2 writes `agents/v32/`, the detector and the service entries and the startup check over them; almost no member name is ruled, and every `using` resolves against them. |
| 5 | D1, the form of `expect.reproducible` | Every header carries the member, the formatter writes it and the migration writes it; the parts' own examples already differ (X2). |
| 6 | D8, a `detect` node's text | A `detect` node's header cannot be written or checked without the member that names its text. |
| 7 | D29, the retry message after a failed quote | The `quoted` producer's retry is slice 2's, and the two texts in force decide differently whether patient text goes back to the model. |
| 8 | O1, the pairing operation | A ruling says slice 3's plan is not written until the owner is asked. |
| 9 | D77, the generated classifier's settings | Slice 4 generates a real agent node from each macro's `classifier`, and three required members of that node have no source. |
| 10 | M1, the numbered marker on a model | The placements plan, first in slice 5, and five rulings of the macros round rest on a marker form that no model has been shown. |
