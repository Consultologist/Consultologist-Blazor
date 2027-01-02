# specVersion 32 the release of a blocked deliverable Implementation Plan (Milestone 40, area 16b: the second pull request of area 16)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 16 in one plan. The owner ruled its sixteen open points (R701 to R716), and R701 cut the area into three pull requests; this is the second. An independent reviewer, who did not write the draft, then read it against the rulings, the design and 31's code; its findings are applied here and the owner ruled the seven points they raised (R717 to R723). Nothing was run by the reviewer; every finding is from reading. A second independent reader read it on 2026-12-27; its findings are applied, and the owner ruled the two points it raised (R855, R856). A third independent reader read it on 2026-12-27 as revised; its findings are applied, and the owner ruled three points for this area (R908), then two more that the revision left (R917, R930). A fourth independent reader read it on 2026-12-28 and walked the release's states by hand; its findings are applied, and the owner ruled four points for this area (R932 to R935). A fifth reader read it on 2027-01-02 against the sources; its findings are applied, and the owner ruled its two points (R1033, R1034). The section *Revisions* at the end lists what changed.

## Context

Area 16 is "Review, release, the recorded copy and the log" (`milestone-size.md`), slice 5 (#1609). This is its second pull request (R701), built on `plan-33-events-log-and-copy.md`: the log, its writer, the door and the rule that an id which is not a job id is nobody's all exist. `plan-35-release-and-log-screens.md` follows with the screens.

**What this plan holds (#1524):** the release door; the reason's text; the `release` entry; the send after the seal, its `delivery` entries, its retries and its alert; what account closure and a drain do with a release; a released blocked deliverable offered as a previous-run input through the Api; the example package `release`.

**A release is an override of a safety check by a named person.** No ruling limits which checks may be released (`review-delivery.md`, ruling 3). What the rulings do fix is who may do it (R717), that it is recorded for life with a hash of the reason (R284), and that the sealed record is never changed (ruling 7).

**Not this plan's:** every screen (plan 35); `bodyHash` and `attachments`, R189, Sent Items, R190, R191 and R715's three rulings (area 17); the previous-run picker (area 19, R713); every sentence's wording (slice 6).

The build is run by factoryctl into `m40-build`, as area `16b` on branch `m40-area-16b` (R1012: the second plan of an area takes the area's id with a `b`). The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** the job's own account, with the standing to start a job, can release a blocked deliverable of a completed 32 job with a written reason; the release is one chained entry, the document is sent as the job would have sent it, and each send is an entry too.

**Architecture:** the door records the release: it writes the reason to one text blob, appends the entry through `plan-33`'s writer with the "not yet released" rule decided inside it, and schedules a small orchestration. That orchestration first reads the log and leaves out every kind that already has a `delivery` entry (R855), then reuses 32's delivery runner with one made-up released outcome; its inputs, outputs and history hold ids and outcomes only, and the send activity reads the text and the address itself at each attempt. Once a try has started a send it never ends failed and is never followed by another try (R932). Six facts of the Durable backend are proved before anything is written (Task 1, R1033). Each piece is then written and not reachable; one task registers the functions (R331, R332).

**Tech Stack:** .NET 10, Azure Functions isolated worker, Durable Functions, Azure Tables and Blobs, xUnit, NSubstitute. No new package.

**Spec:** `docs/customizable-workflow/m40/review-delivery.md`; `design-32/07-checks-deliverables-delivery.md` §§ 5 to 10; `08-record-and-patient-data.md` §§ 7, 9 and 11; `clinician-sentences.md`, "Release and copy"; `design-rulings.md`, R23, R26, R35, R41 to R45, R107, R166, R201, R237, R284 to R286, R331, R332, R683, R701 to R728, R743, R744, R746, R747, R749, R855, R856, R879 to R881, R891, R908, R917, R926, R930, R932 to R936; `package-questions.md`, P37 to P41; `plan-33-events-log-and-copy.md`, `plan-30-record-names.md`, `plan-03-line-endings.md`, `plan-01-scaffold.md`. Also `design-rulings.md`, R964, R1012, R1033, R1034, R1089, R1100, R1101.

## Counted and read for this plan (2026-12-26)

Counts are on 31's shape. Nothing of 32 exists.

| Fact | Basis |
|---|---|
| 25 fixture packages hold 4 checks, all `terms_subset`, in two packages, and 64 deliverables, 4 with a `check`. Every delivery list is `["pdf"]`, so no fixture runs two kinds of one deliverable | counted, and re-counted by the reviewer and the fourth reader |
| A deliverable is blocked in one place, with its composed hash kept: the gate did not complete (S08-008), or completed with `pass` not `true` (S08-007). Which of the two is told only by the check's own row and by the sentence in `stateReason` | read, `V31/Run/PlanRunner.Deliverables.cs:87-118` |
| A blocked deliverable's text is in the job's text blob and is offered when it hashes to `composedHash` | read, `Api/V31/RecordRoutes.cs:165-196` |
| The blob store writes only the parts `produced` and `settled`, `ReadTextAsync` merges only those two, and it deletes only by a job's whole `text/` prefix | read, `V31/RecordBlobStore.cs:15-33, 119-147` |
| The sweep deletes a job's `text/` prefix once, signals `DropText`, and never lists a job whose `TextDroppedAtUtc` is set. It purges the instance whose id is the job id, and no other. Its clock is the account's `retention.outputDays` | read, `V31/RecordRetention.cs:36-55`; `Jobs/TextRetentionSweep.cs:99-131, 176-179, 208, 348-362` |
| The sweep and the sealer find a job's container through `DurableRecordJobs.AccountKindAsync` | read, `Api/V31/RecordSealer.cs:189-190` |
| The delivery address and the choice to be emailed are read at the start and held in the orchestration's input, **literally**, as `V31DeliverySettings(Address, EmailRequested)`; the password is read at the attempt. `[DurableClient]` is used inside activities today | read, `ConsultGenerationOrchestratorV31.cs:25-49`; `V31JobStarter.cs:258-274` (corrected 2026-12-27: it said "as pointers") |
| **When the start values are `null`, 31's channel reads the account's settings as they are at the attempt** | read, `Api/V31/DeliveryChannels.cs:89-91` |
| A job that came in by email delivers to the message's sender, an address matched to the account | read, `Email/EmailIntakeProcessor.cs:343` |
| `DeliveryRunner.Sends` delivers only outcomes in state `Released`; with none, and `blockedEmail` at its default `true`, it sends "No document could be sent". A bundled outcome goes through the archive branch. `DeliveryDocument` carries `Text`; a `DeliverySend` holds its documents, and the host passes the send into the activity's input | read, `V31/Run/Delivery.cs:7, 18-19, 155-183`; `DurableDeliveryHost.cs:24-25` |
| The runner writes each delivery row itself, through the `IRunRecorder` it is built with, and **calls `recorder.FlushAsync()` straight after each `recorder.DeliveryAsync(row)`**. At 31 it writes the rows only after every send is final; `plan-37` changes that for 32 (R891). **Both sends of a deliverable start at once,** before either result is known. A job that released nothing wrote one link-only send's row `delivery:<deliverable>/<kind>` into the sealed partition, for each blocked or held deliverable that has a mail kind (`email` or `pdf`); a blocked deliverable beside a released one has no delivery row (corrected 2026-12-28: it said every blocked deliverable's job wrote the row) | read, `V31/Run/DeliveryRunner.cs:31-45, 100-107, 150-177`; `V31/Run/Delivery.cs:155-160, 226-238`; `V31/Run/IRunRecorder.cs:156-165` |
| 32's `DurableDeliveryHost` is built on the job's own orchestration input and passes its `Delivery` settings to the job's send activity, so it cannot serve a release. **It turns a failed activity (`TaskFailedException`) into a failed send, `error`,** so the runner's task never faults for one; a fault of the host or the recorder that is not caught passes through the runner and fails the instance | read, `Api/V31/DurableDeliveryHost.cs:16-32`; `V31/Run/DeliveryRunner.cs:22-28` |
| 31's orchestrator raises the operator's alert itself, after the runner returns, when a row's result is `failed`: once, as `OperatorAlert(DeliveryFailed, JobId, Key: the first such row's key, Number: their count)` | read, `Api/V31/ConsultGenerationOrchestratorV31.cs:279-285` |
| An alert is `OperatorAlert(string Kind, string? JobId, string? Key, int? Number, string? FailureKind, int? Status)`. `Kind` picks a fixed sentence from six (`job-failed`, `capacity-wait`, `job-slow`, `delivery-failed`, `publish-failed`, `exporter-warning`); any other kind says "Something needs the operator." `plan-01` copies the file to `V32/` | read, `Api/V31/OperatorAlerts.cs:17-41, 112-118` |
| `DurableTaskClient.GetInstanceAsync(instanceId, getInputsAndOutputs, …)` omits the instance's input, output **and custom status** unless `getInputsAndOutputs` is `true`; the default is `false`. The drain's query sets `FetchInputsAndOutputs: true` for that reason | read, the client's XML documentation (1.24.1); `Jobs/AdminDrain.cs`, `QueryOf` and its comment; the backend not run |
| The runner's `Land` adds an attempt for `Sent` and for a failure, and none for `NotSetUp` | read, `V31/Run/DeliveryRunner.cs`, `Land` |
| `IRunRecorder` has five members: `RowAsync`, `DecisionAsync`, `DeliveryAsync`, `NoticeAsync`, `FlushAsync` | read, `V31/Run/IRunRecorder.cs:142-164` |
| In the sweep's loop over accounts, the jobs legs leave by `continue` on a failed listing and where the account's two clocks are equal, which is the default; the counter cleanup sits before them for that reason | read, `Jobs/TextRetentionSweep.cs:234-239, 262-269, 295-310` |
| The job's state holds its stamped `RecordHash`; the index store lists an account's jobs due for the text drop, due for the inputs drop, and all of them, and has no listing by drop date | read, `Jobs/ConsultGenerationState.cs:2386`; `Jobs/ConsultGenerationJobIndexStore.cs:21-37` |
| An operator alert is raised from an orchestration through an activity, and from anywhere else through `IOperatorAlerts.RaiseAsync`, which never throws for an alert it could not send | read, `Api/V31/AlertOperatorV31Activity.cs:8-22`; `OperatorAlerts.cs:45-48, 73` |
| The installed client is `Microsoft.DurableTask.Client` 1.24.1. Its own documentation of `ScheduleNewOrchestrationInstanceAsync` says: when an instance of that id exists and its status is not in `StartOrchestrationOptions.DedupeStatuses`, "a new orchestration may be recreated automatically, depending on the configuration of the backend instance store", and an existing instance in a non-terminal state "will first be terminated". It names `OrchestrationAlreadyExistsException`, and `OrchestrationQuery.InstanceIdPrefix`. `OrchestrationRuntimeStatus` has eight values; the client's own `StartOrchestrationOptionsExtensions.ValidDedupeStatuses` has seven, without `ContinuedAsNew`; `WithDedupeStatuses` took all eight and the gRPC client refused none before its network call (the fourth reader's measurement, in a scratch project, no service reached). The client turns the dedupe statuses into "replaceable = all minus dedupe", so with every status the replaceable set is empty | read, the package's XML documentation in the local cache; `build/obj/Consultologist.Api/project.assets.json`; the backend not run |
| Closure ends a job's instance only inside its test `!IsTerminal(job.Status)` | read, `Auth/AccountClosure.cs:121-134` |
| Only `Sent` and `NotSetUp` are final outcomes of a send | read, `V31/Run/DeliveryRunner.cs:190-222` |
| With no address, or emailing off, the channel answers `NotSetUp` and the send's result is, in memory, 31's word `not sent`; it is stored as `not_sent` only where `plan-30`'s `RecordWords` respells it (R926) | read, `Api/V31/DeliveryChannels.cs:89-93`; `V31/Run/Delivery.cs:198-203`; `plan-30-record-names.md`, D7 |
| A `pdf` send with no document password, or over the budget, is result `sent` with a reason: it went as the link-only message | read, `V31/Run/DeliveryRunner.cs:203-209`; R45 |
| Starting and rerunning a job need `CanStartConsults`; `CanUseApp` admits an unverified account | read, `Auth/AccountAuthorizer.cs:95-98`; `Jobs/ConsultGenerationTransport.cs:194, 594` |
| Closure ends a job's instance in a first pass over the jobs and purges it in a later pass, after the rows and the blobs are deleted; it deletes the account's blobs by the prefix `{appUserId}/`. Ending an instance does not stop an activity that is already running | read, `Auth/AccountClosure.cs:114-146, 147-149, 176-190`; the second is Durable's behaviour, from memory, not run |
| `host.json` sets no `overridableExistingInstanceStates` | read, `src/Consultologist.Api/host.json` |
| The sweep lists and deletes a job's `text/` prefix, and signals `DropText` after | read, `Jobs/TextRetentionSweep.cs:99-111`; `V31/RecordRetention.cs:36-55` |
| A drain counts only named orchestrators as producing. Whether a drain is on is `IEngineDrain.IsDrainingAsync` | read, `Jobs/AdminDrain.cs:28-32`; `Jobs/EngineDrain.cs:28-31` |
| A previous run offers a deliverable only when its row's state is `released`, in shared code | read, `Jobs/ConsultGenerationJobStarter.cs:2170-2180` |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md`, the whole `docs/customizable-workflow/package-format-v31/` folder.
- **The freeze:** nothing under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes. `V31FrozenTests` holds it.
- **R683's condition stands:** real patient data is not processed until R250's step is done and no job below 32 can start (R683, worded as R250 words it; `plan-31-kept-values.md`).
- **32 jobs only** (P38). A 31 job's blocked deliverable stays withheld, and the release door answers 404 for it.
- **What is kept, from part 08, word for word:**
  - "The record as a whole is handled as patient data for its life." (§ 7.1)
  - "A hash of a small value is patient data. … The hash of a partly copied selection (§ 9.3) and of a release reason fall under it too." (§ 7.3)
  - "the log of events: ids, times, hashes, the account's id and its email or `null`" is kept for the life of the record (§ 7.5).
  - "The release reason's text is stored with the job's text. The same sweep removes it, seven days after the job. The clock is the job's and not the release's." (§ 7.5) **The number of days is the account's own setting** (R723); every rule here uses that setting and names no number.
  - "The record is never reopened." (§ 9.1)
- **Where the reason's text may be:** the request's body, the door's memory, and one text blob of the job. **Never** in a table row, the job's entity, an orchestration's input, output, custom status or history, an activity's input or output, a log line, an exception's message, or telemetry. After the sweep the Api answers `text: null` for it, whether or not a blob is still there (R107).
- **A hash of a short reason gives the reason away.** `reasonHash` of "ok" can be found by trying. It is kept for life by R284 and handled as patient data (part 08 § 7.3); nothing here lessens that, and no log line holds it.
- **No orchestration history of a release holds a document's text or an address.**
- **A released document is sent to the address of the job's start, or not at all** (R706). The release's send never reads the account's settings as they are at the attempt.
- **A send is at least once, as the job's own delivery is,** and this plan adds no second way to send twice: a kind that has a `delivery` entry is never sent again (R855), and **a try that has started a send is never followed by another try** (R932), whether it ended completed, failed or by an operator's hand. The one way left is Durable's own: an activity that sent and is run again before its result was stored (*The release's states*).
- **Who may act, and in what order** (R717). No account, 401. An account without the standing to start a job (`CanStartConsults`), 403, before the job is read. Then the job: one that does not exist, another account's, a job below 32 and an id that is not a job id answer 404 with one body, byte for byte, through `plan-33`'s `JobDoor`. **No code of the state table is given to a caller who does not own the job.**
- **One refusal body,** `{ "error", "code" }`, as `plan-33` fixes it.
- **`[Function("…")]` names, routes and activity names are deployed contracts.** No route begins with `Admin`. Every HTTP function applies `FunctionCors`; the release route's one function carries `options`. **No `[Function]` attribute, on the door, the orchestrator or an activity, is written before Task 7.**
- **Shared code changes only where D14 names it,** each for a 32 job alone. The guard `SharedRecordTests.A31Header_IsByteEqualToTodays` passes at every task.
- **Storage stays 13** (R217). A release does not change the sealed row (ruling 7), how long the text is kept (R35), or the job's status.
- **Fictional inputs only,** in every test, fixture and run on dev.
- Every task ends with `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` green; Task 1 changes no file and is the one exception. Commits are signed by the build user's key and their subjects follow the runbook's; nothing is merged, tagged, released or deployed by the session.

## What is built

### The door

`POST ConsultGenerationJobs/{jobId}/Release`, function `ReleaseConsultGenerationJobDeliverable`, body `{ "deliverable": "…", "reason": "…" }`. It answers the first of these that fails, in this order:

| # | Check | Answer |
|---|---|---|
| 1 | the account, its standing to start a job (R717), and that the job is the account's 32 job | 401, 403 or 404 |
| 2 | the host is not draining (R718) | 503, `draining`: a draft, "The service is being updated. Try again in a few minutes." |
| 3 | the body: both members, no other | 400, `bad_request`, with the member's name, never its value |
| 4 | the reason, after its line endings are made `\r\n` by `plan-03`'s `LineEndings` and white space is trimmed from both ends, is not empty and is at most 2,000 code points (R707, R708) | 400, `reason_empty`: "Write a reason before you release the document."; `reason_too_long`: a draft, "The reason is too long. Use at most 2,000 characters." |
| 5 | the job is terminal | 409, `not_sealed`: "The record isn't sealed yet." |
| 6 | the job's status is `completed` (R43; a cancelled job is refused as a failed one is) | 409, `job_failed`: "This document can't be released because the job failed." |
| 7 | the deliverable has a row | 404, `no_row`: "This document couldn't be found in the job." (ruled 2027-01-02, R1089; `plan-33`, D8) |
| 8 | the row's state is `blocked` | 409, `not_blocked`: "This document is not blocked." |
| 9 | the job's text exists, and the stored text hashes to the row's `composedHash` | 409, `text_deleted`: "This document can no longer be released: its text was deleted." (R723: no number of days; ruled so 2027-01-02, R1100) |
| 9a | the deliverable's kinds can be read from the compiled package (`Releases.KindsOfAsync`; R933) | 409, `package_unavailable`: a draft, "This document can't be released: its workflow can't be read. Tell the operator." Nothing is written |
| 10 | the log holds no `release` entry for the deliverable (R42), decided inside the writer | 409, `already_released`: "This document has already been released." |
| 11 | the writer answers `Busy` (five conflicts, `plan-33`) | 503, `busy`, with `plan-33`'s code and a draft sentence, "The release couldn't be made just now. Try again." |
| 12 | the writer answers `Broken` (the chain does not hold) | 500, `log_broken`, with the record's "not available" sentence (`plan-33`; R908 gives the code) |

**The state table, by what the deliverable is:**

| The deliverable | Result |
|---|---|
| blocked by a check that completed and failed | released; `block` is `check_failed` |
| blocked by a check that did not complete | released; `block` is `check_not_run` |
| already released by an entry | `already_released` |
| `released`, `held`, `failed` or `skipped` on its row | `not_blocked` |
| in a job that is still running or delivering | `not_sealed` |
| in a job that failed or was cancelled | `job_failed` |
| blocked, with its text swept | `text_deleted` |
| blocked, in a job whose compiled package can no longer be read | `package_unavailable` (R933) |

**Why check 9a (R933).** The compiled store can refuse a package long after the job ran: a deleted version, or one that is not for this engine after a model swap (`V31/CompiledPackageStore.cs:225-232`; R877). A release cannot be undone (R42). Before R933 the door wrote the entry and answered 201, and the send was then never scheduled, with nobody told. A deliverable whose kinds are read and are none is released as before: it has nothing to send, and the release still stands for a previous-run input.

Then, in this order:

0. **The record is sealed on demand.** The entry needs `recordHash`, and a job that ran is sealed only best-effort at its end (`plan-33`, facts). So before step 1 the door calls 32's sealer, as `plan-33`'s copy door does; it answers the existing seal when there is one. A seal that fails answers the record route's own 500, and nothing is written.
1. **The reason's text is written** as one text blob of the job, in the container the sweep clears (resolved as the sweep and the sealer resolve it, `DurableRecordJobs.AccountKindAsync`), under the job's `text/` prefix, key `release:<deliverable key>:<reasonHash>`, part `reason`, as `{ "content": "<the reason>" }`. `reasonHash` is `CanonicalJson.HashText` of the stored text.
2. **The job is read again.** If `TextDroppedAtUtc` is now set, or the deliverable's text is gone, the door deletes the reason's blob and answers `text_deleted`, and no entry is written. So a release that crosses the sweep leaves no text behind (R107).
   - **The sweep looks again (R880).** Step 2 cannot see a sweep that listed the job's `text/` prefix before the reason was written and signalled `DropText` after the re-read. So `TextRetentionSweep.RunOnceAsync` (shared, not frozen) gets one more leg: for each index row with `RecordStorage >= 13` whose `TextDroppedAtUtc` is set and lies within the last two days (`SecondLookDays`), it calls the record blob store's `DeleteTextAsync` for the job again. The delete is idempotent. It signals nothing and purges no job's own instance; since R908 it also purges the job's finished release instances, where every kind of the release has its entry (R917; see *Account closure and the drain*). A row below storage 13 is never taken, so for 31 and older jobs the leg does nothing: it is named as a shared change with no effect on them. Two days covers a missed daily run; a reason cannot be written later than that, since the door refuses once `TextDroppedAtUtc` is set. A stray reason is then gone at the next sweep, not at the account's lifecycle rule.
3. **The `release` entry is appended.** `block` is read from the check's row, never from the sentence in `stateReason` (D6).
4. **The send is scheduled** (below).
5. **The answer** is 201 with `{ "entry": {…} }`.

**A reason whose entry was not written.** When the writer answers `Busy` or `Broken` (checks 11 and 12 are met at step 3), the blob of step 1 stays. It is under the prefix the sweep deletes, and the read route serves a reason only beside an entry whose `reasonHash` it matches, so it is never served. A later release with the same reason writes the same key.

**The loser's blob.** A request that loses check 10 deletes its blob **only when its `reasonHash` differs from the recorded entry's.** A double click, a retry after a lost 201 and a replayed request carry the same reason and so the same key; deleting it would delete the winner's text.

**A replayed request** from the job's own account meets `already_released` and changes nothing. From another account it meets the 404.

### The blob store

`Api/V32/RecordBlobStore.cs` gains the part `reason` for writing, a read of one blob by key and part, and `DeleteOneAsync(key, part)`. `ReadTextAsync` still merges only `produced` and `settled`, so a reason never reaches a row's offered text. **The door never calls `DeleteTextAsync`,** which deletes all of a job's text; a test holds it.

### The reason in the read route

`plan-33`'s read route gives `text: { "reason": "…" }` on a `release` entry only to the job's own account, only while the job's `TextDroppedAtUtc` is not set, only while the blob exists, and only when the stored text hashes to the entry's `reasonHash` (R107, R709). Otherwise `text` is `null`. No screen shows it in Milestone 40.

**Once the job's text is dropped, the reason is never served, and a reason blob found then is deleted** by the read, with `DeleteOneAsync`. The door's re-read (step 2) cannot close every timing: the sweep lists the prefix, deletes, and signals `DropText` afterwards, so a reason written after the listing and re-read before the signal stays, and the sweep never lists that job again. The read route closes it for what is served, and removes the blob at the first read after the drop. A reason nobody reads again is removed by the sweep's second look at its next pass (R880; step 2 above), not at the text account's lifecycle rule.

### The send after a release

- **One orchestration for each try:** `ConsultGenerationReleaseOrchestratorV32`, instance id `<jobId>|release|<the entry's number>|<try>`, with `<try>` from 1 to 3; input `{ JobId, AppUserId, Deliverable, EntryNumber, Try }`. Every schedule of a release passes `StartOrchestrationOptions.DedupeStatuses` holding **every status the client lists as valid** (`StartOrchestrationOptionsExtensions.ValidDedupeStatuses`, seven; `ContinuedAsNew` is not among them and a release never continues as new), so an id that exists in any state is never created again and never terminated; the client then throws `OrchestrationAlreadyExistsException`, which is caught and treated as scheduled.
- **It first reads the log** (R855). `load-release-v32` returns, beside what it returned before, the kinds that already have a `delivery` entry after the release entry. The orchestration gives the runner only the kinds that have none. With none left it ends, having sent nothing. So a later try, a restarted instance and a second caller never send a kind that is already recorded.
- **It marks itself before the first send (R932).** When at least one kind is left to send, the orchestration sets its custom status to `{ "sendsStarted": true }` and only then runs the runner. The status holds that flag and nothing else. From that point the try is one "in which a send may have been accepted": the mark is set before the send and not after it, because a try ended by an operator's hand cannot be asked afterwards whether its running activity sent (ending an instance does not stop an activity), and a send whose activity never answered may have gone (R936 rules the same for a job).
- **A try that has started a send never ends failed (R932).** The orchestrator runs the runner, the entries' writes and the alert below inside one `try`. On any fault there after the mark, it alerts the operator (`alert-operator-v32`, kind `release-unrecorded`) with the job, the entry's number and each kind that has no `delivery` entry it knows was written, and **ends completed**. A fault before the mark (for example `load-release-v32` threw) fails the instance as before, and that try sent nothing.
- **The entry's write does not fail the instance** (R855). `write-release-delivery-v32` is called with Durable's retry (five tries with a doubling wait from 5 seconds; R879). The send's outcome is already in the instance's history, as an outcome and no text, so a replay or a retried write never sends again. When the retries are spent, **`ReleaseRecorder.DeliveryAsync` catches the failure, alerts the operator (`alert-operator-v32`, kind `release-unrecorded`) with the job, the entry's number and that kind, and returns.** So the runner's loop goes on to the rows of the other kinds, and the instance **ends completed, not failed**: before R932 a failed instance would have made R720's table schedule the next try, and that try would have sent again. The case left is a document that was sent and has no `delivery` entry; the operator is told of it, kind by kind, and the log does not show it. It is said in the contract.
- **The operator's alert for a failed send (R41).** After the runner returns, where a row's result is `failed`, the orchestrator alerts the operator once for the release, with the copied kind `delivery-failed` and 31's own fields (the first such row's key; their count as `Number`), as 31's orchestrator does for a job (the facts table). A row that is `failed` with the reason `text_deleted` raises none: the text went by the account's own retention, and nothing is wrong that an operator can mend (R964).
- **The alerts' kinds.** `Kind` picks a fixed sentence from a closed list, and none of the six copied kinds says what a release's alert must (the facts table), so `V32/OperatorAlerts.cs` gains three, each with a draft sentence for an operator, not a clinician. `release-unrecorded`: a released document may have gone and has no `delivery` entry (R879's spent write; R932's fault after the mark, and its try ended failed or by hand); "A released document may have been sent and is not in the log." `release-unreadable`: the kinds cannot be read (R933); "A release cannot be sent: its workflow cannot be read." `release-failed`: the tries are spent (R720); "A release could not be sent." In each of the three, `JobId` is the job, `Number` is the release entry's number, and `Key` is the delivery row keys `<deliverable>/<kind>` of the kinds concerned, joined by a comma; for `release-unreadable`, whose kinds are not known, `Key` is the deliverable's key alone. `delivery-failed` is never used for any of the three cases: it would tell the operator a document did not go when it may have.
- **What the release passes to the runner as its recorder:** an `IRunRecorder` of its own, `ReleaseRecorder`, built on the release's orchestration context. Its `DeliveryAsync` calls only `write-release-delivery-v32` (with R879's retry, and the catch above). **Its `FlushAsync` does nothing and never throws:** the runner calls it after every delivery row (the facts table), and a throw there would fail the instance after the first entry, with a second kind already sent and unrecorded, so that the next try would send it again. `RowAsync`, `DecisionAsync` and `NoticeAsync` throw, since a release records no row, decision or notice; the interface has those five members and no other (the facts table); a member an earlier plan added to the V32 copy throws too, and is named in the pull request. The job's sealed row `delivery:<deliverable>/<kind>` is never written again: the record is not reopened.
- **When a row is written** is the runner's: after every send is final at this plan's time, and as soon as a destination's result is final once `plan-37` has built R891. `ReleaseRecorder` holds under both, since each `DeliveryAsync` is one entry's write and none of them throws.
- **The host the runner is given** is a new `ReleaseDeliveryHost : IDeliveryHost`, built on the release's orchestration context and `ReleaseOrchestrationInput`. Its `SendAsync` calls `deliver-release-v32` with the job, the account, the deliverable's key and the kind, and nothing else, **and catches a failed activity (`TaskFailedException`) and returns a failed send, `error`, as 32's own host does** (the facts table): the two sends start at once, and without the catch one kind's storage fault would fault the runner with the other kind already sent. Its `DelayAsync` is a durable timer, as 32's own host. 32's `DurableDeliveryHost` cannot be reused (the facts table).
- **It reuses 32's `DeliveryRunner`,** given **one made-up outcome**: the deliverable in state `Released`, its bundle `null`, its text `null`; and `blockedEmail: false`. So the "No document could be sent" message can never be sent for a release, the folder's bundle is not applied (P40, E73), and the message is an ordinary delivery message (R44).
- **The host sends ids only.** 32's `DeliverySend` for a release carries the deliverable's key and the destination's kind, and no text. `deliver-release-v32` makes one attempt: it reads the text blob and checks it against `composedHash`; reads the address and the choice from the input of the job's own orchestration instance (R706), which for an emailed job is the message's sender (R722); reads the password at the attempt, as today. **It never takes the channel's fallback to the account's settings at the attempt** (the facts table): when the job's instance is gone the outcome is `TextDeleted`, since the sweep purged it with the text; when the instance is there and its input cannot be read, or holds no delivery settings, the attempt is a failed attempt and is tried again as any other.
- **A send whose text is gone is final** (R719): 32's runner gains a third final outcome, `TextDeleted` (appended **last** in `DeliverySendResult`, which sits in activity outputs in Durable histories), recorded once as a `delivery` entry with result `failed` and reason `text_deleted`, with no further try. **It adds no attempt,** as `NotSetUp` adds none (the facts table), and the attempts made before it stay: `plan-30`'s `RecordWords.DeliveryAttempt` is a closed map and is given no new word. The job's instance purged by the sweep is the same case, since the text went with it.
- **Other results follow the job's own delivery:** three attempts in the 15-minute window (R41); `emr` and `zip` have no channel and give `not_sent` (P39); no address, or emailing off, gives `not_sent`; a folder without `pdf`, or an account with no document password, gets the link-only message (R45), recorded as `sent` with the runner's reason. **A kind with no channel is judged before the text is read:** with the text swept, an `emr` kind is still `not_sent`, never `failed` with `text_deleted`.
- **A send that failed its attempts is not tried again (R934).** The runner gives `failed`, the entry is written, every kind then has an entry, and no read schedules another try. R720's "scheduled again" means an orchestration that failed before it started a send, never a send that failed its three attempts: there is no second Release button (R41), and nine attempts are not made.
- **`load-release-v32`** returns, with no text and no address: the deliverable's key, its title, format, folder and kinds from the compiled package, and the job's limits.
- **A `delivery` entry is written once for each destination,** by `write-release-delivery-v32`, with `account` `null`. The activity seals on demand first, as the door does, since the writer needs `recordHash`. **The entry's `delivery` struct is made by `plan-30`'s row writer, with `RecordWords`** (R926): the runner hands the recorder an in-memory row that holds today's words (`not sent`, `sent link-only`, an attempt's `failed: <kind>`), and the entry stores the respelled ones (`not_sent`), exactly as a 32 delivery row does. `reason` is the runner's sentence unchanged, or the one code `text_deleted`, which `event.schema.json` lists beside the result words `sent`, `not_sent` and `failed`. **What the activity does when it cannot write:** it throws, so that R879's retry acts, when the writer answers `Busy` or `Broken` or the seal fails, with the code in the failure and no entry content; it returns without writing only when its own rule refuses a second entry, or the job is gone. An activity may run twice, so its rule refuses when the log already holds a `delivery` entry for that deliverable and kind after the release entry.
- **The writing activity refuses when the job is gone.** Before it appends it reads the job's index row; with none, it writes nothing and returns. So an activity that outlives an account's closure cannot put an entry into a partition closure deleted. The send activity makes the same read before it sends, and for a job that is gone it sends nothing and answers the final outcome `TextDeleted`, so the runner makes no further attempt; the write activity then writes nothing.
- **What stays at least once.** A send activity that runs, sends, and is run again by Durable before its result is stored sends twice. **The same stop can leave `failed` in the log for a document that went out:** when the second run finds the text gone, or fails its attempts, the entry says `failed` though the first run sent. The job's own delivery has both properties today; this plan does not change them and says both in the contract.

### The release's states (walked 2026-12-28, after R932 to R935)

A deliverable with two kinds, `email` and `pdf`; release entry number N. "Read" is a GET of the log by the owner. Each row says what the next read or the next try does.

| Where it stops | What happens next | Sent twice? | "failed" for a sent document? |
|---|---|---|---|
| The host stops after the reason's blob, before the entry | Nothing is owed. The blob is never served and goes with the sweep | no | no |
| The host stops after the entry, before the schedule; or a drain skipped the schedule | The next read finds no instance and schedules try 1. With no read, nothing is sent; the release stands and the page's next load is a read | no | no |
| The 201 was lost and the page asks again | Check 10 answers `already_released` and schedules nothing; the page reads the log, and that read schedules | no | no |
| Two reads both see "none" | One instance, by the dedupe option (the backend not run while planning; Task 1 proves it or blocks) | no | no |
| The host stops inside `deliver-release-v32`, after the mail service accepted and before Durable stored the result | Durable runs the activity again | **yes: Durable's own at-least-once, as a job's delivery has it; said in the contract** | **yes, in that one case:** the second run can find the text gone or fail its attempts, and the entry then says `failed`. Not closed by this plan; said in the contract |
| The host stops after `email` is sent and stored, while `pdf` waits to retry | The instance replays from its history; `email` is not sent again | no | no |
| `pdf`'s activity throws (a storage fault before its channel) with `email` already sent | `ReleaseDeliveryHost` catches it: a failed attempt of `pdf`, retried in the window. The runner does not fault | no | no |
| Any other fault in the orchestration after the mark `sendsStarted` | The orchestrator catches it, alerts the operator with each kind that has no entry, and ends completed (R932). A read finds "completed" and does nothing | no | no: the log shows no entry for that kind, and the alert is its record |
| An operator ends a running try by hand, or it fails outside the orchestrator's `try`, after the mark | The table finds the mark, read with the instance's inputs and outputs fetched: no further try and no `failed` entry; the operator is alerted once (R932). The ended try's running activity may still finish its one send | no | no |
| A try fails before the mark (`load-release-v32` threw) | The next read schedules the next try; after try 3, `failed` entries and an alert. No try sent anything | no | no: nothing went |
| The host stops after `email`'s entry is written, before `pdf`'s | Replay; a second write of `email`'s entry is refused by its own rule; `pdf`'s is then written | no | no |
| The write of `pdf`'s entry never succeeds (R879) | Alert for `pdf`; the instance ends completed; the second look does not purge it (R917) | no | no: no entry, and the alert is its record |
| Every attempt of `pdf` fails in its window | `failed` is written for `pdf`, truly; every kind has an entry; no further try (R934) | no | no |
| The sweep drops the text while a try waits to retry `pdf` | The next attempt finds the text or the job's instance gone: `TextDeleted`, final, `failed` with `text_deleted`. True: `pdf` did not go | no | no |
| The sweep ran and the release never had an instance | A read schedules try 1; both kinds end `failed`, `text_deleted`. True | no | no |
| The sweep ran, and try 1 had ended failed or by hand after the mark | The table finds the mark and schedules nothing (R932); the instances are kept (R917) | no | no |
| The second look purged a finished release | Every kind has an entry, so a read takes no row of the table | no | no |
| The kinds cannot be read at a read (the package became unreadable after the release), and the job's text is still kept | Nothing is scheduled or appended; the operator is alerted once; the next read tries again (R933). The alert's own instance is never taken for a try, so once the package reads again try 1 is scheduled | no | no |
| The kinds cannot be read at a read, and the job's text has been dropped | Nothing is scheduled, appended or alerted (R1034): nothing can be sent any more. A release that finished long ago raises no alert when its History is opened | no | no |
| The Durable client throws inside `EnsureScheduledAsync` | The fault is caught and logged; the door still answers 201 and the read still answers its entries; the next read tries again | no | no |

So two rows answer yes, and both are the same stop: Durable running a send activity a second time. Every other path to a second send or to a false `failed` is closed by the log read at a try's start (R855), the mark before the first send (R932), the host's catch, and the purge's condition (R917).

### A release whose try failed before it sent, or never started (R720, R932, R934)

`Releases.EnsureScheduledAsync` is called by the release door and by the log's read route. Both are HTTP routes, so it cannot call an activity: each of its alerts is raised through the one-step orchestration below (*An alert raised once*), and it reads a deliverable's kinds itself, with `Releases.KindsOfAsync`, the same read of the compiled package that `load-release-v32` makes (the job's state names the package and its `resolveHash`; `Jobs/ConsultGenerationState.cs:2343`). Where the kinds cannot be read it schedules and appends nothing for that entry, logs the job's id, **and alerts the operator once** (R933, which refines R930; *An alert raised once* below); the next read tries again. **Where the kinds cannot be read and the job's `TextDroppedAtUtc` is set, it alerts nobody** (R1034, which narrows R933): it schedules and appends nothing and logs the job's id as before, since nothing can be sent any more, and a package can stop being readable long after a release finished. Since the door now refuses such a release (check 9a), this is the case of a package that became unreadable after the release. **The entries it appends need `recordHash`:** it calls 32's sealer on demand, as the door does, which answers the job's existing seal (the job's state holds the stamped `RecordHash`, the facts table); where the seal fails it appends nothing and the next read tries again. A deliverable with no kinds has nothing to send and is left alone. **While the engine is draining it does nothing** (R856): a read during a drain starts no send, so a drain can settle; the next read after the drain ends heals. A release made just before a drain began, whose schedule the drain skipped, is healed the same way. Otherwise, for each `release` entry that does not yet have a `delivery` entry for every kind of its deliverable:

| The newest instance of the release | What is done |
|---|---|
| none | try 1 is scheduled |
| running, pending or `Suspended` | nothing |
| `Failed` or `Terminated`, **its custom status does not say `sendsStarted`**, and its try is below 3 | the next try is scheduled: that try sent nothing |
| `Failed` or `Terminated`, its custom status does not say `sendsStarted`, and its try is 3 | the operator's alert is scheduled first (cause `spent`; *An alert raised once*). Then a `delivery` entry with result `failed`, the fixed reason word `tries_spent` (R964; never a `null` reason) and no attempts is appended for each kind that has none, made with `RecordWords` as every entry is, **through the writer with the write activity's own rule as `decide`,** so a second caller's append is refused. True: no try sent anything |
| `Failed` or `Terminated`, **and its custom status says `sendsStarted`** (R932) | **no further try, and no `failed` entry.** The operator is alerted once (*An alert raised once*), with the job, the entry's number and each kind that has no entry. This is a try an operator ended by hand, or one that failed outside the orchestrator's own `try` |
| completed | nothing |

**The newest instance is the try with the highest number that exists.** It is found by asking for `Releases.InstanceIdOf(jobId, entryNumber, 3)`, then 2, then 1, each by its id. It is never found by the prefix query: an alert's instance is under the same prefix, is not a try, and is `Completed`, so taken for a try it would stop try 1 for ever.

**The mark is read with the instance's inputs and outputs fetched.** `EnsureScheduledAsync` asks for each try with `GetInstanceAsync(id, getInputsAndOutputs: true, …)`: the client omits the custom status otherwise (the facts table). A try's input and output hold ids only. Every try is scheduled with an input, so **a `Failed` or `Terminated` try whose `SerializedInput` comes back `null` was read without them, and is treated as one that says `sendsStarted`:** no further try, no `failed` entry, and the `ended` alert. A mistake here fails towards a document not sent, never towards one sent twice. Task 1 proves the mark is read back, or blocks.

**A fault inside `EnsureScheduledAsync` never fails its caller.** Every exception but cancellation is caught there and logged with the job's id and the exception's type, never its message. The door still answers 201, since the release is recorded and cannot be undone, and the read still answers its entries; the next read tries again.

**An alert raised once, from a route.** `IOperatorAlerts.RaiseAsync` keeps nothing, and a read comes at every History page, so an alert raised from `EnsureScheduledAsync` would be raised at every read. Its three alerts are therefore raised through a one-step orchestration with a fixed id: `ConsultGenerationReleaseAlertOrchestratorV32`, instance id `<jobId>|release|<the entry's number>|alert|<cause>`, scheduled with the same dedupe option as a try. The cause is `kinds` (the kinds cannot be read; alert kind `release-unreadable`), `ended` (a try that started a send ended failed or by hand; `release-unrecorded`) or `spent` (the tries are spent; `release-failed`). It calls `alert-operator-v32` with the alert built as *The alerts' kinds* says, and ends. A second schedule of the id throws `OrchestrationAlreadyExistsException`, which is caught: the alert was raised. Its input holds the job, the entry's number, the deliverable's key, the cause and the kinds, and nothing else. It is under the release's prefix, so closure ends and purges it; the second look leaves it, since R917 purges nothing of a release with a kind lacking its entry; the drain does not count it as producing, and nothing schedules it while draining (R856). The `spent` alert is scheduled before the seal is asked for and before the entries are appended, so a stop between the two loses no alert and two reads at once raise one; once the entries are there the case is over. The mechanism is this plan's own; R932 and R933 rule only "alerts" and "once".

**The read route is a GET that can start a send.** That is the healing R720 rules; it is said in the contract and in `engine-v32.md`.

**Who heals** (R908). The read needs `CanUseApp`; the release needed `CanStartConsults` (R717). An account that was allowed to release and is not verified now heals its own earlier release by reading the log. That is accepted, since the release itself was allowed, and the contract says so.

**Two callers that both read "none".** The plan rests on a stated option, not on the backend's default (the facts table):

- `EnsureScheduledAsync` asks for the instance by its id just before it schedules, and schedules only when there is none.
- Every schedule passes `DedupeStatuses` holding every status. Each try has its own id and is never meant to run twice, so a second schedule of an id in any state throws `OrchestrationAlreadyExistsException`, which is caught and treated as scheduled. No instance is recreated, and none is terminated.
- Two callers that slip between the read and the schedule therefore give one instance. The instance that runs reads the log first (above) and sends only kinds with no entry.
- **Not run while planning:** what the Azure Storage backend does with the option set. The builder proves it in Task 1 (R1033), **in a throwaway function host outside the solution** (no `[Function]` attribute exists in the solution before Task 7, and nothing of this branch is on dev before the merge): scheduling an id that is pending, running and completed, with the option. The case to try first is the one the client makes of it: an empty set of replaceable statuses, which a host could read as "no policy given" and fall back to its default (the fourth reader's guess, from the client's documentation). If any of the three is created again or terminated, **block**.

### Account closure and the drain (shared code)

- **Closure,** for a job with `RecordStorage >= 13`, in closure's own two passes: in the first pass it ends every running instance whose id begins `<jobId>|release|` and then deletes the log's partition. **This sits beside the test `!IsTerminal(job.Status)`, not inside it:** a release exists only for a completed job, and closure ends a job's own instance only for a job that is not terminal (the facts table), so code placed inside that test would never run for a release. Then, in the later pass, where it purges the job's instance, it purges every instance with that prefix. The instances are found by an id-prefix query, not from the log, so a closure that crashed and runs again still finds them.
- **Ending an instance does not stop an activity that is already running.** So the two activities that act for a release each read the job's index row first and do nothing for a job that is gone (above). Closure deletes the index rows as it does today; a release activity that read the row just before closure deleted it can still send one message or write one entry. The entry would sit in a partition nobody reads and the next closure of that account does not exist; the builder says in the pull request whether closure's last step can delete the log's partitions once more, and the plan asks no more than that.
- **Where the second look sits in the sweep.** In `RunOnceAsync`'s loop over accounts, **before the jobs legs, in its own `try`, beside the counter cleanup**: the jobs legs leave the loop body by `continue` on a failed listing and wherever the account's two clocks are equal, which is the default (the facts table), so a leg placed after them would be skipped for most accounts. **What it lists:** the account's jobs through the index store's `ListAllAsync`, filtered by `IsSecondLookDue` (storage 13 or more, `TextDroppedAtUtc` within the last two days); no method is added to the index store, at the cost of one listing of an account's jobs each day. **What it needs** beyond what the sweep holds: the V32 record blob store and the account kind (to delete the text again), and for the purge the V32 event store, the V32 compiled package store and the Durable client's prefix query. Each is an optional constructor parameter, appended last, as `plan-33` appends closure's; with one missing, the part that needs it is skipped and the rest runs.
- **The sweep gains its second look** (R880; step 2 of the door) and nothing else changes in it for the text: a release's history holds no text and no address, and the reason's blob is under the prefix the sweep deletes.
- **Release instances are purged in the second look** (R908, R917). For each job the second look takes, it reads the job's log and purges an instance whose id begins `<jobId>|release|` only where it is not pending or running **and every kind of that release's deliverable has its `delivery` entry** (the kinds read with `Releases.KindsOfAsync`; where the log or the kinds cannot be read, nothing of that job is purged at this pass). The instances are found by the id-prefix query closure uses; a try and an alert are told apart by the id's fourth part (a number, or `alert`), the release they belong to is the entry number in the third part, and both are purged under the one condition. Their histories hold ids and outcomes only, so this ends growth and closes no leak. Before R908 nothing but closure purged them (the sweep purges only the instance whose id is the job id, `Jobs/TextRetentionSweep.cs:110`).
- **What the purge leaves for R720's table (R917).** A purged release has an entry for every kind, so a later read finds "none" and schedules nothing. A release with a kind that has no entry keeps its instances until closure: a read then still finds its last try, and R720's table answers as before the purge existed. So the one case R879 leaves, a document that was sent and whose entry could never be written, is never recorded `failed` with `text_deleted` because of the purge; the operator's alert stays its record, and its instances are the growth R917 accepts. The same holds for R932's case: a try that started a send and ended failed or by hand keeps its instances, a read finds its mark and schedules nothing, and no `text_deleted` entry is ever written for a kind it may have sent.
- **The drain** counts `ConsultGenerationReleaseOrchestratorV32` as producing (`Jobs/AdminDrain.cs:28-32`), so a drain waits for a release in flight. The door refuses a new release while draining (check 2), and a read of the log schedules nothing while draining (R856), so nothing new joins the producing set during a drain.

### A released deliverable as a previous-run input

`Jobs/ConsultGenerationJobStarter.cs` offers a source run's deliverable when its row's state is `released`. For a source of spec version 32 or more, a `blocked` row is offered too when the source's log holds a `release` entry for it **and the log's chain holds** (P41). Through the Api only; the picker is area 19's (R713).

### The example package `release` (R716, R201)

`tests/Fixtures/V32/release/`, in the stored form: two yes/no inputs, `finding_present` and `run_check`; one check built with `object`, with no `if` of its own. Its `pass` is taken with `first` from a one-element list that holds the answer made from `finding_present`, filtered so that the list is empty when `run_check` is `false` (R744). With `run_check` on, the check passes or fails with `finding_present`. With it off, `first` gives `null`, the value does not fit the check result format (`pass` is `true` or `false`, never `null`), the check fails on its own and the gate does not complete (read, `V31/Run/PlanRunner.cs:405-428`, `PlanRunner.Deliverables.cs:102-105`; R585). The check's `message` is a literal string and its `passed`, `total`, `uncovered` and `untested` are `null`, as `plan-36-publish-rules-and-empty.md` requires (R746, R747). One deliverable gated by the check; **delivery `["email", "pdf"]`** (R935): every risk of this plan is in a deliverable with two kinds, and no fixture has one (the facts table). So a test makes `check_failed` or `check_not_run` at will, with no model's help. The exact rule is written against `plan-20`'s checker; `first` and `filter` are area 11's, built before this plan.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | A release needs `CanStartConsults`; reading the log and a copy need `CanUseApp` | R717 |
| D2 | The door refuses during a drain, 503 | R718 |
| D3 | A reason is stored with `\r\n`, trimmed, hashed as stored, at most 2,000 code points | R707, R708 |
| D4 | The reason's blob is keyed by the deliverable and the reason's hash; it is re-checked against the sweep after writing; a loser deletes it only when its hash differs from the recorded one | R107; the review's findings 2 and 3 |
| D5 | Only a job whose status is `completed` can have a release; a job not yet terminal answers `not_sealed`, a failed or cancelled one `job_failed` | R43; the review's finding 12 |
| D6 | `block` is read from the check's row | `PlanRunner.Deliverables.cs:87-118` (read); `review-delivery.md`, ruling 10 |
| D7 | The send is an orchestration for each try, ids only; one made-up released outcome through 32's `DeliveryRunner` with `blockedEmail: false`, sent through `ReleaseDeliveryHost` (which turns a failed activity into a failed send), recorded through `ReleaseRecorder` (whose `FlushAsync` does nothing and whose `DeliveryAsync` never throws) and never into the sealed partition | R41, R44; the review's finding 6; the second read's finding 9 |
| D8 | `TextDeleted` is a third final outcome of a send in 32's runner | R719 |
| D9 | Up to three tries of an orchestration that sent nothing, then the `spent` alert (D21) and `failed` entries, each decided inside the writer so two reads append one. A send that failed its attempts is not tried again. Every schedule passes `DedupeStatuses` with every status the client lists as valid | R720, R934; the client's documentation (read) |
| D19 | A try marks itself `sendsStarted` before its first send. From then it never ends failed by its own code (it alerts and ends completed), and a try with the mark that ended failed or by hand is never followed by another try and gets no `failed` entry | R932; R964 rules "accepted" as "started"; R936 for what it covers |
| D20 | The door reads the deliverable's kinds before it writes and refuses with `package_unavailable`; a heal that cannot read them alerts the operator once, and alerts nobody once the job's text is dropped | R933, R1034 |
| D21 | An alert a route must raise once is raised by a one-step orchestration with a fixed id under the release's prefix, for the three causes `kinds`, `ended` and `spent` | R932, R933; R964 rules the mechanism and its one more deployed orchestrator name |
| D22 | A log entry's `delivery` struct is made with `plan-30`'s `DeliveryRow.DeliveryStruct(RecordNames.As32)`, which respells by `RecordWords.DeliveryResult` and `RecordWords.DeliveryAttempt`, by the write activity and by `EnsureScheduledAsync` alike. `plan-30` never respells a row's `reason`, so the reason codes `text_deleted` and `tries_spent` are this plan's own words, written by this plan's code. No `failed` entry this plan writes holds a `null` reason | R926, R964; `plan-30`, D7 and Task 2 |
| D10 | The address is the one read when the job started; for an emailed job, the sender. The release never reads the account's settings at the attempt | R706, R722; the second read's finding 4 |
| D11 | A `delivery` entry is written once: the activity's rule refuses a second. A kind with an entry is never sent again; the write is retried, and when spent the instance ends completed with an alert | the review's finding 7; R855 |
| D12 | Closure ends release instances by id prefix and deletes the log in its first pass, for every job at storage 13 or more whether terminal or not, and purges them in its later pass; the release's activities do nothing for a job that is gone | `review-delivery.md`, ruling 19; the review's finding 5; the second read's finding 6 |
| D16 | `EnsureScheduledAsync` does nothing while the engine is draining | R856 |
| D17 | The read route serves no reason once the job's text is dropped, and deletes a reason blob it finds then. The daily sweep looks again for two days and deletes one nobody read (R880) | R107; the second read's finding 2; R880 |
| D13 | The example package makes `check_not_run` by a `pass` taken with `first` from a list `run_check` can leave empty. A check's own `if` is not used: a check skipped by its `if` releases its deliverable | R716; R743; R744 |
| D18 | Release instances that are not pending or running are purged in the sweep's second look, only where every kind of the release has its `delivery` entry; a release with a kind lacking one keeps its instances until closure. An account that is no longer verified may heal its own earlier release by a read | R908, R917 |
| D14 | Shared code changed: `Auth/AccountClosure.cs` (D12); `Jobs/TextRetentionSweep.cs` (the second look, R880, and its purge of release instances, R908 and R917; a row below storage 13 is never taken); `Jobs/AdminDrain.cs` (the orchestrator's name in the producing set); `Jobs/ConsultGenerationJobStarter.cs` (P41's arm); `Jobs/ConsultGenerationState.cs` (`ConsultGenerationActivityNames`: `load-release-v32`, `deliver-release-v32`, `write-release-delivery-v32`, and the names of the release's orchestrator and of the alert's orchestrator, beside the others); `Jobs/ConsultGenerationRecordEventFunctions.cs` (the release function) | read |
| D23 | The backend's facts are proved in Task 1, before the contract is pushed or any code is written, on a throwaway host with Azurite; where the host or the emulator cannot be run the session blocks there | R1033 |
| D24 | The newest instance of a release is found by the tries' ids, 3 then 2 then 1, never by the prefix. The mark is read with inputs and outputs fetched, and a `Failed` or `Terminated` try read without them counts as marked | the fifth read's findings 1 and 2; the client's documentation (read) |
| D25 | Three alert kinds of this plan's own in `V32/OperatorAlerts.cs` (`release-unrecorded`, `release-unreadable`, `release-failed`), with the entry's number and the kinds' row keys; a failed send keeps `delivery-failed` | the fifth read's finding 4; `Api/V31/OperatorAlerts.cs` (read) |
| D26 | A fault inside `EnsureScheduledAsync` is caught and logged, and fails neither the door's 201 nor the read | the fifth read's finding 5 |
| D15 | The sentences this plan adds take the next free ids in `v32/sentences.json`; the pull request lists them | `plan-33`, D13 |

## Owner actions (not tasks)

1. Approve the plan once it is on `main`: `sudo factoryctl add area m40 16b`, then `sudo factoryctl add plan m40 16b <this file's path>`. The id is `16b` (R1012); `add plan` on `16` would replace `plan-33`'s pin.
2. Create the area's issue (`M40 build, area 16b: the release of a blocked deliverable`, label `m40-area`).
3. **Before the area is started (R1033): install Azure Functions Core Tools 4 (`func`) and Azurite for the build user `factory-build-1`,** and check both run as that user. Task 1 needs them and blocks without them.
4. After the merge: deploy dev, and delete the dev 32 records written before it (P37).
5. **R201's run on dev:** upload the example package `release`, run it with `finding_present` set so the check fails, read in History that the note is blocked, release it through the Api with a reason, and read what arrives at the delivery address: **both messages, the `email` one and the `pdf` one, and both `delivery` entries in the log** (R935). Then run it again with `run_check` off, and release that one.
6. Confirm R683's condition before R250's step, as `plan-31-kept-values.md` says.

## Review Focus

1. **Another account must learn nothing, and an unverified one cannot release.** → `AnotherAccountsJob_AnswersAsAJobThatDoesNotExist`, byte for byte; `AnUnverifiedAccount_Answers403_BeforeTheJobIsRead`; `NoStateCode_IsGivenToACallerWhoDoesNotOwnTheJob`, one case for each row of the state table; `AReleaseInstancesId_AnswersAsAJobThatDoesNotExist_OnEveryJobRoute` (`plan-33`'s test, now with a real release instance).
2. **Two releases at once give one, and the winner keeps its reason.** → `TwoReleasesAtOnce_WriteOneEntry_AndTheOtherAnswersAlreadyReleased`, on a table stub that lets both read before either writes; `ALoserWithADifferentReason_DeletesItsBlob`; `ALoserWithTheSameReason_LeavesTheBlob`; `AReplayedRelease_LeavesTheReason`.
3. **The reason is nowhere but its blob.** → `TheReasonsText_IsNowhereButItsBlob`, with a marker word as the reason, over: the entry, every table row written, the job's entity, every log line a capturing logger got, each exception's message, the orchestration's input, custom status and output, and each activity's input **and output**; `NoLogLine_HoldsTheReasonsHash`.
4. **A release that crosses the sweep leaves no text that is served.** → `TheTextSweptBetweenTheCheckAndTheWrite_DeletesTheReason_AndWritesNoEntry`, with a blob stub that deletes the prefix between check 9 and step 1; `AReasonLeftBehindByTheSweep_IsNotServed_AndIsDeletedByTheRead`, with a job whose `TextDroppedAtUtc` is set and whose reason blob still exists and still hashes to its entry; `TheReasonsBlob_IsInTheContainerTheSweepClears`; `TheDoor_NeverCallsDeleteText`.
5. **A refused release writes nothing.** → one test for each of checks 2 to 10, check 9a among them, each asserting the log is unchanged and no blob remains.
6. **A released document is never announced as not sent.** → `AReleasedBlockedDeliverable_NeverSendsTheNoDocumentMessage`; `ABundledDeliverable_IsSentAlone_AsOnePlainAttachment`.
8. **A released document is not sent twice by this plan's own retries** (R855). Each test runs the real orchestrator function and the real `Releases` code against an in-memory log and a counting channel; only the channel and the clock are stubs. → `ASendFollowedByAFailedWrite_IsNotSentAgain` (the write throws on its first tries; the channel is called once); `AWriteThatNeverSucceeds_EndsCompleted_AlertsTheOperator_AndTheNextReadSchedulesNothing`; `ALaterTry_SkipsEveryKindThatHasAnEntry`; `ARestartedInstance_OfACompletedRelease_SendsNothing` (the same id run a second time from the start); `WithEmailSent_AndPdfsActivityThrowing_TheRunnerDoesNotFault_AndEmailIsSentOnce` (two kinds, through the real runner and `ReleaseDeliveryHost`); `AFaultAfterTheFirstSend_EndsCompleted_AlertsWithTheKindsThatHaveNoEntry_AndNoTryFollows` (R932); `ATryEndedByHand_AfterTheMark_IsNotFollowedByAnotherTry_AndGetsNoFailedEntry`, also with the job's text dropped; `ATryThatFailedBeforeTheMark_IsFollowedByTheNextTry`.
9. **A release never goes to an address the job did not start with** (R706). → `WithNoStartValues_TheAttemptFails_AndNoSettingIsRead`, asserting the account's settings store received no call; `WithTheJobsInstancePurged_TheOutcomeIsTextDeleted`.
10. **Nothing is sent or written for a job that is gone, and nothing is scheduled during a drain.** → `AfterClosure_TheSendActivitySendsNothing_AndTheWriteActivityWritesNothing`; `WhileDraining_ARead_SchedulesNothing`; `AfterTheDrain_TheNextRead_SchedulesTheTry` (R856).
11. **A try that may have sent is never read as one that did not, and an alert is never read as a try.** → `EnsureScheduled_AsksForEachTry_WithItsInputsAndOutputsFetched`; `AFailedTry_ReadWithoutItsInput_IsNotFollowedByAnotherTry`; `AnAlertInstance_IsNeverTakenForATry_AndAfterTheKindsAlertTheNextReadStillSchedulesTryOne`; on the real backend, Task 1's fourth and fifth facts.
12. **A scheduling fault fails neither the release nor the read.** → `WhenSchedulingThrows_TheDoorStillAnswers201_AndTheNextReadSchedules`; `WhenSchedulingThrows_TheReadStillAnswersItsEntries`.
7. **The sealed record is not touched.** → `AfterARelease_TheSealedBytesStillHashToRecordHash`, also after the document is deleted and restored from the rows.

---

### Task 1: The backend's facts, proved before anything is written (R1033)

The design rests on six facts of the Durable backend that no stub can show. They are proved first, so that a fact that fails stops the area before the contract's text is pushed.

**Files:** none in the repository. A throwaway Functions host (isolated worker, .NET 10) in a folder outside the repository's working tree, never committed: the Durable packages at the versions `Directory.Packages.props` pins, restored from the machine's package cache; the `durableTask` section of the Api's `host.json` with a hub name of its own; storage `UseDevelopmentStorage=true` on Azurite. No outside service is reached, and every id and value is made up.

- [ ] **Step 1:** Start Azurite and the host (`func start`). **If no Functions host and storage emulator can be run in this session, block here** and report which is missing (Owner action 3). Nothing else of this plan is started.
- [ ] **Step 2:** Prove each fact, and **block** on the first that does not hold:
  1. **`|` in an instance id.** An instance with the id `j1|release|4|1` is scheduled, runs, is read by its id, ended and purged. (The documented rules forbid `/`, `\`, `#`, `?`, control characters and a leading `@`, and cap an id at 100 characters; the page adds that enforcement can vary by storage provider.)
  2. **An activity reads another instance's input.** An activity with `[DurableClient]` reads, with `getInputsAndOutputs: true`, the input of a completed instance, as `deliver-release-v32` reads the job's.
  3. **A second schedule with the dedupe option.** With `DedupeStatuses` holding the seven valid statuses, an id that is pending, one that is running and one that is completed are each scheduled again: each throws `OrchestrationAlreadyExistsException`, and none is created again or terminated (the creation time is unchanged, and the running one's activity runs once). This is the case the client makes of an empty set of replaceable statuses.
  4. **The mark is read back from a try ended by hand.** An orchestrator sets the custom status `{ "sendsStarted": true }` and then awaits an activity that waits; the instance is terminated while the activity runs. Read with `getInputsAndOutputs: true`, it is `Terminated` and its custom status holds the mark.
  5. **The mark is read back from a try that failed in a later episode.** An orchestrator sets the status, awaits a durable timer, and then throws. Read the same way, it is `Failed` and its custom status holds the mark.
  6. **Without the flag nothing comes back.** The same two instances read with `getInputsAndOutputs: false` give a `null` custom status and a `null` `SerializedInput`; with `true` the input is not `null`. This is what D24's rule rests on.
- [ ] **Step 3:** On the same host, try the two facts that have a fallback, and note which way each went; neither is a block: instances found by `OrchestrationQuery.InstanceIdPrefix` (`j1|release|`), and an activity called with `TaskOptions.FromRetryPolicy` from the orchestrator. Also note whether an orchestrator that sets the status and throws in the same episode keeps the mark.
- [ ] **Step 4:** Keep the results, a line for each fact, for the pull request (Task 7, Step 3). No file of the repository changes and no commit is made.

### Task 2: The contract, pushed and not pinned

**Files (in the submodules, on their `m40-build` branches):**
- `external/consultologist-provenance`: `provenance-record.md`: what a `release` and a `delivery` entry mean; that the reason's text is never in the record; that a try which failed before it sent anything is scheduled again at a read, up to three times, and that a send which failed its attempts is not (R720 as R934 reads it); that a try which started a send is never followed by another, so a document may have gone with no entry and only the operator's alert as its record (R932); that a send activity run twice by the host can send twice and can leave `failed` for a document that went out; that reading the log can start a send (R720), and that an account which could release and is not verified now can still start that send by a read (R908); that a document can have been sent with no `delivery` entry when the entry's write failed for good, and that such a release's instances are not purged by the sweep, so no entry is ever written for that kind (R917); `hash-definitions.md`: `reasonHash` (the reason with every line ending made `\r\n` by the stored-form rule of `plan-03`, white space trimmed from both ends, UTF-8, hashed as `CanonicalJson.HashText`). **The white space trimmed is the set .NET's `string.Trim()` removes, written out in `hash-definitions.md` by code point,** since that set and Unicode's White_Space property differ at a few code points and a reader computes `reasonHash` again from the definition.
- `external/consultologist-package-format/v32/sentences.json`: the door's sentences, as drafts, with ids by D15, `package_unavailable`'s among them.
- `external/consultologist-provenance`, `schemas/event.schema.json` (`plan-33`, D14 and Task 1): the `delivery` struct's result words `sent`, `not_sent` and `failed`, and the reason codes `text_deleted` and `tries_spent` (D22; R964), with `reason` on a `failed` entry never `null`.
- Create: `tests/Fixtures/V32Release/_contracts/` (a test-only copy; Task 7 deletes it).

- [ ] **Step 1:** Write, check, push; do not move a pin.
- [ ] **Step 2:** Full build and suite, unchanged and green. Commit.

### Task 3: The rule of a release, written and not called

**Files:**
- Create: `src/Consultologist.Api/V32/ReleaseRule.cs`
- Test: `tests/V32Release/ReleaseRuleTests.cs`

**Interfaces:**
- Consumes: `Appended.Refused`, `NextEntry`, `RecordEvent`, `EventAccount` (`plan-33`).
- Produces:
  ```csharp
  public static class ReleaseRule
  {
      public const int MaxReasonCodePoints = 2000;   // R708
      public static (string? Stored, Appended.Refused? Refusal) Reason(string? typed);                 // check 4
      public static Appended.Refused? Before(ConsultGenerationJobState job, JsonObject? deliverableRow, bool textMatches);   // checks 5 to 9
      public static (NextEntry? Next, Appended.Refused? Refusal) Decide(IReadOnlyList<RecordEvent> log, EventAccount who,
          string deliverable, JsonObject? checkRow, string reasonHash);                                 // check 10, and D6
      public static bool IsReleased(IReadOnlyList<RecordEvent> log, string deliverable);
  }
  ```

- [ ] **Step 1:** Tests: one for each of checks 4 to 10 and each row of the state table; `AReasonOfWhiteSpace_IsRefused`; `AReason_IsStoredWithCrLf_AndTrimmed_AndHashedAsStored`; `AReasonOf2000CodePoints_Passes_And2001_IsRefused`, with an astral character counted once; `ACheckThatCompletedAndFailed_IsCheckFailed`; `ACheckThatDidNotComplete_IsCheckNotRun`; `ACancelledJob_IsRefusedAsAFailedOne`; `AJobStillDelivering_IsNotSealed_NotFailed`. Run: fail.
- [ ] **Step 2:** Implement.
- [ ] **Step 3:** The class and the full suite. Commit.

### Task 4: The blob store and the delivery runner, widened and not used

**Files:**
- Modify: `src/Consultologist.Api/V32/RecordBlobStore.cs` (the part `reason`; `ReadOneAsync`; `DeleteOneAsync`), `src/Consultologist.PackageFormat/V32/Run/DeliveryRunner.cs` and `Delivery.cs` (the final outcome `TextDeleted`, appended last in `DeliverySendResult`). `Text` is on `DeliveryDocument` (`V31/Run/Delivery.cs:7`), and nothing there needs to change for a made-up outcome with no text: `DeliveryPlan.Document` already writes `outcome.Text ?? ""` (`Delivery.cs:249`), and the release's host passes no document text on (D7)
- Test: `tests/V32Release/ReasonBlobTests.cs`, `tests/V32Run/DeliveryRunnerTests.cs` (tests added)

- [ ] **Step 1:** Tests: `AReason_IsWrittenAndReadBack`; `DeleteOne_RemovesOnlyThatBlob`; `ReadText_DoesNotMergeAReason`; `TextDeleted_IsFinal_AndIsRecordedOnce`; `TextDeleted_IsTheLastMemberOfDeliverySendResult`; `AMadeUpOutcomeWithNoText_BuildsItsSend`; `AJobsOwnDelivery_RunsAsBefore` (every existing runner test unchanged). Run: fail.
- [ ] **Step 2:** Implement.
- [ ] **Step 3:** The classes and the full suite. Commit.

### Task 5: The send after a release, written and not scheduled

**Files:**
- Create: `src/Consultologist.Api/V32/ConsultGenerationReleaseOrchestratorV32.cs`, `LoadReleaseV32Activity.cs`, `DeliverReleaseV32Activity.cs`, `WriteReleaseDeliveryV32Activity.cs`, `ReleaseRecorder.cs`, `ReleaseDeliveryHost.cs`, `Releases.cs`, `ConsultGenerationReleaseAlertOrchestratorV32.cs` — **with no `[Function]` attribute**
- Modify: `src/Consultologist.Api/Jobs/ConsultGenerationState.cs` (the three activity names and the two orchestrators' names, appended beside the others); `src/Consultologist.Api/V32/OperatorAlerts.cs` (the three kinds and their sentences, D25; 32's own copy, so nothing shared changes)
- Test: `tests/V32Release/ReleaseOrchestratorTests.cs`, `DeliverReleaseTests.cs`, `ReleasesTests.cs`

**Interfaces:**
- Consumes: Task 4's runner and store; `IRecordEventStore` (`plan-33`); `DeliveryChannels`, `IDeliveryHost`, `IRunRecorder.DeliveryAsync`, as the V32 copy has them after `plan-30`; `IEngineDrain.IsDrainingAsync` (`Jobs/EngineDrain.cs:28-31`); `OperatorAlert` and `alert-operator-v32` in their V32 copies (`plan-01`; `plan-03-line-endings.md` modifies `src/Consultologist.Api/V32/OperatorAlerts.cs`, so the copy exists); `RecordWords` and the 32 delivery row's writer (`plan-30-record-names.md`, D7 and Task 2); the V32 `ICompiledPackageStore`; 32's sealer.
- Produces:
  ```csharp
  public sealed record ReleaseOrchestrationInput(string JobId, string AppUserId, string Deliverable, int EntryNumber, int Try);
  public sealed record ReleaseLoaded(string Deliverable, string Title, string Format, string Folder, IReadOnlyList<string> Kinds,
      IReadOnlyList<string> KindsAlreadyRecorded, JsonObject Limits);   // R855: read from the log at the instance's start
  public sealed class ReleaseRecorder(TaskOrchestrationContext context, ReleaseOrchestrationInput input) : IRunRecorder { }
      // DeliveryAsync: write-release-delivery-v32 with R879's retry; a spent retry is caught, alerted for that kind, and returned from.
      // FlushAsync: does nothing. RowAsync, DecisionAsync, NoticeAsync: throw.
  public sealed class ReleaseDeliveryHost(TaskOrchestrationContext context, ReleaseOrchestrationInput input) : IDeliveryHost { }
      // SendAsync calls deliver-release-v32, ids only; a TaskFailedException is caught and answered as a failed send, "error".
  public sealed record ReleaseAlertInput(string JobId, int EntryNumber, string Deliverable, string Cause, IReadOnlyList<string> Kinds);   // Cause: "kinds" (Kinds empty), "ended" or "spent"
  public static class Releases
  {
      public const int MaxTries = 3;   // R720
      public static string InstanceIdOf(string jobId, int entryNumber, int attempt);
      public static string InstancePrefixOf(string jobId);
      public const string SendsStarted = "sendsStarted";   // the one member of a try's custom status (R932)
      public static string AlertInstanceIdOf(string jobId, int entryNumber, string cause);
      public static StartOrchestrationOptions OptionsOf(string instanceId);   // DedupeStatuses holds every status of StartOrchestrationOptionsExtensions.ValidDedupeStatuses
      public static Task<IReadOnlyList<string>?> KindsOfAsync(ICompiledPackageStore packages, ConsultGenerationJobState job, string deliverable, CancellationToken ct);   // null when the package cannot be read
      public static Task EnsureScheduledAsync(DurableTaskClient client, IRecordEventStore log, IEngineDrain drain, ILogger logger,
          ICompiledPackageStore packages, RecordSealers sealer, ConsultGenerationJobState job, CancellationToken ct);
          // does nothing while draining (R856); seals on demand before it appends; throws nothing but cancellation (D26); its alerts go through the alert orchestration (D21)
  }
  ```

- [ ] **Step 1:** Tests, on the test orchestration context and stubbed channels: `ASentRelease_WritesOneDeliveryEntryForEachKind`; `AnEmrKind_IsRecordedNotSent`; `NoAddress_IsRecordedNotSent`; *Review Focus* 6; `AFailedSend_IsTriedThreeTimes_ThenAlertsTheOperator`; `TextGoneAtTheAttempt_IsFinal_WithNoFurtherTry` (R719); `TheAttempt_ReadsTheAddressOfTheJobsStart` (R706); `AnEmailedJobsRelease_GoesToTheSender` (R722); `TheWriteActivityRunTwice_WritesOneEntry`; `TheReleaseOrchestrationsInputsAndOutputs_HoldIdsOnly`; one test for each row of R720's table; `TwoReadsAtOnce_ScheduleOneInstance` (on a client stub: it shows the read before the schedule and the caught refusal, and nothing about the backend); `EverySchedule_PassesDedupeStatusesWithEveryValidStatus`; `ARecorderFlush_DoesNothing_AndASecondKindIsRecorded` (a deliverable with two kinds, through the real runner: two sends, two entries, the instance completed); `AWriteThatNeverSucceedsForOneKind_StillRecordsTheOther_AndAlertsForThatKindOnly`; `AtTryThree_TheSpentAlertIsScheduledBeforeTheEntries_AndFailedEntriesNameEachKindOfThePackage`; `TwoReadsAtTryThree_AppendOneFailedEntryForEachKind_AndRaiseOneAlert`; `WhenTheKindsCannotBeRead_NothingIsScheduledOrAppended_AndTheOperatorIsAlertedOnceOverTwoReads` (R933); `WhenTheKindsCannotBeRead_AndTheTextIsDropped_NothingIsScheduledAppendedOrAlerted` (R1034); *Review Focus* 11's three tests; `EachReleaseAlert_HasItsOwnKind_ItsEntryNumber_AndItsKinds` (the three kinds, from the orchestrator and from the alert orchestration; `release-unreadable` with the deliverable's key alone) and `AFailedSend_AlertsWithDeliveryFailed_AndNoReleaseKind`; `TextDeleted_AddsNoAttempt_AndKeepsTheAttemptsBeforeIt`; `ANotSentRelease_StoresNotSentWithAnUnderscore` and `AFailedEntryAppendedAtTryThree_HoldsFailed_TheReasonTriesSpent_AndNoAttempts` (D22); `ASendThatFailedItsAttempts_GetsAFailedEntry_TheOperatorsAlert_AndNoFurtherTry` (R934, R41); `AFailedSendWithTextDeleted_RaisesNoAlert`; `ALinkOnlySend_IsRecordedSentWithItsReason`; `AnEmrKind_WithTheTextSwept_IsNotSent_NotTextDeleted`; `TheWriteActivity_ThrowsOnBusy_OnBroken_AndOnAFailedSeal_AndReturnsForASecondEntryOrAGoneJob`; `ForAGoneJob_TheSendActivityAnswersTextDeleted`; `ATrysCustomStatus_HoldsTheMarkAndNothingElse`; `TheAlertOrchestration_ScheduledTwice_RaisesOnce`; `ASuspendedTry_IsLeftAlone`; `EnsureScheduled_SealsOnDemand_BeforeItAppends`; `TheWriteActivity_SealsOnDemand_BeforeItAppends`; *Review Focus* 8, 9 and the first two of 10, which do not run on a stub of what they prove; `TheRelease_WritesNoRowIntoTheSealedPartition`; `AfterThreeFailedTries_FailedEntriesAreWritten_AndTheOperatorIsAlerted`. Run: fail.
- [ ] **Step 2:** Implement, on the facts Task 1 proved. The prefix query and the activity's retry are built the way Task 1, Step 3 found them to work (*Not verified* gives each fallback). If the code needs a fact of the backend that Task 1 did not prove, **block** and report; nothing here is proved on a stub.
- [ ] **Step 3:** The classes, `DurablePayloadReplayTests`, and the full suite. Commit.

### Task 6: The door's handler, the reason in the read, closure, the drain and the previous-run arm, written and not registered

**Files:**
- Modify: `src/Consultologist.Api/V32/RecordEventRoutes.cs` (`PostReleaseAsync`, no attribute; `GetEventsAsync` fills `text.reason` and calls `Releases.EnsureScheduledAsync`), `src/Consultologist.Api/Auth/AccountClosure.cs` (D12), `src/Consultologist.Api/Jobs/AdminDrain.cs` (the producing set), `src/Consultologist.Api/Jobs/ConsultGenerationJobStarter.cs` (the 32 arm of the released test, taking an optional `V32.IRecordEventStore`, appended last)
- Modify, shared (R880): `src/Consultologist.Api/Jobs/TextRetentionSweep.cs` (`IsSecondLookDue(entry, now)`; the leg in `RunOnceAsync`'s loop over accounts, **before the jobs legs**, in its own `try` so a failure there fails no other leg; its new dependencies optional and appended last, as *Account closure and the drain* lists them); the same leg purges the job's release instances that are not pending or running, only where every kind of that release has its `delivery` entry (R908, R917); its tests in `tests/TextRetentionTests.cs`, where the sweep's tests are: `AStorage13Job_DroppedYesterday_HasItsTextPrefixDeletedAgain`, `AStorage13Job_DroppedThreeDaysAgo_IsNotTaken`, `AStorage12Job_IsNeverTaken`, `TheSecondLook_SignalsNothing_AndPurgesNoJobInstance`, `TheSecondLook_PurgesAFinishedReleaseInstance_AndLeavesARunningOne` (R908), `AfterThePurge_AReleaseWithEveryKindRecorded_SchedulesNothing`, `AReleaseWithAKindLackingItsEntry_IsNotPurged_AndNoFailedEntryIsWritten` (R917: two kinds, one entry; after the second look the instances are still there, a read schedules nothing new for a release whose last try spent its retries, and the log holds no `text_deleted` entry), `WhereTheLogCannotBeRead_TheSecondLookPurgesNoReleaseInstance`, `AReasonWrittenAfterTheSweepsListing_IsGoneAfterTheNextSweep` (a blob stub that holds one reason blob for a dropped job), `TheSecondLook_RunsForAnAccountWhoseTwoClocksAreEqual` and `TheSecondLook_RunsWhenTheJobsListingFails` (the two `continue`s it must not sit behind; every other second-look test also uses an account with equal clocks), `ATryEndedByHandAfterTheMark_KeepsItsInstances_AndNoTextDeletedEntryIsWritten` (R932 with R917), `WithItsNewDependenciesMissing_TheSweepRunsAsToday`.
- Test: `tests/V32Release/ReleaseDoorTests.cs`; `tests/AccountClosureTests.cs`, `tests/V32Scaffold/JobDoorsTests.cs` and the drain's tests (tests added)

- [ ] **Step 1:** Tests: *Review Focus* 1 to 5 and 7; `AReleaseWhoseTriesAreSpent_GetsAFailedEntryForEachKind_WithTheReasonTriesSpent` and `NoFailedEntryThisPlanWrites_HasANullReason` (R964); `WhenTheKindsCannotBeRead_TheDoorAnswersPackageUnavailable_AndWritesNothing` and `ADeliverableWithNoKinds_IsReleased_AndNothingIsScheduled` (R933); `AnAccountNoLongerVerified_HealsItsOwnRelease_ByARead` (R908); *Review Focus* 12's two tests (D26); `TheDoor_ChecksInTheTablesOrder`; `ARelease_WritesTheBlob_ReadsTheJobAgain_ThenTheEntry_ThenSchedules`; `WhileDraining_TheDoorAnswers503_AndWritesNothing` (R718); `TheReasonsText_IsServedOnlyToItsOwner_WhileItHashesToItsEntry`; `AfterTheSweep_TheReasonIsNull`; *Review Focus* 4's second test and the last two of 10; `Closure_EndsEveryReleaseInstance_AndDeletesTheLog_ThenPurgesThemInItsLaterPass`; `Closure_OfACompletedJob_StillEndsItsReleaseInstances` (the job is terminal, so the code cannot sit inside closure's `!IsTerminal` test); `TheDoor_SealsOnDemand_BeforeTheReasonIsWritten`; `ABusyWriter_Answers503_AndABrokenChain_Answers500WithItsCode`; `Closure_Rerun_StillFindsThem`; `ADrain_WaitsForAReleaseInFlight`; `AReleasedBlockedDeliverable_IsOfferedAsAPreviousRunInput`; `ABlockedOne_IsNotOffered`; `ABrokenChain_OffersNothing`; `A31Source_IsOfferedAsToday`. Run: fail.
- [ ] **Step 2:** Implement.
- [ ] **Step 3:** The classes, `SharedRecordTests`, and the full suite. Commit.

### Task 7: The switch

**Files:**
- Create: `tests/Fixtures/V32/release/` (the example package above, in the stored form, delivering `["email", "pdf"]`, with its snapshot and goldens).
- Modify: `src/Consultologist.Api/Jobs/ConsultGenerationRecordEventFunctions.cs` (`ReleaseConsultGenerationJobDeliverable`, with `options`); the `[Function]` attributes on the two orchestrators and the three activities; `ApiServices.cs`; `tests/FunctionRegistrationTests.cs` (one function, two orchestrators, three activities, once each); the two pins; `docs/customizable-workflow/engine-v32.md` (the release; that a read can start a send; what closure and a drain do).
- Delete: `tests/Fixtures/V32Release/_contracts/`.

**What moves:** nothing recorded in an earlier golden. New: the example package's own goldens. The pins move.

**Earlier plans' tests this task turns:** `plan-33`'s `OneFunctionForEachRoute_CarriesOptions` and `NoTwoFunctions_ShareARouteAndAVerb` now cover the release route; the V32 copies of the two contract tests `plan-33` names, if they read the pinned folders.

- [ ] **Step 1:** Tests: `TheReleasePackage_Publishes`; `WithTheFindingPresent_ItsNoteIsBlocked_CheckFailed`; `WithRunCheckOff_ItsNoteIsBlocked_CheckNotRun`; `Released_ItIsSentByBothKinds_AndTheLogHoldsAReleaseAndTwoDeliveries`, end to end on the offline harness with stubbed channels, for both blocks. Run: fail. If the check with `run_check` off does not end failed, or its deliverable is not blocked with S08-008, **block** and report (R744 is read in the code and ruled, not run).
- [ ] **Step 2:** Wire. Full build and suite; `.github/scripts/run-e2e.sh`.
- [ ] **Step 3:** Open the pull request into `m40-build`, with Owner action 5 written out, Task 1's results (a line for each fact) and the sentence ids taken (D15).

---

## Not in this plan, and carried

- **`plan-35-release-and-log-screens.md`:** the Release box, the log in History, the lost success shown as success, what the box may promise about a send.
- **Area 17:** `bodyHash` and `attachments` on the delivery row and in a `delivery` entry (R188); R189; Sent Items; R190 (what an email sender is told while a deliverable is blocked); R191; R715's three rulings, R106 with R237 first.
- **Area 19:** the previous-run picker listing a deliverable released by an entry (R713).
- **Slice 6:** every sentence here is a draft; check 9's sentence names no number of days (R1100); R201's run is Owner action 5.
- **Milestone 41:** the reason's text on a screen (R709); the `edit` kind.

## Verification (end to end)

1. `dotnet build Consultologist.sln` and the suite are green after every task; `.github/scripts/run-e2e.sh` after the switch.
2. On the offline harness: the example package blocks its note both ways, a release sends it, and the log's chain holds from `recordHash`.
3. On dev, Owner action 5.

## Not verified while planning (the builder reports, and stops where noted)

- Anything on 32's shape.
- **The six facts of Task 1** (R1033): `|` in an instance id; an activity reading the input of the job's own instance (`[DurableClient]` is used in activities and the input holds the delivery settings literally, the facts table); a second schedule with every valid dedupe status, and whether the backend reads an empty set of replaceable statuses as no policy (the host extension 3.12.5 holds the message "Invalid dedupe statuses: cannot include 'Terminated' while also allowing reuse of running instances…", so the host does read the policy; the fifth reader's `strings` over the cached DLL); the mark read back from a `Terminated` and from a `Failed` try; nothing read back without the flag. None was run while planning: the planning machine has neither `func` nor Azurite for the planning user, and the build user's tools were not checked. **Block** in Task 1.
- Whether the mark is stored before a send can be in flight. From the fifth reader's memory of the Azure Storage backend, the activity's message is queued before the instance's row is written, so for a moment a send is in flight with no stored mark; a read then finds the try running and does nothing, and a terminal state is written only through a checkpoint whose replay sets the status again. Task 1's fourth and fifth facts are the proof asked.
- That an isolated orchestrator uses no control-flow exception, so a `try` around the runner is safe (the fifth reader's memory; not run).
- Whether the alert's one-step orchestration is counted by anything that lists instances (`GetAllInstancesAsync` is called only in `AdminDrain.cs`, which filters by orchestrator name; read by the fourth reader). `EnsureScheduledAsync` itself never lists by prefix (D24).
- Whether Durable's retry on an activity can be given from the orchestrator in the worker model in use, for the entry's write. The third reader found `RetryPolicy(int, TimeSpan, double, TimeSpan?, TimeSpan?)` and `TaskOptions.FromRetryPolicy` in `Microsoft.DurableTask.Abstractions` 1.24.1, so R879's five tries doubling from 5 seconds can be given; not run; tried in Task 1, Step 3. If it cannot, the orchestrator loops on a durable timer; the builder says which.
- That ending an instance leaves a running activity to finish (from memory). The plan assumes it does, which is the safe reading.
- Whether instances can be queried by id prefix on the backend in use. `OrchestrationQuery.InstanceIdPrefix` exists in the client (read); not run; tried in Task 1, Step 3. If it does not work, closure reads the log first and the plan's order is kept by ending instances before the partition is deleted, and the second look's purge (R908) finds a release's instances from the log's entry numbers in the same way; the builder reports which.
- Whether `first` over a filtered one-element list types under `plan-20`'s checker as the rule is written, whether a `filter`'s inner rule may read an input outside its list, and whether a `pass` of `null` ends the check failed and blocks with S08-008. **Block** in Task 7. Read and not run: a check skipped by its own `if` releases (`PlanRunner.Deliverables.cs:98-101`), and a division by zero gives `null` and fails nothing (`V31/JsonLogicFunctions.cs:104`), so neither of the two earlier ways works.
- The text account's lifecycle rule. Since R880 the sweep's second look removes a stray reason blob at its next pass, so the rule is no longer what bounds it; it is still unread. A code comment at `V31/RecordBlobStore.cs:101` says 30 days; the account itself was not read. The builder writes the bound in the pull request.
- Whether the Functions host bounds a request's body below the reason's bound.
- `DeliveryChannels.cs` past line 120.
- Whether the job's state gives everything the V32 compiled package store needs to read a deliverable's kinds outside an orchestration (`ResolveHash` is there, `ConsultGenerationState.cs:2343`; the package's name and version were not opened). If it does not, **block** in Task 5.
- Whether a later plan changes the stored form so that the example package `release`, written at 32 by hand and not one of the 25 that `plan-39` raises, needs a second hand correction after `plan-36`'s (the third read's guess).
- ~~Which members the V32 copy's `IRunRecorder` has beyond the five named.~~ 31's interface has exactly the five (read 2027-01-02, `V31/Run/IRunRecorder.cs`; the facts table). A member an earlier plan added to the V32 copy throws, and is named in the pull request.
- ~~The exact signature of `plan-30`'s `RecordWords`.~~ Named since the cross-plan pass: `DeliveryRow.DeliveryStruct(RecordNames) : JsonObject`, `RecordWords.DeliveryResult(string sharedResult)`, `RecordWords.DeliveryAttempt(string sharedOutcome) : (string Outcome, string? Error)` (`plan-30`, Task 2). The builder uses what `plan-30` built, and a difference from these is listed in the pull request.
- Whether V32's sealer can be called from the sweep and from `EnsureScheduledAsync` with what they hold; the door and `plan-33`'s copy door already call it from a route.

## Revisions (2026-12-26, after the owner's rulings and the independent review)

| Finding or ruling | Handled |
|---|---|
| R701 | Cut from the draft's Part B; one switch |
| R706, R722 | The address read when the job started; the sender for an emailed job |
| R707 to R709 | The reason's stored form, bound and reader; defined in `hash-definitions.md` |
| R713 | The previous-run arm through the Api only |
| R716 | The example package, with two inputs |
| R717 | `CanStartConsults` on the release door, 403 before the job is read |
| R718 | Check 2, 503 `draining` |
| R719 | `TextDeleted` as a final outcome of 32's runner |
| R720 | The healing table: up to three tries, then `failed` entries and an alert |
| R723 | No number of days in a rule or a new sentence |
| Finding 2 | The job is read again after the blob is written; the container is the sweep's; *Review Focus* 4 |
| Finding 3 | The loser's rule; two tests |
| Finding 4 | `V32/RecordBlobStore.cs` gains the part and a single delete; `DeleteTextAsync` forbidden in the door |
| Finding 5 | Closure ends release instances and deletes the log in its first pass, and purges them in its later pass; two tests (this row said "ends, purges by prefix, then deletes the log" until 2026-12-27, which was not the body's order) |
| Finding 6 | One made-up released outcome, `blockedEmail: false`, ids only across the activity boundary; the runner's files listed |
| Finding 7 | The writing activity's rule refuses a second entry |
| Finding 8 | What a `Failed` or `Terminated` instance does; "already exists" caught; the read route said to start a send |
| Finding 12 | `not_sealed` for a job not yet terminal; `job_failed` only for a failed or cancelled one |
| Finding 14 | The drain's producing set; D14 |
| Finding 16 | First the check's own `if` (R727), which does not work; now `first` over a list that can be empty (R744) |
| Finding 17 | No `[Function]` attribute before Task 6 |
| Finding 19 | `RecordStorage >= 13` in closure |
| Finding 22 | `reasonHash` defined, naming `plan-03`'s line-ending rule |
| Finding 26 | The ids-only test covers each activity's output |
| Finding 27 | The previous-run arm checks the chain |
| Findings 1, 9, 10, 15, 18, 20, 21, 28 | In `plan-33-events-log-and-copy.md` |
| Findings 11, 13, 23, 24 | In `plan-35-release-and-log-screens.md` |

**Ruled after the revision (2026-12-26):** the example package was to make "the check did not run" by a second yes/no input read by the check's own `if` (R727; **withdrawn 2026-12-27**, see below); a release's send is one orchestration for each try, with the id `<jobId>|release|<the entry's number>|<try>` (R728).

**Corrected 2026-12-27 (R743, R744).** R727's way does not work: by the code a check skipped by its own `if` releases its deliverable. R743's first remedy, a division by zero, does not work either: it gives `null` and fails no rule. The fixture now makes "the check did not run" by taking the check's `pass` with `first` from a list the second input can leave empty (R744): the section on the example package, D13, Task 6's step 1 and its tests, and the *Not verified* line are changed. The area 17 review also found that the fixture's check, built with `object`, must have a literal `message` and `null` for its four other members (R746, R747).

## Revisions (2026-12-27, after a second independent read)

A reader who wrote none of the three plans and saw no earlier review read them against the sources. Each finding was checked against the cited code before it was applied. The owner ruled two points (R855, R856).

| Finding or ruling | Handled |
|---|---|
| 1, R855 | The orchestration reads the log first and sends only kinds with no entry; the entry's write is retried and, when spent, the instance ends completed with an alert; what two callers that both read "none" do; *Review Focus* 8, on the real orchestrator and not on a stub of it |
| 2 | The read route serves no reason once the text is dropped and deletes a blob it finds then (D17); a test; what is left for the account's lifecycle rule is said |
| 4 | The release never reads the account's settings at the attempt; the fact "as pointers" corrected to "literally"; *Review Focus* 9 |
| 5, R856 | `EnsureScheduledAsync` takes the drain and does nothing while draining (D16); two tests |
| 6 | The false closure claim removed; the purge sits in closure's later pass; both activities do nothing for a job that is gone; what is left is said |
| 9 | `ReleaseRecorder` named; no row is written into the sealed partition; `Text` is on `DeliveryDocument` |
| Findings 3, 7, 8, 12 | In `plan-33-events-log-and-copy.md` |
| Findings 10, 11 | In `plan-35-release-and-log-screens.md` |
| R879, R880, R881 | Ruled after the second read's revision: five tries, doubling from 5 seconds, then the operator alert and no `delivery` entry (R879); the sweep's second look deletes a reason whose job's text is already dropped, a shared change with no effect below storage 13 (R880); a release that read the job just before a closure deleted it can still send once or write one stray entry, accepted and said (R881) |

## Revisions (2026-12-27, after the third independent read)

A third reader, who wrote none of the plans, read them as revised. Each finding was checked against the cited source before it was applied; the owner ruled three points for this area in R908.

| Finding or ruling | Change |
|---|---|
| 1 | `ReleaseRecorder.FlushAsync` does nothing (31's runner calls it after every delivery row, `DeliveryRunner.cs:173-174`); only `RowAsync`, `DecisionAsync` and `NoticeAsync` throw. `DeliveryAsync` catches a spent retry, alerts for that kind and returns, so the other kinds' rows are still written. Two tests with two kinds |
| 2 | `EnsureScheduledAsync` takes `IOperatorAlerts` and the compiled package store; its alert is `RaiseAsync`, not an activity; `KindsOfAsync`; what is done when the kinds cannot be read and for a deliverable with none |
| 4 | Every schedule passes `DedupeStatuses` with every status; the section on two callers rests on that option; the block is proved on the backend with the option set |
| 6 | "The sweep's code does not change" removed; `Jobs/TextRetentionSweep.cs` in D14; the lifecycle-rule sentence replaced by R880's second look; "pointers only" corrected; the drain's line removed from *Not verified* and named in the facts; the sweep's test file is `tests/TextRetentionTests.cs`; `Text` is on `DeliveryDocument` and needs no change; the first Revisions table's row for finding 5 corrected |
| 10 | Closure's release code sits beside the `!IsTerminal` test, for every job at storage 13 or more; a test with a completed job |
| 11 | The door and the write activity seal on demand; rows for `Busy` and `Broken`, and what becomes of the reason's blob; `ReleaseDeliveryHost` named; `TextDeleted` appended last |
| 14, R908 | An account no longer verified may heal its own release by a read; said in the contract; a test |
| 15, R908 | The second look purges release instances that are not pending or running; what that does to R720's table is said, and one case is put to the owner |
| 17 | The white space set of `reasonHash` is named; the Spec line lists R743, R746, R747, R749, R879 to R881, R891, R908; a *Not verified* line for the hand-written example package |
| R891 (area 17's) | The recorder holds whether the runner writes rows after every send or as each result is final |
| Findings 3, 8, 9, 12, 13 | In `plan-33-events-log-and-copy.md` |
| Findings 5, 7, 13 | In `plan-35-release-and-log-screens.md` |
| Finding 16 | Design passages; reported to the planning agent |
| R917, R930 | Ruled after the revision: the second look purges a release's instances only where every kind has its `delivery` entry, so R879's case is never recorded `failed` by the purge; two tests. Where the kinds cannot be read at a heal, nothing is scheduled and the job id is logged, as ruled |

## Revisions (2026-12-28, after the fourth independent read)

A fourth reader, who wrote none of the plans, read them as revised and walked the release's states by hand. Each finding was checked against the cited source before it was applied; every one held. The owner ruled four points for this area (R932 to R935).

| Finding or ruling | Change |
|---|---|
| 1, R932 | `ReleaseDeliveryHost.SendAsync` catches a failed activity and answers a failed send. A try marks itself `sendsStarted` before its first send; after the mark it never ends failed by its own code, and a try with the mark that ended failed or by hand is never followed by another and gets no `failed` entry (D19). The Global Constraint on sending twice is restated. Four tests. A new section, *The release's states* |
| 2, R926 | A log entry's `delivery` struct is made with `plan-30`'s `RecordWords` (D22), by the write activity and by `EnsureScheduledAsync`; `event.schema.json` lists the result words and `text_deleted`; a `failed` entry appended at try 3 has `reason` `null` and no attempts; two tests |
| 3, R933 | Check 9a: the door reads the kinds before it writes and refuses with `package_unavailable`; a heal that cannot read them alerts the operator once (D20) |
| 4 | The second look sits before the jobs legs, in its own `try`; two tests on the two `continue`s |
| 5 | The write activity throws on `Busy`, `Broken` and a failed seal, and returns only for a second entry or a gone job; the send activity answers `TextDeleted` for a gone job; a kind with no channel is judged before the text is read |
| 6, R934 | A send that failed its attempts is not tried again; the section's title, D9 and the contract text say what R720's "scheduled again" means |
| 7 | The orchestrator raises the operator's alert for a `failed` row, once, as 31's does; none for `text_deleted` (the plan's choice) |
| 8 | The backend proof is made in a throwaway host outside the solution; the dedupe set is the client's seven valid statuses; the empty replaceable set is tried first |
| 9, 10 | Two fact rows corrected: which jobs wrote a blocked deliverable's delivery row, and the channel's lines and word for "no address" |
| 12 | The second look's listing and its optional dependencies are named |
| 13, R935 | The example package delivers `["email", "pdf"]`; Owner action 2 reads both messages and both entries |
| 16 | The false `failed` after an activity run twice is said in the contract; `EnsureScheduledAsync` seals on demand for `recordHash`; a `Suspended` try is left alone; the leftover *Not verified* line on R879's kept instance is removed (the mark answers it); one sentence that did not parse is reworded |
| Cross-plan (the across reader's finding 10) | `IOperatorAlerts` is the V32 copy `plan-03` modifies |
| An alert raised once (D21) | The plan's own mechanism for R932's and R933's "once": a one-step orchestration with a fixed id |
| Findings 14, 16 (parts) | In `plan-33-events-log-and-copy.md` |
| Findings 11, 15, 16 (parts) | In `plan-35-release-and-log-screens.md` |
| Finding 16, the design | Parts 07 and 08 hold no passage for R719, R720, R728, R855, R856, R879 or R932 to R935; reported to the planning agent |
| Cross-plan pass after the fourth read (2026-12-28) | D22 names `plan-30`'s `DeliveryRow.DeliveryStruct(RecordNames.As32)` and its two `RecordWords` functions; `text_deleted` as a reason is this plan's own word; this plan's Task 1 is the one place the schema's result words are added (`plan-33`) |
| R964 | The four points are ruled: "accepted" is built as "started" (D19); the alert raised once keeps its one more orchestrator name (D21); a `failed`, `text_deleted` row raises no operator alert; the `failed` entry written when the tries are spent carries `tries_spent`, never `null`, in the table, D22, the schema's words and two tests |

## Revisions (2027-01-02, after the fifth independent read)

A fifth reader, who wrote none of the plans, walked the eighteen states against the code and found no nineteenth. Each finding was checked against the cited source before it was applied; all nine held. The owner ruled the reader's two points (R1033, R1034). Task numbers in the tables above are as they were when each was written; from this revision every task is one higher.

| Finding or ruling | Change |
|---|---|
| A, R1033 | The backend's proofs are the new Task 1, with the mark's two cases and the flag's; it blocks where no host and emulator can be run; Owner action 3 installs the tools; the six tasks after it are renumbered, with every reference in the body; D23 |
| B, R1034 | Kinds that cannot be read on a job whose text is dropped: nothing scheduled, appended or alerted; D20, a states row, a test |
| R1012 | Area `16b`: the title, the branch, the two commands and the issue in Owner actions; commits as `plan-03` words them |
| 1 | The mark is read with `getInputsAndOutputs: true`; a `Failed` or `Terminated` try read without its input counts as marked (D24); a facts row; two tests; Task 1's facts 4 to 6 |
| 2 | The newest instance is found by the tries' ids, never by the prefix; how the second look tells a try from an alert; a test |
| 3 | The Task 5 test name says `tries_spent`, not a `null` reason |
| 4 | Three alert kinds with draft sentences in `V32/OperatorAlerts.cs`, and what `Key` and `Number` carry (D25); the file is in Task 5; two tests |
| 5 | A fault inside `EnsureScheduledAsync` fails neither the door nor the read (D26); `ILogger` in its signature; two tests |
| 6 | The try-3 entries are decided inside the writer; the `spent` alert goes through the alert orchestration, scheduled first, so `EnsureScheduledAsync` no longer takes `IOperatorAlerts`; `ReleaseAlertInput` gains the deliverable; a test |
| 7 | `TextDeleted` adds no attempt; a test |
| 8, 9 | "No job below 32 can start"; `schemas/event.schema.json` |
| Verified | `IRunRecorder`'s five members; the host reads the dedupe policy. The reader's "cheap hardening" (a timer after the mark) is not applied |
| Other reports | `report-35-38`'s `package_unavailable` and `report-39-42`'s one release function with `options` are as this plan already had them; nothing changed here |

## Revisions (2027-01-02, the first sentences sitting)

| Source | Change |
|---|---|
| The first sentences sitting, 2027-01-02 (R1101) | **R1089:** check 7's sentence is "This document couldn't be found in the job.", in place of "The job has no row with that key."; the door's other answers that R1089 lists are clear as drafted. **R1100:** check 9's sentence stays as drafted, with no number of days. Wording only |
