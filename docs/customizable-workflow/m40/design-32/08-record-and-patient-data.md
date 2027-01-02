# 08. The record and patient data

This part says what a specVersion 32 job records and for how long: the parts of the record 32
keeps from 31, each change ruled for 32, what is kept for the life of the record and what is
dropped after seven days, what goes to telemetry, the seal and the log of events after it, the
rerun comparison, what History shows in Milestone 40, and how the rulings change `resolve.json`
and `lock.json`. It leans on part 01 for every authored member (`01-files-and-members.md`), on
part 04 for producers and catalogue entries, on part 05 for gates, on part 06 for placements and
on part 07 for release, copy and delivery. The 31 record is 31 part 08, and the 31 compiled
documents are 31 part 07; where no ruling changes a rule of theirs, it is stated here as kept.

**One limit on this whole part.** The names round left the record's member names to slice 5's
plan (`names.md`, H1). So this part gives a member's name only where a ruling gives one. Where
an example needs a name no ruling gives, it uses the note's own illustrative name and says so.

## 1. The record 32 starts from

### 1.1 What is kept from 31

32 keeps the structure of 31's record. No ruling changes the points below.

| Kept from 31 | Where 31 defines it |
|---|---|
| One table row for each record row, written once and never rewritten; insert-if-absent | 31 part 08 § 1.1 |
| Retained text is never in a row: it is in the job's text blobs, and the row holds a hash | 31 part 08 § 1.1 |
| The canonical record document: the header, then `decisions`, `nodeOutputs`, `checks` and `deliverables`, as RFC 8785 JSON | 31 part 08 § 1.2 |
| `recordHash`: one SHA-256 over the document's bytes, written once on the header | 31 part 08 § 1.2 |
| Rooted keys, row keys with item ids and `#<n>` for a pass, and sub-row ids | 31 part 08 § 2 |
| The header written once at job start: `resolveHash`, `lockHash`, `versionsRan`, `runFacts`, `limits`, the signature block's id | 31 part 08 § 3 |
| One decision for every condition the engine evaluates, with its printed condition, result and the hashes of what it read | 31 part 08 § 5 |
| Check rows in their own section; `pass`, `passed` and `total` kept for life | 31 part 08 § 6 |
| Call rows, renderer sub-rows, run facts, run spots and the two hashes of a run-dependent body | 31 part 08 §§ 4.2, 7 and 8 |
| Profile reads recorded by hash; the signature named by its block's id | 31 part 08 § 9 |
| Deliverable rows with `sites`, `substitutions` and replay by position; delivery rows | 31 part 08 § 10 |
| The record never holds test results, `resolve.json`, `lock.json` or peak concurrency | 31 part 08 § 12 |

The rest of this part is what 32 changes.

### 1.2 One storage version

- **The 32 record has one storage version.** Every record change of 32 lands in it
  (`package-questions.md`, P37). This settles what three rounds had each left to slice 5's plan
  (`quick-rulings.md`, #1542; `patient-data.md`, "Left to slice 5's plan"; `placements.md`,
  "Where it is built").
- **It changes in place while 32 is on dev only,** and is fixed at the production switch
  (`package-questions.md`, P37).
- **Development records need not stay valid.** They are development records and will be deleted
  (`package-questions.md`, P37; `placements.md`, "The record").
- **Records of 31 and older stay as they are.** History keeps reading them unchanged
  (`names.md`, G21; 31 part 08 § 1).
- **The scaffold is the one exception in time.** Until a plan changes the record, a 32 job is
  written as 31's storage 12, so that 32 can be proved identical to 31
  (`plan-01-scaffold.md`, D5).
- **32's record storage version is 13.** The scaffold keeps 12 until the first change to the
  record (`design-rulings.md`, R27).
- **Not ruled:** what the new provenance contract version holds for 32. Two notes say the
  contract changes (`reconciliation.md`, point 17; `quick-rulings.md`, #1457) and none lists the
  changes. 31's rule is that a contract version is released first and stamped on every job
  (31 part 08 § 13).
  **Ruled 2026-12-24:** there is one contract version for 32. It adds storage 13 and one new
  number in each of the three hash lists (`effectiveInputHash` 8, `workflowOutputHash` 5, the
  node hash 8), a storage 13 section written in full, the new hash definitions, and the new
  catalogue files in the registry layout. The four numbers sit in the versions file's `preview`
  block and change in place while 32 is on dev; they are fixed, and move to the main lists, at
  the production switch. Each slice's plan writes its part on the contract repository's
  `m40-build` branch, and the contract is released once, before the switch (`design-rulings.md`,
  R203).
  **Ruled 2026-12-28 (R961):** the contract is released twice with one content for 32: as
  `v2027.01.1` before the first release, with the four numbers still in `preview` (the
  runbook's step 3), and under the next number the owner chooses when they move to the
  main lists (step 10). "One contract version for 32" reads "one content, released twice".
  **Ruled 2026-12-24:** a preview job is stamped with 32's own contract version: on the contract
  repository's `m40-build` branch the file's `version` is the version 32 will be released as,
  from the first change (`design-rulings.md`, R216). Read: `provenanceRef` is that `version`,
  read at build, and nothing reads the commit.

### 1.3 Line endings and the hash definitions

- **The record hashes the `\r\n` form of every text** (`quick-rulings.md`, #1465, point 1). The
  hash of a delivered text is then the hash of the bytes the clinician receives.
- **A prompt is hashed in its `\r\n` form, and sent with `\n`.** The design states this so that
  the sent bytes can be made again from the recorded ones. It is lossless because no lone `\n`
  or lone `\r` exists inside the engine (`quick-rulings.md`, #1465, points 2 and 3).
- **A reply is converted to `\r\n` before it is checked, stored or hashed**
  (`quick-rulings.md`, #1465, point 4).
- **The three hash definitions change** with the line-ending switch, in that switch's own plan
  (`quick-rulings.md`, #1465, "Consequences read in the code").
- **The converter is a new `effectiveInputHash` definition.** Its number is the plan's to fix,
  since the line-ending switch comes first and changes the definitions too
  (`input-kinds.md`, § The converter).
  **Ruled 2026-12-24:** each of the three hash lists gains exactly one number for 32, and the
  line endings and the converter both land in `effectiveInputHash` 8 (`design-rulings.md`,
  R203).

## 2. The case rule covers the record's values

- **The record of a 32 job follows the case rule:** a value is snake_case
  (`names.md`, G21 and ruling 24).
- **Ruled spellings:** `server_error` and `previous_run` (`names.md`, G21), and `form_response`
  (`package-questions.md`, P36).
- **Older records stay as they are** (`names.md`, G21).
- **Not ruled:** the full list. 31's record writes hyphenated failure kinds (`not-found`,
  `too-long`, `cut-off`) and other values that are not snake_case (`macro-folder.<id>` as a
  decision site, `not sent` and `sent link-only` on a delivery row, `Completed` as a status).
  The full list of the record's hyphenated values, each with its new spelling, is left to
  slice 6's plan (`names.md`, "Left to slice 6's plan"). Whether the values that are not
  hyphenated change is not said.
  **Ruled 2026-12-24:** `not_found`, `too_long`, `cut_off`; the site `macro_folder.<id>`;
  `not_sent` and `sent_link_only`; an attempt's `failed: <kind>` becomes `outcome: "failed"`
  with `error: "<kind>"`; and a status is `completed`, `skipped`, `failed`, `not_run` or
  `cancelled`. Sentences stay sentences (`reason`, `effect`, `stateReason`), and the operator
  alert kinds stay as they are (`design-rulings.md`, R195). **Ruled 2026-12-27** (R926): the
  delivery words are respelled only where a row is written; in memory, and in the job
  entity's progress keys, 32 keeps the shared words. **Stated 2026-12-28** (the fourth read; `../plan-30-record-names.md`): a log entry's `delivery` struct is written by the same row writer, so it holds the respelled words too; a delivery row's `reason` is a sentence and is never respelled. **Ruled 2026-12-28** (R959): History shows today's words for respelled values (`status`, `result`, a failure's `kind`) until Milestone 41.

## 3. The header and the inputs

### 3.1 The header

- **The header keeps 31's members** (31 part 08 § 3).
  **Ruled 2026-12-26** (`design-rulings.md`, R672): the header's `status` is lower case for
  a 32 job; the Api's job response keeps the shared words.
- **`limits` keeps the engine's retry numbers.** A catalogue entry may now pin its own, and the
  node's row states the numbers that were in force for it (§ 5.3) (`names.md`, G24 and G26).
- **File limits are recorded in the header** beside 31's ten: size, count, pages and image
  dimensions, each an engine limit set for the deployment. The numbers are set when the slice is
  planned (`input-kinds.md`, § Arrays and limits).
  **Ruled 2026-12-24:** their names are `fileBytes`, `jobFileBytes`, `inputFiles`, `filePages`,
  `fileCharacters`, `ocrPages`, `archiveBytes`, `archiveEntries` and `imagePixels`
  (`design-rulings.md`, R206).
- **The list of extraction steps leaves the header.** Each extraction has its own row (§ 4)
  (`input-kinds.md`, § Extraction).
- **A run fact the package reads is recorded once,** as at 31 (31 part 08 § 8.1). 32 adds the
  account locale as the run fact `run.locale` (`input-kinds.md`, § The locale). `runFacts` writes it
  as a string member, `"locale": "en-CA"`, present only when the package reads it
  (`design-rulings.md`, R165).

### 3.2 An input's origin

An input element records its `origin`, never a `producer` (31 part 08 § 3.1;
`producers.md`, round 1).

| Origin at 32 | When | Ruling |
|---|---|---|
| `typed` | text typed or pasted, also into a `transcript` input | 31 part 08 § 3.1; `input-kinds.md`, § Transcripts |
| `document` | an uploaded document, a transcript file included | 31 part 08 § 3.1; `design-rulings.md`, R180 |
| `previous_run` | an earlier job's released deliverable; it holds that job's id and the deliverable's id, and starts model-derived | 31 part 08 § 3.1; `names.md`, G21 |
| `form_response` | a form filled the input; it holds the form's id and the response's id | `quick-rulings.md`, #1542; `package-questions.md`, P36 |
| `transcript` | 31's value for a transcript; never written by a 32 job | 31 part 08 § 3.1; `design-rulings.md`, R180 |
| `file` | a file read as `.value` with no extraction | `design-rulings.md`, R180 |
| `email_body` | an email's body | `design-rulings.md`, R180 |
| `default` | the email door applied the package's default | `design-rulings.md`, R180; `package-questions.md`, P10 |

- **`form_response` has no `field` member.** A form fills an input by the input's own id
  (`quick-rulings.md`, #1542). At 31 a form-filled input is recorded `typed`.
- **A deliverable released after a block is offered as a `previous_run` input from its release
  on,** and not while it is blocked (`package-questions.md`, P41). 31 offers a deliverable only
  when its row's state is `released` (31 part 08 § 3.1); at 32 the release is in the log of
  events (§ 9), since the record is never reopened.
- **Ruled:** a file read as `.value` with no extraction has the origin `file`; an email's body
  has `email_body`; a transcript file has `document`, and a 32 job never writes `transcript`,
  since the input's format and the extraction row's parser say it is a transcript
  (`design-rulings.md`, R180).
- **Ruled:** `kind` and `extractor` leave a 32 input entry. `converter`, `parser`, `ocr`,
  `pageCount` and the text's hash move to the extraction row (§ 4); the file's hash stays on the
  input (`design-rulings.md`, R181). **Read 2026-12-24:** a file's value is
  `{ media_type, size, sha256 }`, and `media_type` is an enum and so a kept leaf in the
  input's `leaves` (§ 7.4); that is what says an input was an image.

### 3.3 Defaults on the record

Two facts about a default are recorded, and they are different facts.

- **The value equals the default.** The input's header entry gains a flag saying the submitted
  value equals the package's `entry.default`. The engine computes it. Create does not report
  whether a field was touched, so the flag does not say the clinician left the prefill alone
  (`input-kinds.md`, § The input declaration).
- **The flag is written only for an input whose value is itself kept for life** (§ 7.4): a
  boolean, an enum, or a number or date the author marked. The default is in the public
  package, so a flag of `true` states the value. For an unmarked number or date, and for
  text, the flag is `null` (`design-rulings.md`, R109 and R180).
- **The email door applied the default.** At the email door, a required input that is left out
  and has a default takes it, and the record says the door applied it
  (`package-questions.md`, P10). At every other door what is submitted is what is recorded.
- **Ruled:** the flag is `equalsDefault`: `true` or `false` where R109 allows it, and `null`
  elsewhere; and "the door applied it" is an origin, `default` (`design-rulings.md`, R180).
  **Ruled 2026-12-26** (R674): `equalsDefault` is `null` for an input with no default.

### 3.4 An input's value

- **Inputs follow the same keeping rule as outputs** (§ 7.4): an input's kept leaves stay on the
  input's record for life, and everything else is dropped after seven days
  (`patient-data.md`, ruling 8).
- **A file's bytes are stored with the job's retained text** and deleted after seven days. They
  are never in telemetry, and the file's hash is kept for life (`input-kinds.md`, § The file
  model).
- **An image loses its EXIF at intake, and the record keeps both hashes:** as uploaded and as
  stored. The value's `sha256` is the stored one (`input-kinds.md`, § The file model).

## 4. The extraction row

An input with `source.extract` set has its file read once, at the start of the job, before any
node. The step has its own record row, tied to the input (`input-kinds.md`, § Extraction).

| What the row holds | Ruling |
|---|---|
| `producer: "extracted"`, recorded by the engine; one value for every way of reading a file | `producers.md`, round 1 |
| the method: read from the file by the engine's own code, or by a service | `producers.md`, round 1 |
| the converter and its version; the parser and its version for a transcript file | `producers.md`, round 1 |
| the service's model version, when a service read the file; for a PDF or scan converted to Markdown, the service's dated version and a mark that the result is best effort | `producers.md`, round 1; `input-kinds.md`, § The converter |
| how the engine read a page, which is the engine's choice and not `ocr`'s | `package-questions.md`, P17 |
| the mean and the lowest word confidence for each page when a service read the file; `null` when the engine's own code did. Per-word confidences are not stored | `producers.md`, round 1 |
| how many page headers, footers, page numbers and page breaks were dropped | `input-kinds.md`, § The converter; `layout-model.md` |
| how many figures and how many formulas the document held | `input-kinds.md`, § The converter |
| for a PDF with a text layer: how many characters of the service's text differ from the text layer | `package-questions.md`, P22 |
| `reproducible`: `true` by rule | `producers.md`, round 11; `package-questions.md`, P27 |

- **A package cannot read the producer.** It is in the record, so the record says whether an
  input was scanned (`producers.md`, round 1). History shows it from Milestone 41 (§ 11;
  `design-rulings.md`, R25).
- **A transcript file has an extraction row like a DOCX.** Text pasted into a `transcript` input
  has none (`producers.md`, round 1; `input-kinds.md`, § Transcripts).
- **The speech-to-text path, when it runs, is recorded `extracted`** like any other service read
  (`producers.md`, round 1).
- **31's per-account gate on mean OCR confidence carries over unchanged**
  (`producers.md`, round 1). At 31 the confidence is logged and not recorded
  (`reconciliation.md`, point 26).
- **Extracted text is retained text:** it is converted to `\r\n` on arrival and dropped after
  seven days, with its hash kept (`quick-rulings.md`, #1465, point 5; 31 part 08 § 11).
- **The count of differing characters stays whichever way the converter goes.** If the converter
  takes its characters from the PDF's own text layer (`package-questions.md`, P23), P22 still
  holds; if that matching proves unreliable, P22 is what remains. **Not measured:** how often
  the two texts differ, and whether the measured PDF's text layer held the right character
  (`package-questions.md`, "Read for the owner's question on P17").
- **`true` by rule rests on a check that is started and not finished.** If the check over days
  shows the document service varies under one version, the owner is asked again about
  extraction (`package-questions.md`, P27). It started on 2026-12-22 and its later days are
  still to run (`design-rulings.md`, R89; § 15.3).
- **Ruled:** the key is `extraction.<input id>`, with `:<n>` for an element of a list input, and
  the rows sit in their own section, `extractions`, first in run order. The members are `key`,
  `producer`, `method` (`engine` or `service`), `converter`, `parser`, `service`, `bestEffort`,
  `pages` (each `{ read, meanConfidence, minConfidence }`), `dropped: { headers, footers,
  pageNumbers, pageBreaks }`, `figures`, `formulas`, `textLayerDiffers`, `gateMinPercent` and
  `reproducible`. `gateMinPercent` is the account's minimum in force, `null` when the gate is
  off or the engine's own code read the file; a file under the minimum still refuses the job at
  its start, as at 31. Every limit that can refuse a file is in the header's `limits`, the
  extraction constants included (`design-rulings.md`, R181). Left to the plan: the values of
  `pages[].read`, the new limits' member names, and the name of the text's hash on the row.
  **Ruled 2026-12-24:** a page's `read` is `text_layer` or `ocr`, and a DOCX writes `"pages":
  []`; the text's hash is `textHash`; the limits' names are in § 3.1 (`design-rulings.md`,
  R205 and R206).
- **Three counts are added for a Word file** (`design-rulings.md`, R292): `trackedDeletions` and
  `comments` inside `dropped`, since both are left out, and `trackedInsertions` beside `figures`
  and `formulas`, since it is kept. All three are always written, and are 0 for a file that is
  not a Word file:
  `"dropped": { "headers": 2, "footers": 0, "pageNumbers": 2, "pageBreaks": 1, "trackedDeletions": 1, "comments": 1 }, "figures": 0, "formulas": 1, "trackedInsertions": 1`.

**Example.** A fictional two-page PDF with a text layer fills `consult_draft`, whose `extract`
gives block Markdown. The row says: `extracted`; read by a service; the converter and its
version; the service's dated version, best effort; confidence for page 1 and page 2; 2 page
headers and 2 page numbers dropped; 0 figures, 1 formula; 3 characters differ from the text
layer; `reproducible` true. The text itself is in the retained text, with its hash on the
record.

## 5. Node rows

A node row keeps 31's members (31 part 08 § 4) with the changes below.

### 5.1 `format`, as written

- **The row stores the format as the source wrote it,** in a member named `format`, on every row
  that has a format, so that History shows it without the package
  (`input-kinds.md`, § Text formats). History shows it from Milestone 41 (§ 11;
  `design-rulings.md`, R25).
- **Its value is a name or a named format narrowed:** `"plaintext"`, or
  `{ "$ref": "markdown", "x-layout": "block" }`. It is never a whole schema, since an inline
  schema is refused at 32 (`formats.md`, #1426).
- **A deliverable row keeps its `format` member, widened** to the same two forms
  (`input-kinds.md`, § Text formats).
- **The hashes stay.** `formatHash`, `typeHash` and `sentFormatHash` are 31's
  (31 part 08 § 4). A format's identity is its base name plus the keywords beside it, hashed
  with them applied (`input-kinds.md`, § Text formats).
- **The patient-data mark is in `formatHash` and not in `typeHash`** (`design-rulings.md`, R31).
- **`x-` keywords are stripped from what a model is sent, and what is stripped is recorded as
  not sent** (`input-kinds.md`, § Text formats; 31's `notSent`, 31 part 08 § 4).
- **Ruled:** a flow node's row writes `format` as its header wrote it, and carries
  `formatHash` and `typeHash`, copied from its entry in `resolve.json` as every other row's
  are (`design-rulings.md`, R174 and R213). This settles `input-kinds.md`, lines 323 and 324,
  against part 01 § 8. R174 first kept the two hashes `null`; R213 changed that once 31's
  `resolve.json` was read: it holds both for every flow node, and 31's row drops them.

### 5.2 The producer and what answered the node

- **Every row records the node's `producer`** (31 part 08 § 4). At 32 the values on a row are
  `computed`, `retrieved`, `extracted` (the extraction row only), `detected`, `quoted` and
  `generated` (`producers.md`, rounds 1, 3, 4 and 10).
- **The row's `kind` gains `detect` and `retrieve`** (`producers.md`, rounds 3 and 4).

What the row records about what answered the node:

| Node | Recorded | Ruling |
|---|---|---|
| `agent` | the agent's name and version | 31 part 08 § 4.1 |
| `agent` | the model entry's name and version, beside the agent's | `producers.md`, round 11 |
| `agent` | what the service reported about the model, on every row | `producers.md`, round 11 |
| `agent` | that the model's identity was declared, not verified | `producers.md`, round 11 |
| `detect` | the detector and its version, in a `detector` member shaped as the `agent` member is | `producers.md`, round 3 |
| `detect` | the model entry the detector names and that entry's version, as for an agent. The row holds no separate model version of the detector's: a detector entry carries no `modelVersion`, and the model's version is the model entry's | `producers.md`, round 11; `design-rulings.md`, R73 |
| `retrieve` | the service and its version | `producers.md`, round 5 |
| `retrieve` | the edition of the source, beside the reply's hash | `producers.md`, round 4; `package-questions.md`, P24 |

- **The edition is the catalogue entry's.** A node never writes it; `lock.json` pins it at
  publish, and the row records the edition the call used (`package-questions.md`, P24;
  `producers.md`, round 4).
- **A `retrieve` node's query is recorded as the node's reads,** under the existing rules:
  hashes kept for life, text for seven days, nothing in telemetry (`producers.md`, round 4).
  The query is sent in the request's body and never in an address (`design-rulings.md`, R104;
  § 8). **Ruled:** the member is `arguments: [{ param, hash }]`, the shape a call row has, on
  `detect` and `retrieve` rows. Round 4's rule is kept and its word changes, because what is
  sent is the argument (`design-rulings.md`, R178). A 31 node row has no `reads` member
  (`reconciliation.md`, point 16).
- **A detector row names the model entry and its version.** Round 3 had the row record "the
  detector and its model version". Round 11 replaces round 3 here: a new model version is a
  new version of the model entry, and the detector's entry does not change
  (`design-rulings.md`, R73; part 04 § 3.3). The model entry's `identity.version` holds the
  publisher's own version of the model (`design-rulings.md`, R75).
- **Ruled:** `binding` leaves the row. `agent`, `detector` and `service` are each `{ name,
  version }`, and `null` on rows of other kinds; the row's `format` and `producer` say what
  `binding` said (`design-rulings.md`, R176). 31 writes `binding: { format, producer, via }` on
  an agent row (31 part 08 § 4.1).
- **Ruled:** agent and detect rows carry `model: { name, version, identity, reported }`, where
  `identity` is an enum whose only value now is `declared` and `reported` is what the service's
  reply named, or `null`. The edition sits inside `service`: `{ name, version, edition }`
  (`design-rulings.md`, R177).

### 5.3 Retries, failures and invalid replies

- **A node's row states the two retry numbers that were in force for it,** whichever source they
  came from: the catalogue entry's own `retry` numbers, or the engine's settings where the entry
  writes `null` (`names.md`, G25 and G26). The header's `limits` keeps the engine's.
- **The defaults are 31's:** 10 minutes of waiting in all after a `capacity` failure, and 5
  attempts in all after a `server_error`, `timeout` or `connection` failure
  (31 part 09 § 3.4; `names.md`, G24).
- **`retries` and `failure` keep their shape** on `agent`, `detect` and `retrieve` rows
  (`producers.md`, round 4, "Failures"; 31 part 08 § 4).
- **`detect` and `retrieve` reuse eight failure kinds** and add one, `redirected`: a redirect
  off the allowed hosts. The record keeps the status and never the address it pointed to
  (`producers.md`, round 4, "Failures").
- **A 3xx answer to an `agent` call has no kind, as at 31.** The attempt fails with an error
  naming only the status, and the job ends with A06-010. `redirected` stays a kind of `detect`
  and `retrieve` rows only (`open-decisions-proposals.md`, E35; 31 part 09 § 3.4). **Not checked:** a 3xx
  on a `detect` or `retrieve` call that points to an allowed host; round 4 names only a redirect
  off the allowed hosts.
- **An invalid reply of a `detect` or `retrieve` node is recorded in `invalid`,** with the
  action `fail` and one attempt. The `reason` names the member that failed and the rule, never
  its text, because the value could hold patient text (`producers.md`, round 4, "Failures").
- **A retry message never quotes the reply** (31 part 08 § 4). A retry after a quote fails its
  check is fixed engine text that names which quote failed and in which source. It never
  carries the quote or the nearby passage (`design-rulings.md`, R20).
- **Only the value the node finally accepted is the row's output.** Retries are recorded on the
  row as at 31 (`producers.md`, round 11, "The comparison").
- **A value that is `null` as a whole is empty, and not invalid.** It is handled by the node's
  `onEmpty`, on every kind that carries one, and nothing is recorded in `invalid` for it:
  `null` is not validated against the format. Where the action is `accept`, the `null` is the
  row's output (`design-rulings.md`, R67; `quick-rulings.md`, #1593; part 04 § 10.3).
- **`detect` and `retrieve` calls count against the job's one limit of 500 calls,** with every
  agent call. There is no second limit. The limit's new name is the plan's; at 31 it is
  `jobAgentCalls` (`design-rulings.md`, R52; part 04 § 11.4). This settles
  `reconciliation.md`, point 19. Each request of a `retrieve` is one call, and a generated
  classifier's call counts too; an extraction and a generated classifier are each one
  instance, having a row of their own (`design-rulings.md`, R138 to R140; part 05 § 2.1).
  **Ruled 2026-12-24:** the limit's new name is `jobCalls` (`design-rulings.md`, R206).
- **Ruled:** the two numbers sit in a row-level `limits: { capacityWaitMinutes, serviceAttempts
  }`, the header's own names. An `onEmpty` outcome is `empty: { action, attempts }`, shaped as
  `invalid` is, and `null` when the value was not empty. An `onFailure` of `fail` gets no new
  member: `retries: []` beside a filled `failure` shows it (`design-rulings.md`, R177; part 01
  § 7.1).

### 5.4 Why a node was skipped: `skipReason` and `notNeededBy`

At 32 a node can be skipped for two reasons: its own `if` was false, or publish's derived gate
found that nothing that reads it needed it (part 05). The record says which.

- **`skipReason` is a required enum with three values,** `own_if`, `not_needed` and, since
  R175, `nothing_to_run`
  (`gates.md`, ruling 11; `names.md`, ruling 13).
- **`notNeededBy` names the readers whose need was false,** for `not_needed`
  (`gates.md`, ruling 11; `names.md`, ruling 13).
- **When both halves are false the row says `own_if`,** which is checked first
  (`gates.md`, ruling 11).
- **A flow node skipped by its own `if` has the state `skipped`** (`gates.md`, ruling 3). Its
  `.stopped`, `.passes` and `.history` read `null`, as its `.value`, `.items` and `.content` do
  (`open-decisions-proposals.md`, E50). **Not checked:** what the 31 engine gives for the three on a loop
  in an untaken branch.
- **`alwaysRun` is shown** in `resolve.json`, the publish report and History
  (`gates.md`, ruling 10). History shows it from Milestone 41 (§ 11; `design-rulings.md`, R25).

**Example.** `node.term_lookup` is read only by `node.draft_plan`, and `draft_plan`'s `if` is
false in this run. Only the two ruled members are shown:

```json
{
  "skipReason": "not_needed",
  "notNeededBy": ["node.draft_plan"]
}
```

- **Ruled:** `notNeededBy` is a list of the readers' rooted keys, in key order, never empty with
  `not_needed` and `null` otherwise. On a row that was not skipped both members are `null`.
  `skipReason` has a third value, `nothing_to_run`, for a flow node whose own choice left
  nothing to run: an `if` whose chosen branch is empty, a `case` branch that is empty, and a
  `while` whose check is false before pass 1. A node in an untaken branch has no row, as at 31,
  and needs no value (`design-rulings.md`, R175). Read in 31's `PlanRunner.Flow.cs`: only the
  chosen branch's nodes are opened. Not checked: that a flow node skipped by its own `if` opens
  no body rows.
- **Ruled:** the derived half of a gate is a decision with the site `needed`, written only when
  the node has a derived half and its own `if` held. An `if` flow node's choice has the site
  `condition`, and `self` means only a node's own `if` (`design-rulings.md`, R175; 31 part 08 §
  5.2, where `self` served both).

### 5.5 A generated classifier's row

- **A classifier that publish generates from a macro is recorded as any agent node is:** it
  fails, retries and has a row like any other (`package-questions.md`, "Following from these";
  `gates.md`, ruling 15).
- **It carries a member saying it was generated from the macro** (`gates.md`, ruling 15). In
  `resolve.json` that member is `generatedFrom` (§ 12.2).
- **Inside a loop it has one row for each item** (`gates.md`, ruling 15).
- **Not ruled:** its id and row key, left to slice 4's plan (`gates.md`, ruling 15), and so what
  a macro row's `classifier` member (31 part 08 § 4.3) holds for it.
  **Ruled 2026-12-24:** its rooted key is the placing node's key, a dot, and the macro's id, and
  the macro row's `classifier` holds its row key (`design-rulings.md`, R187).

### 5.6 A classifier's question

- **`resolve.json` holds the question's template and its reads; the record holds it as
  rendered** (`producers.md`, round 8). A question that places only snippet values is rendered
  in full at publish.
- **A classifier's rendered question is kept for the life of the record**
  (`design-rulings.md`, R33). A question may place only package text and kept leaves
  (`producers.md`, round 8; `package-questions.md`, P9).
- **A question may place `{{ item.title }}` inside a loop over a snippet folder.** There it is
  the file's own `title`, or the loop's `title` and the position: package text, never patient
  data, and kept for life with the rendered question (`open-decisions-proposals.md`, E42; `names.md`, H30;
  `design-rulings.md`, R33). **Not checked:** the wider reading, that it may be placed in a loop
  over data too; round 8 and M15 name only the folder loop, and the proposal keeps to them.

### 5.7 Item names

- **An item is named by its own `title` when it is a file that has a non-empty one, and by the
  loop's `title` and its position otherwise** (`names.md`, H16 and H30; part 01 § 3.1).
- **A loop over another loop's `.items` names each item by that element's `title`,** which is
  the production item's name. It is the engine's own value, never patient data
  (`design-rulings.md`, R22).
- **No name is drawn from an input or a model's output.** So an item's name never holds patient
  data, and it is kept for the life of the record (`names.md`, H30).
- **31's seven-day rule for drawn names has nothing left to govern** (`patient-data.md`,
  ruling 1, amended). At 31 a drawn name was held as `itemName: null` with `itemNameHash`
  (31 part 08 § 4).
- **Reasons still name items by position** (31 part 08 § 4).
- **Lost:** in 7 fixture loops the rail and History show numbers where they showed drawn names
  for the first week (`names.md`, H30).
- **Ruled:** `itemName` always holds the name; `itemNameHash` is removed; `positionName` stays;
  and the cap of 120 characters stays, since nothing else bounds a title (`design-rulings.md`,
  R174). Read: the cap is in 31's `WorkflowItemNames`, and `bounds.json` has no bound on a
  title.

### 5.8 Evidence on a `quoted` node's row

A `quoted` node's reply holds quotes. The engine finds each quote in what the node read and
records the match on the row, not in the value (`producers.md`, round 2, "What the record
keeps").

- **One entry for each quote, in the value's order,** with the normalisation rule's version once
  for the row.
- **An entry holds:** the source, the quote's hash, whether it was found, the offset and length
  of the match, the number of matches, and for a quote not found a hash of the nearest passage
  with the places where it differs. That text itself is not in the entry (below).
- **A `source` names one of the node's reads as `resolve.json` lists them,** with no list
  position; the engine searches every text leaf of that read and records where it found the
  quote (`producers.md`, round 9). A source must be a read that has text, never a file read as
  `.value` (`package-questions.md`, P43).
- **A read is spelled in `source` as the full path in the node's `reads` list, suffix
  included:** `"input.consult_draft.content"`, never `"input.consult_draft"`. In the registry's
  `evidence` file `source` is a plain `string`; the engine sends the model that string narrowed
  to an `enum` of the node's reads that have text, and refuses any other reply as invalid
  (`open-decisions-proposals.md`, E9; `producers.md`, round 9). **Not checked:** how the `reads` list is
  written at 32, and whether a read of `item.…` or of `.items` may be a source.
- **Offsets count Unicode code points in the value as stored,** before normalisation. `length`
  is the match's length in the original. Row and column are not stored
  (`producers.md`, round 2).
- **When a quote occurs more than once** the entry keeps the first match and the number of
  matches (`producers.md`, round 2).
- **A failed quote's nearest passage, and where it differed, go in the job's text.** The row
  holds only a hash. The passage is patient text from an input, and a row is written once and
  never rewritten, so text on the row could not be dropped (§ 1.1; § 7.5). The seven-day sweep
  deletes it with the job's other text. R20's "on the row" was loose wording
  (`design-rulings.md`, R100).
- **It is never sent back to the model in a retry** (§ 5.3; `design-rulings.md`, R20).
- **After the text is dropped, the offsets and hashes remain** (`producers.md`, round 2,
  "Lineage").
- **Ruled:** the names are round 2's as written (`evidence`, `normalisation`, `quotes`,
  `source`, `quoteHash`, `found`, `offset`, `length`, `matches`), except that `nearest` becomes
  `nearestHash`, since the passage is no longer on the row (`design-rulings.md`, R177; R100).

A `detect` node's offsets are different: they sit in the value, because the detector reports
them (`producers.md`, round 3). The engine sends a detector `\n` and converts each offset back
to the stored `\r\n` form, so every offset a rule or History reads counts in the stored text
(`package-questions.md`, P20). A span's `length` counts code points of the stored text too. So
a span that crosses a line ending is one longer, for each line ending in it, than the service
reported, and its `text` is exactly those stored characters (`open-decisions-proposals.md`, E31).

## 6. Placements and loops on the record

### 6.1 One row for each placement of a macro

At 32 a macro may be placed any number of times in one node (part 06). Each placement has a
fixed number in template order, counted across everything the node's text could place, whether
or not it is placed in a given run (`placements.md`, "Numbers").

- **There is one macro row for each placement,** with the id
  `<row key>/macro:<macro id>:<n>` on every macro row, a macro placed once included
  (`placements.md`, "The record"). 31's id is `<row key>/macro:<macro id>`
  (31 part 08 § 2.3).
- **A placement that is not placed still has a row saying so.** The rows have no gaps; only the
  prompt does (`placements.md`, "Numbers"). Parts and snippets follow the same rule in the
  node row's `units` (`design-rulings.md`, R290).
- **An agent node's own row has `markerSentence`,** written on every such row: `engine` when
  the engine's marker sentence was sent, `author` when the author's own was, and `not_sent`
  when no marker was offered in the run. The sentence's text is not in the row
  (`design-rulings.md`, R260; part 06 § 11.2).
- **The macro's `if` is decided once for the node instance** and shared by all its placements.
  Each placement is rendered on its own and has its own entry (`placements.md`, "Placed more
  than once").
- **A nested part or macro is offered only when every `if` above it holds, and its row's
  `decisions` lists the whole chain** (`placements.md`, "What may nest").
- **A condition for one placement is a part around it.** The macro's `if` and the part's `if`
  are both recorded as named decisions (`placements.md`, "A condition for one placement").
- **Renderer uses keep 31's numbering,** which already counts across everything the node's text
  could place (31 part 08 § 2.3).

**Example.** `node.draft_plan` places `follow_up_advice` twice: once in its body, and once
inside the part `short_visit`. In this run the macro's `if` holds and the part's `if` is false.

```
node.draft_plan/macro:follow_up_advice:1    offered; macro.follow_up_advice.1.content found once
node.draft_plan/macro:follow_up_advice:2    not offered: part short_visit was not placed
                                            decisions: the macro's if, the part's if
```

- **Ruled 2026-12-25 (`design-rulings.md`, R283; the end of this section).** Was not ruled: how a part's placements appear in the record (`units` entries with their
  numbers), left to the placements plan (`placements.md`, "Left to the plan"); and how the
  record shows the node's marker sentence (`macros-round.md`, "Left to that plan").
- **Not measured:** a numbered marker on a model. The plain marker was placed correctly 12 times
  of 12 (`placements.md`, "The record").

### 6.2 The full chain of `for`s

- **The record keeps each read site's full chain of `for`s** (`quick-rulings.md`, #1550). 31
  holds only the nearest one (a deliverable site's `loop`, 31 part 08 § 10), so a blocked
  deliverable does not mark the source of an outer loop that writes no output of its own.
- **The mark covers the chain and nothing further upstream.** Marking everything upstream is the
  lineage view's job (`quick-rulings.md`, #1550).
- **Not chosen:** deriving the chain from the package's graph when History draws the page, which
  would make the mark depend on the package still being readable.
- **Ruled:** a site's `loop` becomes `loops`: a list of the same strings, outermost first, `[]`
  for none (`design-rulings.md`, R174).

**Ruled 2026-12-25** (`design-rulings.md`, R283): a `units` entry keeps 31's members and gains
`number`, the number of the placement in `resolve.json`: `{ "site": "part.short_visit", "number": 2, "hash": "sha256:…", "sent": true }`.
`units` lists only what was placed, as at 31, so its numbers may have gaps.

**Changed the same day** (`design-rulings.md`, R290): parts and snippets are recorded as macros
are. `units` holds one entry for every placement of a part or a snippet that the node's text
could make, placed or not, so its numbers have no gaps. Each entry gains `placed`.
`resolve.json`'s `placements` list holds parts, snippets and macros. `units` matches its part
and snippet entries one for one, in the list's order and with the same `site` and `number`;
its macro entries are matched by the macro rows (§ 6.1), not by `units`. So every entry of
the list is shown in the record of a run, in one place or the other.

**A deliverable's row and a `rendered` node's row follow R290 too** (`design-rulings.md`, R291):
`units` there lists every snippet placement, placed or not; neither may place a part or a
macro. R282's `placements` list is written the same way on their entries in `resolve.json`.
31's code already writes `units` on all three kinds of row through one function. An entry that was not placed has `placed` `false`,
`hash` `null` and `sent` `false`; why it was not placed is in the row's `decisions`, as for a
macro's row. `sent` keeps 31's meaning: `false` for a snippet placed into a body that is not
sent to the model.

```json
"units": [
  { "site": "part.short_visit", "number": 1, "placed": false, "hash": null, "sent": false },
  { "site": "snippet.advice.rest", "number": 1, "placed": false, "hash": null, "sent": false },
  { "site": "part.short_visit", "number": 2, "placed": true, "hash": "sha256:5be1", "sent": true }
]
```

## 7. What is kept for life, and what is dropped after seven days

### 7.1 What "kept" means

- **`kept` means "the value cannot hold free text".** It does not mean "the value says nothing
  about the patient". A kept `true` on "is this urgent?" is a fact about a patient, held for the
  life of the record. The design says so plainly (`patient-data.md`, ruling 2).
- **The record as a whole is handled as patient data for its life** (`patient-data.md`,
  ruling 13).
- **Retention goes by where text came from and what type it has, not by what it says,** and it
  holds for every package, medical or not (31 part 08 § 11).

### 7.2 Which leaves are kept

Every leaf of a format gets two derived labels. Nothing is declared but the author's mark
(`producers.md`, round 7).

| Leaf | Class | Kept | Ruling |
|---|---|---|---|
| a boolean | exact | yes: every possible value is the author's | `producers.md`, round 7 |
| a string with an enum; a constant | exact | yes | `producers.md`, round 7 |
| a labelled choice, written as a `oneOf` of constants on a string | exact | yes, as an enum is | `design-rulings.md`, R902 |
| a number with an `enum` | exact | no, until the owner rules otherwise | `design-rulings.md`, R902 |
| a number or a date | exact | no: it is patient data by default | `patient-data.md`, ruling 4 |
| a number or a date marked `"x-patientData": false` | exact | yes: the author's recorded claim | `patient-data.md`, ruling 4; `names.md`, ruling 22 |
| a plain `string`; every text format | open | never; the mark is refused on them | `patient-data.md`, ruling 3 |

- **A nullable member follows its other arm, and a list its element** (`producers.md`, round 7).
- **A list is kept for life only when its elements are a closed type.** A list of objects or of
  text is dropped after seven days, with its hash kept (`design-rulings.md`, R34).
- **A row keeps the values of its kept leaves for the life of the record,** for every producer,
  whatever the value was derived from (`producers.md`, round 7; `patient-data.md`, "Read and
  counted").
- **The mark is the author's claim.** Publish does not check it through the node's reads. It
  lists every claim in the publish report (`patient-data.md`, ruling 4).
- **The mark is written in one of two places** (`patient-data.md`, ruling 9;
  `design-rulings.md`, R38): on a leaf in the package's own format file,
  `{ "type": "number", "x-patientData": false }` (part 01 § 14.1; `design-rulings.md`, R31),
  or in the narrowing where a named format is used,
  `{ "$ref": "number", "x-patientData": false }`, for a value that is one number or date. A
  package cannot mark a leaf of a catalogue format (`design-rulings.md`, R31). It is only a
  mark, not a new type (`patient-data.md`, ruling 9; `package-questions.md`, P44).
- **The migration writes no mark.** Nothing is claimed that an author did not claim
  (`patient-data.md`, ruling 12).
- **What the mark buys is one thing:** History shows the value itself after the week
  (`patient-data.md`, ruling 7). History shows it from Milestone 41; until then the value is in
  the downloaded record (§ 11; `design-rulings.md`, R25).
- **31 already keeps some numbers derived from patient data:** a check's `passed` and `total`
  stay for life (31 part 08 § 6). At 32 both still stay for life (`design-rulings.md`, R32).
  **Corrected 2026-12-27:** the built-in `check_result` format's file carries no mark; it is
  left as it is, which meets R32 and moves no format hash (R698).
- **A check's `message` is kept for life, as at 31.** It is an exception to the leaf rule: by
  the table it is a text leaf and would never be kept. It is kept because it is always the
  author's own fixed sentence, and publish refuses a `message` built from data
  (`design-rulings.md`, R106; part 07 § 1.3). **Not checked:** whether 31 already refuses
  that; if it does not, the refusal is new at 32. **Read 2026-12-25:** 31 does not refuse it;
  the refusal is new at 32 (`design-rulings.md`, R237 and the facts before it).
  **Corrected 2026-12-27** (`design-rulings.md`, R746): what the row keeps is `failWith`, a
  literal read from the check's rule, and never the value's `message`; this holds for a
  check built with `object` too, whose `message` member publish requires to be a literal
  string or `null`. So no text from a value is kept on a check's row.
- **The words are "exact", "kept" and "reproducible".** "Verifiable" is not used: an exact
  answer from a model can be compared, not shown to be right (`producers.md`, round 7).
- **The law was recalled by the agent and not re-read.** The ground for "a number or date cannot
  be derived as safe" is the agent's memory of HIPAA's Safe Harbor list and Ontario's PHIPA
  (`patient-data.md`, "Read and counted").
  **Read 2026-12-24** in the law's own text: 45 CFR 164.514(b)(2)(i)(C) and PHIPA s. 4(2) are as
  recalled, and PHIPA has no list of identifiers and no safe-harbour rule. The agent's reading,
  not legal advice (`../register-sort.md`, "The 16 checks").

### 7.3 Hashes

- **No keyed hash** (`patient-data.md`, ruling 5).
- **The whole-output hash stays for life, as 31 has it,** also when the output is one date or
  one number. Dropping it would make a rerun of such a node report `cannot_compare` after a
  week (`patient-data.md`, ruling 6).
- **Every leaf claimed `reproducible: true` on an object format has its own entry on the row:**
  the value where the leaf is kept, and its own plain hash otherwise, with the whole-output hash
  beside them. A rerun can then say which leaf differed (`producers.md`, round 7).
- **An unmarked number or date leaf that is claimed gets its own plain hash, kept for life**
  (`patient-data.md`, ruling 7). This closes round 7's gap.
- **A list leaf has one hash over its values in order** (`producers.md`, round 7).
- **Ruled 2026-12-26** (`design-rulings.md`, R673): a single closed value is kept in a
  member named `whole`, as `"whole": { "value": true }`; the word `leaf` is not used for
  it, since it already names a path in an evidence entry (R534). `whole` is `null` for an
  object format and for a value that is not kept, and never holds a hash
  (`../plan-31-kept-values.md`).
- **The per-leaf record nests as the format nests:** a group for each object member, each leaf
  in its group with its kept value or its hash, each leaf addressable under its row's key. A
  group carries no status, tokens or retries; those are the call's (`producers.md`, round 8,
  "The record").
- **A hash of a small value is patient data.** A hash of a boolean, a date, a number or an enum
  can be reversed by trying every value. The design states this handling rule
  (`patient-data.md`, ruling 13). 31 says the same of short values (31 part 08 § 11). The hash
  of a partly copied selection (§ 9.3) and of a release reason fall under it too
  (`review-delivery.md`, ruling 17). So do the hash of a quote (§ 5.8) and the hash of a
  `retrieve` node's query (§ 5.2): a quote can be two words and a query is often one term,
  and 31's rule covers any short value, text included (31 part 08 § 11).
- **A list whose elements are a closed type has its values kept for life.** A list of objects
  or of text has its one hash and no kept value: no leaf inside it is kept on its own
  (`design-rulings.md`, R34).
- **Ruled:** the member is `leaves`, nested as the format nests. An entry is `{ value }` for a
  kept leaf or `{ hash }` otherwise, never both (`design-rulings.md`, R179).

### 7.4 Inputs

- **An input's kept leaves stay on the input's record for life:** booleans, enums, and a number
  or date the author marked. Everything else is dropped after seven days, as at 31
  (`patient-data.md`, ruling 8).
- **Ruled:** an input's header entry carries the same `leaves` member as a node's row
  (§ 7.3; `design-rulings.md`, R179). **Changed 2026-12-27:** an element of a list input
  keeps nothing (R853). So a multi-file input does not record each file's media type.

### 7.5 The retention table at 32

| Kept for the life of the record | Dropped seven days after completion |
|---|---|
| every hash, key, id, status, count, clock and token figure (31) | replies, prompts as sent, composed deliverables (31) |
| the value of every kept leaf of a node's output and of an input (§ 7.2) | the value of every other leaf: text, and an unmarked number or date |
| titles, every item name (§ 5.7), and a classifier's rendered question (§ 5.6) | input text, held inputs and file bytes |
| printed conditions, `failWith` sentences (a `check_result`'s `message`; `design-rulings.md`, R106), template sites (31) | extracted text |
| decision results, check verdicts, `passed` and `total`, states and reasons (31) | a blocked deliverable's text, with its hash kept (31) |
| `skipReason` and `notNeededBy` | the text of the reason a clinician writes for a release; its hash, who and when are kept (§ 9.3; `design-rulings.md`, R107) |
| run facts, and the outputs of run spots that read raw `run.*` facts only (31) | renderer inputs and outputs; a `check_result`'s `uncovered` and `untested` lists (31) |
| `resolveHash`, `lockHash`, `versionsRan`, `recordHash`; what answered each node (§ 5.2) | the text behind profile reads, and profile-carrying text (31) |
| the extraction row's versions and counts (§ 4); evidence offsets and hashes (§ 5.8) | the text of a `retrieve` node's query |
| the hash of a failed quote's nearest passage (§ 5.8) | a failed quote's nearest passage, and where it differed (§ 5.8; `design-rulings.md`, R100) |
| the log of events: ids, times, hashes, the account's id and its email or `null` (§ 9) | |

Rows marked (31) are 31 part 08 § 11, unchanged. The sweep deletes text blobs and never rewrites
a row (31 part 08 § 1.1).

- **A deliverable's `onEmpty.sentence` is kept for life too,** on the deliverable's row: it
  is the author's fixed text (`design-rulings.md`, R46).
- **A check's `message` is in the left column as an exception to the leaf rule** (§ 7.2;
  `design-rulings.md`, R106). **Corrected 2026-12-27** (R746): it is there as `failWith`,
  the literal read from the rule, never as the value's `message`.
- **A file whose job is refused at its start is deleted in the request that refuses the
  job.** A daily sweep deletes any file bytes more than 24 hours old that belong to no
  started job (`design-rulings.md`, R162). 31 held nothing of a refused start.
- **The release reason's text is stored with the job's text.** The same sweep removes it,
  seven days after the job. The clock is the job's and not the release's, in line with R35.
  So a reason written on day six is removed a day later. The entry in `events` holds the
  reason's hash, who and when, and these stay for life (`design-rulings.md`, R107; § 9.3).

### 7.6 Example

A fictional package format, `urgency_check`, on an `agent` node:

| Leaf | Type | `expect.reproducible` | After seven days the row holds |
|---|---|---|---|
| `urgent` | boolean | `true` | the value, `true` |
| `kind` | enum | `false` | the value, `follow_up` |
| `weeks_until_review` | number, unmarked | `true` | its own hash; the value is gone |
| `standard_year` | number, `"x-patientData": false` | `false` | the value, `2026`; History shows it as claimed, from Milestone 41 (§ 11) |
| `reason` | `plaintext` | `false` | nothing of its own |

The whole-output hash is kept beside them. The hash of `weeks_until_review` can be reversed by
trying small numbers, so the record is handled as patient data. The publish report lists the
claim on `standard_year`.

## 8. Telemetry

- **No kept value and no per-leaf hash is sent to telemetry** (`patient-data.md`, ruling 11).
- **The shared model caller logs the length of every reply and no longer its SHA-256**
  (`patient-data.md`, ruling 14). A reply can be one small value, so its hash is the value in
  disguise.
- **For a 32 job the engine sends a prompt's length to telemetry and not its hash**
  (`design-rulings.md`, R108). Ruling 14 kept the prompt's hash on the ground that a prompt
  always holds free text. That is not true: a prompt that places only a date or a choice
  could be rebuilt from the public package, and its hash reversed by trying each value.
- **The record keeps each prompt's hash under its own rules** (`design-rulings.md`, R108;
  § 7.5).
- **For a 31 job the prompt's length and SHA-256 are still logged.** R108 names a 32 job only.
- **Not checked:** whether anything in operations uses the prompt's hash in telemetry today
  (`design-rulings.md`, R108).
- **A reply is still matched by job, node and attempt** (`patient-data.md`, ruling 14).
- **The change to the reply's hash is in shared code, so it also applies to 31 jobs,** in
  telemetry only (`patient-data.md`, ruling 14).
- **Not chosen:** dropping both hashes, or leaving the line and handling telemetry as patient
  data, which #245 was written to avoid.
- **A `retrieve` node's query is never in telemetry** (`producers.md`, round 4).
- **Every argument of a `detect` or `retrieve` node goes in the request's body, so nothing
  from a job is written in an address.** An address ends up in server and proxy logs, and the
  engine's own record of outgoing requests may hold it. This covers a number, a date and an
  id as well as text, and the concept ids the SNOMED lookup's second request sends. A service
  that can only be asked through its address cannot be used
  (`design-rulings.md`, R104; part 04 § 5.3). **Not checked:** whether the engine's telemetry
  records the query string of outgoing requests today.
- **Every outside service that is sent patient text must be known to keep it no longer than it
  needs to answer.** The design states what each one keeps, from the service's own
  documentation: the detector, the converter, the OCR service and speech-to-text. One that
  keeps more comes back to the owner (`design-rulings.md`, R105; part 04 §§ 3.3, 4.2 and 5.4).
  **Read 2026-12-23** in Microsoft's page for each, not measured: Speech's fast
  transcription keeps nothing; Document Intelligence keeps the file and the result for 24
  hours and Content Understanding the result for up to 24 hours, each with a delete
  operation; the Language service keeps a result for 24 hours and logs input text for 48
  hours unless `loggingOptOut` is set. **Ruled:** that is acceptable when the engine sets
  `loggingOptOut` on every detector request, calls the delete operation as soon as it has
  read each result, and logs a failed delete with no patient text
  (`design-rulings.md`, R160).
  **Ruled 2026-12-24:** a fourth condition: the engine writes `processingLocation=geography` on
  every converter request (`design-rulings.md`, R204).
- **File bytes are never in telemetry** (`input-kinds.md`, § The file model).
- **Kept from 31:** no clinical text in telemetry; peak concurrency goes to telemetry only
  (`patient-data.md`, "Telemetry"; 31 part 08 § 12).
- **Corrected 2026-12-26.** This part said the engine's own activities log "no output hash".
  That was false against the code. Three of 31's log lines write hashes for every job: each
  agent attempt (the prompt's, the reply's and the value's hash,
  `Api/V31/RunAgentNodeV31Activity.cs:93-112`), every row (the value's and the input's hash,
  `StoredRunRecorder.cs:46-54`) and every render (`RenderNodeV31Activity.cs:47-55`). A hash
  of a small value, such as a computed yes or no, is the value in disguise.
- **For a 32 job the three lines carry no hash;** lengths stay (area 15's second plan).
- **For a 31 job the three lines stay as they are, in frozen code, on one condition:** real
  patient data is not processed until R250's step is done and no job below 32 can start
  (`design-rulings.md`, R683; § 13). **Worded "below 32" since 2026-12-27,** as R250 is:
  versions 5 to 30 also log input and output hashes, from shared code
  (`Jobs/RunComputedNodeActivity.cs`, `Jobs/RunPromptNodeActivity.cs`; read by a reviewer).
  A record's hash, a row's and a package's stay in log lines at every version: the rule is
  of hashes of values (R854). Under that condition the lines only ever hold hashes of
  fictional values. A logging filter in shared code could drop the lines without touching
  frozen code (read, not run); it was not chosen, since it also drops the delivery line and
  the lengths.
- **Not checked:** queries saved outside the repository that read the reply's hash line. No
  script or query in the repository does. One test pins the line's form, and
  `docs/CONFIGURATION.md` describes it; both change with the code (`patient-data.md`, "Left to
  slice 5's plan").
  **Searched 2026-12-24:** no saved query, query pack query, workbook or alert rule in the
  subscription names a hash; a query kept on a person's own machine was not checked
  (`../register-sort.md`, "The 16 checks").

## 9. The seal, and the log of events after it

### 9.1 The seal

- **The record is sealed when delivery ends,** and `recordHash` is set then, as at 31
  (31 part 08 § 1.1; `review-delivery.md`, "Read in the code").
- **The record is never reopened** (`review-delivery.md`, ruling 7).
- **Delivery at the end of the job is automatic, as at 31.** A released deliverable goes out at
  once; there is no approval step for a deliverable that passes (`review-delivery.md`,
  ruling 1). Those deliveries are delivery rows inside the sealed record (31 part 08 § 10).
- **"Sent" means Microsoft Graph accepted the request.** No delivery status is read back
  (`review-delivery.md`, "To state in the design").

### 9.2 The stages that are hashed

| Stage | Hashed | Ruling |
|---|---|---|
| the composed text | yes, as at 31 (`composedHash`) | 31 part 08 § 10 |
| the plain-text projection | no, in Milestone 40: nothing sends or copies one | `design-rulings.md`, R188 |
| the bytes sent: each attachment and the message body | yes | `review-delivery.md`, ruling 4 |
| the unencrypted PDF | no: the engine never sends one, so the hash would match no file anyone holds | `review-delivery.md`, ruling 4 |

- **Milestone 40 shows the hashes in History.** A holder compares with any SHA-256 tool
  (`review-delivery.md`, ruling 15).
- **Not measured:** whether two renders of one PDF give the same bytes. The promise that a PDF
  renders again byte for byte goes to Milestone 42 with #1540 (`review-delivery.md`, ruling 4
  and "Not measured").
- **Not ruled:** where each stage's hash sits (the delivery row, or a member of its own) and
  the members' names. Email is built by Graph, so the full message's bytes are not available to
  hash (`review-delivery.md`, "Read in the code"); the ruling hashes each attachment and the
  body.
  **Ruled 2026-12-24:** on the delivery row, as `bodyHash` and `attachments: [{ name, hash }]`,
  and under the same names in a release's `delivery` entry in `events` (`design-rulings.md`,
  R188).
- **Not ruled:** what the plain-text projection is at 31, left to slice 5's plan
  (`review-delivery.md`, "Left to slice 5's plan").
  **Ruled 2026-12-24:** 31 has none, and the plain-text form is not hashed in Milestone 40
  (`design-rulings.md`, R188; part 07 § 9).

### 9.3 The log: `events`

Things that happen after the seal go into a log beside the sealed record
(`review-delivery.md`, ruling 7; `design-rulings.md`, R26). The log's name is `events`
(`names.md`, ruling 17; `design-rulings.md`, R26). It is not inside the sealed document, which
is hashed once (31 part 08 § 1.2).

| Kind | When | What the entry records | Ruling |
|---|---|---|---|
| `release` | the clinician releases a blocked deliverable | who, when, the hash of the required reason, and which of the two blocks it was: the check failed, or the check could not run. The reason's text is not in the entry | `review-delivery.md`, rulings 3 and 10; `design-rulings.md`, R107 |
| `delivery` | a delivery after the seal: a released deliverable sent to its declared destinations | ids, times and hashes | `review-delivery.md`, rulings 7 and 11; `names.md`, ruling 17 |
| `copy` | the Copy button, or a manual copy of the whole text (**dropped 2026-12-25,** `design-rulings.md`, R301: every hand selection is a `copy_partial`, and only the Copy button records a `copy`) | who, when, and the hash of the copied text | `review-delivery.md`, rulings 6, 16 and 17; `open-decisions-proposals.md`, E75 |
| `copy_partial` | a manual select-and-copy of part of the text | who, when, and the hash of the selection | `review-delivery.md`, ruling 17 |

`edit` joins the kinds with in-app editing, #1616, in Milestone 41 (`names.md`, ruling 17;
`review-delivery.md`, ruling 8).

- **A copy is an event kind of its own.** `copy` and `copy_partial` are not listed among a
  deliverable's deliveries (`design-rulings.md`, R23).
- **Only the job's owning account may copy a note** (`design-rulings.md`, R37).
- **Each entry is chained by hash.** Each entry holds the hash of the entry before it, and the
  first holds the record's hash (`review-delivery.md`, ruling 7).
- **An entry holds ids, times and hashes, and the account's internal id and its email**
  (`review-delivery.md`, rulings 7 and 13). The email is the readable one of the two. It is the
  clinician's own data.
- **An entry for an account with no email holds the account's id and `null`**
  (`design-rulings.md`, R36).
- **Entries are kept for the life of the record** (`review-delivery.md`, ruling 7).
- **A closed account's email stays in its log entries.** The clinician still stands by those
  records. Either the whole set is deleted with every account detail, or, where records must be
  kept, the contact information stays so that a document can be matched to the person
  responsible for it (`review-delivery.md`, ruling 19).
- **The release reason is free text,** so its text is dropped and its hash is kept
  (`review-delivery.md`, ruling 3).
- **The reason's text is stored with the job's text,** not in the entry and not in the sealed
  record, which is never reopened (§ 9.1). The same sweep removes it, seven days after the
  job. The clock is the job's, in line with R35: a release does not start a new seven days.
  The hash, who and when stay for life in the entry (`design-rulings.md`, R107 and R35).
- **The daily sweep looks again.** For two days after a job's text is dropped it deletes
  the job's text prefix once more, so a reason written while the sweep was already at work
  on that job does not outlive it. The read route also serves no reason once the text is
  dropped (`design-rulings.md`, R880; `../plan-34-release.md`).
- **The job's owning account may read the reason's text** while it exists
  (`design-rulings.md`, R107). Not said by the ruling: the screen that shows it.
- **The clinician is told "until 7 days after the job finished"** in the drafted sentence
  (`design-rulings.md`, R107; `clinician-sentences.md`).
- **A reason that is empty or holds only white space is refused,**
  and it has no length limit of its own until slice 5's plan names a number
  (`open-decisions-proposals.md`, E69). **Not checked:** whether the reason is trimmed before it is hashed.
  **Ruled 2026-12-27** (`design-rulings.md`, R707, R708): a reason's line endings are made
  `\r\n`, its ends are trimmed, and its hash is taken of what is stored; a reason is at
  most 2,000 code points.
- **The hash of a partial copy can be reversed,** since a selection can be one word. It is
  handled as patient data, like every small-value hash (`review-delivery.md`, ruling 17).
- **A copy goes ahead when its recording fails,** with a visible warning, and the page keeps
  trying to record it (`review-delivery.md`, ruling 16).
- **The log shows uses of copy on the page only:** the button, and a manual select-and-copy. A
  screenshot, a printout or retyping cannot be seen (`review-delivery.md`, ruling 16).
- **A released document carries no mark.** The release is shown in the log and History
  (`review-delivery.md`, ruling 12).
- **"Download record" gives the sealed record and its log together**
  (`review-delivery.md`, ruling 18; `package-questions.md`, P45; `design-rulings.md`, R26).
- **Who may read a job is 31's rule, and no ruling changes it.** At 31 a job's rows, their
  retained text and the record's download are served only to the job's own account. Someone
  else's job answers 404, as a job that does not exist does
  (`src/Consultologist.Api/V31/RecordRoutes.cs`). The downloaded record is the canonical
  document built from the rows, and retained text is never in a row (§ 1.1; 31 part 08
  § 1.1). **Ruled:** the log, which is new at 32, is read and downloaded under the
  same rule, and is part of the downloaded record (`design-rulings.md`, R166).
- **To be revisited after the move to XML:** #1615, in Milestone 44
  (`review-delivery.md`, ruling 7).

What a release does to the record:

- **A release is final, and a blocked deliverable in a job that failed cannot be released,**
  so the log holds at most one release for a deliverable and none for a failed job
  (`design-rulings.md`, R42 and R43; part 07 § 6).
- **Only the signed-in user of the job's owning account may release** (`review-delivery.md`,
  ruling 2).
- **A release is possible only while the blocked text exists,** which is seven days. `held` and
  `failed` deliverables have nothing to release (`review-delivery.md`, ruling 11).
- **A release sends the deliverable to its declared destinations at once and enables Copy**
  (`review-delivery.md`, ruling 11). An `emr` or `zip` destination stays recorded as not sent
  (`package-questions.md`, P39). A blocked deliverable in a bundle is sent alone
  (`package-questions.md`, P40), as a plain attachment with no archive
  (`open-decisions-proposals.md`, E73; part 07 § 6.2). E73 covers only the case where a PDF is
  sent: a folder without `pdf`, or an account with no document password, gets the link-only
  message (`design-rulings.md`, R45).
- **The sealed row does not change.** The deliverable's row stays as it was sealed, and the
  release and its deliveries are entries in `events` (`review-delivery.md`, ruling 7).
- **A release does not change how long the text is kept:** seven days from the job, with its
  hash kept (`design-rulings.md`, R35).

**Example.** A fictional job seals with `deliverable.note` blocked by `check.coverage`. Two days
later the clinician releases it and then copies it.

```
the sealed record                     recordHash R
events
  1  release       previous: R        deliverable.note; the check failed; the reason's hash;
                                      the account's id and email; the time
  2  delivery      previous: hash(1)  deliverable.note to email; the hashes of the bytes sent;
                                      the time
  3  copy          previous: hash(2)  deliverable.note; the hash of the copied text;
                                      the account's id and email; the time
```

What a `delivery` entry holds is left to slice 5's plan; "the hashes of the bytes sent" in
entry 2 is not a ruling (`design-rulings.md`, "Left to slice 5's plan").

Seven days after the job the note's text is gone, released or not (`design-rulings.md`, R35).
The reason's text goes in the same sweep: it was written on day two, so it was held for five
days (`design-rulings.md`, R107). Entries 1 to 3 stay, with the reason's hash in entry 1.

**Not ruled, for the log:**

- **The log's storage, its order when two events arrive at once, and its storage version**
  (`review-delivery.md`, "Left to slice 5's plan").
  **Ruled 2026-12-24:** the log has no storage version of its own; it is part of storage 13
  (`design-rulings.md`, R217). Its storage and its order under two events at once are still the
  plan's.
- **An entry's member names, and the bytes an entry's hash is taken over.** **Ruled since**
  (`design-rulings.md`, R284 and R285, below).
- **What a `delivery` entry holds; who hashes a copy and what the Web sends for it; and where
  a copy made while the job is still `delivering` is recorded.** Left to slice 5's plan, the
  owner not objecting (`design-rulings.md`, "Left to slice 5's plan"; part 10, K29, K33b and
  K33c). **Ruled since** for what a `delivery` entry holds (R284, below).
  **Ruled 2026-12-27** (`design-rulings.md`, R749): the message of a failed 32 job is sent
  after the job is finalized and is recorded as a `delivery` entry whose `deliverable` is
  `null` (and whose `account` is `null`, as for every `delivery` entry).
- **What `AccountClosure` does to records today,** to be checked against ruling 19
  (`review-delivery.md`, "Left to slice 5's plan").
  **Read 2026-12-24** (`Auth/AccountClosure.cs`): closing an account deletes every record row
  and record blob of its jobs, which is ruling 19's first case; at 32 the same closure must
  delete the log (`../register-sort.md`, "The 16 checks").

**Ruled 2026-12-25** (`design-rulings.md`, R284 to R287):

- **An entry has seven common members** ("eight" as first written; corrected by `design-rulings.md`, R703) (`number`, `kind`, `atUtc`, `account`, `deliverable`,
  `previousHash`, `hash`) and one struct for each kind, `release`, `delivery` and `copy`, with
  the others `null`. `release.block` is `check_failed` or `check_not_run`. A `delivery` entry
  is one destination, holds the delivery row's members with `bodyHash` and `attachments`, and
  has `account` `null`, since the engine sent it. `copy` and `copy_partial` share
  `copy: { "textHash": … }` (R284).

`atUtc` is in the record's clock form, as every row's clock is (`RecordRows.Clock`, seven fraction
digits; R1035).

```json
{ "number": 1, "kind": "release", "atUtc": "2027-02-03T14:05:11.0000000Z",
  "account": { "id": "a1b2", "email": "clinician@example.org" },
  "deliverable": "deliverable.note",
  "previousHash": "sha256:0f3a", "hash": "sha256:91c2",
  "release": { "block": "check_failed", "check": "check.coverage", "reasonHash": "sha256:7d10" },
  "delivery": null, "copy": null }
```

```json
{ "number": 2, "kind": "delivery", "atUtc": "2027-02-03T14:05:13.0000000Z", "account": null,
  "deliverable": "deliverable.note", "previousHash": "sha256:91c2", "hash": "sha256:c44e",
  "release": null,
  "delivery": { "kind": "email", "result": "sent", "reason": null,
                "attempts": [ { "atUtc": "2027-02-03T14:05:13.0000000Z", "outcome": "sent", "error": null } ],
                "bodyHash": "sha256:5be1", "attachments": [ { "name": "note.pdf", "hash": "sha256:a902" } ] },
  "copy": null }
```

- **An entry's `hash` covers the entry in the record's canonical form,** without its own
  `hash` member and with `previousHash` (R285). Not read: the canonical form's definition.
- **Each entry is one row in the record's table, keyed by its number.** A writer inserts the
  next number; if another writer took it, the table refuses the insert, and the writer reads
  again and retries. So the order is the order of the writes, and no lock is written.
  `GET ConsultGenerationJobs/{jobId}/Events` serves the entries (R286). **Amended 2026-12-27**
  (`design-rulings.md`, R702): the route is `ConsultGenerationJobs/{jobId}/RecordEvents`;
  `…/Events` is the progress stream's.
- **Ruled 2026-12-27** (`design-rulings.md`, R908): an account that was allowed to release
  and is not verified now may heal that release by reading the log; release instances are
  purged in the sweep's second look (R880); a broken chain has its own code at the copy
  door, and the page stops on it (`../plan-33-events-log-and-copy.md`,
  `../plan-34-release.md`, `../plan-35-release-and-log-screens.md`). **Narrowed the same
  day** (R917): a job's release instances are purged only where every kind of that release
  has its `delivery` entry. A release whose document went out and whose entry could never
  be written (R879) keeps its instances until closure, so the log never says `failed` for
  it because of the purge. **Ruled 2026-12-28** (R932 to R935; part 07 § 6.2 has the send's rules): a release instance in which a send was accepted never ends failed; the door reads the kinds first; "scheduled again" is a failed orchestration; the log's read carries `no-store` from `../plan-33-events-log-and-copy.md`'s shell; and the copy stops retrying on a record that cannot be sealed. **Ruled 2026-12-28 (R964):** a `failed` entry's `reason` is never `null`; the entry written when a release's tries are spent carries the word `tries_spent`, beside `text_deleted`.
- **"Download record" gives a zip of two files:** `record.json`, the sealed bytes unchanged,
  and `events.json` (R287). The sealed bytes still hash to `recordHash` with any SHA-256 tool.

## 10. The rerun comparison

Up to version 30 a rerun was compared with its source job. At 31 nothing is compared. 32
restores the comparison, built on `expect.reproducible` (`producers.md`, round 7; #1596).

### 10.1 What makes a job a rerun

- **A job is a rerun only when the clinician starts it as a rerun of one named earlier job of
  their own account** (`package-questions.md`, P26).
- **The engine never searches for a match** (`package-questions.md`, P26).
- **No job is compared across accounts** (`package-questions.md`, P26).
- **When the earlier inputs are gone, the clinician gives them again and names the job.** The
  engine checks the package version and the input hash, and reports `cannot_compare` if they
  differ (`package-questions.md`, P26). So a comparison does not need the engine to have held
  the inputs (`producers.md`, round 7).
  **Ruled 2026-12-24:** a rerun's replayed inputs are recorded as 31 records them: `typed`, or
  `previous_run` where the source held one. The header's `rerunOfJobId` names the earlier job,
  and no origin `rerun` exists (`design-rulings.md`, R212, which withdraws R207). Read in 31:
  a rerun of a 31 job records its inputs as `typed` and writes `rerun` only on a lineage link.

### 10.2 The outcome

- **The outcome is an enum:** `matches`, `differs` or `cannot_compare`, for each compared node
  or leaf (`producers.md`, round 11; `names.md`, ruling 16).
- **`cannot_compare` has a `reason` enum beside it** (`producers.md`, round 11).
- **`null` is reserved for "not a rerun"** (`producers.md`, round 11).
- **The job's overall verdict is derived from its nodes' outcomes** (`producers.md`, round 11).
- **Why not a boolean:** `null` already means "not computed", and "cannot be compared" needs a
  reason (`producers.md`, round 11).

The reasons for `cannot_compare` that the rulings give:

| Reason | Ruling |
|---|---|
| a different package version, or a different input hash | `package-questions.md`, P26; `producers.md`, round 7 |
| a different engine version | `producers.md`, rounds 7 and 11 |
| different reads: what the node read is not the same | `producers.md`, round 11 |
| a profile that changed between the two jobs, for the nodes that read it | `producers.md`, round 11 |
| an extraction under a new service version (`service_version`) | `design-rulings.md`, R155; § 10.3 |

Two reasons round 11 listed have fallen away: "the earlier value gone after seven days" and "a
number or date leaf with no hash of its own". The whole-output hash stays for life, and a
claimed number or date leaf has its own hash (`patient-data.md`, rulings 6 and 7). A third,
"an agent whose definition does not pin enough to repeat", was removed by round 11 itself: under
it the mark would never be checked while the agents run on the stand-in
(`producers.md`, round 11).

### 10.3 What is compared

- **One rule for every kind: a node is compared only when what it read is the same** and the
  engine version is the same. For an agent that means the same sent text
  (`producers.md`, round 11). **Ruled 2026-12-27** (R852): an agent row's output is compared
  only when its `inputHash` is equal on both sides. A prompt that differs, by the date it
  places for example, gives "cannot compare", as R696 has it for a computed row.
- **Only the value the node finally accepted is compared.** Retries are recorded and not
  compared, and the same seed is used on every attempt (`producers.md`, round 11).
- **A value that depends on run facts is compared on its run-neutral hash**
  (`producers.md`, round 11; 31 part 08 § 8.2).
  **Corrected 2026-12-26** (`design-rulings.md`, R696): this holds for an agent's and a
  rendered row (**for a rendered row only, since R852:** an agent row is compared on equal
  `inputHash` alone, as the first bullet says). For a `computed` or check row the run-neutral hash is of its input, not of an
  output (the provenance contract, § 7.10), so such a row is compared only when its run facts
  were equal, and is `cannot_compare` otherwise.
- **On an object format the comparison is leaf by leaf,** using each claimed leaf's kept value
  or its own hash (§ 7.3), so a rerun says which leaf differed, after seven days too
  (`producers.md`, round 7; `patient-data.md`, ruling 7).
- **`expect.reproducible` is an expectation, and the comparison is the evidence.** `true` means
  a difference is a fault. `false` means a difference is expected and proves nothing
  (`producers.md`, "`reproducible`" and round 11).
- **Beside the outcome the engine shows whether the model is open or closed weight and what was
  pinned** (`producers.md`, round 11).
- **A `retrieve` node fails its expectation only when the arguments and the edition are both the
  same and the reply differs.** The same arguments with a new edition is recorded as a change of
  edition (`producers.md`, round 4). **Since R224 and R232** this cannot arise in a comparison:
  a rerun runs the earlier job's package version, which fixes the edition, and the reason
  `edition` is dropped (`design-rulings.md`, R232).
- **An extraction is compared like with like:** a difference under the same converter and
  service version is a fault, and under a new service version it is an expected change
  (`producers.md`, "`reproducible`").
- **Rows are matched by key,** so a renamed node breaks the match; a node's history across
  renames is #1594, outside 32 (`quick-rulings.md`, #1594; `SESSION-LOG.md`, line 1087).

**Example.** A fictional rerun of a job of the same account, same package version, same input
hash, same engine version. The account's signature block changed between the two jobs.

| Node or leaf | `expect.reproducible` | Outcome |
|---|---|---|
| `node.visit_kind_check`, leaf `kind` | `true` | `matches`: the kept value is `follow_up` in both |
| `node.urgency`, leaf `weeks_until_review` | `true` | `differs`: the leaf's own hash is not the same |
| `node.note`, a `rendered` node that reads `node.urgency` | `true` | `cannot_compare`: different reads |
| `node.closing_block`, a `rendered` node whose value carries profile text | `true` | `cannot_compare`: the profile changed |

**Ruled on 2026-12-23** (`design-rulings.md`, R155 to R159):

- **The `reason` enum has six values:** `package_version`, `input_hash`, `engine_version`,
  `reads`, `profile` and `service_version`, the last an extraction under a new service
  version (§ 10.3). R155 gave a seventh, `edition`, for a `retrieve` whose edition changed;
  R232 dropped it, since two compared jobs share a package version and so an edition, and a
  job on a retired edition never starts (`design-rulings.md`, R155, R224 and R232). The row
  still records the edition it used.
- **Outcomes are stored on each row of the new job,** written when the node finishes, so the
  seal covers them. The earlier job's hashes are kept for life and are read then.
- **The job's verdict** is `differs` if any counted node differs; otherwise `cannot_compare`
  if any counted node could not be compared; otherwise `matches`. It is `null` when the job
  is not a rerun.
- **A node or leaf whose `expect.reproducible` is `false` gets an outcome,** recorded and
  shown, and it never counts in the verdict.
- **The member naming the earlier job is `rerunOfJobId`,** in the start request and the
  record's header. The clinician's door is Create's; its screen is Milestone 41's work.

In the example above, the verdict is `differs`, because of `node.urgency`.

**Ruled 2026-12-26 and 2026-12-27** (`design-rulings.md`, R684 to R687, R691, R693, R697,
R904 to R906; `../plan-32-rerun-comparison.md`):

- **A row in the same not-run state on both sides is `matches`** when status, skip reason
  and "not needed by" are equal, and `cannot_compare` when they differ (R684).
- **A `rendered` row's `inputHash` at 32 is a hash of what it read:** the template's body
  and its substitutions (R685). The hash of a read is left out only for a marker spot; a
  text spot hashes the read node's run-neutral text, and every other read is hashed, a
  run-dependent value an agent produced included (R905). So a rendered row whose upstream
  text differs by the day is `cannot_compare`, not `differs`.
- **The job response carries the number of rows counted,** and a counted row the source had
  and the rerun lacks makes the verdict `cannot_compare` (R686).
- **A rerun that names a job of storage 12 or below is refused with a sentence** (R687).
- **Extraction rows are compared before the job-level test on the inputs' hash,** and an
  agent row can get the reason `profile` (R691). An extraction row gets an outcome and is
  never counted (R906).
- **Ruled 2026-12-27** (`design-rulings.md`, R924, R930): a start that names an earlier
  job takes any finished source, where the Rerun door takes a completed one; a rerun
  sealed without its comparison has `missing: null`. **Ruled 2026-12-28** (R957, R958): a read made only for the comparison that fails, fails the job as any row write does, and the start's comparison activity never answers `null` for a failed read; a source with no rows is an answer, `missing` is 0, and only a thrown error is unreadable.
- **The verdict is stamped at the seal,** so it is in the sealed record's header and in the
  job response (R693). The seal never fails for the comparison: where the source's rows or
  the compiled plan cannot be read, it seals with `cannot_compare` and logs the job id, so
  the seven-day sweep is never held by a comparison (R904).
- **A rerun that failed or was cancelled has the verdict `cannot_compare`** (R697).

**Not ruled, for the comparison:**

- **The seed's value and who sets it** (`producers.md`, round 11, "Left to the plan").
  **Ruled 2026-12-24:** no definition sets a seed in Milestone 40; its value and who sets it go
  to Milestone 43 (`design-rulings.md`, R186).
- **History's line for the comparison's context** (`producers.md`, round 11, "Left to the
  plan").

**Not measured or checked:** which open-weight models will be used and how repeatable each is.
Every measurement used the closed-weight stand-in, on which 32 goes to production
(`package-questions.md`, P29). A hosted model cannot promise the same output, read in
Microsoft's documentation (`producers.md`, round 11, "Facts found first"). Hardware is not
pinned; a difference caused by it cannot be told from a fault (`producers.md`, round 11).

## 11. What History shows in Milestone 40

**Ruled 2027-01-02 (R1032):** R959 covers the Create page's run rail too. For a 32 job it
shows today's words through the Web's values map, and `Shared/Create31/RunView31.razor` reads
`title` and then `label` for its heading (`../plan-30-record-names.md`).

**The History work in Milestone 40 is the smallest:** the Release button, Copy, the log and the
hashes (`design-rulings.md`, R25; `review-delivery.md`, ruling 9).

| Built in Milestone 40 | Ruling |
|---|---|
| a Release button with its required reason, on a blocked deliverable | `review-delivery.md`, ruling 9 |
| the Copy button calling the Api, with a warning when a copy could not be recorded | `review-delivery.md`, rulings 9 and 16 |
| the log of events, with each release, and that the check did not run when that was the block | `review-delivery.md`, rulings 9, 10 and 12 |
| the hashes of the stages | `review-delivery.md`, ruling 15 |
| "not placed" for an unplaced part or snippet, and a macro placement's number: two one-line changes, made because History would otherwise say something false | `design-rulings.md`, R662; `../plan-28-numbered-placements.md` |
| the lines the views need to read a record under both sets of names: the four views R692 names and `RecordView31`'s line | `design-rulings.md`, R671, R692, R907; `../plan-30-record-names.md` |
| "Verify: not checked" for a record the page cannot check, a draft for the sitting | `design-rulings.md`, R911; `../plan-42-picker-check-and-notes.md` |

**What other rounds said History would show waits for Milestone 41,** and is in the downloaded
record meanwhile (`design-rulings.md`, R25).

| Waits for Milestone 41 | Ruling |
|---|---|
| each leaf's class and `kept` flag, read-only, and a claimed leaf as claimed | `producers.md`, round 7; `patient-data.md`, ruling 10 |
| each group of a per-leaf record as its own line, with its answer and reason | `producers.md`, round 8 |
| the `extracted` producer on an input | `producers.md`, round 1 |
| each row's format, without the package | `input-kinds.md`, § Text formats |
| `alwaysRun`, and a generated classifier like any node | `gates.md`, rulings 10 and 15 |
| item names by `title` or by position | `names.md`, H16 |
| the value of a marked number or date after the week | `patient-data.md`, ruling 7 |

- **Also waiting for Milestone 41:** a "check this file" page, in-app editing, the Editor's
  marks and every other screen (`review-delivery.md`, rulings 8, 9 and 15; `producers.md`,
  round 7).
- **Built in area 19** (`design-rulings.md`, R788 to R791, R796, R797): the previous-run
  picker lists a deliverable released by hand in the same words as one released by its
  checks, and for a run whose log cannot be read it lists the check-released ones and says
  so; the browser's record check uses 32's own replay and hashing for a 32 job, and says it
  cannot check a record of any version but 31 and 32 (R801); the three notes that said 31
  follow what the engine admits (R800); expanding a run in the picker reads its log and so
  can schedule a send a release still owes (R799). Where the log read fails and no row is
  released, the picker draws only the log's line (R911). A log that was read is not read again until Create is opened again (R868, as R929 reads it). A 32 rerun's verdict line and a Rerun button that knows
  a file was dropped wait for Milestone 41.
- **History keeps opening records of every version** (`triage.md`, "Moved to Milestone 41").
- **Not ruled:** how History orders and draws rows of the new kinds. 31's History orders
  sections by kind, and both it and the diagram need rows for `detect` and `retrieve`
  (`reconciliation.md`, point 24).

## 12. `resolve.json` and `lock.json`

Both stay evidence written at publish, never authored, and the record pins their hashes
(31 part 07 § 1; 31 part 08 § 3). This section gives only what the rulings change.

### 12.1 Names and groups

- **`resolve.json` mirrors the groups of the authored files** (`names.md`, H1): `expect`,
  `dependsOn`, `prompt`, `stop`, `body`, `entry`, `source`, `delivery` and the rest of part 01.
- **The compiled `ret` and `nodes` become `returnsKey` and `children`** (`names.md`, ruling 6).
  At 31 these are the derived members that hold the returned node's rooted key and the
  children's rooted keys (31 part 07 § 2.5). The authored `body: { nodes, returns }` is carried
  as written.
- **`requires.features` values are renamed.** Three of 31's five hyphenated values are
  `features` values: `macro-markers`, `run-spots` and `check-loops` (31 part 07 § 3.1). They
  follow the case rule; their new spellings are left to slice 6's plan
  (`names.md`, ruling 24 and "Left to slice 6's plan").
  **Ruled 2026-12-24:** `macro_markers`, `run_spots` and `check_loops` (`design-rulings.md`,
  R195).
- **`requires.spec` is 32** (`plan-01-scaffold.md`, Task 1).

### 12.2 New members

| In `resolve.json` | What it holds | Ruling |
|---|---|---|
| `generatedFrom`, on a node entry | `null`, or `{ "macro": "<name>" }` on a classifier that publish generated from a macro | `names.md`, ruling 14; `gates.md`, ruling 15 |
| each leaf's labels, on each node's entry | its class (`exact` or `open`), its `kept` flag, and `keptBecause` | `producers.md`, round 7; `patient-data.md`, ruling 10 |
| `keptBecause` | `closed_type` (kept by its type) or `author_claim` (the author's mark) | `names.md`, ruling 15 |
| the placement list | every placement of every node with its number and its source chain | `placements.md`, "Numbers" |
| a classifier's question | its template and its reads | `producers.md`, round 8 |
| `alwaysRun` | shown as written: `null`, or `{ "reason": "…" }` with the reason one string | `gates.md`, ruling 10; `open-decisions-proposals.md`, E39 |
| `requires.kinds` | gains `detect` and `retrieve` | `producers.md`, decided 2026-12-06 |
| `requires.detectors`, `requires.services` | shaped like `requires.agents`: name to exact version, `{}` for none | `producers.md`, decided 2026-12-06 |
| `requires.operations` | lists `first` and `last` when used, and `transcript_text` when used; `missing_some` is standard JSON Logic and is not listed. `pair` and `join` are not operations of 32 and are never listed | `producers.md`, decided 2026-12-06; `open-decisions-proposals.md`, E10 and E22; `design-rulings.md`, R116; part 03 § 4.7 |

- **The leaf labels are written only in `resolve.json`.** The record does not store them
  (`producers.md`, round 7). The member is named `leaves` in round 7, and "the name is the
  plan's". Round 8 says the per-leaf shape "nests as the format nests … in `resolve.json`'s
  `leaves` as well".
- **A list is one leaf in `leaves` too.** Nothing inside a list is named there: the findings
  format has the leaf `findings` and no `findings[].certainty`. This follows R2 and R34, which
  are later than round 7 (`design-rulings.md`, R119; § 7.3; part 04 § 8.1).
- **A generated `judgement` classifier has three leaves:** `answer`, `reason` and `evidence`
  (`design-rulings.md`, R119).
- **`pair` and `join` leave 32,** so `requires.operations` never lists them. Pairing stays
  refused, as at 31. R95, which listed them, falls with this; R90 to R97 are kept as the
  starting design for Milestone 44 (`design-rulings.md`, R116).
- **One version of each name in `requires`,** for agents, detectors and services
  (`producers.md`, round 5).
- **The placement numbers are visible here because here they are always true.** The source
  files hold none (`placements.md`, "Numbers").
- **A generated node is written only in `resolve.json`,** never in the source
  (`gates.md`, ruling 15).

**Example.** A fragment of the entry of a classifier that publish generated for the macro
`follow_up_advice` in `node.draft_plan`. Only members named by a ruling are shown, with round
7's `leaves` under its working name; the entry's key is not ruled.

```json
{
  "generatedFrom": { "macro": "follow_up_advice" },
  "leaves": {
    "answer": { "class": "exact", "kept": true, "keptBecause": "closed_type" },
    "reason": { "class": "open", "kept": false, "keptBecause": null },
    "evidence": { "class": "open", "kept": false, "keptBecause": null }
  }
}
```

`evidence` is a list of quotes, and it is one leaf (`design-rulings.md`, R119). A list of
objects is not kept (`design-rulings.md`, R34). **Ruled:** a list of objects is `open` when any
member of its element is open, and `exact` only when every member is exact
(`design-rulings.md`, R167).

A `for` node's entry, the same way:

```json
{
  "body": { "nodes": ["draft"], "returns": "node.sections.draft" },
  "children": ["node.sections.draft"],
  "returnsKey": "node.sections.draft"
}
```

### 12.3 Removed members

- **`via` is dropped from `resolve.json` and `lock.json`.** It recorded which route found a
  binding, and there is one route now: the node's `using`. The reserved value `"producer"` goes
  with it (`producers.md`, round 10).
- **No `semantics` block is added** (`quick-rulings.md`, #1455).
- **A function's inner edges are not added to `graph`** (`quick-rulings.md`, #1527).

### 12.4 What `lock.json` pins

> **Read with R277 (2026-12-25).** "Pins" in this section means "fixed at publish by the two
> documents together". The exact version of each agent, detector, service and model is written
> in `resolve.json`'s `requires`; `lock.json` holds `resolve.json`'s hash and the release tag
> of each catalogue, as at 31, and has no version for a single entry. The list below was
> written before R277 and reads as if `lock.json` held each version itself; where the two
> differ, R277 stands. The four catalogue files `agents.json`, `detectors.json`,
> `services.json` and `models.json` sit in `agents/v32/` of one repository and so under one
> tag, `agents@…`; `keywords.json` is the format registry's and falls under
> `package-format@…` (part 01 §§ 1.2 and 1.3). No ruling states the two tags in words.

- **The template dialect's version and the keyword registry.** The dialect has a version of
  its own at 32, and `keywords.json` is versioned with the spec and pinned here
  (`design-rulings.md`, R148 and R151; part 06 § 2; part 01 § 1.3).
- **The version of each agent and detector a node names with `using`.** `using` holds only the
  name (`producers.md`, round 11). The version pinned is the one the catalogue's `current` map
  names at publish (`design-rulings.md`, R71).
- **The model entry's version** for each agent and detector. A published package version keeps
  the model it was published with (`producers.md`, round 11). A detector's entry carries no
  model version of its own, so this pin is the only one for its model
  (`design-rulings.md`, R73).
- **A service's edition,** through its catalogue entry's version. A published package keeps the
  edition it was published with (`package-questions.md`, P24).
- **The registry file of keywords that may sit beside a `$ref`** (`input-kinds.md`, § Text
  formats).
- **The locales' data files in the contract** (`input-kinds.md`, § The locale; R424: the engine
  builds its culture from them, not from the machine's ICU).
- **The version of `transcript_text`,** `1.0.0`. It is a custom operation, so it has a version
  and is pinned as 31's custom operations are (`open-decisions-proposals.md`, E10; 31 part 03 § 5.2).
- **A job is refused at its start when the deployment serves another model version than the
  package pinned,** with a sentence saying the package must be published again
  (`package-questions.md`, P25).
- **A catalogue entry's own retry numbers are pinned with the entry's version,** so they reach
  a package when it is published again (`names.md`, G25).

**Ruled 2026-12-25, all six points below** (`design-rulings.md`, R277, R278, R282, R187 and R279; the
block after this list). They were not ruled when the list was written:

- **What `lock.json` and `resolve.json` show for a model:** "a `models` list beside `agents`" is
  left to the plan (`producers.md`, round 11, "Left to the plan").
- **What becomes of `resolve.json`'s `bindings` member** now that `bindings.json` is removed.
  Round 3 renamed its `agentName` and `agentVersion` to `{ name, version }`; round 10 then
  dropped `via` and removed the file it mirrors, and says nothing of the member.
- **The shape of the placement list** (`placements.md`, "Left to the plan"), and how
  `resolve.json` shows the marker sentence (`macros-round.md`, "Left to that plan").
- **The name and exact shape of `leaves`,** and where `keptBecause` sits on a leaf that is not
  kept.
- **The id and key of a generated classifier's entry** (`gates.md`, ruling 15).
- **`documentVersion` of each document at 32,** and the new entries of the closed
  `resolve.schema.json` (`reconciliation.md`, point 5; `producers.md`, round 5, "Left for the
  plan").

**Ruled 2026-12-25** (`design-rulings.md`, R277 to R280, R282):

- **`requires.models` is shaped like `requires.agents`:** a name to its exact version, `{}` for
  none. **`bindings` leaves `resolve.json`,** since each node's entry carries its `using`.
  `lock.json` keeps 31's shape and pins the catalogues by release. `documentVersion` is 2 in
  both documents (R277).

```json
"requires": {
  "spec": "32",
  "agents": { "draft_note": 3 },
  "detectors": { "health_text": 1 },
  "services": { "snomed_search": 2 },
  "models": { "drafting_model": 2, "health_text_model": 1 }
}
```

- **`keptBecause` is always written on a leaf,** and is `null` on a leaf that is not kept (R278).
- **`requires.features` at 32** holds 31's five with R195's spellings and four new values:
  `file_inputs` (an input that takes a file), `extraction` (an input with `source.extract`),
  `macro_classifiers` (a macro with a `classifier`) and `always_run` (a node with `alwaysRun`)
  (R279). Not read: every part for a fifth.
- **The stand-in is one model entry, `standin_model`,** closed weight, written in R75's shape
  with `weights.open` `false` and the other weight and software members `null`, and named by
  all five agents (R280). `identity.version` is the model version the deployment shows in
  Azure, read once when the catalogue is written; a change of it is a new version of the entry
  (R297). The service's reply gives only the name `gpt-5.6-sol`.
- **A node's `placements` list** keeps 31's entry and gains `number`, counted from 1 for each
  site in the node; `within` is the whole chain, a list of `{ site, number }`, outermost
  first, and `[]` for the body. Entries are in template order (R282).

```json
"placements": [
  { "site": "macro.follow_up_advice", "number": 1, "within": [], "if": null, "plainConverts": [], "form": "block" },
  { "site": "part.short_visit", "number": 1, "within": [],
    "if": { "===": [ { "var": "input.visit_kind.value" }, "short" ] }, "plainConverts": [], "form": null },
  { "site": "macro.follow_up_advice", "number": 2,
    "within": [ { "site": "part.short_visit", "number": 1 } ], "if": null, "plainConverts": [], "form": "block" }
]
```

Corrected 2026-12-26: the example first listed the part, then the macro's first placement in
the body, then its second inside the part. No depth-first reading of a body gives that list:
a macro met inside the part is met before anything the body places after the part. The body
here places the macro and then the part, as part 06 § 9's example does.

## 13. What applies to 32 jobs only

| Thing | 32 jobs | 31 jobs and older | Ruling |
|---|---|---|---|
| the recorded copy, the `events` log and release | yes | no: a 31 job's Copy stays unrecorded | `package-questions.md`, P38 |
| snake_case values in the record | yes | records stay as they are | `names.md`, G21 |
| kept leaves, per-leaf hashes, the rerun comparison | yes | no; a 31 job's rerun verdict is `null` | `producers.md`, rounds 7 and 11 |
| macro rows for each placement, `skipReason`, the extraction row | yes | no | §§ 4 to 6 |
| the reply's hash no longer logged by the shared model caller | yes | yes: the change is in shared code | `patient-data.md`, ruling 14 |
| no hash in the engine's own three log lines (attempt, row, render) | yes | no: the lines are in frozen code and stay. **Condition: no real patient data is processed while a job below 32 can still start** | `design-rulings.md`, R683 |
| the prompt's hash no longer sent to telemetry | yes | no: R108 names a 32 job only | `design-rulings.md`, R108 |
| sent messages no longer saved to Sent Items | yes | yes: the change is in shared code | `review-delivery.md`, ruling 5 |
| `Cache-Control: no-store` on the job, rows, record and log answers, the events stream and the record's zip | yes | yes, where the header is set in shared code (the job answer, the shell over rows and record, the stream); the log and the zip are 32's alone. **Since 2026-12-27:** the recorded copy and the release, in the same shared shell, carry the header too (`../plan-42-picker-check-and-notes.md`'s own addition); and the stream's refusal of an account that may not use the app is a plain 403 in place of `ForbidResult`, which reaches 31's jobs too (R912) | `design-rulings.md`, R794, R798, R912 **Since 2026-12-28 (R935):** the log's read carries the header from `../plan-33-events-log-and-copy.md`'s own shell, before `plan-42` |
| the events stream's success answer | .NET's own `no-cache,no-store`, already; only the stream's refusals gain the header | the same | `design-rulings.md`, R866, correcting R798 |
| the job id in a PDF's footer | yes | yes: PDFs are made in shared code | `review-delivery.md`, ruling 14; `open-decisions-proposals.md`, E68 |

Until ruling 5 is built, the service mailbox keeps every sent message with its attachments,
past the seven-day rule. **Since 2026-12-23** the mailbox's one-day tag covers Sent Items
too, and nothing replaces it for tracing: the owner says nobody used it for that
(`design-rulings.md`, R121, R122 and R128).

**The intake mailbox is outside the record, and holds patient text too.** Every message that
comes in stays there with its body and attachments, accepted or refused. Since 2026-12-23 the
mailbox's retention policy keeps every folder for one to eight days, Sent Items among them
(`docs/CONFIGURATION.md`): a one-day tag, applied by Exchange about once in seven days, with
deletion final. It was 30 days. The owner did it, with no engine work. It covers refused
messages too, and it is about the product as it runs today, not only 32 jobs
(`design-rulings.md`, R101, R121 and R122). The mailbox was read by the owner, not the agent.

## 14. Changes from 31

| Where | 31 | 32 | Ruling |
|---|---|---|---|
| Storage | storage 12 | storage 13, the one new version, changed in place on dev | `package-questions.md`, P37; `names.md`, G21; `design-rulings.md`, R27 |
| Values | some hyphenated (`server-error`, `previous-run`) | snake_case (`server_error`, `previous_run`) | `names.md`, G21 |
| Line endings in hashed text | `\n` | `\r\n`; a prompt is sent with `\n` | `quick-rulings.md`, #1465 |
| A form-filled input's origin | `typed` | `form_response`, with the form's and the response's ids | `package-questions.md`, P36 |
| An input's header entry | no default flag | a flag for a value equal to the default, written only for an input whose value is itself kept for life; a note that the email door applied the default | `input-kinds.md`; `package-questions.md`, P10; `design-rulings.md`, R109 |
| Extraction | steps listed in the header (`converter`, `parser`, `ocr`) | a row of its own, `producer: "extracted"`, with confidence, counts and the count of differing characters | `input-kinds.md`; `producers.md`, round 1; `package-questions.md`, P22 |
| A row's format | hashes only; a name on a deliverable row | `format` as written, on every row that has one | `input-kinds.md`, § Text formats |
| `producer` on a row | `generated`, `computed` | also `quoted`, `detected`, `retrieved`, `extracted` | `producers.md`, rounds 1 to 4 and 10 |
| A row's `kind` | eight kinds | also `detect`, `retrieve` | `producers.md`, rounds 3 and 4 |
| What answered an agent node | the agent's name, version and binding | also the model entry's name and version, the service's report, the declared mark; `binding` leaves the row (R176) | `producers.md`, rounds 10 and 11 |
| Retry numbers | in the header's `limits` only | also on each node's row, as in force | `names.md`, G26 |
| Failure kinds | ten | `redirected` added for `detect` and `retrieve`; a 3xx on an `agent` call still has no kind | `producers.md`, round 4; `open-decisions-proposals.md`, E35 |
| A skipped node | `stateReason` and its decision | also `skipReason` (`own_if`, `not_needed`, `nothing_to_run`) and `notNeededBy` | `gates.md`, ruling 11; `names.md`, ruling 13; `design-rulings.md`, R175 |
| A macro row's id | `<row key>/macro:<macro id>`, one row for each macro | `<row key>/macro:<macro id>:<n>`, one row for each placement, unplaced ones included | `placements.md`, "The record" |
| An item's name | kept only when drawn from package text; else dropped after seven days | always package text or a position; always kept | `names.md`, H30 |
| A read site's loops | the nearest `for` | the full chain of `for`s | `quick-rulings.md`, #1550 |
| A quoted node | none | an evidence entry for each quote | `producers.md`, round 2 |
| A model's reply | whole-output hash kept; every value dropped after seven days | kept leaves kept for life; a per-leaf entry for each claimed leaf | `producers.md`, round 7; `patient-data.md` |
| A number or date leaf | dropped after seven days | dropped unless marked `"x-patientData": false`; its own hash when claimed | `patient-data.md`, rulings 4 and 7 |
| A list leaf | dropped after seven days | kept for life only when its elements are a closed type; a list of objects or text is dropped, with its hash kept | `design-rulings.md`, R34 |
| An input's values | dropped after seven days | kept leaves stay for life | `patient-data.md`, ruling 8 |
| Telemetry | the length and SHA-256 of every prompt and every reply | the reply's hash is no longer logged; for a 32 job the prompt's hash is not sent either, only its length | `patient-data.md`, ruling 14; `design-rulings.md`, R108 |
| A check's `message` | kept for life (`failWith` sentences) | kept for life, as an exception to the leaf rule; publish refuses one built from data. Read 2026-12-25: 31 does not refuse it, so the refusal is new at 32. Corrected 2026-12-27: the row keeps the rule's literal `failWith`, never the value's `message` (R746) | `design-rulings.md`, R106, R237 and R746 |
| A value sent to an outside service | no `detect` or `retrieve` node | in the request's body only; nothing from a job is written in an address | `design-rulings.md`, R104 |
| What an outside service keeps | not stated | each service sent patient text must be known to keep it no longer than it needs to answer; up to 24 hours is acceptable when the engine sets `loggingOptOut`, deletes each result once read, and logs a failed delete | `design-rulings.md`, R105 and R160 |
| The release reason's text | no release | stored with the job's text, removed seven days after the job, readable by the job's owning account | `design-rulings.md`, R107 |
| A blocked deliverable | never delivered; "a later release" left to Milestone 40 | releasable by the clinician; the release is an `events` entry | `review-delivery.md`, ruling 3 |
| Delivered bytes | not hashed | the bytes sent are hashed (each attachment and the message body); the plain-text form is not, in Milestone 40 (R188) | `review-delivery.md`, ruling 4 |
| After the seal | nothing is recorded | `events`, a log beside the sealed record: `release`, `delivery`, `copy`, `copy_partial`, chained by hash | `review-delivery.md`, ruling 7; `names.md`, ruling 17; `design-rulings.md`, R26 |
| Copy | in the browser only, unrecorded | recorded through the Api as an event kind of its own, not among a deliverable's deliveries; only the job's owning account may copy | `review-delivery.md`, ruling 6; `design-rulings.md`, R23 and R37 |
| Download record | the sealed record | the sealed record and its log | `package-questions.md`, P45; `design-rulings.md`, R26 |
| A rerun | not compared; the verdict is `null` | `matches`, `differs` or `cannot_compare` for each node or leaf | `producers.md`, rounds 7 and 11; `package-questions.md`, P26 |
| `resolve.json` | derived `ret`, `nodes` | `returnsKey`, `children` | `names.md`, ruling 6 |
| `resolve.json` | none | `generatedFrom`, the leaf labels with `keptBecause` (a list is one leaf there), the placement list | `names.md`, rulings 14 and 15; `placements.md`; `design-rulings.md`, R119 |
| `resolve.json`, `lock.json` | `via` on a binding | dropped | `producers.md`, round 10 |
| `requires` | `kinds`, `agents`, hyphenated `features` | also `detect`, `retrieve`, `detectors`, `services`; `features` renamed; `operations` also lists `first`, `last` and `transcript_text` when used. Pairing stays refused, as at 31 | `producers.md`, decided 2026-12-06; `names.md`, ruling 24; `design-rulings.md`, R116 |
| `lock.json` | the agents catalogue's version | also each agent's, detector's and model entry's version, and a service's edition | `producers.md`, round 11; `package-questions.md`, P24 |

## 15. Not ruled, and left to the plans

### 15.1 Gaps

1. **Ruled:** `label` is `title` on node, check and deliverable rows; the flags are `dependsOn`
   wherever the record has them, with only the keys that place had (`{ model, run, profile }` on
   a row, `{ model, run }` on a decision, `{ run }` on a renderer sub-row); a `for` row writes
   `parallel` as the one integer and drops `maxParallel` and `itemLabel`; deliverable and
   delivery rows keep 31's other member names (`design-rulings.md`, R173 and R174). The
   spelling of the record's values is ruled too (item 3; `design-rulings.md`, R195).
2. **The provenance contract's changes** (§ 1.2).
   **Ruled 2026-12-24:** `design-rulings.md`, R203.
3. **The full list of the record's values that change spelling** (§ 2), left to slice 6's plan.
   **Ruled 2026-12-24:** `design-rulings.md`, R195; § 2.
4. **Ruled:** the origins `file`, `email_body` and `document`; `kind` and `extractor` leave the
   input entry (`design-rulings.md`, R180 and R181; § 3.2).
5. **Ruled:** `equalsDefault`, written only for an input whose value is itself kept for life,
   and the origin `default` for a default the email door applied (`design-rulings.md`, R109 and
   R180; § 3.3).
6. **Ruled:** the extraction row's key, section and members (`design-rulings.md`, R181; § 4).
   Left to the plan: the values of `pages[].read`, the new limits' names, the name of the text's
   hash.
   **Ruled 2026-12-24:** a page's `read` is `text_layer` or `ocr`, and a DOCX writes `"pages":
   []`; the text's hash is `textHash`; the limits are named (`design-rulings.md`, R205 and
   R206).
7. **Ruled:** a flow node's row writes `format`, and carries the two hashes
   (`design-rulings.md`, R174 and R213; § 5.1).
8. **Ruled:** `binding` leaves the row; `model` and `service` are named (`design-rulings.md`,
   R176 and R177; § 5.2).
9. **Ruled:** a `detect` or `retrieve` node's arguments are `arguments: [{ param, hash }]`
   (`design-rulings.md`, R178; § 5.2).
10. **Ruled:** the row's `limits` and `empty` members (`design-rulings.md`, R177; § 5.3); and
    `detect` and `retrieve` calls count against the job's one limit of 500 calls, and the
    limit's new name is `jobCalls` (`design-rulings.md`, R52 and R206).
11. **Ruled:** the shape of `notNeededBy`, `null` on a row that was not skipped, the third value
    `nothing_to_run`, and the sites `needed` and `condition` (`design-rulings.md`, R175; §
    5.4).
12. **A generated classifier's id and row key,** and a macro row's `classifier` member for it
    (§ 5.5), left to slice 4's plan.
    **Ruled 2026-12-24:** `design-rulings.md`, R187; § 5.5.
13. **Ruled:** `itemNameHash` is removed; `positionName` and the cap of 120 characters stay
    (`design-rulings.md`, R174; § 5.7).
14. **Ruled:** the evidence entry's names, with `nearestHash` (`design-rulings.md`, R177; §
    5.8).
15. **A part's placements in `units`,** and how the record shows the marker sentence (§ 6.1).
16. **Ruled:** `loops` holds the full chain of `for`s (`design-rulings.md`, R174; § 6.2).
17. **Ruled:** the per-leaf member is `leaves` (`design-rulings.md`, R179; § 7.3).
18. **Ruled:** an input's entry carries the same `leaves` member (`design-rulings.md`, R179; §
    7.4).
19. **Where the stage hashes sit,** and what the plain-text projection is (§ 9.2).
    **Ruled 2026-12-24:** `design-rulings.md`, R188; § 9.2.
20. **The log:** its storage, its order under two events at once, its storage version, an
    entry's members and the bytes its hash covers, and what `AccountClosure` does today
    (§ 9.3).
21. **The comparison. Ruled:** the `reason` values, where and when outcomes are stored, how
    the verdict is derived, a leaf expected `false`, and the member naming the earlier job
    (`design-rulings.md`, R155 to R159; § 10). Still open: History's line. The seed is ruled
    (`design-rulings.md`, R186).
22. **History's rows and order for the new kinds** (§ 11).
23. **`resolve.json` and `lock.json`:** the `models` list, the `bindings` member, the placement
    list's shape, the name and shape of `leaves`, a generated entry's key, `documentVersion`
    and the schema's new entries, the new `features` spellings (§ 12). **Ruled:** a list is
    one leaf in `leaves` (`design-rulings.md`, R119; § 12.2).
24. **Ruled:** a check's `message` is kept for life as an exception to the leaf rule, and
    publish refuses one built from data (`design-rulings.md`, R106; § 7.2). **Corrected
    2026-12-27** (R746): the row keeps the rule's literal `failWith`, never the value's
    `message`.
25. **Ruled:** the release reason's text is stored with the job's text, removed by the same
    sweep seven days after the job, and readable by the job's owning account
    (`design-rulings.md`, R107; §§ 7.5 and 9.3). Not said: the screen that shows it.
26. **Ruled:** for a 32 job a prompt's length goes to telemetry and its hash does not
    (`design-rulings.md`, R108; § 8).
27. **Ruled:** every argument of a `detect` or `retrieve` node goes in the request's body
    (`design-rulings.md`, R104; § 8).
28. **What each outside service keeps of the patient text it is sent.** The rule is ruled, and
    the facts were read on 2026-12-23 and ruled acceptable on three conditions
    (`design-rulings.md`, R105 and R160; § 8).
    **Ruled 2026-12-24:** a fourth condition: the engine writes `processingLocation=geography`
    on every converter request, since the service's default is `global` (`design-rulings.md`,
    R204).
29. **Ruled:** `pair` and `join` leave 32 and are never in `requires.operations`
    (`design-rulings.md`, R116; § 12.2).
30. **Ruled:** `runFacts` writes `run.locale` as a string member, present only when read
    (`design-rulings.md`, R165; § 3.1).
31. **Ruled:** the log is read and downloaded by the job's owning account only
    (`design-rulings.md`, R166; § 9).
32. **Ruled:** a list of objects is `open` when any member of its element is open
    (`design-rulings.md`, R167; § 12.3).

### 15.2 Places where two notes disagree and no later ruling settles it

1. **Settled by R176:** `binding` leaves the row, and `agent`, `detector` and `service` are
   each `{ name, version }` (`design-rulings.md`, R176). The two passages were:
   **The `detector` and `service` members of a row.**
   `producers.md`, lines 429 to 431: "The record needs no rename. A node row already has
   `"agent": { "name", "version", "binding" }` … A `detect` node's row has a `detector` member
   of the same shape."
   `producers.md`, lines 724 to 726: "round 10 removed `bindings.json` and dropped `via` … What
   the row's `binding` holds after that is not ruled".
   The names round then left the record to slice 5's plan (`names.md`, H1). This part states
   what each row records and gives no shape for `binding` (§ 5.2).

### 15.3 Rulings that rest on something not measured or not checked

- **`true` by rule on an extraction** rests on a check over days that is not finished
  (`package-questions.md`, P27). The check started on 2026-12-22, outside the repository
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
- **The count of characters that differ from a PDF's text layer:** how often the texts differ
  is not measured, and the one measured file is not on the planning machine
  (`package-questions.md`, P22 and P23).
- **The numbered marker,** on which the macro rows' "found once" depends, has not been tried on
  a model (`placements.md`; `macros-round.md`, "Not checked or measured").
- **"A number or date cannot be derived as safe"** rests on law recalled and not re-read
  (`patient-data.md`, "Read and counted").
  **Read 2026-12-24** in the law's own text: 45 CFR 164.514(b)(2)(i)(C) and PHIPA s. 4(2) are as
  recalled, and PHIPA has no list of identifiers and no safe-harbour rule. The agent's reading,
  not legal advice (`../register-sort.md`, "The 16 checks").
- **The reply's hash line:** readers outside the repository were not checked
  (`patient-data.md`, "Left to slice 5's plan"). **The prompt's hash line:** whether anything
  in operations uses it today was not checked (`design-rulings.md`, R108; § 8).
  **Searched 2026-12-24:** no saved query, query pack query, workbook or alert rule in the
  subscription names a hash; a query kept on a person's own machine was not checked
  (`../register-sort.md`, "The 16 checks").
- **R104:** the SNOMED lookup's second route was read in the server's route list and not
  called; whether the engine's telemetry records the query string of outgoing requests today
  was not checked (§ 8; part 04 § 5.3).
- **R105 and R160:** what each Azure service keeps was read in Microsoft's pages, not
  measured. The four points under it were checked on 2026-12-24 (part 04 § 13.3;
  `design-rulings.md`, "R160's four unchecked points").
- **R106:** whether 31 already refuses a check `message` built from data was not checked
  (§ 7.2). **Read 2026-12-25:** 31 does not refuse it; the refusal is new at 32
  (`design-rulings.md`, R237 and the facts before it).
- **Byte-for-byte PDFs** are not measured; the unencrypted PDF has no hash for that reason and
  because it is never sent (`review-delivery.md`, ruling 4).
- **The service mailbox's Sent Items** were not checked (`review-delivery.md`, "Not checked").
  The mailbox's policy, one day since 2026-12-23, was read back by the owner and not by the
  agent: every folder, Sent Items among them, held no visible item (`design-rulings.md`,
  R101, R121; § 13). With one day of retention, Sent Items can no longer be used to trace a
  sent message; the owner says nobody did, and nothing replaces it (R128).
- **The rerun comparison on the models clients will use** is not measured. The stand-in gave
  the same 16 classifier answers on two runs of eight fictional notes, on one model
  (`producers.md`, round 11; `quick-rulings.md`, #1465).
- **A hosted model's identity is declared, not verified.** Checking it by behaviour and by the
  server's own report is #1613, in a later milestone (`producers.md`, round 11).
- **The 1 MiB ceiling on a row** bears on findings lists, retrieved replies and extracted text,
  and is unmeasured for them (`reconciliation.md`, point 34).

### 15.4 Left to a slice's plan by the notes

**Ruled since this table was written (2026-12-24, `design-rulings.md`):** the record's member
names (R173 to R181); the `binding` object (R176); how an input's kept values are stored
(R179); the plain-text projection (R188); a generated classifier's id and row key (R187); the
seed (R186); the hyphenated and `features` values (R195); the header entry's `kind` and
`extractor` (R181); the file limits' starting numbers and names (R183 and R206); and the
numbers of the hash definitions (R203). Still open from this table: the log's storage, order
and storage version; History's line for the comparison; a part's placements in the record;
History's rows for the new kinds. The rows below keep their first wording.

| Item | Plan | Source |
|---|---|---|
| the record's member names and groups | slice 5 | `names.md`, H1 |
| the row's `binding` object | slice 5 | `producers.md`, round 5, amended |
| how an input's kept values and per-leaf hashes are stored | slice 5 | `patient-data.md` |
| what reads the reply's hash line | slice 5 | `patient-data.md` |
| the log's storage, order and storage version; `AccountClosure`; the plain-text projection | slice 5 | `review-delivery.md` |
| a part's placements in the record; the placement list's shape; the marker sentence in the record and in `resolve.json`; a measurement of the numbered marker | slice 5, the placements plan | `placements.md`; `macros-round.md` |
| a generated classifier's id and row key | slice 4 | `gates.md`, ruling 15 |
| `models` beside `agents` in `lock.json` and `resolve.json`; the seed; History's line for the comparison | the plan of round 11's work | `producers.md`, round 11 |
| `requires.features` and the closed `resolve.schema.json` | the plan of round 5's work | `producers.md`, round 5 |
| the record's hyphenated values and the `features` values, each with its new spelling | slice 6 | `names.md` |
| the header entry's `kind` and `extractor`; stub keys and History rows for the new kinds | the slices' plans | `reconciliation.md`, points 23 to 25 |
| the file limits' numbers in the header | when the slice is planned | `input-kinds.md` |
| the new `effectiveInputHash` definition's number; the three hash definitions | the line-ending and converter plans | `quick-rulings.md`, #1465; `input-kinds.md` |
