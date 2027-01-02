# Milestone 40 planning: the clinician sentences at specVersion 32

The wording, at specVersion 32, of the sentences a clinician reads: each of 31's with a proposed
32 wording beside it, and the sentences 32 newly needs. It is written now by the owner's ruling
of 2026-12-22 (`design-rulings.md`, R87); the owner rules on each in one sitting (`names.md`,
ruling 19). A sentence that a later slice changes is redrafted then (R87). Nothing here is built.

**State: drafts by the agent; the owner ruled them at a first sitting on 2027-01-02 (R1067 to R1099, the section "Ruled at the first sitting"), ahead of the build. Where a row's cell and that section differ, that section holds.** Read through on 2026-12-23 against
`design-rulings.md` R1 to R164: no draft contradicts a ruling; three rows were added for
rulings made after the drafts (R111, and R155 to R159), and two stale statements about counts
were corrected. **Checked again on 2027-01-02 against plans 01 to 47 and rulings R165 to
R1066, by ten independent readers; what they found is the section "Checked against the plans
and the rulings" below, before "Not sure".** The 63 rows and the 49 rows under "New at 32"
are left as they were, since `plan-41-sentence-list.md` joins its document to those rows by
their count and place: where a row is stale, that section says so, and a sentence with no row
is listed there and not added to a table.

**How a ruling reaches the build** (`plan-41`, `plan-45` D6 and Task 2). Nothing is read from
this file by a build session. Area 18c builds `package-format-v32/sentence-review.md` from the
code, with two empty columns, `Ruling` (`clear` or `change`) and `Ruled wording`. Whoever holds
the sitting with the owner writes the owner's rulings there; area 20b's Task 2 (or area 20e,
R1048) applies each `change` row that has a file. So a ruling made on this file before area
18c is kept here, in a section "Ruled at the first sitting", and in `design-rulings.md`, and
is copied into that document once it exists. A wording only 31's frozen code says is not changed (`plan-45`).

## How the 63 were identified

- **By the list's own column.** `package-format-v31/refusal-sentences.md` has an Audience column
  on every row, and its opening defines the value: *clinician* is "the Create page, job start,
  History". A sentence is in this file when that column says `clinician`. Nothing was judged
  again by the agent.
- **The count is 63, and it is made of two sets.** 49 are rows of the counted list (ids `S…`),
  the same 49 that `external/consultologist-package-format/v31/sentences.json` marks
  `clinician`. 14 are the build's area sentences (ids `A…`), which the file says "are not rows
  of `sentences.json` and are not counted above".
- **`names.md` (near line 49) said "382 in `refusal-sentences.md`: 316 for authors, 63 for
  clinicians, 3 for operators", right on 63 and wrong on the rest. It was corrected on
  2026-12-23 to the count below.** Counted when this file was written:
  the file has 412 rows, 382 with an `S` id and 30 with an `A` id. Of the 382, 333 are for
  authors and 49 for clinicians, and none for operators. Of the 30, 13 are for authors, 14 for
  clinicians and 3 for operators. In all: 346 author, 63 clinician, 3 operator.
- **Several of the 63 are one sentence listed more than once,** as an example or in a second
  part (S08-005 is also S08-001, S08-004, S03-001, S04-003 and S04-008). Each keeps its row
  here, since the owner rules on each id.

## The seven rules (31 design, `package-format-v31/index.md` § 7)

1. It names the thing, says what is wrong, and says what to do.
2. It never contains patient text or values from inputs: only package text, ids, paths, counts
   and limits.
3. Plain words, no internal term where a plain one exists; British and Canadian spelling.
4. One sentence, two at most, ending with the fix as an instruction.
5. Ids in single quotes; member names and paths without quotes.
6. The same rule gets the same words everywhere.
7. A sentence a clinician sees avoids format terms entirely.

## Counts

| Of the 63 | Count |
|---|---|
| proposed unchanged | 49 |
| proposed changed | 9 |
| proposed retired | 5 |
| **New sentences proposed** | **49 rows** (a row that covers several limits or cases holds one draft for each; one row reuses S09-017 and adds no sentence). 44 were drafted on 2026-12-22, 3 added on 2026-12-23, 1 on 2026-12-24 (the refusal for another edition, R224) and 1 on 2026-12-25 (the refusal below specVersion 32, R250) |

Of the 9 changes, 4 follow a rename or a ruling (S06-032, A12-006, S06-037, S09-015) and 5
follow rule 4 or rule 7 alone (S07-017, S04-002, S08-002, S04-077, S06-006).

## How to read the tables

- **The 31 wording is copied from `refusal-sentences.md` by script,** with its placeholders
  (`<…>`) as written there.
- **"(the same)"** means the 32 wording is the 31 wording, letter for letter.
- **A placeholder keeps its meaning.** Where only a placeholder's name changes (`<field label>`
  to `<field title>`), the row says so.
- **What was read for this file:** `design-rulings.md` R1 to R89 in full when it was
  drafted, R96, R107 and R113 for the redrafts, and R90 to R164 at the read-through of
  2026-12-23; part 07 of the 32
  design in full; `CONVENTIONS.md` and `index.md`; of parts 02, 03, 04, 05, 08, 09 and 10 the
  sections cited; of `names.md` the count, rulings 1 to 23 and the first line of H8, H20 and
  H24. The other notes files were not opened, so a ruling of theirs is cited only as a part of
  the design states it.

## Starting a job

Said when a job is refused before it starts, or while it waits to start.

| Id | Where the clinician sees it | The 31 wording | The proposed 32 wording | Why |
|---|---|---|---|---|
| S06-008 | Create, and the answer to an email, when the account has no time zone | *"Set your time zone in your account settings before running a workflow."* | (the same) | unchanged |
| S06-031 | Create, and the answer to an email, when the workflow reads the signature and none is chosen | *"This workflow needs your signature. Choose one in Profile."* | (the same) | unchanged |
| S06-032 | the same place, for the other profile fields | *"This workflow needs your \<field label\>. Set it in Profile, under Letter details."* | *"This workflow needs your \<field title\>. Set it in Profile, under Letter details."* | the placeholder only: a profile field's `label` is its `title` at 32 (`design-32/07-checks-deliverables-delivery.md` § 4). The words do not change |
| S07-003 | the refusal at job start, when the engine cannot run this version of the workflow | *"This workflow (\<package\>@\<version\>) needs \<component\> \<range\>; this engine runs \<component\> \<engine version\>. Publish a new version of the workflow to run it on this engine."* | (the same) | unchanged; see Not sure 9 |
| S09-008 | the same refusal, as an example with its values filled in | *"This workflow (example-nested-note@v2026.11.2) needs Scriban ^7.2; this engine runs Scriban 8.0.1. Publish a new version of the workflow to run it on this engine."* | (the same) | unchanged; an example of S07-003 |
| S07-004 | the same refusal, for a kind or a feature the engine lacks | *"This workflow (\<package\>@\<version\>) needs \<kind or feature\> '\<name\>', which this engine doesn't support. Publish a new version of the workflow to run it on this engine."* | (the same) | unchanged; see Not sure 9 |
| S07-005 | the same refusal, for an agent the engine lacks | *"This workflow (\<package\>@\<version\>) needs agent \<agent name\> version \<version\>, which this engine doesn't have. Publish a new version of the workflow to run it on this engine."* | (the same) | unchanged; the agent names shown become snake_case (`design-rulings.md`, R56 and R82), which changes a value and not the sentence. See Not sure 10 |
| S07-017 | the refusal at job start, when the published workflow does not match its hash | *"Workflow \<package\>@\<version\> can't run: its lock doesn't match the hash published for it, or doesn't belong to its compiled document."* | *"The workflow \<package\>@\<version\> doesn't match what was published for it, so it can't be run. Tell the operator."* | rules 4 and 7: 31 says "lock" and "compiled document" and gives no instruction. The new words follow S09-009 and S09-014. No ruling of Milestone 40 asks for it |
| S09-009 | the same kind of refusal | *"The compiled workflow \<package\>@\<version\> doesn't match its published hash, so it can't be run. Tell the operator."* | (the same) | unchanged |
| S09-014 | the same kind of refusal | *"The compiled workflow \<package\>@\<version\> doesn't match its lock, so it can't be run. Tell the operator."* | (the same) | unchanged |
| S09-018 | the job's status while a deploy is finishing | *"Waiting for an update to finish"* | (the same) | unchanged |
| A12-004 | Create, when the checks before sending could not be run | *"The workflow's checks couldn't be run. Reload the page to try again."* | (the same) | unchanged |

## Inputs and files

Only two of the 63 concern an input. Every sentence for a file is new at 32 and is listed under "New at 32".

| Id | Where the clinician sees it | The 31 wording | The proposed 32 wording | Why |
|---|---|---|---|---|
| S02-005 | a satellite app, on a workflow it cannot fill in | *"This workflow needs the web app"* | (the same) | unchanged |
| A12-006 | Create, on an input the page has no field for | *"This workflow can't be filled in here: this page has no field for '\<input label\>'. Tell the operator."* | *"This workflow can't be filled in here: this page has no field for '\<input title\>'. Tell the operator."* | the placeholder only: an input's `label` is its `title` at 32 (`design-32/CONVENTIONS.md`: "`title`, never `label`"). Where the title is empty the input's id is shown (`names.md`, H24) |

## Email

None of the 63 is said only to an email sender. The sentences of "Starting a job" are also the answer to an email that is refused (`design-32/07-checks-deliverables-delivery.md` § 11). The new ones are under "New at 32".

## During the run

Said on the progress view and in History when a step fails, is skipped or does not run.

| Id | Where the clinician sees it | The 31 wording | The proposed 32 wording | Why |
|---|---|---|---|---|
| S09-010 | the failed job, when the model service stayed busy | *"The model service stayed busy for \<n\> minutes. Run the workflow again later."* | (the same) | unchanged; for an agent step the sentences are 31's (`design-32/04-nodes-and-producers.md` § 11.1) |
| S09-011 | the failed job, after repeated service failures | *"The model service \<timed out \| returned an error \| couldn't be reached\> \<n\> times in a row. Run the workflow again later."* | (the same) | unchanged |
| S09-012 | the failed job, at the time limit | *"The job didn't finish within \<n\> minutes. Run the workflow again later."* | (the same) | unchanged |
| S09-015 | the failed job, at the limit on calls | *"The job reached \<limit\> agent calls, the most this engine runs for one job."* | *"The job reached \<limit\> calls to models and services, the most this engine runs for one job."* | the one limit of 500 now counts `detect` and `retrieve` calls with every agent call, so "agent calls" is no longer true (`design-rulings.md`, R52). See Not sure 8 |
| S09-020 | the failed job, access refused | *"The model service refused this engine's access. Tell the operator."* | (the same) | unchanged |
| S09-021 | the failed job, something not found | *"The model service couldn't find something this workflow needs. Tell the operator."* | (the same) | unchanged |
| S09-022 | the failed job, the content filter | *"The model service's content filter blocked this step. Running it again with the same text may be blocked again. Tell the operator."* | (the same) | unchanged |
| S09-023 | the failed job, text too long | *"This step's text is too long for the model. Shorten the inputs and run the workflow again."* | (the same) | unchanged |
| S09-024 | the failed job, request rejected | *"The model service rejected this step's request. Tell the operator."* | (the same) | unchanged |
| S09-025 | the failed job, reply cut off | *"The model's reply for this step was cut off at its length limit. Tell the operator."* | (the same) | unchanged |
| A09-001 | the failed job, at the limit on steps | *"The job reached \<n\> steps, the most this engine runs for one job."* | (the same) | unchanged; see Not sure 8 |
| A09-002 | the failed job, when a row is too large to store | *"The job's record of '\<row key\>' is larger than this engine stores. Tell the operator."* | (the same) | unchanged |
| A11-008 | the failed job, when the engine failed to render | *"\<Subject\> couldn't be rendered because the engine failed. Tell the operator."* | (the same) | unchanged |
| S04-078 | the failed job, when a loop was given too many items | *"Loop '\<id\>' was given \<n\> items; this engine runs at most \<limit\> per loop."* | (the same) | unchanged; see Not sure 8 |
| S04-001 | an item's row, when its loop stopped before reaching it | *"stopped early at \<position name\>"* | (the same) | unchanged in its words. The position name is the loop's `title` and the position ("Prior letter 2"), or the loop's id and the position where the title is empty ("sections 2") (`design-32/05-loops-functions-gates.md` §§ 2.6 and 3; `design-rulings.md`, R48). See Not sure 4 |
| S06-004 | the same reason, on a check loop's item | *"stopped early at \<position name\>"* | (the same) | unchanged; the same sentence as S04-001 |
| S04-002 | an item's row, when the loop's most items was reached | *"not run: beyond max \<n\>"* | *"not run: the loop stops after \<n\> items"* | rule 7: `max` is a member name, and at 32 it sits in `stop` (`design-32/07-checks-deliverables-delivery.md` § 1.4, the table). No ruling asks for the change |
| S08-002 | the same reason, as the record holds it | *"not run: beyond max \<n\>"* | *"not run: the loop stops after \<n\> items"* | the same sentence as S04-002 (rule 6) |
| S04-005 | a loop's row, when it reached its bound of passes | *"stopped at its bound of 3; the check never stopped holding"* | (the same) | unchanged, and not settled: see Not sure 2 |
| S04-077 | a loop's row, when the list it runs over is missing | *"0 items: \<reference\> is null"* | *"0 items: \<reference\> has no value"* | rule 7: "null" is a format word. No ruling asks for the change |
| S08-005 | the row of a step that was skipped | *"skipped: \<printed condition\> is false"* | (the same) | unchanged; the condition is printed by the same printer (`design-32/03-rule-language.md` § 13), and it shows references such as `input.kind.value`, as at 31 |
| S08-001 | the same reason, shortened in the record's table | *"skipped: …"* | (the same) | unchanged; the same sentence as S08-005 |
| S03-001 | the same reason, as an example | *"skipped: input.kind.value = "table" is false"* | (the same) | unchanged; an example of S08-005 |
| S04-003 | the same reason, as an example inside a loop | *"skipped: item.value.kind = "narrative" is false"* | (the same) | unchanged; an example of S08-005 |
| S04-008 | the same reason, as an example | *"skipped: item.id ≠ "billing" or input.include_billing.value = true is false"* | (the same) | unchanged; an example of S08-005 |
| S08-009 | the row of a step still running when the job reached its time limit | *"cancelled: the job didn't finish within \<n\> minutes"* | (the same) | unchanged |

## Deliverables and checks

Said on a document's row and in History's banner.

| Id | Where the clinician sees it | The 31 wording | The proposed 32 wording | Why |
|---|---|---|---|---|
| S06-003 | History's banner on a blocked document, as an example | *"Consultation note was blocked: check 'coverage' failed (10 of 12 terms present)."* | (the same) | unchanged. The banner does not say that the document can be released: a blocked document in a failed job cannot be (`design-rulings.md`, R43), so that is said by the release screen (new). See Not sure 7 |
| S06-037 | History's banner, when the check could not run | *"\<Deliverable label\> was blocked: check '\<id\>' could not run (\<error\>)."* | *"\<Deliverable title\> was blocked: check '\<id\>' could not run (\<error\>)."* | the placeholder only: a deliverable's `label` is its `title` at 32, and where it is empty the id is shown (`design-32/07-checks-deliverables-delivery.md` § 2.1) |
| S08-007 | the document's row | *"blocked: check '\<id\>' failed (\<detail\>)"* | (the same) | unchanged |
| S08-008 | the document's row | *"blocked: check '\<id\>' could not run (\<error\>)"* | (the same) | unchanged |
| S06-006 | the document's row, when its check was skipped | *"released: check '\<id\>' didn't apply (its if was false)"* | *"released: check '\<id\>' didn't apply to this job"* | rule 7: "its if was false" names a member. No ruling asks for the change |
| S08-003 | the row of a document that was composed empty and held | *"held: empty"* | (the same) | unchanged. At 32 the author's sentence is shown beside it, from Milestone 41 (`design-rulings.md`, R46 and R25). See Not sure 6 |
| S08-004 | the row of a document whose condition did not hold | *"skipped: \<condition\> is false"* | (the same) | unchanged; the same sentence as S08-005 |

## Delivery

Said while a job delivers, and on each destination's result.

| Id | Where the clinician sees it | The 31 wording | The proposed 32 wording | Why |
|---|---|---|---|---|
| S09-019 | the job's status while it delivers | *"Delivering…"* | (the same) | unchanged |
| S06-034 | a destination's result | *"not sent: \<Kind\> isn't set up for this account"* | (the same) | unchanged; `emr` and `zip` are still recorded as not sent in Milestone 40 (`design-32/07-checks-deliverables-delivery.md` § 3.2). See Not sure 11 |
| S06-007 | the same result, as an example | *"not sent: EMR isn't set up for this account"* | (the same) | unchanged; an example of S06-034 |
| S08-006 | the same result, as the record holds it | *"not sent: \<kind\> isn't set up for this account"* | (the same) | unchanged; the same sentence as S06-034 |
| S06-038 | a destination's result in a failed job | *"not sent: the job failed"* | (the same) | unchanged; a failed job still delivers nothing (`design-32/07-checks-deliverables-delivery.md` § 5.1) |
| S09-017 | History, when the tries to send ran out | *"Couldn't send to \<destination\>. Copy the note instead."* | (the same) | unchanged. It is also the line after a release whose delivery failed (`design-rulings.md`, R41). See Not sure 12 |

## Release and copy

None of the 63: 31 has no release, and its Copy is not recorded. Every sentence is under "New at 32".

## History and the record

Said in History, on a job or on a text.

| Id | Where the clinician sees it | The 31 wording | The proposed 32 wording | Why |
|---|---|---|---|---|
| A12-001 | the header of a job that stopped before it had a record | *"This job stopped before it finished, so it has no record. Run the workflow again."* | (the same) | unchanged |
| A12-002 | in place of a text after seven days | *"The text was deleted 7 days after the job finished. Its hash is kept."* | (the same) | unchanged; a release does not change the seven days (`design-rulings.md`, R35) |
| A12-003 | beside a text that differs from run to run | *"Part of this text comes from run facts, such as the date, so it differs from run to run."* | (the same) | unchanged |
| A12-005 | History, when the record could not be checked | *"The record couldn't be checked: \<what could not be read\>."* | (the same) | unchanged |
| A12-007 | History, in place of a template that could not be read | *"The template this job ran couldn't be read, so it isn't shown."* | (the same) | unchanged |

## After a migration

The five notices of the 30 to 31 migration. Each speaks of specVersion 30 or 31 by number.

| Id | Where the clinician sees it | The 31 wording | The proposed 32 wording | Why |
|---|---|---|---|---|
| S10-005 | the migration report for an account's package | *"\<package\> stays at version 30 for now: \<reason\>. Its pin is unchanged; you can migrate it in the Editor when Milestone 41 arrives."* | (retired: no 32 wording) | it speaks of the 30 to 31 migration. For 31 to 32 the engine builds no notice and the owner writes to each account's owner (`design-rulings.md`, R61). See Not sure 3 |
| A11-015 | the same report | *"This package stops working when specVersion 30 is retired."* | (retired: no 32 wording) | as S10-005 |
| A11-018 | the same report, on the signature | *"Your signature has \<n\> lines. From specVersion 31, end each line with \\, or leave a blank line between them."* | (retired: no 32 wording) | as S10-005 |
| A11-019 | the same report, on the closing | *"Your closing has \<n\> lines. From specVersion 31, end each line with \\, or leave a blank line between them."* | (retired: no 32 wording) | as S10-005 |
| A11-020 | the same report, on a value that now starts a paragraph | *"In '\<package\>', a value now starts its own paragraph in \<files\>: at specVersion 31 a markdown_block value stands alone on its line. To keep a value inside a line, read it from a markdown_inline input, which refuses a line ending."* | (retired: no 32 wording) | as S10-005. It is also written in format words (`markdown_block`), against rule 7 |

## New at 32

Sentences 32 needs for a clinician and 31 does not have. Ids are left as "new". Each cites the
passage that makes the sentence necessary; none of the wordings is in the design.

### Starting a job

| Id | Where the clinician sees it | The proposed 32 wording | Why |
|---|---|---|---|
| new | Create, and the answer to an email, when the workflow formats by locale and the account has none | *"Set your language and region in your account settings before running this workflow."* | a job is refused at its start when no locale is set, as for the time zone (`design-32/02-formats-and-inputs.md` § 2.9; `design-rulings.md`, R55). Modelled on S06-008 |
| new | the refusal at job start, when the engine serves another model version than the workflow was published with | *"This workflow (\<package\>@\<version\>) was published for another version of the model than this engine runs. Publish a new version of the workflow to run it on this engine."* | a job is refused at its start, "with a sentence saying the package must be published again" (`design-32/04-nodes-and-producers.md` § 3.5). Modelled on S07-003 |
| new (added 2026-12-24) | the refusal at job start, when the engine serves another edition of a service than the workflow was published with | *"This workflow (\<package\>@\<version\>) was published for another edition of \<service title\> than this engine uses. Publish a new version of the workflow to run it on this engine."* | a job is refused at its start when its package pinned another edition than the deployment serves (`design-rulings.md`, R224; `design-32/04-nodes-and-producers.md` § 3.5). The service is named by its catalogue entry's `title`. Modelled on S07-003 and on the row above |
| new (added 2026-12-25) | the refusal at job start, once jobs below specVersion 32 no longer start | *"This workflow (\<package\>@\<version\>) is in an older format that this engine no longer runs. Publish a new version of the workflow to run it on this engine."* **A second candidate, from `plan-47-refusal-below-32.md` (added 2026-12-27, R839):** *"This workflow is at specVersion \<n\>, which no longer runs. Ask for it to be migrated to specVersion 32."* The owner chooses at the sitting; by R830 Create also shows it when the page loads. | slice 6's last step refuses to start a job on any spec version below 32, with a sentence that points to the migration (`design-rulings.md`, R250; `design-32/09-migration-and-switch.md` § 12). Modelled on S07-003. For an account's own package the migration is made on request (A8), which the sentence does not say |

### Inputs and files

| Id | Where the clinician sees it | The proposed 32 wording | Why |
|---|---|---|---|
| new | Create, or the answer to an email: a file that cannot be read | *"The file for \<input title\> couldn't be read. Check that it opens, then send it again."* | an unreadable file refuses the job early (`design-32/02-formats-and-inputs.md` § 2.6, the extraction step) |
| new | the same: a file with a password | *"The file for \<input title\> is protected by a password. Remove the password and send it again."* | a password-protected file refuses the job early (the same passage) |
| new | the same: an old Word file or one with macros | *"The file for \<input title\> is an old Word file (.doc) or holds macros. Save it as .docx or PDF and send it again."* | legacy `.doc` and macro-enabled files are refused (`design-32/02-formats-and-inputs.md` § 2.1) |
| new | the same: a DICOM file | *"This workflow can't take DICOM imaging files. Send the report as a PDF instead."* | DICOM is out of scope, "with a refusal sentence" (`design-32/02-formats-and-inputs.md` § 2.1) |
| new | the same: an archive | *"This workflow can't take an archive such as a .zip file. Send each file by itself."* | archives are refused, "with a refusal sentence" (`design-32/02-formats-and-inputs.md` § 2.1) |
| new | the same: a recording where speech-to-text is not set up | *"\<input title\> can't take a recording on this account. Send a transcript instead."* | audio fills a transcript input only when speech-to-text is set up (`design-32/02-formats-and-inputs.md` § 2.1; `design-rulings.md`, R9). A sentence for audio is owed (`design-32/02-formats-and-inputs.md`, its last section) |
| new | the same: a transcript file given to a text input | *"\<input title\> takes text, and this file is a transcript. Send it under \<transcript input title\> instead."* | a text input refuses a transcript file, "with a sentence pointing to a `transcript` input" (`design-32/02-formats-and-inputs.md` § 2.7). Not ruled: what is said when the workflow has no transcript input |
| new | the same: a file over a limit (size, count, pages, image size) | *"The file for \<input title\> is larger than \<limit\>. Send a smaller file."*; *"\<input title\> was given \<n\> files; the most is \<limit\>."*; *"The file for \<input title\> has \<n\> pages; the most is \<limit\>."*; *"The image for \<input title\> is \<width\> by \<height\> pixels; the most is \<limit\>."* | each file limit has a refusal sentence; the numbers are not ruled (`design-32/02-formats-and-inputs.md` § 2.8) |
| new | the same: a spreadsheet with a missing column, an unknown column, or more than one sheet | *"The file for \<input title\> has no '\<column title\>' column. Add it and send the file again."*; *"The file for \<input title\> has a column this workflow doesn't use. Remove it and send the file again."*; *"The file for \<input title\> has more than one sheet. Keep one sheet and send it again."* | the three refusals of `design-32/02-formats-and-inputs.md` § 5, of which only the lines found by search were read. The unknown column is not named: its header comes from the file and could hold patient text (rule 2) |
| new | the same: a spreadsheet with a cell that does not fit its column | *"The file for \<input title\> has a value in row \<n\>, column '\<column title\>', that doesn't fit. Correct it and send the file again."* | a cell that does not fit refuses the whole file; the sentence names the row and the column and never quotes the cell, which could hold patient text (`design-rulings.md`, R113; rule 2). The column is named by its `title` from the package, not by the file's header. For a labelled choice the cell holds the choice's `title`, so a stored value written there does not fit. Not said: what the sentence adds about the form expected; the forms of numbers and dates are slice 1's plan |

### Email

| Id | Where the clinician sees it | The proposed 32 wording | Why |
|---|---|---|---|
| new | the answer to an email with an attachment that matches no input | *"\<n\> of your \<total\> attachments doesn't match anything this workflow takes (\<kind\>, such as "a PDF"), so nothing was run. Name each file after what it is for (\<input ids\>) and send the message again."* Redrafted after R96: no file name; the position ("the second one") is added only if slice 1's plan finds the order reliable | one file that matches no input refuses the whole message (`design-rulings.md`, R54). The answer never writes a file's name, which is the sender's text and can hold a patient's name: it says the count of unmatched attachments and each one's kind, and lists the input names the package accepts (`design-rulings.md`, R96, which narrows R54's "is told which file"; `design-32/02-formats-and-inputs.md` § 6.3). See Not sure 5 |
| new (added 2026-12-23) | the answer to an email with two files for an input that takes one | *"Two of your attachments are for \<input title\>, which takes one file, so nothing was run. Send one of them and send the message again."* | two files for one single input refuse the message (`design-rulings.md`, R111). The sentence names the input by its `title`, which is package text, and no file name (R96; rule 2). Part 02 listed "what the sender is told" here as open |
| new | the answer to an email that leaves out a required input with no default | *"This workflow needs \<input title\>, and the message didn't include it. Add it and send the message again."* | the job is refused at its start and the sender is told (`design-32/02-formats-and-inputs.md` § 6.3). No clinician sentence of 31 says this; whether an author sentence of 31 is reused was not checked |

### During the run

| Id | Where the clinician sees it | The proposed 32 wording | Why |
|---|---|---|---|
| new | the failed job, when a detector or a service stayed busy | *"\<Detector or service title\> stayed busy for \<n\> minutes. Run the workflow again later."* | for `detect` and `retrieve` steps there is one new set of sentences, naming the detector or the service (`design-32/04-nodes-and-producers.md` §§ 4.5 and 11.1). Modelled on S09-010 |
| new | the same, after repeated failures | *"\<Detector or service title\> \<timed out \| returned an error \| couldn't be reached\> \<n\> times in a row. Run the workflow again later."* | the same; modelled on S09-011 |
| new | the same, access refused | *"\<Detector or service title\> refused this engine's access. Tell the operator."* | the same; modelled on S09-020 |
| new | the same, something not found | *"\<Detector or service title\> couldn't find something this workflow needs. Tell the operator."* | the same; modelled on S09-021 |
| new | the same, text too long | *"This step's text is too long for \<Detector or service title\>. Shorten the inputs and run the workflow again."* | the same; `too_long` is also a text over a detector's size limit (`design-32/04-nodes-and-producers.md` § 4.5). Modelled on S09-023 |
| new | the same, request rejected | *"\<Detector or service title\> rejected this step's request. Tell the operator."* | the same; modelled on S09-024 |
| new | the same, a redirect | *"\<Detector or service title\> sent this step's request to an address this engine doesn't allow. Tell the operator."* | the new kind `redirected`, on `detect` and `retrieve` steps only (`design-32/04-nodes-and-producers.md` § 11.1) |
| new | the same, a reply that does not fit | *"\<Detector or service title\>'s reply for this step wasn't in the form this workflow expects. Tell the operator."* | a well-formed reply that fails the format always fails the step (`design-32/04-nodes-and-producers.md` § 4.5). Not ruled: that this case has a clinician sentence of its own |
| new | the failed job, when a step came out empty and the author wrote no sentence | *"\<Subject\> came out empty. Check the inputs and run the workflow again."* | the engine's own sentence for an empty value does not exist yet and goes to this review (`design-32/04-nodes-and-producers.md` § 10.5; `design-32/07-checks-deliverables-delivery.md` § 2.5). See Not sure 6 |
| new | the row of a step skipped because nothing that reads it ran (from Milestone 41) | *"not needed: \<reader's title\> doesn't apply"* | the design's own example is "not needed: urgent_letter doesn't apply"; the line waits for Milestone 41 (`design-32/05-loops-functions-gates.md` § 7.9) |

### Deliverables and checks

| Id | Where the clinician sees it | The proposed 32 wording | Why |
|---|---|---|---|
| new | the row of a document composed empty and held, when the author wrote no sentence | *"\<Deliverable title\> came out empty, so it was not sent."* | the engine's own sentence for `hold` (`design-32/07-checks-deliverables-delivery.md` § 2.5; `design-rulings.md`, R46). See Not sure 6 |
| new | the failed job, when a document was composed empty and the author chose to fail | *"\<Deliverable title\> came out empty, so the job stopped. Check the inputs and run the workflow again."* | the engine's own sentence for `fail` (the same) |

### Release and copy

| Id | Where the clinician sees it | The proposed 32 wording | Why |
|---|---|---|---|
| new | the release screen, when the check failed | *"This document was blocked because a check failed. If you release it, it is sent to \<destinations\> now. A release can't be undone."* | the clinician sees the check's result and releases; a release sends at once and is final (`design-32/07-checks-deliverables-delivery.md` §§ 6.1 and 6.2; `design-rulings.md`, R42) |
| new | the release screen, when the check could not run | *"This document was blocked because its check could not run, so nothing has checked it. If you release it, it is sent to \<destinations\> now. A release can't be undone."* | the screen says the check did not run (`design-32/07-checks-deliverables-delivery.md` § 6.1) |
| new | the release screen, when no destination can be sent to | *"If you release it, nothing is sent, and you can copy it. A release can't be undone."* | a document whose only kind is `emr` or `zip` gets Copy and nothing more (`design-32/07-checks-deliverables-delivery.md` § 6.2) |
| new | the reason field | *"Why are you releasing it?"*; beneath it: *"Your reason is kept until 7 days after the job finished. After that only its hash is kept."* | the reason is required free text. Its text is stored with the job's text and removed by the same sweep, seven days after the job; the clock is the job's, in line with R35. Its hash, who and when are kept for life, and the job's owning account may read the text while it exists (`design-rulings.md`, R107; `design-32/07-checks-deliverables-delivery.md` §§ 6.1 and 6.4; `design-32/08-record-and-patient-data.md` §§ 7.5 and 9.3). A reason written on day six is kept for one day, so the sentence says "until 7 days after the job finished" and not "for 7 days". It is never repeated in a sentence (rule 2) |
| new | the release screen, when the reason is empty | *"Write a reason before you release the document."* | an empty or white-space reason is refused, at the door and on the screen (`open-decisions-proposals.md`, E69, as stated in `design-32/07-checks-deliverables-delivery.md` § 6.1) |
| new | History, on a blocked document in a failed job | *"This document can't be released or copied because the job failed. You can read it here for 7 days after the job."* | `design-rulings.md`, R43 |
| new | the answer to a release after seven days | *"This document can no longer be released: its text was deleted 7 days after the job finished."* | a release is possible only while the blocked text exists (`design-32/07-checks-deliverables-delivery.md` § 6.1). Modelled on A12-002 |
| new | the answer to a release by another account | **Withdrawn 2026-12-26 (R714).** The answer is "not found", the same as for a job that does not exist (R166); this sentence would tell another account that the job exists. It read: *"Only the account that ran this job can release this document."* | only the signed-in user of the job's owning account (`design-32/07-checks-deliverables-delivery.md` § 6.1) |
| new | the answer to a second release | *"This document has already been released."* | a release is final and cannot be made again (`design-rulings.md`, R42) |
| new | History, after a release whose delivery failed | *"Couldn't send to \<destination\>. Copy the note instead."* (S09-017, reused) | a failed delivery after a release is treated as any delivery, with History's line to copy the note (`design-rulings.md`, R41). No new sentence is needed |
| new | beside a blocked document's text, where Copy is prevented | *"This document is blocked, so it can't be copied. Release it first."* | a blocked document's text cannot be copied until it is released (`design-32/07-checks-deliverables-delivery.md` § 7). Not checked: whether 31's page already says something here |
| new | after a copy that could not be recorded | *"The text was copied, but the copy couldn't be recorded. This page will keep trying."* | a copy goes ahead when its recording fails, with a visible warning (`design-32/07-checks-deliverables-delivery.md` § 7) |
| new | the answer to a copy by another account | **Withdrawn 2026-12-26 (R714).** The answer is "not found", the same as for a job that does not exist (R166); this sentence would tell another account that the job exists. It read: *"Only the account that ran this job can copy this document."* | `design-rulings.md`, R37 |

**A note for the sitting (2026-12-27).** The first two drafts above say "it is sent to … now". `plan-35-release-and-log-screens.md` (D3, D10) does not use "now" and promises no arrival, since the page cannot know whether the job started with an address; its own draft is "Releasing sends it to: *PDF by email*. The log below shows what was sent." The drafts are left as written for the owner to choose.

### History and the record

| Id | Where the clinician sees it | The proposed 32 wording | Why |
|---|---|---|---|
| new | the log, a release | *"released by \<account email\> on \<date and time\>: the check had failed"*; *"released by \<account email\> on \<date and time\>: the check had not run"* | History shows the log, and the entry says which of the two it was (`design-32/07-checks-deliverables-delivery.md` §§ 6.1 and 8). An account with no email shows its id (`design-rulings.md`, R36). The reason is not shown in the line |
| new | the log, a delivery after a release | *"sent to \<destination\> on \<date and time\>"* | a `delivery` entry (`design-32/07-checks-deliverables-delivery.md` § 8). Not ruled: what the entry holds |
| new | the log, a copy | *"copied by \<account email\> on \<date and time\>"*; *"part copied by \<account email\> on \<date and time\>"* | the kinds `copy` and `copy_partial` (`design-rulings.md`, R23) |
| new | beside the hashes | *"To check a file you received, compare its SHA-256 with the one shown here."* | Milestone 40 shows the hashes, and a holder compares with any SHA-256 tool (`design-32/07-checks-deliverables-delivery.md` § 9) |
| new (added 2026-12-23) | History, on a job started as a rerun: the verdict | *"This rerun matches the earlier job."*; *"This rerun differs from the earlier job."*; *"This rerun could not be compared with the earlier job."* | the verdict is `matches`, `differs` or `cannot_compare`, and nothing is said when the job is not a rerun (`design-rulings.md`, R157). Not ruled: that History shows the verdict in Milestone 40; History's line for the comparison is left to the plan (part 10, K33) |
| new (added 2026-12-23) | the same, beside a step that could not be compared: the reason | *"not compared: the workflow's version is not the same"*; *"not compared: the inputs are not the same"*; *"not compared: the engine's version is not the same"*; *"not compared: this step read something different"*; *"not compared: your profile changed between the two jobs"*; *"not compared: the service that reads documents changed version"* | one for each value of the `reason` enum, in its order: `package_version`, `input_hash`, `engine_version`, `reads`, `profile`, `service_version` (`design-rulings.md`, R155 and R232, which dropped `edition` and its sentence on 2026-12-25). A step expected to differ still shows its outcome and does not count in the verdict (R158); no sentence is drafted for saying so |
| new | the record, on an input that an email left out and that took its default | *"the default was used: the message didn't include it"* | the record says the door applied the default (`design-32/02-formats-and-inputs.md` § 6.3). Not ruled: that History shows this in Milestone 40 |

## Checked against the plans and the rulings (2027-01-02)

Ten readers, none of whom wrote a plan, read plans 01 to 47 and `design-rulings.md` R165 to
R1066 against this file. Each wording quoted here was then searched for in its plan, letter for
letter, by the agent: 49 of 49 were found. A plan is cited by its decision, task or section.
"The builder's" means the plan names the case and leaves the words to the builder as a draft
for this review; such a sentence has no wording anywhere yet.

### 1. Points that cut across many rows

1. **A number of days.** R723: "Sentences that say "7 days" go to slice 6's review; every rule
   in the plan uses the account's own setting." Four rows name 7: A12-002, the reason field's
   second line, the blocked document in a failed job, and the release after seven days.
   `plan-34`'s own draft for the last drops the number: "This document can no longer be
   released: its text was deleted."
2. **Who a file's refusal names.** The file rows say "The file for \<input title\> …".
   `plan-04` (Review Focus 2, `FileIntake.Take` "is given no title"), `plan-08` (Global
   Constraints: a sentence to a sender "holds a count, a file's kind from a closed list of
   words, and input ids") and `plan-11` ("names the input's id, a row number and a column")
   give no title to a file's sentence. The shared loop names an input by its id and a file by
   its position among several.
3. **31's file sentences are kept for what 31 already refuses.** For a locked PDF, a damaged
   PDF, too many pages, an empty file, `busy` and `timed-out`, plans 05, 06, 10, 11 and 12 say
   "31's sentence" (`DocumentExtractionCopy.cs`), for example "This PDF is password-protected.
   Remove the password and try again, or paste the text instead." The drafts in "Inputs and
   files" are other words for the same cases.
4. **"Publish a new version of the workflow", said to a clinician** (Not sure 9). It ends
   S07-003, S07-004, S07-005, S09-008 and three new rows. Plans 24 to 30 add seven start
   refusals of one meaning, "publish the package again", with no wording (R877, R963; dev only
   while 32 is a preview), which `plan-41` puts before the owner as one group.
5. **The start check also ends a job as failed.** R921, R941, R942 (`plan-40`, `plan-47`): a 32
   job re-checks its models, services and detectors after a drain wait, and one that fails ends
   failed with the same sentence. So the model-version and edition rows are also a failed
   job's sentence, where "Publish a new version…" is not the remedy: the clinician starts the
   job again.
6. **A refused model is named** by its catalogue entry's `title` (R1045; `plan-13` D9). The
   model-version row names no model, and the refused model may be a detector's (`plan-16`).
7. **"specVersion" on a clinician's page** (rule 7). `plan-47`'s refusal, `plan-42`'s two
   Verify lines and its six notes on Help and Profile all say it.
8. **Not shown in Milestone 40** (R25, with the exceptions ruled): the rerun verdict and its
   reasons (R796; `plan-32`, "What the Web shows"); History's words for a skipped flow node, for
   `not_needed` and for a generated classifier (plans 24, 25, 26); a deliverable's empty
   sentence in History (`plan-36`: in the downloaded record only); the reason's text (R709);
   "the default was used" (History prints the stored origin word `default`, plans 07 and 08).
   The rows stay for Milestone 41 and are not built as lines by any plan of 40.
9. **Only 32's copy changes.** A ruled change to one of the 63 is applied to V32's sentence;
   a 31 job keeps 31's words until 31 ends (`plan-45`, Global Constraints). `plan-01` copies
   every 31 sentence unchanged and `plan-02` D12 changes a renamed member's word "and nothing
   else", so the nine "proposed changed" rows are built by no plan before Task 2.

### 2. What the plans and rulings say of a row

| Row | Finding | Source |
|---|---|---|
| S09-015 | The limit is `jobCalls`; the sentences "say "calls", not "agent calls"". The draft's "calls to models and services" is wider than the plan's word | R206, R409; `plan-15` D3, D4 |
| S08-005 and its copies | Also said of a `for`, `while`, `if` and `case` node, and where the rule gave `null`. A `nothing_to_run` row has no false condition to print. A loop skipped whole opens no item rows, so S04-003's per-item reason is not seen there | `plan-24`; `plan-25`; R175, R640 |
| S04-008 | Its example's wrapper is unwrapped at 32; the words stand, on the child's row | `plan-24`, step 54 |
| A12-006 | Also what Create shows for a `document` or `image` input, which is not fillable by design, on an optional input too; "Tell the operator." is then said for nothing wrong. Not stated by the plan that it is this sentence | `plan-04` Task 7 ("the page's existing words"); R369 |
| A09-002 | May now be met through a long note on a `detect` step | `plan-16` D21; R1020 |
| A12-002 | Reused as the copy door's answer once the text is gone; see 1.1 | `plan-33`, copy table row 6 |
| S06-034, S09-017 | Gain a place: the log's line for a `not_sent` and a `failed` delivery entry | `plan-35`, the log's table |
| The five migration notices | The 30 to 31 migration and its report are not copied to V32 (`plan-01` D1); 31's frozen code still holds them for 31 packages. `v32/sentences.json` is made from `v31/` and no plan takes them out | `plan-01` D1, Task 4 |
| New: locale | Refused only where `needs.locale` is true (the manifest leaves the locale open and the package uses it). The setting is a card on the Profile page, not "account settings" | R427, R439; `plan-09` D6, D10 |
| New: model version | See 1.5 and 1.6. No row for a model with no setting or a malformed one, where nothing was "published for another version" and the operator sets the setting | `plan-13` D9, D14; R488 |
| New: edition | Also refused where the edition setting is absent. Also said at a rerun (R231). Its wording is R224's, letter for letter | `plan-15`; R224 |
| New: refusal below 32 | The second candidate is `plan-47`'s, letter for letter. The first names the package and cannot go to an email sender (R973); a ruled wording that names the package is a block in `plan-47`. Also said to an email sender, at the form door, at a rerun (R824), at a reschedule, and as the failure of a parked job Resume ends (R837). Since R977 the account's own package reaches 32 when its owner imports and publishes it | `plan-47`; `plan-45` |
| New: file rows, "Create, or the answer to an email" | For a `document` input neither place holds in Milestone 40: Create shows it not fillable (R369) and it starts by the API, and by email after area 05. A transcript or rows input is filled on Create (R460, R475) | plans 04, 42 |
| New: unreadable file | Split in three by the plans: a damaged PDF takes 31's sentence; a Word file gets one builder's draft for each of `corrupt`, `expands_too_large`, `nested_too_deep`, `sub_documents`; a file the service refuses gets its own | `plan-05` D10; `plan-06` D18; R393, R396 |
| New: password | A locked PDF takes 31's sentence. An encrypted Word file is "a file of the wrong kind". For a workbook, encryption and the old `.xls` kind share one sentence | plans 05, 06; `plan-11`; R453 |
| New: old Word, DICOM, archive | `plan-04` names one sentence, "a file of the wrong kind", for a `document` input. No plan names a DICOM sentence | `plan-04` D12, D16 |
| New: recording not set up | 31's sentence is reused: "This is a recording, and audio transcription is not enabled here. Upload the transcript as text, .vtt or .srt instead." | `plan-10` D5 |
| New: file over a limit | The numbers are ruled: 10 MB a file, 20 MB a job, 256 files an input, 100 pages, 256 KiB of text, 50 million pixels, 256 rows and 4,096 values. The image limit is a count of pixels, not a width and height. No draft for the job's total, the text, the OCR pages, or rows and values. A PDF over the pages takes 31's sentence | R183, R206, R463, R471; plans 04, 07, 11, 12 |
| New: spreadsheet rows | The input is named by its id; an unknown column by its letter or number, never its header; a known column by the property's `title`, or its id where the title is empty; the row number counts from 1 below the header; hidden sheets are counted; a missing column refuses only for a property that is not nullable. What fits a cell is ruled (R452, R469) | `plan-11` D2 |
| New: email, unmatched attachment | "never a name, never a position". Ignored kinds (a signature file, a calendar invite, a contact card) are not counted. The kind words are the closed five: "a PDF", "a Word file", "an image", "a text file", "a file of another kind" | `plan-08` D8, D11; R96, R417 |
| New: email, two files for one input | The sender is told "how many files named it and the input's id": a count, not "Two", and the id, not the title | R411; `plan-08` |
| New: redirect | Every redirect is refused, "even to an allowed host", and there is no list of allowed hosts. "an address this engine doesn't allow" is not what happens | R512, R513; `plan-15` D9 |
| New: reply that does not fit | No plan drafts a clinician sentence for it. An invalid reply fails the node at once and the row's `invalid.reason` names a member and a rule; it also covers a detector reporting another model version, a category outside its list, and a concept the map refuses | plans 15, 16, 19; R525, R1023 |
| New: text too long | A detector only, found before sending: more than 125,000 code points. It does not apply to a `retrieve` | `plan-15`; `plan-16`; R509, R524 |
| New: a step came out empty | R595's draft is other words: "A value this step needed came out empty.", with no subject and no instruction, for a `computed` and a `call` node. It is said where the author wrote `"sentence": true` with `fail`, not "wrote no sentence". `retrieve` and `detect` have a builder's draft (`plan-15` D12) | `plan-20` D13; R595, R518 |
| New: "not needed" | `plan-25` stores a reason in Milestone 40 in other words, and the readers are keys in `notNeededBy`, not one title. See section 3 | `plan-25`, D7; R175 |
| New: the two deliverable "came out empty" rows | Taken by `plan-36` D9 as written. Used "when the header says `true`". In Milestone 40 only in the downloaded record | `plan-36` |
| New: release screen, check failed and could not run | `plan-35` D3, D10: the box does not say "now" and promises no arrival. Its draft: "Releasing sends it to: *PDF by email*. The log below shows what was sent." A release goes to the address read when the job started, or to the sender of an emailed job, or nowhere (R706, R722) | `plan-35`; `plan-34` |
| New: reason field | Built as written (`plan-35`). No screen shows the reason's text in Milestone 40 (R709). The bound is 2,000 code points (R708) | plans 34, 35 |
| New: reason empty; second release | Both are `plan-34`'s wording, letter for letter. The page treats `already_released` as success and shows no sentence (`plan-35` D4) | plans 34, 35 |
| New: blocked document in a failed job | The door's draft is shorter: "This document can't be released because the job failed." A cancelled job is told the same. A document released by its checks in a failed job can be copied (R721) | `plan-34`, check 6 |
| New: release after seven days | `plan-34`: "This document can no longer be released: its text was deleted." | `plan-34`, check 9; R723 |
| New: Copy prevented | `plan-33`'s wording, letter for letter. "Release it first." cannot be done in a failed or cancelled job, where there is no Release box | `plan-33`, copy table row 5; `plan-35` |
| New: copy not recorded | `plan-35`'s wording, letter for letter. The page stops trying on `seal_failed`, `log_broken` and `log_full` | `plan-35`; R710, R908, R935 |
| New: the log, a release | `plan-35`: "Released by *account* on *date*: the check had failed." and "…: the check could not run." A capital, a full stop, and "could not run" for "had not run" | `plan-35`, D7 |
| New: the log, a delivery | `plan-35`: "Sent to *destination* on *date*." What an entry holds is ruled (R284, R926, R964). Six more cases have lines of their own; see section 3 | `plan-35`; `plan-33` |
| New: the log, a copy | `plan-35`: "Copied by *account* on *date*." and "Part copied by *account* on *date*." Every hand selection is a partial copy, the whole note included (R301) | `plan-35` |
| New: beside the hashes | `plan-37`'s wording, letter for letter. It holds for an attachment; a message body and a file inside a bundle cannot be checked so (R734, R735) | `plan-37` |
| New: rerun verdict and reasons | Not shown in Milestone 40 (R796). The plan's order of the reasons differs, and some rows that cannot be compared get no reason (R680) | `plan-32` |
| The two withdrawn rows | Stay withdrawn (R714) | `plan-33` D10 |

### 3. Worded in a plan or a ruling, and no row here

Each is a draft unless marked. "Match" rows are not repeated.

| Wording | Where the clinician sees it | Source |
|---|---|---|
| "A value this step needed came out empty." | a failed step, `onEmpty` `fail` with the engine's sentence | R595; `plan-20` D13 |
| "Nothing that reads this step needed it on this job." | a row's reason, `not_needed` | `plan-25` D7 |
| "The choice made here left no step to run." | a row's reason, `nothing_to_run` | `plan-25` D7; R175 |
| "A quote in the reply was not found in the text it names." | a failed `quoted` step | `plan-17` D10 |
| "not placed" (ruled) | History, a part or snippet never placed, in place of "substituted, not sent" | R662; `plan-28` |
| "detected by a model" | History, a `detect` row's label | `plan-16` D16 |
| "Used by packages that leave their language open. It sets how dates are written." | Profile, the locale card's note | `plan-09` D17 |
| "This input takes one spreadsheet. Send one CSV or XLSX file." | two files on one rows input | `plan-11` D14; R1028 |
| "The record isn't sealed yet. This page will keep trying." | the copy door, before the seal | `plan-33` |
| "The record isn't sealed yet." | the release door, before the seal | `plan-34`, check 5 |
| "This document has no text to copy." | Copy on a held, failed or skipped document | `plan-33` |
| "This job's log is full, so the copy wasn't recorded." | Copy at the log's bound of 1,000 | `plan-33`; `plan-35`; R710 |
| "The copy couldn't be recorded just now. This page will keep trying." | the copy door, busy | `plan-33` |
| "This copy wasn't recorded: it wasn't all from one note." | a hand selection not wholly inside one released note | `plan-35`; R725 |
| "The job has no row with that key." | the copy and release doors | plans 33, 34 |
| "The service is being updated. Try again in a few minutes." | the release door during a drain | `plan-34`, check 2; R718 |
| "The reason is too long. Use at most 2,000 characters." | the release screen (Not sure 14) | `plan-34`, check 4; R708 |
| "This document is not blocked." | the release door | `plan-34`, check 8 |
| "This document can't be released: its workflow can't be read. Tell the operator." | the release door | `plan-34`, check 9a; R933 |
| "The release couldn't be made just now. Try again." | the release screen, busy or unreachable | plans 34, 35 |
| "Your account can't release documents yet." | the release screen, an account not yet verified | R726; `plan-35` |
| "Releasing sends it to: *PDF by email*. The log below shows what was sent." | the Release box | `plan-35` D3 |
| "Could not be sent to *destination*: the release did not start after three tries. Copy the note instead." | the log | `plan-35`; R964 |
| "Could not be sent to *destination* on *date*: its text had been deleted." | the log | `plan-35` |
| "The log does not show whether this was sent to *destination*." | the log, a destination with no entry | R1044; `plan-35` |
| "\<title\> was not sent: it is blocked. Open it in History." and "\<title\> was not sent: it is held. Open it in History." | every delivery email of a 32 job (Not sure 13) | `plan-37` D6; R190, R738 |
| "sent as a link only: nothing released goes by mail" | History, a delivery row's reason | `plan-37` D14; R860, R892 |
| "Consultologist job \<the full job id\>" (ruled) | every page of a PDF, bottom left | R189; `plan-37` D10 |
| "Message body: \<bodyHash\>" and "\<name\>: \<hash\>" | History and the log, the hashes | `plan-37`; R742 |
| "The job failed. A message saying so was sent to \<destination\> on \<date and time\>." and "…could not be sent." | the log, a failed job's message | `plan-37`; R749 |
| "Not started: this version no longer runs" | the history line of a job Resume ended below 32 | `plan-47`; R970 |
| "This run's log could not be read, so a deliverable released by hand is not listed." | Create, the previous-run picker | `plan-42` § 2; R789 |
| "This run could not be read." | the same picker, a run of any version | `plan-42` § 2; R805 |
| "This page cannot check a record of specVersion \<n\>." and "This page cannot check a record that does not say its specVersion." | History, Verify | `plan-42` § 3; R801 |
| "Verify: not checked" | History, Verify's heading | `plan-42` D9b; R911 |
| "This section applies only to consults run with a specVersion 31 or 32 workflow." and "… a specVersion 32 workflow." | Help | `plan-42` § 4; R800 |
| "Only specVersion 31 and 32 workflows use your time zone." and "Only specVersion 32 workflows use your time zone." | Profile, the time-zone card | `plan-42` § 4 |
| "Only specVersion 31 and 32 workflows use these details." and "Only specVersion 32 workflows use these details." | Profile, the letter-details card | `plan-42` § 4 |

Kept from 31 and in none of the 63, since 31's list does not mark them `clinician`: the file
sentences of `DocumentExtractionCopy.cs`; "The record isn't available yet. Try again."
(reused where a log's chain is broken, where trying again cannot help); "No document could be
sent: … was not released."; the failed job's message "Your consult could not be completed. …";
"This run lists no deliverables."; "Workflow package registry is unavailable."; S07-006,
S03-040 and S03-041, which can fail a node in a clinician's job.

### 4. Cases that get a sentence whose words are the builder's

None has a wording to rule on yet. They come to the owner in `sentence-review.md`.

- **Starting a job:** a model with no setting or a malformed one; a service's address missing,
  address not allowed, key missing, and no code for the entry; a detector's address; a quoting
  workflow on a host that cannot compose characters; a package that pins `text_writer@48`; the
  seven "publish the package again" refusals (plans 24 to 30).
- **Files:** a typed value on a file input; a file of the wrong kind; a document on an input
  with `extract: null`; a scan on `ocr: false`; a zip that expands past the bounds; the four
  Word reasons; an HTML file on a Markdown extraction; the converter not set up, and not
  answering; a text-layer word in no region; under the OCR minimum; the four image refusals
  (`not_an_image`, `more_than_one_frame`, `too_many_pixels`, `damaged`); an audio file on a
  text input.
- **Spreadsheets:** merged cells, a filter or hidden rows, an error cell, a formula with no
  stored value, a date-styled cell under a number column, a `sep=` line, a quote fault, rows
  of unequal length, an empty or repeated header, over 256 rows or 4,096 values, "format the
  column as Text", "save the file as CSV UTF-8", "the separator must be a comma", "not a
  workbook", a macro workbook or a template.
- **Email:** more attachments than the reader could list ("too many", with no number, R1015).
- **Reruns:** a file is gone (R410); the four refusals of a named source (`plan-32`).
- **During the run:** the two sets of failure sentences for a `retrieve` and a `detect` step,
  naming the service or the detector by its entry's `title` (the rows here are the drafts
  beside them); Help's entry for `redirected`.
- **Release:** the Release box's sentence for each kind of block and for a kind with no
  channel (the rows here are the drafts beside them); the link-only message's body.

## Ruled at the first sitting

Ruled by the owner ahead of the build (`design-rulings.md`, from R1067). Each is copied into
`sentence-review.md`'s `Ruling` and `Ruled wording` columns once area 18c has built it.

### Round one, 2027-01-02 (R1067 to R1075)

| Ruling | What is ruled |
|---|---|
| R1067 | A sentence that said "7 days" says "\<n\> days", the account's own number: A12-002 *"The text was deleted \<n\> days after the job finished. Its hash is kept."*; the reason field *"Your reason is kept until \<n\> days after the job finished. After that only its hash is kept."*; the blocked document in a failed job; the release after the days |
| R1068 | A file's refusal and a sentence to a sender name an input by its id, not its title |
| R1069 | 31's own sentence is said for a locked PDF, a damaged PDF, too many pages, an empty file, a busy or slow reader, and a recording where transcription is off; the drafts here for those cases are withdrawn |
| R1070 | S07-003, S07-004, S07-005 keep "Publish a new version of the workflow to run it on this engine."; the seven "published before a switch" refusals are one sentence with that ending |
| R1071 | *"This workflow (\<package\>@\<version\>) was published for another version of \<model title\> than this engine runs. Run it again; if it is refused again, tell the operator."* The edition refusal: *"This workflow (\<package\>@\<version\>) was published for another edition of \<service title\> than this engine uses. Run it again; if it is refused again, tell the operator."* |
| R1072 | The refusal below specVersion 32: *"This workflow is in an older format that no longer runs. Ask the operator to migrate it."* |
| R1073 | Not ruled now, for Milestone 41: the rerun verdict and reasons, History's "not needed" line, "the default was used" |
| R1074 | The Release box: the block's sentence (*"This document was blocked because a check failed."* or *"This document was blocked because its check could not run, so nothing has checked it."*), then `plan-35`'s *"Releasing sends it to: … The log below shows what was sent."*, then *"A release can't be undone."* The log: *"Released by \<account\> on \<date\>: the check had failed."*, *"…: the check could not run."*, *"Sent to \<destination\> on \<date\>."*, *"Copied by \<account\> on \<date\>."*, *"Part copied by \<account\> on \<date\>."* |
| R1075 | A step that came out empty: *"A value this step needed came out empty. Check the inputs and run the workflow again."* |

### Round two, 2027-01-02: the 63 (R1076 to R1082)

| Ruling | What is ruled |
|---|---|
| R1076 | The 49 rows proposed unchanged: clear (A12-002 with R1067's number; S04-005 by R1079) |
| R1077 | S06-032, A12-006, S06-037: clear as drafted |
| R1078 | S09-015: *"The job reached \<limit\> calls, the most this engine runs for one job."* |
| R1079 | S04-005: *"stopped after \<n\> passes, the most allowed; its condition still held"* |
| R1080 | S07-017, S04-002, S08-002, S04-077, S06-006: changed as proposed in their rows |
| R1081 | S10-005, A11-015, A11-018, A11-019, A11-020: no 32 wording |
| R1082 | `plan-42`'s three notes, two Verify lines and the heading "Verify: not checked": as the plan drafts them |

### Round three, 2027-01-02: new at 32 (R1083 to R1091)

The wordings are in `design-rulings.md` under each number.

| Ruling | What is ruled |
|---|---|
| R1083 | Eight rows a plan holds letter for letter: clear |
| R1084 | The six failure sentences of a detector or a service: clear as drafted; "text too long" for a detector only |
| R1085 | The redirect: *"\<Detector or service title\> answered this step's request with a redirect, which this engine does not follow. Tell the operator."* |
| R1086 | "a reply that does not fit": the draft is withdrawn, and the case is ruled after area 18c |
| R1087 | The four answers to an email, with input ids, no position, and a new one for too many attachments |
| R1088 | `plan-37`'s two lines for a blocked or held document in a delivery email: clear |
| R1089 | The release and copy doors' answers: clear as plans 33 to 35 draft them, but *"This document couldn't be found in the job."* and the release after the days with *"\<n\> days"* |
| R1090 | The log's four other lines: clear as plans 35 and 37 draft them |
| R1091 | The picker's two lines, "detected by a model", the quote sentence and the locale refusal: clear. The locale card's note: *"Used by workflows that leave their language open. It sets how dates are written."* |

### Round four, 2027-01-02: the file rows and the open points (R1092 to R1099)

| Ruling | What is ruled |
|---|---|
| R1092 | Five file drafts stand with the input's id; the image limit is a count of pixels |
| R1093 | The drafts for an old Word file or one with macros, a DICOM file and an archive: withdrawn; the one "wrong kind" sentence is ruled after area 18c |
| R1094 | The four spreadsheet answers with the input's id, the unknown column by its letter or number, "counting hidden ones"; and `plan-11`'s "This input takes one spreadsheet. Send one CSV or XLSX file." |
| R1095 | *"If you release it, nothing is sent, and you can copy it. A release can't be undone."*: clear |
| R1096 | A check is named by its id in Milestone 40 (Not sure 7) |
| R1097 | "isn't set up for this account" keeps 31's words (Not sure 11) |
| R1098 | "stopped early at \<position name\>" uses the name History shows for the item's row (Not sure 4) |
| R1099 | Not sure 1, 3, 6, 8, 9, 10 and 15 are closed |

**For the second pass, after area 18c:** section 4 above; the "wrong kind of file" sentence;
a reply that does not fit; Create's words for a file input it cannot fill; and any row built
in other words than ruled.

### After the sitting, 2027-01-02 (R1100 to R1106)

| Ruling | What is ruled |
|---|---|
| R1100 | The two sentences about a past deletion name no number: A12-002 at 32 is *"The text was deleted after the job finished. Its hash is kept."*, and the release after the days is *"This document can no longer be released: its text was deleted."* The reason field's line and the blocked document in a failed job keep "\<n\> days". It amends R1067 and R1089 |
| R1101 | The ruled wordings are written into plans 04, 05, 06, 08, 09, 10, 11, 13, 15, 16, 20, 33, 34, 35 and 47 as their drafts, so the builder builds them from the start |
| R1102 | Plan 04's count refusal names the input's id |
| R1103 | The file-size and image-pixels sentences stay the builder's words; they are taken out of R1092 and come to the second pass |
| R1104 | At Resume the gate passes 30 or 31 for a parked job; the refusal names no version |
| R1105 | A step that fails on its first failure: *"\<Detector or service title\> is busy. Run the workflow again later."* and *"\<Detector or service title\> \<timed out \| returned an error \| couldn't be reached\>. Run the workflow again later."* |
| R1106 | The unmatched-attachment answer: *"\<n\> of your \<total\> attachments (\<kinds\>) don't match anything this workflow takes, so nothing was run. Name each file after what it is for (\<input ids\>) and send the message again."* It amends R1087 |

## Not sure

Each point names what the right wording depends on.

**As of 2027-01-02:** point 2 is settled (R194); point 5 is settled against a position
(`plan-08`: "never a name, never a position"); point 8's name is settled, `jobCalls` (R206,
R409), and what a clinician should do at a limit is not; point 12 is settled, Copy copies the
composed text, the Markdown source (R188); point 13 is drafted by `plan-37` (section 3 above);
point 14 is settled at 2,000 code points, with a draft (R708; `plan-34`); point 16 is settled
in effect, since a `detect` step names the detector and a `retrieve` step the service, and no
case has both (plans 15, 16). Points 1, 3, 4, 6, 7, 9, 10, 11 and 15 are open; sections 1 and 2
above say what bears on each.

1. **The count's basis.** 63 is right only when the 14 area sentences are counted with the 49 of
   the counted list. If the owner's 63 meant rows of `sentences.json`, the number is 49, and the
   14 `A` rows here are extra.
2. **S04-005, a `while` that reaches its bound.** What a `while` does at `stop.max` is not
   stated as 32's rule and is left to slice 6's plan (`design-32/10-open-and-unmeasured.md`,
   K42). **Stale since 2026-12-24:** R194 ruled it; a `while` at `stop.max` does what it does
   at 31 (it completes, `.stopped` reads `bound`, the row carries the reason sentence). No
   plan needs to hold it. The sentence is kept as 31's. A plainer wording, if the rule stays:
   *"stopped after 3 passes, the most allowed; its condition still held"*.
3. **The five migration notices (S10-005, A11-015, A11-018, A11-019, A11-020).** They are
   proposed retired because each speaks of the 30 to 31 migration by number, and R61 says the
   engine builds no notice for 31 to 32. Not checked: whether the 32 build still carries the 30
   to 31 report, in which case they stay as they are and are not 32's to reword. No ruling
   retires them; `names.md` ruling 19 retires only S05-052, S05-032 and S09-013.
4. **S04-001 and S06-004, the position name.** Part 05's example writes "stopped early at Prior
   letter 2", the loop's `title` and the position. Not ruled: whether an item that is a file
   with its own `title` is named by that title here, or still by position as at 31 ("reasons
   name items by position, never by a drawn name"). At 32 no name is drawn from data, so either
   is safe.
5. **Settled by R96 (2026-12-22): the sentence never writes the file's name.** A file's name
   is written by the sender and can hold a patient's name, which rule 2 forbids in a sentence.
   R96 narrows R54's "is told which file": the sentence says the count of unmatched
   attachments and each one's kind, and lists the input names the package accepts. The
   position ("the second one") is added only if slice 1's plan finds that the mail service
   gives attachments in the sender's order. The first draft named the file, on R54, and was
   redrafted. The draft lists the input ids, which are package text.
6. **The engine's own sentence for an empty value.** The design says one does not exist yet.
   Not ruled: whether it is one sentence for every case or one each for a node, a held document
   and a failed document; the drafts give three. Also not ruled: how *held: empty* and the
   author's sentence sit together on the row from Milestone 41 (R46 says "beside its state").
7. **A check is named by its id** in S06-003, S06-037, S06-006, S08-007 and S08-008, as at 31.
   At 32 a check has a `title`. No ruling says History's banner shows it, so the id is kept; a
   title would be plainer for a clinician (rule 7).
8. **Three limit sentences give no instruction** (S09-015, A09-001, S04-078), against rule 4.
   No ruling says what a clinician should do at a limit, so none was added. Also not ruled:
   the new name of the limit of 500 calls (R52 leaves it to the plan), which the wording of
   S09-015 should match.
9. **"Publish a new version of the workflow"** (S07-003, S07-004, S07-005, S09-008, and the new
   sentence on the model's version) is addressed to a clinician who may not be the author.
   Kept as 31's. An ending such as "Tell the workflow's author." depends on whether a clinician
   always knows who that is.
10. **S07-005 names an agent only.** At 32 a workflow also names detectors, services and models
    from the catalogues (R71 to R75). Not ruled: whether a missing detector or service refuses
    the job with this sentence widened, or with S07-004.
11. **"isn't set up for this account"** (S06-034 and its two copies). In Milestone 40 no account
    can set up `emr` or `zip` (R58), so the words promise a setting that does not exist yet.
    Kept as 31's; *"not sent: \<Kind\> isn't available yet"* is the alternative.
12. **"Copy the note instead"** (S09-017) says "note" for every document. Kept as 31's. Which
    text Copy copies, the plain-text projection or the Markdown, is left to slice 5's plan
    (part 07 § 7) and does not change the sentence.
13. **What an email sender is told when their document is blocked, and after a release,** is
    left to slice 5's plan (part 07 § 11; part 10, K32). No draft is given.
14. **A reason that is too long.** The release reason has no length limit until slice 5's plan
    names a number (part 07 § 6.1). A sentence for it is owed then.
15. **What History shows in Milestone 40 is the smallest** (R25). The drafts for the log, the
    release screen, Copy and the hashes are Milestone 40's; the "not needed" line and the
    author's sentence beside *held* wait for Milestone 41.
16. **The names shown for a detector or a service.** The drafts use the catalogue entry's
    `title` (R71 gives every entry one; part 04 § 4.5 says "the name shown taken from the
    catalogue entry"). Not ruled: which of the two, the detector or its service, is named when
    both apply.
