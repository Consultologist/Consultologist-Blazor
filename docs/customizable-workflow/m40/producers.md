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
  **Amended:** an extraction is `true` by rule (round 11); if that check shows the service
  varies, the owner is asked again (`package-questions.md`, P27).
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

## Round 3 (2026-12-02): the `detected` producer (#1440)

Fixed before the round, by the owner's ruling of 2026-11-30 on #1440: `detected` names the
guarantee (a model ran over the input and returned a label, a span or a score, with no text
written and no sampling), and a transformation after the reading is a `computed` node.

- **This round settles what a `detected` node looks like; a measuring half decides the
  mechanism.** It is built in Milestone 40 only if the measurement passes the bar below.
  Otherwise the value stays reserved.
- **Two mechanisms are measured, both packaged:** Azure's Text Analytics for health, and a small
  open-weight entailment model run inside the engine with ONNX Runtime on CPU, which needs no
  Python and no new hosting. Attention readings are measured only if both fail: they need a
  model we host, and their meaning is disputed.
- **A `detected` node returns findings, not an answer:** a list where each item has the text
  found, its category, its assertions, and its offset and length in the input. "Is letrozole
  recommended?" is a `computed` node over that list. The offsets sit in the value, unlike
  `grounded`'s, because the detector reports them and no model writes them.
- **A new node kind, `detect`,** reads one text and names a detector from the catalogue. It has
  no prompt, so it is not an `agent` node. The engine records `producer: "detected"`, the
  detector and its model version.
- **The bar, set before measuring:** on a fictional test set with negation, hedging, synonyms and
  misspellings, the detector does at least as well as today's `generated` classifier, and does
  not miss a negation the classifier catches. Results are reported per case, not only as a score.
- **The set the bar is judged on is whole fictional consult notes,** the Margaret Okafor case
  included, with the expected answers written before any detector sees them.
- **`reproducible` is `true`,** as for extraction: the same text and model version are expected
  to give the same findings, and the row records the version. A hosted service becomes `false`
  if the measurement shows it varies under one version.
  **Amended:** on a `detect` node the author writes `reproducible` (round 11;
  `package-questions.md`, P27).

### The measuring half, step one: Text Analytics for health (2026-12-02)

Run from the scratch directory with the owner's signed-in account against the existing resource
`canada-east-azure-language` (Canada East, free tier), API version `2023-04-01`. Nothing was
created in Azure, and only fictional sentences were sent.

- **The health task is served in Canada East.**
- **The model version can be pinned.** A request takes `modelVersion` and the reply states the
  one used. `latest` resolved to `2023-12-01`; `2023-04-01` is still served.
- **Repeats matched:** three calls on `2023-12-01` gave the same findings. `2023-04-01` gave the
  same entities and assertions on every case, with differences elsewhere in the reply.
- **Each finding carries** its text, offset and length, a category (`MedicationName`, `Dosage`,
  `Diagnosis`, `FamilyRelation` and so on), a confidence score, assertions when they differ from
  the default (certainty, conditionality, association), and links to vocabularies (RxNorm and
  SNOMED CT among them). Relations tie a dosage and a frequency to their medication.

Sixteen fictional sentences around "is letrozole recommended?", judged by one fixed rule: yes
when a medication linked to letrozole's RxNorm code (72965) is found with no assertion on it.

| Group | Cases | Correct | What came back |
|---|---|---|---|
| Plain positives | 3 | 3 | found, no assertion |
| Negation ("not recommended", "no letrozole", "decided against", "stopped", "denies", "declined") | 7 | 7 | `certainty: negative` on each |
| Hedging ("may be considered", "could consider", "possibly later") | 3 | 3 | `neutralPossible`, two also `conditional` |
| Brand name ("Femara") | 1 | 0 | a medication, linked to the brand's code (203769), not letrozole's |
| Misspelling ("letrazole") | 1 | 0 | a medication, with no links |
| Someone else ("Her mother took letrozole") | 1 | 0 | letrozole with no assertion; only "breast cancer" was marked `association: other` |

13 of 16. In a sentence with two drugs and opposite answers, each drug got the right assertion.

- **The brand name and the misspelling are misses of the rule, not of the detector:** both were
  found as medications at the right place. A `computed` node can match on names as well as the
  code.
- **The mother case is a miss by the detector.** It returned "mother" as a family relation in the
  same sentence, so a rule could catch it, but the assertion was absent.

Not checked: prices and limits on the paid tier.

### Step two: today's `generated` classifier on the same sentences (2026-12-02)

The published agent could not be called: `judgement` at version 1 is not in the Foundry project
yet (its definition file in `consultologist-agents`, on `m39-build`, says the version is created
when M39's contracts release merges). So that file's instructions, schema, model (`gpt-5.6-sol`)
and reasoning effort were sent straight to the model in project `consultologist-canada-east`,
with the owner's signed-in account and nothing created. It is the attested definition, not the
agent. The prompt asked "Is letrozole recommended for the patient?" and gave the sentence.

*Corrected 2026-12-08:* `judgement` version 1 is in Foundry since Milestone 39's area 19 (PR #1584).
The result stands, since the attested definition was what was sent.

- **16 of 16, on two runs.** It caught the brand name, the misspelling and the mother case.
- **It corrected a spelling without saying so:** for "letrazole" its reason said the text
  "recommends starting letrozole". Under `grounded`, a quote written that way fails the exact
  match.

### Step three: an entailment model in the engine's process (2026-12-02)

`cross-encoder/nli-deberta-v3-small` from Hugging Face, at revision `fa280487`: Apache-2.0
weights, trained on SNLI and MultiNLI only (other candidates include ANLI, which is licensed for
non-commercial use), with ONNX files published. The quantised build for this machine's CPU
(`model_quint8_avx2.onnx`, 173 MB) ran in a throwaway .NET program with
`Microsoft.ML.OnnxRuntime` 1.32.0 and `Microsoft.ML.Tokenizers` 3.0.0, on one thread. Each
sentence was the premise and "Letrozole is recommended for the patient." the hypothesis; the
rule, fixed beforehand, was yes when entailment is the top class.

- **11 of 16.** Three runs gave the same bytes.
- **It missed two negations the classifier catches:** "Denies taking letrozole previously"
  (entailment 0.84) and "letrozole was declined by the patient" (0.96). That alone fails the bar.
- **The other misses:** the brand name (contradiction 0.98), the mother case (entailment 0.98),
  and the two-drug sentence whose answer is yes (neutral 0.64).
- **Not checked:** that the .NET tokenizer gives the same token ids as Hugging Face's for this
  model (the pieces printed for one sentence looked right; open issues on
  `Microsoft.ML.Tokenizers` report rare differences), the full-precision model, and what SNLI's
  CC BY-SA 4.0 licence means for a model trained on it.

### The three side by side

| Group | Cases | `generated` classifier | Text Analytics for health, fixed rule | Entailment model |
|---|---|---|---|---|
| Plain positives | 3 | 3 | 3 | 3 |
| Negation | 7 | 7 | 7 | 4 |
| Hedging | 3 | 3 | 3 | 3 |
| Brand name | 1 | 1 | 0 | 0 |
| Misspelling | 1 | 1 | 0 | 1 |
| Someone else | 1 | 1 | 0 | 0 |
| Total | 16 | 16 | 13 | 11 |

The seven negation cases include the two sentences that name two drugs; the entailment model's
three misses there are the two negations above and the two-drug sentence whose answer is yes. On
this set neither detector meets
the bar: the health service misses no negation but is behind on three other cases, and the
entailment model misses negations. The set is sixteen single sentences written by the one who
ran the measurement, so the bar is judged on the larger set.

- **The entailment model is dropped** (the owner, 2026-12-02): it failed the one condition of the
  bar that a rule cannot fix. The larger set is run through the classifier and the health service
  only.
- **The whole measurement, case by case, is in
  [`docs/research/Findings-Detected-Producer.md`](../../research/Findings-Detected-Producer.md),**
  and the larger set in
  [`Detected-Producer-Test-Notes.md`](../../research/Detected-Producer-Test-Notes.md). The owner
  asked for them there, outside this folder.
- **The health detector's rule is widened before the larger set is run** (the owner,
  2026-12-02): it matches a list of names as well as the code, and treats a family relation in
  the same sentence as "about someone else". The rule is then fixed, and is not adjusted after
  results come in.

### The eight notes, and a `grounded` classifier (2026-12-02)

Case by case in the findings file. In short:

- **Two questions were asked of each note** (the owner): "is letrozole recommended?", which is
  yes when the physician recommends it even if the patient declines, and "is letrozole in the
  patient's plan?".
- **The classifier got 16 of 16; the health service 11 of 16,** or 13 with the notes' line wraps
  removed. Its own misses are a hedge far from the drug ("could be considered" at the end of a
  plan item) and past use with no marker ("started letrozole in January 2024").
- **The service reports each mention separately,** with its own offset and assertion, which is
  what lets a rule tell a recommendation from a plan.
- **A classifier carrying `evidence` kept every answer right, and all 70 quotes it wrote passed
  the exact match.** The whitespace rule mattered, the `reason` stayed in the model's own words,
  and no retry was seen.

### What is built, and how a detector is bound (2026-12-02 and 2026-12-04)

The owner stopped on 2026-12-02 to think, and settled the round on 2026-12-04.

**The ruling on the bar.** `detected` is built in Milestone 40 with Text Analytics for health as
its first detector, although it did not pass the bar. Its measured misses are written in its
catalogue entry. The bar stays as the test a later detector is reported against. This replaces
round 3's "built only if the measurement passes the bar".

**A `detect` node names a format, not a detector.** It writes `format` and
`producer: "detected"`, and the detector is picked by a binding, as an agent is at 31 (v31 part
02 § 7, #1385). This replaces round 3's "names a detector from the catalogue". The format check
then runs on every node: the engine checks the detector's mapped reply against the format.

```json
// a node in the package (member names illustrative)
"findings": { "kind": "detect", "producer": "detected",
              "format": "clinical_findings", "text": "note" }

// bindings.json: the producer level is already there; only `generated` has rows at 31
"clinical_findings": {
  "detected": { "name": "text-analytics-health", "version": 1 }
}

// detectors.json, beside agents.json: the attested detectors
"text-analytics-health": { "1": {
  "service": "azure-language-healthcare",
  "apiVersion": "2023-04-01", "modelVersion": "2023-12-01",
  "format": { "$ref": "clinical_findings" },
  "limits": [ "what it was measured on, the score, the known misses" ]
} }
```

- **`detectors.json` lists the attested detectors,** keyed by name and then version, the shape
  `agents.json` has. A version is one fixed set: the service, its API version, its model
  version, the format and the limits. A new model version from the service is a new version
  here.
- **`bindings.json` stays** and gains `detected` rows. Moving a row to another version, or to
  another detector that returns the same format, is a change to the catalogue; a published
  package keeps what its `lock.json` pinned.
- **A detector's `format` is a `$ref`** to a catalogue format (the owner's wording). Publishing
  the catalogue checks that a `detected` binding's format is the one its detector declares.
- **`limits` is a required member** of a detector's entry. The editor shows it.
- **No service address is in the package or the catalogue.** A definition names a service; the
  engine configuration holds the address and the list of allowed hosts, as it holds the Foundry
  address for agents today.

**Binding rows are `{ name, version }` for agents and detectors alike** (2026-12-04). The
producer above the row says which list to read: `detected` reads `detectors.json`, the other
producers read `agents.json`.

- **Renamed at 32:** `agentName` and `agentVersion` in `bindings.json`, and in `resolve.json`'s
  `bindings` section (v31 part 07), which also keeps `via`. `resolve.json` is rewritten at every
  publish, and a package never writes an agent's name, so the migration from 31 rewrites nothing
  in a package for this.
- **The catalogue gets a folder for 32** beside `agents/v31/`, holding the new `bindings.json`
  and `detectors.json`. The 31 files stay as they are.
- **The record needs no rename.** A node row already has
  `"agent": { "name", "version", "binding" }` (v31 part 08). A `detect` node's row has a
  `detector` member of the same shape. The row's own `kind` (`"agent"` or `"detect"`) says which
  to expect, so no second `kind` is added.

**The next spec version is written as 32 from here on.** Milestone 40 builds it: `detected`,
`grounded` and `x-evidence`, the inputs decisions and #1547 all need it. The number is taken
when building starts, in case Milestone 39 uses it first for a fix.

**The findings format.**

- **A registry format `span`** of `{ text, offset, length }`, in Unicode code points. Every
  finding that points into the text has a `span` member referencing it.
- **The engine writes in the defaults the service leaves out:** every finding carries
  `certainty`, `conditionality` and `association`.
- **Every code the service returns is kept,** as a list of `{ system, code }`; a `computed` node
  after the `detect` node keeps the systems an author wants.
- **Relations are kept,** in a `relations` list beside `findings`. They come in the same service
  call.

**The editor (Milestone 41).** One section named "Agents and detectors", with a subsection for
each, read from `agents.json`, `detectors.json`, `bindings.json` and the package's
`resolve.json`. It is a view: no file is merged or replaced. It shows the bindings read-only.
It is not called "contracts": "output contracts" is the v4 per-node schema catalogue (#93).

**Left to Milestone 42, as two issues opened on 2026-12-04:**

- **Attention readings as a second detector (#1585).** They need an open-weight model that we host, and
  are not measured in Milestone 40.
- **An author's choice among several bindings (#1586).** Not in Milestone 40: each format and producer
  has one agent or detector, and #1385 decided that a node cannot name an agent. The shape
  floated: the catalogue lists several attested candidates with one default, a package picks
  among those only, and the engine configuration can narrow the list for a deployment. #1479
  (an agent chosen by producer alone, Milestone 40) touches the same file; #1586 leaves the
  `via` value for a chosen binding to be decided with it.

**The API node.** The owner's ruling: a package can call services hosted under
`.consultologist.ai`. The engine allows only `https` hosts on its configured list and follows
no redirect off it. The node kind, the producer its value carries, and how a query holding
patient text is recorded (#245, #368) are decided in the #1441 round, which is about what was
retrieved from such services.

### The rule language: can a `computed` node make the answer? (2026-12-06)

**31's JSON Logic cannot express the measurement's rule.** It refuses `map`, `filter`, `some`,
`all`, `none` and `reduce` (v31 part 03 § 5.1), so an expression cannot walk a list, and the rule
has to pick the letrozole mentions out of about 68 findings per note. A `for` loop with a
`computed` node inside, tested with `in`, answers "recommended?" at the cost of a record row per
finding, and cannot answer "in the plan?", which needs the last mention.

**A trial** rewrote the rule as JSON Logic and ran it on the saved replies for the eight notes,
with a small evaluator that adds list operations
(`/home/factory/Projects/M40/scratch-detect/jsonlogic_trial.py`, outside the repository). It gave
11 of 16, the same answer as the original script on every note and both questions. It used
`filter`, `map`, `some` and `last`, read the element as `item.value` with the other roots still
readable, and needed a sentence number on each finding. The near-spelling test became a written
list (`letrozole`, `letrazole`, `femara`), which gave the same answers here.

**Decided by the owner:**

- **32 adds list operations to expressions,** with the element read as `item.value`, the name
  31's loops already use: `filter`, `map`, `some`, `all` and `none`, typed. The detail is
  settled in #1471's round.
- **32 adds `first` and `last` on a list,** each `null` on an empty list.
- **The engine adds a sentence number to each finding,** by one fixed, versioned rule that
  treats a single line break as a space. That removes the Note 4 miss, which came from line
  wraps. The owner: this keeps to the Markdown and Scriban norm, raises no exception in the
  engine, and is to be kept throughout the engine.
- **`temporality` is a fourth member the engine always writes,** beside `certainty`,
  `conditionality` and `association`. The service's default values for all four are still to be
  confirmed in Microsoft's pages; the service never returned `temporality` on these notes.
- **`adata` is dropped.** A `computed` node after a `detect` node does what it was for.
- **32 also accepts `reduce`, `merge` and `missing_some`.** With the five above, every standard
  operation that adds an ability is in. Standard JSON Logic alone would not be enough: inside a
  standard list operation `var` reads only the element, and it has no `first` or `last`.
- **Still refused at 32:** `==` and `!=` (they convert types before comparing), `log` (its
  operand can be patient text, #245), the second spellings (`!!`, `?:`, three-operand
  comparisons; `resolve.json` holds one canonical form) and Corvus's extras.
- **`substr` is decided in #1471's round,** after #1386's reason for refusing it is read.

**To check before the plan:** whether the Corvus evaluator can keep the other roots readable
inside a list operation, or the engine must rewrite the expression first.

## Round 4 (2026-12-06): retrieved sources (#1441)

**Today** retrieval is done by the model: the `concept-extraction` agent calls the SNOMED server
as a tool (`mcp.snomed.consultologist.ai`) and chooses its own queries. The engine sees none of
it: at 31 the record's `terminology` is `null`, and tool calls are left to #1445.

**The round's main point:** when the engine does the retrieval as a node, the result is an
ordinary value that an agent node reads, and `grounded` already checks quotes against what a
node read. So #1441 adds no producer on the model's side and no `x-evidence` value. Its
"`generated` from recorded sources" is a `grounded` node reading a `retrieved` value.

- **Retrieval in Milestone 40 is a node the engine runs.** The engine can record exactly what
  came back only when it makes the call itself. Tools the model calls stay with #1445.
- **The node kind is `retrieve` and its producer is `retrieved`,** a new value placed second:
  `computed`, `retrieved`, `extracted`, `detected`, `grounded`, `generated`. The value is
  exactly what the service returned, and no model made it. This is the API node the owner ruled
  in on 2026-12-04.
- **A service is bound as a detector is.** The node writes a format and
  `producer: "retrieved"`, a row in `bindings.json` picks `{ name, version }`, and
  `services.json` holds the attested services. The node passes its arguments in a `with`
  object, typed against the service's declared input format. Addresses and the allowed hosts
  stay in the engine configuration.
- **The source's edition is on the record.** Each service's entry says how its edition is read
  (for SNOMED, the edition, version and import date, which #403 asked for), and the row keeps
  it beside the reply's hash.
- **`reproducible` is the author's to set on a `retrieve` node** (the owner, replacing the
  recommendation that it is never claimed): most services return the same reply for the same
  version and edition.
  **Amended:** it is `true` by rule on a `retrieve` node (round 11; `package-questions.md`,
  P27), and the edition is pinned by the service's catalogue entry (P24).
- **An agent node that quotes a retrieved value is `grounded`,** and `source` may name a text
  member inside a value it read, for example `"node.guideline.value.passages[2].text"`. The
  promise is unchanged: the quote was found, not that it supports the claim.
- **A query is recorded as the node's reads, under the existing rules:** hashes kept
  permanently, text for seven days (#368), nothing in telemetry (#245). A service's entry has a
  required member saying that it does not log queries.
- **Citations stay one evidence list per value** in Milestone 40. An author who wants claims
  cited one by one writes a format that is a list of claims, each with its own `evidence`
  member.

- **The agreement rule counts an `evidence` member at any depth.** A node is `grounded` when
  its format has an evidence list anywhere inside it, and every quote at every depth is
  checked.
- **A `reproducible` `retrieve` node fails its promise only when the arguments and the edition
  are both the same and the reply differs.** The same arguments with a new edition is recorded
  as a change of edition.
### Failures of a `detect` and a `retrieve` node (2026-12-06)

31 has ten failure kinds for the model service (v31 part 09), and keeps two things apart on a
node's row: `failure`, `{ kind, status }`, for a call that gave no usable reply, and `invalid`,
`{ reason, action, attempts }`, for a reply that arrived whole and did not pass validation.

- **Eight kinds are reused with their retry rules:** `capacity`, `server-error`, `timeout`,
  `connection`, `access`, `not-found`, `too-long` (a text over the detector's size limit) and
  `rejected`. `filtered` and `cut-off` do not apply. The row's `failure` keeps its shape.
- **One new kind, `redirected`:** a redirect off the allowed hosts. The engine never follows it,
  it is not retried, and the record keeps the status but not the address it pointed to.
- **A polled job** (the health service is called as a job) that fails is `server-error`, and one
  that does not finish in time is `timeout`. The time allowed is in the detector's entry in
  `detectors.json`.
- **A reply the engine cannot read as the service's reply is `server-error`,** retried like any
  other; 31 treats a 200 that is not a finished reply the same way.
- **A well-formed reply whose mapped value fails the node's format is recorded in `invalid`,**
  with `action: "fail"` and one attempt. It always fails the node: sending the same request
  again gives the same reply. No `bad-reply` kind is added (proposed and withdrawn).
- **The `reason` names the member that failed and the rule, never its text,** for example
  `findings[3].certainty: not one of the format's values`, because the value could hold patient
  text.
- **The clinician's sentences name the detector or the service** in place of "the model
  service": one new set per node kind, with the name shown taken from the catalogue entry.

- **`detect` and `retrieve` nodes have no `onInvalid` member,** and it is not written as
  `null`. This follows 31, where each node kind has its own member list (v31 part 01 § 5.2) and
  `onInvalid` is a prompt member of the agent node only. Publish refuses one that is written,
  with a sentence for the author such as *"Node '\<id\>' is a detect node; it has no onInvalid,
  and an invalid reply always fails it."*

**To find before the plan:** whether the SNOMED server offers a plain HTTP route beside its
tool endpoint, which decides how the engine calls the first service.

## Facts found on 2026-12-06, and what they settled

**The health service's defaults (confirmed in Microsoft's page on assertion detection).** The
reply leaves out any value equal to the default: `certainty` `positive`, `conditionality`
`none`, `association` `subject`, `temporality` `current`. These are the values the trial
assumed. The page describes `past` as covering treatment begun before the current visit, which
matches the Note 5 miss.

**The Corvus evaluator (read in the library's documentation for 5.8.12, not run).** The engine
registers its own compiler for nearly every operation, and Corvus checks those before its
built-in ones. A registered operation receives its operands as compiled rules it can run on any
data, so our own `filter` can run its test once per element on a data object holding the usual
roots plus `item`. No rewriting step is needed. The cost of building that object per element is
unmeasured.

**The SNOMED server's routes** (its README, `Tauheed-Elahee/snomed-snowstorm-mcp`). One plain
HTTP route, `GET /api/Public/Terminology`, returns the loaded edition. Everything else is a tool
on its tool endpoint: `search_concepts`, `get_concept`, `get_parents`, `get_children`,
`get_ancestors`, `get_terminology_info`. So the engine cannot look up a concept over plain HTTP
today: either it calls the tool itself, with no model involved, or the server gains routes. A
packaged .NET client library for the protocol exists; its licence and version are unchecked.

**`requires` at 31** (v31 part 07 § 3.1) lists the node kinds and custom operations used and
`agents` as name to exact version, and the engine checks it before a job starts.

**Decided (2026-12-06): `requires` at 32.** `kinds` gains `detect` and `retrieve`; two new
members, `detectors` and `services`, shaped like `agents` (name to exact version, `{}` for
none); `operations` lists `first` and `last` when used, with the standard list operations
covered by the evaluator's version; and an engine with no address configured for a detector or
a service refuses the job before it starts, naming what is missing.

**The SNOMED hosts, probed on 2026-12-06 with read-only requests** (the owner gave the
addresses):

- **`snomed.consultologist.ai` serves the SNOMED International browser, with the Snowstorm
  server's own HTTP interface behind it** at `/snowstorm/snomed-ct/` (Snowstorm 10.9.1),
  answering without a sign-in. A concept is read at a named edition in the path:
  `GET /snowstorm/snomed-ct/MAIN/2025-11-30/concepts/404684003` returns JSON. The FHIR
  interface is at `/snowstorm/snomed-ct/fhir`.
- **An unknown path on that host answers 200 with the browser's HTML page,** not a 404. A
  service call must check the reply's content type; this is the "reply the engine cannot read"
  case, `server-error`.
- **`mcp.snomed.consultologist.ai`** is the tool endpoint the agent uses, with
  `GET /api/Public/Terminology` for the edition (it answered `Version: 2025-11-30`, import date
  2025-12-21).
- **Writes:** not probed. The owner says they are closed off in the server's systemd
  configuration, from memory of the setup.

**Decided (2026-12-06): how a service is called.**

- **A service is called by a plain HTTP request** to an address under the allowed hosts. An
  entry in `services.json` holds the path, the method and the reply's expected content type.
  There is no tool-call style; the tool endpoint stays for agents.
- **Milestone 40 builds plain HTTP only,** with the SNOMED service reading the terminology
  server directly as the first entry.
- **Where a service takes an edition, it is an argument the request pins.** The entry marks
  which argument is the edition, and the record keeps the value sent.
- **An argument that can hold patient text is sent in the request body, never in the address,**
  since addresses end up in server and proxy logs. A search by term is such a case; a lookup by
  concept id is not.

**Second spellings in JSON Logic (2026-12-06).** In the reference implementation `?:` runs the
same code as `if`, and a three-operand `<` is `a < b and b < c`; both are original JSON Logic.

- **Decided:** `!!`, `==`, `!=` and `log` stay refused at 32.
- **Decided: a formatter of the `cargo fmt` kind.** It rewrites the package's files to the one
  stored form, and publish refuses any other spelling and names the formatter. So 31's rule
  holds: what is written is what `resolve.json` stores (v31 part 03 § 2.2). It lives in the
  package format library, and the editor runs it on paste and on save.
- **The stored forms are `if`,** which every 31 package already holds, **and two comparisons
  joined by `and`.** The formatter rewrites `?:` and the three-operand comparison to them.
- **The formatter rewrites a native path inside a list operation to `item.value.…`,** so the
  element is read one way in every stored rule and a rule pasted from another JSON Logic tool
  works.
- **The formatter leaves `!!`, `==`, `!=` and `log` alone,** so publish still refuses them:
  rewriting them would change what the rule means.

- **A member named like a root is not banned.** The stored form is never ambiguous
  (`item.value.node.x` is the element's member, `node.x` is our root). When a pasted native path
  starts with a root's name and the element's format has a member of that name, the formatter
  changes nothing and reports both spellings for the author to pick.
- **In `reduce` the element is `item.value` and the result so far is `item.accumulator`.**
  Native `reduce` gives its rule an object `{ current, accumulator }`; the formatter rewrites
  those names. This keeps one way of reading the element in every list operation and adds no
  root. A `reduce` inside another list operation reaches the outer one as `item.parent`. The
  starting value, the rule's result and `item.accumulator` must have one type, checked at
  publish.

**To read in #1471's round:** 31 refuses list indexes in a path because a positional read of a
list is the pairing #1406 rules out; `first` and `last` read one list by position and need
checking against that reason.

## Round 5 (2026-12-08): the `via` value (#1479)

**What 31 built** (read on `main`; `AgentBindings.cs`, part 02 § 7, part 07, part 08). A binding
is found by who owns the format, with no order of attempts and no fallback: a registry or
catalogue format through `formats.<format>.<producer>`, a package's or function's own format
through `custom.<producer>`, "never the other way". `via` records the route, `"format"` or
`"custom"`, in `resolve.json`'s `bindings` and in the record's `agent.binding`. `"producer"` is
reserved and refused. The built catalogue (`v2026.12.2`) has six format rows, all `generated`,
and `custom.generated` pointing at `custom-json` version 1.

**Why the route #1479 asked for is not needed.** Its case was one extraction agent for every
`extracted` format. Since round 1 extraction is a step the engine runs on an input, with no agent
to bind. `grounded` is an agent node and fits the two routes. `detected` and `retrieved` are bound
by format. No producer is left whose agent, detector or service is chosen by producer alone.

Decided by the owner:

- **There is no `producer` route.** Every binding is found by format, or by `custom` for a
  package's own format. `"producer"` stays refused in `via` at 32, and there is no order of
  attempts to define. #1479 is closed as not needed (2026-12-08).
- **`custom` takes only the producers a model serves: `generated` and `grounded`.** A `detect`
  or `retrieve` node on a package's own format is refused at publish, since a detector or a
  service returns the one format its entry names. Proposed sentence, not yet reviewed: "Node
  '<id>' is a detect node with the package's own format '<format>'; a detector returns a
  catalogue format, so name one the catalogue binds." The same for a `retrieve` node and a
  service.
- **Publishing the catalogue refuses a `detected` or `retrieved` row whose format is not the one
  the bound entry names.** The mismatch is caught in the catalogue, never in a package.
- **One detector or service per format in Milestone 40.** Two lookups that return the same shape
  need two formats. Choosing among several bindings is #1586 (Milestone 42).
- **One version per name in `requires`, for agents, detectors and services,** as 31 has for
  agents (A07-014, #1504 ruling 4). The row's `version` lets the catalogue bind two formats to
  two versions of one name; a package using both is refused. The owner asked what lifting it
  means: `requires` would map a name to a list of versions, the record needs no change, and one
  job could hold results from two versions of one model. Kept, because the case arises only from
  a catalogue we publish ourselves, and lifting it later is an addition. The list form is to be
  noted on #1586 (done).
- **A `detect` or `retrieve` row carries the same `binding` object as an agent row:** `detector`
  and `service` are `{ name, version, binding }`, with `binding` `{ format, producer, via }` and
  `via` always `"format"`. History shows the route the same way for all three.
  **Amended:** round 10 removed `bindings.json` and dropped `via` from `resolve.json` and
  `lock.json`. What the row's `binding` holds after that is not ruled; it is slice 5's, with
  the record.
- **The rename to `{ name, version }` is made only in the 32 folder.** `agents/v32/` gets its own
  `bindings.json`, `agents.json`, `detectors.json` and `services.json` (**amended:** no
  `bindings.json`; round 10 removed it at 32); `spec-versions.json`
  gains `"32": "v32"`; the engine reads each folder with that version's reader, and the 31 folder
  and reader stay as built. Versions are integers in a row and written as a key in the
  definition files, as in `agents.json`.

Left for the plan: the startup check covers the new files (a defect stops the host);
`requires.features` and the closed `resolve.schema.json` (`reconciliation.md`, point 5); and the
`grounded` rows the 32 catalogue needs, since publish refuses an agent node with no row.

## Round 6 (2026-12-08): the operation set (#1471)

**Facts found.** 31 refused the list operations only because the checker could not type what
`var` names inside them (part 03 § 5.1). `substr` was refused on #1386 (2026-11-14) because it
counts UTF-16 units and can split a character, cuts across Markdown, and has no single stored
form for "to the end"; `trim`, `plain` and `size` cover its uses. List positions in a path are
refused because pairing two lists by position "would put a heading over the wrong text" after an
`if`, an `until` or a reordered `index.json` (part 04 § 2.5). Inside a `for` body `item` is the
innermost loop's item and `item.parent` the enclosing loop's, refused in an outermost loop
(part 04 § 2.6). `===` on text is refused except against `null`, and allowed on data and enums
(#1549 ruling 16). In json-logic-js, read and not run: on an empty list `all` is false, `some`
false and `none` true; `filter` and `map` of a value that is not a list give an empty list;
`merge` wraps an operand that is not a list.

Decided by the owner:

- **A list operation is an inner scope, like a loop.** `item` is its element, and `item.parent`
  is the item of the next enclosing loop or list operation, refused where nothing encloses. So
  `item.parent` has one meaning everywhere. A list operation's `item` has `.value` only, and
  `.accumulator` in `reduce`.
- **Typing.** `filter` gives a list of the same element type; `map` a list of its rule's type;
  `some`, `all` and `none` a boolean. The rule of `filter`, `some`, `all` and `none` must type
  as boolean, which is stricter than native and the rule 31 has for conditions.
- **A `null` list:** `filter`, `map`, `merge`, `first` and `last` give `null`; `some` and `all`
  give false; `none` gives true. Unknown stays unknown, as with `size` and the text operations,
  where native gives an empty list. A rule that gives `null` for an element counts as false.
- **An empty list keeps the native answers:** `all` false, `some` false, `none` true. `all`
  being false matches `all_pass` failing when nothing was judged.
- **`merge` takes only lists of one element type.** Any other operand is refused at publish;
  native wrapping of a single value would be a second spelling of a one-element list.
- **`first` and `last` are allowed, and list positions in a path stay refused.** #1406's reason
  is pairing two lists by position, and these read one. The author documentation says to pair
  through a loop's `.items`.
- **`substr` stays refused at 32.** #1386's three reasons hold, and the measured rule did not
  need it.
- **`all_pass`, `count_pass` and `terms_subset` stay as built.** They return a check result and
  skip elements that did not complete. No custom operation is replaced by a standard one, or the
  reverse.
- **The findings format's types.** `category`, `certainty`, `conditionality`, `association` and
  `temporality` are enums; a code's `system` and `code` are plain strings; a finding's `text` is
  a text format. `===` then works on the members a rule filters by, 31's rule on text stays, and
  a drug name is matched with `lower` and `in` against a written list.
- **The printer writes a list operation as a function,** for example
  `some(node.findings.value.findings, item.value.category = "MedicationName")`, the form 31 uses
  for every named operation.

Left for the plan (`reconciliation.md`, points 10 to 12): the checker, the printer's parser, the
conformance vectors and `plainConverts` all learn the new operations; each new operation's `null`
row becomes a conformance vector; the cost per element under the evaluator's lock is still
unmeasured; a rule holding `matches` or `has_word` runs in an activity. #1453 (revisiting the
null rules) is its own issue and was not touched.

## Round 7 (2026-12-09): exact values, what is kept, and `reproducible` per leaf (#1415)

**Facts found.** 31's checker separates data (`string`, `number`, `boolean`, `date`) from text
(part 03 § 7); a plain `string` is data there. In-package tests already compare by value
(part 07 § 8.3) and a `computed` check already compares without a model. A model's reply is
deleted after seven days whatever its type, and only the hash of the whole output is kept
(part 08 § 11), so `judgement`'s `answer` could not be compared after a week. Decision results
and check verdicts are kept for the life of the record. A hash of a small value (a boolean, a
date) can be reversed by trying every value. Up to 30 a rerun compared node hashes with its
source job and recorded `RerunVerdict` and `RerunDivergence`; at 31 both are `null` (PR #1539,
D8), so nothing uses `reproducible`. A rerun needs the held inputs, deleted after seven days.

**The goal `reproducible` serves (the owner).** Two runs with the same input, years apart, give
the same results for the nodes marked `reproducible`, showing physicians and regulators what ran
on that day. Engines are retired now only because they are alpha; released engines will be
versioned and kept. **Only open-weight models are to be used, and the whole setup is to be
reproducible offline.** The live test suite (#1591) is useful at publish and is not what
`reproducible` is for.

Decided by the owner:

- **Two labels, derived per leaf of a format: `exact` and `open`.** A number, a boolean, a date,
  and a string with an enum or a constant are exact. A plain `string` and every text format are
  open. A nullable member follows its other arm and a list its element. Nothing is declared.
- **A derived `kept` flag beside the label,** in place of a third label (`closed` and
  `enumerated` were considered and dropped). It is `true` for booleans, enums and constants now,
  where every possible value is the author's; #1448 can widen it to a number or date the author
  marks as not patient data.
- **Written only in `resolve.json`,** as a derived member on each node's entry (named `leaves`
  here; the name is the plan's), for example
  `"leaves": { "answer": { "class": "exact", "kept": true }, "reason": { "class": "open", "kept": false } }`.
  A leaf inside a list is one path, `findings[].certainty`. It is shown read-only: in History in
  Milestone 40, in the Editor in Milestone 41. The record does not store the labels.
- **The words are "exact", "kept" and "reproducible"; "verifiable" is not used** in the spec or
  History. An exact answer from a model can be compared, not shown to be right.
- **A row keeps the values of its `kept` leaves for the life of the record,** for every
  producer. The whole-output hash is unchanged. This is what fixes `judgement`: `answer` is
  kept, `reason` goes after seven days.
- **Permanence for numbers and dates is settled in #1448's round,** with a keyed hash weighed
  there. Until then a claim on one is checkable for seven days.
- **`reproducible` follows the format's shape.** On a node whose format is an object it is an
  object naming every leaf with `true` or `false`, for example
  `{ "answer": true, "reason": false }`; otherwise it is a bare `true` or `false`. Publish
  refuses a missing or unknown leaf. Any leaf may be claimed, text included. `computed` and
  `rendered` nodes write every leaf `true`, and the migration to 32 rewrites their bare `true`.
  This replaces the list form and the "mixed claim only" form proposed during the round.
- **On an object format every leaf claimed `true` has its own entry on the row:** the value
  where `kept` is true, its own hash otherwise, with the whole-output hash beside them. One rule
  for all-`true` and mixed claims, so a rerun says which leaf diverged. A list leaf has one hash
  over its values in order. A number or date leaf has no hash of its own until #1448.
- **32 restores the rerun comparison, built on `reproducible`** (#1596). A new job can be
  compared with an earlier one when the package version and the input hash are the same, without
  the engine having held the inputs. Three outcomes: matches, differs, or cannot be compared (a
  different engine version, or an agent whose definition does not pin enough to repeat).
- **No agreement feature in Milestone 40.** An author can write one with a loop and `all`; it
  multiplies model calls, and agreement between runs of one model reduces chance, not error.
  Noted on #1444.
- **What is built from #1415:** the labelling function in the format library, the `leaves`
  member, the kept values and per-leaf hashes on the row, and History's line. The Editor's mark
  is Milestone 41.

Added to #1466: what an agent's attested definition must pin for its claim to be testable (the
weights by hash, the decoding settings and a seed, the inference software, and how hardware
differences are treated). **Flagged, not decided:** the `judgement` definition names
`gpt-5.6-sol` in Foundry, and whether today's attested agents use open-weight models has not
been checked.

## Round 8 (2026-12-09 and 2026-12-10): classifiers, their questions, and combining (#1416)

Settled with the owner. #1416 stays open as the design's issue; its two measurements moved to
#1598 (Milestone 42).

### Facts found first

- **A hand-written combined classifier already publishes at 31.** Tried on a scratch copy of
  `example-classifier-scope`, outside the repository: a package format whose two members are each
  `{ "$ref": "judgement" }`, on a `generated` node, and another node whose `if` reads
  `node.decisions.value.minor.answer`. `scripts/check-workflow-package-v31.cs` answered "would
  publish" once the test stubs were added and `dag.mmd` redrawn.
- **Two agents.** A `judgement` node binds to the `judgement` agent, whose definition carries the
  schema in strict mode and the rule "if the text does not settle the question, answer false and
  say so in the reason". A package's own format binds to `custom-json` (`custom.generated`),
  whose definition answers in plain text; the engine sends the prepared format in the user
  message and validates the reply itself (`RunAgentNodeV31Activity`, as far as read).
- **No cost today.** Eleven packages are at 31; one `judgement` node exists (`test/general`),
  gated to one loop item. `general` has none.
- **A decision's `reads` already holds the full path** of what its condition read (part 08
  § 5.1), so a macro row needs no new member to find the member its `if` read.
- **The models named today are stand-ins.** All five attested agents name a GPT model, used for
  testing until clients are onboarded (the owner, 2026-12-10). Only open-weight models are used
  with clients.
- **A `null` in a body renders as nothing** and publish allows it (part 05 § 2.3).

### What a classifier is

- **A classifier is a `generated` node whose format is a flat object** (its members are leaves,
  none an object or a list) **with at least one closed leaf** (boolean, enum, constant), any
  other leaf being text. **Amended** (`package-questions.md`, P1): a `quoted` judgement is a
  classifier too; the format has at most the one `evidence` member. `judgement`, a package's `{ value: enum }` and "enum with a reason" are
  classifiers. A drafting node and a hand-written combined node are not.
- **`judgement`'s `answer` becomes `boolean | null` at 32.** `null` means the text does not
  settle the question, and the format's description says so. This replaces the `judgement`
  agent's "answer false" rule: with it, "no" and "could not tell" differed only in the `reason`,
  which is open text, hashed and dropped after seven days.
- **Publish refuses `!== false` and a bare `!` on a `judgement`'s `answer`,** pointing to
  `=== true` or `=== false`: otherwise a "could not tell" offers a macro.
- **A hand-written combined node stays allowed** and needs nothing new.

### The `question` member

- **Every classifier has a `question`: a header member, an array of lines** as a part's text is.
  It is required on a classifier and refused on any other node. Empty or white space is refused:
  A11-013 becomes "the question is not blank".
- **A question may place package text and any `kept` leaf** (round 7): a snippet, the `item` of a
  loop over a snippet folder, a closed input, a closed node output. Simple placements only: no
  `if`, loop or renderer pipe. A free input and an open node output are refused. A question that
  reads a node's closed output is the same across reruns only as far as that node is, which the
  owner expects.
- **A value that can be `null` needs a guard in the node's own `if`.** Publish refuses it
  otherwise, with a sentence naming the two fixes: make the input required, or add
  `{ "!==": [ { "var": "input.note_type.value" }, null ] }`. The guard is the author's, in the
  source; the engine adds none. Only the author knows which fix is true, and a derived gate would
  be a second source of skips beside #1592's one gate model. The Editor (Milestone 41) offers
  each fix as one action. Bodies keep today's rule; a change there is #1593's.
- **The engine places the question after the body,** in a single call and a combined one, with no
  toggle. A combined call lists each question after its node id.
- **`resolve.json` holds the question's template and its reads;** the record holds it as rendered.
  A question that places only snippet values is rendered in full at publish.

```
nodes/suits_note_type.md
  "format": "judgement", "if": null,
  "question": ["Does the plan suit a {{ input.note_type.title }}", "note?"]
        | publish
        v
  refused: Node 'suits_note_type' places input.note_type in its question, and that input can be
  unset. Either make the input required, or add to the node's if: { "!==": [ ... , null ] }
```

**Amended on 2026-12-18** (`names.md`, H32): the chosen choice's title is read after `.value`,
so the example's placement is `{{ input.note_type.value.title }}` at 32. The example above is
left as it was written.

### The switch: publish combines classifiers

- **One boolean in `manifest.json`, off by default** (provisionally `combineClassifiers`). Off, a
  package publishes as today; off against on is the comparison #1598 needs.
- **Publish combines classifiers** that sit in the same scope, have equal `if`s and settings,
  have identical body text, and do not read one another. Different text, a different scope, a
  different `if`, a different `onInvalid`, or the same meaning in other words: each stays single.
- **It also combines one classifier across a loop over a snippet folder** when its body and its
  `if` read only values from outside the loop (amended 2026-12-11; first written as "read nothing
  from `item`", which missed a read of a sibling node in the loop body, a different value per
  item). The question is the one place `item` may appear, so
  `Does the plan prescribe {{ item.value.title }}?` over a folder of drugs is one call with one
  group per drug.
- **A loop with an `until` is never combined across its items** (amended 2026-12-11): which items
  run is not known until the run, and a call made ahead would ask about items that never ran. **A
  loop with `max` combines only its first `max` items,** which publish knows. A loop that only
  runs its items in order (`"parallel": false`, no `until`) combines as any other. Part 04 § 2.4.
- **The combined call exists only in `resolve.json`,** written by publish, and is shown read-only
  in the diagram, the record and the Editor. Nothing generated is written to the source
  (as S07-015 drops a compiled copy found there).
- **Each answer sits under its own node id.** Every `if` and every printed decision keeps reading
  `node.prescribes_letrozole.value.answer`; the switch changes how many calls are made and
  nothing else.
- **It uses the `custom` binding as it stands;** no new agent in M40.
- **A combined call too large for the format size limits is split** into several calls in order.
  No new number is set; #1598 can add one with evidence.
- **The publish report lists** each combined call with its questions, and each classifier left
  single with the reason.

### The record

- **One row per call.** The per-leaf record of round 7 **nests as the format nests**: a group for
  each object member, each leaf in its group with its kept value or its hash, each leaf
  addressable under its row's key. It is the one shape for every object format on every row, in
  `resolve.json`'s `leaves` as well. A group carries no status, tokens or retries: those are the
  call's. A combined call has one group per original node.

```
node.standards.decisions:7        the call: status, tokens, retries, whole-output hash
  letrozole
    answer   exact, kept: true
    reason   open, hash
  minor
    answer   exact, kept: null    "could not tell"
    reason   open, hash
```

- **History shows each group as its own line,** with its answer and reason.

### Failure, loops, measuring, building

- **An invalid reply fails or retries the whole call** under `onInvalid`; no retry of one question.
- **One call over items whose text differs is left out,** and no issue is filed for it.
- **The measurements are #1598** (Milestone 42), after specVersion 32 and Milestone 41's Editor,
  on the model clients will use. The result decides whether the component is kept. No comparison
  is run in planning.
- **To add to #1598 and #1591 when posting:** question before against after the body, as a third
  measurement; and the suite running one fictional case against two versions of a package and
  listing the kept leaves that differ (#1596's comparison), later.
- **Designed now; whether it is built in M40 is decided at triage.**
- **Migration to 32:** the building agent proposes each classifier's `question`, split out of its
  body, as a change in the packages repository for the owner to approve and merge. The migration
  tool moves nothing by guesswork. Two classifiers exist today.
  **Amended** (`migration-round.md`, A2 and A10): the rewriter moves a hand-wired classifier
  into its macro with the body unchanged, and the `question` is a hand edit the agent makes
  and records.

**Not checked:** how History keeps a closed input's value for life (it waits for #1448's round).

## Round 9 (2026-12-13): tools the model calls are removed (#1445, #1601)

Settled with the owner. #1445 is closed as not planned; the work is #1601.

### Facts found first

- **Two of the five attested agents carry the SNOMED tool server**
  (`mcp.snomed.consultologist.ai`, `require_approval: never`, `tool_choice: auto`, no
  `allowed_tools`): `concept-extraction`, serving `concept_list`, and `test-json`, serving
  `plaintext`, `markdown_block` and `markdown_inline`. `judgement`, `classification` and
  `custom-json` have none.
- **The engine sees no tool call.** It sends one request through the Responses interface and
  keeps the reply's text and token counts (`AgentSectionGenerator.cs`). The reply does carry the
  calls in order: an `mcp_list_tools` item and one `mcp_call` per call (server label, tool name,
  arguments, status, output or error). No version and no duration.
- **Four nodes use the tool on purpose,** the same four in `general`, `test/general`,
  `example-two-documents` and `example-v12-constructs`: `extract_patient_concepts`,
  `identify_problem`, `create_typical_trajectory`, `create_patient_trajectory`, all
  `concept_list`. No drafting node places the tool guidance.
- **A path refuses a list position** by decision (v31 part 03 § 2.2): position is not identity,
  publish cannot know a list's length, and a produced list's order is not stable.

### Decided

- **Tools the model calls are removed in favour of `retrieve` nodes** (the owner). It may not all
  land in specVersion 32; the timing is decided at triage.
- **RAG is a `retrieve` node feeding an agent node.** No exception for a retrieval tool on an
  agent. The owner first meant RAG to help the model propose SNOMED-like terms, and withdrew
  that: it is a matter of which model is used or how it was trained.
- **No record of tool calls is built in the meantime,** and no condition is written down: all
  text today is test data (the owner).
- **`test-json` loses its tool at 32,** as a new agent version.
- **A node whose agent has a tool is refused `reproducible: true`** on any leaf. (Still in
  force beside round 11: `package-questions.md`, P28.)
- **Once the four nodes are replaced, the agents catalogue refuses any agent definition with
  tools.**

### The grammar of an evidence `source` (point 13 of `reconciliation.md`)

**A `source` names one of the node's reads as `resolve.json` lists them, with no list position,**
and is sent to the model as a closed list to choose from. The engine searches every text leaf of
that read for the quote and records where it found it. This amends round 4, which had allowed
`"node.guideline.value.passages[2].text"`: the position is now found by the engine, not claimed
by the model.

### Replacing the four `concept_list` nodes

| Node | Replacement |
|---|---|
| `extract_patient_concepts` | a `detect` node, a `retrieve` per code to confirm it on the server, a `computed` assembly |
| `identify_problem` | the agent chooses among concepts already in its inputs; a `computed` step rejects a choice not in the list and copies the concept's facts |
| `create_typical_trajectory` | propose, look up, exact match, assemble |
| `create_patient_trajectory` | as `identify_problem` |

```
propose     agent       a list of short single-concept terms
for each term
   lookup   retrieve    the top five candidates from the SNOMED service, with their synonyms
   match    computed    the candidate with a term equal to the proposed term, or none
assemble    computed    the concept list
```

- **The match is exact:** lower-cased, trimmed text against preferred names, fully specified
  names and synonyms (`lower`, `trim`, `filter`, `first`). Several equal candidates: the first in
  the server's order, which is fixed for an edition.
- **No fuzzy matching and no agent in the choosing step.** A `score` step with a registered
  similarity operation was weighed (packages exist: `Raffinert.FuzzySharp` 7.0.1,
  `F23.StringSimilarity` 7.0.1, `Fastenshtein` 1.1.1, all MIT) and left out on the evidence below.
- **A concept's id, type and active state are copied from the lookup's reply,** never written by
  a model. A model can cause a missing code, not a wrong one.
- **An unmatched term, and a code the server does not hold or marks inactive, is kept and
  marked,** never dropped. No second attempt in the first version.

### Measured on 2026-12-13

Throwaway scripts in `/home/factory/Projects/M40/scratch-concepts/`, on the eight fictional notes
of `docs/research/Detected-Producer-Test-Notes.md` and eight fictional problems, with the GPT
stand-in and read-only requests to the SNOMED server (edition 2025-11-30).

| | Loose prompt, eight notes | Tight prompt, eight problems |
|---|---|---|
| Terms proposed | 185 | 90 |
| Matched exactly | 21 (11%) | 49 (54%) |
| of those, through a synonym | 4 | 10 |
| Candidates returned, none equal | 36 | 23 |
| No candidates returned | 128 | 18 |

- **Every match was correct** on the agent's reading, and all but one were the server's first
  candidate. Asking for fifty candidates instead of five found no further equal name among the
  59 failures.
- **The server's search requires every word to match.** "Invasive ductal carcinoma of left
  breast" returns nothing, since SNOMED says "infiltrating". The prompt's wording decides the
  match rate: a loose prompt gave statements ("No history of stroke", "Letrozole 2.5 mg daily").
- **Fuzzy matching at 0.85** (plain sequence ratio) passed three terms in the first run, one
  wrong ("No history of stroke" as "No family history of stroke"), and seven in the second, two
  wrong in meaning ("Insulin therapy" as "H/O: insulin therapy"; "Ambulatory blood pressure
  monitoring" as its report). A word-order-insensitive score gave 1.00 to "Clear surgical
  margins" against "Surgical margins of excised lesion not clear". Confusable pairs score high:
  hypertension/hypotension 0.87, hyperthyroidism/hypothyroidism 0.90.
- **"Take the first hit"** was right about 7 times in 36 where the exact match failed.
- **The detector** (Text Analytics for health, round 3's data on the same notes) returned 544
  entities, 228 with a SNOMED CT code (US edition), against 21 from propose-and-match. All 112
  distinct codes are active on the server, which also returns its own preferred term for each.
- **This host's IPv6 route to the SNOMED server does not connect;** requests go over IPv4.

**Not checked:** whether the detector can run offline; how the SNOMED service returns a
candidate's synonyms over plain HTTP in one request (the measurement used one extra request per
candidate, on the browser route); the match rate on the model clients will use.

## Round 10 (2026-12-13): the critique of 2026-12-08 reviewed

Settled with the owner, point by point over the critique saved in `SESSION-LOG.md` (Session 5).
It amends rounds 4 to 7 where it says so. Each recommendation in this round carried its basis
(measured, read in the code or documentation, or the agent's judgement), and that is now the
practice for every round (the owner, critique point 7).

### Facts found first

- **The detector cannot run offline.** Text Analytics for health ships as a Docker container
  (`mcr.microsoft.com/azure-cognitive-services/textanalytics/healthcare`), which will not start
  without `ApiKey` and a `Billing` endpoint on Azure. Microsoft's list of containers that may
  run disconnected does not include it. Its weights are closed. (Read in Microsoft's
  documentation, 2026-12-13.)
- **The SNOMED service answers a term with its synonyms in one request.**
  `browser/{branch}/descriptions?term=…` searches every description; each hit carries the
  matched term, the concept id and the concept's preferred name ("heart attack" returned
  `Heart attack` for 22298006, Myocardial infarction). The other route is two requests: the
  concept search, then `browser/{branch}/concepts?conceptIds=…`, which returns every
  description of a concept (tried with one id, not five). The server also returns French
  descriptions, so a lookup must filter by language. Three read-only requests were sent.
- **`docs/stack/` (#1597) changes no decision.** It confirms the two Corvus libraries (5.8.12)
  each sit behind an interface of ours (#1458, #1459), and that the package format is the
  largest custom layer, about 190 files under `V31/`.
- **`grounded` is only a reserved word at 31** (`SourceParser.Nodes.cs`, `ReservedProducers`);
  nothing is built on it.
- **An agent definition holds the model's name beside the agent's settings** (`model:
  gpt-5.6-sol`); the address is engine configuration.

### The detector (critique point 1)

- **The health text service is kept,** as the one closed-weight exception (the owner: a hard
  choice, a very good service with Microsoft's support, "hopefully this is a one-off"). Agent
  nodes are to use open-weight models.
- **Not checked:** which of Microsoft's own models are open-weight. From the agent's memory
  only: the Phi family and MAI-DS-R1 are, and DeepSeek's models are.

### The rule language (point 2)

- **Every designed operation goes into 32,** the unused ones included (the owner), on one test:
  each must type-check under the existing rules with no special case. `reduce` and
  `item.accumulator` go in only if they pass it, and otherwise move to an issue.

### `detect` and `retrieve` (point 3)

- **They stay two kinds** (the owner). `detect` is answered by a model reading the input;
  `retrieve` by stored data, looked up through an interface or a database.
- **If a model has any hand in the result, the node is not a `retrieve`** (the owner). A search
  that uses a model to rank stored records is a `detect`, and its catalogue entry pins the model
  version and the data edition. No such service exists today: the SNOMED search matches words.
- The engine code under the two kinds may be shared. That is a build matter, outside the format.

### `using`: every node names what answers it (point 4)

This replaces round 4's "a service is bound as a detector is" (first written here as round 6's) and the ruling of 2026-12-08 "one
detector or service per format", and it reverses #1385 (a node cannot name an agent).

- **`agent`, `detect` and `retrieve` nodes share one member, provisionally `using`,** which
  names the catalogue entry that answers the node. The node's `kind` says which catalogue file
  the name is looked up in.
- **It is required on all three kinds.** There is no default binding (the owner: strict, no
  silent default). It is refused on every other kind (`computed`, `rendered`, `call`, `for`,
  `while`, `if`, `case`).
- **Publish refuses a node whose `format` its named entry does not declare.**
- **The name is settled in #1595** with the other member names. `service` reads oddly on an
  agent node, `provider` is too close to `producer`, and `uses` belongs to imports (#1420).
- **`using` is not `producer`.** `producer` says how the value was made; `using` says who made
  it. On an agent node `generated` or `quoted` is the author's choice and cannot be read from
  the agent's name.

```json
{ "kind": "retrieve", "producer": "retrieved", "using": "snomed-search",    "format": "concept_list", "with": { "term": … } }
{ "kind": "detect",   "producer": "detected",  "using": "health-text",      "format": "health_findings" }
{ "kind": "agent",    "producer": "quoted",    "using": "judgement-strict", "format": "judgement" }
```

- **`bindings.json` is removed at 32.** Each agent's catalogue entry declares the formats it
  writes, as a service's entry declares its format; `custom-json` declares any package format,
  for the `generated` and `quoted` producers (the rule of 2026-12-08 that `custom` takes only
  the producers a model serves, in its new form). A node on a package's own format writes
  `"using": "custom-json"`, and so does the combined classifier call of round 8. The agent
  marked this the largest catalogue change of the round, to be looked at again before it is
  planned. **Amended:** catalogue entry names follow the case rule, so `custom_json`,
  `judgement_strict` and the like (`package-questions.md`, P33).
- **`via` is dropped from `resolve.json` and `lock.json`.** It recorded which route found a
  binding, and there is one route now. The reserved value `"producer"` (#1479) goes with it.
- **The migration from 31 writes `using` on every agent node** from the 31 bindings, with no
  approval step: each format has exactly one agent there.
- **#1586 comes into Milestone 40** (the owner). `using` answers it for agents and detectors.
  Narrowing the candidates for one deployment stays in Milestone 42, as #1603.
- **What is given up:** the catalogue can no longer move a format to a differently named agent
  without editing packages. New versions of one agent still come through the catalogue, and a
  model swap goes through #1602.

### A models catalogue (#1602)

- **Opened in Milestone 40 on the owner's word,** to be grilled with #1466: a `models.json`
  entry holds what describes a model (open-weight or not, the weights by hash, the inference
  details), and an agent definition names an entry. Swapping a model is then a new version of
  one entry, with no agent re-versioned. The issue holds the before and after.
- **Agent nodes get no `model` member,** so a model swap never edits a package.
- **Open in the issue:** whether a definition names a model id or pins an exact entry version,
  which settings belong to the model and which to the agent, and what the attestation hash
  covers.

### One specVersion 32, built in slices (points 5 and 6)

- **There is one specVersion 32** (the owner), not one version per slice.
- **It is built as ordered slices,** each a parent issue with sub-issues in Milestone 40. 32 is
  publishable on the dev app from the first slice and refused in production until the last.
- **The converter slice is planned first,** after triage; building starts on the owner's word.

### `grounded` becomes `quoted` (point 8)

- **The producer is `quoted` at 32, and `grounded` stays reserved** (the owner, after choosing
  between dropping and reserving the word). The engine checks that the quote is in the source,
  not that it supports the answer: "answer: true" with the quote "letrozole was discussed but
  the patient declined" passes. `quoted` claims only what is checked. `grounded` is kept for a
  later check of support, which is not designed or measured.
- Earlier sections of this file say `grounded` for this producer; read `quoted`.

### What this changes for #1601

- `extract_patient_concepts`' replacement uses `detect`, so it depends on the closed-weight
  exception.
- The `lookup` step can be one request on the descriptions route, with a language filter. Not
  measured: whether matching on the hit's term gives the same matches as the measured run,
  which read every description of the top five concepts.

## Round 11 (2026-12-17): models and reproducibility (#1602, #1466, #1478)

Settled with the owner in two rounds of questions. It amends round 7 and #1596 where it says so.
Posted on #1602, #1466, #1478 and #1596 on the owner's word (2026-12-17).

### Facts found first

- **No agent definition holds a decoding setting.** The five files hold a model name, a reasoning
  effort, instructions and a schema; none has a temperature or a seed (the agents repository).
- **The record does not keep the model.** An agent row names the agent and its version (31
  part 08 § 4.1). The service reports the model on every reply, and that is not stored.
- **A hosted model cannot promise the same output.** Microsoft's documentation says of `seed`
  that "Determinism isn't guaranteed" and that variation is "not uncommon" even with the same
  seed and backend fingerprint.
- **A hosted model version does not last.** A deployment can opt out of automatic upgrades, but
  when the version is retired "the deployment stops accepting requests". "Years apart" needs
  weights that are kept.
- **`bindings.json` is the only place that names an agent's version** (`test-json` at 48).
  `agents.json` is keyed by name and then version and can list several.
- **Up to 30 the rerun verdict was an enum written as text** (`pass`, `fail`,
  `no-reproducible-stages`); at 31 it is `null` for every job (`ConsultGenerationState.cs`).
- **Not checked:** which open-weight models will be used, how repeatable each is on fixed
  software and hardware, and which inference servers report a digest of what they loaded.

### The models catalogue (#1602)

- **32 adds `models.json` to the agents catalogue.** Each agent entry and each detector entry
  names an entry in it, closed-weight ones included. A `retrieve` service names none: it has no
  model (round 10).
- **A definition names the model's id only.** The entry's version is fixed for a package when it
  is published, through `lock.json`. A published package version keeps the model it was
  published with. The row records the model entry's name and version beside the agent's.
- **The model entry holds** what identifies the model and how it is run: open or closed weight,
  the weights' hash and source, the quantisation, the inference software and its version.
- **The agent definition holds** how the agent uses it: instructions, schema, reasoning effort,
  decoding settings, a seed.
- **The health text service** gets an entry marked closed weight, with its pinned model version.
- **A hosted model's identity is declared, not verified** (the owner: "yes for now"). The
  entry's hash is the hash of the publisher's released files; the engine's configuration
  declares which entry a deployment serves; the record says the identity was declared. Each row
  also keeps what the service reported about the model. Checking by behaviour (known-answer
  probes) and by the server's own report is #1613, Milestone 42.

### One current version, and `bindings.json` stays removed

- **Each catalogue release marks exactly one current version of each agent and detector.**
  `using` names only the name. Older versions stay listed for packages already published, and
  `lock.json` pins the version at publish.
- **The second look at removing `bindings.json` (asked in round 10) is done.** The version was
  the one gap; with it closed, the removal stands.

### `reproducible` is an expectation (#1466)

- **For now, `reproducible` is an expectation, not a claim** (the owner). The author expects the
  same output on a rerun, and the comparison is the evidence.
- **It is allowed on an agent or `detect` node whatever the model,** open or closed weight, and
  publish requires nothing for it. The catalogue and the record track which the model is.
- **Later it may be refused for closed weight** (the owner). That would be a change to what
  publish accepts, so it would arrive with a spec version.
- **Publish adds a note, without refusing,** when a node expects to repeat but its agent has no
  fixed decoding settings or seed, or its model is closed weight.
- **What the catalogue records, and what the note names:** open weights with a hash, the
  inference software and version, the quantisation, fixed decoding settings, a fixed seed.
  Hardware is not pinned; a difference caused by it cannot be told from a fault from outside.
- This replaces the ruling of 2026-12-01 that the member is "the author's claim", in its wording
  only: nothing further is required at publish, as then.

### Written everywhere, owned by the formatter (#1466, widened)

The owner's comment of 2026-12-09 widened #1466 to the five members a header writes and publish
checks: `reproducible`, `producer`, `modelDerived`, `runDependent`, `profileCarrying`.

- **All five stay written on every node,** in the source files and in `resolve.json`, as at 31
  (the owner).
- **The derived ones are not the author's to edit.** The formatter decided on 2026-12-06 (the
  `cargo fmt` kind) works them out and writes them into each header. Publish refuses a header
  whose derived member is wrong or missing and names the formatter as the fix. The Editor
  (Milestone 41) shows them read-only and runs the formatter on save.
- **The author writes only the two that are choices:** `producer` on an agent node (`generated`
  or `quoted`), and `reproducible` on an `agent` or `detect` node.
- **`reproducible` is derived everywhere else:** `computed`, `rendered`, flow nodes and `call`
  from what they read; an extraction step and a `retrieve` node are `true` by rule, since each
  records a pinned converter, service version or data edition.
- **Round 7's rule stands:** `computed` and `rendered` nodes carry every leaf `true`, now written
  by the formatter.
- **The migration removes no member.**
- **Why:** the files explain themselves, and an edit that makes a node model-derived shows as a
  changed member in the package's history.

The agent first recommended writing a member only where it is a choice and keeping the derived
ones in `resolve.json` alone; the owner accepted that and then replaced it with this. The
formatter as the mechanism is the agent's proposal.

### Requiring what a read may carry (#1478)

- **A deliverable, a check or a node may write one member that constrains what it reads,** for
  example `"requires": { "modelDerived": false }`. Publish refuses when any read could carry the
  flag.
- **The flags it may name are `modelDerived` and `runDependent`.**
  **Amended:** `expect.reads` may name `profile` too, the same three keys as `dependsOn`
  (`names.md`, G7; `package-questions.md`, P35).
- **It is the guard that refuses:** a member the formatter rewrites cannot stop a publish, and
  this can. It covers the `expect` idea of 2026-12-09, since a `computed` node that requires no
  model-derived read is itself not model-derived.
- **The member's name is the names round's** (#1595): `requires` is already the name of the
  manifest's version requirements.

### The comparison (amends #1596)

- **The engine compares whenever what the node read and the engine version are the same.** For
  an agent that means the same sent text. It reports `matches` or `differs`, and shows beside it
  whether the model is open or closed weight and what was pinned.
- **This amends #1596,** which also gave "cannot be compared" for an agent whose definition does
  not pin enough to repeat. Under that rule the mark would never be checked while the agents run
  on the stand-in.
- **One rule for every kind:** a node is compared only when what it read is the same, using the
  run-neutral hash for values that depend on run facts. A profile that changed between the two
  jobs gives `cannot_compare` for the nodes that read it.
- **Only the value the node finally accepted is compared.** Retries are recorded on the row as
  now and not compared, and the same seed is used on every attempt.
- **The outcome is an enum:** `matches`, `differs` or `cannot_compare`, for each compared node
  or leaf, with a `reason` enum beside `cannot_compare`. The reasons known so far: a different
  engine version; different reads; the earlier value gone after seven days; a number or date
  leaf with no hash of its own until #1448.
  **Amended the same day** (`patient-data.md`, rulings 6 and 7): the whole-output hash stays
  for life and a claimed number or date leaf gets its own hash, so the last two reasons fall
  away.
- **`null` is reserved for "not a rerun".** The job's overall verdict is derived from its nodes'
  outcomes. The exact names can change in the names round.
- **Why not `boolean | null`:** `null` already means "not computed", and "cannot be compared"
  needs a reason.

**Measured the same day, for #1465:** the stand-in gave the same 16 classifier answers on two
runs of eight fictional notes (`quick-rulings.md`).

### Left to the plan

- The migration that writes `using`, and the formatter's writing of the derived members.
- What `lock.json` and `resolve.json` show for a model (a `models` list beside `agents`).
- The seed's value and who sets it; the stand-in's `models.json` entry.
- The shape of the publish note, and History's line for the comparison's context.

## Still to do

- **Nothing is left to grill in this group.** #1445 is closed as not planned (2026-12-13); the
  removal of model-called tools is #1601.
- **#1441 is closed** (2026-12-06, on the owner's word). **#1440 stays open** and closes when
  `detected` is built. Unchecked for #1440: the
  health service's price and limits on a paid tier, and Canada Central.
- **From round 10:** #1586 is in Milestone 40 and narrowing by deployment is #1603 (Milestone
  42); the round is posted on #1586, #1595, #1601, #1466, #1439 and #1440 (2026-12-13). Both
  things left then are done in round 11: the second look at removing `bindings.json`, and the
  grilling of #1602 with #1466.
