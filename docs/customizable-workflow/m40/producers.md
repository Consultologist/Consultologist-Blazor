# Milestone 40: extraction and production

What the owner has decided for the group on how a value was produced and how it can be verified:
the `producer` values and `reproducible`. The issues are #1438, #1439 with #1440 and #1441, #1415,
#1416, #1445 and #1466. Grilling started on 2026-12-01. Nothing here is a plan yet.

What is already fixed, from Milestone 39 (read on `m39-build`):

- **Formats are shape only, and every node writes `producer`** (ruling of 2026-11-18 on #1439). At
  31 the values in use are `generated` and `computed`; `grounded`, `extracted` and `attention` are
  reserved. `detected` replaces `attention` at the next spec version (the owner, 2026-11-30).
- **An input element records its `origin`** (`typed`, `document`, `previous-run`, `transcript`) and
  has no producer (part 02 § 1.3, part 08).
- **`reproducible` is written on every node and checked against a derived value:** `true` for
  `rendered` and `computed`, `false` for `agent` (part 02 § 1.1).

## Round 1 (2026-12-01): the `extracted` producer (#1438)

- **The engine records `producer: "extracted"` on the extraction step's row.** The author writes
  nothing more: an `extract` member that is not `null` already says it. The input element keeps
  its `origin`.
- **One value, `extracted`, for every way of reading a file.** The row says how: the method (read
  from the file by the engine's own code, or by a service), the converter and its version, and the
  service's model version.
- **A package cannot read the producer in this version.** It is in the record and History shows
  it, so the record already says whether an input was scanned. A condition or template reading it
  comes back with the confidence model (#1444).
- **Extracted text needs no conversion.** #1438 first proposed formats of its own
  (`ocrxt_markdown_block`), which raised whether one fits the other. Since the ruling, extracted
  text is `plaintext` or block Markdown, whichever `extract.format` states, the same format typed
  text has. That it was extracted is told by the producer on the row.
- **Confidence on the row:** the mean and the lowest word confidence per page when a service read
  the file, and `null` when the engine's own code did. Content Understanding returned a
  confidence for every word in the measurement of 2026-12-01 (mean 0.96 for the PDF, 0.95 for
  the scan). 31's per-account gate on mean confidence carries over unchanged. Per-word
  confidences are not stored.
- **A transcript file has an extraction row like a DOCX:** `extracted`, the method "read from the
  file", the parser and its version, `reproducible: true`. The transcript format is in
  [`input-kinds.md`](input-kinds.md) § Transcripts.
- **When the switch-gated speech-to-text path runs, its row is `extracted`,** like any other
  service read.

## `reproducible` (#1466)

- **The name stays.** A rename would touch every node of every package for no change in behaviour.
- **The definition is sharpened:** a re-run with the same reads and versions is expected to match,
  and a difference is a fault. `false` means a difference is expected and proves nothing. It is a
  check for later runs, not a promise that every run is the same.
- **An extraction step is `true`,** whether the engine's own code or a service read the file. The
  claim is "the same file, with the same converter and service version, gives the same bytes".
  The row records those versions, so a verifier compares like with like: a difference under the
  same versions is a fault, and under a new service version it is an expected change. A service
  read becomes `false` if the converter slice's check over days shows the service varies under
  one version.
- **An agent node may be `true`,** when the author expects the same output every time. It is the
  author's claim, with nothing further required at publish; the record marks it as claimed, and a
  verifier that re-runs it treats a difference as a fault. This replaces 31's rule that an agent
  is always `false`.
- **Left with #1466:** whether the member stays written or is derived where it can be; what else
  the engine might ask of an agent declared `true` (fixed settings, a cached reply); how it
  combines with run-dependence and retries.

## Round 2 (2026-12-01): the `grounded` producer (#1439)

`grounded` is for an agent node whose reply quotes what it read, where the engine checks each
quote. One correction to the round as first put: no format at 31 carries quotes. The registry's
`judgement` is `{ answer: boolean, reason: plaintext }`, and `verdict` is a package's own format in
`example-nested-note`. The evidence shape below is new.

- **The author writes `producer: "grounded"` on an agent node, and the engine checks it on every
  run.**
- **What `grounded` promises, and no more:** every quote written was found in what the node read.
  It does not say the quote supports the answer; that is left to a person in History, or to an
  author's own check or node (a second agent node reading the answer and the quotes is
  `generated`, and recorded as such). An absence cannot be quoted, so a "no" answer may have no
  quotes; an author can narrow that with a check the engine already has, for example one that
  fails when the answer is `false` and the draft contains "letrozole".
- **A quote is found by an exact match after a fixed normalisation:** Unicode form NFC, runs of
  whitespace collapsed to one space, case kept. Punctuation and Markdown are not normalised away.
  For a Markdown value the quote is matched against the source text, as `in` does. The rule has a
  version, recorded on the row.
- **Fuzzy search explains a failure and never passes one.** A near match can differ in the one
  word that matters (a dropped "not", "5 mg" against "50 mg"). When the exact match fails, the
  engine finds the nearest passage and records where the quote differs; the retry message carries
  that.
- **Quotes are checked against what the node itself read:** the inputs and node outputs named in
  its prompt parts. For an extracted input that is the extracted text. A quote found only in
  something the node did not read does not count.
- **A quote that is not found fails the node,** through its `onInvalid` like any invalid reply, so
  a retry can ask again. The value is never downgraded to `generated`.

### The `evidence` format

A registry format, `evidence`: a list of objects the model writes, each `{ source, quote }`.
`source` names one of the node's reads and `quote` is `plaintext`. A format carries evidence by a
member that references it:

```json
{
  "answer": true,
  "reason": "The plan starts letrozole.",
  "evidence": [
    { "source": "input.consult_draft", "quote": "start letrozole 2.5 mg daily" }
  ]
}
```

- **An empty list is allowed.** The record keeps the number of quotes, and an author who wants at
  least one writes a check for it.
- **The producer and the format agree, both ways.** Publish refuses a `grounded` node whose
  format, as narrowed at its use, has no evidence list, and a `generated` node whose format has
  one. Quotes that are written are then always checked.
- **A format has evidence in one of two ways.** A member `{ "$ref": "evidence" }` is always a
  list, and the format's node is `grounded` with nothing more written. A member that is the
  `evidence` list or `null` serves both producers, and each use narrows it with `x-evidence`
  (below). A format with no evidence member is `generated`.
- **No keyword sits beside the `evidence` reference itself in this version.** The closed list can
  take one later (a looser match at one use, or a limit on which reads may be quoted).

### `x-evidence`: one format for both producers

`x-evidence` narrows any format that has a member which is the `evidence` list or `null`, at its
use, as `x-layout` narrows `markdown` ([`input-kinds.md`](input-kinds.md) § Text formats). The
registry's `judgement` becomes such a format: it gains the member `evidence`. An author's own
format can be one too (the owner, 2026-12-01, choosing this over a keyword for `judgement` alone):

```json
{
  "summary":  { "$ref": "plaintext" },
  "evidence": { "anyOf": [ { "$ref": "evidence" }, { "type": "null" } ] }
}
```

```json
{ "kind": "agent", "producer": "generated", "format": { "$ref": "finding", "x-evidence": "none" } }
{ "kind": "agent", "producer": "grounded",  "format": { "$ref": "finding", "x-evidence": "quoted" } }
```

- **`x-evidence` is a restricting keyword with two values, `"none"` and `"quoted"`.** `"none"`
  restricts the member to `null`, and the node is `generated`; `"quoted"` restricts it to the
  list, and the node is `grounded`. A `generated` judgement therefore writes `"evidence": null`,
  where 31's has two members.
- **Why both the nullable member and the keyword.** The dialect requires every member to be
  written, so a value without evidence still writes something there, and `null` is that
  something; a keyword that added or removed a member is not something narrowing does. The
  keyword makes each use say which case it is: the model is sent a schema that allows only `null`
  or only the list, and a later node reading `.evidence` knows at publish which it gets.
- **The values are strings, not a boolean,** so the list can grow without a second migration:
  grounding in retrieved sources (#1441) is expected to add a value.
- **`null` and an empty list say different things.** `null` is a node that makes no grounding
  claim, and it is written only under `"none"`. Under `"quoted"` the member is always a list,
  which may be empty: the node claims grounding and wrote no quotes.
- **Such a format without the keyword is refused at its use.** For `judgement` that starts at the
  next spec version, and the migration rewrites each bare `judgement` to `"none"`, so no node
  gains a grounding claim it has not shown.
- **The other way stays open to an author:** two formats, one with a plain `evidence` member and
  one without, and no keyword. It repeats every shared member in two files, and a node accepting
  either reads a union.

### What the record keeps

One entry per quote, in the value's order, with the normalisation rule's version once per row.
Member names are illustrative and are settled when the slice is planned.

```json
"evidence": {
  "normalisation": 1,
  "quotes": [
    {
      "source": "input.consult_draft",
      "quoteHash": "sha256:9f2c…",
      "found": true,
      "offset": 1482,
      "length": 28,
      "matches": 1,
      "nearest": null
    }
  ]
}
```

A failed attempt's entry, where the model wrote "25 mg" and the draft says "2.5 mg":

```json
{
  "source": "input.consult_draft",
  "quoteHash": "sha256:41b7…",
  "found": false,
  "offset": null,
  "length": null,
  "matches": 0,
  "nearest": { "offset": 1482, "length": 28, "differences": [ { "offset": 1498, "length": 3 } ] }
}
```

- **The match and its place are the engine's, so they live in the record,** not in the value. The
  model writes every member of a value and counts positions badly, and the engine does not
  rewrite a reply.
- **Offsets count Unicode code points into the value as stored,** before normalisation. Offsets
  into the normalised text are not stored: that text exists only while the check runs, and can be
  made again from the original and the rule's version. `length` is the match's length in the
  original, which can differ from the quote's.
- **When a quote occurs more than once,** the entry keeps the first match and the number of
  matches.
- **Row and column are not stored.** History works them out for display while the text is kept.

### Lineage (#1414, Milestone 41)

Lineage as filed walks node to node by each node's recorded reads, and does not depend on this.
The quote offsets add a last hop, from a grounded node's value to the passage in what it read:
for grounded nodes only, one hop only, into the extracted text and not onto the page of a PDF.
Highlighting needs the text, and after retention ends (#368) the offsets and hashes remain. The
owner is content with that: on a re-run, the reproducible checks show whether it matches the
original, and the lineage shows how the original went while its text is kept.

## Still to grill

`detected` (#1440) is next, then grounding in retrieved sources (#1441), closed formats as
verifiable (#1415), one classifier answering several questions (#1416), and recording an agent's
tool calls (#1445).
