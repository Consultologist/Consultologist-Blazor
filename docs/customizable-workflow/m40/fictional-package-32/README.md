# A fictional package at specVersion 32

This folder holds one complete package written at specVersion 32, as a test of the design in
`../design-32/`. It is the fictional package of `design-rulings.md`, R146 and R214. Nothing in
it is built or run: no engine reads 32 yet. `FINDINGS.md` lists every place where the design did
not say what to write.

Thirteen of those findings were ruled on 2026-12-25 (`design-rulings.md`, R234 to R246). The
package was then brought in line with the rulings, so it is meant as a correct example and not
only as a test. "Changed for R234 to R246" below lists what changed, and "Still guessed" lists
what the rulings did not settle. `FINDINGS.md` is left as it was written: each **Guess** there
is the package's first answer, not its present one.

Everything here is made up. There is no real patient, clinician, clinic or drug. The tablet
"calmora" does not exist. The SNOMED id in the test is invented.

**Line endings.** The stored form at 32 is `\r\n` (part 01 § 1.1). These files are written with
ordinary `\n` newlines and were not converted. The strings inside the test hold `\n` too: a
test's values are converted as real text is (R245).

**Not written:** `dag.mmd` (publish and the tools write it, and a source folder need not hold
it; R246), `resolve.json` and `lock.json` (evidence written at publish), and the optional
package `README.md`.

**Stored form.** Every JSON file and every header is indented by two spaces, and its members
are in the order of part 01's table for that kind of file (R238).

## The scenario

A small clinic receives a referral letter as a PDF. The clinician sees the patient and types
short notes. The package:

1. reads the letter as Markdown (extraction, at the start of the job);
2. finds the clinical terms in the letter with the health text detector;
3. picks out key points with quotes, and looks up each named term in SNOMED CT;
4. drafts each section of a clinic note from a folder of section standards;
5. writes an opening line by the kind of visit, and a closing paragraph that may hold a fixed
   reminder to book a review;
6. composes two documents: the clinic note, and a sheet of the terms looked up.

The clinic note is gated by a check that one input decides. While the input
`clinician_reviewed` is `false`, the note is `blocked` and the clinician may release it. The
term sheet is not gated.

## The files

All paths are under `package/`.

| File | What it shows |
|---|---|
| `manifest.json` | Identity, `locale`, and five inputs: a `document` with `source.extract`, a typed text, an enum, and two booleans with a `default` |
| `formats/index.json` | A plain index file with `title` |
| `formats/visit_kind.json` | A labelled enum as a format file |
| `formats/note_section.json` | An object format; a number leaf marked `"x-patientData": false` |
| `formats/section_drafts.json` | A "list of X" file: the folder loop's format |
| `formats/key_points.json` | An object format with an `evidence` member that is the list or `null` |
| `formats/candidate_lists.json` | A list of the catalogue format `concept_candidates`: the data loop's format |
| `snippets/index.json` | A plain index file |
| `snippets/house_style.md` | A single snippet, placed in three prompts |
| `snippets/sections/index.json` | A snippet folder with its `format` |
| `snippets/sections/history.md` | A folder item, `{ title, value }`, with a body |
| `snippets/sections/medications.md` | A folder item that a per-item condition names by its id |
| `snippets/sections/plan.md` | A folder item with `"title": ""`, so the loop names it "Section 3" |
| `macros/index.json` | A plain index file |
| `macros/review_reminder.md` | A macro with a `classifier`; its `if` is a bare read of a required boolean |
| `renderers/index.json` | A plain index file |
| `renderers/section_heading.md` | A renderer with `accepts` |
| `functions/index.json` | An index with `"items": []` |
| `nodes/index.json` | The top-level nodes, in order |
| `nodes/letter_findings.md` | A `detect` node: `using`, `with`, no body |
| `nodes/mentions_medication.md` | A `computed` node with `some` over the findings; only a condition in a folder loop reads it, and `alwaysRun` stays `null` |
| `nodes/key_points.md` | An `agent` node with `"producer": "quoted"` and `"x-evidence": "quoted"` |
| `nodes/term_lookups/index.json` | A `for` over a node's list, with `parallel` and `stop.max` |
| `nodes/term_lookups/lookup.md` | A `retrieve` node on `snomed_search`, with `"with": { "term": "item.value" }`; its format is `concept_candidates` |
| `nodes/coded_terms.md` | A `rendered` node that goes over a loop's `.items` and reads each lookup's `candidates` directly |
| `nodes/sections/index.json` | A `for` over a snippet folder, with `parallel` and `stop` |
| `nodes/sections/draft.md` | An `agent` node in the loop; its own `if` reads `item.id` |
| `nodes/note_body.md` | A `rendered` node that writes a heading over each drafted section, through a renderer; it pipes `s.item.value`, the folder item's `value` |
| `nodes/greeting/index.json` | A `case` flow node with `branches`, `values` and `"else": null` |
| `nodes/greeting/intro_new.md` | A `rendered` node that places a labelled choice's title |
| `nodes/greeting/intro_return.md` | The other branch |
| `nodes/closing_route/index.json` | An `if` flow node with `condition`, `then` and `else` |
| `nodes/closing_route/phone_closing.md` | A `rendered` node with fixed text |
| `nodes/closing_route/visit_closing.md` | The main `agent` node: `using`, `prompt` with `parts`, the three `on…` structs, `expect`, `dependsOn`; the macro placed twice and a snippet placed once |
| `checks/index.json` | A plain index file |
| `checks/clinician_review.md` | A check that an input decides, built by `object` with all six members of `check_result`; `expect.reads` refuses a model-derived read |
| `deliverables/index.json` | A deliverables folder with `delivery { kinds: ["pdf"], bundle: null }` |
| `deliverables/clinic_note.md` | A deliverable gated by `check`; `onEmpty` is `hold` |
| `deliverables/term_sheet.md` | An ungated deliverable; `onEmpty` is `release` |
| `tests/index.json` | A plain index file |
| `tests/review_not_confirmed.json` | One offline test: `run.locale`, a file input as `{ value, content }`, a stub for every instance that runs, and `expect`, with each deliverable pinned by its `text` |

## The twelve points

| # | Point | Where |
|---|---|---|
| 1 | A `document` input with `source.extract` to block Markdown; a typed text input; a boolean with a `default`; an enum input | `manifest.json`: `referral_letter`, `visit_notes`, `include_review_reminder` and `clinician_reviewed`, `visit_kind` |
| 2 | An `agent` node with `using`, `prompt` and `parts`, the three `on…` structs, `expect`, `dependsOn` | `nodes/closing_route/visit_closing.md` |
| 3 | An `agent` node whose format carries quoted evidence | `nodes/key_points.md`, `formats/key_points.json` |
| 4 | A `detect` node and a `retrieve` node | `nodes/letter_findings.md` (`health_findings`), `nodes/term_lookups/lookup.md` (`concept_candidates`) |
| 5 | A `computed` node with a list operation, and a `rendered` node | `nodes/mentions_medication.md` (`some`); `nodes/note_body.md`, `nodes/coded_terms.md` (reads `candidates`) |
| 6 | A `for` over a snippet folder whose body node has an `if` that reads `item.id`; a second `for` over data | `nodes/sections/index.json`, `nodes/sections/draft.md`; `nodes/term_lookups/index.json` |
| 7 | An `if` flow node and a `case` flow node | `nodes/closing_route/index.json`, `nodes/greeting/index.json` |
| 8 | A macro with a `question`, placed twice in one prompt; a snippet placed in a prompt | `macros/review_reminder.md`; `nodes/closing_route/visit_closing.md` (once in the body, once in the part `first_visit`); `snippets/house_style.md` |
| 9 | A check that an input decides, gating one deliverable; a second, ungated deliverable | `checks/clinician_review.md` (an `object` of six members, R237), `deliverables/clinic_note.md`; `deliverables/term_sheet.md` |
| 10 | A deliverables folder with `delivery` and an `onEmpty` | `deliverables/index.json`; both deliverables |
| 11 | One test with `run.locale`, the file input as `{ value, content }`, stubs and `expect` | `tests/review_not_confirmed.json`: strings with `\n`, the span's offset counted in that form, and both deliverables pinned by `text`, the blocked one included |
| 12 | `title` on everything; `alwaysRun` only if needed | Every file. `alwaysRun` is `null` on every node: every node is read, and every gate can be derived. On `mentions_medication` it would be refused (R242) |

## The record of one run, in outline

This is the run the test describes: a first visit, the reminder switched on, and
`clinician_reviewed` left at `false`. Names follow part 08 and R173 to R181. Where the design
does not give a member, the outline says only what the row is.

**The header.** The package and its versions, the limits, and the inputs. `runFacts` holds no
`locale`: the package reads no `run.*` (R165).

| Input | Origin | Kept |
|---|---|---|
| `referral_letter` | `document` | the file's hash; `media_type` as a kept leaf; no `equalsDefault` |
| `visit_notes` | `typed` | a hash only |
| `visit_kind` | `typed` | the value; `equalsDefault: false` |
| `include_review_reminder` | `typed` | the value; `equalsDefault: true` |
| `clinician_reviewed` | `typed` | the value; `equalsDefault: true` |

**The section `extractions`.**

| Row | Holds |
|---|---|
| `extraction.referral_letter` | `producer: "extracted"`, the method, the converter, the pages and how each was read, the text's hash |

**Node rows.**

| Row key | Kind | State | Notes |
|---|---|---|---|
| `node.letter_findings` | `detect` | completed | `detector`, `model`, `arguments: [{ param: "text", hash }]` |
| `node.mentions_medication` | `computed` | completed | value `false`, kept: a boolean |
| `node.key_points` | `agent`, `quoted` | completed | `agent`, `model`, two evidence entries, both found |
| `node.term_lookups` | `for` | completed | `parallel: 3`, `count: 2`, `stopped: "end"`; items named "Term 1" and "Term 2" |
| `node.term_lookups.lookup:1` | `retrieve` | completed | `service: { name, version, edition }`, `arguments` |
| `node.term_lookups.lookup:2` | `retrieve` | completed | an empty `candidates` list, accepted by `onEmpty` |
| `node.coded_terms` | `rendered` | completed | |
| `node.sections` | `for` | completed | `parallel: 2`, `count: 3`; items named "History", "Medications" and "Section 3" |
| `node.sections.draft:history` | `agent` | completed | |
| `node.sections.draft:medications` | `agent` | skipped | `skipReason: "own_if"` |
| `node.sections.draft:plan` | `agent` | completed | |
| `node.note_body` | `rendered` | completed | one renderer sub-row for each heading written (`…/render:<n>`) |
| `node.greeting` | `case` | completed | the first branch |
| `node.greeting.intro_new` | `rendered` | completed | the other branch's node has no row |
| `node.closing_route` | `if` | completed | the `else` body |
| `node.closing_route.visit_closing.review_reminder` | `agent` (generated classifier) | completed | generated from the macro; `answer: true` is kept |
| `node.closing_route.visit_closing` | `agent` | completed | two macro rows: `…/macro:review_reminder:1` and `…/macro:review_reminder:2`, both offered and found |

**Decisions.** One for each condition the engine evaluated:

- the `if` of `draft` for each of the three items (false for `medications`);
- the `case` of `greeting`;
- the `condition` of `closing_route`;
- in `visit_closing`: the macro's `if`, and the `if` of the part `first_visit`.

No `needed` decision is written for `mentions_medication`. Its one reader is the `if` of `draft`
in a folder loop with items, so its derived gate is trivial: `gate.readers` lists the reader
with `needs` `null` (R242).

**Check rows.**

| Row key | Result |
|---|---|
| `check.clinician_review` | `pass: false`, with the author's `message`, kept for life |

**Deliverable rows.**

| Key | State | Notes |
|---|---|---|
| `deliverable.clinic_note` | `blocked` | the composed text and its hash are made although the note is blocked; the hash is kept, and the text is kept seven days |
| `deliverable.term_sheet` | `released` | one delivery row for the `pdf` kind |

**After the seal.** If the clinician releases the clinic note within seven days, the release
and its delivery are entries in the log of events (`events`), not changes to the record.

**A second run, in words.** With `clinician_reviewed` set to `true` the check passes, the clinic
note is `released`, and both documents go out in one `pdf` message. With `visit_kind` set to
`phone_review` the `if` flow node takes `then`: `visit_closing` and its classifier get no row,
and no model is asked about the reminder.

## Changed for R234 to R246

| Ruling | Finding | What changed in the package |
|---|---|---|
| R234 | F1 | Nothing. The `detect` stub already had the eight ruled members of a finding, none `null`, with `"codes": []` and `"relations": []`, and the rule in `mentions_medication` reads `category` and `certainty` with values of the service in snake_case |
| R235 | F2 | `nodes/term_lookups/lookup.md`: `format` is `concept_candidates` and `expect.reproducible` is `{ "candidates": true }`. `formats/concept_lists.json` is replaced by `formats/candidate_lists.json`, a list of `concept_candidates`, and `formats/index.json` and the `format` of `nodes/term_lookups/index.json` name it. `nodes/coded_terms.md` goes over `t.value.candidates`. The test's two lookup stubs are `{ "candidates": [ … ] }`, each candidate `{ id, term, full_name, type, synonyms, is_active }`. No `concept_list` is built: the term sheet needs only `term` and `id`, so the template reads the candidates directly |
| R236 | F3 | Nothing. `text_writer` answers the two block Markdown nodes as `generated`, `custom_json` answers `key_points` as `quoted` on a package format, and `judgement` answers the macro's classifier as `generated` with `"x-evidence": "none"` |
| R237 | F4 | Nothing. The check is an `object` with all six members, and its `message` is an `if` between `null` and one literal |
| R238 | F5 | `using` moved to its place after `format` in the five nodes that have it (`letter_findings`, `key_points`, `lookup`, `draft`, `visit_closing`). In the macro's `classifier`, `prompt` moved to after `body` and `question`. The format files were first reordered to the keyword table of part 01 § 14.1; R248 then ruled that the member order does not reach inside a format file, and the three that had been reordered (`visit_kind`, `note_section`, `key_points`) were put back in the order of part 01's own format examples, by the planning agent. Every other file was already in its table's order, and all were already indented by two spaces |
| R239 | F6 | Nothing. `term_lookups` has `true` (its body returns a `retrieve` node), `sections` and `closing_route` have `false` (an agent node is returned), `greeting` has `true` |
| R240 | F7 | Nothing. The templates read `s.item.value` (the folder item's `value` struct) and `t.item.value` (the term) |
| R241 | F8 | Nothing. The five keys are `<owner row key>/if:<site>` with the sites `self`, `case`, `condition`, `macro.review_reminder` and `part.first_visit`, the `case`'s value is `"1"`, and each key names a decision of the package |
| R242 | F9 | Nothing in the package: `alwaysRun` was already `null` on `mentions_medication`. This file no longer lists a `needed` decision for it |
| R243 | F10 | The test pins both deliverables by `text`, the blocked clinic note included. The two hashes of zeros are gone |
| R244 | F11 | Nothing. The two sources are `input.referral_letter.content` and `input.visit_notes.content`; the placed snippet is not a source |
| R245 | F12 | The letter's pinned `content` holds `\n` in place of `\r\n`. The span's `offset` is 87 (it was 89), counted in the `\n` form as the service reports it; `length` stays 7. A script checked that the slice equals the span's `text` |
| R246 | F13 | Nothing. `dag.mmd` is still not written, and now by rule |

## The two deliverable texts were composed by hand

No engine reads 32, so the two `text` values in the test were worked out by hand from each
template, the stubbed outputs and the inputs, with a short script for the joins and the escape.
They were not checked by an engine. The steps:

1. **`node.greeting`** is the text of `intro_new`, with the enum's title `First visit` placed.
2. **`node.note_body`** writes, for each of the two completed items, the renderer's heading, a
   blank line, the item's text and a blank line. The skipped `medications` item writes nothing.
3. **`node.closing_route`** is the stubbed reply of `visit_closing` with each of the two
   numbered markers replaced by the macro's body. The body is `plaintext` and the node is
   Markdown, so the body is escaped first: each full stop is written `\.`.
4. **`deliverable.clinic_note`** places those three, the summary and the signature. The
   summary is `plaintext` read into a Markdown deliverable, so it is escaped too.
5. **`deliverable.term_sheet`** is the text of `coded_terms`: a heading for each of the two
   terms, and one bullet for the one candidate.

What the composition was unsure of is listed under "Still guessed", points 1 to 6.

## Still guessed

Places where the package still rests on a guess that R234 to R246 did not settle.

1. **A body keeps its final line ending.** Part 06 § 16.4 says only that a macro's body drops
   one. 31's dialect goldens keep the final line ending of every other body, so the texts here
   keep it for the three `rendered` nodes, the renderer and both deliverables. That is why the
   clinic note has two blank lines after the opening line, after each heading and before the
   closing paragraph, and why both texts end with a line ending.
2. **The white space marker `~`** is taken as 31 measured it: `{{~` removes spaces and tabs
   before it and no line ending, and `~}}` removes spaces, tabs and the one line ending after
   it. Part 06 § 16.4 lists its behaviour on `\r\n` text as not checked.
3. **Escaping.** Plain text read into a Markdown deliverable, and a `plaintext` macro body
   placed in a Markdown node, are escaped with a backslash before each ASCII punctuation
   character, as 31's code does. A `rendered` node and a renderer are taken to escape nothing,
   as at 31. So the candidate's term keeps its plain brackets in the term sheet, and the term
   and the headings are written as they are. Part 06 does not say this for a `rendered` node.
4. **The texts are written in the `\n` form.** R245 says an expected `text` is converted
   before it is compared, so the stored `\r\n` form is not written out.
5. **A single line ending in the closing paragraph.** The stubbed reply has four lines, and
   Markdown shows them as one paragraph. The text keeps the line endings as the reply has them.
6. **`sentence_number` is 3.** No part gives the rule that counts sentences, so the number was
   not checked. The heading line is counted as sentence 1.
7. **The members of a candidate.** R235 gives the six names and not their types. The stub
   writes `synonyms` as a list of strings, `type` as the word `finding`, and `full_name` as
   the term with its type in brackets. The titles of `concept_candidates` and
   `health_findings`, and of each of their fields, are written with the files in slice 2;
   the package names the two formats and never reads a title.
8. **The order inside a format file.** Settled since by R248: a format file is JSON Schema,
   and the formatter fixes only its indentation. The package's format files follow the order
   of part 01's own format examples (`type` before `title` in a field, `const` before `title`
   in a branch); `x-layout`, `x-evidence` and `x-patientData` are written last. No longer a
   guess. The order of the members inside a value that no table of
   part 01 lists (a stubbed candidate, a quote, a `judgement`) follows the ruling's or the
   design's own listing.
9. **`dependsOn`** was worked out by hand from part 01 § 6.5, as before. No formatter exists.
10. **The decision sites `case`, `macro.<id>` and `part.<id>`** are 31's. R241 names "the
    sites of R175 and R195", which change `self`, `condition`, `needed` and `macro_folder`
    and leave these three as they were.
11. **The row keys of a folder loop's items** are written with the item's id
    (`node.sections.draft:history`), and a data loop's with the position
    (`node.term_lookups.lookup:1`), as at 31.
12. **The enum values in the `detect` stub** (`medication_name`, `neutral_possible`, `none`,
    `subject`, `current`) are the service's values in snake_case as part 04 § 4.3 gives them.
    The full lists of R234 are not written in any part yet.
