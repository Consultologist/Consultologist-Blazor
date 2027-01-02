# specVersion 32 `detect` Implementation Plan (Milestone 40, area 08b: the second pull request of area 08)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held `retrieve` and `detect` in one plan. It was read by an independent reviewer; its nineteen findings are applied, and the owner's rulings R503 to R525 are in place of the draft's open points. This plan, as split out, was first read again by the fifth read (2027-01-02); its findings and the rulings R1018 to R1020 and R1027 are applied. The section *Revisions* at the end lists what changed.

## Context

Area 08 is two pull requests, each with its own plan (`design-rulings.md`, R503):

| Order | Plan | Holds |
|---|---|---|
| 1 | `plan-15-retrieve.md` | everything the two kinds share, and `retrieve` |
| 2 | this plan | `detect` |

**This is the second of the two.** Its area id is `08b` (R1012): area 08's own plan is `plan-15-retrieve.md`, and this is the second plan of the area. It builds on the first alone, and the first needs nothing from it.

**`detect`:** a detector reads one text and returns findings, writing no text (`producers.md`, round 3; part 04 § 4). The first detector is Azure's Text Analytics for health, entry `health_text` (R10).

The first plan already built, by kind: the catalogue reader for a detector entry; `requires.detectors`; `detector` on every row; the count of a call and the 16 places; the failure set; the `on…` handling and the empty rule; the per-leaf form of `expect.reproducible`; the publish checks of a call node (`CallNodes`, with `CallKind`); the stubs. This plan adds `CallKind.Detect` to each, and everything that is the detector's own.

**No fixture gains a `detect` node in this area.** The four concept nodes are rewritten by hand in area 10 (`migration-round.md`, A14; R249). The rewriter gains no step here.

The build is run by factoryctl as area `08b` of build `m40`, on branch `m40-area-08b`, into `m40-build`. The issue is titled `M40 build, area 08b: detect`. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a 32 package may hold a `detect` node; publish checks it against its `detectors.json` entry and fixes the entry's version and the detector's model version; the run sends the text, in the request's body only, with the service's own logging turned off, and records what was asked by hash, what answered by name and version, and the findings, each with its place in the stored text and its sentence number; a detector that answers with another model version than the pinned one fails the node; and a 31 package raised to 32 behaves as before.

**Architecture:** the pieces are written and tested first and not called, then one task switches them on (R331, R332). Three small classes in the format library hold the rules that must not depend on a machine: `StoredOffsets` (from the service's unit to code points of the stored `\r\n` text), `SentenceNumbers` (R516's rule, in engine code, R510) and `HealthFindingsMap` (from the reply's raw JSON to `health_findings`). `HealthTextClient`, in the Api, makes the call and always hands back the reply's raw JSON, whichever transport the first step chooses (R507). The run host gains `DetectAsync`, and the orchestration one activity. The record keeps storage 13, changing in place (R362, R484). Tests call no service: every reply is a file in the repository.

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright. For the detector's client: `Azure.AI.TextAnalytics` (MIT, as its package states; **the newest stable version at build, pinned in `Directory.Packages.props` and listed in the pull request**), if Task 4's first step passes; otherwise `System.Net.Http`, as measured (R507). `Azure.Identity`, already in the solution, as the OCR client uses it (`Documents/AzureDocumentIntelligenceOcr.cs:141-148`).

**Spec:** `docs/customizable-workflow/m40/design-32/04-nodes-and-producers.md` §§ 2.5, 3.1, 3.3 to 3.5, 4, 10, 11 and 12; `01-files-and-members.md` §§ 1.2, 7.6 and 17.2; `08-record-and-patient-data.md` §§ 5.2, 5.3, 7.3, 7.5 and 8; `producers.md`, rounds 3, 5, 10 and 11 and the decisions of 2026-12-06; `design-rulings.md`, R10, R11, R73, R75, R105, R130, R160, R176 to R178, R196, R234, R277, R280, R488, R495, R505, R507 to R510, R516, R517, R521 to R525, R887, R888, R1012, R1018 to R1020, R1027; `docs/customizable-workflow/m40/detector-lists.md`; `package-questions.md`, P20, P25.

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
- **A text, a detected span, a finding and a reply's body are in no log line, no telemetry, no exception message and no failure reason** (R130; part 08 § 8). A log line holds the entry's name, a status, an error code, a count and a duration. A `reason` names a member and a rule, never a value. The text and the reply pass through Durable's history as an agent's prompt and reply do at 31, and no further: the raw reply is the activity's output (D3), up to D18's cap.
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
| `title` | string, never `""` | no | written by the builder, listed in the pull request |
| `description` | array of lines | yes | `null` |
| `service` | string | no | `azure_language_healthcare` |
| `apiVersion` | string | no | `2023-04-01`, the version measured |
| `model` | a `models.json` name | no | `health_text_model` |
| `inputs` | object keyed by argument, each `{ title, description, format }` | no | one argument, `text`, format `string` |
| `format` | a format, written as a node writes it | no | `health_findings` |
| `limits` | array of lines, at least one | no | the measured misses, from `docs/research/Findings-Detected-Producer.md`, and two lines of this plan: the language is English only (R521); an abbreviation with a full stop ends a sentence (R516) |
| `timeoutSeconds` | integer, 1 or more | yes | `300`, ruled after the job's time was measured (R887; D14) |
| `retry` | `{ error { attempts }, capacity { waitMinutes } }` | no | both `null`; a number is refused (R490, R514) |
| `maxCharacters` | integer, 1 or more | yes; `null` means the engine checks no size | `125000`, counted in code points of the text as sent (R509, R524) |

**A new model entry** in `models.json`: `health_text_model`, version 1, `title` `Text Analytics for health`, `description` `null`, `identity { name: "text_analytics_for_health", version: "2023-12-01" }` (the name and the title are part 01 § 17.4's example of this entry; a hosted model's identity is declared, not verified), `weights.open` `false`, and the hash, source, quantisation and software `null` (R75; part 04 § 3.5).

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

### `health_findings`, from the reply (R234, as R1027 changes it; part 04 § 4.3)

| In the value | Type | From the reply | Rule |
|---|---|---|---|
| `findings[].span.offset`, `.length` | integers | `offset`, `length`, in UTF-16 units of the sent `\n` text | made code points of the sent text, then moved to the stored `\r\n` text: `offset` plus one for each line break before it, `length` plus one for each line break inside (D9; P20; part 04 § 4.4) |
| `findings[].span.text` | `plaintext` | none | exactly the stored characters from `offset` for `length`, never the reply's `text`. Where the reply's `text`, with its line ends made `\r\n`, is not those characters, the reply is invalid |
| `category` | a closed list of 36 (`detector-lists.md`) | `category` | the service's word in snake_case; a word not in the list is an invalid reply |
| `certainty` (5), `conditionality` (3), `association` (2), `temporality` (3) | closed lists (`detector-lists.md`) | `assertion`, where present | snake_case; a word not in its list is an invalid reply; the default written where the service leaves one out: `positive`, `none`, `subject`, `current` |
| `codes` | `[{ system, code }]` | `links` | both plain strings as the service writes them; `[]` for none |
| `sentence_number` | integer, 1 or more | none | R516's rule, on the stored text, at `span.offset` (below) |
| `relations[].kind` | a string, **open**: no list (R1027) | `relationType` | the service's word in snake_case, held to the id pattern `^[a-z][a-z0-9_]*$` and nothing more |
| `relations[].members[]` | `{ finding, role }` | `entities[]`, each `{ ref, role }` | `finding` is the 1-based position in `findings`: the reply's `ref` ends in the entity's 0-based position, plus one. `role` is a string, **open** as `kind` is (R1027): the service's word in snake_case, held to the id pattern and nothing more. A `ref` that names no entity of the document is an invalid reply |
| not carried | | `name`, `confidenceScore` | R234 |

- **`findings` keep the reply's order,** which is the order of the document's `entities`. The engine does not sort them.
- **No member is `null`.** `codes` and `relations` may be `[]`.
- **Two kinds of word** (R1018, R1027; D20). `category` and the four assertions are closed lists, copied from `detector-lists.md`: 36 categories and 5, 3, 2 and 3 assertion values. A word outside its list is an invalid reply (R234); the reason names the member, never the word. A relation's `kind` and a member's `role` are open: any word the service writes is kept, in snake_case. Only a `kind` or `role` that does not fit the id pattern once in snake_case is an invalid reply, named the same way. The engine holds no list of kinds or of roles, and no test or schema may hold one as a check: the 38 kinds and 17 roles in `detector-lists.md` are for an author's information.
- **Snake_case is one rule for every word:** an underscore is written before each upper-case ASCII letter that is not the word's first character, and the word is then made lower case. `SymptomOrSign` gives `symptom_or_sign`, `negativePossible` gives `negative_possible`, `BodySiteOfCondition` gives `body_site_of_condition`. Checked 2027-01-02: the rule gives every one of the 74 pairs of words in `detector-lists.md`.
- **In the format file** `category` and the four assertions are plain `enum`s, in the order of `detector-lists.md`. `kind` and `role` are `{ "type": "string" }` with a title: the dialect has no `pattern` keyword (part 01 § 14.1), so the id pattern is `HealthFindingsMap`'s check and not the file's.
- **`{ "findings": [], "relations": [] }` is empty** for `onEmpty`, by P32's rule (plan-15, D7).

### The offset rule (D9)

1. The reply's `offset` and `length` count UTF-16 code units of the text as sent.
2. `StoredOffsets.ToCodePoints(sentText, offset, length)` makes them code points of the sent text: a character outside the Basic Multilingual Plane is two units and one code point. A combining mark is one unit and one code point. An offset that falls inside a surrogate pair is an invalid reply.
3. `StoredOffsets.ToStored(storedText, offset, length)` moves them to the stored text: `offset` plus the count of `\r\n` that end before it, `length` plus the count of `\r\n` inside the span.
4. `span.offset` and `span.length` are code points of the stored text, where `\r\n` is two.

### The sentence rule, version 1 (R510, R516)

`SentenceNumbers.Version` is `1`, and `constants.json` holds it as the new member `sentenceRule`. `SentenceNumbers.Of(storedText, storedOffset)` takes an offset in code points of the stored text and returns an integer counted from 1.

1. **White space** is a space (U+0020), a tab (U+0009) and a line break (`\r\n`).
2. **A mark** is `.`, `!` or `?`. **A closing mark** is one of `"` `'` `)` `]` `}` `”` `’` `»`.
3. **A sentence ends** after a mark, and any closing marks right after it, when white space or the end of the text follows.
4. **A blank line also ends a sentence:** two line breaks with only spaces and tabs between them. A single line break does not.
5. **An end that follows another end with only white space between them does not count,** nor does an end with only white space before it from the start of the text. There is no empty sentence.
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
| `⏎⏎No fever.` | 1 | rule 5: only white space stands before the blank line's end |

### Failures (part 04 §§ 4.5, 11.1)

The one closed set of plan-15 is used. **This plan adds no word to it and respells none.** 31's set already holds the kind for a text that is too long, spelled `too-long` (`ModelFailureKinds.TooLong`, `V31/Run/ModelFailure.cs:34, 46-50`), and V32's copy holds it so at this plan's build. The kinds below are written as the code has them then, hyphenated; `plan-30` respells the set in snake_case (R195). A builder who does not find `too_long` in the code must not add it beside `too-long`.

| Kind | Cause on a `detect` | Tried again under `retry` |
|---|---|---|
| `capacity` | a 429 | yes |
| `server-error` | a 5xx; a reply that cannot be read as the service's; a polled job that ends `failed`; a final answer over 8 MiB (D18) | yes |
| `timeout` | a time-out or a 408; a job not done in `timeoutSeconds` | yes |
| `connection` | no connection | yes |
| `access` | 401 or 403 | no |
| `not-found` | 404 | no |
| `too-long` | the sent text holds more code points than `maxCharacters`; found before sending, so nothing is sent, nothing is split, and no call is counted | no (R509, R524; part 04 § 4.5) |
| `rejected` | any other 4xx; a job that succeeds with the document in its `errors` (D11) | no |
| `redirected` | any 3xx | no (R513) |

An **invalid reply** is not a failure kind: it fails the node at once, with one attempt, and the row's `invalid.reason` names a member and a rule. A reported model version other than the pinned one is an invalid reply (D12; R522).

**A text of white space only is neither a failure nor an invalid reply** (R1019; D19): nothing is sent, and the node's value is `{ "findings": [], "relations": [] }`, which `onEmpty` then handles.

**The failure sentences** are drafts for slice 6's review, ruled 2027-01-02 (R1084, R1085), and the builder builds these words. They are the one set `plan-15-retrieve.md` builds for a `retrieve`, with one more, for `too-long`, which is said of a detector only. Each is modelled on 31's sentence for an agent step, which 32 keeps for an agent step. `<Detector or service title>` is the placeholder's name in the ruling; on a `detect` it is filled with the detector entry's `title`.

| Kind | The sentence | Modelled on | Ruling |
|---|---|---|---|
| `capacity` | "<Detector or service title> stayed busy for <n> minutes. Run the workflow again later." | S09-010 | R1084 |
| `timeout`, `server-error`, `connection` | "<Detector or service title> <timed out \| returned an error \| couldn't be reached> <n> times in a row. Run the workflow again later." The three choices are the three kinds, in that order: `timeout` says "timed out", `server-error` "returned an error", `connection` "couldn't be reached" | S09-011 | R1084 |
| `access` | "<Detector or service title> refused this engine's access. Tell the operator." | S09-020 | R1084 |
| `not-found` | "<Detector or service title> couldn't find something this workflow needs. Tell the operator." | S09-021 | R1084 |
| `too-long` | "This step's text is too long for <Detector or service title>. Shorten the inputs and run the workflow again." | S09-023 | R1084 |
| `rejected` | "<Detector or service title> rejected this step's request. Tell the operator." | S09-024 | R1084 |
| `redirected` | "<Detector or service title> answered this step's request with a redirect, which this engine does not follow. Tell the operator." | none: the kind is plan-15's | R1085 |

**A node whose `onFailure` is `fail` fails on its first failure,** with nothing waited for and nothing tried again, so the two sentences above that speak of minutes and of times in a row take a short form there, drafts ruled 2027-01-02 (R1105): for `capacity`, "<Detector or service title> is busy. Run the workflow again later."; for `timeout`, `server-error` and `connection`, "<Detector or service title> <timed out | returned an error | couldn't be reached>. Run the workflow again later." The other kinds' sentences are the same on a first failure.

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
| D3 | The run host gains `DetectAsync(DetectCall) : DetectOutcome`. `DetectCall(RowKey, DetectorName, DetectorVersion, StoredText)`. `DetectOutcome` is `Reply(RawJson, Reported)` or `Failed(ModelFailure)`: `ModelFailure(string Kind, int? Status)` already holds the status (as plan-15's D5). The activity is `run-detect-node-v32`, a deployed contract, added to `FunctionRegistrationTests`. The mapper runs in the runner, on the raw JSON, so the offline harness and the activity share it. | the scaffold's D3 |
| D4 | **The client (R507).** Task 4's first step is a probe test of `Azure.AI.TextAnalytics` against a stub transport. It must show all of: the API version of the entry on the route; `modelVersion`; `loggingOptOut` `true`; `stringIndexType` `Utf16CodeUnit`; the library's own retries off; and access to the raw body of the final answer. If all six pass, the client uses the library. If one fails, the client is plain HTTP, as measured (`scratch-detect/crlf_offsets.py`), and the package is not added. The pull request says which, with the probe's result. `HealthTextClient`'s interface is the same either way. | R507 |
| D5 | The Language resource is in Canada East, where the trials ran, on a paid tier, until a page confirms the health feature for Canada Central. The owner confirms the tier and the region; the plan needs only the address in a setting. | R508 |
| D6 | `maxCharacters` is checked on the text as sent, counted in code points, before any request. Over it the node fails `too-long`. The check is the runner's, in the `Detect` arm of `PlanRunner.Calls.cs`, before the count and before the host is called, after D19's blank check (R1045); the runner needs the detector entry's `maxCharacters` for it, which `DetectCall` does not carry as this plan first gave it: the builder hands it to the runner with the node's plan entry and says in the pull request where it is read. `HealthTextClient` keeps the same check as a guard (Task 4). | R509, R524 |
| D7 | The language is `en`, fixed in the client and stated in the entry's `limits`. | R521 |
| D8 | The sentence rule is engine code, `SentenceNumbers`, with no library and no use of the machine's ICU. `SentenceNumbersTests.TheTable` holds the eleven cases above, run also under `DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1` in the probe project of plan-09. | R510, R516 |
| D9 | **The offset unit is `Utf16CodeUnit`,** the one unit measured, written on every request and asserted. The engine converts to code points itself. Asking the service for code points was never tried, and is not relied on. | part 04 §§ 4.3, 4.4; `scratch-detect/crlf_offsets.py:7`; plan |
| D10 | The detector signs in as the OCR client does, with the app's managed identity, and has no key setting: a detector entry has no `keyHeader`. | R73, R230; `AzureDocumentIntelligenceOcr.cs:141-148` |
| D11 | A job that ends `succeeded` with the one document in its `errors` is `rejected`, final. The row keeps the error's code and never its message. **A text of white space only no longer reaches this rule** (R1019; D19): it is never sent. The rule stays for any other document the service puts in `errors`, and the recording `06-white-space` stays as the one example of that answer's shape. | part 04 § 4.5; R1019 |
| D12 | **A reported model version other than the pinned one is an invalid reply:** the node fails at once, with one attempt, and `invalid.reason` names `modelVersion` and the rule, with neither version's text beyond the pinned one the entry already shows. `model.reported` is still recorded. | R522, R525 |
| D13 | **Invented content in a recording.** A finding's `name` is `Invented finding <n>`. A `links` id whose `dataSource` begins `SNOMEDCT` is `999` followed by digits, with a last digit that fails SNOMED's check digit (Verhoeff). An id of any other source is `INV` followed by digits. `RecordingsTests.EveryNameAndId_IsInvented` checks each rule. | R505, R523 |
| D14 | **`timeoutSeconds` is 300 (R887).** The job's time was measured in planning: 3 to 4 seconds for a note, 83 to 130 seconds at 125,000 characters (`detector-recordings/timeout.md`). `RecordingsTests.TheTimeout_IsRuled` reads the number that stands alone in backticks on that file's third line and fails if it is not the entry's: a **block**. | R505, R887 |
| D18 | **The detector's final answer is capped at 8 MiB (8,388,608 bytes),** read as a stream and stopped at the cap, as plan-15's D8 does at 1 MiB for a lookup; a larger answer is `server-error`. Each single request, a poll included, has 30 seconds (R520). Measured: 3.3 million bytes at 125,000 characters of fictional notes. `HealthTextClientTests.AnAnswerOverTheCap_IsAServerError_AndIsNotReadFurther`. | R520, R888 |
| D15 | New sentences are drafts until slice 6's review, each listed in the pull request: `dependsOn.model` `false` on a `detect`; the start's refusals for the detector's address and its model's version; one set of failure sentences naming the detector by its entry's `title`, the one for `too-long` among them. **Two of these have a draft ruled 2027-01-02, which the builder builds in place of words of its own.** (1) The refusal where `Models__<model>__Version` names another version than the one pinned is plan-13's sentence (its D9; R1071), whichever start check gives it: "This workflow (<package>@<version>) was published for another version of <model title> than this engine runs. Run it again; if it is refused again, tell the operator." `<model title>` is the pinned model entry's `title`, which for `health_text_model` is `Text Analytics for health`. (2) The failure sentences (R1084, R1085): the table under *Failures*. No ruling words the refusals for the detector's address, or for a model's setting that is absent or malformed: those stay the builder's. | part 04 § 4.5; K44; R1071, R1084, R1085 |
| D16 | The Web draws a `detect` row with the node row it has, among the leaf rows (R515), and shows the detector with its version, and the model, where it shows an agent's. `NodeRow31.razor:73` calls a `detect` row "detected by a model", never "computed from model text". | R25, R515 |
| D17 | Two example packages are added: `tests/Fixtures/Packages32/findings-only/`, with one `detect` node, and `lookup-and-findings/`, with one node of each kind. Neither holds an agent node. Plan-15's `lookup-only/` is left as it is. | plan-15, D16 |
| D19 | **A text of white space only is not sent** (R1019). Where the argument's text is empty, or every character of it is white space (the engine's rule for a blank text, part 04 § 10.3; at 31 `string.IsNullOrWhiteSpace`), the node's value is `{ "findings": [], "relations": [] }`. It is found before sending, as `too-long` is: no request is made and no call is counted. The check is the runner's, in the `Detect` arm of `PlanRunner.Calls.cs`, before the count and before the host is called, so the activity does not run and the offline harness gives the same value. The value then goes the way of any value: it is empty by P32's rule, so `onEmpty` `accept` keeps it and `fail` fails the node with its sentence. The row is a `detect` row as any other, with `detector` and `model`, `model.reported` `null` since nothing answered, `retries` 0, and no `failure` or `invalid`. | R1019 |
| D20 | **The lists are copied, not written** (R1018, R1027). The closed lists of `health_findings` (36 categories; the four assertions with 5, 3, 2 and 3 values) are copied from `docs/customizable-workflow/m40/detector-lists.md`, in its spelling and its order, into `formats/health_findings.json` as `enum`s and into `HealthFindingsMap`. They are in no other file: `constants.json` gains no list. A relation's `kind` and a member's `role` have no list anywhere. The session reads no page of the service's and calls nothing to check a list; a word it thinks is missing is reported, not added. | R1018, R1027 |
| D21 | **The stored row of a long note is measured** (R1020). The fifth read measured about 31 bytes of mapped value for each character (`01-clinic-note`: 1,550 characters, about 48,800 bytes), so a value passes 1 MiB near 33,000 characters, under `maxCharacters`. Task 6 builds a fictional text of 60,000 code points, maps its reply, and stores the `detect` row the way a job does. If the job would fail, that is a **block**, reported with the row's measured size. The builder does not lower `maxCharacters` and does not change how a row is stored. | R1020; R888 |

## Owner actions (not tasks)

1. **Before approval:** the planning agent's recordings and the measured time are in `docs/customizable-workflow/m40/detector-recordings/`, and the owner has ruled `timeoutSeconds` (R505). **Done 2026-12-27:** seven recordings, and R887 rules 300.
2. **Confirm the Language resource:** Canada East, on a paid tier (R508).
3. Approve the plan once it is on `main` and the first pull request of area 08 is merged: `sudo factoryctl add area m40 08b`, then `sudo factoryctl add plan m40 08b <this file's path>` (R1012). The id is this plan's own: `add plan` on `08` would replace plan-15's pin. The area's issue is titled `M40 build, area 08b: detect`.
4. After the merge, on dev: set `Detectors__health_text__Address` and `Models__health_text_model__Version` to `1`; give the app's identity the role the Language resource needs; deploy; delete dev's 32 records; publish `lookup-and-findings` and read one run.
5. **The live check,** on dev, by the owner, never in CI: `scripts/check-detector-v32.cs` sends one fictional note and compares the reply's member names, its `modelVersion` and the unit of its offsets with the recordings.

## Review Focus

1. **A text or a span in a log, an exception or Durable's history** → `HealthTextClientTests.NoLogLine_HoldsAMarkerWord_OnAnyPath` (Task 4); `DetectActivityTests.AFailure_CarriesNoMarkerWord_InItsExceptionOrItsOutput` (Task 6).
2. **The service's own logging left on** → `LoggingOptOut_IsOnEveryRequest` (Task 4).
3. **An offset off by a line break or by a wide character** → `StoredOffsetsTests`: `ASpanAfterTwoLineBreaks_IsTwoFurther`; `ASpanAcrossALineBreak_IsOneLonger`; `AnAstralCharacterBeforeALineBreak_CountsOnce`; `ACombiningSequence_CountsEachCodePoint`; and `HealthFindingsMapTests.SpanText_IsTheStoredCharacters` (Task 3).
4. **A sentence number that depends on the machine** → `SentenceNumbersTests.TheTable`, also under the invariant mode (D8; Task 3).
5. **Another model answering unnoticed** → `AReportedVersionOtherThanThePinned_FailsTheNode_AsInvalid` (Task 6).
6. **A list of relation kinds or roles held as a check, so that a new word fails a job** → `AKindOrRoleNeverSeen_IsKept_InSnakeCase` (Task 3; R1027).
7. **A blank text sent, or a job ended by one** → `ATextOfWhiteSpaceOnly_IsNotSent_AndGivesEmptyFindingsAndRelations` (Task 5; R1019).

---

### Task 1: Contracts and the recordings, pushed and not pinned

**Files (submodules, on their `m40-build`):**
- `external/consultologist-agents/agents/v32/`: `detectors.json`, `models.json` (the new entry), `formats/health_findings.json` (the five `enum`s copied from `detector-lists.md`; `kind` and `role` plain strings: D20), `formats/index.json`, `scripts/check-v32.py`
- `external/consultologist-package-format/v32/`: `schemas/detectors.schema.json` (`maxCharacters`), `node-detect.schema.json`, `formats/span.json`, `constants.json` (the kind `detect` in `kinds`, the producer `detected` in `producers`, and the new member `sentenceRule`, the integer `1`; no failure kind and no list: D20), `sentences.json` (D15), `scripts/check-v32.py`
- `external/consultologist-provenance/`: `provenance-record.md` (the row's `detector` and `model` on a `detect` row)
- Create: `tests/Fixtures/Catalogue32/detector/` — the recordings, their texts, `README.md` and `timeout.md` from `docs/customizable-workflow/m40/detector-recordings/`, and `detector-lists.md` from `docs/customizable-workflow/m40/`, each copied byte for byte, with `.gitattributes` (`* -text`); `tests/V32Scaffold/RecordingsTests.cs`

- [ ] **Step 1:** Write the files. Run each repository's check script. Push; do not move a pin.
- [ ] **Step 2:** Copy the recordings in, byte for byte. Tests: `NoRecording_HoldsAHostAKeyOrACarriageReturn`; `EveryNameAndId_IsInvented` (D13); `TheTimeout_IsRuled` (D14); `EveryRecording_NamesThePinnedModelVersion_ButTheOneMadeToDiffer`; `TheClosedLists_AreTheListsFilesWords`: the `enum` of `category` and of each assertion in `formats/health_findings.json` is, for `category`, the first column of its table and, for each assertion, the words of the second column of its row in the copied `detector-lists.md`, word for word and in order, 36 and 5, 3, 2 and 3; `KindAndRole_HaveNoEnum` on the same file (R1027). Full suite. Commit and push.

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

- [ ] **Step 1:** Tests: *Review Focus* 3 and 4; `AnOffsetInsideASurrogatePair_IsInvalid`; `EveryFinding_CarriesAllFourAssertions_WithTheDefaultsWrittenIn`; `EnumWords_AreSnakeCase` (`MedicationName` to `medication_name`, `neutralPossible` to `neutral_possible`); `ACategoryOrAssertionOutsideItsList_IsInvalid_NamingTheMemberNotTheWord`, one row for each of the five members; `AKindOrRoleNeverSeen_IsKept_InSnakeCase` (an invented `relationType` `InventedLinkOfThing` gives `invented_link_of_thing`, and an invented role the same way; R1027); `AKindOrRoleThatDoesNotFitTheIdPattern_IsInvalid` (a word with a space, and one that begins with a digit); `EveryCategoryOfTheList_Maps`, over the 36 service's words of `detector-lists.md`; `Codes_AreCopied_AndEmptyIsAnEmptyList`; `NameAndConfidence_AreNotCarried`; `ARelation_PointsAtFindingsByPosition_FromOne`; `ARefToNoEntity_IsInvalid`; `Findings_KeepTheRepliesOrder`; `ARepliesText_ThatIsNotTheStoredCharacters_IsInvalid`; `NoFinding_GivesTwoEmptyLists`; `TheMappedValue_FitsHealthFindings`, on every recording. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit.

### Task 4: The client and the start's checks, not called by a job

**Files:**
- Create: `src/Consultologist.Api/V32/Calls/HealthTextClient.cs`, `ServedDetectors.cs`; `tests/V32Engine/HealthTextClientProbeTests.cs`, `HealthTextClientTests.cs`, `ServedDetectorsTests.cs`
- Modify: `Directory.Packages.props` and `Consultologist.Api.csproj`, only if the probe passes (D4); a restore that warns of a downgrade is a **block**

**Interfaces:**
- Produces: `HealthTextClient.DetectAsync(DetectorEntry entry, ModelEntry model, string storedText, CancellationToken ct) : DetectResult` (`Reply(string RawJson, string? Reported)`, or `Failed(ModelFailure)`, whose `Status` is the failure's own); `ServedDetectors.Check(RunPlan plan) : IReadOnlyList<StartRefusal>`.
- Consumes: `StartRefusal`, which `plan-13` defines (its Task 3, in `Api/V32/V32StartChecks.cs`) and plan-15's `ServedServices.Check` already returns. This plan does not define it again.

- [ ] **Step 1:** The probe (D4): six tests, one for each thing the library must show, against a stub transport. Record the result. If any fails, remove the package and take the plain HTTP path.
- [ ] **Step 2:** Tests, against a stub transport: every row of the request table; *Review Focus* 1 and 2; one test for each row of the failures table; `ATextOverMaxCharacters_IsTooLong_AndNothingIsSent`, counted in code points with an astral character at the edge; `AJobNotDoneInTime_IsATimeout`; `AnAnswerOverTheCap_IsAServerError_AndIsNotReadFurther` (D18); `AFailedJob_IsAServerError`; `ASucceededJob_WithTheDocumentInErrors_IsRejected_AndKeepsTheCodeOnly` (D11); `ARedirect_IsNotFollowed` on the registered handler, as plan-15's D9; for `ServedDetectors`, one test for each refusal, and `ARefusal_NeverShowsASettingsValue`. Run: fail.
- [ ] **Step 3:** Implement. Full suite. Commit.

### Task 5: The run's path for a `detect`, written and not wired

**Files:**
- Modify: `src/Consultologist.PackageFormat/V32/Run/PlanRunner.Calls.cs` (the `Detect` arm, reached by nothing until the kind is read); `Harness/OfflineStubs.cs`
- Create: `tests/V32Run/DetectPathTests.cs` (driving the arm directly, with a fake host)

- [ ] **Step 1:** Tests: `ADetect_SendsTheStoredText_AndMapsTheRawReply`; `TheLimitReached_SendsNothing`; `ATextOverMaxCharacters_CountsNoCall_AndTheHostIsNotCalled` (D6, R1045); `AReportedVersionOtherThanThePinned_IsInvalid_AndStillRecorded` (D12); `OnEmptyFail_OnNoFindings_FailsWithItsSentence`; `AStub_IsTheMappedValue_NotARawReply`; for D19 (R1019): `ATextOfWhiteSpaceOnly_IsNotSent_AndGivesEmptyFindingsAndRelations`, with one row each for an empty text, spaces, tabs and line breaks (`\r\n`), each asserting that the fake host received no call and that no call was counted; `ABlankText_WithOnEmptyAccept_KeepsTheEmptyValue`; `ABlankText_WithOnEmptyFail_FailsWithItsSentence`; `ATextWithOneLetterAmongWhiteSpace_IsSent`. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit.

### Task 6: The switch

**Files:**
- Modify, reader and publish: `V32/SourceParser.Nodes.cs` (`LeafKinds`; the producer `detected`), `SourceShapes.cs`, `SourceTypes.Nodes.cs`, `SourceDerived.Flags.cs` and `SourceDerived.Graph.cs` (`StartsModel`: a `detect` always starts a model, R11), `ResolveCompiler.Entries.cs`, `ResolveCompiler.Requires.cs` (`KindOrder`; `requires.models` gains the detector's model), `RequiresCheck.cs`, `PublishNotes.cs` (R495's note), `Diagram/DiagramModel.Production.cs`, the three `Templates/SourceTemplates*.cs` places plan-15 lists
- Modify, the run: `V32/Run/PlanEntry.cs`, `RunPlan.cs`, `IRunHost.cs` (`DetectAsync`), `PlanRunner.cs` (dispatch), `RecordRows.cs` (`detector`, `model`); `Harness/OfflineHost.cs`
- Modify, the Api: `V32/EngineCapabilitiesFactory.cs` (`Kinds`), `V32JobStarter.cs` and `V32StartChecks.cs` (`ServedDetectors.Check`), `DurableRunHost.cs`; create `V32/RunDetectNodeV32Activity.cs`; `Jobs/ConsultGenerationState.cs` (the activity name only); `ApiServices.cs`
- Modify, tests: `tests/V32Run/FakeRunHost.cs`, `ComposingRunHost.cs`, `tests/V32Engine/AgentTurnActivityTests.cs`; `tests/FunctionRegistrationTests.cs`; `tests/V32ContractsTests.cs`; the three pins
- Create: `tests/V32Run/DetectRunTests.cs`, `tests/V32Engine/DetectActivityTests.cs`, `DetectRowSizeTests.cs`; `tests/Fixtures/Packages32/findings-only/`, `lookup-and-findings/` (D17)

- [ ] **Step 1:** Write the failing tests. *Review Focus* 1 and 5; `ADetect_CountsOneCall_HoweverOftenItIsPolled`; `ADetect_IsOneInstance_AndTakesOneOfThe16`; `TheRow_OfADetect_HoldsDetectorModelAndReported_AndServiceNull`; `TheText_IsNotOnTheRow`; `TheRow_OfABlankText_HasReportedNull_AndNoFailure` (D19); `DetectRowSizeTests.A60000CharacterNote_StoresItsRow_AndTheJobDoesNotFail` (D21, below); `Requires_ListsTheKindTheDetectorAndItsModel`; `PublishAddsANote_WhereTheHostsModelDiffers_AndStillPublishes` (R495); `AJob_IsRefusedAtItsStart_ForEachMissingSetting`; `AJob_WhoseDetectorsModelTheHostServesAtAnotherVersion_IsRefused_WithTheRuledSentence`, naming the package, its version and the model entry's `title` (D15; R1071); `ADetectInsideALoop_RunsOnceForEachItem`; `ATestWithNoStub_FailsWithS07008`; `LookupAndFindings_RunsBothKinds_AndCountsThreeCalls`; `A31Package_RaisedTo32_HasNoNewKind_AndRunsAsBefore` over the 22 fixtures; the function name in `FunctionRegistrationTests`. One test for each row of the sentence table under *Failures*, asserting the ruled words with the detector's `title` in the placeholder's place (R1084, R1085). Run: fail.
- [ ] **Step 2:** Move the pins. Wire the reader and publish; build. Wire the run, the host, the activity and the start's checks; build.
- [ ] **Step 2a: the long note's row (D21; R1020).** `A60000CharacterNote_StoresItsRow_AndTheJobDoesNotFail` builds its text in the test: the text of `01-clinic-note.txt` repeated, each copy on a new line, until the text holds at least 60,000 code points. It builds the reply the same way: the recording's entities and relations once for each copy, each `offset` moved by the length of what stands before its copy and each `ref` moved to its copy's entities. It maps the reply with `HealthFindingsMap`, then writes the `detect` row through the V32 recorder, through the real `TableRecordRowStore` the V32 recorder uses (`Api/V31/RecordRowStore.cs`, copied to V32), over a substitute `IRecordTable`: the size rule is `TableRecordRowStore.ToEntity`, which a substitute `IRecordRowStore` would never run. A row too large is reported by the path that raises 31's `RecordRowTooLargeException` (`Api/V31/StoredRunRecorder.cs:139`; the job then fails with A09-002, `ConsultGenerationOrchestratorV31.cs:190-197`). It passes when the row is stored and nothing is thrown. The pull request states the row's measured length and the value's. If it throws, stop: a **block**, reported with both numbers. Do not lower `maxCharacters`, shorten the test's text or change how a row is stored.
- [ ] **Step 3:** Regenerate goldens with `GOLDEN_UPDATE_V32=1` and read the diff. Expected: none on the 22 fixtures and their goldens, since plan-15 already wrote `detector: null` and `requires.detectors`. Any change there is a **block**.
- [ ] **Step 4:** Full suite. Commit and push.

### Task 7: The Web, the documents, the live check and the pull request

**Files:**
- Modify: `src/Consultologist.Web/Shared/History31/NodeRow31.razor` (lines 59, 73; D16); `tests/Consultologist.Web.E2E.Tests/Fixtures32.cs`, `History32E2ETests.cs`; `tests/Consultologist.Web.Tests/`
- Create: `scripts/check-detector-v32.cs` (*Owner actions* 5)
- Modify: `docs/customizable-workflow/engine-v32.md`, `package-format-v32/index.md`, `docs/CONFIGURATION.md` (the two settings)

- [ ] **Step 1:** Add to `Fixtures32` a job with a `detect` row and a failure of the kind as the engine writes it at this build, `too-long` (not `too_long`: `plan-30` respells it). Browser tests `ADetectRow_ShowsItsDetectorVersionAndModel` and `ADetectRow_SaysDetectedByAModel`, with render tests of each, and `A31Record_IsDrawnAsBefore`. Run: fail, then make the change.
- [ ] **Step 2:** Write the documents: the kind, the file, each setting, what is sent to which host and that the service's own logging is off (R160), the offset rule, the sentence rule with its table and its known limit, the language limit, that a blank text is not sent (R1019), that a relation's `kind` and a member's `role` are open words (R1027), and that no fixture uses the kind until area 10.
- [ ] **Step 3:** Full build and suite; `.github/scripts/run-e2e.sh`; each check script. Open the pull request with the runbook's body. Under *Decisions made during build*: the probe's result and the client chosen, the library's version if added, every title and sentence written, and the two lengths of Step 2a of Task 6 (D21).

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
3. `StoredOffsetsTests`, `SentenceNumbersTests`, `HealthFindingsMapTests`, `HealthTextClientTests`, `DetectPathTests`, `DetectActivityTests` and `DetectRowSizeTests` pass; the sentence table also passed under the invariant mode; the pull request states the long note's row length (D21).
4. The owner's, on dev, after *Owner actions* 4 and 5: `lookup-and-findings` is run on a fictional note; its record shows three calls, the detector and its model with the reported version, and no text or span outside the seven-day text.

## Not verified while planning (the builder reports, and stops where noted)

- `Azure.AI.TextAnalytics`: its newest stable version, its dependencies against the solution's `Azure.Core`, and the six things of D4. Task 4's first step decides.
- ~~That the service's offsets, asked for as `Utf16CodeUnit`, count a character outside the Basic Multilingual Plane as two.~~ **Shown 2026-12-27** by the recording `04-astral-and-combining`.
- ~~What the reply names its model version in, and that it names one on every answer.~~ **Shown 2026-12-27:** `tasks.items[0].results.modelVersion`, on all seven recordings, the one with the document in `errors` included.
- The unit of the service's own 125,000 limit (R524 rules the engine's count; the service's was not read).
- ~~What the service answers for a text of white space only.~~ **Shown 2026-12-27** by `06-white-space`: a succeeded job, no document, and the document in `errors` with `InvalidArgument` and the inner code `InvalidDocument`.
- ~~Whether 31's failure set already holds `too_long`.~~ **It does, spelled `too-long`** (read by the fifth read, 2027-01-02: `ModelFailureKinds.TooLong`, `V31/Run/ModelFailure.cs:34`). `v31/constants.json` holds no list of failure kinds.
- **The 1 MiB ceiling on a row against a long note's findings** (part 08 § 15.3): not known in planning. Measured by the fifth read on one recording: about 31 bytes of mapped value for each character. Whether a 32 row holds the value itself was not read. The builder measures it in Task 6, Step 2a, and blocks if the job fails (D21; R1020).
- **The lists:** `detector-lists.md` was written from Microsoft's public pages, which name no model version, and from the six recordings; no service was called. The recordings hold 25 of the 36 categories and no temporality. The live check of *Owner actions* 5 is where a word outside a closed list would first show.
- How the V32 code looks after plan-15; the lines cited are 31's.
- Which start check gives the refusal for the detector's model at another version: plan-13's `ServedModels.Check` reads `requires.models`, which holds the detector's model after this plan, and this plan's table gives `ServedDetectors` the same setting. The sentence is the same either way (D15; R1071); the builder says in the pull request which check says it, and that it is said once.
- ~~This plan, as split from the draft, has not been read by an independent reviewer.~~ **Read 2027-01-02** by the fifth read.
- Ruled (R1045): the runner checks a too-long text before it counts a call (D6). Not verified: where the runner reads `maxCharacters` from; `DetectCall` does not carry it (the verification read, 2027-01-02).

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

## Revisions (2027-01-02, the fifth read)

| What | Change |
|---|---|
| Findings 1 to 3 of the report on plans 13 to 16; R1018, R1027 | The closed lists (36 categories, the four assertions) are copied from `detector-lists.md` (D20). A relation's `kind` and a member's `role` are open, held to the id pattern only: "one of 21" and every list of kinds or roles is gone from the value table, `constants.json`, the format file and the tests. The snake_case rule is stated |
| Finding 4 | This plan adds no failure kind: 31 has `too-long`. Kinds are written as the code has them at this build; `plan-30` respells them (R195) |
| Findings 5 and 6 | The model entry's `identity.name` and `title`, from part 01 § 17.4's example; `title` and `description` as two rows of the entry table |
| Finding 7 | Rule 5 of the sentence rule covers white space at the start of the text; an eleventh case |
| Finding 8 | `constants.json` gains `kinds`, `producers` and `sentenceRule` only |
| Finding 9 | The reply passes through Durable's history too |
| R1019 | A text of white space only is not sent and gives empty findings and relations (D19); D11 keeps its rule for any other document in `errors` |
| R1020 | The builder measures the stored row of a 60,000 character note and blocks if the job fails (D21; Task 6, Step 2a) |
| R1012 | The area is `08b`, with its branch, its issue and its owner commands |
| Finding 7 of plan 15's part; finding 27.3 of the report on plans 27 to 30 | `Failed(ModelFailure)` carries the status once, and `StartRefusal` is plan-13's; the two example packages hold no agent node (D17) |
| The first sentences sitting, 2027-01-02 (R1101) | The ruled wordings are the plan's drafts: R1084, six failure sentences naming the detector by its `title`, the one for `too-long` among them, and R1085, the sentence for `redirected` (a table under *Failures*; D15; the tests in Task 6, where the runner writes a failed node's sentence); R1071, the refusal where the detector's model is served at another version is plan-13's ruled sentence (D15; one test in Task 6). The refusals for the detector's address and for an absent or malformed model setting stay the builder's. Two *Not verified* lines. R1105: the two short forms for a node that fails on its first failure, in place of the *Not verified* line on it |
