# Milestone 40 planning: the formats round

The grilling round of 2026-12-17 on #1404, #1426, #1546, #1552 and #1522, as the owner ruled it.
Each entry gives the ruling and what the planning agent read or measured for it. Nothing here is
built. It builds on the decision of 2026-12-01 (one `markdown` format narrowed with `x-layout`,
#1545, in `input-kinds.md`).

**On GitHub, done on the owner's word on 2026-12-17:** each ruling is posted on its issue; #1404
is in Milestone 41 and #1552 in Milestone 42. #1426, #1546 and #1522 stay open until their plan
covers them.

## Facts found first

- **Inline formats are used only on inputs.** In the 25 migrated fixtures 33 formats are written
  inline, all on inputs: 20 lists of a named format ("a list of block Markdown" 14 times), 10
  enums and 3 one-off objects. All 169 nodes name their format. The live packages were not read.
- **No fixture package defines a function.** Every `functions/index.json` has an empty list.
- **The C# concept types serve only the versions up to 30.** `ClinicalConcept`,
  `ConceptRenderers` and `WorkflowConceptRenderers` have no reference from either V31 folder.
- **A prompt and its node's header are one file,** so "the node's header" and "the prompt file's
  front matter" (#1546) are one place.
- **No fixture uses the inline Markdown format on any node.**

## #1426: a format is always named

- **A `format` member holds a name, or a named format narrowed where it is used**
  (`{ "$ref": "markdown", "x-layout": "block" }`). **An inline schema is refused,** on inputs and
  on nodes (the owner chose "always named").
- **A one-off enum and a "list of X" each need a format file,** with no exception. The cost is
  known: 30 of the 33 inline formats in the fixtures are these two shapes, and a `computed` node
  that builds a list needs a file for it. A list of values written as a narrowing of `string`
  (a candidate in the 2026-12-01 decision) is not added now.
- **A format file may still nest shapes within itself,** such as an object with a member that is
  an enum or a list. The rule is about what a `format` member may hold.
- **What it buys:** one place for every type; every type has a name for a record row, a type
  string and a refusal sentence; a shape used twice is written once; types are compared by name
  and narrowing keywords, never by shape; a simpler Editor in Milestone 41.
- **What it removes from 31:** "an inline schema carries no layout annotation" and "an agent's
  format is never inline" have nothing left to govern. The record's row holds a name or a
  narrowed reference, never a whole schema, which narrows the 2026-12-01 decision that a row
  stores "an inline schema in full".
- **The migration creates one format file for each distinct inline shape in a package.** The
  agent doing the migration work uses its judgement to name each file, and the author may change
  the name afterwards (the owner: speed over a hand edit; complete exactness is not needed at
  this time). Each name is reported as a notice. A name already taken gets a suffix.

The agent first recommended keeping 31's rule, then a hybrid (enums and lists inline, objects
named); the owner chose "always named".

## #1546: a prompt's format

- **32 adds a required member on every agent node** saying whether its prompt is plain text or
  Markdown, with no default. The migration writes `plaintext` on every node; the prompt's bytes
  stay as 31 sent them.
  **Amended:** the bytes do change at 32, through numbered markers (`placements.md`), the
  marker sentence (`macros-round.md`) and line endings (#1465).
- **A Markdown prompt is always block Markdown,** written as everywhere else:
  `{ "$ref": "markdown", "x-layout": "block" }`. `inline` is refused for a prompt.
- **A prompt accepts snippets and parts of any text format,** with nothing escaped or converted:
  the model reads the source text either way. A part follows its prompt's format.
- **What the member drives:** the line-ending warning and the hard-break rule on Markdown
  prompts, and the Editor's choice of editor in Milestone 41.
- **The member's name is the names round's** (#1595).

## #1522: descriptions sent to the model

**Measured on 2026-12-17** (throwaway scripts in `/home/factory/Projects/M40/scratch-formats/`,
outside the repository; the eight fictional notes of
`docs/research/Detected-Producer-Test-Notes.md`; 112 calls and 6 probe calls, sent straight to
`gpt-5.6-sol` with a schema).

The join, a space or a newline:

| Test | Newline | Space |
|---|---|---|
| `judgement`: answers, 8 notes, 2 runs each | 16 | the same 16 |
| `judgement`: reasons with markup, or longer than two sentences | 0 of 16 | 0 of 16 |
| An inline Markdown field with its own description: replies holding a line ending | 14 of 16 | 16 of 16 |

The inline Markdown description, on a task that invites a list ("state the medications discussed
and what was decided about each"):

| Description sent | Replies holding a line ending | Replies written as a list |
|---|---|---|
| 31's wording | 24 of 24 | 24 of 24 |
| The rewording below | 1 of 24 | 1 of 24 |

- **The join stays a newline.** Nothing measured favours the space, and the newline changes no
  hash and no attested schema.
  (Every source hash changes anyway at 32, under the line-ending switch, #1465.)
- **The inline layout's description is replaced** with: "Markdown text that sits inside a line
  (emphasis, a link or code), with no block structure. Write it as one line: it holds no line
  ending, no list and no heading." The block description stays as 31 has it. 31's inline wording
  ends "separate lines are list items or paragraphs with a blank line between them", and the
  model did exactly that; a reply with a line ending does not fit an inline format.
- This is the "separate change, measured on real replies" the 2026-12-01 decision left open. No
  migrated package uses the inline format, so none sends different words.
- **Limits:** one model, the closed-weight stand-in; one task; the wording is the agent's and one
  alternative was tried. It is measured again when an open-weight model is chosen.

## Moved

| Issue | To | Why |
|---|---|---|
| #1404 retiring the C# shadow types and renderers | Milestone 41, with #1450 | The types serve the versions up to 30, so they cannot go while those versions run. Engine-internal, no format change. |
| #1552 a function's own formats in its interface | Milestone 42, beside #1420, #1469 and #1417 | Exporting a format needs a qualified name, which is the namespace question, and no package has a function yet. |

## Left to the plan

- The migration's naming notices, and its handling of one shape used by several inputs.
- The publish sentences for an inline schema and for a bare `markdown`.
- How `always named` reads with a function's formats (#1552, Milestone 42).
