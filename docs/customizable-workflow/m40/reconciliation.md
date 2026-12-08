# Milestone 40: reconciliation with Milestone 39 as built (2026-12-08)

The pass named in `README.md` § Planning against a moving M39. Milestone 39 closed on 2026-12-07;
specVersion 31 has been on since release v2026.12.4 (2026-12-06). `main` at `e3b9d0be` was merged
into `m40-planning` on 2026-12-08 with no conflict.

**What was checked.** Every Milestone 39 fact `input-kinds.md`, `layout-model.md` and `producers.md`
rely on, against the v31 design and the source on `main`; and every area PR's "Decisions made
during build" with the owner's rulings on the area issues (areas 00 to 20). Areas 00 to 13 were read
in full; the issues of areas 14 to 20 were read by keyword and by their main rulings. Nothing was
built or run.

**Result.** No fact the notes rely on is contradicted on `main`. Four statements were stale and are
corrected below. The build settled a number of things the Milestone 40 plans must absorb; each is
listed with the round that settles it. None is decided here.

Where a note cites `m39-build` at a commit, the same file is now on `main`; the citations are left
as written, since they are dated.

## Corrected in the notes

| Where | Was | Now |
|---|---|---|
| `producers.md`, step two of the test | `judgement` version 1 "is not in the Foundry project yet" | It is in Foundry since area 19 (PR #1584); the agents catalogue is `v2026.12.2`. The test's result is unchanged: it sent the attested definition, not the agent. |
| `input-kinds.md`, facts table | "a blank optional input is left out" | Create sends it as `null` (part 09 § 9); the input hash writes it as absent (`V31JobStarter.cs`). |
| `input-kinds.md`, facts table | macro choices cited to PR #1532 R7 | R7 says only that a choice sets the one boolean its macro's `if` reads. "Optional, read as `=== true` or `!== false`" is part 02 § 10 and #1456. |
| `input-kinds.md`, facts table | the invariant culture cited to PR #1529 D13 | D13 covers number, date and boolean output. The general rule is part 03 ("Invariant culture, always") and the record's `versionsRan.culture`. |

## Facts that hold, with their source on `main`

**Inputs and layout**

| Fact | Source on `main` |
|---|---|
| A text-format input takes typed text or a document; a data-format input is typed only, except an object filled from a `form` | part 02 § 8.2 |
| `effectiveInputHash` is definition 7 at 31; the converter is a new definition | part 02 § 8.2; part 08; `ConsultGenerationProvenance.cs` (`EffectiveInputHashVersionAt31 = 7`) |
| The header holds a document input's `converter`, `parser`, `ocr`; `converter` is always `null` | part 08 § 3.1; `Documents/ExtractionSteps.cs` |
| Markdig 0.41.3, thirteen extensions, raw HTML disabled, one pipeline for the PDF, the Web and `plain()` at 31 | `Directory.Packages.props`; `ConsultMarkdown.cs`; part 02 § 5 |
| A `markdown_block` read stands alone on its line (S05-066, S05-067) | part 05 |
| A boolean input is a three-state select that starts unset | part 09 § 9; `Create31/Input31.razor` |
| A form-filled input is recorded `typed` (#1542) | `ConsultGenerationState.cs`; area 14's plan |
| An input's members are `label`, `description`, `format`, `required`, `channel`; no `default` | part 02 § 8 |
| An input's `origin` is `typed`, `document`, `previous-run` or `transcript` | part 08 § 3.1 |
| `prebuilt-read` through `Azure.AI.DocumentIntelligence` 1.0.0; a PDF with a text layer is parsed locally | `Directory.Packages.props`; `AzureDocumentIntelligenceOcr.cs`; `docs/CONFIGURATION.md` § OCR for image-only PDFs |
| Grid tables are outside 31's pipeline; figures are inside it | `ConsultMarkdown.cs`; part 02 § 5 |
| The job header has ten limits | part 08 § 3 |

Not settled from the repository: the region of the deployed Document Intelligence resource.
`docs/CONFIGURATION.md` gives the rule (a Canadian region) and hints it is not Canada East.

**Producers, bindings, expressions, failures**

| Fact | Source on `main` |
|---|---|
| 31 uses `generated` and `computed`; `grounded`, `extracted`, `attention` are reserved and refused | part 02 § 1.3; `SourceParser.Nodes.cs` (`ReservedProducers`) |
| `reproducible` is written and checked; `true` for `rendered` and `computed`, `false` for `agent` | part 02 § 1.1; part 05 |
| A node writes `format` and `producer`; `bindings.json` picks the agent; a node cannot name one | part 02 § 7 |
| Rows are `agentName`, `agentVersion`; `resolve.json` adds `via` (`format`, `custom`; `producer` reserved, #1479) | part 02 § 7; part 07; `AgentBindings.cs` |
| `agents.json` is keyed by name, then version | `AgentBindings.cs` |
| The catalogue is read from the bundled submodule as `agents/v31/` | `engine-v31.md`; part 10 |
| An agent row has `agent: { name, version, binding }`; the row's `kind` is the node kind | part 08 § 4 |
| 31 refuses `map`, `filter`, `some`, `all`, `none`, `reduce`, `merge`, `missing_some`, `==`, `!=`, `!!`, `log`, `?:`, `substr`, three-operand comparisons | part 03 § 5.1 |
| List positions in a path are refused, because of #1406 (S03-013) | part 03 § 2 |
| What is written is what `resolve.json` stores | part 03 § 2.2 |
| Corvus.Text.Json.JsonLogic 5.8.12; our compiler is registered for every operation but `if`, `!`, `===`, `!==` | `Directory.Packages.props`; `JsonLogicEvaluator.cs` |
| Ten failure kinds, `cut-off` the tenth; `capacity`, `server-error`, `timeout`, `connection` are retried, the other six are not | part 09 § 4; `Run/ModelFailure.cs` |
| A 200 that is not a finished reply is `server-error` | part 09 § 4; `docs/model-service-errors.md` |
| `onInvalid` is a prompt member of the agent node only; an unknown member is refused | part 01 § 5.2; part 05 |
| `requires` is checked before a job starts | part 07 § 3.1 |
| Hashes are kept, text for seven days, nothing in telemetry | part 08 § 7 |

## What the build settled that the plans must absorb

Each point names where it is settled. "Plan" means it is taken as given when the slice is planned.

**Bindings and the catalogue** (round on #1479, then the plan)

1. `bindings.json` has two sections: `formats.<format>.<producer>` and, for a package's own
   formats, `custom.<producer>`. The notes' example shows only the first and does not say whether
   `detected` and `retrieved` rows may appear under `custom`.
2. Versions are integers everywhere (#1502 ruling 1), and `requires.agents` allows one version per
   agent; two are refused at publish (A07-014). `detectors` and `services` inherit both. The
   `detectors.json` sketch keys the version as text, as `agents.json` does.
3. The reader (`AgentBindings.Read`) accepts only `agentName` and `agentVersion` in a row, only
   `generated` as a producer, and requires both files to carry the same `version`. The
   `{ name, version }` rename is a reader change for 32.
4. A folder for 32 needs an entry in `spec-versions.json` (`"directories": { "31": "v31" }`,
   PR #1581 D8). Every startup resolves the catalogue and a defect in it stops the host, so
   `detectors.json` and `services.json` join that check.
5. `requires` has a `features` member the notes omit (`parallel`, `macro-markers`, `parts`,
   `run-spots`, `check-loops`), and `evaluator` as a range on our own evaluator version.
   `resolve.schema.json` is closed, so every new entry must be named in part 07.
6. An existing agent definition cannot change without a new Foundry version (PR #1511 D3, D4). So
   `judgement` gaining an `evidence` member is a new agent version, and the migration to 31 wrote a
   `judgement` node for every model-chosen macro, so the change reaches most migrated packages.
7. The dialect allows only `title` and `description` beside a `$ref` (part 02 § 3). `x-evidence` at
   a use is a dialect change.

**Expressions** (#1471's round)

8. `item.parent` already means the enclosing loop's item and is refused in an outermost loop
   (part 04 § 3). The decided `item.parent` for a nested `reduce`, and `item.value` for a list
   operation's element inside a `for` body, meet that meaning. Needs a ruling.
9. `===` and `!==` are refused on text except against `null` (#1549 ruling 16); they are allowed on
   data strings and enums. The measured rule compares a finding's category, certainty, system and
   code with `===`, so those members must be enums or plain strings, never `plaintext`. To write
   into the findings format.
10. The list operations were refused because the checker's typing does not cover them. 32 extends
    the checker, the condition printer (`TryParse` accepts only what the printer writes), the
    conformance vectors and `plainConverts`, as well as the evaluator. A refused operation is
    refused twice, at publish and at run time.
11. Every Corvus call runs under one lock per evaluator, and rules deeper than 64 are declined
    (PR #1521). A `filter` over a long findings list runs inside the lock. Still unmeasured.
12. A rule holding `matches` or `has_word` is evaluated in an activity (area 08).
13. The `source` example `node.guideline.value.passages[2].text` uses a list position, which a
    path refuses. `source` is not an expression path, but its grammar has to be stated.

**Failures and the record** (plan, except where a round is named)

14. A 413 is `rejected`, not `too-long` (#1556 ruling 3). `too-long` for a detector is found by the
    engine before it sends.
15. A status outside the table (1xx, 3xx, above 599) has no kind at 31 and ends the job with
    A06-010. The new `redirected` kind takes a 3xx out of that path for `detect` and `retrieve`.
16. A node row has no `reads` member; an agent row has `inputHash` and `units`. "Queries are
    recorded as node reads" needs a member named on the `retrieve` row.
17. The row member list is fixed at record storage 12 (`Run/RecordRows.cs`). A `detector` member
    and new kind words make it storage 13 and change the provenance contract.
18. 31 says a value is model-derived when its producer is not `computed`, and applies "the rules
    for a model's output" to every such node; the phrase is in six places. `retrieved` and
    `detected` need that rule rewritten. Round on #1415 or #1416.
19. Nothing says whether a `detect` or `retrieve` call counts against `jobAgentCalls` (500) or has
    its own limit.
20. A retry message never quotes the reply (part 08 § 4). The `grounded` retry message that says
    "where the quote differs" must fit that.
21. The engine stamps `source` onto each `concept_list` concept before the format check (#1588): a
    case where the engine does write into a reply, and a `source` member whose meaning differs from
    `evidence.source`. Round on #1445.
22. New failure sentences need ids and a section in `docs/model-service-errors.md`, which the
    operator's `job-failed` alert links to.
23. In-package tests stub agent nodes, and a node with no stub is S07-008. `detect` and `retrieve`
    nodes need stub keys.
24. The diagram has a shape and third line per kind, and History orders sections by kind. Both need
    rows for the new kinds.

**Inputs and layout** (plan)

25. An input's header entry keeps `kind` (`image`, `ambient-note`, `document`, `transcript`) beside
    `origin`, with `extractor`, `pageCount`, `fileSha256`, `textSha256`, and `ocr.model` dated
    (`prebuilt-read/2024-11-30`). The extraction row starts from these and says what happens to
    `kind` and `extractor`.
26. A per-account gate on mean OCR confidence exists (`ocr.confidenceGate`, 80% by default), and a
    matching one for speech. #1438's plan accounts for it; confidence is logged today, not recorded.
27. More file kinds are accepted today than the kinds table names: HTML, TIFF, plain-text files and
    five audio formats (when speech-to-text is configured). The notes rule only on JPEG and PNG and
    say there is no audio input type. Needs a ruling when the slices are planned.
28. Extraction limits are constants or app settings, outside the header's ten.
29. Extraction runs at job start in code shared with 5 to 30; a converter branches by spec version
    there.
30. `constants.json` pins the Markdig bundle and the lock covers it; the PDF walker throws on a
    block it does not name. Adding grid tables changes all three.
31. `ConsultLinkSchemes` rewrites links of other schemes to text on both pipelines.
32. Create refuses an input it has no widget for (A12-006), and a document-only input makes a
    satellite say the workflow needs the web app.
33. Profile `signature` and `closing` are `markdown_block` (#1543 ruling 2): two more references
    for the `x-layout` migration. The descriptions of `markdown_block` and `markdown_inline` were
    rewritten in area 13.
34. The 1 MiB row ceiling (A09-002, #1536) bears on findings lists, retrieved replies and
    extracted text.

## Issues the build filed into Milestone 40

#1522, #1523, #1524, #1527, #1533, #1534, #1536, #1537, #1540, #1542, #1545, #1546, #1547, #1550,
#1552, #1553, #1554, #1578, #1582, #1589. Rulings also pointed work at #1416, #1443, #1450, #1483,
and the *As landed* note names #1422, #1473 and #1493.

One piece of work had no open issue: a ruling on #1508 left "the full live-model test suite" to
Milestone 40 under #1449, and #1449 closed as built in Milestone 39 (its offline tests). #1591 was
opened for it in this pass.

## Not checked

- `judgement.yaml` itself (model, reasoning effort): the agents submodule is not checked out here.
- Areas 14 to 20's issue threads line by line.
- Everything listed as unchecked in `producers.md` § Still to do.
