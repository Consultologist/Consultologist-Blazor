# specVersion 32 `detect` Implementation Plan (Milestone 40, area 08, second pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held `retrieve` and `detect` in one plan. It was read by an independent reviewer; its nineteen findings are applied, and the owner's rulings R503 to R525 are in place of the draft's open points. This plan itself, as split out, has not been read again. The section *Revisions* at the end lists what changed.

## Context

Area 08 is two pull requests, each with its own plan (`design-rulings.md`, R503):

| Order | Plan | Holds |
|---|---|---|
| 1 | `plan-15-retrieve.md` | everything the two kinds share, and `retrieve` |
| 2 | this plan | `detect` |

**This is the second of the two.** Its area id is not chosen (R384's note on factoryctl ids applies). It builds on the first alone, and the first needs nothing from it.

**`detect`:** a detector reads one text and returns findings, writing no text (`producers.md`, round 3; part 04 § 4). The first detector is Azure's Text Analytics for health, entry `health_text` (R10).

The first plan already built, by kind: the catalogue reader for a detector entry; `requires.detectors`; `detector` on every row; the count of a call and the 16 places; the failure set; the `on…` handling and the empty rule; the per-leaf form of `expect.reproducible`; the publish checks of a call node (`CallNodes`, with `CallKind`); the stubs. This plan adds `CallKind.Detect` to each, and everything that is the detector's own.

**No fixture gains a `detect` node in this area.** The four concept nodes are rewritten by hand in area 10 (`migration-round.md`, A14; R249). The rewriter gains no step here.

The build is run by factoryctl on its own branch into `m40-build`. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a 32 package may hold a `detect` node; publish checks it against its `detectors.json` entry and fixes the entry's version and the detector's model version; the run sends the text, in the request's body only, with the service's own logging turned off, and records what was asked by hash, what answered by name and version, and the findings, each with its place in the stored text and its sentence number; a detector that answers with another model version than the pinned one fails the node; and a 31 package raised to 32 behaves as before.

**Architecture:** the pieces are written and tested first and not called, then one task switches them on (R331, R332). Three small classes in the format library hold the rules that must not depend on a machine: `StoredOffsets` (from the service's unit to code points of the stored `\r\n` text), `SentenceNumbers` (R516's rule, in engine code, R510) and `HealthFindingsMap` (from the reply's raw JSON to `health_findings`). `HealthTextClient`, in the Api, makes the call and always hands back the reply's raw JSON, whichever transport the first step chooses (R507). The run host gains `DetectAsync`, and the orchestration one activity. The record keeps storage 13, changing in place (R362, R484). Tests call no service: every reply is a file in the repository.

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright. For the detector's client: `Azure.AI.TextAnalytics` (MIT, as its package states; **the newest stable version at build, pinned in `Directory.Packages.props` and listed in the pull request**), if Task 4's first step passes; otherwise `System.Net.Http`, as measured (R507). `Azure.Identity`, already in the solution, as the OCR client uses it (`Documents/AzureDocumentIntelligenceOcr.cs:141-148`).

**Spec:** `docs/customizable-workflow/m40/design-32/04-nodes-and-producers.md` §§ 2.5, 3.1, 3.3 to 3.5, 4, 10, 11 and 12; `01-files-and-members.md` §§ 1.2, 7.6 and 17.2; `08-record-and-patient-data.md` §§ 5.2, 5.3, 7.3, 7.5 and 8; `producers.md`, rounds 3, 5, 10 and 11 and the decisions of 2026-12-06; `design-rulings.md`, R10, R11, R73, R75, R105, R130, R160, R176 to R178, R196, R234, R277, R280, R488, R495, R505, R507 to R510, R516, R517, R521 to R524; `package-questions.md`, P20, P25.

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes; `tests/V31FrozenTests.cs` holds it. No file under `external/…/v31/` changes.
- **Shared code keeps 31's behaviour, with a test.** This plan changes no shared behaviour. It adds one activity name beside the others in `Jobs/ConsultGenerationState.cs`.
- **32 stays a preview**, admitted only through `WorkflowPackages__PreviewSpecVersions`.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.
- **Tests call no live service.** No test, script or build step sends a request to the Language service or any other outside host. The session has no access to it.
- **No secret, key or address of a deployment is in the repository.** The detector signs in with the app's managed identity and has no key setting (D10).
- **Fictional inputs only.** No patient data in a test, a fixture or a recording. **No vocabulary content in the repository:** in every recording a finding's `name` and every `links` id is invented (R505, R523).
- **Nothing from a job goes in an address** (R104). The text is in the request's body.
- **The service's own logging is off on every request:** `loggingOptOut` is written as `true` (R160, R507), and a test asserts it on the wire.
- **A text, a detected span, a finding and a reply's body are in no log line, no telemetry, no exception message and no failure reason** (R130; part 08 § 8). A log line holds the entry's name, a status, an error code, a count and a duration. A `reason` names a member and a rule, never a value. The text passes through Durable's history as an agent's prompt does at 31, and no further.
- **The engine follows no redirect** (R513).
- Commits are signed by the build user's key; nothing is merged, tagged, released or deployed by the session.

## What is built

### The `detect` node

It has the shared members of part 01 § 6 and no body (R4). Rows the first plan built by kind are marked.

| Member | `detect` | Ruling |
|---|---|---|
| `kind`, `producer` | `detect`, fixed `detected` | `producers.md`, round 3 |
| `using` | a name in `detectors.json`; required; holds no version (by kind, plan-15) | `producers.md`, rounds 10 and 11 |
| `format` | a catalogue format, and the one the entry names (by kind, plan-15) | part 04 § 3.1 |
| `with` | exactly the entry's `inputs`, which is the one argument `text`; a reference string or the literal `null` | R4, R73 |
| an argument that can be `null` | refused at publish, unless the node's own `if` guards it (by kind) | R114 |
| `onEmpty`, `onFailure`, `onInvalid` | as on a `retrieve` (by kind, plan-15) | R518 |
| `expect.reproducible` | the per-leaf form: an object naming `findings` and `relations`, each the author's `true` or `false`. A bare boolean is refused | R2; R517 |
| `dependsOn.model` | always `true`: a detector is a model. Publish refuses `false` | R11 |
| inside a function | refused at publish (by kind) | R256 |

### A detector entry (R73; part 01 § 17.2; R509, R524)

`detectors.json` is `{ version, current, detectors }`, keyed by name then by version (R71).

| Member | Type | Null | The `health_text` entry, version 1 |
|---|---|---|---|
| `title`, `description` | string | no | written by the builder, listed in the pull request |
| `service` | string | no | `azure_language_healthcare` |
| `apiVersion` | string | no | `2023-04-01`, the version measured |
| `model` | a `models.json` name | no | `health_text_model` |
| `inputs` | object keyed by argument, each `{ title, description, format }` | no | one argument, `text`, format `string` |
| `format` | a format, written as a node writes it | no | `health_findings` |
| `limits` | array of lines, at least one | no | the measured misses, from `docs/research/Findings-Detected-Producer.md`, and two lines of this plan: the language is English only (R521); an abbreviation with a full stop ends a sentence (R516) |
| `timeoutSeconds` | integer, 1 or more | yes | `300`, ruled after the job's time was measured (R887; D14) |
| `retry` | `{ error { attempts }, capacity { waitMinutes } }` | no | both `null`; a number is refused (R490, R514) |
| `maxCharacters` | integer, 1 or more | yes; `null` means the engine checks no size | `125000`, counted in code points of the text as sent (R509, R524) |

**A new model entry** in `models.json`: `health_text_model`, version 1, `identity { name, version: "2023-12-01" }`, `weights.open` `false`, and the hash, source, quantisation and software `null` (R75; part 04 § 3.5).

### The request (R104, R160, R507, R521; `scratch-detect/crlf_offsets.py`)

| Part | Value | Asserted on the wire by |
|---|---|---|
| route | `POST {address}/language/analyze-text/jobs?api-version=<entry's apiVersion>` | `TheRequest_NamesTheEntrysApiVersion` |
| the one document | `id` `1`, `language` `en`, `text` the stored text with every `\r\n` made `\n` (P20) | `TheText_IsSentWithLf_AndLanguageEn` |
| task | `kind` `Healthcare` | the same test |
| `modelVersion` | the model entry's `identity.version` | `TheRequest_NamesThePinnedModelVersion` |
| `loggingOptOut` | `true`, written out | `LoggingOptOut_IsOnEveryRequest` |
| `stringIndexType` | `Utf16CodeUnit`, the unit measured (D9) | `TheOffsetUnit_IsOnEveryRequest` |
| the client's own retries | off, as the OCR client sets them (`AzureDocumentIntelligenceOcr.cs:148-149`); the engine's `onFailure` is the only retry | `TheClient_RetriesNothingItself` |
| the reply | polled until `succeeded` or `failed`, or until `timeoutSeconds`; the raw JSON of the final answer is handed back | `ADetect_ReturnsTheRawBody` |

A poll is not a call. One `detect` is one call and one instance (R138, R140), and takes one of the 16 places (R511).

### `health_findings`, from the reply (R234; part 04 § 4.3)

| In the value | Type | From the reply | Rule |
|---|---|---|---|
| `findings[].span.offset`, `.length` | integers | `offset`, `length`, in UTF-16 units of the sent `\n` text | made code points of the sent text, then moved to the stored `\r\n` text: `offset` plus one for each line break before it, `length` plus one for each line break inside (D9; P20; part 04 § 4.4) |
| `findings[].span.text` | `plaintext` | none | exactly the stored characters from `offset` for `length`, never the reply's `text`. Where the reply's `text`, with its line ends made `\r\n`, is not those characters, the reply is invalid |
| `category` | one of 36 | `category` | the service's word in snake_case |
| `certainty` (5), `conditionality` (3), `association` (2), `temporality` (3) | closed lists | `assertion`, where present | snake_case; the default written where the service leaves one out: `positive`, `none`, `subject`, `current` |
| `codes` | `[{ system, code }]` | `links` | both plain strings as the service writes them; `[]` for none |
| `sentence_number` | integer, 1 or more | none | R516's rule, on the stored text, at `span.offset` (below) |
| `relations[].kind` | one of 21 | `relationType` | snake_case |
| `relations[].members[]` | `{ finding, role }` | `entities[]`, each `{ ref, role }` | `finding` is the 1-based position in `findings`: the reply's `ref` ends in the entity's 0-based position, plus one. `role` in snake_case. A `ref` that names no entity of the document is an invalid reply |
| not carried | | `name`, `confidenceScore` | R234 |

- **`findings` keep the reply's order,** which is the order of the document's `entities`. The engine does not sort them.
- **No member is `null`.** `codes` and `relations` may be `[]`.
- **A word outside the known lists is an invalid reply** (R234); the reason names the member, never the word.
- **`{ "findings": [], "relations": [] }` is empty** for `onEmpty`, by P32's rule (plan-15, D7).

### The offset rule (D9)

1. The reply's `offset` and `length` count UTF-16 code units of the text as sent.
2. `StoredOffsets.ToCodePoints(sentText, offset, length)` makes them code points of the sent text: a character outside the Basic Multilingual Plane is two units and one code point. A combining mark is one unit and one code point. An offset that falls inside a surrogate pair is an invalid reply.
3. `StoredOffsets.ToStored(storedText, offset, length)` moves them to the stored text: `offset` plus the count of `\r\n` that end before it, `length` plus the count of `\r\n` inside the span.
4. `span.offset` and `span.length` are code points of the stored text, where `\r\n` is two.

### The sentence rule, version 1 (R510, R516)

`SentenceNumbers.Version` is `1`, and `constants.json` holds it. `SentenceNumbers.Of(storedText, storedOffset)` takes an offset in code points of the stored text and returns an integer counted from 1.

1. **White space** is a space (U+0020), a tab (U+0009) and a line break (`\r\n`).
2. **A mark** is `.`, `!` or `?`. **A closing mark** is one of `"` `'` `)` `]` `}` `”` `’` `»`.
3. **A sentence ends** after a mark, and any closing marks right after it, when white space or the end of the text follows.
4. **A blank line also ends a sentence:** two line breaks with only spaces and tabs between them. A single line break does not.
5. **An end that follows another end with only white space between them does not count.** There is no empty sentence.
6. **The first sentence is number 1.** `Of` returns 1 plus the count of ends, by rules 3 to 5, that lie at or before the offset.
7. **A finding belongs to the sentence that holds its first character,** whatever it crosses.
8. **A known limit:** an abbreviation with a full stop, such as `Dr.`, ends a sentence.

| Text (`⏎` is one line break) | Sentences | Why |
|---|---|---|
| `No fever. Mild cough.` | 2 | rule 3 |
| `She said "stop." Then left.` | 2 | the closing mark stays with the first |
| `Dose 7.5 mg daily` | 1 | the full stop is not followed by white space |
| `Chest pain⏎since Monday.` | 1 | rule 4: one line break is a space |
| `Plan:⏎⏎Review in 4 weeks.` | 2 | rule 4: a blank line |
| `Stable.⏎⏎Review in 4 weeks.` | 2 | rule 5: the blank line after an end does not count again |
| `Really?! Yes.` | 2 | `?` is followed by `!`, not white space; `!` ends it |
| `Wait... then go.` | 2 | the last full stop of the three ends it |
| `Seen by Dr. Lunn today.` | 2 | rule 8, the known limit |
| `No fever.` and nothing after | 1 | the end of the text starts no sentence |

### Failures (part 04 §§ 4.5, 11.1)

The one closed set of plan-15 is used. `too_long` is added to it if 31's set lacks it (`V31/Run/ModelFailure.cs:46-50`).

| Kind | Cause on a `detect` | Tried again under `retry` |
|---|---|---|
| `capacity` | a 429 | yes |
| `server_error` | a 5xx; a reply that cannot be read as the service's; a polled job that ends `failed`; a final answer over 8 MiB (D18) | yes |
| `timeout` | a time-out or a 408; a job not done in `timeoutSeconds` | yes |
| `connection` | no connection | yes |
| `access` | 401 or 403 | no |
| `not_found` | 404 | no |
| `too_long` | the sent text holds more code points than `maxCharacters`; found before sending, so nothing is sent, nothing is split, and no call is counted | no (R509, R524; part 04 § 4.5) |
| `rejected` | any other 4xx; a job that succeeds with the document in its `errors` (D11) | no |
| `redirected` | any 3xx | no (R513) |

An **invalid reply** is not a failure kind: it fails the node at once, with one attempt, and the row's `invalid.reason` names a member and a rule. A reported model version other than the pinned one is an invalid reply (D12; R522).

### From publish to the record

| Step | What happens | Ruling |
|---|---|---|
| publish | resolves `using` in `detectors.json`; writes `requires.detectors` `{ name: version }`, `detect` in `requires.kinds`, and the detector's model in `requires.models` beside the agents'. Where the model's version is not the one this host runs, publish adds a note and still publishes | R277; R495 |
| a job's start | refused, naming what is missing and never a setting's value, where the host has no `Detectors__<name>__Address`, or one that is not an absolute `https` address with no user part; or where `Models__<model>__Version` is absent, malformed or not the pinned version | R226, R488, R512; P25 |
| the row | `kind`, `producer`, `detector { name, version }`, `service: null`, `model { name, version, identity, reported }`, `arguments [{ param, hash }]`, the value's hash, `retries`, `failure`, `invalid` | R176, R177, R178 |
| `model.reported` | the model version the reply names, recorded | R485 |
| kept | every hash, name and version, for life; the text and the findings, seven days | part 08 § 7.5 |

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | `detectors.json` is built here, in `external/consultologist-agents/agents/v32/`; its schema's shape was pushed by plan-15 and gains `maxCharacters` here. Until this plan's switch the file is absent and reads as an empty map (plan-15, D1). | R483, R509 |
| D2 | `CallKind` gains `Detect`. Every place plan-15 wrote by kind takes the new value: `CallNodes.Check`, `CallEstimates.CallsOf` (1), `PlanRunner.Calls.cs`, the stubs, the row. This plan lists each closed set it touches in Task 6. | plan-15, D2 and Task 6 |
| D3 | The run host gains `DetectAsync(DetectCall) : DetectOutcome`. `DetectCall(RowKey, DetectorName, DetectorVersion, StoredText)`. `DetectOutcome` is `Reply(RawJson, Reported)` or `Failed(ModelFailure, Status)`. The activity is `run-detect-node-v32`, a deployed contract, added to `FunctionRegistrationTests`. The mapper runs in the runner, on the raw JSON, so the offline harness and the activity share it. | the scaffold's D3 |
| D4 | **The client (R507).** Task 4's first step is a probe test of `Azure.AI.TextAnalytics` against a stub transport. It must show all of: the API version of the entry on the route; `modelVersion`; `loggingOptOut` `true`; `stringIndexType` `Utf16CodeUnit`; the library's own retries off; and access to the raw body of the final answer. If all six pass, the client uses the library. If one fails, the client is plain HTTP, as measured (`scratch-detect/crlf_offsets.py`), and the package is not added. The pull request says which, with the probe's result. `HealthTextClient`'s interface is the same either way. | R507 |
| D5 | The Language resource is in Canada East, where the trials ran, on a paid tier, until a page confirms the health feature for Canada Central. The owner confirms the tier and the region; the plan needs only the address in a setting. | R508 |
| D6 | `maxCharacters` is checked on the text as sent, counted in code points, before any request. Over it the node fails `too_long`. | R509, R524 |
| D7 | The language is `en`, fixed in the client and stated in the entry's `limits`. | R521 |
| D8 | The sentence rule is engine code, `SentenceNumbers`, with no library and no use of the machine's ICU. `SentenceNumbersTests.TheTable` holds the ten cases above, run also under `DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1` in the probe project of plan-09. | R510, R516 |
| D9 | **The offset unit is `Utf16CodeUnit`,** the one unit measured, written on every request and asserted. The engine converts to code points itself. Asking the service for code points was never tried, and is not relied on. | part 04 §§ 4.3, 4.4; `scratch-detect/crlf_offsets.py:7`; plan |
| D10 | The detector signs in as the OCR client does, with the app's managed identity, and has no key setting: a detector entry has no `keyHeader`. | R73, R230; `AzureDocumentIntelligenceOcr.cs:141-148` |
| D11 | A job that ends `succeeded` with the one document in its `errors` is `rejected`, final. The row keeps the error's code and never its message. | part 04 § 4.5; plan |
| D12 | **A reported model version other than the pinned one is an invalid reply:** the node fails at once, with one attempt, and `invalid.reason` names `modelVersion` and the rule, with neither version's text beyond the pinned one the entry already shows. `model.reported` is still recorded. | R522, R525 |
| D13 | **Invented content in a recording.** A finding's `name` is `Invented finding <n>`. A `links` id whose `dataSource` begins `SNOMEDCT` is `999` followed by digits, with a last digit that fails SNOMED's check digit (Verhoeff). An id of any other source is `INV` followed by digits. `RecordingsTests.EveryNameAndId_IsInvented` checks each rule. | R505, R523 |
| D14 | **`timeoutSeconds` is 300 (R887).** The job's time was measured in planning: 3 to 4 seconds for a note, 83 to 130 seconds at 125,000 characters (`detector-recordings/timeout.md`). `RecordingsTests.TheTimeout_IsRuled` reads the number that stands alone in backticks on that file's third line and fails if it is not the entry's: a **block**. | R505, R887 |
| D18 | **The detector's final answer is capped at 8 MiB (8,388,608 bytes),** read as a stream and stopped at the cap, as plan-15's D8 does at 1 MiB for a lookup; a larger answer is `server_error`. Each single request, a poll included, has 30 seconds (R520). Measured: 3.3 million bytes at 125,000 characters of fictional notes. `HealthTextClientTests.AnAnswerOverTheCap_IsAServerError_AndIsNotReadFurther`. | R520, R888 |
| D15 | New sentences are drafts until slice 6's review, each listed in the pull request: `dependsOn.model` `false` on a `detect`; the start's refusals for the detector's address and its model's version; one set of failure sentences naming the detector by its entry's `title`, `too_long` among them. | part 04 § 4.5; K44 |
| D16 | The Web draws a `detect` row with the node row it has, among the leaf rows (R515), and shows the detector with its version, and the model, where it shows an agent's. `NodeRow31.razor:73` calls a `detect` row "detected by a model", never "computed from model text". | R25, R515 |
| D17 | Two example packages are added: `tests/Fixtures/Packages32/findings-only/`, with one `detect` node, and `lookup-and-findings/`, with one node of each kind. Plan-15's `lookup-only/` is left as it is. | plan-15, D16 |

## Owner actions (not tasks)

1. **Before approval:** the planning agent's recordings and the measured time are in `docs/customizable-workflow/m40/detector-recordings/`, and the owner has ruled `timeoutSeconds` (R505). **Done 2026-12-27:** seven recordings, and R887 rules 300.
2. **Confirm the Language resource:** Canada East, on a paid tier (R508).
3. Approve the plan once it is on `main` and the first pull request of area 08 is merged: `sudo factoryctl add area m40 <id>`, then `sudo factoryctl add plan m40 <id> <this file's path>`. The id is not chosen.
4. After the merge, on dev: set `Detectors__health_text__Address` and `Models__health_text_model__Version` to `1`; give the app's identity the role the Language resource needs; deploy; delete dev's 32 records; publish `lookup-and-findings` and read one run.
5. **The live check,** on dev, by the owner, never in CI: `scripts/check-detector-v32.cs` sends one fictional note and compares the reply's member names, its `modelVersion` and the unit of its offsets with the recordings.

## Review Focus

1. **A text or a span in a log, an exception or Durable's history** → `HealthTextClientTests.NoLogLine_HoldsAMarkerWord_OnAnyPath` (Task 4); `DetectActivityTests.AFailure_CarriesNoMarkerWord_InItsExceptionOrItsOutput` (Task 6).
2. **The service's own logging left on** → `LoggingOptOut_IsOnEveryRequest` (Task 4).
3. **An offset off by a line break or by a wide character** → `StoredOffsetsTests`: `ASpanAfterTwoLineBreaks_IsTwoFurther`; `ASpanAcrossALineBreak_IsOneLonger`; `AnAstralCharacterBeforeALineBreak_CountsOnce`; `ACombiningSequence_CountsEachCodePoint`; and `HealthFindingsMapTests.SpanText_IsTheStoredCharacters` (Task 3).
4. **A sentence number that depends on the machine** → `SentenceNumbersTests.TheTable`, also under the invariant mode (D8; Task 3).
5. **Another model answering unnoticed** → `AReportedVersionOtherThanThePinned_FailsTheNode_AsInvalid` (Task 6).

---

### Task 1: Contracts and the recordings, pushed and not pinned

**Files (submodules, on their `m40-build`):**
- `external/consultologist-agents/agents/v32/`: `detectors.json`, `models.json` (the new entry), `formats/health_findings.json`, `formats/index.json`, `scripts/check-v32.py`
- `external/consultologist-package-format/v32/`: `schemas/detectors.schema.json` (`maxCharacters`), `node-detect.schema.json`, `formats/span.json`, `constants.json` (the kind `detect`, the producer `detected`, `too_long` if absent, the sentence rule's version, the 36 categories, the 21 relation kinds and the four assertion lists), `sentences.json` (D15), `scripts/check-v32.py`
- `external/consultologist-provenance/`: `provenance-record.md` (the row's `detector` and `model` on a `detect` row)
- Create: `tests/Fixtures/Catalogue32/detector/` — the recordings and lists, copied from the planning folder, with `.gitattributes` (`* -text`); `tests/V32Scaffold/RecordingsTests.cs`

- [ ] **Step 1:** Write the files. Run each repository's check script. Push; do not move a pin.
- [ ] **Step 2:** Copy the recordings in, byte for byte. Tests: `NoRecording_HoldsAHostAKeyOrACarriageReturn`; `EveryNameAndId_IsInvented` (D13); `TheTimeout_IsRuled` (D14); `EveryRecording_NamesThePinnedModelVersion_ButTheOneMadeToDiffer`. Full suite. Commit and push.

### Task 2: The entry's new member, and the node's own checks, not called

**Files:**
- Modify: `src/Consultologist.PackageFormat/V32/Catalogue/DetectorEntry.cs` (nothing new if plan-15 built `MaxCharacters`; else the member), `V32/CallNodes.cs` (`CallKind.Detect`), `V32/CallEstimates.cs`
- Create: `tests/V32Types/DetectNodeTests.cs`

- [ ] **Step 1:** Tests: `TheFirstDetectorEntry_Parses_WithTheValuesOfThePlan`; `MaxCharacters_Null_IsAllowed_AndZeroIsRefused`; one publish refusal for each row of the node table that is `detect`'s own: `dependsOn.model` `false`; a `with` that is not the one argument `text`; `expect.reproducible` that names a leaf other than `findings` and `relations`; `ADetect_IsOneCall`. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit.

### Task 3: Offsets, sentences and the map, not called

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/Detect/StoredOffsets.cs`, `SentenceNumbers.cs`, `HealthFindingsMap.cs`; `tests/V32Run/StoredOffsetsTests.cs`, `SentenceNumbersTests.cs`, `HealthFindingsMapTests.cs`
- Modify: `tests/LocaleProbe/` (plan-09's probe project: the sentence table under the invariant mode)

**Interfaces:**
- Produces: `StoredOffsets.ToCodePoints(string sentText, int utf16Offset, int utf16Length) : (int Offset, int Length)?` (`null` inside a surrogate pair); `StoredOffsets.ToStored(string storedText, int offset, int length) : (int Offset, int Length)`; `SentenceNumbers.Of(string storedText, int storedOffset) : int`, `SentenceNumbers.Version : int`; `HealthFindingsMap.Map(JsonNode reply, string storedText) : MapResult` (a value and the reported model version, or `Invalid(member, rule)`).

- [ ] **Step 1:** Tests: *Review Focus* 3 and 4; `AnOffsetInsideASurrogatePair_IsInvalid`; `EveryFinding_CarriesAllFourAssertions_WithTheDefaultsWrittenIn`; `EnumWords_AreSnakeCase` (`MedicationName` to `medication_name`, `neutralPossible` to `neutral_possible`); `AWordOutsideTheKnownLists_IsInvalid_NamingTheMemberNotTheWord`; `Codes_AreCopied_AndEmptyIsAnEmptyList`; `NameAndConfidence_AreNotCarried`; `ARelation_PointsAtFindingsByPosition_FromOne`; `ARefToNoEntity_IsInvalid`; `Findings_KeepTheRepliesOrder`; `ARepliesText_ThatIsNotTheStoredCharacters_IsInvalid`; `NoFinding_GivesTwoEmptyLists`; `TheMappedValue_FitsHealthFindings`, on every recording. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit.

### Task 4: The client and the start's checks, not called by a job

**Files:**
- Create: `src/Consultologist.Api/V32/Calls/HealthTextClient.cs`, `ServedDetectors.cs`; `tests/V32Engine/HealthTextClientProbeTests.cs`, `HealthTextClientTests.cs`, `ServedDetectorsTests.cs`
- Modify: `Directory.Packages.props` and `Consultologist.Api.csproj`, only if the probe passes (D4); a restore that warns of a downgrade is a **block**

**Interfaces:**
- Produces: `HealthTextClient.DetectAsync(DetectorEntry entry, ModelEntry model, string storedText, CancellationToken ct) : DetectResult` (`Reply(string RawJson, string? Reported)`, or `Failed(ModelFailure, int? Status)`); `ServedDetectors.Check(RunPlan plan) : IReadOnlyList<StartRefusal>`.

- [ ] **Step 1:** The probe (D4): six tests, one for each thing the library must show, against a stub transport. Record the result. If any fails, remove the package and take the plain HTTP path.
- [ ] **Step 2:** Tests, against a stub transport: every row of the request table; *Review Focus* 1 and 2; one test for each row of the failures table; `ATextOverMaxCharacters_IsTooLong_AndNothingIsSent`, counted in code points with an astral character at the edge; `AJobNotDoneInTime_IsATimeout`; `AnAnswerOverTheCap_IsAServerError_AndIsNotReadFurther` (D18); `AFailedJob_IsAServerError`; `ASucceededJob_WithTheDocumentInErrors_IsRejected_AndKeepsTheCodeOnly` (D11); `ARedirect_IsNotFollowed` on the registered handler, as plan-15's D9; for `ServedDetectors`, one test for each refusal, and `ARefusal_NeverShowsASettingsValue`. Run: fail.
- [ ] **Step 3:** Implement. Full suite. Commit.

### Task 5: The run's path for a `detect`, written and not wired

**Files:**
- Modify: `src/Consultologist.PackageFormat/V32/Run/PlanRunner.Calls.cs` (the `Detect` arm, reached by nothing until the kind is read); `Harness/OfflineStubs.cs`
- Create: `tests/V32Run/DetectPathTests.cs` (driving the arm directly, with a fake host)

- [ ] **Step 1:** Tests: `ADetect_SendsTheStoredText_AndMapsTheRawReply`; `TheLimitReached_SendsNothing`; `AReportedVersionOtherThanThePinned_IsInvalid_AndStillRecorded` (D12); `OnEmptyFail_OnNoFindings_FailsWithItsSentence`; `AStub_IsTheMappedValue_NotARawReply`. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit.

### Task 6: The switch

**Files:**
- Modify, reader and publish: `V32/SourceParser.Nodes.cs` (`LeafKinds`; the producer `detected`), `SourceShapes.cs`, `SourceTypes.Nodes.cs`, `SourceDerived.Flags.cs` and `SourceDerived.Graph.cs` (`StartsModel`: a `detect` always starts a model, R11), `ResolveCompiler.Entries.cs`, `ResolveCompiler.Requires.cs` (`KindOrder`; `requires.models` gains the detector's model), `RequiresCheck.cs`, `PublishNotes.cs` (R495's note), `Diagram/DiagramModel.Production.cs`, the three `Templates/SourceTemplates*.cs` places plan-15 lists
- Modify, the run: `V32/Run/PlanEntry.cs`, `RunPlan.cs`, `IRunHost.cs` (`DetectAsync`), `PlanRunner.cs` (dispatch), `RecordRows.cs` (`detector`, `model`); `Harness/OfflineHost.cs`
- Modify, the Api: `V32/EngineCapabilitiesFactory.cs` (`Kinds`), `V32JobStarter.cs` and `V32StartChecks.cs` (`ServedDetectors.Check`), `DurableRunHost.cs`; create `V32/RunDetectNodeV32Activity.cs`; `Jobs/ConsultGenerationState.cs` (the activity name only); `ApiServices.cs`
- Modify, tests: `tests/V32Run/FakeRunHost.cs`, `ComposingRunHost.cs`, `tests/V32Engine/AgentTurnActivityTests.cs`; `tests/FunctionRegistrationTests.cs`; `tests/V32ContractsTests.cs`; the three pins
- Create: `tests/V32Run/DetectRunTests.cs`, `tests/V32Engine/DetectActivityTests.cs`; `tests/Fixtures/Packages32/findings-only/`, `lookup-and-findings/` (D17)

- [ ] **Step 1:** Write the failing tests. *Review Focus* 1 and 5; `ADetect_CountsOneCall_HoweverOftenItIsPolled`; `ADetect_IsOneInstance_AndTakesOneOfThe16`; `TheRow_OfADetect_HoldsDetectorModelAndReported_AndServiceNull`; `TheText_IsNotOnTheRow`; `Requires_ListsTheKindTheDetectorAndItsModel`; `PublishAddsANote_WhereTheHostsModelDiffers_AndStillPublishes` (R495); `AJob_IsRefusedAtItsStart_ForEachMissingSetting`; `ADetectInsideALoop_RunsOnceForEachItem`; `ATestWithNoStub_FailsWithS07008`; `LookupAndFindings_RunsBothKinds_AndCountsThreeCalls`; `A31Package_RaisedTo32_HasNoNewKind_AndRunsAsBefore` over the 22 fixtures; the function name in `FunctionRegistrationTests`. Run: fail.
- [ ] **Step 2:** Move the pins. Wire the reader and publish; build. Wire the run, the host, the activity and the start's checks; build.
- [ ] **Step 3:** Regenerate goldens with `GOLDEN_UPDATE_V32=1` and read the diff. Expected: none on the 22 fixtures and their goldens, since plan-15 already wrote `detector: null` and `requires.detectors`. Any change there is a **block**.
- [ ] **Step 4:** Full suite. Commit and push.

### Task 7: The Web, the documents, the live check and the pull request

**Files:**
- Modify: `src/Consultologist.Web/Shared/History31/NodeRow31.razor` (lines 59, 73; D16); `tests/Consultologist.Web.E2E.Tests/Fixtures32.cs`, `History32E2ETests.cs`; `tests/Consultologist.Web.Tests/`
- Create: `scripts/check-detector-v32.cs` (*Owner actions* 5)
- Modify: `docs/customizable-workflow/engine-v32.md`, `package-format-v32/index.md`, `docs/CONFIGURATION.md` (the two settings)

- [ ] **Step 1:** Add to `Fixtures32` a job with a `detect` row and a `too_long` failure. Browser tests `ADetectRow_ShowsItsDetectorVersionAndModel` and `ADetectRow_SaysDetectedByAModel`, with render tests of each, and `A31Record_IsDrawnAsBefore`. Run: fail, then make the change.
- [ ] **Step 2:** Write the documents: the kind, the file, each setting, what is sent to which host and that the service's own logging is off (R160), the offset rule, the sentence rule with its table and its known limit, the language limit, and that no fixture uses the kind until area 10.
- [ ] **Step 3:** Full build and suite; `.github/scripts/run-e2e.sh`; each check script. Open the pull request with the runbook's body. Under *Decisions made during build*: the probe's result and the client chosen, the library's version if added, every title and sentence written.

---

## Not in this plan

- **Area 09:** `quoted`, `x-evidence`, the evidence list, `expect.reads` and step 41 (R480, R481).
- **Slice 3:** the row's `leaves`, and per-leaf `expect.reproducible` on the other kinds (R169, R517).
- **Area 10:** the four concept nodes rewritten with these kinds; the match rate and the calls those nodes make are measured there (part 04 § 6).
- **Area 11:** the list operations a rule needs over findings (`some`, `filter`, `first`), and the formatter.
- **Area 15:** the row's `limits` and `empty` (R514).
- **A later milestone:** either kind inside a function (R256); a language other than English (R521); attention readings as a second detector (#1585); the Editor's display of a detector's `limits` (Milestone 41).

## Verification (end to end)

1. The build, the suite and the browser suite are green on the pushed head; `V31FrozenTests` passes with its hash unchanged.
2. `scripts/check-workflow-package-v32.cs` on `findings-only` and `lookup-and-findings` exits 0; the offline run of each, with stubs, writes a row of each kind it holds.
3. `StoredOffsetsTests`, `SentenceNumbersTests`, `HealthFindingsMapTests`, `HealthTextClientTests` and `DetectActivityTests` pass; the sentence table also passed under the invariant mode.
4. The owner's, on dev, after *Owner actions* 4 and 5: `lookup-and-findings` is run on a fictional note; its record shows three calls, the detector and its model with the reported version, and no text or span outside the seven-day text.

## Not verified while planning (the builder reports, and stops where noted)

- `Azure.AI.TextAnalytics`: its newest stable version, its dependencies against the solution's `Azure.Core`, and the six things of D4. Task 4's first step decides.
- ~~That the service's offsets, asked for as `Utf16CodeUnit`, count a character outside the Basic Multilingual Plane as two.~~ **Shown 2026-12-27** by the recording `04-astral-and-combining`.
- ~~What the reply names its model version in, and that it names one on every answer.~~ **Shown 2026-12-27:** `tasks.items[0].results.modelVersion`, on all seven recordings, the one with the document in `errors` included.
- The unit of the service's own 125,000 limit (R524 rules the engine's count; the service's was not read).
- ~~What the service answers for a text of white space only.~~ **Shown 2026-12-27** by `06-white-space`: a succeeded job, no document, and the document in `errors` with `InvalidArgument` and the inner code `InvalidDocument`.
- Whether 31's failure set already holds `too_long`.
- Whether the 1 MiB ceiling on a row bears on a findings value of a long note (part 08 § 15.3).
- How the V32 code looks after plan-15; the lines cited are 31's.
- This plan, as split from the draft, has not been read by an independent reviewer.

## Revisions (2026-12-26, after the independent review)

| What | Change |
|---|---|
| The open points N3, N4, N5, N7, N8 | ruled: R505, R507, R508, R509, R510 |
| The split | this plan holds the detector's own; everything shared is plan-15's (R503) |
| The sentence rule | printed in full, as eight numbered rules and ten cases, version 1 (finding 5; R516) |
| Offsets | the unit set and asserted on every request; code points and the stored form worked out in the engine; tests for an astral character, a combining sequence and a span across `\r\n` (finding 6) |
| The request | `en` (R521), the client's own retries off, the raw body always handed back, a document in `errors`, a relation's `ref`, the findings' order (finding 14) |
| The model version | a reported version other than the pinned one fails the node (finding 15; R522) |
| Recordings | names and ids invented, with a rule a test checks; `timeoutSeconds` a placeholder that stops the builder (finding 16; R523) |
| `maxCharacters` | code points of the text as sent, with its null rule (finding 19; R509, R524) |
| R495 | the publish note covers a detector's model (finding 19) |
| The Web | a `detect` row is never called "computed from model text" (finding 11) |

## Revisions (2026-12-27, after the recordings were made)

| What | Change |
|---|---|
| The recordings | made: seven fictional texts in `detector-recordings/`, names and ids invented (R505, R523) |
| `timeoutSeconds` | 300 (R887); D14's test compares the entry with the planning file |
| The final answer's size | capped at 8 MiB, a new D18 (R888); R520's 30 seconds for each request is stated |
| Not verified while planning | three points are shown by the recordings and struck |
