# 07. Checks, deliverables and delivery

This part says how a package's results are judged and sent at specVersion 32: checks and check
loops, deliverables and their states, delivery folders and channels, the profile, delivery at the
end of a job, the release of a blocked deliverable, the recorded copy, the log of events after
the seal, and the hashed stages of a deliverable. It leans on part 01 for every member's name
and shape (§§ 10, 11 and 15 there), on part 03 for the rule language, on part 05 for loops and
gates, on part 08 for the record, and on part 06 of the 31 design for every rule 32 keeps.
Nothing here is built.

## 1. Checks

### 1.1 What a check is

32 keeps 31's model of a check with no ruling against it (31 part 06 § 1):

- **A check is verification, not production.** Nothing it produces goes into a document. It
  lives in `checks/`, is read as `check.<id>`, and has its own section in the record and in
  History (31 part 06 § 1).
- **A check is a `computed` leaf with an empty body.** Its `format` is always `check_result`
  and its `expression` returns one (31 part 06 § 1.1). The header's members are in part 01 § 10.
- **Only a `check.*` can gate a deliverable.** A `computed` node in `nodes/` or in a function
  may return a `check_result` as data, and it gates nothing (31 part 06 § 1.2).
- **Who reads what is unchanged.** Nodes and deliverables may read a check; a check may read
  nodes, inputs, other checks and a deliverable's `.content`, `.value` and `.state`; a
  deliverable may not read its own check (31 part 06 §§ 1.2 and 6.7).
- **A failing check never stops production.** Its effect comes only through what reads it
  (31 part 06 § 1.2).
- **Functions hold no checks** (31 part 06 § 3.3).

### 1.2 `expect` and `dependsOn` on a check

A check takes the same two structs as every node (`names.md`, H2). Part 01 § 10 has the table.

- **`dependsOn { model, run, profile }` replaces the three flags** `modelDerived`,
  `runDependent` and `profileCarrying`. The formatter works the three out and writes them; the
  author does not edit them (`names.md`, G6 and H2; `producers.md`, round 11).
- **`expect.reproducible` is written by the formatter,** since a check is `computed`
  (`names.md`, G15). `check_result` is an object, so the member is an object naming every leaf
  (`producers.md`, round 7), and a `computed` value carries every leaf `true`
  (`producers.md`, rounds 7 and 11).
- **`expect.reads` is the author's.** A check may write it to constrain what it reads, and
  publish refuses the package when any read could carry a flag the member names
  (`producers.md`, round 11; `names.md`, G16). Its keys are `model`, `run` and `profile`
  (`package-questions.md`, P35). `{}` constrains nothing, and the migration writes `{}` on every
  check (`migration-round.md`, A11). The rule is the same as on a deliverable; § 2.6 has it in
  full.
- **Publish refuses a check whose derived member is wrong or missing** and names the formatter
  as the fix (`producers.md`, round 11; `package-questions.md`, P42).
- **A gate check's `if` may still not read a value that can be `null`,** so a gate is never
  skipped by a missing value (31 part 06 § 1.1).

**Not ruled:** whether a check carries `alwaysRun`, and whether it carries `onEmpty` as a
`computed` node does. Part 01 § 10 records this; H2 names only `expect` and `dependsOn`.

**Not ruled:** how a check takes part in the derived gates of part 05. The gates round speaks of
nodes and their readers, and names a deliverable's `if` as a reader (`gates.md`, rulings 5 and
6). It does not say whether a check is given a derived gate of its own, or whether a check that
only a skipped deliverable names is recorded as not needed.

### 1.3 `check_result` and the three operations

- **`all_pass`, `count_pass` and `terms_subset` stay as built.** They return a `check_result`
  and judge only the elements that completed (`producers.md`, round 6; 31 part 06 § 2.2).
- **`check_result` keeps its one shape,** `{ pass, message, uncovered, untested, passed,
  total }`, with every member present (31 part 06 § 2.1). As a built-in format it carries a
  `title` on the format and on each field at 32 (`package-questions.md`, P34); the format file
  is part 02's.
- **`failWith` and `min` stay literals,** checked at publish (31 part 06 § 2.2).
- **An operation always returns a `check_result`, never `null`,** so a gate always has a result
  to read (31 part 06 § 2.2).

What the two aggregates do with a list that holds nothing to judge:

| The list | `all_pass(list, …)` | `count_pass(list, 0, …)` | Ruling |
|---|---|---|---|
| `null` (its loop did not run) | fails | passes | `quick-rulings.md`, #1461 |
| empty | fails | passes | `quick-rulings.md`, #1461 |
| every element skipped or not run | fails: nothing was judged | passes | 31 part 06 § 2.2 |

- **`all_pass` keeps failing on an empty or `null` list.** A gate that judged nothing has not
  passed. A package that accepts "nothing to judge" writes `count_pass(list, 0, …)`
  (`quick-rulings.md`, #1461). This matches the rule language's `all`, which is false on an
  empty or `null` list (`producers.md`, round 6).
- **32 has no "not judged" outcome.** A check passes or fails; there is no third result
  (`package-questions.md`, P6).
- **One new way to reach a `null` list at 32.** A production loop may now carry an `if` of its
  own, and when it is skipped its `.items` reads `null` (`gates.md`, rulings 1 and 3). An
  `all_pass` over that list fails, and a deliverable it gates is `blocked`. The author who
  wants the document released in that case writes `count_pass(list, 0, …)`, or gives the
  deliverable an `if`.

What the author sees: a refusal at publish for a `failWith` that is not a literal. What the
clinician sees: the check's row in History with its result, and a banner when it blocked a
deliverable (31 part 06 § 5). What the record holds: the check's row, with `pass` kept for the
life of the record (`producers.md`, round 7).

**Not ruled:** whether the built-in `check_result` marks its `passed` and `total` leaves
`"x-patientData": false`. 31 keeps the two counts for the life of the record
(`patient-data.md`, "Read and counted"). At 32 a number leaf is patient data by default and its
value is dropped after seven days unless the format marks it (`patient-data.md`, ruling 4). No
ruling says which holds for these two leaves.

### 1.4 Check loops

A check that runs once for each item of a production loop is a loop inside `checks/`
(31 part 06 § 3). It is a flow node and takes the members of part 01 § 8.

What 32 keeps (31 part 06 § 3):

- **It runs over a production loop's `.items`,** so each check item is paired with its
  production item by identity, never by position.
- **`item` is the `.items` element:** `item.value`, `item.nodes.<id>.value`, `item.state` and
  `item.reason`. Check items share the production items' ids.
- **The body holds checks only,** and the loop returns a list of `check_result`.
- **Each item's check runs as soon as that item's outputs are ready,** and takes no slot under
  the per-job ceiling.
- **The check's own `if` skips the items that did not run:**
  `{ "===": [ { "var": "item.state" }, "completed" ] }`.

What 32 changes:

| At 31 | At 32 | Ruling |
|---|---|---|
| `nodes`, `ret` | `body { nodes, returns }` | `names.md`, G5 and ruling 6 |
| `until`, `max` | `stop { until, max }` | `names.md`, G12 |
| `parallel` (boolean), `maxParallel` | `parallel`, an integer from 1 to 15 | `names.md`, G3 and G13 |
| no gate of its own | `if`, and `alwaysRun` beside it | `gates.md`, ruling 1; `names.md`, G17 |
| `"itemLabel": "label"` | removed; a loop has no member for naming its items | `names.md`, H16 |
| an element of `.items` carries `label` | it carries `title`, read as `item.title` | `names.md`, H23 |
| `"format": { "type": "array", "items": { "$ref": "check_result" } }` | a format name; an inline schema is refused | `formats.md`, #1426 |
| `reproducible`, the three flags | `expect`, `dependsOn` | `names.md`, G6, G7 and G15 |

- **The loop's `format` names a format file.** A "list of X" needs a format file with no
  exception (`formats.md`, #1426). The ruling speaks of inputs and nodes; a check loop is a flow
  node with a `format` member, so it follows the same rule. **Not ruled:** whether the registry
  gains a built-in format for a list of `check_result`, or each package writes its own file.
- **A check loop skipped by its own `if` reads as any skipped flow node:** state `skipped`, and
  its `.value` and `.items` read `null` (`gates.md`, ruling 3). An `all_pass` over it then
  fails (§ 1.3).
- **Not ruled:** how a check loop's items are named. At 31 a check item takes the production
  item's name through `"itemLabel": "label"` (31 part 06 § 3.1). At 32 that member is gone, and
  an item is named by its own `title` only when it is a file; otherwise by the loop's `title`
  and its position, with no field copied into a name (`names.md`, H16 and H30). An `.items`
  element is not a file, so read literally a check item is named "Section coverage 2" and no
  longer by its section. No ruling says this was meant. The element's `title` can still be
  read as `item.title` (`names.md`, H23).

### 1.5 Aggregates and the gate

- **A whole document is gated by one explicit aggregate check,** a `computed` check that
  returns one `check_result` and that the deliverable's `check` names. There is no "partly
  released" state (31 part 06 § 4).
- **Single sections are handled in the template,** by a body `if` on `check.x.value.pass` or on
  an item's state (31 part 06 § 4). A body `if` still tests recorded facts only, and whether a
  nullable object is there (`gates.md`, ruling 18).

### 1.6 A worked example

A made-up package, `example-checked-sections`, drafts each planned section in the loop
`node.sections` and checks that each draft covers the terms its plan names.

`formats/check_results.json`, the list format the check loop needs:

```json
{
  "$schema": "urn:consultologist:spec:31:dialect",
  "title": "Check results",
  "type": "array",
  "items": { "$ref": "check_result" }
}
```

The dialect's id at 32 is not ruled; the example writes 31's, as part 01 § 14.1 does.

`checks/part_coverage/index.json`, the check loop:

```json
{
  "kind": "for",
  "producer": "computed",
  "title": "Section coverage",
  "description": null,
  "format": "check_results",
  "if": null,
  "alwaysRun": null,
  "expect": { "reproducible": true, "reads": {} },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "in": "node.sections.items",
  "parallel": 15,
  "stop": { "until": null, "max": null },
  "body": { "nodes": ["coverage"], "returns": "check.part_coverage.coverage" }
}
```

`expect.reproducible` is written as a bare `true` here; the per-leaf form for a list of objects
is not ruled (part 01 § 6.4).

`checks/part_coverage/coverage.md`, the check in its body. Its header, with an empty body after
it:

```json
{
  "kind": "computed",
  "producer": "computed",
  "title": "Section covers its planned terms",
  "description": null,
  "format": "check_result",
  "if": { "===": [ { "var": "item.state" }, "completed" ] },
  "expect": {
    "reproducible": { "pass": true, "message": true, "uncovered": true, "untested": true,
                      "passed": true, "total": true },
    "reads": {}
  },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "expression": { "terms_subset": [ { "var": "item.nodes.planned_terms.value" },
                                    { "var": "item.nodes.section_terms.value" },
                                    "The section does not cover every term its plan names." ] }
}
```

`checks/all_sections_covered.md`, the aggregate that gates the note:

```json
{
  "kind": "computed",
  "producer": "computed",
  "title": "Every section covers its planned terms",
  "description": null,
  "format": "check_result",
  "if": null,
  "expect": {
    "reproducible": { "pass": true, "message": true, "uncovered": true, "untested": true,
                      "passed": true, "total": true },
    "reads": {}
  },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "expression": { "all_pass": [ { "var": "check.part_coverage.items" },
                                "Not every section covers its planned terms." ] }
}
```

What happens in three runs:

| The run | `check.part_coverage` | `check.all_sections_covered` | The note |
|---|---|---|---|
| nine sections, all cover their terms | 9 of 9 passed | passes | `released` |
| nine sections, two miss a term | 7 of 9 passed | fails with its `failWith` sentence | `blocked`; the clinician may release it (§ 6) |
| the plan names no section | an empty list | fails: nothing was judged | `blocked` |

An author who wants the third run released writes
`{ "count_pass": [ { "var": "check.part_coverage.items" }, 0, "…" ] }` in place of `all_pass`.

## 2. Deliverables

### 2.1 The file and its template

- **Each deliverable is a file,** `deliverables/<id>.md` or `deliverables/<folder>/<id>.md`: a
  JSON header, then a non-empty body that is its composition template (31 part 06 § 6.1). The
  header's members are in part 01 § 11.1.
- **Its id is its path:** `deliverables/patient/letter.md` is `deliverable.patient.letter`
  (31 part 06 § 6.1).
- **The template's reads are the deliverable's sources.** Publish derives them and writes them
  in `resolve.json` (31 part 06 § 6.1).
- **The template writes the headings.** Nothing invents one (31 part 06 § 6.5).
- **Deliverables are terminal.** No node and no other deliverable reads one; only checks do
  (31 part 06 § 6.7).
- **A deliverable has `title` in place of `label`.** It may be `""`, and the deliverable's id
  is then shown (`names.md`, H8, H15 and H24).
- **A deliverable has no `alwaysRun` and no `dependsOn`** (`names.md`, G9; part 01 § 11.1).

### 2.2 What a template reads, and strict formats

**The template reads** `node.*`, `input.*`, `snippet.*`, `check.*` except its own check,
`profile.*`, the `run.*` set and the `renderer.` pipe (31 part 06 § 6.3). It reads no
`macro.*` and no `part.*` (`macros-round.md`, M3; 31 part 06 § 6.3). Text for both a prompt and
a document is a snippet that a macro's body places (`macros-round.md`, M3).

**A deliverable's reads must match its format.** Conversions happen in nodes; the only
automatic step is escaping (31 part 06 § 6.4). The table is 31's, with 32's format names
(`input-kinds.md`, § Text formats):

| Deliverable `format` | May read | Refused |
|---|---|---|
| `{ "$ref": "markdown", "x-layout": "block" }` | block Markdown on its own line; inline Markdown inside a line; plain-text formats and `string` and `number` data, escaped | objects; a block Markdown read with text before or after it on its line |
| `plaintext` | plain-text formats; `string` and `number` data | any Markdown; a read no single format describes |
| an object format's name | exactly that format, as `{{ node.x.value }}` and nothing else | everything else |

- **Inline Markdown is refused as a deliverable's format** (31 part 06 § 6.1; part 01 § 11.1).
- **An object format is named.** An inline schema is refused (`formats.md`, #1426).
- **The escaping rules, the typing of the template's own literal text, and canonical JSON for
  an object deliverable are unchanged** (31 part 06 § 6.4).
- **The composed text uses `\r\n`,** the one form at 32 for stored files, text inside a run and
  delivered text. The hash in the record is then the hash of the bytes the clinician receives
  (`quick-rulings.md`, #1465, point 1).
- **A labelled choice's title is read after `.value`:** `{{ input.visit_kind.value.title }}`.
  31's `input.<id>.title` is refused (`names.md`, H32 and H33).
- **The publish warning for fixed text written for every item of `.items`** is unchanged
  (31 part 06 § 6.2).

### 2.3 `if`

`if` decides, before composition, whether the deliverable exists. It stays flat on the header
(`names.md`, H10).

- **`null` means always.**
- **It may read `input.*`, a node's `.value` and `run.*`.** It may not read `.content`,
  `check.*`, `profile.*` or a deliverable (31 part 06 § 6.3).
- **When it does not hold, the deliverable is `skipped`,** recorded with the condition's
  printed text and never the value it read (31 part 06 § 6.3).
- **A node that the `if` reads is used by it.** Publish counts a read by a deliverable's `if`
  when it derives that node's gate (`gates.md`, ruling 5). Part 05 has the gate model.

### 2.4 `check`

`check` names the one check that gates release, as `check.<id>`, or is `null` for an ungated
deliverable. It stays flat on the header (`names.md`, H10).

- **The gate is the deliverable's final proofread.** The check may read the composed text
  (`deliverable.<id>.content`) or only nodes. It runs after everything it reads, and release
  waits for it (31 part 06 § 7).
- **A check that returns `pass: false` blocks the deliverable.** So does a gate check that
  could not run (31 part 06 § 7).
- **A gate check skipped by its own `if` releases the deliverable,** recorded and shown as
  released because the check did not apply (31 part 06 § 7).
- **32 has no approval step for a deliverable that passes.** It goes out at once, as at 31.
  Whether a clinician approves a note is recorded in the EMR, which is not the engine's
  concern. The only review the engine asks for is the release of a blocked deliverable
  (`review-delivery.md`, ruling 1).
- **Gates cannot prevent every unused model call.** A check that blocks a finished deliverable
  is one of the cases; the statement is left to slice 4's plan (`gates.md`, "Left to slice 4's
  plan").

### 2.5 `onEmpty`

`onEmpty` replaces 31's `whenEmpty`. It is a struct, `{ "action": …, "sentence": … }`, always
written, with nothing in it `null` (`names.md`, rulings 21, 25 and 29). Part 01 § 7.1 has the
shared shape.

**Empty means** the composed text is empty after white space is trimmed. The template's own
fixed text counts as content (31 part 06 § 6.6).

| `action` | Effect | `sentence` | Ruling |
|---|---|---|---|
| `release` | the empty document is released and recorded | `false`, and only `false` | `names.md`, rulings 25 and 29; 31 part 06 § 6.6 |
| `hold` | not released; the state is `held`; the other deliverables go on | `true` for the engine's fixed sentence, or the author's string | the same |
| `fail` | the job fails, naming the deliverable | `true`, or the author's string | the same |

- **The engine's own sentence for an empty value does not exist yet.** Its wording goes to the
  sentence review, #1483 (`names.md`, ruling 29).
- **The publish warning stays:** a text deliverable with no `if` and the action `release`,
  where everything it reads may not run, is warned that it could be released with nothing in it
  (31 part 06 § 6.6). The sentence names `whenEmpty` at 31 and is reworded in the review
  (`audit.md`, facts of 2026-12-21, item 5).
- **The migration writes** `{ "action": "release", "sentence": false }` for 31's `"release"`,
  and `{ "action": "hold" or "fail", "sentence": true }` for the other two (`names.md`, "What
  the migration writes").
- **`held` and `failed` deliverables have nothing to release** (`review-delivery.md`,
  ruling 11).

**Not ruled:** where a deliverable's `sentence` is shown and recorded for `hold` and `fail`. At
31 a held deliverable is recorded as *held: empty* and a failed one fails the job "naming the
deliverable" (31 part 06 §§ 6.6 and 7); no ruling says which of those the sentence replaces.

**Not ruled:** whether an object-format deliverable can be empty at 32. See § 13.2, item 2.

### 2.6 `expect.reads`

A deliverable's `expect` holds `reads` alone, since a deliverable has no `reproducible`
(`names.md`, G16). It is the one member with which an author requires what a read may carry.

- **It names flags the template's reads must not carry.** Publish refuses the package when any
  read could carry a flag the member names (`producers.md`, round 11, "Requiring what a read
  may carry").
- **The keys are `model`, `run` and `profile`,** the same three as `dependsOn`
  (`names.md`, G7; `package-questions.md`, P35).
- **`{}` constrains nothing.** The migration writes it on every deliverable
  (`migration-round.md`, A11).
- **It is the guard that refuses.** A member the formatter rewrites cannot stop a publish; this
  one can (`producers.md`, round 11).
- **Not ruled:** the values a key may hold. The one example in the notes is `false`
  (part 01 § 6.4).

What the author sees: a refusal at publish that names the read. **Not ruled:** the refusal
sentence.

A fictional use: a consent text that must hold no model output. Its header:

```json
{
  "title": "Consent wording",
  "kind": "rendered",
  "description": ["Fixed wording only. No model output may reach this document."],
  "format": "plaintext",
  "if": null,
  "check": null,
  "onEmpty": { "action": "fail", "sentence": "The consent wording came out empty." },
  "expect": { "reads": { "model": false } }
}
```

Its body:

```text
{{ snippet.consent_wording.content }}

Date: {{ node.visit_date_text.content }}
```

If `node.visit_date_text` is a `computed` node that reads only an input, its `dependsOn.model`
is `false` and the package publishes. If an author later makes that node read an agent node's
output, the formatter writes `"model": true` on it, and publish refuses the deliverable.

### 2.7 The states

A deliverable ends in one of five states. 32 keeps 31's five and their order of evaluation
(31 part 06 § 7; `review-delivery.md`, "Read in the code").

| State | When | The job | What can follow |
|---|---|---|---|
| `skipped` | the header `if` did not hold | goes on | nothing |
| `failed` | composed empty with `onEmpty.action` `fail`, or the render failed | fails, naming the deliverable | nothing to release |
| `held` | composed empty with `onEmpty.action` `hold` | goes on | nothing to release |
| `blocked` | its gate check returned `pass: false`, or could not run | goes on | the clinician may release it for seven days (§ 6) |
| `released` | composed, and its check passed, was skipped by its own `if`, or is `null` | goes on | a delivery result for each destination (§ 5) |

- **`blocked` is a state; "not sent" is a delivery result** (31 part 06 § 7).
- **A blocked deliverable is kept.** Its row holds its composed hash, and its text is kept for
  seven days (31 part 08 § 10; `review-delivery.md`, "Read in the code").
- **What 32 changes: every block can be released by the clinician** (§ 6). At 31 a blocked
  deliverable is never delivered.
- **A test names a state** in `expect.deliverables` (part 01 § 14.3).

### 2.8 A worked example

`deliverables/note.md` in the package of § 1.6. Its header:

```json
{
  "title": "Follow-up note",
  "kind": "rendered",
  "description": null,
  "format": { "$ref": "markdown", "x-layout": "block" },
  "if": { "===": [ { "var": "input.write_note.value" }, true ] },
  "check": "check.all_sections_covered",
  "onEmpty": { "action": "hold", "sentence": true },
  "expect": { "reads": {} }
}
```

Its body:

```text
{{~ for s in node.sections.value ~}}
## {{ s.heading }}

{{ s.content }}

{{~ end ~}}
{{ profile.signature }}
```

| The run | What happens | State |
|---|---|---|
| `write_note` is `false` | the `if` does not hold; nothing is composed | `skipped` |
| every section passes | the text is composed, the gate passes | `released`, then delivered |
| two sections miss a term | the text is composed, the gate fails | `blocked`; kept seven days |

The template always writes the signature, so its text is never empty and `onEmpty` never acts
here. A template that held only the loop would be `held` when the plan named no section.

## 3. Delivery folders

### 3.1 `delivery { kinds, bundle }`

Delivery is declared on folders only. The root `deliverables/index.json` is required, and a
deliverable that is routed differently sits in a sub-folder, one level deep (31 part 06 § 8).
At 32 the folder's two delivery members are one struct, `"delivery": { "kinds": […],
"bundle": … }` (`names.md`, H4). Part 01 § 11.2 has the table.

- **`delivery.kinds` lists the kinds of destination.** `[]` means deliberately not delivered:
  the document is kept in History only (31 part 06 § 8).
- **`delivery.bundle` is `"zip"` or `null`.** `"zip"` sends the folder's deliverables together
  as one archive (31 part 06 § 8).
- **A bundle holds released deliverables only.** A held, skipped, failed or blocked one is left
  out, and History lists what was left out and why (31 part 06 § 8).
- **No inheritance between folders:** every `index.json` states its own delivery in full
  (31 part 06 § 8).
- **The package declares kinds, never addresses.** Packages are public; the account holds the
  addresses, and templates never read them (31 part 06 § 8).
- **Every folder index has a `title`** (`names.md`, H18).

### 3.2 The kinds and their channels

The four values are unchanged from 31 (`names.md`, H4; part 01 § 11.2).

| Kind | Channel in Milestone 40 | What is recorded | Ruling |
|---|---|---|---|
| `email` | email, by Microsoft Graph (§ 5) | sent, not sent or failed, with times | `review-delivery.md`, "Read in the code" |
| `pdf` | the same email, with each document as a password-protected PDF; the link-only message when the account has no document password or the attachments are over the message budget | sent, with the reason when it went link-only | 31 part 06 § 8; `review-delivery.md`, "Read in the code" |
| `emr` | none | not sent | `package-questions.md`, P39 |
| `zip` | none | not sent | `package-questions.md`, P39 |

- **`emr` and `zip` are not built in Milestone 40.** They stay "recorded as not sent"
  (`package-questions.md`, P39). 31 had named Milestone 40 for them (31 part 06 § 8).
- **A package may still declare them.** The job runs, the deliverable is produced, and that
  destination's result is "not sent" with its sentence (31 part 06 § 8).
- **A copy is not a value of `delivery.kinds`.** It is recorded when the clinician copies
  (§ 7); an author never writes it.

**Not ruled:** whether the account's section that maps kinds to endpoints is built in
Milestone 40. 31 planned it together with the two channels (31 part 06 § 8), and P39 speaks of
the channels only.

**Not ruled:** what a destination of kind `email` alone sends. The 31 design defines the `pdf`
kind's message and its link-only fallback, and the review round reads the code as "a link-only
message, or password-protected PDFs when the account has `delivery.documentPassword`"
(`review-delivery.md`, "Read in the code"). Neither says what the `email` kind sends when the
folder does not also list `pdf`.

### 3.3 An example

```
deliverables/
  index.json
  note.md
  referral_pack/
    index.json
    gp_letter.md
    summary.md
```

`deliverables/index.json`:

```json
{
  "title": "Documents for the clinic",
  "description": null,
  "items": ["note", "referral_pack"],
  "delivery": { "kinds": ["pdf"], "bundle": null }
}
```

`deliverables/referral_pack/index.json`:

```json
{
  "title": "Referral pack",
  "description": ["Sent together to the family doctor."],
  "items": ["gp_letter", "summary"],
  "delivery": { "kinds": ["email", "emr"], "bundle": "zip" }
}
```

In a run where both letters are released, the pack's `email` destination is delivered and its
`emr` destination is recorded as not sent. In a run where `summary` is blocked, the bundle
holds `gp_letter` alone, and History lists `summary` as left out and why.

## 4. The profile

The profile is the closed list of personal fields about the clinician that a template may read:
`name`, `credentials`, `organisation`, `signature` and `closing` (31 part 06 § 10.1). The
registry's `profile.json` is in part 01 § 15. No round changed its rules; what changes is
naming.

- **Each field has a `title` in place of `label`** (`names.md`, H8).
- **`signature` and `closing` are block Markdown,** written
  `{ "$ref": "markdown", "x-layout": "block" }`; the other three are `string`
  (31 part 06 § 10.1; `input-kinds.md`, § Text formats).
- **`profileCarrying` is now `dependsOn.profile`** (`names.md`, G6), and an author may forbid
  profile text in a node's, a check's or a deliverable's reads with
  `"expect": { "reads": { "profile": false } }` (`package-questions.md`, P35).

What may read it is unchanged (31 part 06 § 10.2):

| Place | `profile.*` |
|---|---|
| a deliverable's template | yes |
| a macro's body | yes: it is rendered into the reply and never sent to a model |
| a snippet's body placed in either of those | yes |
| a prompt, a `rendered` node, a part, a macro's instruction, a snippet placed in a prompt | no: the clinician's details are not sent to a model |
| a condition or a `computed` expression, a deliverable's `if` included | no |
| a value that carries profile text | deliverables only |
| inside a function | only as a parameter passed in, and then only to macro bodies |

Also unchanged:

- **A missing field refuses the job before it starts.** The package's needs are known from
  `resolve.json`. An empty or white-space value counts as not set (31 part 06 § 10.4).
- **`profile.signature` is the account's chosen block,** and the record names the block's id,
  never its text (31 part 06 § 10.3).
- **Each profile read is recorded by hash,** and the text follows the seven-day rule
  (31 part 06 § 10.5).
- **The Editor previews with the registry's fictional values** (31 part 06 § 10.6).
- **The account's time zone is an account setting, not a profile field** (31 part 06 § 10.7).
  The locale is an account setting too, unless the package fixes its own (part 01 § 4).

**Not ruled:** whether `profile.json` carries a `title` at its top (part 01 § 15).

**Not ruled:** whether a classifier's `body`, a `question`, or an author's
`prompt.markers.sentence` may read `profile.*`. All three are sent to a model, so 31's rule
"the clinician's details are not sent to a model" would refuse them, but they are new places
at 32 and no ruling lists them.

## 5. Delivery at the end of a job

### 5.1 When

- **Delivery is automatic at the end of a job.** Nothing is delivered until every
  deliverable's state is final and the job has succeeded. A job that fails delivers nothing
  (31 part 06 § 8; `review-delivery.md`, "Read in the code").
- **The job enters `delivering`,** with the document viewable throughout. Delivery runs once
  for each destination of each released deliverable (31 part 09 § 3.8).
- **Each destination gets its own result:** sent, not sent with a reason, or failed
  (31 part 06 § 8).
- **A failed delivery is retried** three times inside a 15-minute window. Both numbers are
  engine settings. After the last, the result is failed, the operator is alerted, and History
  says to copy the note instead (31 part 09 § 3.8).
- **The record is sealed when delivery ends,** and the record's hash is set then
  (31 part 09 § 3.8; `review-delivery.md`, "Read in the code"). Everything later goes into the
  log of § 8.

### 5.2 The email

- **Email goes through Microsoft Graph `sendMail`** (`review-delivery.md`, "Read in the
  code").
- **The message is link-only, or carries password-protected PDFs.** PDFs are sent when the
  account has a document password; with no password no PDF is sent, and the link-only message
  goes instead. So no unencrypted PDF ever leaves the engine (`review-delivery.md`, "Read in
  the code"; 31 part 06 § 8).
- **Attachments over the message budget are dropped whole,** and the link-only message goes
  instead (31 part 06 § 8).
- **PDFs are made at send time and never stored** (`review-delivery.md`, "Read in the code").
- **Each PDF carries the job id in its footer** (`review-delivery.md`, ruling 14). Its place
  and wording are left to slice 5's plan.
- **The engine stops saving sent messages to Sent Items** (`review-delivery.md`, ruling 5). At
  31 the service mailbox keeps every sent message with its attachments, outside the seven-day
  rule. The change is in shared code, so it applies to 31 jobs too. **Not checked:** what the
  service mailbox holds now, and whether anyone relies on it to trace a sent message
  (`review-delivery.md`, "Not checked").
- **"Sent" means Microsoft Graph accepted the request.** No delivery status is read back
  (`review-delivery.md`, "To state in the design").
- **A job whose every deliverable is blocked or held still sends one link-only message,**
  saying that no document could be sent, with the History link. It holds no clinical text
  (31 part 06 § 8).
- **The delivery address and the account's choice to be emailed are read once, when the job
  starts;** the password is read at the attempt (31 part 06 § 8).

### 5.3 An example

A fictional account has a delivery address and a document password. Its job on the package of
§ 3.3 releases `note`, `gp_letter` and `summary`.

1. Every deliverable's state is final and the job has succeeded. The job enters `delivering`.
2. The root folder lists `pdf`. The engine renders `note` to a PDF with the job id in its
   footer, encrypts it with the account's password, and asks Graph to send the message. Graph
   accepts: the destination's result is sent.
3. The pack lists `email` and `emr` with a `zip` bundle. The `email` destination is sent. The
   `emr` destination is recorded as not sent.
4. Delivery ends, and the record is sealed.

The same job on an account with no document password sends the link-only message for the
`pdf` destination. Its result is still sent, with the reason that there is no document password.

## 6. The release of a blocked deliverable

At 31 a blocked deliverable is withheld and never delivered. At 32 the clinician has the final
say on every blocked deliverable (`review-delivery.md`, ruling 3).

### 6.1 The rules

- **One release path serves every block.** 32 has no "never overridable" member and no levels
  (`review-delivery.md`, ruling 3).
- **Who:** only the signed-in user of the job's owning account. An organisation role waits
  until roles exist (`review-delivery.md`, ruling 2).
- **How:** the clinician sees the check's result, writes a reason and releases. The reason is
  required (`review-delivery.md`, ruling 3).
- **The reason is free text.** Its text is dropped after seven days and its hash is kept
  (`review-delivery.md`, ruling 3).
- **A check that could not run:** the deliverable is released the same way, and the screen
  says the check did not run. The log entry says which of the two it was, a failed check or a
  check that did not run, so a stronger warning can be added later
  (`review-delivery.md`, ruling 10).
- **When:** only while the blocked text exists, which is seven days
  (`review-delivery.md`, ruling 11).
- **`held` and `failed` deliverables have nothing to release**
  (`review-delivery.md`, ruling 11).
- **A migrated package's blocks become releasable.** No package member turns this off; it is a
  change from 31 that reaches every package (`review-delivery.md`, ruling 3).

### 6.2 What a release does

- **It sends the deliverable to its declared destinations at once, and enables Copy**
  (`review-delivery.md`, ruling 11).
- **A destination of kind `emr` or `zip` is still recorded as not sent.** Releasing a blocked
  deliverable whose only kind is `emr` enables Copy and nothing more
  (`package-questions.md`, P39).
- **A deliverable in a bundle is sent alone,** to its destinations. The bundle is not sent
  again (`package-questions.md`, P40).
- **The released document carries no mark.** The release is shown in the log and in History
  (`review-delivery.md`, ruling 12).
- **The sealed record is not reopened.** The release, and the delivery it causes, are entries
  in the log of § 8 (`review-delivery.md`, ruling 7).
- **From its release on, the deliverable is offered as a previous-run input.** It is not
  offered while blocked (`package-questions.md`, P41). At 31 an earlier run offers its released
  deliverables only (31 part 09 § 5.1).

### 6.3 What each party sees

| Who | Before the release | After the release |
|---|---|---|
| the clinician, in History | the banner that the document was blocked, the check's result or the statement that the check did not run, the text with copy prevented, and a Release button with a field for the reason | the release in the log, Copy enabled, and each destination's result |
| the receiver | nothing | the document, with no mark on it |
| the record | the deliverable's row with the state `blocked` and its composed hash | the same sealed row; a `release` entry and a `delivery` entry in `events` |

The banner and the prevented copy are 31's (31 part 06 § 5; 31 part 09 § 6.4). The Release
button, the Copy button and the log are Milestone 40's Web work (§ 10).

### 6.4 An example

A fictional job composes `note` and its gate fails with "7 of 9 sections passed". The job
completes; `note` is `blocked` and nothing of it is delivered. The record is sealed.

Two days later the clinician who owns the job opens it in History, reads the check's result,
types the reason "Sections 4 and 6 do not apply to this visit" and presses Release.

1. The engine checks that the signed-in user is of the job's owning account, that the reason
   is there, and that the blocked text still exists.
2. It appends a `release` entry to the job's `events`. The entry says that the check failed
   (and not that it could not run), and holds the hash of the reason.
3. It sends `note` to the root folder's destinations, here one `pdf` destination, and appends
   a `delivery` entry.
4. Copy is enabled for `note`, and the note is offered as a previous-run input from now on.

Five days after that, the reason's text and the note's text are dropped. The entries and their
hashes stay for the life of the record.

On day eight no release is possible: the blocked text no longer exists.

The gaps in this flow are listed in § 13.1: what an entry's members are called, what happens
when the send fails, and what the reason must hold.

## 7. Copy

At 31 Copy note runs in the browser only and makes no call to the Api
(`review-delivery.md`, "Read in the code"). At 32 a copy is recorded.

- **A copy is recorded as a delivery of kind "copy":** who, when, and the hash of the copied
  text. The Web calls the Api for it (`review-delivery.md`, ruling 6). In the log its entry's
  kind is `copy` (`names.md`, ruling 17). § 13.2, item 1, quotes the two wordings.
- **A manual copy of part of the text is recorded as a partial copy,** with who, when and the
  hash of the selection. Its entry's kind is `copy_partial`
  (`review-delivery.md`, ruling 17; `names.md`, ruling 17).
- **The hash of a selection is handled as patient data.** A selection can be one word, so its
  hash can be reversed by trying values (`review-delivery.md`, ruling 17; `patient-data.md`,
  ruling 13).
- **A copy goes ahead when its recording fails,** with a visible warning, and the page keeps
  trying to record it (`review-delivery.md`, ruling 16).
- **The log shows uses of copy on the page:** the button, and a manual select-and-copy. A
  screenshot, a printout or retyping cannot be seen (`review-delivery.md`, ruling 16).
- **A blocked deliverable's text cannot be copied until it is released**
  (31 part 09 § 6.4; `review-delivery.md`, ruling 11).
- **A 31 job's Copy stays unrecorded** (`package-questions.md`, P38).

An example. A clinician opens a released note in History and presses Copy. The page puts the
text on the clipboard and calls the Api, which appends a `copy` entry with the account, the
time and the hash of the copied text. Later the clinician selects one paragraph by hand and
copies it; the page reports a `copy_partial` entry with the hash of that paragraph. If the
network is down, the text is still copied, the page shows a warning, and it retries the
recording.

**Not ruled:** whether Copy copies the plain-text projection or the Markdown. It is left to
slice 5's plan (`review-delivery.md`, "Left to slice 5's plan"), and it decides which text the
`copy` entry's hash is taken over.

## 8. The log of events after the seal

- **Events after the seal go into a log beside the sealed record.** The record is never
  reopened (`review-delivery.md`, ruling 7).
- **The log is the record's `events`** (`names.md`, ruling 17).
- **Its entries are chained.** Each entry holds the hash of the entry before it, and the first
  holds the record's hash (`review-delivery.md`, ruling 7).
- **An entry holds ids, times and hashes,** and the account's internal id and its email
  (`review-delivery.md`, rulings 7 and 13). The email is the clinician's own data.
- **Entries are kept for the life of the record** (`review-delivery.md`, ruling 7).
- **A closed account's email stays in its entries.** Either the whole set is deleted with
  every account detail, or, where records must be kept, the contact stays so a document can be
  matched to the person responsible for it (`review-delivery.md`, ruling 19). **Not checked:**
  what account closure does to records today (`review-delivery.md`, "Left to slice 5's plan").
- **Values in the record of a 32 job are snake_case** (`names.md`, G21).

The kinds of entry (`names.md`, ruling 17):

| Kind | Written when | What the rulings say it holds |
|---|---|---|
| `release` | a clinician releases a blocked deliverable | the hash of the reason; whether the check failed or could not run (`review-delivery.md`, rulings 3 and 10) |
| `delivery` | a deliverable is delivered after the seal, as a release does | not said beyond the common members |
| `copy` | the Copy button, or a manual copy of the whole text | who, when, the hash of the copied text (`review-delivery.md`, ruling 6) |
| `copy_partial` | a manual copy of part of the text | who, when, the hash of the selection (`review-delivery.md`, ruling 17) |

`edit` joins the kinds with in-app editing, #1616, in Milestone 41 (`names.md`, ruling 17).

- **"Download record" gives the sealed record and its log together**
  (`review-delivery.md`, ruling 18; `package-questions.md`, P45).
- **History shows the log** (`review-delivery.md`, ruling 9).
- **The design is to be looked at again after the move to XML:** #1615, in Milestone 44
  (`review-delivery.md`, ruling 7).

No JSON example of an entry is given: no ruling names an entry's members, so any example would
be invented. The record's member names are left to slice 5's plan (`names.md`, H1).

## 9. The hashed stages of a deliverable

At 31 no delivered bytes are hashed: the record holds the composed text's hash and, for each
destination, a result with times (`review-delivery.md`, "Read in the code"). 32 hashes more
stages (`review-delivery.md`, ruling 4):

| Stage | Hashed at 32 | Note |
|---|---|---|
| the composed text | yes, as at 31 | the `\r\n` form, which is what is delivered (`quick-rulings.md`, #1465) |
| the plain-text projection | yes | what the projection is at 31 is left to slice 5's plan |
| each attachment, as sent | yes | for a PDF, the encrypted bytes |
| the message body, as sent | yes | Graph builds the message, so its full bytes are not available to hash |
| the unencrypted PDF | no | the engine never sends one, so the hash would match no file anyone holds |

- **The unencrypted PDF's hash, and the promise that a PDF re-renders byte for byte, go to
  Milestone 42 with #1540** (`review-delivery.md`, ruling 4). **Not measured:** whether two
  renders of one PDF give the same bytes (`review-delivery.md`, "Not measured").
- **Milestone 40 shows the hashes in History.** A "check this file" page waits for Milestone
  41; until then a holder compares with any SHA-256 tool (`review-delivery.md`, ruling 15).

What the holder of a file can do: compute the SHA-256 of the attachment they received and
compare it with the hash History shows for that destination.

**Not ruled:** where each hash sits in the record (on the deliverable's row, on a delivery row,
or in a `delivery` entry of `events` for a release), and the members' names.

## 10. What applies to which jobs, and the Web work

- **The recorded copy, the log and release apply to 32 jobs only**
  (`package-questions.md`, P38).
- **A 31 job's blocked deliverable stays withheld,** and its Copy stays unrecorded
  (`package-questions.md`, P38).
- **One change is in shared code and so reaches 31 jobs too:** the engine stops saving sent
  messages to Sent Items (`review-delivery.md`, ruling 5).

The Web work of Milestone 40 is the smallest that lets a release be tried on dev
(`review-delivery.md`, rulings 9 and 15):

| Built in Milestone 40 | Waits for Milestone 41 |
|---|---|
| a Release button with its reason | every other screen |
| the Copy button calling the Api | in-app editing of a composed deliverable (#1616) |
| the log shown in History | a "check this file" page |
| the hashes shown in History | the Editor running the formatter (`package-questions.md`, P42) |

- **In-app editing is #1616, in Milestone 41.** An edit is to be recorded as the hash of the
  text before and after, with who and when, and no hash of the diff. The owner leans to each
  changed span getting a "clinician" producer; that design is #1616's
  (`review-delivery.md`, ruling 8).
- **The slices are tried on dev through the Api and scripts** (`package-questions.md`, "Not
  questions after all").

## 11. The email door, as it concerns delivery

The mailbox stays the only email door (`input-kinds.md`, the kinds table). How an email fills
inputs is part 02's: the `email_body` channel, attachments named after inputs, and a required
input's default (`package-questions.md`, P10 to P14). For this part:

- **A job started by email ends as any job ends.** Its released deliverables are delivered to
  the kinds its folders declare, by the rules of § 5.
- **A refusal is answered with its sentence.** A job refused at its start tells the sender
  why: a required input that was not supplied, an unnamed attachment, a missing profile field
  or time zone (`package-questions.md`, "Read first" of round C, and P14; 31 part 06
  §§ 10.4 and 10.7).
- **A job whose every deliverable is blocked or held still sends the link-only message** of
  § 5.2 (31 part 06 § 8).
- **Not ruled:** what an email sender is told when their deliverable is blocked, and after a
  release. Both are left to slice 5's plan (`review-delivery.md`, "Left to slice 5's plan").
- **A release is made in the Web by the signed-in user of the owning account**
  (`review-delivery.md`, rulings 2 and 9). No ruling gives the email door a way to release.

## 12. Changes from 31

| Where | 31 | 32 | Ruling |
|---|---|---|---|
| Check, check loop | `label` | `title`, may be `""` | `names.md`, H8 and H15 |
| Check, check loop | `reproducible` | `expect.reproducible`, an object naming every leaf on a check | `names.md`, G7 and G15; `producers.md`, round 7 |
| Check, check loop | `modelDerived`, `runDependent`, `profileCarrying` | `dependsOn { model, run, profile }` | `names.md`, G6 and H2 |
| Check, check loop, deliverable | none | `expect.reads` | `names.md`, G16; `package-questions.md`, P35 |
| Check loop | `nodes`, `ret` | `body { nodes, returns }` | `names.md`, G5 |
| Check loop | `until`, `max` | `stop { until, max }` | `names.md`, G12 |
| Check loop | `parallel` (boolean), `maxParallel` | `parallel`, an integer from 1 to 15 | `names.md`, G13 |
| Check loop | no gate of its own | `if`, with `alwaysRun` beside it | `gates.md`, ruling 1; `names.md`, G17 |
| Check loop | `"itemLabel": "label"` | removed | `names.md`, H16 |
| Check loop | an inline list format | a named format | `formats.md`, #1426 |
| An element of `.items` | `label` | `title` | `names.md`, H23 |
| `all_pass` on an empty or `null` list | fails; to be revisited in #1461 | fails; settled, and no "not judged" outcome | `quick-rulings.md`, #1461; `package-questions.md`, P6 |
| Deliverable | `label` | `title` | `names.md`, H8 |
| Deliverable | `"whenEmpty": "release"`, `"hold"` or `"fail"` | `onEmpty { action, sentence }` | `names.md`, rulings 21, 25 and 29 |
| Deliverable `format` | `markdown_block` | `{ "$ref": "markdown", "x-layout": "block" }` | `input-kinds.md`, § Text formats |
| Deliverable template | a choice's title as `input.<id>.title` | `input.<id>.value.title` | `names.md`, H32 |
| Deliverables folder | `delivery`, `bundle` | `delivery { kinds, bundle }` | `names.md`, H4 |
| Deliverables folder | no display name | `title` | `names.md`, H18 |
| `emr` and `zip` channels | planned for Milestone 40 | not built in Milestone 40; recorded as not sent | `package-questions.md`, P39 |
| Profile field | `label` | `title` | `names.md`, H8 |
| Profile `signature`, `closing` | `markdown_block` | `{ "$ref": "markdown", "x-layout": "block" }` | `input-kinds.md`, § Text formats |
| A blocked deliverable | withheld; never delivered | the clinician may release it within seven days, with a required reason | `review-delivery.md`, rulings 2, 3 and 11 |
| A blocked deliverable as a previous-run input | not offered | offered from its release on | `package-questions.md`, P41 |
| Copy | in the browser only; not recorded | recorded through the Api: `copy` and `copy_partial` | `review-delivery.md`, rulings 6 and 17 |
| After the seal | nothing is recorded | the record's `events`, a chained log | `review-delivery.md`, ruling 7; `names.md`, ruling 17 |
| Hashes of what is delivered | the composed text | also the plain-text projection, each attachment and the message body | `review-delivery.md`, ruling 4 |
| A PDF's footer | no job id | the job id | `review-delivery.md`, ruling 14 |
| Sent Items | every sent message is saved | not saved; for 31 jobs too | `review-delivery.md`, ruling 5 |
| Line endings of composed and delivered text | `\n` | `\r\n` | `quick-rulings.md`, #1465 |
| "Download record" | the record | the sealed record and its log together | `package-questions.md`, P45 |

## 13. Not ruled, and left to the plans

### 13.1 Gaps

Checks:

1. **A check's `alwaysRun` and `onEmpty`:** whether a check carries either (§ 1.2; part 01
   § 10).
2. **A check in the derived gates:** whether a check gets a derived gate and a skip reason of
   its own (§ 1.2).
3. **`check_result`'s `passed` and `total`:** whether the built-in format marks them
   `"x-patientData": false`, so they are kept for life as at 31 (§ 1.3).
4. **A list of `check_result`:** a built-in format, or a file in each package (§ 1.4).
5. **The names of a check loop's items,** now that `itemLabel` is gone (§ 1.4; § 13.2,
   item 3).
6. **`expect.reproducible` on a check loop,** whose format is a list of objects: the per-leaf
   form is not ruled (part 01 § 6.4).

Deliverables:

7. **`expect.reads`:** the values a key may hold, and the refusal sentence (§ 2.6).
8. **A deliverable's `onEmpty.sentence`:** where it is shown and recorded for `hold` and
   `fail` (§ 2.5).
9. **An object-format deliverable and `onEmpty`** (§ 13.2, item 2).
10. **The engine's fixed sentence for an empty value:** its wording goes to #1483
    (`names.md`, ruling 29).

Delivery folders and channels:

11. **The account's kind-to-endpoint section:** whether Milestone 40 builds it (§ 3.2).
12. **The `email` kind alone:** what it sends when the folder does not list `pdf` (§ 3.2).

The profile:

13. **`profile.json`'s own `title`** (part 01 § 15).
14. **`profile.*` in a classifier's `body`, a `question` and a marker `sentence`** (§ 4).

Delivery, release, copy and the log:

15. **The job id in the PDF footer:** its place and wording, left to slice 5's plan; and
    whether a 31 job's PDF carries it, since PDFs are made in shared code and P38 names only
    the copy, the log and release.
16. **The reason for a release:** whether a reason of only spaces is refused, and any limit on
    its length.
17. **A release's delivery that fails:** whether § 5.1's retries, window and operator alert
    apply to it, and whether a release can then be tried again.
18. **A release made twice, or undone:** nothing says whether a released deliverable can be
    released again or its release withdrawn.
19. **A blocked deliverable in a job that failed:** whether it can be released. A failed job
    delivers nothing (31 part 06 § 8), and ruling 11 does not name this case.
20. **A released deliverable from a bundle:** how "sent alone" is formed where the folder's
    bundle is `zip` (as a plain attachment, or an archive of one).
21. **The link-only message after a release:** a job whose every deliverable was blocked has
    already sent "no document could be sent"; what the later message says is not ruled.
22. **What an email sender is told** when their deliverable is blocked, and after a release
    (slice 5's plan).
23. **Copy:** whether it copies the plain-text projection or the Markdown (slice 5's plan);
    whether a manual copy of the whole text is a `copy` or a `copy_partial`; and who may copy
    a note besides the job's owner.
24. **The log:** its storage, its order under two events at once, and its storage version
    (slice 5's plan); each entry's member names; what a `delivery` entry holds; what is
    written when the account has no email, which the code allows.
25. **The hashed stages:** what the plain-text projection is (slice 5's plan); where each hash
    sits in the record and what it is called (§ 9).
26. **The record's members for this topic:** the deliverable row's and the delivery row's
    names at 32 are slice 5's (`names.md`, H1); part 08 states what is ruled.
27. **Account closure:** what `AccountClosure` does to records today, checked against ruling 19
    (slice 5's plan).
28. **The statement that gates cannot prevent every unused call,** a check that blocks a
    finished deliverable among its cases (slice 4's plan).
29. **In-app editing:** its whole design is #1616's, in Milestone 41.

### 13.2 Places where two texts disagree and no later ruling settles it

1. **A copy: a delivery, or a kind of its own.**
   `review-delivery.md`, lines 59 and 60: "**A copy is recorded** as a delivery of kind "copy":
   who, when, and the hash of the copied text."
   `names.md`, lines 80 and 81: "**The log after the seal is the record's `events`,** with the
   kinds `release`, `delivery`, `copy` and `copy_partial`".
   The first makes a copy one kind of delivery; the second, later the same day, lists `copy`
   beside `delivery` as a kind of event. This part states both in § 7 and writes the entry's
   kind as `copy`. Whether a copy is also listed among a deliverable's deliveries is not said.
2. **An empty object, and an object-format deliverable.**
   31 part 06, lines 534 and 535: "**An object-format deliverable is never empty** …: its
   canonical JSON is never blank, so `whenEmpty` has no effect there, but is still written".
   `package-questions.md`, lines 224 and 225: "**P32. An object is empty when every member is
   `null`, blank text or an empty list.** A boolean, number or choice is never empty".
   P32 answers a question about node replies and does not name deliverables. This part keeps
   31's rule out of § 2.5's table and marks the point as not ruled.
3. **The names of a check loop's items.**
   31 part 06, lines 165 to 167: "**Check items are named with `"itemLabel": "label"`** …: the
   `.items` element's own `label`, which carries the production item's name".
   `names.md`, lines 468 to 470: "an item is named by its own `title` when it is a file that
   has one, and by the loop's `title` and its position otherwise. No field is copied into a
   name".
   `names.md`, lines 360 and 361, read before H16, notes that such a loop "writes
   `"itemLabel": "label"`" and that under H8 the member is `title`; it does not say what
   happens when `itemLabel` goes. This part states H30's literal result in § 1.4 and marks it
   as not ruled.
4. **`onInvalid` on a deliverable.**
   `names.md`, lines 107 and 108: "**`onInvalid` and `onEmpty` each hold a struct, `{ "action":
   …, "sentence": … }`,** on nodes and on deliverables."
   Part 01 § 11.1 gives a deliverable `onEmpty` only, as the 31 schema does and as the same
   ruling's action list ("a deliverable's are `release`, `hold` and `fail`") implies. This part
   keeps to part 01: a deliverable has no `onInvalid`.

### 13.3 Rulings that rest on something not measured or not checked

- **Hashing each attachment** rests on PDFs that are made at send time and never stored.
  Whether two renders of one PDF give the same bytes was not measured, so a holder can check
  the file that was sent, and nobody can yet re-make it (`review-delivery.md`, "Not
  measured").
- **Stopping the save to Sent Items** was ruled without checking what the service mailbox
  holds now, or whether anyone relies on it to trace a sent message. Copies are still made
  there until slice 5 is built (`review-delivery.md`, "Not checked").
- **Keeping a closed account's email in its log entries** was ruled without reading what
  account closure does to records today (`review-delivery.md`, "Left to slice 5's plan").
- **"Download record"** rests on the agent's reading of an answer numbered for another
  question; the owner confirmed the reading (`package-questions.md`, P45).
- **Releasable blocks in a migrated package** are one of the changes with no stated check: the
  lighter proof of the migration is "the package publishes at 32, and an agent reads one run on
  dev", and it does not compare a 32 package with its 31 version (`audit.md`, round A, item 3;
  `migration-round.md`, A7 and A20).
- **An account's email can be absent,** read in the code; the ruling that each log entry holds
  it does not say what is written then (`review-delivery.md`, ruling 13).
- **The `null` list from a skipped production loop** (§ 1.3) follows from two rulings read
  together (`gates.md`, ruling 3; `quick-rulings.md`, #1461). No note states the combined
  effect on a gated deliverable, and how many fixture packages it reaches was not counted.
