# 01. Files and members

This part gives the shape, at specVersion 32, of every file an author writes and of each
catalogue entry, member by member. Every other part conforms to the names and shapes here. It
leans on the 31 design for everything 32 leaves alone (`package-format-v31/`, parts 01 to 07) and
on the 33 schemas of 31 (`v31/schemas/` in the contract repository) for each kind's starting
member list. Behaviour is in the later parts; this part says only what is written and where.

How to read the tables:

- **"Null"** says whether the member may hold `null`. Every member is still written: `null` means
  "deliberately none", and a missing key is an error (31 part 01 § 5).
- **"Unchanged from 31"** means no ruling touches the member; the 31 schema or part is cited.
- **"Who writes it"** matters for a few members: the formatter writes the derived ones, and
  publish refuses a file whose derived member is wrong or missing (`producers.md`, round 11).

## 1. The layout

### 1.1 The package folder

A package keeps 31's layout: a folder with `manifest.json` and nine top-level folders, each
always present with its `index.json` (31 part 01 § 2). No ruling adds or removes a folder.

```
<package>/
  manifest.json            identity and inputs (§ 4)
  README.md                optional, documentation only
  dag.mmd                  the derived view
  nodes/                   index.json; <id>.md (agent, computed, rendered, call, detect,
                           retrieve); <id>/index.json (for, while, if, case)
  checks/                  index.json; <id>.md; <id>/index.json (a check loop)
  functions/               index.json; <id>/index.json and its children;
                           <id>/snippets/ macros/ formats/ renderers/, each with index.json
  renderers/               index.json; <id>.md
  snippets/                index.json; <id>.md; <folder>/index.json and <item>.md
  macros/                  index.json; <id>.md; <folder>/index.json and <item>.md
  formats/                 index.json; <id>.json
  deliverables/            index.json; <id>.md; <folder>/index.json and <id>.md
  tests/                   index.json; <id>.json
```

What 32 changes in the package folder:

- **`dag.mmd` is committed for every package kept in a git repository,** not only for examples
  as at 31. The formatter script writes it with `--write`, and the check script refuses a
  package whose committed drawing differs from a fresh one. Publish still writes its own and
  ignores an uploaded one; a source folder that is not in git need not hold it; and it is not
  in the source hash (`design-rulings.md`, R246 and R247).
- **Two leaf kinds are new in `nodes/`:** `detect` and `retrieve`, each a file `<id>.md`
  (`producers.md`, rounds 3, 4 and 10).
- **`formats/` holds more files.** A `format` member holds a name, or a named format narrowed
  where it is used. An inline schema is refused on inputs and on nodes, so a one-off enum and a
  "list of X" each need a format file (`formats.md`, #1426). This changes 31's sentence that a
  package defines only object and array formats (31 part 02 § 4): an enum format is a string.
  No other scalar format file is allowed: a package's format file is an object, an array, an
  enum, or the union file of an `if` or a `case`, which has `anyOf` at its root
  (`open-decisions-proposals.md`, E4 and E57; § 14.1).
- **A snippet folder's item has a new header shape,** `{ title, value }` (`names.md`, H21).
- **Every `index.json` gains `title`** (`names.md`, H18).
- **Line endings are `\r\n` in every stored file.** 31 normalises to `\n`; 32 normalises to
  `\r\n` at intake (`quick-rulings.md`, #1465, points 1 and 5).
- **A lone `\r` in a package file is refused,** as at 31, at import and at publish. Only `\n`
  and `\r\n` are normalised, now to `\r\n`. A lone `\r` is converted in a model's reply, a
  typed input and an extracted document, never in a package file
  (`open-decisions-proposals.md`, E19; 31 part 01 § 2.4; `quick-rulings.md`, #1465, points 4
  and 5). Not checked: whether any fixture or public package holds a lone `\r`.
- **The formatter owns part of every header.** It rewrites the package's files to the one stored
  form and writes the derived members. Publish and import refuse an unformatted file and name
  the script (`producers.md`, the decisions of 2026-12-06 after round 4, and round 11;
  `package-questions.md`, P42).

`resolve.json` and `lock.json` stay evidence written at publish, never authored (31 part 01 § 2).
They are not described here, except that `resolve.json` mirrors the same groups of members
(`names.md`, H1) and its compiled `ret` and `nodes` become `returnsKey` and `children`
(`names.md`, ruling 6).

### 1.2 The catalogue folder

The agents catalogue gets a folder for 32, `agents/v32/`, beside `agents/v31/`, and
`spec-versions.json` gains `"32": "v32"`. The 31 folder and its reader stay as built
(`producers.md`, round 5).

| File in `agents/v32/` | At 31 | At 32 | Ruling |
|---|---|---|---|
| `agents.json` | the attested agent versions | kept; each entry gains members (§ 17.1) | `producers.md`, rounds 10 and 11 |
| `bindings.json` | which agent serves which format | **removed**; a node names its entry with `using` | `producers.md`, rounds 10 and 11 |
| `detectors.json` | none | new: the attested detectors (§ 17.2) | `producers.md`, round 3 |
| `services.json` | none | new: the attested services (§ 17.3) | `producers.md`, round 4 |
| `models.json` | none | new: the models (§ 17.4) | `producers.md`, round 11 |

The entries are written fresh in the new folder, with snake_case names
(`package-questions.md`, P33).

### 1.3 The registry

The package-format registry keeps `profile.json` (§ 15) and its built-in formats. Two things
change:

- **`markdown_block` and `markdown_inline` are retired,** with no aliases. One `markdown` format
  replaces them, narrowed at each use with `x-layout` (`input-kinds.md`, § Text formats).
- **One registry file holds the closed list of keywords that may sit beside a `$ref`.** Each
  entry names its base format, its keyword, its kind and its allowed values, and for a keyword
  of ours the text for each value. The file is versioned with the spec, pinned in `lock.json`
  and covered by the format's hash (`input-kinds.md`, § Text formats).
  **Ruled:** the file is `keywords.json`, and an entry's members are `format`, `keyword`,
  `kind`, `values` and `descriptions`. `kind` is `distinguishing`, `restricting` or `mark`; a mark changes nothing about which
  values fit, and `x-patientData` is the one entry of that kind (`design-rulings.md`, R164);
  `descriptions` holds one text for each value of a keyword of ours and is absent on a
  standard keyword (`design-rulings.md`, R151):

  ```json
  { "format": "markdown", "keyword": "x-layout", "kind": "distinguishing",
    "values": ["block", "inline"], "descriptions": { "block": "...", "inline": "..." } }
  ```

## 2. The case rule

- **A key the format defines is camelCase** (`dependsOn`, `alwaysRun`, `waitMinutes`)
  (`names.md`, ruling 24).
- **A value is snake_case, and so is every name an author chooses:** ids, field names, enum
  values (`names.md`, ruling 24). Operators of the rule language keep their own spelling
  (`names.md`, "Read and counted").
- **Catalogue entry names are snake_case too:** `judgement_strict`, `custom_json`
  (`package-questions.md`, P33). `judgement_strict` and `note_writer` are made-up names for
  this part's examples, and they are not in the catalogue of R56 (§ 17.1).
- **The five hyphenated values of 31's package files are renamed.** One is authored:
  `ambient-note` becomes `ambient_note` (`names.md`, ruling 24; `package-questions.md`, P11).
  The other four (`check-loops`, `macro-markers`, `run-spots`, `operator-migration`) are not in
  authored files; their new spellings are left to slice 6's plan (`names.md`, "Left to slice 6's
  plan").
  **Ruled 2026-12-24:** `check_loops`, `macro_markers`, `run_spots` and `operator_migration`
  (`design-rulings.md`, R195).
- **The two catalogue fields that broke the id pattern are renamed:** `isSnomedConcept` and
  `isActive` in `concept_list` become `is_snomed_concept` and `is_active`, and the checker's
  exemption for registry and catalogue formats is removed (`names.md`, ruling 23).
- **The rule covers the record of a 32 job** (`names.md`, G21); the record is part 08's.
- **Publish refuses an old name** with a sentence that gives the new one. There are no aliases
  (`names.md`, ruling 2).

Why snake_case for values and chosen names: it is the one form safe both as a file name and
inside a rule or template, where a hyphen reads as subtraction (`names.md`, ruling 24).

## 3. `title` and `description`

### 3.1 `title`

- **`title` replaces every `label`** (`names.md`, H8).
- **It is required in every authored file that describes a thing:** the manifest, each input,
  nodes of every kind, checks, deliverables, macros, snippets and each folder item, renderers,
  functions, the profile, format files, test files and folder index files (`names.md`, H15 and
  H18). A function's parameter had a `label` at 31 (31 schema `function-index`), so it has a
  `title` now (`names.md`, H8).
- **It is a string and never `null`. It may be the empty string `""`** (`names.md`, H15).
- **A `title` of only spaces is refused** (`names.md`, H24).
- **Every field inside a format needs the `title` keyword,** a string that may be `""`. It is
  the name a screen shows for the field (`names.md`, H19).
- **A field is a property of an object:** every entry of a `properties` keyword, at any depth,
  including the properties of an object that sits in `items` or in `$defs`. An array's `items`
  schema and a `$defs` entry are not fields and need no `title`. The root of the file needs its
  own `title` as a file (`open-decisions-proposals.md`, E7; `names.md`, H19). Not checked:
  whether `title` is allowed, though not required, on an `items` schema or a `$defs` entry.
- **In catalogue and built-in formats, the format's `title` and each field's `title` are never
  `""`** (`package-questions.md`, P34).
- **`profile.json` has a top `title` too, never `""`,** since it is a registry file
  (`open-decisions-proposals.md`, E20; § 15).

What an empty `title` shows:

| Thing with `"title": ""` | What is shown | Ruling |
|---|---|---|
| any thing but those below | its id | `names.md`, H24 |
| the manifest | the package's ref | `names.md`, H24 |
| an item of a loop, where the item is a file | the loop's `title` and the item's position | `names.md`, H16 |
| the same, where the loop's `title` is empty too | the loop's id and the item's position | `names.md`, H20 |
| an item of a loop over another loop's `.items` | that element's `title`, which is the production item's name | `design-rulings.md`, R22 |

A loop has no member for naming its items. An item is named by its own `title` when it is a file
that has a non-empty one, and by the loop's `title` and its position otherwise. No field is
copied into a name (`names.md`, H16 and H30). A loop over a function's parameter follows the same
rule: it uses the files' own `title` when the parameter is passed a snippet folder, and numbers
its items when it is passed data (`package-questions.md`, P46). A loop over another loop's
`.items`, as a check loop is, names each item by that element's `title`. It is the engine's own
value, never patient data (`design-rulings.md`, R22).

`title` stays allowed as an author's own field name inside a format (`names.md`, H17). Section 18
says how the two are told apart in a read.

### 3.2 `description`

`description` is unchanged from 31: an array of strings joined with a line ending, or `null` for
none; `[]` is refused; at most 500 code points joined; for people only and never sent to a model
(31 part 01 § 2.3). It stays flat beside `title` (`names.md`, G10). The `description` keyword
inside a format file is JSON Schema's own: a string, sent to the model (31 part 02 § 5.1).

## 4. The manifest

`manifest.json` is plain JSON with no front matter. It holds identity and inputs only
(31 part 01 § 3).

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| `name` | string | no | the package's name | unchanged from 31 (schema `manifest`) |
| `version` | string, `vYYYY.MM.N` | no | the package version | unchanged from 31 (schema `manifest`) |
| `specVersion` | integer | no | `32` | `producers.md`, round 3 ("written as 32 from here on") |
| `locale` | string, one of the supported locales | yes: the package fixes none | the package's own locale, which wins over the account's; `null` means the account's locale applies | `open-decisions-proposals.md`, E2; `input-kinds.md`, § The locale |
| `derivedFrom` | string | yes | the `name@version` this package was copied from | unchanged from 31 (schema `manifest`) |
| `title` | string, may be `""` | no | the display title; `""` shows the ref | `names.md`, H15, H18 and H24 |
| `description` | array of strings | yes | for people only | unchanged from 31 (part 01 § 2.3) |
| `tags` | array of strings | no | `[]` when none | unchanged from 31 (schema `manifest`) |
| `inputs` | object keyed by input id | no | the inputs in Create page order; `{}` when none | unchanged from 31; each input's shape is § 5 |

**The member that fixes the package's locale is `locale`.** It holds one of the supported
locales as a string, or `null`. A package may fix its own locale in the manifest, and it wins
over the account's; the supported locales are `en-CA` and `fr-CA` at first (`input-kinds.md`,
§ The locale). `null` means "the package fixes none", and the account's locale applies; a job on
an account with no locale is then refused at its start, as ruled. The migration writes `"en-CA"`
(`open-decisions-proposals.md`, E2; `migration-round.md`, A11; `names.md`, ruling 27).

**The value is a language tag in its standard's own spelling,** `en-CA` with its hyphen and its
capitals, not a snake_case value under the case rule of § 2. E2 keeps the rulings' own spelling,
as media types keep theirs, and lists it as not checked against the case rule (`names.md`,
ruling 24): no ruling names the locale among the values the case rule leaves alone.

**What the locale reaches is ruled.** A rule and a template may read `run.locale`, a closed
choice of the supported locales. Only a template's formatting built-ins follow the locale; a
rule's `cat` still writes a number in the invariant form (`design-rulings.md`, R55; part 03
§§ 3.1 and 8; part 06 § 2.6).

The switch that combines classifiers (round 8's provisional `combineClassifiers`) is not built
in Milestone 40, so the manifest has no such member (`package-questions.md`, P3).

```json
{
  "name": "example-follow-up-note",
  "version": "v2027.01.1",
  "specVersion": 32,
  "locale": "en-CA",
  "derivedFrom": null,
  "title": "Follow-up note demo",
  "description": ["A made-up package that drafts a short follow-up note.",
                  "Not intended for clinical use."],
  "tags": ["demo"],
  "inputs": {
    "consult_draft": {
      "title": "Consult draft",
      "description": null,
      "format": { "$ref": "markdown", "x-layout": "block" },
      "entry": { "required": true, "default": null },
      "source": {
        "channel": "email_body",
        "extract": { "format": { "$ref": "markdown", "x-layout": "block" }, "ocr": true }
      }
    },
    "visit_kind": {
      "title": "Kind of visit",
      "description": ["Shown as a select on the Create page."],
      "format": "visit_kind",
      "entry": { "required": true, "default": "follow_up" },
      "source": { "channel": null, "extract": null }
    },
    "include_follow_up": {
      "title": "Add the follow-up advice",
      "description": null,
      "format": "boolean",
      "entry": { "required": true, "default": false },
      "source": { "channel": null, "extract": null }
    }
  }
}
```

## 5. An input

Each input is a member of the manifest's `inputs`, keyed by its id. Its members sit in two
structs beside `title`, `description` and `format` (`names.md`, H11).

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| `title` | string, may be `""` | no | the Create page's name for the input | `names.md`, H8 and H15 |
| `description` | array of strings | yes | help text on the Create page | unchanged from 31 (part 02 § 8) |
| `format` | a format name, or a named format narrowed | no | the input's type, which picks the widget; never an inline schema | `formats.md`, #1426 |
| `entry` | object | no | how a value is entered | `names.md`, H11 |
| `entry.required` | boolean | no | whether the user must supply it | `names.md`, H11; meaning unchanged from 31 (part 02 § 8) |
| `entry.default` | a value that fits `format` | yes | a prefill only; `null` for none | `input-kinds.md`, § The input declaration; `migration-round.md`, A11 |
| `source` | object | no | where a value may come from | `names.md`, H11 |
| `source.channel` | string | yes | the content channel (below) | `names.md`, H11; `input-kinds.md` (#1427: the name stays) |
| `source.extract` | object | yes | how a file's text is extracted; `null` for no extraction | `names.md`, H11; `input-kinds.md`, § Extraction |
| `source.extract.format` | a format name, or a named format narrowed | no | the format the extraction gives (below) | `package-questions.md`, P15 and P16; `design-rulings.md`, R3 and R112 |
| `source.extract.ocr` | boolean | no | what the input accepts: `true` takes scans and images of text, `false` refuses a file with no text layer. On an `image` input it must be `true` | `package-questions.md`, P17; `open-decisions-proposals.md`, E13 |

### 5.1 `entry`

- **`default` is a prefill.** Create shows it filled in, and the clinician can change or clear
  it. What is submitted is what is recorded. Publish checks that the default fits the input's
  format (`input-kinds.md`, § The input declaration).
- **The engine applies it at one door only.** At the email door, a required input that is left
  out and has a `default` takes the default, and the record says the door applied it. Create
  and direct callers must still send every required input (`package-questions.md`, P10).
- **A `document` or `image` input is refused a `default`** (`package-questions.md`, P19).
- **A list of `document` or of `image` is refused a `default` too,** an empty list included, as
  a single file input is (`open-decisions-proposals.md`, E13). Not checked: why P19 was ruled,
  so whether an empty-list default was meant to be refused.
- **A per-run macro choice is a required boolean with a default** (`input-kinds.md`, § The input
  declaration).

### 5.2 `source.channel`

| Value | Allowed on | Meaning | Ruling |
|---|---|---|---|
| `null` | any input | no channel | unchanged from 31 (part 02 § 8.3) |
| `ambient_note` | a text input, or a list of a text format | the file is labelled as an ambient scribe's note; nothing else follows from it | `package-questions.md`, P11; `design-rulings.md`, R7 |
| `email_body` | a text input; at most one in a package | this input takes an email's body. A package with none takes no body, and the body is dropped | `package-questions.md`, P13 |
| `form` | an object with at least one property; never an array of objects | the input is filled from a form response | unchanged from 31 (part 02 § 8.3) |

31's `transcript` and `image` values are gone: a transcript is an input whose format is
`transcript`, and a file's kind is said by its format (`input-kinds.md`, § Transcripts and
§ The input declaration; `names.md`, "Read after H8 and H9").

### 5.3 `source.extract`

- **`extract` is always written.** `null` means no extraction: the input takes no document, or,
  on a file input, the file has only `.value` (`input-kinds.md`, § Extraction;
  `package-questions.md`, "Read first" of round C).
- **`extract` decides one thing: whether the input takes a document.** A list of a text format
  takes typed text and earlier runs' deliverables with or without it, as at 31, and takes
  documents only with it (`open-decisions-proposals.md`, E14; 31 part 02 § 8.2). Not checked:
  how Create's picker offers earlier runs today.
- **`format` names the input's own format, except that a list input names its element's
  format, and a transcript names itself** (`design-rulings.md`, R112; `package-questions.md`,
  P15 and P16). A text input names its text format. A list of text names the element's text
  format. A rows input `lab_rows` writes `"format": "lab_row"`. A transcript is a list of turns
  and still writes `{ "format": "transcript", "ocr": false }`.
- **Where the input's value is the file itself, `format` names the text format its `.content`
  is given in:** `plaintext` or block Markdown on a `document`, `plaintext` only on an `image`
  (`design-rulings.md`, R3).
- **An input may not be inline Markdown,** as at 31, so no `extract` names it either
  (31 part 02 § 8.1; `design-rulings.md`, R6).
- **`ocr` must be `false` where no page is read** (`package-questions.md`, P15).
- **`ocr` must be `true` on an `image` input that sets `extract`.** `false` is refused at
  publish, since it would refuse every file (`open-decisions-proposals.md`, E13).
- **The same member opens the spreadsheet door:** a CSV or XLSX file fills an array-of-objects
  input (`input-kinds.md`, § The spreadsheet door). A header matches a property's `title`, or
  its id where the `title` is `""`; publish refuses a format on a rows input where two
  properties would match the same header (`open-decisions-proposals.md`, E15; part 02 § 5).

The manifest example in § 4 shows three inputs. A `transcript` input:

```json
{
  "visit_recording": {
    "title": "Visit transcript",
    "description": null,
    "format": "transcript",
    "entry": { "required": false, "default": null },
    "source": { "channel": null, "extract": { "format": "transcript", "ocr": false } }
  }
}
```

A `document` input whose text is read as block Markdown:

```json
{
  "referral_letter": {
    "title": "Referral letter",
    "description": null,
    "format": "document",
    "entry": { "required": false, "default": null },
    "source": {
      "channel": null,
      "extract": { "format": { "$ref": "markdown", "x-layout": "block" }, "ocr": true }
    }
  }
}
```

This input is this section's own example. Part 02 §§ 2.3 and 2.6 use the id `referral_letter`
for another made-up input: required, PDF only, with `"extract": null` in § 2.3 and
`"ocr": false` in § 2.6.

## 6. Members every node shares

A leaf node is `nodes/<id>.md`: a JSON header between two `---` lines, then a body. A flow node
is a folder with an `index.json` (31 part 01 §§ 1 and 4). Members are grouped by topic
(`names.md`, G1).

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| `kind` | string | no | `agent`, `computed`, `rendered`, `call`, `detect`, `retrieve`, `for`, `while`, `if` or `case` | 31 part 02 § 1; `producers.md`, rounds 3 and 4 |
| `producer` | string | no | how the value was made (§ 6.1) | `producers.md`, rounds 4, 10 and 11 |
| `title` | string, may be `""` | no | the display name | `names.md`, H8 and H15 |
| `description` | array of strings | yes | for people only | unchanged from 31 (part 01 § 2.3) |
| `format` | a format name, or a named format narrowed | no | the value's type; never an inline schema | `formats.md`, #1426 |
| `using` | string | no | the catalogue entry that answers the node; on `agent`, `detect` and `retrieve` only (§ 6.2) | `producers.md`, round 10; `names.md`, ruling 8 |
| `if` | a JSON Logic condition | yes: always | the node's own gate, on every kind | `gates.md`, ruling 1; `names.md`, G9 |
| `alwaysRun` | `{ "reason": "…" }`, the reason one string | yes | an instruction to run the node where publish cannot work out a gate, or where nothing reads the node (§ 6.3) | `names.md`, ruling 12, G14 and G17; `design-rulings.md`, R53 |
| `expect` | object | no | what the node is held to (§ 6.4) | `names.md`, G7 and G15 |
| `expect.reproducible` | boolean, or on an object format an object naming every leaf | no | whether a rerun is expected to match | `names.md`, G7 and G15; `producers.md`, rounds 7 and 11; `design-rulings.md`, R2 |
| `expect.reads` | object; each key written holds `false` | no | what the node's reads may carry; `{}` for no constraint | `names.md`, G7 and G16; `package-questions.md`, P35; `open-decisions-proposals.md`, E32 |
| `dependsOn` | `{ model, run, profile }` | no | the three derived flags, written by the formatter (§ 6.5) | `names.md`, G2 and G6 |

### 6.1 `producer`

| Value | Written on | Who chooses | Ruling |
|---|---|---|---|
| `computed` | `computed`, `rendered` and `call` nodes, every flow node, every check | fixed by the kind | unchanged from 31 (part 01 § 5.1) |
| `retrieved` | a `retrieve` node | fixed by the kind | `producers.md`, round 4 |
| `detected` | a `detect` node | fixed by the kind | `producers.md`, round 3 |
| `quoted` | an `agent` node whose reply quotes what it read | the author | `producers.md`, rounds 2 and 10 |
| `generated` | an `agent` node | the author | `producers.md`, round 11 |

- **`extracted` is recorded by the engine** on an extraction step's row. No author writes it
  (`producers.md`, round 1).
- **`grounded` stays reserved** and is refused (`producers.md`, round 10; `names.md`, ruling 8).
  It is the only reserved producer word.
- **`attention` is not a word of 32.** It is refused like any value outside the producer list,
  with no sentence of its own (`open-decisions-proposals.md`, E38; `producers.md`, opening).
  Not checked: the code's `ReservedProducers` list.
- **The values are a closed set with no rank.** Nothing reads their order: no rule, check or
  engine step compares two producers, and a package cannot read a producer at all. The order is
  only the order in which the documents and the schema list the values
  (`open-decisions-proposals.md`, E37; `producers.md`, round 1).
- **The producer and the format agree, both ways.** Publish refuses a `quoted` node whose
  format, as narrowed at its use, has no evidence list, and a `generated` node whose format has
  one (`producers.md`, round 2, read with round 10's rename).

### 6.2 `using`

- **`agent`, `detect` and `retrieve` nodes name the catalogue entry that answers them.** The
  node's `kind` says which catalogue file the name is looked up in (`producers.md`, round 10).
- **It is required on all three and has no default.** It is refused on every other kind
  (`producers.md`, round 10).
- **It holds the entry's name only.** `lock.json` pins the entry's version at publish
  (`producers.md`, round 11).
- **Publish refuses a node whose `format` its named entry does not declare**
  (`producers.md`, round 10).
- **A node on a package's own format names `custom_json`** (`producers.md`, round 10;
  `package-questions.md`, P33). Its entry says so with `"anyPackageFormat": true`
  (`design-rulings.md`, R72; § 17.1).
- **No node has a `model` member** (`producers.md`, round 10).

### 6.3 `if` and `alwaysRun`

- **Every node kind takes an `if`,** the flow kinds included (`gates.md`, ruling 1). The `if`
  flow kind's own decision is `condition`, so `if` means the gate on every node
  (`gates.md`, ruling 2; `names.md`, ruling 5).
- **`alwaysRun` holds `null` or `{ "reason": "…" }`** (`names.md`, ruling 12). The reason is
  required (`gates.md`, ruling 10).
- **`reason` is one string.** It is never `null`, never `""` and never only spaces
  (`open-decisions-proposals.md`, E39; `names.md`, ruling 12 and H24). No length limit is
  ruled; `description`, the other text for people on a node, is an array of lines capped at 500
  code points, so the two differ in form.
- **It is allowed in two places:** where publish cannot derive a gate (`gates.md`, ruling 10),
  and on a node that nothing reads (`design-rulings.md`, R53). It is refused anywhere else.
- **The cases where publish cannot derive a gate are a closed list:** a reader inside a loop
  whose per-item condition reads anything other than `item.value` and values outside the loop
  (in a loop over a snippet folder it may also read `item.id`, `item.title` and the fields of
  `item.value`: `design-rulings.md`, R202 and R208),
  and a gate over the size bound of 1,000 expression nodes
  (`open-decisions-proposals.md`, E59 and E60; `design-rulings.md`, R15; part 05 §§ 7.6 and
  7.7).
- **A reader inside nested loops is not a case.** Publish derives a `some` inside a `some`, or
  the coarser gate over the outer list. It refuses nothing and asks for no `alwaysRun`
  (`design-rulings.md`, R69; part 05 § 7.4).
- **A node inside a function is not a case.** Gates are derived inside a function as at the top
  level. Not tried on any package (`open-decisions-proposals.md`, E55; `design-rulings.md`,
  R70; part 05 § 6).
- **A node that nothing reads is refused at publish, unless it carries `alwaysRun` with its
  reason.** It then runs on every job, as at 31. This widens ruling 10 of `gates.md`
  (`design-rulings.md`, R53; part 05 § 7.6). Counted 2026-12-23: none of the 184
  nodes in the 22 fixtures that publish at 31, so the rule stops no fixture (`design-rulings.md`,
  "The facts left uncounted").
- **Inside a `while` body this way out is closed.** A body node that is neither returned nor
  read is refused there as at 31, and `alwaysRun` is not accepted there
  (`design-rulings.md`, R117; part 05 §§ 4 and 7.6).
- **It is never written by the engine or the migration's rewriter** (`gates.md`, ruling 10).
  The agent making a hand edit in the migration may write it with its reason, recorded in the
  notice (`design-rulings.md`, R16 and R53).
- **Every node kind may carry it,** flow kinds included (`names.md`, G17). It sits beside `if`,
  outside `expect` (`names.md`, G14). A check carries none (`design-rulings.md`, R47; § 10).
  A check loop carries none either, which is an exception to G17 (`design-rulings.md`, R63;
  §§ 8 and 10).

### 6.4 `expect`

`expect.reproducible`:

- **The author writes it on `agent` and `detect` nodes.** The formatter writes it everywhere
  else (`names.md`, G15; `producers.md`, round 11; `package-questions.md`, P27).
- **It is `true` by rule on a `retrieve` node** (`producers.md`, round 11;
  `package-questions.md`, P27).
- **Its shape follows the format's shape.** On a node whose format is an object it is always an
  object naming every leaf with `true` or `false`, a classifier and a `detect` node included;
  otherwise it is a bare `true` or `false`. Publish refuses a missing or unknown leaf, and a
  bare boolean on an object format (`producers.md`, round 7; `design-rulings.md`, R2).
- **A leaf inside a nested object is named by its path,** as in `"plan.dose"`. **A list is one
  leaf,** whatever its elements are: it has one hash over its values in order
  (`design-rulings.md`, R2; `producers.md`, round 7).
- **A list is one leaf in the record's list of leaves too.** Nothing inside a list is named
  there. A generated `judgement` classifier has three leaves: `answer`, `reason` and
  `evidence` (`design-rulings.md`, R119, with R2 and R34; § 12.1; part 08).
- **`computed` and `rendered` nodes carry every leaf `true`,** written by the formatter
  (`producers.md`, rounds 7 and 11).
- **A node whose agent has a tool is refused `true` on any leaf** (`producers.md`, round 9;
  `package-questions.md`, P28).

An object format with a nested object, `{ summary, plan: { drug, dose }, warnings: [ … ] }`,
is written:

```json
{ "reproducible": { "summary": false, "plan.drug": true, "plan.dose": true, "warnings": false },
  "reads": {} }
```

`expect.reads`:

- **It constrains what the node reads.** Publish refuses when any read could carry a flag the
  member names (`producers.md`, round 11, "Requiring what a read may carry").
- **Its keys are the same three as `dependsOn`:** `model`, `run` and `profile`
  (`names.md`, G7; `package-questions.md`, P35).
- **`{}` constrains nothing.** The migration writes it everywhere (`migration-round.md`, A11).
- **Every node kind may write it,** flow kinds included (`names.md`, G16).
- **A key holds `false` and nothing else.** `"model": false` means no read may carry that flag.
  A key that is absent constrains nothing. `true` and `null` are refused at publish. This holds
  on a node, a check and a deliverable alike (`open-decisions-proposals.md`, E32;
  `producers.md`, round 11). The refusal sentence is a draft for the sentence review. Not
  checked: whether the owner wants `true` to mean "must carry"; no note mentions it.

```json
{ "expect": { "reads": { "model": false } } }
```

### 6.5 `dependsOn`

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| `model` | boolean | no | the node reads model output, directly or through other values; always `true` on an `agent` node and on a `detect` node. A `retrieve` node's own output is not model output, so it is `true` there only when an argument reads a model-derived value (31's `modelDerived`). An input that accepts OCR (`"ocr": true`), is a transcript, or whose extraction gives Markdown is model-derived, by what it accepts and not by what one job sent | `names.md`, G6; 31 part 02 § 1.2; `design-rulings.md`, R11, R50 and R110 |
| `run` | boolean | no | the node reads `run.*` or a run-dependent value (31's `runDependent`) | `names.md`, G6; 31 part 02 § 1.2 |
| `profile` | boolean | no | the node reads a profile-carrying value (31's `profileCarrying`) | `names.md`, G6; 31 part 03 § 4.6 |

The formatter works the three out and writes them. The author does not edit them
(`producers.md`, round 11).

## 7. The leaf node kinds

### 7.1 The `on…` structs

Three structs say what a node does when a reply is invalid, when a value is empty, and when a
call fails. They stay side by side, with no outer group (`names.md`, G11 and G22). Each is
`{ "action": …, "sentence": … }` and is always written where the kind has it; nothing in a
struct is `null` (`names.md`, rulings 25, 27 and 29).

| Struct | On | Allowed `action` | Ruling |
|---|---|---|---|
| `onInvalid` | `agent` | `retry`, `fail` | `names.md`, ruling 25; `package-questions.md`, P31 |
| `onEmpty` | `agent` | `accept`, `retry`, `fail` | `names.md`, rulings 21, 25 and 26 |
| `onEmpty` | `computed`, `call` | `accept`, `fail`. On a `call` it is asked only when the returned node completed (`design-rulings.md`, R900) | `names.md`, ruling 27; `quick-rulings.md`, #1593 |
| `onEmpty` | `detect`, `retrieve` | `accept`, `fail` | `names.md`, G19 |
| `onEmpty` | a deliverable | `release`, `hold`, `fail` | `names.md`, rulings 21 and 25 |
| `onFailure` | `agent`, `detect`, `retrieve` | `retry`, `fail` | `names.md`, G22 |

- **`detect` and `retrieve` nodes have no `onInvalid`,** and it is not written as `null`. An
  invalid reply always fails them (`producers.md`, round 4; `names.md`, "The kinds 32 adds").
- **`rendered` nodes and flow nodes have none of the three.** 31 has `failIfEmpty` on agent
  nodes only (31 schema `node-agent`), and the rulings extend it to `computed`, `call`, `detect`
  and `retrieve` and no further.
- **`retry` on an empty value is for `agent` nodes only.** It asks once more and fails with the
  sentence if the second reply is empty too (`names.md`, ruling 26 and G19).
- **A node makes at most two calls for a reply's content.** `onInvalid` and `onEmpty` share one
  second try: an invalid reply followed by an empty one fails the node. The catalogue's `retry`
  for errors and capacity (§ 17) is separate (`design-rulings.md`, R51). Read 2026-12-23 in
  `PlanRunner.Agents.cs`: 31 already fails an invalid reply followed by an empty one, and
  makes at most two calls; only the second try after an empty reply is new at 32.
- **`retry` in `onFailure` follows the engine's rules** for the failure kinds that can pass on a
  second try; the others still fail at once. `fail` fails the node on the first failed call
  (`names.md`, G22).

`sentence` holds `false`, `true` or a string, and never `null` (`names.md`, ruling 29):

| Value | Meaning | Where | Ruling |
|---|---|---|---|
| `false` | nothing is said | required with `accept` and `release`; refused with every other action | `names.md`, ruling 29 |
| `true` | the engine's own fixed sentence | any other action | `names.md`, ruling 29 |
| a string | the author's words | any other action, but never in `onFailure` | `names.md`, rulings 29 and G23 |

In `onFailure` only `true` is allowed (`names.md`, G23).

What counts as empty: blank text or an empty list (`quick-rulings.md`, #1593); an object is
empty when every member is `null`, blank text or an empty list. A boolean, number or choice is
never empty (`package-questions.md`, P32). The same rule holds for an object-format deliverable,
whose `onEmpty` then acts (`design-rulings.md`, R24).

- **A value that is `null` as a whole is empty,** on every kind that carries `onEmpty`, and not
  invalid. So `accept` keeps the `null`, `fail` fails the node with the sentence, and `retry` on
  an `agent` node asks once more (`design-rulings.md`, R67; `open-decisions-proposals.md`, E33).
- **`null` is not validated against the format** (`quick-rulings.md`, #1593;
  `design-rulings.md`, R67).
- **Inside a rule an absent list stays distinct from an empty one** (`quick-rulings.md`, #1533;
  part 03 § 5.3). For `onEmpty` the two are treated alike. Not read: what the 31 engine does
  with a `null` reply. The migration writes `accept` on `computed` and `call` nodes, so no
  migrated package changes (`open-decisions-proposals.md`, E33, "Not checked").

### 7.2 `agent`

Its body is its prompt, and is required (31 part 01 § 4).

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| the shared members | | | § 6; `producer` is `generated` or `quoted`; `using` names an agent | § 6 |
| `prompt` | object | no | the prompt's members in one struct | `names.md`, G4; `macros-round.md`, M10 |
| `prompt.format` | `plaintext` or `{ "$ref": "markdown", "x-layout": "block" }` | no | whether the prompt is plain text or Markdown; `inline` is refused | `formats.md`, #1546; `names.md`, G4 |
| `prompt.parts` | object keyed by part id | yes: none | the node's conditional prompt text; `{}` also means none | unchanged from 31 (part 05 § 7.1); moved by `names.md`, G4 |
| `prompt.parts.<id>.if` | a JSON Logic condition | yes: always | whether the part's text is placed | unchanged from 31 (part 05 § 7.1) |
| `prompt.parts.<id>.text` | array of strings | no | the part's lines | unchanged from 31 (part 05 § 7.1) |
| `prompt.markers` | object | no | how macro markers are handled; required on every agent node | `macros-round.md`, M10 |
| `prompt.markers.ordered` | boolean | no | `true`: the offered markers must come back in the order their placements appear in the prompt | `macros-round.md`, M10 and M14 |
| `prompt.markers.sentence` | `true` or a string | no | `true`: the engine's words on how to write a marker, with its order sentence when `ordered` is `true`. A string: the author's words, which replace both. Never `false` | `macros-round.md`, M10 |
| `question` | array of strings | not written as `null` | the classifier's question; required on a classifier and refused on any other node (below) | `producers.md`, round 8; `names.md`, ruling 11 and G18 |
| `onInvalid` | struct | no | § 7.1 | `names.md`, ruling 25 |
| `onEmpty` | struct | no | § 7.1 | `names.md`, ruling 25 |
| `onFailure` | struct | no | § 7.1 | `names.md`, G22 |

- **The engine places the marker sentence at the end of the prompt,** whoever wrote it, and
  leaves it out in a run where no marker is offered (`macros-round.md`, M11 and M13).
- **An author's `sentence` may hold plain text and placements of snippets** that have no
  `{{ … }}` in their body, an `if` of `null` and the format `plaintext`. Nothing else may be
  placed in it (`macros-round.md`, M19 and M20).
- **A part follows its prompt's format** (`formats.md`, #1546).
- **A part may be placed any number of times,** and a declared part that is never placed is
  still refused (`placements.md`, "Placed more than once").

A classifier:

- **A classifier is not a kind.** It is an `agent` node with a `question`
  (`names.md`, "The kinds 32 adds").
- **A node is a classifier when its format has at least one closed leaf** (boolean, enum,
  constant), any other leaf being text, and at most the one `evidence` member. It may be
  `generated` or `quoted` (`producers.md`, round 8; `package-questions.md`, P1).
- **A classifier's format is flat:** its members are leaves, none an object or a list, apart
  from the one `evidence` member (`producers.md`, round 8; `design-rulings.md`, R12).
- **`question` is an array of lines,** as a part's text is. It stays flat on the node, outside
  `prompt`. Empty or white space is refused (`producers.md`, round 8; `names.md`, G18).
- **The engine places the question after the body** (`producers.md`, round 8). It sends the
  body, then one blank line, then the question's lines, joined as a part's lines are. No marker
  sentence is ever sent to a classifier, so the two never meet (`open-decisions-proposals.md`,
  E41; `macros-round.md`, M13). The join and the place after the body have not been tried on a
  model (N2). Decided 2026-12-26 (`design-rulings.md`, R610): the body's trailing line endings are dropped, then one blank line, the question, one line ending. The result equals 31's bytes only when the last placed value has no trailing line ending and is not empty (an empty value, of a loop with no items or a placed `null`, leaves four line endings before the question at 31 and two at 32; `../plan-23-classifiers-and-null.md`, 2026-12-27) (part 04 § 7.4).
- **A question may place package text and any kept leaf:** a snippet, the `item` of a loop over
  a snippet folder, a closed input, a closed node output, and a number or date leaf marked
  `"x-patientData": false`. Simple placements only (`producers.md`, round 8;
  `package-questions.md`, P9).
- **`{{ item.title }}` may be placed in a question,** wherever a question may place `item`:
  inside a loop over a snippet folder (`open-decisions-proposals.md`, E42; `names.md`, H30).
- **A snippet is placed in a question as everywhere:** `{{ snippet.<id>.content }}`, and
  `{{ snippet.<folder>.<id>.content }}` for a folder item; the bare form is refused. A snippet
  placed in a question must have `"if": null`, and may itself place only what a question may
  place. Publish refuses the question otherwise (`open-decisions-proposals.md`, E44).

A drafting node, `nodes/draft_plan.md`. Its header:

```json
{
  "kind": "agent",
  "producer": "generated",
  "title": "Drafting the plan",
  "description": null,
  "format": { "$ref": "markdown", "x-layout": "block" },
  "using": "note_writer",
  "if": null,
  "alwaysRun": null,
  "expect": { "reproducible": false, "reads": {} },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "prompt": {
    "format": "plaintext",
    "parts": {
      "short_visit": {
        "if": { "===": [ { "var": "input.visit_kind.value" }, "follow_up" ] },
        "text": ["This is a follow-up visit. Keep the plan to five lines."]
      }
    },
    "markers": { "ordered": false, "sentence": true }
  },
  "onInvalid": { "action": "retry", "sentence": true },
  "onEmpty": { "action": "fail", "sentence": "The plan came back empty." },
  "onFailure": { "action": "retry", "sentence": true }
}
```

Its body:

```text
Write the plan section for the note below.
{{~ part.short_visit.text }}
{{~ macro.follow_up_advice.instruction }}

The note:
{{ input.consult_draft.content }}
```

A classifier on a package's own format (`kind_with_reason`, an enum `kind` and a text `reason`),
`nodes/visit_kind_check.md`. Its header:

```json
{
  "kind": "agent",
  "producer": "generated",
  "title": "Checking the kind of visit",
  "description": null,
  "format": "kind_with_reason",
  "using": "custom_json",
  "if": null,
  "alwaysRun": null,
  "expect": { "reproducible": { "kind": false, "reason": false }, "reads": {} },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "prompt": {
    "format": "plaintext",
    "parts": null,
    "markers": { "ordered": false, "sentence": true }
  },
  "question": ["Is this note about a {{ input.visit_kind.value.title }} visit?"],
  "onInvalid": { "action": "retry", "sentence": true },
  "onEmpty": { "action": "accept", "sentence": false },
  "onFailure": { "action": "retry", "sentence": true }
}
```

Its body:

```text
{{ input.consult_draft.content }}
```

### 7.3 `computed`

Its body must be empty (31 part 01 § 4).

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| the shared members | | | § 6; `producer` is `computed`; no `using` | § 6 |
| `expression` | a JSON Logic rule | no | computes the node's value, typed as its format | unchanged from 31 (schema `node-computed`) |
| `onEmpty` | struct | no | § 7.1; `accept` or `fail`, never `null` | `names.md`, ruling 27 |

```json
{
  "kind": "computed",
  "producer": "computed",
  "title": "Counting the sections",
  "description": null,
  "format": "number",
  "if": null,
  "alwaysRun": null,
  "expect": { "reproducible": true, "reads": {} },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "expression": { "size": [ { "var": "node.plan.value.sections" } ] },
  "onEmpty": { "action": "accept", "sentence": false }
}
```

### 7.4 `rendered`

Its body is its template, and is required (31 part 01 § 4).

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| the shared members | | | § 6; `producer` is `computed`; no `using` | § 6 |
| `format` | `plaintext`, or `markdown` narrowed with `x-layout` | no | the text format of the node's text | 31 schema `node-rendered`; `input-kinds.md`, § Text formats |

It has no members of its own beyond the shared ones (31 schema `node-rendered`).

```json
{
  "kind": "rendered",
  "producer": "computed",
  "title": "Putting the note together",
  "description": null,
  "format": { "$ref": "markdown", "x-layout": "block" },
  "if": null,
  "alwaysRun": null,
  "expect": { "reproducible": true, "reads": {} },
  "dependsOn": { "model": true, "run": false, "profile": false }
}
```

Its body:

```text
## Plan

{{ node.draft_plan.content }}
```

### 7.5 `call`

Its body must be empty (31 part 04 § 7.7).

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| the shared members | | | § 6; `producer` is `computed`; no `using` | § 6 |
| `function` | a function id | no | the function to run | unchanged from 31 (schema `node-call`) |
| `with` | object keyed by parameter id; each value a reference string or the literal `null` | no | the arguments, one for every parameter; `{}` for none | unchanged from 31 (part 04 § 7.7) |
| `onEmpty` | struct | no | § 7.1; `accept` or `fail`, never `null` | `names.md`, ruling 27 |

- **An argument may name a whole snippet folder,** written as a loop's `in` writes it:
  `"standards": "snippet.standards"`. 31's argument forms have one folder item and not the
  folder. Not tried on any package (`open-decisions-proposals.md`, E52; `design-rulings.md`,
  R70; § 9).

```json
{
  "kind": "call",
  "producer": "computed",
  "title": "Drafting the history section",
  "description": null,
  "format": { "$ref": "markdown", "x-layout": "block" },
  "if": null,
  "alwaysRun": null,
  "expect": { "reproducible": false, "reads": {} },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "function": "draft_section",
  "with": { "standard": "snippet.standards.history", "draft": "input.consult_draft.content" },
  "onEmpty": { "action": "fail", "sentence": true }
}
```

### 7.6 `detect`

A `detect` node reads one text and is answered by a detector from the catalogue. It has no
prompt (`producers.md`, round 3) and no body (`design-rulings.md`, R4).

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| the shared members | | | § 6; `producer` is `detected`; `using` names a detector | § 6; `producers.md`, round 10 |
| `with` | object keyed by argument name; each value a reference string or the literal `null` | no | the node's arguments, the text it reads among them, checked against what the detector's entry declares | `names.md`, G20; `design-rulings.md`, R4 |
| `onEmpty` | struct | no | § 7.1; `accept` or `fail` | `names.md`, G19 |
| `onFailure` | struct | no | § 7.1 | `names.md`, G22 |

- **Its format is a catalogue format.** A `detect` node on a package's own format is refused at
  publish (`producers.md`, round 5).
- **`expect.reproducible` is the author's** (`producers.md`, round 11; `package-questions.md`,
  P27).
- **The text the node reads is an argument in `with`,** under the name the detector's entry
  declares. The node has no member of its own for it (`design-rulings.md`, R4). That name is
  `text` on every detector (`design-rulings.md`, R73; § 17.2).
- **Each value in `with` is a reference string or the literal `null`,** as on a `call`
  (`design-rulings.md`, R4).
- **Publish refuses an argument that can be `null`, unless the node's own `if` guards it,** as
  for a classifier's question (`design-rulings.md`, R114 and R18). The same holds on a
  `retrieve` node (§ 7.7). In the example below the input `consult_draft` is taken to be
  required, so its text is never `null` and `"if": null` stands.
- **The health detector's entry is `health_text` and its format `health_findings`**
  (`design-rulings.md`, R10).
- **A finding's codes are `codes`,** a list of `{ system, code }`, **and its sentence number is
  `sentence_number`,** an integer counted from 1. Enum values are the service's values in
  snake_case (`medication_name`, `neutral_possible`). A span's `length` counts code points of
  the stored text (`open-decisions-proposals.md`, E31; part 04 §§ 4.3 and 4.4). Not checked:
  the service's full list of values; whether `system` values are rewritten too.
- **Its output is model-derived,** so `dependsOn.model` is always `true`
  (`design-rulings.md`, R11).

```json
{
  "kind": "detect",
  "producer": "detected",
  "title": "Finding the clinical terms",
  "description": null,
  "format": "health_findings",
  "using": "health_text",
  "if": null,
  "alwaysRun": null,
  "expect": { "reproducible": { "findings": true, "relations": true }, "reads": {} },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "with": { "text": "input.consult_draft.content" },
  "onEmpty": { "action": "accept", "sentence": false },
  "onFailure": { "action": "retry", "sentence": true }
}
```

The `health_text` entry declares one argument, named `text`, as every detector's entry does
(`design-rulings.md`, R73; § 17.2). The findings
format is an object of two lists, `findings` and `relations`, and a list is one leaf, so
`expect.reproducible` names those two (§ 6.4; `design-rulings.md`, R2).

### 7.7 `retrieve`

A `retrieve` node is answered by stored data, looked up through a service the engine calls. If a
model has any hand in the result, the node is not a `retrieve` (`producers.md`, rounds 4 and
10). It has no body (`design-rulings.md`, R4).

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| the shared members | | | § 6; `producer` is `retrieved`; `using` names a service | § 6; `producers.md`, round 10 |
| `with` | object keyed by argument name; each value a reference string or the literal `null` | no | the arguments, typed against the service's declared input format | `producers.md`, round 4; `names.md`, "The kinds 32 adds"; `design-rulings.md`, R4 |
| `onEmpty` | struct | no | § 7.1; `accept` or `fail` | `names.md`, G19 |
| `onFailure` | struct | no | § 7.1 | `names.md`, G22 |

- **Its format is a catalogue format,** as for `detect` (`producers.md`, round 5).
- **`expect.reproducible` is `true` by rule** (`package-questions.md`, P27).
- **The node never writes the service's edition.** The catalogue entry holds it
  (`package-questions.md`, P24).
- **Publish refuses an argument that can be `null`, unless the node's own `if` guards it,** as
  on a `detect` node and as for a classifier's question (`design-rulings.md`, R114 and R18;
  § 7.6).
- **Every argument goes in the request's body,** never in an address (`design-rulings.md`,
  R104; § 17.3).
- **Its output is not model-derived:** no model made it. `dependsOn.model` is `true` only where
  the flag flows in from what its arguments read (`design-rulings.md`, R11).

```json
{
  "kind": "retrieve",
  "producer": "retrieved",
  "title": "Looking up the term",
  "description": null,
  "format": "concept_candidates",
  "using": "snomed_search",
  "if": null,
  "alwaysRun": null,
  "expect": { "reproducible": { "candidates": true }, "reads": {} },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "with": { "term": "item.value" },
  "onEmpty": { "action": "accept", "sentence": false },
  "onFailure": { "action": "retry", "sentence": true }
}
```

`concept_candidates` is an object with one member, the list `candidates`, and a list is one
leaf, so `expect.reproducible` names that one leaf (§ 6.4; `design-rulings.md`, R2). `dependsOn.model` is
`true` in the example because its argument is taken to read a list a model wrote; with an
argument that reads no model output it is `false` (`design-rulings.md`, R11).
**Ruled 2026-12-25:** the lookup returns the catalogue format `concept_candidates`, not
`concept_list` as this example first had it: a list `candidates`, each `{ id, term, full_name, type, synonyms, is_active }`. `concept_list` keeps
31's seven members with the two renames, and at 32 a package's own rule writes every one of
them, `source` and `support` included (`design-rulings.md`, R235).

## 8. The flow node kinds

A flow node is a folder, `nodes/<path>/<id>/`, described by its `index.json`: plain JSON with no
front matter (31 part 04 § 1). Every flow kind has the shared members of § 6, with `producer`
always `computed` and no `using`. At 32 each also takes an `if` of its own and may carry
`alwaysRun` (`gates.md`, ruling 1; `names.md`, G17). A check loop is the exception to G17: it
is a root, as a check is, and carries no `alwaysRun` (`design-rulings.md`, R63; § 10). A flow
node skipped by its own `if` has the
state `skipped`, and its `.value`, `.items` and `.content` read `null` (`gates.md`, ruling 3).
Its `.stopped`, `.passes` and `.history` read `null` too (`open-decisions-proposals.md`, E50;
part 05 § 2.5).
`format` is written and checked against the format its `returns` gives it (31 part 01 § 5.1).
Where the bodies of an `if` or a `case` return different formats, `format` names a format file
with `anyOf` at its root, one branch for each format a body returns
(`open-decisions-proposals.md`, E57; § 14.1; part 05 § 5.3).

A body is always a struct, `{ nodes, returns }` (`names.md`, G5):

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| `nodes` | array of ids, at least one, each once | no | the body, in order | unchanged from 31 (schema `flow-for`); grouped by `names.md`, G5 |
| `returns` | a rooted key, `node.…` or `check.…` | no | the body node whose value is returned | `names.md`, ruling 6 and G5 |

### 8.1 `for`

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| the shared members | | | § 6 | § 6 |
| `in` | a reference string | no | the list the loop runs over; never an expression | unchanged from 31 (schema `flow-for`) |
| `parallel` | integer, 1 to 15 | no | the most items that run at once; 1 is one item at a time, in list order | `names.md`, G3 and G13 |
| `stop` | `{ until, max }` | no | the two rules that end a loop; whichever is reached first ends it | `names.md`, G12 |
| `stop.until` | a JSON Logic condition | yes: run every item | stops after the item where it holds; allowed only with `parallel: 1` | `names.md`, ruling 4 and G13 |
| `stop.max` | integer, at least 1 | yes: no cap | the most times the body runs; always written | `names.md`, ruling 20 |
| `body` | `{ nodes, returns }` | no | the loop's body; `returns` names the node whose value is each item's value | `names.md`, G5 |

- **Publish refuses a boolean in `parallel`** with a sentence, since the name is 31's with a new
  type (`names.md`, G13).
- **A loop has no `itemLabel`** and no other member for naming its items (`names.md`, H16).
- **A loop's `.content` writes no heading.** A heading is written by a node
  (`design-rulings.md`, R1). The migration adds one `rendered` node after the loop, which writes
  each heading and each item's text from the loop's `.items`; the loop and its `returns` are
  left alone, and every reader of the loop's `.content` reads the new node
  (`design-rulings.md`, R99; part 09 § 4.3).

`nodes/sections/index.json`:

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
  "in": "snippet.standards",
  "parallel": 4,
  "stop": { "until": null, "max": null },
  "body": { "nodes": ["draft"], "returns": "node.sections.draft" }
}
```

### 8.2 `while`

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| the shared members | | | § 6 | § 6 |
| `while` | a JSON Logic rule | no | the check: the body runs again while it holds. It keeps its name and stays flat | `names.md`, ruling 5 and G8 |
| `checkFirst` | boolean | no | `false` checks after each pass; `true` checks before each pass, so zero passes are possible. Stays flat | unchanged from 31 (schema `flow-while`); `names.md`, G8 |
| `stop` | `{ until, max }` | no | as on a `for` | `names.md`, G12 |
| `stop.until` | a JSON Logic condition | yes: none | checked after each pass | `names.md`, ruling 4 and G12 |
| `stop.max` | integer, 1 to 15 | no | the bound on passes; `null` is refused on a `while` | `names.md`, ruling 20; range unchanged from 31 (schema `flow-while`) |
| `body` | `{ nodes, returns }` | no | the body; `returns` names the node whose last pass's value is returned | `names.md`, G5 |

What a `while` does when it reaches its `max` is left to slice 6's plan (`names.md`, "Left to
slice 6's plan").
**Ruled 2026-12-24:** it completes, `.stopped` reads `bound`, the row carries the reason
sentence, and the job goes on with the last pass, as at 31 (`design-rulings.md`, R194).

`nodes/refine/index.json`:

```json
{
  "kind": "while",
  "producer": "computed",
  "title": "Improving the summary",
  "description": ["Redrafts the summary until the judge calls it good."],
  "format": "plaintext",
  "if": null,
  "alwaysRun": null,
  "expect": { "reproducible": false, "reads": {} },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "while": { "===": [ { "var": "node.judge.value.verdict" }, "revise" ] },
  "checkFirst": false,
  "stop": { "until": null, "max": 3 },
  "body": { "nodes": ["draft_summary", "judge"], "returns": "node.refine.draft_summary" }
}
```

The check reads the body node `judge` by its bare id. Only `returns` takes the qualified form
`node.refine.<id>` (31 part 04 §§ 1 and 3.5; part 05 §§ 2.3 and 4).

### 8.3 `if`

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| the shared members | | | § 6; `if` here is the node's own gate | § 6; `gates.md`, rulings 1 and 2 |
| `condition` | a JSON Logic rule | no | the kind's decision | `names.md`, ruling 5 |
| `then` | `{ nodes, returns }` | no | the body that runs when the condition holds | unchanged from 31 (schema `flow-if`), with `returns` (`names.md`, ruling 6) |
| `else` | `{ nodes, returns }` | yes: no else | the body that runs when it does not hold | the same |

`nodes/long_or_short/index.json`:

```json
{
  "kind": "if",
  "producer": "computed",
  "title": "Long or short note",
  "description": null,
  "format": { "$ref": "markdown", "x-layout": "block" },
  "if": null,
  "alwaysRun": null,
  "expect": { "reproducible": false, "reads": {} },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "condition": { "===": [ { "var": "input.visit_kind.value" }, "new_patient" ] },
  "then": { "nodes": ["long_note"], "returns": "node.long_or_short.long_note" },
  "else": { "nodes": ["short_note"], "returns": "node.long_or_short.short_note" }
}
```

### 8.4 `case`

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| the shared members | | | § 6 | § 6 |
| `case` | a reference string | no | the subject, typed as an enumerated string; keeps its name | `names.md`, ruling 5; 31 schema `flow-case` |
| `branches` | array, at least one | no | one branch for each set of values | unchanged from 31 (schema `flow-case`) |
| `branches[].values` | array of strings, at least one, each once | no | the subject's raw enum values this branch takes; never `null` | `names.md`, ruling 7 |
| `branches[].nodes` | array of ids | no | the branch's body, in order; `[]` only for an explicitly empty branch | unchanged from 31 (schema `flow-case`) |
| `branches[].returns` | a rooted key | yes | the node the branch returns; `null` only for an explicitly empty branch, and only together with `"nodes": []` | `names.md`, ruling 6; rule unchanged from 31 (schema `flow-case`) |
| `else` | `{ nodes, returns }` | yes: no else | the body that runs when no branch matches and when the subject is `null` | unchanged from 31 (schema `flow-case`), with `returns` |

`nodes/by_kind/index.json`:

```json
{
  "kind": "case",
  "producer": "computed",
  "title": "By kind of visit",
  "description": null,
  "format": { "$ref": "markdown", "x-layout": "block" },
  "if": null,
  "alwaysRun": null,
  "expect": { "reproducible": false, "reads": {} },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "case": "input.visit_kind.value",
  "branches": [
    { "values": ["new_patient"], "nodes": ["full_note"], "returns": "node.by_kind.full_note" },
    { "values": ["follow_up"], "nodes": ["brief_note"], "returns": "node.by_kind.brief_note" }
  ],
  "else": null
}
```

## 9. A function

`functions/<id>/index.json`, plain JSON (31 part 04 § 7.2).

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| `title` | string, may be `""` | no | the display name | `names.md`, H8 and H18 |
| `description` | array of strings | yes | for people only | unchanged from 31 (part 04 § 7.2) |
| `inputs` | object keyed by parameter id | no | the parameters in written order; `{}` for none. Every parameter is required at a call | unchanged from 31 (part 04 § 7.2.1) |
| `inputs.<id>.title` | string, may be `""` | no | the parameter's display name | `names.md`, H8 |
| `inputs.<id>.description` | array of strings | yes | for people only | unchanged from 31 (part 04 § 7.2.1) |
| `inputs.<id>.format` | a format name, or a named format narrowed | no | the parameter's type | 31 part 04 § 7.2.1; `formats.md`, #1426 |
| `uses` | `{ snippets, macros, formats, renderers }`, each an array of ids | no; `[]` for none | the package definitions the function uses | unchanged from 31 (part 04 § 7.3) |
| `body` | `{ nodes, returns }` | no | the function's top-level body and the node it returns | `names.md`, H3 |
| `format` | a format name, or a named format narrowed | no | the result type, equal to the format of its `returns` | 31 part 04 § 7.2; `formats.md`, #1426 |

A parameter keeps 31's three members; it has no `entry` or `source` struct, since H11 regroups a
package input's `required` and `channel`, which a parameter never had.

The owner accepted five proposals on functions (`design-rulings.md`, R70). Each statement below
is **not tried on any package:** no fixture defines a function or has a `call`. Part 05 § 6
states them in full. **Moved out of Milestone 40 on 2026-12-25** (`design-rulings.md`, R256): the statements on
E52, E53, E54 and E56 are not in force, and publish refuses a `detect` or `retrieve` node, a
macro that has a `classifier`, and a whole folder as an argument inside a function. E55's, on
gates, stays in force.

- **A parameter that takes a whole snippet folder declares a named list format** whose element
  is the folder's `format`. The call passes the folder's reference. Inside, a loop runs over
  `param.<id>.value`. Not tried on any package (`open-decisions-proposals.md`, E52;
  `design-rulings.md`, R70).
- **A loop over such a parameter is a loop over a snippet folder,** when every call passes that
  parameter a snippet folder. Publish checks it at each call. Not tried on any package
  (`open-decisions-proposals.md`, E53; `design-rulings.md`, R70).
- **A generated classifier's body inside a function reads what a prompt there may read.** A
  read of `input.*`, of a node outside, or of `run.*` is refused at that placement. Not tried
  on any package (`open-decisions-proposals.md`, E54; `design-rulings.md`, R70; part 06
  § 13.2).
- **A `call` reads everything its `with` names,** and gates inside a function are derived as at
  the top level. Not tried on any package (`open-decisions-proposals.md`, E55;
  `design-rulings.md`, R70; part 05 § 7).
- **`detect` and `retrieve` nodes are allowed inside a function.** Each argument in their
  `with` follows the sealed scope, and `using` needs no listing in `uses`. Not tried on any
  package (`open-decisions-proposals.md`, E56; `design-rulings.md`, R70).

```json
{
  "title": "Draft one section",
  "description": ["Drafts one section of a note from its standard."],
  "inputs": {
    "standard": { "title": "The section's standard", "description": null,
                  "format": "standard_section" },
    "draft": { "title": "The note so far", "description": null,
               "format": { "$ref": "markdown", "x-layout": "block" } }
  },
  "uses": { "snippets": [], "macros": [], "formats": ["standard_section"], "renderers": [] },
  "body": { "nodes": ["write"], "returns": "node.write" },
  "format": { "$ref": "markdown", "x-layout": "block" }
}
```

## 10. A check

`checks/<id>.md`: a header and an empty body. A check takes the same structs as every node,
`expect` and `dependsOn` (`names.md`, H2). A check loop is a flow node in `checks/` and follows
§ 8 (31 part 06 § 3).

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| `kind` | `"computed"` | no | the mechanism | unchanged from 31 (schema `check`) |
| `producer` | `"computed"` | no | checked against the kind | unchanged from 31 (schema `check`) |
| `title` | string, may be `""` | no | the display name | `names.md`, H8 and H18 |
| `description` | array of strings | yes | for people only | unchanged from 31 (schema `check`) |
| `format` | `"check_result"` | no | always; any other value is refused | unchanged from 31 (schema `check`) |
| `if` | a JSON Logic condition | yes: always | whether the check runs | unchanged from 31 (part 06 § 1.1) |
| `expect` | `{ reproducible, reads }` | no | as on a node (§ 6.4); the formatter writes `reproducible` | `names.md`, H2, G15 and G16 |
| `dependsOn` | `{ model, run, profile }` | no | as on a node (§ 6.5) | `names.md`, H2 |
| `expression` | a JSON Logic rule | no | returns a `check_result` | unchanged from 31 (schema `check`) |

The built-in `check_result` marks its `passed` and `total` leaves with `"x-patientData": false`,
so both are kept for life (`design-rulings.md`, R32).

- **A check is always a root, as a deliverable is.** It runs unless its own `if` says no
  (`design-rulings.md`, R47).
- **A check carries no `alwaysRun` and no `onEmpty`.** Neither is written, and neither is
  written as `null` (`design-rulings.md`, R47).
- **What a check reads is needed whenever the check's `if` holds.** So an agent node read only
  by a check runs, as at 31 (`design-rulings.md`, R47; part 05 § 7.3).
- **A check loop is a root too, and carries no `alwaysRun`.** It has the members of its flow
  kind (§ 8) without that one: `alwaysRun` is not written, and not written as `null`. This is
  an exception to G17, which gives every flow node the member (`design-rulings.md`, R63).
- **A check loop's `format` names a format file of the package, a list of `check_result`.** No
  built-in list is added. The file is one for a package, and every check loop of the package
  names it. Its fixed name is `check_results`
  (`open-decisions-proposals.md`, E64; `design-rulings.md`, R81; `formats.md`, #1426;
  part 07 § 1.4).

`formats/check_results.json`:

```json
{
  "$schema": "urn:consultologist:spec:32:dialect",
  "title": "Check results",
  "type": "array",
  "items": { "$ref": "check_result" }
}
```

A check:

```json
{
  "kind": "computed",
  "producer": "computed",
  "title": "Terms covered",
  "description": null,
  "format": "check_result",
  "if": null,
  "expect": {
    "reproducible": { "pass": true, "message": true, "uncovered": true, "untested": true,
                      "passed": true, "total": true },
    "reads": { "profile": false }
  },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "expression": { "terms_subset": [ { "var": "node.referral_terms.value" },
                                    { "var": "node.note_terms.value" },
                                    "The note does not cover every term in the referral." ] }
}
```

## 11. A deliverable and a deliverables folder

### 11.1 A deliverable

`deliverables/<id>.md`, or in a delivery folder: a header, then its composition template
(31 part 06 § 6.1).

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| `title` | string, may be `""` | no | the display name | `names.md`, H8 and H18 |
| `kind` | `"rendered"` | no | the mechanism | unchanged from 31 (schema `deliverable`) |
| `description` | array of strings | yes | for people only | unchanged from 31 (schema `deliverable`) |
| `format` | `plaintext`, `{ "$ref": "markdown", "x-layout": "block" }`, or an object format's name | no | the composed output's format; inline Markdown is refused | 31 part 06 § 6.1; `input-kinds.md`, § Text formats |
| `if` | a JSON Logic condition | yes: always | whether the deliverable exists; stays flat | unchanged from 31; `names.md`, H10 |
| `check` | `check.<id>` | yes: ungated | the check that gates release; stays flat | unchanged from 31; `names.md`, H10 |
| `onEmpty` | `{ action, sentence }` | no | what happens when the composed text is empty, or when an object-format deliverable is empty by § 7.1's rule: `release`, `hold` or `fail` (§ 7.1) | `names.md`, rulings 21 and 25; `design-rulings.md`, R24 |
| `expect` | `{ reads }` | no | what the template's reads may carry; it holds `reads` alone | `names.md`, G16 |

A deliverable has no `alwaysRun` (`names.md`, G9) and no `dependsOn` (31 schema `deliverable`;
no ruling adds one).

Its header:

```json
{
  "title": "Follow-up note",
  "kind": "rendered",
  "description": null,
  "format": { "$ref": "markdown", "x-layout": "block" },
  "if": null,
  "check": "check.coverage",
  "onEmpty": { "action": "hold", "sentence": true },
  "expect": { "reads": {} }
}
```

Its body:

```text
# Follow-up note

{{ node.draft_plan.content }}

{{ profile.signature }}
```

### 11.2 A deliverables folder

`deliverables/index.json` and each delivery folder's `index.json` (31 part 06 § 8).

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| `title` | string, may be `""` | no | the folder's display name | `names.md`, H18 |
| `description` | array of strings | yes | for people only | unchanged from 31 (schema `deliverables-index`) |
| `items` | array of ids, each once | no | the deliverables and sub-folders, in order | unchanged from 31 (schema `deliverables-index`) |
| `delivery` | `{ kinds, bundle }` | no | the folder's delivery settings | `names.md`, H4 |
| `delivery.kinds` | array of `"email"`, `"pdf"`, `"emr"`, `"zip"` | no | the kinds of destination; `[]` means deliberately not delivered | `names.md`, H4; values unchanged from 31 (schema `deliverables-index`) |
| `delivery.bundle` | `"zip"` | yes: none | send the folder's deliverables together as one archive | `names.md`, H4; value unchanged from 31 |

The `emr` and `zip` channels are not built in Milestone 40; such a destination stays recorded as
not sent (`package-questions.md`, P39).

```json
{
  "title": "Documents for the clinic",
  "description": null,
  "items": ["note"],
  "delivery": { "kinds": ["pdf"], "bundle": null }
}
```

The `email` kind sends a link-only message and only `pdf` attaches, at 32 as at 31
(`design-rulings.md`, R45 and R98; part 07 § 3.2). **Ruled 2026-12-24:** publish refuses
a folder that lists both `email` and `pdf`, so the example lists `pdf` alone. At 31 such a
folder sent one message for each kind (`design-rulings.md`, R98 and R191).

## 12. A macro and a macro folder

### 12.1 A macro

`macros/<id>.md`, or `macros/<folder>/<id>.md`: a header, then the macro's verbatim text
(31 part 05 § 8.1).

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| `title` | string, may be `""` | no | the display name | `names.md`, H8 |
| `description` | array of strings | yes | for people only | unchanged from 31 (schema `macro`) |
| `if` | a JSON Logic condition | yes: always | whether the macro is offered | unchanged from 31 (schema `macro`) |
| `format` | `plaintext`, or `markdown` narrowed with `x-layout` | no | the body's text format | 31 schema `macro`; `input-kinds.md`, § Text formats |
| `instruction` | array of strings, at least one | no | where the text goes, written by the author; it holds the macro's own marker exactly once. No default | unchanged from 31 (part 05 § 8.4); `macros-round.md`, M5, M6 and M8 |
| `classifier` | object | yes: the macro has no question | the settings of the classifier that publish generates for the macro (below) | `package-questions.md`, P2 |

The `classifier` struct has what a hand-written classifier node has: the eight members of P2,
and `onEmpty` and the whole `prompt` (`package-questions.md`, P2, P7 and P8;
`open-decisions-proposals.md`, E40; `design-rulings.md`, R68):

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| `producer` | `"generated"` or `"quoted"` | no | as on a node | `package-questions.md`, P8 |
| `format` | `{ "$ref": "judgement", "x-evidence": "none" }` or `{ "$ref": "judgement", "x-evidence": "quoted" }` | no | limited to `judgement` | `package-questions.md`, P8 |
| `using` | string | no | the agent that answers the classifier. Neither the placing node's `using` nor a package default is used | `package-questions.md`, P2 |
| `body` | array of strings | no | the classifier's body, written as a node's body is; publish checks it at each place the macro is placed | `package-questions.md`, P7 |
| `question` | array of strings | no | the macro's question; the engine places it after the body. It follows round 8's rules for a question | `package-questions.md`, P2 and P7; `gates.md`, ruling 13 |
| `prompt` | `{ format, parts, markers }` | no | the whole struct of an agent node (§ 7.2). `parts` may hold parts, as on any agent node. `markers` never acts on a classifier, as on a hand-written one | `design-rulings.md`, R68 and R103; `open-decisions-proposals.md`, E40 |
| `onInvalid` | `{ action, sentence }` | no | as on an agent node (§ 7.1) | `package-questions.md`, P2 |
| `onEmpty` | `{ action, sentence }` | no | as on an agent node (§ 7.1) | `design-rulings.md`, R68; `open-decisions-proposals.md`, E40 |
| `onFailure` | `{ action, sentence }` | no | as on an agent node (§ 7.1) | `package-questions.md`, P2 |
| `expect` | `{ reproducible, reads }` | no | as on a node: `reproducible` names the three leaves `answer`, `reason` and `evidence`; `reads` is as in § 6.4 | `package-questions.md`, P2; `design-rulings.md`, R2 and R68; `open-decisions-proposals.md`, E40 |

- **Publish generates one `judgement` node for each macro with a question, in each node that
  places it.** A macro placed twice in one node still has one classifier (`gates.md`,
  ruling 15).
- **That one classifier is called once.** It is asked when the macro's own `if` holds, the
  placing node runs, and every `if` above at least one of the placements holds. It is not
  called when no placement can be offered. Its answer serves each placement that is offered
  (`open-decisions-proposals.md`, E45; `design-rulings.md`, R17).
- **A macro keeps one question** (`gates.md`, ruling 16, withdrawn option).
- **The engine sends the body, one blank line, then the question,** as for a classifier node
  (`open-decisions-proposals.md`, E41; § 7.2).
- **A question may place `item`,** `{{ item.title }}` included, and publish then refuses any
  placement of that macro outside a loop over a snippet folder (`macros-round.md`, M15;
  `open-decisions-proposals.md`, E42).
- **A snippet is placed in a question as `{{ snippet.<id>.content }}`,** and it must have
  `"if": null` (`open-decisions-proposals.md`, E44; § 7.2).
- **The `body` may place a snippet, with or without an `if`.** A macro placement is refused
  in it (`open-decisions-proposals.md`, E43; part 06 § 13.2).
- **A macro's `classifier` may have `prompt.parts` and place them in its `body`,** as any
  agent node. A part is a member of the header, not a file, so the struct holds it as a node
  does (§ 7.2). R77, which required `null` here, is withdrawn, and so is the part of the
  accepted E43 that refused a part in the body (`design-rulings.md`, R103;
  `package-questions.md`, P7; `design-rulings.md`, R68).
- **An answer of `null` leaves the macro unoffered** (`package-questions.md`, "Following from
  these").
- **A rule reads a `judgement`'s `answer` in four forms only:** `=== true`, `=== false`,
  `=== null` and `!== null`. Publish refuses `!== false`, a bare `!`, `!== true` and a bare
  read. A macro choice's `if`, as in the example below, is a bare read of a required boolean
  that is never `null`; the two cases differ on purpose (`design-rulings.md`, R65; part 03
  § 7). The four forms hold inside a list operation too (`design-rulings.md`, R78).
- **The sentence on how to write a marker is not written in the instruction.** It is the node's
  (`macros-round.md`, M4 and M7).
- **The struct has no `if`.** The macro's own `if` gates its classifier, so the guard for a
  value that can be `null` in the question sits there. Publish refuses the question otherwise
  (`design-rulings.md`, R18).
- **The migration moves a hand-wired classifier into this struct only when the node's own `if`
  is `null` and the node sits beside the one node that places the macro.** Otherwise the
  classifier stays a node, with a notice. So a moved classifier never had an `if` that the
  struct cannot hold. Counted 2026-12-23: of the 9 fixture macros with a
  hand-wired classifier, six move and three stay. One of the three has a classifier with
  an `if`; the other two place their marker through a snippet, and the rewriter follows no
  snippet (`design-rulings.md`, R118 and R135; part 06 § 19; part 09 § 4.7).

- **Each setting is written by the author.** The author writes `prompt.markers` although it
  has no effect on a classifier (`open-decisions-proposals.md`, E40; `design-rulings.md`, R68;
  part 06 § 13.4).
- **The migration writes the values that keep 31:** `onEmpty` from the node's `failIfEmpty`
  (`null` becomes `accept`), `"reads": {}`, `"format": "plaintext"` in `prompt`, the node's
  `ordered`, and the node's own `parts`, carried over as they are
  (`open-decisions-proposals.md`, E40; `design-rulings.md`, R68 and R103).
- **Not checked:** all 9 `judgement` nodes in the fixtures have `"failIfEmpty": null` and
  `"ordered": false`, so no fixture has a sentence to carry over. A judgement is empty only
  when `answer` is `null` and `reason` is blank (§ 7.1); that case was not tried. The generated
  classifier has not been tried on a model (N2) (`open-decisions-proposals.md`, E40).

A macro, `macros/follow_up_advice.md`. Its header:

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
    "body": ["{{ input.consult_draft.content }}"],
    "question": ["Does the note ask the patient to come back for a review?"],
    "prompt": { "format": "plaintext", "parts": null,
                "markers": { "ordered": false, "sentence": true } },
    "onInvalid": { "action": "retry", "sentence": true },
    "onEmpty": { "action": "accept", "sentence": false },
    "onFailure": { "action": "retry", "sentence": true },
    "expect": { "reproducible": { "answer": false, "reason": false, "evidence": false },
                "reads": {} }
  }
}
```

Its body:

```text
Please book a review visit in six weeks. Call the clinic sooner if anything changes.
```

`expect.reproducible` names every leaf of `judgement`. The bare `false` of P2's own example was
shorthand and is wrong (`design-rulings.md`, R2). The `instruction` says what the text is and
where it goes, and does not say how a marker is written (`macros-round.md`, M4, M6 and M7). The
header is the one of part 06 § 13.6.

### 12.2 A macro folder

`macros/<folder>/index.json`. The folder is a namespace, `macro.<folder>.<id>`, and when the
folder and a macro both have an `if`, both must hold (31 part 05 § 8.1). Its items are macro
files with the header of § 12.1.

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| `title` | string, may be `""` | no | the folder's display name | `names.md`, H18 |
| `description` | array of strings | yes | for people only | unchanged from 31 (schema `macro-folder-index`) |
| `items` | array of ids, each once | no | the folder's macros, in order | unchanged from 31 (schema `macro-folder-index`) |
| `if` | a JSON Logic condition | yes: always | whether the folder's macros are offered | unchanged from 31 (schema `macro-folder-index`) |

```json
{
  "title": "Advice texts",
  "description": null,
  "items": ["driving", "diet"],
  "if": null
}
```

## 13. A snippet, a snippet folder and a folder item

### 13.1 A single snippet

`snippets/<id>.md`: a header, then its text, a template (31 part 05 § 6.1). H7 left snippets as
they are apart from `title`.

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| `title` | string, may be `""` | no | the display name | `names.md`, H8 |
| `description` | array of strings | yes | for people only | unchanged from 31 (schema `snippet`) |
| `if` | a JSON Logic condition | yes: always | whether the snippet's text is placed, decided at each placement | unchanged from 31 (part 05 § 6.3); `macros-round.md`, M3 |
| `format` | `plaintext`, or `markdown` narrowed with `x-layout` | no | the body's text format | 31 schema `snippet`; `input-kinds.md`, § Text formats |

Its header:

```json
{
  "title": "House style",
  "description": ["Placed in every drafting prompt."],
  "if": null,
  "format": "plaintext"
}
```

Its body:

```text
Write in short, plain sentences. Do not use abbreviations.
```

### 13.2 A snippet folder

`snippets/<folder>/index.json`.

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| `title` | string, may be `""` | no | the folder's display name | `names.md`, H18 |
| `description` | array of strings | yes | for people only | unchanged from 31 (schema `snippet-folder-index`) |
| `items` | array of ids, each once | no | the folder's items, in the order a loop sees | unchanged from 31 (schema `snippet-folder-index`) |
| `format` | a format name, or a named format narrowed | no | the format each item's `value` is checked against | 31 schema `snippet-folder-index`; `formats.md`, #1426; `names.md`, H21 |

```json
{
  "title": "Section standards",
  "description": ["The sections of a follow-up note, in order."],
  "items": ["history", "plan"],
  "format": "standard_section"
}
```

### 13.3 A folder item

`snippets/<folder>/<item>.md`: a header, then the item's content. The header is
`{ "title": …, "value": { … } }` (`names.md`, H21).

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| `title` | string, may be `""` | no | the item's own name; a loop over the folder names the item by it when it is not empty | `names.md`, H16, H18 and H21 |
| `value` | an object of the folder's `format` | no | the item's fields, as they are read (`item.value.<field>`) | `names.md`, H21 |

- **A folder item has no `if`** (31 part 01 § 5.3).
- **Its body may be empty** (`quick-rulings.md`, #1484).
- **Its `.content` is block Markdown,** whatever the folder's `format` (31 part 05 § 6.2).

Its header:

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

## 14. A format file, a renderer and a test

### 14.1 A format file

`formats/<id>.json`: a JSON Schema in the dialect, with no wrapper; the file name is the id
(31 part 02 § 6.1). A package format's `$id` is derived at publish and never written in source
(31 part 02 § 6.2).

The keywords allowed in a format file. The table lists them and does not order them: the
formatter fixes only a format file's indentation and leaves its keywords in the order the
author wrote (`design-rulings.md`, R248):

| Keyword | Where | Rule | Ruling |
|---|---|---|---|
| `$schema` | required at the file's root | the dialect's id, `urn:consultologist:spec:32:dialect` (below) | 31 part 02 § 3.1; `open-decisions-proposals.md`, E5 |
| `title` | required at the file's root and on every field, which is every property of an object at any depth (§ 3.1) | a string; may be `""` in a package's format, never `""` in a catalogue or built-in format | `names.md`, H18 and H19; `package-questions.md`, P34; `open-decisions-proposals.md`, E7 |
| `description` | anywhere | for people and the model | unchanged from 31 (part 02 § 5.1) |
| `type` | anywhere | one type, or one type plus `"null"` | unchanged from 31 (part 02 § 3.1) |
| `properties`, `required` | on an object | `required` lists every declared property | unchanged from 31 (part 02 § 3.3) |
| `additionalProperties` | on every object | must be `false` | unchanged from 31 (part 02 § 3.3) |
| `items` | on an array | one schema | unchanged from 31 (part 02 § 3.1) |
| `enum` | on a string, an integer or a number | the plain enum; values snake_case | unchanged from 31 (part 02 § 9) |
| `oneOf`, `const` | on a string, in the labelled-enum form only | every branch is `{ "const": …, "title": … }` | unchanged from 31 (part 02 § 9) |
| `anyOf` | unions and nullable references | not at the root of a format sent to a model; at the root of the file that holds the union format of an `if` or a `case` | 31 part 02 § 3.3; `open-decisions-proposals.md`, E57 |
| `$ref` | anywhere | a bare format id, or `#/$defs/<name>`; beside it only `title`, `description` and the keywords of the closed list below | 31 part 02 § 3.1; `input-kinds.md`, § Text formats |
| `$defs` | at the file's root | sub-definitions used inside the file | unchanged from 31 (part 02 § 3.1) |
| `format` | only `"date"`, beside `"type": "string"` | the built-in `date` | unchanged from 31 (part 02 § 3.1) |
| `contentMediaType` | at a text format's root | `text/plain` or `text/markdown` | unchanged from 31 (part 02 § 5.1) |
| `x-patientData` | on a number or date leaf | only the value `false` (below) | `names.md`, ruling 22; `patient-data.md`, ruling 9; `design-rulings.md`, R31 |

A keyword outside the dialect is refused at publish (31 part 02 § 3.1). 31's `x-markdown` is
replaced by `x-layout` (`input-kinds.md`, § Text formats).

**The closed list of what may sit beside a `$ref`,** checked at publish
(`input-kinds.md`, § Text formats):

| Keyword | Beside a reference to | Values | Kind | Ruling |
|---|---|---|---|---|
| `x-layout` | `markdown` | `"block"` or `"inline"`; required, with no default. A bare `markdown` is refused | distinguishing: the values must match exactly | `input-kinds.md`, § Text formats |
| `properties.media_type.enum` | `document`, `image` | a subset of the catalogue format's media types (below) | restricting: the narrower type fits where the wider is expected | `input-kinds.md`, § The file model; `design-rulings.md`, R8; `open-decisions-proposals.md`, E11 |
| `x-evidence` | a format with a member that is the `evidence` list or `null` | `"none"` or `"quoted"`; required at each use of such a format | restricting | `producers.md`, round 2 |
| `x-patientData` | a number or date leaf | `false` only | `mark`: not a new type; a marked number fits wherever a number is expected, and the reverse (`design-rulings.md`, R164) | `patient-data.md`, ruling 9; `package-questions.md`, P44 |

- **A type string shows `"x-evidence": "none"` as `{no evidence}`:** `judgement {no evidence}`.
  Every other keyword value is shown as written, as in `finding {quoted}`. `x-patientData` is
  not shown in a type string. The stored value stays `none`; renaming it was offered and not
  taken (`design-rulings.md`, R66; part 02 § 1.4).
- **`x-patientData` is written on a leaf in a format file, or in the narrowing where a named
  format is used,** and nowhere else. It is refused on a boolean, enum or constant, on a plain
  `string` and every text format, and on the built-in `number` and `date` themselves
  (`patient-data.md`, rulings 3 and 9).
- **A leaf inside an object format is marked on the leaf itself, in the package's own format
  file,** as `{ "type": "number", "x-patientData": false }`. A package cannot mark a leaf of a
  catalogue format (`design-rulings.md`, R31).
- **The mark is in `formatHash` and not in `typeHash`** (`design-rulings.md`, R31).
- **The new catalogue formats' fields follow the case rule:** `media_type` in `document` and
  `image`, `start_ms` and `end_ms` in `transcript` (`design-rulings.md`, R8).
- **The catalogue's media types** are `application/pdf` and
  `application/vnd.openxmlformats-officedocument.wordprocessingml.document` for `document`, and
  `image/jpeg` and `image/png` for `image`. TIFF is not an `image` value
  (`open-decisions-proposals.md`, E11; part 02 § 2.3).
- **A file's value is the closed object `{ media_type, size, sha256 }`,** and nothing more
  (`open-decisions-proposals.md`, E12; § 18.1).
- **A package's format file is an object, an array, an enum** (plain or labelled, nullable or
  not) **or a union file.** Any other scalar file, such as a nullable number or a bare `string`,
  is refused, with 31's sentence (`open-decisions-proposals.md`, E4; 31 part 02 § 4;
  part 02 § 1.2).
- **A union file has `anyOf` at its root and no `type`.** It is the format an `if` or a `case`
  names when its bodies return different formats, as in the last example below. It is never an
  input's format and is never sent to a model (`open-decisions-proposals.md`, E57; the row
  `anyOf` above; part 02 § 2.2).
- **`x-` keywords are stripped from the format sent to a model** (`input-kinds.md`, § Text
  formats).
- **The same narrowing form is what a `format` member holds** on a node, an input, a snippet, a
  macro, a renderer or a deliverable: a name, or `{ "$ref": "<name>", <keywords> }`
  (`formats.md`, #1426).
- **A format file may still nest shapes within itself** (`formats.md`, #1426).
- **Field names follow the id pattern, with no reserved names;** `title` is allowed as a field
  name (31 part 02 § 5.3; `names.md`, H17).

**The dialect's id at 32 is `urn:consultologist:spec:32:dialect`.** The rewriter rewrites every
format file's `$schema` to it, by rule, with no notice. The step lands in the first plan that
changes the dialect, not in the scaffold, which keeps 31's ids until then ("Dialect and built-in
format ids stay `urn:consultologist:spec:31:…`", `plan-01-scaffold.md`, D6). The built-in format
ids move to `spec:32` in the same step (`open-decisions-proposals.md`, E5). Not checked: which
plan is the first to change the dialect; the proposal takes it to be the renames plan, where
`title` becomes required.

An object format, `formats/standard_section.json`:

```json
{
  "$schema": "urn:consultologist:spec:32:dialect",
  "title": "Section standard",
  "type": "object",
  "description": "What one section of the note is called and which standard it follows.",
  "required": ["heading", "standard_year", "opening"],
  "additionalProperties": false,
  "properties": {
    "heading": { "type": "string", "title": "Heading" },
    "standard_year": { "type": "number", "title": "Year of the standard", "x-patientData": false },
    "opening": { "anyOf": [ { "$ref": "markdown", "x-layout": "inline" }, { "type": "null" } ],
                 "title": "Opening line" }
  }
}
```

An enum that was inline at 31 is a file at 32, `formats/visit_kind.json`:

```json
{
  "$schema": "urn:consultologist:spec:32:dialect",
  "title": "Kind of visit",
  "type": "string",
  "oneOf": [
    { "const": "new_patient", "title": "New patient" },
    { "const": "follow_up", "title": "Follow-up" }
  ]
}
```

The union format of an `if` or a `case` whose bodies return different formats is a file too,
with `anyOf` at its root and one branch for each format a body returns. When every body returns
one format, the node names that format and no file is needed. The rewriter makes the file for a
31 node with an inline union, names it from the node's id, and writes a notice
(`open-decisions-proposals.md`, E57; `design-rulings.md`, R28). Not counted: how many fixture
`if` or `case` nodes have bodies of different formats. `formats/note_or_class.json`:

```json
{
  "$schema": "urn:consultologist:spec:32:dialect",
  "title": "Note or class",
  "anyOf": [ { "$ref": "plaintext" }, { "$ref": "classification" } ]
}
```

### 14.2 A renderer

`renderers/<id>.md`: a header, then its template, which reads only the piped value
(31 part 05 § 5.1).

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| `title` | string, may be `""` | no | the display name | `names.md`, H8 and H18 |
| `kind` | `"rendered"` | no | the mechanism | unchanged from 31 (schema `renderer`) |
| `description` | array of strings | yes | for people only | unchanged from 31 (schema `renderer`) |
| `accepts` | a format name, or a named format narrowed | no | the format the renderer accepts | `names.md`, H5; `formats.md`, #1426 |
| `format` | `plaintext`, or `markdown` narrowed with `x-layout` | no | the text format of what the renderer returns | 31 schema `renderer`; `input-kinds.md`, § Text formats |

Its header:

```json
{
  "title": "Section heading",
  "kind": "rendered",
  "description": null,
  "accepts": "standard_section",
  "format": { "$ref": "markdown", "x-layout": "block" }
}
```

Its body:

```text
## {{ value.heading }}
```

### 14.3 A test file

`tests/<id>.json`: one offline test, plain JSON (31 part 07 § 8.1). A node's `expect` and a
test's `expect` both keep the name (`names.md`, H12).

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| `title` | string, may be `""` | no | the test's display name | `names.md`, H18 |
| `description` | array of strings | yes | what the test pins | unchanged from 31 (schema `test`) |
| `inputs` | object keyed by input id | no | a fictional value for every declared input, or `null` for an optional one left unset (below) | 31 schema `test`; `package-questions.md`, P21 |
| `profile` | object keyed by profile field | no | a fixed fictional value for exactly the fields the package needs; `{}` when none | unchanged from 31 (schema `test`) |
| `run` | object keyed by run fact | no | `locale`, and a fixed value for exactly the other run facts the package reads | 31 schema `test`; `design-rulings.md`, R55 |
| `run.locale` | string, one of the supported locales | no | the locale the test runs under; required in every test | `design-rulings.md`, R55 |
| `outputs` | object keyed by stub key | no | a stubbed value for every `agent`, `detect` and `retrieve` node instance that runs, a generated classifier included, each under its row key | 31 part 07 § 8.2; `design-rulings.md`, R187 and R196 |
| `expect` | object | no | the expectations; every member is optional, and `{}` checks only that the run completes | unchanged from 31 (part 07 § 8.3); `names.md`, H12 |

The members of `expect`, each optional and unchanged from 31 except where a row says so
(schema `test`; part 07 § 8.3):

| Member | Type | Checks |
|---|---|---|
| `ran` | array of row keys | these instances completed |
| `skipped` | array of row keys | these instances were skipped |
| `decisions` | object, decision id (`<owner row key>/if:<site>`) to a boolean, or for a `case` its branch's 1-based position as text or `"else"` | each listed condition's result; publish refuses a key that names no decision of the package (`design-rulings.md`, R241) |
| `loops` | object, row key to `{ count }` or `{ passes, stopped }` | loop counts, a `while`'s passes and how it stopped |
| `values` | object, row key to a JSON value | `computed` values, compared as canonical JSON |
| `prompts` | object, row key to `{ text }` or `{ hash }` | the sent text of an agent node's prompt |
| `checks` | object, check row key to `{ pass }` | check results |
| `deliverables` | object, deliverable key to `{ state, text }`, `{ state, hash }` or `{ "state": "skipped" }` | each deliverable's state and its composed text or hash |

- **A test gives the value an input ends up with, never a real file:** pinned text for an
  extraction, the rows, the turns, or a made-up description (media type, size, hash) for a file
  read as `.value` (`package-questions.md`, P21).
- **A test that supplies a file with no pinned text is refused,** so tests never run OCR
  (`input-kinds.md`, § Extraction).
- **A stubbed reply holds the numbered marker,** since it stands for what a model wrote
  (`migration-round.md`, A13).
- **A test's `run` gains `locale`, and it is required.** Its value is one of the supported
  locales, `en-CA` and `fr-CA` at first (`design-rulings.md`, R55; `input-kinds.md`, § The
  locale). This ends 31's `"run": {}` (`design-rulings.md`, the note on R55 under R64).
- **The migration writes `"locale": "en-CA"` in every test's `run`** (`design-rulings.md`, the
  note on R55 under R64; part 09 § 4.10, step 60a). The fixtures have no test an author wrote
  (`audit.md`, fact 7), so the step acts on none today.

Three things about a 32 test are not ruled; each is in the last section: where the pinned text
of an extraction sits when the same input is also read as `.value`; the stub for a `detect` or
`retrieve` node; and the stub key of a generated classifier.
**Ruled 2026-12-24:** all three. A file input's test value is the object `{ value, content }`,
with `content` required exactly when the input has `source.extract` and refused otherwise
(`design-rulings.md`, R184). A `detect` or `retrieve` node is stubbed as an agent node is, under
its row key in `outputs`, and a test never calls a service (`design-rulings.md`, R196). A
generated classifier's stub key is its row key. Its rooted key is the placing node's key, a
dot, and the macro's id (`node.draft_plan.follow_up_advice`), and the row key follows as for
any node (`node.sections.draft.follow_up_advice:2`) (`design-rulings.md`, R187).
**Ruled 2026-12-25:** a blocked or held deliverable is pinned by `text` or `hash`, and a state
alone is allowed only for `skipped` (`design-rulings.md`, R243). A test's values are treated
as the real thing is: an input's text and a file's `content` are converted to `\r\n` on
arrival, a stubbed reply as a model's reply is, a `detect` stub's offsets count as the
service reports them, and an expected `text` is converted before it is compared
(`design-rulings.md`, R245).

```json
{
  "title": "A follow-up visit with the advice",
  "description": ["The plan is drafted and the note is released."],
  "inputs": {
    "consult_draft": "Seen for review of blood pressure. Readings at home are steady (fictional).",
    "visit_kind": "follow_up",
    "include_follow_up": false
  },
  "profile": { "signature": "Dr A. Sample" },
  "run": { "locale": "en-CA" },
  "outputs": {
    "node.draft_plan": "Continue the present tablets. Review in six weeks."
  },
  "expect": {
    "ran": ["node.draft_plan"],
    "deliverables": { "deliverable.note": { "state": "released", "text":
      "Continue the present tablets. Review in six weeks." } }
  }
}
```

## 15. The profile

`profile.json` is the registry's closed list of profile fields and their preview values
(31 part 06 § 10.1). It is not part of a package.

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| `specVersion` | integer | no | `32` | 31 schema `profile`, with 32's number |
| `title` | string, never `""` | no | the file's display name; never empty, since it is a registry file | `open-decisions-proposals.md`, E20; `names.md`, H15 and H18; `package-questions.md`, P34 |
| `fields` | object with exactly `name`, `credentials`, `organisation`, `signature`, `closing` | no | the closed profile list | unchanged from 31 (schema `profile`) |
| `fields.<name>.format` | `string`, `plaintext` or `{ "$ref": "markdown", "x-layout": "block" }` | no | the field's format | 31 schema `profile`; `input-kinds.md`, § Text formats |
| `fields.<name>.title` | string | no | the field's name | `names.md`, H8 and H18 |
| `fields.<name>.preview` | string | no | the fictional value the Editor previews it with | unchanged from 31 (schema `profile`) |
| `previewTimeZone` | string | no | the time zone the Editor previews `run.date` in | unchanged from 31 (schema `profile`) |

**`profile.json` carries a required `title` at its top,** a string, and never `""`. H18 lists
"the profile" among the files that need one; at 31 its only `label`s are on the fields
(`open-decisions-proposals.md`, E20). Not checked: H18's "the profile" could mean only the
fields' labels. Nothing shows this title on a screen yet.

```json
{
  "specVersion": 32,
  "title": "Profile",
  "fields": {
    "name": { "format": "string", "title": "Name", "preview": "Dr A. Sample" },
    "credentials": { "format": "string", "title": "Credentials", "preview": "MD" },
    "organisation": { "format": "string", "title": "Organisation",
                      "preview": "Sample Clinic" },
    "signature": { "format": { "$ref": "markdown", "x-layout": "block" }, "title": "Signature",
                   "preview": "Dr A. Sample" },
    "closing": { "format": { "$ref": "markdown", "x-layout": "block" }, "title": "Closing line",
                 "preview": "Please call the clinic with any questions." }
  },
  "previewTimeZone": "America/Toronto"
}
```

## 16. Index files

The plain `index.json` of `nodes/`, `checks/`, `functions/`, `renderers/`, `snippets/`,
`macros/`, `formats/`, `tests/` and of a function's four definition folders
(31 schema `index`). The index of a deliverables folder, a macro folder and a snippet folder add
members and are in §§ 11.2, 12.2 and 13.2.

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| `title` | string, may be `""` | no | the folder's display name | `names.md`, H18 |
| `description` | array of strings | yes | for people only | unchanged from 31 (schema `index`) |
| `items` | array of ids, each once | no | the folder's members by bare id, in order; `[]` when the folder defines nothing | unchanged from 31 (schema `index`) |

```json
{
  "title": "",
  "description": null,
  "items": ["draft_plan", "sections", "refine"]
}
```

## 17. The catalogue entries

A node names an entry with `using`; the node's `kind` picks the file. The member tables and the
four examples below are those of `open-decisions-proposals.md`, E29, as the owner accepted them
(`design-rulings.md`, R71 to R76). Every key is camelCase, every name and value we choose is
snake_case, and every member is written (`open-decisions-proposals.md`, E29).

**The file is the same for all four kinds** (`open-decisions-proposals.md`, E29;
`design-rulings.md`, R71):

| Member | Type | Null | Meaning |
|---|---|---|---|
| `version` | string | no | the catalogue release |
| `current` | object: each name to its one current version, an integer | no | the version publish pins for a name |
| `agents`, `detectors`, `services` or `models` | object keyed by name and then by version | no | the kind's entries; versions are integers written as keys (`producers.md`, rounds 3 and 5) |

- **`current` sits beside the entries, not inside one.** A release marks the current version by
  writing it there. So an old version's entry and its hash never change when a new one becomes
  current (`design-rulings.md`, R71).
- **All four files have `current`.** A service and a model have one current version too: `using`
  and an agent's `model` hold a name only, and publish must pick one version to pin
  (`open-decisions-proposals.md`, E29; `design-rulings.md`, R71; `producers.md`, round 11).

**Every entry of every kind has `title` and `description`,** flat
(`open-decisions-proposals.md`, E29; `design-rulings.md`, R71):

| Member | Type | Null | Meaning |
|---|---|---|---|
| `title` | string, never `""` | no | the name shown; the failure sentences take it from the entry |
| `description` | array of lines | yes | the author's note |

**The `retry` struct** is written on every entry that `using` can name: an agent, a detector
and a service. A `models.json` entry carries none (`names.md`, G25, H6, H14 and H35).

| Member | Type | Null | Meaning | Ruling |
|---|---|---|---|---|
| `retry` | `{ error, capacity }` | no | the entry's own retry numbers, keyed by what failed | `names.md`, H6 and H14 |
| `retry.error.attempts` | integer, at least 1 | yes | attempts in all after a `server_error`, `timeout` or `connection` failure; 1 is one attempt with no second try | `names.md`, H14 and G28 |
| `retry.capacity.waitMinutes` | integer, 0 or more | yes | minutes of waiting in all after a `capacity` failure; 0 is "do not wait" | `names.md`, H14 and G28 |

- **`null` means the entry sets no number of its own and the engine's setting applies,** which
  the operator can change at once. A number is pinned with the entry's version and reaches a
  package when it is published again (`names.md`, G25 and G28).
- **Every entry starts with `null` for both** (`names.md`, G27).

**A catalogue entry writes a format exactly as a node does:** a name, or a named format
narrowed where it is used (`formats.md`, #1426; `design-rulings.md`, R76). Round 3's bare
`{ "$ref": … }` is replaced (`design-rulings.md`, R76).

**The catalogue's own publish makes two checks** (`open-decisions-proposals.md`, E29;
`design-rulings.md`, R72 and R74): `logsQueries` must be `false`; and a `formats` item that
needs `x-evidence` or `x-layout` must carry it. The third check of E29, on an argument sent in
the address, is gone: no argument is sent there (`design-rulings.md`, R104; § 17.3).

### 17.1 An agent

An agent entry has nine members of its own, beside `title` and `description`
(`open-decisions-proposals.md`, E29; `design-rulings.md`, R72, R134, R183 and R230). All nine
are in the table and in the example below. The ninth, `deployedName`, holds the name the
agent is deployed under in the model service; it is written for every agent, and an entry
without it is refused (`design-rulings.md`, R134 and R230):

| Member | Type | Null | Meaning |
|---|---|---|---|
| `producers` | array of `generated`, `quoted` | no | the producers it serves |
| `formats` | array; each item a format name or a narrowed reference | no; may be `[]` | the catalogue and built-in formats it writes, as a node's `format` writes them (`producers.md`, round 10; `design-rulings.md`, R76) |
| `anyPackageFormat` | boolean | no | `true`: the agent also writes any format a package defines, as `custom_json` does |
| `model` | a `models.json` name | no | the model entry, by name only (`producers.md`, round 11) |
| `definitionHash` | string | no | the hash of the agent's definition file that this version was released with (`design-rulings.md`, R57) |
| `strictRejects` | array of keywords | no; may be `[]` | the keywords its provider's strict mode rejects; unchanged from 31 (schema `agents`) |
| `retry` | the struct above | no | its retry numbers (`names.md`, H14) |
| `mediaTypes` | array of media types | no; `[]` for text only | the media types of a file the agent accepts as a message part. Publish refuses a file part whose media type is not listed (`design-rulings.md`, R183; part 02 § 2.3) |
| `deployedName` | string | no | the name the agent is deployed under in the model service, which allows letters, digits and hyphens only; nothing is derived from the catalogue name (`design-rulings.md`, R134 and R230) |

- **`mediaTypes` is always written.** The five starting agents write `[]`: read in 31, no
  entry declares what an agent accepts, and no file's bytes reach a model
  (`design-rulings.md`, R183).
- **`anyPackageFormat` is the proposal's `packageFormats`, renamed** (`design-rulings.md`, R72).
- **An agent's instructions, schema mode and reasoning effort stay in its definition file.**
  They are not members of the entry. The entry holds what publish reads, and the hash of the
  definition it was released with (`design-rulings.md`, R57). Round 11 of `producers.md` listed
  the three among what an entry holds; R57 is the later ruling.
- **Its decoding settings and its seed stay in the definition file too.** The entry has no
  member for them, and `definitionHash` covers them (`producers.md`, round 11;
  `open-decisions-proposals.md`, E29). Not said: where publish then reads them for its note on a
  node that expects to repeat.
- **The catalogue starts with 31's five agents under snake_case names:** `test_json`,
  `judgement`, `classification`, `concept_extraction` and `custom_json`
  (`design-rulings.md`, R56).
- **An agent is added only when a slice needs one** (`design-rulings.md`, R56).
- **`concept_extraction` is dropped in the slice that replaces the four concept nodes**
  (`design-rulings.md`, R56). From then the catalogue refuses any agent definition with tools
  (`producers.md`, round 9).
- **The agent `test_json` is renamed `text_writer`, in the renames plan.** R82's check is
  made: the catalogue name need not equal the deployed name, since the entry holds the
  deployed name in a member of its own. The model service allows no underscore in a name,
  so no snake_case catalogue name could be one (`design-rulings.md`, R82 and R134).
- **Not ruled:** whether an entry may still say it has tools before that slice. E29 leaves it
  out (`open-decisions-proposals.md`, E29, "Not checked").

```json
{
  "version": "v2027.01.1",
  "current": { "note_writer": 3 },
  "agents": {
    "note_writer": {
      "3": {
        "title": "Note writer",
        "description": null,
        "producers": ["generated"],
        "formats": ["plaintext", { "$ref": "markdown", "x-layout": "block" }],
        "anyPackageFormat": false,
        "model": "drafting_model",
        "definitionHash": "sha256:0000",
        "strictRejects": ["format"],
        "retry": { "error": { "attempts": null }, "capacity": { "waitMinutes": null } },
        "mediaTypes": [],
        "deployedName": "note-writer"
      }
    }
  }
}
```

The agent `note_writer`, the model name and the hash are invented for the example
(`open-decisions-proposals.md`, E29, "Not checked").

### 17.2 A detector

A detector entry has eight members of its own, beside `title` and `description`
(`open-decisions-proposals.md`, E29; `design-rulings.md`, R73):

| Member | Type | Null | Meaning |
|---|---|---|---|
| `service` | string | no | the service it calls, by name; no address (`producers.md`, round 3) |
| `apiVersion` | string | no | the service's API version |
| `model` | a `models.json` name | no | the model entry, which holds the pinned model version (`producers.md`, round 11) |
| `inputs` | object keyed by argument; each `{ title, description, format }` | no | what a node's `with` is checked against, shaped as a function's `inputs` (§ 9; `names.md`, G20; `design-rulings.md`, R4) |
| `format` | a format name | no | the one catalogue format it returns, written as a node writes it (`design-rulings.md`, R76) |
| `limits` | array of lines, at least one | no | what it was measured on, the score and the known misses (`producers.md`, round 3: "`limits` is a required member") |
| `timeoutSeconds` | integer, 1 or more | yes: it is not called as a job | the time allowed for a polled job (`producers.md`, round 4) |
| `retry` | the struct above | no | its retry numbers (`names.md`, H14) |

- **No service address is in the catalogue;** the engine's configuration holds it
  (`producers.md`, round 3).
- **The one argument is named `text` on every detector.** An entry declares exactly one
  argument, and it is the text the detector reads. Its format is `string`, which every text
  format fits (`open-decisions-proposals.md`, E29; `design-rulings.md`, R73).
- **The entry names a model entry and carries no `modelVersion`.** Round 11 replaces round 3
  here. A new model version from the service is a new version of the model entry, not of the
  detector's entry (`design-rulings.md`, R73; § 17.4).
- **A package is still published again before it runs on the new model**
  (`package-questions.md`, P25; `design-rulings.md`, R73).
- **Not ruled:** a detector's size limit for `too_long`. E29 leaves it out
  (`open-decisions-proposals.md`, E29, "Not checked").

```json
{
  "version": "v2027.01.1",
  "current": { "health_text": 1 },
  "detectors": {
    "health_text": {
      "1": {
        "title": "Health text detector",
        "description": null,
        "service": "azure_language_healthcare",
        "apiVersion": "2023-04-01",
        "model": "health_text_model",
        "inputs": { "text": { "title": "Text", "description": null, "format": "string" } },
        "format": "health_findings",
        "limits": ["Measured on eight fictional notes; misses a hedge far from the drug name."],
        "timeoutSeconds": 300,
        "retry": { "error": { "attempts": null }, "capacity": { "waitMinutes": null } }
      }
    }
  }
}
```

The `120` seconds is invented and not checked (`open-decisions-proposals.md`, E29,
"Not checked").

### 17.3 A service

A service entry has seven members of its own, beside `title` and `description`
(`open-decisions-proposals.md`, E29; `design-rulings.md`, R74, R154 and R230). The seventh,
`keyHeader`, says whether a key is needed and in which header it travels; the entry never
holds the key:

| Member | Type | Null | Meaning |
|---|---|---|---|
| `requests` | array, at least one, of `{ method, path, contentType, body }` | no | each request it makes, in order; `contentType` is the reply's expected type; `path` may hold `{edition}`; `body` is an object of the fixed members of that request's body, always written and `{}` for none, to which the engine adds the node's arguments (`producers.md`, round 4; `design-rulings.md`, R39 and R223) |
| `inputs` | object keyed by argument; each `{ title, description, format }` | no | as a detector's; it types the node's `with`. Every argument goes in the request's body (`producers.md`, round 4; `design-rulings.md`, R104) |
| `format` | a format name | no | the one catalogue format it returns, written as a node writes it (`producers.md`, rounds 4 and 5; `design-rulings.md`, R76) |
| `edition` | string | yes: the service has no editions | the pinned edition, held by the entry and pinned through `lock.json` at publish (`package-questions.md`, P24) |
| `logsQueries` | boolean, only `false` | no | the required statement that the service logs no queries (`producers.md`, round 4) |
| `retry` | the struct above | no | its retry numbers (`names.md`, H14) |
| `keyHeader` | string | yes: the service needs no key | the name of the header that carries the key. The key itself is the secret setting `Services__<entry name>__Key`, required exactly when this member is not `null` (`design-rulings.md`, R154 and R230) |

- **`requests` states the routes and each request's fixed members.** How one reply feeds the
  next request is engine code for each entry; no declarative form is ruled
  (`design-rulings.md`, R74). A fixed member, such as the SNOMED search's `activeFilter: true`
  and its limit of five, is written in the request's `body`, so a change to it is a new
  version of the entry and not a change in engine code (`design-rulings.md`, R221 and R223).
  The catalogue's own check refuses an entry where a key of a request's `body` is also a key
  of its `inputs` (`design-rulings.md`, R231). The SNOMED entry's first request also carries
  `"language": ["en"]`: the lookup is English in Milestone 40 (`design-rulings.md`, R229).
- **The edition is not an argument of the node's `with`.** The entry holds it, and a request's
  `path` carries it as `{edition}` (`package-questions.md`, P24; `open-decisions-proposals.md`,
  E29).
- **A new edition is a new version of one entry.** No package is edited, and a published package
  keeps the edition it was published with. Two editions needed side by side are two entries
  (`package-questions.md`, P24).
- **A service names no model entry:** it has no model (`producers.md`, round 11).
- **Every argument of a `detect` or `retrieve` node goes in the request's body.** Nothing from
  a job is written in an address. An argument has no `sentIn` member: R74's member is gone, and
  with it the catalogue's check on `address` (`design-rulings.md`, R104, which changes R21 and
  R74).
- **A service entry may only use routes that take its arguments in the body.** A service that
  can only be asked through its address cannot be used (`design-rulings.md`, R104).
- **A SNOMED search by term is two requests, both `POST`.** The first takes the term in the
  body. The second is `POST /browser/{branch}/concepts/bulk-load`, with the ids in the body, in
  place of the `GET` with `conceptIds` in the address (`design-rulings.md`, R39 as changed by
  R104; part 04 § 5.3). The second route was called on 2026-12-23 on branch `MAIN` and answered 200
  (`design-rulings.md`, the note on R124 to R126); not with five ids, and not on a dated branch.
  **Measured 2026-12-24 by the other agent:** with five ids it returns all five, and on the
  dated path `MAIN/2025-11-30` both routes answer as on `MAIN` (`design-rulings.md`, "The 32
  lookup measured on the server").

```json
{
  "version": "v2027.01.1",
  "current": { "snomed_search": 1 },
  "services": {
    "snomed_search": {
      "1": {
        "title": "SNOMED CT search",
        "description": null,
        "requests": [
          { "method": "POST", "path": "/MAIN/{edition}/concepts/search",
            "contentType": "application/json",
            "body": { "activeFilter": true, "limit": 5, "language": ["en"] } },
          { "method": "POST", "path": "/browser/MAIN/{edition}/concepts/bulk-load",
            "contentType": "application/json", "body": {} }
        ],
        "inputs": {
          "term": { "title": "Term", "description": null, "format": "string" }
        },
        "format": "concept_candidates",
        "edition": "2025-11-30",
        "logsQueries": false,
        "retry": { "error": { "attempts": null }, "capacity": { "waitMinutes": null } },
        "keyHeader": "X-Snowstorm-Key"
      }
    }
  }
}
```

The first path is the route R39 measured, sent to `MAIN/2025-11-30`; its `{edition}` form
is the example's own. The second is the route R104 names, with `MAIN/{edition}` written for
its branch; it was called on branch `MAIN` on 2026-12-23 and answered 200, not on a dated
branch (`design-rulings.md`, R39, R104 and the note on R124 to R126).

### 17.4 A model entry

A model entry has three members of its own, beside `title` and `description`
(`open-decisions-proposals.md`, E29; `design-rulings.md`, R75):

| Member | Type | Null | Meaning |
|---|---|---|---|
| `identity` | `{ name, version }`, both strings | no | the publisher's own name and version of the model |
| `weights` | `{ open, hash, source, quantisation }` | `open` is a boolean, never `null`; the other three may be `null` | open or closed weight; the released files' hash, where they came from, and the quantisation |
| `software` | `{ name, version }` | both may be `null` | the inference software and its version |

- **For a closed-weight model `open` is `false`,** and the hash, the source, the quantisation
  and the software are `null`, meaning not known (`design-rulings.md`, R75). The health text
  service's model entry is one such: `identity.version` holds its pinned model version
  (`producers.md`, round 11; `design-rulings.md`, R73).
- **It carries no `retry`** (`names.md`, H35).
- **A definition names the model's id only.** The entry's version is fixed for a package at
  publish, through `lock.json` (`producers.md`, round 11).
- **A hosted model's identity is declared, not verified** (`producers.md`, round 11).

```json
{
  "version": "v2027.01.1",
  "current": { "drafting_model": 2, "health_text_model": 1 },
  "models": {
    "drafting_model": {
      "2": {
        "title": "Drafting model",
        "description": null,
        "identity": { "name": "example-open-model", "version": "2026-10-01" },
        "weights": { "open": true, "hash": "sha256:0000", "source": "example.org/models",
                     "quantisation": "q8" },
        "software": { "name": "example-server", "version": "1.4.0" }
      }
    },
    "health_text_model": {
      "1": {
        "title": "Text Analytics for health",
        "description": null,
        "identity": { "name": "text_analytics_for_health", "version": "2023-12-01" },
        "weights": { "open": false, "hash": null, "source": null, "quantisation": null },
        "software": { "name": null, "version": null }
      }
    }
  }
}
```

The model names, `q8` and the hash are invented and not checked
(`open-decisions-proposals.md`, E29, "Not checked").

## 18. Read paths and placement forms

### 18.1 `.value`, `.content` and `.title`

| Read | Gives | Ruling |
|---|---|---|
| `input.<id>.value`, `node.<id>.value` | the raw value | unchanged from 31 (part 02 § 2.1) |
| `input.<id>.content`, `node.<id>.content`, `snippet.<id>.content` | the text of a text format | unchanged from 31 (part 02 § 2.1) |
| `input.<id>.value.title`, `node.<id>.value.title`, `item.value.kind.title` | a labelled enum's chosen title | `names.md`, H32 |
| `item.value.title` | the author's own field named `title` on an object | `names.md`, H17; 31 part 02 § 5.3 |
| `item.title` | the item's own name, inside a loop; in a rule a `string` that is never `null` | `names.md`, H23; `open-decisions-proposals.md`, E25 |
| `input.<id>.title`, `node.<id>.title` | refused at publish for now | `names.md`, H33 |
| `snippet.<folder>.<item>.title` | refused at publish for now | `names.md`, H34 |

**The rule for `.title`:** before `.value` it is the thing's own name, and after `.value` it
belongs to the data (`names.md`, H32). A thing's own name is shown by screens and is not read by
a path; the one exception is `item.title` (`names.md`, H33 and H23).

- **Each element of a loop's `.items` carries `title` in place of `label`** (`names.md`, H23).
- **`item.title` never holds patient data,** since no name is drawn from an input or a model's
  output (`names.md`, H30).
- **A bare `input.<id>` or `node.<id>` is refused,** as at 31 (31 part 02 § 2.1).
- **`.content` on a file input exists only where `source.extract` is set.** A file input with
  `extract: null` has only `.value`, and publish refuses a `.content` read of it
  (`input-kinds.md`, § Extraction).
- **In a prompt, `.value` of a file sends the file as a message part, and `.content` sends its
  text** (`input-kinds.md`, § The file model).
- **Anywhere else, `.value` of a file is the closed object `{ media_type, size, sha256 }`.** A
  rule or a template reads its members as it reads any object's
  (`input.referral_letter.value.media_type`). A `rendered` node and a deliverable never hold
  the file's bytes or its text (`open-decisions-proposals.md`, E12; part 02 § 2.3).
- **`.stopped`, `.passes` and `.history` of a flow node skipped by its own `if` read `null`,**
  as its `.value`, `.items` and `.content` do (`open-decisions-proposals.md`, E50; § 8).

**`title`, `instruction` and `text` are reserved ids,** in singular and plural, as every reserved
word is. 31 reserves `value` and `content` because they are members a reference reads (31 part 01
§ 6). At 32 a path also reads `.title`, `.instruction` and `.text`, and a macro in a folder
could be named `instruction` (`macro.<folder>.instruction`). The six ids added to 31's list:

```json
["title", "titles", "instruction", "instructions", "text", "texts"]
```

- **The rewriter renames an id that becomes reserved,** rewrites every reference, and writes a
  notice for each, as 31's migration did (`open-decisions-proposals.md`, E21).
- **A field of a format named `title` or `text` stays allowed** (`names.md`, H17;
  `open-decisions-proposals.md`, E21).
- **Not counted:** how many ids in the fixtures or live packages are one of the six. 31's list
  does not hold every member a path reads (`stopped` and `history` are not on it), so the rule
  is not applied uniformly at 31.

### 18.2 Placements

Snippets, macros and parts follow one rule: a placement names the member it places, and the bare
form is refused (`macros-round.md`, M2 and M9).

| Placed | Written | Refused | Ruling |
|---|---|---|---|
| a snippet's text | `{{ snippet.<id>.content }}`; in a folder, `{{ snippet.<folder>.<id>.content }}` | a bare `snippet.<id>` | unchanged from 31 (part 05 § 6.3) |
| a macro's instruction | `{{ macro.<id>.instruction }}` | a bare `{{ macro.<id> }}` | `macros-round.md`, M2 and M8 |
| a part's text | `{{ part.<id>.text }}` | a bare `{{ part.<id> }}` | `macros-round.md`, M9 |

- **The block form `{{~ … }}` alone on a line and the inline form `{{ … }}` both stay**
  (31 part 05 § 2.6).
- **A macro and a part may each be placed any number of times in one template**
  (`placements.md`, "Placed more than once").
- **What may nest** (`placements.md`, "What may nest"): a part's text may place another part of
  the same node, a macro and a snippet; a macro's instruction may place another macro and a
  snippet, never a part; a macro's body may place a snippet only; a snippet may place whatever
  its host may place. A cycle is refused at publish, and nesting is capped at 15.
- **A `rendered` node and a deliverable read no `macro.*`** (`macros-round.md`, M3).

### 18.3 The marker

- **In source, the marker is `macro.<id>.content`,** written once in the macro's own
  `instruction` as `{{~ macro.<id>.content }}` or `{{ macro.<id>.content }}`. It is a marker
  only, never the text (`macros-round.md`, M3; 31 part 05 § 8.4).
- **The source files hold no placement numbers.** The engine numbers each placement when it
  renders (`placements.md`, "Numbers").
- **What the model sees and writes is the numbered marker, `macro.<id>.<n>.content`,** for every
  placement, a macro placed once included. Each placement has a fixed number in template order,
  counted across everything the node's text could place (`placements.md`, "Numbers").
- **A number cannot be an id,** so it never clashes with a folder name (`placements.md`,
  "Numbers").

## 19. Changes from 31

Every renamed, regrouped, added or removed member. "All" means every file kind that had the
member.

| Where | 31 | 32 | Ruling |
|---|---|---|---|
| All | `label` | `title`; a string that may be `""` | `names.md`, H8 and H15 |
| Index files, format files, test files, folder items | no display name | `title`, required | `names.md`, H18 and H21 |
| A field in a format | `title` required only on an object input's properties | `title` required on every field | `names.md`, H19 |
| All `format` members | a name or an inline schema | a name, or a named format narrowed; an inline schema is refused | `formats.md`, #1426 |
| Text formats | `markdown_block`, `markdown_inline` | `{ "$ref": "markdown", "x-layout": "block" }`, `{ "$ref": "markdown", "x-layout": "inline" }` | `input-kinds.md`, § Text formats |
| Format files | `x-markdown` | `x-layout`, beside the reference | `input-kinds.md`, § Text formats |
| Format files | beside a `$ref`: `title`, `description` | also `x-layout`, a shorter `media_type` list, `x-evidence`, `"x-patientData": false` | `input-kinds.md`; `producers.md`, round 2; `patient-data.md`, ruling 9; `design-rulings.md`, R8 |
| Built-in `check_result` | `passed`, `total`: kept for life | the same, by the mark `"x-patientData": false` on both | `design-rulings.md`, R32 |
| Catalogue format `concept_list` | `isSnomedConcept`, `isActive` | `is_snomed_concept`, `is_active` | `names.md`, ruling 23 |
| Manifest | `"specVersion": 31` | `"specVersion": 32` | `producers.md`, round 3 |
| Manifest | `title`: string or `null` | `title`: string, may be `""` | `names.md`, H15 and H24 |
| Manifest | no locale | `locale`: one of the supported locales, or `null` | `input-kinds.md`, § The locale; `open-decisions-proposals.md`, E2 |
| Format files | `$schema` is `urn:consultologist:spec:31:dialect` | `urn:consultologist:spec:32:dialect`, written by the rewriter | `open-decisions-proposals.md`, E5 |
| `if`, `case` whose bodies return different formats | the union written in the node's `format` | a format file with `anyOf` at its root, named by the node | `open-decisions-proposals.md`, E57 |
| A check loop's `format` | the inline list of `check_result` | the package's format file `check_results` | `open-decisions-proposals.md`, E64; `design-rulings.md`, R81 |
| `profile.json` | no display name at its top | `title`, required, never `""` | `open-decisions-proposals.md`, E20 |
| Reserved ids | 31's list | also `title`, `titles`, `instruction`, `instructions`, `text`, `texts` | `open-decisions-proposals.md`, E21 |
| Input | `required` | `entry.required` | `names.md`, H11 |
| Input | none | `entry.default` | `input-kinds.md`; `names.md`, H11 |
| Input | `channel` | `source.channel` | `names.md`, H11 |
| Input `channel` values | `transcript`, `image`, `ambient-note`, `form`, `null` | `ambient_note`, `email_body`, `form`, `null` | `names.md`, ruling 24; `package-questions.md`, P11 and P13; `input-kinds.md` |
| Input | implicit extraction of a document | `source.extract { format, ocr }`, or `null` | `input-kinds.md`, § Extraction; `names.md`, H11 |
| Every node, check | `reproducible` | `expect.reproducible`; on an object format always an object naming every leaf, a nested leaf by its path and a list as one leaf | `names.md`, G7 and G15; `producers.md`, round 7; `design-rulings.md`, R2 |
| Agent node | `reproducible` always `false` | the author's expectation; may be `true` | `producers.md`, round 11 |
| Every node, check | `modelDerived`, `runDependent`, `profileCarrying` | `dependsOn { model, run, profile }` | `names.md`, G6 |
| Every node, check, deliverable | none | `expect.reads` | `names.md`, G7 and G16 |
| Every node | none | `alwaysRun`; a check and a check loop carry none | `names.md`, ruling 12 and G17; `design-rulings.md`, R47 and R63 |
| A node that nothing reads | runs on every job | refused at publish, unless it carries `alwaysRun` with its reason | `design-rulings.md`, R53 |
| Test file | `run`: exactly the run facts the package reads; may be `{}` | also `run.locale`, required, so `run` is never `{}`; the migration writes `"locale": "en-CA"` | `design-rulings.md`, R55 and the note on it |
| Agents catalogue | five agents | the same five under snake_case names: `test_json`, `judgement`, `classification`, `concept_extraction`, `custom_json`; `test_json` is then renamed `text_writer` in the renames plan. Each entry also holds its deployed name | `design-rulings.md`, R56, R82 and R134 |
| `agent` node | bound through `bindings.json` | `using` | `producers.md`, round 10 |
| Node kinds | `agent`, `computed`, `rendered`, `call`, `for`, `while`, `if`, `case` | also `detect` and `retrieve` | `producers.md`, rounds 3 and 4 |
| `producer` values | `generated`, `computed` | also `quoted`, `detected`, `retrieved`; `grounded` reserved; `attention` no longer a reserved word, and still refused | `producers.md`, rounds 3, 4 and 10; `open-decisions-proposals.md`, E38 |
| `agent` node | `"onInvalid": "retry"` or `"fail"` | `"onInvalid": { "action", "sentence" }` | `names.md`, ruling 25 |
| `agent` node | `failIfEmpty`: a sentence or `null` | `onEmpty { action, sentence }` with `accept`, `retry`, `fail` | `names.md`, rulings 21 and 25 |
| `computed`, `call` nodes | none | `onEmpty` with `accept` or `fail` | `names.md`, ruling 27 |
| `agent` node | none | `onFailure { action, sentence }` | `names.md`, G22 |
| `agent` node | `parts` | `prompt.parts` | `names.md`, G4 |
| `agent` node | `ordered` | `prompt.markers.ordered` | `macros-round.md`, M10 |
| `agent` node | none | `prompt.format` | `formats.md`, #1546; `names.md`, G4 |
| `agent` node | none | `prompt.markers.sentence` | `macros-round.md`, M10 |
| `agent` node | none | `question`, on a classifier | `producers.md`, round 8 |
| Flow nodes | no gate of their own | `if` | `gates.md`, ruling 1 |
| `for`, `while`, function | `nodes`, `ret` | `body { nodes, returns }` | `names.md`, G5 and H3 |
| `if`, `case` bodies and branches | `ret` | `returns` | `names.md`, ruling 6 |
| `for`, `while` | `until`, `max` | `stop { until, max }` | `names.md`, G12 |
| `for` | `parallel` (boolean), `maxParallel` | `parallel`, an integer from 1 to 15 | `names.md`, G3 and G13 |
| `for` | `itemLabel` | removed | `names.md`, H16 |
| `for` | `.content` writes `## <item name>` over each item | `.content` writes no heading; a node writes it, and the migration adds that node after the loop | `design-rulings.md`, R1 and R99 |
| A loop over another loop's `.items` | items named with `"itemLabel": "label"` | each item named by that element's `title` | `design-rulings.md`, R22 |
| `if` kind | `if` (the decision) | `condition` | `names.md`, ruling 5 |
| `case` branch | `when` | `values` | `names.md`, ruling 7 |
| Function parameter | `label` | `title` | `names.md`, H8 |
| Deliverable | `whenEmpty`: `release`, `hold` or `fail` | `onEmpty { action, sentence }` | `names.md`, rulings 21 and 25 |
| Object-format deliverable | never empty | empty when every member is `null`, blank text or an empty list; `onEmpty` then acts | `package-questions.md`, P32; `design-rulings.md`, R24 |
| Deliverables folder | `delivery`, `bundle` | `delivery { kinds, bundle }` | `names.md`, H4 |
| Macro | none | `classifier`, with what a hand-written classifier node has, `onEmpty` and `prompt` included; it may have `prompt.parts`, as any agent node | `package-questions.md`, P2; `design-rulings.md`, R68 and R103 |
| `call` argument | a reference to an input, a node, a parameter or one folder item | the same; a whole snippet folder is refused in Milestone 40 (`design-rulings.md`, R256). Was: also a whole snippet folder, `snippet.<folder>`; not tried on any package | `open-decisions-proposals.md`, E52; `design-rulings.md`, R70 |
| A value that is `null` as a whole | not said | empty, on every kind that carries `onEmpty`; not validated against the format | `design-rulings.md`, R67 |
| Snippet folder item | the header is the item's fields | `{ title, value }` | `names.md`, H21 |
| Renderer | `input` | `accepts` | `names.md`, H5 |
| Profile field | `label` | `title` | `names.md`, H8 |
| Built-in `judgement` | `{ answer: boolean, reason }` | `{ answer: boolean or null, reason, evidence }` | `producers.md`, rounds 2 and 8 |
| A rule on a `judgement`'s `answer` | any form | `=== true`, `=== false`, `=== null` and `!== null` only | `producers.md`, round 8; `design-rulings.md`, R65 |
| A type string | braces for a list of values | also braces for a narrowing; `"x-evidence": "none"` is shown as `{no evidence}` | `input-kinds.md`, § Text formats; `design-rulings.md`, R66 |
| Placement of a macro's instruction | `{{ macro.<id> }}` | `{{ macro.<id>.instruction }}` | `macros-round.md`, M2 |
| Placement of a part | `{{ part.<id> }}` | `{{ part.<id>.text }}` | `macros-round.md`, M9 |
| A part or a macro in one template | placed exactly once | placed any number of times | `placements.md` |
| The marker the model writes | `macro.<id>.content` | `macro.<id>.<n>.content` | `placements.md`, "Numbers" |
| A labelled choice's title | `input.<id>.title`, `node.<id>.title` | `input.<id>.value.title`, `node.<id>.value.title` | `names.md`, H32 |
| An element of `.items` | `label` | `title` | `names.md`, H23 |
| Inside a loop | no read of the item's name | `item.title` | `names.md`, H23 |
| Stored files | `\n` | `\r\n` | `quick-rulings.md`, #1465 |
| Catalogue | `bindings.json` (`agentName`, `agentVersion`) | removed | `producers.md`, round 10 |
| Catalogue | none | `detectors.json`, `services.json`, `models.json` | `producers.md`, rounds 3, 4 and 11 |
| Catalogue file | the version that only `bindings.json` named | `current`, in all four files: each name to its one current version | `open-decisions-proposals.md`, E29; `design-rulings.md`, R71 |
| `agents.json` entry | one member, `strictRejects` | eleven: `title`, `description`, `producers`, `formats`, `anyPackageFormat`, `model`, `definitionHash`, `strictRejects`, `retry`, `mediaTypes` (R183) and `deployedName` (R134 and R230). Instructions, schema mode, reasoning effort, decoding settings and the seed stay in the definition file, as at 31 | `open-decisions-proposals.md`, E29; `design-rulings.md`, R57 and R72 |
| Catalogue entry (agent, detector, service) | none | `retry { error { attempts }, capacity { waitMinutes } }` | `names.md`, H14 |
| Catalogue entry names | hyphenated (`custom-json`) | snake_case (`custom_json`) | `package-questions.md`, P33 |
| `resolve.json` (compiled, not authored) | `ret`, `nodes` | `returnsKey`, `children` | `names.md`, ruling 6 |

## 20. Not ruled, and left to the plans

### 20.1 Members and shapes the notes do not settle

1. **Answered:** the manifest's locale member is `locale`, one of the supported locales as a
   string, or `null` (`open-decisions-proposals.md`, E2; § 4). What the locale reaches is ruled
   (`design-rulings.md`, R55; § 4).
2. **Answered:** `alwaysRun.reason` is one string, never `null`, `""` or only spaces
   (`open-decisions-proposals.md`, E39; § 6.3).
3. **Answered:** a key of `expect.reads` holds `false` and nothing else
   (`open-decisions-proposals.md`, E32; § 6.4).
4. **Ruled:** a check is always a root and carries no `alwaysRun` and no `onEmpty`
   (`design-rulings.md`, R47; § 10). A check loop is a root too and carries no `alwaysRun`
   (`design-rulings.md`, R63; §§ 8 and 10).
5. **Ruled:** a macro's `classifier` struct has what a hand-written classifier node has:
   `onEmpty`, `expect.reads` and the whole `prompt` beside P2's eight members
   (`design-rulings.md`, R68; `open-decisions-proposals.md`, E40; § 12.1). **Ruled:** it
   may have `prompt.parts` and place them in its `body`, as any agent node; R77 is withdrawn
   (`design-rulings.md`, R103; § 12.1).
6. **The generated classifier's id and row key,** left to slice 4's plan (`gates.md`,
   ruling 15), and so its stub key in a test (§ 14.3).
   **Ruled 2026-12-24:** `design-rulings.md`, R187.
7. **A test file:** where an extraction's pinned text sits when the input is also read as
   `.value`; and the stub for a `detect` or `retrieve` node, which makes a call a test cannot
   make (§ 14.3). **Ruled:** a test's `run` gains `locale`, required (`design-rulings.md`, R55;
   § 14.3).
   **Ruled 2026-12-24:** `design-rulings.md`, R184 and R196.
8. **Answered:** the dialect's id at 32 is `urn:consultologist:spec:32:dialect`, and the
   rewriter writes it (`open-decisions-proposals.md`, E5; § 14.1).
9. **Ruled:** the registry file of keywords beside a `$ref` is `keywords.json`, with members
   `format`, `keyword`, `kind`, `values` and `descriptions`; `kind` has three values
   (`design-rulings.md`, R151 and R164; § 1.3).
10. **Answered:** `profile.json` carries a required top `title`, never `""`
    (`open-decisions-proposals.md`, E20; § 15).
11. **Answered:** `title`, `instruction` and `text` are reserved ids, in singular and plural,
    and the rewriter renames an id that becomes reserved (`open-decisions-proposals.md`, E21;
    § 18.1).
12. **Ruled:** the catalogue files and the members of all four kinds of entry are those of
    E29's tables, with `packageFormats` renamed `anyPackageFormat`, no `modelVersion` on a
    detector, and a format written as a node writes it (`open-decisions-proposals.md`, E29;
    `design-rulings.md`, R71 to R76; § 17). Since then an agent entry gains its deployed name (R134) and
    the SNOMED service's entry says a key is needed (R154). Still not ruled: a detector's size limit for
    `too_long`, and whether an agent entry may say it has tools before the slice that drops
    `concept_extraction` (§§ 17.1 and 17.2).
13. **Answered:** a lone `\r` in a package file is refused, as at 31
    (`open-decisions-proposals.md`, E19; § 1.1).
14. **What a `while` does when it reaches `stop.max`,** left to slice 6's plan (§ 8.2).
    **Ruled 2026-12-24:** as at 31 (`design-rulings.md`, R194).
15. **The four hyphenated values outside authored files,** left to slice 6's plan (§ 2).
    **Ruled 2026-12-24:** `check_loops`, `macro_markers`, `run_spots` and `operator_migration`
    (`design-rulings.md`, R195).
16. **Ruled:** a service's argument has no `sentIn`; every argument goes in the request's body,
    and a service entry may only use routes that take them there (`design-rulings.md`, R104;
    § 17.3).
17. **Ruled:** `extract.format` names the input's own format, except that a list input names
    its element's format and a transcript names itself (`design-rulings.md`, R112; § 5.3).
18. **Ruled:** publish refuses an argument of a `detect` or `retrieve` node that can be `null`,
    unless the node's own `if` guards it (`design-rulings.md`, R114; §§ 7.6 and 7.7).

### 20.2 Places where two notes disagree and no later ruling resolves it

None. The five that stood here are ruled (`design-rulings.md`, R2, R3, R4, R6 and R10).

### 20.3 Rulings that rest on something not measured or not checked

- **`prompt.markers.sentence`:** a numbered marker, an order sentence and the engine's two
  sentences have not been tried on a model; their wording is left to slice 5's placements plan
  (`macros-round.md`, "Left to that plan" and "Not checked or measured").
- **An author's own `sentence`:** publish cannot check that the author's words match what the
  engine checks; the publish report lists each one (`macros-round.md`, M10 and M12).
- **The classifier rulings of round B** (`classifier`, a `quoted` judgement as a classifier):
  "Not tried on a model: any of it" (`package-questions.md`, round B).
- **A service's route** (`design-rulings.md`, R21): checked on 2026-12-21. The SNOMED service has a
  search route that takes the term in the request's body, and the lookup is two requests
  (R39; part 04 § 5.3). The second request is now `POST /browser/{branch}/concepts/bulk-load`,
  with the ids in the body. That route was called on branch `MAIN` on 2026-12-23 and answered 200
  (`design-rulings.md`, R104 and the note on R124 to R126; § 17.3).
- **`source.extract.ocr` and the file kinds beyond the kinds table:** whether anyone uses them,
  and whether the Markdown service takes TIFF, were not checked (`package-questions.md`, P18).
  **Checked 2026-12-24:** both document services took one fictional TIFF, and Microsoft's pages
  list it; whether anyone uses the extra kinds still needs the production store
  (`../register-sort.md`, "The 16 checks").
- **The catalogue change that removes `bindings.json`** was looked at a second time and stands
  (`producers.md`, round 11). The member names of the entries that replace it are E29's
  (`design-rulings.md`, R71 to R76; § 17). Not read for them: the 31 `agents` JSON schema and
  `AgentBindings.cs`. Invented and not checked in § 17's examples: `120` seconds, the `{edition}`
  form of the service's first path, `q8`, `sha256:0000` and the model names (`open-decisions-proposals.md`, E29,
  "Not checked").
- **The five statements on functions** (§§ 7.5 and 9) are not tried on any package: no fixture
  defines a function or has a `call` (`design-rulings.md`, R70).
- **A `null` value as empty** (`design-rulings.md`, R67; § 7.1): what the 31 engine does with a
  `null` reply was not read.
