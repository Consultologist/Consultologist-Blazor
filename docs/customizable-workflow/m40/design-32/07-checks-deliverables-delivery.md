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
- **A check is always a root, as a deliverable is.** It runs unless its own `if` says no
  (`design-rulings.md`, R47). Publish derives no gate for it, and it has no skip reason but its
  own `if`.
- **What a check reads is needed whenever the check's `if` holds.** So an agent node that only
  a check reads runs, as at 31 (`design-rulings.md`, R47). Part 05 has the gate model.

### 1.2 `expect` and `dependsOn` on a check

A check takes the same two structs as every node (`names.md`, H2). Part 01 § 10 has the table.

- **`dependsOn { model, run, profile }` replaces the three flags** `modelDerived`,
  `runDependent` and `profileCarrying`. The formatter works the three out and writes them; the
  author does not edit them (`names.md`, G6 and H2; `producers.md`, round 11).
- **`expect.reproducible` is written by the formatter,** since a check is `computed`
  (`names.md`, G15). `check_result` is an object, so the member is an object naming every leaf
  (`producers.md`, round 7; `design-rulings.md`, R2), and a `computed` value carries every leaf
  `true` (`producers.md`, rounds 7 and 11). A list is one leaf, so `uncovered` and `untested`
  are each named once (`design-rulings.md`, R2).
- **`expect.reads` is the author's.** A check may write it to constrain what it reads, and
  publish refuses the package when any read could carry a flag the member names
  (`producers.md`, round 11; `names.md`, G16). Its keys are `model`, `run` and `profile`
  (`package-questions.md`, P35). `{}` constrains nothing, and the migration writes `{}` on every
  check (`migration-round.md`, A11). A key holds `false` and nothing else, on a node, a check
  and a deliverable alike (`open-decisions-proposals.md`, E32). The rule is the same as on a deliverable; § 2.6 has
  it in full.
- **Publish refuses a check whose derived member is wrong or missing** and names the formatter
  as the fix (`producers.md`, round 11; `package-questions.md`, P42).
- **A gate check's `if` may still not read a value that can be `null`,** so a gate is never
  skipped by a missing value (31 part 06 § 1.1).

- **A check carries no `alwaysRun` and no `onEmpty`** (`design-rulings.md`, R47). It is a root
  (§ 1.1), so it has no derived gate for `alwaysRun` to set aside. Of the structs every node
  takes it has `expect` and `dependsOn` only (`names.md`, H2).
- **A check that only a skipped deliverable names still runs,** unless its own `if` says no
  (`design-rulings.md`, R47).

### 1.3 `check_result` and the three operations

- **`all_pass`, `count_pass` and `terms_subset` stay as built.** They return a `check_result`
  and judge only the elements that completed (`producers.md`, round 6; 31 part 06 § 2.2).
- **`check_result` keeps its one shape,** `{ pass, message, uncovered, untested, passed,
  total }`, with every member present (31 part 06 § 2.1). As a built-in format it carries a
  `title` on the format and on each field at 32 (`package-questions.md`, P34); the format file
  is part 02's.
- **`failWith` and `min` stay literals,** checked at publish (31 part 06 § 2.2).
- **A check's `message` is kept for life, as at 31.** It is an exception to the leaf rule of
  part 08 § 7.2, by which a text leaf is never kept. The `message` is always the author's own
  fixed sentence, and publish refuses one built from data (`design-rulings.md`, R106).
  **Not checked:** whether 31 already refuses that; if it does not, the refusal is new at 32.
  **Corrected 2026-12-27** (`design-rulings.md`, R746): what the check's row keeps for life
  is `failWith`, a literal read from the rule, and never the value's `message`.
  **Ruled 2026-12-25, and since overridden for a check built with `object`** (R746: there
  `message` is a literal string or `null`, with no `if`)**:** a `message` is a literal, `null`, or an `if` whose branches are literals
  or `null`; choosing between fixed sentences is not "built from data", and `cat` or a read is
  (`design-rulings.md`, R237). Read the same day: 31 has no rule that refuses a `message` built
  in an `object`, so the refusal is new at 32.
- **An operation always returns a `check_result`, never `null`,** so a gate always has a result
  to read (31 part 06 § 2.2).
  **Ruled 2026-12-25:** a check's `expression` may also be any rule typed `check_result`, as at
  31: `object` builds one when all six members are given (`design-rulings.md`, R237).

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
life of the record (`producers.md`, round 7), and `passed` and `total` with it
(`design-rulings.md`, R32), and `message` too, so the banner reads the same after the week
(`design-rulings.md`, R106). **Ruled 2026-12-27** (R925): a check loop's body leaf whose rule reads `item.value` over another check's `.items` is refused; R748 stands for a read of a check's whole result. **Corrected 2026-12-27** (R746): the row holds the rule's
literal `failWith`, which is the sentence the banner reads; the value's `message` is never
kept. **Ruled 2026-12-28** (`design-rulings.md`, R956): in an `if` between checks, a branch that is not a read of a check is refused, so no check built that way is left with no sentence on any row.

**The built-in `check_result` marks its `passed` and `total` leaves `"x-patientData": false`,**
so both counts stay for the life of the record, as at 31 (`design-rulings.md`, R32;
`patient-data.md`, "Read and counted"). Without the mark a number leaf is patient data by
default at 32, and its value is dropped after seven days (`patient-data.md`, ruling 4). The mark
is written on each of the two leaves in the format's file (`design-rulings.md`, R31).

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
- **That `if` may read `item.state`, and no gate is made from it.** A node that a check in a
  check loop reads is needed whenever the check loop is, with no finer gate, as for a `while`
  and for nested loops. Publish refuses nothing for it and asks for no `alwaysRun`
  (`design-rulings.md`, R102; part 05 §§ 7.4 and 7.6).

What 32 changes:

| At 31 | At 32 | Ruling |
|---|---|---|
| `nodes`, `ret` | `body { nodes, returns }` | `names.md`, G5 and ruling 6 |
| `until`, `max` | `stop { until, max }` | `names.md`, G12 |
| `parallel` (boolean), `maxParallel` | `parallel`, an integer from 1 to 15 | `names.md`, G3 and G13 |
| no gate of its own | `if`, and no `alwaysRun` | `gates.md`, ruling 1; `design-rulings.md`, R63 |
| `"itemLabel": "label"` | removed; a loop has no member for naming its items, and each check item is named by its `.items` element's `title` | `names.md`, H16; `design-rulings.md`, R22 |
| an element of `.items` carries `label` | it carries `title`, read as `item.title` | `names.md`, H23 |
| `"format": { "type": "array", "items": { "$ref": "check_result" } }` | a format name; an inline schema is refused | `formats.md`, #1426 |
| `reproducible`, the three flags | `expect`, `dependsOn` | `names.md`, G6, G7 and G15 |

- **The loop's `format` names a format file.** A "list of X" needs a format file with no
  exception (`formats.md`, #1426). The ruling speaks of inputs and nodes; a check loop is a flow
  node with a `format` member, so it follows the same rule.
- **The list of `check_result` is a file in each package that has a check loop.** No built-in
  format is added. The rewriter makes the file once for a package and names it by rule, and
  every check loop of the package names it (`open-decisions-proposals.md`, E64; `formats.md`, #1426;
  `design-rulings.md`, R28). § 1.6 shows the file.
- **The file has the fixed name `check_results`.** This was added when the proposal was
  accepted, and the name is ruled (`open-decisions-proposals.md`, E64; `design-rulings.md`,
  R81). **Not counted:** how many fixture packages have a check loop.
- **A check loop skipped by its own `if` reads as any skipped flow node:** state `skipped`, and
  its `.value` and `.items` read `null` (`gates.md`, ruling 3). An `all_pass` over it then
  fails (§ 1.3).
- **Its `.stopped`, `.passes` and `.history` read `null` too,** as on any flow node skipped by
  its own `if`. `.passes` is not 0 and `.stopped` is not `"check"`: those are the answers of a
  `while` that ran its check and made no pass (`open-decisions-proposals.md`, E50; `gates.md`, ruling 3).
  **Not checked:** what the 31 engine gives for the three on a loop in an untaken branch.
- **A check loop is a root too:** it runs unless its own `if` says no, and so does each check
  in its body (`design-rulings.md`, R47 and R63).
- **A check loop carries no `alwaysRun`,** as a check carries none. It is not written, and
  not written as `null`. This is an exception to G17, which gives every flow node the member
  (`design-rulings.md`, R63; part 01 §§ 8 and 10).
- **A check item is named by its `.items` element's `title`.** A loop over another loop's
  `.items` names each item by that element's `title`, which is the production item's name
  (`design-rulings.md`, R22). So a check item carries the name of the production item it
  checks, as it did at 31 through `"itemLabel": "label"` (31 part 06 § 3.1), and the loop
  writes no member for it (`names.md`, H16). The name is the engine's own value, never patient
  data (`design-rulings.md`, R22). The production item's own name is still its `title` when it
  is a file that has one, and its loop's `title` and its position otherwise (`names.md`, H30).
  A rule or a template reads the element's `title` as `item.title` (`names.md`, H23).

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
  "$schema": "urn:consultologist:spec:32:dialect",
  "title": "Check results",
  "type": "array",
  "items": { "$ref": "check_result" }
}
```

The dialect's id at 32 is `urn:consultologist:spec:32:dialect` (`open-decisions-proposals.md`, E5). The
file is the one of § 1.4, under its fixed name `check_results` (`open-decisions-proposals.md`, E64).

`checks/part_coverage/index.json`, the check loop:

```json
{
  "kind": "for",
  "producer": "computed",
  "title": "Section coverage",
  "description": null,
  "format": "check_results",
  "if": null,
  "expect": { "reproducible": true, "reads": {} },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "in": "node.sections.items",
  "parallel": 15,
  "stop": { "until": null, "max": null },
  "body": { "nodes": ["coverage"], "returns": "check.part_coverage.coverage" }
}
```

The loop writes no `alwaysRun`: a check loop carries none (`design-rulings.md`, R63; § 1.4).
`expect.reproducible` is a bare `true` here: the loop's format is a list and not an object, and
a list is one leaf (`design-rulings.md`, R2).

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
- **A `.value` read of a file gives the file's value and nothing more:** the closed object
  `{ media_type, size, sha256 }`. A template reads its members as it reads any object's, as in
  `{{ input.referral_letter.value.media_type }}`. A deliverable never holds the file's bytes or
  its text; the text is `.content`, and only where `source.extract` is set. Only a prompt turns
  `.value` into the file itself (`open-decisions-proposals.md`, E12; `input-kinds.md`, § The file model;
  `design-rulings.md`, R8). Part 02 has the file model. **Not checked:** what 31 does when a
  template prints a whole object with no renderer; the same rule would apply to
  `{{ input.x.value }}` of a file here.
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
shared shape. **Ruled 2026-12-27** (`design-rulings.md`, R732): the deliverable's row has
`empty: { action, sentence }`, `null` when the deliverable was not empty. A node's row has a
member of the same name and another shape, `empty: { action, attempts }`
(`../plan-30-record-names.md`, `../plan-36-publish-rules-and-empty.md`); the two differ.

**Empty means** the composed text is empty after white space is trimmed. The template's own
fixed text counts as content (31 part 06 § 6.6).

**An object-format deliverable is empty** when every member of its value is `null`, blank text
or an empty list. A boolean, a number or a choice is never empty (`package-questions.md`, P32;
`design-rulings.md`, R24). A value that is `null` as a whole is empty too, and not invalid
(`design-rulings.md`, R67). Its `onEmpty` then acts as the table below says. This changes 31,
where such a deliverable was never empty and `whenEmpty` had no effect on it (31 part 06
§ 6.6).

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

**The `sentence` is recorded on the deliverable's row and shown beside its state,** for `hold`
and for `fail` (`design-rulings.md`, R46).

- **It replaces nothing.** The row still holds the state, and for `fail` the job still fails
  naming the deliverable, as at 31 (31 part 06 §§ 6.6 and 7). The sentence is added to both.
- **It is the author's fixed text, and it is kept for the life of the record**
  (`design-rulings.md`, R46).
- **History shows it from Milestone 41.** In Milestone 40 it is in the downloaded record
  (`design-rulings.md`, R46 and R25).

An example: the note of § 2.8 has `"onEmpty": { "action": "hold", "sentence": true }`. With the
author's string "No section was planned for this visit." in place of `true`, a run that composes
it empty records the state `held` and that sentence on the note's row, and History shows the
sentence beside *held*.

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
- **A key holds `false` and nothing else.** `"model": false` means no read may carry that
  flag. A key that is absent constrains nothing. `true` and `null` are refused at publish. This
  holds on a node, a check and a deliverable alike (`open-decisions-proposals.md`, E32; `producers.md`,
  round 11; part 01 § 6.4). **Not checked:** whether the owner wants `true` to mean "must
  carry"; no note mentions it.

What the author sees: a refusal at publish that names the read. The draft sentence, which goes
to the sentence review, is: *"\<Subject\> expects no model-derived read, and reads \<path\>,
which is model-derived."* The other two keys say "run-dependent" and "profile-carrying"
(`open-decisions-proposals.md`, E32).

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

If `node.visit_date_text` is a `computed` node that reads only a date input, its
`dependsOn.model` is `false` and the package publishes. The input's kind matters: an input that
accepts OCR (`"ocr": true`), is a transcript, or whose extraction gives Markdown (R110) is
model-derived, and a node that reads it gets
`"model": true` (`design-rulings.md`, R50; part 01 § 6.5). Every text input of a migrated
package is such an input (part 09, step 33a). If an author later makes that node read an agent node's
output, the formatter writes `"model": true` on it, and publish refuses the deliverable.

### 2.7 The states

A deliverable ends in one of five states. 32 keeps 31's five and their order of evaluation
(31 part 06 § 7; `review-delivery.md`, "Read in the code").

| State | When | The job | What can follow |
|---|---|---|---|
| `skipped` | the header `if` did not hold | goes on | nothing |
| `failed` | composed empty with `onEmpty.action` `fail`, or the render failed | fails, naming the deliverable | nothing to release |
| `held` | composed empty with `onEmpty.action` `hold` | goes on | nothing to release |
| `blocked` | its gate check returned `pass: false`, or could not run | goes on | the clinician may release it for seven days, except in a job that failed (§ 6; R43) |
| `released` | composed, and its check passed, was skipped by its own `if`, or is `null` | goes on | a delivery result for each destination (§ 5) |

- **`blocked` is a state; "not sent" is a delivery result** (31 part 06 § 7).
- **A blocked deliverable is kept.** Its row holds its composed hash, and its text is kept for
  seven days (31 part 08 § 10; `review-delivery.md`, "Read in the code").
- **What 32 changes: a block can be released by the clinician,** except in a job that
  failed (§ 6; `design-rulings.md`, R43). At 31 a blocked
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
| `email` | email, by Microsoft Graph (§ 5); always the link-only message, as at 31 | sent, not sent or failed, with times | `review-delivery.md`, "Read in the code"; `design-rulings.md`, R45 and R98 |
| `pdf` | email, by Microsoft Graph (§ 5), with each document as a password-protected PDF; the link-only message when the account has no document password or the attachments are over the message budget | sent, with the reason when it went link-only | 31 part 06 § 8; `review-delivery.md`, "Read in the code" |
| `emr` | none | not sent | `package-questions.md`, P39 |
| `zip` | none | not sent | `package-questions.md`, P39 |

- **`emr` and `zip` are not built in Milestone 40.** They stay "recorded as not sent"
  (`package-questions.md`, P39). 31 had named Milestone 40 for them (31 part 06 § 8).
- **A package may still declare them.** The job runs, the deliverable is produced, and that
  destination's result is "not sent" with its sentence (31 part 06 § 8).
- **A copy is not a value of `delivery.kinds`.** It is recorded when the clinician copies
  (§ 7); an author never writes it.

- **The `email` kind always sends the link-only message.** PDFs are attached only for the
  `pdf` kind (`design-rulings.md`, R45).
- **This is what 31 already does.** Read in `src/Consultologist.Api/V31/DeliveryChannels.cs`:
  31's `email` kind sends a link-only message and never reads the document password. Only
  `pdf` attaches. So R45 states 31's behaviour and changes nothing (`design-rulings.md`, R98).
- **The migration has no step for it.** The step that added `pdf` to a folder listing `email`
  without it is withdrawn (`design-rulings.md`, R98; part 09 § 4.5, step 47a).
- **Left to slice 5's plan:** whether a folder that lists both `email` and `pdf` sends one
  message or two. At 31 it is one message for each kind (`design-rulings.md`, R98).
  **Ruled 2026-12-24:** publish refuses a folder that lists both, since the `pdf` message
  already carries the link that `email` sends (`design-rulings.md`, R191).
- **The account's section that maps kinds to endpoints is not built in Milestone 40.** It is
  built with the `emr` and `zip` channels (`design-rulings.md`, R58;
  `package-questions.md`, P39). 31 had planned it for Milestone 40 with the two channels
  (31 part 06 § 8).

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

In a run where both letters are released, the pack's `email` destination is delivered as the
link-only message, since the `email` kind attaches nothing (`design-rulings.md`, R45), and its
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
| a classifier's `body`, a macro's `question`, a marker `sentence` | no: all three are sent to a model, and the same rule holds for them (`design-rulings.md`, R49) |
| the `question` of a classifier node written by hand | no: as in a macro's `question` (`design-rulings.md`, R64) |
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

**`profile.json` carries a `title` at its top.** It is required, a string, and never `""`,
since `profile.json` is a registry file (`open-decisions-proposals.md`, E20; `names.md`, H15 and H18;
`package-questions.md`, P34). At 31 only the fields have a `label`. A fragment, with the
`fields` object cut short; it keeps its five members:

```json
{ "specVersion": 32, "title": "Profile", "fields": { }, "previewTimeZone": "America/Toronto" }
```

**Not checked:** H18's "the profile" could mean only the fields' names, which the note before
it lists under "files with a `label` today". Nothing shows this title on a screen yet. Part 01
§ 15 has the file.

**`profile.*` is refused in a classifier's `body`, a macro's `question` and a marker
`sentence`,** the author's `prompt.markers.sentence` (`design-rulings.md`, R49). They are new
places at 32. All three are sent to a model, and 31's rule that the clinician's details are
never sent to a model holds for them. The table above has the row.

**`profile.*` is refused in the `question` of a classifier node written by hand,** as in a
macro's `question` (`design-rulings.md`, R64). The table above has the row.

## 5. Delivery at the end of a job

### 5.1 When

- **Delivery is automatic at the end of a job.** Nothing is delivered until every
  deliverable's state is final and the job has succeeded. A job that fails delivers nothing
  (31 part 06 § 8; `review-delivery.md`, "Read in the code").
  **Ruled 2026-12-27** (`design-rulings.md`, R749, R859, R860, R891, R892;
  `../plan-37-delivery-row-and-messages.md`): a failed 32 job is finalized first and its
  one message is sent after, recorded as a `delivery` entry in the log and not as a row
  (R749); no such message is sent once any document of that job was accepted for sending
  (R859). When documents are released only to the chart and one that is held or blocked has
  a mail kind, the link-only message is sent (R860), with a reason of its own, whose
  wording goes to the sentences sitting (R892). 32's runner records a destination's row as
  soon as its result is final, so a fault later in delivery leaves the rows and hashes of
  what went out (R891). **Ruled 2026-12-28** (R936, widening R859 and R891): a job counts a send as accepted when an attempt composed a message or never answered, so no "did not complete" message follows a document that may have gone; the stated cost is that a send whose activity died before composing anything, followed by a fault, sends no such message, the job still showing as failed in History with the operator's alert (that cost is ruled to stand, R968). A job that fails `plan-47`'s model check, after its header, is a fifth failed ending with the same message (R941).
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
  folder lists `pdf` and the account has a document password (`design-rulings.md`, R45). With
  no password no PDF is sent, and the link-only message goes instead. So no unencrypted PDF
  ever leaves the engine (`review-delivery.md`, "Read in the code"; 31 part 06 § 8).
- **A folder that lists `email` without `pdf` always gets the link-only message,** whether or
  not the account has a document password, as at 31 (`design-rulings.md`, R45 and R98; § 3.2).
- **Left to slice 5's plan:** whether a folder that lists both `email` and `pdf` sends one
  message or two. At 31 it is one for each kind (`design-rulings.md`, R98; § 3.2).
  **Ruled 2026-12-24:** publish refuses a folder that lists both (`design-rulings.md`, R191).
- **Attachments over the message budget are dropped whole,** and the link-only message goes
  instead (31 part 06 § 8).
- **PDFs are made at send time and never stored** (`review-delivery.md`, "Read in the code").
- **Each PDF carries the job id in its footer** (`review-delivery.md`, ruling 14). Its place
  and wording are left to slice 5's plan.
  **Ruled 2026-12-24:** a footer on every page, bottom left, in small type, `Consultologist job
  <the full job id>` (`design-rulings.md`, R189).
- **A 31 job's PDF carries it too.** PDFs are made in shared code at send time, and the ruling
  says "each PDF". The job id is not patient data. P38's limit to 32 jobs covers the recorded
  copy, the log and release only (`open-decisions-proposals.md`, E68; `review-delivery.md`, rulings 5
  and 14; `package-questions.md`, P38). **Not checked:** whether a test pins the layout of a 31
  PDF. The code that renders a PDF takes the spec version, so it could branch; it should not.
- **The engine stops saving sent messages to Sent Items** (`review-delivery.md`, ruling 5). At
  31 the service mailbox keeps every sent message with its attachments: for one to eight
  days since 2026-12-23, by the mailbox's retention policy, and for 30 days before
  (`docs/CONFIGURATION.md`; `design-rulings.md`, R121). The change
  is in shared code, so it applies to 31 jobs too. **Ruled:** nothing replaces Sent Items for tracing a
  sent message; the owner says nobody used it for that (`design-rulings.md`, R128).
- **The intake mailbox's retention tag is one day, done on 2026-12-23.** The policy covers
  every folder: the inbox, the accepted messages, the refused ones and Sent Items. It was 30
  days. R101 ruled seven; R121 made it one, since Exchange applies tags about once in seven
  days, so a message stays one to eight days. Single item recovery is off and the
  deleted-item period is 0, so deletion is final (R122). The owner did it; there was no
  engine work. This is about the product as it runs today, not only 32 (`design-rulings.md`,
  R101, R121 to R123; `docs/CONFIGURATION.md`). The mailbox was read by the owner, not the
  agent. On 2026-12-23 at 18:46 UTC every folder, Sent Items among them, held no visible
  item, and the organisation has no retention policy or hold of its own.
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
3. The pack lists `email` and `emr` with a `zip` bundle. The folder does not list `pdf`, so the
   `email` destination is sent as the link-only message, although the account has a document
   password, as at 31 (`design-rulings.md`, R45 and R98). The `emr` destination is recorded as
   not sent.
4. Delivery ends, and the record is sealed.

The same job on an account with no document password sends the link-only message for the
`pdf` destination. Its result is still sent, with the reason that there is no document password.

## 6. The release of a blocked deliverable

At 31 a blocked deliverable is withheld and never delivered. At 32 the clinician has the final
say on every blocked deliverable, except in a job that failed (`review-delivery.md`,
ruling 3; `design-rulings.md`, R43).

### 6.1 The rules

- **One release path serves every block.** 32 has no "never overridable" member and no levels
  (`review-delivery.md`, ruling 3).
- **Who:** only the signed-in user of the job's owning account, **with the same standing as
  starting a job** (`design-rulings.md`, R717): an unverified account cannot release, while
  reading the log and recording a copy need only the standing to use the app. An account
  that was allowed to release and is not verified now may heal that release by reading the
  log (R908). An organisation role waits
  until roles exist (`review-delivery.md`, ruling 2).
- **How:** the clinician sees the check's result, writes a reason and releases. The reason is
  required (`review-delivery.md`, ruling 3).
- **The reason is free text.** Its text is dropped and its hash is kept
  (`review-delivery.md`, ruling 3).
- **The reason's text is stored with the job's text,** and the same sweep removes it seven
  days after the job. The clock is the job's, in line with R35, and not the release's. The
  reason's hash, who released and when stay for life in the log
  (`design-rulings.md`, R107; part 08 §§ 7.5 and 9.3).
- **The job's owning account may read the reason's text** while it exists
  (`design-rulings.md`, R107). Not said by the ruling: the screen that shows it.
- **The clinician is told so.** The drafted sentence says the reason is kept "until 7 days
  after the job finished" (`design-rulings.md`, R107; `clinician-sentences.md`).
- **A reason that is empty or holds only white space is refused,** at the door and on the
  screen (`open-decisions-proposals.md`, E69; `review-delivery.md`, ruling 3; `names.md`, H24).
- **The reason has no length limit of its own.** The request's size limit is the only bound
  until slice 5's plan names a number (`open-decisions-proposals.md`, E69). **Not checked:** whether the Api
  has a request size limit that would bound the reason, and whether the reason is trimmed before
  it is hashed, which belongs with the log's hashes.
  **Ruled 2026-12-27** (`design-rulings.md`, R707, R708): a reason is at most 2,000 code
  points; its line endings are made `\r\n`, its ends trimmed, and its hash taken of what is
  stored.
- **A check that could not run:** the deliverable is released the same way, and the screen
  says the check did not run. The log entry says which of the two it was, a failed check or a
  check that did not run, so a stronger warning can be added later
  (`review-delivery.md`, ruling 10).
- **When:** only while the blocked text exists, which is seven days
  (`review-delivery.md`, ruling 11).
- **`held` and `failed` deliverables have nothing to release**
  (`review-delivery.md`, ruling 11).
- **A blocked deliverable in a job that failed cannot be released.** A failed job gives nothing
  out, as at 31. Its text can be read in History for seven days, with copy prevented
  (`design-rulings.md`, R43).
- **A release is final.** A released deliverable shows no Release button, and a release cannot
  be withdrawn. A second send is done by Copy (`design-rulings.md`, R42).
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
- **Where the folder's bundle is `zip`, "sent alone" is a plain attachment:** the one
  password-protected PDF, named for the deliverable, with no archive. Nothing of the bundle's
  form is repeated (`open-decisions-proposals.md`, E73; `package-questions.md`, P40).
- **E73 covers only the case where a PDF is sent.** A folder without `pdf`, or an account with
  no document password, gets the link-only message, as at any delivery
  (`design-rulings.md`, R45; § 5.2). **Not checked:** the other reading of E73.
  31's code puts a bundle's PDFs in one archive named for the folder and the job, also when
  only one document was released, so an archive of one would carry the same file name as the
  archive already sent.
- **A release's delivery that fails is treated as any delivery:** three tries in the 15-minute
  window, the operator alert, and History's line to copy the note (§ 5.1). There is no second
  Release button. Copy is enabled by the release in any case (`design-rulings.md`, R41).
- **The send after a release, as ruled 2026-12-26 to 2026-12-28** (`design-rulings.md`;
  `../plan-34-release.md` holds the table of the release's states):
  - A release's send is one orchestration for each try, with the id
    `<job id>|release|<entry number>|<try>` (R728).
  - A release first reads the log and skips every kind that already has a `delivery`
    entry; the entry's write is retried and does not fail the run (R855). A release whose
    send went and whose entry could never be written ends with an operator alert and no
    `delivery` entry, after five tries with a doubling wait from 5 seconds; the document
    is never sent a second time (R879).
  - A send whose text is gone is a final outcome of its own, recorded once, with no
    further try (R719).
  - A release whose orchestration failed, or whose send never started, is scheduled
    again when the log is next read, up to three times, and then recorded as failed with
    an alert to the operator (R720). **"Scheduled again" means an orchestration that
    failed, not a send that failed its attempts** (R934): a send that fails its three
    tries in the window has its `failed` entry and is not tried again.
  - Reading a log schedules no send while the engine is draining (R856).
  - **A release instance in which any send was accepted never ends failed** (R932): it
    alerts the operator with the job, the entry's number and each kind with no entry, and
    ends completed, as R879 does; the same holds for a try ended by hand. The next try of
    R720 serves only a try that sent nothing. `../plan-34-release.md` builds "accepted"
    as "a send was started", its own choice, not ruled. **Ruled 2026-12-28 (R964):** it
    stands; an alert a route raises once uses one more deployed orchestrator name; a send
    that failed because the text was already deleted raises no operator alert; and the
    `failed` entry written when the tries are spent carries the fixed reason word
    `tries_spent`, never `null`.
  - **The door reads the deliverable's kinds before it writes, and refuses with a code of
    its own when it cannot;** a heal that cannot read them alerts the operator once
    (R933, refining R930).
  - A `sent` entry with a reason draws the reason, so a send that went as the link-only
    message is not drawn as a document sent; the `release` example package delivers
    `email` and `pdf` (R935).
  - One stop remains where a document can be sent twice, or `failed` recorded for one
    that went out: the platform running a send activity a second time before its result
    was stored. It is the job's own "at least once" property, and the contract says so.
- **The message after a release is an ordinary delivery message,** as for any released
  document. It says nothing of the earlier "no document could be sent" message of § 5.2, and
  nothing of the release (`design-rulings.md`, R44; `review-delivery.md`, ruling 12).
- **The released document carries no mark.** The release is shown in the log and in History
  (`review-delivery.md`, ruling 12).
- **The sealed record is not reopened.** The release, and the delivery it causes, are entries
  in the log of § 8 (`review-delivery.md`, ruling 7).
- **A release does not change how long the text is kept:** seven days from the job
  (`design-rulings.md`, R35).
- **From its release on, the deliverable is offered as a previous-run input.** It is not
  offered while blocked (`package-questions.md`, P41). At 31 an earlier run offers its released
  deliverables only (31 part 09 § 5.1).

### 6.3 What each party sees

| Who | Before the release | After the release |
|---|---|---|
| the clinician, in History | the banner that the document was blocked, the check's result or the statement that the check did not run, the text with copy prevented, and a Release button with a field for the reason | the release in the log, Copy enabled, each destination's result, and no Release button (`design-rulings.md`, R42) |
| the receiver | nothing, or the "no document could be sent" message when every deliverable was blocked or held (§ 5.2) | an ordinary delivery message and the document, with no mark on either (`design-rulings.md`, R44) |
| the record | the deliverable's row with the state `blocked` and its composed hash | the same sealed row; a `release` entry and a `delivery` entry in `events` |

The banner and the prevented copy are 31's (31 part 06 § 5; 31 part 09 § 6.4). The Release
button, the Copy button and the log are Milestone 40's Web work (§ 10).

### 6.4 An example

A fictional job composes `note` and its gate fails with "7 of 9 sections passed". The job
completes; `note` is `blocked` and nothing of it is delivered. The record is sealed.

Two days later the clinician who owns the job opens it in History, reads the check's result,
types the reason "Sections 4 and 6 do not apply to this visit" and presses Release.

1. The engine checks that the signed-in user is of the job's owning account, that the reason
   is there and is not only white space (`open-decisions-proposals.md`, E69), that the job did not fail
   (`design-rulings.md`, R43), and that the blocked text still exists.
2. It appends a `release` entry to the job's `events`. The entry says that the check failed
   (and not that it could not run), and holds the hash of the reason. The reason's text is
   stored with the job's text, where the job's owning account may read it
   (`design-rulings.md`, R107).
3. It sends `note` to the root folder's destinations, here one `pdf` destination, and appends
   a `delivery` entry.
4. Copy is enabled for `note`, and the note is offered as a previous-run input from now on.
   History no longer shows a Release button for it (`design-rulings.md`, R42).

Had Graph refused the send in step 3, the engine would have tried three times in the 15-minute
window, alerted the operator and recorded the result as failed. History would say to copy the
note, and Copy would be enabled all the same (`design-rulings.md`, R41).

Five days after that, seven days after the job, one sweep drops the reason's text and the
note's text (`design-rulings.md`, R107 and R35). The entries and their hashes stay for the
life of the record.

On day eight no release is possible: the blocked text no longer exists.

The gaps in this flow are listed in § 13.1: what an entry's members are called, and the number
that bounds the reason's length.

## 7. Copy

At 31 Copy note runs in the browser only and makes no call to the Api
(`review-delivery.md`, "Read in the code"). At 32 a copy is recorded.

- **A copy is recorded:** who, when, and the hash of the copied text. The Web calls the Api for
  it (`review-delivery.md`, ruling 6).
- **A copy is an event kind of its own.** Its entry in the log of § 8 has the kind `copy`, and
  it is not listed among a deliverable's deliveries (`names.md`, ruling 17;
  `design-rulings.md`, R23).
- **Only the job's owning account may copy a note** (`design-rulings.md`, R37).
- **A manual copy of part of the text is recorded as a partial copy,** with who, when and the
  hash of the selection. Its entry's kind is `copy_partial`, an event kind of its own too
  (`review-delivery.md`, ruling 17; `names.md`, ruling 17; `design-rulings.md`, R23).
- **Dropped 2026-12-25** (`design-rulings.md`, R301): the point that follows. Every hand
  selection is recorded as a partial copy, and only the Copy button records a `copy`.
- **A manual copy of the whole text is a `copy`.** Ruling 17 makes a partial copy only of "a
  manual copy of part of the text"; the log shows the button and a manual select-and-copy
  alike, and a copy holds the hash of the copied text (`review-delivery.md`, rulings 6, 16
  and 17; `open-decisions-proposals.md`, E75). For the whole text that hash is not a small-value hash.
  **Not checked:** how the page tells a whole selection from a part, and whether a manual copy
  of the whole text hashes the same as the Copy button's text. Both wait on the choice below
  between the plain-text projection and the Markdown.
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
**Ruled 2026-12-24:** Copy copies the composed text, as at 31, so what is copied hashes to
`composedHash` (`design-rulings.md`, R188).

**Ruled 2026-12-25** (`design-rulings.md`, R288 and R289):

- **Who hashes a copy.** For the Copy button
  the Web sends `{ "kind": "copy", "deliverable": … }` and the Api writes the row's
  `composedHash`. For a selection made by hand, the browser hashes the selected text (SHA-256 over UTF-8, the
  browser's own function) and sends `{ "kind": "copy_partial", "deliverable": …, "textHash": … }`.
  The text is never sent. **A hand selection on Create is always a partial copy** (R295): Create
  shows the note rendered, so a selection's hash can never equal `composedHash`, even when it
  covers the whole note. Only the Copy button records a whole copy. **The same holds on History** (R301, which changes
  R288): History shows the Markdown source, and Chromium drops the last line ending from a
  selection's text (run 2026-12-25), so a whole selection does not hash to `composedHash` there
  either. Every hand selection, on either page, is a `copy_partial`; the case "a selection
  that covers the whole text" is dropped.
- **A copy before the seal.** While the job is `delivering` the copy goes ahead, the Api
  answers that the record is not sealed yet, and the page retries until the seal. The entry's
  time is the time it was recorded. The copy is missing from the log if the page is closed
  before the seal.

## 8. The log of events after the seal

- **Events after the seal go into a log beside the sealed record.** The record is never
  reopened (`review-delivery.md`, ruling 7; `design-rulings.md`, R26).
- **The log's name is `events`** (`names.md`, ruling 17; `design-rulings.md`, R26).
- **Its entries are chained.** Each entry holds the hash of the entry before it, and the first
  holds the record's hash (`review-delivery.md`, ruling 7).
- **An entry holds ids, times and hashes,** and the account's internal id and its email
  (`review-delivery.md`, rulings 7 and 13). The email is the clinician's own data.
  **Ruled since** (`design-rulings.md`, R284, R749): a `delivery` entry has `account`
  `null`, since the engine sent it, and the entry for a failed job's message has
  `deliverable` `null` too.
- **An entry for an account with no email holds the account's id and `null`**
  (`design-rulings.md`, R36).
- **Entries are kept for the life of the record** (`review-delivery.md`, ruling 7).
- **A closed account's email stays in its entries.** Either the whole set is deleted with
  every account detail, or, where records must be kept, the contact stays so a document can be
  matched to the person responsible for it (`review-delivery.md`, ruling 19). **Not checked:**
  what account closure does to records today (`review-delivery.md`, "Left to slice 5's plan").
  **Read 2026-12-24** (`Auth/AccountClosure.cs`): closing an account deletes every record row
  and record blob of its jobs, which is ruling 19's first case; at 32 the same closure must
  delete the log (`../register-sort.md`, "The 16 checks").
- **Values in the record of a 32 job are snake_case** (`names.md`, G21).

The kinds of entry (`names.md`, ruling 17):

| Kind | Written when | What the rulings say it holds |
|---|---|---|
| `release` | a clinician releases a blocked deliverable | the hash of the reason; whether the check failed or could not run (`review-delivery.md`, rulings 3 and 10). The reason's text is not in the entry: it is stored with the job's text and removed seven days after the job (`design-rulings.md`, R107; § 6.1) |
| `delivery` | a deliverable is delivered after the seal, as a release does; and the one message of a failed 32 job (R749) | not said beyond the common members. **Ruled since** (R284): one destination, the delivery row's members with `bodyHash` and `attachments`, `account` `null` |
| `copy` | the Copy button (a manual copy of the whole text was dropped by R301) | who, when, the hash of the copied text (`review-delivery.md`, rulings 6, 16 and 17) |
| `copy_partial` | a manual copy of part of the text | who, when, the hash of the selection (`review-delivery.md`, ruling 17) |

`edit` joins the kinds with in-app editing, #1616, in Milestone 41 (`names.md`, ruling 17).

- **"Download record" gives the sealed record and its log together**
  (`review-delivery.md`, ruling 18; `package-questions.md`, P45; `design-rulings.md`, R26).
- **Who may read a job is 31's rule, and no ruling changes it.** At 31 a job's rows, their
  retained text and the record's download are served only to the job's own account. Someone
  else's job answers 404, as a job that does not exist does
  (`src/Consultologist.Api/V31/RecordRoutes.cs`). The downloaded record is the canonical
  document built from the rows, and retained text is never in a row (part 08 § 1.1).
  **Not ruled:** that the log, which is new at 32, is read and downloaded under the same
  rule. No note names who may read it. **Ruled 2026-12-23** (`design-rulings.md`, R166):
  the log is read and downloaded by the job's owning account only, under the record's
  rule; another account's request answers 404.
- **History shows the log** (`review-delivery.md`, ruling 9).
- **The design is to be looked at again after the move to XML:** #1615, in Milestone 44
  (`review-delivery.md`, ruling 7).

No JSON example of an entry is given: no ruling names an entry's members, so any example would
be invented. The record's member names are left to slice 5's plan (`names.md`, H1).
**Ruled 2026-12-25** (`design-rulings.md`, R284 to R287, with R702 and R703): an entry's
seven common members, its struct for each kind and two examples are in part 08 § 9.3.

## 9. The hashed stages of a deliverable

At 31 no delivered bytes are hashed: the record holds the composed text's hash and, for each
destination, a result with times (`review-delivery.md`, "Read in the code"). 32 hashes more
stages (`review-delivery.md`, ruling 4):

| Stage | Hashed at 32 | Note |
|---|---|---|
| the composed text | yes, as at 31 | the `\r\n` form, which is what is delivered (`quick-rulings.md`, #1465) |
| the plain-text projection | no, in Milestone 40 | 31 has none: nothing sends or copies a plain-text form, so its hash would match nothing anyone holds (`design-rulings.md`, R188, which takes this stage out of ruling 4) |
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
**Ruled 2026-12-24:** the hashes sit on the delivery row as `bodyHash` and `attachments: [{
name, hash }]`, and under the same names in a release's `delivery` entry in `events`
(`design-rulings.md`, R188). **Ruled 2026-12-27:** every attempt records its hashes, and the
row carries the accepted attempt's (R733); the `delivery` entry of a failed job's message
carries them under the same names (R749).

## 10. What applies to which jobs, and the Web work

- **The recorded copy, the log and release apply to 32 jobs only**
  (`package-questions.md`, P38).
- **A 31 job's blocked deliverable stays withheld,** and its Copy stays unrecorded
  (`package-questions.md`, P38).
- **Two changes are in shared code and so reach 31 jobs too:** the engine stops saving sent
  messages to Sent Items (`review-delivery.md`, ruling 5), and every PDF carries the job id in
  its footer (`review-delivery.md`, ruling 14; `open-decisions-proposals.md`, E68; § 5.2).

The Web work of Milestone 40 is the smallest that lets a release be tried on dev: the Release
button, Copy, the log and the hashes (`review-delivery.md`, rulings 9 and 15;
`design-rulings.md`, R25):

| Built in Milestone 40 | Waits for Milestone 41 |
|---|---|
| a Release button with its reason | every other screen |
| the Copy button calling the Api | in-app editing of a composed deliverable (#1616) |
| the log shown in History | a "check this file" page |
| the hashes shown in History | the Editor running the formatter (`package-questions.md`, P42) |

- **What other rounds said History would show waits for Milestone 41,** and is in the
  downloaded record meanwhile (`design-rulings.md`, R25).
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
  why: a required input that was not supplied, a file that matches no input, a missing profile
  field or time zone (`package-questions.md`, "Read first" of round C, and P14; 31 part 06
  §§ 10.4 and 10.7).
- **One file that matches no input refuses the whole message,** and the sender is told the
  count and each file's kind, never a file's name (`design-rulings.md`, R96). A file fills the input whose id equals the file's name before its extension, with case
  ignored, and every input kind is matched the same way. Numbered files fill a list input
  in order, a file named after an input wins over the email's body, and two files for one
  single input refuse the message (`design-rulings.md`, R54 and R111). So no job starts and nothing is delivered. Part 02 has the
  matching. **Not counted:** how often senders attach unnamed files today.
- **A job whose every deliverable is blocked or held still sends the link-only message** of
  § 5.2 (31 part 06 § 8).
- **The message that came in stays in the mailbox, with its body and every attachment,
  accepted or refused.** A body the package drops and a file that matched no input are still
  there. That is for one to eight days since 2026-12-23, by the mailbox's retention policy on
  every folder (`docs/CONFIGURATION.md`); it was 30 days. The owner did it, with no engine
  work, and it is about the product as it runs today, not only 32 (`design-rulings.md`, R101,
  R121 and R122; § 5.2).
- **Not ruled:** what an email sender is told when their deliverable is blocked, and after a
  release. Both are left to slice 5's plan (`review-delivery.md`, "Left to slice 5's plan").
  What is ruled is the delivery message a release causes: it is an ordinary one
  (`design-rulings.md`, R44; § 6.2).
  **Ruled 2026-12-24:** a message that goes out while a deliverable is blocked or held names it
  and points to History; after a release the deliverable is sent as any released one is; and
  when a 32 job fails the sender gets the message 5 to 30 already send. The wording is slice 6's
  (`design-rulings.md`, R190). Read in 31: a message did not mention a blocked deliverable when
  another was released, and a failed job told the sender nothing.
- **A release is made in the Web by the signed-in user of the owning account**
  (`review-delivery.md`, rulings 2 and 9). No ruling gives the email door a way to release.

## 12. Changes from 31

| Where | 31 | 32 | Ruling |
|---|---|---|---|
| Check, check loop | `label` | `title`, may be `""` | `names.md`, H8 and H15 |
| Check, check loop | `reproducible` | `expect.reproducible`, an object naming every leaf on a check, and a bare boolean on a check loop | `names.md`, G7 and G15; `producers.md`, round 7; `design-rulings.md`, R2 |
| Check, check loop | `modelDerived`, `runDependent`, `profileCarrying` | `dependsOn { model, run, profile }` | `names.md`, G6 and H2 |
| Check, check loop, deliverable | none | `expect.reads` | `names.md`, G16; `package-questions.md`, P35 |
| Check loop | `nodes`, `ret` | `body { nodes, returns }` | `names.md`, G5 |
| Check loop | `until`, `max` | `stop { until, max }` | `names.md`, G12 |
| Check loop | `parallel` (boolean), `maxParallel` | `parallel`, an integer from 1 to 15 | `names.md`, G13 |
| Check loop | no gate of its own | `if`, and no `alwaysRun`: an exception to G17, which gives every flow node the member | `gates.md`, ruling 1; `design-rulings.md`, R63 |
| Check loop | `"itemLabel": "label"` | removed; each check item is named by its `.items` element's `title` | `names.md`, H16; `design-rulings.md`, R22 |
| Check loop | an inline list format, `{ "type": "array", "items": { "$ref": "check_result" } }` | a named format: the file `check_results` in each package that has a check loop, with no built-in | `formats.md`, #1426; `open-decisions-proposals.md`, E64 |
| An element of `.items` | `label` | `title` | `names.md`, H23 |
| `all_pass` on an empty or `null` list | fails; to be revisited in #1461 | fails; settled, and no "not judged" outcome | `quick-rulings.md`, #1461; `package-questions.md`, P6 |
| Deliverable | `label` | `title` | `names.md`, H8 |
| Deliverable | `"whenEmpty": "release"`, `"hold"` or `"fail"` | `onEmpty { action, sentence }` | `names.md`, rulings 21, 25 and 29 |
| An object-format deliverable | never empty; `whenEmpty` has no effect | empty when every member is `null`, blank text or an empty list, and `onEmpty` then acts | `package-questions.md`, P32; `design-rulings.md`, R24 |
| Deliverable `format` | `markdown_block` | `{ "$ref": "markdown", "x-layout": "block" }` | `input-kinds.md`, § Text formats |
| Deliverable template | a choice's title as `input.<id>.title` | `input.<id>.value.title` | `names.md`, H32 |
| Deliverables folder | `delivery`, `bundle` | `delivery { kinds, bundle }` | `names.md`, H4 |
| Deliverables folder | no display name | `title` | `names.md`, H18 |
| `emr` and `zip` channels | planned for Milestone 40 | not built in Milestone 40; recorded as not sent | `package-questions.md`, P39 |
| The account's section that maps kinds to endpoints | planned for Milestone 40, with the two channels | not built in Milestone 40; built with the `emr` and `zip` channels | `design-rulings.md`, R58 |
| A held or failed deliverable's sentence | none; *held: empty*, or the job's failure naming the deliverable | `onEmpty.sentence` also recorded on the deliverable's row and shown beside its state, kept for life | `design-rulings.md`, R46 |
| `profile.*` in a classifier's `body`, a macro's `question`, a marker `sentence`, and the `question` of a classifier node written by hand | no such places | refused | `design-rulings.md`, R49 and R64 |
| Profile field | `label` | `title` | `names.md`, H8 |
| `profile.json` | no `title` at its top | a required top `title`, never `""` | `names.md`, H15 and H18; `open-decisions-proposals.md`, E20 |
| Profile `signature`, `closing` | `markdown_block` | `{ "$ref": "markdown", "x-layout": "block" }` | `input-kinds.md`, § Text formats |
| A blocked deliverable | withheld; never delivered | the clinician may release it within seven days, with a required reason; the release is final, and none is possible in a job that failed | `review-delivery.md`, rulings 2, 3 and 11; `design-rulings.md`, R42 and R43 |
| A blocked deliverable as a previous-run input | not offered | offered from its release on | `package-questions.md`, P41 |
| The release reason's text | no release | stored with the job's text, removed by the same sweep seven days after the job, readable by the job's owning account; its hash, who and when kept for life | `design-rulings.md`, R107 |
| A check's `message` | kept for life | kept for life, as an exception to 32's leaf rule; publish refuses one built from data. Read 2026-12-25: 31 does not refuse it, so the refusal is new at 32 | `design-rulings.md`, R106 and R237 |
| Copy | in the browser only; not recorded | recorded through the Api as event kinds of their own, `copy` and `copy_partial`; not listed among a deliverable's deliveries; only the job's owning account may copy | `review-delivery.md`, rulings 6 and 17; `design-rulings.md`, R23 and R37 |
| After the seal | nothing is recorded | `events`, a chained log beside the sealed record | `review-delivery.md`, ruling 7; `names.md`, ruling 17; `design-rulings.md`, R26 |
| Hashes of what is delivered | the composed text | also each attachment and the message body; not the plain-text form in Milestone 40 | `review-delivery.md`, ruling 4; `design-rulings.md`, R188 |
| A PDF's footer | no job id | the job id; for 31 jobs too | `review-delivery.md`, ruling 14; `open-decisions-proposals.md`, E68 |
| Sent Items | every sent message is saved | not saved; for 31 jobs too | `review-delivery.md`, ruling 5 |
| The intake mailbox's retention policy | 30 days, on every folder, until 2026-12-23 | a one-day tag, so one to eight days, with deletion final; done by the owner on 2026-12-23 with no engine work; for the product as it runs today too | `design-rulings.md`, R101, R121, R122 |
| Line endings of composed and delivered text | `\n` | `\r\n` | `quick-rulings.md`, #1465 |
| "Download record" | the record | the sealed record and its log together | `package-questions.md`, P45; `design-rulings.md`, R26 |

## 13. Not ruled, and left to the plans

### 13.1 Gaps

Checks:

1. **Ruled:** a check carries no `alwaysRun` and no `onEmpty` (`design-rulings.md`, R47;
   § 1.2). A check loop is a root too and carries no `alwaysRun`, an exception to G17
   (`design-rulings.md`, R63; § 1.4).
2. **Ruled:** a check is always a root, with no derived gate, and runs unless its own `if` says
   no (`design-rulings.md`, R47; § 1.1).
3. **Answered:** a list of `check_result` is a file in each package that has a check loop,
   under the fixed name `check_results`. **Ruled:** the name
   (`open-decisions-proposals.md`, E64; `design-rulings.md`, R81; § 1.4).

Deliverables:

4. **Answered:** a key of `expect.reads` holds `false` and nothing else; the refusal sentence
   is drafted and goes to the sentence review (`open-decisions-proposals.md`, E32; § 2.6).
5. **Ruled:** a deliverable's `onEmpty.sentence` is recorded on its row and shown beside its
   state, for `hold` and for `fail` (`design-rulings.md`, R46; § 2.5).
6. **The engine's fixed sentence for an empty value:** its wording goes to #1483
   (`names.md`, ruling 29).

Delivery folders and channels:

7. **Ruled:** the account's kind-to-endpoint section is not built in Milestone 40
   (`design-rulings.md`, R58; § 3.2).
8. **Ruled:** the `email` kind alone always sends the link-only message, as 31 already does;
   the migration adds nothing (`design-rulings.md`, R45 and R98; § 3.2). Left to slice 5's
   plan: whether a folder listing both `email` and `pdf` sends one message or two.
   **Ruled 2026-12-24:** publish refuses a folder that lists both (`design-rulings.md`, R191).

The profile:

9. **Answered:** `profile.json` has a required top `title`, never `""`
   (`open-decisions-proposals.md`, E20; § 4).
10. **Ruled:** `profile.*` is refused in a classifier's `body`, a macro's `question` and a
    marker `sentence` (`design-rulings.md`, R49; § 4), and in the `question` of a classifier
    node written by hand (`design-rulings.md`, R64; § 4).

Delivery, release, copy and the log:

11. **The job id in the PDF footer:** its place and wording, left to slice 5's plan.
    **Answered:** a 31 job's PDF carries it too (`open-decisions-proposals.md`, E68; § 5.2).
    **Ruled 2026-12-24:** a footer on every page, bottom left, in small type, `Consultologist
    job <the full job id>` (`design-rulings.md`, R189). Read in 31: the PDF has no header,
    footer or page numbers today.
12. **Answered:** a release reason that is empty or only white space is refused; it has no
    length limit of its own until slice 5's plan names a number
    (`open-decisions-proposals.md`, E69; § 6.1). **Ruled:** the reason's text is stored with
    the job's text, removed seven days after the job, and readable by the job's owning account
    (`design-rulings.md`, R107; § 6.1).
13. **Ruled:** a release's delivery that fails is treated as any delivery, and there is no
    second Release button (`design-rulings.md`, R41; § 6.2).
14. **Ruled:** a release is final; it cannot be made again or withdrawn
    (`design-rulings.md`, R42; § 6.1).
15. **Ruled:** a blocked deliverable in a job that failed cannot be released
    (`design-rulings.md`, R43; § 6.1).
16. **Answered:** a released deliverable from a `zip` bundle is sent as a plain attachment,
    with no archive, where a PDF is sent. A folder without `pdf`, or an account with no
    document password, gets the link-only message
    (`open-decisions-proposals.md`, E73; `design-rulings.md`, R45; § 6.2).
17. **Ruled:** the message after a release is an ordinary delivery message
    (`design-rulings.md`, R44; § 6.2).
18. **What an email sender is told** when their deliverable is blocked, and after a release
    (slice 5's plan).
    **Ruled 2026-12-24:** `design-rulings.md`, R190.
19. **Copy:** whether it copies the plain-text projection or the Markdown (slice 5's plan).
    (**Dropped since** by `design-rulings.md`, R301: every hand selection is a `copy_partial`.)
    **Corrected:** a manual copy of the whole text is a `copy`; only a copy of part of the text
    is a `copy_partial` (`review-delivery.md`, rulings 6, 16 and 17;
    `open-decisions-proposals.md`, E75; §§ 7 and 8).
    **Ruled 2026-12-24:** Copy copies the composed text (`design-rulings.md`, R188).
20. **The log:** its storage, its order under two events at once, and its storage version
    (slice 5's plan); each entry's member names; what a `delivery` entry holds.
21. **The hashed stages:** what the plain-text projection is (slice 5's plan); where each hash
    sits in the record and what it is called (§ 9).
    **Ruled 2026-12-24:** the plain-text form is not hashed in Milestone 40, and the other
    hashes sit on the delivery row (`design-rulings.md`, R188).
22. **The record's members for this topic:** the deliverable row's and the delivery row's
    names at 32 are slice 5's (`names.md`, H1); part 08 states what is ruled.
    **Ruled 2026-12-24:** `label` becomes `title` and the flags `dependsOn`; the rows keep 31's
    other member names (`design-rulings.md`, R173).
23. **Account closure:** what `AccountClosure` does to records today, checked against ruling 19
    (slice 5's plan).
    **Read 2026-12-24** (`Auth/AccountClosure.cs`): closing an account deletes every record row
    and record blob of its jobs, which is ruling 19's first case; at 32 the same closure must
    delete the log (`../register-sort.md`, "The 16 checks").
24. **The statement that gates cannot prevent every unused call,** a check that blocks a
    finished deliverable among its cases (slice 4's plan).
25. **In-app editing:** its whole design is #1616's, in Milestone 41.
26. **Ruled:** a check's `message` is kept for life as an exception to the leaf rule, and
    publish refuses one built from data (`design-rulings.md`, R106; § 1.3).

### 13.2 Places where two texts disagree and no later ruling settles it

1. **`onInvalid` on a deliverable.**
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
- **Stopping the save to Sent Items:** nobody used it to trace a sent message, by the owner's
  word (R128). Not checked: whether a reply to an email sender is recorded anywhere but the
  log. Copies are still made there until slice 5 is built
  (`review-delivery.md`, "Not checked"). What the mailbox holds is read in
  `docs/CONFIGURATION.md`: every folder, Sent Items among them, for one to eight days.
- **The intake mailbox's shorter retention** (`design-rulings.md`, R101, R121, R122) is done
  and was read back by the owner on 2026-12-23, not by the agent: every folder held no
  visible item. Not yet seen: a received referral being deleted, since none has arrived.
- **Keeping a check's `message` for life** (`design-rulings.md`, R106) rests on publish
  refusing one built from data. Not checked: whether 31 already refuses that. **Read
  2026-12-25:** 31 does not refuse it; the refusal is new at 32 (`design-rulings.md`, R237 and
  the facts before it).
- **Keeping a closed account's email in its log entries** was ruled without reading what
  account closure does to records today (`review-delivery.md`, "Left to slice 5's plan").
  **Read 2026-12-24** (`Auth/AccountClosure.cs`): closing an account deletes every record row
  and record blob of its jobs, which is ruling 19's first case; at 32 the same closure must
  delete the log (`../register-sort.md`, "The 16 checks").
- **"Download record"** rests on the agent's reading of an answer numbered for another
  question; the owner confirmed the reading (`package-questions.md`, P45).
- **Releasable blocks in a migrated package** are one of the changes with no stated check: the
  lighter proof of the migration is "the package publishes at 32, and an agent reads one run on
  dev", and it does not compare a 32 package with its 31 version (`audit.md`, round A, item 3;
  `migration-round.md`, A7 and A20).
  **Ruled 2026-12-24:** a release is proved once, in the engine's own suite and once on dev on
  one named fixture, in a run that blocks a deliverable on purpose, releases it and reads what
  is delivered (`design-rulings.md`, R201).
- **An object-format deliverable that can be empty** (§ 2.5) was ruled without checking whether
  any package has one that the ruling would now hold or fail (`design-rulings.md`, R24 and "Not
  checked").
  **Searched 2026-12-24:** all 63 fixture deliverables (64 by a recount of 2026-12-28 over the migrated fixtures' deliverable files) are on a text format, so the rule reaches
  no fixture; the production packages were not read (`../register-sort.md`, "The 16 checks").
- **The `null` list from a skipped production loop** (§ 1.3) follows from two rulings read
  together (`gates.md`, ruling 3; `quick-rulings.md`, #1461). No note states the combined
  effect on a gated deliverable, and how many fixture packages it reaches was not counted.
  **Counted 2026-12-24:** none of the 40 fixture loops has an `if`, so it reaches no fixture; §
  1.3 states the effect (`../register-sort.md`, "The 16 checks").
