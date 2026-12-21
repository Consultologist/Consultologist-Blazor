# Milestone 40 planning: the rounds on the package's open questions

The rounds that answer the questions `audit.md` lists about the package itself (its rounds B,
C and D and the quick rulings). The migration (round A) is set aside on the owner's word.
Nothing here is built.

**State: rounds B, C and D and the quick rulings are finished (2026-12-21), P1 to P45.**
Each ruling is posted on the issue it belongs to, on the owner's word: #1416, #1534, #1547, #1461, #1448, #1442, #1438, #1432, #1434, #1435, #1456, #1427, #1465, #1440, #1441, #1602, #1596, #1466, #1601, #1595, #1593, #1542, #1609, #1446, #1524, #1443, #1606, #1439, #1478, #1523 and #1598.

## Round B: classifiers, and the classifier a macro generates

### Read first (2026-12-21)

- **`judgement` at 32 is `{ answer, reason, evidence }`.** Used with `"x-evidence": "none"` the
  `evidence` member is always `null` and the node is `generated`; with `"quoted"` it is a list
  of quotes and the node is `quoted` (`producers.md`, rounds 2, 7 and 10).
- **Round 8 defines a classifier as a `generated` node with a flat object format,** and names
  `judgement` as one; since `evidence` was added the two no longer agree.
- **A hand-written classifier is a node with a body and a `question`;** the engine places the
  question after the body (round 8).
- **A macro with a question makes publish generate one `judgement` node in each node that
  places it** (`gates.md`, ruling 15). A macro file has no place for `using`, the `on…`
  structs or `expect.reproducible`, all required on an agent node.
- **#1547's body and comments say nothing of a `while`.** The fixtures hold 2 `while` loops;
  5 nodes place more than one macro.

### Ruled by the owner (2026-12-21)

- **P1. A `quoted` judgement is a classifier too, and carries a `question`.** A classifier is
  a node whose format has at least one closed leaf, any other leaf being text, and at most the
  one `evidence` member. The owner prefers the quoted one, since it can be reviewed later.
  This amends round 8's definition.
- **P2. A macro with a question writes its classifier's settings itself, in one struct,
  `classifier`,** which is `null` on a macro with no question. `question` moves inside it,
  beside `using`, `onInvalid`, `onFailure` and `expect`. Neither the placing node's `using`
  nor a package-wide default is used.
- **P3. The combining switch stays out of Milestone 40.** Each macro question makes its own
  call. The measurements that decide whether combining works are in Milestone 42 or 43
  (#1598 to #1600). Gates ruling 17 reads "once the switch exists".
- **P4. A macro placed inside another macro's instruction has its question asked only when
  the outer macro applies.** Its call waits for the outer answer.
- **P5. A node read only by a `while`, in its body or its condition, is needed whenever the
  `while` itself is needed.** No finer gate is derived.
- **P6. A "not judged" outcome for a check stays out of 32** (#1461's open clause).

- **P7. The author writes a generated classifier's body in the `classifier` struct,** as a
  node's body is written; the engine places the question after it. A generated classifier is
  then the same thing as a hand-written one, kept in the macro's file. Publish checks the
  body at each place the macro is placed, as it does a snippet's. This replaces the gates
  round's sentence that a generated classifier "reads what the placing node reads".
- **P8. The struct writes `producer` and `format` as a node does,** limited to `judgement`
  with `"x-evidence": "none"` or `"quoted"`, so a macro's classifier can be the quoted one.
  The owner marked as important: a quoted classifier's quotes are checked against what it
  read, a quote not found goes to `onInvalid`, and a "no" answer may have no quotes, since an
  absence cannot be quoted (round 2).
- **P9. A question may place a number or date leaf marked `"x-patientData": false`.** "Kept"
  keeps one meaning.

```json
"classifier": {
  "producer": "quoted",
  "format":   { "$ref": "judgement", "x-evidence": "quoted" },
  "using":    "judgement_strict",
  "body":     ["{{ input.consult_draft.content }}"],
  "question": ["Does the plan prescribe letrozole?"],
  "onInvalid": { "action": "retry", "sentence": true },
  "onFailure": { "action": "retry", "sentence": true },
  "expect":    { "reproducible": false }
}
```

**Following from these, not asked:** a generated classifier fails, retries and is recorded as
any agent node is; an answer of `null` leaves the macro unoffered (round 8).

**Round B's frontier is empty (2026-12-21).** Not tried on a model: any of it.

## Round C: inputs

**State: finished (2026-12-21).**

### Read first (2026-12-21)

In `input-kinds.md`, `layout-model.md`, `reconciliation.md` and, by a reader sent into the
code, `src/Consultologist.Api` as it runs a 31 package today.

- **`extract` has one shape, `{ format, ocr }`,** with `format` plain text or block Markdown;
  `null` means the input takes typed text only. Nothing says what it holds on a `transcript`
  input, a list of rows or a list of text.
- **`ocr` predates the converter ruling** that sends every PDF bound for Markdown to a service
  that reads by OCR.
- **The extractor picks a file's kind from its bytes** (`Documents/DocumentExtraction.cs`):
  PDF, DOCX, VTT, SRT, HTML, images (PNG, JPEG, TIFF), audio (WAV, MP3, OGG, FLAC, M4A, when
  speech-to-text is set up), and anything that looks like text.
- **Email fills inputs by name, then by position, never by channel or format**
  (`Email/EmailAttachmentInputs.cs`). The body fills only an input whose id is
  `consult_draft`. An attachment named after an input fills it; one unnamed attachment fills
  the first free input. It sends no macro choices.
- **A required input that is not supplied refuses the job at its start,** with A06-011
  ("Input 'x' is required; fill it in to run this workflow."), and an email sender is told.
- **A form response never starts a 31 job by itself.** It is held for the picker on Create,
  and fills only an input whose channel is `form`.
- **`ambient-note` is only a label.** It marks an uploaded file's origin as an ambient-scribe
  clinical note, on the submitter's word; the file is read like any document. No endpoint or
  routing depends on it.
- **Macro choices come only from the body of a job-start request** (Create or a direct
  caller). Email and forms send none.

### Ruled by the owner (2026-12-21)

- **P10. At the email door, a required input that is left out and has a `default` takes the
  default, and the record says the door applied it.** Email cannot ask. Create and direct
  callers must still send every required input, and a required input with no default still
  refuses the job. This narrows `input-kinds.md`'s "the engine never applies it".
- **P11. `ambient_note` stays a channel value on a text input,** meaning only that the file is
  labelled as an ambient scribe's note. Nothing changes at 32 but the spelling.
- **P12. The rule that an email's body fills the input named `consult_draft` is removed** (the
  owner: "It has outlived its usefulness"). What replaces it is asked; the owner raised a
  profile setting.

- **P13. The input that takes an email's body says so in the package, with the channel value
  `email_body`:** at most one in a package, only on a text input. A package with none takes no
  body, and the body is dropped. An account setting was considered and not chosen: it would
  hold an input id from a package that can change.
- **P14. An unnamed attachment is refused,** with a sentence telling the sender to name the
  file after the input. The rule that it fills the first free input goes, as position-based.
  An attachment named after an input still fills it. Not counted: how often unnamed
  attachments are sent.

- **P15. `extract.format` always names the input's own format, whatever it is,** as in
  `{ "format": "transcript", "ocr": false }` on a `transcript` input or the rows' format on a
  list of rows. `ocr` must be `false` where no page is read.
- **P16. For a list input, `extract.format` names the element's format.** An inline-Markdown
  input is refused an `extract`: a document cannot become one line of inline Markdown.
- **P17. `ocr` says what the input accepts:** `true` takes scans and images of text, `false`
  refuses a file that has no text layer. How the engine reads a page is its own choice,
  recorded on the row. The owner accepted this and asked how to fix what goes with it: a PDF
  with a text layer bound for Markdown is still read partly by OCR (asked below).
- **P18. The four file kinds the code accepts today and the kinds table does not name:** a
  plain-text file is accepted wherever `extract` is set; TIFF as a scan where `ocr` is `true`;
  HTML for a plain-text extraction and refused for Markdown; audio fills a `transcript` input
  when speech-to-text is set up. Not checked: whether anyone uses them, and whether the
  Markdown service takes TIFF.
- **P19. A `document` or `image` input is refused a `default`.**
- **P20. A detector is sent `\n` like a model, and the engine converts each offset back to the
  stored `\r\n` form,** so every offset a rule or History reads counts in the stored text.
- **P21. A package test gives the value an input ends up with, never a real file:** pinned
  text for an extraction, the rows, the turns, or a made-up description (media type, size,
  hash) for a file read as `.value`.

**Read for the owner's question on P17** (`layout-model.md`): the measurement of 2026-12-01
found that on a digital PDF "the square root sign came back as `V`". Content Understanding
gives each paragraph and cell its position on the page. **Not checked:** whether that PDF's own
text layer holds the right character; how often the service's text differs from a text layer.
The measured file and replies are not on this machine.

- **P22. When a PDF has a text layer, the engine compares the service's text with it and
  records on the extraction's row how many characters differ.**
- **P23. The converter takes its characters from the PDF's own text layer and its structure
  from the service,** subject to a measurement in the converter slice that the matching by
  position holds (tables, two columns, words split across lines) and of how often the texts
  differ on fictional documents. It is custom code, accepted against the owner's usual
  preference: the alternative is a correct document reaching a model with a wrong character.
  If the matching proves unreliable, P22 stays and a packaged converter (#1565, Milestone 42)
  becomes the fix.

**Round C's frontier is empty (2026-12-21).** The reviewer's worry about `ambient_note` was
unfounded (P11). The question on a locale for jobs from email was not taken up.

## Round D: models, editions and reruns

**State: finished (2026-12-21).**

### Read first (2026-12-21)

`producers.md` (rounds 1, 3, 4, 9 and 11) and #1596's body.

- A node names an agent by name; `lock.json` pins the agent's and the model entry's versions
  at publish; the engine's configuration declares which model entry a deployment serves.
- Round 4: a service's edition "is an argument the request pins", and the entry marks which
  argument it is. Nothing says who writes the value.
- Up to version 30 a rerun has a source job, and the two are compared; at 31 nothing is.
  #1596 restores the comparison and leaves "the door" to the plan.
- Round 11 changed who writes `reproducible` on `retrieve`, extraction and `detect` nodes
  without pointing at the earlier rulings.

### Ruled by the owner (2026-12-21)

- **P24. A service's edition is held by its catalogue entry and pinned through `lock.json` at
  publish.** A node never writes it. A new edition is a new version of one entry, no package
  is edited, and a published package keeps the edition it was published with. Two editions
  needed side by side are two entries. This settles round 4's "an argument the request pins".
- **P25. A job is refused at its start when the deployment serves another model version than
  the package pinned,** with a sentence saying the package must be published again. The cost
  is operational: at a model swap every package in use is republished before it runs. Whether
  32 has an operator's bulk publish door belongs to the migration round.
- **P26. A job is a rerun only when the clinician starts it as a rerun of one named earlier job
  of their own account.** The engine never searches for a match. When the earlier inputs are
  gone, the clinician gives them again and names the job; the engine checks the package
  version and the input hash, and reports `cannot_compare` if they differ. No job is compared
  across accounts. This settles #1596's "the door".

- **P27. Round 11 stands on who writes `reproducible`:** the author on `agent` and `detect`
  nodes; `true` by rule on a `retrieve` node and an extraction. One clause is kept from the
  earlier text: if the converter slice's check over days shows the document service varies
  under one version, the owner is asked again about extraction. Rounds 1, 3 and 4 are amended
  by this.
- **P28. A node whose agent has a tool is still refused `reproducible: true`,** until the
  catalogue refuses such agents altogether. Round 11's "publish requires nothing for it" is
  about the model's weights, open or closed.
- **P29. 32 goes to production on today's closed-weight stand-in,** without waiting for the
  open-weight models to be chosen. The measurements that used the stand-in are repeated when
  a model is chosen, and by P25 a swap means republishing every package in use. Not decided:
  which milestone owns the choice of model.
- **P30. The name `reproducible` stays.**

**Round D's frontier is empty (2026-12-21).**

## Quick rulings

Ruled by the owner on 2026-12-21, each as the agent recommended.

- **P31. `onInvalid` takes `retry` or `fail` only.** `accept` is for `onEmpty`. This narrows
  ruling 25 of `names.md`, which gave one action list for both structs.
- **P32. An object is empty when every member is `null`, blank text or an empty list.** A
  boolean, number or choice is never empty, so a judgement with an answer is never empty.
- **P33. The case rule covers catalogue entry names:** `judgement_strict`, `custom_json`.
  `agents/v32/` is a new folder, so the entries are written fresh.
- **P34. Catalogue and built-in formats carry `title` on the format and on each field, and
  never `""` there.**
- **P35. `expect.reads` may name `profile`,** as well as `model` and `run`: the same three keys
  as `dependsOn`. This amends round 11, which named two.
- **P36. The origin of a form-filled input is `form_response`,** holding the form's id and the
  response's id. The code already has this origin; #1542's `form` is the same thing.
- **P37. The 32 record has one storage version.** It changes in place while 32 is on dev only
  and is fixed at the production switch. Development records need not stay valid.
- **P38. The recorded copy, the log and release apply to 32 jobs only.** A 31 job's Copy stays
  unrecorded.
- **P39. The `emr` and `zip` delivery channels are not built in Milestone 40.** They stay
  "recorded as not sent"; releasing a blocked `emr` deliverable enables Copy and nothing more.
- **P40. A blocked deliverable in a bundle that is released later is sent alone,** to its
  destinations. The bundle is not sent again.
- **P41. A deliverable released after a block is offered as a previous-run input from its
  release on,** not while blocked.
- **P42. The formatter is built in slice 2,** in the package format library, with a script
  beside the other package scripts. Publish and import refuse an unformatted file and name the
  script. The Editor runs it in Milestone 41.
- **P43. A quoted node may not give, as a quote's source, a file it read as `.value`.** A
  source must be a read that has text.
- **P44. `"x-patientData": false` is only a mark, not a new type.** A marked number fits
  wherever a number is expected, and the reverse.
- **P45. "Download record" gives the sealed record and its log together.** The owner confirmed
  the agent's reading of ruling 18 in `review-delivery.md`.

**Not questions after all:** what a log entry holds (ruling 13 of the review round amends
ruling 7); a locale for jobs from email (the locale is an account setting); the Web screens
Milestone 40 builds (ruled as the smallest, and the slices are tried on dev through the Api and
scripts).

**Left where earlier rulings put them:** #1485's pairing operation, asked before slice 3's plan
is written; `transcript_text`'s name and the sentence for a `detect` or `retrieve` format, when
the spec text is written.

- **P46. A loop over a function's parameter names its items by the files' own `title` when
  the parameter is passed a snippet folder,** as it would outside the function; publish knows
  at each call what is passed. A parameter passed data gives numbered items. Found when
  checking that a loop can run over `param.<id>.value` (part 04 § 2.2). Not checked: whether
  any fixture passes a folder this way.

**Every question `audit.md` lists about the package itself is now answered (2026-12-21).** The
migration (its round A), the notes to bring up to date and the facts to find remain.
