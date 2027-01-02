# 04. Nodes and producers

This part says how the leaf nodes of a specVersion 32 package behave and what answers each one:
the `producer` values and what each promises, `using` and the four catalogue files, the `detect`
and `retrieve` kinds, the removal of tools a model calls, classifiers, `expect` and `dependsOn`,
the three `on…` structs, and retries. It leans on part 01 for every member's name and shape
(§§ 6, 7 and 17 there) and does not repeat its tables. Formats and their keywords are part 02's,
the rule language part 03's, gates part 05's, prompts, macros and markers part 06's, and the
record part 08's; this part says only what a node's row must hold for the rules here to work.

## 1. The leaf kinds and what answers them

A leaf node is one file, `nodes/<id>.md` (31 part 01 § 1). 32 has six leaf kinds. 31 has four
of them, `agent`, `rendered`, `computed` and `call` (31 part 02 § 1); `detect` and `retrieve`
are new (`producers.md`, rounds 3 and 4).

| `kind` | What runs | Answered by | `producer` | `using` | Body |
|---|---|---|---|---|---|
| `agent` | one model call with a prompt | an agent in `agents.json` | `generated` or `quoted`, the author's choice | required | its prompt |
| `detect` | a model reads one text and returns findings; it writes no text | a detector in `detectors.json` | `detected` | required | none (§ 4.2) |
| `retrieve` | the engine looks up stored data through a service | a service in `services.json` | `retrieved` | required | none (§ 5.1) |
| `computed` | one rule in the rule language | the engine | `computed` | refused | empty |
| `rendered` | one template | the engine | `computed` | refused | its template |
| `call` | a function's body | the engine | `computed` | refused | empty |

- **The kind says how a node runs; the producer says how its value was made.** The two stay
  separate facts, as at 31 (31 part 02 § 1).
- **`detect` and `retrieve` stay two kinds.** A `detect` node is answered by a model reading the
  input. A `retrieve` node is answered by stored data (`producers.md`, round 10).
- **If a model has any hand in the result, the node is not a `retrieve`.** A search that uses a
  model to rank stored records is a `detect`, and its catalogue entry pins the model version
  and the data edition (`producers.md`, round 10). The model version is pinned in the model
  entry the detector's entry names (`design-rulings.md`, R73). **Not ruled:** where such an
  entry pins the data edition. A detector's entry as R73 rules it has no member for one
  (§ 3.3), and R73 does not speak of ranking. No such service exists today
  (`producers.md`, round 10).
- **A classifier is not a kind.** It is an `agent` node with a `question` (§ 7)
  (`names.md`, "The kinds 32 adds").
- **The four concept nodes of the public packages are not kinds either.** Each is replaced by
  `detect`, `retrieve`, `agent` and `computed` nodes (§ 6) (`names.md`, "The kinds 32 adds").
- **Flow nodes and checks are always `computed`** and name no entry (part 01 § 6.1). A `call`
  or flow node is `computed` even when its body holds an agent node; what spreads from that node
  is `dependsOn.model` (31 part 02 § 1.3).

## 2. `producer`

### 2.1 The values

Every node writes `producer`, and the engine records it on the node's row (31 part 02 § 1.3).
Part 01 § 6.1 says where each value is written. This table says what each one promises.

| Value | What it promises | Who writes it | Who checks it |
|---|---|---|---|
| `computed` | no model ran at this node: a rule, a template or a function's body made the value | fixed by the kind | publish, against the kind |
| `retrieved` | the value is exactly what a service returned, and no model made it | fixed by the kind | publish, against the kind |
| `extracted` | the text was read out of a file, by the engine's own code or by a service | the engine, on the extraction step's row; no author writes it | nothing in the package |
| `detected` | a model ran over the input and returned a label, a span or a score; it wrote no text and nothing was sampled | fixed by the kind | publish, against the kind |
| `quoted` | every quote the reply wrote was found in what the node read | the author, on an `agent` node | publish against the format; the engine on every run |
| `generated` | a model wrote the value, so it may differ between runs | the author, on an `agent` node | publish, against the format |

(`producers.md`, rounds 1, 2, 3, 4 and 10; 31 part 02 § 1.3.)

- **The order above is the notes' own:** `computed`, `retrieved`, `extracted`, `detected`,
  `quoted`, `generated`, with `retrieved` "placed second" (`producers.md`, round 4, read with
  round 10's rename).
- **Nothing reads the order.** The six values are a closed set with no rank. No rule, check or
  engine step compares two producers, and a package cannot read a producer at all. The order
  is only the order in which the documents and the schema list the values
  (`open-decisions-proposals.md`, E37; `producers.md`, rounds 1 and 4). Not checked: whether History's planned grouping
  of rows, in Milestone 41, means to use the order.
- **On an `agent` node the producer is a choice,** and it cannot be read from the agent's name.
  `producer` says how the value was made; `using` says who made it (`producers.md`, round 10).
- **Everywhere else the producer follows from the kind.** The formatter writes it, and publish
  refuses a header whose value is wrong or missing and names the formatter
  (`producers.md`, round 11).
- **`grounded` is reserved and refused.** It is kept for a later check that a quote supports
  the answer, which is not designed or measured (`producers.md`, round 10; `names.md`,
  ruling 8).
- **`attention` is not a word of 32.** It is refused like any value outside the producer list,
  with no sentence of its own. `grounded` is the only reserved producer word
  (`open-decisions-proposals.md`, E38; `producers.md`, the opening and round 10). Not checked: the code's
  `ReservedProducers` list was not opened. Whether `extracted`, which the engine writes and no
  author may write, is called "reserved" at 32 is not answered by E38.
- **A package cannot read a producer.** It is in the record (`producers.md`, round 1). History
  shows it from Milestone 41; until then it is in the downloaded record
  (`design-rulings.md`, R25).
- **Input elements have no producer.** They keep their `origin` (31 part 02 § 1.3;
  `producers.md`, round 1).

### 2.2 `generated`

- **An `agent` node whose format has no evidence list is `generated`.** Publish refuses a
  `generated` node whose format, as narrowed at its use, has an evidence list
  (`producers.md`, round 2).
- **A `generated` node on a format with a nullable `evidence` member writes `"evidence": null`.**
  The use is narrowed with `"x-evidence": "none"`, and the model is sent a schema that allows
  only `null` there (`producers.md`, round 2).
- **A second agent node that reads an answer and its quotes, to judge whether they support each
  other, is `generated`** and recorded as such (`producers.md`, round 2).

### 2.3 `quoted`

A `quoted` node is an `agent` node whose reply quotes what it read. The engine checks each quote
on every run (`producers.md`, rounds 2 and 10).

**What it promises, and no more.** Every quote written was found in what the node read. It does
not say the quote supports the answer: "answer: true" with the quote "letrozole was discussed
but the patient declined" passes. Whether a quote supports the answer is left to a person in
History, or to an author's own check or node (`producers.md`, rounds 2 and 10).

**The evidence list.**

- **`evidence` is a registry format:** a list of objects the model writes, each
  `{ source, quote }`. `quote` is `plaintext` (`producers.md`, round 2).
  **Ruled 2026-12-25:** `quote` has its own description, sent in place of `plaintext`'s
  "Plain text, with no markup.": "A passage copied from the source exactly, character for character, with any markup characters it holds, such as asterisks: no changed spelling, no added or dropped words, no ellipsis." A quote
  from a Markdown source then keeps its markup, and the match stays exact (`design-rulings.md`,
  R252; `model-trials.md`).
- **A format carries evidence by a member that references it,** in one of two ways. A member
  `{ "$ref": "evidence" }` is always a list, and the format's node is `quoted` with nothing more
  written. A member that is the `evidence` list or `null` serves both producers, and each use
  narrows it with `x-evidence`: `"quoted"` restricts the member to the list, `"none"` to `null`
  (`producers.md`, round 2). The keyword is part 02's.
- **The producer and the format agree, both ways.** Publish refuses a `quoted` node whose
  format has no evidence list, and a `generated` node whose format has one. So quotes that are
  written are always checked (`producers.md`, round 2).
- **The rule counts an `evidence` member at any depth.** A node is `quoted` when its format has
  an evidence list anywhere inside it, and every quote at every depth is checked
  (`producers.md`, round 4).
- **An empty list is allowed.** An absence cannot be quoted, so a "no" answer may have no
  quotes. The record keeps the number of quotes, and an author who wants at least one writes a
  check for it (`producers.md`, round 2; `package-questions.md`, P8).
- **`null` and an empty list say different things.** `null` is a node that makes no claim, and
  is written only under `"none"`. Under `"quoted"` the member is always a list
  (`producers.md`, round 2).
- **Citations are one evidence list for each value.** An author who wants claims cited one by
  one writes a format that is a list of claims, each with its own `evidence` member
  (`producers.md`, round 4).

**A quote's `source`.**

- **A `source` names one of the node's reads, as `resolve.json` lists them, with no list
  position.** The model is sent the reads as a closed list to choose from
  (`producers.md`, round 9, which amends round 4).
- **The engine finds the place.** It searches every text leaf of that read for the quote and
  records where it found it. The model never claims a position (`producers.md`, round 9).
- **Publish notes a quoted node that reads more than one text.** The entry is in the publish
  report's `notes` and says the body must tell the texts apart; with nothing between two
  texts a model named the wrong one for half its quotes. A quote named to the wrong source
  is not found and goes to `onInvalid`. The engine writes nothing into the body
  (`design-rulings.md`, R253; `model-trials.md`). The entry is
  `{ "node": "node.asks_for_review", "note": "several_texts", "reasons": ["input.consult_draft.content", "input.prior_letter.content"] }`,
  with `reasons` listing the node's reads that hold text, and the sentence "Node '<id>' quotes from more than one text. Its body must say which text is which, or its quotes may name the wrong one."
  (`design-rulings.md`, R261).
- **A source must be a read that has text.** A quoted node may not give, as a source, a file it
  read as `.value` (`package-questions.md`, P43).
- **A read may be a retrieved value.** An agent node that quotes what a `retrieve` node
  returned is `quoted`, with the same promise (`producers.md`, round 4).
- **A read is spelled as `resolve.json`'s `reads` list spells it, suffix included:**
  `"input.consult_draft.content"` (`producers.md`, round 9; 31 part 07, the `reads` row). Round
  2's example wrote `"input.consult_draft"`; round 9 is later, and the bare form is never
  written (`open-decisions-proposals.md`, E9). Not checked: how the `reads` list is written at 32.
  **Ruled 2026-12-25:** the spelling is 31's, the rooted key and one member, and a snippet or a
  macro is never a source (`design-rulings.md`, R244).
- **In the registry's `evidence` file, `source` is a plain `string`.** One registry file cannot
  hold a list that differs for each node. The engine sends the model that string narrowed to
  an `enum` of the node's reads that have text, and refuses any other reply as invalid
  (`open-decisions-proposals.md`, E9; `producers.md`, round 9; `package-questions.md`, P43). Not checked: whether a
  read of `item.…` or of `.items` may be a source.

**How a quote is checked.**

- **By an exact match after a fixed normalisation:** Unicode form NFC, runs of white space
  collapsed to one space, case kept. Punctuation and Markdown are not normalised away. For a
  Markdown value the quote is matched against the source text. The rule has a version, recorded
  on the row (`producers.md`, round 2).
- **Against what the node itself read.** For an extracted input that is the extracted text. A
  quote found only in something the node did not read does not count
  (`producers.md`, round 2).
- **Fuzzy search explains a failure and never passes one.** A near match can differ in the one
  word that matters. When the exact match fails, the engine finds the nearest passage and
  records where the quote differs (`producers.md`, round 2).
- **A quote that is not found makes the reply invalid.** It goes to the node's `onInvalid`
  (§ 10.2), so a retry can ask again. The value is never downgraded to `generated`
  (`producers.md`, round 2; `package-questions.md`, P8).
- **The retry after a failed quote is fixed engine text.** It names which quote failed and in
  which source. It never carries the quote or the nearby passage. 31's rule that a retry never
  quotes the reply stands, and round 2's "the retry message carries that" is amended
  (`design-rulings.md`, R20; § 10.2).

**What the record sees.** One entry for each quote, in the value's order: the source, the
quote's hash, whether it was found, the offset and length of the match, the number of matches,
and for a failed quote a hash of the nearest passage and where it differs. The passage and
where it differed are in the job's text, which the seven-day sweep deletes; the row holds only
the hash (`design-rulings.md`, R100, which corrects R20's "on the row"; part 08 § 5.8). Offsets count Unicode code points into the value as stored, before
normalisation. When a quote occurs more than once the
entry keeps the first match. The match and its place are the engine's, so they are in the
record and not in the value: the engine does not rewrite a reply. The member names are settled
when the slice is planned (`producers.md`, round 2). The shape is part 08's.

**A worked example.** A made-up package format, `finding`, has a text member `summary` and a
member `evidence` that is the evidence list or `null`. `nodes/plan_finding.md`:

```json
{
  "kind": "agent",
  "producer": "quoted",
  "using": "custom_json",
  "title": "Finding the plan",
  "description": null,
  "format": { "$ref": "finding", "x-evidence": "quoted" },
  "if": null,
  "alwaysRun": null,
  "expect": { "reproducible": { "summary": false, "evidence": false }, "reads": {} },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "prompt": { "format": "plaintext", "parts": null,
              "markers": { "ordered": false, "sentence": true } },
  "onInvalid": { "action": "retry", "sentence": true },
  "onEmpty": { "action": "fail", "sentence": true },
  "onFailure": { "action": "retry", "sentence": true }
}
```

`expect.reproducible` names both leaves of `finding`. The evidence list is one leaf (§ 8.1)
(`design-rulings.md`, R2).

The fictional draft says "Start the new tablet at 2.5 mg daily." The first reply is:

```json
{
  "summary": "The plan starts a new tablet.",
  "evidence": [
    { "source": "input.consult_draft.content", "quote": "Start the new tablet at 25 mg daily" }
  ]
}
```

1. The engine normalises the quote and the draft and looks for an exact match. There is none:
   the draft says "2.5 mg".
2. It finds the nearest passage and records the quote as not found. The passage and where it
   differs go in the job's text, and the row holds a hash (`design-rulings.md`, R100).
3. The reply is invalid. `onInvalid` is `retry`, so the engine asks once more. Its message is
   fixed text that names the failed quote and its source, `input.consult_draft.content`, and holds
   neither the quote nor the passage (`design-rulings.md`, R20).
4. The second reply quotes "Start the new tablet at 2.5 mg daily". It is found once. The row
   records the match's offset and length, and the node completes as `quoted`.

Had `onInvalid` been `fail`, or had the second reply failed too, the node would have failed with
the engine's sentence, and a failed node fails its job (31 part 09 § 3.4).

**What was measured.** On eight fictional notes, a classifier carrying `evidence` kept every
answer right and all 70 quotes it wrote passed the exact match; no retry was seen. This was on
the closed-weight stand-in model only (`producers.md`, round 3, "The eight notes").

### 2.4 `extracted`

- **The engine records `producer: "extracted"` on the extraction step's row.** The author
  writes nothing more: a `source.extract` that is not `null` already says it
  (`producers.md`, round 1).
- **One value for every way of reading a file.** The row says how: the method (the engine's own
  code, or a service), the converter and its version, and the service's model version. A
  transcript file and the speech-to-text path have extraction rows too
  (`producers.md`, round 1).
- **An extraction step is `reproducible` by rule** (§ 8.1).

Extraction itself, the converter and the confidence on the row are part 02's.

### 2.5 `detected`, `retrieved` and `computed`

- **`detected`** is fixed on a `detect` node (§ 4). It names the guarantee that no text was
  written and nothing was sampled. A transformation after the reading is a `computed` node
  (`producers.md`, round 3).
- **`retrieved`** is fixed on a `retrieve` node (§ 5). An agent node reading a retrieved value
  adds no producer of its own: "generated from recorded sources" is a `quoted` node reading a
  `retrieved` value (`producers.md`, round 4).
- **`computed`** is unchanged from 31 (31 part 02 § 1.3).

### 2.6 The clinician's own

32 has no producer for text a clinician wrote or changed. In-app editing is Milestone 41's
(#1616). The owner leans to each changed span getting a "clinician" producer, and that design
is #1616's (`review-delivery.md`, ruling 8). Text a clinician types into an input has an
`origin`, not a producer (§ 2.1).

## 3. `using` and the catalogues

### 3.1 `using`

Part 01 § 6.2 gives the member. Its behaviour:

- **`agent`, `detect` and `retrieve` nodes name the catalogue entry that answers them.** The
  node's `kind` says which file the name is looked up in: `agents.json`, `detectors.json` or
  `services.json` (`producers.md`, round 10; `names.md`, ruling 8).
- **There is no default.** A node of these three kinds with no `using` is refused, and so is a
  `using` on any other kind (`producers.md`, round 10).
- **Publish refuses a node whose `format` its named entry does not declare**
  (`producers.md`, round 10).
- **A node on a package's own format names `custom_json`,** which declares any package format
  for the `generated` and `quoted` producers. A `detect` or `retrieve` node on a package's own
  format is refused at publish: a detector or a service returns the one format its entry names
  (`producers.md`, rounds 5 and 10; `package-questions.md`, P33).
- **`using` holds the entry's name only, never a version** (`producers.md`, round 11).
- **No node has a `model` member,** so a change of model never edits a package
  (`producers.md`, round 10).

What the author gives up: the catalogue can no longer move a format to a differently named agent
without packages being edited. New versions of one agent still come through the catalogue
(`producers.md`, round 10).

The refusal sentence for a `detect` or `retrieve` node on a package's own format is proposed and
not reviewed; it is written when the spec text is written (`producers.md`, round 5;
`package-questions.md`, "Left where earlier rulings put them").

### 3.2 `bindings.json` and `via` are removed

- **`agents/v32/` has no `bindings.json`.** At 31 that file chose an agent by format and
  producer, and a node could not name one (31 part 02 § 7). At 32 each entry declares the
  formats it writes, and the node names the entry (`producers.md`, rounds 10 and 11).
- **`via` is dropped from `resolve.json` and `lock.json`.** It recorded which route found a
  binding, and there is one route now. The reserved value `"producer"` goes with it
  (`producers.md`, rounds 5 and 10).
- **The 31 folder and its reader stay as built** (`producers.md`, round 5).
- **The migration writes `using` on every agent node from the 31 bindings,** with no approval
  step: each format has exactly one agent there (`producers.md`, round 10). Part 09 has the
  step.
- **Ruled:** `binding` leaves the row. `agent`, `detector` and `service` are each
  `{ name, version }`, and the row's `format` and `producer` say what `binding` said
  (`design-rulings.md`, R176; part 08 § 5.2).

### 3.3 The four files and what an entry holds

Part 01 § 1.2 lists the files and § 17 gives each entry's members in full. The members are
ruled (`design-rulings.md`, R71 to R76, which accept `open-decisions-proposals.md`, E29, with
one rename). In behaviour:

| File | An entry is | What one version fixes | Ruling |
|---|---|---|---|
| `agents.json` | an attested agent | what publish reads (the producers it serves, the formats it writes, the model entry it names), and the hash of the definition it was released with | `producers.md`, rounds 10 and 11; `design-rulings.md`, R57 and R72 |
| `detectors.json` | an attested detector | the service, its API version, the model entry it names, its one argument, the one format it returns, its `limits`, the time allowed for a polled job | `producers.md`, rounds 3, 4 and 11; `design-rulings.md`, R73 |
| `services.json` | an attested service | its requests in order (the method, the path and the reply's expected content type of each), its arguments, the one format it returns, the edition, the statement that it logs no queries | `producers.md`, round 4; `package-questions.md`, P24; `design-rulings.md`, R39, R74 and R104 |
| `models.json` | a model | what identifies it and how it is run: the publisher's name and version, open or closed weight, the weights' hash and source, the quantisation, the inference software and its version | `producers.md`, round 11; `design-rulings.md`, R75 |

**The file is the same for all four kinds** (`design-rulings.md`, R71):

- **It holds `version`, `current` and the kind's map:** `agents`, `detectors`, `services` or
  `models`, keyed by name and then by version.
- **`current` maps each name to its one current version.** It sits beside the entries, so an
  old version's entry and its hash never change when a new version becomes current.
- **Every entry has `title` and `description`.**

**The members of each kind's entry,** beside `title` and `description`:

| Kind | Members | Ruling |
|---|---|---|
| agent | `producers`, `formats`, `anyPackageFormat`, `model`, `definitionHash`, `strictRejects`, `retry`, `mediaTypes`, `deployedName` | `design-rulings.md`, R72, R134, R183 and R230 |
| detector | `service`, `apiVersion`, `model`, `inputs`, `format`, `limits`, `timeoutSeconds`, `retry` | `design-rulings.md`, R73 |
| service | `requests`, `inputs`, `format`, `edition`, `logsQueries`, `retry`, `keyHeader` | `design-rulings.md`, R74, R104, R154 and R230 |
| model | `identity { name, version }`, `weights { open, hash, source, quantisation }`, `software { name, version }` | `design-rulings.md`, R75 |

- **`anyPackageFormat` is a boolean.** `true` means the agent also writes any format a package
  defines, as `custom_json` does. The proposal named it `packageFormats`; the ruling renames it
  (`design-rulings.md`, R72).
- **A catalogue entry writes a format exactly as a node does:** a name, or a named format
  narrowed where it is used (`formats.md`, #1426). Round 3's bare `{ "$ref": … }` is replaced
  (`design-rulings.md`, R76). So an agent's `formats` may hold `"plaintext"` and
  `{ "$ref": "markdown", "x-layout": "block" }`, and a detector's `format` is
  `"health_findings"`.
- **An agent, a detector and a service entry each carry a `retry` struct** (§ 11.3). A model
  entry carries none (`names.md`, H14 and H35).
- **No address is in a package or in the catalogue.** An entry names a service; the engine's
  configuration holds the address and the list of allowed hosts, as it holds the model
  service's address for agents (`producers.md`, round 3).
- **A detector's `limits` is required.** It says what the detector was measured on, the score
  and the known misses. The Editor shows it, in Milestone 41 (`producers.md`, round 3).
- **A detector entry names a model entry and carries no `modelVersion`.** Round 11 replaces
  round 3 here: the pinned model version is in the model entry, and a new model version is a
  new version of the model entry, not of the detector's entry. A package is still published
  again before it runs on the new model (`design-rulings.md`, R73; `package-questions.md`,
  P25).
- **A detector's one argument is named `text`,** on every detector
  (`design-rulings.md`, R73).
- **A service's `requests` is a list in order,** each `{ method, path, contentType, body }`
  (`body` holds the request's fixed members, R223). How one
  reply feeds the next request is engine code for each entry (`design-rulings.md`, R74; § 5.2).
- **Every argument of a service is sent in the request's body.** An argument has no `sentIn`
  member: R74's member goes away, and with it the catalogue's check on `address`. A service
  entry may only use routes that take its arguments in the body
  (`design-rulings.md`, R104 and R21; § 5.3).
- **A service's `logsQueries` may only be `false`** (`design-rulings.md`, R74; § 5.4).
- **Every outside service that is sent patient text must be known to keep it no longer than it
  needs to answer.** A detector is one: it is sent the node's whole text. No member is added
  to a detector's entry for this until the facts are in. The agent owes them, from each
  service's own documentation, before the plans of slices 1 and 2
  (`design-rulings.md`, R105; § 4.2; part 08 § 8). **Read 2026-12-23:** Speech keeps nothing;
  Document Intelligence and Content Understanding keep up to 24 hours and have a delete
  operation; the Language service keeps the result 24 hours and logs input text 48 hours
  unless `loggingOptOut` is set. **Ruled:** that is acceptable when the engine sets
  `loggingOptOut` on every detector request, calls the delete operation as soon as it has
  read each result, and logs a failed delete with no patient text
  (`design-rulings.md`, R160).
- **For a closed-weight model `weights.open` is `false`,** and the hash, the source, the
  quantisation and the software are `null`, meaning not known (`design-rulings.md`, R75).
- **An agent's instructions, schema mode and reasoning effort stay in its definition file.**
  The catalogue entry holds what publish reads, and the hash of the definition it was released
  with, in `definitionHash` (`design-rulings.md`, R57 and R72).
- **The decoding settings and the seed sit in the agent's definition file too**
  (`producers.md`, round 11: "The agent definition holds how the agent uses it: instructions,
  schema, reasoning effort, decoding settings, a seed"). R57 did not name them and does not
  change that. Publish reads whether they are fixed for its note (§ 8.1); how it reads them
  from the definition is left to the plan.
- **Once the four concept nodes are replaced, the agents catalogue refuses any agent definition
  with tools** (§ 6) (`producers.md`, round 9).
- **`agents/v32/` starts with 31's five agents under snake_case names:** `test_json`,
  `judgement`, `classification`, `concept_extraction` and `custom_json`
  (`design-rulings.md`, R56).
- **An agent is added only when a slice needs one** (`design-rulings.md`, R56). The names
  `judgement_strict`, `note_writer` and `note_reader` in the notes and in this part's examples
  are made up, and they are not in the catalogue of R56.
- **`concept_extraction` is dropped in the slice that replaces the four concept nodes** (§ 6)
  (`design-rulings.md`, R56).
- **The agent `test_json` is renamed `text_writer`, in the renames plan,** after one check:
  whether the catalogue name must equal the name the agent is published under in the model
  service. If it must, the rename reaches a deployed name and waits for the owner
  (`design-rulings.md`, R82). **Checked and ruled on 2026-12-23:** at 31 the catalogue name
  is passed to the model service as the deployed name, and the service allows no underscore
  in a name. So at 32 an agent's entry gains a member holding its deployed name,
  written out for every agent and refused when missing; the catalogue names keep their
  underscores (`design-rulings.md`, R134). With `mediaTypes` (`design-rulings.md`, R183) an
  entry has nine members of its own.
- **Not ruled:** which formats and producers each agent declares. Round 5 left "the `grounded`
  rows the 32 catalogue needs" to the plan, and round 10 says only what `custom_json` declares.
  R72 names the members that hold them, not their values.
  **Ruled 2026-12-25:** 31's bindings are carried over: `text_writer` declares `generated` for
  `plaintext` and both Markdown layouts; `classification` and `concept_extraction` declare
  `generated` for the format of their name; `judgement` declares `generated` and `quoted` for
  `judgement` with `x-evidence` `none` and `quoted`; `custom_json` declares `generated` and
  `quoted` for any package format (`design-rulings.md`, R236).
- **Not checked:** the values in E29's examples are made up (the paths, the 120 seconds, the
  hashes, the model names). Left out of E29: a detector's size limit for `too_long`, and
  whether an entry may still say it has tools before slice 6
  (`open-decisions-proposals.md`, E29). **Ruled 2026-12-25:** it has no such member; the
  refusal is on from the end of slice 2 (`design-rulings.md`, R249).

A made-up `agents.json`, as E29 writes it with R72's rename
(`open-decisions-proposals.md`, E29):

```json
{
  "version": "v2027.01.1",
  "current": { "note_writer": 3 },
  "agents": {
    "note_writer": {
      "3": {
        "title": "Note writer",
        "description": null,
        "producers": ["generated"],
        "formats": ["plaintext", { "$ref": "markdown", "x-layout": "block" }],
        "anyPackageFormat": false,
        "model": "drafting_model",
        "definitionHash": "sha256:0000",
        "strictRejects": ["format"],
        "retry": { "error": { "attempts": null }, "capacity": { "waitMinutes": null } },
        "mediaTypes": [],
        "deployedName": "note-writer"
      }
    }
  }
}
```

A made-up `detectors.json`. The entry names the model entry `health_text_model` and holds no
model version (`design-rulings.md`, R73):

```json
{
  "version": "v2027.01.1",
  "current": { "health_text": 1 },
  "detectors": {
    "health_text": {
      "1": {
        "title": "Health text detector",
        "description": null,
        "service": "azure_language_healthcare",
        "apiVersion": "2023-04-01",
        "model": "health_text_model",
        "inputs": { "text": { "title": "Text", "description": null, "format": "string" } },
        "format": "health_findings",
        "limits": ["Measured on eight fictional notes; misses a hedge far from the drug name."],
        "timeoutSeconds": 300,
        "retry": { "error": { "attempts": null }, "capacity": { "waitMinutes": null } }
      }
    }
  }
}
```

The `services.json` example is in § 5.2. Part 01 § 17 has the `models.json` one.

### 3.4 Versions

- **Each catalogue release marks exactly one current version of each agent, detector, service
  and model.** It writes the version in the file's `current` map, beside the entries. Older
  versions stay listed for packages already published, and their entries and hashes do not
  change (`producers.md`, round 11; `design-rulings.md`, R71).
- **A service and a model have one current version too,** since `using` and an agent's `model`
  hold a name only and publish must pick one version to pin
  (`open-decisions-proposals.md`, E29; `design-rulings.md`, R71).
- **`lock.json` pins the version at publish.** A published package version keeps the entry
  version it was published with, and its hashes do not move when the catalogue moves
  (`producers.md`, round 11; `names.md`, G24, "Checked afterwards").
- **A change to an entry reaches a package only when the package is published again.** This is
  why an entry's `retry` numbers may be `null` (§ 11.3) (`names.md`, G24 and G25).
- **One version for each name in a package's `requires`,** for agents, detectors and services,
  as 31 has for agents (`producers.md`, round 5).
- **`requires` at 32:** `kinds` gains `detect` and `retrieve`, and two new members, `detectors`
  and `services`, are shaped like `agents` (name to exact version, `{}` for none)
  (`producers.md`, "Decided (2026-12-06): `requires` at 32").
- **An engine with no address configured for a detector or a service a package requires refuses
  the job before it starts,** and names what is missing (`producers.md`, the same decision).
  The settings are `Services__<entry name>__Address` and `Detectors__<entry name>__Address`,
  with no default, and `Services__<entry name>__Key`, a secret setting required exactly when
  the entry's `keyHeader` is not `null` (`design-rulings.md`, R230).
- **A service's edition is held by its entry, in `edition`, and pinned through `lock.json` at
  publish.** The member is `null` where the service has no editions
  (`design-rulings.md`, R74; `open-decisions-proposals.md`, E29). A node
  never writes it. A new edition is a new version of one entry, no package is edited, and a
  published package keeps the edition it was published with. Two editions needed side by side
  are two entries (`package-questions.md`, P24). **Ruled 2026-12-24:** a package moves to a new
  edition by being published again and its pin moved, and a job whose package pinned an
  edition the deployment no longer serves is refused at its start (`design-rulings.md`, R224;
  § 3.5).
- **Left to the plan:** what `lock.json` and `resolve.json` show for a model, for example a
  `models` list beside `agents` (`producers.md`, round 11, "Left to the plan").

### 3.5 Models

- **Each agent entry and each detector entry names a `models.json` entry,** closed-weight ones
  included. A service names none: it has no model (`producers.md`, round 11).
- **A definition names the model's id only.** The model entry's version is fixed for a package
  at publish, through `lock.json`, beside the agent's. A published package version keeps the
  model it was published with (`producers.md`, round 11; `package-questions.md`, round D, "Read
  first").
- **Swapping a model is a new version of one model entry,** with no agent re-versioned and no
  package edited (`producers.md`, round 10, "A models catalogue"). The same holds for a
  detector: a new model version from its service is a new version of the model entry, and the
  detector's entry does not change (`design-rulings.md`, R73).
- **A model entry holds three groups:** `identity { name, version }`, the publisher's own name
  and version of the model; `weights { open, hash, source, quantisation }`; and
  `software { name, version }`, the inference software (`design-rulings.md`, R75).
- **The engine's configuration declares which model entry a deployment serves**
  (`producers.md`, round 11).
- **A job is refused at its start when the deployment serves another model version than the
  package pinned,** with a sentence saying the package must be published again. The cost is
  operational: at a model swap every package in use is published again before it runs
  (`package-questions.md`, P25). The bulk publish door that this needs is kept
  (`migration-round.md`, A9); it is part 09's.
- **A service's edition is moved in the same way** (`design-rulings.md`, R224). The deployment's
  settings say which edition of each service it serves, and a job is refused at its start when
  its package pinned another, with a sentence saying the package must be published again. When
  a new edition is loaded on the server, a new version of the service's entry is released, the
  setting is moved, and the owner runs the bulk publish door. The reason is the licence: both
  SNOMED agreements ask for an upgrade to a new release within 180 days of its notice (clause
  6.2 of each; the agent's reading, not legal advice). A release may be skipped for a later
  one, so this is needed at least twice a year. The 180 days are the owner's to keep, in the
  operator's runbook; the engine does not count days. The setting is
  `Services__<entry name>__Edition`, as in `Services__snomed_search__Edition`, holding the
  entry's `edition` string, with no default: an engine without it refuses the job at its
  start (`design-rulings.md`, R226). The refusal's sentence is drafted in
  `../clinician-sentences.md`. A rerun has no special rule: it runs the earlier job's package
  version, so it is refused in the same way when that version pinned a retired edition
  (`design-rulings.md`, R231).
- **A hosted model's identity is declared, not verified.** The entry's hash is the hash of the
  publisher's released files, and the record says the identity was declared. Each row also keeps
  what the service reported about the model. Checking by behaviour is #1613, in a later
  milestone (`producers.md`, round 11).
- **The row records the model entry's name and version beside the agent's**
  (`producers.md`, round 11).

**Open and closed weight.**

- **The goal is open-weight models only, with the whole setup reproducible offline.** A hosted
  model version does not last: when it is retired the deployment stops accepting requests. Two
  runs years apart need weights that are kept (`producers.md`, rounds 7 and 11).
- **Today's models are a closed-weight stand-in.** All five attested agents name one GPT model,
  used for testing until clients are onboarded (`producers.md`, round 8, "Facts found first").
- **32 goes to production on the stand-in,** without waiting for the open-weight models to be
  chosen. The measurements that used the stand-in are repeated when a model is chosen, and by
  P25 the swap means publishing every package in use again (`package-questions.md`, P29).
- **The health text service is the one closed-weight exception that is meant to stay.** It
  cannot run offline, and its weights are closed. It gets a model entry marked closed weight,
  with its pinned model version (`producers.md`, rounds 10 and 11). In that entry
  `weights.open` is `false`, the version is in `identity.version`, and the hash, the source,
  the quantisation and the software are `null`, meaning not known
  (`design-rulings.md`, R75).
- **Milestone 43 owns the choice of the open-weight models** (`design-rulings.md`, R88, which
  settles what P29 left not decided). **Not ruled:** the test a model must pass.
- **Left to the plan:** the stand-in's `models.json` entry (`producers.md`, round 11).
- **Not checked:** which open-weight models will be used, how repeatable each is on fixed
  software and hardware, and which inference servers report a digest of what they loaded
  (`producers.md`, round 11).

**A worked example.** A made-up package names `"using": "note_writer"` on one node.

1. At publish the catalogue's current version of `note_writer` is 3, and that version names the
   model entry `drafting_model`, whose version is 2. `lock.json` pins `note_writer` at 3 and
   `drafting_model` at 2.
2. A catalogue release makes `note_writer` version 4 current. The published package keeps
   version 3. A package published after the release gets version 4.
3. The operator moves the deployment to `drafting_model` version 3. The next job of the
   published package is refused at its start: the package must be published again.
4. The package is published again. `lock.json` pins `drafting_model` at 3, and jobs run.

## 4. The `detect` node

### 4.1 What a detector is

- **A detector is a model that reads one text and returns findings.** It writes no text and has
  no prompt, so a `detect` node is not an `agent` node (`producers.md`, round 3).
- **A `detect` node returns findings, not an answer.** "Is letrozole recommended?" is a
  `computed` node over the findings (`producers.md`, round 3).
- **The first detector's entry is `health_text` and its format is `health_findings`**
  (`design-rulings.md`, R10).
- **The first detector is Azure's Text Analytics for health,** built in Milestone 40 although it
  did not pass the bar set for it. Its measured misses are written in its entry's `limits`. The
  bar stays as the test a later detector is reported against (`producers.md`, round 3, "What is
  built").
- **The bar:** on a fictional test set with negation, hedging, synonyms and misspellings, the
  detector does at least as well as today's `generated` classifier, and does not miss a negation
  the classifier catches (`producers.md`, round 3).
- **What was measured:** on eight whole fictional notes and two questions the classifier got 16
  of 16 and the health service 11 of 16. Its own misses are a hedge far from the drug name and
  past use with no marker. The whole measurement is in
  `docs/research/Findings-Detected-Producer.md` (`producers.md`, round 3).
- **Attention readings as a second detector are not in Milestone 40** (#1585)
  (`producers.md`, round 3).

### 4.2 The node

Part 01 § 7.6 gives the members. In behaviour:

- **The engine sends the node's text to the detector its `using` names,** maps the reply to the
  entry's format, and checks the mapped value against the node's `format`
  (`producers.md`, rounds 3 and 10).
- **`with` holds the node's arguments,** checked against what the detector's entry declares
  (`names.md`, G20).
- **The node's text is the one argument,** and it is named `text` on every detector. Each
  value in `with` is a reference string or the literal `null`, as on a `call`
  (`design-rulings.md`, R4 and R73).
- **Publish refuses an argument that can be `null`, unless the node's own `if` guards it,** as
  for a classifier's question (§ 7.6; `design-rulings.md`, R114 and R18). So a reference to
  an optional input needs a guard. Not said by the ruling: what the literal `null` is for
  once this holds.
- **The text is sent in the request's body,** as every argument of a `detect` or `retrieve`
  node is. Nothing from a job is written in an address (`design-rulings.md`, R104; § 5.3).
- **The detector's service must be known to keep the text no longer than it needs to answer.**
  The design states what it keeps, from the service's own documentation. One that keeps more
  comes back to the owner. (`design-rulings.md`, R105; § 3.3). **Read 2026-12-23,** in Microsoft's page, not measured:
  the health service keeps a polled job's result for 24 hours, and the Language service logs
  input text for 48 hours unless the request sets `loggingOptOut`. **Ruled:** that is
  acceptable, and the engine sets `loggingOptOut` on every detector request, written out
  (`design-rulings.md`, R160). Not checked: whether that is already the default for the health
  feature.
- **It has no body** (`design-rulings.md`, R4).
- **Its format is a catalogue format** (§ 3.1).
- **It carries `onEmpty` and `onFailure` and no `onInvalid`** (§ 10).
- **The author writes `expect.reproducible`** (§ 8.1). The findings format is an object, so the
  member names every leaf and is never a bare boolean; a list is one leaf
  (`design-rulings.md`, R2).
- **The row records** `producer: "detected"`, the detector and its version, and the model entry
  it names with that entry's version. A detector's entry holds no model version of its own, so
  the row has none to copy from it; round 3's "the detector and its model version" is replaced
  (`producers.md`, rounds 3 and 11; `design-rulings.md`, R73; § 3.5). The member names are
  part 08's.
- **A `detect` node is allowed inside a function.** Each argument in its `with` follows the
  function's sealed scope, as a `call`'s does. `using` names a catalogue entry, which needs no
  listing in `uses` (`design-rulings.md`, R70; `open-decisions-proposals.md`, E56). Not tried
  on any package: no fixture defines a function or has a `call`.
  **Moved out of Milestone 40 on 2026-12-25** (`design-rulings.md`, R256): publish refuses a
  `detect` node inside a function.

### 4.3 The findings

The findings format is a catalogue format, `health_findings` (`design-rulings.md`, R10). Part
02 § 1.2 names it and does not give its file, and no other part does: the file is not written
out yet. What a detector's value holds
(`producers.md`, round 3, "The findings format"; the decisions of 2026-12-06; round 6):

| In the value | What it is |
|---|---|
| `findings` | a list; each finding has the text found, its category, its assertions and its place in the input |
| a finding's `span` | a reference to the registry format `span`, `{ text, offset, length }`, counted in Unicode code points |
| `certainty`, `conditionality`, `association`, `temporality` | the four assertions, each an enum. The engine writes in the defaults the service leaves out, so every finding carries all four |
| a finding's `codes` | every code the service returns, as a list of `{ system, code }`, both plain strings |
| a finding's `sentence_number` | an integer counted from 1, added by the engine, by one fixed, versioned rule that treats a single line break as a space. **Ruled 2026-12-26 (`design-rulings.md`, R510, R516), rule version 1:** a sentence ends after `.`, `!` or `?` when white space or the end of the text follows, and a closing quote or bracket right after the mark belongs to it; a blank line ends a sentence; a finding belongs to the sentence holding its first character. Known limit: an abbreviation such as `Dr.` ends a sentence |
| `relations` | a list beside `findings`; relations tie, for example, a dosage to its medication |

- **The offsets sit in the value,** unlike a `quoted` node's: the detector reports them and no
  model writes them (`producers.md`, round 3).
- **The service's defaults,** confirmed in Microsoft's page: `certainty` `positive`,
  `conditionality` `none`, `association` `subject`, `temporality` `current`
  (`producers.md`, "Facts found on 2026-12-06").
- **`category` and the four assertions are enums, so a rule can compare them with `===`.** A
  finding's text is a text format, and a drug name is matched with `lower` and `in` against a
  written list (`producers.md`, round 6). The text is the span's `text`: a finding has no
  `text` member of its own (`producers.md`, round 3; the example below).
- **A `computed` node after the `detect` node keeps the code systems an author wants**
  (`producers.md`, round 3).
- **A finding's codes are `codes`, and its sentence number is `sentence_number`.** The name is
  not `sentence`, which means words told to a person or a model
  (`open-decisions-proposals.md`, E31; `names.md`, ruling 25).
- **The enum values are the service's values rewritten in snake_case by one fixed rule:**
  `medication_name`, `neutral_possible`, `positive`, `current`. The measurement shows the
  service's own `MedicationName` and `neutralPossible`
  (`open-decisions-proposals.md`, E31; `names.md`, ruling 24; `design-rulings.md`, R8).
- **Not checked:** the service's full list of categories and assertion values, so the
  rewriting rule was not run over them. Whether `system` values are rewritten too; round 6
  calls them plain strings, so they may stay as the service writes them, and the `rxnorm` of
  the example below is the proposal's own spelling. Whether relations carry the same members
  (`open-decisions-proposals.md`, E31).
  **Read 2026-12-25:** the service's lists were read from one fictional call and Microsoft's
  reference: 36 categories, 21 relation types, and 5, 3, 2 and 3 assertion values. (Read again 2027-01-02: the reference lists 37 relation kinds and the recordings hold 23, one of them not in it; R1027.) Relations
  do not carry the same members (`design-rulings.md`, the facts table before R234, F1; R234).
- **Not ruled:** the rest of the file. No note gives the members of a relation, which members
  may be `null`, which text format `span.text` names, or the `title` of the format and of each
  field, which P34 says is never `""` (part 02 § 1.2).
  **Ruled 2026-12-25:** a finding has `span`, `category`, the four assertions, `codes` and
  `sentence_number`, none `null` and `codes` possibly `[]`; `span.text` is `plaintext`. A
  relation has `kind` and `members`, each `{ finding, role }`, with `finding` the 1-based
  position in `findings`, and `role` the service's word in snake_case. The enums are the service's known values in snake_case (36 categories,
  and 5, 3, 2 and 3 values for the four assertions), fixed for the detector's
  pinned model version; a value outside them is an invalid reply. **Changed 2027-01-02
  (R1027):** a relation's `kind` and a member's `role` are open, the service's word in
  snake_case held to the id pattern only: Microsoft's reference lists 37 kinds and lacks one
  the recordings hold, and publishes no list of roles ("21 relation kinds" as first written;
  `detector-lists.md` holds the lists). A text of white space only is not sent to the
  detector and gives empty findings and relations (R1019). The service's `name` and
  `confidenceScore` are not carried; the titles
  are written with the file in slice 2 (`design-rulings.md`, R234).

One finding, as an example (`open-decisions-proposals.md`, E31; its span crosses a line ending, § 4.4):

```json
{ "span": { "text": "letrozole\r\n2.5 mg", "offset": 13, "length": 17 },
  "category": "medication_name", "certainty": "neutral_possible",
  "conditionality": "none", "association": "subject", "temporality": "current",
  "codes": [ { "system": "rxnorm", "code": "72965" } ], "sentence_number": 2 }
```

### 4.4 Line endings and offsets

Text is stored with `\r\n` and sent to a model with `\n` (`quick-rulings.md`, #1465).

- **A detector is sent `\n`, like a model.**
- **The engine converts each offset back to the stored `\r\n` form,** so every offset a rule or
  History reads counts in the stored text (`package-questions.md`, P20).

A worked example. The stored text of a fictional note is:

```text
Plan:\r\nStart letrozole.
```

The detector is sent `Plan:\nStart letrozole.` and reports "letrozole" at offset 12, length 9.
One line ending comes before it, and each line ending is one code point longer in the stored
text. The engine writes the span as `{ "text": "letrozole", "offset": 13, "length": 9 }`.

**A span's `length` counts code points of the stored text.** So a span that crosses a line
ending is one longer, for each line ending in it, than the service reported, and `text` is
exactly those stored characters. In the example of § 4.3 the service reported a length of 16
for "letrozole", one line ending and "2.5 mg"; the stored span is 17 long
(`open-decisions-proposals.md`, E31; `package-questions.md`, P20).

### 4.5 Failures

31 keeps two things apart on a node's row: `failure`, for a call that gave no usable reply, and
`invalid`, for a reply that arrived whole and did not pass validation (31 part 08 § 4). 32 keeps
that for the new kinds (`producers.md`, round 4, "Failures of a `detect` and a `retrieve`
node").

- **Eight of 31's ten failure kinds are reused, with their retry rules:** `capacity`,
  `server_error`, `timeout`, `connection`, `access`, `not_found`, `too_long` and `rejected`.
  `filtered` and `cut_off` do not apply. § 11.1 has the table.
- **`too_long` is a text over the detector's size limit.** The engine finds it before it sends
  (`reconciliation.md`, point 14).
- **A polled job that fails is `server_error`, and one that does not finish in time is
  `timeout`.** The health service is called as a job. The time allowed is in the detector's
  entry, in `timeoutSeconds`; it is `null` for a detector that is not called as a job
  (`design-rulings.md`, R73; `open-decisions-proposals.md`, E29).
- **A reply the engine cannot read as the service's reply is `server_error`,** and is retried
  like any other.
- **A well-formed reply whose mapped value fails the node's format is recorded in `invalid`,**
  with the action `fail` and one attempt. It always fails the node: the same request gives the
  same reply. This is why the kind has no `onInvalid` (§ 10.2).
- **The `reason` names the member that failed and the rule, never its text,** for example
  `findings[3].certainty: not one of the format's values`. The value could hold patient text.
- **The clinician's sentences name the detector** in place of "the model service": one new set
  of sentences for the kind, with the name shown taken from the catalogue entry.

### 4.6 An example

The node is `nodes/note_findings.md`, a name made up for this example. Its header is the
`detect` header of part 01 § 7.6, which names no file. With the fictional note of
§ 4.4, the node's value holds one finding whose span is `{ "text": "letrozole", "offset": 13,
"length": 9 }` and whose four assertions are the defaults. A `computed` node after it answers
the author's question:

```json
{ "some": [ { "var": "node.note_findings.value.findings" },
            { "in": [ { "lower": [ { "var": "item.value.span.text" } ] },
                      [ "letrozole", "femara" ] ] } ] }
```

The list operations and `item.value` are part 03's (`producers.md`, round 6). The path
`span.text` follows the `span` format above.

## 5. The `retrieve` node

### 5.1 The node

Part 01 § 7.7 gives the members. In behaviour:

- **Retrieval is a node the engine runs.** The engine can record exactly what came back only
  when it makes the call itself (`producers.md`, round 4).
- **The node passes its arguments in `with`,** typed against the entry's `inputs`, which is
  keyed by argument (`producers.md`, round 4; `design-rulings.md`, R74). Each value is a
  reference string or the literal `null`, as on a `call` (`design-rulings.md`, R4).
- **Publish refuses an argument that can be `null`, unless the node's own `if` guards it,** as
  on a `detect` node (§ 4.2) and for a classifier's question
  (`design-rulings.md`, R114 and R18).
- **Every argument goes in the request's body** (`design-rulings.md`, R104; § 5.3).
- **It has no body** (`design-rulings.md`, R4).
- **Its value is exactly what the service returned,** mapped to the one format the entry names.
  The result is an ordinary value that later nodes read (`producers.md`, round 4).
- **Its format is a catalogue format** (§ 3.1).
- **It carries `onEmpty` and `onFailure` and no `onInvalid`** (§ 10).
- **`expect.reproducible` is `true` by rule** (§ 8.1).
- **A `retrieve` node is allowed inside a function,** as a `detect` node is (§ 4.2): its `with`
  follows the sealed scope, and `using` needs no listing in `uses`
  (`design-rulings.md`, R70; `open-decisions-proposals.md`, E56). Not tried on any package.
  **Moved out of Milestone 40 on 2026-12-25** (`design-rulings.md`, R256): publish refuses a
  `retrieve` node inside a function.

### 5.2 How a service is called

(`producers.md`, "Decided (2026-12-06): how a service is called", and round 3, "The API node".)

- **By a plain HTTP request.** The entry holds the path, the method and the reply's expected
  content type. There is no tool-call style. Milestone 40 builds plain HTTP only.
- **An entry states its requests in `requests`, a list in order,** each
  `{ method, path, contentType, body }`. `contentType` is the reply's expected type, `path` may
  hold `{edition}`, and `body` holds the request's fixed members (`design-rulings.md`, R223). A search by term on the SNOMED service is two requests
  (`design-rulings.md`, R39, R74 and R104; `open-decisions-proposals.md`, E29; § 5.3).
- **Every route in `requests` takes the node's arguments, and anything made from them, in the
  request's body.** A service that can only be asked through its address cannot be used
  (`design-rulings.md`, R104; § 5.3).
- **How one reply feeds the next request is engine code for each entry.** The list only states
  the routes; no declarative form is given (`design-rulings.md`, R74).
- **Only to an allowed host.** A package can call services hosted under `.consultologist.ai`.
  The engine allows only `https` hosts on its configured list.
- **The engine follows no redirect off the list.** Such an answer is the failure kind
  `redirected` (§ 5.4).
- **The engine checks the reply's content type.** One of the hosts answers an unknown path with
  status 200 and an HTML page, so a status alone proves nothing. A reply of the wrong type is
  "a reply the engine cannot read", `server_error`.
- **The first entry is the SNOMED service,** reading the terminology server directly.

A made-up `services.json` with that entry (`open-decisions-proposals.md`, E29). The two paths
and the edition are not checked values:

```json
{
  "version": "v2027.01.1",
  "current": { "snomed_search": 1 },
  "services": {
    "snomed_search": {
      "1": {
        "title": "SNOMED CT search",
        "description": null,
        "requests": [
          { "method": "POST", "path": "/MAIN/{edition}/concepts/search",
            "contentType": "application/json",
            "body": { "activeFilter": true, "limit": 5, "language": ["en"] } },
          { "method": "POST", "path": "/browser/MAIN/{edition}/concepts/bulk-load",
            "contentType": "application/json", "body": {} }
        ],
        "inputs": {
          "term": { "title": "Term", "description": null, "format": "string" }
        },
        "format": "concept_candidates",
        "edition": "2025-11-30",
        "logsQueries": false,
        "retry": { "error": { "attempts": null }, "capacity": { "waitMinutes": null } },
        "keyHeader": "X-Snowstorm-Key"
      }
    }
  }
}
```

### 5.3 Nothing from a job goes in an address

- **Every argument of a `detect` or `retrieve` node goes in the request's body.** Nothing from
  a job is written in an address, since addresses end up in server and proxy logs. This holds
  for a term, an id, a number and a date alike. It replaces the decision of 2026-12-06, which
  kept only patient text out of the address and let a concept id sit there
  (`design-rulings.md`, R104; `producers.md`, the decision of 2026-12-06).
- **What one request's reply gives the next request goes in the body too.** The concept ids
  found for a term are made from a job's text.
- **The edition is not the node's to write.** The entry holds it, and the request pins it
  (`package-questions.md`, P24; `producers.md`, round 4).
- **A service entry may only use routes that take its arguments in the body.** A service that
  can only be asked through its address cannot be used (`design-rulings.md`, R104 and R21).
- **An argument in the entry's `inputs` has no `sentIn` member.** R74 gave it one, with a
  check in the catalogue that refused `address` for a text argument. Both are gone: there is
  one place an argument is sent (`design-rulings.md`, R104).
- **A search by term on the SNOMED service is two requests** (`design-rulings.md`, R39 and
  R104). The first is `POST /{branch}/concepts/search`, with the term in the JSON body as
  `termFilter`; it answers with the concepts found. The second is
  `POST /browser/{branch}/concepts/bulk-load`, with the ids in the body, which gives every
  description of those concepts. It replaces R39's `GET /browser/{branch}/concepts` with
  `conceptIds` in the address. The one-request route of round 9
  (`GET /browser/{branch}/descriptions`) takes the term only in the address and is not used.
  **Confirmed 2026-12-28 by the other agent, member names and types only**
  (`../lookup-replies/reply-members.md`; `design-rulings.md`, R504): the first reply holds
  the ids at `items[].conceptId`; the second request's body is `{ "conceptIds": [ … ] }`;
  the second reply is a list of concepts, each with `conceptId`, `pt.term`, `fsn.term`,
  `active` and `descriptions[]`; **it does not keep the order asked for,** and it leaves
  out an id the server does not hold. The words a description's `type` takes are still
  asked (R980). **Ruled 2026-12-28 (R976):** a lookup by ids sends at most 25 ids in one
  request, since fifty gave a reply of 1,140,058 bytes, over the 1 MiB cap on a reply;
  more ids are sent as several requests (`../plan-19-concept-nodes-replaced.md`).
  **Ruled 2026-12-24:** the first request sends `activeFilter: true`, written in the `body` of
  that request in the service's catalogue entry (R223). Measured twice on 2026-12-24: without it, 5 to 8 of the top 10 results of a
  search by term are retired concepts, and with it none (`design-rulings.md`, R221).
- **Checked on 2026-12-21** on Snowstorm 10.9.1: the first request, once, with a fictional
  term. The second request's route was called once on 2026-12-23, on branch `MAIN`, and answered
  200 (`design-rulings.md`, the note on R124 to R126).
  **Not tried:** the second request with five ids, the language filter on the body route, and
  the time two requests take (§ 13.3).
  **Measured 2026-12-24 by the other agent, on the server with the key:** the second request
  with five ids answered 200 and returned all five with their synonyms and `active` state; a
  `language` list in the search's body filters by language; the pair of requests took 2.1 to 6.6
  s on a first pass and a median of 0.51 s warm, not counting the hop over the internet; and
  both routes answer the same on the dated path `MAIN/2025-11-30` (`design-rulings.md`, "The 32
  lookup measured on the server").
- **The SNOMED server goes behind a rule that passes every `GET` and the two `POST` routes
  above, and refuses everything else** (`design-rulings.md`, R124, narrowing R83). Snowstorm's
  read-only mode is not used: read in its source at 10.9.1, that mode refuses
  `POST /{branch}/concepts/search`. **The rule is in place since 2026-12-23,** in the server's
  nginx, apart from Milestone 40: measured that day, both `POST` routes answer 200 through it
  and four requests off the list answer 403. It also passes five FHIR read operations by `POST` (`$lookup`, `$expand`, `$validate-code`,
  `$subsumes`, `$translate`) and refuses FHIR writes; the design uses none of them.
  The slice that builds `retrieve` still starts with a gate that both `POST` routes answer
  through it (R125, R126). **Ruled 2026-12-23:** reading the server needs a key (#1617,
  moved up from Milestone 43). The rule in front of the server refuses a request without it,
  the MCP app sends it, and at 32 the engine sends it from a secret setting; the service's
  catalogue entry says a key is needed, never the key. The work on the server and the app
  is apart from Milestone 40 and was not done when this was written (R154, which changes
  R127 in this). The agent sends that host only read requests.
  **Ruled 2026-12-24:** with the key check the public browser page on the same host is removed,
  and every path passed to Snowstorm needs the key, Swagger and the API documentation included
  (`design-rulings.md`, R218 and R219). **Done 2026-12-24:** the key check is on, and ten
  requests without the key, over IPv4 and IPv6, each answered 401. The page has a switch, off
  by default, that puts it back behind a sign-in (`design-rulings.md`, R222).

### 5.4 The record and failures

- **A query is recorded as the node's reads, under the existing rules:** hashes kept
  permanently, text for seven days, nothing in telemetry (`producers.md`, round 4).
- **A service's entry has a required member saying that it does not log queries:**
  `logsQueries`, which may only be `false`. The catalogue's own check refuses any other value
  (`producers.md`, round 4; `design-rulings.md`, R74).
- **The wider rule covers a service too:** every outside service that is sent patient text
  must be known to keep it no longer than it needs to answer. The design states what each one
  keeps, from the service's own documentation; one that keeps more comes back to the owner.
  The facts were read on 2026-12-23 and ruled acceptable on three conditions
  (`design-rulings.md`, R105 and R160; §§ 3.3 and 4.2; part 08 § 8).
  **Ruled 2026-12-24:** R160 has a fourth condition: the engine writes
  `processingLocation=geography` on every converter request, and a request is never sent without
  it. The service's default is `global`, which lets data be processed in any Azure data centre.
  Measured: `geography` is accepted on the Canada Central resource and `dataZone` is refused
  there (`design-rulings.md`, R204).
- **No query reaches an address,** so none reaches a log of addresses or the engine's record
  of outgoing requests (`design-rulings.md`, R104; § 5.3).
- **The source's edition is on the record,** beside the reply's hash (`producers.md`, round 4).
- **The failure rules are those of a `detect` node** (§ 4.5), with one new kind.
- **`redirected` is a redirect off the allowed hosts.** The engine never follows it and never
  retries it. The record keeps the status but not the address it pointed to
  (`producers.md`, round 4).
- **The clinician's sentences name the service** (`producers.md`, round 4).
- **Ruled:** the row member is `arguments: [{ param, hash }]`, the shape a call row has, on
  `detect` and `retrieve` rows (`design-rulings.md`, R178; part 08 § 5.2). A node row has no
  `reads` member at 31 (`reconciliation.md`, point 16).

### 5.5 An example

A made-up service entry, `drug_lookup`, says: one request in `requests`, with method `POST`, a
path and content type `application/json`; one argument in `inputs`, `concept_id`, whose format
is `string`; the edition `2026-10-31`; and `"logsQueries": false`. The argument has no
`sentIn` member (§ 5.3). A node writes `"using": "drug_lookup"` and
`"with": { "concept_id": "item.value" }`. Publish checks that `item.value` cannot be `null`
there, or that the node's `if` guards it (§ 5.1).

1. At publish `lock.json` pins the entry's version, and with it the edition.
2. At the run the engine builds the address from its configured host, the entry's path and the
   pinned edition. None of these comes from the job. The id goes in the request's body
   (`design-rulings.md`, R104).
3. The reply is JSON with status 200. The engine maps it to the entry's format and checks it
   against the node's `format`.
4. The row keeps the query's hash, the edition and the reply's hash.

If the host answered 200 with an HTML page, the attempt would be `server_error` and would be
tried again under `onFailure` (§ 11). If it answered with a redirect to another host, the node
would fail at once as `redirected`.

## 6. Tools a model calls are removed

At 31 two of the five attested agents carry the SNOMED tool server, and the engine sees no tool
call (`producers.md`, round 9, "Facts found first").

- **Tools the model calls are removed in favour of `retrieve` nodes.** Retrieval for a model is
  a `retrieve` node feeding an agent node, with no exception for a retrieval tool on an agent
  (`producers.md`, round 9).
- **No record of tool calls is built in the meantime** (`producers.md`, round 9).
- **`test_json` (31's `test-json`) loses its tool at 32,** as a new agent version
  (`producers.md`, round 9; `design-rulings.md`, R56). The renames plan renames it
  `text_writer`; R82's check is made and answered (`design-rulings.md`, R82 and R134; § 3.3).
- **A node whose agent has a tool is refused `expect.reproducible: true` on any leaf,** until
  the catalogue refuses such agents altogether (`producers.md`, round 9;
  `package-questions.md`, P28). That is only while slice 2 is being built
  (`design-rulings.md`, R249).
- **Once the four nodes below are replaced, the agents catalogue refuses any agent definition
  with tools** (`producers.md`, round 9). Triage first placed that refusal in slice 6 and the
  replacement in slice 2. **Ruled 2026-12-25:** the refusal is built in slice 2, as the last
  step of the plan that replaces the four nodes: `text_writer`'s version without the tool, the
  four nodes rewritten, `concept_extraction` dropped, then the refusal. It is checked by the
  agents repository's own check for the 32 folder and by the engine when it reads the 32
  catalogue at startup. An entry gets no member that says it has tools (`design-rulings.md`,
  R249). 31's own two agents with the tool are deleted, and the MCP app stopped, in slice 6's
  last step (**read 2026-12-28:** thirteen agents' latest versions carry the tool, and the
  engine uses two of them; the last step deletes only those two, and the owner decides the
  other eleven before the app is stopped, `design-rulings.md`, R978), so that by the end of Milestone 40 no agent has a tool (`design-rulings.md`,
  R250; part 09 § 12).

**The four `concept_list` nodes** are the same four in `general`, `test/general`,
`example-two-documents` and `example-v12-constructs` (`producers.md`, round 9):

| Node | Replacement |
|---|---|
| `extract_patient_concepts` | a `detect` node, a `retrieve` for each code to confirm it on the server (the code goes in the request's body, § 5.3), a `computed` assembly |
| `identify_problem` | the agent chooses among concepts already in its inputs; a `computed` step rejects a choice not in the list and copies the concept's facts |
| `create_typical_trajectory` | propose, look up, exact match, assemble (below) |
| `create_patient_trajectory` | as `identify_problem` |

```text
propose     agent       a list of short single-concept terms
for each term
   lookup   retrieve    the top five candidates from the SNOMED service, with their synonyms
   match    computed    the candidate with a term equal to the proposed term, or none
assemble    computed    the concept list
```

- **The match is exact:** lower-cased, trimmed text against preferred names, fully specified
  names and synonyms. Several equal candidates: the first in the server's order.
  **Ruled 2026-12-25:** the lookup returns the catalogue format `concept_candidates`, a list
  `candidates`, each `{ id, term, full_name, type, synonyms, is_active }`. `concept_list` keeps
  31's seven members with the two renames, and at 32 a package's own rule writes every one of
  them, `source` and `support` included (`design-rulings.md`, R235).
- **No fuzzy matching and no agent in the choosing step.**
- **A concept's id, type and active state are copied from the lookup's reply,** never written
  by a model. A model can cause a missing code, not a wrong one.
- **An unmatched term, and a code the server does not hold or marks inactive, is kept and
  marked,** never dropped. There is no second attempt in the first version.
  **Ruled 2026-12-24:** the search no longer returns retired concepts (R221), so the mark for an
  inactive code now serves the second request, which can still return a concept retired between
  the two (`design-rulings.md`, R221).

(`producers.md`, round 9.)

- **An agent rewrites the four nodes by hand, as content work in slice 2,** reviewed by reading
  one run on dev, with no match rate set (`migration-round.md`, A14).
- **`extract_patient_concepts`' replacement depends on the closed-weight detector**
  (`producers.md`, round 10).

**What was measured, on the stand-in and fictional text:** with a tight prompt 49 of 90 proposed
terms matched exactly, and every match was correct; the server's search requires every word to
match, so the prompt's wording decides the rate; fuzzy matching at 0.85 passed wrong terms
(`producers.md`, round 9, "Measured on 2026-12-13"). **Not measured:** the match rate on the
model clients will use, and whether matching on the two-request route's hits (§ 5.3) gives the same matches as the
measured run (`producers.md`, rounds 9 and 10; `design-rulings.md`, R39). Also not measured:
how many calls the four nodes make once rewritten, with two requests for each term. They count
against the job's limit of 500 calls (§ 11.4; `design-rulings.md`, R52).

**The `concept_extraction` agent is dropped in the slice that replaces the four nodes**
(`design-rulings.md`, R56). It is 31's `concept-extraction`, which serves `concept_list` with
the tool. Until that slice it is in the 32 catalogue (§ 3.3).

## 7. Classifiers

### 7.1 What a classifier is

- **A classifier is an `agent` node whose format has at least one closed leaf** (a boolean, an
  enum or a constant), **any other leaf being text, and at most the one `evidence` member.** It
  may be `generated` or `quoted` (`producers.md`, round 8; `package-questions.md`, P1).
- **A `quoted` judgement is a classifier too.** The owner prefers it, since it can be reviewed
  later (`package-questions.md`, P1).
- **Examples:** `judgement`, a package's `{ value: enum }`, and "an enum with a reason". A
  drafting node is not one, and nor is a hand-written combined node, whose members are objects
  (`producers.md`, round 8).
- **A hand-written combined node stays allowed** and needs nothing new: a `generated` node on a
  package format whose members are each a `judgement` (`producers.md`, round 8).
- **A classifier's format is still flat:** its members are leaves only, none an object or a
  list, plus the one `evidence` member (`design-rulings.md`, R12; `producers.md`, round 8).

### 7.2 The `judgement` format

- **At 32 `judgement` is `{ answer, reason, evidence }`.** Each use narrows it with
  `"x-evidence": "none"` (the node is `generated` and writes `"evidence": null`) or
  `"quoted"` (the node is `quoted` and writes a list). A bare `judgement` is refused
  (`producers.md`, round 2; `package-questions.md`, round B, "Read first").
- **`answer` is `boolean | null`.** `null` means the text does not settle the question, and the
  format's description says so. At 31 the `judgement` agent was told to answer `false` then, so
  "no" and "could not tell" differed only in the `reason`, which is open text and is dropped
  after seven days (`producers.md`, round 8).
- **A source that contradicts itself has no rule of the engine's** (`design-rulings.md`, R276).
  Measured on the stand-in on 2026-12-25: where a note said one thing and later the
  opposite, the classifier answered from the later, more specific statement and named the
  contradiction in its `reason`, 8 times of 8 (`../model-trials.md`). An author who wants
  `null` for a contradiction says so in the question. Not checked on any other model.
- **On a judgement's `answer` a rule may write four forms only:** `=== true`, `=== false`,
  `=== null` and `!== null` (`design-rulings.md`, R65).
- **Publish refuses every other read of the answer in a rule:** `!== false` and a bare `!`
  (`producers.md`, round 8), and also `!== true` and a bare read, alone as a condition or as an
  operand of `and`, `or` or `!`, inside a list operation too. It points to `=== true` or
  `=== false`. With `!== false` or a bare `!` a "could not tell" would count as a yes; with
  `!== true` it would count as a no (`design-rulings.md`, R65;
  `open-decisions-proposals.md`, E1). That the four forms hold inside a list operation is
  ruled (`design-rulings.md`, R78).
- **The refusal covers the `judgement` format's `answer` only.** A nullable boolean of any
  other format keeps the plain `null` rules (`open-decisions-proposals.md`, E1;
  `quick-rulings.md`, #1453).
- **A macro choice's `if` is a bare read, and that is allowed.** It reads a required boolean
  input that is never `null`. The two cases differ on purpose (`design-rulings.md`, R65).
- **The migration rewrites each refused form:** `!== false` to `=== true`
  (`migration-round.md`, A12); a bare `!` and `!== true` to `=== false`; a bare read to
  `=== true`. Each is exact at 31, where the answer is never `null`
  (`design-rulings.md`, R65). Part 09 has the steps.
- **Not counted:** how many fixture rules use `!== true`, a bare `!` or a bare read of an
  answer (`open-decisions-proposals.md`, E1).

  The accepted form of a "yes":

  ```json
  { "===": [ { "var": "node.mentions_review.value.answer" }, true ] }
  ```
- **A judgement with an answer is never empty** for `onEmpty` (§ 10.3)
  (`package-questions.md`, P32). A value that is `null` as a whole is empty
  (`design-rulings.md`, R67).
- **`answer` is a kept leaf:** the row keeps its value for the life of the record, and `reason`
  goes after seven days (`producers.md`, round 7).

### 7.3 The `question` member

Part 01 § 7.2 gives the member's shape and what it may place. In behaviour:

- **It is required on a classifier and refused on any other node.** A question that is empty or
  only white space is refused. 31's check that a `judgement` node's prompt asks a question
  (A11-013) becomes "the question is not blank" (`producers.md`, round 8).
- **It may place package text and any kept leaf:** a snippet, the `item` of a loop over a
  snippet folder, a closed input, a closed node output, and a number or date leaf marked
  `"x-patientData": false` (`producers.md`, round 8; `package-questions.md`, P9).
- **Simple placements only:** no `if`, no loop and no renderer pipe. A free-text input and an
  open node output are refused (`producers.md`, round 8).
- **A snippet is placed as everywhere:** `{{ snippet.<id>.content }}`, and
  `{{ snippet.<folder>.<id>.content }}` for a folder item. The bare form is refused. A snippet
  placed in a question must have `"if": null`, and may itself place only what a question may
  place. Publish refuses the question otherwise
  (`open-decisions-proposals.md`, E44; `macros-round.md`, M2, M9 and M20). For example:

  ```json
  { "question": ["Does the note cover {{ snippet.review_topic.content }}?"] }
  ```

  Not checked: whether the block form `{{~ … }}` is allowed in a question line; whether M20's
  other two conditions (no `{{ … }}` in the snippet's body, format `plaintext`) should apply
  to a question as well. **Ruled 2026-12-26** (`design-rulings.md`, R614): `{{~ … }}` is
  refused in a question, and a snippet placed in one needs only `"if": null`.
- **`{{ item.title }}` may be placed wherever a question may place `item`:** inside a loop over
  a snippet folder. There it is the file's own `title`, or the loop's `title` and the
  position: package text, never patient data, and kept for life with the rendered question.
  M15's refusal covers it as any `item` read: a macro whose question places `item.title` may
  be placed only inside a loop over a snippet folder
  (`open-decisions-proposals.md`, E42; `producers.md`, round 8; `names.md`, H30; `macros-round.md`, M15). Not
  checked: the wider reading, by which `item.title` in a loop over data is package text too;
  round 8 and M15 name only the folder loop, and this keeps to them.
- **`profile.*` is refused in the `question` of a classifier node written by hand,** as in a
  macro's `question` (`design-rulings.md`, R64 and R49).
- **A value that can be `null` needs a guard in the node's own `if`.** Publish refuses the
  question otherwise, with a sentence that names the two fixes: make the input required, or add
  a test against `null` to the node's `if`. The engine adds no guard of its own
  (`producers.md`, round 8).
- **A question that reads a node's closed output** is the same across reruns only as far as
  that node is (`producers.md`, round 8).
- **A labelled choice's title is placed as `{{ input.<id>.value.title }}`**
  (`names.md`, H32, which amends round 8's example).

### 7.4 Where the question goes

- **The engine places the question after the body,** with no toggle (`producers.md`, round 8).
- **`resolve.json` holds the question's template and its reads; the record holds it as
  rendered.** A question that places only snippet values is rendered in full at publish
  (`producers.md`, round 8).
- **The rendered question is kept for life** (`design-rulings.md`, R33). Part 08 has what is
  kept.
- **The question and the marker sentence never meet.** The sentence is left out of a prompt in
  a run where no marker is offered (`macros-round.md`, M13). A classifier's format is an object
  (`producers.md`, round 8), and a macro is placed only by a node with a text format
  (31 part 05 § 8.3), so a classifier's prompt never offers a marker (part 06 § 11.2).
- **The engine sends the body, then one blank line, then the question's lines,** joined as a
  part's lines are. This is the text the three edited 31 classifiers send today, so splitting
  the question out of the body changes no prompt, **as long as the last value the body
  places does not end in a line ending and is not empty** (an empty last value, of a loop
  with no items or a placed `null`, also changes the bytes: four line endings stood before
  the question at 31 and two stand at 32; `../plan-23-classifiers-and-null.md`,
  2026-12-27) (R610: the body's trailing line endings are dropped
  before the blank line; where a placed value ends in one, two line endings stand before the
  question and not three; computed on the three bodies, 2026-12-26)
  (`open-decisions-proposals.md`, E41; `producers.md`, round 8; `migration-round.md`, A2):

  ```text
  {{ input.consult_draft.content }}

  Does the draft book a follow-up visit?
  ```

  This is text a model sees. The join and the place after the body have not been tried on a
  model. Decided 2026-12-26 (`design-rulings.md`, R610): the body's trailing line endings are dropped, then one blank line, the question, one line ending. The result equals 31's bytes only when the last placed value has no trailing line ending.
- **Not measured:** the question before the body against after it. It is to be added to #1598
  as a measurement, in a later milestone (`producers.md`, round 8).

### 7.5 A classifier's reply

- **An invalid reply fails or retries the whole call** under `onInvalid`
  (`producers.md`, round 8).
- **A `quoted` classifier's quotes are checked against what it read,** a quote not found goes
  to `onInvalid`, and a "no" answer may have no quotes (`package-questions.md`, P8).
- **An answer of `null` leaves the macro unoffered,** for a classifier a macro generates
  (`package-questions.md`, "Following from these"). For a hand-written classifier the same
  follows from the test the author must write: `=== true` is false on `null`
  (`producers.md`, round 8).

### 7.6 A classifier a macro generates

A macro with a question holds its classifier's settings in its `classifier` struct, and publish
generates one `judgement` node for it in each node that places the macro (part 01 § 12.1;
`package-questions.md`, P2, P7 and P8; `gates.md`, ruling 15). A generated classifier fails,
retries and is recorded as any agent node is (`package-questions.md`, "Following from these").
**The struct has what a hand-written classifier node has:** the eight members of P2
(`producer`, `format`, `using`, `body`, `question`, `onInvalid`, `onFailure`, `expect`), and
`onEmpty` and the whole `prompt` (`format`, `parts`, `markers`). Each is written by the author
(`design-rulings.md`, R68). **The struct may have `prompt.parts`, as any agent node**
(`design-rulings.md`, R103). The settings are in the list below.
The guard for a value that can be `null` in a macro's question sits in the macro's own `if`,
which gates its classifier; publish refuses the question otherwise (`design-rulings.md`, R18).
**`profile.*` is refused in a classifier's `body`, a macro's `question` and a marker
`sentence`.** All three are sent to a model, and 31's rule that the clinician's details are
never sent to a model holds for them (`design-rulings.md`, R49). **It is refused too in the
`question` of a classifier node written by hand,** as in a macro's `question`
(`design-rulings.md`, R64; § 7.3).
Its gate is part 05's and the macro file is part 06's.

- **`onEmpty` acts as on an agent node** (§ 10.3): `accept`, `retry` or `fail`
  (`design-rulings.md`, R68). Under P32 a judgement is empty only when `answer` is `null` and
  `reason` is blank, or when the value is `null` as a whole (`design-rulings.md`, R67). Not
  tried: that case (`open-decisions-proposals.md`, E40).
- **`prompt` holds `format`, `parts` and `markers`, as on an agent node.** `markers` never acts
  on a classifier, as on a hand-written one (§ 7.4): the author writes a member with no effect
  (`design-rulings.md`, R68; `open-decisions-proposals.md`, E40).
- **A macro's `classifier` may have `prompt.parts` and place them in its body,** as any agent
  node and as a classifier node written by hand. A part is a member of the node's header, not
  a file, so the struct holds it as a node does. R77, which required `null` there, is
  withdrawn: its reason was false. The part of the accepted E43 that refused a part in the
  body is withdrawn too (`design-rulings.md`, R103; `package-questions.md`, P7;
  `design-rulings.md`, R68).
- **The migration writes the values that keep 31** in a `classifier` it makes
  (`design-rulings.md`, R68 and R103). By E40 these are `onEmpty` from the node's `failIfEmpty`, with
  `null` becoming `accept`; `"reads": {}` in `expect`; `prompt.format: "plaintext"`;
  the node's own `parts` in `prompt.parts`, carried over; and the node's `ordered` in
  `prompt.markers`
  (`open-decisions-proposals.md`, E40). Part 09 has the step.
- **Not tried on a model:** the generated classifier, with these settings
  (`open-decisions-proposals.md`, E40; § 7.9).

  The struct, as a fragment of a macro's header (`open-decisions-proposals.md`, E40;
  `judgement_strict` is made up, § 3.3):

  ```json
  { "classifier": {
      "producer": "generated",
      "format": { "$ref": "judgement", "x-evidence": "none" },
      "using": "judgement_strict",
      "prompt": { "format": "plaintext", "parts": null,
                  "markers": { "ordered": false, "sentence": true } },
      "body": ["{{ input.consult_draft.content }}"],
      "question": ["Does the plan ask the patient to come back for a review?"],
      "onInvalid": { "action": "retry", "sentence": true },
      "onEmpty": { "action": "accept", "sentence": false },
      "onFailure": { "action": "retry", "sentence": true },
      "expect": { "reproducible": { "answer": false, "reason": false, "evidence": false },
                  "reads": {} } } }
  ```

- **Inside a function, a generated classifier's body may read what a prompt inside that
  function may read:** `param.<id>`, the function's own nodes, `item` and `pass` of loops
  inside it, and snippets the function owns or lists in `uses`. A read of `input.*`, of a node
  outside, or of `run.*` is refused at that placement, with a sentence that names the macro
  and the place. The macro's `if` still may not name a `param`
  (`design-rulings.md`, R70; `open-decisions-proposals.md`, E54). **Moved out of Milestone 40 on 2026-12-25** (`design-rulings.md`, R256): publish refuses the placement of a macro that has a
  `classifier` inside a function, so these rules are not in force. So a macro whose body reads
  `input.consult_draft` cannot be placed both at the top level and inside a function; the
  author writes two macros over one shared snippet. Not tried on any package: no fixture
  defines a function or has a `call`.
- **The `body` is an agent node's body, so it may place a snippet, with or without an `if`.**
  The snippet's `if` is decided at that placement, as everywhere. A macro placement is
  refused, because the classifier's format is `judgement`, an object. It uses the sentence a
  hand-written classifier node would get (`open-decisions-proposals.md`, E43;
  `package-questions.md`, P7; 31 part 05 §§ 6.3 and 8.3). A part of the struct's own
  `prompt.parts` may be placed, as in any agent node's body; E43's refusal of a part is
  withdrawn (`design-rulings.md`, R103). Not checked: 31's sentence for a macro placed by a node with an object
  format was not looked up by its id.
- **A macro placed twice in one node has one classifier, and it is called once.** It is asked
  when the macro's own `if` holds, the placing node runs, and every `if` above at least one of
  the placements holds. It is not called when no placement can be offered. Its answer serves
  each placement that is offered (`open-decisions-proposals.md`, E45; `gates.md`, rulings 6 and 15;
  `design-rulings.md`, R17). Not checked: how the generated classifier's gate is written in
  `resolve.json`; nothing was tried on a package.

### 7.7 An example

`nodes/asks_for_review.md`, a `quoted` judgement. Its header:

```json
{
  "kind": "agent",
  "producer": "quoted",
  "using": "judgement_strict",
  "title": "Checking for a review visit",
  "description": null,
  "format": { "$ref": "judgement", "x-evidence": "quoted" },
  "if": null,
  "alwaysRun": null,
  "expect": { "reproducible": { "answer": false, "reason": false, "evidence": false },
              "reads": {} },
  "dependsOn": { "model": true, "run": false, "profile": false },
  "prompt": { "format": "plaintext", "parts": null,
              "markers": { "ordered": false, "sentence": true } },
  "question": ["Does the plan ask the patient to come back for a",
               "{{ input.visit_kind.value.title }} visit?"],
  "onInvalid": { "action": "retry", "sentence": true },
  "onEmpty": { "action": "accept", "sentence": false },
  "onFailure": { "action": "retry", "sentence": true }
}
```

Its body is `{{ input.consult_draft.content }}`. `visit_kind` is a required input with a
labelled enum, so the question needs no guard. `judgement_strict` is a made-up entry: the
catalogue starts with `judgement`, and which producers it declares is not ruled
(§ 3.3). `expect.reproducible` names every leaf of
`judgement`, as on any object format (`design-rulings.md`, R2).
**Ruled 2026-12-25:** `judgement` declares `generated` and `quoted` (`design-rulings.md`, R236).

The engine sends the body, then one blank line, then the question (§ 7.4). Three replies and what follows:

| Reply | What the engine does |
|---|---|
| `answer: true`, one quote that is in the draft | the node completes; a macro whose `if` reads `=== true` on the answer is offered |
| `answer: false`, `evidence: []` | the node completes; an absence cannot be quoted |
| `answer: null`, `evidence: []` | the node completes; the text did not settle the question, and `=== true` and `=== false` are both false |

### 7.8 The switch that combines classifiers: designed, not built

Round 8 designed a switch by which publish combines classifiers into one call. **It is not
built in Milestone 40,** and the manifest has no member for it (`triage.md`;
`package-questions.md`, P3). Each classifier, and each macro question, makes its own call.

The design that is kept, for a later milestone (`producers.md`, round 8):

- **One boolean in the manifest, off by default.** Publish combines classifiers that sit in the
  same scope, have equal `if`s and settings and identical body text, and do not read one
  another. It also combines one classifier across a loop over a snippet folder when its body
  and its `if` read only values from outside the loop.
- **The combined call exists only in `resolve.json`.** Each answer sits under its own node id,
  so every `if` keeps reading the same path.
- **It uses `custom_json`.** An invalid reply fails or retries the whole call.

The measurements that decide whether it is built are #1598 to #1600, in a later milestone
(`package-questions.md`, P3). A hand-written combined node already works for measuring
(`triage.md`).

### 7.9 What rests on nothing measured

Nothing in the classifier rulings of 2026-12-21 (P1 to P9) was tried on a model
(`package-questions.md`, round B). `answer: null` in place of "answer false" was not measured
either; the notes give no trial of it.

## 8. `expect`

### 8.1 `expect.reproducible`

**What it means.** A rerun with the same reads and the same versions is expected to give the
same value, and a difference is a fault. `false` means a difference is expected and proves
nothing. It is a check for later runs, not a promise that every run is the same
(`producers.md`, "`reproducible` (#1466)").

- **It is an expectation, not a claim.** The author expects the same output on a rerun, and the
  comparison is the evidence. Publish requires nothing for it (`producers.md`, round 11).
- **The name stays** (`package-questions.md`, P30).
- **The goal it serves:** two runs with the same input, years apart, give the same results for
  the nodes marked `reproducible`, showing physicians and regulators what ran on that day
  (`producers.md`, round 7).

**Who writes it.**

| On | Written by | Value | Ruling |
|---|---|---|---|
| an `agent` node | the author | the author's expectation; may be `true` whatever the model, open or closed weight | `producers.md`, round 11; `package-questions.md`, P27 |
| a `detect` node | the author | the same | `producers.md`, round 11; `package-questions.md`, P27 |
| a `retrieve` node | the formatter | `true` by rule: the row records a pinned data edition | `producers.md`, round 11; `package-questions.md`, P27 |
| an extraction step | the engine, on its row | `true` by rule: the row records a pinned converter and service version | `producers.md`, round 11; `package-questions.md`, P27 |
| `computed` and `rendered` nodes | the formatter | every leaf `true` | `producers.md`, rounds 7 and 11 |
| `call` and flow nodes | the formatter | derived from what they read | `producers.md`, round 11; 31 part 02 § 1.1 |
| a check | the formatter | as a `computed` node | `names.md`, H2 and G15 |

**Ruled 2026-12-25:** for a flow node the derivation is 31's: from the body's returned node and
whatever that depends on inside the body; the loop's source does not count (`design-rulings.md`,
R239).

- **Publish refuses a header whose derived value is wrong or missing,** and names the formatter
  as the fix (`producers.md`, round 11).
- **A `retrieve` node fails its expectation only when the arguments and the edition are both
  the same and the reply differs.** The same arguments with a new edition is recorded as a
  change of edition (`producers.md`, round 4). **Since R224 and R232** this cannot arise in
  a comparison: a rerun runs the earlier job's package version, which fixes the edition, and
  the reason `edition` is dropped (`design-rulings.md`, R232).
- **Extraction rests on a check that is started and not finished.** If the check over days
  shows the document service varies under one version, the owner is asked again
  (`package-questions.md`, P27). It started on 2026-12-22 and its later days are still to run
  (`design-rulings.md`, R89; § 13.3).

**Per leaf on an object format.**

- **The shape follows the format's shape.** On a node whose format is an object it is always an
  object naming every leaf with `true` or `false`, for example
  `{ "urgency": true, "reason": false }`. A classifier and a `detect` node are included: an
  object format never takes a bare boolean. Otherwise it is a bare `true` or `false`
  (`producers.md`, round 7; `design-rulings.md`, R2).
- **A leaf inside a nested object is named by its path,** for example `plan.dose`
  (`design-rulings.md`, R2).
- **A list is one leaf,** with one hash over its values in order. Nothing inside a list is
  named (`producers.md`, round 7; `design-rulings.md`, R2).
- **Publish refuses a missing or unknown leaf.** Any leaf may be expected to repeat, text
  included (`producers.md`, round 7).
- **Each leaf marked `true` has its own entry on the row:** the value where the leaf is kept,
  its own hash otherwise, with the whole-output hash beside them. A rerun can then say which
  leaf differed (`producers.md`, round 7; `patient-data.md`, ruling 7). Part 08 has the row.
- **The migration writes the node's 31 value on every leaf** (`migration-round.md`, A11).

**An agent with a tool.** A node whose agent has a tool is refused `true` on any leaf
(`producers.md`, round 9; `package-questions.md`, P28). **Dropped from 32's plans 2026-12-26**
(`design-rulings.md`, R577): R560 takes the only version with a tool out of the 32
catalogue, so nothing is left to refuse, and `../plan-22-leaves.md` builds no such rule. Round 11's "publish requires nothing"
is about the model's weights.

**The publish note.** Publish adds a note, without refusing, when a node expects to repeat but
its agent has no fixed decoding settings or seed, or its model is closed weight. The note names
what the catalogue records: open weights with a hash, the inference software and version, the
quantisation, fixed decoding settings, a fixed seed. Hardware is not pinned
(`producers.md`, round 11).

- **Later it may be refused for closed weight.** That would arrive with a spec version
  (`producers.md`, round 11).
- **No agent definition holds a decoding setting or a seed today**
  (`producers.md`, round 11, "Facts found first").
- **Left to the plan:** the shape of the publish note; the seed's value and who sets it
  (`producers.md`, round 11, "Left to the plan").
  **Ruled 2026-12-24:** the note is one entry for each node, `{ node, note: "not_repeatable",
  reasons }`, with `reasons` from `no_seed`, `no_decoding_settings` and `closed_weight`. No
  definition sets a seed in Milestone 40; its value and who sets it go to Milestone 43
  (`design-rulings.md`, R186). Read: no definition or call sets a seed or a decoding setting
  today.
  **Ruled 2026-12-24:** the note sits in a new member of the publish report, `notes`, a list
  always written and `[]` for none; `warnings` and `refusals` keep their shape
  (`design-rulings.md`, R215).

**What checks it.** A rerun that the clinician starts as a rerun of one named earlier job. The
engine compares a node only when what it read and the engine version are the same, and reports
`matches`, `differs` or `cannot_compare`. Only the value the node finally accepted is compared;
retries are not, and the same seed is used on every attempt (`producers.md`, round 11;
`package-questions.md`, P26). The comparison is part 08's.

**An example.** A made-up format `triage_result` has an enum `urgency` and a text `reason`. An
author who expects the same urgency on a rerun, and expects the wording to vary, writes:

```json
{ "expect": { "reproducible": { "urgency": true, "reason": false }, "reads": {} } }
```

The row keeps the value of `urgency` for life, since an enum is a kept leaf. On a rerun with
the same sent text the engine reports `matches` or `differs` for `urgency`. If the node's agent
has no fixed seed, publish adds its note and still publishes.

### 8.2 `expect.reads`

- **It constrains what the node reads.** Publish refuses when any read could carry a flag the
  member names (`producers.md`, round 11, "Requiring what a read may carry").
- **Its keys are `model`, `run` and `profile`,** the same three as `dependsOn`
  (`names.md`, G7; `package-questions.md`, P35).
- **It is the guard that can stop a publish.** A member the formatter rewrites cannot; this one
  is the author's. A `computed` node that allows no model-derived read is itself not
  model-derived (`producers.md`, round 11).
- **Every node kind, a check and a deliverable may write it.** A deliverable's `expect` holds
  `reads` alone (`names.md`, G16).
- **`"model": false` refuses a package whose node reads a model-derived input:** one that
  accepts OCR, is a transcript, or whose extraction gives Markdown (§ 9)
  (`design-rulings.md`, R50 and R110).
- **`{}` constrains nothing,** and the migration writes it everywhere
  (`migration-round.md`, A11).
- **A key holds `false` and nothing else.** `"model": false` means no read may carry that
  flag. A key that is absent constrains nothing. `true` and `null` are refused at publish.
  This holds on a node, a check and a deliverable alike
  (`open-decisions-proposals.md`, E32; `producers.md`, round 11).
- **The refusal's draft sentence, for the sentence review:** *"\<Subject\> expects no
  model-derived read, and reads \<path\>, which is model-derived."*, with "run-dependent" and
  "profile-carrying" for the other two keys (`open-decisions-proposals.md`, E32).

An example: a check that must not depend on a model's output.

```json
{ "expect": { "reproducible": { "pass": true, "message": true, "uncovered": true,
                                "untested": true, "passed": true, "total": true },
              "reads": { "model": false } } }
```

If the check's rule reads `node.draft_plan.value`, an agent node's output, publish refuses the
check. It refuses it too if the rule reads an input whose `source.extract` has `"ocr": true`,
a transcript input, or an input whose extraction gives Markdown
(`design-rulings.md`, R50 and R110).

## 9. `dependsOn`

Part 01 § 6.5 gives the three flags.

- **The formatter works them out and writes them into every header.** The author does not edit
  them. Publish refuses a header whose flag is wrong or missing and names the formatter
  (`producers.md`, round 11).
- **Their meaning is 31's.** `model`: the value came from a model's output somewhere upstream.
  `run`: it depends on a `run.*` fact. `profile`: its text had a profile-reading macro
  substituted into it. Each spreads through what a value is made from and never through a
  condition (31 part 02 § 1.2; 31 part 03 § 4.6).
- **An agent node is always `model: true`** (31 part 01 § 5.1).
- **A `detect` node's output is model-derived,** so it is always `model: true` too
  (`design-rulings.md`, R11).
- **A `retrieve` node's output is not model-derived:** no model made it. Its `model` flag is
  `true` only when a value its arguments read is model-derived, since the flag still flows in
  from there (`design-rulings.md`, R11).
- **An input is model-derived when it accepts OCR (`"ocr": true` in its `source.extract`), is
  a transcript,** which audio can fill, **or its extraction gives Markdown.** So the `model`
  flag also starts at such an input, and spreads to what reads it
  (`design-rulings.md`, R50 and R110).
- **Why Markdown counts:** a PDF's headings, tables and reading order come from the document
  service even when its characters come from the text layer. R50's reason, "copied, not
  recognised", holds only for an extraction to plain text with `"ocr": false`. This widens R50
  (`design-rulings.md`, R110).
- **No fixture changes:** every migrated text input is model-derived already
  (`design-rulings.md`, R110 and R62).
- **The flag is worked out at publish.** It follows what the input accepts, not what one job
  sent (`design-rulings.md`, R50).
- **Not checked:** what 31 records for an input with `channel: image`
  (`design-rulings.md`, R50).
- **Why they stay written:** the files explain themselves, and an edit that makes a node
  model-derived shows as a changed member in the package's history
  (`producers.md`, round 11).

## 10. The `on…` structs

Part 01 § 7.1 gives the three structs, their actions and the values of `sentence`. This section
says what each does.

### 10.1 Which kinds carry which

| Kind | `onInvalid` | `onEmpty` | `onFailure` |
|---|---|---|---|
| `agent` | `retry`, `fail` | `accept`, `retry`, `fail` | `retry`, `fail` |
| `detect`, `retrieve` | none: an invalid reply always fails the node | `accept`, `fail` | `retry`, `fail` |
| `computed`, `call` | none | `accept`, `fail` | none |
| `rendered`, flow nodes | none | none | none |

(`names.md`, rulings 25 to 27, G19 and G22; `package-questions.md`, P31; `producers.md`,
round 4.) Each struct is always written where the kind has it, and nothing in it is `null`
(`names.md`, rulings 27 and 29).

- **A node makes at most two calls for a reply's content.** `onInvalid` and `onEmpty` share one
  second try: an invalid reply followed by an empty one fails the node
  (`design-rulings.md`, R51).
- **The catalogue's `retry` for errors and capacity is separate** (§ 11). A call that failed
  and was tried again is not a second try for content (`design-rulings.md`, R51).
- **Read 2026-12-23** in `PlanRunner.Agents.cs`: 31 asks again once after an invalid reply
  and never after an empty one, so it makes at most two calls. R51 keeps that limit; only
  the second try after an empty reply is new (`design-rulings.md`, R51 and "The facts left
  uncounted").

### 10.2 `onInvalid`

- **An invalid reply is one that arrived whole and did not pass a check:** it fails its format,
  it fails the macro marker check (part 06), or, on a `quoted` node, a quote was not found
  (31 part 05 § 1.2; `producers.md`, round 2).
- **`retry` asks once more; `fail` fails the node** (31 part 05 § 1.2). The second try is the
  one it shares with `onEmpty` (§ 10.1; `design-rulings.md`, R51). There is no `accept`:
  accepting an invalid reply would bring back the `flag` that 31 removed
  (`package-questions.md`, P31; `audit.md`, quick ruling 1).
- **A retry message never quotes the reply.** It is fixed engine text naming what was wrong,
  since the reply may hold patient text (31 part 05 § 8.6). After a failed quote it names which
  quote failed and in which source, and never carries the quote or the nearby passage
  (`design-rulings.md`, R20).
- **An unfinished reply is not an invalid reply.** It is a failure of its kind (§ 11.1) and is
  never asked again under `onInvalid` (31 part 09 § 3.4).
- **The row records the outcome** in `invalid`: the reason, the action and the attempts
  (31 part 08 § 4).
- **Publish refuses an `onInvalid` written on a `detect` or `retrieve` node,** with a sentence
  such as *"Node '\<id\>' is a detect node; it has no onInvalid, and an invalid reply always
  fails it."* (`producers.md`, round 4).
- **The migration writes** `{ "action": "retry" or "fail", "sentence": true }` from 31's value
  (`names.md`, the migration table).

### 10.3 `onEmpty`

**What counts as empty.**

| The value is | Empty when | Ruling |
|---|---|---|
| text | it is blank | `quick-rulings.md`, #1593 |
| a list | it has no element | `quick-rulings.md`, #1593 |
| an object | every member is `null`, blank text or an empty list | `package-questions.md`, P32 |
| a boolean, a number or a choice | never, unless it is `null` | `package-questions.md`, P32 |
| a value of any format that is `null` as a whole | always | `design-rulings.md`, R67 |

So a judgement with an answer is never empty, and a findings value with no finding and no
relation is.

- **A value that is `null` as a whole is empty, and not invalid,** on every kind that carries
  `onEmpty`. So `accept` keeps the `null`, `fail` fails the node with the sentence, and `retry`
  on an `agent` node asks once more (`design-rulings.md`, R67;
  `open-decisions-proposals.md`, E33).
- **`null` is not validated against the format** (`quick-rulings.md`, #1593;
  `design-rulings.md`, R67).
- **An absent list and an empty list are alike for `onEmpty`.** Inside a rule they stay
  distinct (`quick-rulings.md`, #1533; `open-decisions-proposals.md`, E33).
- **Not read:** what the 31 engine does with a `null` reply
  (`open-decisions-proposals.md`, E33).

**What each action does.**

- **`accept`:** the empty value is the node's value and nothing is said. `sentence` must be
  `false` (`names.md`, ruling 29).
- **`fail`:** the node fails with the sentence (`names.md`, ruling 21; 31 part 05 § 1.2).
- **`retry`:** the engine asks once more, and the node fails with the sentence if the second
  reply is empty too. It is allowed on `agent` nodes only (`names.md`, ruling 26 and G19). The
  second try is the one it shares with `onInvalid`: an empty reply to a retry made for an
  invalid reply fails the node, with no third call (§ 10.1; `design-rulings.md`, R51).
- **On `computed` and `call` nodes the test is the agent node's,** so an author gets their own
  sentence there too (`quick-rulings.md`, #1593). **Ruled 2026-12-27** (`design-rulings.md`,
  R900): on a `call`, `onEmpty` is asked only when the returned node completed, so `fail`
  never turns a skipped call into a failed node.
- **A connection problem is a failure, not an empty value** (`names.md`, G19). An unfinished
  reply is never an empty reply either (31 part 09 § 3.4).
- **The migration writes** `accept` with `false` for 31's `"failIfEmpty": null`, and `fail` with
  the author's text for a sentence. On `computed` and `call` nodes it writes `accept`
  (`names.md`, the migration table; `migration-round.md`, A11). So R67 changes no migrated
  `computed` or `call` node (`open-decisions-proposals.md`, E33).

A deliverable's `onEmpty` (`release`, `hold`, `fail`) is part 07's.

### 10.4 `onFailure`

- **A failure is a call that gave no usable reply** (§ 11.1).
- **`retry` follows the engine's rules** for the failure kinds that can pass on a second try.
  The kinds that cannot still fail at once (`names.md`, G22).
- **`fail` fails the node on the first failed call,** whatever its kind (`names.md`, G22).
- **The migration writes `retry`,** which is 31's behaviour (`names.md`, G22).
- **The publish report says that `retry` means the engine's limits,** recorded in each job
  (`names.md`, G24).

### 10.5 `sentence`

| Value | With | What is said |
|---|---|---|
| `false` | `accept` (and a deliverable's `release`) only | nothing |
| `true` | `retry`, `fail` | the engine's own fixed sentence |
| a string | `retry`, `fail`, in `onInvalid` and `onEmpty` | the author's words |

(`names.md`, ruling 29.)

- **In `onFailure` only `true` is allowed.** The engine has a sentence for each failure kind,
  and one author's sentence would replace them all (`names.md`, G23).
- **The sentence is what the node fails with.** A failed node fails its job, and the clinician
  reads the sentence (31 part 05 § 1.2; 31 part 09 § 3.4).
- **The engine's sentence for an empty value does not exist yet.** Its wording goes to the
  sentence review, in slice 6 (`names.md`, rulings 19 and 29).
- **`sentence` and not `reason`:** `alwaysRun.reason` is the author's justification, a
  different thing (`names.md`, ruling 25).

### 10.6 An example

An agent node drafts a text. Its three structs:

```json
{
  "onInvalid": { "action": "retry", "sentence": true },
  "onEmpty": { "action": "retry", "sentence": "The summary came back empty twice." },
  "onFailure": { "action": "fail", "sentence": true }
}
```

- The first reply is blank. The engine asks once more. The second reply is blank too: the node
  fails, and the clinician reads "The summary came back empty twice."
- In another run the first reply fails its format. `onInvalid` is `retry`, so the engine asks
  once more. The second reply is blank. `onEmpty` is `retry` too, but the one second try is
  used: the node fails, after two calls (`design-rulings.md`, R51).
- In another run the model service answers 503 on the first call. `onFailure` is `fail`, so the
  node fails at once with the engine's sentence for a `server_error`, though the kind could
  have been tried again.

## 11. Retries

### 11.1 The failure kinds

A failure is decided from the HTTP status and a fixed list of codes, never from message text
(31 part 09 § 3.4). 32 keeps 31's ten kinds and adds one. In the record of a 32 job the kinds
are written in snake_case (`names.md`, G21).

| Kind | Cause | Tried again under `retry`? | On |
|---|---|---|---|
| `capacity` | a 429 | yes, for the wait in force | all three kinds |
| `server_error` | a 5xx; a 200 that is not a finished reply; a reply the engine cannot read; a polled job that fails | yes, up to the attempts in force | all three |
| `timeout` | a time-out or a 408; a polled job that does not finish in time | yes, up to the attempts in force | all three |
| `connection` | no connection | yes, up to the attempts in force | all three |
| `access` | 401 or 403 | no | all three |
| `not_found` | 404 | no | all three |
| `too_long` | the text is too long for the model, or over a detector's size limit | no | all three |
| `rejected` | any other 4xx | no | all three |
| `filtered` | the content filter blocked the step | no | `agent` only |
| `cut_off` | the reply reached its length limit | no | `agent` only |
| `redirected` | a redirect off the allowed hosts | no | `detect`, `retrieve` |

(31 part 09 § 3.4; `producers.md`, round 4; `names.md`, the note before G22.)

- **The row's `failure` keeps the kind and the last answer's HTTP status,** never the service's
  message or any text (31 part 09 § 3.4; `producers.md`, round 4).
- **No `bad_reply` kind exists.** A well-formed reply that fails the format is `invalid`, not a
  failure (§ 4.5).
- **For an `agent` node the clinician's sentences are 31's** (31 part 09 § 3.4). For `detect`
  and `retrieve` nodes there is one new set for each kind, naming the detector or the service
  (`producers.md`, round 4).
- **A 3xx answer to an `agent` call has no kind, as at 31.** The attempt fails with an error
  naming only the status, and the job ends with A06-010. `redirected` stays a kind of `detect`
  and `retrieve` nodes only, and the node's `onFailure` does not apply to a 3xx on an agent
  call (`open-decisions-proposals.md`, E35; 31 part 09 § 3.4; `reconciliation.md`, point 15). Not checked: a
  3xx on a `detect` or `retrieve` call that points to an allowed host; round 4 names only a
  redirect off the allowed hosts.

### 11.2 Attempts and waits

31's rules are kept (31 part 09 § 3.4; `names.md`, G24, which asks the 32 design to state the
rule table and the default numbers):

- **`capacity`:** retried after the response's `retry-after` when present; otherwise with
  back-off from 5 seconds, doubling, capped at 60 seconds, with jitter. The node fails after the
  wait in force, counted over all its `capacity` answers. The engine's default is 10 minutes
  (`capacityWaitMinutes`).
- **`server_error`, `timeout`, `connection`:** retried with the same back-off. The node fails
  after the attempts in force, counted in all. The engine's default is 5 (`serviceAttempts`).
- **Every other kind fails the node at once.**
- **The numbers are engine settings,** recorded in each job's `limits`. The operator can change
  them the day a service slows, with no package or catalogue change (`names.md`, G24).

### 11.3 The `retry` struct on a catalogue entry

Part 01 § 17 gives the struct: `retry.error.attempts` and `retry.capacity.waitMinutes`, on every
agent, detector and service entry.

- **`null` means the entry sets no number of its own and the engine's setting applies**
  (`names.md`, G25).
- **A number is pinned with the entry's version** and reaches a package when the package is
  published again (`names.md`, G25).
- **`0` and `1` keep their plain meaning.** `waitMinutes: 0` is "do not wait". `attempts: 1` is
  one attempt with no second try (`names.md`, G28).
- **`error` stands for `server_error`, `timeout` and `connection`** (`names.md`, H14).
- **Every entry starts with `null` for both,** which is 31's behaviour (`names.md`, G27).
- **The back-off itself is not in the struct.** Only the two totals are.

### 11.4 What the row records

- **Every retry is on the node's row:** its time, the wait applied, whether it was for capacity
  or a service failure, and the error's kind (31 part 09 § 3.4; 31 part 08 § 4).
- **The row states the two numbers that were in force for the node,** whichever source they
  came from. The job header's `limits` keeps the engine's (`names.md`, G26).
- **A retry is part of its call** for the per-job count of calls (31 part 09 § 3.4).
- **`detect` and `retrieve` calls count against the job's one limit of 500 calls,** with every
  agent call. There is no second limit. The limit's new name is the plan's; at 31 it is
  `jobAgentCalls` (`design-rulings.md`, R52).
  **Ruled 2026-12-24:** the limit's new name is `jobCalls` (`design-rulings.md`, R206).
- **Each request of a `retrieve` is one call,** so a service with two requests takes two for
  one use. A generated classifier's call counts too. Publish's estimate of calls counts the
  same things (`design-rulings.md`, R138 and R139; part 05 § 2.1).
- **Not measured:** how many calls the four concept nodes make once rewritten, with two
  requests for each term (§§ 5.3 and 6; `design-rulings.md`, R52, R39 and R104).
- **Retries are not compared on a rerun** (§ 8.1).

The row's member names at 32 are part 08's; H1 leaves the record to slice 5's plan.

### 11.5 An example

The engine's settings are 5 attempts and 10 minutes. A node names the made-up service
`drug_lookup`, whose pinned entry writes:

```json
{ "retry": { "error": { "attempts": 3 }, "capacity": { "waitMinutes": null } } }
```

The node's `onFailure` is `retry`.

1. The first call times out. The engine waits about 5 seconds and tries again.
2. The second call times out. It waits about 10 seconds and tries again.
3. The third call times out. Three attempts in all is the entry's number, so the node fails
   with the engine's sentence for a `timeout`, naming the service.
4. The row holds two retries, the failure `timeout`, and the two numbers in force: 3 attempts,
   from the entry, and 10 minutes, the engine's.

Had the entry written `"attempts": null`, the engine's 5 would have applied. Had the node's
`onFailure` been `fail`, the first time-out would have failed it.

## 12. Changes from 31

| Topic | 31 | 32 | Ruling |
|---|---|---|---|
| Leaf kinds | `agent`, `computed`, `rendered`, `call` | also `detect` and `retrieve` | `producers.md`, rounds 3 and 4 |
| `producer` values in use | `generated`, `computed` | also `quoted`, `detected`, `retrieved`; `extracted` on an extraction row | `producers.md`, rounds 1 to 4 and 10 |
| Reserved producer words | `grounded`, `extracted`, `attention` | `grounded` is the only reserved producer word; `attention` leaves the list and is still refused, as any value outside the producer list | `producers.md`, round 10; `open-decisions-proposals.md`, E38 |
| `producer` on an `agent` node | always `generated`, checked against the kind | the author's choice of `generated` or `quoted`, checked against the format | `producers.md`, rounds 2 and 11 |
| Quotes in a reply | no format carries quotes | the `evidence` list, `x-evidence`, and a check of every quote on every run | `producers.md`, round 2 |
| `judgement` | `{ answer: boolean, reason }`; the agent answers `false` when unsure | `{ answer: boolean \| null, reason, evidence }`; `null` when the text does not settle it | `producers.md`, rounds 2 and 8 |
| A test on a judgement's answer | any | four forms only: `=== true`, `=== false`, `=== null`, `!== null`. `!== false`, a bare `!`, `!== true` and a bare read are refused | `producers.md`, round 8; `design-rulings.md`, R65 |
| Who answers an agent node | chosen by `bindings.json` from format and producer; a node cannot name an agent | the node names the entry with `using` | `producers.md`, round 10 |
| `bindings.json`, `via` | present | removed | `producers.md`, rounds 10 and 11 |
| Catalogue files | `agents.json`, `bindings.json` | `agents.json`, `detectors.json`, `services.json`, `models.json` | `producers.md`, rounds 3, 4 and 11 |
| A catalogue file's top members | `version` and `agents`; the current version was named only by `bindings.json` | `version`, `current` and the kind's map; `current` names each name's one current version | `design-rulings.md`, R71 |
| An `agents.json` entry | one member, `strictRejects` | `title`, `description`, `producers`, `formats`, `anyPackageFormat`, `model`, `definitionHash`, `strictRejects`, `retry`, `mediaTypes` and `deployedName` | `design-rulings.md`, R71, R72, R134, R183 and R230 |
| A format in a catalogue entry | no entry names a format | written as a node writes it: a name, or a named format narrowed where it is used | `design-rulings.md`, R76 |
| The agents in the catalogue | five, with hyphenated names such as `test-json`, `concept-extraction` and `custom-json` | the same five to start, in snake_case: `test_json`, `judgement`, `classification`, `concept_extraction`, `custom_json`; `concept_extraction` is dropped when the four concept nodes are replaced; `test_json` is renamed `text_writer` in the renames plan; each entry holds its deployed name | `design-rulings.md`, R56, R82 and R134 |
| An agent's instructions, schema mode and reasoning effort | in the agent's definition file | unchanged; the catalogue entry also holds the hash of the definition it was released with | `design-rulings.md`, R57 |
| An agent's version | named in `bindings.json` | one current version for each release, pinned in `lock.json` | `producers.md`, round 11 |
| The model | a name inside the agent definition; not recorded | a `models.json` entry, pinned at publish; on the row | `producers.md`, round 11 |
| The deployment's model differs from the pinned one | not checked | the job is refused at its start | `package-questions.md`, P25 |
| Tools a model calls | two agents carry the SNOMED tool | removed; retrieval is a `retrieve` node | `producers.md`, round 9 |
| The four `concept_list` nodes | one agent node each, with the tool | `detect`, `retrieve`, `agent` and `computed` nodes | `producers.md`, round 9 |
| A classifier's question | in the prompt's body; publish checks that the prompt asks a question | the `question` member, placed by the engine after the body and one blank line; the text sent does not change | `producers.md`, round 8; `open-decisions-proposals.md`, E41 |
| `reproducible` | a flat member, checked against a derived value; always `false` on an agent | `expect.reproducible`; an expectation the author writes on `agent` and `detect` nodes; on an object format an object naming every leaf, a nested leaf by its path, a list as one leaf | `producers.md`, rounds 7 and 11; `names.md`, G7; `design-rulings.md`, R2 |
| The rerun comparison | none (`null` for every job) | restored, built on `expect.reproducible` | `producers.md`, rounds 7 and 11 |
| A guard on reads | none | `expect.reads` | `producers.md`, round 11; `names.md`, G7 |
| Where model-derived starts | at the output of every node whose `producer` isn't `computed` | at the output of an `agent` or a `detect` node; a `retrieve` node's output is not model-derived | `design-rulings.md`, R11 |
| A model-derived input | not checked: what 31 records for an input with `channel: image` | an input that accepts OCR, is a transcript, or whose extraction gives Markdown is model-derived, worked out at publish | `design-rulings.md`, R50 and R110 |
| Where a job's value is sent to an outside service | no `detect` or `retrieve` node | always in the request's body, never in the address; a service that can only be asked through its address cannot be used | `design-rulings.md`, R104 |
| A `null` argument of a `detect` or `retrieve` node | no such node | publish refuses an argument that can be `null`, unless the node's own `if` guards it | `design-rulings.md`, R114 |
| What an outside service keeps of patient text | not stated | each must be known to keep it no longer than it needs to answer; up to 24 hours is acceptable when the engine sets `loggingOptOut`, deletes each result once read, logs a failed delete, and writes `processingLocation=geography` on every converter request | `design-rulings.md`, R105, R160 and R204 |
| Calls for one reply's content | at most two: an invalid reply is asked again once, an empty one never | at most two: `onInvalid` and `onEmpty` share one second try | `design-rulings.md`, R51 |
| The job's limit of 500 calls | counts agent calls (`jobAgentCalls`) | counts `detect` and `retrieve` calls too; its new name is `jobCalls` | `design-rulings.md`, R52 and R206 |
| `profile.*` where text is sent to a model | the clinician's details are never sent to a model | the same rule refuses it in a classifier's `body`, a macro's `question` and a marker `sentence`, which are new places, and in the `question` of a classifier node written by hand | `design-rulings.md`, R49 and R64 |
| The three flags | `modelDerived`, `runDependent`, `profileCarrying`, written by the author and checked | `dependsOn { model, run, profile }`, written by the formatter and checked | `names.md`, G6; `producers.md`, round 11 |
| `onInvalid` | `"retry"` or `"fail"` on an agent node | a struct `{ action, sentence }` | `names.md`, ruling 25 |
| An empty value | `failIfEmpty` on an agent node: a sentence or `null` | `onEmpty { action, sentence }` on `agent`, `computed`, `call`, `detect` and `retrieve`; `retry` is new, on `agent` only | `names.md`, rulings 21, 26 and 27, G19 |
| What counts as empty | blank text or an empty list; 31 does not say what `null` is | also an object whose every member is `null`, blank or an empty list, and a value that is `null` as a whole | `package-questions.md`, P32; `design-rulings.md`, R67 |
| The settings of a classifier a macro generates | no generated classifier | the macro's `classifier` struct, with what a hand-written classifier node has, `onEmpty` and `prompt` included; it may have `prompt.parts`, as any agent node | `package-questions.md`, P2; `design-rulings.md`, R68 and R103 |
| A failed call | always retried by the engine's rules; nothing in the package | `onFailure { action, sentence }` on `agent`, `detect` and `retrieve` | `names.md`, G22 |
| Failure kinds | ten, hyphenated in the record | the ten in snake_case, and `redirected` | `producers.md`, round 4; `names.md`, G21 |
| Retry numbers | engine settings only | engine settings, or an entry's own `retry` numbers; the row states those in force | `names.md`, G25, G26 and H14 |
| Sentences for a failure | "the model service" | for `detect` and `retrieve`, the detector's or the service's name | `producers.md`, round 4 |

## 13. Not ruled, and left to the plans

### 13.1 Gaps

1. **Answered:** nothing reads the order of the producer values; they are a closed set with no
   rank (`open-decisions-proposals.md`, E37; § 2.1).
2. **Corrected:** a `source` spells a read as `resolve.json`'s `reads` list does, suffix
   included (`producers.md`, round 9; § 2.3). **Answered:** its stored type is a plain
   `string`, sent to the model narrowed to an `enum` of the node's reads that have text
   (`open-decisions-proposals.md`, E9; § 2.3).
3. **The record's `binding` object** on an agent, detector or service row, after `bindings.json`
   was removed. Slice 5's (§ 3.2).
   **Ruled 2026-12-24:** `binding` leaves the row (`design-rulings.md`, R176); § 3.2.
4. **Ruled:** `agents/v32/` starts with 31's five agents under snake_case names, and
   `concept_extraction` is dropped in the slice that replaces the four concept nodes
   (`design-rulings.md`, R56; §§ 3.3 and 6). Still open: which formats and producers each
   declares (**ruled 2026-12-25:** `design-rulings.md`, R236; § 3.3). **Ruled:** `test_json` is renamed `text_writer` in the renames plan; the
   check is made (`design-rulings.md`, R82 and R134; § 3.3).
5. **Ruled in part:** an agent's instructions, schema mode and reasoning effort stay in its
   definition file, and the entry holds what publish reads and the definition's hash
   (`design-rulings.md`, R57; § 3.3). The decoding settings and the seed sit there too, by round 11.
   **Ruled:** the members of an agent, a detector, a service and a model entry, and the
   `current` map that marks each name's one current version, a service's and a model's
   included (`design-rulings.md`, R71 to R76; §§ 3.3 and 3.4). **Ruled:** a service's
   argument has no `sentIn`; every argument goes in the body (`design-rulings.md`, R104;
   § 5.3).
6. **Answered:** the findings format's members are `codes` and `sentence_number`, its enum
   values are the service's in snake_case, and a span's `length` counts code points of the
   stored text (`open-decisions-proposals.md`, E31; §§ 4.3 and 4.4).
7. **A `retrieve` row:** the member that holds the query (§ 5.4).
   **Ruled 2026-12-24:** `arguments: [{ param, hash }]` (`design-rulings.md`, R178); § 5.4.
8. **Answered:** the engine sends the body, one blank line, then the question's lines
   (`open-decisions-proposals.md`, E41; § 7.4). **Corrected:** a classifier's prompt never gets the marker
   sentence, so the two never meet (`macros-round.md`, M13; § 7.4).
9. **`expect.reproducible`:** the publish note's shape; the seed (§ 8.1). **Answered:** a key
   of `expect.reads` holds `false` and nothing else; `true` and `null` are refused
   (`open-decisions-proposals.md`, E32; § 8.2).
   **Ruled 2026-12-24:** `design-rulings.md`, R186; § 8.1.
10. **Ruled:** a value that is `null` as a whole is empty, and not invalid, on every kind that
    carries `onEmpty` (`design-rulings.md`, R67; § 10.3).
11. **Ruled:** a node makes at most two calls for a reply's content; `onInvalid` and `onEmpty`
    share one second try (`design-rulings.md`, R51; § 10.1).
12. **Answered:** a 3xx answer to an `agent` call has no kind, as at 31, and ends the job with
    A06-010 (`open-decisions-proposals.md`, E35; § 11.1).
13. **Ruled:** `detect` and `retrieve` calls count against the job's one limit of 500 calls
    (`design-rulings.md`, R52; § 11.4).
14. **In-package tests:** the stub for a `detect` or `retrieve` node
    (`reconciliation.md`, point 23; part 01 § 20.1, item 7).
    **Ruled 2026-12-24:** `design-rulings.md`, R196.
15. **Answered:** `attention` is not a word of 32 and is refused like any value outside the
    producer list; `grounded` is the only reserved producer word
    (`open-decisions-proposals.md`, E38; § 2.1).
16. **Ruled:** a new model version from a detector's service is a new version of the model
    entry; the detector's entry carries no `modelVersion` (`design-rulings.md`, R73; § 3.3).
17. **Ruled:** publish refuses an argument of a `detect` or `retrieve` node that can be `null`,
    unless the node's own `if` guards it (`design-rulings.md`, R114; §§ 4.2 and 5.1).
18. **What each outside service keeps of the patient text it is sent.** Ruled as a rule; the
    facts were read on 2026-12-23 and ruled acceptable on three conditions
    (`design-rulings.md`, R105 and R160; §§ 3.3, 4.2 and 5.4).
    **Ruled 2026-12-24:** a fourth condition, `processingLocation=geography`
    (`design-rulings.md`, R204); § 5.4.

### 13.2 Places where two notes disagree and no later ruling settles it

None is left. The six this part listed are ruled (`design-rulings.md`): the retry message after
a failed quote (R20; §§ 2.3 and 10.2), a search term in the address (R21, R39 and R104; § 5.3), `expect.reproducible` on a classifier (R2; § 8.1), `dependsOn.model` on `detect` and
`retrieve` nodes (R11; § 9), the names `health_text` and `health_findings` (R10; §§ 4.1 and 4.3),
and a `detect` node's text (R4; § 4.2).

### 13.3 Rulings that rest on something not measured or not checked

- **The `quoted` check** was measured on one closed-weight model and eight fictional notes
  (§ 2.3).
- **The health text detector did not pass its bar,** and is built on the owner's ruling. Not
  checked: its price and limits on a paid tier, and Canada Central (`producers.md`, "Still to
  do").
  **Read 2026-12-24** in Microsoft's pages: 125,000 characters a document and 25 documents a
  request; priced by 1,000 characters, the price not readable; no page states Canada Central for
  the health feature, and the resource the trials used is in Canada East (`../register-sort.md`,
  "The 16 checks").
- **Sending a detector `\n` and converting offsets back** (P20) was not tried on the service.
  **Tried 2026-12-24:** one fictional text sent both ways gave the same entities, each `\r\n`
  offset being the `\n` offset plus the line breaks before it, so the conversion holds
  (`../register-sort.md`, "The 16 checks").
- **A search by term in the request's body** (R21) was checked on 2026-12-21: the SNOMED
  service has such a route, and the lookup is two requests (R39; § 5.3). The second request
  is now `POST /browser/{branch}/concepts/bulk-load`, called once on branch `MAIN` on
  2026-12-23, answering 200 (R104; the note on R124 to R126). Not tried: the second request with five ids, the language filter on the body
  route, the time two requests take. **All three were measured on 2026-12-24** by the other
  agent (`design-rulings.md`, "The 32 lookup measured on the server").
- **R105 and R160:** what each Azure service keeps was read in Microsoft's pages, not
  measured. Not checked: whether `loggingOptOut` is already the default for the health
  feature; whether the engine calls a delete operation today; whether the converter's
  analyzer calls an Azure OpenAI model; what Content Understanding does with the input file
  (§§ 3.3, 4.2 and 5.4). **Checked 2026-12-24:** the engine deletes no result today, and
  the SDK it pins has the call; the converter's analyzer, `prebuilt-layout`, calls no Azure
  OpenAI model as configured; Content Understanding keeps the input, the intermediates and
  the result for up to 24 hours, and `Delete Result` answered 204 on one fictional result;
  the `loggingOptOut` default is disputed between Microsoft's pages and does not matter,
  since the engine writes it out (`design-rulings.md`, "R160's four unchecked points").
  **R110:** no fixture was changed for it (§ 9).
- **The replacement of the four concept nodes** was measured on the stand-in with loose and
  tight prompts; the rate on the model clients will use is not measured, and no rate is set
  (§ 6).
- **The classifier rulings P1 to P9,** `answer: null`, the question's place and its join to the
  body were not tried on a model (§§ 7.4 and 7.9).
- **`expect.reproducible` on an agent node** has no agent definition with a fixed seed or
  decoding settings behind it today, and no open-weight model is chosen (§§ 3.5 and 8.1).
- **Extraction as `true` by rule** waits on the check over days (§ 8.1), which is not
  finished. The check started on 2026-12-22, outside the repository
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
- **A hosted model's identity** is declared and not verified (§ 3.5).
- **P25's cost,** publishing every package in use again at a model swap, was accepted and not
  sized; how many packages are in production was not checked (`migration-round.md`, "Not
  checked").
- **R50 to R52** each carry one thing not done: what 31 records for an input with
  `channel: image` was not checked (§ 9); what 31's code does when one reply is invalid and the
  next is empty was read on 2026-12-23 (§ 10.1); the calls the four rewritten concept nodes make were not
  measured (§ 11.4).
- **The removal of `bindings.json`** was looked at a second time and stands
  (`names.md`, "Not re-read"). The member names of the entries that replace it are ruled since
  (`design-rulings.md`, R71 to R76); the values in their examples are made up (§ 3.3).
- **The rulings on functions** (R70: a `detect` or `retrieve` node inside a function, and a
  generated classifier's body there) were not tried on any package. No fixture defines a
  function or has a `call` (§§ 4.2, 5.1 and 7.6).
- **R65** was not counted against the fixtures: how many rules use `!== true`, a bare `!` or a
  bare read of an answer (§ 7.2).
- **R67 and R68:** what the 31 engine does with a `null` reply was not read (§ 10.3); a
  generated classifier's `onEmpty` on an empty judgement was not tried (§ 7.6).
- **R82:** checked on 2026-12-23. The catalogue name cannot be the deployed name, each
  entry holds its deployed name, and the rename of `test_json` to `text_writer` no longer
  waits (R134; § 3.3).

### 13.4 Left to a slice's plan

- **Slice 2:** the formatter's writing of the derived members; the startup check over the new
  catalogue files; `requires.features` and the closed `resolve.json` schema; what `lock.json`
  and `resolve.json` show for a model; the stand-in's model entry; the seed; the publish note's
  shape (`producers.md`, rounds 5 and 11, "Left for the plan" and "Left to the plan"). **Ruled
  2026-12-24:** the seed and the note's shape (`design-rulings.md`, R186).
- **Slice 4:** a generated classifier's id and row key (`gates.md`, ruling 15). **Ruled
  2026-12-24:** `design-rulings.md`, R187.
- **Slice 5:** the record's member names for evidence, for a detector and a service row, for
  the model, and for the two retry numbers in force (`names.md`, H1; `producers.md`, round 2).
  **Ruled 2026-12-24:** all four are named (`design-rulings.md`, R176 and R177; part 08
  §§ 5.2, 5.3 and 5.8).
- **Slice 6:** the engine's sentence for an empty value and the review of every sentence; the
  new failure sentences and their ids (`names.md`, rulings 19 and 29; `triage.md`). The
  catalogue's refusal of agents with tools was listed here and is slice 2's since R249.
- **When the spec text is written:** the reviewed sentence for a `detect` or `retrieve` node on
  a package's own format (`package-questions.md`, "Left where earlier rulings put them").
