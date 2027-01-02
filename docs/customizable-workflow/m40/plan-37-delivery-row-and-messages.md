# specVersion 32 what a delivery records and says: hashes, messages, Sent Items and the PDF's footer Implementation Plan (Milestone 40, area 17b: the second pull request of area 17)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 17 in one plan. The owner ruled its fifteen open points (R729 to R743), and R729 cut the area into three pull requests; this is the second. An independent reviewer, who did not write the draft, then read it against the sources and made its own measurements; its findings are applied, and the owner ruled the nine points it raised (R744 to R752). A second independent reader, who wrote none of it and saw no earlier review, read it on 2026-12-27; its findings are applied, and the owner ruled its points (R859 and R860 for this plan). A third independent reader read it on 2026-12-27 as revised; its findings are applied, each checked against the code first, and the owner ruled its points (R891 and R892 for this plan). A fourth read followed on 2026-12-28 (R926, R936, R968). A fifth independent reader read it on 2027-01-02; its findings are applied, with R1012. The section *Revisions* at the end lists what changed.

## Context

Area 17 is the last area of slice 5 (#1609); it is three pull requests (R729). This plan follows `plan-36-publish-rules-and-empty.md` and is followed by `plan-38-grid-tables.md`. It is built on area 16: the log and its `delivery` entry (`plan-33-events-log-and-copy.md`), the release's send and the runner's `TextDeleted` outcome (`plan-34-release.md`), and the log's lines in History (`plan-35-release-and-log-screens.md`); and on `plan-30-record-names.md`, which already respelled the delivery values (R670), so nothing is respelled here.

The build is run by factoryctl into `m40-build`, as area `17b` on branch `m40-area-17b` (R1012: the second plan of an area takes the area's id with a `b`). The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**What it holds:** `bodyHash` and `attachments` on a delivery row, on each attempt and in a `delivery` log entry (R188, R733 to R735; #1443); what a message names while a deliverable is blocked or held (R190, R738); a failed 32 job's message, sent after the job is final and recorded in the log (R739, R749); sent messages no longer saved to Sent Items (`review-delivery.md`, ruling 5; R736); the job id in every PDF's footer (R189, R737); the hashes shown in History (ruling 15; R742).

**Two of its changes are in shared code and reach every spec version at the deploy that carries this pull request, before 32 is on (R741):** Sent Items off, and the footer.

**Not this plan's:** the publish rules (`plan-36`); grid tables (`plan-38`). **Slice 6:** every sentence's wording (#1483); History and Create at 32 (area 19); turning 32 on (area 20). **Milestone 41:** a "check this file" page. **Milestone 42:** the unencrypted PDF's hash (#1540).

**Goal:** a 32 job's delivery records a hash of each thing it handed to the mail service at each attempt, tells the receiver about a blocked or held document and about a failed job, leaves no copy in Sent Items, and prints the job id on every PDF page.

**Architecture:** the pieces are written first and unreached, the contracts pushed and not pinned, then one task switches them on (R331, R332). The hashes are computed inside the send activity, on the message it has composed and before it sends, and travel back in the send's outcome, so they survive a timeout. A failed job is finalized first; its message is sent after, and recorded as an entry in the log, which takes entries after the seal.

**Tech Stack:** .NET 10, Azure Functions isolated worker, Durable Functions, PDFsharp-MigraDoc 6.2.4, PdfPig 0.1.15 (tests), xUnit, NSubstitute, bUnit. No new package.

**Spec:** `docs/customizable-workflow/m40/review-delivery.md`; `design-32/07-checks-deliverables-delivery.md` §§ 5, 6.3, 9 to 13; `08-record-and-patient-data.md` §§ 7, 8, 9 and 13; `design-rulings.md`, R41, R43, R44, R128, R166, R168, R188 to R190, R331, R332, R670, R683, R706, R719, R720, R722, R728, R729 to R758, R859, R860, R891, R892, R908, R926, R936; `clinician-sentences.md`; `plan-30-record-names.md`, `plan-33-events-log-and-copy.md`, `plan-34-release.md`, `plan-35-release-and-log-screens.md`, `plan-09-locale.md` (the dev rule for jobs in flight), `plan-03-line-endings.md`, `plan-01-scaffold.md`. Also `design-rulings.md`, R968, R1012.

## Counted and read for this plan (2026-12-27)

Nothing of 32 exists; every code fact is 31's or shared.

| Fact | Basis |
|---|---|
| 31's six record goldens hold 6 delivery rows, in 3 of them. **At 32 they hold 4:** `plan-36`'s switch takes `email` out of `checked-note`'s folder, and its two `email` rows leave. Each has the members `key`, `deliverable`, `kind`, `result`, `reason`, `atUtc`, `attempts` | counted twice |
| Every mail the product sends goes through one function, which writes `"saveToSentItems": true`. Eight call sites: the 31 delivery channel, the 5 to 30 reply, the address-check message, the cancel message, operator alerts and the weekly summary, and three intake replies | read, `Email/GraphMailClient.cs:451-493` (the flag at `:488`); the count confirmed by the reviewer |
| Nothing reads Sent Items: no code, test, script or operator step. Replies are fresh messages with no threading; the intake lists only the Inbox and its child folders | read by the reviewer |
| Graph: "Specify it only if the parameter is false; default is true." The pages describe a mailbox setting that keeps a copy whatever the flag says, for mail a delegate sends. The engine sends app-only, as the mailbox itself (`/users/{mailbox}/sendMail`); the pages do not say whether that setting applies then | read, Microsoft Learn, `user-sendmail` and "Send Outlook messages from another user"; Graph was not called |
| No test builds a `GraphMailClient` or reads `saveToSentItems` | searched by the reviewer |
| A message's body is plain text the engine composes: fixed text, the documents' titles and the History link. It holds no document text. A deliverable's title is a header literal, never built from data | read, `Email/SendEmailIntakeReplyActivity.cs:224-289`; `Api/V31/DeliveryChannels.cs:60-70` |
| Subjects are fixed. An attachment's name is `<deliverable id>-<first 8 of the job id>.pdf`, or `<folder>-<first 8>.zip` for a bundle | read, `DeliveryChannels.cs:213-219` |
| Every send goes to the address in the orchestration's input: the account's verified delivery address for app, reschedule and Forms starts, and the message's own sender for the email door (R722). No request member reaches an address, a subject, a body or an attachment's name | read by the reviewer, `ConsultGenerationTransport.cs:269-272, 507-514`; `Forms/FormsIntake.cs:262-275` |
| PDFs are made at each attempt and encrypted with the account's password under a fresh key (AES-256); never stored | read, `Email/ConsultDocumentPdf.cs:171-178` |
| The PDF has no header or footer. `Render` takes an optional context with the job id; both callers pass it: the 5 to 30 reply and 31's frozen channel | read, `ConsultDocumentPdf.cs:85-154`; `SendEmailIntakeReplyActivity.cs:191-195`; `Api/V31/DeliveryChannels.cs:216` |
| **A footer line moves nothing.** On a 7-page document of plain paragraphs, a 7 pt line in `section.Footers.Primary` with the code's 2 cm bottom margin: the same page count, no body word moved, the footer at about 37 pt from the bottom and the lowest body line at about 70 pt | measured by the reviewer, MigraDoc 6.2.4 with the repository's fonts |
| Not measured: the footer with the walker's tables, or through the encrypted `Render` itself | the reviewer |
| The footer and the flag turn no existing test red: `tests/V31Engine/DeliveryChannelsTests.cs:179-181` uses `Contains`; `SendEmailIntakeReplyAttachmentTests` reads only `%PDF`; the two `PdfRenderContext` uses in `ConsultDocumentPdfTests.cs:196-218` read the logger; the 31 PDF tests (`:317, :385`) and `Pdf30GoldenTests.cs:83` pass no context | searched by the reviewer |
| An attempt's own two-minute bound leaves the channel as an `OperationCanceledException`, and the activity answers `Failed, "timeout"` with nothing else. An activity that died gives `Failed, "error"` in the host. Only the HTTP client's 30-second timeout is caught inside the channel | read, `Api/V31/DeliveryChannels.cs:101-104`; `DeliverV31Activity.cs:55-60`; `DurableDeliveryHost.cs:28-31`; `GraphMailClient.cs:509` |
| 31's "nothing released" message names only blocked or held deliverables that a mail kind delivers | read, `V31/Run/Delivery.cs`, `Blocked()` |
| **31's runner writes every delivery row only at the end,** after every send is final or the window has closed: one loop over the destinations hands each row to the recorder and flushes after each. A fault during delivery leaves the runner before any row is handed over | read, `V31/Run/DeliveryRunner.cs:97-177` |
| The runner is built on a host and a recorder, and takes a list of deliverable outcomes; a row's key is `delivery:<deliverable>/<kind>`, one for each document of a send. A send with no document gives no row | read, `DeliveryRunner.cs:39-60, 150-175` |
| Only the delivery host sees each send's outcome as it lands; the orchestrator gets the runner's result when it ends, and nothing from a runner that faulted | read, `Api/V31/DurableDeliveryHost.cs:16-35`; `ConsultGenerationOrchestratorV31.cs:274` |
| The link-only send of `Blocked()` carries `EveryDeliverableBlocked: true`; its rows' reason is the constant "every deliverable blocked", and its message says "No document could be sent" | read, `V31/Run/Delivery.cs:212, 236`; `DeliveryRunner.cs:159`; `Api/V31/DeliveryChannels.cs:95, 117-130` |
| The operator's alert for a failed delivery is `OperatorAlert(DeliveryFailed, jobId, <the first failed row's key>, <count>)`, raised by the orchestrator from the runner's result | read, `ConsultGenerationOrchestratorV31.cs:284` |
| 31's activity tells its own two-minute bound from the host stopping: it answers `timeout` only when the bound fired and the host's token did not | read, `DeliverV31Activity.cs:48-60` |
| At 31 a message names a blocked or held deliverable only when nothing was released | read, `Delivery.cs:150-160, 229-239` |
| A failed 31 job sends nothing. A 5 to 30 job finalizes first and then sends "Your consult run did not complete" to any job with an address and emailing on | read, `ConsultGenerationOrchestratorV31.cs:174-178`; `Jobs/ConsultGenerationEngine.cs:2990, 3030-3065` |
| 31's orchestrator fails a job at four places: the plan not loading (127-131), the inputs not loading (137-141), the run failing (173-178), and the `catch` (181 on). The first two have no recorder | read, `ConsultGenerationOrchestratorV31.cs` |
| The record is sealed when a job is finalized and never reopened | read |
| A job's own send carries each document's text as the activity's input; only a release's send is ids-only | read, `DeliverV31Activity.cs:14`; `plan-34-release.md`, D7 |
| History groups delivery rows by deliverable key: `Shared/History31/Deliverables31.razor:70` through `Record31.DeliveriesOf(deliverableKey)` (`Record31.cs:163`); banners at `Banners31.cs:41-52` | read by the reviewer |
| `docs/CONFIGURATION.md:413-426` names Sent among the mailbox's folders and "mailbox copies … for a short debugging window" | read by the reviewer |
| `host.json` does not turn on tracing of activity inputs and outputs. 31's delivery log line holds no hash | read by the reviewer |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md`, the whole `docs/customizable-workflow/package-format-v31/` folder.
- **The freeze is never broken:** nothing under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes. `V31FrozenTests` holds it. `Email/GraphMailClient.cs` and `Email/ConsultDocumentPdf.cs` are outside both folders (read).
- **31's three log lines stay as they are, on one condition (R683):** real patient data is not processed until R250's step is done and no 31 job can start (part 08 §§ 8 and 13; part 09 § 10). No log line this plan adds holds a hash of a document, a body or an attachment.
- **What is kept, from part 08, word for word:**
  - "`kept` means 'the value cannot hold free text'. It does not mean 'the value says nothing about the patient'." (§ 7.1)
  - "The record as a whole is handled as patient data for its life." (§ 7.1)
  - "Retained text is never in a row: it is in the job's text blobs, and the row holds a hash." (§ 1.1)
  - "The sweep deletes text blobs and never rewrites a row." (§ 7.5)
  - "A hash of a small value is patient data. A hash of a boolean, a date, a number or an enum can be reversed by trying every value." (§ 7.3)
  - "No kept value and no per-leaf hash is sent to telemetry." (§ 8)
- **No message body holds a document's text, and no path lets a caller choose an address.** A send is caused only by a job ending or by a release; the address is the one read when the job started (R706, R722). A test holds each.
- **A message names a deliverable by its title and a state word only.** Never the check's `message`, never a row's reason.
- **Shared code changes only where this plan names it** (D12), each with its guard test and its effect on 31 and 5 to 30 jobs stated from the code.
- **Explicit over default.** Every member this plan adds is always written; `null` only where it cannot apply.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.
- **Contracts are pushed and not pinned until the switch.** No `[Function]` attribute is added before Task 6; the one activity this plan adds takes its attribute there.
- **The Web changes only what a ruling allows:** the hashes shown in History (`review-delivery.md`, ruling 15; part 07 § 10; R742), and the log's line for a failed job's message (R749, in `plan-35`'s `EventLog32`).
- **Fictional inputs only.** No Graph call, no mailbox read, no production read in any test. Commits are signed by the build user's key and their subjects follow the runbook's; nothing is merged, tagged, released or deployed by the session.

## The hashes (R188, R733 to R735)

A send's outcome carries what the engine handed to the mail service at that attempt:

| Member | What it is | Kept for life; can it hold free text or name a patient? |
|---|---|---|
| `bodyHash` | SHA-256 of the message's text body in the stored `\r\n` form, UTF-8, written `sha256:<hex>` (R735) | No. The body is fixed text, the documents' titles (header literals) and the History link with the job id. The record and the package already give all of it, so the hash adds nothing |
| `attachments` | `[{ "name", "hash" }]`, one for each attachment as sent: the encrypted PDF, or the one `.zip` of a bundle (R734). `[]` for a link-only message | `name` is package text and eight characters of a random id. `hash` is of bytes encrypted under a fresh random key at each attempt; it differs at every attempt and cannot be turned back into the text |

- **Where they sit (R733):** on each entry of the row's `attempts`, for an attempt that composed a message, sent or not; and on the row itself, the hashes of the attempt that was accepted. Both are `null` on a row or an attempt with no message: a kind with no channel, an address not set, emailing off.
- **Why each attempt:** a PDF is made again at each try, so three tries give three different files. A try that timed out may still have been delivered, and its file would match no hash if only the last were kept.
- **The channel composes and hashes before it sends, and catches the attempt's bound itself.** 32's channel builds the message, computes the hashes, then sends inside a `try` that turns the bound's cancellation into `Failed`/`timeout` **with the hashes**. At 31 that cancellation leaves the channel with nothing (read); R733 was ruled for exactly this case. **The channel is given both tokens,** the bound's and the host's, and answers `timeout` only when the bound fired and the host's did not, as 31's activity tells them apart (read). A stop of the host is not recorded as a timeout: it leaves the channel as at 31.
- **An attempt whose activity never answered has `null`.** The host gives `Failed`/`error` and knows no hash; the contract says so. A release's try whose orchestration failed (R720, R728) leaves no attempt and no hash.
- **In a `delivery` log entry** (`plan-33`'s entry, `plan-34`'s writer): the same two members, under the same names (R188, R168).
- **Types:** `SentAttachment(string Name, string Hash)` sits in `src/Consultologist.PackageFormat/V32/Run/`, beside `DeliverySendOutcome`, `DeliveryAttempt` and `DeliveryRow`, since the format library does not reference the Api. The helper that computes them from a Graph message, `SentHashes`, sits in `src/Consultologist.Api/V32/` and returns that type.
- **What goes into a history:** a send's outcome gains two hashes and file names, and no text. A job's own send still carries each document's text as the activity's input, as at 31; only a release's send is ids-only (`plan-34`). This plan does not change that.
- **What a holder can do:** compute the SHA-256 of the file received and compare it with History. **What `bodyHash` shows:** what the engine asked Graph to send. A mail system may change line endings or add text, so a receiver may not be able to reproduce it (R735).
- **Not hashed (R188):** the plain-text form; the unencrypted PDF.

## What a message names (R190, R738)

| Case | At 31 | At 32 |
|---|---|---|
| Something was released, and another deliverable is blocked or held | the message does not mention it | every delivery message of the job gains one line for each such deliverable **that a mail kind delivers**: its title and that it was not sent |
| Nothing was released | one link-only message naming them | unchanged |
| Documents were released, but only to kinds that send no mail (`emr`, or `[]`), and a blocked or held deliverable has a mail kind | nothing is sent: `Sends` calls `Blocked()` only when nothing was released (`V31/Run/Delivery.cs:157-159`), so an email sender hears nothing | **a link-only message is sent,** naming each such deliverable (R860), with a reason of its own on its rows (R892) |
| After a release (`plan-34`) | no release | an ordinary delivery message for that one document; it names nothing else (R44) |

- **The filter is 31's:** a blocked or held deliverable in a folder whose kinds are `[]` or `["emr"]` is not announced, since no message would ever have carried it.
- **R860, in code:** V32's `Sends` adds one link-only send when the released deliverables produce no send of a mail kind and at least one blocked or held deliverable has one. It is behind `tellOfWithheld`, like the lines.
- **It is not `Blocked()`'s send (R892).** That send says, on its rows and in its message, that every deliverable was blocked, which is untrue here: a document was released. V32 builds this one with `DeliveryPlan.WithheldOnly()`: the same documents and kinds as `Blocked()` would list, `EveryDeliverableBlocked` `false`, and a new trailing member `NothingMailed: true`. Its rows carry the reason `DeliveryPlan.NothingMailed`, a draft: "sent as a link only: nothing released goes by mail". Its message is the ordinary link-only message with the two lines below for each named deliverable, and without "No document could be sent". The reason's and the message's wording go to slice 6's sitting.
- **`DeliverySend` (V32) gains `Withheld`:** `[{ deliverable, title, state }]`, package text and a state word.
- **Draft lines, for slice 6:** "<title> was not sent: it is blocked. Open it in History." and "<title> was not sent: it is held. Open it in History."

## A failed 32 job's message (R739, R749)

**The job is finalized first. The message is sent after, and recorded as a `delivery` entry in the log, not as a row.**

| Where the job fails | A recorder exists | The message | The log entry |
|---|---|---|---|
| The plan does not load | no | sent | written |
| The inputs do not load | no | sent | written |
| The run fails | yes | sent | written |
| The orchestrator's `catch` | may not | sent | written |
| The model check fails (`check-start-v32`, after the header's first call; added by `plan-47`, R941) | no | sent | written |

- **In all of them** (four built here; the fifth, the model check's, is added by `plan-47`, which builds its send by this plan's mechanism and adds its case to `AFailedJob_IsFinal_BeforeItsMessageIsTried`): the orchestrator finalizes the job and then, when the job's start read an address and emailing was on, schedules one send of kind `email` with the flag `JobFailed`, through 32's runner: up to three tries in the window, and the operator's alert as for any failed delivery. The job is final the whole time; nothing waits on mail.
- **How that one send runs (D15).** The send has no document, so the runner's ordinary path would write no row and tell nobody its result (read). Four pieces carry it:
  - **The runner's entry:** V32's `DeliveryRunner` gains `RunOneAsync(DeliverySend send) : Task<DeliverySendFinal>`. It gives the one send the same tries, waits and window as any destination, hands nothing to the recorder, and returns `DeliverySendFinal(string Result, string? Reason, DateTime? AtUtc, IReadOnlyList<DeliveryAttempt> Attempts, string? BodyHash, IReadOnlyList<SentAttachment>? Attachments)`.
  - **The recorder:** the runner is built for this with `NoRowsRecorder`, new in `V32/Run/`, whose every member throws; `RunOneAsync` calls none. Two of the four endings have no recorder of the job's, and the record is sealed by then, so the job's own is never used here.
  - **The host** is 32's `DurableDeliveryHost` on the job's own input, as for the job's delivery: this is the job's own orchestration.
  - **Who writes the entry:** the orchestrator turns the result into `WriteJobFailedDeliveryV32Input(JobId, AppUserId, Kind, Result, Reason, AtUtc, Attempts, BodyHash, Attachments)` and calls `write-job-failed-delivery-v32`. The input has no address member. **The words are respelled at the write (R926).** `DeliverySendFinal.Result` and each attempt's outcome are 32's in-memory words, which are today's (`not sent`, `failed`; `plan-30`, D7). The entry is a stored thing and holds the stored words, so the write activity builds the entry's `delivery` struct with `plan-30`'s `DeliveryRow.DeliveryStruct(RecordNames.As32)` (which respells by `RecordWords.DeliveryResult` and `RecordWords.DeliveryAttempt`), as a row writer does, and never copies the in-memory words into it; `plan-33`'s entry holds "the V32 delivery row's members as `plan-30` leaves them". The orchestrator's own test for the alert compares the in-memory word. Test: `AFailedJobsEntry_StoresTheStoredWords_NotTheInMemoryOnes` (a result `not sent` in, `not_sent` in the entry).
  - **The alert:** when the result is `failed`, the orchestrator raises `OperatorAlert(DeliveryFailed, jobId, null, 1)`. The key is `null`, since there is no row. 31's alert is already made without one: the body leaves the "Key" line out when the key is `null` (`Api/V31/OperatorAlerts.cs`, the body builder, read), and the `catch` raises `JobFailed` with a `null` key today. 32's copy does the same, so nothing blocks here.
- **At most one message for a job.** The orchestrator keeps one local flag, `failedMessageTried`, set before the send is scheduled at an ending. The `catch` (31's is at `ConsultGenerationOrchestratorV31.cs:181-240`, and it is itself a failed ending) sends only when the flag is not set. So a fault thrown by the send, by the entry's write or by a second finalize does not send again. The "second run writes nothing" rule of the write activity guards the entry; this flag guards the send.
- **No failed-job message once any document was accepted for sending (R859).** A fault after delivery began (31's `DeliverAsync` is at `:167`) reaches the `catch` with documents already out. A second flag, `anySendAccepted`, says so; when it is set, the failed ending finalizes the job as failed and sends no message and writes no entry.
- **A release has its own mark.** `AnySendAccepted` is the job's own delivery host's and is read only in the job's failed endings. A release's orchestration (`plan-34`) uses its own, the custom status `sendsStarted` (its D19, R932), for the same idea; neither reads the other's.
- **The delivery host sets that flag (R891).** A runner that faulted hands the orchestrator nothing (read), and only the host sees each outcome as it lands. 32's `DurableDeliveryHost` gains `AnySendAccepted`; the orchestrator builds the host before its `try` and reads the member in its failed endings.
- **A possible delivery counts (R936).** The host sets the flag when an attempt's outcome is `Sent`; when the outcome carries a `bodyHash`, whatever its result, since the activity had then composed the message and a try that timed out may still have been delivered (*Why each attempt*, above); and when the activity never answered, which the host's own `catch` turns into `Failed`/`error` with no hash (31: `DurableDeliveryHost.cs:28-31`, read), since the activity may have died after the mail service took the message. So no "did not complete" message follows a document that may have gone. **The cost, said and ruled to stand (R968):** a job whose one send's activity died before it composed anything, and which then faults, sends no failed-job message either; the job is still finalized failed, History shows it, and the operator's alert for the failed job stands. A send whose every attempt answered `failed` or `not sent` with no `bodyHash` leaves the flag unset. Tests, on the host alone in Task 4: `TheHost_SetsAnySendAccepted_ForSent_ForAnOutcomeWithABodyHash_AndForAnActivityThatNeverAnswered`; `TheHost_LeavesItUnset_ForAFailureBeforeAnyMessageWasComposed`. In the switch (Task 6), on the orchestrator: `AFaultAfterAPossibleDelivery_SendsNoFailedMessage_AndWritesNoEntry`; `AFaultAfterASendThatFailedBeforeItComposed_SendsTheMessage`.
- **32's runner records a destination's row as soon as its result is final (R891).** At 31 every row is written in one loop at the end (read), so a fault during delivery left no row and no hash for a document the mail service had accepted. At 32 the runner hands a destination's rows to the recorder, and flushes, at the moment that destination's result is final: sent, failed for the last time, or not sent. So after such a fault the record holds the rows and the hashes of what went out. A destination still in flight at the fault has no row; the contract says so. The rows' content is as before; only when they are written changes. **The result keeps destination order:** `DeliveryResult.Rows` is in the order of the destinations, as at 31 (`V31/Run/DeliveryRunner.cs`, the loop over `destinations`), whatever order the rows became final in; only the recorder's calls move. The alert still takes the first failed row's key from that list (31: `ConsultGenerationOrchestratorV31.cs`, after `DeliverAsync`), so the key it names does not depend on timing. Test: `TwoDestinationsFinalInTheOtherOrder_GiveRowsInDestinationOrder_AndTheSameAlertKey`. It is behind `bool rowsAsFinal`, `false` until Task 6. **A release is reached by the same change:** `plan-34`'s release runs this runner with its own recorder, `ReleaseRecorder`, whose `DeliveryAsync` is one entry's write that never throws and whose `FlushAsync` does nothing, so each kind's entry is written as that kind's result is final (`plan-34`, *What the release passes to the runner as its recorder*); `plan-34`'s two-kind tests must still pass after Task 6.
- **The seal is not taken for granted.** Finalizing seals the record best-effort (31: `:304-305`; the `catch`'s own at `:233-234`), and a seal can fail. The write activity therefore seals first: it calls 32's sealer, which answers the existing seal when there is one, and appends the entry only to a sealed record. If the seal fails, the activity fails, the entry is not written, the operator's alert for the failed job stands, and nothing is sent again (the flag above). The message may then have gone out with no entry; the alert names the job, and `plan-33`'s log shows no `delivery` entry for it.
- **The log does not need a recorder:** `plan-33`'s store takes an entry for any sealed 32 job. The entry is a `delivery` entry with `deliverable` `null`, `account` `null`, the kind `email`, the result, and the two hashes. `event.schema.json` allows `deliverable: null` on a `delivery` entry from this plan on, and `plan-33`'s `RecordEvent.Deliverable` is `string?` for it (the second read's finding there).
- **With no address, or emailing off: no send and no entry.** Nothing happened that the log could record.
- **The message is the one 5 to 30 already send** for a job that did not complete (`EmailIntakeReply.Compose`), link-only, until slice 6 reviews it.
- **Who receives it:** the job's own delivery address as read at its start; for an emailed job, the message's sender (R722). No caller supplies an address.
- **The rows `not_sent` with "the job failed" for each released deliverable stay as at 31.**
- **A 32 orchestration in flight across this deploy** would replay with one more activity at a failed ending, and R860's link-only send changes what one in `delivering` schedules. On dev, jobs are let finish before the deploy (`plan-09-locale.md`, its dev rule). 32 is not in production.

## Sent Items (`review-delivery.md`, ruling 5; R128, R736)

- **Today:** every message the product sends is saved in the service mailbox's Sent Items with its attachments. The mailbox's retention tag deletes it after one to eight days (`docs/CONFIGURATION.md`).
- **After this plan's switch:** the flag is `false` for every message of every spec version: a delivery, the 5 to 30 reply, the address-check message, the cancel message, an operator alert, the weekly summary, the three intake replies.
- **Read in the code, as R683 taught:** "the change is in shared code, so it applies to 31 jobs too" is true. 31's frozen channel calls `IGraphMailClient.SendMailAsync` (`Api/V31/DeliveryChannels.cs:98`), and the flag is inside that function. No frozen file changes. Nothing an in-flight 31 job replays changes, since a send's outcome does not depend on the flag.
- **What the flag does not cover,** and the code cannot see: a mailbox setting that keeps a copy whatever the flag says; a non-delivery report returning to the Inbox with the original message; the tenant's own message trace; any journal or transport rule. These are the owner's to look at (Owner actions 1 and 2).
- **Nothing replaces Sent Items** for tracing a sent message (R128). At 32 the delivery row and its hashes are the trace.

## The footer (R189, R737)

- **Every page, bottom left, 7 pt:** `Consultologist job <the full job id>`. Nothing else is added to the page.
- **Drawn by the shared `ConsultDocumentPdf.Render` whenever its context holds a job id.** Both callers pass one today, so a 31 job's PDF carries it with no frozen edit, and a 5 to 30 job's does too (R737). A render with no context, as the 5 to 30 golden test makes, has none.
- **Is the job id patient data?** No. It is a random 128-bit id. The message already holds it in the History link, and the file's name holds its first eight characters. With the id alone nobody reads anything: History needs a sign-in, and another account's job answers "not found" (R166). A patient who is handed the page sees the id.
- **Layout:** measured on paragraphs, the footer moves no word and adds no page. Not measured with tables or through the encrypted render; a test compares each page's body words before and after on a document with a table, and a moved word is a **block**.

## The hashes in History (ruling 15; R742)

- `DeliveryRow31.razor`: under a destination, "Message body: <bodyHash>" and, for each attachment, "<name>: <hash>", shown when the row has them; each attempt's hashes beside that attempt; and once beside them `clinician-sentences.md`'s draft, "To check a file you received, compare its SHA-256 with the one shown here."
- `EventLog32` (`plan-35`): the same lines under a `delivery` entry; and for a `delivery` entry with no deliverable, a line of its own by result, drafts: "The job failed. A message saying so was sent to <destination> on <date and time>." / "…could not be sent."
- A row or entry written before this pull request has neither member; nothing is drawn and nothing fails.
- The words are drafts for slice 6. No "check this file" page (Milestone 41).

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The channel composes and hashes before it sends, and returns the hashes on a timeout | R733; the review's finding 11 |
| D2 | Each attempt carries its hashes; the row carries the accepted attempt's; an attempt whose activity never answered has `null` | R733 |
| D3 | A bundle is one attachment, the zip | R734 |
| D4 | `bodyHash` is of the body in `\r\n` form; 32's channel converts the body through `plan-03`'s `LineEndings` before it hashes and sends | R735 |
| D5 | The attachment's type is in the format library; the hashing helper in the Api | the review's finding 14 |
| D6 | Every delivery message names a blocked or held deliverable that a mail kind delivers; a release's names nothing else | R738; finding 13 |
| D7 | A failed job is finalized first; its message is sent after and recorded as a `delivery` entry with `deliverable: null` | R749 |
| D8 | With no address or emailing off, a failed job sends nothing and writes no entry | R758 |
| D9 | Sent Items is off for every kind of message | R736 |
| D10 | The footer is drawn from the render's context, in shared code, for every spec version | R189, R737 |
| D11 | The two shared changes reach 31 and 5 to 30 jobs at this pull request's deploy | R741 |
| D12 | Shared code changed: `Email/GraphMailClient.cs` (the flag); `Email/ConsultDocumentPdf.cs` (the footer); `Jobs/ConsultGenerationState.cs` (`ConsultGenerationActivityNames`: `write-job-failed-delivery-v32`); `Web/Shared/History31/DeliveryRow31.razor` and `plan-35`'s `EventLog32`. Guards: `SharedRecordTests.A31Header_IsByteEqualToTodays`; `Pdf30GoldenTests` unchanged; `V31FrozenTests`; `FunctionRegistrationTests` | read |
| D13 | 32's runner writes a destination's rows when its result is final, behind `rowsAsFinal`, and its result keeps destination order; 32's delivery host sets `AnySendAccepted`, also for an attempt that composed a message or never answered | R891, R936; read, `DeliveryRunner.cs:97-177`, `DurableDeliveryHost.cs:28-31` |
| D17 | The failed job's entry is written with `plan-30`'s `DeliveryRow.DeliveryStruct(RecordNames.As32)`: stored words in the entry, in-memory words in the orchestrator | R926; `plan-30`, D7 |
| D14 | The link-only send of R860 is `WithheldOnly()`, not `Blocked()`: its own row reason and its own message, both drafts | R892 |
| D15 | The failed job's send runs through `RunOneAsync` with `NoRowsRecorder`; the orchestrator writes the entry from its result and raises the alert with no key | the third read's finding 4; read |
| D16 | 32's channel is given the bound's token and the host's, and calls it a timeout only for the bound | read, `DeliverV31Activity.cs:48-60` |

## Choices this plan makes

- **A failed job with no address, or with emailing off, leaves no entry (D8).** The other choice writes a `not_sent` entry; then every failed job of an account that never set an address would carry a line about a message nobody asked for.
- **One new activity, `write-job-failed-delivery-v32`,** writes the entry through `plan-33`'s store, with `plan-34`'s rule that a second run writes nothing. Where the store's writer answers `Broken` (the chain does not hold), the activity writes nothing and fails with `plan-33`'s code word `log_broken` (R908) in its failure and in the one log line, never an entry's content; the orchestrator's alert is the one above.

## Owner actions (not tasks)

1. **Read the dev mailbox's settings for keeping a copy of sent mail** (`MessageCopyForSentAsEnabled`, `MessageCopyForSendOnBehalfEnabled`). If either is on, Sent Items may still be filled whatever the engine asks. The agent does not read the mailbox.
2. **After the deploy that carries this pull request, look at the production mailbox too:** its Sent Items, and its settings. `EmailIntake:MailboxAddress` is set for each environment, so dev's answer is not production's. Microsoft's pages do not say whether the copy setting applies to how the engine sends.
3. After the switch on dev: delete the dev 32 records written before it and publish the dev packages again (`plan-07-extraction-rows.md`, P37).
4. After the deploy, on dev: run one fictional 32 job with a document password; check that the PDF's footer holds the job id, that History shows the body's and the attachment's hash, that the SHA-256 of the received file equals the attachment's hash, and that Sent Items is empty. Then make one fictional 32 job fail, and read the message and the log's line.
5. `AGENTS.md` is a protected path. If its text on telemetry or mail no longer fits after this plan, correcting it is the owner's.
6. **Before the build, and so first in time:** approve the plan once it is on `main`: `sudo factoryctl add area m40 17b`, then `sudo factoryctl add plan m40 17b <this file's path>`. The id is `17b` (R1012); `add plan` on `17` would replace `plan-36`'s pin.
7. Create the area's issue (`M40 build, area 17b: what a delivery records and says`, label `m40-area`).

## Review Focus

1. **Text in an outcome, a log line or a message body** → `TheSendsOutcome_HoldsHashesAndNoText`; `NoLogLine_HoldsAHash`; `NoMessageBody_HoldsAMarkerWordOfAnyDocument`; `AMessage_NamesATitleAndAState_NeverACheckMessage`.
2. **A send to an address nobody set** → `TheFailedJobsSend_GoesToTheAddressTheStartRead_WhenTheAccountsAddressChangedSince` (the account's address is changed after the start; the send's recipient is the start's); `NoRouteOrActivityInput_OfTheFailedSend_HasAnAddressMember` (a reference test over the send's input types); `AFailedJob_SendsNothing_WhenEmailingWasOff`, `…WhenNoAddress`.
3. **Hashes lost in the case they were ruled for** → `AnAttemptThatTimedOut_StillCarriesItsHashes`; `AnAttemptWhoseActivityNeverAnswered_HasNull`.
4. **31 and 5 to 30 changed beyond the two things ruled** → `Pdf30GoldenTests`; `V31FrozenTests`; `A31JobsPdf_HasTheFooter_AndNoFrozenFileChanged`; `A31JobsMessageBody_IsByteEqualToTodays`.
5. **A failed job left not final while mail is down** → `AFailedJob_IsFinal_BeforeItsMessageIsTried`.
6. **A failed job's message sent twice, or after its documents** → `WhenTheEntrysWriteThrows_TheCatchSendsNothingMore`; `WhenASecondFinalizeThrows_OneMessageWasSent`; `AFaultAfterASendWasAccepted_SendsNoFailedJobMessage_AndWritesNoEntry` (R859); `WhenTheRecordCannotBeSealed_TheEntryIsNotWritten_AndNothingIsSentAgain`; `AFaultAfterOneSendWasAccepted_LeavesThatRowAndItsHashes` (R891: two destinations, the first accepted, the host faults on the second; the first's row is in the recorder with its hashes). The first four are Task 6's, the fifth Task 3's.
7. **An email sender who hears nothing** → `ReleasedOnlyToTheEmr_WithABlockedMailDeliverable_SendsTheLinkOnlyMessage` (R860); `ReleasedOnlyToTheEmr_WithNothingWithheld_SendsNothing`; `TheLinkOnlySendAfterARelease_SaysNeitherEveryDeliverableBlocked_NorNoDocumentCouldBeSent` (R892).

---

### Task 1: The contracts, pushed and not pinned

**Files:**
- `external/consultologist-provenance` (`m40-build`): `provenance-record.md`, storage 13: a delivery row's `bodyHash` and `attachments`, an attempt's the same, and that an attempt whose activity never answered has `null`; `event.schema.json`: the `delivery` entry's two members, and `deliverable: null` allowed on a `delivery` entry; `hash-definitions.md`: `bodyHash` (which text, `\r\n`, UTF-8, naming `plan-03`'s line-ending rule) and an attachment's `hash` (the bytes as sent)
- `external/consultologist-package-format` (`m40-build`): `v32/sentences.json` (the two R190 lines; History's lines; the two log lines), next free ids
- `tests/Fixtures/V32Delivery/_contracts/` (a test-only copy, deleted in Task 6)

- [ ] **Step 1:** Write and push; no pin moves. Full build and suite. Commit.

### Task 2: The footer and the hashing helper, written and not called

**Files:**
- Create: `src/Consultologist.Api/Email/PdfFooter.cs` (`internal static void Add(Section section, string jobId)`); `src/Consultologist.PackageFormat/V32/Run/SentAttachment.cs`; `src/Consultologist.Api/V32/SentHashes.cs` (`Of(string body, IReadOnlyList<GraphMailAttachment>? attachments) : (string BodyHash, IReadOnlyList<SentAttachment> Attachments)`)
- Test: `tests/PdfFooterTests.cs`, `tests/V32Engine/SentHashesTests.cs`

- [ ] **Step 1:** Tests: `EveryPage_HasTheLine_BottomLeft` (a three-page fictional note); `TheBodyWords_OfEachPage_AreUnchanged_OnParagraphs`; `…_OnADocumentWithATable` (PdfPig words with their boxes, with and without the footer; a moved word is a **block**); `TheLine_IsTheFullJobId`; `BodyHash_IsOfTheCrlfForm`; `AnAttachmentsHash_IsOfItsBytes`; `ALinkOnlyMessage_HasAnEmptyList`. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit.

### Task 3: The outcome, the row and the entry carry the hashes, behind a parameter

**Files:**
- Modify: `src/Consultologist.PackageFormat/V32/Run/Delivery.cs` (`DeliverySendOutcome` gains trailing optional `BodyHash`, `Attachments`; `DeliveryAttempt` and `DeliveryRow` gain the same; `ToJson` writes them when `deliveryHashes` is on), `V32/Run/DeliveryRunner.cs` (`Land` copies the accepted attempt's; a destination's rows are written when its result is final, behind `bool rowsAsFinal`, `false` until Task 6), `src/Consultologist.Api/V32/DeliveryChannels.cs` (composes, hashes, then sends inside a `try` that returns `Failed`/`timeout` with the hashes when the bound fired and the host's token did not), `src/Consultologist.Api/V32/DeliverV32Activity.cs` (passes them on, and passes both tokens), `plan-34`'s release writer (the entry's two members). `DurableDeliveryHost.AnySendAccepted` is not built here: Task 4 builds it once, by R936's rule
- Test: `tests/V32Run/DeliveryRunnerTests.cs`, `tests/V32Engine/DeliveryChannelsTests.cs`, `plan-34`'s release tests (tests added)

- [ ] **Step 1:** Tests: `ASentAttempt_CarriesItsHashes_AndTheRowCopiesThem`; `AFailedAttemptThatComposed_CarriesItsOwn`; `AnAttemptThatTimedOut_StillCarriesItsHashes`; `AStopOfTheHost_IsNotRecordedAsATimeout`; `EachAttemptsAttachmentHash_IsOfTheBytesThatAttemptGaveGraph` (in `DeliveryChannelsTests`: two attempts of one send through the channel on a stub handler; each attempt's hash is the SHA-256 of the attachment bytes in its own request, so the two differ because the bytes do, and neither is of the unencrypted PDF); `WithRowsAsFinalOn_ARowIsWritten_WhenItsDestinationIsFinal_BeforeTheOthersEnd`; `AFaultAfterOneSendWasAccepted_LeavesThatRowAndItsHashes`; `…_WithRowsAsFinalOff_LeavesNone_AsAt31`; `AnAttemptWhoseActivityNeverAnswered_HasNull`; `AnAttemptWithNoMessage_HasNull`; `AKindWithNoChannel_HasNullOnTheRow`; `ABundle_HasOneAttachment_TheZip`; `NoPassword_IsLinkOnly_WithAnEmptyList`; `TheSendsOutcome_HoldsHashesAndNoText` (the activity's output is serialised and searched for a marker word of the fictional note); `NoLogLine_HoldsAHash` (a capturing logger); `AnOutcomeWrittenBeforeThis_ReadsNull` (replay); `AReleasesDeliveryEntry_CarriesTheSameTwoMembers`; `WithTheParameterOff_TheRowIsAsPlan30LeftIt`. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit.

### Task 4: What a message names, and the failed job's send, written and not wired

**Files:**
- Modify: `V32/Run/Delivery.cs` (`DeliverySend.Withheld`, filtered by mail kinds as `Blocked()` is; `DeliverySend.NothingMailed`, `DeliveryPlan.WithheldOnly()` and the reason constant `DeliveryPlan.NothingMailed` (D14); `DeliverySend.JobFailed`; `DeliveryPlan.JobFailedSend`; `DeliverySendFinal`), `V32/Run/DeliveryRunner.cs` (`RunOneAsync`, D15; the rows' reason for a `NothingMailed` send), `Api/V32/DeliveryChannels.cs` (the lines; the link-only message of D14; the failed-job message), behind `bool tellOfWithheld` and `bool tellOfFailure`, `false` until Task 6
- Modify: `src/Consultologist.Api/V32/DurableDeliveryHost.cs` (`AnySendAccepted`, set by R936's rule; read by nothing until Task 6)
- Create: `src/Consultologist.PackageFormat/V32/Run/NoRowsRecorder.cs`
- Create: `src/Consultologist.Api/V32/WriteJobFailedDeliveryV32Activity.cs` and its input `WriteJobFailedDeliveryV32Input` (D15), **with no `[Function]` attribute until Task 6**; its rule refuses when the log already holds a `delivery` entry with no deliverable for that kind
- Test: `tests/V32Engine/DeliveryMessagesTests.cs`, `tests/V32Engine/JobFailedDeliveryTests.cs`

- [ ] **Step 1:** Tests: `OneReleasedOneBlocked_EveryMessageNamesTheBlockedOne`; `OneHeld_IsNamedAsHeld`; `ABlockedDeliverableNoMailKindDelivers_IsNotNamed`; `NothingReleased_IsThe31Message_Unchanged`; `AReleasesMessage_NamesNothingElse`; `AMessage_NamesATitleAndAState_NeverACheckMessage`; `AFailedJob_SendsOneLinkOnlyMessage_ToTheStartsAddress`; `AFailedJob_SendsNothing_WhenEmailingWasOff`, `…WhenNoAddress`, and neither writes an entry; `TheEntry_HasNoDeliverable_NoAccount_AndTheHashes`; `TheWriteActivityRunTwice_WritesOneEntry`; `RunOne_GivesTheSendItsTriesAndWindow_AndCallsNoRecorder`; `RunOne_ReturnsTheAcceptedAttemptsHashes`; `AFailedSendOfAFailedJob_RaisesTheAlert_WithNoKey`; `AFailedJobsEntry_StoresTheStoredWords_NotTheInMemoryOnes`; the two host tests of *A possible delivery counts*; `TwoDestinationsFinalInTheOtherOrder_GiveRowsInDestinationOrder_AndTheSameAlertKey`; `TheLinkOnlySendAfterARelease_HasItsOwnRowReason_OnEachWithheldDocumentsMailKinds`; `NoMessageBody_HoldsAMarkerWordOfAnyDocument`; *Review Focus* 2 and 7. Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit.

### Task 5: The Web reads the hashes and the new log line, before the switch

**Files:**
- Modify: `src/Consultologist.Web/Shared/History31/DeliveryRow31.razor`; `plan-35`'s `EventLog32` (the hashes under a `delivery` entry; the line for one with no deliverable)
- Not changed: `Shared/History31/Deliverables31.razor` and `Record31.DeliveriesOf`. Rows are still fetched by deliverable key, and this plan writes no row without one (R749)
- Test: `tests/Consultologist.Web.Tests/` beside the existing delivery tests

- [ ] **Step 1:** bUnit tests: `ARowWithHashes_ShowsBodyAndEachAttachment_AndTheSentence`; `AnAttemptsHashes_AreShownBesideIt`; `ARowWithoutThem_DrawsAsBefore`; `ADeliveryEntry_ShowsItsHashes`; `ADeliveryEntryWithNoDeliverable_SaysTheJobFailed_ByResult` (sent, failed). Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit.

### Task 6: The switch

**Files:**
- Modify: `Email/GraphMailClient.cs` (`"saveToSentItems": false`); `Email/ConsultDocumentPdf.cs` (calls `PdfFooter.Add` when the context has a job id); the four parameters on in V32's runner and channel (`deliveryHashes`, `rowsAsFinal`, `tellOfWithheld`, `tellOfFailure`); `src/Consultologist.Api/V32/ConsultGenerationOrchestratorV32.cs` (the delivery host is built before the `try`; after the finalize at each of the four failed endings: the send through `RunOneAsync`, then the entry, then the alert when it failed; the flag `failedMessageTried`, and the host's `AnySendAccepted`); `WriteJobFailedDeliveryV32Activity.cs` takes its `[Function]` attribute; `Jobs/ConsultGenerationState.cs` (the activity's name); `tests/FunctionRegistrationTests.cs`; `docs/CONFIGURATION.md` (lines 413 to 426: no copy is kept in Sent)
- The provenance and package-format pins move; `_contracts/` deleted
- Regenerate: every 32 record golden and every 32 `delivery` entry golden

**What moves, and nothing else:**
- every 32 delivery row and attempt: `bodyHash` and `attachments` (in a golden, the stub channel's fixed hashes); every `recordHash`; a `delivery` entry's hash and the chain after it;
- the moment a delivery row is handed to the recorder (R891). A golden that holds the order of a recorder's calls may move for that alone; the record's document lists a deliverable's deliveries by key (as `RecordDocumentTests` shows at 31), so no record golden should move for it. A record golden that moves by order alone is listed in the pull request;
- the rows and the message of a job whose documents went only to kinds that send no mail while a blocked or held one has a mail kind: the new reason and the new message (R892). No fixture has the case; the new tests' goldens only;
- a failed 32 job's log golden: one `delivery` entry with no deliverable, where its start read an address;
- every 32 delivery message's body golden where a job has both a released and a blocked or held deliverable that a mail kind delivers;
- existing tests of shared code turned red by the footer or the flag: **none** (searched by the reviewer; the list is in the facts table). `SendMail_AsksNotToSaveToSentItems` is the mail client's first test;
- **Does not move:** `tests/Golden/Pdf30/page-texts.json` (no context); any 31 record golden; any 31 or 5 to 30 message body; any prompt.

**What changes for a 31 job and a 5 to 30 job at this deploy, from the code (R741):**

| | 31 | 5 to 30 |
|---|---|---|
| Sent Items | no copy kept | no copy kept |
| A PDF | every page gains the footer line; no other byte of text or layout is meant to move (Task 2's tests) | the same |
| A message's body, subject, address, attachments' names | unchanged | unchanged |
| The record | unchanged: 31's row has no new member | unchanged |
| A job in flight across the deploy | replays unchanged: a send's outcome does not depend on the flag or the footer | the same |

**Earlier plans' tests this task turns:** `plan-30`'s member-list test for a delivery row; `plan-33`'s `event.schema.json` tests (`plan-33` makes no chain golden: "No golden, snapshot or hash changes", its *What moves*); `plan-34`'s `write-release-delivery-v32` tests; `plan-35`'s log-line tests where they pin a `delivery` entry's JSON; the V32 copies of the two contract tests `plan-33` names, if they read the pinned folders.

- [ ] **Step 1:** Write the failing tests: `SendMail_AsksNotToSaveToSentItems` (the request body, on a stub handler); `APdfRenderedWithAJobId_HasTheFooter`, `…WithNoContext_HasNone`; `A31JobsPdf_HasTheFooter_AndNoFrozenFileChanged`; `A31JobsMessageBody_IsByteEqualToTodays`; `AFailedJob_IsFinal_BeforeItsMessageIsTried`, once for each of the four endings; `AFaultAfterAPossibleDelivery_SendsNoFailedMessage_AndWritesNoEntry`; `AFaultAfterASendThatFailedBeforeItComposed_SendsTheMessage`; *Review Focus* 6's first four tests (`WhenTheEntrysWriteThrows_TheCatchSendsNothingMore`, `WhenASecondFinalizeThrows_OneMessageWasSent`, `AFaultAfterASendWasAccepted_SendsNoFailedJobMessage_AndWritesNoEntry`, `WhenTheRecordCannotBeSealed_TheEntryIsNotWritten_AndNothingIsSentAgain`), on the orchestrator with its two flags and the write activity's seal; `TheNewActivity_IsRegisteredOnce`.
- [ ] **Step 2:** Wire, move the pins, regenerate. Read the diff against the list; anything else is a **block**.
- [ ] **Step 3:** Full build and suite; `.github/scripts/run-e2e.sh`. Open the pull request into `m40-build`. **Its first paragraph says that two changes reach every spec version on deploy: no copy in Sent Items, and a footer on every PDF.**

---

## Carried

- **`plan-38-grid-tables.md`:** grid tables; the footer measured again on a page with a table the walker draws.
- **Slice 6, the sentence review (#1483):** the two R190 lines; the row reason and the message of the link-only send after a release to the chart (R892); the failed job's message, and whether its wording suits a job stopped by its time limit; History's lines for the hashes; the log's two lines.
- **Area 19:** History at 32.
- **Area 20:** Owner action 4's run joins the dev run; R201's release run reads the footer and the hashes. Owner action 2 is on the checklist for turning 32 on.
- **Milestone 41:** a "check this file" page. **Milestone 42:** #1540.

## Verification (end to end)

1. `dotnet build Consultologist.sln`, the suite without E2E, and `.github/scripts/run-e2e.sh` are green.
2. The switch's golden diff holds only its "what moves" list.
3. On dev, Owner action 4.

## Not verified while planning (the builder reports, and stops where noted)

- Anything on 32's shape. Every code fact is 31's or shared.
- The footer with a table, and through the encrypted render. **Block** if a body word moves.
- Whether an outcome with the two new members replays cleanly for an orchestration started before this plan (`DurablePayloadReplayTests`).
- Whether `plan-33`'s store and chain accept a `delivery` entry with `deliverable: null` without a change beyond the schema; whether `plan-33`'s `RecordCheck`-style reader in the Web minds one.
- Whether the orchestrator's `catch` can always reach the address in its own input. **Block** if not.
- What the mailboxes' copy settings are; whether a non-delivery report, the tenant's message trace or a transport rule keeps a copy. These are the owner's.
- Whether the failed-job wording suits a job stopped by its time limit.
- Whether any V32 golden holds the order of a recorder's calls, which `rowsAsFinal` changes.
- How `plan-34`'s release recorder meets a runner that writes rows as each result is final: it is that plan's, and the same runner serves both.
- `docs/ASYNC_DELIVERY.md` in full; parts 01 and 10 beyond searches.

## Revisions (2026-12-27, after the owner's rulings and the independent review)

| Finding or ruling | Handled |
|---|---|
| R729 | Cut from the draft's Part B; one switch |
| R733; finding 11 | The channel hashes before it sends and catches the bound; an activity that never answered has `null` |
| R738; finding 13 | The mail-kind filter on what a message names |
| R739, R749; finding 12; O5 | The draft recorded a failed job's message as a row with `deliverable: null`, sent before the seal. Now: finalize first, send after, a `delivery` entry in the log; the four endings in a table |
| R741 | The table of what changes for 31 and 5 to 30 |
| R742 | History's lines, with the drafted sentence the draft had missed |
| Finding 14 | The attachment's type in the format library; no row without a deliverable; the Web's real file names |
| Finding 15 | Moot: there is no row with no deliverable. The log's line says what happened |
| Finding 16 | "None" for the shared tests turned red; `docs/CONFIGURATION.md`; the history test renamed for the outcome; the dev rule for a job in flight |
| O8 | Owner actions 1 and 2: dev and production mailboxes, and what the flag does not cover |
| The footer | The reviewer's measurement on paragraphs stated; tables and the encrypted render still to test |

**Ruled after the revision (2026-12-27):** a failed job with no address, or with emailing off, leaves no log entry (R758).

## Revisions after the second independent read (2026-12-27)

| Finding or ruling | Handled |
|---|---|
| Finding 6; R859 | One flag keeps the `catch` from sending when an ending already tried; a second flag sends no failed-job message once any send was accepted. Four tests |
| Finding 7 | The write activity seals first, and what happens when the seal fails is stated |
| Finding 8; R860 | The link-only message when documents went only to kinds that send no mail and a blocked or held one has a mail kind |
| Finding 9 | 4 delivery rows at 32, after `plan-36`'s switch |
| Finding 11 | `TheAddress_IsNeverTakenFromARequest` replaced by a test with a changed address and a reference test; `TwoRendersOfOnePdf_GiveDifferentHashes` replaced by `EachAttemptsAttachmentHash_IsOfTheBytesThatAttemptGaveGraph` |
| Finding 12 | D8 cites R758 |

## Revisions (2026-12-27, after the third independent read)

Each finding's source was opened before the change.

| Finding or ruling | Change |
|---|---|
| Finding 2; R891 | "The rows say what was sent" was untrue: 31's runner writes rows only at the end. 32's runner writes a destination's rows when its result is final, behind `rowsAsFinal`; the delivery host sets `AnySendAccepted`. Facts, D13, tests and the switch's list |
| Finding 4 | How the failed job's one send runs is written: `RunOneAsync`, `NoRowsRecorder`, the job's own host, the orchestrator's input for the write activity, the alert with no key (D15) |
| Finding 8; R892 | The link-only send after a release to the chart is `WithheldOnly()`, with its own row reason and message, both drafts for the sitting (D14) |
| Finding 15 | `EachAttemptsAttachmentHash_IsOfTheBytesThatAttemptGaveGraph` moved from Task 2 to Task 3's `DeliveryChannelsTests` |
| Finding 17 | R860's send is named among what a job in flight replays differently; 32's channel tells the bound from a stop of the host (D16); the slip in the first fact row |
| Finding 12 | Not this plan's: the design's passages on a `delivery` entry and on what a failed job delivers are reported to the planning agent |
| The cross-plan pass after the third read | `plan-33` makes no chain golden, so none is listed as turned; R891's change is said to reach a release through `plan-34`'s `ReleaseRecorder`; the failed-job write fails with `log_broken` on a broken chain |

## Revisions (2026-12-28, after the fourth independent read)

Each finding's source was opened before the change.

| Finding or ruling | Change |
|---|---|
| Finding 6; R936 | `AnySendAccepted` is set also when an attempt composed a message (its outcome carries a `bodyHash`) or never answered, so no failed-job message follows a document that may have gone; the cost is stated; two tests on the host in Task 4 and two on the orchestrator in the switch; the host's file joins Task 4 |
| Finding 8; R926 | The failed job's entry is built with `plan-30`'s `RecordWords`: the stored words, not the in-memory ones (D17); one test |
| Finding 11 | `DeliveryResult.Rows` keeps destination order under `rowsAsFinal`, so the alert's key does not depend on timing; one test |
| Finding 15 | The block on an alert with no key is dropped: 31's alert is made without one already. The Spec line cites R908, R926 and R936 |
| Findings 1 to 5, 7, 12, 13 | `plan-38`'s. Findings 9, 10, 14: `plan-36`'s |
| Cross-plan pass after the fourth read (2026-12-28) | A fifth failed ending, the model check's, is added by `plan-47` (R941) and named in the table; a release uses its own mark, `plan-34`'s `sendsStarted`; the entry's `delivery` struct is `plan-30`'s `DeliveryRow.DeliveryStruct(RecordNames.As32)` |
| R968 | R936's cost is ruled to stand: no failed-job message where the one send's activity died before composing anything and the job then faults |

## Revisions (2027-01-02, after the fifth independent read)

Each finding's source was opened before the change; all three held.

| Finding or ruling | Change |
|---|---|
| 37-1 | *Review Focus* 6's first four tests are in Task 6's Step 1, by name; the fifth is Task 3's, and *Review Focus* 6 says which task holds each |
| 37-2 | `AnySendAccepted` is built once, in Task 4, by R936's rule: the host's file and `TheHost_SaysASendWasAccepted_OnlyAfterOneWas` leave Task 3 |
| 37-3 | The *Not verified* line on an alert with no key is struck: 31's alert is already made without one (D15's alert bullet; read, `Api/V31/OperatorAlerts.cs`) |
| R1012 | Area `17b`: the title, the branch, the two commands and the issue (Owner actions 6 and 7); commits as `plan-03` words them |

