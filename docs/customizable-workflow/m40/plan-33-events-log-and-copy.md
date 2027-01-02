# specVersion 32 the log of events, the recorded copy and the record as a zip Implementation Plan (Milestone 40, area 16, first pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 16 in one plan. The owner ruled its sixteen open points (R701 to R716), and R701 cut the area into three pull requests; this is the first. An independent reviewer, who did not write the draft, then read it against the rulings, the design and 31's code; its findings are applied here and the owner ruled the seven points they raised (R717 to R723). Nothing was run by the reviewer; every finding is from reading. A second independent reader read it on 2026-12-27; its findings are applied, and the owner ruled the points it raised for this area (R855, R856, both in `plan-34`). A third independent reader read it on 2026-12-27 as revised; its findings are applied, and R908 gives a broken chain its own code at the copy door. A fourth independent reader read it on 2026-12-28; its findings are applied, and R935 rules two points for this plan. The section *Revisions* at the end lists what changed.

## Context

Area 16 is "Review, release, the recorded copy and the log" (`milestone-size.md`), the third area of slice 5 (#1609). It is three pull requests (R701):

| Pull request | Plan | Holds |
|---|---|---|
| first | this plan | the log `events`, the recorded copy, "Download record" as a zip, the log on account closure, and the shared-code change that keeps an id that is not a job id out of every job route (#1446) |
| second | `plan-34-release.md` | the release of a blocked deliverable and its send (#1524) |
| third | `plan-35-release-and-log-screens.md` | the Web's smallest screens for both |

**No rewriter step falls here.** A migrated package's blocks become releasable with no change to the package (`review-delivery.md`, ruling 3).

**Not this plan's:** the release (plan 34); every screen (plan 35); a delivery row's `bodyHash` and `attachments`, the PDF footer, Sent Items, R190, R191 and R715's three rulings (area 17); the wording of every sentence (slice 6); the reason's text on a screen, the `edit` kind (Milestone 41).

The build is run by factoryctl as area 16 of build `m40`, into `m40-build`. This plan is area `16`, and its branch is `m40-area-16`. The second and third plans are areas of their own, `16b` and `16c`, each with its own branch, `add area` and `add plan` (R1012). The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** after a 32 job's record is sealed, the job's own account can read a chained log beside it, have a copy of a note recorded in it, and download record and log as one zip; and no route of a job answers for an id that is not a job's.

**Architecture:** the log is a set of rows in the record's table, in a partition of its own for each job (R704), written by one function that reads the entries, asks a rule, and inserts the next number, so the table's refusal of a taken key is the only lock. An entry's shape, hash and chain are library code with no Azure in it. The routes share one door, which tests the account and the job's owner before anything about the job is read or said. Each piece is written and tested first and not reachable; one task registers the functions (R331, R332).

**Tech Stack:** .NET 10, Azure Functions isolated worker, Durable Functions, Azure Tables, xUnit, NSubstitute. `System.IO.Compression` for the zip, from the framework. No new package.

**Spec:** `docs/customizable-workflow/m40/review-delivery.md`; `design-32/07-checks-deliverables-delivery.md` §§ 5 to 10 and 13; `08-record-and-patient-data.md` §§ 7, 9, 11 and 13; `clinician-sentences.md`, "Release and copy"; `design-rulings.md`, R25, R36, R37, R107, R166, R168, R217, R284 to R289, R295, R301, R331, R332, R683, R701 to R728, R749, R854, R908, R926, R935, R1012, R1035; `package-questions.md`, P38; `plan-01-scaffold.md`, `plan-03-line-endings.md`, `plan-07-extraction-rows.md`, `plan-30-record-names.md`, `plan-32-rerun-comparison.md`. Also `design-rulings.md`, R964, R1089, R1100, R1101.

## Carried here by earlier plans

| Item | Carried by | Checked against the sources |
|---|---|---|
| `events`, release and copy | `plan-07-extraction-rows.md`, *Not here* and *Not in this plan*; `plan-08-entry-and-doors.md`, *Not in this plan*; `plan-27-placement-forms.md`, *Context* | holds (part 08 § 9.3; R284 to R289) |
| The log, the copy, the record as a zip, the log on account closure | `plan-30-record-names.md` and `plan-31-kept-values.md`, each in its "Not this plan's" line of *Context* and its "Area 16" line of *Not in this plan, and carried* | holds (R287; `review-delivery.md`, ruling 19) |
| Whether a rerun's verdict is an event | `plan-32-rerun-comparison.md`, the same two places | answered: no. R693 stamps the verdict at the seal |
| Copy, and what a selection holds | `plan-03-line-endings.md`, *Not in this plan* | holds (R288, R301) |

## Counted and read for this plan (2026-12-26)

Counts are on 31's shape. Nothing of 32 exists. The reviewer re-made the counts (25 packages, 64 deliverables, 4 checks) and opened the cited lines.

| Fact | Basis |
|---|---|
| Rows are one table entity each in `ConsultGenerationRecordRows`, partition the job id; an insert of a taken key answers `Conflict` unless the stored row has the same hash (`AlreadyThere`). **On a conflict the row store logs the stored hash and the written hash** | read, `Api/V31/RecordRowStore.cs:78-90, 155, 219-250`; the log line at `:242-244` |
| The sealer restores a deleted document from every row of the job's partition, and `RecordDocument.Assemble` throws on a section it does not know. So the log cannot sit in that partition | read, `Api/V31/RecordSealer.cs:84-105`; `V31/Run/RecordDocument.cs:19, 66` |
| A job that ran is sealed at its end by the orchestration, best-effort and with no retry. A job is sealed on first read of its record only when that did not happen: a cancel, a failed start, a failed seal (R700, as corrected 2026-12-27) | read, `ConsultGenerationOrchestratorV31.cs:233-234, 304`; `RecordSealer.cs:120-128` |
| The record's routes answer 401 with no account, 403 for an account that may not use the app, and one 404 with one sentence for a job that does not exist, another account's job and an older storage, as `{ "error": sentence }`. The check takes the routes' `IAccountAuthorizer` and `IAccountStore`, tests `AccountAuthorizer.CanUseApp(AppAccount)`, and tests the job's `SchemaVersion`, not its spec version: `job.SchemaVersion < RecordSealer.SealedFrom`, with `SealedFrom` 12. `plan-07`, D1 leaves the V32 copy of that test unchanged, so **the V32 record routes admit storage 12 and up**. `DurableRecordJobs` is `internal` | read, `Api/V31/RecordRoutes.cs:30-36, 212-250`; `RecordSealer.cs:71, 171`; `Auth/AccountAuthorizer.cs:93-104` |
| The record route answers 409 for a job that is not terminal, and writes its bytes to the response with `WriteAsync` | read, `RecordRoutes.cs:126-128, 155` |
| Every record row is stored as `CanonicalJson.Write`, which sorts an object's members by name | read, `V31/CanonicalJson.cs:58` |
| The Api runs with ASP.NET Core integration | read, `Program.cs:12` |
| `GET ConsultGenerationJobs/{jobId}/events` exists: the progress stream, function `GetConsultGenerationJobEvents` | read, `Jobs/ConsultGenerationTransport.cs:998-1000` |
| **When no entity exists for an id, `GetJobResponseAsync` builds a response from the orchestration instance of that id, with no owner test.** It is reached by `GET ConsultGenerationJobs/{jobId}` and the progress stream. Its own comment says the path "carries no ownership evidence at all" | read, `Jobs/ConsultGenerationTransport.cs:348-352, 986, 1051, 1201, 1729-1781`; not run |
| The account's pairs of functions on one route put `options` on exactly one of them. The operator's pair on `Operator/Drain` carries it on neither, and no operator route lists `options` | read, `Account.cs:213, 386, 752-929`; `Jobs/AdminDrain.cs:36, 55` (corrected 2026-12-27) |
| The record route sets `Access-Control-Expose-Headers` for `X-Record-Hash` | read, `RecordRoutes.cs:252-259` |
| Account closure knows a job by its index row, which holds `RecordStorage`; it deletes each job's partition of rows, the account's blobs by the prefix `{appUserId}/`, the job's instance and its entity | read, `Auth/AccountClosure.cs:114-200` |
| An account's `Email` may be `null` | read, `Auth/AccountModels.cs:295-298` |
| "Download record" asks `GET …/Record` and saves the bytes with the name the route gives; History reads the same route | read, `Web/Services/AI/AIEndpointService.cs:468-486` |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md`, the whole `docs/customizable-workflow/package-format-v31/` folder.
- **The freeze:** nothing under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes. `V31FrozenTests` holds it.
- **R683's condition stands:** real patient data is not processed until R250's step is done and no job below 32 can start.
- **32 jobs only** (P38). A 31 job's Copy stays unrecorded, and every new route answers 404 for it. **Every new route's door tests `SchemaVersion >= 13`,** which is the same set as spec version 32 or more by `plan-07`, D1. That is not the V32 record routes' own test, which is `>= 12` (the facts table): `JobDoor.OpenAsync` takes the least storage as an argument, 12 from the two record routes and 13 from every route of this plan and of `plan-34`, so a 31 job (storage 12) never passes a new route and its copy is never recorded. Closure, which has only the index row, tests `RecordStorage >= 13`.
- **What is kept, from part 08, word for word:**
  - "The record as a whole is handled as patient data for its life." (§ 7.1)
  - "A hash of a small value is patient data. … The hash of a partly copied selection (§ 9.3) and of a release reason fall under it too." (§ 7.3)
  - "the log of events: ids, times, hashes, the account's id and its email or `null`" is kept for the life of the record (§ 7.5).
  - "The record is never reopened." (§ 9.1)
- **An entry never holds text a clinician, a patient or a model wrote.** It holds ids, numbers, times, hashes, and the account's id and email. No log line holds an entry.
- **Who may act, and in what order.** On every route here: no account, 401; an account that may not use the app (`CanUseApp`), 403; then the job. A job that does not exist, another account's job, a job below 32 and an id that is not a job id answer 404 with one body, byte for byte, **before anything else about the job is read or said.** No refusal code of the tables below is ever given to a caller who does not own the job.
- **One refusal body:** `{ "error": "<sentence>", "code": "<code>" }`, built as a `JsonObject` (the casing trap in `AGENTS.md`). The 401, 403 and 404 keep the record routes' body, `{ "error": sentence }`, with no `code`.
- **`[Function("…")]` names, routes and activity names are deployed contracts.** No route begins with `Admin`. Every HTTP function applies `FunctionCors` on every answer, refusals included. **One function for each route of this plan carries `options`,** as the account's routes do; these are routes a browser calls. No `[Function]` attribute is written before Task 6.
- **Shared code changes only where D12 names it.** The guard `SharedRecordTests.A31Header_IsByteEqualToTodays` passes at every task.
- **Storage stays 13** (R217). The log has no storage version of its own.
- **Explicit over default.** Every member of an entry is always written; `null` only where it cannot apply.
- **Fictional inputs only,** in every test, fixture and run on dev.
- Every task ends with `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` green. Commit subjects as the runbook gives them. Commits are signed by the build user's key; nothing is merged, tagged, released or deployed by the session.

## What is built

### An entry

Seven common members (R703, which corrects R284's "eight"), then one struct for each kind. Always all written. **The order below is `ToJson`'s, and so the order in the read route's answer and the copy's 201. It is not the stored order:** a row and `events.json` are canonical JSON, whose members are sorted by name (the facts table), so a stored entry reads back as `account`, `atUtc`, `copy`, `deliverable`, and so on. `Parse` reads an entry in any order.

| Member | Holds | Kept for life; can it hold free text? |
|---|---|---|
| `number` | a whole number from 1 | no |
| `kind` | `release`, `delivery`, `copy` or `copy_partial` | no |
| `atUtc` | the server's clock when the entry was written, in the record's clock form (`RecordRows.Clock`; D3, R1035) | no |
| `account` | `{ "id", "email" }` of who acted; `email` is `null` for an account with none (R36); the whole member is `null` on a `delivery` entry, which the engine made | no. The email is the clinician's own data |
| `deliverable` | the deliverable's row key. `null` only on a `delivery` entry that belongs to the job and no deliverable: the failed job's message of `plan-37` (R749). Never `null` on a `release`, `copy` or `copy_partial` | no: an author's id |
| `previousHash` | the `hash` of the entry before; for entry 1, the record's `recordHash` | no |
| `hash` | `CanonicalJson.Hash` of the entry without its `hash` member (R285) | no |
| `release` | `{ "block", "check", "reasonHash" }`, or `null` (`plan-34` writes it) | no. `reasonHash` is a hash of free text; it is handled as patient data |
| `delivery` | the V32 delivery row's members for one destination, as `plan-30` leaves them (`kind`, `result`, `reason`, `attempts`), or `null` (`plan-34` writes it). **Its words are the stored ones** (`sent`, `not_sent`, `failed`): whoever writes an entry makes this struct with `plan-30`'s `DeliveryRow.DeliveryStruct(RecordNames.As32)` (its D7; it respells by `RecordWords.DeliveryResult` and `RecordWords.DeliveryAttempt`), as the row writer does, and never from the delivery code's in-memory words (R926). `reason` is the runner's sentence, which `plan-30` never respells, or one of the two codes `text_deleted` and `tries_spent`, which are `plan-34`'s own words (R964); on a `failed` entry it is never `null`. Area 17 adds `bodyHash` and `attachments` to the row and here together (R168, R188) | no: results and fixed reasons |
| `copy` | `{ "textHash" }`, or `null`, for `copy` and `copy_partial` alike | no free text. **For a `copy_partial` it is 32 bytes of the caller's own choice:** the Api cannot check it, since R288 forbids sending the text. A selection's hash can be reversed for a short selection; handled as patient data (`review-delivery.md`, ruling 17) |

Exactly one of `release`, `delivery`, `copy` is not `null`, the one its `kind` names.

### The chain, and what it cannot show

- **Each entry's stored `hash` is compared with the hash computed from its other members, and its `previousHash` with the entry before,** for every entry, the last and an only one included.
- **The chain is checked on every read, and by the writer before it appends:** an entry is never added to a broken chain. A fault answers 500 with the record's "not available" sentence and the code `log_broken` (R908), and logs the job and the number, never an entry.
- **What a chain cannot detect,** written in the contract: entries deleted from the end, and a rewrite of the whole log from entry 1, since the hash has no key (`patient-data.md`, ruling 5). It detects a change to one entry and a deletion from the middle.

### The log's store

- **A row in `ConsultGenerationRecordRows`, in the partition `<jobId>|events`** (R704), keyed by the number as six digits (`000001`), with section `event`.
- **One writer.** `IRecordEventStore.AppendAsync` lists the partition, hands the entries to `decide`, which returns the next entry's content or a refusal, and inserts it under the next number. On `Conflict`, and on `AlreadyThere`, it lists again and asks `decide` again, up to five times; then it answers `Busy`. So a rule that reads the log holds under two requests at once. Before it asks `decide` it checks the chain of what it listed; on a fault it writes nothing and answers `Broken` with the number.
- **The insert logs no hash.** The copied row store logs the stored and the written hash on a conflict; an entry's hash is not to be in a log line. So the event store inserts through a new method of `V32/RecordRowStore.cs`, `InsertEventAsync`, that logs the job and the key only (Task 3 adds it; the rows' own line is `plan-31`'s to judge, R854).
- **A bound of 1,000 entries for a job** (R710). The number is the insert-only key, so the bound has no race. At the bound a `copy` or `copy_partial` is refused; a `release` and a `delivery` are still written.

### The routes

| Route | Verb | Function | Carries `options` |
|---|---|---|---|
| `ConsultGenerationJobs/{jobId}/RecordEvents` (R702, which amends R286) | GET | `GetConsultGenerationJobRecordEvents` | yes |
| the same | POST | `RecordConsultGenerationJobCopy` | no |
| `ConsultGenerationJobs/{jobId}/RecordArchive` (R705) | GET | `GetConsultGenerationJobRecordArchive` | yes |

- **The read carries `Cache-Control: no-store`** (R935), set in its shared shell on every answer, refusals included: from `plan-34` the read can hold a release's reason. `plan-42` later gives the header to every answer of the job's routes by one mechanism and its test then covers this route too; until then this shell sets it itself.
- **The read** answers 200 with `{ "events": [ { "entry": {…}, "text": null } ], "textDeleted": true|false }` in number order. `text` is `null` on every entry in this plan; `plan-34` fills it for a `release` entry.
- **A job that is not terminal:** the read answers 200 with `"events": []` and seals nothing, since the log is written only after a seal and `plan-35` reads it for running and delivering jobs; the zip answers the record route's own 409 with its sentence, since it needs the sealed bytes (the facts table).
- **`Broken` is 500** on every route, with the record's "not available" sentence. On the copy door and `plan-34`'s release door the body is the one refusal body with the code `log_broken` (R908), so `plan-35`'s page stops trying; on the read and the zip it is the same body.
- **A copy is 201** with `{ "entry": {…} }`.
- **`Busy` is 503** with the code `busy` and a draft sentence, "The copy couldn't be recorded just now. This page will keep trying."

### The recorded copy

Body `{ "kind": "copy", "deliverable": "…" }` or `{ "kind": "copy_partial", "deliverable": "…", "textHash": "sha256:…" }` (R288, R301). The door answers the first of these that applies, in this order:

| # | Case | Answer |
|---|---|---|
| 1 | the account and the job's owner | 401, 403 or 404, as every route here |
| 2 | an unknown `kind`, a `textHash` on a `copy`, none on a `copy_partial`, a `textHash` that is not `sha256:` and 64 lower-case hex digits, any member not named here | 400, code `bad_request`, with the member's name, never its value |
| 3 | the job is not terminal (`delivering` among them) | 409, `not_sealed`: "The record isn't sealed yet. This page will keep trying." (R289) |
| 3a | the record cannot be sealed (R935) | 500, `seal_failed`: the record's "not available" sentence. The seal on demand (below) failed; it fails the same way at every try and logs an error each time, so `plan-35`'s page stops on this code |
| 4 | the key names no deliverable row | 404, code `no_row`: "This document couldn't be found in the job." (ruled 2027-01-02, R1089) |
| 5 | the deliverable is `blocked` and not released, `held`, `failed` or `skipped` | 409, `not_copyable`: "This document is blocked, so it can't be copied. Release it first." for a blocked one; "This document has no text to copy." otherwise |
| 6 | the job's text is deleted | 409, `text_deleted`: the A12-002 sentence, read from 32's sentence list as it stands. At 32 that sentence is "The text was deleted after the job finished. Its hash is kept." (ruled 2027-01-02, R1100, which amends R1067: a sentence about a past deletion names no number of days). This plan does not rewrite the list's copy of one of 31's sentences: area 20b or 20e does (R1101) |
| 7 | the log is at its bound | 409, `log_full`: a draft, "This job's log is full, so the copy wasn't recorded." |
| 7a | the chain does not hold (`Broken`) | 500, `log_broken`: the record's "not available" sentence (R908). **It is answered wherever the log is first read:** for a `blocked` deliverable that is at row 5, where the log is read for a `release` entry, before rows 6 and 7; otherwise by the writer at the append |
| 8 | a `copy` of a deliverable whose row is `released`, or `blocked` with a `release` entry | 201; `copy.textHash` is the row's `composedHash`, written by the Api |
| 9 | a `copy_partial` of the same | 201; `copy.textHash` is the body's |

- **A copy is recorded in a job of any terminal state,** a failed one included, for a deliverable that is released (R721).
- **A terminal job is sealed on demand** before the first entry, as the record route seals, since entry 1 needs `recordHash`.
- **A copy whose answer was lost may be recorded twice** when the page tries again (R711). A replayed request records a second copy by the same account and discloses nothing; it is accepted for the same reason.

### "Download record"

- `RecordArchive` answers `application/zip`, named `record-<jobId>.zip`, with two entries (R287): `record.json`, the sealed bytes unchanged, and `events.json`, the canonical JSON of `{ "events": [ …entries… ] }` in UTF-8 with no byte-order mark, there as `{ "events": [] }` when the log is empty. **The zip is built in memory and its bytes are written to the response with `WriteAsync`,** as the record route writes its document (the facts table). It is never written straight to the response body: a `ZipArchive` writes its directory synchronously when it is disposed, and whether the host allows a synchronous write there was not checked (see *Not verified*). A record and its log are small: at most 1,000 entries. **The zip holds no text blob and no reason.** `X-Record-Hash` is sent and exposed as on the record route.
- **`GET …/Record` is not changed,** for any version.
- **Not promised:** that two downloads give the same zip bytes. The two files inside are byte-stable.

### An id that is not a job id (shared code)

`plan-34` gives a release's orchestration the id `<jobId>|release|<n>|<try>`. Today any signed-in account could ask `GET ConsultGenerationJobs/<that id>` and be answered from the orchestration, with no owner test (the facts table). Two changes, both here so the hole never opens:

- **Every job route refuses an id that is not a job id before any read.** `JobIds.IsJobId(string)` is true only for the form the starter gives a job id; the builder reads that form and writes it down. Any other id, one holding `|` among them, answers the route's own "not found".
- **The orchestration fallback answers nothing unless the instance is a job's, and the caller's:** `instance.Name` must be one of the job orchestrators (the 5 to 30 orchestrator, `ConsultGenerationOrchestratorV31`, `ConsultGenerationOrchestratorV32`), held in one named set, `JobOrchestrators.Names`; and the `AppUserId` of the instance's input must equal the caller's. Each of the three inputs holds that member (`ConsultGenerationState.cs:1523-1525`; `ConsultGenerationOrchestratorV31.cs:25-27`; the V32 copy). An instance whose input cannot be read answers nothing. So another account that holds a job's id gets the route's "not found" in the window too (R714). That set is not the drain's, which `plan-34` widens.

### Account closure (shared code)

For a job whose index row has `RecordStorage >= 13`, closure also deletes the partition `<jobId>|events` (`review-delivery.md`, ruling 19: the whole set goes with the account). Nothing blanks an email in an entry of an account that stays. `plan-34` adds the release orchestrations, in the order it needs.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The entry's members and order are the table above; seven common members | R284, R703, R168 |
| D2 | The log is rows in the record's table, partition `<jobId>|events`, row key the number as six digits, section `event` | R286, R704; the sealer's restore (read) |
| D3 | `atUtc` is in the record's clock form, as every row's clock (`2027-02-03T14:05:11.0000000Z`). It is ruled (R1035), and part 08 § 9.3's example is written in that form. It is in the entry's hash, so it does not change after the first dev record | R1035; `RecordRows.Clock` (read) |
| D4 | An entry's hash is `CanonicalJson.Hash` of the entry without `hash`; the first `previousHash` is `recordHash`; `Parse` keeps the stored hash and the chain compares it | R285; `review-delivery.md`, ruling 7; the review's finding 9 |
| D5 | One writer, with the rule passed in and asked again after a conflict; five tries, then `Busy` | R286 |
| D6 | The route is `RecordEvents`; the zip is `RecordArchive`; `Record` is unchanged | R702, R705 |
| D7 | A copy is recorded for a deliverable the page could copy: a released row, or a blocked row with a `release` entry, while the text exists, in a job of any terminal state | R721; `DeliverableRow31.razor:172-175` (read) |
| D8 | No such deliverable is 404 with a code, after the owner test, on the copy door and on `plan-34`'s release door alike, with one sentence at both: "This document couldn't be found in the job." (ruled 2027-01-02, R1089) | the review's finding 20; judgement |
| D9 | One refusal body, `{ "error", "code" }`; `Busy` is 503; `Broken` is 500 with the code `log_broken` | the review's finding 10; judgement for the status; R908 |
| D10 | Another account's request answers 404 on every route, and the two drafted "Only the account that ran this job…" sentences are withdrawn | R166, R714 |
| D11 | Every job route refuses an id that is not a job id, and the orchestration fallback answers only for a job's orchestrator whose input names the caller's account | the review's finding 1; the second read's finding 3; R714 |
| D12 | Shared code changed: `Jobs/ConsultGenerationTransport.cs` (D11, at each job route and at the fallback); `Auth/AccountClosure.cs` (the log); `Api/V32/RecordRoutes.cs` (its account check lifted into `JobDoor`, called with least storage 12, behaviour unchanged); the shared function shells for the three routes; two new shared files, `Jobs/JobIds.cs` (`IsJobId`) and `Jobs/JobOrchestrators.cs` (`Names`), which Task 4 creates | read |
| D13 | The sentences this plan adds take the next free ids in `v32/sentences.json`, by that file's own numbering; the pull request lists them | the review's finding 28 |
| D14 | `event.schema.json` is in the provenance repository, in a new folder `schemas/`, since an entry is part of the record and not of a package. Its `$id` is `urn:consultologist:provenance:13:schema:event`, after the package-format schemas' `urn:consultologist:spec:31:schema:<name>`, with 13 the record's storage version. It refers to no other schema file. **The `$id` is ruled (R1045);** it is in no hash | measured by the fifth reader and read again: the provenance repository holds no `schemas/` folder and no `*.schema.json`, and every schema is in the package-format repository's `v31/schemas/`; judgement |

## Owner actions (not tasks)

1. After the merge: deploy dev, and delete the dev 32 records written before it (P37). **On dev, record one copy on a 32 job:** that proves the table service takes `|` in a partition key, which no test here can (Task 3's test runs on the in-memory table), and download the zip once, which proves the response on the real host (Verification 3).
2. Confirm R683's condition before R250's step, as `plan-31-kept-values.md` says.
3. Nothing waits on the `$id` of `event.schema.json`: R1045 rules `urn:consultologist:provenance:13:schema:event`.
4. **Before the build, and so first in time:** approve this plan once it is on `main`: `sudo factoryctl add area m40 16`, then `sudo factoryctl add plan m40 16 <this file's path>`. The second and third plans are added on their own, as areas `16b` and `16c` (R1012).

## Review Focus

1. **Another account must learn nothing.** → `AnotherAccountsJob_AnswersAsAJobThatDoesNotExist_OnEveryRoute`, comparing status, body and headers byte for byte, for the three functions; `A31Job_Answers404_OnEveryNewRoute_AndItsCopyIsNotRecorded` (a storage 12 job that the record routes do answer); `ADisabledAccount_Answers403_BeforeTheJobIsRead`; `NoRefusalCode_IsGivenToACallerWhoDoesNotOwnTheJob`, one case for each row of the copy table.
2. **An id that is not a job id is nobody's.** → `AnIdThatIsNotAJobId_AnswersAsAJobThatDoesNotExist_OnEveryJobRoute`, over every existing route under `ConsultGenerationJobs/{jobId}` and the three new ones, with a stubbed `DurableTaskClient` that holds an instance of that id and no entity; `TheFallback_AnswersOnlyForAJobsOrchestrator`; `TheFallback_AnswersAnotherAccount_AsAJobThatDoesNotExist`, with an instance whose input names account A and a caller who is account B.
3. **The chain is real.** → `ChangingAnyMemberOfAnyEntry_BreaksTheChain`, the last and an only entry included; `TheFirstEntry_HoldsTheRecordsHash`; `ABrokenChain_Answers500_AndNamesNoEntry`.
4. **No entry in a log line.** → `NoLogLine_HoldsAnEntryOrAHash`, over a capturing logger, with a marker hash as a `copy_partial`'s `textHash`; `AConflict_LogsTheJobAndTheKey_AndNoHash`, on a forced conflict, asserting that neither the stored entry's `hash` nor the written one's is in any line.
5. **The sealed record is not touched.** → `AfterACopy_TheSealedBytesStillHashToRecordHash`, also after the document is deleted and restored from the rows.

---

### Task 1: The contract, pushed and not pinned

**Files (in the submodules, on their `m40-build` branches):**
- `external/consultologist-provenance`: `provenance-record.md`, storage 13's section: the log, an entry's members, the chain, **what a chain cannot detect**, and that the zip holds no text; `hash-definitions.md`: the entry hash, and a selection's `textHash` (SHA-256 over the selection's UTF-8 bytes as the browser gives them, written `sha256:` and 64 lower-case hex digits; not checked by the Api); **a new folder `schemas/`** in this repository, which has none today, holding `event.schema.json`, closed, with `release`, `delivery` and `copy`, and with the `$id` of D14; the repository's own check script, `scripts/check-v32.py`, is widened to parse the file and to hold its `$id`. The file is not put in the package-format repository's `v32/schemas/`. The `delivery` struct's result words and the reason codes `text_deleted` and `tries_spent` are added to this schema in one place, `plan-34`'s Task 2 (its Task 1 until the fifth read); this task writes the struct's four members and no list of words.
- `external/consultologist-package-format/v32`: `sentences.json`: the copy table's sentences and `busy`, as drafts for slice 6, with ids by D13.
- Create: `tests/Fixtures/V32Events/_contracts/` (a test-only copy of the files above; Task 6 deletes it).

- [ ] **Step 1:** Write the files. Each contract repository's own check script passes. Push; do not move a pin.
- [ ] **Step 2:** Full build and suite, unchanged and green. Commit.

### Task 2: An entry, its hash and its chain, written and not called

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/Run/RecordEvent.cs`
- Test: `tests/V32Events/RecordEventTests.cs`

**Interfaces:**
- Produces:
  ```csharp
  public sealed record EventAccount(string Id, string? Email);
  public sealed record ReleaseEvent(string Block, string Check, string ReasonHash);   // Block: "check_failed" | "check_not_run"
  public sealed record CopyEvent(string TextHash);
  public sealed record RecordEvent(int Number, string Kind, DateTime AtUtc, EventAccount? Account, string? Deliverable,   // null only on a delivery entry (R749)
      string PreviousHash, ReleaseEvent? Release, JsonObject? Delivery, CopyEvent? Copy)
  {
      public string ComputedHash { get; }               // D4, over every member but "hash"
      public string StoredHash { get; init; }           // what Parse read; ComputedHash for an entry built in code
      public JsonObject ToJson();                       // every member, in D1's order, with "hash"; the order of a route's answer only
      public static RecordEvent Parse(JsonObject json); // order-free; refuses a missing or an extra member, and a null "deliverable" on any kind but "delivery"; keeps "hash"
  }
  public static class RecordEventChain
  {
      public static int? FirstFault(string recordHash, IReadOnlyList<RecordEvent> entries);   // the number, or null when the chain holds
  }
  ```

- [ ] **Step 1:** Tests: `ToJson_WritesEveryMember_InOrder_WithTwoStructsNull`; `Hash_CoversEveryMemberButItself`; `Parse_RefusesAnExtraMember`, `…_TwoStructs`, `…_AStructThatIsNotItsKinds`; `Parse_KeepsTheStoredHash`; `Parse_ReadsAnEntryStoredInCanonicalOrder` (members sorted by name, as a row holds them); `ADeliveryEntry_HasAccountNull`; `ADeliveryEntry_MayHaveDeliverableNull_AndNoOtherKindMay` (R749); `AnAccountWithNoEmail_WritesNull` (R36); *Review Focus* 3's first two; `ADeletedTail_IsNotAFault` (pinning what the chain cannot detect); `EveryEntry_FitsItsSchema`, against the test copy until Task 6 and against the pinned `external/consultologist-provenance/schemas/event.schema.json` from it. Run: fail.
- [ ] **Step 2:** Implement.
- [ ] **Step 3:** The class and the full suite. Commit.

### Task 3: The store and the writer, written and not called

**Files:**
- Create: `src/Consultologist.Api/V32/RecordEventStore.cs`
- Modify: `src/Consultologist.Api/V32/RecordRowStore.cs` (one insert, `InsertEventAsync`, on `IRecordRowStore`, that answers what `WriteAsync` answers and logs the job and the key on a conflict, and no hash; the rows' own write is not changed)
- Test: `tests/V32Events/RecordEventStoreTests.cs`

**Interfaces:**
- Consumes: `V32.IRecordRowStore` (`ListAsync`, the new `InsertEventAsync`, `DeleteJobAsync`), called with `RecordEventStore.PartitionOf(jobId)`. The event store never calls `WriteAsync`, the insert that logs both hashes.
- Produces:
  ```csharp
  public abstract record Appended { public sealed record Written(RecordEvent Entry) : Appended;
                                    public sealed record Refused(int Status, string Code, string Sentence) : Appended;
                                    public sealed record Busy : Appended;
                                    public sealed record Broken(int Number) : Appended; }   // the chain did not hold; nothing was written
  public sealed record NextEntry(string Kind, EventAccount? Account, string? Deliverable, ReleaseEvent? Release, JsonObject? Delivery, CopyEvent? Copy);
  public interface IRecordEventStore
  {
      Task<IReadOnlyList<RecordEvent>> ListAsync(string jobId, CancellationToken ct);
      Task<Appended> AppendAsync(string jobId, string recordHash, DateTime nowUtc,
          Func<IReadOnlyList<RecordEvent>, (NextEntry? Next, Appended.Refused? Refusal)> decide, CancellationToken ct);
      Task DeleteAsync(string jobId, CancellationToken ct);
  }
  public const int MaxEntries = 1000;   // R710
  ```

- [ ] **Step 1:** Tests on an in-memory `IRecordTable`: `TheFirstEntry_IsNumberOne_UnderTheRecordsHash`; `AConflict_ReadsAgain_AndAsksTheRuleAgain`; `AlreadyThere_IsTreatedAsAConflict`; `AfterFiveConflicts_AnswersBusy`; `ABrokenChain_IsNotAppendedTo` (the writer answers `Broken` and inserts nothing); *Review Focus* 4's second test; `TheLog_IsInItsOwnPartition_AndTheJobsRowsListWithoutIt`; `AtTheBound_ACopyIsRefused_AndAReleaseAndADeliveryAreWritten`; `Delete_RemovesEveryEntry`; `APartitionKeyWithABar_IsAccepted` (on the in-memory table: it shows that this plan's code refuses no such key, and nothing about the service, which Owner action 1 proves on dev); `TheEventStore_NeverCallsWriteAsync`. Run: fail.
- [ ] **Step 2:** Implement. No log line holds an entry or a hash; a conflict logs the job and the number, through the new insert.
- [ ] **Step 3:** The class and the full suite. Commit.

### Task 4: An id that is not a job id, in shared code

This task changes live routes. It is safe ahead of the rest: today every orchestration id is a job id.

**Files:**
- Create: `src/Consultologist.Api/Jobs/JobIds.cs` (`IsJobId`), `src/Consultologist.Api/Jobs/JobOrchestrators.cs` (`Names`)
- Modify: `src/Consultologist.Api/Jobs/ConsultGenerationTransport.cs` (each route under `ConsultGenerationJobs/{jobId}` tests `JobIds.IsJobId` before any read; the fallback at `:1762-1780` answers `null` unless `instance.Name` is in `JobOrchestrators.Names` and the instance's input, read with its inputs, names the caller's `appUserId`)
- Test: `tests/JobIdTests.cs`

- [ ] **Step 1:** Read how the starter makes a job id and write the form in `JobIds`. Tests: `AJobIdTheStarterMade_IsAJobId`; `AnIdWithABar_IsNot`; *Review Focus* 2, for the existing routes; `AJobWithAnInstanceAndNoEntity_StillAnswersItsOwner_AsToday`, with an instance whose input names the caller (the fallback's own purpose is kept); `TheFallback_AnswersAnotherAccount_AsAJobThatDoesNotExist`; `AnInstanceWhoseInputCannotBeRead_AnswersNothing`. Run: fail.
- [ ] **Step 1a:** If the client in use cannot give a job instance's input to the route (the fallback reads without inputs today, `:1736`), **block** and report.
- [ ] **Step 2:** Implement.
- [ ] **Step 3:** The class, `SharedRecordTests`, the existing transport tests, and the full suite. Commit.

### Task 5: The door, the handlers, the zip and closure's arm, written and not registered

**Files:**
- Create: `src/Consultologist.Api/V32/JobDoor.cs`, `src/Consultologist.Api/V32/RecordEventRoutes.cs` (the handlers `GetEventsAsync`, `PostCopyAsync`, `GetArchiveAsync`, with no `[Function]` attribute), `src/Consultologist.Api/V32/RecordArchive.cs`
- Modify: `src/Consultologist.Api/V32/RecordRoutes.cs` (its account check becomes a call to `JobDoor.OpenAsync`; **the two live record routes must answer byte for byte as before**, held by the copied `RecordRoutesTests`), `src/Consultologist.Api/Auth/AccountClosure.cs` (an optional `V32.IRecordEventStore`, appended last; used only where `RecordStorage >= 13`)
- Test: `tests/V32Events/JobDoorTests.cs`, `RecordEventRoutesTests.cs`, `RecordArchiveTests.cs`; `tests/AccountClosureTests.cs` (two tests added)

**Interfaces:**
- Produces:
  ```csharp
  internal static class JobDoor   // internal: it returns DurableRecordJobs, which is internal (RecordSealer.cs:171)
  {
      // 401, 403 and 404 are answered here, before any other read of the job; the caller gets the job only when it is the account's job at leastStorage or above.
      public static Task<(HttpResponseData? Refusal, ConsultGenerationJobState? Job, AppAccount? Account, DurableRecordJobs? Jobs)> OpenAsync(
          HttpRequestData req, DurableTaskClient client, IAccountAuthorizer authorizer, IAccountStore accounts,
          string jobId, Func<AppAccount, bool> standing, int leastStorage, CancellationToken ct);   // 12 from the record routes, 13 from the new routes
      public static Task<HttpResponseData> RefuseAsync(HttpRequestData req, Appended.Refused refusal, CancellationToken ct);   // { "error", "code" }, with FunctionCors
  }
  public static class RecordArchive
  {
      public static byte[] Build(string recordJson, IReadOnlyList<RecordEvent> entries, DateTime completedAtUtc);   // in memory; the route writes the bytes with WriteAsync
  }
  ```
  `completedAtUtc` is the job's, and it is the timestamp of both entries of the zip, so a zip does not carry the time of the download. `standing` is `AccountAuthorizer.CanUseApp` for every route of this plan; `plan-34` passes `AccountAuthorizer.CanStartConsults` (R717). Both take an `AppAccount` today (`Auth/AccountAuthorizer.cs:93, 103`). The signature is the copied record routes' own check (`RecordRoutes.cs:212-250`) with the standing passed in: the same authorizer and account store, the same preflight, the same three refusals, the job read through `DurableRecordJobs`, and the storage test with its least value passed in: the two record routes pass 12 and so answer every job they answer today, byte for byte; every new route passes 13. A route's `Broken` answer is the 500 of *The routes*.

- [ ] **Step 1:** Tests: *Review Focus* 1, 4 and 5; one test for each row of the copy table, in the table's order (`TheOwnerTest_ComesBeforeTheBodyIsRead`); `ARecordThatCannotBeSealed_AnswersSealFailed_AndWritesNothing` (R935); `ABrokenChain_OnABlockedDeliverable_IsAnsweredBeforeTextDeletedAndLogFull`; `ACopy_WritesTheRowsComposedHash`; `APartialCopy_KeepsTheBodysHash`; `ACopyInAFailedJob_OfAReleasedDeliverable_IsRecorded` (R721); `ATerminalJob_IsSealedOnDemand_BeforeItsFirstEntry`; `Busy_Answers503_WithItsCode`; `EveryRefusal_HasErrorAndCode_InThatCasing`; `TheArchive_HoldsTheSealedBytesUnchanged_AndEventsJson_AndNoText`; `AnEmptyLog_StillGivesEventsJson`; `BothEntriesOfTheArchive_CarryTheJobsCompletedTime_AndNotTheClocks`; `TheArchive_ExposesXRecordHash`; `TheArchive_OfAJobNotTerminal_Answers409_AsTheRecordRoute`; `TheRead_OfAJobNotTerminal_Answers200_WithNoEntries_AndSealsNothing`; `TheDoor_WithLeastStorage13_RefusesAStorage12Job_AndWith12_AdmitsIt`; `ABrokenChain_AtTheCopyDoor_Answers500_WithTheCodeLogBroken` (R908); `Closure_DeletesA32JobsLog`; `Closure_OfAJobBelowStorage13_ReadsNoEventStore`. Run: fail.
- [ ] **Step 2:** Implement.
- [ ] **Step 3:** The classes, the copied `RecordRoutesTests`, `SharedRecordTests`, and the full suite. Commit.

### Task 6: The switch

**Files:**
- Create: `src/Consultologist.Api/Jobs/ConsultGenerationRecordEventFunctions.cs` (the shared shells, as `plan-01-scaffold.md` Task 3 made for the record's routes): the three functions of the routes table, with `options` on the two GETs only.
- Modify: `src/Consultologist.Api/ApiServices.cs` (the store and the routes registered; closure given the store); `tests/FunctionRegistrationTests.cs` (the three names, once each; `NoTwoFunctions_ShareARouteAndAVerb`; `OneFunctionForEachRoute_CarriesOptions`, **over this area's routes only**, held in a named list that `plan-34` adds to: over every route it would fail today, since `Operator/Drain` and others carry none); the two contract pins; `docs/customizable-workflow/engine-v32.md`.
- Delete: `tests/Fixtures/V32Events/_contracts/`.

**What moves:** nothing recorded. No golden, snapshot or hash changes: the log is written only after a seal and no fixture run writes one. The pins of the provenance and package-format repositories move.

**Earlier plans' tests this task turns:** none. The V32 copy of `V31ContractsTests.EveryFileKind_HasItsSchema` reads `v32/schemas/` of the package-format repository, and `event.schema.json` is in the provenance repository (D14), so it does not turn and its list of schema names gains none. The V32 copy of `TheRecordContract_NamesEveryMemberTheEngineWrites` collects its names from the run's record goldens and one header, as 31's does (`tests/V31ContractsTests.cs`, that test), and those hold no entry, so it does not turn either. Two tests of this task stand for them, in `tests/V32Events/EventContractTests.cs`: `TheEventSchema_IsThePinnedOne_WithItsId` (the pinned `schemas/event.schema.json` of the provenance repository parses and holds D14's `$id`), and `TheRecordContract_NamesEveryMemberOfAnEntry` (one entry of each kind through `ToJson`; every member name, the structs' included, is named in backticks in storage 13's section of the pinned `provenance-record.md`). If either V32 copy does turn, the builder says why.

- [ ] **Step 1:** Tests: the registrations; the two contract tests above; `TheLogsRoute_DoesNotCollideWithTheProgressStream` (two routes, two functions, both answer); *Review Focus* 2, now over the three new routes too; `TheLogsRead_CarriesNoStore_OnA200_AndOnEachRefusal` (R935; on the shell, with the header read after the handler returns). Run: fail.
- [ ] **Step 2:** Wire. Full build and suite; `.github/scripts/run-e2e.sh`.
- [ ] **Step 3:** Open the pull request into `m40-build`: What this builds, Spec coverage, Decisions made during build, Other repos, Verification. It lists the sentence ids taken (D13) and Owner action 1.

---

## Not in this plan, and carried

- **`plan-34-release.md`:** the `release` and `delivery` entries' writers, the reason's text in the read route, closure's purge of release orchestrations.
- **`plan-35-release-and-log-screens.md`:** every screen; the retry rule of a copy (R712).
- **Area 17:** `bodyHash` and `attachments` on the delivery row and in a `delivery` entry, with the entry's schema (R188); R189; Sent Items; R190; R191; R715's three rulings, R106 with R237 first.
- **Area 19:** the previous-run picker (R713); Create and History at 32.
- **Slice 6:** every sentence here is a draft, the two wordings ruled on 2027-01-02 among them (R1089, R1100), which a second pass reads after the build; A12-002's "7 days" (R723) is ruled away at 32, where the sentence names no number (R1100); R714's two withdrawn sentences stay withdrawn.
- **Milestone 41:** the reason's text on a screen; the `edit` kind. **Milestone 44:** the log after the move to XML (#1615).

## Verification (end to end)

1. `dotnet build Consultologist.sln` and the suite are green after every task; `.github/scripts/run-e2e.sh` after the switch.
2. On the offline harness: a sealed 32 job, two copies recorded, the chain holding from `recordHash`.
3. On dev (Owner action 1), since only the real host shows that the response is written: unzip a download: `record.json` hashes to `recordHash`; each entry of `events.json` hashes to its `hash`, and the first `previousHash` is `recordHash`.

## Not verified while planning (the builder reports, and stops where noted)

- Anything on 32's shape: the V32 copies' names, what `plan-30` left of the delivery row's members, where the shared shells sit after `plan-01`.
- The form of a job id. Task 4 reads it; if job ids have no fixed form, `IsJobId` refuses any id that holds `|`, and the builder says so.
- Read after the revision, see the note at the end: a job can have an orchestration and no entity for a short window after it starts, and the fallback then answers a caller who holds the job's id. Task 4 closes the path for an id that is not a job's, and for a caller whose account the instance's input does not name; it keeps the path for the owner. Not verified: that the route can read a job instance's input (Task 4, Step 1a). An entity's own instance id does not reach the path: it is not 32 lower-case hex digits, so `IsJobId` refuses it first.
- Whether `|` is accepted in a table partition key by the table service. From memory the service forbids `/`, `\`, `#`, `?` and control characters, and not `|`; the client has no key rule of its own, so no test here shows it. Owner action 1 proves it on dev; if it is refused, **block** and report before `plan-34` is built.
- Whether the host refuses a synchronous write to the response body. The plan does not rest on it: the zip is built in memory and written with `WriteAsync`.
- What the Functions host does when two functions on one route both carry `options`; the plan avoids the case.
- What the V32 copies of the two contract tests read, after plans 01 to 32; on 31's shape neither reads the provenance repository's schemas or an entry (Task 6).
- Whether `scripts/publish-provenance.sh` publishes a folder `schemas/`. Publishing is the contract's release and not this plan's; the builder says what the script would do with the folder.
- Whether a rerun sealed at its finish (R700) changes when "sealed on demand" is needed.

## Revisions (2026-12-26, after the owner's rulings and the independent review)

| Finding or ruling | Handled |
|---|---|
| R701 | Cut from the draft's Part A; one switch |
| R702, R703, R704, R705 | The route `RecordEvents`; seven common members; the log's own partition; the zip as a new route |
| R710, R711 | The bound, with no race; a copy recorded twice accepted |
| R714 | 404 for another account; the two sentences withdrawn |
| R721 | A copy in a failed job is recorded (D7) |
| R723 | A12-002's "7 days" carried to slice 6 |
| Finding 1 | Task 4: every job route refuses an id that is not a job id; the fallback answers only for a job's orchestrator; *Review Focus* 2 |
| Finding 9 | `Parse` keeps the stored hash; the chain compares it for every entry; the contract says what a chain cannot detect |
| Finding 10 | One refusal body; `Busy` is 503; the 201's shape given |
| Finding 15 | One function for each route carries `options`; two registration tests; `X-Record-Hash` exposed |
| Finding 17 | No `[Function]` attribute before Task 6 |
| Finding 18 | `JobDoor.cs` under Create; `V32/RecordRoutes.cs` under Modify, with its byte-equal guard |
| Finding 19 | The door tests the job's storage (`SchemaVersion >= 13` on every new route; corrected 2026-12-27, this row said `PackageSpecVersion >= 32`); closure tests `RecordStorage >= 13` |
| Finding 20 | The copy table has an order, the owner test first; no such deliverable is 404 on both doors (D8) |
| Finding 21 | The table says a `copy_partial`'s hash is the caller's own 32 bytes |
| Finding 22 | A selection's `textHash` is defined in `hash-definitions.md` |
| Finding 25 | No stale open-point text; D3 is marked as the plan's own choice |
| Finding 28 | The two contract tests named in Task 6; sentence ids by D13 |
| Findings 2 to 8, 12 to 14, 16, 23, 24, 26, 27 | In `plan-34-release.md` and `plan-35-release-and-log-screens.md` |

**Read after the revision (2026-12-26), for Task 4:** a job id is `Guid.NewGuid().ToString("N")`, 32 lower-case hex digits (`Jobs/ConsultGenerationJobStarter.cs:320`), so "is a job id" is that form. The orchestration fallback with no owner check answers today only while an orchestration exists for the id and no entity does: the entity is signalled before the orchestration is scheduled (`V31/V31JobStarter.cs:247, 280`), and a signal is not instant, so there can be a short window. In it the answer holds a runtime status and a cleaned failure stage and no text. A caller needs the job's id, which cannot be guessed. **Corrected 2026-12-27:** the orchestrator's name alone did not close that window for another account; Task 4 now also compares the account in the instance's input. Settled 2026-12-27: an entity's own instance id is not 32 hex digits, so `IsJobId` keeps it off the path.

## Revisions (2026-12-27, after a second independent read)

A reader who wrote none of the three plans and saw no earlier review read them against the sources. Each finding was checked against the cited code before it was applied.

| Finding | Handled |
|---|---|
| 3 | The fallback also compares the account in the instance's input; a test for another account; a block if the input cannot be read; lines on the window corrected |
| 7 | `Deliverable` may be `null`, on a `delivery` entry only (`plan-37`'s job-level entry, R749); `Parse` refuses it on any other kind; a test |
| 8 | `JobDoor.OpenAsync` takes `IAccountAuthorizer`, `IAccountStore` and a `Func<AppAccount, bool>`, as the copied check does; the storage test said as it is; `RefuseAsync` |
| 12 | The fact on `options` corrected (`Operator/Drain` carries none); the row store's conflict line named, and an insert that logs no hash added, with a test; the writer checks the chain before it appends (`Broken`) |
| From area 15's read | "Sealed lazily" corrected: a job that ran is sealed at its end; only a cancel, a failed start or a failed seal is lazy |
| Findings 1, 2, 4, 5, 6, 9 | In `plan-34-release.md` |
| Findings 10, 11 | In `plan-35-release-and-log-screens.md` |

## Revisions (2026-12-27, after the third independent read)

A third reader, who wrote none of the plans, read them as revised. Each finding was checked against the cited source before it was applied.

| Finding or ruling | Change |
|---|---|
| 3 | The storage test is stated once: `JobDoor.OpenAsync` takes the least storage, 12 from the two record routes and 13 from every new route; the fact that the V32 record routes test `>= 12` is in the facts table; two tests; the first Revisions table's row for finding 19 corrected |
| 8 | The members' order is `ToJson`'s, for a route's answer only; rows and `events.json` are canonical; `Parse` is order-free and "misplaced" is gone; a test |
| 9 | A guess, not decided: the zip is built in memory and written with `WriteAsync`, as the record route writes (`RecordRoutes.cs:155`), so the plan does not rest on what the host does with a synchronous write; `RecordArchive.Build` returns bytes; Verification 3 is on dev |
| 12 | What the read and the zip answer for a job not terminal; `JobDoor` is `internal`; the bar-in-a-key test is said to prove nothing about the service, and Owner action 1 proves it on dev; the new insert is named `InsertEventAsync`; the entity's instance id is settled; `OneFunctionForEachRoute_CarriesOptions` is over this area's routes only |
| 13, R908 | A broken chain answers 500 with the code `log_broken`; a row in the copy table; a test |
| 17 | The Spec line lists R749, R854 and R908; the line citations of plans 30, 31 and 32 corrected |
| Findings 1, 2, 4, 6, 10, 11, 14, 15 | In `plan-34-release.md` |
| Findings 5, 7 | In `plan-35-release-and-log-screens.md` |
| Finding 16 | Design passages; reported to the planning agent |
| The cross-plan pass after the third read | The carried-items citations into plans 30, 31 and 32 are by passage, since those plans' lines moved |

## Revisions (2026-12-28, after the fourth independent read)

A fourth reader, who wrote none of the plans, read them as revised. Each finding was checked against the cited source before it was applied.

| Finding or ruling | Change |
|---|---|
| 2, R926 | An entry's `delivery` struct holds the stored words and is made with `plan-30`'s `RecordWords`; `reason` is a sentence or the one code `text_deleted` |
| 14, R935 | The log's read carries `Cache-Control: no-store` from its own shell, until `plan-42`'s mechanism covers it |
| 15, R935 | Row 3a of the copy table: a record that cannot be sealed answers 500 with the code `seal_failed`, so the page stops |
| 16 | D12 names the two new shared files; row 7a says where a broken chain is met for a blocked deliverable |
| Findings 1, 3 to 13 | In `plan-34-release.md` and `plan-35-release-and-log-screens.md` |
| Cross-plan pass after the fourth read (2026-12-28) | An entry's `delivery` struct is `plan-30`'s `DeliveryRow.DeliveryStruct(RecordNames.As32)`; the schema's result words are added in one place, `plan-34`'s Task 1 |
| Cross-plan pass after the fourth read (2026-12-28) | Citations of other plans by line number are replaced by the decision, task or section they name |
| R964 | An entry's `reason` may also be `plan-34`'s code `tries_spent`, and is never `null` on a `failed` entry |

## Revisions (2027-01-02, the fifth read)

| Finding or ruling | Change |
|---|---|
| R1012 | This plan is area `16`; the second and third plans are areas `16b` and `16c`. The "not checked" note on the branch name is gone; Owner action 4 gives the two commands |
| 1 | `event.schema.json` is in a new folder `schemas/` of the provenance repository, with its `$id` (D14; ruled since, R1045) and the check script widened; Task 6 says that neither contract test of an earlier plan turns and adds two tests of its own |
| 2 | R683's condition reads "no job below 32 can start" |
| 3 | `RecordArchive.Build`'s `completedAtUtc` is the timestamp of both zip entries; a test |
| 4; R1035 | D3 is ruled: `atUtc` is in the record's clock form |
| Commits | Subjects as the runbook gives them; signed by the build user's key, as `plan-03`'s Global Constraints say |

## Revisions (2027-01-02, the first sentences sitting)

| Source | Change |
|---|---|
| The first sentences sitting, 2027-01-02 (R1101) | **R1089:** the copy door's `no_row` sentence is "This document couldn't be found in the job.", in the copy table's row 4 and in D8, in place of "The job has no row with that key."; every other answer of the copy door that R1089 lists is clear as drafted and is not changed. **R1100** (which amends R1067): row 6 says what the A12-002 sentence is at 32, "The text was deleted after the job finished. Its hash is kept.", with no number of days, and that this plan does not rewrite the list's copy (R1101). The Slice 6 line and the Spec line follow. Wording only: no code, status or order changes |
