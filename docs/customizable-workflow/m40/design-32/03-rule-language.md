# 03. The rule language

This part gives the behaviour, at specVersion 32, of the one language a package uses to decide and
to compute: JSON Logic, written in a header as a condition or as a `computed` node's `expression`.
It covers the operation set, the stored form and the formatter, `null` and empty lists, why
pairing two lists stays refused, what a rule may read, the rules on a `judgement` answer,
`transcript_text`, `matches` under the locale, a `\n` literal under the line-ending switch, and
the limits. It leans on part 01 (`01-files-and-members.md`) for every member's name and shape,
and on part 03 of the 31 design
(`package-format-v31/03-expressions.md`) for every rule that 32 keeps. Gates that publish derives
are part 05's; templates are part 06's; the record is part 08's.

How to read it: where no ruling changes a 31 rule, the rule is stated in one line as kept, with
the 31 part and section. The 31 text is then the full statement.

## 1. What a rule is, and where one is written

- **JSON Logic decides and computes; Scriban presents.** A rule is written directly in a header.
  There is no expression-string syntax (31 part 03 § 1).
- **A rule is a literal, an array of rules, or an operation:** a JSON object with exactly one
  member, whose name is the operation and whose value is its operands (31 part 03 § 2.1).
- **A condition must type as a boolean,** or as a boolean or `null`, or as the list `missing`
  returns. It is tested by truthiness: `false`, `null` and the empty list are false
  (31 part 03 §§ 3 and 6.4).
- **A `computed` node's `expression` must type as the node's `format`** (31 part 03 § 3).

The sites at 32. The member shapes are in part 01, in the section named.

| Site | Member | Must type as | Part 01 | Ruling |
|---|---|---|---|---|
| a node of any kind, flow kinds included | `if` (or `null`) | condition | § 6 | `gates.md`, ruling 1; `names.md`, G9 |
| an `if` flow node | `condition` | condition | § 8.3 | `names.md`, ruling 5 |
| a `while` | `while` | condition | § 8.2 | `names.md`, ruling 5 and G8 |
| a `for` or a `while` | `stop.until` (or `null`) | condition | §§ 8.1 and 8.2 | `names.md`, ruling 4 and G12 |
| a check | `if` (or `null`) | condition | § 10 | unchanged from 31 (part 03 § 3) |
| a deliverable | `if` (or `null`) | condition | § 11.1 | unchanged from 31 (part 03 § 3); `names.md`, H10 |
| a part of an agent node | `prompt.parts.<id>.if` (or `null`) | condition | § 7.2 | 31 part 03 § 3; moved by `names.md`, G4 |
| a macro, and a macro folder | `if` (or `null`) | condition | § 12 | unchanged from 31 (part 03 § 3) |
| a single snippet | `if` (or `null`) | condition | § 13.1 | unchanged from 31 (part 05 § 6.3); `macros-round.md`, M3 |
| a `computed` node | `expression` | the node's `format` | § 7.3 | unchanged from 31 (part 03 § 3) |
| a check | `expression` | `check_result` | § 10 | unchanged from 31 (part 03 § 5.4) |

- **Not rules:** a `for`'s `in`, a `case`'s subject and the values in a `call`'s `with` are
  reference strings. A list, subject or argument that has to be computed is a `computed` node,
  which the reference then names (31 part 03 § 3).
- **A folder item of a snippet folder has no `if`** (31 part 03 § 3; part 01 § 13.3).
- **Publish also writes rules.** A derived gate is a rule that publish works out for a node. It
  uses `some` over a loop's list where a reader sits inside a loop, and it is held to the same
  size bound as an author's rule (`gates.md`, rulings 8, 9 and 12). Publish derives a `some` gate
  only when the per-item condition reads `item.value` and values outside the loop; one that reads
  `item.id` or `item.content` is refused, and `alwaysRun` is the way out (`design-rulings.md`,
  R15). Where the loop runs over a snippet folder, publish writes no `some`: it expands the gate
  into one condition for each item, joined by `or`, and the whole counts against the size
  bound. A rule still never reads a snippet. The exact form is slice 4's plan
  (`design-rulings.md`, R115; part 05 § 7.4). The gate model is part 05's.
  **Ruled 2026-12-24:** in a loop over a snippet folder a per-item condition may read `item.id`,
  and publish writes each item's id into the expanded gate as a constant. The refusal of
  `item.id` holds only for a loop over data; `item.content` stays refused in both
  (`design-rulings.md`, R202).
  **Ruled 2026-12-24:** a folder loop's condition may also read `item.title` and the fields of
  `item.value`, each written into the expanded gate as a constant (`design-rulings.md`, R208).
- **A body `if` in a template is not a rule of this language.** It tests recorded facts and
  whether a nullable object is there, as at 31 (`gates.md`, ruling 18).

## 2. The stored form

32 keeps 31's rule: what is written in the header is what `resolve.json` stores and what the
engine runs (31 part 03 § 2.2; `producers.md`, the decisions of 2026-12-06 after round 4). One
spelling exists for each thing:

- **`var` takes one string,** the path. The array form, a default and an empty path are refused
  (31 part 03 § 2.2).
- **`object` takes one object,** a map from field names to rules (31 part 03 § 2.2).
- **Every other operation takes an array,** even with one operand (31 part 03 § 2.2).
- **A choice is written with `if`,** with an else. `?:` is not a stored form
  (`producers.md`, the decisions of 2026-12-06).
- **A "between" test is written as two comparisons joined by `and`.** A comparison with three
  operands is not a stored form (`producers.md`, the decisions of 2026-12-06).
- **Inside a list operation the element is read as `item.value`,** and its members as
  `item.value.<member>`. The native form, a path that starts at the element, is not a stored form
  (`producers.md`, the decisions of 2026-12-06).
- **Inside `reduce` the element is `item.value` and the result so far is `item.accumulator`.**
  Native JSON Logic's `current` and `accumulator` are not stored forms (`producers.md`, the
  decisions of 2026-12-06). `reduce` is in 32 in a limited form (§ 4.4; `design-rulings.md`, R40).
- **A path has no list position.** `list[n]` and a numeric segment are refused anywhere
  (31 part 03 § 2.2; `producers.md`, round 6; `quick-rulings.md`, #1485).

Publish and import refuse any other spelling and name the formatter's script. The formatter (§ 11)
rewrites the spellings that have an exact stored form, and nothing else
(`producers.md`, the decisions of 2026-12-06; `package-questions.md`, P42).
**Narrowed** (`design-rulings.md`, R185; `../plan-21-formatter.md`, D6): the script is named
only for what it can put right: the layout, a native path, `?:`, a comparison with three
operands, a lone line break and a derived member. Any other refused spelling is refused
with its own sentence and no mention of the script.

## 3. Reads and their paths

### 3.1 The roots a rule reads

The roots are 31's (31 part 03 § 4.1). What changed is marked.

| Root | Reads | Ruling |
|---|---|---|
| `input.<id>` | `.value`, the raw value; `.content`, the text of a text format; `.value.title`, a labelled choice's chosen title | 31 part 03 § 4.1; `names.md`, H32 |
| `node.<id>` | `.value`, `.content`, `.state`, and by kind `.items`, `.passes`, `.stopped`, `.history`; `.value.title` for a labelled choice | 31 part 03 § 4.1; 31 part 04 §§ 2.5 and 3.4; `names.md`, H32 |
| `check.<id>` | `.value` (a `check_result`), `.state`; a check loop's `.items` | unchanged from 31 (part 03 § 4.1) |
| `item` | inside a loop: `.id`, `.value`, `.content` (a snippet folder's item only), `.parent`, and `.title`; in a loop over another loop's `.items`, the element's members too (the table below). Inside a list operation: § 3.3 | 31 part 04 § 2.6; `names.md`, H23; `producers.md`, round 6 |
| `pass` | inside a `while`: `.number`, `.node.<id>`, `.previous`, `.parent`, `.history` | unchanged from 31 (part 04 § 3.3) |
| `param.<id>` | inside a function only: `.value`, `.content` | unchanged from 31 (part 04 § 7.4) |
| `run.<fact>` | `run.date`, `run.id`, `run.package`, `run.engine`, and `run.locale` | 31 part 03 § 4.3; `design-rulings.md`, R55 |

What `item` carries depends on what the loop runs over (31 part 04 § 2.6; `names.md`, H21 and
H23). This table is the one list; part 05 § 2.4 and part 07 § 1.4 follow it.

| The loop runs over | `item` has | What differs |
|---|---|---|
| a list of data: an input's list or a node's list | `.id`, `.value`, `.title`, `.parent` | `.value` is the element. No `.content` |
| a snippet folder | `.id`, `.value`, `.content`, `.title`, `.parent` | `.value` is the item's `value` struct; `.content` is the item's body |
| another loop's `.items` | `.id`, `.title`, `.parent`, and the element's own members: `.item`, `.state`, `.reason`, `.value`, `.content`, `.nodes.<id>` | `.value` is the value of that item's `returns` and `.content` its text, both `null` unless `.state` is `"completed"`. `.reason` is `null` when completed. `.nodes.<id>` has `.value`, `.content` and `.state`. `.item` is the source element. `.id` is the production item's id |

- **The third row is 31's rule:** a loop over `.items` "has the element above as its `item`"
  (31 part 04 § 2.6), with `label` renamed `title` (`names.md`, H23). The members are those of
  part 05 § 2.5's table of an `.items` element. No example in 31 or in this design reads
  `item.item`; it is listed because the element holds it. Not checked in the code.
- **A bare `input.<id>` or `node.<id>` is refused** (31 part 03 § 4.1; part 01 § 18.1).
- **A rule never reads `profile.*`, `snippet.*`, `part.*`, `macro.*` or `renderer.*`.** It reads
  `deliverable.*` only in a rule under `checks/` (31 part 03 § 4.1). A snippet folder's item data
  is read through the loop over the folder, as `item.value.<field>` (31 part 03 § 4.1; part 01
  § 13.3).
- **A derived gate does not read a snippet either.** A gate over a loop on a snippet folder is
  expanded at publish into one condition for each item, joined by `or`
  (`design-rulings.md`, R115; § 1; part 05 § 7.4).
- **What each site may read is 31's table** (31 part 03 § 4.2): a deliverable's `if` reads data
  (`.value`) and `.state`, never text or a check; a macro's `if` is evaluated where the macro is
  placed and never reads `param.*`; inside a function every site reads only `param.*` and the
  function's own nodes.
- **A flow node's own `if` has the meaning a leaf's `if` has** (`gates.md`, ruling 1), so it
  reads what a leaf's `if` reads at its place (31 part 03 § 4.2).
- **`pass.history` is readable in a condition only through `size`** (31 part 04 § 3.3).
- **Every `var` is a dependency edge,** except reads of earlier passes (31 part 03 § 4.1).
- **The three flags are worked out from a rule's reads as at 31** (31 part 03 §§ 4.4 to 4.6). The
  formatter writes them in `dependsOn` (part 01 § 6.5). A condition does not pass a flag on to
  what it chooses, and a condition that reads a profile-carrying value is refused at publish
  (31 part 03 §§ 4.4 and 4.6).
- **Where the model flag starts changes for two kinds.** A `detect` node's output is
  model-derived. A `retrieve` node's is not, since no model made it; the flag still flows in from
  what its arguments read (`design-rulings.md`, R11).
- **The model flag also starts at an input that accepts OCR (`"ocr": true`), is a transcript,
  or whose extraction gives Markdown.** Such an input is model-derived, and so is a rule that
  reads it. For Markdown a PDF's headings, tables and reading order come from the document
  service even when its characters come from the text layer. The flag is worked out at publish
  from what the input accepts, not from what one job sent (`design-rulings.md`, R110, which
  widens R50; part 02 § 2.6).
- **So a rule that reads a migrated text input directly is model-derived.** The migration
  writes `"ocr": true` on every text input (part 09 § 4.4, step 33a), and a `computed` node
  that reads one directly is recorded `dependsOn.model: true`. An author who wants `false`
  writes `"ocr": false` on that input (`design-rulings.md`, R62); where its extraction gives
  Markdown the input stays model-derived all the same (`design-rulings.md`, R110). Agent nodes
  are model-derived already; choices, numbers and dates are not text inputs
  (`design-rulings.md`, R62). R110 changes no fixture. No `computed` node in the fixtures
  reads a text input directly. Counted 2026-12-23: none in the 22 fixtures that publish at 31; the three that do not publish were not counted (`design-rulings.md`, "The facts left uncounted").
- **A rule may read `run.locale`.** It is a closed choice of the supported locales, `en-CA` and
  `fr-CA` at first (`design-rulings.md`, R55; `input-kinds.md`, § The locale). No operation of a
  rule follows the locale (§ 8).

### 3.2 `.value`, `.content` and `.title`

- **`.value` is the raw value and `.content` is a text format's text,** as at 31
  (31 part 02 § 2.1).
- **`.title` after `.value` belongs to the data.** `input.<id>.value.title` and
  `node.<id>.value.title` give a labelled choice's chosen title. 31's `input.<id>.title` and
  `node.<id>.title` are refused at publish (`names.md`, H32 and H33).
- **A labelled choice inside an object is read the same way:** `item.value.kind.title`
  (`names.md`, H17 and H32).
- **`item.value.title` on an object is the author's own field named `title`** (`names.md`, H17).
  The engine tells the three apart by what comes before `.title` (`names.md`, H17).
- **A title may be compared, as a string.** Publish checks that the literal is one of the
  format's titles, and `.title` on a plain `enum` is refused. The stored and recorded value is
  always the raw value (31 part 03 § 4.1; 31 part 03 § 7). Only the path changes at 32.
- **`item.title` is the item's own name, inside a loop** (`names.md`, H23). It never holds
  patient data (`names.md`, H30).
- **`item.title` types as data in a rule:** a `string` that is never `null`. So `===`, `!==` and
  `in` accept it, and the text operations that take a `string` do too. Publish does not check a
  compared literal against a list of titles, since position names are mixed with file titles
  (`open-decisions-proposals.md`, E25; `names.md`, H15 and H23; 31 part 03 § 7).
- **Each element of a loop's `.items` carries `title` in place of `label`** (`names.md`, H23). A
  loop over `.items` then reads `item.state`, `item.reason`, `item.value`, `item.content`,
  `item.nodes.<id>` and the element's `title` (31 part 04 § 2.6, with H23's rename; the table
  of § 3.1).
- **A check's own `if` in a check loop may read `item.state`.** Publish derives no gate from
  that condition: a node the check reads is needed whenever the check loop is
  (`design-rulings.md`, R102; part 05 § 7.4).
- **A loop over another loop's `.items` names each item by that element's `title`,** which is the
  production item's name. So `item.title` there is that name. It is the engine's own value, never
  patient data (`design-rulings.md`, R22).
- **`.content` of a file input exists only where `source.extract` is set.** Publish refuses a
  `.content` read of a file input whose `extract` is `null` (`input-kinds.md`, § Extraction;
  part 01 § 18.1).
- **A flow node skipped by its own `if` reads as one in an untaken branch:** its state is
  `skipped`, and `.value`, `.items` and `.content` read `null` (`gates.md`, ruling 3).
- **Its `.stopped`, `.passes` and `.history` read `null` too.** `.state` is `skipped` and says
  why. `.passes` is not 0 and `.stopped` is not `"check"`: those are the answers of a `while`
  that ran its check and made no pass, which is a different thing
  (`open-decisions-proposals.md`, E50; `producers.md`, round 6). Not checked: what the 31
  engine gives for these members on a loop in an untaken branch.
- **A rule reads a file's `.value` as the closed object `{ media_type, size, sha256 }`,** and
  its members as any object's: `input.referral_letter.value.media_type`
  (`open-decisions-proposals.md`, E12; part 02 § 2.3).
- **An offset a rule reads counts in the stored text.** A detector is sent `\n`, and the engine
  converts each offset back to the stored `\r\n` form (`package-questions.md`, P20).

An example. `formats/visit_kind.json` is the labelled enum of part 01 § 14.1. A part's condition
compares the chosen title:

```json
{ "===": [ { "var": "input.visit_kind.value.title" }, "Follow-up" ] }
```

Publish accepts it because `"Follow-up"` is one of the format's titles. With
`"input.visit_kind.title"` publish refuses the rule (`names.md`, H33). The decision is recorded
with the raw value, `follow_up` (31 part 03 § 4.1).

### 3.3 `item` inside a list operation

- **A list operation is an inner scope, like a loop.** Inside its rule, `item` is its element
  (`producers.md`, round 6).
- **`item.parent` is the item of the next enclosing loop or list operation.** It is refused where
  nothing encloses. So `item.parent` has one meaning everywhere (`producers.md`, round 6).
- **A list operation's `item` has `.value`, and `.accumulator` in `reduce`,** beside `.parent`.
  It has no `.id`, `.content` or `.title` (`producers.md`, round 6: "has `.value` only, and
  `.accumulator` in `reduce`").
- **The other roots stay readable inside a list operation:** `input`, `node`, `run` and the rest
  read as they do outside it (`producers.md`, "The rule language", the trial of 2026-12-06, and
  the Corvus facts of 2026-12-06). This rests on the library's documentation, read and not run.
- **A member named like a root is not banned.** `item.value.node.x` is the element's member and
  `node.x` is the root, so the stored form is never ambiguous (`producers.md`, the decisions of
  2026-12-06).

An example. A loop runs over a snippet folder of drug classes. Inside its body, a node's `if`
asks whether the medication list holds a drug of this loop item's class:

```json
{ "some": [
    { "var": "node.med_list.value.items" },
    { "===": [ { "var": "item.value.drug_class" }, { "var": "item.parent.value.drug_class" } ] } ] }
```

Inside `some`, `item.value` is one medication and `item.parent.value` is the loop's folder item.
The same rule at the top level, outside any loop, is refused: nothing encloses the list
operation, so `item.parent` names nothing.

## 4. The operation set

Every operation designed by round 10 goes into 32, the unused ones included (`pair` and
`join`, designed later, left 32 by R116; § 9), on one test: each must
type-check under the existing rules with no special case (`producers.md`, round 10). An operation
that is not in this section is refused at publish, and again at run time by the evaluator
(31 part 03 §§ 5.1 and 9).

### 4.1 Kept from 31

| Group | Operations | Ruling |
|---|---|---|
| reads | `var`, `missing` | unchanged from 31 (part 03 § 5.1) |
| choice and logic | `if` (with an else), `and`, `or`, `!` | unchanged from 31 (part 03 § 5.1) |
| equality | `===`, `!==` | unchanged from 31 (part 03 § 5.1) |
| ordering | `<`, `<=`, `>`, `>=`, with two operands | unchanged from 31 (part 03 § 5.1) |
| membership and search | `in` | unchanged from 31 (part 03 § 5.1) |
| arithmetic | `+`, `-`, `*`, `/`, `%`, `min`, `max` | unchanged from 31 (part 03 § 5.1) |
| joining text | `cat` | unchanged from 31 (part 03 § 5.1) |
| text | `size`, `blank`, `words`, `lines`, `lower`, `trim`, `starts_with`, `ends_with`, `plain`, `matches`, `has_word` | 31 part 03 §§ 5.2 and 5.3; `blank` is widened (§ 5.3 here) |
| building | `object` | unchanged from 31 (part 03 § 5.4) |
| checks | `terms_subset`, `all_pass`, `count_pass` | kept as built (`producers.md`, round 6) |
| dates | `days_between`, `years_between`, `add_days` | unchanged from 31 (part 03 § 5.5) |

- **No custom operation is replaced by a standard one, or the reverse** (`producers.md`,
  round 6).
- **The check operations return a check result and skip elements that did not complete**
  (`producers.md`, round 6; 31 part 03 § 5.4).
- **`all_pass` on an empty or `null` list keeps failing.** `count_pass(list, 0, …)` is the way to
  accept "nothing to judge" (`quick-rulings.md`, #1461). A "not judged" outcome for a check stays
  out of 32 (`package-questions.md`, P6).
- **`===` on text stays refused, except against `null`.** It is allowed on data and on enums. A
  text is matched with `lower` and `in` against a written list (`producers.md`, round 6;
  31 part 03 § 5.1).

### 4.2 The list operations

New at 32. 31 refused them only because its checker could not type what `var` names inside them
(`producers.md`, round 6; 31 part 03 § 5.1).

| Operation | Written | Gives | The inner rule | Ruling |
|---|---|---|---|---|
| `filter` | `{ "filter": [ list, rule ] }` | a list of the same element type: the elements for which the rule holds. **One narrowing** (`design-rulings.md`, R899): a `filter` whose rule is exactly `item.value !== null` gives a list whose element type has `null` removed | must type as boolean | `producers.md`, round 6 |
| `map` | `{ "map": [ list, rule ] }` | a list of the rule's type, one element for each element | any type | `producers.md`, round 6 |
| `some` | `{ "some": [ list, rule ] }` | a boolean: the rule holds for at least one element | must type as boolean | `producers.md`, round 6 |
| `all` | `{ "all": [ list, rule ] }` | a boolean: the rule holds for every element | must type as boolean | `producers.md`, round 6 |
| `none` | `{ "none": [ list, rule ] }` | a boolean: the rule holds for no element | must type as boolean | `producers.md`, round 6 |

- **The boolean rule is stricter than native JSON Logic.** It is the rule 31 has for conditions
  (`producers.md`, round 6).
- **A rule that gives `null` for an element counts as false for that element**
  (`producers.md`, round 6).
- **An empty list keeps the native answers:** `all` is false, `some` is false and `none` is true.
  `all` being false matches `all_pass` failing when nothing was judged (`producers.md`, round 6).
- **A `null` list is in § 5.2.**
- **The operand order is native JSON Logic's:** the list, then the rule. The notes write the
  printed form `some(list, rule)` (`producers.md`, round 6) and give no other order.
- **Counting is `size` on a list:** its element count, as at 31 (31 part 03 § 5.2). The number of
  elements that pass a test is the `size` of a `filter`.

An example. A fictional agent node, `med_list`, returns an object whose `items` member is a list
of medications. Each has `name` (a plain string), `status` (an enum of `active` and `stopped`)
and `dose_mg` (a number or `null`). A `computed` node gives the names of the active ones,
`nodes/active_names.md`:

```json
{
  "kind": "computed",
  "producer": "computed",
  "title": "Names of the active medications",
  "description": null,
  "format": "name_list",
  "if": null,
  "alwaysRun": null,
  "expect": { "reproducible": true, "reads": {} },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "expression": {
    "map": [
      { "filter": [
          { "var": "node.med_list.value.items" },
          { "===": [ { "var": "item.value.status" }, "active" ] } ] },
      { "var": "item.value.name" } ] },
  "onEmpty": { "action": "accept", "sentence": false }
}
```

- `filter` types as a list of medications and `map` as a list of strings, which is the format
  `name_list`. A "list of X" needs a format file at 32 (part 01 § 1.1).
- `===` is allowed because `status` is an enum, and `"active"` must be one of its values
  (31 part 03 § 7).
- The printer writes it as
  `map(filter(node.med_list.value.items, item.value.status = "active"), item.value.name)`
  (`producers.md`, round 6).
- When `med_list` did not run, its `.value` reads `null`, `filter` gives `null`, `map` gives
  `null`, and the node's value is `null` (§ 5.2).

A condition on the same list, for a macro's `if`: is any active medication above 100 mg?

```json
{ "some": [
    { "var": "node.med_list.value.items" },
    { "and": [
        { "===": [ { "var": "item.value.status" }, "active" ] },
        { ">": [ { "var": "item.value.dose_mg" }, 100 ] } ] } ] }
```

A medication with no dose gives `false` for the comparison (§ 5.1), so it does not count.

### 4.3 `first` and `last`

- **`first` and `last` each take one list and give one element,** or `null` on an empty list
  (`producers.md`, "The rule language", 2026-12-06).
- **They are allowed although a list position in a path stays refused.** 31's reason for refusing
  positions is pairing two lists by position, and these read one list
  (`producers.md`, round 6).
- **They are operations of ours, not standard JSON Logic.** A package that uses one lists it in
  `requires.operations` (`producers.md`, "Facts found on 2026-12-06", `requires` at 32).
- **The author documentation says to pair through a loop's `.items`** (`producers.md`, round 6).
  No operation pairs two lists at 32: `pair` and `join` left it (`design-rulings.md`, R116;
  § 9).

An example, on the list above: the last medication the reply names, as one element.

```json
{ "last": [ { "var": "node.med_list.value.items" } ] }
```

It gives `null` when the list is empty and when the list is `null` (§ 5.2).

**A rule may not read a member of what `first` or `last` gives.** A path starts at a root
(31 part 03 § 2.2), so `var` cannot read into an operation's result, and 32 adds no new form for
it. One member of the last element is written with `map` before `last`. The whole element can
also be a `computed` node's value, read by a later rule as `node.<id>.value.<field>`
(`open-decisions-proposals.md`, E24). Not checked: how the measured rule that "needed … `last`"
was written (`producers.md`, "The rule language", 2026-12-06); the trial script is outside the
repository. The status of the last medication:

```json
{ "last": [ { "map": [ { "var": "node.med_list.value.items" },
                       { "var": "item.value.status" } ] } ] }
```

### 4.4 `reduce`, `merge` and `missing_some`

- **32 accepts `merge` and `missing_some`** (`producers.md`, "The rule language", 2026-12-06).
- **`reduce` is in 32 limited to a number** (`design-rulings.md`, R40). As first designed it
  failed round 10's type-check test (R13): the accumulator's type was defined from the rule's
  own result. The limit removes that.
- **`item.accumulator` is always a `number`.** The starting value must be a number and never
  `null`: a literal, or a read whose format is `number` or `integer` and not nullable. The
  rule's result must be a number and never `null`. All three are checked at publish with the
  existing rule that an `integer` fits a `number`; the rule is typed once. This replaces
  "must have one type" (`producers.md`, the decisions of 2026-12-06).
- **Every other `reduce` is refused at publish, with a sentence that says so:** one whose
  start is text, a boolean, a list, an object or `null`, and one whose rule can give `null`.
  A list that can hold `null` is filtered first (R597; a guard with an `if` inside the rule
  is no longer enough).
- **A `reduce` whose list's element type allows `null` is refused at publish** (R597). The
  author filters the list first. **Ruled 2026-12-27** (`design-rulings.md`, R899): the
  filter that makes this possible is `{ "filter": [ list, { "!==": [ { "var":
  "item.value" }, null ] } ] }`, whose result's element type has `null` removed. It is the
  one narrowing in the language; no other test narrows a type (R586). **Known gap,
  accepted for now** (`design-rulings.md`, R922 of 2026-12-27; `../plan-20-list-operations.md`,
  "Not in this plan"; the builder counts the fixture rules a nullable arithmetic would
  refuse, and the point is asked again with the count): a `reduce` over
  `map(list, +(item.value, 0))` passes publish, since an arithmetic result is never
  nullable for typing, and gives `null` at run time over a list that holds `null`. **Replaced 2026-12-28** (`design-rulings.md`, R949): at 32 arithmetic over a nullable operand types as nullable, so R597 reaches this list and the gap is closed. No fixture rule uses an arithmetic operation, so nothing in the fixtures is refused; `../plan-20-list-operations.md` states that the rule may refuse more than the `reduce` case (an ordering's operand, a `number` target) and blocks on a refusal it cannot explain. Not read: production packages. **Ruled 2026-12-28 (R965):** that wider reach is accepted and stated, and the other agent is asked how many production rules use arithmetic (`../message-switch-facts.md`, item 7). Without this the refusal above caught little, since an
  arithmetic operation's result is never nullable for typing.
- **At run time an operand that is not a list gives what a `null` list gives, and a `reduce`
  whose start or rule gives `null` gives `null`** (R600). A `missing_some` whose minimum is
  above its number of paths is refused at publish.
- **The result of `reduce` is a `number`, never an `integer`,** as every arithmetic result at
  31. It cannot fill a leaf that requires a whole number.
- **On a `null` list `reduce` gives `null`; on an empty list it gives the starting value**
  (`open-decisions-proposals.md`, E23; § 5.2).
- **The other uses have an operation already:** `some`, `all` and `none` for a yes or no,
  `filter` then `last` for the last element that passes, `merge` for one list from several.
  A wider `reduce` is not in 32. `reduce` has no use case on record (`SESSION-LOG.md`, the
  critique of 2026-12-08, point 2).
- **No issue is opened for a wider `reduce`.** R40 and this section record the limit and why.
  One is opened when a package needs text or a list from it (`design-rulings.md`, R79).
- **A `reduce` inside another list operation reaches the outer one as `item.parent`**
  (`producers.md`, the decisions of 2026-12-06).
- **`merge` takes only lists of one element type.** Any other operand is refused at publish:
  native JSON Logic wraps a single value, which would be a second spelling of a one-element list
  (`producers.md`, round 6).
- **`missing_some` takes two operands, both written as literals:** a whole number of at least
  1, then one array of literal path strings. It gives a `list<string>`: empty when at least that
  many of the paths have a value, the missing paths otherwise. A path is missing when its value
  is `null`, absent or `""`, as for `missing`. It never gives `null`. A condition may use it
  directly, tested as `missing` is: an empty list is false. It is standard JSON Logic, so it is
  not listed in `requires.operations` (`open-decisions-proposals.md`, E22; 31 part 03 § 5.1).
  Not checked: a minimum equal to the number of paths means the same as `missing`; whether
  publish refuses it as a second spelling is not proposed. Nothing was run.

An example of `missing_some`: the missing paths, when neither of the two has a value.

```json
{ "missing_some": [ 1, [ "input.weight.value", "input.bmi.value" ] ] }
```

An example of `reduce`: the sum of a list input of numbers.

```json
{ "reduce": [
    { "var": "input.readings.value" },
    { "+": [ { "var": "item.accumulator" }, { "var": "item.value" } ] },
    0 ] }
```

The starting value `0` fits `number`, `item.accumulator` is a `number`, and `+` gives a
`number`. The operand order (list,
rule, starting value) is native JSON Logic's; the notes do not restate it.

### 4.5 `transcript_text`

- **`transcript_text(x)` takes a `transcript` value and returns `plaintext`:** one
  `Speaker: text` line for each turn (`input-kinds.md`, § Transcripts).
- **It writes `\r\n` between turns,** as every stored text has (`design-rulings.md`, R14;
  § 10).
- **It exists because the engine no longer flattens a transcript when it reads the file.** A
  `.vtt` or `.srt` file fills a `transcript` input directly, as a list of turns. An author who
  wants the flattened text asks for it in a `computed` node (`input-kinds.md`, § Transcripts).
- **The migration uses it.** Each 31 input with `channel: transcript` becomes a `transcript`
  input, the rewriter adds a `computed` node that flattens it, and the package's reads point at
  that node (`input-kinds.md`, § Transcripts).
- **The text may differ from 31's.** The files are read by a library, and the flattened text is
  pinned by new goldens (`input-kinds.md`, § Transcripts, "Reading the files", and the dated
  pointer there to `migration-round.md`, A7).
- **The name stays `transcript_text`** (`open-decisions-proposals.md`, E10). Two rulings had
  left it "confirmed when the spec text is written" (`input-kinds.md`, § Transcripts).
- **On a `null` transcript it gives `null`; on an empty list of turns it gives `""`**
  (`open-decisions-proposals.md`, E10; 31 part 03 § 6.2). The empty list was not ruled before
  the proposal; `""` is its reading.
- **A turn whose `speaker` is `null` is written as its text alone,** with no prefix and no
  colon, as today's code writes it (`open-decisions-proposals.md`, E10).
- **It is an ordinary operation:** allowed wherever a `plaintext` operand is accepted, not only
  in a `computed` node (`open-decisions-proposals.md`, E10). Not checked beyond 31 part 03 §§ 4
  and 5: whether any 31 rule limits an operation to one site; none was found.
- **It is a custom operation, so it has a version (`1.0.0`),** is pinned in `lock.json` and is
  listed in `requires.operations` when used (`open-decisions-proposals.md`, E10; 31 part 03
  § 5.2; § 4.7).

`nodes/visit_text.md`, over the `visit_recording` input of part 01 § 5.3:

```json
{
  "kind": "computed",
  "producer": "computed",
  "title": "The visit as plain text",
  "description": null,
  "format": "plaintext",
  "if": null,
  "alwaysRun": null,
  "expect": { "reproducible": true, "reads": {} },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "expression": { "transcript_text": [ { "var": "input.visit_recording.value" } ] },
  "onEmpty": { "action": "accept", "sentence": false }
}
```

A prompt then places `{{ node.visit_text.content }}`. The example writes `dependsOn.model` as
`true`: the rule reads a transcript, which audio can fill, and an input is model-derived when it
accepts OCR, is a transcript, or its extraction gives Markdown (`design-rulings.md`, R50 and
R110). The flag follows what the input accepts, so it is `true` also on a job that sent a
`.vtt` file. A rule that reads an input with `"ocr": false` whose extraction gives `plaintext`,
and that is not a transcript, keeps `false`: its text layer is copied, not recognised. An
author's `expect.reads: { "model": false }` on this node would refuse the
package (`design-rulings.md`, R50). Not checked: what 31 records for an input with
`channel: image`. A text input the migration wrote has `"ocr": true`, so a rule that reads it
directly has `true` as well, until the author writes `"ocr": false` on an input whose own
format is `plaintext` (`design-rulings.md`, R62 and R110; § 3.1).

**`pair` and `join` are not operations of 32.** The pairing round ruled them, and they left 32
again: pairing stays refused, as at 31 (`design-rulings.md`, R116; § 9).

### 4.6 What stays refused

| Refused | Why | Ruling |
|---|---|---|
| `==`, `!=` | they convert types before comparing | `producers.md`, "The rule language" and the decisions of 2026-12-06 |
| `!!` | a second spelling: with `!` limited to booleans it only repeats its operand | 31 part 03 § 5.1; `producers.md`, the decisions of 2026-12-06 |
| `log` | its operand can be patient text | `producers.md`, "The rule language", 2026-12-06 |
| `?:` | a second spelling of `if`; the formatter rewrites it | `producers.md`, the decisions of 2026-12-06 |
| a comparison with three operands | a second spelling; the formatter rewrites it | `producers.md`, the decisions of 2026-12-06 |
| `substr` | it counts UTF-16 units and can split a character, it cuts across Markdown, and "to the end" has no single stored form; `trim`, `plain` and `size` cover its uses | `producers.md`, round 6 |
| `list[n]` in a path | a positional read of a list is how two lists get paired by position | 31 part 03 § 2.2; `producers.md`, round 6; `quick-rulings.md`, #1485 |
| the evaluator library's own extras (`asDouble`, `asLong`, …) | not JSON Logic | 31 part 03 § 5.1; `producers.md`, "The rule language", 2026-12-06 |

What the author sees: publish refuses the rule with a sentence that names the operation
(31 part 03 § 11.1). For `?:` and a three-operand comparison the fix is to run the formatter. For
`!!`, `==`, `!=` and `log` the formatter changes nothing, because a rewrite would change what the
rule means, so the author rewrites the rule (`producers.md`, the decisions of 2026-12-06).

### 4.7 `requires`

- **`requires.operations` lists `first` and `last` when a package uses them.** The standard list
  operations are covered by the evaluator's version (`producers.md`, "Facts found on 2026-12-06",
  `requires` at 32).
- **It lists `transcript_text` when used,** a custom operation with the version `1.0.0`
  (`open-decisions-proposals.md`, E10; § 4.5).
- **It never lists `pair` or `join`.** Neither is an operation of 32 (`design-rulings.md`,
  R116; § 9).
- **It does not list `missing_some`,** which is standard JSON Logic
  (`open-decisions-proposals.md`, E22; § 4.4).
- **The engine checks `requires` before a job starts,** as at 31 (31 part 07 § 3.1).

## 5. `null`, an absent list and an empty one

### 5.1 `null` in comparisons, arithmetic and dates

32 keeps 31's rules. There are no required guards, and no alignment to a library's default
(`quick-rulings.md`, #1453).

| Where | With a `null` operand | Ruling |
|---|---|---|
| `<`, `<=`, `>`, `>=` | false; `null` is never read as 0 | 31 part 03 § 6.2 |
| `===`, `!==` | `null` is compared as a value: `null === null` is true | 31 part 03 § 6.2 |
| `+`, `-`, `*`, `/`, `%`, `min`, `max` | `null`; division by zero gives `null` too | 31 part 03 § 6.2 |
| `days_between`, `years_between`, `add_days` | `null` | 31 part 03 § 5.5 |
| `size`, `words`, `lines`, `lower`, `trim`, `plain` | `null` | 31 part 03 § 6.2 |
| `blank` | true | 31 part 03 § 6.2 |
| `starts_with`, `ends_with`, `matches`, `has_word` | false | 31 part 03 § 6.2 |
| `cat` | reads `null` as `""` | 31 part 03 § 6.2 |
| `missing` | counts `null` and `""` as missing | 31 part 03 § 6.2 |
| `and`, `or`, a condition's result | `null` is false | 31 part 03 §§ 5.1 and 6.4 |
| `!` | `!null` is true | 31 part 03 § 5.1 |

- **Evaluation never throws** (31 part 03 § 6.2).
- **What a read gives is 31's table:** an unsupplied optional input, a node that did not complete
  and `pass.previous` on the first pass all read `null` (31 part 03 § 6.1).
- **The pitfall stays, and the author documentation states it.** "Not over 65" is true when the
  age is missing. An author who means "known and not over 65" writes the `null` test
  (31 part 03 § 6.2):

```json
{ "and": [
    { "!==": [ { "var": "input.age.value" }, null ] },
    { "<=": [ { "var": "input.age.value" }, 65 ] } ] }
```

- **Revisiting the `null` rules is #1453,** moved out of Milestone 40 with the evaluator swap
  (`quick-rulings.md`, #1453). Not counted for that ruling: how many conditions compare an
  optional value.

### 5.2 A `null` list

A list is `null` when the node that makes it did not run, when a loop was skipped, or when an
optional list input was not supplied (31 part 03 § 6.1; `gates.md`, ruling 3). Unknown stays
unknown, where native JSON Logic would give an empty list (`producers.md`, round 6).

| Operation | On a `null` list | On an empty list | Ruling |
|---|---|---|---|
| `filter`, `map` | `null` | not restated; native JSON Logic gives an empty list | `producers.md`, round 6 |
| `merge` | `null`; also `null` when any one operand of several is `null` | not restated; native JSON Logic gives an empty list | `producers.md`, round 6; `open-decisions-proposals.md`, E23 |
| `reduce` | `null` | the starting value | `open-decisions-proposals.md`, E23 |
| `missing_some` | takes no list: its paths are literals, and it never gives `null` (§ 4.4) | the same | `open-decisions-proposals.md`, E22 |
| `first`, `last` | `null` | `null` | `producers.md`, round 6 and "The rule language" |
| `some` | false | false | `producers.md`, round 6 |
| `all` | false | false | `producers.md`, round 6 |
| `none` | true | true | `producers.md`, round 6 |
| `size` | `null` | 0 | `quick-rulings.md`, #1533; 31 part 03 § 5.2 |
| `blank` | true | true | `quick-rulings.md`, #1533 |
| `in` (membership), as the list | false | false | 31 part 03 § 5.1 |
| `all_pass` | fails, with its sentence | fails, with its sentence | `quick-rulings.md`, #1461 |
| `terms_subset` | reads as empty | empty | 31 part 03 § 5.4 |

Round 6 restates the empty-list answer for `all`, `some` and `none` only.

- **A derived gate with `some` is false on an empty or `null` list,** so the gated node is
  skipped then (`gates.md`, rulings 9 and 12).
- **Each new operation's `null` row becomes a conformance vector** (`producers.md`, round 6,
  "Left for the plan"; 31 part 03 § 6.3).
- **`reduce` on a `null` list gives `null`, and `merge` gives `null` when any operand is
  `null`.** In both, unknown stays unknown. R40's limits are on the start, the accumulator and
  the rule's result; the answer on a `null` list is a `null` row beside the `number` type, as
  `size` and the arithmetic operations have (`open-decisions-proposals.md`, E23;
  `design-rulings.md`, R40). Not checked: R40's own words put "never `null`" on the rule's
  result, not on the operation's. If the owner means that `reduce` itself can never give
  `null`, the answer changes to: publish refuses a `reduce` over a list that can be `null`.
  Nothing was run; no fixture uses `reduce`. **Settled 2026-12-26** (`design-rulings.md`,
  R600): an operand that is not a list gives what a `null` list gives; a `reduce` whose
  start or rule gives `null` gives `null`; a `missing_some` minimum above its path count is
  refused at publish. **Run 2026-12-27** by the third reader on a probe (Corvus 5.8.12): a
  `reduce` on a `null` list gave `null` and on an empty list its start.

### 5.3 An absent list against an empty one, and `blank`

- **An absent optional list stays distinct from an empty one.** `size` of an absent list is
  `null`; `size` of an empty list is 0 (`quick-rulings.md`, #1533).
- **`blank` accepts a list at 32.** It is true for an absent list and for an empty one. At 31 it
  accepts only text, so "absent or empty" took two tests (`quick-rulings.md`, #1533).
- **Why `blank` and not `size`:** widening an operation is compatible; changing what `size`
  returns is not (`quick-rulings.md`, #1533).
- **`blank` on text is unchanged:** true for empty text, text of only white space, and `null`
  (31 part 03 § 5.2).

An example. `input.prior_notes` is an optional list of texts. Three conditions, and what each
gives:

| Condition | Not supplied | Supplied, no elements | Two elements |
|---|---|---|---|
| `{ "blank": [ { "var": "input.prior_notes.value" } ] }` | true | true | false |
| `{ "===": [ { "var": "input.prior_notes.value" }, null ] }` | true | false | false |
| `{ ">": [ { "size": [ { "var": "input.prior_notes.value" } ] }, 0 ] }` | false (`size` is `null`) | false | true |

The second row is 31's test that tells absent from empty: `===` against `null` is accepted on a
list (31 part 03 § 5.1).

### 5.4 An empty or invalid computed value

- **A computed value that does not fit its format fails the node.** `null` is not validated
  (`quick-rulings.md`, #1593, point 1).
- **A value that is `null` as a whole is empty, and not invalid.** The node's `onEmpty` then
  acts: `accept` keeps the `null`, and `fail` fails the node with the sentence
  (`design-rulings.md`, R67; `open-decisions-proposals.md`, E33; part 01 § 7.1). Inside a rule
  an absent list stays distinct from an empty one (§ 5.3). **Ruled 2026-12-27**
  (`design-rulings.md`, R843): this holds for `first` and `last` of an empty list too. The
  whole `null` goes to `onEmpty`; R585's failure is of a `null` inside a value, such as a
  list element or an object's member, in a place the format does not let be `null`.
- **A `computed` node's `onEmpty` says what an empty value does:** `accept` or `fail`
  (part 01 § 7.1). Empty is blank text or an empty list (`quick-rulings.md`, #1593), or an object
  whose every member is `null`, blank text or an empty list; a boolean, number or choice is never
  empty (`package-questions.md`, P32).

## 6. Typing

32 keeps 31's typing (31 part 03 § 7). The points a builder needs:

- **Data and text are separate types.** Data is `string`, `number`, `boolean` and `date`. Text is
  any text format (31 part 03 § 7). At 32 the text formats are `plaintext` and `markdown`
  narrowed with `x-layout` (part 01 § 1.3).
- **`lower` and `trim` return their operand's format unchanged** (31 part 03 § 5.2).
- **`cat` refuses a Markdown operand;** convert with `plain` first (31 part 03 § 5.1).
- **An enum literal must be one of the enum's values** (31 part 03 § 7).
- **`"x-patientData": false` is only a mark.** A marked number fits wherever a number is
  expected, and the reverse (`package-questions.md`, P44).
- **A member a rule filters by must be data.** In the detector's findings format the members a
  rule tests with `===` are enums or plain strings, and a finding's `text` is a text format
  (`producers.md`, round 6). The format itself is in part 04 § 4.3.
- **The checker, the printer's parser, the conformance vectors and `plainConverts` all learn the
  new operations** (`producers.md`, round 6, "Left for the plan").

## 7. A `judgement` answer

- **`judgement`'s `answer` is a boolean or `null` at 32.** `null` means the text does not settle
  the question (`producers.md`, round 8). At 31 it is always a boolean.
- **On a `judgement`'s `answer` a rule may write four forms only:** `=== true`, `=== false`,
  `=== null` and `!== null` (`design-rulings.md`, R65).
- **Publish refuses every other read of the answer:** `!== false` and a bare `!`
  (`producers.md`, round 8), and also `!== true` and a bare read (`design-rulings.md`, R65).
  The sentence points to `=== true` or `=== false` (`producers.md`, round 8).
- **Why `!== false` and a bare `!`:** under § 5.1, `null !== false` is true and `!null` is
  true. Either would treat "could not tell" as "yes" and offer a macro
  (`producers.md`, round 8). `!== true` is the same fault mirrored: `null !== true` is true.
- **With `=== true`, an answer of `null` leaves the macro unoffered**
  (`package-questions.md`, "Following from these").
- **The rewriter writes an exact equivalent for each refused form:** `=== true` for
  `!== false` and for a bare read, and `=== false` for a bare `!` and for `!== true`. Each is
  exact on a 31 package, where the answer is never `null` (`migration-round.md`, A12;
  `design-rulings.md`, R65).
- **A macro choice's `if` is a bare read,** and stays one. It reads a required boolean that is
  never `null`. The two cases differ on purpose (`design-rulings.md`, R65; part 06 § 7.2).
- **The four forms hold inside a list operation too.** A rule inside `filter`, `map`, `some` or
  any other list operation that reads a `judgement`'s `answer` writes one of the four forms,
  and publish refuses every other read there (`design-rulings.md`, R78;
  `open-decisions-proposals.md`, E1).
- **A bare read is refused as an operand too.** The answer read with no comparison is refused
  alone as a condition and as an operand of `and`, `or` or `!`. R65 allows four forms only and
  refuses "a bare read", and an operand of `and` is one. E1, which R65 rules as recommended,
  says so in words (`design-rulings.md`, R65; `open-decisions-proposals.md`, E1;
  part 04 § 7.2).
- **The refusal covers the `judgement` format's `answer` only.** A nullable boolean of any
  other format keeps the plain `null` rules of § 5.1, since no guard is required elsewhere
  (`design-rulings.md`, R65, which is on a `judgement`'s `answer`;
  `open-decisions-proposals.md`, E1; `quick-rulings.md`, #1453).
- **Not counted:** how many fixture rules use `!== true`, a bare `!` or a bare read of an
  answer (`open-decisions-proposals.md`, E1, "Not checked").

The condition of a macro that follows a hand-written classifier:

```json
{ "===": [ { "var": "node.mentions_review.value.answer" }, true ] }
```

| The answer | `=== true` | `=== false` | `=== null` | `!== null` | `!== false` (refused) | `!== true` (refused) | a bare `!` (refused) | a bare read (refused) |
|---|---|---|---|---|---|---|---|---|
| `true` | true | false | false | true | true | false | false | true |
| `false` | false | true | false | true | false | true | true | false |
| `null` | false | false | true | false | true | true | true | false |

A related rule sits beside this one and is part 04's: a classifier's `question` that places a
value which can be `null` needs a guard in the node's own `if`, such as
`{ "!==": [ { "var": "input.note_type.value" }, null ] }`. The guard is the author's, and the
engine adds none (`producers.md`, round 8). For a macro's question the guard sits in the macro's
own `if`, which gates its classifier; publish refuses the question otherwise
(`design-rulings.md`, R18).

## 8. `matches`, `has_word` and the locale

- **`matches` and `has_word` are unchanged from 31** (31 part 03 § 5.3): I-Regexp with search
  semantics; the pattern a literal string of at most 200 code points; no flags; always
  case-sensitive.
- **The locale covers formatting only:** month and day names, and date and number formats.
  **Comparisons, `matches` and hashing stay invariant** (`input-kinds.md`, § The locale).
- **Only a template's formatting built-ins follow the locale.** In a rule, `cat` still writes a
  number in the invariant form, as at 31 (`design-rulings.md`, R55; 31 part 03 § 5.1). The
  built-ins are part 06's (part 06 § 2.6).
- **A rule may read `run.locale` and compare it,** as any closed choice (`design-rulings.md`,
  R55; § 3.1).
- **So the same rule gives the same answer on an `en-CA` and an `fr-CA` account.** A pattern runs
  with the invariant culture's options (31 part 03 § 5.3), `lower` uses the invariant culture's
  simple case mapping (31 part 03 § 5.2), and `in`, `starts_with`, `ends_with` and `has_word` are
  ordinal (31 part 03 §§ 5.1 to 5.3).
- **A rule that holds `matches` or `has_word` is evaluated in an activity,** and its decision is
  stored, because each evaluation has a time limit (31 part 03 § 5.3; `producers.md`, round 6,
  "Left for the plan").
- **The record keeps the pattern and the result, never the matched text** (31 part 03 § 5.3).
- **Two changes to these operations are outside Milestone 40:** code points outside the Basic
  Multilingual Plane in `\p{…}` (#1554) and a broader `has_word` (#1472) (`triage.md`, "Moved to
  Milestone 42").

An example: does the draft name the drug, in any case? The pattern is written in lower case and
the text is lowered first.

```json
{ "matches": [ { "lower": [ { "var": "input.consult_draft.content" } ] }, "letrozole|femara" ] }
```

A second example: a condition that holds on an `fr-CA` account only.

```json
{ "===": [ { "var": "run.locale" }, "fr-CA" ] }
```

## 9. Pairing two lists

**Pairing stays refused at 32, as at 31** (`design-rulings.md`, R116). The two operations the
pairing round ruled, `pair` and `join`, leave 32. No rule, at any site, puts two lists together
item by item.

### 9.1 What is refused

31 refuses every pairing by position, and 32 keeps that. A loop's `.value` drops skipped items,
so two loops over one list that each skip a different item give two lists of the same size,
misaligned by one (31 part 04 § 2.5; `quick-rulings.md`, #1485).

| Refused | Why | Ruling |
|---|---|---|
| `list[n]` and a numeric segment in a path, anywhere | a position is how two lists get paired | 31 part 03 § 2.2; § 2 |
| the operations `pair` and `join` | they are not operations of 32 | `design-rulings.md`, R116 |

- **`first` and `last` are not pairing.** Each reads one list (§ 4.3).
- **Joining a model's reply by key is not in 32 either.** It is #1612: a format keyword that
  guarantees one element for each key, checked when the reply arrives (`quick-rulings.md`,
  #1485).
- **A package that names `pair` or `join` is refused like any unknown operation.** Not ruled:
  a sentence of its own for either.

### 9.2 Why the two operations left

The independent review found that a `pair` of two loops' `.items` cannot be written
(`design-review.md`, finding 2-F5; `design-rulings.md`, R116):

- **It has no format a package can write.** R91 has the result match the properties of the
  format the node names. Each member would be an `.items` element (`item`, `title`, `state`,
  `reason`, `value`, `content`, `nodes`). No named format exists for that element, and a
  package's format file cannot write one: `nodes` is keyed by body id.
- **It has no place that can hold it.** The `computed` node that would hold the pair has no
  `format` to name. A loop's `in` is a reference string and never an expression (part 05
  § 2.1). Whether the operation could stand in a condition was not ruled.

Pairing two loops' outputs item by item is the use #1485 named as new, so the operations had
no use left that could be written.

### 9.3 What is kept, and where it goes

- **R90 to R97 are kept as the starting design,** in `design-rulings.md` under "The pairing
  round" and R97. They are not in force at 32 (`design-rulings.md`, R116).
- **This reverses the placing of #1485 in slice 3** (`quick-rulings.md`, #1485;
  `design-rulings.md`, R116).
- **#1485 was moved to Milestone 44** on GitHub, with a note, on the owner's word
  (2026-12-22; `design-rulings.md`, R116).

### 9.4 The two operations: not in 32

The first drafts of this section gave the operands, the typing and the refusals of `pair` and
`join`. They are removed with the operations. The forms the pairing round ruled are in
`design-rulings.md`, R90 to R97, for the milestone that takes #1485 up
(`design-rulings.md`, R116).

## 10. Line endings and a `\n` literal

What is ruled (`quick-rulings.md`, #1465):

- **`\r\n` is the one form:** in stored package files, in text inside a run, and in delivered
  text (point 1).
- **The model boundary is the one exception.** The engine converts `\r\n` to `\n` in what it
  sends to a model, and converts replies back before anything is checked, stored or hashed
  (points 2 and 4).
- **Typed inputs and extracted documents are converted on arrival** (point 5).
- **So every text a rule reads holds `\r\n` and no lone `\n` or `\r`** (point 3: "no lone `\n` or
  lone `\r` exists inside the engine").
- **`lines` counts `\r\n`, `\n` and `\r` each as one break,** as at 31 (31 part 03 § 5.2).
- **`matches` translates `.` so that it matches neither `\n` nor `\r`,** as at 31
  (31 part 03 § 5.3).

**Not ruled:** a `\n` written in a rule's literal. The ruling says: "a rule can write `\n` in a
literal. Both need a rule in the switch's plan" (`quick-rulings.md`, #1465, "Consequences read in
the code"). The audit lists it among the rules of 32 that a migrated package can break with no
step ruled (`audit.md`, round A, item 7), and A12 of `migration-round.md` does not name it. Open,
for the line-ending plan:

- whether publish refuses a `\n` in a literal, the formatter rewrites it to `\r\n`, or it is left
  as written;
- what it then means as an operand of `cat`, as the needle of `in`, as the operand of
  `starts_with` and `ends_with`, and inside a `matches` pattern or a `has_word` word;
- what the migration does with a 31 rule that holds one.

**Ruled 2026-12-24, all three:** a literal in a rule holds `\r\n` and no lone `\n` or `\r`; the formatter
rewrites a lone one and publish refuses an unformatted file. A literal then has no special
meaning in any operation: `cat`, `in`, `starts_with`, `ends_with` and `has_word` stay ordinal.
In a `matches` pattern a line break is written as `\r\n`, and publish refuses a lone `\n` or
`\r` there, escaped or not; the formatter does not rewrite a pattern. The same rule holds for
a string literal in a template. The migration rewrites each `\n` in a rule's or a template's
literal to `\r\n`, as a mechanical step in the line-endings plan, and a pattern it cannot
rewrite exactly is a hand edit with a notice (`design-rulings.md`, R198). Counted: no fixture
rule holds one; two fixture bodies write one in a template literal.

Not stated in the notes, and following from two kept rules: `size` counts code points
(31 part 03 § 5.2), so the `size` of a text with line breaks is larger at 32 than at 31 by one for
each break. No ruling speaks of it.
**Ruled 2026-12-24:** this is accepted. The migration's report lists every rule that takes
`size` of a text, with no edit (`design-rulings.md`, R199).

## 11. The formatter

A formatter of the `cargo fmt` kind rewrites a package's files to the one stored form. Publish
refuses any other spelling and names the formatter (`producers.md`, the decisions of 2026-12-06).

### 11.1 What it rewrites in a rule

| Found in a rule | Rewritten to | Ruling |
|---|---|---|
| `?:` | `if` | `producers.md`, the decisions of 2026-12-06 |
| a comparison with three operands, `a < b < c` | `a < b` and `b < c`, joined by `and` | `producers.md`, the decisions of 2026-12-06 |
| a native path inside a list operation (a path that starts at the element) | `item.value.…` | `producers.md`, the decisions of 2026-12-06 |
| `current` and `accumulator` inside `reduce` | `item.value` and `item.accumulator` | `producers.md`, the decisions of 2026-12-06 |

- **A rule pasted from another JSON Logic tool then works,** and the element is read one way in
  every stored rule (`producers.md`, the decisions of 2026-12-06).
- **It leaves `!!`, `==`, `!=` and `log` alone.** Rewriting them would change what the rule
  means, so publish still refuses them (`producers.md`, the decisions of 2026-12-06).
- **One case it will not decide.** When a pasted native path starts with a root's name and the
  element's format has a member of that name, the formatter changes nothing and reports both
  spellings for the author to pick (`producers.md`, the decisions of 2026-12-06). **Ruled
  2026-12-27** (`design-rulings.md`, R844): a path that starts `item.value`, `item.parent` or
  `item.accumulator` is always the stored form and is never reported, though an element of
  `.items` has a member named `item`. An undecided path never changes the script's exit code
  and never refuses a publish. **Stated 2026-12-27** (`../plan-21-formatter.md`): a native
  path needs no type. A path inside a list operation whose first segment is no root's name
  is rewritten whether or not the package types; a path that starts with a root's name is
  never rewritten, and is reported as undecided only where the list operand can be typed.
  **Ruled 2026-12-27** (`design-rulings.md`, R923, widening R844 by one start): a bare
  `item.<member>` inside a list operation, where the member is not `value`, `parent` or
  `accumulator`, is a native path and is rewritten (`item.status` becomes
  `item.value.item.status`), since a list operation's `item` has no other member; the
  roots whose paths are never rewritten are then `node`, `input` and `pass`. **Corrected 2026-12-28** (the fourth read; `../plan-21-formatter.md`): the roots never rewritten are the checker's own seven, `input`, `node`, `check`, `item`, `pass`, `param` and `run`, with `deliverable` under `checks/` (`V31/ExpressionChecker.cs:33, 42`, read); three were named here. **Ruled 2026-12-28** (`design-rulings.md`, R951, narrowing R923): `item.id`, `item.content` and `item.title` inside a list operation are left out of the rewrite and keep their refusal, which names `item.parent`. A native path under `missing` or `missing_some` inside a list operation is read as under `var` (`../plan-20-list-operations.md`). Plan 21's own choices, not ruled: `profile`, `snippet`, `part`, `macro` and `renderer` at a path's start are never rewritten; the three-operand rewrite covers `<` and `<=` only. **Ruled 2026-12-28 (R966):** both stand, with three more of plan 21's choices: the new sentences are said by the shape check and the parser, and the door adds only "unformatted"; with `--write` every file read is written; two shared sentences are split for the derived case. A standard operation's own version is `null`, meaning the standard defines it (`../plan-20-list-operations.md`, D11).
- **A lone line break inside one line of an array is split in two,** as migration step 59a
  does, where in any other string a lone `\n` or `\r` is rewritten to `\r\n`
  (`design-rulings.md`, R901, narrowing R598; R356). A bound passed by the rewrite is then
  refused for that.

An example. An author pastes this into a `computed` node whose format is an enum of `adult` and
`other`:

```json
{ "?:": [ { "<": [ 17, { "var": "input.age.value" }, 65 ] }, "adult", "other" ] }
```

Publish refuses the file as it stands and names the script. After the formatter runs, the file
holds:

```json
{ "if": [
    { "and": [
        { "<": [ 17, { "var": "input.age.value" } ] },
        { "<": [ { "var": "input.age.value" }, 65 ] } ] },
    "adult",
    "other" ] }
```

A pasted list rule, `{ "filter": [ { "var": "node.med_list.value.items" },
{ "===": [ { "var": "status" }, "active" ] } ] }`, is stored with `"item.value.status"` in place
of `"status"`.

### 11.2 The derived members it writes

- **The formatter works out and writes the members that are not the author's choice**
  (`producers.md`, round 11, "Written everywhere, owned by the formatter"):

| Member | Written by the formatter on | Ruling |
|---|---|---|
| `dependsOn.model`, `dependsOn.run`, `dependsOn.profile` | every node and check | `producers.md`, round 11; `names.md`, G2 and G6 |
| `expect.reproducible` | every kind but `agent` and `detect`; `true` by rule on a `retrieve` node; every leaf `true` on `computed` and `rendered` nodes | `producers.md`, rounds 7 and 11; `names.md`, G15; `package-questions.md`, P27 |
| `producer` | every kind but `agent`, where it follows from the kind (part 04 § 1). **Ruled 2026-12-28** (`design-rulings.md`, R951): the formatter repairs a wrong or a missing one; this table had left it out | `producers.md`, round 11; part 04 § 1 |

- **On an object format `expect.reproducible` names every leaf,** whoever writes it. A leaf inside
  a nested object is named by its path, and a list is one leaf. No object format takes a bare
  `true` or `false`, a `retrieve` node's included (`design-rulings.md`, R2).
- **The author writes only the two that are choices:** `producer` on an agent node, and
  `expect.reproducible` on an `agent` or `detect` node (`producers.md`, round 11).
- **Publish refuses a header whose derived member is wrong or missing,** and names the formatter
  as the fix (`producers.md`, round 11).
- **A member the formatter rewrites cannot stop a publish.** The guard that refuses is
  `expect.reads` (`producers.md`, round 11, "Requiring what a read may carry"). A key of it
  holds `false` and nothing else (`open-decisions-proposals.md`, E32; part 01 § 6.4).
- **Why the members are written at all:** the files explain themselves, and an edit that makes a
  node model-derived shows as a changed member in the package's history
  (`producers.md`, round 11).

For a rule this means: an author who changes a `computed` node's `expression` so that it reads an
agent node's output runs the formatter, and the header's `dependsOn.model` changes from `false`
to `true`. Published without that step, the file is refused.

### 11.3 Where it is built and who runs it

- **It is built in slice 2, in the package format library,** with a script beside the other
  package scripts (`package-questions.md`, P42).
- **In Milestone 40 an author runs that script.** Publish and import refuse an unformatted file
  and name the script (`package-questions.md`, P42).
- **The Editor runs it in Milestone 41,** on paste and on save, and shows the derived members
  read-only (`package-questions.md`, P42; `producers.md`, the decisions of 2026-12-06, and
  round 11).
- **In the migration's rewriter the formatter's derived members come after the steps that change
  which nodes exist,** and before the comparison of each `if` with its derived gate
  (`migration-round.md`, A18).

**Not ruled:**

- The script's name, its arguments and what it prints.
- The full list of what "the one stored form" covers beyond § 11.1 and § 11.2: JSON white space
  and member order, `var`'s array form and default, an `if` with no else, a `\n` literal (§ 10).
  The notes name only the four rewrites and the derived members. (Ruled below: `var`'s array
  form, its default and an `if` with no else are other spellings, left as written, R185.)
- Which slice gives the formatter its rule rewrites. The formatter is slice 2's
  (`package-questions.md`, P42) and the operations it rewrites are slice 3's (`triage.md`, the
  slices table).

**Ruled 2026-12-24, all three:** the script is `format-workflow-package.cs <package-dir>
[--write]`, and without `--write` it lists what would change. The stored form covers white
space, member order and the derived members, with the four rewrites; other spellings of a
rule are left as written. Slice 2 ships it without the rule rewrites, and slice 3 adds them
(`design-rulings.md`, R185). **Ruled 2026-12-25:** every JSON file and every header is
indented by two spaces, with members in the order of part 01's table for that file; this is
new at 32 (`design-rulings.md`, R238). The order does not reach inside a format file, which
is JSON Schema: there only the indentation is fixed (`design-rulings.md`, R248). With `--write` the script also writes `dag.mmd`, which
is committed for every package kept in a git repository (`design-rulings.md`, R247). Read: 31
has no formatter.

## 12. Limits

| Limit | Value | What happens over it | Ruling |
|---|---|---|---|
| expression nodes in one rule (operations, `var`s and literals) | 1,000 | publish and import refuse, with the site and the count | 31 part 01 § 7 (`expressionNodes`) |
| the same, for a gate publish derives | 1,000 | publish refuses the gate and never shortens it; the ways out are smaller conditions, or `alwaysRun` with its reason on the node | `gates.md`, ruling 8; `open-decisions-proposals.md`, E59 |
| nesting of any JSON value in a file, a rule included | 32 levels | publish and import refuse | 31 part 01 § 7 (`jsonDepth`) |
| a `matches` pattern | 200 code points | publish refuses | 31 part 03 § 5.3 |
| a counted repetition in a pattern | 100 | publish refuses | 31 part 03 § 5.3 |
| the text `matches` or `has_word` searches | 1 MiB | the node that owns the rule fails at run time | 31 part 03 §§ 5.3 and 11.3 |
| the time of all `matches` and `has_word` work in one evaluation of a rule | an engine setting, 2 seconds by default | the node or condition that owns it fails | R591, which changes 31 part 03 § 5.3: the limit is no longer for each pattern, so a list operation cannot multiply it |

- **The bounds are spec constants,** published as `bounds.json` and never set by a package or a
  deployment. `jsonDepth` and `expressionNodes` are checked before any other parsing
  (31 part 01 § 7). No ruling changes a value at 32.
- **A migrated gate over the size bound is a hand edit** (`migration-round.md`, A12).
- **Built at 31, and no part of the format:** the evaluator declines a rule deeper than 64, and
  every call into it runs under one lock for each evaluator (`reconciliation.md`, point 11).
- **`FormatBounds.depth`, 15, is not a bound on a rule.** It caps calls and the nesting of
  placements (31 part 04 § 7.8; `placements.md`, "What may nest").

**Not measured:** the cost for each element of a list operation. A `filter` over a long list runs
inside the evaluator's lock, and the engine builds a data object for each element
(`producers.md`, "Facts found on 2026-12-06" and round 6, "Left for the plan"; `reconciliation.md`,
point 11). **Stale since `../plan-20-list-operations.md`** (D7): our own compilers hold the
element on a stack of frames and make no copy of the data for each element. Measured on a
throwaway probe, not on the engine: a rule over 200 items nested twice took 33 ms, over
1,000 items nested twice 376 ms. **Ruled 2026-12-25** (`design-rulings.md`, R275): Milestone 40 adds no bound on the length of
a list a list operation walks, or on how deep list operations nest, beyond the two bounds
above. The plan for the operations times a rule over a 200-item list, nested twice, and over a
rows input at the file limit of 10 MB (R296), on the engine's evaluator; a bound returns to the owner only if that is slow.

## 13. The printer, the evaluator and the record

- **The printer writes a list operation as a function,** the form 31 uses for every named
  operation: `some(node.findings.value.findings, item.value.category = "…")`
  (`producers.md`, round 6). Its other rules are 31's (31 part 03 § 8).
- **A `.value.title` read prints as written,** and the record shows the raw value beside the
  title (31 part 03 § 8, with H32's path).
- **The evaluator stays the Corvus library behind our interface,** with our compiler registered
  for the operations. A registered `filter` runs its rule once for each element on a data object
  that holds the usual roots and `item`, so no rewriting step is needed (`producers.md`, "Facts
  found on 2026-12-06"; 31 part 03 § 9). This was read in the library's documentation for 5.8.12
  and not run. **Run since, on two throwaway probes** (Corvus 5.8.12;
  `../plan-20-list-operations.md`): our own compilers for `filter`, `map`, `some`, `all`,
  `none`, `reduce` and `missing_some` are each taken, and `item.parent` reaches the
  enclosing element. The plan keeps a stack of frames and does not build a data object for
  each element. Not run on the engine's own path.
- **Swapping the evaluator is not in Milestone 40** (#1458, #1459), so that the version that
  grows the rule language does not also change the evaluator (`triage.md`, "Moved to
  Milestone 42").
- **A refused operation is refused twice,** at publish and at run time (31 part 03 § 9;
  `reconciliation.md`, point 10).
- **What the record holds for a rule is 31's** (31 part 03 § 10): a decision for every condition,
  with the printed condition, and a `computed` node's row. The 32 record is part 08's.

## 14. Changes from 31

| Topic | 31 | 32 | Ruling |
|---|---|---|---|
| List operations | `map`, `filter`, `some`, `all`, `none` refused | allowed and typed; the element is `item.value` | `producers.md`, "The rule language" and round 6 |
| `reduce`, `merge`, `missing_some` | refused | `merge` and `missing_some` accepted; `reduce` accepted limited to a number. `reduce` gives `null` on a `null` list, `merge` when any operand is `null`; `missing_some` takes a minimum and literal paths (E22, E23) | `producers.md`, "The rule language" and round 10; `design-rulings.md`, R13 and R40 |
| `first`, `last` | none | new operations of ours; `null` on an empty list | `producers.md`, "The rule language" and round 6 |
| `item` | the innermost loop's item | also a list operation's element; `item.parent` is the next enclosing loop or list operation | `producers.md`, round 6 |
| `item.accumulator` | none | the result so far, inside `reduce`; always a `number` | `producers.md`, the decisions of 2026-12-06; `design-rulings.md`, R40 |
| `item.title` | none | the item's own name, inside a loop, typed as data: a `string`, never `null`; in a loop over another loop's `.items`, that element's `title` | `names.md`, H23; `design-rulings.md`, R22; `open-decisions-proposals.md`, E25 |
| A labelled choice's title | `input.<id>.title`, `node.<id>.title` | `input.<id>.value.title`, `node.<id>.value.title`; the old reads are refused | `names.md`, H32 and H33 |
| An element of `.items` | `label` | `title` | `names.md`, H23 |
| `blank` | text only | text or a list; true for an absent list and an empty one | `quick-rulings.md`, #1533 |
| `transcript_text` | none; the engine flattened a transcript itself | a new custom operation, version `1.0.0`, wherever a `plaintext` operand is accepted, with `\r\n` between turns; `null` on a `null` transcript | `input-kinds.md`, § Transcripts; `design-rulings.md`, R14; `open-decisions-proposals.md`, E10 |
| Pairing two lists | every pairing refused | the same: still refused. `pair` and `join` were ruled and then left 32 | `design-rulings.md`, R116 |
| `judgement`'s `answer` | boolean; any form may read it | boolean or `null`; a rule may write `=== true`, `=== false`, `=== null` and `!== null` only. `!== false`, a bare `!`, `!== true` and a bare read are refused | `producers.md`, round 8; `design-rulings.md`, R65 |
| `?:`, a three-operand comparison | refused, and the author rewrites | still not stored forms; the formatter rewrites them | `producers.md`, the decisions of 2026-12-06 |
| A native path inside a list operation | not applicable | the formatter rewrites it to `item.value.…` | `producers.md`, the decisions of 2026-12-06 |
| Where the model flag starts | at every node whose `producer` is not `computed` | a `detect` node's output is model-derived; a `retrieve` node's is not; an input that accepts OCR, is a transcript, or whose extraction gives Markdown is, which takes in every text input the migration writes | `design-rulings.md`, R11, R50, R62 and R110 |
| A derived `some` gate | none | derived only when the per-item condition reads `item.value` and values outside the loop; over a snippet folder it is expanded at publish into one condition for each item, joined by `or` | `design-rulings.md`, R15 and R115 |
| The derived flags | written by the author, checked at publish | written by the formatter in `dependsOn`, checked at publish | `producers.md`, round 11; `names.md`, G6 |
| `reproducible` on a `computed` node | `true`, written by the author | `expect.reproducible`, every leaf `true`, written by the formatter | `producers.md`, rounds 7 and 11 |
| An unformatted file | not a notion | refused at publish and import, which name the script | `package-questions.md`, P42 |
| Sites | a leaf's `if`; an `if` flow node's `if`; `until`; a part's `if` in `parts` | every node kind's `if`; `condition`; `stop.until`; `prompt.parts.<id>.if` | `gates.md`, ruling 1; `names.md`, rulings 4 and 5, G4 and G12 |
| A flow node skipped by its own `if` | not possible | `.value`, `.items` and `.content` read `null`, and so do `.stopped`, `.passes` and `.history` | `gates.md`, ruling 3; `open-decisions-proposals.md`, E50 |
| An empty `computed` value | no member | `onEmpty` with `accept` or `fail`; a value that is `null` as a whole is empty | `quick-rulings.md`, #1593; `names.md`, ruling 27; `design-rulings.md`, R67 |
| Text a rule reads | line endings are `\n` | line endings are `\r\n` | `quick-rulings.md`, #1465 |
| A detector's offsets | none | counted in the stored `\r\n` text | `package-questions.md`, P20 |
| `requires` | `operations` lists the custom operations used | also `first`, `last` and `transcript_text` when used; not `missing_some` | `producers.md`, "Facts found on 2026-12-06"; `open-decisions-proposals.md`, E10 and E22 |
| The text formats a rule types | `plaintext`, `markdown_block`, `markdown_inline` | `plaintext`, and `markdown` narrowed with `x-layout` | `input-kinds.md`, § Text formats |
| `null` in comparisons, arithmetic and dates | 31's rules | the same | `quick-rulings.md`, #1453 |
| `==`, `!=`, `!!`, `log`, `substr`, `list[n]` | refused | still refused | `producers.md`, round 6 and the decisions of 2026-12-06 |
| `all_pass`, `count_pass`, `terms_subset` | as built | the same | `producers.md`, round 6 |
| The bound of 1,000 expression nodes | on an author's rule | also on a gate publish derives | `gates.md`, ruling 8 |
| The locale | none; invariant culture always | a locale for formatting only, in a template's built-ins; comparisons, `matches` and `cat` stay invariant | `input-kinds.md`, § The locale; `design-rulings.md`, R55 |
| Run facts a rule reads | `run.date`, `run.id`, `run.package`, `run.engine` | also `run.locale`, a closed choice of the supported locales | `design-rulings.md`, R55 |

## 15. Not ruled, and left to the plans

### 15.1 Gaps

1. **Ruled:** `pair` and `join` leave 32, and pairing stays refused, as at 31. R90 to R97 are
   kept in `design-rulings.md` as the starting design, and #1485 was moved to Milestone 44 on
   2026-12-22 (`design-rulings.md`, R116; § 9).
2. **A `\n` literal in a rule** under the line-ending switch: refused, rewritten or left; its
   meaning in each operation; and the migration's step. Left to the line-ending plan (§ 10).
   **Ruled 2026-12-24:** `design-rulings.md`, R198; § 10.
3. **Answered:** the name stays `transcript_text`; `null` on a `null` transcript; a turn with no
   speaker is its text alone; allowed wherever a `plaintext` operand is accepted; versioned and
   listed in `requires.operations` (`open-decisions-proposals.md`, E10; § 4.5).
4. **Ruled:** on a `judgement`'s `answer` a rule may write `=== true`, `=== false`, `=== null`
   and `!== null` only; `!== false`, a bare `!`, `!== true` and a bare read are refused,
   inside a list operation too (`design-rulings.md`, R65 and R78; § 7).
5. **Answered:** `missing_some` takes a literal minimum and one array of literal paths, gives a
   `list<string>` and never `null` (`open-decisions-proposals.md`, E22; § 4.4).
6. **Answered:** `reduce` on a `null` list gives `null`, and `merge` gives `null` when any
   operand is `null` (`open-decisions-proposals.md`, E23; § 5.2).
7. **Answered:** a rule may not read a member of what `first` or `last` gives; it writes `map`
   before `last` (`open-decisions-proposals.md`, E24; § 4.3).
8. **Answered:** `item.title` types as data in a rule, a `string` that is never `null`
   (`open-decisions-proposals.md`, E25; § 3.2).
9. **Ruled:** a rule may read `run.locale`, a closed choice of the supported locales
   (`design-rulings.md`, R55; § 3.1).
10. **Ruled:** in a rule `cat` still writes a number in the invariant form
    (`design-rulings.md`, R55; § 8).
11. **The formatter:** the script's name and arguments; the full list of what the stored form
    covers beyond the four rewrites and the derived members; and which slice adds the rule
    rewrites, since the formatter is slice 2's and the operations are slice 3's (§ 11.3).
    **Ruled 2026-12-24:** `design-rulings.md`, R185; § 11.3.
12. **Bounds on list operations:** none is ruled beyond the 1,000 nodes and the 32 levels (§ 12).
13. **The refusal sentences** for each new refusal here: a list operation's rule that is not a
    boolean, `item.parent` with nothing enclosing, a `merge` operand that is not a list, a
    `reduce` that is not on numbers (R40), each refused form on a judgement's answer (R65), an
    unformatted file.
    The sentences are reviewed once, in slice 6 (`names.md`, ruling 19).
14. **Ruled:** an input is model-derived when it accepts OCR (`"ocr": true`), is a transcript,
    or its extraction gives Markdown, and so is a rule that reads it (`design-rulings.md`, R50
    and R110; §§ 3.1 and 4.5). Every migrated
    text input has `"ocr": true`, so a `computed` node that reads one directly is recorded
    `dependsOn.model: true`; the author's way out is `"ocr": false`, except where the extraction
    gives Markdown: that input stays model-derived whatever `ocr` says
    (`design-rulings.md`, R62 and R110; § 3.1).
15. **The printed form of the new operations beyond the function form:** `first`, `last`,
    `reduce`, `merge`, `missing_some` and `transcript_text` follow "every other
    operation" by 31's rule (31 part 03 § 8). **Ruled:** each prints as `name(a, b)`
    (`design-rulings.md`, R147).

### 15.2 Places where two notes disagree and no later ruling settles it

1. **Ruled:** which forms are refused on a `judgement` answer. Round 8 of `producers.md` and
   A12 of `migration-round.md` named `!== false` and a bare `!` and did not say the rest. Four
   forms are allowed and every other is refused, inside a list operation too
   (`design-rulings.md`, R65 and R78; § 7).

No disagreement was found between the notes and `01-files-and-members.md` on this part's topic.

### 15.3 Rulings that rest on something not measured or not checked

- **`reduce` and `item.accumulator`:** the limited form (R40) was judged to pass round 10's test
  by reading 31's checker. Nothing was run, and no fixture uses `reduce`, so the limit was
  tried on no real rule (`design-rulings.md`, "The two checks the agent owed" and R40).
- **`reduce` on a `null` list** (`open-decisions-proposals.md`, E23): rests on a reading of
  R40's words; nothing was run.
- **The other roots inside a list operation:** read in the evaluator library's documentation for
  5.8.12, not run (`producers.md`, "Facts found on 2026-12-06").
- **The cost for each element of a list operation,** under the evaluator's lock: unmeasured
  (`producers.md`, round 6, "Left for the plan"; `reconciliation.md`, point 11).
- **The list operations were tried once,** on the saved replies for eight fictional notes, with a
  small evaluator written for the trial and not the engine's. The trial used `filter`, `map`,
  `some` and `last` only (`producers.md`, "The rule language", 2026-12-06).
- **The `null` rules:** how many conditions compare an optional value was not counted
  (`quick-rulings.md`, #1453).
  **Counted 2026-12-24,** by a text match: 30 of the fixtures' 134 written conditions read an
  optional input, in 10 packages (`../register-sort.md`, "The 16 checks").
- **The line-ending switch:** measured on one model, the closed-weight stand-in; the line endings
  of extracted documents were not measured (`quick-rulings.md`, #1465).
- **The classifier rulings, the `null` answer among them:** not tried on a model
  (`package-questions.md`, round B).
- **A model-derived input** (`design-rulings.md`, R50 and R110): what 31 records for an input with
  `channel: image` was not checked.
- **Every migrated text input is model-derived** (`design-rulings.md`, R62; § 3.1): counted on
  2026-12-23: no `computed` node in the 22 fixtures that publish reads a text input directly.
- **The live packages were not read** for any count behind these rulings (`names.md`, "Read and
  counted"; `gates.md`, "Read and counted").

### 15.4 Left to a slice's plan by the notes

- **Slice 3's plan:** the checker, the printer's parser, the conformance vectors and
  `plainConverts` for the new operations; a conformance vector for each new `null` row
  (`producers.md`, round 6, "Left for the plan"). Nothing for `pair` and `join`, which left 32
  (`design-rulings.md`, R116; § 9).
- **The line-ending plan:** the rule for a `\n` literal, and for the join of a part's lines
  (`quick-rulings.md`, #1465).
- **Slice 2's plan:** the formatter and its writing of the derived members
  (`package-questions.md`, P42; `producers.md`, round 11, "Left to the plan").
- **Slice 4's plan:** the measurement of waiting (`gates.md`, "Left to slice 4's plan").
- **How derived gates use `some` is not in that list.** No note leaves it to a plan, and an
  earlier draft of this line cited `gates.md` for it wrongly. Both points the review raised
  are ruled. A node that a check in a check loop reads is needed whenever the check loop is,
  with no finer gate (`design-rulings.md`, R102; part 05 § 7.4). A gate over a loop on a
  snippet folder is expanded at publish into one condition for each item, joined by `or`; its
  exact form is slice 4's plan (`design-rulings.md`, R115; part 05 § 7.4).
- **Slice 6's plan:** the refusal sentence for each old name, such as `input.<id>.title`
  (`names.md`, "Left to slice 6's plan").
- **The migration's rewriter:** the step that rewrites each refused form on a judgement's answer
  (`!== false`, a bare `!`, `!== true`, a bare read; `design-rulings.md`, R65), and
  the hand edit for a gate over the size bound (`migration-round.md`, A12); the rewrite of a
  31 `.title` read (`names.md`, H32); the `computed` node that flattens a transcript
  (`input-kinds.md`, § Transcripts; its id and value are ruled, `design-rulings.md`, R150). Each slice adds its own steps (`migration-round.md`, A15).
