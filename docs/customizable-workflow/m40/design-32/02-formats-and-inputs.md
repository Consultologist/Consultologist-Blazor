# 02. Formats and inputs

This part gives the behaviour, at specVersion 32, of formats and of inputs: how a format is named
and narrowed, the keywords of the dialect, the text formats, evidence, the patient-data mark,
titles and labelled enums; then what an input may be, how a file is held, how its text is
extracted, the converter, transcripts, the spreadsheet door, and how each door fills the inputs of
a job. It leans on part 01 (`01-files-and-members.md`) for every member's name and shape, and on
part 02 of the 31 design (`package-format-v31/02-types-and-inputs.md`) for every rule 32 keeps.
Producers and nodes are part 04, the rule language is part 03, the record is part 08 and the
migration is part 09; this part points to them and does not repeat them.

## 1. Formats

### 1.1 A format is always named

- **A `format` member holds a name, or a named format narrowed where it is used.** The narrowed
  form is `{ "$ref": "<name>", <keywords> }`. This holds on a node, an input, a function
  parameter, a snippet, a macro, a renderer, a deliverable and `source.extract.format`
  (`formats.md`, #1426; part 01 §§ 5 and 14.1).
- **An inline schema is refused at publish,** on inputs and on nodes alike. A one-off enum and a
  "list of X" each need a format file, with no exception. A `computed` node that builds a list
  needs a file for that list (`formats.md`, #1426).
- **A format file may still nest shapes within itself:** an object with a member that is an enum
  or a list. The rule is about what a `format` member may hold (`formats.md`, #1426).
- **What the author gets:** one place for every type; every type has a name for a record row, a
  type string and a refusal sentence; a shape used twice is written once; types are compared by
  name and narrowing keywords, never by shape (`formats.md`, #1426).
- **What the record sees:** a row stores the format as the source wrote it, a name or a reference
  with its keywords, never a whole schema (`input-kinds.md`, § Text formats, as amended by
  `formats.md`, #1426). The row is part 08's.
- **A name is looked up package-local first, then catalogue, then built-in, and no package format
  may reuse a catalogue or built-in name** (31 part 02 § 6.3).
- **A list of values written as a narrowing of `string` is not added** (`formats.md`, #1426).
- **The union format of an `if` or a `case` is a format file too.** The author writes
  `formats/<id>.json` with `anyOf` at its root, one branch for each format a body returns, and
  the flow node's `format` names it. When every body returns one format, the node names that
  format and no file is needed. The rewriter makes the file for a 31 node with an inline union,
  names it from the node's id, and writes a notice (`open-decisions-proposals.md`, E57;
  `design-rulings.md`, R28; part 01 § 14.1; part 05 § 5.3). Not counted: how many fixture `if`
  or `case` nodes have bodies of different formats. The proposal assumes that a branch of the
  `anyOf` may be a narrowed reference, as anywhere a `$ref` stands.

Two 31 rules have nothing left to govern: "an inline schema carries no layout annotation" and "an
agent's format is never inline" (`formats.md`, #1426).

### 1.2 Who owns which format

| Owner | Formats at 32 | Ruling |
|---|---|---|
| The package-format registry | data: `string`, `number`, `boolean`, `date`; text: `plaintext`, `markdown`; objects: `check_result`, `judgement`; new: `evidence`, `span` | 31 part 02 § 4; `input-kinds.md`, § Text formats; `producers.md`, rounds 2 and 3 |
| The formats catalogue | `concept_list`, `classification`; new: `document`, `image`, `transcript`, `health_findings`, the format the `health_text` detector returns, and `concept_candidates`, the format the SNOMED lookup returns (`design-rulings.md`, R235) | 31 part 02 § 4; `input-kinds.md`, § The file model and § Transcripts; `producers.md`, round 3; `design-rulings.md`, R10 |
| A package | its own formats, one file each in `formats/` | 31 part 02 § 6.1; `formats.md`, #1426 |

- **`markdown_block` and `markdown_inline` are retired with no aliases.** One `markdown` format
  replaces them (§ 1.5) (`input-kinds.md`, § Text formats).
- **`judgement` changes shape:** `{ answer, reason, evidence }`, with `answer` a boolean or `null`
  (`producers.md`, rounds 2 and 8). Its use is part 04's; its `evidence` member is § 1.6.
- **A package may define an enum as a format file.** 31 let a package define only object and array
  formats (31 part 02 § 4). At 32 a one-off enum needs a file, and an enum is a string
  (`formats.md`, #1426; part 01 § 1.1).
- **A package defines no other scalar format.** A package's format file is an object, an array,
  an enum (plain or labelled, nullable or not), or the union file of § 1.1. Any other scalar
  file, such as a nullable number or a bare `string`, is refused, with 31's sentence. A nullable
  number is written as a leaf inside an object format, or the built-in `number` is used on an
  input that is not required (`open-decisions-proposals.md`, E4; 31 part 02 § 4). Not checked:
  whether 31's sentence needs the word "enum" added; that is the sentence review's.
- **The union file is the fourth kind of format file.** Its root is `anyOf` and it has no
  `type`. It is the format an `if` or a `case` names when its bodies return different formats
  (`open-decisions-proposals.md`, E57). It is never an input's format (§ 2.2) and is never sent
  to a model (part 01 § 14.1, the row `anyOf`).
- **A list of `check_result` is a file in each package that has a check loop.** No built-in is
  added. The rewriter makes the file once for a package, and every check loop of the package
  names it. The file has the fixed name `check_results`
  (`open-decisions-proposals.md`, E64; `design-rulings.md`, R81; `formats.md`, #1426;
  part 01 § 10). Not counted: how
  many fixture packages have a check loop.
- **Catalogue and built-in formats carry `title` on the format and on each field, never `""`**
  (`package-questions.md`, P34).
- **The findings format is `health_findings`,** and the health detector's entry is `health_text`
  (`design-rulings.md`, R10).
- **This part names `health_findings` and `span` and does not give their files.** What is ruled
  of them is in part 04 § 4.3: `span` is `{ text, offset, length }`, counted in Unicode code
  points, and a `health_findings` value holds `findings` and `relations`
  (`producers.md`, round 3, "The findings format", and round 6;
  `open-decisions-proposals.md`, E31). **Not written in any part, and no source gives it:** a
  relation's members, the full enum value lists, which members may be `null`, and each field's
  `title`. So the format file cannot be written out yet.
  **Ruled 2026-12-25:** a finding has `span`, `category`, the four assertions, `codes` and
  `sentence_number`, none `null` and `codes` possibly `[]`; `span.text` is `plaintext`. A
  relation has `kind` and `members`, each `{ finding, role }`, with `finding` the 1-based
  position in `findings`, and `role` the service's word in snake_case. The enums are the service's known values in snake_case (36 categories,
  and 5, 3, 2 and 3 values for the four assertions), fixed for the detector's
  pinned model version; a value outside them is an invalid reply. **Changed 2027-01-02
  (R1027):** a relation's `kind` and a member's `role` are open, the service's word in
  snake_case held to the id pattern only: Microsoft's reference lists 37 kinds and lacks one
  the recordings hold, and publishes no list of roles ("21 relation kinds" as first written;
  `detector-lists.md` holds the lists). A text of white space only is not sent to the
  detector and gives empty findings and relations (R1019). The service's `name` and
  `confidenceScore` are not carried; the titles
  are written with the file in slice 2 (`design-rulings.md`, R234).

### 1.3 The dialect

Part 01 § 14.1 lists every keyword. The rules 32 keeps from 31, each unchanged:

- **One JSON Schema 2020-12 dialect that matches strict structured outputs;** a keyword outside it
  is refused at publish (31 part 02 §§ 3 and 3.1).
- **Nullable is written one way:** a type array for a scalar, `anyOf` with a `null` branch for a
  reference or an object, and `null` listed among an enum's values (31 part 02 § 3.2).
- **Every property is in `required`, an optional one is nullable, and every object writes
  `"additionalProperties": false`** (31 part 02 § 3.3).
- **Recursive formats are refused, and strict mode's size limits are checked at publish**
  (31 part 02 § 3.1).
- **A reply is validated against the full format,** including what was not sent
  (31 part 02 § 3.4).

What 32 changes in the dialect:

| Change | Ruling |
|---|---|
| `title` is required at a format file's root and on every field (§ 1.8) | `names.md`, H18 and H19 |
| `x-layout` replaces `x-markdown`, and sits beside the reference, not at a format's root | `input-kinds.md`, § Text formats |
| Beside a `$ref`, a closed list of keywords is allowed besides `title` and `description` (§ 1.4) | `input-kinds.md`, § Text formats |
| `x-evidence` (§ 1.6) and `"x-patientData": false` (§ 1.7) are new | `producers.md`, round 2; `patient-data.md`, ruling 9 |

**The dialect's id at 32 is `urn:consultologist:spec:32:dialect`.** The rewriter rewrites every
format file's `$schema` to it, by rule, with no notice. The step lands in the first plan that
changes the dialect, not in the scaffold. The built-in format ids move to `spec:32` in the same
step (`open-decisions-proposals.md`, E5; `plan-01-scaffold.md`, D6; part 01 § 14.1). Not checked:
which plan is the first to change the dialect; the proposal takes it to be the renames plan,
where `title` becomes required.

**What a model receives.** 31's six steps are kept (31 part 02 § 3.5): each `description` is sent;
every `x-` keyword and `contentMediaType` is stripped; a referenced text format becomes
`{ "type": "string" }`; a labelled enum becomes a plain `enum`; `title`, `$id` and the keywords the
agent's entry lists as rejected are removed; a root that is not an object is sent inside the
engine's envelope. 32 adds three points:

- **The layout reaches the model as words.** `x-layout` is stripped, so the registry holds, for
  each `x-layout` value, the whole description of the narrowed format, and the engine sends that
  as the format's `description` (`input-kinds.md`, § Text formats). The wording is § 1.5.
- **A standard keyword that strict mode accepts goes in the schema as it is** (`input-kinds.md`,
  § Text formats).
- **Anything stripped is recorded as not sent,** and the reply is validated either way
  (`input-kinds.md`, § Text formats).

### 1.4 Narrowing a named format where it is used

A reference to a named format may carry extra keywords beside it. This is standard JSON Schema and
can only add or narrow (`input-kinds.md`, § Text formats). The closed list, with each keyword's
values, is in part 01 § 14.1. The behaviour:

- **The list is closed and checked at publish.** A keyword beside a `$ref` that is not on the
  list is refused. Others are added one at a time, each with a check that it only narrows
  (`input-kinds.md`, § Text formats).
- **Each entry is one of three kinds** (`input-kinds.md`, § Text formats, which gave two;
  `design-rulings.md`, R164, which added `mark`):

  | Kind | Meaning | Entries |
  |---|---|---|
  | distinguishing | the values make different types, so they must match exactly | `x-layout` |
  | restricting | the value makes a narrower type, which fits wherever the wider one is expected and not the reverse | the `media_type` list; `x-evidence` (`producers.md`, round 2) |
  | mark | the value changes nothing about which values fit, in either direction | `"x-patientData": false` (`design-rulings.md`, R164) |

- **`"x-patientData": false` is neither.** It is only a mark: a marked number fits wherever a
  number is expected, and the reverse (`package-questions.md`, P44).
- **Identity is the base name plus the added keywords,** hashed with them applied. Block and
  inline Markdown stay different types, so both of 31's layout checks hold (`input-kinds.md`,
  § Text formats). 31's two comparisons, type equality and full equality, are kept otherwise
  (31 part 02 § 2.3).
- **One registry file holds the closed list:** for each entry its base format, its keyword, its
  kind and its allowed values, and for a keyword of ours the text for each value. A standard
  keyword such as the `media_type` list has no text. The file is versioned with the spec, pinned
  in `lock.json` and covered by the format's hash (`input-kinds.md`, § Text formats). The file
  is `keywords.json`, with members `format`, `keyword`, `kind`, `values` and `descriptions`
  (`design-rulings.md`, R151; part 01 § 1.3).
- **People see the narrowing in braces:** `markdown {block}`, `list<markdown {inline}>`,
  `document {application/pdf}` (`input-kinds.md`, § Text formats). 31's other type strings are
  kept (31 part 02 § 2.4).
- **A type string shows `"x-evidence": "none"` as `{no evidence}`:** `judgement {no evidence}`.
  Every other keyword value is shown as written, as in `finding {quoted}`
  (`design-rulings.md`, R66). The stored value stays `none`; renaming it was offered and not
  taken (`design-rulings.md`, R66).
- **`x-patientData` is not shown in a type string** (`design-rulings.md`, R66). The mark is not
  a type (`package-questions.md`, P44; § 1.7).
- **The Editor's picker chooses the format, then its narrowing.** "Markdown" shows a required
  layout control that starts unset, and "Document" shows the media types as checkboxes. This is
  Editor work for Milestone 41; Milestone 40 fixes the rule (`input-kinds.md`, § Text formats).

A worked example. The renderer accepts inline Markdown; a node returns block Markdown:

```json
{
  "title": "One line",
  "kind": "rendered",
  "description": null,
  "accepts": { "$ref": "markdown", "x-layout": "inline" },
  "format": { "$ref": "markdown", "x-layout": "inline" }
}
```

Publish refuses a template that pipes `node.draft_plan.value`, of format `markdown {block}`, into
this renderer: `x-layout` is distinguishing, so `block` never fits where `inline` is expected. An
input narrowed to `document {application/pdf}` does fit a function parameter declared as a bare
`document`: the `media_type` list is restricting.

### 1.5 Text formats: `plaintext` and one `markdown`

- **Markdown stays the only rich-text type.** No HTML text format is added (`input-kinds.md`,
  § Text formats).
- **`x-layout` is required on every reference to `markdown`,** with the value `block` or
  `inline` and no default. A bare `markdown` is refused. Nodes, macros, renderers, snippets,
  deliverables, inputs and fields write it the same way (`input-kinds.md`, § Text formats).
- **A block text stands on its own lines; an inline text sits inside a line and holds no line
  ending,** whoever wrote it. A reply that holds one is asked again, an input refuses the start
  and a `rendered` node fails (31 part 02 § 5).
- **`string` stays data and a text format stays content.** A nested field is data unless it
  references a text format (31 part 02 §§ 5 and 5.3).
- **Where each layout is refused:**

  | Place | Rule | Ruling |
  |---|---|---|
  | a deliverable's `format` | inline is refused | 31 part 02 § 2.2 |
  | an agent node's `prompt.format` | inline is refused (§ 1.10) | `formats.md`, #1546 |
  | `source.extract.format` | it states `block` itself, never taken from the input | `input-kinds.md`, § Extraction |
  | an input's `format` | inline is refused, as at 31 | 31 part 02 § 8.1; `design-rulings.md`, R6 |

- **The words the model is sent for each layout** (`input-kinds.md`, § Text formats;
  `formats.md`, #1522):

  | Layout | Description sent |
  |---|---|
  | `block` | 31's description of `markdown_block`, unchanged (31 part 02 § 4 gives it) |
  | `inline` | "Markdown text that sits inside a line (emphasis, a link or code), with no block structure. Write it as one line: it holds no line ending, no list and no heading." |

  The inline wording was measured on one model and one task: with 31's wording nearly every reply
  held a line ending and was written as a list, and with the new wording almost none did
  (`formats.md`, #1522). It is measured again when an open-weight model is chosen.

**The Markdown pipeline.** 32 keeps 31's one pipeline everywhere (escaping, `plain()`, previews
and every rendering at delivery), with raw HTML disabled, links written only for `http`, `https`
and `mailto`, and a single line ending not a break (`input-kinds.md`, § Text formats; 31 part 02
§ 5.2). One thing changes:

- **32's pipeline never drops or repeats a line** (`design-rulings.md`, R745, 2026-12-27).
  Measured on Markdig 0.41.3 with grid tables on: a line of only `+` and `-` that begins `+-`,
  followed by a line that does not begin with `|`, makes the next line appear twice; a row
  with more cells than the opening rule loses the extra cell's text. The newest
  Markdig, 1.8.0, cures the first and not the second (measured), so the library stays at 0.41.3
  and a guard compares: a 32 document uses grid tables only when what it renders with
  them equals what it renders without them. R753 compared words. **Replaced 2026-12-27**
  (R857): the guard compares every character that is not white space, outside rule lines and
  cell pipes, and also outside a cell's leading list marker and a trailing hard-break
  backslash (R872; `../plan-38-grid-tables.md` holds the definition). A dropped cell that
  held only a list marker is not seen. Words missed text made only of symbols, such as a cell holding "↑↑" (measured).
  **Replaced 2027-01-02** (R1051 to R1053, after five reads each found documents the
  pattern passed): the guard no longer holds a pattern on the source. It compares the words of
  the two renderings, grid tables on and off, in order; a row with a lone `+` at a column of the
  rule after an empty cell turns grid tables off; `../plan-38-grid-tables.md` holds the
  definition and what was measured. What follows is the history of the pattern.
  **Changed 2026-12-27** (R889): the guard takes a lone `+` at a remembered column out only
  on a line that also holds a rule segment. Under R857's first wording it took such a `+`
  out of both sides, so a row `| K   + Mg  |` lost its `+` and the guard said "safe"; the
  generator behind R857 never drew a lone `+`. Measured with the narrower rule: of 20,000
  generated tables none passes with a lost `+`, and every number measured for R857 holds.
  Not measured: a line with both a rule segment and a lone content `+`. **Measured 2026-12-28** (the fourth read): on such a line, `+ K   + Mg  +-----+` under a three-column rule, the guard passes and the `+` between the two is not shown; by the grid-table syntax that `+` is the corner of an open rule, so the library reads the line as written (all 14 such passes in 30,000 generated tables). The same line begun with `|` trips. **Ruled 2026-12-28** (`design-rulings.md`, R931): the guard gains two rules. It says "not safe" when the rendering with grid tables holds an empty list item, heading or quote (a `+` or `-` that is the whole of a row's first cell was drawn as an empty bullet while the guard passed, about 109 of 15,337 passing tables), and when a line outside every table region begins a rule and is not a full rule (a repeated line and a dropped cell of the same text had cancelled in the count of characters). A dropped cell that held only an image, or only a pipe in a code span, joins R872's accepted cost. Measured on one reader's generators: no real case then passes. Stated costs: a line holding only `#` anywhere in a document, or a stray `+-` line, costs that document its grid tables, and nothing is lost (that cost is ruled to stand, R968). After the switch each change of the guard is a new `plain_conversion` version, and every package is published again (`../plan-38-grid-tables.md`). Not checked: whether the two rules have holes of their own.
  **Ruled 2026-12-27** (R890): `ConsultMarkdown.For(32)` gives 31's pipeline; the grid-table
  pipeline is reached only through the guarded door, the guard itself and tests.
  When the guard trips, the whole document goes without grid tables (R754). A table that
  does not fit the page is drawn stacked (R755), and that holds for every table at 32, pipe
  tables too, and for no older version (R858).
- **32 adds grid tables to the pipeline.** 31's pipeline leaves them out, and the pipeline is
  picked by spec version, so 31's bytes do not change. What 32 must build: the PDF walker drawing
  merged cells and blocks inside a cell, a new version of `plain()`, and goldens for the Web and
  the PDF (`input-kinds.md`, § The converter). The Markdig bundle in `constants.json`, the lock
  that covers it and the PDF walker all change with it (`reconciliation.md`, point 30).
- **Still out:** generic attributes, custom containers and media links, as injection paths;
  mathematics, diagrams, strikethrough, subscript and marked text, as not drawn
  (`input-kinds.md`, § Text formats).

Line endings in stored text are `\r\n` at 32, and the engine sends `\n` to a model
(`quick-rulings.md`, #1465). Part 01 § 1.1 and part 08 hold that rule.

### 1.6 `evidence` and `x-evidence`

`evidence` is a registry format: a list of objects the model writes, each `{ source, quote }`.
`quote` is `plaintext`. A format carries evidence by a member that references it
(`producers.md`, round 2).

- **A format has evidence in one of two ways** (`producers.md`, round 2):

  | The member is written | Meaning | Keyword at the use |
  |---|---|---|
  | `{ "$ref": "evidence" }` | always a list; the format's node is `quoted` | none |
  | `{ "anyOf": [ { "$ref": "evidence" }, { "type": "null" } ] }` | the list or `null`; serves both producers | `x-evidence`, required |

  A format with no evidence member is `generated`.
- **`x-evidence` has two values.** `"none"` restricts the member to `null`, and the node is
  `generated`. `"quoted"` restricts it to the list, and the node is `quoted`
  (`producers.md`, round 2, read with round 10's rename of `grounded` to `quoted`).
- **Such a format without the keyword is refused at its use** (`producers.md`, round 2). For
  `judgement` the migration rewrites each bare use to `"none"`, so no node gains a claim it has
  not shown.
- **The producer and the format agree, both ways.** Publish refuses a `quoted` node whose format,
  as narrowed at its use, has no evidence list, and a `generated` node whose format has one
  (`producers.md`, round 2).
- **An evidence member counts at any depth.** A node is `quoted` when its format has an evidence
  list anywhere inside it, and every quote at every depth is checked (`producers.md`, round 4).
- **`null` and an empty list say different things.** `null` is a node that makes no quoting
  claim, written only under `"none"`. Under `"quoted"` the member is always a list, which may be
  empty: an absence cannot be quoted (`producers.md`, round 2).
- **Why a nullable member and a keyword both.** The dialect requires every member to be written,
  so a value without evidence still writes `null` there. The keyword makes each use say which
  case it is: the model is sent a schema that allows only `null` or only the list, and a later
  node reading `.evidence` knows at publish which it gets (`producers.md`, round 2).
- **The values are strings, not a boolean,** so the list can grow without a second migration
  (`producers.md`, round 2).
- **A `source` names one of the node's reads as `resolve.json` lists them, with no list
  position.** It is sent to the model as a closed list to choose from; the engine searches every
  text leaf of that read for the quote (`producers.md`, round 9). `resolve.json` lists a read as
  its full path, suffix included: `"input.consult_draft.content"`, never `"input.consult_draft"`
  (31 part 07, the `reads` row; `open-decisions-proposals.md`, E9).
  Not checked: how the `reads` list is written at 32, and whether a read of `item.…` or of
  `.items` may be a source.
  **Ruled 2026-12-25:** a `source` is one of the node's reads that holds text from an input, a
  node, a parameter or `item`, spelled as `resolve.json`'s `reads` spells it
  (`input.consult_draft.content`); a snippet or a macro is never a source (`design-rulings.md`,
  R244).
- **In the registry's `evidence` file, `source` is a plain `string`.** The engine sends the
  model that string narrowed to an `enum` of the node's reads that have text, and refuses any
  other reply as invalid. One registry file cannot hold a list that differs for each node
  (`open-decisions-proposals.md`, E9).
- **A source must be a read that has text.** A quoted node may not give, as a quote's source, a
  file it read as `.value` (`package-questions.md`, P43).
- **No keyword sits beside the `evidence` reference itself** in this version
  (`producers.md`, round 2).
- **The other way stays open to an author:** two formats, one with a plain `evidence` member and
  one without, and no keyword (`producers.md`, round 2).

How a quote is matched, what a failed quote does and what the row keeps are parts 04 and 08.

A worked example. `formats/finding.json`:

```json
{
  "$schema": "urn:consultologist:spec:32:dialect",
  "title": "Finding",
  "type": "object",
  "description": "One thing the note says, with the words that say it.",
  "required": ["summary", "evidence"],
  "additionalProperties": false,
  "properties": {
    "summary": { "$ref": "plaintext", "title": "Summary" },
    "evidence": { "anyOf": [ { "$ref": "evidence" }, { "type": "null" } ], "title": "Quotes" }
  }
}
```

Two nodes use it. The first writes `"producer": "generated"` and
`"format": { "$ref": "finding", "x-evidence": "none" }`; its value is:

```json
{ "summary": "The plan continues the present tablets.", "evidence": null }
```

The second writes `"producer": "quoted"` and
`"format": { "$ref": "finding", "x-evidence": "quoted" }`; its value is:

```json
{
  "summary": "The plan continues the present tablets.",
  "evidence": [
    { "source": "input.consult_draft.content", "quote": "continue the present tablets" }
  ]
}
```

A node that writes `"format": "finding"` with no keyword is refused at publish. So is the first
node with `"producer": "quoted"`.

A type string shows the first node's format as `finding {no evidence}` and the second's as
`finding {quoted}` (`design-rulings.md`, R66; § 1.4).

### 1.7 `"x-patientData": false`

Some leaves of a value are kept for the life of the record and the rest are dropped after seven
days. The format decides which.

- **"Kept" means "the value cannot hold free text".** It does not mean the value says nothing
  about the patient: a kept `true` on "is this urgent?" is a fact about a patient
  (`patient-data.md`, ruling 2).
- **Booleans, enums and constants are kept by their type,** for every producer
  (`producers.md`, round 7).
- **A number or date leaf is patient data by default,** and its value is dropped after seven
  days. It is kept for life only where the author marks it `"x-patientData": false`
  (`patient-data.md`, ruling 4; `names.md`, ruling 22).
- **The mark is the author's recorded claim.** Publish does not check it through the node's
  reads, and lists every claim in the publish report (`patient-data.md`, ruling 4).
- **It is written on a leaf in a format file, or in the narrowing where a named format is used,**
  and nowhere else. Only the value `false` exists (`patient-data.md`, ruling 9).
- **A leaf inside an object format is marked in the package's own format file,** on the leaf
  itself: `{ "type": "number", "x-patientData": false }`. A narrowing does not reach inside a
  named format, and a package cannot mark a leaf of a catalogue format
  (`design-rulings.md`, R31).
- **The mark is part of `formatHash` and not of `typeHash`** (`design-rulings.md`, R31).
- **The built-in `check_result` marks `passed` and `total`,** so both stay for life
  (`design-rulings.md`, R32).
- **A list is kept for life only when its elements are a closed type.** A list of objects or of
  text is dropped after seven days, with its hash kept (`design-rulings.md`, R34).
- **It is refused** on a boolean, enum or constant, which are kept already; on a plain `string`
  and every text format; and on the built-in `number` and `date` themselves
  (`patient-data.md`, rulings 3 and 9).
- **It is not a new type** (`package-questions.md`, P44; § 1.4).
- **Inputs follow the same rule.** An input's kept leaves (booleans, enums, and a marked number or
  date) stay on the input's record for life; everything else is dropped after seven days
  (`patient-data.md`, ruling 8).
- **A classifier's question may place a marked leaf** (`package-questions.md`, P9).
- **`resolve.json` says why each leaf is kept:** closed by its type, or claimed by the author.
  History shows a claimed leaf as claimed (`patient-data.md`, ruling 10; `names.md`, ruling 15),
  from Milestone 41; until then the reason is in `resolve.json` (`design-rulings.md`, R25).
- **The 31-to-32 migration writes no mark** (`patient-data.md`, ruling 12).

The ruling rests on a reading of the law that the agent recalled and did not re-read
(`patient-data.md`, "Read and counted").
**Read 2026-12-24** in the law's own text: 45 CFR 164.514(b)(2)(i)(C) and PHIPA s. 4(2) are as
recalled, and PHIPA has no list of identifiers and no safe-harbour rule. The agent's reading,
not legal advice (`../register-sort.md`, "The 16 checks").

A worked example. Part 01 § 14.1 shows the mark on a leaf in a format file
(`"standard_year": { "type": "number", "title": "Year of the standard", "x-patientData": false }`),
which is the form R31 rules for a leaf inside an object.
In a narrowing, on a fictional input that holds a clinic setting and no fact about a patient:

```json
{
  "review_weeks": {
    "title": "Weeks until review",
    "description": ["A clinic setting, the same for every patient."],
    "format": { "$ref": "number", "x-patientData": false },
    "entry": { "required": true, "default": 6 },
    "source": { "channel": null, "extract": null }
  }
}
```

The publish report lists the claim. After seven days the record still holds `6` for this input.
History shows it, and shows it as claimed, from Milestone 41; until then it is in the downloaded
record (`design-rulings.md`, R25). Without the mark the value is dropped after seven days and only
hashes stay.
The notes give no written example of the narrowing form; this one follows ruling 9's words.

### 1.8 `title` on formats and fields

- **Every format file needs `title` at its root,** and **every field inside a format needs the
  `title` keyword.** It is the name a screen shows for the field (`names.md`, H18 and H19).
- **It is a string and may be `""` in a package's format;** a `title` of only spaces is refused
  (`names.md`, H15 and H24). In a catalogue or built-in format it is never `""`
  (`package-questions.md`, P34).
- **A field is a property of an object:** every entry of a `properties` keyword, at any depth,
  including the properties of an object that sits in `items` or in `$defs`. An array's `items`
  schema and a `$defs` entry are not fields and need no `title`. The root of the file needs its
  own `title` as a file (`open-decisions-proposals.md`, E7; `names.md`, H19). Not checked:
  whether `title` is allowed, though not required, on an `items` schema or a `$defs` entry.
- **A field with an empty `title` is shown by its id** (`names.md`, H24).
- **`title` is removed from the format sent to a model,** and it is part of `formatHash` and not
  of `typeHash`, as at 31 (31 part 02 §§ 3.5 and 5.1).
- **`title` stays allowed as an author's own field name** (`names.md`, H17). A field named `title`
  is read after `.value` (`item.value.title`), so it never meets the keyword (part 01 § 18.1).
- **The migration writes `""` wherever no title existed.** It makes up none (`names.md`, H22).

31 required `title` only on the properties of an object input (31 part 02 § 8.1). At 32 the rule
is the same for every format, whoever produces the value.

For example, in this list format the property `heading` needs a `title`, and the `items` schema
needs none (`open-decisions-proposals.md`, E7):

```json
{
  "$schema": "urn:consultologist:spec:32:dialect",
  "title": "Sections",
  "type": "array",
  "items": {
    "type": "object",
    "additionalProperties": false,
    "required": ["heading"],
    "properties": { "heading": { "type": "string", "title": "Heading" } }
  }
}
```

### 1.9 Labelled enums

31's rules are kept (31 part 02 § 9): `enum` for bare values, `oneOf` of `{ const, title }` for
labelled ones; at least two values; values and titles unique; values in snake_case; never both
forms on one field; the raw value is what is stored, compared and recorded; the model is sent a
plain `enum`. A numeric `enum` is still allowed on a number or an integer (31 part 02 § 3.1).

- **The chosen title is read after `.value`:** `input.<id>.value.title`, `node.<id>.value.title`,
  `item.value.kind.title`. 31's `input.<id>.title` and `node.<id>.title` go, and are refused at
  publish (`names.md`, H32 and H33).
- **An enum that was inline at 31 is a format file at 32** (`formats.md`, #1426). Part 01 § 14.1
  shows `formats/visit_kind.json`.
- **On the Create page a labelled enum is a select that shows each value's `title`,** and a plain
  enum a select that shows each bare value (31 part 02 § 8.1).

A worked example, with the `visit_kind` format of part 01. The input holds `"follow_up"`. A
condition reads `{ "===": [ { "var": "input.visit_kind.value" }, "follow_up" ] }`, and a template
writes `{{ input.visit_kind.value.title }}`, which gives "Follow-up". The record holds
`follow_up`.

### 1.10 A prompt's own format

- **Every agent node says whether its prompt is plain text or Markdown,** in `prompt.format`,
  required and with no default (`formats.md`, #1546; `names.md`, G4).
- **A Markdown prompt is always block Markdown,** written
  `{ "$ref": "markdown", "x-layout": "block" }`. `inline` is refused (`formats.md`, #1546).
- **A prompt accepts snippets and parts of any text format,** with nothing escaped or converted:
  the model reads the source text either way. A part follows its prompt's format
  (`formats.md`, #1546).
- **What the member drives:** the line-ending warning and the hard-break rule on Markdown
  prompts, and the Editor's choice of editor in Milestone 41 (`formats.md`, #1546).
- **The migration writes `plaintext` on every node** (`formats.md`, #1546). The prompt's bytes
  still change at 32, through numbered markers, the marker sentence and line endings.

For example, a node whose body is written with headings and lists for the model writes
`"prompt": { "format": { "$ref": "markdown", "x-layout": "block" }, … }`, and publish then warns
where a line of that body ends in a single line ending that a Markdown reader would join.

### 1.11 The join of descriptions

A field that references a text format sends the model that text format's description first, then
its own (31 part 02 § 3.5). For a `markdown` field the first is the registry's text for its
`x-layout` value (§ 1.5).

- **The two are joined with a newline,** as at 31. A space was measured against it and nothing
  favoured the space (`formats.md`, #1522).
- **Limits of the measurement:** one model, the closed-weight stand-in; one task. It is measured
  again when an open-weight model is chosen (`formats.md`, #1522).

For example, a field written
`{ "$ref": "markdown", "x-layout": "inline", "title": "Opening line", "description": "One
sentence that says why the patient came." }` is sent as a string whose description is the inline
wording of § 1.5, a newline, then "One sentence that says why the patient came."

## 2. Inputs

Part 01 § 5 gives the declaration: `title`, `description`, `format`, `entry { required, default }`
and `source { channel, extract { format, ocr } }`. Inputs stay an object keyed by id in the
manifest, in Create page order, and are read like nodes (31 part 02 § 8).

### 2.1 The kinds

| Kind | At 32 | Ruling |
|---|---|---|
| documents | PDF and DOCX, as file values of the `document` format. Legacy `.doc` and macro-enabled files are refused | `input-kinds.md`, § The kinds |
| images | JPEG and PNG, as file values of the `image` format, for agents that take images. Embedding in deliverables comes later | `input-kinds.md`, § The kinds |
| spreadsheets | a door into array-of-objects inputs: CSV and XLSX, with no new format (§ 5) | `input-kinds.md`, § The kinds |
| transcripts | a `transcript` format, a list of turns (§ 4) | `input-kinds.md`, § Transcripts |
| audio and video | no audio or video input type. Audio fills a `transcript` input when speech-to-text is set up (§ 2.7). Whether a recording becomes an upload is #1566, in a later milestone | `input-kinds.md`, § The kinds; `package-questions.md`, P18; `design-rulings.md`, R9 |
| email | the mailbox stays the only door (§ 6.3) | `input-kinds.md`, § The kinds |
| DICOM | out of scope, with a refusal sentence | `input-kinds.md`, § The kinds |
| archives | refused, with a refusal sentence | `input-kinds.md`, § The kinds |
| FHIR, HL7 v2, CDA | moved out of Milestone 40 | `input-kinds.md`, § The kinds |

The refusal sentences for audio, email, DICOM and archives are not written yet
(`input-kinds.md`, § The kinds).

### 2.2 Which formats an input may take

- **Any named format may be an input's, except a top-level `anyOf` and inline Markdown,** as at
  31 (31 part 02 § 8.1; `design-rulings.md`, R6).
- **The format picks the widget.** 31's table is kept for the formats 31 had: a single-line field
  for `string`, a select for an enum, a number field, a checkbox or three choices for a boolean,
  a date picker, a text area for `plaintext`, a rich-text editor for block Markdown that stores
  Markdown, a field group for an object, repeating rows for an array (31 part 02 § 8.1).
- **An object's fields are labelled by their `title`** (§ 1.8).
- **Not ruled:** the Create page's widgets for a `document`, an `image` and a `transcript` input.
  They are left to the slice's plan (`input-kinds.md`, § Open). Create refuses an input it has no
  widget for, and a document-only input makes a satellite say the workflow needs the web app
  (`reconciliation.md`, point 32).
  **Ruled 2026-12-24:** the widgets stay with Milestone 41 (`design-rulings.md`, R183).

### 2.3 The file model

- **A file is a value, by reference only.** It is never inline base64 (`input-kinds.md`, § The
  file model).
- **Two catalogue formats, `document` and `image`.** Each is a closed object of `media_type`,
  `size` and `sha256`, with the accepted media types as an `enum` on `media_type`
  (`input-kinds.md`, § The file model). The field is `media_type`, by the case rule
  (`design-rulings.md`, R8).
- **The catalogue's lists are the registered names of the four kinds the notes name**
  (`open-decisions-proposals.md`, E11; `input-kinds.md`, § The kinds):

  ```json
  { "document": ["application/pdf",
                 "application/vnd.openxmlformats-officedocument.wordprocessingml.document"],
    "image": ["image/jpeg", "image/png"] }
  ```

  Not checked: what strings the intake code's byte check reports; only the DOCX and PDF strings
  were found in `src/`.
- **TIFF is not an `image` value.** It is taken only as a scan for extraction, on a text input
  with `ocr: true`, where the value is the extracted text and no file value exists
  (`open-decisions-proposals.md`, E11; `package-questions.md`, P18; § 2.7).
- **An input narrows the media types beside the reference.** Publish checks that the list is a
  subset of the catalogue's (`input-kinds.md`, § The file model):

  ```json
  { "$ref": "document", "properties": { "media_type": { "enum": ["application/pdf"] } } }
  ```

- **The template decides what a prompt gets, by the read it places.** `.value` sends the file as
  a message part; `.content` sends its text (`input-kinds.md`, § The file model).
- **Outside a prompt, a `.value` read of a file gives the file's value:** the closed object
  `{ media_type, size, sha256 }`, and nothing more. A rule or a template reads its members as
  it reads any object's (`input.referral_letter.value.media_type`). Only a prompt turns
  `.value` into the file itself. A `rendered` node and a deliverable never hold the file's
  bytes or its text; the text is `.content`, and only where `source.extract` is set
  (`open-decisions-proposals.md`, E12; `input-kinds.md`, § The file model). Not checked: what
  31 does when a template prints a whole object with no renderer; the same rule would apply to
  `{{ input.x.value }}` of a file outside a prompt.
- **Publish refuses a file part when the node's agent does not declare that media type**
  (`input-kinds.md`, § The file model). How an agent's entry declares the media types it accepts
  is left to the slice's plan (`input-kinds.md`, § Open).
  **Ruled 2026-12-24:** an agent entry gains `mediaTypes`, a list, always written, `[]` for text
  only; the five starting agents write `[]` (`design-rulings.md`, R183).
- **A file's text is its `.content`,** and it exists only where `source.extract` is set. A file
  input with `"extract": null` has only `.value`, and publish refuses a `.content` read of it
  (`input-kinds.md`, § Extraction).
- **Stripping at intake.** An image loses its EXIF data. The record keeps both hashes, as
  uploaded and as stored, and the value's `sha256` is the stored one. A document is kept as
  uploaded, and the spec states which hidden content is not removed: tracked changes, comments
  and properties (`input-kinds.md`, § The file model).
- **Retention.** File bytes are stored with the job's retained text and deleted after 7 days.
  A file whose job is refused at its start is deleted in the request that refuses it, with a
  daily sweep behind that (`design-rulings.md`, R162; part 08 § 7.5). What the converter, the
  OCR service and speech-to-text keep of a file is in part 04 § 3.3 (R160).
  They are never in telemetry. The hash is kept permanently (`input-kinds.md`, § The file model).
- **No 31 package changes meaning** (`input-kinds.md`, § The file model).

A worked example. A fictional input that takes one PDF and is sent to a model as a file:

```json
{
  "referral_letter": {
    "title": "Referral letter",
    "description": ["The letter as a PDF."],
    "format": { "$ref": "document", "properties": { "media_type": { "enum": ["application/pdf"] } } },
    "entry": { "required": true, "default": null },
    "source": { "channel": null, "extract": null }
  }
}
```

Its value in a run:

```json
{ "media_type": "application/pdf", "size": 48213,
  "sha256": "0000000000000000000000000000000000000000000000000000000000000000" }
```

A prompt that places `{{ input.referral_letter.value }}` sends the PDF as a message part. A
template that reads `input.referral_letter.content` is refused at publish, because `extract` is
`null`. A DOCX sent to this input is refused, because the input's list holds PDF only.

### 2.4 `entry`: `required` and `default`

- **`required` says whether the user must supply the input.** One that is not required reads
  `null` when left blank, for `.value`, `.content` and a chosen title alike (31 part 02 § 8).
- **`default` is a prefill.** Create shows it already filled in, and the clinician can change or
  clear it. What is submitted is what is recorded; a cleared field is blank and reads `null`
  (`input-kinds.md`, § The input declaration).
- **Publish checks that the default fits the input's format** (`input-kinds.md`, § The input
  declaration).
- **The engine does not apply it, with one exception.** A caller that omits an input gets `null`.
  At the email door, which cannot ask, a required input that is left out and has a `default`
  takes the default, and the record says the door applied it (`package-questions.md`, P10;
  § 6.3).
- **A `document` or `image` input is refused a `default`** (`package-questions.md`, P19).
- **A list of `document` or of `image` is refused a `default` too,** an empty list included, as
  a single file input is (`open-decisions-proposals.md`, E13; `input-kinds.md`, § Arrays and
  limits). Not checked: why P19 was ruled, so whether an empty-list default was meant to be
  refused too.
- **The default is served on `WorkflowPackages/Current`,** so a satellite can prefill too
  (`input-kinds.md`, § The input declaration).
- **The record says when a value is the default.** The input's header entry gains a flag saying
  the submitted value equals the package's default. The engine computes it; Create does not
  report whether a field was touched (`input-kinds.md`, § The input declaration).
- **The flag is written only for an input whose value is itself kept for life**
  (`design-rulings.md`, R109). The header is kept for life and the default is in the public
  package, so the flag would otherwise state a dropped value for life. An unmarked number or
  date input with a default gets no flag (§ 1.7).
- **A per-run macro choice is a required boolean with a default.** 31's optional booleans are
  rewritten by the migration, and the macros' conditions become plain reads. The default is
  `false` where the macro's `if` was `=== true` and `true` where it was `!== false`
  (`input-kinds.md`, § The input declaration; `migration-round.md`, A11).
- **How the rewriter tells a macro choice.** An input is a macro choice when it is an optional
  `boolean`, a macro's or macro folder's `if` reads it, and every read of it in the package is
  `=== true`, or every read is `!== false`. The comparison is replaced by the bare read; inside
  an `and` only that term changes. A snippet's `if` that reads it in the same form is rewritten
  the same way. Any other optional boolean stays optional with `"default": null`, with a notice
  where a macro reads it in another form (`open-decisions-proposals.md`, E82; part 09). R65
  rules that a bare read of a required boolean is a condition (part 03 § 7); no 32 checker
  exists yet to try it on.

A worked example. `include_follow_up` in part 01 § 4 is `"format": "boolean"` with
`"entry": { "required": true, "default": false }`. On Create the clinician sees the choice set to
"no" and may change it. The macro's `if` is the plain read
`{ "var": "input.include_follow_up.value" }`. If the clinician leaves it, the job records `false`
and the header says the value equals the default: a boolean's value is kept for life, so the
flag is written (`design-rulings.md`, R109). A direct caller that leaves the input out is
refused at the start, since it is required. An email that leaves it out runs with `false`, and
the record says the door applied the default.

### 2.5 `source.channel`

Part 01 § 5.2 has the table of values. The behaviour:

- **`channel` keeps its name and gains no values for files:** a file's kind is said by its format
  (`input-kinds.md`, § The input declaration).
- **`ambient_note` is only a label.** It marks an uploaded file as an ambient scribe's note, on
  the submitter's word. The file is read like any document, and no routing depends on it.
  Nothing changes at 32 but the spelling (`package-questions.md`, P11 and "Read first" of
  round C). It may sit on a text input or on a list of a text format, as at 31
  (31 part 02 § 8.3; `design-rulings.md`, R7).
- **`email_body` names the input that takes an email's body:** at most one in a package, only on
  a text input. A package with none takes no body, and the body is dropped
  (`package-questions.md`, P13).
- **The rewriter writes `"channel": "email_body"` on the input whose id is `consult_draft`,**
  when that input is a text input and its channel is `null`. Where it is not a text input, or
  holds another channel, it writes no channel and a notice that the package no longer takes an
  email's body (`open-decisions-proposals.md`, E83; `migration-round.md`, A11). Not checked:
  all 25 fixtures have an input `consult_draft` with `channel: null`; in `test/general` it is a
  list, which P13's "text input" does not clearly cover, so that one gets the notice.
- **`form` is unchanged:** the input is filled from a form response, on an object with at least
  one property (31 part 02 § 8.3).
- **`transcript` and `image` are gone.** A transcript is an input whose format is `transcript`
  (§ 4), and 31's `channel: image` door becomes `source.extract` with `ocr: true`
  (`input-kinds.md`, § Transcripts and § Extraction).
- **The migration writes `"channel": null` on both.** An input it makes a `transcript` input
  gets `"extract": { "format": "transcript", "ocr": false }`. A text input that had
  `channel: image` gets the input's own format with `"ocr": true`, or its element's format where
  the input is a list (`design-rulings.md`, R5 and R112).
  The steps are part 09's.

### 2.6 `source.extract`

Extraction is explicit: a member of the input, not a node kind, and not something the engine does
unasked (`input-kinds.md`, § Extraction).

- **`extract` is always written.** `null` means no extraction. A file input with
  `"extract": null` has only `.value` (`input-kinds.md`, § Extraction).
- **`extract` decides one thing: whether the input takes a document.** A list of a text format
  takes typed text and earlier runs' deliverables with or without it, as at 31, and takes
  documents only with it. An earlier run's deliverable is text already and needs no extraction
  (`open-decisions-proposals.md`, E14; 31 part 02 § 8.2; § 2.8). Not checked: how Create's
  picker offers earlier runs today, in the code.
- **`format` names the input's own format, except that a list input names its element's
  format, and a transcript names itself** (`design-rulings.md`, R112; `package-questions.md`,
  P15 and P16). A transcript is a list of turns and still writes `"format": "transcript"`. A
  rows input is a list input: the input `lab_results`, of format `lab_rows`, writes
  `"format": "lab_row"` (§ 5).
- **Where the input's value is the file itself, `format` names the text format its `.content`
  is given in:** `plaintext` or block Markdown on a `document`, `plaintext` only on an `image`
  (`input-kinds.md`, § Extraction; `design-rulings.md`, R3).
- **`ocr` says what the input accepts.** `true` takes scans and images of text. `false` refuses a
  file that has no text layer. It has no default. How the engine reads a page is its own choice,
  recorded on the row (`package-questions.md`, P17; `input-kinds.md`, § Extraction).
- **`ocr` must be `false` where no page is read** (`package-questions.md`, P15).
- **`ocr` must be `true` on an `image` input that sets `extract`.** `false` is refused at
  publish, since it would refuse every file: an image never has a text layer
  (`open-decisions-proposals.md`, E13; `package-questions.md`, P17).
- **A text input takes a document only when it has an `extract`.** 31's implicit extraction
  becomes this member (`input-kinds.md`, § Extraction).

What it means for each kind of input:

| Input | `extract.format` | `ocr` | What a file gives | Ruling |
|---|---|---|---|---|
| `plaintext` | `plaintext` | `true` or `false` | the file's text as `.content` and `.value` | `input-kinds.md`, § Extraction; `package-questions.md`, P15 |
| block Markdown | `{ "$ref": "markdown", "x-layout": "block" }` | `true` or `false` | Markdown from the converter (§ 3). A `.content` read of it stands alone on its line | `input-kinds.md`, § Extraction |
| a list of a text format | the element's format | `true` or `false` | each element is typed text, a document or an earlier run's deliverable, in the order sent | `package-questions.md`, P16; `input-kinds.md`, § Arrays and limits |
| `transcript` | `transcript`: it names itself, though its value is a list | `false` | the turns (§ 4) | `package-questions.md`, P15; `design-rulings.md`, R112 |
| a list of rows | the element's format, one row's: `lab_row` for the input `lab_results`, whose format is `lab_rows` | `false`, since no page is read | the rows of a CSV or XLSX file (§ 5) | `design-rulings.md`, R112; `input-kinds.md`, § The spreadsheet door |
| `document` | `plaintext`, or `{ "$ref": "markdown", "x-layout": "block" }` | `true` or `false` | the file's text as `.content`, beside `.value` | `input-kinds.md`, § Extraction; `design-rulings.md`, R3 |
| `image` | `plaintext` | `true`; `false` is refused at publish | its OCR text as `.content`, beside `.value` | `input-kinds.md`, § Extraction; `design-rulings.md`, R3; `open-decisions-proposals.md`, E13 |

No row is needed for inline Markdown: an input may not be inline Markdown (§ 2.2), so P16's
clause that refuses it an `extract` has nothing to act on (`design-rulings.md`, R6).

The table has no row for a list of `document` or of `image` (§ 2.8) that sets `extract`, and no
source decides one. P16 says a list names its element's format. R3 says an input whose value is
the file names the text format of its `.content`. No note gives a read path for one element's
`.content`. R112 states the rule for a list input and does not name this case. So what
`extract.format` holds on such a list, and how its text is read, is not ruled.

For example, the `referral_letter` input of § 2.3 has `"extract": null` there. It gives its
text as block Markdown, beside the file, when its `source` is written this way instead:

```json
{
  "channel": null,
  "extract": { "format": { "$ref": "markdown", "x-layout": "block" }, "ocr": false }
}
```

A template may then read `input.referral_letter.content`, and `.value` still sends the PDF.

- **The step runs once, at the start of the job, before any node.** An unreadable or
  password-protected file refuses the job early (`input-kinds.md`, § Extraction).
- **Publish warns when `extract` is set and `.content` is never read** (`input-kinds.md`,
  § Extraction).
- **The step has its own record row, tied to the input,** in place of 31's list of extraction
  steps in the header. The engine records `producer: "extracted"` on it; the author writes
  nothing more. One value covers every way of reading a file, and the row says how: the method,
  the converter and its version, and the service's model version (`input-kinds.md`, § Extraction;
  `producers.md`, round 1).
- **The row holds confidence when a service read the file:** the mean and the lowest word
  confidence per page, and `null` when the engine's own code did. 31's per-account gate on mean
  confidence carries over (`producers.md`, round 1).
- **An extraction is `reproducible: true` by rule.** If the converter slice's check over days
  shows the document service varies under one version, the owner is asked again
  (`package-questions.md`, P27). The check started on 2026-12-22 and its later days are still
  to run (`design-rulings.md`, R89; § 8.3).
- **A package cannot read the producer of an extraction** in this version (`producers.md`,
  round 1).
- **An input is model-derived when it accepts OCR (`"ocr": true`), is a transcript, or its
  extraction gives Markdown** (`design-rulings.md`, R110, which widens R50). Audio can fill a
  transcript. For Markdown a PDF's headings, tables and reading order come from the document
  service even when its characters come from the text layer (§ 3.1).
- **An input whose extraction gives `plaintext` with `"ocr": false`, and that is not a
  transcript, is not model-derived.** Its text layer is copied, not recognised
  (`design-rulings.md`, R50 and R110).
- **The flag is worked out at publish.** It follows what the input accepts, not what one job
  sent: an input with `"ocr": true`, or with a Markdown extraction, is model-derived also on a
  job that sent typed text (`design-rulings.md`, R50 and R110).
- **An author's `expect.reads: { "model": false }` then refuses a package that reads such an
  input** (`design-rulings.md`, R50; part 01 § 6.4). Not checked: what 31 records for an input
  with `channel: image`.
- **Every migrated text input is model-derived.** The migration writes `"ocr": true` on every
  text input (part 09 § 4.4, step 33a), so a `computed` node that reads one directly is
  recorded `dependsOn.model: true`. An author who wants `false` writes `"ocr": false` on that
  input (`design-rulings.md`, R62); where its extraction gives Markdown the input stays
  model-derived all the same (`design-rulings.md`, R110). Agent nodes are model-derived
  already; choices, numbers and dates are not text inputs (`design-rulings.md`, R62). R110
  changes no fixture: every migrated text input is model-derived already. No `computed` node in the fixtures reads a text input directly. Counted 2026-12-23: none in the 22 fixtures that publish at 31; the three that do not publish were not counted (`design-rulings.md`, "The facts left uncounted").
- **Typed inputs and extracted documents are converted to `\r\n` on arrival**
  (`quick-rulings.md`, #1465, point 5). The line endings of extracted documents were not measured.
  A lone `\r` in them is converted; in a package file it is refused, as at 31
  (`open-decisions-proposals.md`, E19; part 01 § 1.1).
  **Measured 2026-12-24** on two fictional files: Document Intelligence and Content
  Understanding return `\n` only (`../register-sort.md`, "The 16 checks").
- **A package test pins the extraction.** It gives the extracted text, the rows or the turns, and
  the run uses them exactly as written. A test that supplies a file with no pinned text is
  refused, so tests never run OCR (`input-kinds.md`, § Extraction; `package-questions.md`, P21).

A worked example. Two fictional inputs, and the format file the second needs:

```json
{
  "consult_draft": {
    "title": "Consult draft",
    "description": null,
    "format": { "$ref": "markdown", "x-layout": "block" },
    "entry": { "required": true, "default": null },
    "source": {
      "channel": null,
      "extract": { "format": { "$ref": "markdown", "x-layout": "block" }, "ocr": false }
    }
  },
  "earlier_notes": {
    "title": "Earlier notes",
    "description": null,
    "format": "note_list",
    "entry": { "required": false, "default": null },
    "source": {
      "channel": null,
      "extract": { "format": { "$ref": "markdown", "x-layout": "block" }, "ocr": true }
    }
  }
}
```

`formats/note_list.json`:

```json
{
  "$schema": "urn:consultologist:spec:32:dialect",
  "title": "Notes",
  "type": "array",
  "items": { "$ref": "markdown", "x-layout": "block" }
}
```

A clinician may type into `consult_draft` or give it a DOCX or a PDF with a text layer. A scanned
PDF is refused there, because `ocr` is `false`. `earlier_notes` takes several items, each typed,
a document, a scan or an earlier run's deliverable. Each file has its own extraction row.
`earlier_notes` accepts OCR, so it is model-derived, and a node that reads it has
`dependsOn.model` as `true`. `consult_draft` is model-derived too, although its `ocr` is
`false`: its extraction gives Markdown, and the document service gives a PDF's structure
(`design-rulings.md`, R110). Were the input itself `plaintext`, with `"ocr": false`,
it would not be: `extract.format` names the input's own format, so a Markdown input cannot
write a `plaintext` extract (`design-rulings.md`, R50 and R112).

### 2.7 The file kinds beyond the kinds table

The code accepts four file kinds that the kinds table does not name. Each is ruled
(`package-questions.md`, P18), and the ruling on audio is confirmed: audio fills a `transcript`
input, and there is still no audio input type (`design-rulings.md`, R9):

| File | Accepted |
|---|---|
| a plain-text file | on a text input, or a list of a text format, that sets `extract` |
| TIFF | as a scan, where `ocr` is `true` |
| HTML | on the same inputs, for a plain-text extraction; refused for Markdown |
| audio | fills a `transcript` input, when speech-to-text is set up |

Not checked: whether anyone uses them, and whether the Markdown service takes TIFF
(`package-questions.md`, P18).
**Checked 2026-12-24:** both document services took one fictional TIFF, and Microsoft's pages
list it; whether anyone uses the extra kinds still needs the production store
(`../register-sort.md`, "The 16 checks").

- **A plain-text or an HTML file is never a `document` value.** P18 says a plain-text file is
  accepted "wherever `extract` is set". A `document` input sets `extract` too, but its file must
  be one of the catalogue's media types, and those are PDF and DOCX only (§ 2.3;
  `open-decisions-proposals.md`, E11, which is later than P18). So the two rows hold where the
  input's value is the extracted text, as the TIFF row does.

- **TIFF is never a file value.** It is not among the `image` format's media types (§ 2.3). It
  is taken only as a scan on a text input with `ocr: true`, where the value is the extracted
  text (`open-decisions-proposals.md`, E11).

- **A text input refuses a transcript file at 32,** with a sentence pointing to a `transcript`
  input (`input-kinds.md`, § Transcripts).
- **The extractor picks a file's kind from its bytes,** as today (`package-questions.md`, "Read
  first" of round C).

### 2.8 Arrays and limits

- **An input may be a list of `document` or of `image`,** and every element is a file. The list
  is a format file, since a format is always named (`input-kinds.md`, § Arrays and limits).
- **A text-format list with `extract` takes typed text, documents and earlier runs'
  deliverables,** in the order sent (`input-kinds.md`, § Arrays and limits). An element from an
  earlier run's deliverable starts out model-derived (31 part 02 § 8.2).
- **A text-format list with `"extract": null` still takes typed text and earlier runs'
  deliverables,** as at 31. It takes no document (`open-decisions-proposals.md`, E14; § 2.6).
- **A list of `document` or of `image` is refused a `default`,** an empty list included
  (`open-decisions-proposals.md`, E13; § 2.4).
- **A deliverable released after a block is offered as a previous-run input from its release
  on,** not while blocked (`package-questions.md`, P41).
- **No array mixes file values with typed rows** (`input-kinds.md`, § Arrays and limits).
- **An absent optional list stays distinct from an empty one** (`quick-rulings.md`, #1533).
- **File limits are engine limits:** size, count, pages and image dimensions. They are configured
  per deployment and recorded in the job header beside 31's ten, each with a refusal sentence. A
  package cannot raise them (`input-kinds.md`, § Arrays and limits).
  **Not ruled:** the numbers. They are set when the slice is planned, from what uploads look
  like today.
  **Ruled 2026-12-24:** the limits start at today's numbers: 10 MB a file, 20 MB a job, 256
  files an input, 100 pages. The image dimension limit has no number today and waits for the
  document service's own limit (`design-rulings.md`, R183).

### 2.9 The locale

- **An account locale is added, as the run fact `run.locale`.** It covers formatting only: month
  and day names, and date and number formats. Comparisons, `matches` and hashing stay invariant
  (`input-kinds.md`, § The locale).
  **Ruled 2026-12-24:** the locale is a plan of its own in slice 1, after the converter; it
  makes `run.locale` required in a test, and step 60a is built in it (`design-rulings.md`,
  R210).
  **Ruled 2026-12-25:** the locale does not reach the SNOMED lookup: in Milestone 40 the lookup
  is English on every account, and a French lookup waits for a Canadian Edition on the server
  and an entry of its own (`design-rulings.md`, R229).
- **No silent default.** A package that uses locale-dependent formatting on an account with no
  locale set is refused at the start, as for the time zone (`input-kinds.md`, § The locale).
- **A package may fix its own locale in the manifest,** and that wins over the account's
  (`input-kinds.md`, § The locale). The member is `locale`: one of the supported locales as a
  string, or `null`. `null` means the package fixes none, and the account's locale applies
  (`open-decisions-proposals.md`, E2; part 01 § 4).
- **The supported locales are a closed list,** `en-CA` and `fr-CA` at first, with golden
  outputs for each locale (`input-kinds.md`, § The locale). Each locale's names and patterns are
  two data files in the contract, from which the engine builds its culture; the output does not
  depend on the machine's ICU, and `lock.json` gains no member for the locale (R424, R431).
- **A job from email has no locale of its own:** the locale is an account setting
  (`package-questions.md`, "Not questions after all").
- **The migration writes `"locale": "en-CA"`** in a migrated package's manifest
  (`migration-round.md`, A11; `open-decisions-proposals.md`, E2).

For example, a package with no locale of its own formats a date by a month name. On an account
set to `fr-CA` the month name is written in French; on an account with no locale the job is
refused at its start. A rule and a template may read `run.locale`, and only a template's
formatting built-ins follow the locale (`design-rulings.md`, R55; part 03 § 8; part 06 § 2.6).

## 3. The converter

The converter turns a document into Markdown. It changes what a document uploaded to a block
Markdown input yields, and needs no file model (`input-kinds.md`, § The converter). It arrives
with 32 as a new definition of `effectiveInputHash`; the number is the plan's to fix. A 31
package keeps "extracted text, as at 30" (`input-kinds.md`, § The converter).

### 3.1 Which route a file takes

| File, and the extraction's format | Route | Ruling |
|---|---|---|
| DOCX, to Markdown | the engine's own code, reading the file with the Open XML SDK | `input-kinds.md`, § The converter |
| PDF with a text layer, to Markdown | the service gives the structure; the characters come from the PDF's own text layer (§ 3.3) | `input-kinds.md`, § The converter; `package-questions.md`, P23 |
| a scan or an image, to Markdown | the service | `input-kinds.md`, § The converter |
| PDF with a text layer, to `plaintext` | parsed locally, as today | `input-kinds.md`, § The converter |
| a scan or an image, to `plaintext` | `prebuilt-read`, as today | `input-kinds.md`, § The converter |

- **The service is Content Understanding in Canada Central.** The engine builds the Markdown from
  its structured result; the service's own Markdown is not used. That is the only route where the
  engine escapes the text and draws merged cells itself. The result is recorded with the
  service's dated version and marked best effort. The higher price is accepted
  (`input-kinds.md`, § The converter).
  **Ruled 2026-12-24:** the engine writes `processingLocation=geography` on every converter
  request, and a request is never sent without it. The service's default is `global`, which lets
  data be processed in any Azure data centre. Measured: `geography` is accepted on the Canada
  Central resource and `dataZone` is refused there (`design-rulings.md`, R204).
  **Read 2026-12-24:** the OCR route has no such setting. Document Intelligence processes and
  stores in the region of its resource, by Microsoft's page, so that route's guarantee is the
  resource's region (`design-rulings.md`, the note after R211). **Read 2026-12-24 by the
  other agent:** production's OCR endpoint is the Document Intelligence resource in Canada
  Central (`design-rulings.md`, "Two reads of production").
- **`plaintext` does not pay for structure** (`input-kinds.md`, § The converter).
- **An input whose extraction gives Markdown is model-derived,** whatever its `ocr`: on the
  second row the headings, tables and reading order come from the service even though the
  characters come from the text layer (`design-rulings.md`, R110; § 2.6).
- **DOCX conversion reads everything, the equation included, with no HTML step.** List numbering
  and heading styles are the engine's to resolve. It is pinned by golden files
  (`input-kinds.md`, § The converter).
- **The service or an off-the-shelf component is preferred over custom code.** Own code was
  chosen for DOCX because neither library measured keeps tables and no service keeps a DOCX's
  lists (`input-kinds.md`, § The converter; `layout-model.md`, the measuring half).
- **Extraction runs at job start in code shared with the older versions,** so the converter
  branches by spec version there (`reconciliation.md`, point 29).

### 3.2 What the Markdown holds

| In the document | In the Markdown | Ruling |
|---|---|---|
| a heading | a heading. From the service, the level is taken as the service gives it, until the slice's check says otherwise | `input-kinds.md`, § The converter |
| a list in a DOCX | a real list | `input-kinds.md`, § The converter |
| a list in a PDF or a scan | kept as read: one paragraph per item, with the marker as read (`·`, `o`, `1.`) as text | `input-kinds.md`, § The converter |
| a table with no spans | a pipe table | `input-kinds.md`, § The converter |
| a table with spans | a grid table | `input-kinds.md`, § The converter |
| a table with no span, where a cell holds a list, more than one paragraph or a table | a grid table; a table inside a cell is written inside that cell by the same rule | `design-rulings.md`, R299 |
| page headers, footers, page numbers, page breaks | dropped; the extraction's row says how many | `input-kinds.md`, § The converter |
| a figure | a Markdig figure block: the text detected inside it in the block, its caption as the block's caption, without the picture | `input-kinds.md`, § The converter |
| a formula | kept as the characters written. In a DOCX: on one line, a fraction as `(a+b)/2`, a superscript with `^`, a subscript with `_`, a root as `√(…)`, any other construct as its characters in order | `input-kinds.md`, § The converter; `design-rulings.md`, R270 |
| bold, italic in a DOCX | `**…**`, `*…*` | `design-rulings.md`, R267 |
| underline, strikethrough, highlight, colour in a DOCX | the text, with no mark | R267 |
| a link in a DOCX | a Markdown link for `http`, `https` and `mailto`; any other link, its text only | R267 |
| a footnote or an endnote in a DOCX | a Markdown footnote, numbered in the order of the text | R267 |
| a picture in a DOCX | a figure block holding its alt text and its caption; no text is read from the picture | R267 |
| a text box in a DOCX | its paragraphs, once, at the place it is anchored: straight after the paragraph that holds its anchor, never inside it | R267, R293 |
| a picture in a DOCX, inline or floating: its place | its figure block straight after the paragraph that holds it or its anchor | R293 |
| a content control in a DOCX | the text it shows; a check box as `☒` or `☐`, written by the engine from the box's state in the file and not copied from the character the file shows (R300); nothing for a control still showing its placeholder | R294 |
| a line break inside a paragraph of a DOCX | a hard line break | R267 |
| tracked changes in a DOCX | insertions kept, deletions left out, as the file's final view; the row counts both | R268 |
| comments in a DOCX | left out; the row counts them | R269 |

- **The row counts figures and formulas,** as it counts dropped headers (`input-kinds.md`, § The
  converter).
- **The engine has no rule of its own that rebuilds a list from a PDF.** A packaged tool is
  preferred over a custom one; choosing one, which would replace the PDF converter, is #1565, in
  a later milestone. A rule of the engine's own would add structure the page did not state, so
  its result would be `computed`, not `extracted` (`layout-model.md`, "Lists from a PDF or a
  scan").
- **Showing a formula's characters stays a choice** if a later version adds mathematics to the
  pipeline: from a scan, the characters are the OCR model's reading of an image
  (`layout-model.md`, "What the owner has decided around it").

A worked example. A fictional one-page DOCX holds a level 2 heading "Plan", a numbered list of
two items, and a table of two columns with no merged cells. Sent to `consult_draft` of § 2.6, its
`.content` is:

```text
## Plan

1. Continue the present tablets.
2. Review in six weeks.

| Test | Result |
|---|---|
| Sodium | 140 |
| Potassium | 4.1 |
```

The same page printed to PDF and sent to the same input gives the heading at the level the service
reports and the same table, but the list arrives as two paragraphs, each starting with its marker
(`1.`, `2.`) kept as text and not as a list. A page number at the foot is dropped, and the row
counts it. If the table had a merged cell it would be a grid table. The exact bytes are pinned by
the slice's golden files, not by this example.

**Heading levels from the service (ruled 2026-12-25).** A heading's level is read from the
`#` marks in the service's Markdown at the paragraph's span, never guessed from the text
(`design-rulings.md`, R379). The level the service gives is kept (R385, R402). **A level
after page one is not reliable:** measured on eight fictional files, 3 of 12 headings came
back with the wrong level, all after page one (`../converter-recordings/README.md`). The
words of a heading were right in every case.

### 3.3 Characters from the PDF's text layer

The measurement of 2026-12-01 found that on a digital PDF the service read some characters by OCR:
a square root sign came back as `V` (`layout-model.md`, the measuring half, step two).

- **When a PDF has a text layer, the engine compares the service's text with it and records on
  the extraction's row how many characters differ** (`package-questions.md`, P22).
- **The converter takes its characters from the PDF's own text layer and its structure from the
  service** (`package-questions.md`, P23). The service gives each paragraph and cell its position
  on the page, and the two are matched by position.
- **This rests on a measurement not yet made.** The converter slice measures that the matching by
  position holds (tables, two columns, words split across lines) and how often the texts differ
  on fictional documents. If the matching proves unreliable, P22 stays and a packaged converter
  (#1565) becomes the fix (`package-questions.md`, P23).
- **Measured 2026-12-25** on eight fictional PDFs (`../textlayer-measurement.md`): a word of the
  text layer belongs to the service's element whose box holds the word's centre, and every one
  of 947 words fell in exactly one paragraph and one line. The service's own text differed in
  five files, three times in a way that changes the meaning. Not measured: real PDFs.
- **How the words are put together** (`design-rulings.md`, R302 to R305):
  - **Order.** Inside a paragraph, words are ordered by the service's line, then left to right.
  - **Joining.** Text-layer words that fall inside one word of the service are joined with no
    space; all others with one space.
  - **A stretch the service calls a formula** takes its characters from the text layer too, in
    reading order, and the row counts one formula. The service's LaTeX is not used.
  - **A word broken at a line's end is left as the page has it,** hyphen and space, and is not
    rejoined. The engine cannot tell a broken word from a real hyphen at a line's end, and both
    the service and the text layer keep the break.
- **`textLayerDiffers` stays one number** (R306). It is rarely 0: typographic quotes, dashes and
  ligatures alone gave 30 of 264 characters on one file with nothing misread. It is for
  information, and is not a sign of a bad reading, since the note's characters come from the
  text layer.
- **It is custom code,** accepted against the owner's usual preference: the alternative is a
  correct document reaching a model with a wrong character (`package-questions.md`, P23).
- **Not checked:** whether the measured PDF's own text layer held the right character
  (`package-questions.md`, "Read for the owner's question on P17").

What the clinician sees is the Markdown. What the record sees is the count of differing
characters on the extraction's row.

### 3.4 What is measured and what is not

Measured, on fictional files (`layout-model.md`, the measuring half):

- One hand-written DOCX through two libraries: each gave the same bytes on each run; neither kept
  tables; neither kept a formula.
- One DOCX, one PDF and one scan-like image through the layout model and Content Understanding,
  both in Canada Central: each repeat within one hour gave the same bytes; no service wrote a
  list; Content Understanding's structured result marked every heading of the PDF and gave cells
  with their spans.

Not measured or not checked; each is a check for the converter slice unless marked otherwise:

- **The prices,** on the pricing page for the engine's region.
- **Whether the output holds over days** or across a service update. The output is hashed, and
  the `reproducible: true` of an extraction rests on it (`package-questions.md`, P27). The
  check over days started on 2026-12-22; day one gave identical results in two runs, and later
  days are still to run (`design-rulings.md`, R89; § 8.3). A service update is not covered.
- **Heading levels on scans.** A level 3 came back as 5.
- **What `processingLocation: geography` means** for a Canada Central resource.
  **Ruled 2026-12-24:** the engine writes it on every converter request; measured, it is
  accepted on the Canada Central resource (`design-rulings.md`, R204). What Microsoft counts as
  that resource's geography was not read.
- **The matching by position** of § 3.3, and how often the service's text differs from a text
  layer.
- **Real files.** One fictional document of each kind was used. A file saved by Word has tracked
  changes, text boxes, content controls, lists numbered through styles and nested tables; those
  are for the slice's fixtures (`layout-model.md`, "Limits of this step").
- **The same bytes across machines or library versions** (`layout-model.md`, step one).
- **Whether the Markdown service takes TIFF** (`package-questions.md`, P18).
  **Checked 2026-12-24:** both document services took one fictional TIFF, and Microsoft's pages
  list it; whether anyone uses the extra kinds still needs the production store
  (`../register-sort.md`, "The 16 checks").

## 4. Transcripts

- **A transcript is its own format, `transcript`, in the catalogue: a list of turns**
  (`input-kinds.md`, § Transcripts). Each turn has four members, always written, and takes no
  others:

  | Member | Type | Meaning |
  |---|---|---|
  | `speaker` | string or `null` | the label in the file: a WebVTT voice tag, a `Name:` prefix, or the service's "Speaker 1" |
  | `text` | `plaintext` | what was said, with the file's tags and inline timestamps removed |
  | `start_ms`, `end_ms` | integer or `null` | whole milliseconds from the start of the recording |

  The two names follow the case rule (`design-rulings.md`, R8).
- **Turns, not cues, by today's rule.** Consecutive cues of one speaker merge, and unlabelled cues
  break at the end of a sentence. A turn starts at its first cue's start and ends at its last
  cue's end (`input-kinds.md`, § Transcripts).
- **Times are whole milliseconds:** exact, hashed the same everywhere, and a rule can subtract
  them (`input-kinds.md`, § Transcripts).
- **The engine no longer flattens when it reads the file.** A `.vtt` or `.srt` file, or the
  speech-to-text result, fills a `transcript` input directly (`input-kinds.md`, § Transcripts).
- **An author who wants the flattened text asks for it in a `computed` node,** with a new
  operation, `transcript_text(x)`, returning `plaintext`: one `Speaker: text` line per turn, with
  `\r\n` between turns, as every stored text (`design-rulings.md`, R14;
  `input-kinds.md`, § Transcripts).
- **The name stays `transcript_text`** (`open-decisions-proposals.md`, E10).
- **On a `null` transcript it gives `null`; on an empty list of turns it gives `""`.** A turn
  whose `speaker` is `null` is written as its text alone, with no prefix and no colon
  (`open-decisions-proposals.md`, E10). Not ruled before the proposal: the empty list; `""` is
  the proposal's reading.
- **It is an ordinary operation,** allowed wherever a `plaintext` operand is accepted, not only
  in a `computed` node. It is a custom operation, so it has a version (`1.0.0`), is pinned in
  `lock.json` and is listed in `requires.operations` when used (`open-decisions-proposals.md`,
  E10; part 03 § 4.5).
- **Text pasted into a `transcript` input is accepted** and read line by line: each line is a
  turn, a `Name:` prefix becomes the speaker, and the times are `null`. Its origin is `typed`,
  with no extraction row (`input-kinds.md`, § Transcripts).
- **A transcript file has an extraction row,** `extracted` and `reproducible: true`, with the
  method "read from the file", the parser and its version (`producers.md`, round 1).
- **The switch-gated speech-to-text path is kept as it is,** and its row is `extracted`
  (`input-kinds.md`, § Transcripts; `producers.md`, round 1).
- **A `transcript` input is model-derived,** since audio can fill it. The flag follows what the
  input accepts, so it holds also on a job that sent a `.vtt` file or pasted text
  (`design-rulings.md`, R50 and R110; § 2.6).
- **A text input refuses a transcript file,** with a sentence pointing to a `transcript` input
  (`input-kinds.md`, § Transcripts).

Reading the files (`input-kinds.md`, "Reading the files"):

- **The library libse reads the container** and gives the cues and their times. The engine keeps
  its own rule for the speaker, the cleaning and the turns.
- **A check beside it refuses a file as corrupt,** so that speech is never dropped or mislabelled
  silently. It refuses when the library returns fewer cues than the file has timing lines, when
  a cue has a negative time, or when a cue's text holds a blank line.
- **Two known differences from 31 are accepted.** A spoken `&lt;b&gt;` is decoded before the
  engine strips tags, so it is removed as a tag where 31 keeps the characters. Cue settings are
  written into the text in a form the engine's cleaning already removes, so nothing shows.
- **The flattened text is pinned by new goldens,** which may differ from 31's.
- **The choice rests on the engine's transcript fixtures and three more files** written for the
  measurement, run as a throwaway script.

A worked example. The input is `visit_recording` of part 01 § 5.3. A fictional `.vtt` file holds
two cues by one speaker and one by another. The input's value:

```json
[
  { "speaker": "Dr A. Sample", "text": "How have you been since the last visit? Any dizziness?",
    "start_ms": 4200, "end_ms": 9100 },
  { "speaker": "Patient", "text": "Much better, and no dizziness.", "start_ms": 9400,
    "end_ms": 12000 }
]
```

A `computed` node with the expression
`{ "transcript_text": [ { "var": "input.visit_recording.value" } ] }` and the format `plaintext`
gives:

```text
Dr A. Sample: How have you been since the last visit? Any dizziness?
Patient: Much better, and no dizziness.
```

The times are numbers, so a rule
can subtract them; how a rule reaches one turn of the list is part 03's.

## 5. The spreadsheet door

A CSV or XLSX file fills an array-of-objects input (`input-kinds.md`, § The spreadsheet door).

- **It is opened by `source.extract`,** so it is explicit too. `format` names the element's
  format, one row's, and `ocr` is `false` (`package-questions.md`, P15; `design-rulings.md`,
  R112; § 2.6).
- **Header cells match the properties' `title`s exactly,** after trimming.
- **An unknown column refuses the file,** and so does a missing column whose property is not
  nullable.
- **An empty cell is `null`.**
- **For a labelled choice the cell holds the choice's `title`,** not its stored value
  (`design-rulings.md`, R113; § 1.9).
- **A cell that does not fit its property refuses the whole file,** not only its row. The
  sentence names the row and the column and never quotes the cell (`design-rulings.md`, R113).
- **Left to slice 1's plan:** the forms of numbers and dates a cell may hold
  (`design-rulings.md`, R113). The example's `140` and `4.1` are read as numbers; which other
  forms are taken is not ruled.
- **An XLSX file with more than one sheet is refused.** A formula gives its stored value and is
  never evaluated.
- **CSV is UTF-8 only,** RFC 4180.
- **No new format is added:** the input is an ordinary list of objects, which a clinician can
  also type as rows (`input-kinds.md`, § The kinds; 31 part 02 § 8.1).

- **A property whose `title` is `""` is matched by its id,** the property's name in the format.
  The header cell must equal the id exactly, after trimming. This is the name Create shows for
  that field, so the header a clinician copies from the screen matches
  (`open-decisions-proposals.md`, E15; `names.md`, H24; § 1.8).
- **Publish refuses a format on a rows input where two properties would match the same header:**
  two equal `title`s, or one's `title` equal to another's id (`open-decisions-proposals.md`,
  E15, added on acceptance).

A worked example. `formats/lab_row.json`:

```json
{
  "$schema": "urn:consultologist:spec:32:dialect",
  "title": "Lab result",
  "type": "object",
  "required": ["test", "result", "comment"],
  "additionalProperties": false,
  "properties": {
    "test": { "type": "string", "title": "Test" },
    "result": { "type": "number", "title": "Result" },
    "comment": { "type": ["string", "null"], "title": "Comment" }
  }
}
```

`formats/lab_rows.json`:

```json
{
  "$schema": "urn:consultologist:spec:32:dialect",
  "title": "Lab results",
  "type": "array",
  "items": { "$ref": "lab_row" }
}
```

The input:

```json
{
  "lab_results": {
    "title": "Lab results",
    "description": ["Type the rows, or upload a CSV or XLSX file."],
    "format": "lab_rows",
    "entry": { "required": false, "default": null },
    "source": { "channel": null, "extract": { "format": "lab_row", "ocr": false } }
  }
}
```

A fictional CSV file:

```text
Test,Result,Comment
Sodium,140,
Potassium,4.1,repeat in a week
```

gives the value:

```json
[
  { "test": "Sodium", "result": 140, "comment": null },
  { "test": "Potassium", "result": 4.1, "comment": "repeat in a week" }
]
```

A file with a fourth column "Units" is refused, and so is a file with no "Result" column. A file
with no "Comment" column is accepted, since that property is nullable. A file whose second row
holds `high` under "Result" is refused whole: the sentence names row 2 and the column "Result"
and does not write `high` (`design-rulings.md`, R113).

## 6. How each door fills inputs

### 6.1 Create

- **Create draws each input from its format** and shows each `default` filled in (§§ 2.2 and
  2.4).
- **Create must send every required input.** A required input that is not supplied refuses the
  job at its start, with a sentence naming the input (`package-questions.md`, P10 and "Read
  first" of round C).
- **A blank optional input is sent as `null`** (31 part 02 § 8).
- **Macro choices arrive as inputs,** required booleans with a default (§ 2.4).

### 6.2 Direct callers and satellites

- **A direct caller must send every required input,** as Create does. The engine applies no
  default for it (`package-questions.md`, P10).
- **A caller that omits an optional input gets `null`** (`input-kinds.md`, § The input
  declaration).
- **The default is served on `WorkflowPackages/Current`,** so a satellite can prefill
  (`input-kinds.md`, § The input declaration).
- **The response changes by addition only at 32,** as at 31, since it is the only contract of
  the Copilot agent and the Zoom app (31 part 02 § 12). `Label` is filled from `title`,
  `Format` carries the narrowed format, and new members for the default, `entry` and
  `extract` are named as the manifest names them. Slice 1's plan lists them
  (`design-rulings.md`, R152).

### 6.3 Email

The mailbox stays the only email door (`input-kinds.md`, § The kinds). At 31 email fills inputs
by name, then by position (`package-questions.md`, "Read first" of round C). At 32:

| What arrives | What happens | Ruling |
|---|---|---|
| the body | it fills the one input whose `source.channel` is `email_body`. A package with none takes no body, and the body is dropped | `package-questions.md`, P13 |
| an attachment whose name matches an input | it fills that input | `package-questions.md`, P14; `design-rulings.md`, R54 |
| attachments named after a list input, with a number: `prior_notes-1.pdf`, `prior_notes-2.docx` | they fill that list input, in the order of their numbers | `design-rulings.md`, R111 |
| the body, and an attachment named after the `email_body` input | the file fills the input; the file wins over the body | `design-rulings.md`, R111 |
| two attachments that name the same single input | the whole message is refused | `design-rulings.md`, R111 |
| an attachment that matches no input | the whole message is refused, and the sender is told the count and each file's kind, never its name | `package-questions.md`, P14; `design-rulings.md`, R54 and R96 |
| a required input left out, with a `default` | it takes the default, and the record says the door applied it | `package-questions.md`, P10 |
| a required input left out, with no `default` | the job is refused at its start, and the sender is told | `package-questions.md`, P10 |

- **A file fills the input whose id equals the file's name before its extension.** Case is
  ignored (`design-rulings.md`, R54). So `Referral_Letter.PDF` fills `referral_letter`, and
  `referral letter.pdf` matches no input. R54 said "nothing else changed"; R111 amends that by
  keeping two of today's rules, below.
- **Numbered files fill a list input in order.** `prior_notes-1.pdf` and `prior_notes-2.docx`
  fill the list input `prior_notes`, the first file first (`design-rulings.md`, R111).
- **A file named after an input wins over the email's body for that input**
  (`design-rulings.md`, R111).
- **Two files that name the same single input refuse the message** (`design-rulings.md`,
  R111). Not ruled: what the sender is told then.
- **The two kept rules were read by the reviewer in the intake code;** the agent did not open
  it (`design-rulings.md`, R111).
- **One file that matches no input refuses the whole message,** not only that file. The sender
  is told which attachment by its kind and the count (`design-rulings.md`, R54 and R96).
- **The answer never writes a file's name,** in the reply or in the record: the name is the
  sender's text and can hold a patient's name. It always says how many attachments matched no
  input and each one's kind ("a PDF", "an image"), and lists the input names the package
  accepts. It adds the attachment's position ("the second one") only if slice 1's plan finds
  that the mail service gives attachments in the sender's order (`design-rulings.md`, R96).
  **Not checked:** that order.
  **Read 2026-12-24:** Microsoft Graph's pages say nothing on the order, so the position is
  never said (`../register-sort.md`, "The 16 checks").
- **Every input kind is matched the same way:** a text, `document`, `image`, `transcript` or
  rows input (`design-rulings.md`, R54). A list input also takes numbered files
  (`design-rulings.md`, R111).
- **The rule that the body fills the input named `consult_draft` is removed**
  (`package-questions.md`, P12). The rewriter writes `"channel": "email_body"` on a migrated
  package's text input `consult_draft`, so the sender sees no change
  (`open-decisions-proposals.md`, E83; § 2.5).
- **The rule that one unnamed attachment fills the first free input is removed,** as
  position-based (`package-questions.md`, P14). Not counted: how often senders attach unnamed
  files today (`design-rulings.md`, R54).
- **An account setting for the body's input was considered and not chosen:** it would hold an
  input id from a package that can change (`package-questions.md`, P13).
- **A dropped body and a refused file are not kept by the engine, and are still in the
  mailbox.** The message stays in the intake mailbox with its body and every attachment,
  accepted or refused: for one to eight days, by the mailbox's retention policy on every
  folder (`docs/CONFIGURATION.md`). It was 30 days until 2026-12-23, when the owner set the
  tag to one day and made deletion final, with no engine work (`design-rulings.md`, R101,
  R121 and R122; part 07 §§ 5.2 and 11). The mailbox was read by the owner, not the agent.
- **Email sends no macro choices,** so each one takes its default under P10
  (`package-questions.md`, "Read first" of round C, and P10).

A worked example. A fictional package has three inputs: `consult_draft`, a block Markdown input
with `"channel": "email_body"`; `referral_letter`, the PDF input of § 2.3; and
`include_follow_up`, a required boolean with the default `false`. An email arrives with a body
and one attachment, `referral_letter.pdf`. The body fills `consult_draft`, the attachment fills
`referral_letter`, and `include_follow_up` takes `false`; the record says the door applied that
default. The name before the extension, `referral_letter`, equals the input's id; an attachment
named `Referral_Letter.PDF` would fill the same input, since case is ignored. A second email
carries a body and two attachments, `referral_letter.pdf` and `scan0001.pdf`. `scan0001` equals
no input's id, so the whole message is refused and no job starts. The sender is told that one
attachment, a PDF, matched no input, and is given the input names the package accepts. The
answer does not write `scan0001.pdf` or any other file's name, in the reply or in the record
(`design-rulings.md`, R54 as narrowed by R96).

Suppose the package also has `prior_notes`, a list of block Markdown with an `extract`. A third
email carries `prior_notes-1.pdf` and `prior_notes-2.docx`: they fill `prior_notes` as its
first and second elements. A fourth email carries a body and `consult_draft.docx`: the file
fills `consult_draft` and the body does not. A fifth carries `referral_letter.pdf` twice, once
as `Referral_Letter.pdf`: both name the single input `referral_letter`, so the message is
refused (`design-rulings.md`, R111).

### 6.4 Forms

- **A form response fills only an input whose channel is `form`.** At 31 it never starts a job by
  itself: it is held for the picker on Create (`package-questions.md`, "Read first" of round C).
  No ruling changes this for 32.
- **The origin of a form-filled input is `form_response`,** holding the form's id and the
  response's id. There is no `field` member: a form fills an input by the input's own id
  (`package-questions.md`, P36; `quick-rulings.md`, #1542).
- **Forms send no macro choices** (`package-questions.md`, "Read first" of round C).

## 7. Changes from 31

| Topic | 31 | 32 | Ruling |
|---|---|---|---|
| A `format` member | a name or an inline schema | a name, or a named format narrowed; an inline schema is refused | `formats.md`, #1426 |
| A one-off enum, a list of X | written inline | a format file each | `formats.md`, #1426 |
| A package's formats | object and array formats only | also an enum, which is a string; no other scalar file | `formats.md`, #1426; part 01 § 1.1; `open-decisions-proposals.md`, E4 |
| The dialect's id | `urn:consultologist:spec:31:dialect` | `urn:consultologist:spec:32:dialect` in every format file, written by the rewriter | `open-decisions-proposals.md`, E5 |
| The union format of an `if` or `case` | written in the node's `format` | a format file with `anyOf` at its root | `open-decisions-proposals.md`, E57 |
| A list of `check_result` | written inline on each check loop | the package's format file `check_results` | `open-decisions-proposals.md`, E64; `design-rulings.md`, R81 |
| Beside a `$ref` | `title` and `description` only | also the closed list: `x-layout`, the `media_type` list, `x-evidence`, `"x-patientData": false` | `input-kinds.md`, § Text formats |
| A type string | braces for a list of values | also braces for a narrowing: `markdown {block}`, `finding {quoted}`, `judgement {no evidence}`; `x-patientData` is not shown | `input-kinds.md`, § Text formats; `design-rulings.md`, R66 |
| Markdown | `markdown_block`, `markdown_inline` | `{ "$ref": "markdown", "x-layout": "block" }` and `… "inline"`; a bare `markdown` is refused | `input-kinds.md`, § Text formats |
| The layout keyword | `x-markdown`, at a format's root | `x-layout`, beside the reference | `input-kinds.md`, § Text formats |
| The inline layout's description | 31's wording | the new wording of § 1.5 | `formats.md`, #1522 |
| The Markdown pipeline | thirteen extensions, no grid tables | the same, with grid tables | `input-kinds.md`, § The converter |
| Built-in formats | no `evidence`, no `span` | both added | `producers.md`, rounds 2 and 3 |
| `judgement` | `{ answer: boolean, reason }` | `{ answer: boolean or null, reason, evidence }`, narrowed with `x-evidence` at each use | `producers.md`, rounds 2 and 8 |
| Catalogue formats | no file or transcript format | `document`, `image`, `transcript`, `health_findings`, `concept_candidates`; their fields are snake_case (`media_type`, `start_ms`, `end_ms`) | `input-kinds.md`; `design-rulings.md`, R8, R10 and R235 |
| A number or date leaf | dropped after seven days | the same, unless marked `"x-patientData": false`; the mark is in `formatHash`, not in `typeHash` | `patient-data.md`, ruling 4; `design-rulings.md`, R31 |
| `check_result`'s `passed` and `total` | kept for life | kept for life, by the mark on both | `design-rulings.md`, R32 |
| `title` in a format | required on an object input's properties | required on every format file and every field; may be `""` in a package | `names.md`, H18 and H19 |
| A labelled enum's title | `input.<id>.title` | `input.<id>.value.title` | `names.md`, H32 |
| An agent node's prompt | no format of its own | `prompt.format`, required | `formats.md`, #1546 |
| An input's members | `label`, `required`, `channel` | `title`, `entry.required`, `source.channel` | `names.md`, H8 and H11 |
| An input's default | none | `entry.default`, a prefill | `input-kinds.md`, § The input declaration |
| Extraction | implicit on any text input | `source.extract { format, ocr }`, or `null`; `format` names the input's own format, a list's element's format, or `transcript`; on a file input it names the text format of `.content` | `input-kinds.md`, § Extraction; `design-rulings.md`, R3 and R112 |
| Extraction in the record | a list of steps in the header | one row for each step, `extracted` | `input-kinds.md`, § Extraction; `producers.md`, round 1 |
| `channel` values | `transcript`, `image`, `ambient-note`, `form`, `null` | `ambient_note`, `email_body`, `form`, `null` | `package-questions.md`, P11 and P13 |
| A document sent to a Markdown input | its extracted text, as at 30 | Markdown from the converter | `input-kinds.md`, § The converter |
| A PDF's characters | from the parser or OCR | from its own text layer, with the difference recorded | `package-questions.md`, P22 and P23 |
| A file as a value | none | `document` and `image`, by reference | `input-kinds.md`, § The file model |
| A transcript file | flattened to `Speaker: text` lines on a text input | fills a `transcript` input as turns; a text input refuses it | `input-kinds.md`, § Transcripts |
| Reading `.vtt` and `.srt` | the engine's own readers | libse, with a check for a corrupt file | `input-kinds.md`, "Reading the files" |
| A spreadsheet | not accepted | fills a list of rows through `extract`; a labelled choice's cell holds its `title`; a cell that does not fit refuses the file | `input-kinds.md`, § The spreadsheet door; `design-rulings.md`, R113 |
| A per-run macro choice | an optional boolean, read as `=== true` or `!== false` | a required boolean with a default | `input-kinds.md`, § The input declaration |
| The locale | invariant only | `run.locale`, and `locale` in the manifest | `input-kinds.md`, § The locale; `open-decisions-proposals.md`, E2 |
| An email's body | fills the input named `consult_draft` | fills the input whose channel is `email_body`; the rewriter writes that channel on a text input `consult_draft` | `package-questions.md`, P12 and P13; `open-decisions-proposals.md`, E83 |
| An unnamed attachment | fills the first free input | refuses the whole message, and the sender is told the count and each file's kind, never its name | `package-questions.md`, P14; `design-rulings.md`, R54 and R96 |
| Matching an attachment to an input | by name, then by position | the file's name before its extension equals the input's id, with case ignored | `design-rulings.md`, R54 |
| Numbered files for a list input, a named file against the body, two files for one single input | filled in order; the file wins; the message is refused | unchanged: the three rules are kept | `design-rulings.md`, R111 |
| A required input left out of an email | the job is refused | it takes its `default` if it has one | `package-questions.md`, P10 |
| A form-filled input's origin | `typed` | `form_response` | `package-questions.md`, P36 |
| Line endings of an input's text | `\n` | `\r\n` | `quick-rulings.md`, #1465 |

## 8. Not ruled, and left to the plans

### 8.1 Gaps

1. **Answered:** a package may define an enum file and no other scalar format
   (`open-decisions-proposals.md`, E4; § 1.2).
2. **Answered, in part:** the dialect's id at 32 is `urn:consultologist:spec:32:dialect`
   (`open-decisions-proposals.md`, E5; § 1.3). **Ruled:** the registry file of the closed
   list is `keywords.json` (`design-rulings.md`, R151; part 01 § 1.3). Also not said: what the registry's
   `markdown` format file itself holds, since "there is no bare `markdown` whose own description
   could be sent".
3. **Answered:** a field is a property of an object, at any depth; an array's `items` schema and
   an entry of `$defs` are not fields (`open-decisions-proposals.md`, E7; § 1.8).
4. **Ruled:** a type string shows `"x-evidence": "none"` as `{no evidence}` and every other
   keyword value as written; `x-patientData` is not shown (`design-rulings.md`, R66; § 1.4).
5. **Answered:** the `evidence` format's `source` is stored as a plain `string`, narrowed to an
   `enum` of the node's reads when it is sent (`open-decisions-proposals.md`, E9; § 1.6).
6. **Answered:** the name stays `transcript_text`; its other rules are in § 4
   (`open-decisions-proposals.md`, E10; § 4).
7. **Answered:** the media types are the four registered names in § 2.3, and TIFF is not an
   `image` value (`open-decisions-proposals.md`, E11; §§ 2.3 and 2.7).
8. **Answered:** outside a prompt a `.value` read of a file gives the closed object
   `{ media_type, size, sha256 }` (`open-decisions-proposals.md`, E12; § 2.3).
9. **Answered:** `ocr` must be `true` on an `image` input that sets `extract`, and a list of
   `document` or `image` is refused a `default` (`open-decisions-proposals.md`, E13; §§ 2.4 and
   2.6).
10. **Answered:** a text-format list with `"extract": null` still takes an earlier run's
    deliverable (`open-decisions-proposals.md`, E14; §§ 2.6 and 2.8).
11. **Answered:** a property whose `title` is `""` is matched by its id, and publish refuses two
    properties that would match one header (`open-decisions-proposals.md`, E15; § 5).
12. **Ruled:** `WorkflowPackages/Current` changes by addition only at 32; slice 1's plan lists
    the new members (`design-rulings.md`, R152; § 6.2).
13. **Ruled:** a file fills the input whose id equals the file's name before its extension, with
    case ignored; one file that matches no input refuses the whole message; every input kind is
    matched the same way (`design-rulings.md`, R54; § 6.3).
14. **The converter's element-by-element output for a DOCX** (links, footnotes, emphasis, a
    picture, text boxes, tracked changes): the notes say it "reads everything" and is pinned by
    golden files, and list no mapping. What "the characters written" are for a DOCX equation is
    not said (§ 3.2). **Ruled 2026-12-25** (`design-rulings.md`, R267 to R270; § 3.2). Still the
    plan's: a floating picture, nested lists, merged cells, content controls, and the names of
    the row's counts of insertions, deletions and comments.
15. **Ruled:** numbered files fill a list input in order, a file named after an input wins over
    the body, and two files for one single input refuse the message (`design-rulings.md`, R111;
    § 6.3).
16. **Ruled:** `extract.format` names the input's own format, except that a list input names its
    element's format and a transcript names itself (`design-rulings.md`, R112; § 2.6). A list
    of `document` or of `image` that sets `extract` is still not ruled (§ 2.6).
17. **Ruled:** a labelled choice's cell holds the choice's `title`, and a cell that does not fit
    refuses the whole file, in a sentence that names the row and the column and never quotes
    the cell (`design-rulings.md`, R113; § 5). The forms of numbers and dates are left to
    slice 1's plan (§ 8.4).
18. **What the sender is told** when two files name the same single input (§ 6.3).

### 8.2 Places where two notes disagree and no later ruling resolves it

None is left. The four of the first draft are ruled: `extract.format` on a file input
(`design-rulings.md`, R3), inline Markdown on an input (R6), the field names of the new
catalogue formats (R8) and audio (R9). P15 against P16 on a list input's `extract.format`,
found by the independent review, is ruled too (R112).

No disagreement with part 01 was found for this topic.

### 8.3 Rulings that rest on something not measured or not checked

- **The converter** (§ 3.4): the prices, the output over days, heading levels on scans, the
  processing location, real Word files and real scans.
- **Characters from the text layer** (P23): the matching by position is not measured, and the
  ruling says what follows if it fails.
- **Extraction as `reproducible: true`** (P27): rests on the check over days, which is not
  finished. The check started on 2026-12-22, outside the repository
  (`design-rulings.md`, R89). Day one: two fictional files (a PDF with a text layer and a PNG
  of drawn letters), each with `prebuilt-read` and with `prebuilt-layout` and Markdown output,
  at api-version `2024-11-30`. Two runs twenty seconds apart gave the same four results. That
  is one day and says nothing yet about variation over days; later days are still to run, on
  the days a session is open. **Not checked:** that the Document Intelligence resource used
  (the one in Canada Central) is the one the engine uses; a scanned page from a real scanner;
  a DOCX (`design-rulings.md`, "R89, day one"). **Corrected the same day:** the design's
  Markdown route is Content Understanding, so the check gained a second part,
  `prebuilt-layout` at API `2025-11-01`; two runs nine seconds apart gave the same
  structured result for both files. Not checked for it: the processing location the call
  used (`design-rulings.md`, "R89, corrected the same day").
- **The four extra file kinds** (P18): whether anyone uses them; whether the service takes TIFF.
  **Checked 2026-12-24:** both document services took one fictional TIFF, and Microsoft's pages
  list it; whether anyone uses the extra kinds still needs the production store
  (`../register-sort.md`, "The 16 checks").
- **Unnamed attachments refused** (P14; `design-rulings.md`, R54): how often they are sent was
  not counted.
- **A model-derived input** (`design-rulings.md`, R50 and R110): what 31 records for an input
  with `channel: image` was not checked.
- **The email door's two kept rules** (`design-rulings.md`, R111): read by the reviewer in the
  intake code; the agent did not open it.
- **Every migrated text input is model-derived** (`design-rulings.md`, R62; § 2.6): counted on
  2026-12-23: no `computed` node in the 22 fixtures that publish reads a text input directly.
- **The join and the inline wording** (#1522): one model, the closed-weight stand-in, and one
  task.
- **The choice of libse:** the engine's fixtures and three more files.
- **The patient-data mark:** the law was recalled by the agent and not re-read.
  **Read 2026-12-24** in the law's own text: 45 CFR 164.514(b)(2)(i)(C) and PHIPA s. 4(2) are as
  recalled, and PHIPA has no list of identifiers and no safe-harbour rule. The agent's reading,
  not legal advice (`../register-sort.md`, "The 16 checks").
- **Line endings of extracted documents** were not measured (`quick-rulings.md`, #1465).
  **Measured 2026-12-24** on two fictional files: Document Intelligence and Content
  Understanding return `\n` only (`../register-sort.md`, "The 16 checks").
- **The read at `input.<id>.value.title`** (H32): no fixture has the old read; the live packages
  were not read.
- **The three field names `media_type`, `start_ms` and `end_ms`** (R8): whether anything reads
  the camelCase names today was not checked (`design-rulings.md`, "Not checked").
  **Searched 2026-12-24:** none of the three is a data field in `src`, `external` or the
  fixtures; the production packages were not read (`../register-sort.md`, "The 16 checks").

### 8.4 Left to a slice's plan

**Ruled since this list was written (2026-12-24, `design-rulings.md`):** which slice builds the
narrowing mechanism (R182); how an agent declares its media types, and the limits' starting
numbers and names (R183 and R206); the number of the new `effectiveInputHash` definition
(R203); the extraction row (R181 and R205); how an input's kept values sit on its record
(R179); and where an extraction's pinned text sits in a test (R184). The entries below keep
their first wording.

- **Which slice builds the narrowing mechanism.** #1545 is listed in slice 2, and slice 1 uses it
  for the `media_type` lists and `extract.format`; settled when the converter plan is written
  (`triage.md`).
- **The publish sentences** for an inline schema and for a bare `markdown`; the migration's
  naming notices, and its handling of one shape used by several inputs; how "always named" reads
  with a function's formats (`formats.md`, "Left to the plan").
- **The refusal sentences** for audio, email, DICOM and archives; for a transcript file on a text
  input; for an unnamed attachment; and for each file limit (`input-kinds.md`).
- **The Create page's widgets for files, how an agent declares the media types it accepts, and
  the limits' numbers** (`input-kinds.md`, § Open).
- **The forms of numbers and dates in a spreadsheet cell** (`design-rulings.md`, R113; § 5).
- **The number of the new `effectiveInputHash` definition** (`input-kinds.md`, § The converter).
- **The extraction row's members:** what happens to 31's `kind` and `extractor` on an input's
  header entry (`reconciliation.md`, point 25); how the per-account confidence gate is accounted
  for (point 26); extraction limits, which are outside the header's ten (point 28); and the
  1 MiB row ceiling against extracted text (point 34).
- **How the kept values and per-leaf hashes of an input sit on its record** (`patient-data.md`,
  "Left to slice 5's plan").
- **Where an extraction's pinned text sits in a test file** when the input is also read as
  `.value` (part 01 § 20.1, item 7).
- **The Editor's picker and its controls,** in Milestone 41 (`input-kinds.md`, § Text formats).
