# 06. Templates and macros

This part says how the text a package writes reaches a model or a document at specVersion 32: the
template dialect, an agent node's `prompt` struct, parts, snippets, macros with their markers and
their generated classifiers, renderers, and the line endings of all of them. It leans on
`01-files-and-members.md` for every member's name and shape (its §§ 7.2, 12, 13, 14.2 and 18), on
part 04 for classifiers and the `on…` structs, on part 05 for loops and gates, on part 08 for the
record, and on part 05 of the 31 design (`package-format-v31/05-templates-and-macros.md`) for
every rule 32 keeps. Nothing here is built.

The examples use one made-up package throughout, the one part 01 uses: the inputs `consult_draft`,
`visit_kind` and `include_follow_up`, the node `draft_plan`, the snippet `house_style`, the folder
`standards` and the macro `follow_up_advice`. The agent name `judgement_strict` in the examples
is made up, and it is not in the catalogue of R56 (part 01 § 17.1).

## 1. The template sites

A template is text with `{{ … }}` tags that the engine renders. The rule of 31 stands: a header
decides and is recorded, and a body only presents (31 part 05 § 1).

| Site | Where it is written | Rendered | Its output | Ruling |
|---|---|---|---|---|
| prompt | the body of an `agent` node | before the model call, for each instance | the text sent to the model | 31 part 05 § 1.1 |
| part text | `prompt.parts.<id>.text` | at each place it is placed, when its `if` holds | text in the prompt | 31 part 05 § 1.1; `names.md`, G4 |
| question | `question` on a classifier node | after the node's body | text in the prompt | `producers.md`, round 8 |
| marker sentence | `prompt.markers.sentence`, when it is a string | at the end of the prompt, when a marker is offered | text in the prompt | `macros-round.md`, M10, M11 and M13 |
| `rendered` node | the body of a `rendered` node | for each instance, with no model | the node's text | 31 part 05 § 1.1 |
| renderer | the body of `renderers/<id>.md` | at each pipe use | text at the pipe | 31 part 05 § 1.1 |
| snippet body | the body of a snippet file | where it is placed, in that scope | text at the placement | 31 part 05 § 1.1 |
| macro instruction | `instruction` in a macro file | at each place it is placed, when the macro is offered | prompt text that holds the macro's marker | 31 part 05 § 1.1; `placements.md` |
| macro body | the body of a macro file | after the model replies, before the marker is replaced | the text that replaces the marker | 31 part 05 § 1.1 |
| classifier body | `classifier.body` in a macro file | in each node that places the macro | the generated classifier's prompt | `package-questions.md`, P7 |
| classifier question | `classifier.question` in a macro file | after the classifier's body | text in that prompt | `package-questions.md`, P2 and P7 |
| deliverable | the body of a deliverable file | once, after its reads complete | the composed text | 31 part 05 § 1.1 |

A `computed` node and a check have no template; their body is empty (31 part 05 § 1.1). A `detect`
node has no prompt (`producers.md`, round 3). A `detect` or a `retrieve` node has no body
(`design-rulings.md`, R4).

## 2. The dialect, as kept from 31

No ruling of the Milestone 40 rounds changes the template dialect's statements or its list
of built-ins. Its formatting follows the locale (R55), and its version is new at 32 (R148). What follows is 31's,
stated briefly; the full text is 31 part 05 § 2. Anything not listed as allowed is refused at
publish, with a sentence (31 part 05 § 2).

### 2.1 Statements

- **Allowed:** an output `{{ x }}`, with `x` an access path that may be piped; member access;
  the literals `"text"`, a number, `true`, `false` and `null`; `for` over a list, with
  `for.first`, `for.last`, `for.index`, `for.even` and `for.odd`; `if`, `else if`, `else` and
  `end`; a pipe to an allowed built-in or to a renderer; a comment `{{# … }}`; a raw block
  `{%{ … }%}` (31 part 05 § 2.1).
- **Refused:** assignment and `capture`; `func`, `include`, `import`, `with` and `wrap`;
  Scriban's `while`, `break` and `continue`; `case` and `when`; `tablerow`; arithmetic and
  joining strings with `+`; a `for` over anything but a list; the `for` options `limit:`,
  `offset:` and `reversed`; `for.rindex`, `for.length` and `for.changed`; index access such as
  `list[0]` (31 part 05 § 2.1).
- **Index access stays refused at 32.** Pairing two lists stays refused too, as at 31, and
  `list[n]` is refused anywhere (`design-rulings.md`, R116; part 03 § 9).
- **A body compares with `==` and `!=`,** only inside a body `if` (31 part 05 § 2.1).

### 2.2 Built-ins

The seven built-ins of 31 stay, each pure and versioned: `string.upcase`, `string.downcase`,
`string.capitalize`, `string.strip`, `array.join`, `array.size` and `date.to_string`
(31 part 05 § 2.2).

- **`date.to_string` needs an explicit pattern,** a string literal. A date output with no pattern
  renders as ISO, `%Y-%m-%d` (31 part 05 § 2.2).
- **A `null` output renders as nothing, and a built-in given `null` returns `null`.** The one
  exception: `array.join` over a list that holds a `null` element fails the node
  (31 part 05 § 2.2).
- **Every other built-in is refused,** `date.now`, `truncate` and `object.default` among them
  (31 part 05 § 2.2).

### 2.3 Limits and strict reads

- **The limits stay:** 1,000 iterations for each `for`; `if` and `for` nested at most 15 deep;
  1 MiB of rendered output; 100,000 steps for each render (31 part 05 § 2.3).
- **A render that fails, fails the node or the deliverable** as a definition error, with no
  retry. A prompt that fails to render is never sent. This is not `onInvalid`, which is about
  replies (31 part 05 § 2.3).
- **Reads are strict.** A read of a member that does not exist is refused at publish. A read that
  steps through an object that can be `null` is refused unless it stands under a guard on that
  object (31 part 05 §§ 2.3 and 2.5).
- **An empty list counts as false** where a truth value is read (31 part 05 § 2.3).

### 2.4 A body `if` tests recorded facts only

32 keeps 31's rule (`gates.md`, ruling 18). A body `if`, in every template, may test only:

| Fact | Written | Ruling |
|---|---|---|
| the position in a template `for` | `for.first`, `for.last`, `for.index`, `for.even`, `for.odd` | 31 part 05 § 2.5 |
| the state of an item or a node | `s.state == "completed"`, with `completed`, `skipped` or `not_run` | 31 part 05 § 2.5 |
| whether a check passed | `check.coverage.value.pass` | 31 part 05 § 2.5 |
| whether an object that can be `null` is there | `input.intake.value`, or the same with `!= null` | 31 part 05 § 2.5 |
| whether a `judgement`'s answer is settled, outside a renderer's body | `node.x.value.answer != null` only | `design-rulings.md`, R626, R846: 32's presence guard is widened for a `judgement` answer; 31's accepts only an object |

- **Testing anything else is refused:** a data value, an input, a node's text, a run fact. The
  author moves the test to a header: a part's `if`, a snippet's `if` or a macro's `if`
  (31 part 05 § 2.5).
- **A renderer's body is the one exception.** It may test its own `value` (31 part 05 § 5.1).
- **An `if` on a `state` handles every state or ends with an `else`** (31 part 05 § 2.5).
- **The guard rule stays as 31 has it:** which test guards a read through a nullable object, and
  which header `if` guards it too (31 part 05 § 2.5).
- **Moving these tests into headers is not in 32.** It is #1428, in Milestone 42
  (`gates.md`, ruling 18).

### 2.5 Placement forms and white space

A placement is an output tag that names a unit which may be absent: a snippet, a part or a macro's
instruction. At 32 each names the member it places, and the bare form is refused
(`macros-round.md`, M2 and M9; part 01 § 18.2):

| Unit | Written | In a folder |
|---|---|---|
| a snippet | `{{ snippet.<id>.content }}` | `{{ snippet.<folder>.<id>.content }}` |
| a part | `{{ part.<id>.text }}` | none |
| a macro's instruction | `{{ macro.<id>.instruction }}` | `{{ macro.<folder>.<id>.instruction }}` |

The rules on the tag itself are 31's (31 part 05 § 2.6):

- **`{{~ x }}` alone on its line is the block form.** When the unit is absent, an empty line
  remains.
- **`{{ x }}` inside a line is the inline form.** Nothing is removed.
- **Refused on a placement:** `~}}`; `-` on either side; `{{~ x }}` inside a line; text after
  `{{~ x }}` on its line.
- **A placement inside a template `if` or `for` is refused.** Its decision is recorded once, so
  the unit's own `if` makes it. 32 keeps the refusal, as at 31 (`design-rulings.md`, R19).
- **`-` is refused on every tag.** Statements and ordinary outputs may use `~` on either side.

The line-ending rules for Markdown bodies are in § 16.

### 2.6 Culture and locale

- **31 renders everything in the invariant culture** (31 part 05 § 2.4).
- **32 adds a locale for formatting.** It is the run fact `run.locale`, taken from the account,
  or from the package where the manifest fixes one. It covers month and day names and date and
  number formats. Comparisons, `matches` and hashing stay invariant (`input-kinds.md`, § The
  locale).
- **A package that uses locale-dependent formatting on an account with no locale is refused at
  the start of the job** (`input-kinds.md`, § The locale).
- **The supported locales are `en-CA` and `fr-CA` at first** (`input-kinds.md`, § The locale).
  The migration writes `en-CA`, because 31 wrote English month names
  (`migration-round.md`, A11).
- **A template may read `run.locale`,** as a rule may. It is a closed choice of the supported
  locales (`design-rulings.md`, R55; part 03 § 3.1).
- **Only a template's formatting built-ins follow the locale.** A rule's operations do not: in
  a rule `cat` still writes a number in the invariant form (`design-rulings.md`, R55; part 03
  § 8).
- **Left to the plan:** the list of built-ins that follow the locale (`design-rulings.md`,
  R55). With that list go the patterns that count as locale-dependent formatting, and whether
  the case mapping of `string.upcase`, `string.downcase` and `string.capitalize` stays
  invariant.
- **The manifest member that fixes the locale is `locale`:** one of the supported locales as a
  string, or `null`. `null` means the package fixes none, and the account's locale applies
  (`open-decisions-proposals.md`, E2; part 01 § 4).

### 2.7 Run spots

The run-spot rule stays: an output that reads `run.*`, or a run-dependent value, reads nothing
else; the engine keeps a run-neutral hash beside the sent-text hash; a macro body's `run.*` is
filled in directly (31 part 05 § 4). No ruling changes it. The record side is part 08's.

## 3. What each site may read

The table is 31's (31 part 05 § 3.1) with the changes of the placements and macros rounds.

| Site | May read or place | Never | Ruling |
|---|---|---|---|
| prompt | `node.*`, `input.*`, `check.*`, `item`, `pass`, `param` (in a function), `snippet.*`, `part.*` of its own node, `macro.*`, the `renderer.` pipe, `run.*` | `profile.*`, `deliverable.*` | 31 part 05 § 3.1 |
| part text | what its node's prompt reads; it may place a snippet, a macro and another part of the same node | `profile.*`; a body `if`; itself, directly or through a chain | 31 part 05 §§ 3.1 and 7.1; `placements.md`, "What may nest" |
| macro instruction | what the placing prompt reads; it may place a snippet and another macro; its own marker | a part; `profile.*`; another macro's marker | 31 part 05 §§ 3.1 and 8.4; `placements.md`, "What may nest" |
| macro body | `node.*`, `input.*`, `check.*`, `item`, `pass`, `param`, `snippet.*`, the `renderer.` pipe, `run.*` and `profile.*` | `macro.*`, `part.*`, `deliverable.*`, any marker | 31 part 05 § 3.1; `placements.md`, "What may nest" |
| snippet body | what the template that places it reads and places | what that template may not | 31 part 05 § 3.2; `placements.md`, "What may nest" |
| question (a node's, or a macro's `classifier.question`) | simple placements of package text and kept leaves (§ 13.3) | a body `if`, a `for`, a renderer pipe; a free input; an open node output; `profile.*`, in a macro's question and in the question of a classifier node written by hand | `producers.md`, round 8; `gates.md`, ruling 13; `design-rulings.md`, R49 and R64 |
| marker sentence | plain text, and snippets that are plain text only (§ 11.3) | everything else, `profile.*` included | `macros-round.md`, M19 and M20; `design-rulings.md`, R49 |
| classifier body | what a node's body reads, the parts of its own `classifier.prompt.parts` included (`design-rulings.md`, R103); checked at each place the macro is placed. Inside a function, what a prompt there may read (§ 13.2; not tried on any package) | `profile.*`; inside a function `input.*`, a node outside and `run.*`; see § 13.2 | `package-questions.md`, P7; `design-rulings.md`, R49 and R70; `open-decisions-proposals.md`, E54 |
| `rendered` node | `node.*`, `input.*`, `check.*`, `item`, `pass`, `param`, `snippet.*`, the `renderer.` pipe, `run.*` | `profile.*`, `part.*`, `macro.*`, `deliverable.*` | 31 part 05 § 3.1; `macros-round.md`, M3 |
| renderer | its piped `value` only | everything else, the `renderer.` pipe included | 31 part 05 § 3.1 |
| deliverable | `node.*`, `input.*`, `snippet.*`, `check.*` (not its own), `profile.*`, `run.*`, the `renderer.` pipe | `item` and `pass` outside its own `for`, `part.*`, `macro.*`, `deliverable.*` | 31 part 05 § 3.1; `macros-round.md`, M3 |

Rules that hold across the table:

- **A snippet's or a macro's body is rendered in the scope where it is placed:** for each item
  inside a loop, for each pass inside a `while`, and in the function's sealed scope inside a
  function. Its reads count as the placing node's reads (31 part 05 § 3.2).
- **A snippet's body must check in every place that places it.** Where a read is not available,
  that placement is refused with a sentence that names the snippet and the place
  (31 part 05 § 3.2).
- **`profile.*` is never sent to a model.** A macro body may read it, and the node's value then
  carries profile text: a prompt, a part or a condition that reads that value is refused, and a
  deliverable may read it (31 part 05 §§ 3.1 and 8.6).
- **`profile.*` is refused in a classifier's `body`, a macro's `question` and a marker
  `sentence`.** All three are sent to a model, and 31's rule that the clinician's details are
  never sent to a model holds for them (`design-rulings.md`, R49).
- **`profile.*` is refused in the `question` of a classifier node written by hand,** as in a
  macro's `question` (`design-rulings.md`, R64).
- **The `.title` reads follow part 01 § 18.1:** `item.title` inside a loop, and `.title` after
  `.value` for a labelled choice (`names.md`, H23 and H32).
- **`.value` of a file in a prompt sends the file as a message part, and `.content` sends its
  text** (`input-kinds.md`, § The file model).

## 4. An agent node's `prompt` struct

The members that govern a prompt sit in one struct, `prompt: { format, parts, markers }`
(`names.md`, G4; `macros-round.md`, M10). Their shapes are in part 01 § 7.2. The body of the
node file is the prompt's template.

### 4.1 `prompt.format`

- **Every agent node says whether its prompt is plain text or Markdown.** The member is required
  and has no default (`formats.md`, #1546).
- **Its values are `plaintext` and `{ "$ref": "markdown", "x-layout": "block" }`.** A Markdown
  prompt is always block Markdown; `inline` is refused (`formats.md`, #1546).
- **A prompt accepts snippets and parts of any text format, with nothing escaped or converted.**
  The model reads the source text either way. A part follows its prompt's format
  (`formats.md`, #1546).
- **What the member drives:** the line-ending warning and the hard-break rule on Markdown
  prompts (§ 16.3), and the Editor's choice of editor in Milestone 41 (`formats.md`, #1546).
- **The engine never renders a prompt's Markdown.** It sends the template's text
  (31 part 05 § 2.6).
- **The migration writes `plaintext` on every node** (`formats.md`, #1546).

### 4.2 `prompt.parts` and `prompt.markers`

`prompt.parts` holds the node's parts (§ 5). `prompt.markers` says how macro markers are handled
(§ 11). Both are always written. `markers` is required on every agent node, also on one that
places no macro (`macros-round.md`, M10).

## 5. Parts

A part is short conditional prompt text that belongs to one agent node. Longer or shared
conditional text is a snippet with an `if` (31 part 05 § 7).

### 5.1 The member

- **A part has an `if` and a `text`** (part 01 § 7.2). `if` is a JSON Logic condition, or `null`
  for always. `text` is an array of lines; a blank line is `""` (31 part 05 § 7.1).
- **The text may use the dialect to present,** and may place a snippet, a macro and another part
  of the same node. It has no body `if` (31 part 05 § 7.1; `placements.md`, "What may nest").
- **Parts are allowed on `agent` nodes only** (31 part 05 § 7.1).
- **Not ruled:** what joins a part's lines at 32. 31 joins them with `\n`, and the line-ending
  ruling says this "needs a rule in the switch's plan" (`quick-rulings.md`, #1465).
  **Ruled 2026-12-24:** every array of lines is joined with `\r\n`: a part's `text`, a macro's
  `instruction`, `question` and `classifier.body`, a template body, and a `description`. A
  loop's `.content` joins its items with `\r\n\r\n`. One line of such an array holds no line
  break, and publish refuses one (`design-rulings.md`, R199).

### 5.2 Placing a part

- **A part is placed as `{{ part.<id>.text }}` or, alone on a line, `{{~ part.<id>.text }}`.** A
  bare `{{ part.<id> }}` is refused (`macros-round.md`, M9).
- **A placement that names no declared part is refused,** and so is a declared part that is never
  placed (31 part 05 § 7.2; `placements.md`, "Placed more than once").
- **A part may be placed any number of times** (`placements.md`, "Placed more than once"). 31
  placed it exactly once.
- **Its `if` is decided once for the node instance** and shared by all its placements
  (`placements.md`, "Placed more than once").
- **Each placement is rendered on its own** and has its own entry in the record
  (`placements.md`, "Placed more than once"). How those entries look is left to the plan
  (`placements.md`, "Left to the plan").
- **A part nested in another part is offered only when every `if` above it holds,** and the
  decisions list the whole chain (`placements.md`, "What may nest").

What the author sees: a refusal at publish for a bare placement, an undeclared part, a part
never placed, or a part that reaches itself. What the record holds: one decision for the part's
`if`, and one entry for each placement.

### 5.3 Example

The `prompt` struct of `nodes/draft_plan.md`, with two parts, one placed inside the other:

```json
{
  "format": "plaintext",
  "parts": {
    "short_visit": {
      "if": { "===": [ { "var": "input.visit_kind.value" }, "follow_up" ] },
      "text": [
        "This is a follow-up visit. Keep the plan to five lines.",
        "{{~ part.plain_words.text }}"
      ]
    },
    "plain_words": {
      "if": null,
      "text": ["Use words a patient can read."]
    }
  },
  "markers": { "ordered": false, "sentence": true }
}
```

The node's body:

```text
Write the plan section for the note below.
{{~ part.short_visit.text }}

Before you finish, read this once more:
{{~ part.plain_words.text }}

The note:
{{ input.consult_draft.content }}
```

`plain_words` has two placements: one reached through `short_visit`, one written in the body. In
a follow-up visit both appear. In a new-patient visit `short_visit` is not placed, so the first
placement of `plain_words` is not offered and only the second appears. The `if` of each part is
decided once for the node instance.

## 6. Snippets

A snippet is input text: the model reads it, and may use, paraphrase or ignore it. Its body is a
template (31 part 05 § 6).

### 6.1 A single snippet

- **Its header is `title`, `description`, `if` and `format`** (part 01 § 13.1). Apart from
  `title` and the format names, a single snippet is as 31 has it (`names.md`, H7 and H8).
- **Its body is not empty and suits its `format`** (31 part 05 § 6.1).
- **Its `if` is evaluated at each placement,** under that place's read rules. A snippet placed in
  two prompts is decided twice, and its `if` must be readable at every place that places it
  (31 part 05 § 6.3). **"Each placement" means each text that places it.** A snippet placed
  twice in one body is decided once for the node instance, and its placements there share
  the decision, as for a macro and a part (`design-rulings.md`, R298).
- **When the `if` holds, the rendered body is put in. When it does not, nothing is,** and the
  decision is recorded with its reason (31 part 05 § 6.3).

### 6.2 A snippet folder and its items

- **A folder's `index.json` holds `title`, `description`, `items` and `format`**
  (part 01 § 13.2).
- **An item's header is `{ "title": …, "value": { … } }`** (`names.md`, H21). `value` is checked
  against the folder's `format`; `title` is the item's own name.
- **An item has no `if`.** A folder's size is its number of files. Leaving an item out under a
  condition is done in the loop's body (31 part 05 § 6.2).
- **An item's body may be empty.** Its `item.content` is then `""` (`quick-rulings.md`, #1484).
- **An item's `.content` is block Markdown,** whatever the folder's `format`
  (31 part 05 § 6.2).
- **A folder is read by a loop,** `"in": "snippet.<folder>"`. Inside it the item's fields are
  `item.value.<field>`, its body is `item.content`, rendered in the loop's scope, and its name is
  `item.title` (31 part 05 § 6.2; `names.md`, H21 and H23).
- **Outside a loop an item is `snippet.<folder>.<id>.content` and
  `snippet.<folder>.<id>.value`** (31 part 05 § 6.2). `snippet.<folder>.<id>.title` is refused
  at publish for now (`names.md`, H34).
- **A body passed out of its loop is its raw text, and must be plain:** a `call`'s `with` or a
  `computed` node's `expression` that reads a folder item carries the body unrendered, so the
  body may hold no tag and no raw block (31 part 05 § 6.2).

### 6.3 Placing a snippet

- **A snippet's text is `{{ snippet.<id>.content }}`,** or `{{~ snippet.<id>.content }}` alone on
  a line. A bare `snippet.<id>` is refused (31 part 05 § 6.3).
- **It may be placed in** a prompt, a `rendered` node, another snippet, a macro's body, a
  deliverable, a part's text and a macro's instruction (31 part 05 § 6.3), in a question (§ 13.3)
  and, when it is plain text only, in a node's marker sentence (§ 11.3).

### 6.4 What a snippet may place: the guard is gone

- **At 31 a snippet placed in a part's text or a macro's instruction may place no `part.*` and
  no `macro.*`** (31 part 05 § 6.3, "the guard").
- **At 32 a snippet may place whatever its host may place, and nothing its host may not**
  (`placements.md`, "What may nest"). So a snippet placed in a part's text may place a part of
  that node, a macro and a snippet; one placed in a macro's instruction may place a macro and a
  snippet; one placed in a macro's body, a `rendered` node or a deliverable may place snippets
  only.
- **What replaces the guard is the cycle check** (§ 10.2).

### 6.5 Example

`snippets/house_style.md`, now with an `if`. Its header:

```json
{
  "title": "House style",
  "description": ["Placed in the drafting prompts for a new patient."],
  "if": { "===": [ { "var": "input.visit_kind.value" }, "new_patient" ] },
  "format": "plaintext"
}
```

Its body:

```text
Write in short, plain sentences. Do not use abbreviations.
```

A folder item, `snippets/standards/history.md`. Its header:

```json
{
  "title": "History",
  "value": { "heading": "History of the present illness", "standard_year": 2026,
             "opening": null }
}
```

Its body:

```text
A short narrative in time order. Start with one sentence that says why the patient came.
```

The body of `nodes/sections/draft.md`, an agent node inside the loop over `snippet.standards`:

```text
Write the section called {{ item.value.heading }}.
{{~ snippet.house_style.content }}

The standard for this section:
{{ item.content }}

The note:
{{ input.consult_draft.content }}
```

For the item `history` in a new-patient visit the prompt holds the house style line. In a
follow-up visit the snippet's `if` is false: an empty line remains where the block placement
stood, and the record holds the decision and its reason. The decision is made once for each
placement, so once for each item of the loop.

## 7. Macros

### 7.1 What a macro is

A macro is output text: guaranteed exact, and placed by the model. The model decides only where
it goes. Whether it applies is decided before the prompt is sent, and recorded
(31 part 05 § 8).

| | Snippet | Macro |
|---|---|---|
| Side | input: the model reads it | output: it ends up in the result |
| The model | may use, paraphrase or ignore it | only writes its marker |
| The text | part of the prompt | put in word for word, never rewritten |

The model never sees a macro's body (`macros-round.md`, M6). The clinician sees the body's text
in the node's value, exactly as the package wrote it.

A macro file's members are in part 01 § 12.1: `title`, `description`, `if`, `format`,
`instruction` and `classifier`, then the body. A macro folder is a namespace with an `if` of its
own (part 01 § 12.2).

### 7.2 Whether: the `if`

- **The `if` may read anything a condition reads** (31 part 05 § 8.2).
- **It is decided once for each node instance,** in the scope where the macro is placed, and
  shared by all the macro's placements in that node (`placements.md`, "Facts found first" and
  "Placed more than once"). Inside a loop that is once for each item.
- **Inside a function the `if` may not name a `param`** (31 part 05 § 8.2).
- **When a folder and a macro both have an `if`, both must hold,** and the record shows which was
  false (31 part 05 § 8.1).
- **A per-run choice is a required boolean input with a default,** and the macro's `if` is a
  plain read of it, `{ "var": "input.<id>.value" }` with no comparison
  (`input-kinds.md`, § The input declaration). 31 used an optional boolean read
  as `=== true` or `!== false`. The rewriter replaces that comparison by the bare read; inside
  an `and` only that term changes. A snippet's `if` that reads the input in the same form is
  rewritten the same way (`open-decisions-proposals.md`, E82; part 02 § 2.4).
- **A macro with a `classifier` is offered only when its `if` holds and the classifier answers
  `true`** (§ 13).
- **A hand-written classifier node stays allowed:** the `if` reads `node.<id>.value.answer`.
  On a `judgement`'s `answer` a rule may write four forms only: `=== true`, `=== false`,
  `=== null` and `!== null`. Publish refuses `!== false` and a bare `!`, because at 32 the
  answer may be `null`, and also `!== true` and a bare read (`producers.md`, round 8;
  `design-rulings.md`, R65; part 03 § 7).
- **The two cases differ on purpose.** A macro choice's `if` is a bare read of a required
  boolean that is never `null`. A read of a `judgement`'s `answer` is never bare
  (`design-rulings.md`, R65).

### 7.3 The `instruction`

- **The author writes it. It is required and has no default** (`macros-round.md`, M5 and M8).
- **It says what the text is and where it goes** (`macros-round.md`, M6). 31 said "only where".
- **It never says that a condition was met.** Only macros that apply reach the prompt, so there
  is nothing to state (`macros-round.md`, M6). It also never says "if …, otherwise nothing"
  (31 part 05 § 8.3). **Ruled 2026-12-26 and 2026-12-27** (`design-rulings.md`, R664, R897):
  a migrated instruction that does say it is warned about in step 49's notice, for two
  cases. If the model writes nothing, the reply is refused, since an offered macro must
  have its marker in the reply. If the model writes the marker, the macro's text is placed
  although the instruction's own condition is false; measured 5 of 5 on the stand-in
  (`../model-trials.md`). Whether the macro is offered is decided by its `if` or its
  question, never by the instruction's words.
- **It holds its own macro's marker exactly once,** in the block form or the inline form, and no
  other macro's marker (31 part 05 § 8.4; § 8 below).
- **It does not say how a marker is written.** That is said once for the prompt, by the node
  (`macros-round.md`, M4 and M7; § 11).
- **It may place a snippet and another macro's instruction, and never a part,** since a macro
  belongs to no node (`placements.md`, "What may nest"). It reads no `profile.*`
  (31 part 05 § 3.1).
- **The member keeps its name.** `prompt` is what a node sends; an instruction is a piece a macro
  adds to it (`macros-round.md`, M8).

### 7.4 The body

- **The body is the macro's content:** not empty, a template, checked against `format`
  (31 part 05 § 8.1).
- **It may place a snippet, and never a macro or a part.** The model never sees a body, so it
  cannot write a marker that sits in one (`placements.md`, "What may nest").
- **It holds no marker** (31 part 05 § 8.7).
- **It is rendered by the engine in the placing scope, before the marker is replaced**
  (31 part 05 § 8.6).
- **It drops exactly one final line ending,** the one that ends the file, before it renders
  (31 part 05 § 8.6).

### 7.5 Where: placing the instruction

- **A macro's instruction is placed as `{{ macro.<id>.instruction }}`,** or
  `{{~ macro.<id>.instruction }}` alone on a line. A bare `{{ macro.<id> }}` is refused, as a
  bare `snippet.<id>` is (`macros-round.md`, M2).
- **Only offered macros reach the prompt.** An offered placement renders the instruction; one
  that is not offered renders nothing (31 part 05 § 8.3).
- **Only `agent` nodes place macros:** in the prompt, in a part's text, in another macro's
  instruction, or through a snippet placed in any of those (31 part 05 § 8.3; `placements.md`,
  "What may nest").
- **The placing node's format is a text format.** A marker has no place in an object reply
  (31 part 05 § 8.3).
- **The formats must suit each other:** Markdown content into a `plaintext` node is refused; a
  block Markdown macro is refused in an inline Markdown node; a `plaintext` macro in a Markdown
  node is escaped as plain text is in a deliverable, and its content hash is taken after
  escaping (31 part 05 § 8.3, with 32's format names).
- **Two nodes may place the same macro.** If both offer it, its text appears twice
  (31 part 05 § 8.3).
- **A `rendered` node and a deliverable read no `macro.*`** (`macros-round.md`, M3; § 14).

## 8. The marker and its numbers

### 8.1 In the source

- **The marker is `macro.<id>.content`,** or `macro.<folder>.<id>.content` for a macro in a
  folder. It is a marker only, never the text (`macros-round.md`, M3; 31 part 05 § 8.4).
- **It is written once, in the macro's own instruction,** in one of two forms
  (31 part 05 § 8.4):

| Form in the instruction | What the model must write |
|---|---|
| `{{~ macro.<id>.content }}` alone on a line of the instruction | the marker alone on its own line (a block) |
| `{{ macro.<id>.content }}` inside a line | the marker inside a sentence (inline) |

- **The source files hold no numbers.** An instruction keeps `macro.<id>.content` as written
  (`placements.md`, "Numbers"). A written number could not be right for a placement reached
  through a shared snippet, which several nodes place, or through a part placed twice.

### 8.2 What the model sees

- **The engine numbers each placement when it renders.** The marker the model sees and must
  write is `macro.<id>.<n>.content` between its braces (`placements.md`, "Numbers").
- **Every marker is numbered, a macro placed once included** (`placements.md`, "Numbers").
- **The instruction's marker renders as literal text,** so the model sees exactly what to write
  (31 part 05 § 8.4), now with the number in it.
- **A number cannot be an id,** so the numbered marker never clashes with a folder's name
  (`placements.md`, "Numbers").

### 8.3 How the numbers are given

- **Each placement has a fixed number in template order,** counted across everything the node's
  text could place, whether or not it is placed in a given run (`placements.md`, "Numbers"). The
  count goes through parts' text and placed snippets (`quick-rulings.md`, #1457 and #1476).
- **A placement that is not placed in a run keeps its number.** The prompt then has a gap in the
  numbers; the record's rows have none, because a placement that is not placed still has a row
  that says so (`placements.md`, "Numbers").
- **The numbers are shown where they are always true:** `resolve.json` lists every placement of
  every node with its number and its source chain, and the Editor shows each placement's number
  read-only in Milestone 41 (`placements.md`, "Numbers").
- **Not ruled:** whether the count runs over the placements of one macro (each macro starts at
  1) or over every macro placement of the node. The notes give the form
  `macro.<id>.2.content` and the row id `<row key>/macro:<macro id>:<n>` and do not say which.
  **Ruled 2026-12-24:** each macro's placements count from 1 (`design-rulings.md`, R192).
- **Not ruled:** the shape of `resolve.json`'s placement list (`placements.md`, "Left to the
  plan").

### 8.4 Example

`macros/follow_up_advice.md`, with no classifier. Its header:

```json
{
  "title": "Follow-up advice",
  "description": null,
  "if": { "var": "input.include_follow_up.value" },
  "format": "plaintext",
  "instruction": [
    "A fixed paragraph of follow-up advice goes at the end of the plan.",
    "Put its marker there:",
    "{{~ macro.follow_up_advice.content }}"
  ],
  "classifier": null
}
```

Its body:

```text
Please book a review visit in six weeks. Call the clinic sooner if anything changes.
```

The body of `nodes/draft_plan.md`, whose `prompt.markers` is
`{ "ordered": false, "sentence": true }`:

```text
Write the plan section for the note below.
{{~ macro.follow_up_advice.instruction }}

The note:
{{ input.consult_draft.content }}
```

In a run where `include_follow_up` is `true`, the text sent is:

```text
Write the plan section for the note below.
A fixed paragraph of follow-up advice goes at the end of the plan.
Put its marker there:
{{~ macro.follow_up_advice.1.content }}

The note:
Seen for review of blood pressure. Readings at home are steady (fictional).
[the engine's sentence on how to write a marker: its words are left to the plan]
```

The model replies:

```text
Continue the present tablets. Check the blood pressure at home twice a week.
{{~ macro.follow_up_advice.1.content }}
```

The engine checks the reply, renders the macro's body and replaces the marker. Where the node's
format is Markdown, this `plaintext` body is escaped first (§ 7.5); here that changes nothing.
The node's value is:

```text
Continue the present tablets. Check the blood pressure at home twice a week.
Please book a review visit in six weeks. Call the clinic sooner if anything changes.
```

In a run where `include_follow_up` is `false` the macro is not offered: the instruction renders
as nothing, an empty line remains, no marker sentence is sent, and a reply that holds the marker
is invalid.

## 9. Placed more than once, and a condition for one placement

- **A macro may be placed any number of times in one template,** counting the node's parts and
  placed snippets (`placements.md`, "Placed more than once"). 31 refused a second placement.
- **Its `if` is decided once for the node instance** and shared by all its placements
  (`placements.md`, "Placed more than once"). A macro placed twice still has one classifier
  (`gates.md`, ruling 15).
- **Each placement is rendered on its own:** each shows the model the instruction with that
  placement's number, each offered marker is replaced on its own, and each has a row in the
  record (`placements.md`, "Placed more than once" and "The record").
- **A condition for one placement is written by placing the macro inside a part.** There is no
  new syntax. The macro's `if` says whether the macro applies at all; the part's `if` says
  whether this placement applies. Both are recorded as named decisions. The cost is a part whose
  whole text is one placement (`placements.md`, "A condition for one placement").
- **A separate classifier for each placement of one macro is not in 32.** It is #1614, held in
  Milestone 43 on GitHub (`gates.md`, ruling 16; `triage.md`).

Example. `nodes/draft_letter.md` places `follow_up_advice` in its body and again inside a part.
Its `prompt` struct:

```json
{
  "format": "plaintext",
  "parts": {
    "patient_copy": {
      "if": { "===": [ { "var": "input.visit_kind.value" }, "new_patient" ] },
      "text": [
        "End the patient's copy with this as well.",
        "{{~ macro.follow_up_advice.instruction }}"
      ]
    }
  },
  "markers": { "ordered": true, "sentence": true }
}
```

Its body:

```text
Write a letter to the family doctor, then a copy for the patient.
{{~ macro.follow_up_advice.instruction }}
{{~ part.patient_copy.text }}

The note:
{{ input.consult_draft.content }}
```

The placement in the body is number 1 and the one inside `patient_copy` is number 2. The numbers
do not change from run to run. The node places one macro only, so both readings of § 8.3's open
point give these numbers.

| Run | `follow_up_advice` | `patient_copy` | Markers offered | Rows in the record |
|---|---|---|---|---|
| advice on, new patient | `if` true | `if` true | `….1.content` and `….2.content`, in that order | two rows, both offered |
| advice on, follow-up | `if` true | `if` false | `….1.content` | two rows; the second says it was not placed |
| advice off | `if` false | either | none; no marker sentence is sent | two rows, neither offered |

## 10. Nesting and cycles

### 10.1 What may nest

| Placed in | May place | Still refused | Ruling |
|---|---|---|---|
| a part's text | another part of the same node, a macro, a snippet | itself, directly or through a chain | `placements.md`, "What may nest" |
| a macro's instruction | another macro, a snippet | a part | `placements.md`, "What may nest" |
| a macro's body | a snippet | a macro or a part | `placements.md`, "What may nest" |
| a snippet | whatever its host may place | what its host may not | `placements.md`, "What may nest" |

- **A nested part or macro is offered only when every `if` above it holds.** Its row's
  `decisions` lists the whole chain (`placements.md`, "What may nest").
- **A macro placed inside another macro's instruction has its question asked only when the outer
  macro applies.** Its call waits for the outer answer (`package-questions.md`, P4).
- **A classifier generated for a macro placed in a part, or in a folder with an `if`, is asked
  only when every `if` above it holds,** as for a macro inside a macro. A macro placed only
  inside a part whose `if` is false has no question asked (`design-rulings.md`, R17).
- **A macro placed at two places in one node, where every `if` above one placement holds and an
  `if` above the other does not, has its one classifier called once.** The classifier is asked
  when the macro's own `if` holds, the placing node runs, and every `if` above at least one of
  the placements holds. It is not called when no placement can be offered. Its answer serves
  each placement that is offered (`open-decisions-proposals.md`, E45; `gates.md`, rulings 6
  and 15; § 13.1). Not checked: how the generated classifier's gate is written in
  `resolve.json`; nothing was tried on a package.

### 10.2 Cycles and depth

- **A cycle is refused at publish:** a part, a snippet or a macro that reaches itself through its
  placements. The sentence is the existing one that names the chain (`placements.md`, "What may
  nest"; 31 part 05 § 3.2).
- **Nesting is capped at 15,** the existing `FormatBounds.depth` (`placements.md`, "What may
  nest").

## 11. The node's `prompt.markers`

`"markers": { "ordered": …, "sentence": … }` is required on every agent node
(`macros-round.md`, M10; part 01 § 7.2). Where a macro goes is the macro author's, in its
`instruction`. How markers are written, and their order, is said once in the node's prompt
(`macros-round.md`, M5 and M7).

### 11.1 `ordered`

- **`false` accepts the offered markers in any order. `true` requires them in order**
  (31 part 05 § 8.5).
- **"In order" means the order in which the offered placements appear in the prompt,** a macro
  placed twice counting as two (`macros-round.md`, M14).
- **An ordered node tells the model.** The engine's sentence says the markers must come in the
  order shown. At 31 the model was only checked, never told (`macros-round.md`, M1).
- **A reply out of order is invalid** and goes to `onInvalid` (31 part 05 § 8.6).
- **The macros must be placed in the order of the places their instructions give.** Where the
  two disagree a model follows the places, and the node fails on every run (measured, 0 of
  16). Publish cannot know where an instruction puts its text and does not check it
  (`design-rulings.md`, R255; `model-trials.md`).

### 11.2 `sentence`

| Value | What the prompt gets | Ruling |
|---|---|---|
| `true` | the engine's words on how to write a marker and, when `ordered` is `true`, the engine's order sentence | `macros-round.md`, M10 |
| a string | the author's words, which replace both | `macros-round.md`, M10 |
| `false` | refused | `macros-round.md`, M10 |

- **The engine places the sentence at the end of the node's prompt,** whoever wrote it. The
  author does not place it (`macros-round.md`, M11).
- **It is left out in a run where no marker is offered** (`macros-round.md`, M13).
- **It is added once for each prompt,** not once for each macro (`macros-round.md`, M4).
- **It follows that a classifier never gets it** (`macros-round.md`, M13). A classifier's
  format is an object (`producers.md`, round 8), and a macro is placed only by a node with a
  text format (31 part 05 § 8.3), so no marker is ever offered there. The question placed after
  the body and the sentence never meet (part 04 § 7.4).
- **Not ruled:** the engine's two sentences, word for word; whether the order sentence is sent
  when exactly one placement is offered; and how `resolve.json` and the record show the sentence
  (`macros-round.md`, "Left to that plan").
  **Ruled 2026-12-25:** the first sentence is "Each marker above is text in double braces. Write each one exactly as it is shown, braces included, once, at the place its instruction gives. Do not write the text a marker stands for; it is filled in afterwards. Say nothing else in the reply about what a marker stands for." (its last sentence added 2026-12-27, R886, after a trial) The order sentence is "Write the markers in the order in which they are shown above." It follows the first whenever `ordered` is `true` and a
  marker is offered, one marker included (`design-rulings.md`, R254). `resolve.json` shows
  `prompt.markers` as the header writes it and nothing more; the engine's sentences are not
  copied into it (`design-rulings.md`, R259). An agent node's row in the record has
  `markerSentence`: `engine`, `author` or `not_sent` (`design-rulings.md`, R260; part 08 § 5).
  **Ruled 2026-12-27** (R927): on an agent row whose node was skipped, or failed before its
  prompt was composed, it is `not_sent`.

### 11.3 The author's own sentence

- **It may hold plain text and placements of snippets that are plain text only.** Nothing else
  may be placed in it (`macros-round.md`, M19). The reason: one shared wording can be written
  once and used by many nodes.
- **A snippet placed in it needs all three:** no `{{ … }}` in its body, an `if` of `null`, and
  the format `plaintext` (`macros-round.md`, M20).
- **The whole sentence is then known at publish.** The publish report prints it in full, exactly
  as every run sends it (`macros-round.md`, M20).
- **The publish report lists every node whose `sentence` is the author's own,** so a reviewer
  can read each one against what the engine checks (`macros-round.md`, M12).
- **It reads no `profile.*`.** The sentence is sent to a model (`design-rulings.md`, R49). The
  same refusal holds in a macro's `question` and in the `question` of a classifier node
  written by hand (`design-rulings.md`, R49 and R64; § 3).
- **A stated risk, not removed:** publish cannot check that an author's words match what the
  engine checks. With `ordered: true` the engine still checks the order, and the author's words
  must say so, since they replace the engine's order sentence too (`macros-round.md`, M10).
- **Not ruled:** which placement form a snippet takes inside the string, and how a sentence of
  more than one line is written. The member is one string, not an array of lines
  (part 01 § 7.2).
  **Ruled 2026-12-24:** a snippet is placed as in any template body, `{{ snippet.<id>.content
  }}`; the string holds no line break, and publish refuses one, so more lines come from a placed
  snippet (`design-rulings.md`, R193). **Ruled 2026-12-27** (R928): the placement may be
  written in either form a template body may write it, inline or `{{~ … }}`, and may name
  a folder's snippet, the snippet still being plain (M19, M20); and a snippet placed by
  the sentence of a `classifier` struct is listed in each generated classifier's
  `placements`, though a classifier never sends the sentence. **Ruled 2026-12-28** (R953, completing R928): a folder's item qualifies when its body holds no tag; the `if` and `plaintext` conditions of M20 are for a single snippet, since a folder's item has no `if` and its content is block Markdown (§ 6.2). **Corrected the same day** (the fourth read; `../plan-29-marker-sentences.md`): the block form `{{~ … }}` is allowed only as the whole string, since § 2.5 refuses it inside a line and a sentence is one line.

- **Ruled 2027-01-02** (R1036): a sentence that is blank once its snippets are filled, empty
  or white space only, is refused at publish, as the written empty string is; an item's body
  may be empty (§ 6.2), so R953 alone would let a blank sentence through. A question's snippets
  are no entries of the numbered list (R1049).

### 11.4 Example

`snippets/marker_rule.md`, a snippet that may be placed in a sentence. Its header:

```json
{
  "title": "How to write a marker",
  "description": ["Shared by every drafting node of this package."],
  "if": null,
  "format": "plaintext"
}
```

Its body:

```text
Copy each marker exactly as it is shown, braces included, once, and in the order shown.
```

The `prompt` struct of a node that uses it:

```json
{
  "format": "plaintext",
  "parts": null,
  "markers": {
    "ordered": true,
    "sentence": "{{ snippet.marker_rule.content }} Do not write the text a marker stands for."
  }
}
```

At publish the sentence is fully known. The report prints, for this node: "Copy each marker
exactly as it is shown, braces included, once, and in the order shown. Do not write the text a
marker stands for." A reviewer checks by reading that these words agree with `ordered: true`.
The inline placement form inside the string is one reading; the form is not ruled.

## 12. The reply: the check and the replacement

**The reply is never rendered.** Rendering it would run whatever the model wrote between braces.
The engine replaces exact marker strings literally (31 part 05 § 8.6).

### 12.1 Before the check

Every line ending in the reply becomes `\r\n` first: `\n`, `\r\n` and a lone `\r`, in a plain
reply and in every string of a structured one. Marker checks run after that conversion
(`quick-rulings.md`, #1465, point 4).

### 12.2 The check

31's check stands, applied to each numbered placement (`quick-rulings.md`, #1457;
`macros-round.md`, M14; 31 part 05 § 8.6):

- **The marker of every offered placement appears exactly once,** in the form its instruction
  asked for.
- **No marker of a placement that was not offered appears.**
- **A marker that names an unknown macro is an error.**
- **A near miss is not a marker:** `{{macro.x.1.content}}` with no spaces, or another case. The
  placement then counts as missing.
- **With `ordered: true` the markers appear in order** (§ 11.1).
- **The form must match:** a block marker written inside a sentence, an inline marker written
  alone on a line where the block form was asked for, and any text other than spaces after a
  block marker on its line are each invalid.

### 12.3 An invalid reply

- **It goes to the node's `onInvalid`** (31 part 05 § 8.6): `retry` asks once more, `fail` fails
  the node. The struct and its `sentence` are in part 01 § 7.1.
- **A retry message never quotes the reply.** It is fixed engine text that names each macro and
  what was wrong, since the reply may hold patient text (31 part 05 § 8.6;
  `design-rulings.md`, R20).
- **Not ruled:** the reply check's sentences for a missing or a repeated numbered marker
  (`placements.md`, "Left to the plan"), and what the check says about a reply that holds the
  marker without its number.

### 12.4 The replacement

| Marker in the reply | What the engine does | Ruling |
|---|---|---|
| the block form, alone on its line | removes the indentation before the marker, replaces the marker with the macro's rendered body, removes any spaces after it, and keeps the line's ending | 31 part 05 § 8.6 |
| the inline form, inside a line | replaces the marker exactly where it is | 31 part 05 § 8.6 |

Trailing spaces after a block marker are removed and never a failure (31 part 05 § 8.6).

### 12.5 What the record holds

- **One row for each placement of a macro,** with the id `<row key>/macro:<macro id>:<n>` on
  every macro row (`placements.md`, "The record"). 31 had one row for each macro.
- **A row says whether the placement was offered and whether it was placed,** links its
  decisions, and holds the content hash (31 part 05 § 8.8). The rest of the row is part 08's.
- **Existing records need not stay valid** (`placements.md`, "The record").

## 13. A macro's `classifier`

A macro may carry a question. Publish then generates a classifier that asks it, and the macro is
offered only when the answer is yes. The struct is `null` on a macro with no question; its
members are in part 01 § 12.1 (`package-questions.md`, P2).

### 13.1 What publish generates

- **One `judgement` node for each macro with a question, in each node that places it**
  (`gates.md`, ruling 15).
- **It appears in `resolve.json`, the record, the diagram and History like any node,** with the
  member `generatedFrom` holding `{ "macro": "<name>" }` (`gates.md`, ruling 15; `names.md`,
  ruling 14). What History draws for it beyond a node's row waits for Milestone 41
  (`design-rulings.md`, R25).
- **Its gate is the macro's `if` and the placing node's gate.** Inside a loop it runs once for
  each item (`gates.md`, ruling 15).
- **Where the macro is placed in a part, or sits in a folder with an `if`, the classifier is
  asked only when every `if` above it holds** (`design-rulings.md`, R17; § 10.1).
- **A snippet's `if` is one of the `if`s above.** A snippet with an `if` may place a macro
  (§ 6.4), and its `if` is evaluated at each placement (§ 6.1). Where the macro is placed
  through such a snippet, the snippet's `if` must hold too, or that placement cannot be offered
  and the classifier is not asked for it. R17 names a part and a macro folder; E45's "every
  `if` above at least one of the placements" covers the snippet
  (`open-decisions-proposals.md`, E45; `design-rulings.md`, R17).
- **A macro placed twice in one node still has one classifier** (`gates.md`, ruling 15). It is
  called once, when every `if` above at least one of the placements holds
  (`open-decisions-proposals.md`, E45; § 10.1).
- **Each question is its own model call.** The switch that combines classifiers is not built in
  Milestone 40 (`package-questions.md`, P3).
- **A generated classifier fails, retries and is recorded as any agent node is**
  (`package-questions.md`, "Following from these").
- **An answer of `null` leaves the macro unoffered** (`package-questions.md`, "Following from
  these"). An answer of `false` does too; only `true` offers it, as the hand-wired `=== true`
  that the struct replaces did (`gates.md`, ruling 14; `migration-round.md`, A12).
- **Its id and row key are left to slice 4's plan** (`gates.md`, ruling 15).
  **Ruled 2026-12-24:** the rooted key is the placing node's key, a dot, and the macro's id
  (`design-rulings.md`, R187).

### 13.2 `body`

- **The author writes the classifier's body in the struct, as a node's body is written.** A
  generated classifier is then the same thing as a hand-written one, kept in the macro's file
  (`package-questions.md`, P7).
- **Publish checks the body at each place the macro is placed,** as it does a snippet's
  (`package-questions.md`, P7). For a snippet that means: where a read is not available, that
  placement is refused (31 part 05 § 3.2).
- **So the classifier reads what its own body names,** not what the placing node reads
  (`package-questions.md`, P7, which replaces a sentence of `gates.md`, ruling 14).
- **`profile.*` is refused in the body.** It is sent to a model, and the clinician's details are
  never sent to one (`design-rulings.md`, R49).
- **The body is an agent node's body, so it may place a snippet, with or without an `if`.** The
  snippet's `if` is decided at that placement, as everywhere (`open-decisions-proposals.md`,
  E43; `package-questions.md`, P7).
- **A macro placement is refused in the body,** because the classifier's format is `judgement`,
  an object. It uses the sentence a hand-written classifier node would get
  (`open-decisions-proposals.md`, E43; 31 part 05 § 8.3). Not checked: 31's sentence for a
  macro placed by a node with an object format was not looked up by its id.
- **A macro's `classifier` may have `prompt.parts` and place them in its body,** as any agent
  node (`package-questions.md`, P7; `design-rulings.md`, R68). A part is a member of the
  node's header, not a file, and the struct holds it as a node does (part 01 § 7.2). R77,
  which required `null`, is withdrawn: its reason was false. The part of the accepted E43
  that refused a part placement in the body is withdrawn too (`design-rulings.md`, R103;
  § 13.4). A part is placed as in a node's body (§ 5.2).
- **Moved out of Milestone 40 on 2026-12-25** (`design-rulings.md`, R256)**: the four statements below.** Publish
  refuses the placement of a macro that has a `classifier` inside a function.
- **Inside a function the body may read what a prompt inside that function may read:**
  `param.<id>`, the function's own nodes, `item` and `pass` of loops inside it, and snippets the
  function owns or lists in `uses`. Not tried on any package (`open-decisions-proposals.md`,
  E54; `design-rulings.md`, R70).
- **A read of `input.*`, of a node outside, or of `run.*` is refused at that placement,** with a
  sentence that names the macro and the place. Not tried on any package
  (`open-decisions-proposals.md`, E54; `design-rulings.md`, R70).
- **The macro's `if` still may not name a `param`** (§ 7.2). Not tried on any package
  (`open-decisions-proposals.md`, E54; `design-rulings.md`, R70).
- **So a macro whose body reads `input.consult_draft` cannot be placed both at the top level and
  inside a function.** The author writes two macros over one shared snippet. Not tried on any
  package: no fixture defines a function (`open-decisions-proposals.md`, E54;
  `design-rulings.md`, R70; part 05 § 6).

### 13.3 `question`

- **It follows the rules of a classifier node's `question`** (`gates.md`, ruling 13): plain
  language, an array of lines, not blank.
- **The engine places it after the body** (`producers.md`, round 8; `package-questions.md`, P7).
- **The engine sends the body, then one blank line, then the question's lines,** joined as a
  part's lines are. This is the text the three edited 31 classifiers send today, so splitting
  the question out of the body changes no prompt (**true only where the last placed value
  does not end in a line ending and is not empty:** see the ruling below). No marker sentence is ever sent to a
  classifier, so the two never meet (`open-decisions-proposals.md`, E41; `macros-round.md`,
  M13; § 11.2). This is text a model sees: the join and the place after the body have not been
  tried on a model (N2). Not decided: whether trailing blank lines of a body are trimmed before
  the join. **Ruled 2026-12-26** (`design-rulings.md`, R610): the join is the body with its
  trailing line endings dropped, one blank line, the question, one line ending; a custom
  route's schema comes after the question. **Tried 2026-12-27** (R896;
  `../model-trials.md`): R619's words with the question after the note in this join gave
  the same answers as with the question before, on the stand-in, 288 calls.

  ```text
  {{ input.consult_draft.content }}

  Does the draft book a follow-up visit?
  ```

- **A macro keeps one question** (`gates.md`, ruling 16; the option of several was withdrawn on
  2026-12-21).
- **It may place package text and any kept leaf:** a snippet, the `item` of a loop over a snippet
  folder, a closed input, a closed node output (`producers.md`, round 8), and a number or date
  leaf marked `"x-patientData": false` (`package-questions.md`, P9).
- **Simple placements only:** no body `if`, no `for`, no renderer pipe. A free input and an open
  node output are refused (`producers.md`, round 8).
- **`profile.*` is refused in a macro's question.** The question is sent to a model
  (`design-rulings.md`, R49). It is refused in the `question` of a classifier node written by
  hand in the same way (`design-rulings.md`, R64).
- **A labelled choice's title is placed as `{{ input.<id>.value.title }}`** (`names.md`, H32).
- **`item` in a macro's question:** it is allowed, and publish then refuses any placement of that
  macro outside a loop over a snippet folder (`macros-round.md`, M15).
- **Inside a function, a loop over a parameter is a loop over a snippet folder when every call
  passes that parameter a snippet folder.** Publish checks it at each call. Such a macro may
  then be placed inside the loop, and publish refuses a call that passes the parameter data.
  Not tried on any package; the refusal's sentence is not written
  (`open-decisions-proposals.md`, E53; `design-rulings.md`, R70; part 05 § 6).
  **Moved out of Milestone 40 on 2026-12-25** (`design-rulings.md`, R256): a `call` may not
  pass a whole folder, so this is not in force.
- **`{{ item.title }}` may be placed in a question,** wherever a question may place `item`:
  inside a loop over a snippet folder. There it is the file's own `title`, or the loop's `title`
  and the position: package text, never patient data, and kept for life with the rendered
  question. M15's refusal covers it as it covers any `item` read
  (`open-decisions-proposals.md`, E42; `names.md`, H30; `design-rulings.md`, R33). Not checked:
  the wider reading, by which `item.title` in a loop over data is package text too; round 8 and
  M15 name only the folder loop, and the proposal keeps to them.
- **A question that places only snippet values is rendered in full at publish.** `resolve.json`
  holds the question's template and its reads; the record holds it as rendered
  (`producers.md`, round 8), and keeps the rendered question for life
  (`design-rulings.md`, R33).
- **The guard for a value that can be `null` sits in the macro's own `if`,** which gates its
  classifier. Publish refuses the question otherwise (`design-rulings.md`, R18).
- **A snippet is placed in a question as everywhere:** `{{ snippet.<id>.content }}`, and
  `{{ snippet.<folder>.<id>.content }}` for a folder item; the bare form is refused
  (`open-decisions-proposals.md`, E44; `macros-round.md`, M2 and M9).
- **A snippet placed in a question must have `"if": null`,** and may itself place only what a
  question may place. Publish refuses the question otherwise (`open-decisions-proposals.md`,
  E44; `macros-round.md`, M20). For example:

  ```json
  { "question": ["Does the note cover {{ snippet.review_topic.content }}?"] }
  ```

- **Not checked:** whether the block form `{{~ … }}` is allowed in a question line; whether
  M20's other two conditions (no `{{ … }}` in the snippet's body, the format `plaintext`)
  should apply to a question as well.

### 13.4 `producer`, `format`, `using` and the settings

- **`producer` and `format` are written as on a node,** limited to `judgement` with
  `"x-evidence": "none"` (a `generated` classifier) or `"x-evidence": "quoted"` (a `quoted` one)
  (`package-questions.md`, P8).
- **A quoted classifier's quotes are checked against what it read.** A quote that is not found
  goes to `onInvalid`. A "no" answer may have no quotes, since an absence cannot be quoted
  (`package-questions.md`, P8).
- **A retry after a quote fails its check is fixed engine text.** It names which quote failed
  and in which source, and never carries the quote or the nearby passage
  (`design-rulings.md`, R20).
- **`using` names the agent that answers.** Neither the placing node's `using` nor a package
  default is used (`package-questions.md`, P2).
- **The struct has what a hand-written classifier node has:** the eight members of P2, and
  `onEmpty` and the whole `prompt` (`format`, `parts`, `markers`) (`design-rulings.md`, R68;
  `open-decisions-proposals.md`, E40; part 01 § 12.1).
- **`prompt.parts` is written as on an agent node:** `null` or `{}` for none, or the
  classifier's parts, which its body may place. R77, which required `null`, is withdrawn
  (`design-rulings.md`, R103; § 13.2).
- **`onInvalid`, `onEmpty`, `onFailure` and `expect` are written as on an agent node,** each by
  the author. `expect` has `reproducible` and `reads` (`package-questions.md`, P2;
  `open-decisions-proposals.md`, E40; `design-rulings.md`, R68).
- **`prompt.markers` never acts on a classifier,** as on a hand-written one: no marker is ever
  offered there (§ 11.2). The author still writes the member (`design-rulings.md`, R68;
  `open-decisions-proposals.md`, E40).
- **The migration writes the values that keep 31:** `onEmpty` from the node's `failIfEmpty`
  (`null` becomes `accept`), `"reads": {}`, `prompt.format` `plaintext`, the node's `ordered`,
  and the node's own `parts`, carried over as they are (`open-decisions-proposals.md`, E40;
  `design-rulings.md`, R68 and R103).
- **These are settings of a call that a model answers.** The generated classifier has not been
  tried on a model (N2). Not checked: all 9 `judgement` nodes in the fixtures have
  `"failIfEmpty": null` and `"ordered": false`, so no fixture has a sentence to carry over. A
  judgement is empty only when `answer` is `null` and `reason` is blank
  (`package-questions.md`, P32); that case was not tried (`open-decisions-proposals.md`, E40).
- **`expect.reproducible` names every leaf of the classifier's format,** each with `true` or
  `false`. A list is one leaf, so `evidence` is named once. A bare `true` or `false` is not
  written on an object format (`design-rulings.md`, R2).

### 13.5 One text under several questions

- **It is written one way only:** separate macros whose bodies place one shared snippet
  (`gates.md`, ruling 16).
- **One judgement for a macro and for text the engine places** is a hand-written classifier node
  that both `if`s read (`macros-round.md`, M3).

### 13.6 Example: a generated classifier

`macros/follow_up_advice.md` with a classifier. Its header:

```json
{
  "title": "Follow-up advice",
  "description": null,
  "if": { "var": "input.include_follow_up.value" },
  "format": "plaintext",
  "instruction": [
    "A fixed paragraph of follow-up advice goes at the end of the plan.",
    "Put its marker there:",
    "{{~ macro.follow_up_advice.content }}"
  ],
  "classifier": {
    "producer": "quoted",
    "format": { "$ref": "judgement", "x-evidence": "quoted" },
    "using": "judgement_strict",
    "prompt": { "format": "plaintext", "parts": null,
                "markers": { "ordered": false, "sentence": true } },
    "body": ["{{ input.consult_draft.content }}"],
    "question": ["Does the note ask the patient to come back for a review?"],
    "onInvalid": { "action": "retry", "sentence": true },
    "onEmpty": { "action": "accept", "sentence": false },
    "onFailure": { "action": "retry", "sentence": true },
    "expect": { "reproducible": { "answer": false, "reason": false, "evidence": false },
                "reads": {} }
  }
}
```

The body is as in § 8.4. `expect.reproducible` names each leaf of the `judgement`; the list
`evidence` is one leaf (`design-rulings.md`, R2). `prompt` and `onEmpty` are written as on a
hand-written classifier node; `markers` has no effect here (`design-rulings.md`, R68).
`"parts": null` says this classifier has no parts; it could have some, as any agent node
(`design-rulings.md`, R103).

What happens, for `nodes/draft_plan.md`, which places the macro:

1. **At publish** one `judgement` node is generated for `draft_plan`, marked
   `generatedFrom: { "macro": "follow_up_advice" }`. Publish checks the body's read of
   `input.consult_draft.content` at this place.
2. **In a run with `include_follow_up` false,** the macro's `if` is false. The classifier's gate
   is false too, so no call is made, and the macro is not offered.
3. **In a run with `include_follow_up` true,** the classifier is called with the note and then
   the question. It answers `true` with a quote from the note; the engine checks the quote
   against the note. The macro is offered and `draft_plan`'s prompt holds the instruction.
4. **If it answers `false` or `null`,** the macro is not offered.
5. **If a quote is not found in the note,** the reply is invalid and `onInvalid` asks once more,
   with fixed engine text that does not carry the quote (`design-rulings.md`, R20).

### 13.7 Example: `item` in a question, and one text under two questions

A macro whose question places `item`, `macros/section_reminder.md`. The classifier's two
template members, a fragment of the struct; its other members are as in § 13.6:

```json
{
  "body": ["{{ input.consult_draft.content }}"],
  "question": ["Does the note already have a section called {{ item.value.heading }}?"]
}
```

`nodes/sections/draft.md` sits in the loop over `snippet.standards` and may place this macro: the
classifier runs once for each item, with that item's `heading` in the question. `draft_plan` is
outside any loop, so publish refuses a placement of `section_reminder` there.

One text under two questions. `snippets/call_the_clinic.md` holds the shared text. Two macros,
`macros/advice/driving.md` and `macros/advice/diet.md`, each have their own `classifier.question`
and the same body:

```text
{{ snippet.call_the_clinic.content }}
```

Each macro has its own classifier, its own marker and its own rows. If both are offered and
placed, the text appears twice.

## 14. Text the engine places stays a snippet

Some fixed text does not need a model to find its place: a closing line in a deliverable, a
warning in a `rendered` node.

- **Such text is a snippet with its own header `if`,** decided at each placement and recorded
  (`macros-round.md`, M3; 31 part 05 § 6.1).
- **`macro.<id>.content` stays a marker only.** A `rendered` node and a deliverable read no
  `macro.*` (`macros-round.md`, M3).
- **One text for both uses is a snippet that the macro's body places.** The deliverable places
  the same snippet (`macros-round.md`, M3).
- **One judgement for both uses is a classifier node read by both `if`s** (`macros-round.md`,
  M3).
- **A body `if` cannot do it.** It may not test a data value (§ 2.4).

Example. `snippets/review_text.md` holds the review paragraph. Its `if` reads a hand-written
classifier, `{ "===": [ { "var": "node.needs_review.value.answer" }, true ] }`. The macro
`follow_up_advice` has the same `if`, `"classifier": null`, and the body
`{{ snippet.review_text.content }}`. The deliverable `note` places
`{{~ snippet.review_text.content }}` where the paragraph goes. The model places the text in the
plan through the macro, and the engine places the same text in the deliverable through the
snippet. One answer decides both.

A snippet placed in a macro's body has its own `if` decided at that placement, as at every
placement (31 part 05 § 6.3).

## 15. Renderers

A renderer turns a value into text. 32 keeps 31's renderers (31 part 05 § 5); the file's members
are in part 01 § 14.2.

- **The header's `input` is renamed `accepts`** (`names.md`, H5), and it holds a format name or
  a named format narrowed, never an inline schema (`formats.md`, #1426).
- **`format` is `plaintext` or `markdown` narrowed with `x-layout`** (`input-kinds.md`, § Text
  formats).
- **The body reads only `value`,** the piped value, and may test it in an `if`. It pipes into no
  renderer (31 part 05 § 5.1).
- **The one call form is the pipe,** `{{ item.value | renderer.section_heading }}`. The call form
  `renderer.x(…)` is refused (31 part 05 § 5.2).
- **It is typed at publish:** the piped value's format must match `accepts`, and the result's
  format is the renderer's `format` (31 part 05 § 5.2).
- **Chaining is allowed at a use site,** each step checked against the next (31 part 05 § 5.2).
- **A run spot may pipe to a renderer** (31 part 05 § 5.2).
- **Allowed in** prompts, `rendered` nodes, snippet bodies, part text, macro instructions, macro
  bodies and deliverables (31 part 05 § 5.2). **Refused in** a renderer's body, a question
  (`producers.md`, round 8) and a marker sentence (`macros-round.md`, M19).
- **The built-in renderers stay templates in the registry, with reserved ids** (31 part 05
  § 5.3). They read the two renamed catalogue fields, `is_snomed_concept` and `is_active`
  (`names.md`, ruling 23).
- **Publish warns when a block Markdown renderer is piped inside a line** (31 part 05 § 5.4).
- **Each pipe use is a sub-row of the node or deliverable that uses it,** keyed by its position,
  `…/render:<n>` (31 part 05 § 5.5).

Example, with the renderer of part 01 § 14.2 (`accepts` the format `standard_section`, returns
block Markdown, body `## {{ value.heading }}`). In a `rendered` node inside the loop over
`snippet.standards`:

```text
{{ item.value | renderer.section_heading }}

{{ node.draft.content }}
```

For the item `history` the first line renders as `## History of the present illness`. The use
has its own sub-row, `…/render:1`. The node reads its sibling `draft` by bare id: only a body's
`returns` takes the qualified form `node.sections.draft` (31 part 04 § 1; part 05 § 2.3).

**A loop's `.content` writes no heading at 32.** 31 wrote `## <item name>` over each item's text
(31 part 04 § 2.5). At 32 a heading is written by a node (`design-rulings.md`, R1). An author
may write it inside the loop, as the `rendered` node of this example does; where that node is
the loop's `returns`, the heading is in the loop's `.value` and `.items` too. The migration
does not do that. It adds one `rendered` node after the loop, which goes over the loop's
`.items` and writes each heading and each item's text, and it points every reader of the
loop's `.content` at that node. The loop is left alone. Not tried on a package
(`design-rulings.md`, R99; part 09 § 6.2 has the node). R1 says "so no
document changes". That holds where the field is not empty after trimming, has no white space
around it and is at most 120 characters. 31's heading was the item's name: the field trimmed,
cut to 120 characters ending in "…", or the position name ("Sections 2") when the field was
empty. The migrated node writes the field as it is (31 part 04 § 2.7;
`V31/Run/PlanRunner.Loops.cs`, `Name`). Not counted: whether any fixture has such a value. The
loop's side is part 05's.

## 16. Line endings

### 16.1 One form inside the engine

- **`\r\n` is the one line ending:** in stored package files, in text inside a run, and in
  delivered text (`quick-rulings.md`, #1465, point 1). So every template, every rendered prompt
  and every macro body holds `\r\n`.
- **Typed inputs and extracted documents are converted on arrival** (`quick-rulings.md`, #1465,
  point 5).
- **No lone `\n` and no lone `\r` exists inside the engine** (`quick-rulings.md`, #1465,
  point 3).

### 16.2 The model boundary

- **It is the one exception.** The engine converts `\r\n` to `\n` in everything it sends to a
  model, as a fixed step, and converts replies back (`quick-rulings.md`, #1465, point 2).
- **The record hashes the `\r\n` form of a prompt.** What is sent is that text with `\r\n` made
  `\n`, so the sent bytes can be worked out from the recorded ones (`quick-rulings.md`, #1465,
  point 3).
- **Every line ending in a reply becomes `\r\n`** before anything is checked, stored or hashed.
  A lone `\r` is converted, not refused (`quick-rulings.md`, #1465, point 4).
- **Measured:** replies always arrived with `\n`, whatever the prompt used
  (`quick-rulings.md`, #1465).

### 16.3 Single line endings in Markdown

- **A single line ending inside a paragraph is not a break.** The author ends the line with `\`
  or leaves a blank line. Publish warns once for each such line ending in every Markdown body
  (31 part 05 § 2.6).
- **At 32 the warning also reaches a prompt whose `prompt.format` is Markdown,** with the
  hard-break rule (`formats.md`, #1546). 31 never warned a prompt or a part.
- **A block Markdown read stands alone on its line,** and one with text beside it is refused in
  a Markdown body (31 part 05 § 2.6, with 32's format name).
- **That refusal does not apply to a prompt or a part,** whatever `prompt.format` is: a prompt
  and a part are not judged, as at 31. On a Markdown prompt the member turns on the
  single-line-ending warning and the hard-break rule, and nothing else
  (`open-decisions-proposals.md`, E48; 31 part 05 § 2.6; `formats.md`, #1546).

### 16.4 Not settled for line endings

- **What joins the lines of an array member.** 31 joins a part's `text` and a macro's
  `instruction` with `\n` (31 part 05 §§ 7.1 and 8.1). The line-ending ruling names the part's
  join and a `\n` written in a rule's literal as needing "a rule in the switch's plan"
  (`quick-rulings.md`, #1465). It does not name `instruction`, `question` or `classifier.body`.
  **Ruled 2026-12-24:** every array of lines is joined with `\r\n`: a part's `text`, a macro's
  `instruction`, `question` and `classifier.body`, a template body, and a `description`. A
  loop's `.content` joins its items with `\r\n\r\n`. One line of such an array holds no line
  break, and publish refuses one (`design-rulings.md`, R199). Read in 31: it also joins a
  `description` with `\n` and a loop's items with `\n\n`, which the notes did not name.
- **Settled: a lone `\r` in a package file is refused,** as at 31, at import and at publish.
  Only `\n` and `\r\n` are normalised, now to `\r\n`. A lone `\r` is converted in a model's
  reply, a typed input and an extracted document, never in a package file
  (`open-decisions-proposals.md`, E19; part 01 § 1.1).
- **Not checked in the notes:** how the dialect's `~` marker, and the dropping of a macro body's
  one final line ending, behave on `\r\n` text. 31's rules were written for text stored with
  `\n` (31 part 05 § 2.6).

## 17. What publish checks, and what its report lists

| Checked | Rule | Ruling |
|---|---|---|
| every template | the dialect of § 2; reads within § 3's table | 31 part 05 §§ 2 and 3 |
| every placement | the named form; a bare `snippet.<id>`, `part.<id>` or `macro.<id>` is refused | `macros-round.md`, M2 and M9 |
| each part | declared and placed at least once; no body `if` in its text | 31 part 05 § 7; `placements.md` |
| each instruction | its own marker exactly once, in an allowed form; no other macro's marker; no part; no `profile.*` | 31 part 05 § 8.7; `placements.md` |
| each macro body | it suits `format`; no marker; no macro and no part; its reads within § 3 | 31 part 05 § 8.7 |
| each placing node | an `agent` node with a text format that suits the macro's format | 31 part 05 § 8.3 |
| the chains | no cycle; nesting at most 15 | `placements.md`, "What may nest" |
| `prompt.markers` | present on every agent node; `sentence` is `true` or a string; a string holds only plain text and plain snippets, and no `profile.*` | `macros-round.md`, M10, M19 and M20; `design-rulings.md`, R49 |
| each `classifier` | every member of part 01 § 12.1 is written, `onEmpty` and `prompt` included (`design-rulings.md`, R68); a part placed in the body is one of the struct's own `prompt.parts` (`design-rulings.md`, R103); the body at each place the macro is placed; the question's rules; `item` only for a macro placed inside loops over a snippet folder; no `profile.*` in the body or the question | `package-questions.md`, P7; `macros-round.md`, M15; `design-rulings.md`, R49 |
| a classifier node's `question`, written by hand | no `profile.*`, as in a macro's `question` | `design-rulings.md`, R64 |
| a `judgement`'s `answer` in a rule | only `=== true`, `=== false`, `=== null` and `!== null`; `!== false`, a bare `!`, `!== true` and a bare read are refused | `producers.md`, round 8; `design-rulings.md`, R65 |

The publish report lists every node whose `markers.sentence` is the author's own, and prints
each such sentence in full (`macros-round.md`, M12 and M20).

The refusal sentences for a bare `macro.<id>` and a bare `part.<id>` are left to slice 5's
placements plan (`macros-round.md`, "Left to that plan"). 31's sentences for a part placed twice
(R-P3), a macro placed twice (R-M7) and the snippet guard (R-S4) have nothing left to govern
(`placements.md`); every sentence is reviewed once in slice 6 (`names.md`, ruling 19).

## 18. What is measured, and what is not

**Measured, on 2026-12-17** (`quick-rulings.md`, #1465): a plain, un-numbered marker, asked for
alone on its line, was placed correctly in 12 replies of 12 with `\n` prompts and 12 of 12 with
`\r\n` prompts. The limits: one model, the closed-weight stand-in; eight fictional notes.

**Not measured or not tried on a model:**

- **The numbered marker** (`placements.md`, "Numbers"; `macros-round.md`, "Read and counted").
- **The engine's sentence on how to write a marker, and its order sentence**
  (`macros-round.md`, "Not checked or measured").
- **Any author's own sentence** (`macros-round.md`, "Not checked or measured").
- **An instruction that says what the text is** rather than only where it goes
  (`macros-round.md`, "Not checked or measured": "any sentence on a model").
- **A macro's generated classifier, and a `quoted` judgement as a classifier**
  (`package-questions.md`, round B: "Not tried on a model: any of it").
- **The question placed after the body against before it;** it is to be added to #1598 as a
  measurement (`producers.md`, round 8).
- **Any open-weight model.** 32 goes to production on the stand-in, and the measurements are
  repeated when a model is chosen (`package-questions.md`, P29).

A measurement of the numbered marker with the new sentences, on fictional text, is part of slice
5's placements plan (`macros-round.md`, "Left to that plan").

Also not read: the live packages. The fixtures have no ordered node (`audit.md`, facts of
2026-12-21).

## 19. Where it is built, and what the migration writes

- **Placements, numbers, nesting and `prompt.markers` are built in slice 5's placements plan,**
  the first plan of that slice (`placements.md`, "Where it is built"; `macros-round.md`, M18).
  The size of the work the macros round added is not estimated (`macros-round.md`, M18).
- **The generated classifier is slice 4's** (`gates.md`).
- **Every migrated prompt's bytes change at 32:** numbered markers, the marker sentence and line
  endings (`formats.md`, #1546, amended).

The rewriter's steps for this topic; part 09 has the whole migration:

| Step | Ruling |
|---|---|
| each bare `{{ macro.<id> }}` and `{{ part.<id> }}` is rewritten to the named form | `macros-round.md`, "Following from M2 and M9" |
| `"markers": { "ordered": <the node's value today>, "sentence": true }` on every agent node | `macros-round.md`, M17 |
| `prompt.format` is `plaintext` on every agent node | `formats.md`, #1546 |
| the 30-to-31 migration's wording on how to write a marker is removed from each instruction where it is found; wording an author changed is left; each file is reported | `macros-round.md`, M16 |
| a hand-wired classifier that only its macro's `if` reads is moved into the macro's `classifier` struct with its body unchanged; the `question` is a hand edit. The move keeps the macro's meaning only where the `if` read the answer as `=== true`, alone or as a term of an `and`: a generated classifier offers its macro on `true` only, and only when the macro's own `if` holds (§ 13.1). A read as `=== false`, or inside an `or`, would change which runs offer the macro; part 09 § 4.7, step 51, has the step and what it does then. **The move is made only when the node's own `if` is `null` and the node sits beside the one node that places the macro.** Otherwise it stays a node, with a notice. So no moved node has an `if` to carry, and the one call does not become one for each item or each placing node. Counted 2026-12-23: of the 9 fixture macros, six move and three stay; a classifier also stays where the macro's marker sits in a snippet (R135) | `gates.md`, ruling 14; `migration-round.md`, A2; `design-rulings.md`, R118; part 01 § 12.1 |
| the moved classifier's settings keep 31: `onEmpty` from the node's `failIfEmpty` (`null` becomes `accept`), `"reads": {}`, `prompt.format` `plaintext`, the node's `ordered`, and the node's own `parts`, carried over | `open-decisions-proposals.md`, E40; `design-rulings.md`, R68 and R103 |
| before that hand edit the rewriter writes `"question": []` and leaves the body as it was, with the question still on its last line; publish refuses the empty question, and the notice names the file and the member | `open-decisions-proposals.md`, E80 |
| where a macro's `if` reads more than one hand-wired classifier, none is moved: each stays a node, the macro keeps `"classifier": null` and every read, and one notice names the macro and the classifiers | `open-decisions-proposals.md`, E46 |
| `"classifier": null` on every other macro | `migration-round.md`, A11 |
| a per-run choice becomes a required boolean with a default, and its macro's `if` the bare read | `migration-round.md`, A11; `open-decisions-proposals.md`, E82 |
| on a judgement's answer, `!== false` and a bare read become `=== true`; a bare `!` and `!== true` become `=== false` | `migration-round.md`, A12; `design-rulings.md`, R65 |
| a stubbed reply in a test holds the numbered marker | `migration-round.md`, A13 |

In the fixtures with their hand edits applied, 22 of 39 macro files carry the repeated wording,
and 12 have an instruction with no marker, all in two packages that are rewritten by hand
(`audit.md`, facts of 2026-12-21; `migration-round.md`, A21).

## 20. Changes from 31

| Topic | 31 | 32 | Ruling |
|---|---|---|---|
| Placing a part | `{{ part.<id> }}` | `{{ part.<id>.text }}`; the bare form is refused | `macros-round.md`, M9 |
| Placing a macro's instruction | `{{ macro.<id> }}` | `{{ macro.<id>.instruction }}`; the bare form is refused | `macros-round.md`, M2 |
| A part in one template | placed exactly once | placed any number of times; still at least once | `placements.md` |
| A macro in one template | placed at most once | placed any number of times | `placements.md` |
| A part's text | places a macro and snippets | also another part of the same node | `placements.md` |
| A macro's instruction | places snippets | also another macro; still no part | `placements.md` |
| A snippet in a part's text or an instruction | may place no part and no macro (the guard) | may place whatever its host may place | `placements.md` |
| What stops endless nesting | the guard, and a cycle check for snippets and macros | a cycle check over parts, snippets and macros, and a cap of 15 | `placements.md` |
| A condition for one placement | a macro in a part, placed once | the same, with nesting and repeats allowed | `placements.md` |
| The marker the model writes | `macro.<id>.content` | `macro.<id>.<n>.content`, numbered by the engine | `placements.md`, "Numbers" |
| The macro's row | one for each macro and node instance, `…/macro:<id>` | one for each placement, `…/macro:<id>:<n>` | `placements.md`, "The record" |
| An agent node's prompt members | `parts` and `ordered`, flat | `prompt: { format, parts, markers }` | `names.md`, G4; `macros-round.md`, M10 |
| The prompt's format | not stated | `prompt.format`: `plaintext` or block Markdown | `formats.md`, #1546 |
| `ordered` | flat on the node; a check only | `prompt.markers.ordered`; the model is also told | `macros-round.md`, M1 and M10 |
| How to write a marker | in each macro's `instruction`, by the author | once for each prompt, from `prompt.markers.sentence`, at the end of the prompt | `macros-round.md`, M4, M10 and M11 |
| The `instruction` | says only where | says what the text is and where it goes | `macros-round.md`, M6 |
| "In order" | the order of the macros' placements | the order of the offered numbered placements | `macros-round.md`, M14 |
| A macro's classifier | a hand-written `judgement` node read by the macro's `if` | also the `classifier` struct, from which publish generates the node; the struct has what a hand-written classifier node has, `onEmpty` and `prompt` included; it may have `prompt.parts`, as any agent node | `gates.md`, ruling 15; `package-questions.md`, P2; `design-rulings.md`, R68 and R103 |
| A classifier's question | inside its prompt, on its last line | the `question` member, sent after the body and one blank line, which is the same text | `producers.md`, round 8; `open-decisions-proposals.md`, E41 |
| A macro placed twice in one node | not possible: a macro is placed at most once | allowed; its one generated classifier is called once, when every `if` above at least one placement holds | `placements.md`; `open-decisions-proposals.md`, E45 |
| Reserved ids | 31's list | also `title`, `instruction` and `text`, in singular and plural | `open-decisions-proposals.md`, E21; part 01 § 18.1 |
| `judgement`'s `answer` | `true` or `false` | `true`, `false` or `null`; a rule may write `=== true`, `=== false`, `=== null` and `!== null` only | `producers.md`, round 8; `design-rulings.md`, R65 |
| A per-run macro choice | an optional boolean, read as `=== true` or `!== false` | a required boolean with a default, read plainly | `input-kinds.md`, § The input declaration |
| A snippet folder item's header | the item's fields | `{ title, value }` | `names.md`, H21 |
| A renderer's accepted format | `input` | `accepts` | `names.md`, H5 |
| Text formats in headers | `markdown_block`, `markdown_inline` | `markdown` narrowed with `x-layout` | `input-kinds.md`, § Text formats |
| The line-ending warning | never on a prompt or a part | also on a Markdown prompt | `formats.md`, #1546 |
| Line endings | `\n` everywhere | `\r\n` everywhere; `\n` to and from a model | `quick-rulings.md`, #1465 |
| Culture | invariant for everything | a locale for a template's formatting built-ins; the rest invariant | `input-kinds.md`, § The locale; `design-rulings.md`, R55 |
| Run facts a template reads | no locale | also `run.locale`, a closed choice of the supported locales | `design-rulings.md`, R55 |
| A classifier's `body`, a macro's `question`, a marker `sentence`, and the `question` of a classifier node written by hand | not sites at 31; `profile.*` is never sent to a model | `profile.*` refused in all four | `design-rulings.md`, R49 and R64 |
| The dialect's statements and built-ins | 31 part 05 § 2 | unchanged; the dialect's version is new at 32 | `design-rulings.md`, R148 |
| A body `if` | recorded facts only | unchanged | `gates.md`, ruling 18 |
| The reply | never rendered; markers replaced literally | unchanged | 31 part 05 § 8.6 |
| A loop's `.content` | `## <item name>` over each item's text | no heading; a node writes it, and the migration adds a `rendered` node after the loop | `design-rulings.md`, R1 and R99 |

## 21. Not ruled, and left to the plans

### 21.1 Gaps

1. **The scope of a placement's number:** over one macro's placements, or over every macro
   placement of the node (§ 8.3).
   **Ruled 2026-12-24:** `design-rulings.md`, R192; § 8.3.
2. **The engine's two marker sentences, word for word,** and whether the order sentence is sent
   when exactly one placement is offered (§ 11.2).
3. **How `resolve.json` and the record show the marker sentence** (§ 11.2), and the shape of
   `resolve.json`'s placement list (§ 8.3). **Ruled 2026-12-25** for the sentence
   (`design-rulings.md`, R259 and R260); the placement list's shape is still left.
4. **An author's `sentence`:** the placement form of a snippet inside the string, and how more
   than one line is written (§ 11.3).
   **Ruled 2026-12-24:** `design-rulings.md`, R193; § 11.3.
5. **The reply check's sentences** for a missing or repeated numbered marker, and what the check
   says about a marker written without its number (§ 12.3).
6. **How a part's placements appear in the record** (§ 5.2).
7. **The refusal sentences** for a bare `macro.<id>` and a bare `part.<id>` (§ 17).
8. **Answered:** a classifier's `body` may place a snippet, with or without an `if`; a macro
   is refused in it (`open-decisions-proposals.md`, E43; § 13.2). **Ruled:** a part is not
   refused; E43's refusal of a part is withdrawn (`design-rulings.md`, R103; § 13.2).
9. **Answered:** a snippet is placed in a question as `{{ snippet.<id>.content }}`, and it must
   have `"if": null` (`open-decisions-proposals.md`, E44; § 13.3).
10. **The generated classifier:** its id and row key (slice 4's plan). **Ruled:** the struct
    has `onEmpty`, `expect.reads` and the whole `prompt` (`design-rulings.md`, R68;
    `open-decisions-proposals.md`, E40; § 13.4). **Ruled:** it may have `prompt.parts`
    and place them in its `body`, as any agent node; R77 is withdrawn
    (`design-rulings.md`, R103; § 13.2).
11. **Round 8's conditions for combining, checked against macros with different `if`s,** left to
    slice 4's plan for the day the switch exists (`gates.md`, ruling 17).
12. **The locale in templates.** **Ruled:** a template may read `run.locale`, and only a
    template's formatting built-ins follow the locale (`design-rulings.md`, R55; § 2.6). Left to
    the plan: the list of built-ins that follow it, the patterns and case mapping with it.
    **Answered:** the manifest member is `locale` (`open-decisions-proposals.md`, E2; § 2.6).
13. **The join of array members** (`text`, `instruction`, `question`, `classifier.body`) and a
    `\n` literal in a rule, at 32 (§ 16.4).
    **Ruled 2026-12-24:** `design-rulings.md`, R198 and R199; §§ 5.1 and 16.4.
14. **Answered:** a lone `\r` in a package file is refused, as at 31
    (`open-decisions-proposals.md`, E19; § 16.4).
15. **Answered:** the block-read refusal does not apply to a prompt or a part, whatever
    `prompt.format` is (`open-decisions-proposals.md`, E48; § 16.3).
16. **Answered:** `title`, `instruction` and `text` are reserved ids, in singular and plural, and
    the rewriter renames an id that becomes reserved (`open-decisions-proposals.md`, E21;
    part 01 § 18.1).
17. **The template dialect's version at 32.** 31 records it in `lock.json`
    (31 part 05 § 2). The scaffold keeps 31's dialect ids (`plan-01-scaffold.md`, D6).
    **Ruled:** the template dialect gets a new major version of its own at 32, recorded in
    `lock.json`, set in the first plan that changes the dialect (`design-rulings.md`, R148).
18. **Answered:** a generated classifier whose macro is placed twice in one node is called once,
    when every `if` above at least one of the placements holds (`open-decisions-proposals.md`,
    E45; § 10.1).
19. **Ruled:** the migration moves a hand-wired classifier into a macro only when the node's
    `if` is `null` and it sits beside the one node that places the macro; otherwise it stays a
    node, with a notice. It also stays where the macro's marker sits in a snippet. Of the 9
    fixture macros, six move and three stay (`design-rulings.md`, R118 and R135; § 19).

### 21.2 Places where two notes disagree and no later ruling settles it

1. **Counts in the macros round.** `macros-round.md`, lines 53 and 54 (M4) and line 92 (M16),
   say 25 of 42 fixture macro files repeat the wording. `audit.md`, lines 221 to 223, corrects
   this to 22 of 39 with the hand edits applied. This part uses the audit's numbers (§ 19).

2. **A part in a generated classifier's body.**
   `open-decisions-proposals.md`, E43: a part placement is refused in the body, "because the
   struct declares no parts".
   `design-rulings.md`, R68: the struct has "the whole `prompt` (`format`, `parts`, `markers`)".
   **Ruled:** R68 stands whole. A macro's `classifier` may have `prompt.parts` and place
   them in its body, as any agent node. R77, which had kept E43 here, is withdrawn, and so is
   E43's refusal of a part: a part is a member of the node's header, not a file
   (`design-rulings.md`, R103; § 13.2).

No disagreement was found between the notes and `01-files-and-members.md` on this topic.

### 21.3 Rulings that rest on something not measured or not checked

- **The numbered marker, the engine's sentences and an author's sentence** have not been tried on
  a model (§ 18). M1, M4, M10, M13 and M14 and the numbering of `placements.md` rest on one
  measurement still to be made in slice 5.
- **An author's `sentence` cannot be checked at publish** against what the engine checks; the
  publish report is the only guard (`macros-round.md`, M10 and M12).
- **The `classifier` struct and the quoted classifier** have not been tried on a model
  (`package-questions.md`, round B). Its settings under R68 were not tried either: no fixture
  has a `failIfEmpty` sentence or an ordered `judgement` node to carry over
  (`open-decisions-proposals.md`, E40).
- **A generated classifier inside a function, and a loop over a parameter as a loop over a
  snippet folder** (`open-decisions-proposals.md`, E53 and E54; `design-rulings.md`, R70): not
  tried on any package. No fixture defines a function or has a `call`.
- **The moved classifier** (`design-rulings.md`, R118; § 19): counted on 2026-12-23: of the 9
  fixture macros, six move and three stay (R135).
- **The marker measurement used one closed-weight model.** It is repeated when an open-weight
  model is chosen (`quick-rulings.md`, #1465; `package-questions.md`, P29).
- **The dialect's white-space rules on `\r\n` text** are not recorded as tested (§ 16.4).
- **The cost of one call for each macro question** is reasoned, not measured; the measurements
  that decide on combining are #1598 to #1600 (`package-questions.md`, P3).
- **The fixtures have no ordered node,** so no existing package exercises
  `prompt.markers.ordered: true` (`audit.md`, facts of 2026-12-21). The live packages were not
  read (`macros-round.md`, "Read and counted").

### 21.4 Left to a slice's plan

**Ruled since this list was written (2026-12-24, `design-rulings.md`):** items 1 and 4 of
§ 21.1 (R192 and R193); the generated classifier's id and row key (R187); and the join of
lines and a `\n` literal (R198 and R199). The entries below keep their first wording.

- **Slice 5's placements plan:** items 1 to 7 of § 21.1, the measurement of the numbered marker
  on fictional text, and `ordered` over numbered placements as M14 defines it
  (`placements.md`, "Left to the plan"; `macros-round.md`, "Left to that plan").
- **Slice 4's plan:** the generated classifier's id and row key, and round 8's conditions against
  macros with different `if`s (`gates.md`, "Left to slice 4's plan").
  **Ruled 2026-12-24:** the classifier's id and row key (`design-rulings.md`, R187).
- **The line-ending switch's plan:** the join of a part's lines and a `\n` literal in a rule
  (`quick-rulings.md`, #1465).
- **Slice 6's plan:** the review of every sentence, the ones this part's rules add or retire
  included (`names.md`, ruling 19).
