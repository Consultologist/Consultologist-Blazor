# specVersion 32 the release of a blocked deliverable Implementation Plan (Milestone 40, area 16, second pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 16 in one plan. The owner ruled its sixteen open points (R701 to R716), and R701 cut the area into three pull requests; this is the second. An independent reviewer, who did not write the draft, then read it against the rulings, the design and 31's code; its findings are applied here and the owner ruled the seven points they raised (R717 to R723). Nothing was run by the reviewer; every finding is from reading. A second independent reader read it on 2026-12-27; its findings are applied, and the owner ruled the two points it raised (R855, R856). The section *Revisions* at the end lists what changed.

## Context

Area 16 is "Review, release, the recorded copy and the log" (`milestone-size.md`), slice 5 (#1609). This is its second pull request (R701), built on `plan-33-events-log-and-copy.md`: the log, its writer, the door and the rule that an id which is not a job id is nobody's all exist. `plan-35-release-and-log-screens.md` follows with the screens.

**What this plan holds (#1524):** the release door; the reason's text; the `release` entry; the send after the seal, its `delivery` entries, its retries and its alert; what account closure and a drain do with a release; a released blocked deliverable offered as a previous-run input through the Api; the example package `release`.

**A release is an override of a safety check by a named person.** No ruling limits which checks may be released (`review-delivery.md`, ruling 3). What the rulings do fix is who may do it (R717), that it is recorded for life with a hash of the reason (R284), and that the sealed record is never changed (ruling 7).

**Not this plan's:** every screen (plan 35); `bodyHash` and `attachments`, R189, Sent Items, R190, R191 and R715's three rulings (area 17); the previous-run picker (area 19, R713); every sentence's wording (slice 6).

The branch is written as `m40-area-16b`; the name is not checked against factoryctl. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** the job's own account, with the standing to start a job, can release a blocked deliverable of a completed 32 job with a written reason; the release is one chained entry, the document is sent as the job would have sent it, and each send is an entry too.

**Architecture:** the door records the release: it writes the reason to one text blob, appends the entry through `plan-33`'s writer with the "not yet released" rule decided inside it, and schedules a small orchestration. That orchestration first reads the log and leaves out every kind that already has a `delivery` entry (R855), then reuses 32's delivery runner with one made-up released outcome; its inputs, outputs and history hold ids and outcomes only, and the send activity reads the text and the address itself at each attempt. Each piece is written first and not reachable; one task registers the functions (R331, R332).

**Tech Stack:** .NET 10, Azure Functions isolated worker, Durable Functions, Azure Tables and Blobs, xUnit, NSubstitute. No new package.

**Spec:** `docs/customizable-workflow/m40/review-delivery.md`; `design-32/07-checks-deliverables-delivery.md` §§ 5 to 10; `08-record-and-patient-data.md` §§ 7, 9 and 11; `clinician-sentences.md`, "Release and copy"; `design-rulings.md`, R23, R26, R35, R41 to R45, R107, R166, R201, R237, R284 to R286, R331, R332, R683, R701 to R728, R744, R855, R856; `package-questions.md`, P37 to P41; `plan-33-events-log-and-copy.md`, `plan-30-record-names.md`, `plan-03-line-endings.md`, `plan-01-scaffold.md`.

## Counted and read for this plan (2026-12-26)

Counts are on 31's shape. Nothing of 32 exists.

| Fact | Basis |
|---|---|
| 25 fixture packages hold 4 checks, all `terms_subset`, in two packages, and 64 deliverables, 4 with a `check`. Every delivery list is `["pdf"]` | counted, and re-counted by the reviewer |
| A deliverable is blocked in one place, with its composed hash kept: the gate did not complete (S08-008), or completed with `pass` not `true` (S08-007). Which of the two is told only by the check's own row and by the sentence in `stateReason` | read, `V31/Run/PlanRunner.Deliverables.cs:87-118` |
| A blocked deliverable's text is in the job's text blob and is offered when it hashes to `composedHash` | read, `Api/V31/RecordRoutes.cs:165-196` |
| The blob store writes only the parts `produced` and `settled`, `ReadTextAsync` merges only those two, and it deletes only by a job's whole `text/` prefix | read, `V31/RecordBlobStore.cs:15-33, 119-147` |
| The sweep deletes a job's `text/` prefix once, signals `DropText`, and never lists a job whose `TextDroppedAtUtc` is set. It purges the instance whose id is the job id, and no other. Its clock is the account's `retention.outputDays` | read, `V31/RecordRetention.cs:36-55`; `Jobs/TextRetentionSweep.cs:99-131, 176-179, 208, 348-362` |
| The sweep and the sealer find a job's container through `DurableRecordJobs.AccountKindAsync` | read, `Api/V31/RecordSealer.cs:189-190` |
| The delivery address and the choice to be emailed are read at the start and held in the orchestration's input, **literally**, as `V31DeliverySettings(Address, EmailRequested)`; the password is read at the attempt. `[DurableClient]` is used inside activities today | read, `ConsultGenerationOrchestratorV31.cs:25-49`; `V31JobStarter.cs:258-274` (corrected 2026-12-27: it said "as pointers") |
| **When the start values are `null`, 31's channel reads the account's settings as they are at the attempt** | read, `Api/V31/DeliveryChannels.cs:89-91` |
| A job that came in by email delivers to the message's sender, an address matched to the account | read, `Email/EmailIntakeProcessor.cs:343` |
| `DeliveryRunner.Sends` delivers only outcomes in state `Released`; with none, and `blockedEmail` at its default `true`, it sends "No document could be sent". A bundled outcome goes through the archive branch. `DeliveryDocument` carries `Text`; a `DeliverySend` holds its documents, and the host passes the send into the activity's input | read, `V31/Run/Delivery.cs:7, 18-19, 155-183`; `DurableDeliveryHost.cs:24-25` |
| The runner writes each delivery row itself, through the `IRunRecorder` it is built with (`recorder.DeliveryAsync(row)`). A blocked deliverable's job already wrote the row `delivery:<deliverable>/<kind>` into the sealed partition | read, `V31/Run/DeliveryRunner.cs:31-45, 173` |
| Only `Sent` and `NotSetUp` are final outcomes of a send | read, `V31/Run/DeliveryRunner.cs:190-222` |
| With no address, or emailing off, a send's result is `not_sent` | read, `Api/V31/DeliveryChannels.cs:95-99` |
| Starting and rerunning a job need `CanStartConsults`; `CanUseApp` admits an unverified account | read, `Auth/AccountAuthorizer.cs:95-98`; `Jobs/ConsultGenerationTransport.cs:194, 594` |
| Closure ends a job's instance in a first pass over the jobs and purges it in a later pass, after the rows and the blobs are deleted; it deletes the account's blobs by the prefix `{appUserId}/`. Ending an instance does not stop an activity that is already running | read, `Auth/AccountClosure.cs:114-146, 147-149, 176-190`; the second is Durable's behaviour, from memory, not run |
| `host.json` sets no `overridableExistingInstanceStates` | read, `src/Consultologist.Api/host.json` |
| The sweep lists and deletes a job's `text/` prefix, and signals `DropText` after | read, `Jobs/TextRetentionSweep.cs:99-111`; `V31/RecordRetention.cs:36-55` |
| A drain counts only named orchestrators as producing | read, `Jobs/AdminDrain.cs:28-32` |
| A previous run offers a deliverable only when its row's state is `released`, in shared code | read, `Jobs/ConsultGenerationJobStarter.cs:2170-2180` |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md`, the whole `docs/customizable-workflow/package-format-v31/` folder.
- **The freeze:** nothing under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes. `V31FrozenTests` holds it.
- **R683's condition stands:** real patient data is not processed until R250's step is done and no 31 job can start.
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
- **A send is at least once, as the job's own delivery is,** and this plan adds no second way to send twice: a kind that has a `delivery` entry is never sent again (R855).
- **Who may act, and in what order** (R717). No account, 401. An account without the standing to start a job (`CanStartConsults`), 403, before the job is read. Then the job: one that does not exist, another account's, a job below 32 and an id that is not a job id answer 404 with one body, byte for byte, through `plan-33`'s `JobDoor`. **No code of the state table is given to a caller who does not own the job.**
- **One refusal body,** `{ "error", "code" }`, as `plan-33` fixes it.
- **`[Function("…")]` names, routes and activity names are deployed contracts.** No route begins with `Admin`. Every HTTP function applies `FunctionCors`; the release route's one function carries `options`. **No `[Function]` attribute, on the door, the orchestrator or an activity, is written before Task 6.**
- **Shared code changes only where D14 names it,** each for a 32 job alone. The guard `SharedRecordTests.A31Header_IsByteEqualToTodays` passes at every task.
- **Storage stays 13** (R217). A release does not change the sealed row (ruling 7), how long the text is kept (R35), or the job's status.
- **Fictional inputs only,** in every test, fixture and run on dev.
- Every task ends with `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` green. Commit subjects: `Api|PackageFormat|Tests|Docs (M40 area 16): …`.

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
| 7 | the deliverable has a row | 404, `no_row`: "The job has no row with that key." (`plan-33`, D8) |
| 8 | the row's state is `blocked` | 409, `not_blocked`: "This document is not blocked." |
| 9 | the job's text exists, and the stored text hashes to the row's `composedHash` | 409, `text_deleted`: "This document can no longer be released: its text was deleted." (R723: no number of days) |
| 10 | the log holds no `release` entry for the deliverable (R42), decided inside the writer | 409, `already_released`: "This document has already been released." |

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

Then, in this order:

1. **The reason's text is written** as one text blob of the job, in the container the sweep clears (resolved as the sweep and the sealer resolve it, `DurableRecordJobs.AccountKindAsync`), under the job's `text/` prefix, key `release:<deliverable key>:<reasonHash>`, part `reason`, as `{ "content": "<the reason>" }`. `reasonHash` is `CanonicalJson.HashText` of the stored text.
2. **The job is read again.** If `TextDroppedAtUtc` is now set, or the deliverable's text is gone, the door deletes the reason's blob and answers `text_deleted`, and no entry is written. So a release that crosses the sweep leaves no text behind (R107).
   - **The sweep looks again (R880).** Step 2 cannot see a sweep that listed the job's `text/` prefix before the reason was written and signalled `DropText` after the re-read. So `TextRetentionSweep.RunOnceAsync` (shared, not frozen) gets one more leg: for each index row with `RecordStorage >= 13` whose `TextDroppedAtUtc` is set and lies within the last two days (`SecondLookDays`), it calls the record blob store's `DeleteTextAsync` for the job again. The delete is idempotent. It signals nothing and purges nothing. A row below storage 13 is never taken, so for 31 and older jobs the leg does nothing: it is named as a shared change with no effect on them. Two days covers a missed daily run; a reason cannot be written later than that, since the door refuses once `TextDroppedAtUtc` is set. A stray reason is then gone at the next sweep, not at the account's lifecycle rule.
3. **The `release` entry is appended.** `block` is read from the check's row, never from the sentence in `stateReason` (D6).
4. **The send is scheduled** (below).
5. **The answer** is 201 with `{ "entry": {…} }`.

**The loser's blob.** A request that loses check 10 deletes its blob **only when its `reasonHash` differs from the recorded entry's.** A double click, a retry after a lost 201 and a replayed request carry the same reason and so the same key; deleting it would delete the winner's text.

**A replayed request** from the job's own account meets `already_released` and changes nothing. From another account it meets the 404.

### The blob store

`Api/V32/RecordBlobStore.cs` gains the part `reason` for writing, a read of one blob by key and part, and `DeleteOneAsync(key, part)`. `ReadTextAsync` still merges only `produced` and `settled`, so a reason never reaches a row's offered text. **The door never calls `DeleteTextAsync`,** which deletes all of a job's text; a test holds it.

### The reason in the read route

`plan-33`'s read route gives `text: { "reason": "…" }` on a `release` entry only to the job's own account, only while the job's `TextDroppedAtUtc` is not set, only while the blob exists, and only when the stored text hashes to the entry's `reasonHash` (R107, R709). Otherwise `text` is `null`. No screen shows it in Milestone 40.

**Once the job's text is dropped, the reason is never served, and a reason blob found then is deleted** by the read, with `DeleteOneAsync`. The door's re-read (step 2) cannot close every timing: the sweep lists the prefix, deletes, and signals `DropText` afterwards, so a reason written after the listing and re-read before the signal stays, and the sweep never lists that job again. The read route closes it for what is served, and removes the blob at the first read after the drop. A reason nobody reads again stays until the text account's own lifecycle rule; the builder reads that rule and writes its bound in the pull request (see *Not verified*).

### The send after a release

- **One orchestration for each try:** `ConsultGenerationReleaseOrchestratorV32`, instance id `<jobId>|release|<the entry's number>|<try>`, with `<try>` from 1 to 3; input `{ JobId, AppUserId, Deliverable, EntryNumber, Try }`. Scheduling an id that already exists is caught and treated as scheduled.
- **It first reads the log** (R855). `load-release-v32` returns, beside what it returned before, the kinds that already have a `delivery` entry after the release entry. The orchestration gives the runner only the kinds that have none. With none left it ends, having sent nothing. So a later try, a restarted instance and a second caller never send a kind that is already recorded.
- **The entry's write does not fail the instance** (R855). `write-release-delivery-v32` is called with Durable's retry (five tries with a doubling wait from 5 seconds; R879). The send's outcome is already in the instance's history, as an outcome and no text, so a replay or a retried write never sends again. When the retries are spent, the orchestration alerts the operator (`alert-operator-v32`) with the job, the entry's number and the kind, and **ends completed, not failed**: a failed instance would make R720's table schedule the next try, and that try would send again. The case left is a document that was sent and has no `delivery` entry; the operator is told of it, and the log does not show it. It is said in the contract.
- **What the release passes to the runner as its recorder:** an `IRunRecorder` of its own, `ReleaseRecorder`, whose `DeliveryAsync` calls only `write-release-delivery-v32` and whose other members throw. The job's sealed row `delivery:<deliverable>/<kind>` is never written again: the record is not reopened.
- **It reuses 32's `DeliveryRunner`,** given **one made-up outcome**: the deliverable in state `Released`, its bundle `null`, its text `null`; and `blockedEmail: false`. So the "No document could be sent" message can never be sent for a release, the folder's bundle is not applied (P40, E73), and the message is an ordinary delivery message (R44).
- **The host sends ids only.** 32's `DeliverySend` for a release carries the deliverable's key and the destination's kind, and no text. `deliver-release-v32` makes one attempt: it reads the text blob and checks it against `composedHash`; reads the address and the choice from the input of the job's own orchestration instance (R706), which for an emailed job is the message's sender (R722); reads the password at the attempt, as today. **It never takes the channel's fallback to the account's settings at the attempt** (the facts table): when the job's instance is gone the outcome is `TextDeleted`, since the sweep purged it with the text; when the instance is there and its input cannot be read, or holds no delivery settings, the attempt is a failed attempt and is tried again as any other.
- **A send whose text is gone is final** (R719): 32's runner gains a third final outcome, `TextDeleted`, recorded once as a `delivery` entry with result `failed` and reason `text_deleted`, with no further try. The job's instance purged by the sweep is the same case, since the text went with it.
- **Other results follow the job's own delivery:** three tries in the 15-minute window (R41); `emr` and `zip` have no channel and give `not_sent` (P39); no address, or emailing off, gives `not_sent`; a folder without `pdf`, or an account with no document password, gets the link-only message (R45).
- **`load-release-v32`** returns, with no text and no address: the deliverable's key, its title, format, folder and kinds from the compiled package, and the job's limits.
- **A `delivery` entry is written once for each destination,** by `write-release-delivery-v32`, with `account` `null`. An activity may run twice, so its rule refuses when the log already holds a `delivery` entry for that deliverable and kind after the release entry.
- **The writing activity refuses when the job is gone.** Before it appends it reads the job's index row; with none, it writes nothing and returns. So an activity that outlives an account's closure cannot put an entry into a partition closure deleted. The send activity makes the same read before it sends, and sends nothing for a job that is gone.
- **What stays at least once.** A send activity that runs, sends, and is run again by Durable before its result is stored sends twice. The job's own delivery has the same property today; this plan does not change it and says so in the contract.

### A release whose send failed or never started (R720)

`Releases.EnsureScheduledAsync` is called by the release door and by the log's read route. **While the engine is draining it does nothing** (R856): a read during a drain starts no send, so a drain can settle; the next read after the drain ends heals. A release made just before a drain began, whose schedule the drain skipped, is healed the same way. Otherwise, for each `release` entry that does not yet have a `delivery` entry for every kind of its deliverable:

| The newest instance of the release | What is done |
|---|---|
| none | try 1 is scheduled |
| running or pending | nothing |
| `Failed` or `Terminated`, and its try is below 3 | the next try is scheduled |
| `Failed` or `Terminated`, and its try is 3 | a `delivery` entry with result `failed` is appended for each kind that has none, and the operator is alerted (`alert-operator-v32`) |
| completed | nothing |

**The read route is a GET that can start a send.** That is the healing R720 rules; it is said in the contract and in `engine-v32.md`.

**Two callers that both read "none".** `host.json` sets no `overridableExistingInstanceStates`, so what the installed extension does with an id that is scheduled twice is its default, which is not verified here (from memory: it refuses an id that is pending or running and starts a finished one again). The plan does not rest on it:

- `EnsureScheduledAsync` asks for the instance by its id just before it schedules, and schedules only when there is none.
- A refusal by the extension is caught and treated as scheduled.
- If the extension starts a finished instance again, or two callers slip between the read and the schedule, the instance that runs reads the log first (above) and sends only kinds with no entry. Two instances that both run before either wrote an entry are the one window left; it needs two reads inside the time of one send, and the result is two sends and one entry. The builder reads the extension's rule in Task 4 and reports it; if it starts a running instance again, **block**.

### Account closure and the drain (shared code)

- **Closure,** for a job with `RecordStorage >= 13`, in closure's own two passes: in the first pass, where it ends the job's instance, it ends every running instance whose id begins `<jobId>|release|` and then deletes the log's partition; in the later pass, where it purges the job's instance, it purges every instance with that prefix. The instances are found by an id-prefix query, not from the log, so a closure that crashed and runs again still finds them.
- **Ending an instance does not stop an activity that is already running.** So the two activities that act for a release each read the job's index row first and do nothing for a job that is gone (above). Closure deletes the index rows as it does today; a release activity that read the row just before closure deleted it can still send one message or write one entry. The entry would sit in a partition nobody reads and the next closure of that account does not exist; the builder says in the pull request whether closure's last step can delete the log's partitions once more, and the plan asks no more than that.
- **The sweep's code does not change.** A release's history holds no text and no address, and the reason's blob is under the prefix the sweep deletes.
- **The drain** counts `ConsultGenerationReleaseOrchestratorV32` as producing (`Jobs/AdminDrain.cs:28-32`), so a drain waits for a release in flight. The door refuses a new release while draining (check 2), and a read of the log schedules nothing while draining (R856), so nothing new joins the producing set during a drain.

### A released deliverable as a previous-run input

`Jobs/ConsultGenerationJobStarter.cs` offers a source run's deliverable when its row's state is `released`. For a source of spec version 32 or more, a `blocked` row is offered too when the source's log holds a `release` entry for it **and the log's chain holds** (P41). Through the Api only; the picker is area 19's (R713).

### The example package `release` (R716, R201)

`tests/Fixtures/V32/release/`, in the stored form: two yes/no inputs, `finding_present` and `run_check`; one check built with `object`, with no `if` of its own. Its `pass` is taken with `first` from a one-element list that holds the answer made from `finding_present`, filtered so that the list is empty when `run_check` is `false` (R744). With `run_check` on, the check passes or fails with `finding_present`. With it off, `first` gives `null`, the value does not fit the check result format (`pass` is `true` or `false`, never `null`), the check fails on its own and the gate does not complete (read, `V31/Run/PlanRunner.cs:405-428`, `PlanRunner.Deliverables.cs:102-105`; R585). The check's `message` is a literal string and its `passed`, `total`, `uncovered` and `untested` are `null`, as `plan-36-publish-rules-and-empty.md` requires (R746, R747). One deliverable gated by the check; delivery `["pdf"]`. So a test makes `check_failed` or `check_not_run` at will, with no model's help. The exact rule is written against `plan-20`'s checker; `first` and `filter` are area 11's, built before this plan.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | A release needs `CanStartConsults`; reading the log and a copy need `CanUseApp` | R717 |
| D2 | The door refuses during a drain, 503 | R718 |
| D3 | A reason is stored with `\r\n`, trimmed, hashed as stored, at most 2,000 code points | R707, R708 |
| D4 | The reason's blob is keyed by the deliverable and the reason's hash; it is re-checked against the sweep after writing; a loser deletes it only when its hash differs from the recorded one | R107; the review's findings 2 and 3 |
| D5 | Only a job whose status is `completed` can have a release; a job not yet terminal answers `not_sealed`, a failed or cancelled one `job_failed` | R43; the review's finding 12 |
| D6 | `block` is read from the check's row | `PlanRunner.Deliverables.cs:87-118` (read); `review-delivery.md`, ruling 10 |
| D7 | The send is an orchestration for each try, ids only; one made-up released outcome through 32's `DeliveryRunner` with `blockedEmail: false`, recorded through `ReleaseRecorder` and never into the sealed partition | R41, R44; the review's finding 6; the second read's finding 9 |
| D8 | `TextDeleted` is a third final outcome of a send in 32's runner | R719 |
| D9 | Up to three tries of the orchestration, then `failed` entries and an alert | R720 |
| D10 | The address is the one read when the job started; for an emailed job, the sender. The release never reads the account's settings at the attempt | R706, R722; the second read's finding 4 |
| D11 | A `delivery` entry is written once: the activity's rule refuses a second. A kind with an entry is never sent again; the write is retried, and when spent the instance ends completed with an alert | the review's finding 7; R855 |
| D12 | Closure ends release instances by id prefix and deletes the log in its first pass, and purges them in its later pass; the release's activities do nothing for a job that is gone | `review-delivery.md`, ruling 19; the review's finding 5; the second read's finding 6 |
| D16 | `EnsureScheduledAsync` does nothing while the engine is draining | R856 |
| D17 | The read route serves no reason once the job's text is dropped, and deletes a reason blob it finds then. The daily sweep looks again for two days and deletes one nobody read (R880) | R107; the second read's finding 2; R880 |
| D13 | The example package makes `check_not_run` by a `pass` taken with `first` from a list `run_check` can leave empty. A check's own `if` is not used: a check skipped by its `if` releases its deliverable | R716; R743; R744 |
| D14 | Shared code changed: `Auth/AccountClosure.cs` (D12); `Jobs/AdminDrain.cs` (the orchestrator's name in the producing set); `Jobs/ConsultGenerationJobStarter.cs` (P41's arm); `Jobs/ConsultGenerationState.cs` (`ConsultGenerationActivityNames`: `load-release-v32`, `deliver-release-v32`, `write-release-delivery-v32`, and the orchestrator's name, beside the others); `Jobs/ConsultGenerationRecordEventFunctions.cs` (the release function) | read |
| D15 | The sentences this plan adds take the next free ids in `v32/sentences.json`; the pull request lists them | `plan-33`, D13 |

## Owner actions (not tasks)

1. After the merge: deploy dev, and delete the dev 32 records written before it (P37).
2. **R201's run on dev:** upload the example package `release`, run it with `finding_present` set so the check fails, read in History that the note is blocked, release it through the Api with a reason, and read what arrives at the delivery address. Then run it again with `run_check` off, and release that one.
3. Confirm R683's condition before R250's step, as `plan-31-kept-values.md` says.

## Review Focus

1. **Another account must learn nothing, and an unverified one cannot release.** → `AnotherAccountsJob_AnswersAsAJobThatDoesNotExist`, byte for byte; `AnUnverifiedAccount_Answers403_BeforeTheJobIsRead`; `NoStateCode_IsGivenToACallerWhoDoesNotOwnTheJob`, one case for each row of the state table; `AReleaseInstancesId_AnswersAsAJobThatDoesNotExist_OnEveryJobRoute` (`plan-33`'s test, now with a real release instance).
2. **Two releases at once give one, and the winner keeps its reason.** → `TwoReleasesAtOnce_WriteOneEntry_AndTheOtherAnswersAlreadyReleased`, on a table stub that lets both read before either writes; `ALoserWithADifferentReason_DeletesItsBlob`; `ALoserWithTheSameReason_LeavesTheBlob`; `AReplayedRelease_LeavesTheReason`.
3. **The reason is nowhere but its blob.** → `TheReasonsText_IsNowhereButItsBlob`, with a marker word as the reason, over: the entry, every table row written, the job's entity, every log line a capturing logger got, each exception's message, the orchestration's input, custom status and output, and each activity's input **and output**; `NoLogLine_HoldsTheReasonsHash`.
4. **A release that crosses the sweep leaves no text that is served.** → `TheTextSweptBetweenTheCheckAndTheWrite_DeletesTheReason_AndWritesNoEntry`, with a blob stub that deletes the prefix between check 9 and step 1; `AReasonLeftBehindByTheSweep_IsNotServed_AndIsDeletedByTheRead`, with a job whose `TextDroppedAtUtc` is set and whose reason blob still exists and still hashes to its entry; `TheReasonsBlob_IsInTheContainerTheSweepClears`; `TheDoor_NeverCallsDeleteText`.
5. **A refused release writes nothing.** → one test for each of checks 2 to 10, each asserting the log is unchanged and no blob remains.
6. **A released document is never announced as not sent.** → `AReleasedBlockedDeliverable_NeverSendsTheNoDocumentMessage`; `ABundledDeliverable_IsSentAlone_AsOnePlainAttachment`.
8. **A released document is not sent twice by this plan's own retries** (R855). Each test runs the real orchestrator function and the real `Releases` code against an in-memory log and a counting channel; only the channel and the clock are stubs. → `ASendFollowedByAFailedWrite_IsNotSentAgain` (the write throws on its first tries; the channel is called once); `AWriteThatNeverSucceeds_EndsCompleted_AlertsTheOperator_AndTheNextReadSchedulesNothing`; `ALaterTry_SkipsEveryKindThatHasAnEntry`; `ARestartedInstance_OfACompletedRelease_SendsNothing` (the same id run a second time from the start).
9. **A release never goes to an address the job did not start with** (R706). → `WithNoStartValues_TheAttemptFails_AndNoSettingIsRead`, asserting the account's settings store received no call; `WithTheJobsInstancePurged_TheOutcomeIsTextDeleted`.
10. **Nothing is sent or written for a job that is gone, and nothing is scheduled during a drain.** → `AfterClosure_TheSendActivitySendsNothing_AndTheWriteActivityWritesNothing`; `WhileDraining_ARead_SchedulesNothing`; `AfterTheDrain_TheNextRead_SchedulesTheTry` (R856).
7. **The sealed record is not touched.** → `AfterARelease_TheSealedBytesStillHashToRecordHash`, also after the document is deleted and restored from the rows.

---

### Task 1: The contract, pushed and not pinned

**Files (in the submodules, on their `m40-build` branches):**
- `external/consultologist-provenance`: `provenance-record.md`: what a `release` and a `delivery` entry mean; that the reason's text is never in the record; that reading the log can start a send (R720); `hash-definitions.md`: `reasonHash` (the reason with every line ending made `\r\n` by the stored-form rule of `plan-03`, Unicode white space trimmed from both ends, UTF-8, hashed as `CanonicalJson.HashText`).
- `external/consultologist-package-format/v32/sentences.json`: the door's sentences, as drafts, with ids by D15.
- Create: `tests/Fixtures/V32Release/_contracts/` (a test-only copy; Task 6 deletes it).

- [ ] **Step 1:** Write, check, push; do not move a pin.
- [ ] **Step 2:** Full build and suite, unchanged and green. Commit.

### Task 2: The rule of a release, written and not called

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

### Task 3: The blob store and the delivery runner, widened and not used

**Files:**
- Modify: `src/Consultologist.Api/V32/RecordBlobStore.cs` (the part `reason`; `ReadOneAsync`; `DeleteOneAsync`), `src/Consultologist.PackageFormat/V32/Run/DeliveryRunner.cs` and `Delivery.cs` (the final outcome `TextDeleted`; a `DeliverySend` whose `Text` may be `null`)
- Test: `tests/V32Release/ReasonBlobTests.cs`, `tests/V32Run/DeliveryRunnerTests.cs` (tests added)

- [ ] **Step 1:** Tests: `AReason_IsWrittenAndReadBack`; `DeleteOne_RemovesOnlyThatBlob`; `ReadText_DoesNotMergeAReason`; `TextDeleted_IsFinal_AndIsRecordedOnce`; `AJobsOwnDelivery_RunsAsBefore` (every existing runner test unchanged). Run: fail.
- [ ] **Step 2:** Implement.
- [ ] **Step 3:** The classes and the full suite. Commit.

### Task 4: The send after a release, written and not scheduled

**Files:**
- Create: `src/Consultologist.Api/V32/ConsultGenerationReleaseOrchestratorV32.cs`, `LoadReleaseV32Activity.cs`, `DeliverReleaseV32Activity.cs`, `WriteReleaseDeliveryV32Activity.cs`, `ReleaseRecorder.cs`, `Releases.cs` — **with no `[Function]` attribute**
- Modify: `src/Consultologist.Api/Jobs/ConsultGenerationState.cs` (the three activity names and the orchestrator's name, appended beside the others)
- Test: `tests/V32Release/ReleaseOrchestratorTests.cs`, `DeliverReleaseTests.cs`, `ReleasesTests.cs`

**Interfaces:**
- Consumes: Task 3's runner and store; `IRecordEventStore` (`plan-33`); `DeliveryChannels`, `IDeliveryHost`, `IRunRecorder.DeliveryAsync`, as the V32 copy has them after `plan-30`; `IEngineDrain.IsDrainingAsync` (`Jobs/EngineDrain.cs:28-31`).
- Produces:
  ```csharp
  public sealed record ReleaseOrchestrationInput(string JobId, string AppUserId, string Deliverable, int EntryNumber, int Try);
  public sealed record ReleaseLoaded(string Deliverable, string Title, string Format, string Folder, IReadOnlyList<string> Kinds,
      IReadOnlyList<string> KindsAlreadyRecorded, JsonObject Limits);   // R855: read from the log at the instance's start
  public sealed class ReleaseRecorder : IRunRecorder { }   // DeliveryAsync calls write-release-delivery-v32; every other member throws
  public static class Releases
  {
      public const int MaxTries = 3;   // R720
      public static string InstanceIdOf(string jobId, int entryNumber, int attempt);
      public static string InstancePrefixOf(string jobId);
      public static Task EnsureScheduledAsync(DurableTaskClient client, IRecordEventStore log, IEngineDrain drain, ConsultGenerationJobState job, CancellationToken ct);   // does nothing while draining (R856)
  }
  ```

- [ ] **Step 1:** Tests, on the test orchestration context and stubbed channels: `ASentRelease_WritesOneDeliveryEntryForEachKind`; `AnEmrKind_IsRecordedNotSent`; `NoAddress_IsRecordedNotSent`; *Review Focus* 6; `AFailedSend_IsTriedThreeTimes_ThenAlertsTheOperator`; `TextGoneAtTheAttempt_IsFinal_WithNoFurtherTry` (R719); `TheAttempt_ReadsTheAddressOfTheJobsStart` (R706); `AnEmailedJobsRelease_GoesToTheSender` (R722); `TheWriteActivityRunTwice_WritesOneEntry`; `TheReleaseOrchestrationsInputsAndOutputs_HoldIdsOnly`; one test for each row of R720's table; `TwoReadsAtOnce_ScheduleOneInstance` (on a client stub: it shows the read before the schedule and the caught refusal, and nothing about the extension); *Review Focus* 8, 9 and the first two of 10, which do not run on a stub of what they prove; `TheRelease_WritesNoRowIntoTheSealedPartition`; `AfterThreeFailedTries_FailedEntriesAreWritten_AndTheOperatorIsAlerted`. Run: fail.
- [ ] **Step 2:** Implement. If the job's own orchestration input cannot be read from an activity, **block** and report. If an instance id may not hold `|`, **block** and report. Read what the installed Durable extension does when an id is scheduled a second time, for a pending, a running and a finished instance, and write it in the pull request; if it starts a running instance again, **block**.
- [ ] **Step 3:** The classes, `DurablePayloadReplayTests`, and the full suite. Commit.

### Task 5: The door's handler, the reason in the read, closure, the drain and the previous-run arm, written and not registered

**Files:**
- Modify: `src/Consultologist.Api/V32/RecordEventRoutes.cs` (`PostReleaseAsync`, no attribute; `GetEventsAsync` fills `text.reason` and calls `Releases.EnsureScheduledAsync`), `src/Consultologist.Api/Auth/AccountClosure.cs` (D12), `src/Consultologist.Api/Jobs/AdminDrain.cs` (the producing set), `src/Consultologist.Api/Jobs/ConsultGenerationJobStarter.cs` (the 32 arm of the released test, taking an optional `V32.IRecordEventStore`, appended last)
- Modify, shared (R880): `src/Consultologist.Api/Jobs/TextRetentionSweep.cs` (`IsSecondLookDue(entry, now)`; the leg in `RunOnceAsync`, after the jobs legs, in its own `try` so a failure there fails no other leg); its tests in `tests/TextRetentionSweepTests.cs`: `AStorage13Job_DroppedYesterday_HasItsTextPrefixDeletedAgain`, `AStorage13Job_DroppedThreeDaysAgo_IsNotTaken`, `AStorage12Job_IsNeverTaken`, `TheSecondLook_SignalsNothing_AndPurgesNothing`, `AReasonWrittenAfterTheSweepsListing_IsGoneAfterTheNextSweep` (a blob stub that holds one reason blob for a dropped job).
- Test: `tests/V32Release/ReleaseDoorTests.cs`; `tests/AccountClosureTests.cs`, `tests/V32Scaffold/JobDoorsTests.cs` and the drain's tests (tests added)

- [ ] **Step 1:** Tests: *Review Focus* 1 to 5 and 7; `TheDoor_ChecksInTheTablesOrder`; `ARelease_WritesTheBlob_ReadsTheJobAgain_ThenTheEntry_ThenSchedules`; `WhileDraining_TheDoorAnswers503_AndWritesNothing` (R718); `TheReasonsText_IsServedOnlyToItsOwner_WhileItHashesToItsEntry`; `AfterTheSweep_TheReasonIsNull`; *Review Focus* 4's second test and the last two of 10; `Closure_EndsEveryReleaseInstance_AndDeletesTheLog_ThenPurgesThemInItsLaterPass`; `Closure_Rerun_StillFindsThem`; `ADrain_WaitsForAReleaseInFlight`; `AReleasedBlockedDeliverable_IsOfferedAsAPreviousRunInput`; `ABlockedOne_IsNotOffered`; `ABrokenChain_OffersNothing`; `A31Source_IsOfferedAsToday`. Run: fail.
- [ ] **Step 2:** Implement.
- [ ] **Step 3:** The classes, `SharedRecordTests`, and the full suite. Commit.

### Task 6: The switch

**Files:**
- Create: `tests/Fixtures/V32/release/` (the example package above, in the stored form, with its snapshot and goldens).
- Modify: `src/Consultologist.Api/Jobs/ConsultGenerationRecordEventFunctions.cs` (`ReleaseConsultGenerationJobDeliverable`, with `options`); the `[Function]` attributes on the orchestrator and the three activities; `ApiServices.cs`; `tests/FunctionRegistrationTests.cs` (one function, one orchestrator, three activities, once each); the two pins; `docs/customizable-workflow/engine-v32.md` (the release; that a read can start a send; what closure and a drain do).
- Delete: `tests/Fixtures/V32Release/_contracts/`.

**What moves:** nothing recorded in an earlier golden. New: the example package's own goldens. The pins move.

**Earlier plans' tests this task turns:** `plan-33`'s `OneFunctionForEachRoute_CarriesOptions` and `NoTwoFunctions_ShareARouteAndAVerb` now cover the release route; the V32 copies of the two contract tests `plan-33` names, if they read the pinned folders.

- [ ] **Step 1:** Tests: `TheReleasePackage_Publishes`; `WithTheFindingPresent_ItsNoteIsBlocked_CheckFailed`; `WithRunCheckOff_ItsNoteIsBlocked_CheckNotRun`; `Released_ItIsSent_AndTheLogHoldsAReleaseAndADelivery`, end to end on the offline harness with stubbed channels, for both blocks. Run: fail. If the check with `run_check` off does not end failed, or its deliverable is not blocked with S08-008, **block** and report (R744 is read in the code and ruled, not run).
- [ ] **Step 2:** Wire. Full build and suite; `.github/scripts/run-e2e.sh`.
- [ ] **Step 3:** Open the pull request into `m40-build`, with Owner action 2 written out and the sentence ids taken (D15).

---

## Not in this plan, and carried

- **`plan-35-release-and-log-screens.md`:** the Release box, the log in History, the lost success shown as success, what the box may promise about a send.
- **Area 17:** `bodyHash` and `attachments` on the delivery row and in a `delivery` entry (R188); R189; Sent Items; R190 (what an email sender is told while a deliverable is blocked); R191; R715's three rulings, R106 with R237 first.
- **Area 19:** the previous-run picker listing a deliverable released by an entry (R713).
- **Slice 6:** every sentence here is a draft; sentences that say "7 days" (R723); R201's run is Owner action 2.
- **Milestone 41:** the reason's text on a screen (R709); the `edit` kind.

## Verification (end to end)

1. `dotnet build Consultologist.sln` and the suite are green after every task; `.github/scripts/run-e2e.sh` after the switch.
2. On the offline harness: the example package blocks its note both ways, a release sends it, and the log's chain holds from `recordHash`.
3. On dev, Owner action 2.

## Not verified while planning (the builder reports, and stops where noted)

- Anything on 32's shape.
- Whether an activity can read the input of the job's own orchestration instance. The reviewer read that `[DurableClient]` is used in activities and the input holds pointers only; not run. **Block** in Task 4.
- Whether `|` is accepted in a Durable instance id. **Block** in Task 4.
- What the installed extension does when an id is scheduled twice (`host.json` sets no `overridableExistingInstanceStates`). The plan rests on the log read at the instance's start, not on that rule; the builder reads it and reports. **Block** only if a running instance is started again.
- Whether Durable's retry on an activity can be given from the orchestrator in the worker model in use, for the entry's write. If not, the orchestrator loops on a durable timer; the builder says which.
- That ending an instance leaves a running activity to finish (from memory). The plan assumes it does, which is the safe reading.
- Whether instances can be queried by id prefix in the client in use. If not, closure reads the log first and the plan's order is kept by ending instances before the partition is deleted; the builder reports which.
- Whether `first` over a filtered one-element list types under `plan-20`'s checker as the rule is written, whether a `filter`'s inner rule may read an input outside its list, and whether a `pass` of `null` ends the check failed and blocks with S08-008. **Block** in Task 6. Read and not run: a check skipped by its own `if` releases (`PlanRunner.Deliverables.cs:98-101`), and a division by zero gives `null` and fails nothing (`V31/JsonLogicFunctions.cs:104`), so neither of the two earlier ways works.
- How the door learns that a drain is on; the builder reads `Jobs/EngineDrain.cs` and uses what the job starter uses.
- The text account's lifecycle rule. Since R880 the sweep's second look removes a stray reason blob at its next pass, so the rule is no longer what bounds it; it is still unread. A code comment at `V31/RecordBlobStore.cs:101` says 30 days; the account itself was not read. The builder writes the bound in the pull request.
- Whether the Functions host bounds a request's body below the reason's bound.
- `DeliveryChannels.cs` past line 120; `AlertOperatorV31Activity`'s input.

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
| Finding 5 | Closure ends, purges by prefix, then deletes the log; two tests |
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
