# specVersion 32 the screens for release, the recorded copy and the log Implementation Plan (Milestone 40, area 16, third pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 16 in one plan. The owner ruled its sixteen open points (R701 to R716), and R701 cut the area into three pull requests; this is the third. An independent reviewer, who did not write the draft, then read it against the rulings, the design and the code; its findings are applied here and the owner ruled the seven points they raised (R717 to R723). Nothing was run by the reviewer. A second independent reader read it on 2026-12-27; its findings are applied, and the owner ruled the points it raised for this area (R855, R856, both in `plan-34`). The section *Revisions* at the end lists what changed.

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

The branch is written as `m40-area-16c`; the name is not checked against factoryctl. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** on a 32 job, a clinician can release a blocked note from History with a reason, every copy is recorded or the page says it could not be, History shows the log, and "Download record" gives the zip.

**Architecture:** one client class speaks to the four routes and one small script hashes a selection. Two new components, the Release box and the log, are written and tested alone, then placed in the three History views and wired to the two Copy paths on Create in one switch task. A 31 job's views do not change.

**Tech Stack:** Blazor WebAssembly, Fluent UI, bUnit, the browser's `crypto.subtle.digest`. No new package.

**Spec:** `docs/customizable-workflow/m40/review-delivery.md`, rulings 9 and 16; `design-32/07-checks-deliverables-delivery.md` §§ 6 and 8; `clinician-sentences.md`, "Release and copy" and "History and the record"; `design-rulings.md`, R25, R36, R41, R43, R287 to R289, R295, R301, R662, R671, R692, R701 to R728; `plan-33-events-log-and-copy.md`, `plan-34-release.md`, `plan-30-record-names.md`, `plan-28-numbered-placements.md`.

## Read for this plan (2026-12-26)

| Fact | Basis |
|---|---|
| History's Copy button is on a released deliverable's row; a blocked text is drawn by one component that refuses selection, copy and cut. Create shows a blocked deliverable as a link to History, with no text | read, `Web/Shared/History31/DeliverableRow31.razor:170-175, 254-270`; `RefusedText31.razor`; `Shared/Create31/RunView31.razor:33-37` |
| That component is one `<section>` with `user-select: none` in its scoped CSS and `@oncopy` and `@oncut` prevented on the section itself. A text field inside it could not be copied or cut from, and may not be selectable in Safari | read, `RefusedText31.razor:11`; `RefusedText31.razor.css:5-7` |
| History draws a released deliverable of a failed job with its Copy button | read, `DeliverableRow31.razor:172-175` |
| "Download record" asks `GET …/Record` and saves the bytes with the name the route gives | read, `Web/Services/AI/AIEndpointService.cs:468-486`; `RecordView31.razor:21` |
| The page knows a deliverable's destinations from the package's kinds (`View.Resolve`). It cannot know whether the job started with an address or with emailing on | read; the review's finding 23 |
| A send with no address, or with emailing off, is recorded `not_sent` | read, `Api/V31/DeliveryChannels.cs:95-99` |
| R41 and part 07 § 6.2 require History's line for a send to copy the delivery row's note; `clinician-sentences.md` reuses S09-017 | read |
| The Api's refusals are `{ "error", "code" }`; 401, 403 and 404 have no `code` | `plan-33` |
| R301 measured the clipboard's `copy` event in Chromium only | read |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md`, the whole `docs/customizable-workflow/package-format-v31/` folder.
- **R683's condition stands.**
- **The Web changes only the five screens of the table above.** No other view changes. A 31 job's views draw as today, held by a test for each changed view.
- **Nothing a clinician typed or copied leaves the page but the reason, to the release door.** A selection's text is never sent: only its hash (R288, R301). The page keeps no reason after the release answers.
- **The reason's text is never shown back** (R709): not in the log, not in the box after a release.
- **The page shows the Api's sentence for a refusal, by its `code`.** It never builds a sentence from an entry's hash, and never shows a hash as a sentence.
- **What the page may say about another account:** nothing. A 404 draws as "not found", as the record's 404 does today.
- **Sentences are drafts for slice 6.** A sentence that says "7 days" is flagged, not fixed, here (R723).
- **Traps in `AGENTS.md`:** a button inside a `<label>` is wrapped in a `<span>` with `preventDefault` and `stopPropagation`; a pick-to-act select uses `OneShotSelect`; JSON is read by `error` and `code` in that casing.
- **Fictional inputs only.**
- Every task ends with `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` green. Commit subjects: `Web|Tests|Docs (M40 area 16): …`.

## What is built

All of it is for a job of spec version 32 or more.

### The Release box (`ReleaseBox32`)

Placed below a blocked deliverable's text in History, **only when the job's status is `completed`** and the log shows no release for the deliverable. **It is a sibling of the refused text's section, drawn after it by the deliverable's row, and never inside it:** that section blocks selection, copy and cut for everything in it (the facts table), and a clinician must be able to select, cut and paste in the reason field.

- **What it holds:** the sentence for the block's kind (a check that failed; a check that could not run), read from the check's row as `plan-34` reads it; where a release would send, from the package's kinds; **"A release can't be undone."** (R42); the field "Why are you releasing it?"; beneath the field, the draft of `clinician-sentences.md`, *"Your reason is kept until 7 days after the job finished. After that only its hash is kept."* (R107), flagged for slice 6 because it names a number of days (R723); a Release button.
- **What it may promise about the send:** only where the package sends. A draft: "Releasing sends it to: *PDF by email*. The log below shows what was sent." It does not say "now" and does not promise an arrival: the page cannot know whether the job started with an address (the facts table). Where the kinds have no channel (`emr`, `zip`), the draft says nothing is sent and the document becomes copyable.
- **In a job that failed or was cancelled:** the R43 sentence, and no box.
- **In a job still running or delivering:** no box.
- **When the log could not be read:** no box; see *The log*.
- **After a release:** the box is gone, the row is drawn as released, and the reason is not shown.

| The door's answer | What the page does |
|---|---|
| 201 | re-reads the log; draws the row as released |
| `already_released` | **treated as success:** re-reads the log and draws the row as released, with no error sentence. A lost 201 followed by a retry gives this answer to the person who just released |
| `reason_empty`, `reason_too_long` | the Api's sentence under the field; the reason stays in the field |
| `draining`, 503 `busy`, a network failure | the Api's sentence, or a draft "The release couldn't be made just now. Try again.", with the reason kept in the field. **The page does not retry a release by itself** |
| `text_deleted`, `job_failed`, `not_blocked`, `not_sealed` | the Api's sentence; the box is removed |
| 403 | a draft: "Your account can't release documents yet." (R717: an unverified account) |
| 401, 404 | as the page draws them today |

### Copy (`DeliverableRow31.razor`, `RunView31.razor`, `Consults.razor`)

- **The Copy button** writes the clipboard, then posts `copy`.
- **A hand selection** copied from a released text: the page hashes the selection (SHA-256 over its UTF-8 bytes, the browser's own function) and posts `copy_partial`.
- **Only a selection that lies wholly inside one released note is recorded** (R725). Any other selection, one that starts or ends outside the note or spans two notes, is still copied by the browser; the page posts nothing and shows a draft line, "This copy wasn't recorded: it wasn't all from one note." The log never holds a hash of text that is not one note's.
- **A copy on a 31 job posts nothing.**
- **The retry rule** (R712), in one class so History and Create share it:

| The copy door's answer | What the page does |
|---|---|
| 201 | nothing more |
| `not_sealed` (R289), 503 `busy`, a network failure, any other 5xx | shows "The text was copied, but the copy couldn't be recorded. This page will keep trying." and tries again: every 5 seconds for the first 12 tries, then every 30 seconds, until the page is closed. Nothing is kept across pages |
| `log_full` (R710) | **stops,** and shows "This job's log is full, so the copy wasn't recorded." |
| `text_deleted`, `not_copyable`, 400, 401, 403, 404 | **stops,** and shows the Api's sentence |

The count of 12 before the pace changes is R724.

### The log (`EventLog32`)

Below the deliverables in History: one line for each entry, in number order.

| Entry | The line (drafts) |
|---|---|
| `release` | "Released by *account* on *date*: the check had failed." or "…: the check could not run." |
| `delivery`, result `sent` | "Sent to *destination* on *date*." |
| `delivery`, result `not_sent` | the delivery row's own note for that reason, as History shows it for a job's delivery (R41; S09-017 for a kind with no channel) |
| `delivery`, result `failed` | "Could not be sent to *destination* on *date*." with the row's note; for `text_deleted`, "…: its text had been deleted." |
| `copy` | "Copied by *account* on *date*." |
| `copy_partial` | "Part copied by *account* on *date*." |

- *account* is the entry's email, or its id where the email is `null` (R36).
- **Each line's detail** shows the entry's `hash`, and its `textHash` or `reasonHash`, as hashes. The reason's text is not asked for and not shown.
- **An empty log draws nothing.**
- **When the log's route answers 500** (a broken chain), the log's place shows the record's "not available" sentence. The deliverables are drawn from the rows alone: a blocked row is drawn blocked, **with no Release box**, since the page cannot know whether it was released.

### "Download record"

For a 32 job the button asks `RecordArchive` and saves `record-<jobId>.zip`. A 31 job's button is unchanged.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The five screens of the Context table, and no other | R25; `review-delivery.md`, ruling 9; R287 to R289, R295, R301 |
| D2 | The Release box is drawn only for a completed job with a readable log and no release | R43; `plan-34`, D5; the review's findings 12 and 27 |
| D3 | The box promises where the package sends, not that a send is made | the review's finding 23; judgement |
| D4 | `already_released` after the caller's own release is drawn as success | the review's finding 24 |
| D5 | A release is never retried by the page | judgement: a release is an act by a person |
| D6 | A copy is retried as R712 says; the answers that cannot succeed stop it | R712, R710; the review's finding 11 |
| D7 | Three log lines for a send, by its result | R41; the review's finding 13 |
| D8 | The reason's text is not asked for by the page | R709 |
| D9 | The Release box is a sibling of the refused text's section, never inside it | the second read's finding 10; `RefusedText31.razor:11` (read) |
| D10 | The box says a release cannot be undone and how long the reason is kept; it still does not say "now" or promise an arrival (D3), so `clinician-sentences.md`'s "it is sent to … now" is not used as drafted and goes to slice 6 with this note | R42, R107; D3 |

## Owner actions (not tasks)

1. After the merge: deploy dev. Press Release and Copy in the browser on a job of the example package `release`; in the reason field, select, cut and paste a word; copy a paragraph by hand, and copy a selection that runs past the note's end and read the line that says it was not recorded; read the log's lines, download the zip, and check `record.json` against `recordHash` with any SHA-256 tool.
2. Try the hand copy in Firefox and Safari, and say what is recorded (R301 measured Chromium only).

## Review Focus

1. **A 31 job is untouched.** → `A31Job_DrawsAsToday`, for each of the five changed views.
2. **The reason is never shown back.** → `AfterARelease_TheReasonIsNowhereOnThePage`, with a marker word; `TheLog_NeverAsksForTheReason`.
3. **A copy that cannot be recorded is never silent, and never retried for ever.** → `ACopyThatCannotBeRecorded_ShowsTheWarning_AndTriesAgain`; `ALogFullAnswer_StopsTrying_AndSaysSo`; `ATextDeletedAnswer_StopsTrying`; `ACopyOnA31Job_PostsNothing`.
4. **A selection's text never leaves the page, and only one note's selection is recorded.** → `AHandCopy_PostsOnlyAHash`, asserting the request body on a stub handler; `ASelectionAcrossTwoNotes_PostsNothing_AndSaysSo`; `ASelectionThatLeavesTheNote_PostsNothing_AndSaysSo` (R725).
6. **The reason field can be used.** → `TheReleaseBox_IsNotInsideTheRefusedSection`, on the rendered markup of a blocked row of a completed 32 job: the box's element has no ancestor with the refused section's class. bUnit cannot show selection; Owner action 1 presses cut and paste in the field in the browser.
5. **The box does not promise a send.** → `TheBox_NamesWhereThePackageSends_AndPromisesNothing`; `NoChannel_SaysNothingIsSent`.

---

### Task 1: The client, the lines and the selection's hash, written and not used

**Files:**
- Modify: `src/Consultologist.Web/Services/AI/AIEndpointService.cs` (`GetJobRecordEventsAsync`, `RecordCopyAsync`, `ReleaseDeliverableAsync`, `DownloadJobRecordArchiveAsync`; each returns the status, the `code` and the sentence of a refusal)
- Create: `src/Consultologist.Web/Services/Provenance/V32/RecordEvents32.cs` (the entry model; the log's lines; `IsReleased`), `src/Consultologist.Web/Services/Provenance/V32/CopyRecorder32.cs` (the retry rule, with an injected clock), `src/Consultologist.Web/wwwroot/js/copyRecorder.js` (hashes a selection with `crypto.subtle.digest`, and reports a `copy` event on an element)
- Test: `tests/Consultologist.Web.Tests/V32/RecordEvents32Tests.cs`, `CopyRecorder32Tests.cs`

- [ ] **Step 1:** Tests: each line of the log's table from its entry; `AnAccountWithNoEmail_ShowsItsId` (R36); `ADeliveryNotSent_ShowsTheRowsNote`; `ADeliveryFailed_SaysSo`; `IsReleased_ReadsTheLog`; the four client methods against a stub handler, with `error` and `code` read in that casing; `ASelectionInsideOneNote_IsRecorded`, and *Review Focus* 4's two R725 tests, on the recorder with the selection's bounds given; one test for each row of the retry table, on the injected clock (`TwelveTriesAtFiveSeconds_ThenThirty`); *Review Focus* 3. Run: fail.
- [ ] **Step 2:** Implement.
- [ ] **Step 3:** `dotnet test tests/Consultologist.Web.Tests`, then the full suite. Commit.

### Task 2: The two components, written and not placed

**Files:**
- Create: `src/Consultologist.Web/Shared/History32/ReleaseBox32.razor`, `EventLog32.razor`, with scoped CSS
- Test: `tests/Consultologist.Web.Tests/V32/ReleaseBox32Tests.cs`, `EventLog32Tests.cs`

- [ ] **Step 1:** bUnit tests: `ACheckThatFailed_ShowsItsSentence`; `ACheckThatDidNotRun_SaysNothingCheckedIt`; `TheBox_SaysAReleaseCannotBeUndone` (R42); `TheBox_SaysHowLongTheReasonIsKept` (R107); *Review Focus* 5; `AnEmptyReason_ShowsTheApisSentence_AndKeepsTheField`; `Release_CallsTheApiOnce`; one test for each row of the box's answer table (`AlreadyReleased_IsDrawnAsSuccess`; `ADrainAnswer_KeepsTheReason_AndDoesNotRetry`; `A403_SaysTheAccountCannotRelease`); *Review Focus* 2; `TheLog_DrawsOneLineForEachEntry_InOrder`; `AnEmptyLog_DrawsNothing`; `ABrokenLog_ShowsTheNotAvailableSentence`. The Release button is wrapped as `AGENTS.md` says if it sits in a label. Run: fail.
- [ ] **Step 2:** Implement.
- [ ] **Step 3:** The Web tests and the full suite. Commit.

### Task 3: The switch

**Files:**
- Modify: `src/Consultologist.Web/Shared/History31/DeliverableRow31.razor` (a 32 job: a blocked row with a release is drawn as released; Copy posts; the released text reports a hand copy), `RefusedText31.razor` (a 32 job: the R43 sentence, inside the section; no box here), `DeliverableRow31.razor` again (a 32 job: `ReleaseBox32` drawn after the refused text's section, as its sibling, by D2), `RecordView31.razor` (a 32 job: `EventLog32`, and the zip), `src/Consultologist.Web/Shared/Create31/RunView31.razor` and `Pages/Consults.razor` (Copy note and a hand copy post through `CopyRecorder32`), `wwwroot/index.html` (the script)
- Test: the bUnit tests beside each; `tests/Consultologist.Web.E2E.Tests/` (one test)

**Earlier plans' tests this task turns:** any render test of `DeliverableRow31`, `RefusedText31` or `RecordView31` that builds a 32 job must give the page a log, empty where the test has none: `plan-22-leaves.md`'s `ARowWithLeaves_OpensInHistory`, `plan-28-numbered-placements.md`'s two R662 tests, `plan-30-record-names.md`'s reader tests and its four views' tests (R692). The builder lists each it changed.

- [ ] **Step 1:** Tests: *Review Focus* 1, 4 and 6; `ABlockedDeliverableOfACompleted32Job_ShowsTheReleaseBox`; `InAFailedJob_ItShowsTheSentence_AndNoBox`; `WhileDelivering_ThereIsNoBox`; `WhenTheLogCannotBeRead_ThereIsNoBox`; `AfterARelease_TheRowIsDrawnAsReleased_WithCopy`; `Copy_WritesTheClipboard_ThenPosts`; `WhileDelivering_TheCopyIsRetriedUntilTheSeal` (R289); `ACopyInAFailedJob_IsPosted` (R721); `DownloadRecord_OfA32Job_AsksTheArchive`; the browser test: copy a paragraph by hand on History and read a `copy_partial` line in the log. Run: fail.
- [ ] **Step 2:** Wire.
- [ ] **Step 3:** Full build and suite; `.github/scripts/run-e2e.sh`. Open the pull request into `m40-build`, with Owner actions 1 and 2 and every draft sentence listed for slice 6.

---

## Points ruled after the revision (R724 to R726, 2026-12-26)

1. **R724.** A copy's retry is tried 12 times at 5 seconds, one minute in all, then every 30 seconds, until the page is closed or an answer stops it. It completes R712.
2. **R725.** Only a hand selection that lies wholly inside one released note is recorded. Any other selection is still copied by the browser, nothing is recorded, and the page says so. The log never holds a hash of text that is not one note's.
3. **R726.** An account that cannot yet release is told the draft line "Your account can't release documents yet.", reviewed in slice 6.

## Not in this plan, and carried

- **Area 17:** the hashes of what was sent shown in History; what an email sender is told while a deliverable is blocked (R190); R715's three rulings.
- **Area 19:** the previous-run picker listing a deliverable released by an entry (R713); Create and History at 32.
- **Slice 6:** every sentence here is a draft: the box's lines ("A release can't be undone." and the reason's kept-until line among them), the 403's line, the log's six lines, the two warnings, the line for a selection that was not recorded, "Your account can't release documents yet."; sentences that say "7 days" (R723); R714's two withdrawn sentences.
- **Milestone 41:** the reason's text on a screen (R709); a Release button on Create; in-app editing.

## Verification (end to end)

1. The build and the suite are green after every task; `.github/scripts/run-e2e.sh` after the switch.
2. On dev, Owner actions 1 and 2.

## Not verified while planning (the builder reports, and stops where noted)

- Which render tests build a 32 job.
- What the clipboard's `copy` event gives the page in Firefox and Safari (Owner action 2).
- Whether `crypto.subtle` is available where the app is served (it needs a secure context); if not, **block** and report.
- Whether a bUnit fixture for `RefusedText31` and `RecordView31` exists to extend.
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
