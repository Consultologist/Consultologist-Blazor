# Milestone 40: inputs

What the owner has decided for the inputs group: the input kinds, the file model, the converter,
the locale and the input declaration. Decided in session 2 (2026-11-26 and 2026-11-27), in eight
rounds, and corrected in session 3 (2026-11-30) against what Milestone 39 built in areas 12 to 16. The parent issue is
[#1442](https://github.com/Consultologist/Consultologist-Blazor/issues/1442).

The owner ruled the group settled enough on 2026-11-27. Nothing here is a plan yet. What is still
open is at the end.

## The kinds

| Kind | Issue | Decision |
|---|---|---|
| documents | #1431 | **Design:** PDF and DOCX as file values. Legacy `.doc` and macro-enabled files are refused. |
| images | #1430 | **Design:** JPEG and PNG as file values for multimodal agents. Embedding in deliverables comes later. |
| spreadsheets | #1434 | **Design as a door** into array-of-objects inputs: CSV and XLSX, with no new format. |
| DICOM | #1436 | **Out of scope,** with a refusal sentence. |
| archives | #1437 | **Refused,** with a refusal sentence. |
| audio and video | #1432, #1566 | **Stay outside the engine:** no audio or video input type. Whether a recording becomes an upload a package can take is #1566, in Milestone 42. **Since ruled** (`package-questions.md`, P18; `design-rulings.md`, R9): an audio file still fills a `transcript` input when speech-to-text is set up, as the code does today. |
| transcripts | #1432 | **Design:** a `transcript` format, a list of turns (§ Transcripts). |
| email | #1435 | **The mailbox stays the only door.** |
| FHIR, HL7 v2, CDA | #1433 | **Moved out of Milestone 40** to Milestone 42 (retitled "deferred from Milestone 40" on 2026-12-01), beside the integrations work in Milestone 24. |

The four that are only ruled on (#1432, #1435, #1436, #1437) stay open until their refusal
sentences are in a spec.

## The file model

- **A file is a value, by reference only.** It is never inline base64.
- **Two catalogue formats, `document` and `image`.** Each is a closed object of `mediaType`, `size`
  and `sha256`, with the accepted media types as an `enum` on `mediaType`. There is no new dialect
  keyword.
- **An input narrows the media types beside the reference** (the owner, 2026-12-01, replacing
  "a package declares its own format with a shorter enum"):
  `{ "$ref": "document", "properties": { "mediaType": { "enum": ["application/pdf"] } } }`.
  Publish checks that the list is a subset of the catalogue's.
- **No specVersion 31 package changes meaning.** Everything here arrives with the next spec version.
- **The template decides what a prompt gets,** by the read it places: `.value` sends the file as a
  message part, `.content` sends text. Publish refuses a file part when the bound agent does not
  declare that media type.
- **A file's text is its `.content`,** and it exists only where the input says how to extract it
  (next section).
- **Stripping at intake:** an image loses its EXIF, and the record keeps both hashes (as uploaded,
  as stored); the value's `sha256` is the stored one. A document is kept as uploaded, and the spec
  states which hidden content is not removed (tracked changes, comments, properties).
- **Retention:** file bytes are stored with the job's retained text, deleted after 7 days, never in
  telemetry, and the hash is kept permanently.

## Extraction

Extraction is explicit: a member of the input, not a node kind and not something the engine does
unasked.

- **An input has an `extract` member,** always written. `null` means no extraction.
  **Amended:** it sits in the input's `source` struct (`names.md`, H11); its `format` always
  names the input's own format, a `transcript` or a list of rows included, and `ocr` says what
  the input accepts (`package-questions.md`, P15 to P17).
- **It says two things:** the output `format` (`markdown_block` or `plaintext`) and `ocr` (`true`
  or `false`, with no default). The OCR model is the engine's choice, recorded on the row.
- **`extract.format` is `plaintext` or `{ "$ref": "markdown", "x-layout": "block" }`** (the owner,
  2026-12-01; § Text formats). Where this file says `markdown_block`, read that reference.
- **`extract` states its own layout, `block`** (the owner, 2026-11-30). It is written in `extract`
  and never taken from the input, and publish still refuses an `extract` that differs from the
  input's own format.
- **A `.content` read of an extracted `markdown_block` stands alone on its line,** as every block
  read does since Milestone 39's area 14 (S05-066, S05-067).
- **A file input with `extract: null` has only `.value`.** Publish refuses a `.content` read of it.
- **A `document` extracts to `markdown_block`** through the converter, or to `plaintext`. An
  **`image`** may set `extract` with `format: plaintext`, which gives its OCR text as `.content`.
- **Text inputs are explicit too.** At the next spec version a text-format input takes a document
  only when it has an `extract` member; 31's implicit extraction, and the `channel: image` door
  with it, become this member. The record changes from 31's accordingly.
- **One shape everywhere.** On a text input `extract` is the same `{ format, ocr }`, and publish
  refuses a `format` that differs from the input's own.
- **The migration from 31 writes `extract`** with the input's own format and `ocr: true` on every
  text-format input, and on each `channel: image` input, so a migrated package takes exactly the
  documents it took at 31.
  **Amended:** not exactly. A text input refuses a transcript file at 32 (§ Transcripts), and
  on a list input `extract.format` names the element's format; an inline-Markdown input takes
  no `extract` (`package-questions.md`, P16). The four file kinds the code accepts beyond the
  kinds table are ruled in P18.
- **A package test pins the extraction.** The test file gives the extracted text for an input
  beside its inputs, as it gives an agent's reply, and the run uses it exactly as written. A test
  that supplies a file with no pinned text is refused, so tests never run OCR.
- **The step runs once, at the start of the job,** before any node, so an unreadable or
  password-protected file refuses the job early. Publish warns when `extract` is set and
  `.content` is never read.
- **The step has its own record row,** tied to the input, in place of the header's list of
  extraction steps. #1438 adds OCR confidence to that row.

## The converter

- **The document-to-Markdown converter is the first slice of this group,** ahead of file values. It
  needs no file model: it changes what a document uploaded to a `markdown_block` input yields.
- **It arrives with the next spec version,** as `effectiveInputHash` definition 8. (The
  number is the plan's to fix: the line-ending switch comes before the converter and changes the
  hash definitions too, `quick-rulings.md`, #1465.) A 31 package
  keeps "extracted text, as at 30".
- **DOCX is converted by the engine's own code, reading the file directly with the Open XML SDK**
  (the owner, 2026-12-01, after #1538's measuring half). It reads everything, the equation
  included, with no HTML step in between; list numbering and heading styles are the engine's to
  resolve. Neither library measured keeps tables, and no service keeps a DOCX's lists. It is
  pinned by golden files.
- **PDF and scanned pages go through Content Understanding in Canada Central,** and the engine
  builds the Markdown from its structured result (the owner, 2026-12-01). That is the only route
  where the engine escapes the text and draws merged cells itself, and it marked every heading in
  the measurement. The service's own Markdown is not used. This replaces "the OCR service's
  layout model". The result is recorded with the service's dated version and marked best effort.
  The higher price is accepted.
- **Lists from a PDF or a scan are kept as read** (the owner, 2026-12-01): one paragraph per item,
  with the marker as read (`·`, `o`, `1.`) as text. No service marks them, and the engine has no
  rule of its own that rebuilds them: a packaged tool is preferred over a custom one. A DOCX's
  lists are real lists. Choosing a packaged tool, which would replace the PDF converter, is
  #1565 in Milestone 42.
- **Checks for the converter slice, on more than one document:** the prices, whether the output
  holds over days, heading levels on scans (a level 3 came back as 5), and what Content
  Understanding's `processingLocation: geography` means for a Canada Central resource. Heading
  levels are taken as the service gives them until that check says otherwise.
- **`plaintext` does not pay for structure:** a `plaintext` extraction keeps `prebuilt-read`, and a
  PDF with a text layer is parsed locally, as today. For `markdown_block`, a PDF with a text layer
  goes to the service too.
- **Tables:** one with no spans is a pipe table, one with spans a grid table, for DOCX and PDF
  alike.
- **The next spec version adds grid tables to the pipeline** (settled by the owner, 2026-11-30).
  31's pipeline leaves them out, and the pipeline is picked by spec version, so 31's bytes do not
  change. Markdig 0.41.3 already has the extension, and the escape already covers its characters.
  What the version must build: the PDF walker drawing merged cells and blocks inside a cell
  (MigraDoc has `MergeRight` and `MergeDown`; today a cell is drawn as one paragraph), a new
  version of `plain()`, and goldens for the Web and the PDF.
- **Page headers, footers, numbers and breaks are dropped,** and the extraction's record row says
  how many.
- **A figure is written as a Markdig figure block,** its detected text inside and its caption as
  the block's caption, without the picture. **A formula is kept as the characters written.** The
  row counts both.
- **The service or an off-the-shelf component is preferred over custom code.** What was read and
  measured is in [`layout-model.md`](layout-model.md).

## Transcripts

Decided on 2026-12-01, with the extraction and production group ([`producers.md`](producers.md)).
#1432 is retitled to this.

- **A transcript is its own format, `transcript`,** in the catalogue: a list of turns. Since #994
  (Milestone 39 and before) a `.vtt` or `.srt` file is flattened to `Speaker: text` lines, its
  timings dropped, and treated as a document's text.

  ```json
  [
    { "speaker": "Dr Lee", "text": "How have you been since the last visit?", "startMs": 4200, "endMs": 7900 },
    { "speaker": null, "text": "A line with no speaker and no timing.", "startMs": null, "endMs": null }
  ]
  ```

  | Member | Type | Meaning |
  |---|---|---|
  | `speaker` | string or `null` | the label in the file: a WebVTT voice tag, a `Name:` prefix, or the service's "Speaker 1" |
  | `text` | `plaintext` | what was said, with the file's tags and inline timestamps removed, as today |
  | `startMs`, `endMs` | integer or `null` | whole milliseconds from the start of the recording |

  All four members are always written, and the object takes no others.
- **Turns, not cues, by today's rule** (`TranscriptTurns`, #994): consecutive cues of one speaker
  merge, and unlabelled cues break at the end of a sentence. A turn starts at its first cue's
  start and ends at its last cue's end.
- **Times are whole milliseconds:** exact, hashed the same everywhere, and an expression can
  subtract them.
- **The engine no longer flattens when it reads the file.** A `.vtt` or `.srt` file, or the
  speech-to-text result, fills a `transcript` input directly. An author who wants the flattened
  text asks for it in a `computed` node, with a new operation, `transcript_text(x)`, returning
  `plaintext`: one `Speaker: text` line per turn, the same bytes the engine writes today. The
  exact name is confirmed when the spec text is written.
- **At the next spec version a text input refuses a transcript file,** with a sentence pointing to
  a `transcript` input. 31 packages keep running at 31 as they do today.
- **The migration from 31** turns each input with `channel: transcript` into a `transcript` input,
  adds a `computed` node that flattens it, and points the package's reads at that node, so the
  package sends its agents the same text as before. Other text inputs are left alone.
  **Amended:** the text may differ, as this section says further down of the library that reads
  the files; and a migrated package is no longer required to match 31 (`migration-round.md`,
  A7).
- **Text pasted into a `transcript` input is accepted** and read line by line: each line is a
  turn, a `Name:` prefix becomes the speaker by today's rule, and the times are `null`. Its
  origin is `typed`, with no extraction row.
- **A transcript file has an extraction row,** `extracted` and `reproducible: true`
  ([`producers.md`](producers.md)).
- **The existing switch-gated speech-to-text path is kept as it is** (`AzureSpeechToText.cs` on
  `m39-build`).

### Reading the files: two libraries measured (2026-12-01)

The owner prefers a library to the engine's own readers, and accepts that the flattened text may
then differ from 31's. Both were run, as a throwaway script outside the repository, on the
engine's transcript fixtures (the inputs of `tests/DocumentExtractionTests.cs` and
`scripts/fixtures/meeting.vtt` on `m39-build`) and three more written for the purpose.

| | SubtitlesParser 1.5.1 | libse 5.4.0 (Subtitle Edit) |
|---|---|---|
| Licence | MIT (repository) | MIT (the package's `LICENSE.txt`) |
| Upkeep | last pushed 2025-09; targets .NET Standard 2.1 | current; targets .NET 10 |
| Valid VTT and SRT: cues and times | right on every fixture, in whole milliseconds | the same |
| Header, `NOTE`, `STYLE`, `REGION`, cue ids, BOM, CRLF, short timestamps | handled | handled |
| Speaker | none: the voice tag or `Name:` prefix is left in the text | the same; its `Actor` is empty |
| Entities (`&lt;`) | left as written | **decoded early:** `&lt;b&gt;` becomes `<b>`, which the tag stripping then removes as a tag |
| Cue settings (`align:start`) | dropped | **rewritten into the text** as `{\an1}` |
| A block that is not a cue, between two cues | **dropped silently:** the speech is lost | **joined to the cue before it** |
| An SRT cue with a bad timing line | kept, with end time `-1` | joined to the cue before it, with its number and timing line as text |
| A file with no cues | 0 cues | 0 cues |

- **Either library replaces only the reading of the container:** the two extractors (37 and 46
  lines) and the block reading inside `TranscriptTurns.cs`. Finding the speaker, cleaning the
  text and merging cues into turns stay the engine's rule.
- **Neither refuses a malformed file.** The engine refuses one as corrupt today, so that speech is
  never dropped silently. With a library that check has to be added beside it.

**Decided (the owner, 2026-12-01): libse reads the container.**

- **libse gives the cues and their times;** the engine keeps its rule for the speaker, the
  cleaning and the turns, applied to those cues.
- **A check beside it refuses a file as corrupt,** so that speech is never dropped or mislabelled
  silently. It refuses when the library returns fewer cues than the file has timing lines, when a
  cue has a negative time, or when a cue's text holds a blank line. The last is what libse's
  joining looks like: in both malformed fixtures the stray block arrived inside the cue before
  it, after a blank line, which a real cue cannot hold.
- **Two known differences from 31,** accepted with the choice:
  - libse decodes entities before the engine strips tags, so a spoken `&lt;b&gt;` reaches the
    engine as `<b>` and is removed as a tag. 31 keeps it as the characters `<b>`.
  - libse writes cue settings into the text as `{\an1}`. The engine's cleaning already removes
    that form, so nothing shows.
- **The flattened text is pinned by new goldens,** which may differ from 31's.

## The spreadsheet door

A CSV or XLSX file fills an array-of-objects input (#1434).

- **It is opened by the same `extract` member,** so it is explicit too.
- **Header cells match the properties' `title`s exactly,** after trimming.
- **An unknown column refuses the file,** and so does a missing column whose property is not
  nullable.
- **An empty cell is `null`.**
- **XLSX with more than one sheet is refused.** A formula gives its stored value and is never
  evaluated.
- **CSV is UTF-8 only,** RFC 4180.

## Arrays and limits

- **An input may be an array of `document` or `image`,** and every element is a file.
  **Amended:** a format is always named at 32, so such a list is a format file
  (`formats.md`, #1426).
- **A text-format array with `extract`** still takes typed text, documents and earlier runs'
  deliverables, in the order sent.
- **No array mixes file values with typed rows.**
- **File limits are engine limits** (size, count, pages, image dimensions): configured per
  deployment, recorded in the job header beside Milestone 39's ten, each with a refusal sentence.
  A package cannot raise them. The numbers are set when the slice is planned, from what uploads
  look like today.

## Text formats

- **Markdown stays the only rich-text type.** No HTML text format is added; HTML exists only as a
  rendered stage at delivery (#1429, closed).
- **One Markdown: the thirteen extensions Milestone 39 built as `ConsultMarkdown.Pipeline31`,**
  which is `UseAdvancedExtensions` less six. No flavour member and no flavour checks (#1451,
  closed). This corrects session 2's "all nineteen" (the owner, 2026-11-30).
  - **In:** alerts, abbreviations, auto identifiers, citations, definition lists, superscript and
    inserted text, figures, footers, footnotes, pipe tables, list extras, task lists, auto links.
  - **Out, as an injection path:** generic attributes (`{onclick=x}` writes an event handler even
    with raw HTML disabled), custom containers (a `class` from the text) and media links (an
    embed).
  - **Out, as not drawn:** mathematics, diagrams, grid tables, and strikethrough, subscript and
    marked text. Grid tables come back at the next spec version (§ The converter); the others wait
    for #1540.
  - **Links** are written only for `http`, `https` and `mailto`.
- **One `markdown` format, narrowed where it is used** (the owner, 2026-12-01; #1545, #1426). At
  the next spec version a `format` may be a reference to a named format with extra keywords beside
  it, which is standard JSON Schema and can only add or narrow:
  `{ "$ref": "markdown", "x-layout": "block" }`.
  - **`x-layout` is required on every reference to `markdown`,** `block` or `inline`, with no
    default; a bare `markdown` is refused. Nodes, macros, renderers, snippets, deliverables,
    inputs and fields write it the same way, and no declaration gains a member.
  - **`markdown_block` and `markdown_inline` are retired** with no aliases; the migration rewrites
    them, and `x-layout` replaces `x-markdown`. 31 packages keep running at 31.
  - **The agent binding stays keyed by the base name and the producer;** the layout does not
    choose the agent. An agent node may use a narrowed named format.
    **Amended:** `bindings.json` is removed at 32 and a node names its agent with `using`
    (`producers.md`, round 10). Read this as "the layout does not choose the agent".
  - **Identity is the base name plus the added keywords,** hashed with them applied. Block and
    inline stay different types, so both of 31's layout checks hold.
  - **What may sit beside a `$ref` is a closed list, checked at publish.** It has two entries:
    `x-layout` on `markdown`, and a shorter list of media types on `document` and `image` (§ The
    file model). Others are added one at a time, each with a check that it only narrows.
    **Added since:** `x-evidence` (`producers.md`, round 2) and `"x-patientData": false`
    (`patient-data.md`, ruling 9; `package-questions.md`, P44).
  - **The model learns the layout from the registry's text.** `x-` keywords are stripped from the
    format sent, so the registry holds, for each `x-layout` value, the whole description of the
    narrowed format, and the engine sends that as the format's `description`. It is not a sentence
    joined onto a base one: there is no bare `markdown` whose own description could be sent. The
    two texts are 31's descriptions of `markdown_block` and `markdown_inline`, unchanged, so a
    migrated package sends the model the same words as before. **Amended:** the inline
    layout's description is replaced (`formats.md`, #1522). Improving the inline wording is a
    separate change, measured on real replies with #1522. Standard keywords that strict mode
    accepts go in the schema as they are. Anything stripped is recorded as not sent, and the reply
    is validated either way.
  - **One registry file holds the closed list.** Each entry names its base format, its keyword,
    its kind and its allowed values, and for a keyword of ours, the text for each value. A
    standard keyword, such as the `mediaType` list, has no text. The file is versioned with the
    spec, pinned in `lock.json` and covered by the format's hash.
  - **Shown with braces,** as 31 shows a list of values: `markdown {block}`,
    `list<markdown {inline}>`, `document {application/pdf}`.
  - **The Editor's picker chooses the format, then its narrowing.** "Markdown" shows a required
    layout control that starts unset, and the package cannot be saved until it is chosen;
    "Document" shows the media types as checkboxes. The controls come from the closed list. This
    is Editor work for Milestone 41, with #1558; Milestone 40 fixes the rule.
  - **Each entry on the closed list is one of two kinds.** A *distinguishing* keyword makes
    different types, so the values must match exactly: `x-layout` is this kind, and
    `markdown {block}` never fits where `markdown {inline}` is expected. A *restricting* keyword
    makes a narrower type, which fits wherever the wider one is expected and not the reverse: the
    `mediaType` list is this kind, so `document {application/pdf}` fits where `document` is
    expected.
  - **The record's row stores the format as written,** in a member named `format`, on every row
    that has a format, so History shows it without the package. Its value is what the source
    wrote: a name such as `"plaintext"`, the reference with its keywords
    (`{ "$ref": "markdown", "x-layout": "block" }`), or an inline schema in full. **Amended:**
    an inline schema is refused at 32 (`formats.md`, #1426), so the value is a name or a
    reference with its keywords. It is `null`
    where 31 writes `null` for the hashes (the flow kinds). At 31 a node row holds only the
    format's hashes, an agent row also the name its binding used, and a deliverable row a `format`
    name (part 08 §§ 4 and 4.1, on `m39-build`); the deliverable row keeps its member, widened,
    and the agent row's `binding.format` stays the base name. **Amended:** what the row's
    `binding` object holds after `bindings.json` was removed is not ruled; it is slice 5's, with
    the record (`package-questions.md`, P37). This takes a new record storage
    version.
- **The same pipeline everywhere:** escaping, `plain()`, previews and every rendering at delivery.
- **Raw HTML is disabled in it** (`DisableHtml`): a tag typed into Markdown is shown as the
  characters typed, wherever Markdown is parsed or rendered.
- **Line endings are standard Markdown's:** a single line ending is not a break. Keeping
  line-per-line sources looking the same is Milestone 39's to decide.

## The locale

- **An account locale is added, as the run fact `run.locale`** (#1452). It covers formatting only:
  month and day names, and date and number formats. Comparisons, `matches` and hashing stay
  invariant.
- **No silent default:** a package that uses locale-dependent formatting on an account with no
  locale set is refused at the start, as for the time zone.
- **A package may fix its own locale** in the manifest, and that wins over the account's.
- **The supported locales are a closed list,** `en-CA` and `fr-CA` at first, with pinned ICU data
  in `lock.json` and golden outputs for each locale.

## The input declaration

Decided here, so that the declaration changes once.

- **`channel` keeps its name** (#1427, closed). It gains no values for files: a file's kind is said
  by its format.
- **A `default` member is added** (#1456), in the same spec version as the file model, as a
  prefill only:
  - Create shows the default already filled in, and the clinician can change or clear it.
  - What is submitted is what is recorded. A cleared field is blank and reads `null`.
  - The engine never applies it: a caller that omits the input gets `null`. The default is served
    on `WorkflowPackages/Current`, so a satellite can prefill too.
    **Amended:** one exception, at the email door, which cannot ask: a required input left out
    takes its default, and the record says the door applied it (`package-questions.md`, P10). A
    file input is refused a default (P19).
  - Publish checks that the default fits the input's format.
- **The record says when a value is the default.** The input's header entry gains a flag saying the
  submitted value equals the package's default. The engine computes it; Create does not report
  whether a field was touched.
- **Macro choices become required booleans with a default.** The migration to the next spec
  version rewrites the optional booleans Milestone 39 wrote for per-run macro choices, and their
  conditions become plain reads.
  **Added:** the default is `false` where the macro's `if` was `=== true` and `true` where it
  was `!== false` (`migration-round.md`, A11).
- **#1533** (the size of an absent optional list) ~~waits on Milestone 39's end-of-build review~~
  is decided: an absent list stays distinct from an empty one (`quick-rulings.md`, batch 2).

## Standard components

- **#1458 and #1459 joined Milestone 40** as a measuring spike under #1477. When building starts,
  the spike runs first: the 31 conformance vectors and the golden corpus go through json-everything
  behind the engine's interface, and the adopt-or-stay decision is made on the differences counted.
  **Amended:** #1477, #1458 and #1459 moved to Milestone 42 in the quick rulings of
  2026-12-17, so no spike runs first.
- **`format` is asserted with either library.**

## Open

- **Left for when the slices are planned:** the Create page's widgets for files, how an agent
  declares the media types it accepts, and the limits' numbers. They depend on #1538 or on
  Milestone 39's areas 12 and 13.

## Milestone 39 facts relied on

| Fact | Source |
|---|---|
| Any text-format input takes typed text or a document; a data-format input is typed only, except an object filled from a `form`. | v31 design, part 02 § 8.2, as on `m39-build` at `94b66aec` |
| The converter is Milestone 40's; `effectiveInputHash` definition 7 is "extracted text, as at 30", so the converter is a new definition. | part 02 § 8.2; PR #1531 decision 12; PR #1535 |
| The record's header holds each document input's extraction steps, with `converter` always `null`. | PR #1531 decision 12 |
| At 31 Markdown is Markdig 0.41.3 with thirteen extensions, raw HTML disabled and standard line handling, one pipeline for the PDF, the Web and `plain()`. 5 to 30 keep the older pipeline. | `ConsultMarkdown.cs` on `m39-build` at `9a237739`; PR #1541 (area 13, the third fix-first group) |
| A `markdown_block` read stands alone on its line. | PR #1548 (area 14, ruling 2); S05-066, S05-067 |
| Create draws a 31 input from its format; a boolean is a three-state select that starts unset; a blank optional input is sent as `null` and hashed as absent. | PR #1539 D2, D3; part 09 § 9 |
| A form-filled input is recorded with origin `typed` (#1542 revisits it). | PR #1539, *Where the spec was silent* |
| An input has the members `label`, `description`, `format`, `required` and `channel`, every one present, and no `default`. | part 02 § 8 |
| An input's origin in the record is one of `typed`, `document`, `previous-run`, `transcript`. | part 08 |
| A per-run macro choice is an optional boolean input, read as `=== true` or `!== false`. | part 02 § 10; #1456 |
| Every render and operation runs in the invariant culture. | part 03 § 9; part 08 (`versionsRan.culture`) |

These were checked against `main` on 2026-12-08 and hold; three rows were corrected
(`reconciliation.md`).
