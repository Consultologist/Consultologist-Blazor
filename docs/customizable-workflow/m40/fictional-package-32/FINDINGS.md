# Findings from writing one package at specVersion 32

Each finding is a place where the design in `../design-32/` did not say what to write, said two
things, or gave an example that breaks one of its own rules. The package in `package/` was
written by one reader of the design, with no engine to check it. Each guess is marked
**Guess**.

Written on 2026-12-25 by a subagent that had only the design's documents, on the owner's word
(`../design-rulings.md`, R146 and R214). The planning agent saved this file from the
subagent's report, word for word. Nothing here is ruled.

**Ruled on 2026-12-25.** F14 to F18 were corrected in the design the same day. F1 to F13 were
put to the owner after their source was read and ruled as `../design-rulings.md`, R234 to
R246, in the findings' order (F1 is R234, F13 is R246). The package below was written before
those rulings and is not changed for them: the lookup's format is now `concept_candidates`
(R235), a deliverable is pinned by `text` and not by a hash of zeros (R243), and a test's
strings are converted as real text is (R245).

Severity:

- **blocks**: a builder could not proceed without an answer.
- **ambiguous**: two reasonable readings.
- **small**: a wording or example slip.

"Part" means a file of `../design-32/`. "R" means a ruling in `../design-rulings.md`.

## Summary

| Id | Severity | In one line |
|---|---|---|
| F1 | blocks | The `health_findings` format file is written nowhere |
| F2 | blocks | The `concept_list` format at 32 is written nowhere, and what the SNOMED lookup returns does not fit 31's shape |
| F3 | blocks | No part says which formats and producers each starting agent declares |
| F4 | ambiguous | No part says how a check that an input decides is written |
| F5 | ambiguous | The stored form's white space and member order are not defined |
| F6 | ambiguous | How the formatter derives `expect.reproducible` on a flow node |
| F7 | ambiguous | What the `item` member of an `.items` element holds |
| F8 | ambiguous | The decision ids and a `case`'s branch id in a test's `expect.decisions` |
| F9 | ambiguous | Whether a gate is derived for a node read only by a condition inside a folder loop |
| F10 | ambiguous | Which states of a deliverable a test can pin without a text or a hash |
| F11 | ambiguous | How a quote's `source` is spelled in a stub |
| F12 | ambiguous | Line endings inside the strings of a test file |
| F13 | small | `dag.mmd` is in the layout with no word on who writes it |
| F14 | small | Two passages still refuse `item.id` in a per-item condition with no exception |
| F15 | small | Part 04's `agents.json` example lacks two members that part 01 requires |
| F16 | small | Part 04 still describes a request as `{ method, path, contentType }` |
| F17 | small | The index and the conventions disagree on what is open, and on the last ruling |
| F18 | small | Part 01's table for a test's `outputs` still names agent nodes only |

Counts: 3 blocks, 9 ambiguous, 6 small.

## The findings

### F1. The `health_findings` format file is written nowhere (blocks)

- **Writing:** `nodes/letter_findings.md` (`format`, `expect.reproducible`);
  `nodes/mentions_medication.md` (`expression`); the stub `node.letter_findings` in
  `tests/review_not_confirmed.json`.
- **Needed:** the members of a finding and of a relation, which may be `null`, and the enum
  values of `category` and the four assertions. A stub must be valid against the node's format,
  and a rule's enum literal must be one of the enum's values.
- **Looked in:** part 02 § 1.2; part 04 § 4.3; part 10, E31; R10.
- **Found:** part 02 § 1.2: "Not written in any part, and no source gives it: a relation's
  members, the full enum value lists, which members may be `null`, and each field's `title`. So
  the format file cannot be written out yet." Part 04 § 4.3 gives one finding as an example and
  says of the rest "Not ruled".
- **Guess:** the stub holds one finding with exactly the members of part 04 § 4.3's example,
  `"codes": []` and `"relations": []`. The rule uses only values that part 04 names:
  `medication_name`, `positive` and `neutral_possible`. `sentence_number` is `3`; the rule that
  counts sentences is not given, so the number is not checked.

### F2. `concept_list` at 32, and what the SNOMED lookup returns (blocks)

- **Writing:** `nodes/term_lookups/lookup.md` (`format`, `expect.reproducible`);
  `nodes/coded_terms.md` (the template reads `c.term` and `c.id`); the stubs
  `node.term_lookups.lookup:1` and `:2`.
- **Needed:** the members of one concept in `concept_list` at 32.
- **Looked in:** part 01 §§ 2, 7.7 and 17.3; part 02 § 1.2; part 04 §§ 5 and 6; R39, R104, R221.
- **Found:** no part gives the file. Part 01 § 7.7 says only "`concept_list` is an object with
  one member, the list `concepts`", and § 2 renames two fields to `is_snomed_concept` and
  `is_active`. The 31 fixtures show seven members: `id`, `term`, `type`, `isActive`,
  `isSnomedConcept`, `source`, `support`. At 31 a model wrote `source` and `support`. At 32 the
  entry `snomed_search` returns `concept_list` (part 01 § 17.3), and part 04 § 6 says the lookup
  gives "the top five candidates from the SNOMED service, with their synonyms" and that the
  match is made against "preferred names, fully specified names and synonyms". The 31 shape has
  no member for a synonym or a full name, and nothing says what a service writes in `source`
  and `support`.
- **Guess:** each concept has 31's seven members with the two renames. The stub writes
  `"source": "snomed_search"` and `"support": ""`. The template reads only `term` and `id`.

### F3. Which formats and producers each starting agent declares (blocks)

- **Writing:** `using` on `nodes/sections/draft.md`, `nodes/closing_route/visit_closing.md` and
  `nodes/key_points.md`, and `classifier.using` in `macros/review_reminder.md`.
- **Needed:** an agent whose entry declares block Markdown for `generated`; an agent that
  declares `{ "$ref": "judgement", "x-evidence": "none" }`. Publish refuses a node whose format
  its entry does not declare (part 01 § 6.2).
- **Looked in:** part 01 §§ 6.2 and 17.1; part 04 §§ 3.1 and 3.3; part 10, E30; R56, R72, R82.
- **Found:** part 04 § 3.3: "Not ruled: which formats and producers each agent declares … R72
  names the members that hold them, not their values." Part 04 § 7.7: "the catalogue starts with
  `judgement`, and which producers it declares is not ruled". Only `custom_json` is described
  (any package format, `generated` and `quoted`). Part 10 marks E30, which asked this, as
  "Ruled 2026-12-22 (R56)"; R56 names the agents and not what they declare. Every example in
  the design uses made-up agents (`note_writer`, `judgement_strict`). The name of the text agent
  also depends on the plan: `test_json` until the renames plan, `text_writer` after it.
- **Guess:** `text_writer` for the two text nodes, `judgement` for the macro's classifier with
  `"x-evidence": "none"`, and `custom_json` for `key_points`.

### F4. How a check that an input decides is written (ambiguous)

- **Writing:** `checks/clinician_review.md`, `expression`.
- **Needed:** a rule that returns a `check_result` from one boolean input. R214 asks for
  exactly this check.
- **Looked in:** part 01 § 10; part 03 § 4.1; part 07 §§ 1.1 to 1.3; R106, R214; 31 part 03
  § 5.4.
- **Found:** the three check operations take concept lists or a list of `check_result`, so
  none can read a boolean. Part 07 § 1.3: "An operation always returns a `check_result`, never
  `null`." No 32 part says that a check's `expression` may be an `object`. 31 part 03 § 5.4
  types `object` "against the computed node's `format`", which would allow it. Part 07 § 1.3
  then says: "The `message` is always the author's own fixed sentence, and publish refuses one
  built from data (R106). Not checked: whether 31 already refuses that". A `message` chosen by
  an `if` between `null` and a literal is a fixed sentence picked by data. No part says whether
  that counts as "built from data". No part says what an `object` check writes in `uncovered`,
  `untested`, `passed` and `total`.
- **Guess:** an `object` with `pass` read from the input, `message` as
  `{ "if": [ <the input>, null, "<literal>" ] }`, and `null` for the other four members.

### F5. The stored form's white space and member order (ambiguous)

- **Writing:** every header, and `dependsOn` "as the formatter would write it".
- **Needed:** the one stored form. Publish refuses an unformatted file.
- **Looked in:** part 01 § 1.1; part 03 §§ 2 and 11; R185.
- **Found:** part 03 § 11.3: "The stored form covers white space, member order and the derived
  members". No part gives the white space or the order. The 31 fixtures write a header on one
  line; every 32 example is indented. Tables and examples disagree on order: part 01 § 6 lists
  `using` after `format`, and every example writes it after `producer`; part 01 § 12.1's table
  lists a classifier's `body` and `question` before `prompt`, and its example writes `prompt`
  first.
- **Guess:** two-space indentation, and the member order of part 01's examples. `dependsOn` is
  written `{ model, run, profile }`, with values worked out by hand from part 01 § 6.5.

### F6. `expect.reproducible` on a flow node (ambiguous)

- **Writing:** `nodes/term_lookups/index.json`, `expect.reproducible`.
- **Needed:** the value the formatter writes on a loop whose list comes from an agent node and
  whose body is one `retrieve` node.
- **Looked in:** part 01 § 6.4; part 03 § 11.2; part 04 § 8.1; 31 part 02 § 1.1.
- **Found:** part 04 § 8.1: "`call` and flow nodes | the formatter | derived from what they
  read", citing 31 part 02 § 1.1, which says "`true` only if everything in its body that its
  result depends on is `true`". The loop reads a list a model wrote, which gives `false` by the
  first sentence. Its body holds a `retrieve` node, `true` by rule, which gives `true` by the
  second.
- **Guess:** `true`, by 31's sentence. The other three flow nodes are not in doubt.

### F7. The `item` member of an `.items` element (ambiguous)

- **Writing:** the templates of `nodes/note_body.md` (`s.item.value`) and
  `nodes/coded_terms.md` (`t.item.value`).
- **Needed:** whether `e.item` is the element itself, or the loop's `item` with `.value`,
  `.id` and `.title`.
- **Looked in:** part 03 § 3.1; part 05 § 2.5; part 09 § 6.2.
- **Found:** part 05 § 2.5: "`item` | never | the source element". Part 03 § 3.1: "`.item` is
  the source element". By those words a data loop's `t.item` is the string itself. The 31
  fixture `example-conditional-sections` reads `{{ e.item.value.title }}` in a loop over an
  input list, so there `e.item` has a `.value`. Part 03 § 3.1 adds: "No example in 31 or in
  this design reads `item.item` … Not checked in the code." For a folder item, no part says
  whether `e.item` is the `value` struct or the whole item.
- **Guess:** `e.item.value`, as the fixture reads it: the string for a data loop, the `value`
  struct for a folder loop. The renderer's `accepts` then matches the folder's format.

### F8. Decision ids and a `case`'s branch id in a test (ambiguous)

- **Writing:** `expect.decisions` in `tests/review_not_confirmed.json`.
- **Needed:** the id of each decision at 32, and what a "branch id" is.
- **Looked in:** part 01 § 14.3; part 08 § 5.4; R175, R195; 31 part 08 § 5.
- **Found:** part 01 § 14.3: "`decisions` | object, decision id to a boolean or a branch id",
  marked "unchanged from 31". 31's id is `<owner key>/if:<site>`, and a `case`'s result is "its
  1-based position as text". R175 changes the sites: an `if` flow node's choice is `condition`
  and `self` is only a node's own `if`. R195 respells `macro-folder`. No 32 part gives the id
  form, the site of a `case`, or a branch's id. Branches have no id at 32 either.
- **Guess:** 31's form with R175's sites: `node.closing_route/if:condition`,
  `node.greeting/if:case` with the result `"1"`,
  `node.sections.draft:medications/if:self`, and
  `node.closing_route.visit_closing/if:macro.review_reminder` and `…/if:part.first_visit`.

### F9. A gate for a node read only by a condition in a folder loop (ambiguous)

- **Writing:** `nodes/mentions_medication.md` (`alwaysRun`) and `nodes/sections/draft.md`
  (`if`).
- **Needed:** whether publish derives a gate for `mentions_medication`, which only the `if` of
  `draft` reads, and so whether `alwaysRun` is refused or needed.
- **Looked in:** part 05 §§ 7.3, 7.4 and 7.6; R15, R115, R202, R208.
- **Found:** R202: such a node "is needed whenever the loop has an item … Publish does not
  look inside a condition for a finer gate." R202 and R208 also say publish "writes each item's
  id into the expanded gate as a constant", which is the gate of a node that a gated body node
  reads. Here the body node reads nothing outside the loop but its own condition. For a snippet
  folder "the loop has an item" is known at publish. No part says whether a gate is then
  written at all, or what a `needed` decision holds for it.
- **Guess:** `"alwaysRun": null`. The README lists the `needed` decision as "if publish derives
  one".

### F10. A deliverable's state in a test, without a text or a hash (ambiguous)

- **Writing:** `expect.deliverables` in the test.
- **Needed:** to say that `clinic_note` is `blocked`, which is the point of the test.
- **Looked in:** part 01 § 14.3; part 07 § 2.7; 31 part 07 § 8.3.
- **Found:** part 01 § 14.3 allows `{ state, text }`, `{ state, hash }` or
  `{ "state": "skipped" }`. A state alone is allowed only for `skipped`. No part says whether a
  `blocked` or `held` deliverable must be pinned by text or hash. Part 01's own example pins a
  hash of sixty-four zeros, which could not pass at publish.
- **Guess:** both deliverables write `{ state, hash }` with a zero hash, as the design's example
  does. The hashes are placeholders and were not computed.

### F11. A quote's `source` in a stub (ambiguous)

- **Writing:** the stub `node.key_points`, `evidence[].source`.
- **Needed:** the exact string for each read.
- **Looked in:** part 02 § 1.6; part 04 § 2.3.
- **Found:** part 04 § 2.3: "A read is spelled as `resolve.json`'s `reads` list spells it,
  suffix included … Not checked: how the `reads` list is written at 32." The node reads a
  snippet too; no part says whether a placed snippet is one of the reads a source may name.
- **Guess:** `"input.referral_letter.content"` and `"input.visit_notes.content"`.

### F12. Line endings inside the strings of a test file (ambiguous)

- **Writing:** the pinned `content` of `referral_letter`, the detect stub's `offset`, and the
  stub reply of `visit_closing`.
- **Needed:** whether a string in a test must hold `\r\n`, and against which form an offset in
  a stub is counted.
- **Looked in:** part 01 §§ 1.1 and 14.3; part 04 § 4.4; part 06 § 12.1; R184, R196, R198,
  R199.
- **Found:** R198 rules literals in rules and templates. Part 06 § 12.1 converts a model's
  reply. Part 04 § 4.4 says an offset counts in the stored `\r\n` text. No part says what a
  test's pinned text or stub may hold, or whether a `detect` stub's offsets are taken as stored
  or converted as a service's would be.
- **Guess:** the pinned `content` holds `\r\n`, and the span's `offset` (89) counts code points
  of that text. The stubbed reply holds `\n`, as a model would write it.

### F13. `dag.mmd` (small)

- **Writing:** the package folder.
- **Looked in:** part 01 § 1.1; 31 part 01 § 2; 31 part 07.
- **Found:** part 01 § 1.1 lists "`dag.mmd` the derived view" in the package folder and says no
  more. 31 says it is "committed for example packages, generated at publish", and that a
  committed one that differs fails CI. No 32 part says whether a source package must hold it.
- **Guess:** not written. No tool exists to derive it.

### F14. Two passages still refuse `item.id` with no exception (small)

- **Writing:** `nodes/sections/draft.md`, `if` and `alwaysRun`.
- **Looked in:** part 01 § 6.3; part 05 §§ 7.4 and 7.6; R202, R208.
- **Found:** part 05 § 7.6 lists as case 1, where `alwaysRun` is the way out: "a reader inside
  a loop whose per-item condition reads anything other than `item.value` and values outside the
  loop: a node inside the loop, `item.id`, `item.content`, `item.title` or any other member of
  `item`". Part 01 § 6.3 says the same in fewer words. Neither carries the exception for a
  folder loop that part 05 § 7.4 and part 03 § 1 carry (R202, R208).
- **Wrote:** the `if` reads `item.id`, with `"alwaysRun": null`, by R202.

### F15. Part 04's `agents.json` example (small)

- **Looked in:** part 01 § 17.1; part 04 § 3.3.
- **Found:** part 01 § 17.1 says `deployedName` "is written for every agent, and an entry
  without it is refused", and that `mediaTypes` "is always written". The `agents.json` example
  in part 04 § 3.3 has neither member.
- **Wrote:** nothing depends on it; the package names entries only.

### F16. A request's members in part 04 (small)

- **Looked in:** part 01 § 17.3; part 04 §§ 3.3 and 5.2; R223.
- **Found:** part 04 § 5.2 says a request is "each `{ method, path, contentType }`", and § 3.3
  says the same. The example under § 5.2 and part 01 § 17.3 have a fourth member, `body`
  (R223).
- **Wrote:** nothing depends on it.

### F17. What is open, and the last ruling (small)

- **Looked in:** `index.md`; `CONVENTIONS.md`; part 04 § 8.1; `design-rulings.md`.
- **Found:** `CONVENTIONS.md`: "92 are settled and three are left (E18, E26 and E76)".
  `index.md`: "93 are settled … Two are left: E18 and E26 … E76 was ruled on 2026-12-24
  (R203)". Both files say the rulings run to R231. Part 04 § 8.1 cites R232, and
  `design-rulings.md` holds R232 and R233. These files had uncommitted changes while this
  package was written, so the counts may be in motion.
- **Wrote:** nothing depends on it.

### F18. A test's `outputs` row in part 01 (small)

- **Looked in:** part 01 § 14.3; R187, R196.
- **Found:** the table says `outputs` holds "a stubbed value for every agent node instance that
  runs", marked "unchanged from 31". The dated note below it adds `detect` and `retrieve` nodes
  and generated classifiers. The table was not revised.
- **Wrote:** a stub for every `agent`, `detect` and `retrieve` instance and for the generated
  classifier, by R187 and R196.

## The rulings relied on most

| Ruling | Used for |
|---|---|
| R2 | `expect.reproducible` names every leaf of an object format; a list is one leaf |
| R4, R73, R104, R114 | `with` on the `detect` and `retrieve` nodes; the one argument `text`; a required input needs no guard |
| R11, R50, R110 | `dependsOn.model`: `true` from the letter, which is read as Markdown with OCR; `false` on the nodes that read only the enum or a boolean |
| R47 | The check is a root, with no `alwaysRun` and no `onEmpty` |
| R65 | The macro's `if` is a bare read of a required boolean |
| R68, R103 | The members of the macro's `classifier` struct |
| R184 | The file input in the test is `{ value, content }` |
| R187 | The generated classifier's key, `node.closing_route.visit_closing.review_reminder` |
| R191 | The folder lists `pdf` alone |
| R192 | The two placements of the macro are numbered 1 and 2 |
| R196 | Stubs for the `detect` and `retrieve` nodes under their row keys |
| R199 | No line of an array of lines holds a line break |
| R202, R208 | The body node's `if` reads `item.id` in a folder loop |
| R214 | One deliverable gated by a check that an input decides |
| R55 | `run.locale` in the test |
| E12 (accepted) | A file's value is `{ media_type, size, sha256 }` |

## What was checked, and what was not

- **Checked by script:** every JSON file and every JSON header parses; every id matches
  `^[a-z][a-z0-9_]*$` and is not reserved; every index lists exactly the files beside it; every
  `var`, placement, `in`, `case`, `with`, `returns`, `check` and test key names something in the
  package; every format field has a `title`.
- **Not checked:** types, gates, the formatter's derived members, the rendered text and both
  hashes. No 32 checker exists.
