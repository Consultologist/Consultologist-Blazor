# Review 5: patient data and what a clinician sees

## What was read

- **Read in full:** `design-32/index.md`, `CONVENTIONS.md`, `08-record-and-patient-data.md`,
  `07-checks-deliverables-delivery.md`, `clinician-sentences.md`, `patient-data.md`,
  `review-delivery.md`.
- **Read in part, top to bottom within the range:** `02-formats-and-inputs.md` §§ 1.6 to 8 (line 225
  to the end); `04-nodes-and-producers.md` §§ 2.2 to 3.4, 4 to 6, 10 and 11.
- **Searched only:** parts 01, 03, 05, 06, 09 and 10 (for "patient", "seven days", `sentIn`,
  `logsQueries`, mailbox, telemetry, item names, question placements); `design-rulings.md` (R20 to
  R37, R41 to R55, R74, R96 read; the rest searched); 31 part 08 §§ 1.1 and 11;
  `docs/CONFIGURATION.md` (the intake mailbox); `src/Consultologist.Api/Email/` (folder names only);
  the 31 `concept_list` format file.
- **Not opened:** `producers.md`, `input-kinds.md`, `names.md`, `package-questions.md`,
  `open-decisions-proposals.md` beyond search hits; 04 §§ 7 to 9; the rest of the 31 design.

## Counts

| Class | High | Medium | Low | Total |
|---|---|---|---|---|
| contradiction | 1 | 4 | 1 | 6 |
| wrong against its source | 0 | 0 | 0 | 0 |
| gap | 1 | 3 | 4 | 8 |
| cannot work | 1 | 1 | 0 | 2 |
| example breaks rules | 0 | 1 | 0 | 1 |
| stale | 0 | 0 | 1 | 1 |
| **Total** | **3** | **9** | **6** | **18** |

## Findings

### F1. The email example tells the sender the file's name, which R96 forbids

- **Class:** contradiction
- **Severity:** high
- **Where:** `02-formats-and-inputs.md` § 6.3, the worked example (line 1249 to 1250), against the
  same section (line 1221) and `design-rulings.md` R96.
- **Quotes:**
  - § 6.3, example: "`scan0001` equals no input's id, so the whole message is refused and no job
    starts. The sender is told that `scan0001.pdf` matched no input (`design-rulings.md`, R54)."
  - § 6.3, rule: "**The answer never writes a file's name,** in the reply or in the record: the
    name is the sender's text and can hold a patient's name."
  - R96: "The answer to an email with an attachment that matches no input never writes the file's
    name ... This narrows R54's 'is told which file'."
- **Why it is a fault:** The example was not updated when R96 narrowed R54. A builder who follows
  the example writes the attachment's name into the reply. A file named after a patient then goes
  out in an email and into Sent Items.
- **What would settle it:** A correction. R96 is later; the example should say the sender is told
  the count and the kind ("one of your two attachments, a PDF").
- **Confidence:** sure.

### F2. The nearest passage of a failed quote is "on the row" and also under the seven-day rule

- **Class:** cannot work
- **Severity:** high
- **Where:** `08-record-and-patient-data.md` § 5.8, against § 1.1 and § 7.5 of the same part;
  `04-nodes-and-producers.md` § 2.3 "What the record sees"; `design-rulings.md` R20; 31 part 08 § 1.1.
- **Quotes:**
  - 08 § 5.8: "An entry holds: the source, the quote's hash, whether it was found, the offset and
    length of the match, the number of matches, and for a quote not found the nearest text with the
    places where it differs." and "**Where a quote differed is recorded on the row and nowhere
    else.** It is under the seven-day rule".
  - 08 § 1.1 (kept from 31): "Retained text is never in a row: it is in the job's text blobs, and
    the row holds a hash" and "One table row for each record row, written once and never rewritten".
  - 08 § 7.5: "The sweep deletes text blobs and never rewrites a row".
- **Why it is a fault:** The nearest passage is patient text from an input. If it is on the row and
  nowhere else, the sweep cannot remove it, because rows are never rewritten. Followed literally,
  the passage is kept for the life of the record. The retention table of § 7.5 also has no line for
  it in the dropped column; it lists only "evidence offsets and hashes" as kept.
- **What would settle it:** A correction: the nearest text and the differing places go in the job's
  text blobs, the row holds a hash, and § 7.5 gains the line. R20's "on the row" needs the owner's
  word that "in the record" was meant.
- **Confidence:** sure of the clash. Not checked: `producers.md` round 2's own wording.

### F3. The intake mailbox keeps every inbound email past seven days, and the design is silent

- **Class:** gap
- **Severity:** high
- **Where:** `index.md` (the principles); `07-checks-deliverables-delivery.md` §§ 5.2, 11 and 13.3;
  `08-record-and-patient-data.md` § 13; `02-formats-and-inputs.md` § 6.3; part 10 N20; against
  `docs/CONFIGURATION.md` (email intake) and `src/Consultologist.Api/Email/EmailIntakeProcessor.cs`.
- **Quotes:**
  - `index.md`: "**Patient text is never kept past seven days** and never sent where it is not
    needed".
  - 07 § 5.2: "At 31 the service mailbox keeps every sent message with its attachments, outside the
    seven-day rule. ... **Not checked:** what the service mailbox holds now".
  - 02 § 6.3: "A package with none takes no body, and the body is dropped".
  - `docs/CONFIGURATION.md`: "Accepted messages move to `Inbox/Processed`. ... an Exchange retention
    policy is applied (#201, 2026-07-25): the 'Consults Intake Retention' policy with a default
    30-day **permanently-delete** tag, covering every folder (Inbox, Processed, Rejected, Sent)."
  - The code: `ProcessedFolder = "Processed"`, `RejectedFolder = "Rejected"`, `QueuedFolder = "Queued"`.
- **Why it is a fault:** The design rules only on Sent Items. The inbound message stays in the
  mailbox with its body and every attachment for 30 days, accepted or refused. At 32 email carries
  documents, images, spreadsheets and transcripts, so more patient text sits there. A body the
  package "drops" and a refused file whose name R96 keeps out of the reply are both still in
  `Inbox/Processed` or `Inbox/Rejected`. Also, the "Not checked" of N20 has an answer in the
  repository: Sent is under the same 30-day policy.
- **What would settle it:** A ruling by the owner: either the principle excludes the mailbox and
  says so, or the engine deletes (or the policy shortens) inbound messages to seven days. A
  correction of N20 from `docs/CONFIGURATION.md`.
- **Confidence:** sure the design is silent; fairly sure of the 30 days (read in the doc, not in
  Exchange).

### F4. A number or date is "patient data by default", yet may be sent in a request's address

- **Class:** contradiction
- **Severity:** medium
- **Where:** `04-nodes-and-producers.md` § 5.3 and § 3.3; `01-files-and-members.md` § 17 (line 1951);
  against `08-record-and-patient-data.md` § 7.2 and § 8.
- **Quotes:**
  - 04 § 5.3: "An argument that can hold patient text is sent in the request body, never in the
    address, since addresses end up in server and proxy logs." and "The catalogue's own check
    refuses `address` for a text argument: one whose format is `string` or a text format".
  - 08 § 7.2: "a number or a date | exact | no: it is patient data by default".
  - 08 § 8: "A `retrieve` node's query is never in telemetry".
- **Why it is a fault:** The check bars only text. A service entry may declare a `date` or `number`
  argument with `"sentIn": "address"`, and a node may pass a date of birth or a lab value to it. The
  design itself says an address ends up in logs, so a value the record drops after seven days is
  kept in logs it does not control. The same holds for the second SNOMED request: the concept ids
  found for a patient's term go in the address (`?conceptIds=…`), and the engine's own dependency
  telemetry records outgoing addresses, against "never in telemetry".
- **What would settle it:** A ruling by the owner: whether the address rule follows the keeping
  rule (only kept leaves may go in an address) or stays "no free text" on purpose.
- **Confidence:** fairly sure. Not checked: whether the engine's telemetry records the query string
  of outgoing requests today.

### F5. The `drug_lookup` example sends an id in the address, and every id in the design is a `string`

- **Class:** example breaks rules
- **Severity:** medium
- **Where:** `04-nodes-and-producers.md` § 5.5 and § 6; § 4.3; the catalogue format `concept_list`.
- **Quotes:**
  - § 5.5: "one argument in `inputs`, `concept_id`, with `\"sentIn\": \"address\"` ... The
    argument's format is not text, or the catalogue's check would refuse `address` for it".
  - § 4.3: "a finding's `codes` | every code the service returns, as a list of `{ system, code }`,
    both plain strings".
  - § 6: "`extract_patient_concepts` | a `detect` node, a `retrieve` for each code to confirm it on
    the server".
  - 31 `concept_list.json`: `"id": {"type": ["string", "null"]}`.
- **Why it is a fault:** The example never names the argument's format. The ids a package holds
  (a finding's `code`, a concept's `id`) are plain strings, so the check refuses `address` for
  them. A number cannot stand in: a SNOMED id can have 18 digits. So "a retrieve for each code"
  needs a lookup route that takes the id in the body, and R39 checked only the search by term.
- **What would settle it:** A check that the SNOMED server has a lookup-by-id route with the id in
  the body, or a ruling that adds an id format that is not text and may go in an address.
- **Confidence:** fairly sure. Not checked: `concept_list` at 32 beyond the two renamed fields.

### F6. A service must state that it logs no queries; a detector and the extraction services need not

- **Class:** gap
- **Severity:** medium
- **Where:** `04-nodes-and-producers.md` §§ 3.3, 4.2 and 5.4; `02-formats-and-inputs.md` § 3.1 and
  § 4; `01-files-and-members.md` § 17.
- **Quotes:**
  - 04 § 5.4: "**A service's entry has a required member saying that it does not log queries:**
    `logsQueries`, which may only be `false`."
  - 04 § 3.3: "detector | `service`, `apiVersion`, `model`, `inputs`, `format`, `limits`,
    `timeoutSeconds`, `retry`".
  - 04 § 4.2: "The engine sends the node's text to the detector its `using` names".
  - 02 § 3.1: "The service is Content Understanding in Canada Central."
- **Why it is a fault:** A `retrieve` query is one term. A detector is sent the whole note, and the
  converter, `prebuilt-read` and speech-to-text are sent the whole file. None of them has a stated
  rule on logging or on how long the outside service holds what it was sent. The detector entry has
  no member for it. A builder cannot tell whether the engine must ask the health service not to log
  its input, or delete a polled job's result.
- **What would settle it:** A ruling by the owner: the same statement on a detector's entry and for
  the extraction services, or a sentence saying why they need none.
- **Confidence:** sure it is absent from the parts read and from a search of the notes. Not
  checked: what each Azure service keeps by default.

### F7. A check's `message` is kept for life in one table and dropped by the leaf rule

- **Class:** contradiction
- **Severity:** medium
- **Where:** `08-record-and-patient-data.md` § 7.2 against § 7.5; `07-checks-deliverables-delivery.md`
  § 1.3.
- **Quotes:**
  - § 7.2: "a plain `string`; every text format | open | never; the mark is refused on them".
  - § 7.5 (kept for life): "printed conditions, `failWith` sentences, template sites (31)".
  - 31 part 08 § 11: "`failWith` sentences (a `check_result`'s `message`)".
  - 07 § 1.3: "Without the mark a number leaf is patient data by default at 32, and its value is
    dropped after seven days".
- **Why it is a fault:** R32 was needed because the leaf rule applies to `check_result`: without a
  mark `passed` and `total` would be dropped. By the same rule `message`, a string leaf, is never
  kept and cannot be marked. Yet § 7.5 keeps the `failWith` sentence, which is that leaf, for life.
  The banner a clinician reads after a week depends on which holds.
- **What would settle it:** A ruling or a correction: say that `message` is kept as package text
  because it is always a literal, as an exception to the leaf rule, or say it is dropped.
- **Confidence:** fairly sure. Not checked: what type `message` has in the 32 `check_result` file.

### F8. Part 08 names a leaf inside a list; part 04 says nothing inside a list is named

- **Class:** contradiction
- **Severity:** medium
- **Where:** `08-record-and-patient-data.md` § 12.2 against `04-nodes-and-producers.md` § 8.1 and
  08 § 7.3.
- **Quotes:**
  - 08 § 12.2: "A leaf inside a list is one path, `findings[].certainty`."
  - 04 § 8.1: "**A list is one leaf,** with one hash over its values in order. Nothing inside a
    list is named (`producers.md`, round 7; `design-rulings.md`, R2)."
  - 08 § 7.3: "A list of objects or of text has its one hash and no kept value: no leaf inside it
    is kept on its own (`design-rulings.md`, R34)."
- **Why it is a fault:** `resolve.json`'s `leaves` gives each leaf a `kept` flag. If
  `findings[].certainty` is a leaf there, it is an enum and would be labelled kept, while R34 says
  nothing inside a list of objects is kept. A builder cannot tell whether a finding's assertions are
  kept for life.
- **What would settle it:** A correction. R2 and R34 are later than round 7; the sentence in § 12.2
  should go, or say that the path is shown with `kept: false`.
- **Confidence:** fairly sure.

### F9. The clinician is told the reason "is kept for 7 days"; the design drops it 7 days after the job

- **Class:** contradiction
- **Severity:** medium
- **Where:** `clinician-sentences.md`, "Release and copy", the reason field; against
  `07-checks-deliverables-delivery.md` § 6.4 and `08-record-and-patient-data.md` § 7.5.
- **Quotes:**
  - Sentence: "Your reason is kept for 7 days. After that only its hash is kept."
  - 07 § 6.4: "Two days later the clinician ... presses Release. ... Five days after that, the
    reason's text and the note's text are dropped."
  - 08 § 7.5, column head "Dropped seven days after completion": "the reason a clinician writes for
    a release; its hash is kept (§ 9.3)".
- **Why it is a fault:** A reason written on day six is kept for one day, not seven. The sentence
  tells the clinician something that is true only for a release on the day of the job.
- **What would settle it:** A correction of the draft ("kept until 7 days after the job finished"),
  or a ruling that the reason has its own seven days from the release.
- **Confidence:** sure of the mismatch. `review-delivery.md` ruling 3 says only "dropped after
  seven days".

### F10. Nothing says who hashes a copy, or what the Web sends to the Api for it

- **Class:** gap
- **Severity:** medium
- **Where:** `07-checks-deliverables-delivery.md` § 7; `08-record-and-patient-data.md` § 9.3; part 10
  K29 and K30.
- **Quotes:**
  - 07 § 7: "**A copy is recorded:** who, when, and the hash of the copied text. The Web calls the
    Api for it" and "the page reports a `copy_partial` entry with the hash of that paragraph".
- **Why it is a fault:** Either the browser hashes and the Api trusts it, or the browser posts the
  copied text and the Api hashes it. The second sends patient text again where it may not be
  needed, and the request must then stay out of every log. For a whole copy the Api could use the
  stored hash and need nothing from the page. The line-ending form the selection is hashed in is
  not said either. K29 and K30 list member names and which text Copy copies, not this.
- **What would settle it:** A ruling, or a line leaving it to slice 5's plan by name.
- **Confidence:** sure it is not stated in parts 07, 08 or 10.

### F11. Where the release reason's text is held for its seven days is not said

- **Class:** gap
- **Severity:** medium
- **Where:** `08-record-and-patient-data.md` § 9.3 and § 7.5; `07-checks-deliverables-delivery.md`
  § 6.1; `clinician-sentences.md` (the log, a release).
- **Quotes:**
  - 08 § 9.3: "`release` | ... who, when, the hash of the required reason" and "**The record is
    never reopened**".
  - 08 § 7.5: "The sweep deletes text blobs and never rewrites a row".
  - `clinician-sentences.md`: "The reason is not shown in the line".
- **Why it is a fault:** The reason arrives after the seal. The entry holds only its hash, and the
  sealed record's text blobs belong to a record that is not reopened. No place is named for the
  text, no reader is named for it, and no screen shows it. A builder may store it in the entry
  (kept for life) or nowhere (then "kept for 7 days" is false).
- **What would settle it:** A ruling: the text goes to the job's text blobs under the same sweep,
  and who may read it during the week.
- **Confidence:** sure it is not stated; K29 covers the entry's members only.

### F12. "A prompt always holds free text" is not true, so a prompt's hash in telemetry can be reversed

- **Class:** cannot work
- **Severity:** medium
- **Where:** `08-record-and-patient-data.md` § 8; `patient-data.md` rulings 11 and 14.
- **Quotes:**
  - 08 § 8: "**The shared model caller logs the length and SHA-256 of every prompt**" and "a reply
    can be one small value, so its hash is the value in disguise; a prompt always holds free text".
  - 08 § 8: "**No kept value and no per-leaf hash is sent to telemetry**".
- **Why it is a fault:** A prompt is package text plus what it places. Packages are public. A
  classifier or agent node whose prompt places only a date, a number or a choice
  (`{{ input.visit_date.value }}`) has a hash that can be reversed by trying each value, exactly as
  a small reply's can. The rule that keeps small-value hashes out of telemetry then fails for such
  a node.
- **What would settle it:** A ruling by the owner: accept it and say so, or log a prompt's hash
  only when the prompt places an open leaf.
- **Confidence:** fairly sure. Not checked: whether the hashed prompt includes text an outsider
  cannot rebuild.

### F13. The "equals the default" flag keeps an unmarked number or date for life

- **Class:** gap
- **Severity:** low
- **Where:** `08-record-and-patient-data.md` § 3.3 against § 7.2; `02-formats-and-inputs.md` § 2.4.
- **Quotes:**
  - 08 § 3.3: "The input's header entry gains a flag saying the submitted value equals the
    package's `entry.default`." and "the record says the door applied it".
  - 08 § 7.2: "a number or a date | exact | no: it is patient data by default".
- **Why it is a fault:** The header is written once and kept for life. For an input that is an
  unmarked number or date with a default, the flag `true` states the value for life, since the
  default is in the public package. The design does not say whether the flag follows the keeping
  rule.
- **What would settle it:** A ruling, or a sentence stating that the flag is kept on purpose.
- **Confidence:** fairly sure. Not checked: `input-kinds.md`, § The input declaration.

### F14. What a `delivery` entry holds: part 08 says hashes of the bytes sent, part 07 says not said

- **Class:** contradiction
- **Severity:** low
- **Where:** `08-record-and-patient-data.md` § 9.3 (table and example) against
  `07-checks-deliverables-delivery.md` §§ 8 and 9.
- **Quotes:**
  - 08 § 9.3 example: "2  delivery ... deliverable.note to email; the hashes of the bytes sent".
  - 07 § 8: "`delivery` | ... | not said beyond the common members".
  - 07 § 9: "**Not ruled:** where each hash sits in the record (on the deliverable's row, on a
    delivery row, or in a `delivery` entry of `events` for a release)".
- **Why it is a fault:** Part 08's example settles what part 07 and part 10 (K29) list as open.
- **What would settle it:** A correction of 08's example, or a ruling.
- **Confidence:** sure.

### F15. `clinician-sentences.md` still gives R54's "told which file" as the reason for the redrafted sentence

- **Class:** stale
- **Severity:** low
- **Where:** `clinician-sentences.md`, "New at 32", Email, first row; "Not sure" 5.
- **Quotes:**
  - Why column: "one file that matches no input refuses the whole message, and the sender is told
    which file (`design-rulings.md`, R54 ...)".
  - Not sure 5: "R54 rules that the sender is told which file, and the answer goes only to that
    sender, so the draft names it."
- **Why it is a fault:** The draft was redone after R96 and names no file, but both passages still
  argue for naming it. The owner rules on each row in one sitting and reads the Why column.
- **What would settle it:** A correction.
- **Confidence:** sure.

### F16. The list of small-value hashes leaves out a quote's hash and a query's hash

- **Class:** gap
- **Severity:** low
- **Where:** `08-record-and-patient-data.md` § 7.3, § 5.8 and § 5.2.
- **Quotes:**
  - § 7.3: "A hash of a boolean, a date, a number or an enum can be reversed by trying every value.
    ... The hash of a partly copied selection (§ 9.3) and of a release reason fall under it too".
  - § 5.2: "**A `retrieve` node's query is recorded as the node's reads,** under the existing
    rules: hashes kept for life".
- **Why it is a fault:** A `retrieve` query is often one term and a quote can be two words. Both
  hashes are kept for life and can be reversed the same way. The handling rule names its cases and
  misses these two.
- **What would settle it:** A correction adding them.
- **Confidence:** sure of the omission; the record "as a whole" is handled as patient data anyway.

### F17. Who may read a job's text, its log and "Download record" is not stated at 32

- **Class:** gap
- **Severity:** low
- **Where:** `07-checks-deliverables-delivery.md` §§ 6.1, 7 and 8; `08-record-and-patient-data.md` § 9.3.
- **Quotes:**
  - 07 § 6.1: "**Who:** only the signed-in user of the job's owning account."
  - 07 § 7: "**Only the job's owning account may copy a note**".
  - 07 § 8: "**\"Download record\" gives the sealed record and its log together**".
- **Why it is a fault:** Release and copy name who may act. Download and reading the log do not.
  The download now carries the clinician's email, reversible hashes and, in the first week, may
  or may not carry text; none of that is said. A copy rule that is stricter than the read rule
  would also be odd, and the design does not say the read rule.
- **What would settle it:** A sentence stating 31's rule for History and the download, and what the
  downloaded file holds of text.
- **Confidence:** unsure. Not checked: 31 part 09 on History access and the download.

### F18. A file sent for a job that is refused at its start has no stated retention

- **Class:** gap
- **Severity:** low
- **Where:** `02-formats-and-inputs.md` §§ 2.3 and 2.6; `08-record-and-patient-data.md` § 7.5.
- **Quotes:**
  - 02 § 2.6: "An unreadable or password-protected file refuses the job early".
  - 02 § 2.3: "File bytes are stored with the job's retained text and deleted after 7 days."
  - 08 § 7.5: "Dropped seven days after completion".
- **Why it is a fault:** The clock starts at completion and the bytes are stored with a job. A file
  that refuses the job (unreadable, over a limit, under the OCR confidence gate) has no completed
  job. The design does not say whether its bytes were stored and when they go.
- **What would settle it:** A check of what 31's intake does with an upload whose job is refused,
  then a sentence.
- **Confidence:** unsure. Not checked: the upload code and 31 part 09.

## The five that matter most

1. **F2.** A failed quote's nearest passage is patient text placed on a row that is never rewritten.
2. **F1.** The email example still writes the attachment's name in the reply, against R96.
3. **F3.** Inbound email with its attachments stays in the mailbox for 30 days; only Sent Items is ruled.
4. **F4 with F5.** The address rule bars only text, so dates, numbers and looked-up ids reach logs;
   and the one address example cannot be written with the ids the design has.
5. **F6.** A detector and the extraction services get whole notes and files with no stated rule on
   their logging, while a one-term search service must declare it.

## The design as a whole

- The keeping rule is stated four times (index, 02 § 1.7, 08 § 7, 07 § 1.3) and the log three times
  (07 § 8, 08 § 9.3, 07 § 6). The copies have drifted (F7, F14). One home each would help.
- The principle in `index.md` speaks of "patient text" everywhere, but the rules below it cover
  only the record and telemetry. The mailbox, outside services and request addresses each have a
  narrower rule or none. A short table "every place patient text goes, and how long it stays
  there" is missing and would have caught F3, F4 and F6.
- "Seven days" is counted from "completion", "the job" and "the job finished" in different places.
  One definition, with the failed and refused cases, is needed.
- Part 08 leaves nearly every member name open, so its examples are prose. That is honest, but a
  builder cannot tell a text member from a hash member, which is where F2 and F11 come from.
- `clinician-sentences.md` keeps rule 2 well. Its one weak spot is the periods it states (F9).
