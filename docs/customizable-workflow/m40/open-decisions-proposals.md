# Milestone 40 planning: proposed answers to 57 open decisions

Part 10 of the design (`design-32/10-open-and-unmeasured.md`, § 1) lists 95 decisions for the
owner. On 2026-12-21 the agent sorted them into three groups, and the owner agreed to the way
of settling them:

| Group | Count | How it is settled |
|---|---|---|
| A. The owner's to rule | 19, now 20 | A grilling round |
| B. Follows from rules already set | 57, now 56 | The proposals in this file, accepted as a batch or struck singly |
| C. A plan's matter | 19 | The slice's plan |

**State (2026-12-22): proposals only. None is ruled, none is in the design, nothing is
posted.** The 20 of group A are ruled since (`design-rulings.md`, R41 to R64). Each was written by one of four writers who read the entry's sections
of the design and the rulings cited. No writer read every notes file; nothing was run, and
nothing here was tried on a model.

## What became of the proposals (2026-12-22)

The agent read all 56 proposals and brought the owner the ones it doubted. The owner agreed:

| Outcome | Count | Entries |
|---|---|---|
| Accepted as written | 43 | every entry below marked accepted, apart from the next row |
| Accepted with an addition | 2 | E15, E64 |
| Put to the owner as questions, and ruled since | 11 | E1, E8, E33, E40, E58 and E52 to E56 (R65 to R70); E29 (R71 to R76) |
| Ruled apart from the batch | 1 | E61 (R53) |

The agent first told the owner "47 as written"; that count was wrong, since E52 to E56 are
five entries. Each block below carries its status. The accepted ones enter the design's parts
in one pass.

## The basis of each proposal

Each proposal names its basis: `follows directly` (a ruling in force states it), `nearest
ruling` (the same answer was ruled for a like case), or `judgement` (no ruling; chosen by the
owner's principles). Counted by the main part of each answer:

| Basis | Count |
|---|---|
| follows directly | 19 |
| nearest ruling | 32 |
| judgement | 5 |
| does not follow | 1 |

- **E61 does not follow** (a node that nothing reads): two like rulings point opposite ways.
  It moves to group A.
- **E29 held one real choice** inside it: whether an agent's instructions, reasoning and
  decoding settings sit in the catalogue entry or stay in the agent's own definition file.
  It is ruled (R57, with round 11 for the decoding settings and the seed): they stay in the
  definition file. The E29 block below is corrected to match.
- **The weakest proposals,** by their writers' own word: E33, E73, E23, E40, E41, E92.

## Found against the design while writing these

The writers found these places where the design's parts disagree with a note or with each
other. Each is marked with what was done about it on 2026-12-22.

1. Parts 01 § 17.2 and 04 § 3.3 keep round 3's `modelVersion` on a detector entry; round 11
   puts the pinned model version in the model entry.
   **Corrected in part.** `modelVersion` is off the detector's entry (`producers.md`, round 11).
   Not corrected: round 3's "a new model version is a new detector version", which round 11 does
   not clearly withdraw; it is listed as not ruled (04 § 13.1 (16)).
2. Parts 02 § 1.6 and 04 § 2.3 write `"source": "input.consult_draft"`; `resolve.json` lists
   the read as `input.consult_draft.content`.
   **Corrected.** (`producers.md`, round 9; 31 part 07, the `reads` row.)
3. A service entry holds "the path, the method", one of each; R39 makes the SNOMED search two
   requests.
   **Corrected.** An entry may state more than one request (R39); the shape waits on E29.
4. Part 01 § 17.3 still lists "which argument is the edition"; P24 removed it from `with`.
   **Corrected.** (`package-questions.md`, P24.)
5. Part 01 § 17.2 writes `"format": { "$ref": … }`, which differs from #1426's name form.
   **Not corrected:** #1426 rules on the `format` member of inputs and nodes and itself writes
   a reference as `{ "$ref": … }`; round 3 says a detector's `format` "is a `$ref`" in the
   owner's wording. No ruling says a catalogue entry writes the bare name. It stays with E29.
6. `en-CA` has a hyphen, against the case rule for values.
   **Noted as a fact.**
7. Part 02 § 2.6 says `"extract": null` means "typed text only"; the note it cites says only
   "no extraction", and 31 lets a text list take earlier runs' deliverables.
   **Waits on E14.**
8. Part 05 § 7.6 says the rulings name two cases with no derivable gate; R15 makes the first
   wider.
   **Corrected.** (`design-rulings.md`, R15; R53 and R63 were already stated in § 7.6.)
9. 31's reserved-id list does not hold every member a path reads (`stopped`, `history`).
   **Noted as a fact.**
10. Part 06 § 7.2 says a macro choice's `if` is "a plain read"; three examples write
    `=== true`.
    **Corrected.** The examples write the plain read (`input-kinds.md`, § The input
    declaration). The rewriter's rule stays with E82.
11. Part 06 § 11.2 says a classifier never gets the marker sentence; part 04 § 7.4 and E41 list
    it as not ruled.
    **Corrected.** (`macros-round.md`, M13.)
12. P2 names "the `on…` structs" on a macro's `classifier`, and omits `onEmpty`.
    **Waits on E40.**
13. #1527 (a function's inner edges, moved to Milestone 42) may be needed by gates inside
    functions.
    **Noted as a fact.**
14. `test/general`'s `consult_draft` is a list; P13 says `email_body` sits "only on a text
    input".
    **Noted as a fact.**
15. Part 07 § 8's table already says a manual copy of the whole text is a `copy`; § 13.1 lists
    it as open.
    **Corrected.** (`review-delivery.md`, rulings 6, 16 and 17.)
16. Today's code zips a bundle even when one document was released
    (`src/Consultologist.Api/V31/DeliveryChannels.cs`); the proposal for E73 follows P40's
    words instead.
    **Waits on E73.**
17. R40 as ruled puts "never `null`" on the rule's result. Whether `reduce` over a `null` list
    gives `null` (as proposed in E23) or is refused is not said.
    **Waits on E23.**

**Counted in the fixtures by one writer** (25 fixtures, hand edits laid over): none defines a
function or has a `call`; 2 have nested loops, neither in E58's case; none has E46's or E84's
case; 14 optional booleans, 6 of them macro choices; all 25 have an input `consult_draft`.

## The proposals in one table

The decision and the start of each answer; the full text, with its rule and what was not checked, follows.

| Entry | The decision | Proposed (the start of the answer) | Basis |
|---|---|---|---|
| E1 | Which forms are refused on a `judgement` answer, beyond `!== false` | On a `judgement`'s `answer`, publish accepts four forms only: `=== true`, `=== false`, `=== null` and `!== null`. | judgement |
| E2 | The name, type and nullability of the manifest's locale member | The member is `locale`. It holds one of the supported locales as a string, or `null`. | nearest ruling |
| E4 | Whether a package may define a scalar format other than an enum file | No. A package's format file is an object, an array, or an enum (plain or labelled, nullable or not). | follows directly |
| E5 | The id of the format dialect at 32, and whether the rewriter rewrites `$schema` | The id is `urn:consultologist:spec:32:dialect`. The rewriter rewrites every format file's `$schema` to it, by rule, with no notice. | nearest ruling |
| E7 | What counts as a "field" for the required `title` | A field is a property of an object: every entry of a `properties` keyword, at any depth, including properties of an object that sits in `items` or in `$defs`. | nearest ruling |
| E8 | How `x-evidence` and `x-patientData` are shown in a type string | `x-evidence` is shown in braces by its value, as every keyword on the closed list is: `finding {quoted}`, `judgement {none}`. | nearest ruling |
| E9 | The stored type of the `evidence` format's `source`, and how a read is spelled in it | In the registry's `evidence` file, `source` is a plain `string`. The engine sends the model that string narrowed to an `enum` of the node's reads that have text, and refuses any other reply as invalid. | follows directly |
| E10 | The rules of `transcript_text`: name, `null`, a turn with no speaker, where it is allowed, versioning | The name stays `transcript_text`. On a `null` transcript it gives `null`; on an empty list of turns it gives `""`. | nearest ruling |
| E11 | The exact media-type strings of `document` and `image`, and TIFF as an `image` value | The catalogue's lists are the registered names of the four kinds the notes name. | follows directly |
| E12 | What a `rendered` node, a deliverable or a rule gets from a `.value` read of a file | The file's value: the closed object `{ media_type, size, sha256 }`, and nothing more. | follows directly |
| E13 | `ocr` on an `image` input, and a `default` on a list of `document` or `image` | On an `image` input that sets `extract`, `ocr` must be `true`; `false` is refused at publish, since it would refuse every file. | nearest ruling |
| E14 | Whether a text input with `"extract": null` still takes an earlier run's deliverable | Yes. `extract` decides one thing: whether the input takes a document. A list of a text format takes typed text and earlier runs' deliverables with or without it, as at 31, and takes documents only with it. | nearest ruling |
| E15 | How the spreadsheet door matches a column to a property whose `title` is `""` | A property whose `title` is `""` is matched by its id, the property's name in the format. | nearest ruling |
| E19 | Whether a lone `\r` in a package file is refused or converted | Refused, as at 31, at import and at publish. Only `\n` and `\r\n` are normalised, now to `\r\n`. | follows directly |
| E20 | Whether `profile.json` carries a `title` at its top | Yes. `profile.json` has a required top `title`, a string, and never `""`, since it is a registry file. | follows directly |
| E21 | Whether `title`, `instruction` and `text` join the reserved ids, and whether the rewriter renames | Yes, all three, in singular and plural, as every reserved word is. The rewriter renames an id that becomes reserved, rewrites every reference, and writes a notice for each, as 31's migration did. | nearest ruling |
| E22 | The operands, the typing and the `null` answer of `missing_some` | Two operands, both written as literals: a whole number of at least 1, then one array of literal path strings. | nearest ruling |
| E23 | What `reduce` gives on a `null` list, and `merge` with one `null` operand among several | `reduce` on a `null` list gives `null`. `reduce` on an empty list gives the starting value. | nearest ruling |
| E24 | Whether a rule may read a member of what `first` or `last` gives | No. A path starts at a root, so `var` cannot read into an operation's result, and 32 adds no new form for it. | follows directly |
| E25 | Whether `item.title` in a rule types as data or as text | Data: a `string` that is never `null`. So `===`, `!==` and `in` accept it, and the text operations that take a `string` do too. | nearest ruling |
| E29 | The members of an agent, a detector, a service and a model catalogue entry | One shape for all four files, then the members of each kind. Every key is camelCase; every name and value we choose is snake_case; every member is written. Corrected after R57: an agent's entry holds what publish reads and the hash of its definition; its instructions, schema mode and reasoning effort stay in its definition file. Its decoding settings and seed stay there too, by round 11's words, so the entry has no `decoding`. | judgement |
| E31 | The findings format's members | A finding's codes are `codes`, a list of `{ system, code }`. Its sentence number is `sentence_number`, an integer counted from 1; not `sentence`, which means words told to a person or a model. | follows directly |
| E32 | The values a key of `expect.reads` may hold, and the refusal sentence | A key holds `false` and nothing else. `"model": false` means no read may carry that flag. | nearest ruling |
| E33 | Whether a value that is `null` as a whole is empty for `onEmpty` | Yes. A value that is `null` as a whole is empty, on every kind that carries `onEmpty`. | nearest ruling |
| E35 | Whether a 3xx answer to an `agent` call is `redirected` or, as at 31, has no kind and ends the job | As at 31. A 3xx answer to an `agent` call has no kind: the attempt fails with an error naming only the status, and the job ends with A06-010. | follows directly |
| E37 | What reads the order of the producer values | Nothing reads it. The six values are a closed set with no rank. No rule, check or engine step compares two producers, and a package cannot read a producer at all. | judgement |
| E38 | Whether `attention` stays a reserved producer word | No. `attention` is not a word of 32. It is refused like any value outside the producer list, with no sentence of its own. | nearest ruling |
| E39 | Whether `alwaysRun.reason` is one string or an array of lines | One string. It is never `null`, never `""` and never only spaces. | follows directly |
| E40 | The settings of the classifier a macro generates | The `classifier` struct carries the same settings as a hand-written classifier node, each written by the author: `onEmpty`, `expect.reads` and `prompt`. | nearest ruling |
| E41 | How a classifier's question is joined to the body, and its place relative to the marker sentence | The engine sends the body, then one blank line, then the question's lines, joined as a part's lines are (K50). | judgement |
| E42 | Whether `item.title` may be placed in a classifier's question | Yes, as `{{ item.title }}`, wherever a question may place `item` today: inside a loop over a snippet folder. | nearest ruling |
| E43 | Whether a classifier's `body` may place a snippet with an `if`, and the refusal of a part or a macro in it | The body is an agent node's body, so it may place a snippet, with or without an `if`; the snippet's `if` is decided at that placement, as everywhere. | follows directly |
| E44 | How a snippet placement is spelled in a question, and whether a placed snippet may have an `if` | It is spelled as everywhere: `{{ snippet.<id>.content }}`, and `{{ snippet.<folder>.<id>.content }}` for a folder item; the bare form is refused. | nearest ruling |
| E45 | Whether a generated classifier is called when its macro is placed twice in one node and the `if`s above only one placement hold | Yes, it is called once. The one classifier is asked when the macro's own `if` holds, the placing node runs, and every `if` above at least one of the placements holds. | nearest ruling |
| E46 | A macro whose `if` reads more than one hand-wired classifier | The rewriter moves none of them. Each classifier stays a node and gets its `question` by step 47; the macro keeps `"classifier": null` and its `if` keeps every read. | nearest ruling |
| E48 | Whether the block-read refusal applies on a Markdown prompt | No. A prompt and a part are not judged, as at 31, whatever `prompt.format` is. | follows directly |
| E50 | What `.stopped`, `.passes` and `.history` give on a flow node skipped by its own `if` | All three read `null`, as `.value`, `.items` and `.content` do. `.state` is `skipped` and says why. | nearest ruling |
| E52 | How a whole snippet folder is passed into a function | The argument is the folder's reference, written as a loop's `in` writes it. | nearest ruling |
| E53 | Whether a loop over a parameter that is passed a snippet folder is "a loop over a snippet folder" | Yes, when every call passes that parameter a snippet folder. Publish checks it at each call. | nearest ruling |
| E54 | What a generated classifier's body may read inside a function | What a prompt inside that function may read: `param.<id>`, the function's own nodes, `item` and `pass` of loops inside it, and snippets the function owns or lists in `uses`. | follows directly |
| E55 | How a gate is derived inside a function, and how a `call` counts as a reader | A `call` reads everything its `with` names, so each of those is needed whenever the call is needed. | nearest ruling |
| E56 | Whether `detect` and `retrieve` nodes are allowed inside a function | Yes. Each argument in their `with` follows the sealed scope, as a `call`'s does. | follows directly |
| E57 | How the union format of an `if` or `case` is written with no inline schema | As a format file. The author writes `formats/<id>.json` with `anyOf` at its root, one branch for each format a body returns, and the flow node's `format` names it. | follows directly |
| E58 | The gate for a reader inside nested loops | Where the inner list is a field of the outer item, publish writes a `some` inside a `some`, and the inner rule reads the outer item as `item.parent`. | nearest ruling |
| E59 | Whether `alwaysRun` is allowed on a node whose gate is over the size bound | Yes. A gate over 1,000 expression nodes is a gate publish cannot derive, since it may not keep it and never shortens it. | nearest ruling |
| E60 | Every case where publish cannot derive a gate | The list is closed, and `alwaysRun` is refused outside it: 1. a reader inside a loop whose per-item condition reads anything other than `item.value` and values outside the loop: a node inside the loop, `item.id`, `item.content`... | follows directly |
| E61 | What publish does with a node that nothing reads | two rulings on like cases point opposite ways, and 31 ran such a node on every job, so the answer changes what the record holds and what the author pays. | does not follow |
| E64 | Whether a list of `check_result` is a built-in format or a file in each package | A file in each package that has a check loop. No built-in is added. The rewriter makes the file once for a package, names it by rule, and every check loop of the package names it. | follows directly |
| E68 | Whether a 31 job's PDF carries the job id in its footer | Yes. Every PDF the engine makes carries the job id in its footer, a 31 job's included. | nearest ruling |
| E69 | Whether a release reason of only spaces is refused, and any limit on its length | A reason that is empty or holds only white space is refused, at the door and on the screen. | nearest ruling |
| E73 | How "sent alone" is formed for a released deliverable where the folder's bundle is `zip` | A plain attachment: the one password-protected PDF, named for the deliverable, with no archive. | nearest ruling |
| E75 | Whether a manual copy of the whole text is a `copy` or a `copy_partial` | A `copy`. `copy_partial` is only a copy of part of the text. The entry holds the hash of the copied text, which for the whole text is not a small-value hash. | follows directly |
| E80 | What the rewriter writes in `question` before the hand edit | An empty list, and the body is left as it was, with the question still on its last line. | nearest ruling |
| E82 | The rule a macro's `if` becomes in step 32, and how a macro choice is told from another optional boolean | The comparison is replaced by the bare read; inside an `and` only that term changes. | follows directly |
| E83 | Whether the rewriter writes `email_body` on any input | Yes. It writes `"channel": "email_body"` on the input whose id is `consult_draft` when that input is a text input and its channel is `null`. | nearest ruling |
| E84 | Two loops over one snippet folder whose `itemLabel`s name different fields | A hand edit. The rewriter copies neither field, writes `"title": ""` on each item of that folder, and writes a notice that names the folder, the two loops and the two fields. | nearest ruling |
| E92 | What the agent records after reading the run on dev, and who reads its record | For each package, one entry in the migration's report: the package and version, the job id of the run on dev, the date, one of 31's three words (`close enough`, `needs a hand edit`, `ask the owner`) and one line for each thing ... | judgement |

## The proposals in full

### E1. Which forms are refused on a `judgement` answer, beyond `!== false`

- **Status:** ruled by the owner, 2026-12-22 (`design-rulings.md`, R65). The four forms hold
  inside a list operation too, as proposed here (`design-rulings.md`, R78).

- **Proposed:** On a `judgement`'s `answer`, publish accepts four forms only: `=== true`,
  `=== false`, `=== null` and `!== null`. It refuses every other read of the answer in a rule:
  `!== false`, a bare `!`, `!== true`, and a bare read (alone as a condition, or as an operand of
  `and`, `or` or `!`), inside a list operation too. The refusal covers the `judgement` format's
  `answer` only; a nullable boolean of any other format keeps the plain `null` rules. The
  rewriter writes `=== false` for a bare `!` and for `!== true`, and `=== true` for a bare read:
  each is exact at 31, where the answer is never `null`.

  ```json
  { "===": [ { "var": "node.mentions_review.value.answer" }, true ] }
  ```

- **Rule:** `producers.md`, round 8: "Publish refuses `!== false` and a bare `!` on a
  `judgement`'s `answer`, pointing to `=== true` or `=== false`: otherwise a 'could not tell'
  offers a macro". `migration-round.md`, A12: "the rewriter rewrites it when an exact equivalent
  exists". `quick-rulings.md`, #1453: "No required guards", which is why other nullable booleans
  are left alone.
- **Basis:** `judgement`. Round 8 names two forms and gives the reason. `!== true` is the same
  fault mirrored (`null !== true` is true). A bare read is safe (`null` is false) and is refused
  only under "one way to do each thing" and "explicit over default". The rewriter's side follows
  directly from A12.
- **Changes from 31:** three more forms are refused on a `judgement` answer; 31 refuses none.
- **Not checked:** how many fixture rules use `!== true`, a bare `!` or a bare read of an answer;
  whether the owner wants the bare read kept, since it gives the same result as `=== true`.

### E2. The name, type and nullability of the manifest's locale member

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** The member is `locale`. It holds one of the supported locales as a string, or
  `null`. `null` means "the package fixes none", and the account's locale applies; a job on an
  account with no locale is then refused at its start, as ruled. The migration writes `"en-CA"`.
  ```json
  { "name": "example-follow-up-note", "specVersion": 32, "locale": "en-CA" }
  ```
- **Rule:** `input-kinds.md`, § The locale: "A package may fix its own locale in the manifest,
  and that wins over the account's"; "a closed list, `en-CA` and `fr-CA` at first"; the run fact
  is "`run.locale`". `migration-round.md`, A11 table: "The manifest's locale | `en-CA`".
  `names.md`, ruling 27: "Every member stays required, with `null` only where a member can go
  unused (31's rule)".
- **Basis:** `nearest ruling`. "May fix" gives the nullable. The name follows `run.locale`: one
  word, one meaning. The values are the ones the rulings write.
- **Changes from 31:** a new member; 31 has no locale.
- **Not checked:** `en-CA` has a hyphen and the case rule asks for snake_case values
  (`names.md`, ruling 24). I kept the rulings' own spelling as a standard language tag, as media
  types keep theirs. Whether a test file's `run` gains `locale` is another entry (01 § 20.1 (7)).

### E4. Whether a package may define a scalar format other than an enum file

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** No. A package's format file is an object, an array, or an enum (plain or
  labelled, nullable or not). Any other scalar file, such as a nullable number or a bare
  `string`, is refused, with 31's sentence. A nullable number is written as a leaf inside an
  object format, or the built-in `number` is used on an input that is not required.
- **Rule:** 31 part 02 § 4: "Packages define only object and array formats. Scalar data and text
  formats come from the registry and the catalogue". `formats.md`, #1426: "A one-off enum and a
  'list of X' each need a format file", which adds the enum and nothing else.
- **Basis:** `follows directly` (32 adds one exception by ruling; where 32 says nothing, 31
  holds).
- **Changes from 31:** none beyond the enum file that #1426 already adds.
- **Not checked:** whether 31's sentence (A-format "a package defines object and array formats")
  needs the word "enum" added; that is the sentence review's.

### E5. The id of the format dialect at 32, and whether the rewriter rewrites `$schema`

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** The id is `urn:consultologist:spec:32:dialect`. The rewriter rewrites every
  format file's `$schema` to it, by rule, with no notice. The step lands in the first plan that
  changes the dialect, not in the scaffold. The built-in format ids move to `spec:32` in the same
  step.
  ```json
  { "$schema": "urn:consultologist:spec:32:dialect", "title": "Kind of visit", "type": "string" }
  ```
- **Rule:** `plan-01-scaffold.md`, D6: "Dialect and built-in format ids stay
  `urn:consultologist:spec:31:…`; contract schema ids move to `spec:32:schema:…`", read with
  `SESSION-LOG.md` (line 997): "until a plan changes the record or the dialect". 31 part 02
  § 3.1: "the dialect's id ... a mismatch with `specVersion` is refused". `migration-round.md`,
  A12: "the rewriter rewrites it when an exact equivalent exists".
- **Basis:** `nearest ruling`. D6 already moved the contract schema ids to `spec:32` and set the
  condition under which the dialect's id moves. 32 changes the dialect (required `title`,
  `x-layout`, `x-evidence`, `x-patientData`), so the condition is met.
- **Changes from 31:** `spec:31:dialect` becomes `spec:32:dialect` in every format file.
- **Not checked:** which plan is the first to change the dialect (I take it to be the renames
  plan, where `title` becomes required). The scaffold plan's open question on two lineages
  registering one dialect id in Corvus (its line 284) would fall away; not tested.

### E7. What counts as a "field" for the required `title`

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** A field is a property of an object: every entry of a `properties` keyword,
  at any depth, including properties of an object that sits in `items` or in `$defs`. An array's
  `items` schema and a `$defs` entry are not fields and need no `title`. The root of the file
  needs its own `title` as a file.

  ```json
  { "title": "Sections", "type": "array",
    "items": { "type": "object", "additionalProperties": false, "required": ["heading"],
               "properties": { "heading": { "type": "string", "title": "Heading" } } } }
  ```

- **Rule:** `names.md`, H19: "Every field inside a format needs the `title` keyword ... this is
  the name a screen shows for the field". `names.md`, the count before H15: `title` "describes a
  schema, so every element of a list shares one". 31 part 02 § 8.1 required it on "the
  properties of an object input".
- **Basis:** `nearest ruling`. H19 says "field"; the screens that show a field's name show a
  property. An `items` schema has no name of its own on a screen, and a `$defs` entry is shown
  through the property that refers to it.
- **Changes from 31:** none in what a field is; 32 requires the keyword on every format, not
  only on an object input (H19).
- **Not checked:** whether `title` is allowed, though not required, on an `items` schema or a
  `$defs` entry; 31's keyword table was not read for that.

### E8. How `x-evidence` and `x-patientData` are shown in a type string

- **Status:** ruled by the owner, 2026-12-22 (`design-rulings.md`, R66, with the wording `judgement {no evidence}`).

- **Proposed:** `x-evidence` is shown in braces by its value, as every keyword on the closed
  list is: `finding {quoted}`, `judgement {none}`. `x-patientData` is not shown in the type
  string. It is not a type; it is shown where the kept reason is shown, as "claimed".
- **Rule:** `input-kinds.md`, § Text formats: "Shown with braces, as 31 shows a list of values:
  `markdown {block}`, `list<markdown {inline}>`, `document {application/pdf}`".
  `producers.md`, round 2: "`x-evidence` is a restricting keyword with two values".
  `package-questions.md`, P44: "only a mark, not a new type". `design-rulings.md`, R31: "The
  mark is in `formatHash` and not in `typeHash`". `patient-data.md`, ruling 10: "`resolve.json`
  says why each leaf is kept ... History shows a claimed leaf as claimed".
- **Basis:** `nearest ruling` for `x-evidence` (the brace rule was written for the closed list
  before `x-evidence` joined it); `nearest ruling` for `x-patientData` (a type string prints the
  type, and the mark is ruled not to be one).
- **Changes from 31:** none for existing type strings; two new cases.
- **Not checked:** `judgement {none}` may read oddly to an author ("no judgement"). An option
  is `judgement {no evidence}`, which breaks "the value as written". Not asked of anyone.

### E9. The stored type of the `evidence` format's `source`, and how a read is spelled in it

- **Status:** accepted by the owner as part of the batch, 2026-12-22. The spelling with `.content` is already in the design (corrected 2026-12-22).

- **Proposed:** In the registry's `evidence` file, `source` is a plain `string`. The engine
  sends the model that string narrowed to an `enum` of the node's reads that have text, and
  refuses any other reply as invalid. A read is spelled as the full path in the node's `reads`
  list in `resolve.json`, suffix included: `"input.consult_draft.content"`, never
  `"input.consult_draft"`.
  ```json
  { "source": "input.consult_draft.content", "quote": "continue the present tablets" }
  ```
- **Rule:** `producers.md`, round 9, "The grammar of an evidence `source`": "names one of the
  node's reads as `resolve.json` lists them, with no list position, and is sent to the model as
  a closed list". 31 part 07 (the `reads` row): "every path the entry reads ... canonical and
  sorted: `node.plan.value`, `input.consult_draft.content`". `package-questions.md`, P43: "A
  source must be a read that has text". 31 part 02 § 3.4, kept by 02 § 1.3: a reply "is
  validated against the full format".
- **Basis:** `follows directly` for the spelling (round 9 is later than round 2's example and
  points at a list whose spelling is fixed). `judgement` for the stored type: one registry file
  cannot hold a list that differs for each node, so the file holds `string`.
- **Changes from 31:** none; `evidence` is new at 32.
- **Not checked:** how the `reads` list is written at 32 (H1 says `resolve.json` mirrors the new
  groups; I read 31's). Whether a read of `item.…` or of `.items` may be a source. The examples
  in 02 § 1.6 and 04 § 2.3 write `"input.consult_draft"` and would change.

### E10. The rules of `transcript_text`: name, `null`, a turn with no speaker, where it is allowed, versioning

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** The name stays `transcript_text`. On a `null` transcript it gives `null`; on an empty
  list of turns it gives `""`. A turn whose `speaker` is `null` is written as its text alone, with no
  prefix and no colon. It is an ordinary operation: allowed wherever a `plaintext` operand is
  accepted, not only in a `computed` node. It is a custom operation, so it has a version (`1.0.0`),
  is pinned in `lock.json` and is listed in `requires.operations` when used.

  ```json
  { "transcript_text": [ { "var": "input.visit_recording.value" } ] }
  ```

- **Rule:** `input-kinds.md`, § Transcripts: "one `Speaker: text` line per turn, the same bytes the
  engine writes today" (today's code writes a turn with no speaker as the text alone,
  `TranscriptTurns.cs` lines 339 to 341). 31 part 03 § 6.2 as kept by `quick-rulings.md` #1453: the
  text operations give `null` on `null`. 31 part 03 § 5.2: "Every custom operation has a fixed
  arity ... and is versioned ... listed in `lock.json`". 31 part 07 § 3.1: `operations` lists
  "each built-in custom operation used". `producers.md`, facts of 2026-12-06: "`operations` lists
  `first` and `last` when used". `design-rulings.md`, R14 for the line ending.
- **Basis:** `nearest ruling` (the name alone is `judgement`: it fits the snake_case of 31's custom
  operations, and two rulings leave it "confirmed when the spec text is written").
- **Changes from 31:** new operation; 31 flattened the file at intake.
- **Not checked:** whether any 31 rule limits an operation to one site (none was found in 31 part 03
  §§ 4 and 5); what an empty list of turns gives was not ruled and `""` is my reading.

### E11. The exact media-type strings of `document` and `image`, and TIFF as an `image` value

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** The catalogue's lists are the registered names of the four kinds the notes name.
  TIFF is not an `image` value. It is taken only as a scan for extraction, on a text input with
  `ocr: true`, where the value is the extracted text and no file value exists.

  ```json
  { "document": ["application/pdf",
                 "application/vnd.openxmlformats-officedocument.wordprocessingml.document"],
    "image": ["image/jpeg", "image/png"] }
  ```

- **Rule:** `input-kinds.md`, § The kinds: "PDF and DOCX as file values. Legacy `.doc` and
  macro-enabled files are refused" and "JPEG and PNG as file values for multimodal agents";
  § The file model: "the accepted media types as an `enum` on `mediaType`". `package-questions.md`,
  P18: "TIFF as a scan where `ocr` is `true`". `design-rulings.md`, R8 for the field name.
- **Basis:** `follows directly` (the strings are the IANA names of the ruled kinds; the TIFF answer
  is the kinds table read with P18).
- **Changes from 31:** none; 31 has no file values.
- **Not checked:** whether the Markdown service takes TIFF (N14); what strings the intake code's
  byte check reports (only the DOCX and PDF strings were found in `src/`).

### E12. What a `rendered` node, a deliverable or a rule gets from a `.value` read of a file

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** The file's value: the closed object `{ media_type, size, sha256 }`, and nothing
  more. A rule or a template reads its members as it reads any object's
  (`input.referral_letter.value.media_type`). Only a prompt turns `.value` into the file
  itself, as a message part. A `rendered` node and a deliverable never hold the file's bytes or
  its text; the text is `.content`, and only where `source.extract` is set.
- **Rule:** `input-kinds.md`, § The file model: "A file is a value, by reference only", "a
  closed object of `mediaType`, `size` and `sha256`", "The template decides what a prompt gets".
  § The kinds: images are "for agents that take images. Embedding in deliverables comes later".
  `design-rulings.md`, R8 for the name `media_type`.
- **Basis:** `follows directly`. The value is defined as that object; the file part is ruled for
  a prompt only, and embedding in a deliverable is ruled out for now.
- **Changes from 31:** none; 31 has no file values.
- **Not checked:** what 31 does when a template prints a whole object with no renderer; the same
  rule would apply to `{{ input.x.value }}` of a file outside a prompt.

### E13. `ocr` on an `image` input, and a `default` on a list of `document` or `image`

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** On an `image` input that sets `extract`, `ocr` must be `true`; `false` is refused
  at publish, since it would refuse every file. A list of `document` or of `image` is refused a
  `default`, an empty list included, as a single file input is.

  ```json
  { "channel": null, "extract": { "format": "plaintext", "ocr": true } }
  ```

- **Rule:** `package-questions.md`, P17: "`false` refuses a file that has no text layer"; P15:
  "`ocr` must be `false` where no page is read" (the same kind of rule, in the other
  direction); P19: "A `document` or `image` input is refused a `default`". `input-kinds.md`,
  § Arrays and limits: in such a list "every element is a file".
- **Basis:** `nearest ruling`. An image never has a text layer, so P17's `false` can accept
  nothing; P15 already fixes the value where only one is possible. A list whose every element
  is a file is a file input for P19's purpose.
- **Changes from 31:** none; both members are new at 32.
- **Not checked:** why P19 was ruled (the note gives no reason), so whether an empty-list default
  was meant to be refused too.

### E14. Whether a text input with `"extract": null` still takes an earlier run's deliverable

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** Yes. `extract` decides one thing: whether the input takes a document.
  A list of a text format takes typed text and earlier runs' deliverables with or without it,
  as at 31, and takes documents only with it. An earlier run's deliverable is text already and
  needs no extraction.
- **Rule:** `input-kinds.md`, § Extraction: "a text-format input takes a document only when it
  has an `extract` member". 31 part 02 § 8.2: "an array of a text format takes several items,
  each typed, a document, or an earlier run's deliverable".
- **Basis:** `nearest ruling`. The 32 ruling narrows documents only; 31 holds for the rest.
- **Changes from 31:** none for earlier runs' deliverables.
- **Not checked:** how Create's picker offers earlier runs today, in the code. Part 02 § 2.6 says
  an `extract` of `null` means "typed text only"; the note it cites says only "no extraction",
  so that sentence of the part goes further than the note.

### E15. How the spreadsheet door matches a column to a property whose `title` is `""`

- **Status:** accepted by the owner as part of the batch, 2026-12-22. **Added on acceptance:** publish refuses a format on a rows input where two properties would match the same header (two equal `title`s, or one's `title` equal to another's id).

- **Proposed:** A property whose `title` is `""` is matched by its id, the property's name in the
  format. The header cell must equal the id exactly, after trimming. This is the name Create shows
  for that field, so the header a clinician copies from the screen matches.
- **Rule:** `names.md`, H24: "An empty `title` shows the thing's id". Part 02 § 1.8 states it for a
  field. `input-kinds.md`, § The spreadsheet door: "Header cells match the properties' `title`s
  exactly, after trimming."
- **Basis:** `nearest ruling`
- **Changes from 31:** none; the door is new at 32.
- **Not checked:** two properties that end with the same header (one's `title` equal to another's
  id, or two equal `title`s). No ruling covers it; publish would have to refuse it.

### E19. Whether a lone `\r` in a package file is refused or converted

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** Refused, as at 31, at import and at publish. Only `\n` and `\r\n` are normalised,
  now to `\r\n`. A lone `\r` is converted in a model's reply, a typed input and an extracted
  document, never in a package file.
- **Rule:** 31 part 01 § 2.4: "`\r\n` is normalised ... at import and at publish ... A lone `\r` is
  refused". `quick-rulings.md`, #1465, point 4: "A lone `\r` is converted, not refused" is said
  of "a reply"; point 5 extends it to "typed inputs and extracted documents" only.
- **Basis:** `follows directly` (32 rules the two arrival doors and is silent on package files;
  31 holds, and a silent change to an author's file is against "nothing filled in silently").
- **Changes from 31:** none.
- **Not checked:** whether any fixture or public package holds a lone `\r`.

### E20. Whether `profile.json` carries a `title` at its top

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** Yes. `profile.json` has a required top `title`, a string, and never `""`, since
  it is a registry file.
  ```json
  { "specVersion": 32, "title": "Profile", "fields": { }, "previewTimeZone": "America/Toronto" }
  ```
  (The `fields` object is cut short here; it keeps its five members.)
- **Rule:** `names.md`, H15: "`title` is required in every file"; H18: "H15 covers every
  authored file that describes a thing: the manifest, each input, nodes, checks, deliverables,
  macros, snippets and each folder item, renderers, functions, the profile, format files, test
  files and folder index files". `package-questions.md`, P34: catalogue and built-in formats
  "never `""` there".
- **Basis:** `follows directly` for the member (H18 names the profile, and index files and test
  files, which had no `label` either, gained a `title` under the same sentence). `nearest
  ruling` for "never empty" (P34 speaks of formats, not of the profile).
- **Changes from 31:** a new top member; at 31 only the fields have a `label`.
- **Not checked:** H18's "the profile" could mean only the fields' labels, which the note
  before it lists under "files with a `label` today". Nothing shows this title on a screen yet.

### E21. Whether `title`, `instruction` and `text` join the reserved ids, and whether the rewriter renames

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** Yes, all three, in singular and plural, as every reserved word is. The rewriter
  renames an id that becomes reserved, rewrites every reference, and writes a notice for each,
  as 31's migration did. A field of a format named `title` or `text` stays allowed.

  ```json
  "reservedIds": [ "...", "title", "titles", "instruction", "instructions", "text", "texts" ]
  ```

- **Rule:** 31 part 01 § 6: reserved words "are the roots and members a reference reads, so a
  node called `check`, `value` or `items` could never be named without ambiguity"; "The migration
  renames reserved ids, reports every rename and rewrites every reference". `macros-round.md`,
  M2, M8 and M9 make `.instruction` and `.text` members a path reads; `names.md`, H23 does so for
  `item.title`; H17 keeps `title` as a field name.
- **Basis:** `nearest ruling`. 31 reserved `value` and `content` for this reason, and
  `macro.<folder>.instruction` is the same clash as `snippet.<folder>.content`.
- **Changes from 31:** six more reserved ids.
- **Not checked:** how many ids in the fixtures or live packages are one of the six (no fixture
  file of those names was found by file name; ids inside manifests were not searched). 31's
  list does not hold every member a path reads (`stopped` and `history` are not on it), so the
  rule is not applied uniformly at 31.

### E22. The operands, the typing and the `null` answer of `missing_some`

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** Two operands, both written as literals: a whole number of at least 1, then one array
  of literal path strings. It gives a `list<string>`: empty when at least that many of the paths
  have a value, the missing paths otherwise. A path is missing when its value is `null`, absent or
  `""`, as for `missing`. It never gives `null`. A condition may use it directly, tested as
  `missing` is (an empty list is false). It is standard JSON Logic, so it is not listed in
  `requires.operations`.

  ```json
  { "missing_some": [ 1, [ "input.weight.value", "input.bmi.value" ] ] }
  ```

- **Rule:** 31 part 03 § 5.1, the `missing` row: "one array of literal path strings", result
  "`list<string>` (the absent paths)", "a path is missing when its value is `null`, absent or
  `""`", "tested by truthiness". `producers.md`, 2026-12-06: "32 also accepts `reduce`, `merge` and
  `missing_some`". `producers.md`, facts of 2026-12-06: "the standard list operations covered by
  the evaluator's version".
- **Basis:** `nearest ruling`
- **Changes from 31:** 31 refuses `missing_some`.
- **Not checked:** a minimum equal to the number of paths means the same as `missing`; whether
  publish refuses it as a second spelling is not proposed here. Nothing was run.

### E23. What `reduce` gives on a `null` list, and `merge` with one `null` operand among several

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** `reduce` on a `null` list gives `null`. `reduce` on an empty list gives the starting
  value. `merge` gives `null` when any operand is `null`. In both, unknown stays unknown. R40's
  limits are on the start, the accumulator and the rule's result; the answer on a `null` list is a
  `null` row beside the `number` type, as `size` and the arithmetic operations have.
- **Rule:** `producers.md`, round 6: "A `null` list: `filter`, `map`, `merge`, `first` and `last`
  give `null` ... Unknown stays unknown, as with `size` and the text operations, where native gives
  an empty list" and "An empty list keeps the native answers". 31 part 03 § 5.1: arithmetic is
  "`null` if any operand is `null`". `design-rulings.md`, R40: "the starting value is a number and
  never `null`; the rule's result is a number and never `null`".
- **Basis:** `nearest ruling`
- **Changes from 31:** 31 refuses both operations.
- **Not checked:** the brief sums R40 up as "result non-null number". R40's own words put "never
  `null`" on the rule's result, not on the operation's. If the owner means that `reduce` itself can
  never give `null`, the answer changes to: publish refuses a `reduce` over a list that can be
  `null`. Nothing was run; no fixture uses `reduce`.

### E24. Whether a rule may read a member of what `first` or `last` gives

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** No. A path starts at a root, so `var` cannot read into an operation's result, and 32
  adds no new form for it. One member of the last element is written with `map` before `last`. The
  whole element can also be a `computed` node's value, read by a later rule as
  `node.<id>.value.<field>`.

  ```json
  { "last": [ { "map": [ { "var": "node.med_list.value.items" },
                         { "var": "item.value.status" } ] } ] }
  ```

- **Rule:** 31 part 03 § 2.2: "`var` takes one string, the path" and "Paths are dot-separated
  segments: a root (§ 4), then member and field names". `producers.md`, round 6, for `map` and for
  `first` and `last`. The brief's principle: where 32 does not rule, 31 holds; one way to do each
  thing.
- **Basis:** `follows directly`
- **Changes from 31:** none.
- **Not checked:** how the measured rule of 2026-12-06 that "needed `last`" was written; the trial
  script is outside the repository.

### E25. Whether `item.title` in a rule types as data or as text

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** Data: a `string` that is never `null`. So `===`, `!==` and `in` accept it, and the
  text operations that take a `string` do too. Publish does not check a compared literal against a
  list of titles, since position names are mixed with file titles.
- **Rule:** 31 part 04 § 2.6: each `.items` element's `label` is typed "string", null "never".
  `names.md`, H23: "each element of `.items` carries `title` in place of `label`" and "`item.title`
  is a read inside a loop". 31 part 03 § 7: "A nested field is data unless it `$ref`s a text
  format". `names.md`, H15: `title` "is a string".
- **Basis:** `nearest ruling`
- **Changes from 31:** `item.title` is a new read at 32 (H23).
- **Not checked:** nothing.

### E29. The members of an agent, a detector, a service and a model catalogue entry

- **Status:** ruled by the owner, 2026-12-22 (`design-rulings.md`, R71 to R76): accepted as below, with the first draft's `packageFormats` renamed `anyPackageFormat`, and a format written as a node writes it.

- **Proposed:** One shape for all four files, then the members of each kind. Every key is
  camelCase; every name and value we choose is snake_case; every member is written.

  **Corrected after R57 (2026-12-22).** This block first put an agent's `instructions`,
  `schemaMode` and `reasoning` in its `agents.json` entry. The owner ruled the opposite
  (`design-rulings.md`, R57): an agent's instructions, schema mode and reasoning effort stay in
  its definition file. The entry holds what publish reads, and the hash of the definition it
  was released with. The three members are removed below and `definitionHash` is added. The
  detector, service and model entries are as first proposed.

  **Decoding settings and the seed (2026-12-22).** They stay in the agent's definition file
  too. This is settled from the notes, with no ruling: round 11 of `producers.md` says "The
  agent definition holds how the agent uses it: instructions, schema, reasoning effort,
  decoding settings, a seed", and R57 did not repeat them (`design-rulings.md`, the note under
  R64). The `decoding` member is removed from the entry and from the example below. The
  definition's hash in `definitionHash` covers them.

  **The file.** `version`, `current` and the kind's map. `current` maps each name to its one
  current version, an integer. A release marks the current version by writing it there. It is
  not written inside an entry, so an old version's entry and its hash never change when a new
  one becomes current. All four files have it: a service and a model have one current version
  too, since `using` and an agent's `model` hold a name only and publish must pick one version
  to pin.

  **On every entry:** `title` (string, never `""`) and `description` (array of lines or
  `null`), flat. The failure sentences already take "the name shown" from the entry.

  | Kind | Member | Type | Null | Meaning |
  |---|---|---|---|---|
  | agent | `producers` | array of `generated`, `quoted` | no | the producers it serves |
  | agent | `formats` | array; each item a format name or a narrowed reference | no; `[]` | the catalogue and built-in formats it writes, as a node's `format` writes them |
  | agent | `anyPackageFormat` | boolean | no | `true`: it writes any package format (`custom_json`) |
  | agent | `model` | a `models.json` name | no | the model entry, by name only |
  | agent | `definitionHash` | string | no | the hash of the agent's definition file that this version was released with (R57) |
  | agent | `strictRejects` | array of keywords | no; `[]` | unchanged from 31 |
  | agent | `retry` | ruled | | ruled |
  | detector | `service` | string | no | the service it calls, by name; no address |
  | detector | `apiVersion` | string | no | the service's API version |
  | detector | `model` | a `models.json` name | no | the model entry, which holds the pinned model version |
  | detector | `inputs` | object keyed by argument; each `{ title, description, format }` | no | what a node's `with` is checked against, shaped as a function's `inputs` |
  | detector | `format` | a format name | no | the one catalogue format it returns |
  | detector | `limits` | array of lines, at least one | no | ruled |
  | detector | `timeoutSeconds` | integer, 1 or more | yes: not called as a job | the time allowed for a polled job |
  | detector | `retry` | ruled | | ruled |
  | service | `requests` | array, at least one, of `{ method, path, contentType }` | no | each request in order; `contentType` is the reply's expected type; `path` may hold `{edition}` |
  | service | `inputs` | object keyed by argument; each `{ title, description, format, sentIn }` | no | as a detector's, plus `sentIn`: `body` or `address` |
  | service | `format` | a format name | no | the one catalogue format it returns |
  | service | `edition` | string | yes: the service has no editions | the pinned edition |
  | service | `logsQueries` | boolean, only `false` | no | the required statement that it logs no queries |
  | service | `retry` | ruled | | ruled |
  | model | `identity` | `{ name, version }`, both strings | no | the publisher's own name and version of the model |
  | model | `weights` | `{ open, hash, source, quantisation }` | `open` boolean; the other three may be `null` | open or closed weight; the released files' hash and where they came from |
  | model | `software` | `{ name, version }` | both may be `null` | the inference software |

  **A detector's text argument is named `text`.** A detector entry declares exactly one
  argument, and it is the text the detector reads. Its format is `string`, which every text
  format fits.

  **Checks the catalogue's own publish makes:** an argument with `"sentIn": "address"` must not
  be `string` or a text format (R21); `logsQueries` must be `false`; a `formats` item needing
  `x-evidence` or `x-layout` must carry it.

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
          "retry": { "error": { "attempts": null }, "capacity": { "waitMinutes": null } }
        }
      }
    }
  }
  ```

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
          "timeoutSeconds": 120,
          "retry": { "error": { "attempts": null }, "capacity": { "waitMinutes": null } }
        }
      }
    }
  }
  ```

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
              "contentType": "application/json" },
            { "method": "GET", "path": "/browser/MAIN/{edition}/concepts",
              "contentType": "application/json" }
          ],
          "inputs": {
            "term": { "title": "Term", "description": null, "format": "string",
                      "sentIn": "body" }
          },
          "format": "concept_list",
          "edition": "2025-11-30",
          "logsQueries": false,
          "retry": { "error": { "attempts": null }, "capacity": { "waitMinutes": null } }
        }
      }
    }
  }
  ```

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

- **Rule:** What each entry holds: `producers.md`, round 3 (the `detectors.json` example;
  "`limits` is a required member"; "No service address is in the package or the catalogue"),
  round 4 ("typed against the service's declared input format"; "a required member saying that
  it does not log queries"; "The time allowed is in the detector's entry"), the decision of
  2026-12-06 ("holds the path, the method and the reply's expected content type"), round 10
  ("Each agent's catalogue entry declares the formats it writes ... `custom-json` declares any
  package format, for the `generated` and `quoted` producers"), round 11 ("A definition names
  the model's id only"; "The model entry holds ... open or closed weight, the weights' hash and
  source, the quantisation, the inference software and its version"; "The agent definition
  holds ... instructions, schema, reasoning effort, decoding settings, a seed"; "Each catalogue
  release marks exactly one current version of each agent and detector"). For the agent entry:
  `design-rulings.md`, R57 ("stay in its definition file"; "The catalogue entry holds what
  publish reads, and the hash of the definition it was released with"). Shapes borrowed:
  part 01 § 9 (a function's `inputs`, 31 part 04 § 7.2.1); `formats.md`, #1426 ("A `format`
  member holds a name, or a named format narrowed where it is used"); `patient-data.md`,
  ruling 9 (a member whose only value is `false`); `package-questions.md`, P24 (the edition is
  held by the entry), P33 (snake_case names), P34 (`title` never `""`); `names.md`, G1 (grouped
  by topic), G20, H14, H35; `design-rulings.md`, R4, R21, R39.
- **Basis:** `judgement` for nearly every name. `follows directly`: `model` by name only;
  `limits`; no `retry` on a model; no address; the edition on the entry and not in `with`.
  `nearest ruling`: `inputs` (a function's), `format` as a name (#1426), `logsQueries` (the
  `false`-only mark), `title` never empty (P34), a current version for services and models
  (round 11's reason holds for them: only a name is written, and one version must be pinned).
- **Changes from 31:** `bindings.json` goes; `agents.json` entries grow from one member to
  nine, `title` and `description` among them; three new files; `current` replaces the version
  that only `bindings.json` named. An agent's instructions, schema mode and reasoning effort
  stay where 31 has them, in the agent's definition file (R57), and so do its decoding
  settings and seed (`producers.md`, round 11).
- **Not checked:** Four things. The first was a real choice and is now ruled in part.
  (1) Ruled by R57: `instructions`, `schemaMode` and `reasoning` stay in the
  `agents/<name>.yaml` definitions and are not in the entry. R57 does not name the decoding
  settings or the seed. Round 11 says the agent definition holds them, so they stay there and
  the entry has no `decoding` member. Not said: where publish then reads them for its note on
  a node that expects to repeat. The name `definitionHash`, and which hash it is, are
  judgement.
  (2) `modelVersion` is dropped from the detector, against round 3's example, because round 11
  puts the pinned model version in the model entry. See the contradictions in my report.
  (3) `requests` as a list only states the routes. How arguments and the first reply fill the
  second request is engine code for each entry; no declarative form is proposed.
  (4) Invented and unchecked values: `120` seconds, the two paths, `q8`, `sha256:0000`, the
  model names. Left out: a detector's size limit for `too_long`,
  whether an entry may still say it has tools before slice 6, and what the row's `binding`
  holds. I did not read the 31 `agents` JSON schema or `AgentBindings.cs`.

### E31. The findings format's members

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** A finding's codes are `codes`, a list of `{ system, code }`. Its sentence number
  is `sentence_number`, an integer counted from 1; not `sentence`, which means words told to a
  person or a model. Enum values are the service's values rewritten in snake_case by one fixed
  rule: `medication_name`, `neutral_possible`, `positive`, `current`. A span's `length` counts
  code points of the stored text, so a span that crosses a line ending is one longer for each
  line ending in it than the service reported, and `text` is exactly those stored characters.
  ```json
  { "span": { "text": "letrozole\r\n2.5 mg", "offset": 13, "length": 17 },
    "category": "medication_name", "certainty": "neutral_possible",
    "conditionality": "none", "association": "subject", "temporality": "current",
    "codes": [ { "system": "rxnorm", "code": "72965" } ], "sentence_number": 2 }
  ```
- **Rule:** `producers.md`, round 3: "Every code the service returns is kept, as a list of
  `{ system, code }`"; the decision of 2026-12-06: "The engine adds a sentence number to each
  finding". `names.md`, ruling 24: "a value, and every name an author chooses (ids, field
  names), is snake_case"; ruling 25: "`sentence` and not `reason`". `design-rulings.md`, R8:
  "The new catalogue formats' fields follow the case rule". `package-questions.md`, P20: "every
  offset a rule or History reads counts in the stored text". `quick-rulings.md`, #1465, point 5:
  inputs "are converted the same way on arrival". `producers.md`, round 2: "`length` is the
  match's length in the original".
- **Basis:** `follows directly` for the enum spelling (ruling 24 with R8). `nearest ruling` for
  `length` (P20 says offsets count in the stored text, and a length that counted in another
  text would not point at the same characters). `judgement` for `codes` and `sentence_number`.
- **Changes from 31:** none; the format is new at 32.
- **Not checked:** the service's full list of categories and assertion values, so the rewriting
  rule was not run over them. Whether `system` values (`rxnorm`, `snomed_ct`) are rewritten too;
  round 6 calls them "plain strings", so they may stay as the service writes them. The example's
  `rxnorm` is my spelling. Whether relations carry the same members.

### E32. The values a key of `expect.reads` may hold, and the refusal sentence

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** A key holds `false` and nothing else. `"model": false` means no read may carry
  that flag. A key that is absent constrains nothing. `true` and `null` are refused at publish.
  This holds on a node, a check and a deliverable alike. Draft sentence, for the sentence
  review: *"\<Subject\> expects no model-derived read, and reads \<path\>, which is
  model-derived."* (with "run-dependent" and "profile-carrying" for the other two keys).

  ```json
  "expect": { "reads": { "model": false } }
  ```

- **Rule:** `producers.md`, round 11, "Requiring what a read may carry": "for example
  `"requires": { "modelDerived": false }`. Publish refuses when any read could carry the flag";
  "It is the guard that refuses". `migration-round.md`, A11: the migration writes `{}`, which
  constrains nothing. `names.md`, G7 and `package-questions.md`, P35 for the three keys.
- **Basis:** `nearest ruling`. The one ruled value is `false`, and `{}` is already the one way
  to say "no constraint", so `true` would be a second way to say it or a meaning no ruling
  gives. The sentence is `judgement`.
- **Changes from 31:** none; the member is new at 32.
- **Not checked:** whether the owner wants `true` to mean "must carry"; no note mentions it.

### E33. Whether a value that is `null` as a whole is empty for `onEmpty`

- **Status:** ruled by the owner, 2026-12-22 (`design-rulings.md`, R67).

- **Proposed:** Yes. A value that is `null` as a whole is empty, on every kind that carries
  `onEmpty`. So `accept` keeps the `null`, `fail` fails the node with the sentence, and `retry` on an
  `agent` node asks once more. `null` is still not validated against the format.
- **Rule:** `package-questions.md`, P32: "An object is empty when every member is `null`, blank text
  or an empty list." 31 part 03 § 6.2 and `quick-rulings.md` #1533: `blank` is true for `null` text
  and for an absent list. `quick-rulings.md`, #1593: "the agent node's test (blank text or an empty
  list)" and "`null` is not validated".
- **Basis:** `nearest ruling`
- **Changes from 31:** 31 has `failIfEmpty` on agent nodes only and does not say what `null` is.
- **Not checked:** #1533 keeps an absent list distinct from an empty one inside a rule; this answer
  does not change that, but it does treat the two alike for `onEmpty`. What the 31 engine does with
  a `null` reply was not read. The migration writes `accept` on `computed` and `call` nodes, so no
  migrated package changes.

### E35. Whether a 3xx answer to an `agent` call is `redirected` or, as at 31, has no kind and ends the job

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** As at 31. A 3xx answer to an `agent` call has no kind: the attempt fails with an
  error naming only the status, and the job ends with A06-010. `redirected` stays a kind of `detect`
  and `retrieve` nodes only, and the node's `onFailure` does not apply to a 3xx on an agent call.
- **Rule:** `producers.md`, round 4, "Failures of a `detect` and a `retrieve` node": "One new kind,
  `redirected`: a redirect off the allowed hosts". 31 part 09 § 3.4: "An answer with an HTTP status
  the table doesn't name (1xx, 3xx, or above 599) has no kind ... The job ends with A06-010".
  `reconciliation.md`, point 15: the new kind "takes a 3xx out of that path for `detect` and
  `retrieve`".
- **Basis:** `follows directly`
- **Changes from 31:** none.
- **Not checked:** a 3xx on a `detect` or `retrieve` call that points to an allowed host; round 4
  names only a redirect "off the allowed hosts".

### E37. What reads the order of the producer values

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** Nothing reads it. The six values are a closed set with no rank. No rule, check or
  engine step compares two producers, and a package cannot read a producer at all. The order is
  only the order in which the documents and the schema list the values.
- **Rule:** `producers.md`, round 1: "A package cannot read the producer in this version. It is in
  the record". `producers.md`, round 4: "a new value placed second", with no use of the place
  stated.
- **Basis:** `judgement`
- **Changes from 31:** none.
- **Not checked:** whether History's planned grouping of rows (K33, Milestone 41) means to use the
  order.

### E38. Whether `attention` stays a reserved producer word

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** No. `attention` is not a word of 32. It is refused like any value outside the
  producer list, with no sentence of its own. `grounded` is the only reserved producer word.
- **Rule:** `producers.md`, opening: "`detected` replaces `attention` at the next spec version
  (the owner, 2026-11-30)". `producers.md`, round 10: "The producer is `quoted` at 32, and
  `grounded` stays reserved ... kept for a later check of support". `names.md`, ruling 8.
- **Basis:** `nearest ruling`. `grounded` was kept on purpose, for a named later use;
  `attention` was replaced and has none.
- **Changes from 31:** `attention` leaves the reserved list; publish still refuses it.
- **Not checked:** the code's `ReservedProducers` list was not opened. Whether `extracted`, which
  the engine writes on an extraction row and no author may write, is called "reserved" at 32 is
  the same kind of question and is not in this entry.

### E39. Whether `alwaysRun.reason` is one string or an array of lines

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** One string. It is never `null`, never `""` and never only spaces.
  ```json
  { "alwaysRun": { "reason": "The reader's condition reads a node inside the loop." } }
  ```
- **Rule:** `names.md`, ruling 12: "`alwaysRun` holds `null` or `{ "reason": "…" }`".
  `gates.md`, ruling 10: "a node member with a required reason". `names.md`, ruling 29 (an
  author's `sentence` is one string); H24 ("A `title` of only spaces is refused").
- **Basis:** `follows directly` for the type: ruling 12 writes the value as one string, and no
  later ruling changes it. `nearest ruling` for refusing spaces only (H24, and "required").
- **Changes from 31:** none; `alwaysRun` is new at 32.
- **Not checked:** a length limit. `description` is capped at 500 code points; nothing caps a
  reason. `description` is an array of lines, so the two "for people" texts on a node would
  differ in form.

### E40. The settings of the classifier a macro generates

- **Status:** ruled by the owner, 2026-12-22 (`design-rulings.md`, R68). Narrowed by one
  member's value: in a macro's `classifier`, `prompt.parts` must be `null`
  (`design-rulings.md`, R77).

- **Proposed:** The `classifier` struct carries the same settings as a hand-written classifier
  node, each written by the author: `onEmpty`, `expect.reads` and `prompt`. The migration writes
  the values that keep 31: `onEmpty` from the node's `failIfEmpty` (`null` becomes `accept`),
  `reads: {}`, `prompt.format: "plaintext"` and the node's `ordered`. `parts` is `null` until E43
  is answered. These are settings of a call that a model answers. The generated classifier has not
  been tried on a model (N2).

  ```json
  "classifier": {
    "producer": "generated",
    "format": { "$ref": "judgement", "x-evidence": "none" },
    "using": "judgement_strict",
    "prompt": { "format": "plaintext", "parts": null,
                "markers": { "ordered": false, "sentence": true } },
    "body": ["{{ input.consult_draft.content }}"],
    "question": ["Does the plan ask the patient to come back for a review?"],
    "onInvalid": { "action": "retry", "sentence": true },
    "onEmpty": { "action": "accept", "sentence": false },
    "onFailure": { "action": "retry", "sentence": true },
    "expect": { "reproducible": { "answer": false, "reason": false, "evidence": false },
                "reads": {} }
  }
  ```

- **Rule:** `package-questions.md`, P7, "A generated classifier is then the same thing as a
  hand-written one, kept in the macro's file"; P2's "Read first", "A macro file has no place for
  `using`, the `on…` structs or `expect.reproducible`, all required on an agent node";
  `macros-round.md`, M10, "required on every agent node", and M17; `names.md`, G16, "Every node
  kind may write `expect.reads`", and the migration table, `"failIfEmpty": null` becomes
  `{ "action": "accept", "sentence": false }`; `migration-round.md`, A11; `formats.md`, #1546,
  "The migration writes `plaintext` on every node".
- **Basis:** nearest ruling
- **Changes from 31:** none in behaviour. 31 has no generated classifier; the moved node keeps its
  settings.
- **Not checked:** P2's own list of members names `onInvalid`, `onFailure` and `expect` and not
  `onEmpty` or `prompt`, so this adds two members to what P2 wrote. All 9 `judgement` nodes in the
  fixtures have `"failIfEmpty": null` and `"ordered": false`, so no fixture has a sentence to
  carry over. Under P32 a judgement is empty only when `answer` is `null` and `reason` is blank;
  that case was not tried. `markers` never acts on a classifier (part 06 § 11.2), so the author
  writes a member with no effect.

### E41. How a classifier's question is joined to the body, and its place relative to the marker sentence

- **Status:** accepted by the owner as part of the batch, 2026-12-22. That a classifier gets no marker sentence is already in the design (M13).

- **Proposed:** The engine sends the body, then one blank line, then the question's lines, joined
  as a part's lines are (K50). This is the text the three edited 31 classifiers send today, so
  splitting the question out of the body changes no prompt. No marker sentence is ever sent to a
  classifier, so the two never meet. This is text a model sees. The join and the place after the
  body have not been tried on a model (N2).

  ```text
  {{ input.consult_draft.content }}

  Does the draft book a follow-up visit?
  ```

- **Rule:** `producers.md`, round 8, "The engine places the question after the body"; 31 part 10
  § 1.4, A10-077, "on the prompt's last line"; `migration-round.md`, A2, "with its body
  unchanged"; `macros-round.md`, M13, "left out of the prompt in a run where no marker is
  offered"; 31 part 05 § 8.3, "its `format` a text format … A marker has no place in an object
  reply".
- **Basis:** judgement for the join; follows directly for the marker sentence
- **Changes from 31:** none in the text sent. The question is a member, not the body's last line.
- **Not checked:** 3 of the 9 fixture `judgement` nodes have a question, each after one blank
  line; the other 6 end with an empty question line, in the two packages that are rewritten by
  hand. Whether trailing blank lines of a body are trimmed before the join was not decided here.
  Part 06 § 11.2 already says the sentence and the question never meet; part 04 § 7.4 still lists
  it as not ruled.

### E42. Whether `item.title` may be placed in a classifier's question

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** Yes, as `{{ item.title }}`, wherever a question may place `item` today: inside a
  loop over a snippet folder. There it is the file's own `title`, or the loop's `title` and the
  position: package text, never patient data, and kept for life with the rendered question. M15's
  refusal covers it as it covers any `item` read: a macro whose question places `item.title` may be
  placed only inside a loop over a snippet folder.
- **Rule:** `producers.md`, round 8: "A question may place package text and any `kept` leaf: a
  snippet, the `item` of a loop over a snippet folder". `names.md`, H30: "`item.title` never holds
  patient data, so it is kept for life". `macros-round.md`, M15. `design-rulings.md`, R33.
- **Basis:** `nearest ruling`
- **Changes from 31:** 31 has no `question` member and no `item.title`.
- **Not checked:** the wider reading. In a loop over data `item.title` is also package text ("Section
  2"), so round 8's general rule would allow it there too; round 8 and M15 name only the folder
  loop, and this proposal keeps to them.

### E43. Whether a classifier's `body` may place a snippet with an `if`, and the refusal of a part or a macro in it

- **Status:** accepted by the owner as part of the batch, 2026-12-22. Kept by R77: in a macro's
  `classifier`, `prompt.parts` must be `null`, and a part placed in its body is refused
  (`design-rulings.md`, R77).

- **Proposed:** The body is an agent node's body, so it may place a snippet, with or without an
  `if`; the snippet's `if` is decided at that placement, as everywhere. A macro placement is
  refused, because the classifier's format is `judgement`, an object. A part placement is
  refused, because the struct declares no parts. Both use the sentences a hand-written
  classifier node would get.
- **Rule:** `package-questions.md`, P7: the body is written "as a node's body is written", and
  "A generated classifier is then the same thing as a hand-written one". 31 part 05 § 8.3: a
  placing node's format is a text format; "A marker has no place in an object reply". 31 part
  05 § 7.2: "A placement naming no declared part is refused (R-P1)". 31 part 05 § 6.3 (as part 06
  § 14 states it): a placed snippet "has its own `if` decided at that placement".
- **Basis:** `follows directly` (P7 makes it a node's body; the three answers are the rules of
  any agent node with an object format and no parts).
- **Changes from 31:** none; the struct is new, and the rules are 31's for a node.
- **Not checked:** 31's sentence for a macro placed by a node with an object format was not
  looked up by its id.

### E44. How a snippet placement is spelled in a question, and whether a placed snippet may have an `if`

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** It is spelled as everywhere: `{{ snippet.<id>.content }}`, and
  `{{ snippet.<folder>.<id>.content }}` for a folder item; the bare form is refused. A snippet
  placed in a question must have `"if": null`, and may itself place only what a question may
  place. Publish refuses the question otherwise.

  ```json
  "question": ["Does the note cover {{ snippet.review_topic.content }}?"]
  ```

- **Rule:** 31 part 05 § 6.3 and `macros-round.md`, M2 and M9: a placement names the member it
  places and the bare form is refused. `producers.md`, round 8: "Simple placements only: no
  `if`, loop or renderer pipe"; "A question that places only snippet values is rendered in full
  at publish". `macros-round.md`, M20: a snippet placed in the marker sentence needs "an `if` of
  `null`", so that "the whole sentence is then known at publish". `placements.md`, "What may
  nest": a snippet may place "whatever its host may place".
- **Basis:** the spelling `follows directly` (one way to place a snippet); the `if` of `null` is
  `nearest ruling` (M20 rules it for the other short engine-sent text, for the same reason).
- **Changes from 31:** none; a question is new at 32.
- **Not checked:** whether the block form `{{~ … }}` is allowed in a question line; whether M20's
  other two conditions (no `{{ … }}` in the snippet's body, format `plaintext`) should apply to
  a question as well.

### E45. Whether a generated classifier is called when its macro is placed twice in one node and the `if`s above only one placement hold

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** Yes, it is called once. The one classifier is asked when the macro's own `if` holds,
  the placing node runs, and every `if` above at least one of the placements holds. It is not
  called when no placement can be offered. Its answer serves each placement that is offered.
- **Rule:** `gates.md`, ruling 6: "The derived part is the `or` of what its readers need, so
  whenever a reader runs, the node it reads has run." `gates.md`, ruling 15: "A macro placed twice
  in one node still has one classifier." `design-rulings.md`, R17: "asked only when every `if`
  above it holds".
- **Basis:** `nearest ruling`
- **Changes from 31:** 31 refuses a second placement and has no generated classifier.
- **Not checked:** how the generated classifier's gate is written in `resolve.json` (K20); nothing
  was tried on a package.

### E46. A macro whose `if` reads more than one hand-wired classifier

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** The rewriter moves none of them. Each classifier stays a node and gets its
  `question` by step 47; the macro keeps `"classifier": null` and its `if` keeps every read. The
  rewriter writes one notice that names the macro and the classifiers. The agent may then split
  the macro into one per placing node, each with its own `classifier` and a shared snippet, and
  records that choice.
- **Rule:** `gates.md`, ruling 14, "only when the macro's `if` is the classifier's only reader"
  and "a classifier that something else also reads is left, with a notice"; ruling 16, "A macro
  keeps one question"; `migration-round.md`, A12, "rewrites it when an exact equivalent exists",
  and A10.
- **Basis:** nearest ruling
- **Changes from 31:** none. A hand-written classifier node read by a macro's `if` stays allowed.
- **Not checked:** 0 of 25 fixtures have the case: 8 macros read a `judgement` node's answer and
  each reads exactly one. At 31 the case was itself a hand edit (A10-078: split the macro, or
  choose its condition), so a published 31 package has it only where the editor chose a condition.

### E48. Whether the block-read refusal applies on a Markdown prompt

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** No. A prompt and a part are not judged, as at 31, whatever `prompt.format` is.
  On a Markdown prompt the member turns on the single-line-ending warning and the hard-break
  rule, and nothing else.
- **Rule:** 31 part 05 § 2.6: "A prompt and a part are not judged". `formats.md`, #1546: "What
  the member drives: the line-ending warning and the hard-break rule on Markdown prompts, and
  the Editor's choice of editor"; "A prompt accepts snippets and parts of any text format, with
  nothing escaped or converted: the model reads the source text either way".
- **Basis:** `follows directly` (#1546 lists what the member drives; the refusal is not on the
  list, so 31 holds).
- **Changes from 31:** none.
- **Not checked:** nothing.

### E50. What `.stopped`, `.passes` and `.history` give on a flow node skipped by its own `if`

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** All three read `null`, as `.value`, `.items` and `.content` do. `.state` is
  `skipped` and says why. `.passes` is not 0 and `.stopped` is not `"check"`: those are the answers
  of a `while` that ran its check and made no pass, which is a different thing.
- **Rule:** `gates.md`, ruling 3: a flow node skipped by its own `if` "reads as one inside an
  untaken branch reads at 31: state `skipped`, with `.value`, `.items` and `.content` reading
  `null`". 31 part 03 § 6.1: a node that did not complete reads `null`, "`.state` says why". 31
  part 04 § 3.2: zero passes give "`.passes` is 0, `.stopped` is `"check"`". `producers.md`, round 6:
  "Unknown stays unknown".
- **Basis:** `nearest ruling`
- **Changes from 31:** none known; 31 does not say what these members read on a loop in an untaken
  branch.
- **Not checked:** what the 31 engine gives for `.stopped`, `.passes` and `.history` on a loop in an
  untaken branch.

### E52. How a whole snippet folder is passed into a function

- **Status:** ruled by the owner, 2026-12-22 (`design-rulings.md`, R70).

- **Proposed:** The argument is the folder's reference, written as a loop's `in` writes it. The
  parameter declares a named list format whose element is the folder's `format`. Inside, the loop
  runs over `param.<id>.value`; `item.value.<field>` and `item.title` are read as in any loop.
  `item.content` and `item.id` may be read there, and publish then refuses every call that passes
  that parameter anything other than a snippet folder.

  ```json
  "with": { "standards": "snippet.standards", "draft": "input.consult_draft.content" }
  ```

  ```json
  "inputs": { "standards": { "title": "The standards", "description": null,
                             "format": "standard_sections" } }
  ```

- **Rule:** 31 part 04 § 7.7, "Each argument is a reference string, as `in` is" and "Each argument
  is type-checked against its parameter's format"; `package-questions.md`, P46, "publish knows at
  each call what is passed"; `macros-round.md`, M15, "checked at each place the macro is used";
  `formats.md`, #1426 (formats are always named).
- **Basis:** nearest ruling for the spelling and the format; judgement for `item.content`
- **Changes from 31:** 31's list of argument forms has `snippet.<folder>.<item>` and not the
  folder; this adds `snippet.<folder>`.
- **Not checked:** 0 of 25 fixtures define a function (every `functions/index.json` has
  `"items": []`) and 0 have a `call` node, so nothing in the fixtures uses this. The other answer
  for `item.content` is to refuse it inside a function, because the parameter's format types only
  the value; then a function cannot read an item's body unless the caller loops and passes `item`.

### E53. Whether a loop over a parameter that is passed a snippet folder is "a loop over a snippet folder"

- **Status:** ruled by the owner, 2026-12-22 (`design-rulings.md`, R70).

- **Proposed:** Yes, when every call passes that parameter a snippet folder. Publish checks it at
  each call. A macro whose question places `item` may then be placed inside such a loop, and
  publish refuses a call that passes the parameter data.
- **Rule:** `package-questions.md`, P46, "as it would outside the function; publish knows at each
  call what is passed"; `macros-round.md`, M15, "publish refuses any placement of that macro
  outside a loop over a snippet folder … checked at each place the macro is used".
- **Basis:** nearest ruling
- **Changes from 31:** none; 31 has neither the question nor a folder passed whole.
- **Not checked:** 0 of 25 fixtures define a function. The refusal's sentence is not written.

### E54. What a generated classifier's body may read inside a function

- **Status:** ruled by the owner, 2026-12-22 (`design-rulings.md`, R70).

- **Proposed:** What a prompt inside that function may read: `param.<id>`, the function's own
  nodes, `item` and `pass` of loops inside it, and snippets the function owns or lists in `uses`.
  A read of `input.*`, of a node outside, or of `run.*` is refused at that placement, with a
  sentence that names the macro and the place. The macro's `if` still may not name a `param`.
- **Rule:** `package-questions.md`, P7, "Publish checks the body at each place the macro is
  placed, as it does a snippet's"; 31 part 05 § 3.2, as part 06 § 3 states it, "in the function's
  sealed scope inside a function"; 31 part 04 § 7.4, "Refused inside a function: `input.*`"; 31
  part 03 § 4.2, "a shared macro must not depend on one function's parameter".
- **Basis:** follows directly
- **Changes from 31:** none in the rule; the body is a new place it applies to.
- **Not checked:** 0 of 25 fixtures define a function. A macro whose body reads
  `input.consult_draft` cannot be placed both at the top level and inside a function; the author
  writes two macros over one shared snippet. Whether the body may read `profile.*` is E47.

### E55. How a gate is derived inside a function, and how a `call` counts as a reader

- **Status:** ruled by the owner, 2026-12-22 (`design-rulings.md`, R70).

- **Proposed:** A `call` reads everything its `with` names, so each of those is needed whenever
  the call is needed. No finer gate is derived from what the function does with a parameter.
  Inside the function, gates are derived as at the top level from the readers inside it, with
  `body.returns` needed whenever the call runs. The call's own gate comes from the call's readers
  and its `if`. One function called from two places gets the same inner gates; only the two calls'
  gates differ.
- **Rule:** `package-questions.md`, P5, "is needed whenever the `while` itself is needed. No finer
  gate is derived"; `gates.md`, ruling 6, "whenever a reader runs, the node it reads has run"; 31
  part 04 § 7.7, "Its dependency edges are its arguments" and "Its body runs inline"; § 7.6
  (`returns` always has a value); § 7.4 (the sealed scope).
- **Basis:** nearest ruling
- **Changes from 31:** none in what a function is; 31 derives no gates.
- **Not checked:** 0 of 25 fixtures define a function. `quick-rulings.md` moved #1527 (a
  function's inner edges in `resolve.json`'s graph) to Milestone 42 as "No reader in 32 needs
  them"; where an inner node's gate is kept in `resolve.json` (K20) may need those edges. #1547's
  body was not read.

### E56. Whether `detect` and `retrieve` nodes are allowed inside a function

- **Status:** ruled by the owner, 2026-12-22 (`design-rulings.md`, R70).

- **Proposed:** Yes. Each argument in their `with` follows the sealed scope, as a `call`'s does.
  `using` names a catalogue entry, which needs no listing in `uses`.
- **Rule:** 31 part 04 § 7.5, "Allowed: every kind a package's `nodes/` may hold";
  `design-rulings.md`, R4, "each value is a reference string or the literal `null`, as on a
  `call`"; 31 part 04 § 7.3, catalogue formats "are always available without listing".
- **Basis:** follows directly
- **Changes from 31:** none; the two kinds are new and 31's rule already covers them.
- **Not checked:** `producers.md`, rounds 3 and 4, were searched for the word "function" and not
  read in full; no line there speaks of a function's body. 0 of 25 fixtures define a function.

### E57. How the union format of an `if` or `case` is written with no inline schema

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** As a format file. The author writes `formats/<id>.json` with `anyOf` at its
  root, one branch for each format a body returns, and the flow node's `format` names it. When
  every body returns one format, the node names that format and no file is needed. The rewriter
  makes the file for a 31 node with an inline union, names it from the node's id, and writes a
  notice.
  ```json
  { "$schema": "urn:consultologist:spec:32:dialect", "title": "Note or class",
    "anyOf": [ { "$ref": "plaintext" }, { "$ref": "classification" } ] }
  ```
- **Rule:** `formats.md`, #1426: "A `format` member holds a name, or a named format narrowed
  where it is used ... An inline schema is refused"; "A one-off enum and a 'list of X' each
  need a format file, with no exception"; "A format file may still nest shapes within itself".
  31 part 04 § 5.3: "the union of what its bodies return ... in JSON Schema `anyOf` ... with no
  wrapper object". Part 01 § 14.1 (31 part 02 § 3.3): `anyOf` is allowed, "not at the root of a
  format sent to a model". `design-rulings.md`, R28: the rewriter "names a format file from the
  input's or node's id, and writes a notice for each".
- **Basis:** `follows directly`. #1426 leaves a file as the only place a shape can be written,
  and the dialect already allows a root `anyOf` for a format no model is sent.
- **Changes from 31:** the union moves from the node's `format` member into a format file.
- **Not checked:** how many fixture `if` or `case` nodes have bodies of different formats
  (`formats.md` found all 169 nodes "name their format", which suggests none). Whether a branch
  of the `anyOf` may be a narrowed reference; I assume yes, as anywhere a `$ref` stands.
  The dialect id in the example is E5's proposal.

### E58. The gate for a reader inside nested loops

- **Status:** ruled by the owner, 2026-12-22 (`design-rulings.md`, R69: the coarser gate, not the refusal proposed below).

- **Proposed:** Where the inner list is a field of the outer item, publish writes a `some` inside
  a `some`, and the inner rule reads the outer item as `item.parent`. Where the inner list is the
  output of a node inside the outer loop, publish refuses and `alwaysRun` is the way out, because
  the gate would read a node inside the loop. A coarser gate over the outer list alone is not
  derived.

  ```json
  { "some": [ { "var": "input.sections.value" },
              { "some": [ { "var": "item.value.paragraphs" },
                          { "===": [ { "var": "item.value.kind" }, "narrative" ] } ] } ] }
  ```

- **Rule:** `gates.md`, ruling 9, "Where it reads a node inside the loop, publish refuses, and
  'always run' is the author's way out", and ruling 12, "A gate tests the loop's list for every
  reader inside a loop"; `design-rulings.md`, R15, "only when the per-item condition reads
  `item.value` and values outside the loop"; `producers.md`, round 6 (`item.parent` in a list
  operation, as part 05 § 2.4 states it).
- **Basis:** nearest ruling
- **Changes from 31:** none; 31 derives no gates.
- **Not checked:** 2 of 25 fixtures have a loop inside a loop (`composer-sources`,
  `example-nested-note`). In both the inner list is `node.outline.value.points`, made inside the
  outer loop, and no node inside the inner loop reads a node outside both loops, so neither is
  refused by this. The refusal costs an author more than a coarser gate would: with `alwaysRun`
  the node runs on every job. P5 chose the coarser gate for a `while`; if the owner prefers that
  here, it is a second option. `producers.md` round 6 was read only through part 05.

### E59. Whether `alwaysRun` is allowed on a node whose gate is over the size bound

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** Yes. A gate over 1,000 expression nodes is a gate publish cannot derive, since it
  may not keep it and never shortens it. Publish refuses the package, and the sentence names two
  ways out: make the conditions smaller, or write `alwaysRun` with its reason on the node.
- **Rule:** `gates.md`, ruling 8: "Publish refuses a gate over it and never shortens one";
  ruling 10: `alwaysRun` is "allowed only where publish cannot derive a gate"; ruling 9 and
  `design-rulings.md`, R15: in both named gate refusals "`alwaysRun` is the way out".
  `migration-round.md`, A12: "A node with no derivable gate, and a gate over the size bound, are
  hand edits"; R16: the agent making a hand edit "may write `alwaysRun` with its reason".
- **Basis:** `nearest ruling`. Every other gate refusal has `alwaysRun` as its way out, and A12
  with R16 gives the over-bound case the same hand edit.
- **Changes from 31:** none; gates and `alwaysRun` are new at 32.
- **Not checked:** whether any fixture's derived gate comes near the bound. A12 lists the two
  cases as two things, which can also be read as "the over-bound case is not a no-gate case";
  if the owner reads it so, the only way out is smaller conditions.

### E60. Every case where publish cannot derive a gate

- **Status:** accepted by the owner as part of the batch, 2026-12-22. **Updated:** R53 adds a third case where `alwaysRun` is allowed: a node that nothing reads (`design-rulings.md`, R53). R63 takes it off check loops.

- **Proposed:** The list is closed, and `alwaysRun` is refused outside it:
  1. a reader inside a loop whose per-item condition reads anything other than `item.value` and
     values outside the loop: a node inside the loop, `item.id`, `item.content`, `item.title`
     or any other member of `item`;
  2. a gate over the size bound (if E59 is ruled as proposed).

  A node read only by a `while` is not a case: its gate is the `while`'s need. Two more cases
  wait on entries that are not answered here: a reader inside nested loops (E58) and a node
  inside a function (E55).
- **Rule:** `design-rulings.md`, R15: "Publish derives a `some` gate only when the per-item
  condition reads `item.value` and values outside the loop". `gates.md`, ruling 9: "Where it
  reads a node inside the loop, publish refuses"; ruling 8 for the bound; ruling 10 for the
  refusal elsewhere. `package-questions.md`, P5 for the `while`.
- **Basis:** `follows directly` for case 1 (R15's "only" closes it); case 2 rests on E59.
- **Changes from 31:** none; new at 32.
- **Not checked:** #1547's body, which part 05 cites for "publish refuses the package where it
  cannot derive a gate", was not read. Part 05 § 7.6 says "the rulings name two such cases";
  under R15's "only" the first case is wider than the two it lists, as § 7.4 of the same part
  notes for `item.title`.

### E61. What publish does with a node that nothing reads

- **Status:** ruled by the owner, `design-rulings.md`, R53: refused unless the node carries `alwaysRun`.

- **Does not follow:** two rulings on like cases point opposite ways, and 31 ran such a node on
  every job, so the answer changes what the record holds and what the author pays. A declared
  part that is never placed "is still refused" (`placements.md`, "Placed more than once"); an
  `extract` whose `.content` is never read gets a warning (`input-kinds.md`, § Extraction:
  "Publish warns when `extract` is set and `.content` is never read"). The options:
  1. **Refuse.** A node no deliverable, check or condition reads is dead text. This is the
     strict reading, and the migration then needs a hand edit for each such node (A12).
  2. **Warn, and never run it.** The gate is the `or` of no readers, so it never holds; the
     publish report names the node. A node that ran at 31 only to leave a row in the record
     stops running, and the author is told.
  3. **Refuse unless `alwaysRun` is written.** The node then runs on every job as at 31, with a
     reason. This needs ruling 10 widened, since publish can derive this gate.
- **Rule:** none states it. Part 05 § 7.1 cites #1547 for "A node nothing needs does not run".
- **Basis:** none.
- **Changes from 31:** each option changes 31, where the node runs on every job.
- **Not checked:** #1547's body; how many fixture nodes have no reader; whether a check counts
  as a reader for this purpose, which waits on E63.

### E64. Whether a list of `check_result` is a built-in format or a file in each package

- **Status:** accepted by the owner as part of the batch, 2026-12-22. **Added on acceptance:** the file has the fixed name `check_results`. The name is ruled (`design-rulings.md`, R81).

- **Proposed:** A file in each package that has a check loop. No built-in is added. The rewriter
  makes the file once for a package, names it by rule, and every check loop of the package names
  it.
  ```json
  { "$schema": "urn:consultologist:spec:32:dialect", "title": "Check results",
    "type": "array", "items": { "$ref": "check_result" } }
  ```
- **Rule:** `formats.md`, #1426: "A one-off enum and a 'list of X' each need a format file, with
  no exception. The cost is known: 30 of the 33 inline formats in the fixtures are these two
  shapes"; "The migration creates one format file for each distinct inline shape in a package".
  `design-rulings.md`, R28: naming a new format file is done "by rule", with a notice.
- **Basis:** `follows directly`. The owner ruled "no exception" knowing that "a list of block
  Markdown" is written 14 times in the fixtures, and added no built-in list for it.
- **Changes from 31:** the inline `{ "type": "array", "items": { "$ref": "check_result" } }`
  becomes a named file in each package that has a check loop.
- **Not checked:** how many fixture packages have a check loop. R28 names a file "from the
  input's or node's id"; with one shared file for several loops the name would come from the
  first loop, or be a fixed name such as `check_results`. That naming rule is not ruled.

### E68. Whether a 31 job's PDF carries the job id in its footer

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** Yes. Every PDF the engine makes carries the job id in its footer, a 31 job's
  included. PDFs are made in shared code at send time, and the ruling says "each PDF". The job id
  is not patient data. P38's limit to 32 jobs covers the recorded copy, the log and release only.
- **Rule:** `review-delivery.md`, ruling 14: "Each PDF carries the job id in its footer." Ruling 5,
  the like case: "The change is in shared code, so it applies to 31 jobs too." `package-questions.md`,
  P38: "The recorded copy, the log and release apply to 32 jobs only."
- **Basis:** `nearest ruling`
- **Changes from 31:** a 31 job's PDF gains a footer line.
- **Not checked:** whether a test pins the layout of a 31 PDF; `ConsultDocumentPdf.Render` takes the
  spec version, so the code could branch, and this proposal says it should not.

### E69. Whether a release reason of only spaces is refused, and any limit on its length

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** A reason that is empty or holds only white space is refused, at the door and on
  the screen. No length limit of its own follows from any ruling; the request's size limit is
  the only bound until slice 5's plan names a number.
- **Rule:** `review-delivery.md`, ruling 3: the clinician "writes a required reason and
  releases". `names.md`, H24: "A `title` of only spaces is refused". `producers.md`, round 8, of
  a question: "Empty or white space is refused".
- **Basis:** `nearest ruling` for only spaces (a required text is not blank, twice ruled); the
  length is `judgement`.
- **Changes from 31:** none; release is new at 32.
- **Not checked:** whether the Api has a request size limit that would bound the reason; whether
  the reason is trimmed before it is hashed, which belongs with the log's hashes (K29).

### E73. How "sent alone" is formed for a released deliverable where the folder's bundle is `zip`

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** A plain attachment: the one password-protected PDF, named for the deliverable, with
  no archive. "The bundle is not sent again", so nothing of the bundle's form is repeated.
- **Rule:** `package-questions.md`, P40: "A blocked deliverable in a bundle that is released later
  is sent alone, to its destinations. The bundle is not sent again."
- **Basis:** `nearest ruling`
- **Changes from 31:** 31 has no release.
- **Not checked:** the other reading. Today's code (`V31/DeliveryChannels.cs`, line 218) puts a
  bundle's PDFs in one archive named for the folder and the job, also when only one document was
  released. An archive of one for the released document would carry the same file name as the
  archive already sent. That is a second reason for the plain attachment, and it is mine, not a
  ruling's.

### E75. Whether a manual copy of the whole text is a `copy` or a `copy_partial`

- **Status:** accepted by the owner as part of the batch, 2026-12-22. It was already ruled by the review round (rulings 6, 16, 17), and the design is corrected.

- **Proposed:** A `copy`. `copy_partial` is only a copy of part of the text. The entry holds the
  hash of the copied text, which for the whole text is not a small-value hash.
- **Rule:** `review-delivery.md`, ruling 17: "A manual copy of part of the text is recorded as a
  partial copy". Ruling 6: "A copy is recorded ... who, when, and the hash of the copied text."
  Ruling 16: the log shows "the button, and a manual select-and-copy". `design-rulings.md`, R23.
- **Basis:** `follows directly`
- **Changes from 31:** none; a 31 job's copy is not recorded (P38).
- **Not checked:** how the page tells a whole selection from a part, and whether a manual copy of
  the whole page text hashes the same as the Copy button's text. Both wait on K30 (the plain-text
  projection or the Markdown).

### E80. What the rewriter writes in `question` before the hand edit

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** An empty list, and the body is left as it was, with the question still on its
  last line. Publish refuses the empty question, and the notice names the file and the member.
  The rewriter does not take the body's last line by rule.

  ```json
  "question": []
  ```

- **Rule:** `migration-round.md`, A2, "leaves the `question` as a hand edit"; `producers.md`,
  round 8, "Empty or white space is refused" and "The migration tool moves nothing by guesswork";
  31 part 10 § 1.2, "an **empty question line**, a hand edit … that publish refuses until it is
  written". The 30-to-31 migration wrote an undecided `instruction` as `[]` (seen in
  `migrated/example-macros/macros/preamble.md`).
- **Basis:** nearest ruling
- **Changes from 31:** 31 left an empty last line in the body; 32 leaves an empty member.
- **Not checked:** By my count the rewriter meets 10 such questions in the fixtures: 3 `judgement`
  nodes that step 51 moves (`test/general`, `edge-missing-marker`, `edge-unruled-whitespace`),
  and 7 agent nodes on a package's own flat format with a closed leaf, which are classifiers under
  P1 (step 47). An eighth such node and 6 more `judgement` nodes are in the three packages
  rewritten by hand. The 8 were found by reading the format files, not with the checker. Whether
  the schema accepts `[]` on read is for the plan.

### E82. The rule a macro's `if` becomes in step 32, and how a macro choice is told from another optional boolean

- **Status:** accepted by the owner as part of the batch, 2026-12-22. The bare read is already in the design's examples (corrected 2026-12-22).

- **Proposed:** The comparison is replaced by the bare read; inside an `and` only that term
  changes. An input is a macro choice when it is an optional `boolean`, a macro's or macro
  folder's `if` reads it, and every read of it in the package is `=== true`, or every read is
  `!== false`. A snippet's `if` that reads it in the same form is rewritten the same way. Any
  other optional boolean stays optional with `"default": null`, with a notice where a macro reads
  it in another form.

  ```json
  "if": { "var": "input.include_follow_up.value" }
  ```

- **Rule:** `input-kinds.md`, "The input declaration", "their conditions become plain reads";
  `migration-round.md`, A11, "`false` where its macro's `if` was `=== true`, `true` where it was
  `!== false`", and A12, "when an exact equivalent exists"; 31 part 02 § 10 (the two forms).
- **Basis:** follows directly for the rule; judgement for how the input is told
- **Changes from 31:** the input is required with a default; the `if` has no comparison.
- **Not checked:** 14 optional boolean inputs in 8 fixtures. 6 are macro choices by this test (4
  read as `!== false`, 2 as `=== true`); 2 of the 6 are in packages rewritten by hand, and the
  other 4 are each also read by a snippet's `if` in the same form. 2 are read by a macro as
  `!== true` (both in packages rewritten by hand), 5 only by a node's `if`, and 1 by nothing I
  found. Whether 32's checker accepts a bare boolean read as a condition was read in part 03 line
  21 only ("must type as a boolean"). The design's own 32 examples write `=== true` on such an
  input (part 01 § 12.1, part 02 § 2.4, part 06 § 13.6).

### E83. Whether the rewriter writes `email_body` on any input

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** Yes. It writes `"channel": "email_body"` on the input whose id is `consult_draft`
  when that input is a text input and its channel is `null`. Where it is not a text input, or
  holds another channel, it writes no channel and a notice that the package no longer takes an
  email's body.

  ```json
  "consult_draft": { "source": { "channel": "email_body", "extract": { "format": { "$ref": "markdown", "x-layout": "block" }, "ocr": true } } }
  ```

- **Rule:** `migration-round.md`, A11, "the rewriter writes the value that keeps what 31 did";
  `package-questions.md`, P13, "at most one in a package, only on a text input", and round C's
  "Read first", "The body fills only an input whose id is `consult_draft`".
- **Basis:** nearest ruling
- **Changes from 31:** none for the sender. The input now says in the package what 31's engine did
  by its name.
- **Not checked:** All 25 fixtures have an input named `consult_draft`, each with `channel: null`.
  In 24 it is `markdown_block`. In `test/general` it is a list of `markdown_block`, which P13's
  "text input" does not clearly cover, so that one gets the notice. What 31 does with a body for
  a list input was not read in the code. The other answer, writing nothing, would make every
  migrated public package drop an email's body.

### E84. Two loops over one snippet folder whose `itemLabel`s name different fields

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** A hand edit. The rewriter copies neither field, writes `"title": ""` on each item
  of that folder, and writes a notice that names the folder, the two loops and the two fields.
  Each loop's heading node (step 29a) reads `item.value.<the field that loop named>`, so no
  document changes. The agent then chooses each item's `title` and records the choice.
- **Rule:** `names.md`, H22, "copies the field that a loop's `itemLabel` named … writes `""`
  wherever else no title existed. It makes up no title"; `migration-round.md`, A1, "writes a
  notice for each thing it cannot decide", and A10; `design-rulings.md`, R1, "from the field the
  loop's `itemLabel` named … so no document changes".
- **Basis:** nearest ruling
- **Changes from 31:** until the edit, the rail names that folder's items by the loop's title and
  position.
- **Not checked:** 0 of 25 fixtures have the case. 17 loops run over 12 snippet folders, 4 folders
  have more than one loop, and every one of the 17 names `title`. `""` is a valid `title`, so
  publish refuses only if 32 tracks open hand edits apart from the files (E79). A like case is not
  covered: one loop names a field and another over the same folder has `itemLabel: null`; after
  the copy the second loop's heading would change from the position name to the title. No fixture
  has it.

### E92. What the agent records after reading the run on dev, and who reads its record

- **Status:** accepted by the owner as part of the batch, 2026-12-22.

- **Proposed:** For each package, one entry in the migration's report: the package and version,
  the job id of the run on dev, the date, one of 31's three words (`close enough`,
  `needs a hand edit`, `ask the owner`) and one line for each thing that looked wrong. The owner
  reads the `ask the owner` entries only. The agent of the next slice reads the rest, since the
  packages are published again after each slice. The inputs are fictional, so the entry holds no
  patient text.
- **Rule:** `migration-round.md`, A7 and A20, "the package publishes at 32, and an agent reads one
  run on dev"; A10, "chooses freely and records it in the notice, without asking the owner about
  each"; A15, "packages on dev are published again after each slice"; 31 part 10 § 1.5, "It
  records *close enough*, *needs a hand edit* or *ask the owner*, with its reasons".
- **Basis:** judgement
- **Changes from 31:** 31's record judged each difference from 30; 32 compares nothing, so the
  entry judges the run by itself.
- **Not checked:** 31's review belonged to A3 and A4, which A7 and A8 replaced, so its three words
  are borrowed and not in force. Where the report is kept is E78 and E79. What makes an entry
  `ask the owner` has no rule at 32; 31's four cases needed a comparison with the old version.
