# specVersion 32 the screens for release, the recorded copy and the log Implementation Plan (Milestone 40, area 16c: the third pull request of area 16)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 16 in one plan. The owner ruled its sixteen open points (R701 to R716), and R701 cut the area into three pull requests; this is the third. An independent reviewer, who did not write the draft, then read it against the rulings, the design and the code; its findings are applied here and the owner ruled the seven points they raised (R717 to R723). Nothing was run by the reviewer. A second independent reader read it on 2026-12-27; its findings are applied, and the owner ruled the points it raised for this area (R855, R856, both in `plan-34`). A third independent reader read it on 2026-12-27 as revised; its findings are applied, and R908 makes the page stop on a broken chain. A fourth independent reader read it on 2026-12-28; its findings are applied, and R935 rules two points for this plan. A fifth independent reader read it on 2027-01-02; its findings are applied, with R1012 and R1044. The section *Revisions* at the end lists what changed.

## Context

Area 16 is "Review, release, the recorded copy and the log" (`milestone-size.md`), slice 5 (#1609). This is its third pull request (R701), built on `plan-33-events-log-and-copy.md` (the log, the copy door, the zip) and `plan-34-release.md` (the release door and its send). It changes the Web only.

**The Web waits for Milestone 41 (R25).** Milestone 40 builds the smallest screen for each thing a ruling names, and nothing else:

| Screen | The ruling that allows it |
|---|---|
| The Release box with its reason, in History | `review-delivery.md`, ruling 9; R25 ("the smallest screens") |
| Copy calling the Api, in History and on Create | R288, R289, R295 |
| A hand selection recorded | R288, R301 |
| The log in History | R287; `review-delivery.md`, ruling 9 |
| "Download record" as a zip | R287, R705 |

**Not shown, by ruling:** the reason's text (R709); a Release button on Create (a blocked deliverable there stays a link to History); the hashes of what was sent (area 17).

**Not this plan's:** the previous-run picker (area 19, R713); Create and History at 32 beyond the changes here (area 19); every sentence's wording (slice 6).

The build is run by factoryctl into `m40-build`, as area `16c` on branch `m40-area-16c` (R1012: the third plan of an area takes the area's id with a `c`). The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** on a 32 job, a clinician can release a blocked note from History with a reason, every copy is recorded or the page says it could not be, History shows the log, and "Download record" gives the zip.

**Architecture:** one client class speaks to the four routes and one small script hashes a selection. Two new components, the Release box and the log, are written and tested alone, then placed in the three History views and wired to the two Copy paths on Create in one switch task. A 31 job's views do not change.

**Tech Stack:** Blazor WebAssembly, Fluent UI, bUnit, the browser's `crypto.subtle.digest`. No new package.

**Spec:** `docs/customizable-workflow/m40/review-delivery.md`, rulings 9 and 16; `design-32/07-checks-deliverables-delivery.md` §§ 6 and 8; `clinician-sentences.md`, "Release and copy" and "History and the record"; `design-rulings.md`, R25, R36, R41 to R43, R107, R287 to R289, R295, R301, R662, R671, R692, R701 to R728, R907, R908, R926, R935; `plan-33-events-log-and-copy.md`, `plan-34-release.md`, `plan-30-record-names.md`, `plan-28-numbered-placements.md`. Also `design-rulings.md`, R933, R964, R1012, R1044, R1067, R1074, R1083, R1090, R1095, R1100, R1101; `plan-34-release.md`, D26.

## Read for this plan (2026-12-26)

| Fact | Basis |
|---|---|
| History's Copy button is on a released deliverable's row; a blocked text is drawn by one component that refuses selection, copy and cut. Create shows a blocked deliverable as a link to History, with no text | read, `Web/Shared/History31/DeliverableRow31.razor:170-175, 254-270`; `RefusedText31.razor`; `Shared/Create31/RunView31.razor:33-37` |
| That component is one `<section>` with `user-select: none` in its scoped CSS and `@oncopy` and `@oncut` prevented on the section itself. A text field inside it could not be copied or cut from, and may not be selectable in Safari | read, `RefusedText31.razor:11`; `RefusedText31.razor.css:5-7` |
| History draws a released deliverable of a failed job with its Copy button | read, `DeliverableRow31.razor:172-175` |
| "Download record" asks `GET …/Record` and saves the bytes with the name the route gives | read, `Web/Services/AI/AIEndpointService.cs:468-486`; `RecordView31.razor:21` |
| The page knows a deliverable's destinations from the package's kinds (`View.Resolve`). It cannot know whether the job started with an address or with emailing on | read; the review's finding 23 |
| A send with no address, or with emailing off, is recorded `not_sent`: the channel answers `NotSetUp`, the runner holds 31's word `not sent` in memory, and the log's entry stores `not_sent`, since `plan-34` makes the entry with `plan-30`'s `RecordWords` (R926) | read, `Api/V31/DeliveryChannels.cs:89-93`; `V31/Run/Delivery.cs:198-203`; `plan-34-release.md`, D22 |
| A `pdf` send with no document password, or over the budget, is result `sent` with a reason: the link-only message went, and no PDF | read, `V31/Run/DeliveryRunner.cs:203-209`; R45 |
| A job that released nothing wrote one link-only send's row into the sealed record for each blocked deliverable with a mail kind. So History can show a sealed row "sent link-only", with the reason that every deliverable was blocked, beside the log's later line for the same destination | read, `V31/Run/Delivery.cs:155-160, 226-238`; `plan-34-release.md`, the facts table |
| R41 gives a release's failed delivery "History's line to copy the note". That line is S09-017, "Couldn't send to \<destination\>. Copy the note instead.", and `clinician-sentences.md` reuses it for a release whose delivery failed: "No new sentence is needed". It is a sentence that tells the reader to copy the note, not a copy of the delivery row's note (corrected 2026-12-27) | read, `Web/Services/Provenance/V31/HistorySentences31.cs:53-54`; `clinician-sentences.md`, the rows for S09-017 and "History, after a release whose delivery failed" |
| "Download record" and Verify both call `DownloadJobRecordAsync`; the download saves with the type `application/json` | read, `RecordView31.razor:155-156, 197` |
| The browser tests' mock aborts every Api route it does not name, and its pattern `**/ConsultGenerationJobs/*` does not reach a route one segment deeper | read, `tests/Consultologist.Web.E2E.Tests/ApiMock.cs:35-38, 84-93` |
| The Web references the format library, so it can use `plan-33`'s `RecordEvent` and its `Parse` | read, `Consultologist.Web.csproj:24` |
| The Api's refusals are `{ "error", "code" }`; 401, 403 and 404 have no `code` | `plan-33` |
| A fault in scheduling a release's send never fails the release door or the log's read: it is caught and logged inside `Releases.EnsureScheduledAsync`, the door still answers 201 and the read still answers its entries, and the next read of the log tries the scheduling again. So a 500 from the log's route means a broken chain (`log_broken`) or a route that could not be reached, and nothing else | read, `plan-34-release.md`, D26 and its section on `EnsureScheduledAsync` |
| A `delivery` entry is written once for each destination, which is one kind of the deliverable, a kind with no channel included (`not_sent`); its `delivery` struct holds that `kind`. A try that started a send and then met a fault, or whose entry's write failed for good, leaves a kind with no `delivery` entry for the life of the record; only the operator's alert records it | read, `plan-34-release.md`, the section on the send and its states table (R879, R932); `plan-33-events-log-and-copy.md`, the entry's members |
| R301 measured the clipboard's `copy` event in Chromium only | read |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md`, the whole `docs/customizable-workflow/package-format-v31/` folder.
- **R683's condition stands.**
- **The Web changes only the five screens of the table above.** No other view changes. A 31 job's views draw as today, held by a test for each changed view.
- **Nothing a clinician typed or copied leaves the page but the reason, to the release door.** A selection's text is never sent: only its hash (R288, R301). The page keeps no reason after the release answers.
- **The reason's text is never shown back** (R709): not in the log, not in the box after a release.
- **The page shows the Api's sentence for a refusal, by its `code`.** It never builds a sentence from an entry's hash, and never shows a hash as a sentence.
- **What the page may say about another account:** nothing. A 404 draws as "not found", as the record's 404 does today.
- **Sentences are drafts for slice 6.** The wordings ruled on 2027-01-02 (R1074, R1095, R1100) are built as this plan states them, and a second pass reads them after the build. No sentence here says "7 days": the two that speak of what will happen name the account's own number, "\<n\> days" (R723, R1067, R1100).
- **Traps in `AGENTS.md`:** a button inside a `<label>` is wrapped in a `<span>` with `preventDefault` and `stopPropagation`; a pick-to-act select uses `OneShotSelect`; JSON is read by `error` and `code` in that casing.
- **Fictional inputs only.**
- Every task ends with `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` green. Commits are signed by the build user's key and their subjects follow the runbook's; nothing is merged, tagged, released or deployed by the session.

## What is built

All of it is for a job of spec version 32 or more.

### The Release box (`ReleaseBox32`)

Placed below a blocked deliverable's text in History, **only when the job's status is `completed`** and the log shows no release for the deliverable. **It is a sibling of the refused text's section, drawn after it by the deliverable's row, and never inside it:** that section blocks selection, copy and cut for everything in it (the facts table), and a clinician must be able to select, cut and paste in the reason field.

- **What it holds, the first three in the order R1074 rules** (ruled 2027-01-02): first the sentence for the block's kind, read from the check's row as `plan-34` reads it: "This document was blocked because a check failed." or "This document was blocked because its check could not run, so nothing has checked it."; then where a release would send, from the package's kinds (the next bullet); then **"A release can't be undone."** (R42); the field "Why are you releasing it?"; beneath the field, "Your reason is kept until \<n\> days after the job finished. After that only its hash is kept." (R107; ruled 2027-01-02, R1100, which keeps R1067's number in a sentence about what will happen); a Release button.
- **What it may promise about the send:** only where the package sends: "Releasing sends it to: *PDF by email*. The log below shows what was sent." (ruled 2027-01-02, R1074, as this plan drafted it). It does not say "now" and does not promise an arrival: the page cannot know whether the job started with an address (the facts table). Where the kinds have no channel (`emr`, `zip`), the box says, in place of that line and of the "A release can't be undone." after it: "If you release it, nothing is sent, and you can copy it. A release can't be undone." (ruled 2027-01-02, R1095).
- **In a job that failed or was cancelled:** the R43 sentence, and no box. The sentence is "This document can't be released or copied because the job failed. You can read it here for \<n\> days after the job." (ruled 2027-01-02, R1100).
- **The number \<n\>** in the reason's line and in the R43 sentence is the account's own retention setting, the one the sweep's clock reads (R723; `plan-34`, Global Constraints). This plan names no place the page reads it from, so the builder says in the pull request where each of the two sentences gets it, and reports where the page cannot read it (R1067). Read in the code for the rulings and not by this plan (`design-rulings.md`, the note after R1099): the Web reads the account's value through the settings route, as Profile does, and holds a constant of its own for an account that has not chosen.
- **In a job still running or delivering:** no box.
- **When the log could not be read:** no box; see *The log*.
- **After a release:** the box is gone, the row is drawn as released, and the reason is not shown.

| The door's answer | What the page does |
|---|---|
| 201 | re-reads the log; draws the row as released. **A 201 does not say the send was scheduled:** the door answers 201 also when scheduling threw (`plan-34`, D26), and the page's read of the log, this one or the next, schedules it. The page does nothing more for that case and shows no sentence for it |
| `already_released` | **treated as success:** re-reads the log and draws the row as released, with no error sentence. A lost 201 followed by a retry gives this answer to the person who just released |
| `reason_empty`, `reason_too_long` | the Api's sentence under the field; the reason stays in the field |
| `draining`, 503 `busy`, a network failure | the Api's sentence, or a draft "The release couldn't be made just now. Try again.", with the reason kept in the field. **The page does not retry a release by itself** |
| `text_deleted`, `job_failed`, `not_blocked`, `not_sealed` | the Api's sentence; the box is removed |
| 403 | a draft: "Your account can't release documents yet." (R717: an unverified account) |
| 401, 404 | as the page draws them today |
| any other answer (`no_row`, `bad_request`, 409 `package_unavailable` (R933), 500 with `log_broken` or with no code) | the Api's sentence where it gives one, else the draft "The release couldn't be made just now. Try again."; the reason stays in the field; the page does not retry |

### Copy (`DeliverableRow31.razor`, `RunView31.razor`, `Consults.razor`)

- **The Copy button** writes the clipboard, then posts `copy`.
- **A hand selection** copied from a released text: the page hashes the selection (SHA-256 over its UTF-8 bytes, the browser's own function) and posts `copy_partial`.
- **Only a selection that lies wholly inside one released note is recorded** (R725). Any other selection, one that starts or ends outside the note or spans two notes, is still copied by the browser; the page posts nothing and shows a draft line, "This copy wasn't recorded: it wasn't all from one note." The log never holds a hash of text that is not one note's.
- **A copy on a 31 job posts nothing.**
- **The retry rule** (R712), in one class so History and Create share it:

| The copy door's answer | What the page does |
|---|---|
| 201 | stops trying, and **reads the log again**, so the new line is drawn without a reload |
| `not_sealed` (R289), 503 `busy`, a network failure, any 5xx without the code `log_broken` or `seal_failed` | shows "The text was copied, but the copy couldn't be recorded. This page will keep trying." and tries again: every 5 seconds for the first 12 tries, then every 30 seconds, until the page is closed. Nothing is kept across pages |
| `log_full` (R710) | **stops,** and shows "This job's log is full, so the copy wasn't recorded." |
| 500 `log_broken` (R908) | **stops,** and shows the record's "not available" sentence. A broken chain answers the same on every try, so trying again would only log a fault each time |
| 500 `seal_failed` (R935) | **stops,** and shows the record's "not available" sentence. A record that cannot be sealed fails the same way at every try, and each try logs an error (`plan-33`, the copy table, row 3a) |
| `text_deleted`, `not_copyable`, 400, 401, 403, 404 | **stops,** and shows the Api's sentence |

The count of 12 before the pace changes is R724.

### The log (`EventLog32`)

Below the deliverables in History: one line for each entry, in number order.

| Entry | The line (drafts) |
|---|---|
| `release` | "Released by *account* on *date*: the check had failed." or "…: the check could not run." |
| `delivery`, result `sent`, no reason | "Sent to *destination* on *date*." |
| `delivery`, result `sent`, with a reason (R935) | the row's own reason, as History draws it for a job's delivery: the link-only message went and the document did not. "Sent to *destination*" alone would be read as "the PDF went" |
| `delivery`, result `not_sent` | the delivery row's own reason, as History shows it for a job's delivery (a kind with no channel is that row's "isn't set up" reason; S09-017 does not belong here) |
| `delivery`, result `failed` | S09-017, "Couldn't send to *destination*. Copy the note instead." (R41; no new sentence) |
| `delivery`, result `failed`, reason `tries_spent` (R964) | a line of its own, a draft for the sitting: "Could not be sent to *destination*: the release did not start after three tries. Copy the note instead." It is the entry `plan-34` writes when every try of a release failed before any send; S09-017 alone would not say that nothing was tried |
| `delivery`, result `failed`, reason `text_deleted` | a line of its own, a draft: "Could not be sent to *destination* on *date*: its text had been deleted." S09-017 is not used here, since "Copy the note instead" is false once the text is gone |
| a `release` entry one of whose destinations has no `delivery` entry (R1044) | one fixed line for each such destination, a draft for the sitting: "The log does not show whether this was sent to *destination*." It is no entry's line and has no detail; see the bullet below |
| `copy` | "Copied by *account* on *date*." |
| `copy_partial` | "Part copied by *account* on *date*." |

- *account* is the entry's email, or its id where the email is `null` (R36).
- **Each line's detail** shows the entry's `hash`, and its `textHash` or `reasonHash`, as hashes. The reason's text is not asked for and not shown.
- **A destination with no `delivery` entry (R1044).** For each deliverable whose key has a `release` entry, the page takes the deliverable's kinds from the package (`View.Resolve`, as the Release box does) and, for each kind that no `delivery` entry of that deliverable names in its `delivery.kind`, draws the fixed line once. The lines come after the entries' lines, in the deliverables' order and then the kinds' order. A deliverable with no kinds draws none. The line is also drawn between a release and its send's entry, since the page cannot tell a send still to come from one that will never be recorded; it goes at the next read that finds the entry. `plan-34` leaves such a destination without an entry for the life of the record when a try that started a send met a fault (R932) or the entry's write failed for good (R879).
- **An empty log draws nothing.**
- **When the log's route answers 500,** the log's place shows the record's "not available" sentence. The deliverables are drawn from the rows alone: a blocked row is drawn blocked, **with no Release box**, since the page cannot know whether it was released. A 500 here means a broken chain (`log_broken`) or a route that could not be reached, and nothing else: a fault in scheduling a release's send is caught in the Api and never fails the read (`plan-34`, D26), so the page needs no case for it.

### "Download record"

For a 32 job the button asks `RecordArchive` and saves `record-<jobId>.zip` with the type `application/zip`. A 31 job's button is unchanged. **Verify still asks `…/Record` for a 32 job:** it checks the sealed bytes, which that route gives unchanged; today both use one client method (the facts table), so the download gets a method of its own.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The five screens of the Context table, and no other | R25; `review-delivery.md`, ruling 9; R287 to R289, R295, R301 |
| D2 | The Release box is drawn only for a completed job with a readable log and no release | R43; `plan-34`, D5; the review's findings 12 and 27 |
| D3 | The box promises where the package sends, not that a send is made | the review's finding 23; judgement |
| D4 | `already_released` after the caller's own release is drawn as success. A 201 is success whether or not the send was scheduled; the next read of the log heals it | the review's finding 24; `plan-34`, D26 |
| D5 | A release is never retried by the page | judgement: a release is an act by a person |
| D6 | A copy is retried as R712 says; the answers that cannot succeed stop it, a broken chain and a record that cannot be sealed among them | R712, R710, R908, R935; the review's finding 11 |
| D7 | The log's lines for a send, by its result: `failed` draws S09-017, `not_sent` the row's reason, `sent` with a reason the row's reason (R935), and `failed` with `text_deleted` or with `tries_spent` a line of its own each (R964) | R41; `clinician-sentences.md`; the review's finding 13 |
| D7a | A released deliverable's destination with no `delivery` entry draws one fixed line, whatever the cause and however long since the release | R1044 |
| D8 | The reason's text is not asked for by the page | R709 |
| D9 | The Release box is a sibling of the refused text's section, never inside it | the second read's finding 10; `RefusedText31.razor:11` (read) |
| D10 | The box says a release cannot be undone and how long the reason is kept; it still does not say "now" or promise an arrival (D3), so `clinician-sentences.md`'s "it is sent to … now" is not used. The box's sentences and their order are ruled (2027-01-02): the block's kind, the send line, "A release can't be undone." (R1074); the one sentence where nothing can be sent (R1095); the reason's line with "\<n\> days" (R1100) | R42, R107; D3; R1074, R1095, R1100 |

## Owner actions (not tasks)

1. Approve the plan once it is on `main`: `sudo factoryctl add area m40 16c`, then `sudo factoryctl add plan m40 16c <this file's path>`. The id is `16c` (R1012); `add plan` on `16` or `16b` would replace `plan-33`'s or `plan-34`'s pin.
2. Create the area's issue (`M40 build, area 16c: the screens for release, the recorded copy and the log`, label `m40-area`).
3. After the merge: deploy dev. Press Release and Copy in the browser on a job of the example package `release`; in the reason field, select, cut and paste a word; copy a paragraph by hand, and copy a selection that runs past the note's end and read the line that says it was not recorded; read the log's lines, download the zip, and check `record.json` against `recordHash` with any SHA-256 tool.
4. Try the hand copy in Firefox and Safari, and say what is recorded (R301 measured Chromium only).

## Review Focus

1. **A 31 job is untouched.** → `A31Job_DrawsAsToday`, for each of the five changed views.
2. **The reason is never shown back.** → `AfterARelease_TheReasonIsNowhereOnThePage`, with a marker word; `TheLog_NeverAsksForTheReason`.
3. **A copy that cannot be recorded is never silent, and never retried for ever.** → `ACopyThatCannotBeRecorded_ShowsTheWarning_AndTriesAgain`; `ALogFullAnswer_StopsTrying_AndSaysSo`; `ATextDeletedAnswer_StopsTrying`; `ACopyOnA31Job_PostsNothing`.
4. **A selection's text never leaves the page, and only one note's selection is recorded.** → `AHandCopy_PostsOnlyAHash`, asserting the request body on a stub handler; `ASelectionAcrossTwoNotes_PostsNothing_AndSaysSo`; `ASelectionThatLeavesTheNote_PostsNothing_AndSaysSo` (R725).
5. **The box does not promise a send.** → `TheBox_NamesWhereThePackageSends_AndPromisesNothing`; `NoChannel_SaysNothingIsSent`.
6. **The reason field can be used.** → `TheReleaseBox_IsNotInsideTheRefusedSection`, on the rendered markup of a blocked row of a completed 32 job: the box's element has no ancestor with the refused section's class. bUnit cannot show selection; Owner action 3 presses cut and paste in the field in the browser.
7. **A destination the log does not account for is said, once and in fixed words.** → `AReleasedDestinationWithNoDeliveryEntry_ShowsTheFixedLine_Once`; `ADestinationWithItsEntry_ShowsNoSuchLine`; `ADeliverableWithNoRelease_ShowsNoSuchLine` (R1044).

---

### Task 1: The client, the lines and the selection's hash, written and not used

**Files:**
- Modify: `src/Consultologist.Web/Services/AI/AIEndpointService.cs` (`GetJobRecordEventsAsync`, `RecordCopyAsync`, `ReleaseDeliverableAsync`, `DownloadJobRecordArchiveAsync`; each returns the status, the `code` and the sentence of a refusal)
- Create: `src/Consultologist.Web/Services/Provenance/V32/RecordEvents32.cs` (the entry model; the log's lines; `IsReleased`), `src/Consultologist.Web/Services/Provenance/V32/CopyRecorder32.cs` (the retry rule, with an injected clock), `src/Consultologist.Web/wwwroot/js/copyRecorder.js` (hashes a selection with `crypto.subtle.digest`, and reports a `copy` event on an element)
- Test: `tests/Consultologist.Web.Tests/V32/RecordEvents32Tests.cs`, `CopyRecorder32Tests.cs`

**Interfaces:**
- Consumes: `Consultologist.PackageFormat.V32.Run.RecordEvent` and `RecordEvent.Parse` (`plan-33`); the Web keeps no second model of an entry.
- Produces (`plan-42` consumes the first and the last):
  ```csharp
  public sealed record ApiRefusal(int Status, string? Code, string? Sentence);   // Code and Sentence are null where the body has none (401, 403, 404, a network failure with Status 0)
  public sealed record RecordEventsAnswer(IReadOnlyList<RecordEvent> Events, bool TextDeleted);
  // on IAIEndpointService:
  Task<(RecordEventsAnswer? Answer, ApiRefusal? Refusal)> GetJobRecordEventsAsync(string jobId, CancellationToken ct = default);
  Task<(RecordEvent? Entry, ApiRefusal? Refusal)> RecordCopyAsync(string jobId, string kind, string deliverable, string? textHash, CancellationToken ct = default);
  Task<(RecordEvent? Entry, ApiRefusal? Refusal)> ReleaseDeliverableAsync(string jobId, string deliverable, string reason, CancellationToken ct = default);
  Task<RecordDownload> DownloadJobRecordArchiveAsync(string jobId);   // as DownloadJobRecordAsync (AIEndpointService.cs:82, 468)
  public static class RecordEvents32
  {
      public static bool IsReleased(IReadOnlyList<RecordEvent> log, string deliverableKey);   // the row's key, deliverable.<id>
      public static string Line(RecordEvent entry, …);   // the log's table
      public static IReadOnlyList<string> UnrecordedDestinations(IReadOnlyList<RecordEvent> log, string deliverableKey, IReadOnlyList<string> kinds);   // R1044: empty where the key has no release entry; else the kinds, in the given order, that no delivery entry of the key names
      public static string UnrecordedLine(string destination);   // R1044's fixed line
  }
  ```
  A read that gave entries never returns the reason's text to a caller here: `text` is dropped when the answer is read (D8).

- [ ] **Step 1:** Tests: each line of the log's table from its entry; `ASentDeliveryWithAReason_ShowsTheReason_NotSentTo` (R935); `AFailedEntryWithTriesSpent_ShowsItsOwnLine` (R964); `ANotSentEntry_IsMatchedWithItsUnderscore`; `AnAccountWithNoEmail_ShowsItsId` (R36); `ADeliveryNotSent_ShowsTheRowsReason`; `ADeliveryFailed_ShowsS09017`; `ADeliveryFailedBecauseTheTextWasDeleted_HasItsOwnLine_AndNotS09017`; `IsReleased_ReadsTheLog`; `UnrecordedDestinations_GivesTheKindsWithNoDeliveryEntry_InOrder`, `UnrecordedDestinations_IsEmpty_WithoutARelease` and `UnrecordedDestinations_CountsANotSentEntryAsRecorded` (R1044); the four client methods against a stub handler, with `error` and `code` read in that casing; `ASelectionInsideOneNote_IsRecorded`, and *Review Focus* 4's two R725 tests, on the recorder with the selection's bounds given; one test for each row of the retry table, on the injected clock (`TwelveTriesAtFiveSeconds_ThenThirty`; `ABrokenChain_StopsTrying_AndShowsTheNotAvailableSentence`, R908; `ACopyThatMeetsSealFailed_StopsTrying_AndShowsNotAvailable`, R935; `A5xxWithNoCode_IsTriedAgain`; `A201_ReadsTheLogAgain`); *Review Focus* 3. Run: fail.
- [ ] **Step 2:** Implement.
- [ ] **Step 3:** `dotnet test tests/Consultologist.Web.Tests`, then the full suite. Commit.

### Task 2: The two components, written and not placed

**Files:**
- Create: `src/Consultologist.Web/Shared/History32/ReleaseBox32.razor`, `EventLog32.razor`, with scoped CSS
- Test: `tests/Consultologist.Web.Tests/V32/ReleaseBox32Tests.cs`, `EventLog32Tests.cs`

- [ ] **Step 1:** bUnit tests: `ACheckThatFailed_ShowsItsSentence`; `ACheckThatDidNotRun_SaysNothingCheckedIt`; `TheBox_SaysAReleaseCannotBeUndone` (R42); `TheBox_SaysHowLongTheReasonIsKept` (R107; with the account's number in the place of \<n\>, R1100); *Review Focus* 5; `AnEmptyReason_ShowsTheApisSentence_AndKeepsTheField`; `Release_CallsTheApiOnce`; one test for each row of the box's answer table (`AlreadyReleased_IsDrawnAsSuccess`; `ADrainAnswer_KeepsTheReason_AndDoesNotRetry`; `A403_SaysTheAccountCannotRelease`; `AnAnswerWithNoRowOfItsOwn_KeepsTheReason_AndDoesNotRetry`; `PackageUnavailable_ShowsTheApisSentence_AndKeepsTheReason`, R933; `A201_IsDrawnAsReleased_AndNothingMoreIsAsked`, D26); *Review Focus* 2; `TheLog_DrawsOneLineForEachEntry_InOrder`; `AnEmptyLog_DrawsNothing`; `ABrokenLog_ShowsTheNotAvailableSentence`; *Review Focus* 7, with `EventLog32` given each released deliverable's kinds. The Release button is wrapped as `AGENTS.md` says if it sits in a label. Run: fail.
- [ ] **Step 2:** Implement.
- [ ] **Step 3:** The Web tests and the full suite. Commit.

### Task 3: The switch

**Files:**
- Modify: `src/Consultologist.Web/Shared/History31/DeliverableRow31.razor` (a 32 job: a blocked row with a release is drawn as released; Copy posts; the released text reports a hand copy), `RefusedText31.razor` (a 32 job: the R43 sentence, inside the section; no box here), `DeliverableRow31.razor` again (a 32 job: `ReleaseBox32` drawn after the refused text's section, as its sibling, by D2), `RecordView31.razor` (a 32 job: `EventLog32`, handed the package's kinds for each deliverable so it can draw R1044's line, and the zip), `src/Consultologist.Web/Shared/Create31/RunView31.razor` and `Pages/Consults.razor` (Copy note and a hand copy post through `CopyRecorder32`), `wwwroot/index.html` (the script)
- Modify, tests: `tests/Consultologist.Web.E2E.Tests/ApiMock.cs` (it answers `…/RecordEvents` for GET, stores a POST's entry and serves it back in the next GET, and answers `…/RecordArchive`; without this every History page of a 32 job meets an aborted request, the facts table) and `Fixtures32.cs` (a 32 job's empty log; and one named run, `Fixtures32.ReleaseRun`, a completed job of `plan-34`'s example package `release` with a blocked row, which this task's browser test and `plan-42`'s Task 2 both use)
- Test: the bUnit tests beside each; `tests/Consultologist.Web.E2E.Tests/` (one test)

**Earlier plans' tests this task turns:** `plan-01`'s `History32E2ETests` and every later plan's additions to it, which now meet the log's read on each History page of a 32 job and pass once `ApiMock` answers it; any render test of `DeliverableRow31`, `RefusedText31` or `RecordView31` that builds a 32 job must give the page a log, empty where the test has none: `plan-22-leaves.md`'s `ARowWithLeaves_OpensInHistory`, `plan-28-numbered-placements.md`'s two R662 tests, `plan-30-record-names.md`'s reader tests and its five views' tests (R692, and R907 for `RecordView31`'s line, which this task changes). The builder lists each it changed.

- [ ] **Step 1:** Tests: *Review Focus* 1, 4 and 6; `ABlockedDeliverableOfACompleted32Job_ShowsTheReleaseBox`; `InAFailedJob_ItShowsTheSentence_AndNoBox`; `WhileDelivering_ThereIsNoBox`; `WhenTheLogCannotBeRead_ThereIsNoBox`; `AfterARelease_TheRowIsDrawnAsReleased_WithCopy`; `Copy_WritesTheClipboard_ThenPosts`; `WhileDelivering_TheCopyIsRetriedUntilTheSeal` (R289); `ACopyInAFailedJob_IsPosted` (R721); `DownloadRecord_OfA32Job_AsksTheArchive_AndSavesAsZip`; `Verify_OfA32Job_StillAsksTheRecordRoute`; `AfterACopys201_TheLogShowsTheNewLine_WithNoReload`; the browser test: copy a paragraph by hand on History and read a `copy_partial` line in the log. Run: fail.
- [ ] **Step 2:** Wire.
- [ ] **Step 3:** Full build and suite; `.github/scripts/run-e2e.sh`. Open the pull request into `m40-build`, with Owner actions 3 and 4 and every draft sentence listed for slice 6.

---

## Points ruled after the revision (R724 to R726, 2026-12-26)

1. **R724.** A copy's retry is tried 12 times at 5 seconds, one minute in all, then every 30 seconds, until the page is closed or an answer stops it. It completes R712.
2. **R725.** Only a hand selection that lies wholly inside one released note is recorded. Any other selection is still copied by the browser, nothing is recorded, and the page says so. The log never holds a hash of text that is not one note's.
3. **R726.** An account that cannot yet release is told the draft line "Your account can't release documents yet.", reviewed in slice 6.

## Not in this plan, and carried

- **Area 17:** the hashes of what was sent shown in History; what an email sender is told while a deliverable is blocked (R190); R715's three rulings.
- **Area 19:** the previous-run picker listing a deliverable released by an entry (R713); Create and History at 32.
- **Slice 6:** every sentence here is a draft: the box's lines ("A release can't be undone." and the reason's kept-until line among them), the 403's line, the log's lines (the `tries_spent` line among them, R964, and the line for a destination with no entry, R1044), the two warnings, the line for a selection that was not recorded, "Your account can't release documents yet."; the two sentences that name "\<n\> days" (R723, R1100); R714's two withdrawn sentences. The box's sentences, the R43 sentence and the log's lines are ruled as this plan now states them (R1074, R1090, R1095, R1100), and slice 6's second pass reads them after the build.
- **Milestone 41:** the reason's text on a screen (R709); a Release button on Create; in-app editing.

## Verification (end to end)

1. The build and the suite are green after every task; `.github/scripts/run-e2e.sh` after the switch.
2. On dev, Owner actions 3 and 4.

## Not verified while planning (the builder reports, and stops where noted)

- Which render tests build a 32 job.
- Whether `ApiMock` can store a POST and serve it back without a change that touches the 31 browser tests (`plan-01` lists the same doubt for its fixtures).
- What the clipboard's `copy` event gives the page in Firefox and Safari (Owner action 4).
- Whether `crypto.subtle` is available where the app is served (it needs a secure context); if not, **block** and report.
- Whether a bUnit fixture for `RefusedText31` and `RecordView31` exists to extend.
- Where the page reads the account's retention setting for "\<n\> days" in the reason's line and the R43 sentence, and what it shows for an account that has not chosen one (R1067, R1100). The builder reports it, and reports where a page cannot read it.
- Where the signed-in account's id is held in the Web, for D4; the plan needs none, since `already_released` is drawn as success whoever released.
- Anything on 32's shape in the Web after `plan-30`'s reader.

## Revisions (2026-12-26, after the owner's rulings and the independent review)

| Finding or ruling | Handled |
|---|---|
| R701 | Cut from the draft's Part C; one switch |
| R709 | The reason is never asked for or shown; *Review Focus* 2 |
| R712 | The retry table; R724 for the count |
| R717 | The 403's line |
| R718 | The drain's answer keeps the reason and is not retried |
| R721 | A copy in a failed job is posted |
| R723 | "7 days" sentences flagged for slice 6 |
| Finding 10 | The page reads `error` and `code`; each answer has a row |
| Finding 11 | The answers that stop a retry; a copy on a 31 job posts nothing |
| Finding 12 | No box until the job is `completed` |
| Finding 13 | Three lines for a send, by its result |
| Finding 23 | The box promises where the package sends, not a send (D3) |
| Finding 24 | `already_released` drawn as success (D4) |
| Finding 27 | What History draws when the log answers 500; the selection rule as R725 |
| The other findings | In `plan-33-events-log-and-copy.md` and `plan-34-release.md` |

## Revisions (2026-12-27, after a second independent read)

A reader who wrote none of the three plans and saw no earlier review read them against the sources. Each finding was checked against the cited code before it was applied.

| Finding | Handled |
|---|---|
| 10 | The Release box is drawn by the deliverable's row as a sibling of the refused text's section, which blocks selection, copy and cut (D9); a markup test; the field tried in the browser in Owner action 1 |
| 11 | R725 written out, with its line, three tests and a step of Owner action 1; the box's two missing sentences, for R42 and R107 (D10), with two tests |
| Findings 1 to 9, 12 | In `plan-33-events-log-and-copy.md` and `plan-34-release.md` |

## Revisions (2026-12-27, after the third independent read)

A third reader, who wrote none of the plans, read them as revised. Each finding was checked against the cited source before it was applied.

| Finding or ruling | Change |
|---|---|
| 5 | R41 read rightly: a `failed` send draws S09-017; `not_sent` draws the row's reason; `failed` with `text_deleted` keeps a line of its own. The facts table, the log's table, D7 and three tests |
| 7 | `ApiMock.cs` and `Fixtures32.cs` under Modify, and `History32E2ETests` among the tests turned; a copy's 201 reads the log again; Verify keeps `…/Record` and the download saves as `application/zip`; Task 1 has its interface block, with the signatures `plan-42` consumes |
| 13, R908 | The copy stops on `log_broken` and shows the "not available" sentence; the Release box's table has a row for any other answer |
| 17 | The Spec line lists R42, R107 and R908 |
| Findings 1 to 4, 6, 8 to 12, 14, 15 | In `plan-33-events-log-and-copy.md` and `plan-34-release.md` |
| Finding 16 | Design passages; reported to the planning agent |
| The cross-plan pass after the third read | The release browser fixture has a name, `Fixtures32.ReleaseRun`, so `plan-42`'s Task 2 uses it and adds none |

## Revisions (2026-12-28, after the fourth independent read)

A fourth reader, who wrote none of the plans, read them as revised. Each finding was checked against the cited source before it was applied.

| Finding or ruling | Change |
|---|---|
| 2, R926 | The log's entries hold `not_sent`, made by `plan-34` with `plan-30`'s `RecordWords`; the fact row says where the word is respelled; a test |
| 9 | A fact row: a sealed "sent link-only" row can stand beside the log's later line for the same destination |
| 10 | The channel's "no address" return is cited at its own lines |
| 11, R935 | A `sent` entry with a reason draws the reason; D7; a test |
| 15, R935 | The copy stops on `seal_failed`, the code `plan-33`'s copy door now gives a record that cannot be sealed; D6; a test |
| 16 | Task 3 turns `plan-30`'s five views' tests, R907's among them; the Spec line lists R907, R926 and R935 |
| Findings 1, 3 to 8, 12, 13 | In `plan-34-release.md` |
| Finding 14 | In `plan-33-events-log-and-copy.md` |
| R964 | The log's table gains a line of its own for a `failed` entry whose reason is `tries_spent`, a draft for the sitting; D7 and one test |

## Revisions (2027-01-02, after the fifth independent read)

A fifth reader, who wrote none of the plans, read them as revised. Each finding was checked against the cited source before it was applied; all three held.

| Finding or ruling | Change |
|---|---|
| 35-1 | The retry table's second row leaves out `seal_failed` as well as `log_broken`, so it no longer retries what the fifth row stops; a test for a 5xx with no code |
| 35-2, R933 | `package_unavailable` is named in the box's last row; a test; the Spec line |
| 35-3 | `ACopyThatMeetsSealFailed_StopsTrying_AndShowsNotAvailable` moved from Task 3 to Task 1, which builds `CopyRecorder32`; *Review Focus* renumbered in order |
| R1012 | Area `16c`: the title, the branch, the two commands and the issue in Owner actions (the old actions 1 and 2 are now 3 and 4); commits as `plan-03` words them |
| R1044 (`report-31-34`, outside its group) | A released deliverable's destination with no `delivery` entry draws one fixed line: a row of the log's table, a bullet, D7a, two functions in Task 1's interface, *Review Focus* 7, a facts row, the slice 6 list |
| `plan-34`, D26 | A 201 is drawn as released whether or not the send was scheduled, and the next read heals it; a 500 from the log means a broken chain or a route that could not be reached only; a facts row, the box's 201 row, D4, the log's bullet, a test |


## Revisions (2027-01-02, the first sentences sitting)

| Source | Change |
|---|---|
| The first sentences sitting, 2027-01-02 (R1101) | **R1074:** the Release box holds, in order, the sentence for the kind of block ("This document was blocked because a check failed." or "This document was blocked because its check could not run, so nothing has checked it."), this plan's own "Releasing sends it to: … The log below shows what was sent.", then "A release can't be undone."; the log's lines stay as drafted. **R1095:** where the kinds have no channel the box says "If you release it, nothing is sent, and you can copy it. A release can't be undone." **R1100** (which amends R1067): the reason's line is "Your reason is kept until \<n\> days after the job finished. After that only its hash is kept.", and the R43 sentence is "This document can't be released or copied because the job failed. You can read it here for \<n\> days after the job."; \<n\> is the account's retention setting, and a bullet and a *Not verified* line say that the builder reports where the page reads it. **R1083, R1090:** clear as drafted; nothing changed. The Global Constraint on "7 days", D10, the Slice 6 list, one test's note and the Spec line follow. Wording, and one read the page did not need before: the account's retention setting, for the two sentences that name "\<n\> days"; where the page reads it is the builder's to report |
