# The detector's recordings

Made 2026-12-27 by the planning agent on the owner's word (R505, R523), for the first task
of `plan-16-detect.md`, which copies them byte for byte. Each text is fictional and written
for a test. Each `.json` is the service's final answer to that text, with the changes below.

## How each was made

One job with one document, as the plan's request table says: `POST
/language/analyze-text/jobs?api-version=2023-04-01`, the document `id` `1`, `language`
`en`, the task `Healthcare` with `modelVersion`, `loggingOptOut` `true` and
`stringIndexType` `Utf16CodeUnit`. The text is sent with `\n` line ends. The Language
resource is the one in Canada East (R508).

## What is changed in an answer

| Member | In the recording | Why |
|---|---|---|
| a finding's `name` | `Invented finding <n>`, numbered within the file | R523: a vocabulary's own name for a concept is not kept |
| a `links` id whose `dataSource` begins `SNOMEDCT` | `999`, six digits, and a last digit that fails SNOMED's check digit | R505, R523 |
| any other `links` id | `INV` and six digits | R505 |
| `jobId` | `recorded` | as the converter's recordings |
| the file's form | parsed and written again, indented by one space, `\n` line ends, one at the end | so that it can be read |

Nothing else is changed: every offset, length, `text`, category, assertion, relation,
score, `dataSource`, date and the `modelVersion` are the service's. A `text` is a piece of
the fictional text sent. An invented id is new at each place: the same real id does not
give the same invented id twice. The unchanged answers are kept outside the repository.

## The files

| File | The text | The answer shows |
|---|---|---|
| `01-clinic-note` | fictional note 1 of `docs/research/Detected-Producer-Test-Notes.md`, 1,550 characters | 86 findings, 43 relations, 44 with a name and links |
| `02-follow-up-note` | fictional note 7 of the same file, 1,367 characters | 66 findings, 43 relations |
| `03-assertions` | five sentences written for this | 14 findings, 5 relations; `certainty` `negative`, `negativePossible` and `neutralPossible`, `conditionality` `hypothetical` and `conditional`, `association` `other` |
| `04-astral-and-combining` | six lines with two characters outside the Basic Multilingual Plane, an emoji, a combining accent and a blank line | 11 findings; see below |
| `05-no-finding` | "Thank you for your letter. Kind regards." | `succeeded`, one document with no finding and no relation |
| `06-white-space` | two spaces, a line end, a space, a line end | `succeeded`, no document, and the document in `errors`: `InvalidArgument`, inner code `InvalidDocument` |
| `07-other-model-version` | the text of `03-assertions` | the one made to differ: asked with `modelVersion` `2023-04-01`, and the answer names `2023-04-01` |

## What the answers showed

- **The offset unit.** In every answer, each finding's `offset` and `length`, counted in
  UTF-16 code units, give exactly its `text`. In `04-astral-and-combining` the finding
  `grade 𝟐` has length 8 for seven characters, and every finding after an astral character
  is one further for each: a character outside the Basic Multilingual Plane counts as two.
  The plan's block on this point is cleared. The finding `nausée`, written with a combining
  accent, has length 7.
- **The model version** is named on every answer, in `tasks.items[0].results.modelVersion`,
  the failed document's answer included.
- **White space only** is not a failed job: the job succeeds and the document is in the
  task's `errors` (the plan's D11).
- **A relation** names its findings as `#/results/documents/0/entities/<n>`, from 0.

## What was also seen, and is not a recording

- Asked for `modelVersion` `latest`, the service answered as `2023-12-01` today.
- Asked for `2022-03-01`, it answered 400 and listed the values it takes: `latest`,
  `2022-08-15-preview`, `2023-01-01-preview`, `2023-04-15-preview`, `2023-04-01`,
  `2023-12-01`.
- The time of a job and the size of a reply are in [`timeout.md`](timeout.md), with the
  time limit the owner ruled from them.

## Not shown

Any assertion word not listed above; a `temporality` assertion; a document `warnings`
entry (every one is empty); a failed job; a text over the limit; `\r\n` sent; another
language; a real note.
