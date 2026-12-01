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

## Still to grill

`grounded` and the evidence check (#1439), `detected` (#1440), grounding in retrieved sources
(#1441), closed formats as verifiable (#1415), one classifier answering several questions (#1416),
and recording an agent's tool calls (#1445).
