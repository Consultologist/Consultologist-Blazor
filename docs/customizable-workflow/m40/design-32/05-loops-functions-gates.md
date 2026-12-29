# 05. Loops, functions and gates

This part says how the flow nodes of specVersion 32 behave (`for`, `while`, `if`, `case`), how a
loop's items are named, how a function and its `call` work, and how publish works out one gate
for every node so that a node nothing needs does not run. It leans on part 01 for every member's
name and shape (`01-files-and-members.md`, §§ 6, 8 and 9), on part 03 for the rule language
(`some`, `null`, why pairing stays refused), on part 06 for macros and their generated
classifiers, on part 08 for
the record, and on part 09 for the migration. Where 32 keeps a rule of 31, the rule is stated
briefly and 31 part 04 is cited.

Two sources are cited beside the notes. `gates.md`, ruling 10, keeps "always run" as "decided on
2026-11-30"; that decision is the body of issue #1547, which was read for this part and is cited
as (#1547, § n). The body of #1592 was read the same way.

## 1. What every flow node shares

A flow node is a folder with an `index.json`. Its members are in part 01 § 8, with the members
every node shares in part 01 § 6. This part adds the behaviour.

- **A flow node is `computed`,** even when its body holds agent nodes (31 part 04 § 1). It has no
  `using` (`producers.md`, round 10).
- **A body is a struct, `{ nodes, returns }`.** `returns` is the full name of one of that body's
  own children, with its root: `node.sections.draft`, `check.coverage.one`. Inside a function it
  is counted from the function's root. Publish refuses a `returns` that is not a direct child of
  the body (`names.md`, ruling 6 and G5; rule unchanged from 31 part 04 § 1).
- **`format` is written and checked** against the format that `returns` gives the node (31 part 04
  § 1). At 32 a `format` member holds a name or a named format narrowed, never an inline schema,
  so a loop's "list of X" is a format file (`formats.md`, #1426). A check loop names the
  package's one file for a list of `check_result`, with the fixed name `check_results`
  (`open-decisions-proposals.md`, E64; `design-rulings.md`, R81; part 07 § 1.4).
- **The formatter writes `expect.reproducible` and `dependsOn`** on a flow node; the author writes
  neither (`names.md`, G15; `producers.md`, round 11). The three flags still cross levels as at
  31: into a loop's items from its source, out through `returns`, and through a call's arguments
  and result. A condition passes none of them on to what it chooses (31 part 04 § 4).
- **Every flow node takes its own `if` and may carry `alwaysRun`** (`gates.md`, ruling 1;
  `names.md`, G17). Both are section 7's.
- **A check loop is the exception to G17.** It is a root, as a check is, and carries no
  `alwaysRun` (`design-rulings.md`, R63; part 07 § 1.4).
- **A flow node has none of the `on…` structs** (part 01 § 7.1).
- **Scope is unchanged.** A body node reads its siblings, the nodes of the bodies that enclose it,
  aligned by path, and the top level. A node inside a body is read from outside through its flow
  node, never directly (31 part 04 § 4).

## 2. `for`

Members: part 01 § 8.1.

### 2.1 What `in` may name

`in` is a reference string that names a list. It is never an expression: a list that has to be
computed is a `computed` node, which `in` then names (31 part 04 § 2.2). No ruling changes the
sources:

| Source | Example | How its items are named at 32 (section 3) |
|---|---|---|
| an array input | `"input.sections.value"` | the loop's `title` and the position |
| a snippet folder | `"snippet.standards"` | each file's own `title`, where it is not empty |
| a list in a visible node's value | `"node.plan.value.sections"` | the loop's `title` and the position |
| a list field of the outer item | `"item.value.paragraphs"` | the loop's `title` and the position |
| a loop's `.items` | `"node.sections.items"` | each element's `title`, the production item's name (`design-rulings.md`, R22) |
| inside a function, a parameter's list | `"param.sections.value"` | by what each call passes (`package-questions.md`, P46); it is a loop over a snippet folder when every call passes that parameter one (§ 6) |

- **The source must be typed as a list** (31 part 04 § 2.2).
- **Item ids are unchanged:** 1-based for data, the file's stem for a snippet folder item (31 part
  04 § 2.2).
- **An empty list and a `null` list both settle at 0 items,** never a failure. For a `null` list
  the loop's row says which reference was `null` (31 part 04 § 2.4).
- **At most 200 items run in one loop instance.** This is an engine setting, checked at run time
  (31 part 04 § 2.4).
- **Publish works out a package's worst case, as at 31.** It refuses a package whose worst
  case passes the instance limit (10,000 at 31), and writes a note when the worst case
  passes the calls limit or the minutes limit. A loop counts as its bound: the smallest of
  its `stop.max`, its list's known length and the 200 items. The limits are engine settings,
  recorded in the job's header (`design-rulings.md`, R137; part 08 § 3.1).
- **Whatever has a row of its own is one instance:** a node, a loop item, a pass, a
  deliverable, a check, and also an extraction and a generated classifier
  (`design-rulings.md`, R140). **The calls counted at publish are the calls counted at the
  run:** `agent`, `detect` and `retrieve` nodes and each generated classifier; each request
  of a `retrieve` is one call (`design-rulings.md`, R138 and R139; part 04 § 11.4).

### 2.2 `parallel`

- **`parallel` is one integer from 1 to 15: the most items that run at once**
  (`names.md`, G3 and G13). It replaces 31's boolean `parallel` and its `maxParallel`.
- **1 means one item at a time, in list order.** Item *n*+1 starts when item *n* completes
  (`names.md`, G3; behaviour as 31 part 04 § 2.3).
- **Above 1, the items are scheduled up to that number at a time,** and the next starts, in list
  order, when one completes (31 part 04 § 2.3).
- **The package states only the most.** The owner's reason: whether a loop runs in parallel
  could later be decided at the run (`names.md`, G3).
- **There is no "no cap".** A loop always states its number (`quick-rulings.md`, #1474).
- **Publish refuses a boolean in `parallel`** with a sentence, since the name is 31's with a new
  type (`names.md`, G13).
- **The number applies to each loop instance,** so the numbers of nested loops multiply, and the
  engine's per-job ceiling still limits the whole job (31 part 04 §§ 2.3 and 8).
- **`parallel` is about speed and ends nothing** (`names.md`, G13).

### 2.3 `stop { until, max }`

The two rules that end a loop sit together. Whichever is reached first ends it
(`names.md`, G12).

- **`stop.until` is a condition checked after each item.** The loop stops after the item where it
  holds. It reads that item's body nodes by bare id, `item`, and anything that runs before the
  loop (31 part 04 § 2.4). `null` means every item runs.
- **`stop.until` is allowed only with `parallel: 1`** (`names.md`, G13). Stopping after an item
  needs the items in order.
- **`stop.max` is the most times the body runs.** On a `for` it is an integer of at least 1, or
  `null` for no cap. It is always written (`names.md`, ruling 20). The loop runs the first `max`
  items in list order (31 part 04 § 2.4).
- **Items that did not run stay in the loop's count and in `.items`,** with the state `not_run`
  and a reason: "stopped early at …" or "not run: beyond max …" (31 part 04 § 2.4).
- **`.stopped` says how the loop ended:** `"until"`, `"bound"` (its `max` was reached) or `"end"`
  (31 part 04 § 2.4).

### 2.4 The body, and how an item is read

`body.nodes` runs once for each item, and `body.returns` names the node whose value is that
item's value (part 01 § 8.1).

Inside the body:

| Read | Gives | Ruling |
|---|---|---|
| `item.id` | the item's id | unchanged from 31 (part 04 § 2.6) |
| `item.value` | the element: a row, a folder item's `value` struct, an element of a node's list | 31 part 04 § 2.6; `names.md`, H21 |
| `item.content` | a snippet folder item's body; no other item has it | unchanged from 31 (part 04 § 2.6) |
| `item.title` | the item's name (section 3); in a rule a `string` that is never `null` | `names.md`, H23; `open-decisions-proposals.md`, E25 |
| `item.parent` | the enclosing loop's item; refused in an outermost loop | unchanged from 31 (part 04 § 2.6) |

- **In a loop over another loop's `.items`, `item` is the `.items` element.** It then also has
  `.item`, `.state`, `.reason` and `.nodes.<id>`, and its `.value` and `.content` are those of
  the element (§ 2.5), not a source element and a folder item's body. Part 03 § 3.1 has the one
  table of `item`'s members for each loop source (31 part 04 § 2.6).
- **`item.value.<field>` reads a folder item's fields** as before, because the fields now sit
  under `value` in the file's header (`names.md`, H21).
- **`item.value.title` is an author's own field named `title`;** `item.title` is the item's name.
  The engine tells them apart by what comes before `.title` (`names.md`, H17 and H32).
- **A list operation of the rule language is an inner scope too.** Inside it `item` is the
  operation's element, and `item.parent` is the item of the next enclosing loop or list operation
  (`producers.md`, round 6). Part 03 has the detail.

### 2.5 Reading a loop from outside

| Read | Gives | Ruling |
|---|---|---|
| `.value` | the values of the items that completed, in item order | unchanged from 31 (part 04 § 2.5) |
| `.items` | every item, in item order, each with its state and outputs | unchanged from 31 (part 04 § 2.5) |
| `.content` | the standard rendering, as block Markdown: each item's text, with no heading | `design-rulings.md`, R1; `input-kinds.md`, § Text formats |
| `.state` | `"completed"`, `"skipped"` or `"not_run"`: the loop node's own state | unchanged from 31 (part 04 § 2.5) |
| `.stopped` | `"until"`, `"bound"` or `"end"` | unchanged from 31 (part 04 § 2.4) |

Each element of `.items` (31 part 04 § 2.6, with one member renamed):

| Member | Null | Meaning | Ruling |
|---|---|---|---|
| `item` | never | the source element | unchanged from 31 |
| `title` | never | the item's name (section 3); 31's `label` | `names.md`, H23 |
| `state` | never | `"completed"`, `"skipped"` or `"not_run"`: the state of the item's `returns` node | unchanged from 31 |
| `reason` | `null` when completed | package text and fixed engine sentences only, never patient text | unchanged from 31 |
| `value` | `null` unless completed | the value of `returns` | unchanged from 31 |
| `content` | `null` unless completed | the text of `returns` | unchanged from 31 |
| `nodes` | never | each body node for this item: `.value`, `.content`, `.state` | unchanged from 31 |

**Ruled 2026-12-25:** `item` is a wrapper, `{ id, value }`, and `{ id, value, content }` for a
folder loop, in publish's schema too (`design-rulings.md`, R240). Read in 31's code: the run
already writes it so.

- **`.value` holds completed items only.** An item that was skipped or not run is absent from it,
  and is seen through `.items` (31 part 04 § 2.5).
- **The three states are a closed set.** A failed item fails the job and never reaches a reader
  (31 part 04 § 2.6).
- **An item is `skipped` when its `returns` node is skipped,** for example by that node's own
  `if` or by an untaken branch (31 part 04 § 2.6).
- **A loop skipped by its own `if` has the state `skipped`,** and its `.value`, `.items` and
  `.content` read `null` (`gates.md`, ruling 3). A loop over that `.items` then has a `null`
  source and settles at 0 items (§ 2.1).
- **Pairing two lists stays refused at 32, as at 31.** No operation puts two loops' `.items`
  together item by item: the two operations the pairing round ruled left 32
  (`design-rulings.md`, R116; part 03 § 9). A loop over another loop's `.items` still reads
  each element with its state (§ 2.4).
- **A loop's `.content` writes no heading at 32.** It is each item's text, joined by blank
  lines; 31 wrote `## <item name>` over each item (31 part 04 § 2.5). A heading is written by
  a node (`design-rulings.md`, R1; `names.md`, H16). Not checked: whether documents outside
  the fixtures rely on the automatic heading (`design-rulings.md`, "Not checked").
- **The migration's heading node sits after the loop, not inside it.** It is one `rendered`
  node. It goes over the loop's `.items` and writes each heading and each item's text, the
  element's `content`. Every reader of the loop's `.content` is pointed at the new node. The
  loop and its `returns` are left alone, so `.value` and `.items` do not change. This replaces
  R1's "a node inside the loop ... that is the loop's `returns`" for the migration: a node
  that is the `returns` puts its heading into `.value` and into each element's `value` and
  `content` too. Not tried on a package (`design-rulings.md`, R99; § 8; part 09 §§ 4.3 and
  6.2).
- **The migrated heading equals 31's only for an ordinary field value.** R1 says "so no document
  changes". 31's heading was the item's name: the field trimmed, cut to 120 characters ending
  in "…", and the position name ("Sections 2") when the field was empty after trimming
  (31 part 04 § 2.7; `V31/Run/PlanRunner.Loops.cs`, `Name`). The migrated node writes `## `
  and the field as it is, read from the element's `item`. So a document changes where a field is
  empty, has white space around it, or is longer than 120 characters: an empty one gives `## `
  where 31 wrote `## Sections 2`. Not counted: whether any fixture has such a value. Whether the
  migrated node should reproduce the fallback is not ruled.
- **`.stopped`, `.passes` and `.history` read `null` on a flow node skipped by its own `if`,**
  as `.value`, `.items` and `.content` do. `.state` is `skipped` and says why. `.passes` is not
  0 and `.stopped` is not `"check"`: those are the answers of a `while` that ran its check and
  made no pass, which is a different thing (`open-decisions-proposals.md`, E50; `gates.md`,
  ruling 3; § 4). Not checked: what the 31 engine gives for these members on a loop in an
  untaken branch.

### 2.6 Example

A fictional loop that reads earlier letters in order until one answers the referral question,
`nodes/letters/index.json`:

```json
{
  "kind": "for",
  "producer": "computed",
  "title": "Prior letter",
  "description": ["Reads the earlier letters, oldest first, and stops at the first that answers."],
  "format": "letter_summaries",
  "if": { "===": [ { "var": "input.read_prior_letters.value" }, true ] },
  "alwaysRun": null,
  "expect": { "reproducible": false, "reads": {} },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "in": "input.prior_letters.value",
  "parallel": 1,
  "stop": {
    "until": { "===": [ { "var": "node.read_letter.value.answer" }, true ] },
    "max": 5
  },
  "body": { "nodes": ["read_letter", "letter_summary"], "returns": "node.letters.letter_summary" }
}
```

What happens on a job with four letters, where the second answers the question:

- **Items 1 and 2 run, one after the other.** After item 2 `stop.until` holds and the loop stops.
  `.stopped` reads `"until"`.
- **Items 3 and 4 are `not_run`,** with the reason "stopped early at Prior letter 2". They are in
  `.items` and absent from `.value`.
- **The rail, progress, History and the record name the items** "Prior letter 1" to "Prior
  letter 4": the list is data, so the loop's `title` and the position name each item (section 3).
- **On a job where `read_prior_letters` is `false`,** the loop is skipped by its own `if`. Its
  `.value`, `.items` and `.content` read `null`, and its row says `skipReason: own_if` (§ 7.9).

## 3. How a loop's items are named

The rule is one sentence: **an item is named by its own `title` when it is a file that has a
non-empty one, and by the loop's `title` and its position otherwise** (`names.md`, H16 and H30).
One case has a rule of its own: a loop over another loop's `.items` names each item by that
element's `title` (`design-rulings.md`, R22).

| The item | Its name | Ruling |
|---|---|---|
| a snippet folder item whose file has a non-empty `title` | that `title` | `names.md`, H16 |
| a snippet folder item whose `title` is `""` | the loop's `title` and the item's position | `names.md`, H16 |
| an element of an input list | the loop's `title` and the item's position | `names.md`, H29 |
| an element of a node's output | the loop's `title` and the item's position | `names.md`, H30 |
| an element of another loop's `.items` | that element's `title`, the production item's name | `design-rulings.md`, R22 |
| any unnamed item, where the loop's `title` is `""` too | the loop's id, a space and the item's position (`sections 2`) | `names.md`, H20; `design-rulings.md`, R48 |

- **A loop has no member for naming its items.** 31's `itemLabel` is gone (`names.md`, H16).
- **No name is drawn from data.** The engine copies no field of an input or of a model's output
  into a name, and renames no field (`names.md`, H30). An author's field named `title` stays a
  plain field, read as `item.value.title` (`names.md`, H17).
- **One list may mix the two forms:** "Pathology", "Section 2", "Plan" (`names.md`, H16).
- **Where the loop's `title` is `""`, an unnamed item is named by the loop's id, a space and the
  position,** as in `sections 2`. It is the form 31 uses with a label (`names.md`, H20;
  `design-rulings.md`, R48; 31 part 04 § 2.7).
- **Where the names are shown:** the rail, progress, History and the record. A heading in a
  document is assembled by a node, and a loop's `.content` writes none (`names.md`, H16;
  `design-rulings.md`, R1).
- **`item.title` is a read inside a loop,** and gives the same name (`names.md`, H23).
- **`item.title` never holds patient data,** so the record keeps an item's name for life.
  31's seven-day rule for names drawn from an input or a model has nothing left to govern
  (`names.md`, H30; `patient-data.md`, ruling 1 as amended).
- **A snippet folder passed into a function keeps its files' names.** A loop over a function's
  parameter names its items by the files' own `title` when the parameter is passed a snippet
  folder, as it would outside the function. Publish knows at each call what is passed. A
  parameter that is passed data gives numbered items (`package-questions.md`, P46). Counted: no
  fixture defines a function, so none passes a folder this way
  (`open-decisions-proposals.md`, E52).
- **The other reads of a name stay refused for now:** `snippet.<folder>.<item>.title`,
  `input.<id>.title` and `node.<id>.title` (`names.md`, H33 and H34).
- **31's remaining naming rules have no ruling against them:** a name is trimmed and cut to 120
  characters, and a reason always uses the position name, since a reason can land in a
  deliverable (31 part 04 § 2.7).

**A loop over `.items`.** Each element of `.items` carries `title`, the production item's name
(`names.md`, H23). At 31 a loop over `.items` named its own items with `"itemLabel": "label"`
(31 part 04 § 2.7). That member is gone. At 32 a loop over another loop's `.items` names each
item by that element's `title`, with no member written for it (`design-rulings.md`, R22). So a
loop that checks each produced section shows the section's own name beside each check, and
`item.title` inside it reads that name, since `item.title` is the item's name (`names.md`, H23).
The element's `title` is the engine's own value and never patient data
(`design-rulings.md`, R22), so the rule that a name is kept for life holds here too.

**What the record keeps.** An item's row is named as above, and the name is kept for life
(`names.md`, H30). **Not ruled:** the members of a loop's row at 32. At 31 the row carries
`parallel`, `maxParallel` and the field `itemLabel` named (31 part 04 § 9); the record's shape is
left to slice 5's plan (`names.md`, H1). **Ruled 2026-12-24:** `parallel` as the one integer,
with `count`, `stopped` and `reason`; `maxParallel` and `itemLabel` are gone
(`design-rulings.md`, R174).

### Example

The fictional snippet folder of part 01 § 13.2, `snippets/standards/`, lists two items there,
`history` and `plan`. For this example only it has a third, `exam`, between them, so its
`index.json` reads `"items": ["history", "exam", "plan"]`. Its format is still
`standard_section` (part 01 § 14.1), so each item's `value` holds all three members. Two of the
item files have a name and one does not.

`snippets/standards/history.md`, its header:

```json
{ "title": "History",
  "value": { "heading": "History of the present illness", "standard_year": 2026,
             "opening": null } }
```

`snippets/standards/exam.md`, its header:

```json
{ "title": "",
  "value": { "heading": "Examination", "standard_year": 2026, "opening": null } }
```

`snippets/standards/plan.md`, its header:

```json
{ "title": "Plan",
  "value": { "heading": "Assessment and plan", "standard_year": 2026, "opening": null } }
```

The loop of part 01 § 8.1 runs over `snippet.standards` and has the `title` "Section". Its
items are shown as "History", "Section 2" and "Plan". `item.title` reads the same three strings
in the body. `item.value.heading` reads the author's field, which the loop never uses as a name.
If the loop's `title` were `""`, the second item would be named `sections 2`: the loop's id, a
space and the position (`design-rulings.md`, R48). 31 writes a position name the same way, with
the loop's label in place of the id (31 part 04 § 2.7).

## 4. `while`

Members: part 01 § 8.2.

- **The body runs, then again for as long as `while` holds and `stop.until` does not,** at most
  `stop.max` passes (31 part 04 § 3.2; `names.md`, G12).
- **`checkFirst: false` checks after each pass,** so at least one pass runs. **`checkFirst: true`
  checks before each pass,** so zero passes are possible: `.passes` is then 0, `.stopped` is
  `"check"`, and the returned node reads as skipped (31 part 04 §§ 3.1 and 3.2).
- **`stop.max` is required on a `while`,** from 1 to 15, and `null` is refused. `max` has one
  definition for both loop kinds: the most times the body runs (`names.md`, ruling 20; range
  unchanged from 31 part 04 § 6).
- **`while` and `checkFirst` stay flat,** outside `stop` (`names.md`, G8).
- **A `while` has no `parallel`.** Its passes run in order and are numbered (31 part 04 § 3.1).
- **What a pass reads is unchanged:** this pass's nodes by bare id, `pass.number`,
  `pass.previous.node.<id>`, `pass.parent.number` and `pass.history` (31 part 04 § 3.3).
- **Read from outside:** `.value` and `.content` are the last pass's `returns`; `.passes` is the
  count; `.stopped` is `"check"`, `"until"` or `"bound"`; `.history` is every pass. A `while`'s
  `format` is exactly the format of its `returns` (31 part 04 § 3.4).
- **A `while` skipped by its own `if` reads `null` for all of these:** `.value`, `.content`,
  `.passes`, `.stopped` and `.history`. Zero passes under `checkFirst: true` is a different
  thing, with `.passes` 0 and `.stopped` `"check"` (`open-decisions-proposals.md`, E50; § 2.5).
- **A body node that is neither returned nor read is still refused** (31 part 04 § 10.1).
  `alwaysRun` is not accepted for it there: 31's refusal stays inside a `while` body, and R53
  applies outside one (`design-rulings.md`, R117; § 7.6). The fix is 31's: return the node, or
  read it from a body node or from the condition.
- **A node read only by a `while`, in its body or in its condition, is needed whenever the
  `while` itself is needed.** Publish derives no finer gate, because it cannot know how many
  passes run (`package-questions.md`, P5).
- **Reaching `stop.max`:** 31's design says it is a named state, "stopped at its bound of 3; the
  check never stopped holding", and the run continues with the last pass's output (31 part 04
  § 3.2). The names round did not check this and left "what a `while` does when it reaches its
  `max`" to slice 6's plan, to be written into the one definition (`names.md`, "Left to slice
  6's plan"). It is listed in the last section.
  **Ruled 2026-12-24:** it completes, `.stopped` reads `bound`, the row carries the reason
  sentence, and the job goes on with the last pass, as at 31 (`design-rulings.md`, R194). Read
  in 31's `PlanRunner.Flow.cs`: the row is `Completed` with `stopped: "bound"`.

Example: part 01 § 8.2 gives `nodes/refine/index.json`, a `while` with `stop.max` 3 whose body is
`draft_summary` and `judge`. Suppose a top-level node `house_style_notes` is read only by
`draft_summary`. It is needed whenever `refine` is needed, on every job where `refine` runs,
however many passes follow (`package-questions.md`, P5).

## 5. `if` and `case` flow nodes

Members: part 01 §§ 8.3 and 8.4.

### 5.1 `if`

- **The decision is `condition`.** The member `if` on an `if` flow node is the node's own gate,
  as on every node (`gates.md`, ruling 2; `names.md`, ruling 5).
- **`then` runs when the condition holds, `else` when it does not.** `else` may be `null`
  (31 part 04 § 5.1).
- **An untaken `if` with no `else` has the state `skipped`,** and its `.value` and `.content`
  read `null` (31 part 04 § 5.3).
- **The two members answer two questions.** The node's `if` says whether the node runs at all;
  when it does not hold, neither body runs and the node is `skipped` (`gates.md`, rulings 1 and
  3). `condition` then chooses a body.

### 5.2 `case`

- **`case` names the subject,** a reference string typed as an enumerated string, never an
  expression (31 part 04 § 5.2). It keeps its name (`names.md`, ruling 5).
- **Each branch's `values` lists one or more of the subject's raw enum values.** A value sits in
  at most one branch, and `null` is never listed (`names.md`, ruling 7; rule unchanged from 31
  part 04 § 5.2).
- **Every `case` is exhaustive:** the branches list every value, or there is an `else`. A subject
  that can be `null` needs an `else`, and `null` goes there (31 part 04 § 5.2).
- **A branch may be explicitly empty,** `"nodes": []` with `"returns": null`, both together. For
  those values the `case` reads as skipped (31 part 04 § 5.2).

### 5.3 Format, state and the record

- **The format of an `if` or `case` is the union of what its bodies return,** and one format when
  every body returns the same (31 part 04 § 5.3).
- **A union is written as a format file.** The author writes `formats/<id>.json` with `anyOf` at
  its root, one branch for each format a body returns, and the flow node's `format` names it.
  When every body returns one format, the node names that format and no file is needed
  (`open-decisions-proposals.md`, E57; `formats.md`, #1426). The dialect allows a root `anyOf`
  for a format no model is sent (part 01 § 14.1).
- **The rewriter makes the file for a 31 node with an inline union,** names it from the node's
  id, and writes a notice (`open-decisions-proposals.md`, E57; `design-rulings.md`, R28). Not
  counted: how many fixture `if` or `case` nodes have bodies of different formats. The dialect
  id in the example below is E5's.

  ```json
  {
    "$schema": "urn:consultologist:spec:32:dialect",
    "title": "Note or class",
    "anyOf": [ { "$ref": "plaintext" }, { "$ref": "classification" } ]
  }
  ```

- **The decision is recorded** in the job's `decisions` list, with the printed condition or the
  subject and the branch taken (31 part 04 § 5.3).
- **A gate uses which branch is taken,** not only whether one is (§ 7.3).

Examples: part 01 §§ 8.3 and 8.4.

## 6. Functions

A function is a named, sealed sub-workflow in `functions/<id>/`, run by a `call` node. Members:
part 01 § 9 for the definition and § 7.5 for the `call`. 32 changes three names and nothing in
the behaviour:

- **The body is `body { nodes, returns }`** (`names.md`, H3), where 31 has `nodes` and `ret`.
- **A parameter has `title`** where 31 has `label` (`names.md`, H8).
- **Every `format` is a name or a named format narrowed** (`formats.md`, #1426).

What 32 keeps (31 part 04 § 7):

- **Parameters are typed and all required.** A call passes every one. An optional value is a
  nullable format, and the caller passes the literal `null` (31 part 04 § 7.2.1).
- **`uses` lists the package's snippets, macros, formats and renderers the function uses.**
  Built-in and catalogue formats need no listing. A function's own definition may not share an
  id with one it lists (31 part 04 § 7.3).
- **The scope is sealed.** Inside a function a template, a condition or an expression may read
  `param.<id>`, `node.<id>` for nodes inside the function, `item` and `pass` of loops inside the
  function, and its own and its listed definitions. It may not read `input.*`, a node outside
  it, a caller's `item` or `pass`, `run.*` or `profile.*` directly, `check.*` or `deliverable.*`
  (31 part 04 § 7.4). Everything a function uses is therefore visible at the call: data
  through `with`, definitions through `uses`.
- **A function may hold every node kind a package's `nodes/` may hold,** and calls of other
  functions. Recursion, deliverables and checks are refused (31 part 04 § 7.5). The kinds 32
  adds, `detect` and `retrieve`, are node kinds like the others (`producers.md`, rounds 3 and
  4), and are allowed inside a function (below).
- **`body.returns` names one node that always has a value,** and one format. An `if` with no
  `else`, a `case` with an empty branch, or a node that may be skipped is refused there
  (31 part 04 § 7.6).
- **A `call` is a header only.** `with` names every parameter and only those. Each argument is a
  reference string or the literal `null`, type-checked against the parameter's format
  (31 part 04 § 7.7). A read of a labelled choice's title, where it is passed, is written
  after `.value` at 32 (`names.md`, H32).
- **A call's body runs inline** in the caller's orchestration, under the same per-job ceiling
  (31 part 04 § 7.7).
- **Calls nest at most 15 deep,** measured at publish (31 part 04 § 7.8).
- **Record keys go through the call node:** `node.history_section.write`; the function's name is
  on the call's row (31 part 04 § 7.9).
- **A macro's `if` is evaluated where the macro is placed,** in the function's sealed scope
  (31 part 04 § 7.10).

The owner accepted five proposals on functions as written (`design-rulings.md`, R70). **Each
statement in the five groups below is not tried on any package:** no fixture defines a function
(every `functions/index.json` has `"items": []`) and none has a `call`.

> **Moved out of Milestone 40 on 2026-12-25** (`design-rulings.md`, R256)**: four of the five groups below,** E52, E53, E54 and
> E56. They stay written here as the starting point and are not in force. In Milestone 40 a
> function holds what it held at 31, with the renames, and publish refuses three things inside
> a function, each with its own sentence: a `detect` or `retrieve` node; the placement of a
> macro that has a `classifier`; and a `call` argument that is a whole snippet folder. **The
> group "Gates across a call" (E55) stays in force,** since gates are derived for every node.
> **Ruled 2026-12-25** (`design-rulings.md`, R271 to R274): the three sentences are
> "Function '<f>' holds node '<n>', a <detect | retrieve> node; functions hold neither at specVersion 32: place it at the package's top level and pass its value in.";
> "Function '<f>' places macro '<m>', which has a classifier; at specVersion 32 such a macro is placed only at the package's top level.";
> "Node '<n>' passes the whole folder snippet.<folder> to function '<f>'; at specVersion 32 a call takes one snippet: pass snippet.<folder>.<item>."
> No milestone is named for lifting the refusals; they are lifted when a real package needs one.
> No stored version in production defines a function or has a `call` (read 2026-12-25 by the
> other agent: 182 versions, none).

**Passing a whole snippet folder** (not in force, R256)
(`open-decisions-proposals.md`, E52; `design-rulings.md`, R70):

- **The argument is the folder's reference, written as a loop's `in` writes it:**
  `"standards": "snippet.standards"`. 31's list of argument forms has `snippet.<folder>.<item>`
  and not the folder; this adds `snippet.<folder>`. Not tried on any package.
- **The parameter declares a named list format whose element is the folder's `format`.** Not
  tried on any package.
- **Inside, the loop runs over `param.<id>.value`.** `item.value.<field>` and `item.title` are
  read as in any loop. Not tried on any package.
- **`item.content` and `item.id` may be read there.** Publish then refuses every call that
  passes that parameter anything other than a snippet folder. Not tried on any package. The
  other answer was to refuse `item.content` inside a function, because the parameter's format
  types only the value; it was not taken.

**A loop over a parameter that is passed a snippet folder** (not in force, R256)
(`open-decisions-proposals.md`, E53; `design-rulings.md`, R70):

- **It is a loop over a snippet folder, when every call passes that parameter a snippet
  folder.** Publish checks it at each call. Not tried on any package.
- **A macro whose question places `item` may then be placed inside such a loop,** and publish
  refuses a call that passes the parameter data (`macros-round.md`, M15). Not tried on any
  package. The refusal's sentence is not written.

**A generated classifier's body inside a function** (not in force, R256)
(`open-decisions-proposals.md`, E54; `design-rulings.md`, R70):

- **It may read what a prompt inside that function may read:** `param.<id>`, the function's own
  nodes, `item` and `pass` of loops inside it, and snippets the function owns or lists in
  `uses`. Not tried on any package.
- **A read of `input.*`, of a node outside, or of `run.*` is refused at that placement,** with a
  sentence that names the macro and the place (`package-questions.md`, P7). Not tried on any
  package.
- **The macro's `if` still may not name a `param`** (31 part 03 § 4.2). Not tried on any
  package.
- **So a macro whose body reads `input.consult_draft` cannot be placed both at the top level
  and inside a function.** The author writes two macros over one shared snippet. Not tried on
  any package.

**Gates across a call** (in force)
(`open-decisions-proposals.md`, E55; `design-rulings.md`, R70):

- **A `call` reads everything its `with` names,** so each of those is needed whenever the call
  is needed. No finer gate is derived from what the function does with a parameter. Not tried
  on any package.
- **Inside the function, gates are derived as at the top level,** from the readers inside it,
  with `body.returns` needed whenever the call runs. Not tried on any package.
- **The call's own gate comes from the call's readers and its `if`.** Not tried on any package.
- **One function called from two places gets the same inner gates;** only the two calls' gates
  differ. Not tried on any package.
- **Not checked:** #1527 (a function's inner edges in `resolve.json`'s graph) was moved to
  Milestone 42 as "No reader in 32 needs them" (`quick-rulings.md`). Where an inner node's gate
  is kept in `resolve.json` may need those edges. #1547's body was not read for this.

**`detect` and `retrieve` nodes inside a function** (not in force, R256)
(`open-decisions-proposals.md`, E56; `design-rulings.md`, R70):

- **They are allowed.** Each argument in their `with` follows the sealed scope, as a `call`'s
  does (`design-rulings.md`, R4). Not tried on any package.
- **`using` names a catalogue entry, which needs no listing in `uses`.** Not tried on any
  package.
- **Not checked:** `producers.md`, rounds 3 and 4, were searched for the word "function" and
  not read in full; no line there speaks of a function's body.

### Example: a loop over a parameter

A fictional function `draft_all` takes a parameter `standards`. Its loop,
`functions/draft_all/sections/index.json`:

```json
{
  "kind": "for",
  "producer": "computed",
  "title": "Section",
  "description": null,
  "format": "section_drafts",
  "if": null,
  "alwaysRun": null,
  "expect": { "reproducible": false, "reads": {} },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "in": "param.standards.value",
  "parallel": 4,
  "stop": { "until": null, "max": null },
  "body": { "nodes": ["write"], "returns": "node.sections.write" }
}
```

- **A call that passes the snippet folder of section 3** gives items named "History", "Section 2"
  and "Plan", as the same loop would outside the function (`package-questions.md`, P46).
- **A call that passes a list from an input** gives "Section 1", "Section 2" and so on.
- **The call passes the folder as `"standards": "snippet.standards"`,** and the parameter
  declares a named list format, here `standard_sections`, whose element is the folder's
  `format`. Not tried on any package (`open-decisions-proposals.md`, E52; `design-rulings.md`,
  R70).

The two fragments, as the call's `with` and the function's `inputs` write them:

```json
{ "with": { "standards": "snippet.standards", "draft": "input.consult_draft.content" } }
```

```json
{ "inputs": { "standards": { "title": "The standards", "description": null,
                             "format": "standard_sections" } } }
```

## 7. The gate model

At 31 a node with no `if` runs on every job, even when everything that reads it is skipped. At
32 publish works out, for every node, whether anything needs it (#1547; `gates.md`).

### 7.1 One gate, two halves

- **A node runs only when its own `if` holds and at least one reader needs its result**
  (#1547, § 1; `gates.md`, ruling 6).
- **Publish combines the two into one gate for each node:** the node's own `if`, **and** the `or`
  of what each reader needs. What a reader needs includes the reader's own gate and the branch
  decisions it depends on (#1547, § 1).
- **Where one reader always needs the node, only the node's own `if` is left** (#1547, § 1).
- **Publish works backwards from the roots: the deliverables and the checks** (#1547, § 1;
  `design-rulings.md`, R47).
- **A node nothing needs does not run.** No call is made, no prompt is sent, and no time or
  tokens are spent on it (#1547, "The problem").
- **The work is done once, at publish.** The engine uses the result and derives nothing during
  the job (#1547, "Decided").

### 7.2 The author's half: every node takes its own `if`

- **`for`, `while`, `if` and `case` nodes each take an `if`,** with the leaves' meaning: when it
  does not hold, the node is skipped (`gates.md`, ruling 1). It is always written, and `null`
  means "always" (part 01 § 6).
- **A flow node skipped by its own `if` reads as one inside an untaken branch reads at 31:** the
  state `skipped`, with `.value`, `.items` and `.content` reading `null` (`gates.md`, ruling 3).
- **An author no longer wraps a loop in an `if` flow node to skip it.** The wrapper added a
  folder level and a record row, and the skip reason named the wrapper (#1592, "Context").
- **Only a node's own `if` makes it a node that may not run** (`gates.md`, ruling 6). A reader of
  such a node handles `null` as at 31. The derived half never does this (§ 7.3).

### 7.3 The derived half: what a reader needs

- **A read by a condition is a use.** A node read by a node's `if`, a flow node's decision or a
  deliverable's `if` is needed whenever the thing deciding could still run. The condition it
  feeds cannot gate it; the conditions above it can (`gates.md`, ruling 5).
  **Ruled 2026-12-24:** publish does not look inside a condition for a finer gate. The fixture
  `example-problem-list` has the case: its node `follow_up` is read only by a decision inside a
  folder loop, is needed whenever the loop has an item, and runs on every job, as at 31
  (`design-rulings.md`, R202).
  **Ruled 2026-12-25:** such a node has a derived gate, and it is trivial: `gate.readers` lists
  the reader with `needs` `null`, no `needed` decision is written, and `alwaysRun` is refused
  there (`design-rulings.md`, R242).
- **A check is always a root, as a deliverable is.** It runs unless its own `if` says no, and
  it has no derived gate. What a check reads is needed whenever the check's `if` holds, so an
  agent node read only by a check runs, as at 31 (`design-rulings.md`, R47; part 01 § 10).
- **A node that a check in a check loop reads is needed whenever the check loop is,** with no
  finer gate. The check loop is a root, so that is whenever the check loop's own `if` holds.
  The check's own `if` may read `item.state`; publish makes no gate from it and refuses
  nothing for it (`design-rulings.md`, R102; § 7.4; part 07 § 1.4).
- **Whenever a reader runs, the node it reads has run.** The derived part is the `or` of what
  the readers need, and publish checks this. An author is never asked for a null guard because
  of a gate they did not write (`gates.md`, ruling 6).
- **A reader inside a branch needs a node only when that branch is taken.** The gate uses which
  branch is taken: a node read only by the `urgent` branch of a `case` does not run when another
  branch is taken (#1547, "Tests it needs").
- **Where possible the gate reads a flow node's branch decision, not its state.** The gate then
  does not wait for the flow node to finish, and two flow nodes cannot wait on each other
  (#1547, § 1).
- **What a gate reads is part of the derived graph.** The engine waits for it (#1547, § 2).
- **Ruled 2026-12-26** (`design-rulings.md`, R630): where a gate would wait on its own
  node, publish leaves that term out of the gate and refuses nothing. The node then runs a
  little more often, never less. **Since the third read** (`../plan-25-derived-gates.md`):
  the same rule is applied again to the `some` that a lift through a loop or a coarse gate
  adds, where that loop's list is the output of a node that depends on the gated node.
- **Ruled 2026-12-27** (`design-rulings.md`, R903): a reader's need that fails to evaluate
  counts as holding. The node runs, and the failure is reported once, on the reader's own
  row. The node's own `if` that fails still fails the node. **Ruled the same day** (R930):
  a reader for which no need could be derived is written with `"needs": null`, and a need
  that fails only in the node's frame, where the reader's own `if` does not fail, writes
  no log line.
- **Ruled 2026-12-28** (`design-rulings.md`, R954; `../plan-25-derived-gates.md`): for a
  read of an earlier pass (`pass.previous.node.<id>`), a node is never its own reader; a
  reader reached only through such a read gives its own `if` as the need; and those reads
  stay out of the order and the circle check, and count in R630's "depends". Each rule
  can only make a node run more. 31's graph gives such a read no key
  (`V31/SourceDerived.Graph.cs`), so 32's gate graph fills it. The plan's own reading,
  not ruled: a reader that reaches a node through an earlier pass and also through this
  pass gives the ordinary row for this pass's read. **Ruled 2026-12-28 (R969):** that
  reading stands. **Ruled the same day (R968):** a node whose only reader loops over an
  empty folder gets a gate of `false`; it publishes and never runs, and the report's list
  names it.

### 7.4 Readers inside loops

- **A reader inside a loop needs a node only when the loop's list has at least one item,** and,
  where the reader has a per-item condition, at least one item that passes it
  (`gates.md`, ruling 12).
- **Publish writes that gate with `some` over the loop's own list,** only where the per-item
  condition reads `item.value` and values outside the loop (`gates.md`, ruling 9;
  `design-rulings.md`, R15). `some` is in 32's rule language (`producers.md`, round 6).
- **A `some` gate is false on an empty or `null` list,** so the node is skipped then
  (`gates.md`, rulings 9 and 12; `producers.md`, round 6).
- **A gate over a loop on a snippet folder is expanded at publish.** Publish writes no `some`
  there, since a rule never reads a snippet. It writes one condition for each item of the
  folder, joined by `or`, and the whole is counted against the size bound (§ 7.7). The exact
  form is slice 4's plan (`design-rulings.md`, R115; part 03 § 3.1).
- **The node waits for the list,** wherever the list comes from (`gates.md`, ruling 12).
- **Where the per-item condition reads a node inside the loop, publish refuses.** The gate would
  wait for the loop while the loop's items wait for the node (`gates.md`, ruling 9).
- **The cost of waiting is reasoned and not measured:** nothing when the list is an input or a
  snippet folder. When the list is another node's output, the node starts after that node
  finishes, so the job is longer by at most the shorter of the two. Slice 4 measures the effect
  on job times (`gates.md`, ruling 12).
- **Where the per-item condition reads `item.id` or `item.content`, publish refuses,** and
  `alwaysRun` is the way out (`design-rulings.md`, R15). A `some` rule cannot name either: a list
  operation's `item` has `.value` only (`producers.md`, round 6). R15 does not name `item.title`;
  by its "only", a condition that reads it, or any other member of `item`, gets no derived gate
  either (`open-decisions-proposals.md`, E60).
  **Ruled 2026-12-24:** in a loop over a snippet folder a per-item condition may read `item.id`,
  and publish writes each item's id into the expanded gate as a constant. The refusal of
  `item.id` holds only for a loop over data; `item.content` stays refused in both
  (`design-rulings.md`, R202).
  **Ruled 2026-12-24:** a folder loop's condition may also read `item.title` and the fields of
  `item.value`, each written into the expanded gate as a constant (`design-rulings.md`, R208).
- **A reader inside nested loops, where the inner list is a field of the outer item:** publish
  derives a `some` inside a `some` (`design-rulings.md`, R69). In the inner rule the outer item
  is `item.parent` (`producers.md`, round 6; § 2.4).
- **A need carried inwards, to a node inside a loop that the need was written outside of,
  gains one `parent` on each `item` read for each `for` crossed** (§ 2.4: `item.parent` is
  the enclosing loop's item; stated by `../plan-25-derived-gates.md` after the third read,
  2026-12-27). Without it the need would read the inner loop's item in the node's frame.
- **A reader inside nested loops, where the inner list is made by a node inside the outer
  loop:** publish derives the coarser gate. The node outside is needed whenever the outer loop
  has at least one item (`design-rulings.md`, R69).
- **For nested loops publish refuses nothing and asks for no `alwaysRun`.** This narrows ruling
  9 of `gates.md` for nested loops only, after P5's coarser gate for a `while`
  (`design-rulings.md`, R69; § 7.5).
- **A reader that is a check in a check loop gets the coarse gate too.** The node it reads is
  needed whenever the check loop is, as for a `while` (P5) and nested loops (R69). Publish
  writes no `some` over the `.items` for it, refuses nothing and asks for no `alwaysRun`. So
  the standard check's `if`, `{ "===": [ { "var": "item.state" }, "completed" ] }`, is allowed,
  and a top-level node read only by such a check runs whenever the check loop does
  (`design-rulings.md`, R102 and R47). Inside `some` over the same list `item.value` would be
  the whole element, so the per-item condition could not be copied as it stands; the coarse
  gate needs no copy.
- **Neither fixture that nests loops has the case today** (`design-rulings.md`, R69). In both,
  `composer-sources` and `example-nested-note`, the inner list is made inside the outer loop,
  and no node inside the inner loop reads a node outside both loops
  (`open-decisions-proposals.md`, E58, "Not checked").

A gate for a reader in a loop over `item.value.paragraphs`, itself inside a loop over
`input.sections.value`, whose per-item condition is that the paragraph's `kind` is `narrative`:

```json
{ "some": [ { "var": "input.sections.value" },
            { "some": [ { "var": "item.value.paragraphs" },
                        { "===": [ { "var": "item.value.kind" }, "narrative" ] } ] } ] }
```

Where `paragraphs` came instead from a node inside the outer loop, the gate is the coarser one,
that the outer list has at least one item. Its stored form is not ruled.

### 7.5 A node read only by a `while`

It is needed whenever the `while` itself is needed, whether the read is in the body or in the
condition (`package-questions.md`, P5; § 4). #1547 and the gates round ruled only for loops with
a list.

### 7.6 Where publish refuses, and `alwaysRun`

- **Publish refuses the package where it cannot derive a gate.** The sentence names the node,
  the reader and the reason, and suggests a fix (#1547, § 3).
- **The list of such cases is closed, and `alwaysRun` is refused outside it**
  (`open-decisions-proposals.md`, E60, with R53's case below):
  1. a reader inside a loop whose per-item condition reads anything other than `item.value` and
     values outside the loop: a node inside the loop, `item.id`, `item.content`, `item.title`
     or any other member of `item` (`design-rulings.md`, R15; `gates.md`, ruling 9; § 7.4).
     In a loop over a snippet folder `item.id`, `item.title` and the fields of `item.value`
     are not such a case: publish writes each into the expanded gate as a constant
     (`design-rulings.md`, R202 and R208);
  2. a gate over the size bound (`open-decisions-proposals.md`, E59; § 7.7).
- **A node read only by a `while` is not a case:** its gate is the `while`'s need (§ 7.5).
- **A reader inside nested loops is not a case.** Publish derives a `some` inside a `some`, or
  the coarser gate over the outer list; it refuses nothing and asks for no `alwaysRun`
  (`design-rulings.md`, R69; § 7.4). Case 1 still holds for the per-item condition itself.
- **A check in a check loop is not in case 1.** What it reads is needed whenever the check loop
  is, with no finer gate, whatever its own `if` reads: `item.state`, or any other member of
  `item` (`design-rulings.md`, R102; §§ 7.3 and 7.4).
- **A node inside a function is not a case.** Gates are derived inside a function as at the top
  level. Not tried on any package (`open-decisions-proposals.md`, E55; `design-rulings.md`,
  R70; § 6).
- **`alwaysRun` is the author's way out.** The author writes `"alwaysRun": { "reason": "…" }` on
  the node (`names.md`, ruling 12). It means the author accepts possible unused calls. The node's
  own `if` still applies (#1547, § 3).
- **The reason is required** (`gates.md`, ruling 10). It is one string, never `null`, never `""`
  and never only spaces (`open-decisions-proposals.md`, E39; part 01 § 6.3).
- **A node that nothing reads is refused at publish, unless it carries `alwaysRun` with its
  reason.** It then runs on every job, as at 31, whenever its own `if` holds
  (`design-rulings.md`, R53). This is a node no deliverable, check, node or condition reads at
  all; a node whose readers do not need it on one job is skipped as `not_needed` (§ 7.9).
- **Inside a `while` body `alwaysRun` does not rescue such a node.** A body node that is
  neither returned nor read is refused there as at 31, and `alwaysRun` is not accepted there.
  R53 applies outside a `while` body (`design-rulings.md`, R117; § 4).
- **`alwaysRun` is allowed in those two places and refused anywhere else:** where publish
  cannot derive a gate (`gates.md`, ruling 10), and on a node that nothing reads, which widens
  ruling 10 (`design-rulings.md`, R53). So an author cannot use it to switch off a gate that
  publish can derive.
- **`alwaysRun` is never written by the engine or by the migration's rewriter** (`gates.md`,
  ruling 10). The agent making a hand edit in the migration may write it with its reason,
  recorded in the notice; "never written by a migration" meant the rewriter
  (`design-rulings.md`, R16 and R53).
- **It is shown in the source, in `resolve.json`, in the publish report and in History**
  (`gates.md`, ruling 10; #1547, § 3). History shows it from Milestone 41; in Milestone 40 it is
  in the downloaded record (`design-rulings.md`, R25).
- **Every node kind may carry it,** flow kinds included (`names.md`, G17). It sits beside `if`
  and outside `expect`, because it is an instruction to the engine and not a claim something
  checks (`names.md`, G14).
- **A deliverable has none** (`names.md`, G9). **A check has none either,** and no `onEmpty`:
  it is always a root (`design-rulings.md`, R47).
- **A check loop has none.** It is a root too. This is an exception to G17, which gives every
  flow node the member (`design-rulings.md`, R63; part 07 § 1.4).

### 7.7 The size bound

- **One gate may hold at most 1,000 expression nodes.** This is the existing bound on one rule
  (`bounds.json`, `expressionNodes`), not a new number (`gates.md`, ruling 8).
- **Publish refuses a gate over the bound and never shortens one** (`gates.md`, ruling 8).
- **`alwaysRun` is allowed on a node whose gate is over the bound.** A gate over 1,000
  expression nodes is a gate publish cannot derive, since it may not keep it and never shortens
  it. Publish refuses the package, and the sentence names two ways out: make the conditions
  smaller, or write `alwaysRun` with its reason on the node (`open-decisions-proposals.md`,
  E59; `gates.md`, rulings 8 and 10; `design-rulings.md`, R16).
- **Not checked:** whether any fixture's derived gate comes near the bound. The migration round
  lists "a node with no derivable gate, and a gate over the size bound" as two things
  (`migration-round.md`, A12), which can also be read as "the over-bound case is not a no-gate
  case"; if the owner reads it so, the only way out is smaller conditions.

### 7.8 Where the gate is kept

- **Only in `resolve.json`, never in the author's files.** A gate saved in the source would go
  out of date when a reader is added or changed, and the next publish could not tell it from a
  condition the author wrote (#1547, § 2; `SESSION-LOG.md`, 2026-11-30).
- **Publish works it out again for each new version.** Publishing the same source from any door
  gives the same result (#1547, § 2).
- **Stated 2026-12-28** (the fourth read; `../plan-25-derived-gates.md`, Task 1): `alwaysRun` on a `resolve.json` entry is a member of the closed entry definition and is added to the `resolve` schema with `gate`.
- **`resolve.json` holds three things for a node:** the `if` the author wrote, unchanged; the one
  combined rule the engine uses, or `null` when there is none; and where each part of the gate
  came from, so History can say why a node was not needed (#1547, § 2).
  **Ruled 2026-12-25:** `if` stays the author's rule; `gate` is a struct, always written, with
  `gate.rule`, the one combined rule or `null`, and `gate.readers`, a list of
  `{ reader, needs }`: each reader's rooted key and the rule under which it needs the node,
  `null` when it always does; `[]` for a node with no derived half. The record's
  `notNeededBy` names the readers whose `needs` was false (`design-rulings.md`, R233). Still
  slice 4's: how a reader inside a loop is written there.
- **The gate code belongs in the shared format library,** so the Editor's preview (Milestone 41,
  #1558) uses the same code as publish (#1547, § 4).

**Ruled 2026-12-25** (`design-rulings.md`, R281): a reader inside a loop is one `readers`
entry whose `needs` is the `some` rule over the loop's list; the rule is `true` when the
reader has no condition of its own, and for a folder loop it is the `or` of one condition for
each item. A generated classifier's `if` holds the macro's `if`; its one reader is the placing
node, with `needs` the `or` of the `if`s above its placements, or `null` when a placement
sits in the body. Not tried on a package.

**Amended 2026-12-26** (`design-rulings.md`, R639): the classifier's `needs` is the placing
node's gate joined with that `or`, or the placing node's gate alone when a placement sits in
the body. By R281's words alone a classifier whose macro sits in the body would run while its
placing node was skipped, against § 7.10.

```json
"readers": [ { "reader": "node.sections.draft",
  "needs": { "some": [ { "var": "input.sections.value" },
                       { "===": [ { "var": "item.value.kind" }, "urgent" ] } ] } } ]
```

### 7.9 What the record says when a node is skipped

- **The row says why:** `skipReason`, a required enum with three values, `own_if`, `not_needed`
  and, since R175, `nothing_to_run`
  (`gates.md`, ruling 11; `names.md`, ruling 13).
- **For `not_needed`, `notNeededBy` holds the readers whose need was false**
  (`gates.md`, ruling 11; `names.md`, ruling 13).
- **When both halves are false the row says `own_if`,** which is checked first
  (`gates.md`, ruling 11).
- **History can say it in words,** for example "not needed: urgent_letter doesn't apply"
  (#1547, § 2). That line waits for Milestone 41; in Milestone 40 the two members are in the
  downloaded record (`design-rulings.md`, R25).
- **Ruled:** `notNeededBy` is a list of the readers' rooted keys, in key order, and `null`
  unless the row says `not_needed`. Both members are `null` on a row that was not skipped. A
  third value, `nothing_to_run`, is for a flow node whose own choice left nothing to run: an
  `if` whose chosen branch is empty, an empty `case` branch, a `while` whose check is false
  before pass 1. A node in an untaken branch has no row, as at 31. The derived half is a
  decision with the site `needed`; an `if` flow node's choice has the site `condition`
  (`design-rulings.md`, R175; part 08 § 5.4).

### 7.10 Gates and a macro's generated classifier

Part 06 has the macro and its `classifier` struct (part 01 § 12.1). What bears on gates:

- **Ruled 2026-12-28** (`design-rulings.md`, R955; `../plan-26-generated-classifier.md`): a generated classifier's entry has `parent` the placing node's enclosing flow node, as for any sibling, and `id` the macro's id with its folder (`notes.red_flags`), the schema's `id` pattern being widened for a generated entry only. The example package gains a folder macro with a classifier.
- **Publish generates one `judgement` node for each macro with a question, in each node that
  places it.** A macro placed twice in one node still has one classifier
  (`gates.md`, ruling 15).
- **That one classifier is called once.** It is asked when the macro's own `if` holds, the
  placing node runs, and every `if` above at least one of the placements holds. It is not
  called when no placement can be offered. Its answer serves each placement that is offered
  (`open-decisions-proposals.md`, E45; `gates.md`, ruling 6; `design-rulings.md`, R17). Not
  checked: how the generated classifier's gate is written in `resolve.json`; nothing was tried
  on a package.
- **Its gate is the macro's `if` and the placing node's gate** (`gates.md`, ruling 15). So the
  question is not asked on a job where the macro does not apply, or where the placing node does
  not run.
- **Where the macro is placed in a part, or sits in a folder with an `if`, the question is asked
  only when every `if` above the macro holds,** as P4 rules for a macro inside a macro
  (`design-rulings.md`, R17). A macro placed only inside a part whose `if` is false has no
  question asked.
- **A snippet's `if` is one of the `if`s above.** Where the macro is placed through a snippet
  that has an `if` (part 06 § 6.4), that `if` must hold too, or the placement cannot be offered
  and the question is not asked for it. R17 names a part and a macro folder; E45's "every `if`
  above at least one of the placements" covers the snippet (`open-decisions-proposals.md`, E45;
  part 06 § 13.1).
- **Inside a loop it runs once for each item** (`gates.md`, ruling 15). Each question is its own
  call: the switch that combines classifiers is not built in Milestone 40
  (`package-questions.md`, P3).
- **A macro placed inside another macro's instruction has its question asked only when the outer
  macro applies.** Its call waits for the outer answer (`package-questions.md`, P4).
- **It is a node like any other:** it appears in `resolve.json`, the record, the diagram and
  History (what History draws for it beyond a node's row waits for Milestone 41,
  `design-rulings.md`, R25), it fails and retries as any agent node does, and it carries
  `generatedFrom: { "macro": "<name>" }`, which is `null` on every other node
  (`gates.md`, ruling 15; `names.md`, ruling 14; `package-questions.md`, "Following from these").
- **What it reads is a use.** Its body is the author's, in the macro's `classifier` struct
  (`package-questions.md`, P7), so a node that body reads is needed whenever the classifier is.
- **A question may place `item`,** and publish then refuses any placement of that macro outside
  a loop over a snippet folder (`macros-round.md`, M15).
- **A question may place `{{ item.title }}`,** wherever it may place `item`: inside a loop over
  a snippet folder. There it is the file's own `title`, or the loop's `title` and the position:
  package text, never patient data, and kept for life with the rendered question. M15's refusal
  covers it as it covers any `item` read (`open-decisions-proposals.md`, E42; `names.md`, H30;
  `design-rulings.md`, R33). Not checked: the wider reading, by which `item.title` in a loop
  over data is package text too; the proposal keeps to the folder loop.
- **A guard on a question stays the author's, and sits in the macro's own `if`,** which gates
  its classifier. Where a question places a value that can be `null`, publish refuses unless
  the macro's `if` guards it (`design-rulings.md`, R18). The engine adds no guard, since a
  derived one would be a second source of skips beside the one gate model
  (`producers.md`, round 8).
- **Not ruled:** the generated classifier's id and row key, left to slice 4's plan
  (`gates.md`, ruling 15).
  **Ruled 2026-12-24:** its rooted key is the placing node's key, a dot, and the macro's id, as
  in `node.draft_plan.follow_up_advice`; its row key and stub key follow as for any node
  (`design-rulings.md`, R187).

### 7.11 What gates cannot prevent

Some things are known only during a job: a step fails, a loop stops early, or a check blocks a
finished deliverable. In these cases a node may run although nothing used its result. The design
is to say this plainly; the wording of that statement is left to slice 4's plan
(#1547, "To settle in the design", point 4; `gates.md`, "Left to slice 4's plan").

### 7.12 Examples

**A node only a gated deliverable reads.** `triage` is a classifier with the format `judgement`
(a classifier's header is in part 01 § 7.2). `cover_note` drafts a note that only the urgent
letter uses. `note_writer` is a made-up name for this part's examples, and it is not in the
catalogue of R56. `nodes/cover_note.md`, its header:

```json
{
  "kind": "agent",
  "producer": "generated",
  "using": "note_writer",
  "title": "Writing the cover note",
  "description": null,
  "format": { "$ref": "markdown", "x-layout": "block" },
  "if": null,
  "alwaysRun": null,
  "expect": { "reproducible": false, "reads": {} },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "prompt": {
    "format": "plaintext",
    "parts": null,
    "markers": { "ordered": false, "sentence": true }
  },
  "onInvalid": { "action": "retry", "sentence": true },
  "onEmpty": { "action": "fail", "sentence": true },
  "onFailure": { "action": "retry", "sentence": true }
}
```

`deliverables/urgent_letter.md`, its header; its body places `{{ node.cover_note.content }}`:

```json
{
  "title": "Urgent letter",
  "kind": "rendered",
  "description": null,
  "format": { "$ref": "markdown", "x-layout": "block" },
  "if": { "===": [ { "var": "node.triage.value.answer" }, true ] },
  "check": null,
  "onEmpty": { "action": "hold", "sentence": true },
  "expect": { "reads": {} }
}
```

- **`cover_note` has no `if` of its own,** and its one reader is the deliverable. Publish derives
  its gate from what that reader needs: printed, `node.triage.value.answer = true`.
- **`triage` is read by the deliverable's `if`.** That read is a use, and the deliverable's own
  `if` cannot gate it. Nothing above the deliverable is conditional, so `triage` has no derived
  gate and runs on every job.
- **On a job where `triage` answers `false` or `null`,** `cover_note` does not run and no prompt
  is sent for it. Its row says `skipReason: not_needed`, with `notNeededBy` naming the
  deliverable. At 31 it would have run.
- **The author sees** the gate in `resolve.json` and the publish report, and wrote nothing for it.

**A reader inside a loop.** `background` is a top-level agent node with `"if": null`. Its only
reader is `draft`, a body node of a loop `sections` over `input.sections.value`, and `draft`'s
own `if` is:

```json
{ "===": [ { "var": "item.value.kind" }, "urgent" ] }
```

- **Publish derives `background`'s gate with `some` over the loop's list:** printed,
  `some(input.sections.value, item.value.kind = "urgent")`.
- **On a job with no urgent section, or with an empty or `null` list,** `background` is skipped
  as `not_needed`.
- **If `draft`'s `if` read a sibling body node instead,** for example a classifier `needs_detail`
  that runs for each item, publish would refuse: `background`'s gate would wait for the loop
  while the loop's items wait for `background`. The author then either restructures, or writes on
  `background`:

```json
{ "alwaysRun": { "reason": "Each section's own classifier decides whether it reads this." } }
```

  `background` then runs whenever its own `if` holds. The reason is shown in `resolve.json`, the
  publish report and, from Milestone 41, History (`design-rulings.md`, R25). `reason` is one
  string (`open-decisions-proposals.md`, E39; part 01 § 6.3).

## 8. The unwrapping of a one-child `if` flow node

The 31-to-32 migration unwraps an `if` flow node that only gates one child (`gates.md`, ruling 4;
the owner, over the agent's recommendation to leave them). Part 09 has the migration as a whole.

- **Only a wrapper with exactly one child and no `else` is unwrapped.** One with an `else` or
  several children stays (`gates.md`, "The unwrap").
- **The child moves up one level and keeps its id.** Its `if` becomes the wrapper's decision,
  joined by `and` with any `if` the child already had.
- **Every read of the wrapper, or of the child's old path, is rewritten** to the child's new
  path.
- **Where the child's id clashes with a sibling, the agent doing the migration chooses a new
  id.** That is a hand edit, recorded in its notice (`migration-round.md`, A1 and A10).
  **Ruled 2026-12-26** (`design-rulings.md`, R637): the unwrap is not made where the
  child's id clashes. The wrapper stays, with a hand-edit notice, and no new id is chosen.
- **The wrapper's `title` and `description` are dropped,** and a notice names each unwrap.
- **The author can change it afterwards** (`gates.md`, ruling 4).
- **It is one of the rewriter's first steps,** with the other steps that change which nodes
  exist. The formatter's derived members come next, and the comparison of each `if` with its
  derived gate comes last (`migration-round.md`, A18).

The comparison (`gates.md`, ruling 7): the 30-to-31 migration wrote its gates as ordinary `if`s,
with no mark in the source. The 31-to-32 migration removes a node's `if` only when it equals, in
canonical form, the gate publish derives for that node at 32, and writes a notice for each one it
removes or leaves. Every other `if` stays as the author's own. A18's order means the comparison
also sees an `if` that an unwrap has just written.

Other migration steps of this topic, in brief: `if` and `alwaysRun` are written as `null` on every
flow node (`migration-round.md`, A11), but a check loop gets no `alwaysRun`
(`design-rulings.md`, R63); `parallel` is written as 1 for `false`, and for `true` as
the old `maxParallel`, or 15 where that was `null` (`names.md`, G13); the field a loop's
`itemLabel` named is copied into each folder item's new `title` and left in place, and each loop
over data whose `itemLabel` named a field is reported as now numbered (`names.md`, H22 and H31);
the node that writes each item's heading (§ 2.5) is written by rule: one `rendered` node after
the loop, which reads the loop's `.items`, with every reader of the loop's `.content` pointed at
it and the loop left alone (`design-rulings.md`, R99). Its heading is the field the loop's
`itemLabel` named, or the element's `title` where it named none or the item is a folder's, so no
document changes where the field is not empty, has no white space around it and is at most 120
characters (`design-rulings.md`, R1; § 2.5; 31 part 04 § 2.7). Not tried on a package; a node with no derivable gate,
and a gate over the size bound, are hand edits (`migration-round.md`, A12), and the agent making one may write
`alwaysRun` with its reason, recorded in the notice (`design-rulings.md`, R16). A node that
nothing reads is refused at 32 unless it carries `alwaysRun`, and the agent may write it there in
a hand edit too (`design-rulings.md`, R53).

### Example

At 31, a fictional wrapper `nodes/letter_gate/index.json` holds one child, `cover_letter`:

```json
{
  "kind": "if",
  "producer": "computed",
  "label": "Only for new patients",
  "description": null,
  "format": "markdown_block",
  "reproducible": false,
  "modelDerived": true,
  "runDependent": false,
  "profileCarrying": false,
  "if": { "===": [ { "var": "input.visit_kind.value" }, "new_patient" ] },
  "then": { "nodes": ["cover_letter"], "ret": "node.letter_gate.cover_letter" },
  "else": null
}
```

The child `nodes/letter_gate/cover_letter.md` already has an `if` of its own:

```json
{ "===": [ { "var": "input.include_letter.value" }, true ] }
```

After the unwrap the folder `letter_gate` is gone, the child is `nodes/cover_letter.md`, and its
`if` is:

```json
{ "and": [
    { "===": [ { "var": "input.visit_kind.value" }, "new_patient" ] },
    { "===": [ { "var": "input.include_letter.value" }, true ] }
] }
```

Every read of `node.letter_gate` becomes a read of `node.cover_letter`. The title "Only for new
patients" is dropped, and a notice names the unwrap.

## 9. What is measured and what is not

- **Not measured: the effect of gates on job times.** The cost of waiting for a loop's list is
  reasoned (§ 7.4). Slice 4 measures it (`gates.md`, ruling 12 and "Left to slice 4's plan").
- **Counted, approximately, and not recounted:** the gates round counted the top-level nodes
  whose readers are all gated, the nodes with an `if` of their own, the nodes read only by
  per-item-gated nodes inside a loop, and the one-child `if` flow nodes. The reads were found by
  text search, and the counts were made on the 30-to-31 migration's raw output, before hand edits
  (`gates.md`, "Read and counted"; `audit.md`, "What the 25 fixture packages are"). `audit.md`'s
  corrected table does not hold them, so they are not repeated here.
- **Not read: the live packages** (`gates.md`, "Read and counted").
- **Counted 2026-12-23: no fixture node is read by nothing,** of the 184 nodes in the 22
  fixtures that publish at 31; the three that do not publish were not counted
  (`design-rulings.md`, R53 and "The facts left uncounted").
- **Not tried on a model: any of round B,** which holds the classifier rulings P2, P4, P7 and P8
  that § 7.10 uses (`package-questions.md`, round B).
- **Not re-checked: round 8's conditions for combining classifiers against macros with different
  `if`s.** The combining switch is not built in Milestone 40, so this waits for it
  (`gates.md`, ruling 17; `package-questions.md`, P3).
- **Counted: no fixture defines a function or has a `call`,** so none passes a snippet folder
  into one. Every statement of E52 to E56 in § 6 is not tried on any package
  (`design-rulings.md`, R70; `open-decisions-proposals.md`, E52).
- **Counted: 2 of 25 fixtures have a loop inside a loop,** and neither has R69's case of a
  reader inside both that reads a node outside both (`open-decisions-proposals.md`, E58;
  `design-rulings.md`, R69).
- **Counted by the audit:** 5 nodes place more than one macro (`audit.md`, corrected table), so
  without the combining switch such a node makes one call more for each macro that has a
  question.
- **Sentences:** about 17 of 31's sentences name `ret`, `maxParallel` or `itemLabel`, found by
  word match and so approximate (`audit.md`, fact 5). Their new wording, and the refusal sentence
  for each old name, belong to slice 6 (`names.md`, ruling 19 and "Left to slice 6's plan").

## 10. Changes from 31

| Where | 31 | 32 | Ruling |
|---|---|---|---|
| Every flow node | no gate of its own; an author wraps it in an `if` flow node | its own `if` | `gates.md`, ruling 1 |
| Every node | runs whenever its own `if` holds | runs only when its own `if` holds and a reader needs it | `gates.md`, ruling 6; #1547 |
| Every node | none | `alwaysRun`: `null` or `{ "reason" }`, the reason one string, only where publish cannot derive a gate (a gate over the size bound included) or nothing reads the node | `gates.md`, ruling 10; `names.md`, ruling 12 and G17; `design-rulings.md`, R53; `open-decisions-proposals.md`, E39, E59 and E60 |
| A node that nothing reads | runs on every job | refused at publish, unless it carries `alwaysRun` with its reason | `design-rulings.md`, R53 |
| A `while` body node that is neither returned nor read | refused | the same: still refused, and `alwaysRun` is not accepted there | `design-rulings.md`, R117 |
| A gate over a loop on a snippet folder | none | expanded at publish into one condition for each item, joined by `or` | `design-rulings.md`, R115 |
| `resolve.json` | the author's `if` | also the derived gate and where each part came from | #1547, § 2 |
| The record, a skipped node | the printed condition | also `skipReason` (`own_if`, `not_needed`) and `notNeededBy` | `gates.md`, ruling 11; `names.md`, ruling 13 |
| A skipped flow node | `skipped` only inside an untaken branch | also when its own `if` does not hold; `.value`, `.items`, `.content`, `.stopped`, `.passes` and `.history` read `null` | `gates.md`, ruling 3; `open-decisions-proposals.md`, E50 |
| The union format of an `if` or `case` | written in the node's `format` as `anyOf` | a format file with `anyOf` at its root, which the node names | `open-decisions-proposals.md`, E57 |
| `if` flow kind | `if` is the decision | `condition` is the decision; `if` is the gate | `gates.md`, ruling 2; `names.md`, ruling 5 |
| `case` branch | `when` | `values` | `names.md`, ruling 7 |
| Bodies and branches | `ret` | `returns` | `names.md`, ruling 6 |
| `for`, `while`, function | `nodes`, `ret` flat | `body { nodes, returns }` | `names.md`, G5 and H3 |
| `for`, `while` | `until`, `max` flat | `stop { until, max }` | `names.md`, G12 |
| `for` | `parallel` (boolean) and `maxParallel` (2 to 15, or `null`) | `parallel`, one integer from 1 to 15 | `names.md`, G3 and G13 |
| `for` | `maxParallel: null` means no cap of its own | no such value; every loop states its number | `quick-rulings.md`, #1474 |
| `for` | `"parallel": true, "maxParallel": 1` refused | `"parallel": 1` is the way to say one at a time | `names.md`, G3 |
| `for` | `until` needs `"parallel": false` | `stop.until` needs `"parallel": 1` | `names.md`, G13 |
| `for` | `itemLabel` names a field of each element | removed; no member names the items | `names.md`, H16 |
| Item names | a field's value, or the loop's label and position | the file's own `title`, or the loop's `title` and position; the loop's id, a space and the position when its `title` is `""` | `names.md`, H16, H20 and H30; `design-rulings.md`, R48 |
| Item names from an input or a model | kept seven days, then the position name | never drawn from data; every name is kept for life | `names.md`, H30; `patient-data.md`, ruling 1 |
| A loop over another loop's `.items` | `"itemLabel": "label"` names each item | each item is named by the element's `title`, with no member | `design-rulings.md`, R22 |
| A loop's `.content` | `## <item name>` over each item's text | no heading; a node writes it, and the migration adds a `rendered` node after the loop that reads `.items` | `design-rulings.md`, R1 and R99 |
| Inside a loop | no read of the item's name | `item.title` | `names.md`, H23 |
| An element of `.items` | `label` | `title` | `names.md`, H23 |
| A snippet folder item | the header is the item's fields | `{ title, value }`; reads stay `item.value.<field>` | `names.md`, H21 |
| Pairing two lists | refused | the same: still refused | `design-rulings.md`, R116 |
| A loop's or function's `format` | a name or an inline schema | a name, or a named format narrowed | `formats.md`, #1426 |
| Function parameter | `label` | `title` | `names.md`, H8 |
| A `call` argument | `snippet.<folder>.<item>`, one item, and not the folder | the same; the whole folder is refused in Milestone 40 (`design-rulings.md`, R256). Was: also the whole folder, `snippet.<folder>`; not tried on any package | `open-decisions-proposals.md`, E52; `design-rulings.md`, R70 |
| A function's body | every node kind of 31 | the same; `detect` and `retrieve` are refused there in Milestone 40 (`design-rulings.md`, R256). Was: also `detect` and `retrieve`; not tried on any package | `open-decisions-proposals.md`, E56; `design-rulings.md`, R70 |
| A reader inside nested loops | none; 31 derives no gates | a `some` inside a `some`, or the coarser gate over the outer list; nothing is refused | `design-rulings.md`, R69 |
| A macro's classifier | a hand-wired node the macro's `if` reads | may be generated by publish, gated by the macro's `if`, the placing node's gate and every `if` above the macro | `gates.md`, ruling 15; `package-questions.md`, P2; `design-rulings.md`, R17 |
| A one-child `if` wrapper with no `else` | the way to gate one node | unwrapped by the migration | `gates.md`, ruling 4 |
| A gate the 30-to-31 migration wrote | an ordinary `if` in the source | removed where it equals the derived gate | `gates.md`, ruling 7 |

## 11. Not ruled, and left to the plans

### 11.1 Gaps

1. **Answered:** `.stopped`, `.passes` and `.history` read `null` on a flow node skipped by its
   own `if` (`open-decisions-proposals.md`, E50; §§ 2.5 and 4).
2. **Ruled:** an unnamed item of a loop whose `title` is `""` is named by the loop's id, a space
   and the position, as in `sections 2` (`design-rulings.md`, R48; § 3).
3. **Ruled:** a `for` row writes `parallel` as the one integer and keeps `count`, `stopped` and
   `reason`; `itemNameHash` is removed, and `positionName` and the cap of 120 characters stay
   (`design-rulings.md`, R174; part 08 §§ 5.7 and 15.1, item 1).
4. **Answered:** `{{ item.title }}` may be placed in a classifier's question, inside a loop over
   a snippet folder (`open-decisions-proposals.md`, E42; § 7.10).
5. **Ruled:** a whole snippet folder is passed as `snippet.<folder>`, the parameter declares a
   named list format, and `item.content` and `item.id` may be read in the loop; not tried on
   any package (`open-decisions-proposals.md`, E52; `design-rulings.md`, R70; § 6).
6. **Ruled:** a loop over a parameter is a loop over a snippet folder when every call passes
   that parameter one; not tried on any package (`open-decisions-proposals.md`, E53;
   `design-rulings.md`, R70; § 6).
7. **Ruled:** a generated classifier's body inside a function reads what a prompt there may
   read; not tried on any package (`open-decisions-proposals.md`, E54; `design-rulings.md`,
   R70; § 6).
8. **Ruled:** a `call` reads everything its `with` names, and gates inside a function are
   derived as at the top level; not tried on any package (`open-decisions-proposals.md`, E55;
   `design-rulings.md`, R70; § 6).
9. **Answered:** the union format of an `if` or `case` is a format file with `anyOf` at its
   root (`open-decisions-proposals.md`, E57; § 5.3).
10. **Ruled:** a reader inside nested loops gets a `some` inside a `some`, or the coarser gate
    where the inner list is made by a node inside the outer loop; nothing is refused
    (`design-rulings.md`, R69; § 7.4).
11. **Answered:** `alwaysRun` is allowed on a node whose gate is over the size bound
    (`open-decisions-proposals.md`, E59; § 7.7).
12. **Answered:** the list is closed: a per-item condition that reads anything but `item.value`
    and values outside the loop, and a gate over the size bound. Item 10 (nested loops) and
    item 8 (a node inside a function) are ruled, and neither is a case
    (`open-decisions-proposals.md`, E60; `design-rulings.md`, R15, R69 and R70; § 7.6).
13. **Ruled:** a node that nothing reads is refused at publish, unless it carries `alwaysRun`
    with its reason (`design-rulings.md`, R53; § 7.6).
14. **Ruled:** a check is always a root, as a deliverable is, and carries no `alwaysRun` and no
    `onEmpty` (`design-rulings.md`, R47; §§ 7.3 and 7.6). A check loop is a root too and
    carries no `alwaysRun`, an exception to G17 (`design-rulings.md`, R63; §§ 1 and 7.6).
15. **`resolve.json`'s members** for the gate and for where each part came from (§ 7.8).
16. **Ruled:** the shape of `notNeededBy`, `null` on a row that ran, and the third value
    `nothing_to_run` (`design-rulings.md`, R175; § 7.9).
17. **Answered:** `alwaysRun.reason` is one string (`open-decisions-proposals.md`, E39; § 7.6;
    part 01 § 6.3).
18. **Ruled:** `detect` and `retrieve` nodes are allowed inside a function; not tried on any
    package (`open-decisions-proposals.md`, E56; `design-rulings.md`, R70; § 6).
19. **The publish note on calls in flight.** 31 counts a `maxParallel: null` loop by its list's
    length or as unbounded (31 part 04 § 8). **Ruled:** at 32 publish multiplies the
    `parallel` numbers down each nesting path, as 31 did with caps, and 31's sentence for a
    loop with no cap leaves 32 (`design-rulings.md`, R149).
20. **Ruled:** a gate over a loop on a snippet folder is expanded at publish into one condition
    for each item, joined by `or`, and counted against the size bound; the exact form is
    slice 4's plan (`design-rulings.md`, R115; § 7.4).
21. **Ruled:** inside a `while` body 31's refusal of a node that is neither returned nor read
    stays, and `alwaysRun` is not accepted there (`design-rulings.md`, R117; §§ 4 and 7.6).
22. **Ruled:** pairing two lists stays refused, as at 31; `pair` and `join` left 32
    (`design-rulings.md`, R116; § 2.5; part 03 § 9).

### 11.2 Places where two texts disagree and no later ruling settles it

1. **A `while` that reaches its bound.**
   31 part 04 § 3.2: "reaching the bound is a named state: *"stopped at its bound of 3; the check
   never stopped holding"*; the run continues with the last pass's output".
   `names.md`, lines 52 and 53: "Not checked: how many sentences name a renamed member; what a
   `while` does when it reaches its `max`."
   The notes leave it to slice 6's plan (`names.md`, line 510). This part quotes 31 in § 4 and
   does not state it as 32's rule.
   **Settled by R194:** it does what it does at 31 (`design-rulings.md`, R194; § 4).

Three earlier entries are ruled: what a per-item condition may read for a `some` gate
(`design-rulings.md`, R15; § 7.4), `alwaysRun` in the migration (R16; § 7.6), and a loop's
`.content` (R1, and R99 for the migration's node; § 2.5).

No disagreement was found between the notes and part 01 on this topic.

### 11.3 Rulings that rest on something not measured or not checked

- **The cost of waiting for a gate** (`gates.md`, ruling 12): reasoned, to be measured in slice 4.
- **The gates round's counts:** by text search, on the raw migration output, live packages not
  read (§ 9).
  **Counted again 2026-12-24 with hand edits applied:** 26 nodes with every reader gated (was
  27), 6 `if` flow nodes (was 5), 38 macros (was 42), 9 body `if`s outside renderers (was 13),
  and one node read only by a per-item-gated node inside a loop (was 0): `follow_up` in
  `example-problem-list` (`../register-sort.md`, "The 16 checks").
- **The generated classifier** (P2, P4, P7, P8): not tried on a model
  (`package-questions.md`, round B).
- **P46 and the five proposals on functions** (`open-decisions-proposals.md`, E52 to E56;
  `design-rulings.md`, R70): not tried on any package. No fixture defines a function or has a
  `call`.
- **The gate for nested loops** (`design-rulings.md`, R69): neither fixture that nests loops
  has the case today. `producers.md` round 6 was read only through this part
  (`open-decisions-proposals.md`, E58, "Not checked").
- **A node that nothing reads** (`design-rulings.md`, R53): counted on 2026-12-23, none in the
  22 fixtures that publish at 31.
- **`alwaysRun` on a gate over the size bound** (`open-decisions-proposals.md`, E59): rests on
  one reading of A12's words (§ 7.7).
- **The closed list of cases with no derivable gate** (`open-decisions-proposals.md`, E60):
  #1547's body was not read for it.
- **A loop's `.content` with no heading** (`design-rulings.md`, R1): not checked whether documents
  outside the fixtures rely on the automatic heading. The migration's node after the loop
  (`design-rulings.md`, R99) was not tried on a package.
- **The details cited from #1547's body** (§§ 7.1, 7.3, 7.8 and 7.11) are in the issue, which
  `gates.md` ruling 10 and `SESSION-LOG.md` point to as decided on 2026-11-30. The notes files do
  not repeat them.

### 11.4 Left to a slice's plan by the notes

**Ruled since this list was written (2026-12-24, `design-rulings.md`):** the generated
classifier's id and row key (R187); the loop's row and the skip members (R174 and R175); and
what a `while` does at its `max` (R194). The entries below keep their first wording.

- **Slice 4** (`gates.md`, "Left to slice 4's plan"): the measurement of waiting; the exact
  form of a gate expanded over a snippet folder (`design-rulings.md`, R115); the statement
  that gates cannot prevent every unused call; the other parts that change (scheduling, the
  diagram, `requires`, the sentences, the in-package tests, the conformance cases); the generated
  classifier's id and row key; round 8's conditions against macros with different `if`s; and the
  tests #1547 lists, the `case` branch test among them.
- **Slice 5** (`names.md`, H1): the record's shape, with the loop's row and the skip members.
- **Slice 6** (`names.md`, "Left to slice 6's plan"): what a `while` does when it reaches its
  `max`; the refusal sentence for each old name; the sentences that name a renamed member.
  **Ruled 2026-12-24:** a `while` at `stop.max` does what it does at 31 (`design-rulings.md`,
  R194; § 4).
- **Milestone 41:** the Editor's preview of each gate (#1558).
- **Later milestones, by GitHub's current split** (`triage.md`): a classifier for each placement
  of one macro (#1614); body `if`s moved into headers (#1428); the combining switch's
  measurements (#1598 to #1600).
