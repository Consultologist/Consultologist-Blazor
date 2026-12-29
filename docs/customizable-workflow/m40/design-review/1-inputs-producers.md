# Review 1: inputs, files, the converter, producers and the catalogues

Seat: the engineer who must build inputs, files, the document converter, producers and the
catalogues.

## What was read

- **Read in full, top to bottom:** `design-32/index.md`, `CONVENTIONS.md`,
  `02-formats-and-inputs.md`, `04-nodes-and-producers.md`.
- **Read in full, by section, in `01-files-and-members.md`:** §§ 1 to 7 (layout, case rule, `title`,
  manifest, input, shared node members, the six leaf kinds), § 10 (a check), § 12.1 (a macro and its
  `classifier`), §§ 14 to 20 (format file, renderer, test, profile, index, catalogue entries, read
  paths, changes, not ruled).
- **Searched only:** parts 03, 05, 06, 07, 08, 09, 10 of the design; `design-rulings.md` (R3 to R9,
  R31, R38, R50, R54 to R57, R62, R71 to R76, R88, R89, R96 read; the rest only as an outline);
  `package-questions.md` (round C, P10 to P21, P31 to P36); `input-kinds.md` (§ Extraction, § The
  spreadsheet door); `patient-data.md` (rulings 3 and 9); `producers.md` (round 8 and round 10, by
  search); 31 part 02 (§§ 1, 1.3, 2.3) and 31 part 09 § 3.4; the code files
  `src/Consultologist.Api/Email/EmailAttachmentInputs.cs`,
  `src/Consultologist.Api/Agents/AgentAttestationService.cs` and
  `src/Consultologist.PackageFormat/V31/SourceParser.Nodes.cs`.
- **Not opened:** `01-files-and-members.md` §§ 8, 9, 11, 12.2 and 13; `names.md`, `formats.md`,
  `gates.md`, `macros-round.md`, `migration-round.md`, `layout-model.md` (search hits only),
  `triage.md`, `audit.md`, `reconciliation.md`, `open-decisions-proposals.md` (search hits only);
  the fixture packages; the 31 schemas.

## Counts

| Class | High | Medium | Low | Total |
|---|---|---|---|---|
| contradiction | 1 | 1 | 1 | 3 |
| wrong against its source | 0 | 0 | 2 | 2 |
| gap | 0 | 6 | 1 | 7 |
| cannot work | 0 | 2 | 0 | 2 |
| example breaks rules | 0 | 0 | 0 | 0 |
| stale | 0 | 1 | 2 | 3 |
| **Total** | **1** | **10** | **6** | **17** |

F1 is both a contradiction and an example that breaks its own rule; it is counted once, as a
contradiction.

---

### F1. The email example tells the sender the file's name, which R96 forbids

- **Class:** contradiction (also an example that breaks its own rule)
- **Severity:** high (a file name can hold a patient's name, and it would go into a reply)
- **Where:** `02-formats-and-inputs.md` § 6.3: the bullet "The answer never writes a file's name"
  (lines 1221 to 1225) and the worked example (lines 1247 to 1250).
- **Quotes:**
  - The rule: "**The answer never writes a file's name,** in the reply or in the record: the name
    is the sender's text and can hold a patient's name."
  - The example, forty lines later: "`scan0001` equals no input's id, so the whole message is
    refused and no job starts. The sender is told that `scan0001.pdf` matched no input
    (`design-rulings.md`, R54)."
  - `design-rulings.md`, R96: "The answer to an email with an attachment that matches no input
    never writes the file's name ... This narrows R54's 'is told which file'."
  - The code already agrees with R96 (`EmailAttachmentInputs.cs`, class comment): "replies carry
    no PHI, and a filename can itself be PHI".
- **Why it is a fault:** The example cites R54, which R96 narrowed. A builder who writes the
  refusal from the example puts the sender's file name in the reply. That is the exact leak R96
  was ruled to stop.
- **What would settle it:** a correction. The sources support the rule: the example should say
  the sender is told that one attachment, a PDF, matched no input, with the input names.
- **Confidence:** sure.

### F2. The email door does not say how a list input is filled, or what happens when the body and a file name the same input; the code has rules for both

- **Class:** gap (and the account of 31 is wrong against the code)
- **Severity:** medium
- **Where:** `02-formats-and-inputs.md` § 6.3 (lines 1205 to 1228);
  `src/Consultologist.Api/Email/EmailAttachmentInputs.cs` lines 28 to 35, 59, 104 to 160.
- **Quotes:**
  - Design: "At 31 email fills inputs by name, then by position".
  - Design: "**A file fills the input whose id equals the file's name before its extension.** Case
    is ignored, and nothing else is changed".
  - Design: "**Every input kind is matched the same way:** a text, `document`, `image`,
    `transcript` or rows input".
  - Code: "v9 (#428): an input declared an array of text takes several documents, and the sender
    names their order — `prior_notes-1.pdf`, `prior_notes-2.docx`", with
    `NumberedStem = new(@"^(?<input>.+)-(?<n>[1-9][0-9]*)$")`.
  - Code: "A named attachment therefore outranks the body for the input it names", and
    "More than one input was supplied for '{plain.Id}'." for two files with one stem.
- **Why it is a fault:** Read literally, `earlier_notes-2.pdf` equals no input's id, so the whole
  message is refused. A list of text, of `document` or of `image` can then get at most one element
  by email, and today's senders who number their files are refused. The design also does not say
  what happens when the body fills the `email_body` input and an attachment is named after the
  same input, or when two attachments have the same stem. Part 10 lists E17 as ruled and has no
  entry for either case.
- **What would settle it:** a ruling by the owner: whether the numbered stems of #428 are kept at
  32, and which wins when the body and a file name one input.
- **Confidence:** sure that the design is silent and that the code has the rules. Not checked:
  whether `package-format-v31/` describes the numbered stems.

### F3. `extract.format` on a list of rows or a list of text: the input's own format, or the element's

- **Class:** contradiction
- **Severity:** medium
- **Where:** `01-files-and-members.md` § 5.3 (lines 311 to 318); `02-formats-and-inputs.md` § 2.6
  (lines 684 to 686, table row line 708) and § 5 (lines 1097, 1152 to 1154);
  `package-questions.md` P15 and P16; `design-rulings.md` R3.
- **Quotes:**
  - Part 01: "**Where the input's value is the extracted thing, `format` names the input's own
    format:** text, a list of text, a transcript, rows."
  - Part 01, four lines later: "**For a list input, `format` names the element's format**".
  - Part 02 § 2.6 drops "a list of text" from the first sentence: "text, a transcript, rows", and
    its table says "a list of rows | the rows' format".
  - Part 02 § 5 example: `"format": "lab_rows"` on the input and
    `"extract": { "format": "lab_row", "ocr": false }`, so the element's format, not the input's own.
  - P15: "always names the input's own format, whatever it is, as in ... the rows' format on a
    list of rows". P16: "For a list input, `extract.format` names the element's format."
  - `input-kinds.md` § Extraction: "publish still refuses an `extract` that differs from the
    input's own format."
- **Why it is a fault:** A rows input is a list input. One sentence says its `extract.format` is
  the input's own format (`lab_rows`), the next says the element's (`lab_row`), and the only
  example takes the second. A `transcript` is also a list (of turns) and names its own format. A
  builder of the publish check cannot tell which value to refuse.
- **What would settle it:** a ruling by the owner, or a correction that states one rule: "own
  format, except that a list names its element's format, and a `transcript` counts as not a
  list". Part 02's example and part 09 step 33a support the element reading.
- **Confidence:** sure about the two sentences. Fairly sure the element reading is the intended one.

### F4. The spreadsheet door does not say how a cell becomes a typed value

- **Class:** gap
- **Severity:** medium
- **Where:** `02-formats-and-inputs.md` § 5 (lines 1095 to 1177); `input-kinds.md` § The
  spreadsheet door.
- **Quotes:**
  - "**An empty cell is `null`.**" and "A formula gives its stored value and is never evaluated."
  - The example: the CSV line `Sodium,140,` "gives the value" `{ "test": "Sodium", "result": 140,
    "comment": null }`.
- **Why it is a fault:** CSV cells are text. The example turns `140` into a number with no rule
  stated. Nothing says how a cell is read for a `number` (is `4,1` refused, is `1e3` taken), a
  `boolean`, a `date` (an XLSX date is a serial number), an integer, or an enum. For a labelled
  enum it is not said whether the cell holds the stored value (`follow_up`) or the `title`
  ("Follow-up"), though headers match by `title`. It is not said whether a cell that does not fit
  refuses the file or the row. Part 10 has no entry for it (only E15, on headers).
- **What would settle it:** a ruling by the owner on enum cells and on a cell that does not fit;
  the rest could be left to slice 1's plan, if part 10 lists it.
- **Confidence:** sure it is not stated in part 02, `input-kinds.md` or part 10. Not checked:
  `open-decisions-proposals.md` in full.

### F5. A service argument that is a concept id cannot be sent in the address, though the design says it may

- **Class:** cannot work
- **Severity:** medium
- **Where:** `04-nodes-and-producers.md` § 5.3 (lines 786 to 796) and § 5.5 (lines 831 to 839);
  `01-files-and-members.md` § 17 (lines 1804 to 1806).
- **Quotes:**
  - "The catalogue's own check refuses `address` for a text argument: one whose format is
    `string` or a text format".
  - "A search by term is such a case; a lookup by concept id is not".
  - § 5.5: "one argument in `inputs`, `concept_id`, with `"sentIn": "address"` ... The argument's
    format is not text, or the catalogue's check would refuse `address` for it".
  - § 4.3: "a finding's `codes` | every code the service returns, as a list of
    `{ system, code }`, both plain strings".
- **Why it is a fault:** A SNOMED concept id is stored as a string (`"id": "73211009"` in
  `concept_list`; `code` is "a plain string"). The check refuses `address` for any `string`. So
  the `drug_lookup` example cannot be declared, and § 6's "a `retrieve` for each code to confirm
  it on the server" must send the code in a body. The design names no format that is "not text"
  and can hold an id; a number cannot hold an 18-digit id exactly.
- **What would settle it:** a ruling by the owner: either an id format that the check lets into
  an address (a new catalogue format with a pattern is outside the dialect today), or the
  statement that every string argument goes in the body and the example is changed.
- **Confidence:** fairly sure. Not checked: the full `concept_list` schema; only a golden value was
  read.

### F6. The check that extraction's `reproducible: true` rests on does not call the service the Markdown route uses

- **Class:** gap
- **Severity:** medium
- **Where:** `02-formats-and-inputs.md` § 3.1 (lines 898 to 902), § 3.4 (lines 995 to 998) and
  § 8.3 (lines 1359 to 1367); `04-nodes-and-producers.md` § 13.3 (lines 1725 to 1733);
  `design-rulings.md`, "R89, day one".
- **Quotes:**
  - § 3.1: "**The service is Content Understanding in Canada Central.** The engine builds the
    Markdown from its structured result; the service's own Markdown is not used."
  - § 8.3: "Day one: two fictional files ... each with `prebuilt-read` and with `prebuilt-layout`
    and Markdown output, at api-version `2024-11-30`."
  - `layout-model.md` line 223: "Layout model, API 2024-11-30, Markdown output | Content
    Understanding, API 2025-11-01".
  - § 8.3's own list of what is not checked: "that the Document Intelligence resource used ... is
    the one the engine uses; a scanned page from a real scanner; a DOCX".
- **Why it is a fault:** The check runs the layout model's Markdown at API 2024-11-30. The
  converter's Markdown route uses another service (Content Understanding, API 2025-11-01) and its
  structured result. So the route that P27's `reproducible: true` most depends on is not in the
  check, and the "not checked" list does not say so. Only the `prebuilt-read` half matches a route
  of § 3.1.
- **What would settle it:** a check: add Content Understanding's structured result to the script,
  or state beside P27 that the Markdown route is not covered.
- **Confidence:** fairly sure. Not checked: the scripts in `scratch-extract/`, which are outside
  the repository.

### F7. A Markdown input with `"ocr": false` is "not model-derived", yet a service gives its structure

- **Class:** cannot work (the rule gives a result the surrounding text does not intend)
- **Severity:** medium
- **Where:** `02-formats-and-inputs.md` § 2.6 (lines 745 to 747, 806 to 810) and § 3.1 (lines 892
  to 902); `04-nodes-and-producers.md` § 8.2 (lines 1306 to 1307) and § 9; R50.
- **Quotes:**
  - "A text layer or a DOCX is copied, not recognised, so an input with `"ocr": false` that is not
    a transcript is not model-derived".
  - Example: "A clinician may type into `consult_draft` or give it a DOCX or a PDF with a text
    layer ... `consult_draft` is not model-derived".
  - § 3.1: "PDF with a text layer, to Markdown | the service gives the structure; the characters
    come from the PDF's own text layer", and the result is "marked best effort".
- **Why it is a fault:** On a block Markdown input with `"ocr": false`, a PDF's headings, tables
  and paragraph order come from a document model, matched to the text "by position", by a step
  the design says is not measured. An author's `expect.reads: { "model": false }` passes for that
  input, and a `computed` node that reads it is recorded `dependsOn.model: false`. R50's reason
  ("copied, not recognised") holds for the `plaintext` route and for DOCX, not for this route.
- **What would settle it:** a ruling by the owner: whether a Markdown extraction of a PDF counts as
  model-derived, or the design states that structure from the service is knowingly left out of
  the flag.
- **Confidence:** fairly sure. R50 is followed as written; the fault is in what it gives for the
  Markdown route.

### F8. All five agents are renamed to snake_case, but the check on deployed names is made for one

- **Class:** gap
- **Severity:** medium
- **Where:** `04-nodes-and-producers.md` § 3.3 (lines 380 to 391) and § 12 (line 1625);
  `01-files-and-members.md` § 17.1; `09-migration-and-switch.md` step 39;
  `src/Consultologist.Api/Agents/AgentAttestationService.cs` lines 140 and 160.
- **Quotes:**
  - "**`agents/v32/` starts with 31's five agents under snake_case names:** `test_json`,
    `judgement`, `classification`, `concept_extraction` and `custom_json`".
  - "**The agent `test_json` is renamed `text_writer`, in the renames plan,** after one check:
    whether the catalogue name must equal the name the agent is published under in the model
    service. If it must, the rename reaches a deployed name and waits for the owner ... **Not
    checked:** whether the two names must be equal."
  - Code: `FetchDeployedDefinitionAsync(endpoint, entry.AgentName, entry.AgentVersion, ...)` and
    `Path.Combine(..., $"{entry.AgentName}.yaml")`.
- **Why it is a fault:** Today's code asks the model service for the deployed agent by the
  catalogue's name, and finds the definition file by it. If the names must be equal, then
  `test-json` to `test_json`, `concept-extraction` to `concept_extraction` and `custom-json` to
  `custom_json` reach deployed names too. The design gates only the rename to `text_writer` on
  the check and treats the other renames as done (P33, R56).
- **What would settle it:** a check (one read of how the 31 reader maps a catalogue name to the
  deployed name), then a correction: the same condition on all the renames, or a stated mapping.
- **Confidence:** fairly sure. Not checked: whether the engine has a mapping layer between the two
  names, and what characters the model service allows in a name.

### F9. The `health_findings` format is not written anywhere; part 04 says its file is part 02's

- **Class:** gap (with a wrong cross reference)
- **Severity:** medium
- **Where:** `04-nodes-and-producers.md` § 4.3 (lines 599 to 633); `02-formats-and-inputs.md`
  § 1.2 (lines 50 to 51, 75 to 76); `01-files-and-members.md` § 7.6 (lines 816 to 820).
- **Quotes:**
  - Part 04: "The findings format is a catalogue format, `health_findings` ... its file is part
    02's."
  - Part 02 only names it: "`health_findings`, the format the `health_text` detector returns".
    `span` is named as a new registry format and never described in part 02.
  - Part 04: "`relations` | a list beside `findings`; relations tie, for example, a dosage to its
    medication", and "Not checked: ... Whether relations carry the same members".
  - Part 04: "A finding's `text` is a text format", while the example finding has no `text`
    member, only `span.text`.
- **Why it is a fault:** A rule reads `item.value.span.text` and compares `category`, so the
  schema is a contract. No part gives the file: the members of a relation, which members are
  nullable, the type of `span.text` (`plaintext` or `string`), the `title` of each field (P34
  says never `""`), or the enum value lists. Part 10's E31 is marked answered and covers three
  names only. The builder of the detector and the author of a `computed` node over `relations`
  must both guess.
- **What would settle it:** a correction to the cross reference, and the format file written out
  in part 02 or part 04, with the relation's members ruled or listed in part 10.
- **Confidence:** sure that neither part 02, part 01 nor part 04 holds the file. Not checked:
  `producers.md` round 3, "The findings format", in full.

### F10. Part 08 still lists as not ruled what part 04 states as ruled by R52

- **Class:** stale
- **Severity:** medium
- **Where:** `08-record-and-patient-data.md` § 5.3 (lines 299 to 301) and § 15.1 item 10 (lines
  1060 to 1063); `04-nodes-and-producers.md` § 11.4 (lines 1578 to 1580);
  `10-open-and-unmeasured.md` E36.
- **Quotes:**
  - Part 08: "**Not ruled:** ... whether a `detect` or `retrieve` call counts against
    `jobAgentCalls` (`reconciliation.md`, point 19)."
  - Part 04: "**`detect` and `retrieve` calls count against the job's one limit of 500 calls,**
    with every agent call. There is no second limit ... (`design-rulings.md`, R52)."
  - Part 10, E36: "Ruled 2026-12-22 (`design-rulings.md`, R52)."
- **Why it is a fault:** The record's builder reads part 08, which says the question is open. The
  producer's builder reads part 04, which says it is settled.
- **What would settle it:** a correction to part 08; R52 supports part 04.
- **Confidence:** sure.

### F11. A `null` argument on a `detect` or `retrieve` node has no stated behaviour

- **Class:** gap
- **Severity:** medium
- **Where:** `04-nodes-and-producers.md` § 4.2 (lines 576 to 580) and § 5.1 (lines 718 to 720);
  `01-files-and-members.md` §§ 7.6 and 7.7.
- **Quotes:**
  - "Each value in `with` is a reference string or the literal `null`, as on a `call`".
  - Compare the classifier: "**A value that can be `null` needs a guard in the node's own `if`.**
    Publish refuses the question otherwise".
- **Why it is a fault:** The detector's one argument is its text. `"text": null`, or a reference
  to an optional input left blank, gives the engine nothing to send. The design does not say
  whether publish refuses a nullable argument, whether the node is skipped, whether its value is
  `null` (then `onEmpty` acts), or whether the call is made with an empty text and counted. The
  same holds for a `retrieve` node's `term`. No entry in part 10 was found.
- **What would settle it:** a ruling by the owner; the classifier's guard rule is the nearest
  precedent.
- **Confidence:** fairly sure. Not checked: part 05's section on functions, where a `call`'s
  `null` argument is described.

### F12. The file kinds "accepted wherever `extract` is set" do not fit a `document` input, and a list of files with `extract` has no row

- **Class:** gap
- **Severity:** low
- **Where:** `02-formats-and-inputs.md` § 2.3 (lines 528 to 535), § 2.6 table (lines 702 to 710),
  § 2.7 (lines 818 to 830), § 2.8.
- **Quotes:**
  - "| a plain-text file | wherever `extract` is set |" and "| HTML | for a plain-text extraction;
    refused for Markdown |".
  - "the accepted media types as an `enum` on `media_type`", with only PDF and DOCX for
    `document`.
  - "**An input may be a list of `document` or of `image`,** and every element is a file."
- **Why it is a fault:** A `document` input with `extract` set is a place where "`extract` is
  set", yet a plain-text or HTML file has no allowed `media_type`. TIFF is ruled for this case
  ("only as a scan on a text input"); the other two are not. The table of § 2.6 also has no row
  for a list of `document` or `image` with `extract`: P16 says the format is "the element's", R3
  says it is the text format of `.content`, and no read path for one element's `.content` is
  given.
- **What would settle it:** a correction that limits P18's two rows to text inputs, and one row
  in the table for a list of files.
- **Confidence:** fairly sure.

### F13. Part 04 § 3.5 says the milestone that owns the choice of model is not decided; R88 decided it

- **Class:** stale
- **Severity:** low
- **Where:** `04-nodes-and-producers.md` § 3.5 (line 528); `09-migration-and-switch.md` lines 1067
  and 1400; `design-rulings.md`, R88.
- **Quotes:**
  - Part 04: "**Not decided:** which milestone owns the choice of model
    (`package-questions.md`, P29)."
  - R88: "Milestone 43 owns the choice of the open-weight models."
  - Part 09: "Milestone 43 owns the choice."
- **Why it is a fault:** Part 04 reports as open what part 09 and R88 settle.
- **What would settle it:** a correction to part 04.
- **Confidence:** sure.

### F14. "31 has the first four" leaf kinds: the table's first four are not 31's

- **Class:** wrong against its source
- **Severity:** low
- **Where:** `04-nodes-and-producers.md` § 1 (lines 13 to 23); 31 part 02 § 1.
- **Quotes:**
  - "32 has six leaf kinds. 31 has the first four (31 part 02 § 1); `detect` and `retrieve` are
    new". The table's rows are, in order: `agent`, `detect`, `retrieve`, `computed`, `rendered`,
    `call`.
  - 31: "Kinds are `agent`, `rendered`, `computed`, `for`, `while`, `if`, `case` and `call`".
- **Why it is a fault:** The first four rows include the two new kinds and leave out `rendered`
  and `call`. § 12 of the same part has it right.
- **What would settle it:** a correction.
- **Confidence:** sure.

### F15. A detector that ranks stored records is said to pin a data edition; a detector entry has no member for one

- **Class:** wrong against its source
- **Severity:** low
- **Where:** `04-nodes-and-producers.md` § 1 (lines 29 to 32) and § 3.3 (lines 336, 360 to 361);
  `design-rulings.md`, R73.
- **Quotes:**
  - § 1: "A search that uses a model to rank stored records is a `detect`, and its catalogue entry
    pins the data edition and names the model entry ... (`design-rulings.md`, R73)."
  - § 3.3: a detector's members are "`service`, `apiVersion`, `model`, `inputs`, `format`,
    `limits`, `timeoutSeconds`, `retry`", and "A detector's one argument is named `text`, on
    every detector".
- **Why it is a fault:** R73 lists no `edition` on a detector and does not speak of ranking; the
  sentence is round 10's, re-cited to R73. A detector entry as ruled cannot pin an edition. The
  design says no such service exists today, so nothing breaks yet.
- **What would settle it:** a correction: cite round 10, and say the entry's shape for such a
  detector is not ruled.
- **Confidence:** sure about the member list. Not checked: `open-decisions-proposals.md`, E29, in
  full.

### F16. "A package's format file is an object, an array or an enum" leaves out the union file the same parts require

- **Class:** contradiction
- **Severity:** low
- **Where:** `02-formats-and-inputs.md` § 1.1 (lines 34 to 41) and § 1.2 (lines 61 to 64);
  `01-files-and-members.md` § 1.1 (lines 49 to 51) and § 14.1 (lines 1528 to 1530, 1581 to 1594).
- **Quotes:**
  - "**A package defines no other scalar format.** A package's format file is an object, an array,
    or an enum (plain or labelled, nullable or not)."
  - "**The union format of an `if` or a `case` is a format file too.** The author writes
    `formats/<id>.json` with `anyOf` at its root".
  - The example `formats/note_or_class.json` has `anyOf` at its root and no `type`.
- **Why it is a fault:** A checker built from the first sentence refuses the file the second
  sentence requires. The intent is clear, but the closed list is stated twice without the fourth
  member.
- **What would settle it:** a correction: add "or a union with `anyOf` at its root" to the list,
  and say where such a format may be named (a flow node's `format` only).
- **Confidence:** sure.

### F17. `index.md` calls all 215 entries of part 10 open, and counts 95 decisions for the owner, when 76 of them are settled

- **Class:** stale
- **Severity:** low
- **Where:** `index.md` lines 103 to 116; `10-open-and-unmeasured.md` opening and § 1.
- **Quotes:**
  - `index.md`: "Of the other 56, the owner accepted 45 ... and ruled 11 ... Nineteen decisions
    are left, each to a slice's plan."
  - `index.md`, ten lines later: "**Part 10 now holds 215 open entries:** 95 decisions for the
    owner".
  - Part 10: "**Nothing here is resolved.** No entry proposes an answer.", then "Nineteen are a
    plan's matter, and they are all that is left of the 95".
- **Why it is a fault:** A reader of the index takes 95 decisions to be waiting on the owner.
  Nineteen are left, and none is the owner's.
- **What would settle it:** a correction to the index and to part 10's "How to read an entry".
- **Confidence:** sure about the two sentences. Not checked: the count of rows in part 10.

---

## The five that matter most

1. **F1.** The email example writes a file's name in the reply, against R96. Patient data.
2. **F2.** Email cannot fill a list input under the 32 rule as written; the code's numbered stems
   and its body-against-file rule are not carried over or removed by any ruling.
3. **F3.** `extract.format` on a list: two sentences in part 01 § 5.3 disagree, and the publish
   check depends on it.
4. **F5.** The `sentIn: address` check refuses every string, so a lookup by concept id cannot be
   declared as the design's own example declares it.
5. **F7 with F6.** The Markdown route is treated as copied and as reproducible, while its
   structure comes from a document model that the running check does not call.

## The design as a whole

- Parts 02 and 04 repeat part 01 nearly word for word in many places (the `x-evidence` rules, the
  `on…` structs, the catalogue members, `expect`). The repeats mostly agree, but every repeat is a
  place to go stale, as F3, F10 and F13 show.
- The "Not ruled" lists mix open items with items marked "Answered" or "Ruled". A builder cannot
  scan a list for what is still open. Part 10 has the same habit.
- Rules are stated by citing a ruling id. Where a later ruling narrows an earlier one (R54 by
  R96), the examples were not always revised with the rule.
- The catalogue formats that a rule or a template reads (`health_findings`, `span`, `transcript`,
  `document`, `evidence`) have no one place that gives each file in full. Part 01 § 14.1 gives
  package formats only.
- What the engine does at each door is spread over part 02 § 2.4, § 2.5, § 6 and part 01 § 5.1.
  One table per door, with every input kind as a row, would have shown F2 and F12.
- Statements about 31 are often taken from the notes, not from the code (F2, F8). Where the code
  was read, the design says so; where it was not, a 31 behaviour may be missing.
