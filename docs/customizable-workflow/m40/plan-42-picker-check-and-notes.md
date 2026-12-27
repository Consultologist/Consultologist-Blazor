# specVersion 32 the picker, the record check and the notes Implementation Plan (Milestone 40, area 19, first pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 19 in one plan. The owner ruled its eleven points (R787 to R797), and R787 cut the area into two pull requests; this is the first. An independent reviewer, who did not write the draft, then read it against the sources; its findings are applied, and the owner ruled the five points it raised (R798 to R802). The section *Revisions* at the end lists what changed.

## Context

Area 19 is "Create and History at 32" (`milestone-size.md`, the areas table, row 19; slice 6, #1610). It is two pull requests (R787): this plan, and `plan-43-web-corpus-and-proof.md`.

The sources give the area a title and one carried item. What it holds follows from two rulings:

- **R25:** the History work in Milestone 40 is the smallest: the Release button, Copy, the log and the hashes. Everything else History could show waits for Milestone 41 and is in the downloaded record meanwhile (part 08 § 11).
- **`plan-01`, D10:** the Web's gates are `>= 31`, so a 32 package already opens read-only and Create draws its inputs.

Plans 01 to 38 each made the small Web change their own area needed. **This plan is what is left of behaviour:** the previous-run picker for a deliverable released by hand (R713), the browser's record check on the job's own library (R790, R801), the three notes that say 31 with the two gates behind them (R791, R800), and `Cache-Control: no-store` on the answers that carry a run (R794, R798). The proof over every fixture is `plan-43`'s.

Its branch is written as `m40-area-19`, into `m40-build`; the name is not checked against factoryctl. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Not this plan's:** every History line R25 leaves to Milestone 41; a 32 rerun's verdict line (R796); a Rerun button that knows a file was dropped (R797); Create's widgets for a document or an image (R183, R369); Create's screen for a rerun (R159); the Editor; the Profile card's letter preview itself (area 20, R757); applying the ruled wordings (area 20, R760); renaming the `…31` components, which serve both versions; the corpus and the proof (`plan-43`).

**Goal:** a clinician can pick a deliverable of a 32 run that was released by hand as an input; the browser's Verify checks a 32 record with 32's own code and never shows green for a version it does not know; no note on Help or Profile names a version the engine does not admit; and no answer that carries a run may be stored by a cache.

**Architecture:** no new page and no new route. One Api task sets a header at the outermost exit of the functions that answer a job, its rows, its record, its log, its zip and its stream. Three Web tasks change the picker, the record check and the notes, each behind the job's or the engine's own version. Every new sentence is a draft and joins `plan-41`'s list in the task that adds it.

**Tech Stack:** .NET 10 isolated Azure Functions; Blazor WebAssembly, Fluent UI, bUnit; Playwright browser tests (`.github/scripts/run-e2e.sh`, run and never edited). No new package.

**Spec:** `design-32/08-record-and-patient-data.md` §§ 9.3, 11, 13; `design-rulings.md` R25, R671, R692, R709, R713, R714, R720, R741, R757, R760, R787 to R802; `plan-33-events-log-and-copy.md`; `plan-34-release.md` ("A released deliverable as a previous-run input"); `plan-35-release-and-log-screens.md`; `plan-41-sentence-list.md`.

## Carried here by earlier plans

Sixteen items; three are area 19's, eleven are built by earlier plans, two are area 20's.

| Item | Carried by | Whose it is |
|---|---|---|
| The previous-run picker lists a deliverable released by a log entry | R713; plans 33, 34, 35 | **this plan**, Task 2 |
| Area 19 appends its sentences to the sentence list | R760; `plan-41` | **this plan and `plan-43`**, in the task that adds each |
| "Create and History at 32" beyond each plan's own change | plans 33, 35 to 39 | **this plan** (the check, the notes) and `plan-43` (the proof) |
| The Web reads a 32 text through the two preview call sites | R751; `plan-38` | built by `plan-38`; proved in `plan-43` |
| The Web's alias table and the four views | R671, R692 | built by `plan-30`; one more read here (Task 3) |
| "Not placed" and a placement's number in History | R662 | built by `plan-28` |
| A file input shown as not fillable, blocking Start | R369, R412 | built by `plan-04` |
| An input's `entry.default` on Create | R404 | built by `plan-08` |
| A transcript or rows input's file drop | R460, R475 | built by plans 10 and 11 |
| The locale card | R427 | built by `plan-09` |
| `retrieve` and `detect` rows in History | R515 | built by plans 15 and 16 |
| The Release box, Copy, the log | R25 | built by `plan-35` |
| The hashes under a delivery | R742 | built by `plan-37` |
| The `…32` browser test files | `plan-01`, Task 12 | built by `plan-01`, grown by each plan |
| The Profile card's letter preview | R757 | area 20 |
| Applying ruled wordings | R760 | area 20 |

## Facts

Every line number is 31's code as it stands on `m40-planning`; none of 32's code exists.

| Fact | Basis |
|---|---|
| The picker lists a storage 12 job's deliverables only where the row's `state` is exactly `released`, and reads the label from `label` | read, `Web/Shared/PreviousRunPicker.razor:202-210` |
| One catch-all on the job and rows reads stores `null` for the run; a stored run is never read again; a `null` run draws "This run lists no deliverables." | read, the same file, `:219-222`, `:193`, `:101-104` |
| The same sentence is drawn, rightly, for a run whose rows hold no released deliverable, and one test pins it | read, `:83-86`; `tests/Consultologist.Web.Tests/PreviousRunPickerTests.cs:124-131` |
| The picker is a `FluentMenu` inside a span that cancels the click's default action | read, `:33`, `:41` |
| It reads the chosen text from the row route | read, `:250` |
| The row route offers a deliverable's text whenever it hashes to `composedHash`, with no test of `state`; the account is checked | read, `Api/V31/RecordRoutes.cs:167-200`, `:239-246` |
| The Api offers a `blocked` row of a 32 source at Start when its log holds a release and the chain holds | read, `plan-34-release.md`, line 155 |
| A `release` entry's `deliverable` is the deliverable's row key | read, `plan-33-events-log-and-copy.md`, line 91 |
| The log's read fills `text.reason` for the job's own account and calls `Releases.EnsureScheduledAsync` | read, `plan-34-release.md`, lines 135 and 273 |
| The log's route answers 500 for a broken chain | read, `plan-33-events-log-and-copy.md`, line 103; `plan-35-release-and-log-screens.md`, line 119 |
| Spec version 32 or more gives storage 13; 31 gives 12 | read, `plan-07-extraction-rows.md`, D1 |
| The browser's check hashes the record's bytes, hashes each held text with 31's `CanonicalJson.HashText`, and replays with 31's `RecordReplay.Verify`, for any job | read, `Web/Services/Provenance/V31/RecordCheck31.cs:4-5, 31, 88, 101` |
| A text that is not held gives a line that is neither true nor false, and the replay is skipped | read, the same file, `:82-85`, `:99-103` |
| `plan-07` changes one sentence of that file (`:33`); no plan changes which library it calls | read, `plan-07-extraction-rows.md`, lines 70 and 220; searched, plans 01 to 41 |
| A sealed record carries `packageSpecVersion` and `schemaVersion` at its root | read, `tests/V31Run/Golden/*.record.json` |
| The record view reads a deliverable's `label` straight from the record's bytes | read, `Web/Shared/History31/RecordView31.razor:268` |
| Help shows "Errors from the model service" only when the engine admits 31, under a note that names 31 | read, `Web/Pages/Help.razor:81, 89, 180` |
| Profile draws the time-zone card, the letter-details card and a signature hint only when the engine admits 31 | read, `Web/Pages/Profile.razor:863, 890, 1282, 1656` |
| The two cards' notes name 31 | read, `Web/Shared/Profile/TimeZoneCard.razor:16`, `LetterDetailsCard.razor:15` |
| Three tests pin the three notes' words, each with an engine that admits 31 and not 32 | read, `tests/Consultologist.Web.Tests/HelpPageTests.cs:22`, `TimeZoneProfileTests.cs:64`, `LetterDetailsProfileTests.cs:69` |
| The job answer is built in `GetAsync`, through a helper that the transport's other functions share | read, `Api/Jobs/ConsultGenerationTransport.cs:944-996`, `:2052` |
| The rows and record answers are built in 31's folder, which is frozen after `plan-01`'s Task 3; that task's shared shell wraps them | read, `Api/V31/RecordRoutes.cs:151-157, 261-268`; `plan-01-scaffold.md`, Task 3 |
| The stream's answer sets `Cache-Control: no-cache`, in a class only `GetConsultGenerationJobEvents` uses | read, `ConsultGenerationTransport.cs:1072, 2694-2708` |
| The log, the copy, the zip and the release are answered from one shared shell over 32's code | read, `plan-33`, line 306; `plan-34`, line 284 |
| The Api allows three request headers across origins: `Content-Type`, `Authorization`, `Last-Event-ID` | read, `Api/FunctionCors.cs:89, 108` |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md`, `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen** in the format library and the Api (`tests/V31FrozenTests.cs`). No file under `src/Consultologist.Api/V31/` or `src/Consultologist.PackageFormat/V31/` changes.
- **The Web is not frozen, and a 31 job and a 5 to 30 job are drawn exactly as today,** with one named exception: the picker's line after a failed read (Task 2). Every existing Web test stays green unchanged. This plan expects to turn none; a need to turn one is a **block**.
- **Function names and routes are the deployed contract.** No `[Function]` string and no route changes.
- **No patient text in a test, a fixture, a log line, a browser console line, local storage or a URL.** Fictional inputs only.
- **The page keeps a run's text in memory only,** as today. Nothing this plan adds writes text, a hash of a text, a job id, a release's reason or an address to local storage, session storage, IndexedDB or a cache.
- **Another account's job answers "not found"** (R714), and the page draws it as it draws any 404.
- **The Web sends no new request header.** `Cache-Control` is set by the Api on answers only.
- **Every sentence this plan adds is a draft** until the owner's sitting (R760), and is appended to `plan-41`'s `sentence-review.md` and `sentence-review.json` in the task that adds it, so `plan-41`'s `EveryListedFile_YieldsTheRowsTheIndexCounts` stays green.
- **The traps of `AGENTS.md` hold:** anything clickable the picker gains sits inside the span of `PreviousRunPicker.razor:33`; a reader takes both casings and treats a null-valued key as absent.
- **No AI attribution**; commits signed with the owner's key; nothing merged, tagged or deployed by the builder.
- Every task ends with `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` green (R331, R332). Commit subjects: `Api|Web|Tests|Docs (M40 area 19): …`.

## What is built

### 1. `Cache-Control: no-store` (R794, R798)

Every answer of the functions below carries `Cache-Control: no-store`: a success, a refusal (400, 401, 403, 404, 409, 500) and a preflight alike, so two answers of one route never differ in this header and `plan-33`'s `AnotherAccountsJob_AnswersAsAJobThatDoesNotExist_OnEveryRoute` holds as written.

| Answer | Function | Set in | Reaches |
|---|---|---|---|
| The job | `GetConsultGenerationJob` | `Jobs/ConsultGenerationTransport.cs`, shared: the function's method becomes a wrapper over its present body | every version |
| The rows, the record | `GetConsultGenerationJobRows`, `GetConsultGenerationJobRecord` | `Jobs/ConsultGenerationRecordFunctions.cs`, `plan-01`'s shared shell: on the answer the V31 or V32 method returns | 31 and 32 |
| The log, the copy, the zip, the release | `GetConsultGenerationJobRecordEvents`, `RecordConsultGenerationJobCopy`, `GetConsultGenerationJobRecordArchive`, `ReleaseConsultGenerationJobDeliverable` | `Jobs/ConsultGenerationRecordEventFunctions.cs`, the shared shell of plans 33 and 34 | 32 only |
| The stream | `GetConsultGenerationJobEvents` | `ConsultGenerationTransport.cs`, `CorsResultActionResult`: `no-cache` becomes `no-store`; its refusals through the same wrapper rule | every version |

- **One helper,** `NoStore.Apply`, for both answer types the Api uses (`HttpResponseData`, and `HttpResponse` for the stream). It replaces any `Cache-Control` already there.
- **It is set at the function's outermost exit,** never inside `V31/`, never in `Auth/AccountAuthorizer.cs` (which every route in the Api shares), and never in the helper `CreateJsonResponseAsync` (which Start, Cancel, Reschedule, Rerun and Links share). So this plan reaches exactly the eight functions above.
- **It is a shared change, named as R741 names its own:** from the deploy that carries it, a 31 or older job's answer, rows, record and stream carry the header too.
- `FunctionCors` is not changed. The change is under `src/Consultologist.Api/**`, so it deploys the Function App.

### 2. The previous-run picker at 32 (R713, R788, R789, R799)

**"A 32 run" is one test here: the job's `SchemaVersion` is 13 or more,** the member the picker already reads. By `plan-07`'s D1 that is the same set as spec version 32 or more, which is the test `plan-34`'s Api arm uses.

For such a run the picker lists a deliverable when its row is `released`, **or** its row is `blocked` and `RecordEvents32.IsReleased(log, row.Key)` holds. The second argument is the row's key (`deliverable.<id>`), which is what a `release` entry's `deliverable` member holds.

- **The log is asked only when the run has at least one `blocked` deliverable row.** A run below storage 13, and a 32 run with nothing blocked, is read as today with no request for a log.
- **A deliverable released by hand is listed in the same words as one released by its checks** (R788): its title, nothing more.
- **The label** is read through `Row31`'s accessor as `plan-30` leaves it, which answers `title` or `label`.
- **The chosen text comes from the row route,** as today. The row route does not test release; the page does, and the Api decides again at Start (`plan-34`), since Create sends a reference and not the text. So the picker never asks the row route for a row it does not list.
- **The log's own read has its own `try`,** apart from the job and rows reads.

| Case | What the picker does |
|---|---|
| A released row | lists it, as today |
| A blocked row with a release in the log | lists it, in the same words |
| A blocked row with no release | does not list it, and never fetches its text |
| The log's route answers 404, 401, 403 or 500, or cannot be reached | lists the released rows only, and under them the line "This run's log could not be read, so a deliverable released by hand is not listed." (R789). The log is asked again at the next expand of that run; the job and the rows are not |
| A sign-in that has ended (`AccessTokenNotAvailableException`) | redirects, as today |
| The job or the rows could not be read | the line "This run could not be read." in place of today's "This run lists no deliverables.", which is false there. Nothing is stored for the run, so the next expand reads again, as `RowText31` forgets a failed fetch |
| A run that truly lists nothing released | "This run lists no deliverables.", as today |
| The text was deleted by the sweep | the notice it shows today for a dropped text |
| Another account's run | cannot arise from the list, which is the account's own jobs; a 404 is the second or third row above |

- **Reading the log can schedule a send** (R799). `plan-34`'s read route calls `Releases.EnsureScheduledAsync`, so expanding a run whose release still owes an email schedules it again. That is R720's healing, ordered by the same account's release, and is accepted.
- **Reading the log brings each release's reason into the page's memory** (R709 gives it to the job's own account). The picker draws none of it and keeps only the answer of `IsReleased` for each blocked row.

### 3. The record check in the browser (R790, R801)

`RecordCheck31.Check` keeps its signature. It reads the record's own `packageSpecVersion` from the bytes it was given, which `recordHash` covers, and never from the job answer.

| The record's `packageSpecVersion` | What is checked |
|---|---|
| exactly 31 | as today, with 31's `CanonicalJson` and 31's `RecordReplay` |
| exactly 32 | the same lines, with `Consultologist.PackageFormat.V32.CanonicalJson` and `V32.Run.RecordReplay` |
| anything else, or absent | one line, `version`, neither true nor false: "This page cannot check a record of specVersion <n>." (or "…a record that does not say its specVersion."). No other line is printed, so nothing is green |
| bytes that do not parse | today's `deliverables` line, unchanged |

- **The seam a test can see:** `RecordCheck31.LibraryFor(int specVersion)` answers a `RecordLibrary(Func<string, string> HashText, RecordReplayVerify Verify)`, or `null` for a version that is not 31 or 32. A test asserts that the two delegates' declaring types are V32's for 32 and V31's for 31. So the test fails before the change, and fails if 32 is ever routed to 31's code, even while the two libraries are copies.
- **One more read of a 31 name:** `RecordView31.razor:268` reads `row["label"]` from the record's bytes for the "could not be checked" sentence. It reads `title`, then `label` (R671).

### 4. The notes and the two gates (R791, R800)

The words follow what the engine admits.

| Engine admits | Help's note | Time-zone card | Letter-details card |
|---|---|---|---|
| 31, not 32 | today's sentence | today's sentence | today's sentence |
| 31 and 32 | "This section applies only to consults run with a specVersion 31 or 32 workflow." | "Only specVersion 31 and 32 workflows use your time zone." | "Only specVersion 31 and 32 workflows use these details." |
| 32, not 31 | "This section applies only to consults run with a specVersion 32 workflow." | "Only specVersion 32 workflows use your time zone." | "Only specVersion 32 workflows use these details." |
| neither | the section is not drawn, as today | the card is not drawn, as today | the card is not drawn, as today |

- **Help's gate** (`Help.razor:180`) and **Profile's gate** (`Profile.razor:1656`, which also gates the signature hint at `:863`) become "admits 31 or admits 32".
- **Each card takes the admitted versions as a parameter whose default is "31 only",** so a test that renders a card alone reads today's sentence.
- **The letter-details card's preview stays at 31** until area 20 (R757). With an engine that admits 32 and not 31 the card is drawn with its preview as `plan-38` left it; area 20 changes it.

## Security and patient data

| Question | Answer |
|---|---|
| What does the browser hold of a run's text? | component state only, as today. Nothing new is stored, and the answers that carry a run are `no-store` (§ 1) |
| What can another account see? | nothing new: the picker lists the account's own jobs, and every route answers "not found" for another's (R714) |
| Can the picker give a text the account may not use? | it lists a blocked row only on a release in a log whose chain held; it never fetches an unlisted row; the Api decides again at Start |
| The log and a release's reason | the picker reads the log to decide and draws none of it. The reason reaches the page's memory, as it does on History (R709), and no screen of Create shows it |
| A read that acts | expanding a run can schedule a send that a recorded release still owes (R799, R720) |
| Text after the seven days | the picker shows its dropped notice; Verify prints "text deleted; hash kept" |
| A record of a version the page does not know | never a green line (R801) |
| A file on Create | not this plan's: such an input is not fillable there (R369) |

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | Area 19 adds no History line that R25 leaves to Milestone 41. A rerun's line and the Rerun button stay as they are. | R25, R796, R797 |
| D2 | The `…31` components and services keep their names and serve 32. | `plan-01`, D10; plans 30, 35 |
| D3 | `no-store` is set at the outermost exit of eight functions, by one helper, on every answer. | R794, R798 |
| D4 | The header is not set in `AccountAuthorizer` or `CreateJsonResponseAsync`, so no other route changes. | R794 names its answers |
| D5 | The picker decides from the rows and the log, with no new Api member. | R713; `plan-34`; `plan-35` |
| D6 | "A 32 run" is `SchemaVersion >= 13`. | `plan-07`, D1 |
| D7 | The log is asked only for a run with a blocked deliverable row. | judgement: fewer reads of a reason, fewer healing reads |
| D8 | A failed log read is tried again at the next expand; a failed job or rows read stores nothing. | R789; `RowText31`'s rule |
| D9 | The check reads the version from the record's bytes and checks exactly 31 and exactly 32. | R790, R801 |
| D10 | The notes' words and the two gates follow what the engine admits; today's words stand for 31 alone. | R791, R800 |
| D11 | Each sentence joins `plan-41`'s list in the task that adds it. | R760 |

## Owner actions (not tasks)

1. **After the dev deploy** (R771): the owner's agent, with a fictional account, releases the `release` package's blocked note in History, picks it as an input of a second run on Create, and presses Verify on both runs.
2. **The sitting on the sentences** (R760) includes this plan's nine drafts: the picker's two lines, the check's line in its two forms counted as one, and the six new forms of the three notes.
3. **The deploy that carries Task 1 reaches 31 and older jobs** (the header on the job, rows, record and stream answers). It is the owner's to time, as R741's changes are.

## Review Focus

1. **The picker offering a text the account may not use** → `ABlockedRow_WithNoRelease_IsNotListed_AndItsTextIsNeverFetched`; `ALogThatCannotBeRead_ListsOnlyReleasedRows_AndSaysSo` (one case each for 404, 401, 403, 500 and a thrown request); `NoReleaseReason_ReachesTheMarkup` (Task 2).
2. **A green tick on a record that was not checked** → `ARecordOfAnotherVersion_PrintsOneLine_AndIsNotOk` (33, 30, absent); `A32Record_IsCheckedBy32sLibrary`; `ATamperedText_FailsTheCheck_At32`; `ATamperedSubstitution_FailsTheReplay_At32` (Task 3).
3. **An answer that carries a run without the header, or two answers of one route that differ in it** → `EveryAnswerOfTheEightFunctions_IsNoStore`; `plan-33`'s byte-for-byte test, run again (Task 1).
4. **A 31 or older job drawn differently** → every existing Web test unchanged; `A31Run_AsksForNoLog_AndIsListedAsBefore`; `A31Record_IsCheckedBy31sLibrary`; `AnEngineAdmitting31Only_ShowsTodaysWords` for each note (Tasks 2, 3, 4).
5. **A note that names a version the engine does not admit, or a card that is never drawn** → `AnEngineAdmitting32Only_DrawsBothCards_AndTheHint`; `AnEngineAdmitting32Only_ShowsTheModelErrors`; the six wordings (Task 4).

---

### Task 1: `no-store` on the answers that carry a run

**Files:**
- Create: `src/Consultologist.Api/NoStore.cs` (beside `FunctionCors.cs`)
- Modify, shared: `src/Consultologist.Api/Jobs/ConsultGenerationTransport.cs` (`GetAsync` `:944-996` becomes a wrapper over its present body, moved unchanged to a private method; `GetEventsAsync` `:998` the same for its refusals; `CorsResultActionResult` `:2706`), `Jobs/ConsultGenerationRecordFunctions.cs`, `Jobs/ConsultGenerationRecordEventFunctions.cs`
- Modify, documents: `docs/WRAPPER.md` (lines 22 and 40, which quote `no-cache`); `docs/customizable-workflow/engine-v32.md` (the header, the eight functions, and that it reaches 31)
- Test: `tests/NoStoreTests.cs`

**Interfaces:**
- Produces:
  ```csharp
  public static class NoStore
  {
      public const string Value = "no-store";
      public static HttpResponseData Apply(HttpResponseData response);   // replaces any Cache-Control
      public static void Apply(HttpResponse response);
  }
  ```

- [ ] **Step 1:** Failing tests: `EveryAnswerOfTheEightFunctions_IsNoStore`, a theory with one row for each function and each answer the function can give (200, each refusal, the preflight), built as `RecordRoutesTests` and `plan-33`'s route tests build theirs; `TheStream_IsNoStore_AndNotNoCache`; `ARowsAnswerOfA31Job_IsNoStore`; `StartCancelRescheduleRerunAndLinks_AreAsBefore` (no `Cache-Control` appears on them); `TheAllowedRequestHeaders_AreUnchanged`.
- [ ] **Step 2:** Implement. Run the class, `V31FrozenTests`, `FunctionRegistrationTests`, `plan-33`'s and `plan-34`'s route tests, then the suite. Any existing test this turns is listed in the pull request; none is expected.
- [ ] **Step 3:** The two documents. Commit.

### Task 2: The picker lists a deliverable released by hand

**Files:**
- Modify: `src/Consultologist.Web/Shared/PreviousRunPicker.razor` (`:101-104` the failed read's line; `:189-223` the reads: the job and rows as today but storing nothing on a failure, then the log in its own `try` for `SchemaVersion >= 13` with a blocked row; the two conditions; one disabled menu item for the log's line)
- Modify: `docs/customizable-workflow/package-format-v32/sentence-review.md`, `sentence-review.json` (two drafts)
- Test: `tests/Consultologist.Web.Tests/PreviousRunPickerTests.cs`, `ConsultsPreviousRunTests.cs`; `tests/Consultologist.Web.E2E.Tests/Create32E2ETests.cs`, `Fixtures32.cs`

**Interfaces:**
- Consumes: `IAIEndpointService.GetJobRecordEventsAsync` (it returns the status of a refusal) and `RecordEvents32.IsReleased(IReadOnlyList<RecordEvent>, string)` (`plan-35`); `Row31`'s accessors through `RecordNames31` (`plan-30`).

- [ ] **Step 1:** Failing tests: Review Focus 1 and 4's first; `ABlockedRow_WithARelease_IsListed_InTheWordsOfAReleasedOne_AndItsTextIsLoaded`; `IsReleased_IsAskedWithTheRowsKey`; `A32Run_WithNothingBlocked_AsksForNoLog`; `AFailedLogRead_IsTriedAgainAtTheNextExpand_AndTheJobIsNot`; `AFailedJobRead_SaysTheRunCouldNotBeRead_AndIsReadAgain`; `ARunWithNothingReleased_StillSaysItListsNoDeliverables` (the existing test, unchanged); `ATitle_IsReadFromTitleOrLabel`; `TheLogsLine_SitsInsideTheSpanThatCancelsTheClick` (the wrapper's `blazor:onclick:preventdefault` attribute, pinned in markup as `AGENTS.md` says).
- [ ] **Step 2:** Implement; append the two drafts to `plan-41`'s list. Run the two classes and `SentenceReviewTests`, then the suite.
- [ ] **Step 3:** The browser test in `Create32E2ETests`: on `Fixtures32`'s `release` run with a release entry, open a second Create, expand the run, pick the note. It runs in Task 5. Commit.

### Task 3: The browser's record check uses the record's own library

**Files:**
- Modify: `src/Consultologist.Web/Services/Provenance/V31/RecordCheck31.cs` (`LibraryFor`; the version read after the parse at `:38-52`; the two calls at `:88` and `:101` through the library), `src/Consultologist.Web/Shared/History31/RecordView31.razor` (`:268`: `title`, then `label`)
- Modify: `sentence-review.md`, `sentence-review.json` (one draft, in its two forms)
- Test: `tests/Consultologist.Web.Tests/RecordCheck31Tests.cs`; `tests/Consultologist.Web.Tests/V31/History31DeliverablesTests.cs`

**Interfaces:**
- Produces:
  ```csharp
  public delegate bool RecordReplayVerify(string text, JsonArray substitutions, out string? fault);
  public sealed record RecordLibrary(Func<string, string> HashText, RecordReplayVerify Verify);
  public static RecordLibrary? LibraryFor(int specVersion);     // 31 and 32; null otherwise
  ```
  `Check(string?, byte[], IReadOnlyDictionary<string, string?>)` is unchanged in signature, and `RecordView31.razor:238` is not edited.

- [ ] **Step 1:** Failing tests: Review Focus 2; `A31Record_IsCheckedBy31sLibrary` and `A32Record_IsCheckedBy32sLibrary`, each on `LibraryFor`'s delegates' declaring types; `TheVersion_IsReadFromTheRecordsBytes` (a 32 record gives 32's lines whatever the job answer says); `ARecordThatDoesNotParse_PrintsTodaysLine`; `ACouldNotBeCheckedSentence_NamesTheTitle_OfAStorage13Row`. The 32 record is a storage 13 golden of V32 with its composed text held, so a `composedHash` line and a replay line are each asserted `true`.
- [ ] **Step 2:** Implement. **If a 32 deliverable row has no `substitutions` member, or 32's replay needs something the row does not hold, that is a block.** If V32's two classes are still byte-for-byte 31's, the builder says so in the pull request; the seam stays.
- [ ] **Step 3:** Append the draft. The suite. Commit.

### Task 4: The notes and the two gates

**Files:**
- Modify: `src/Consultologist.Web/Pages/Help.razor` (`:81`, `:89`, `:180`), `Pages/Profile.razor` (`:863`, `:890`, `:1282`, `:1656`: the gate, and the admitted versions passed to the two cards), `Shared/Profile/TimeZoneCard.razor` (`:16`, a parameter), `Shared/Profile/LetterDetailsCard.razor` (`:15`, a parameter)
- Create: `src/Consultologist.Web/Services/Workflow/AdmittedVersionsNote.cs` (the three sentences in their three forms, from two booleans)
- Modify: `sentence-review.md`, `sentence-review.json` (six drafts)
- Test: `tests/Consultologist.Web.Tests/HelpPageTests.cs`, `TimeZoneProfileTests.cs`, `LetterDetailsProfileTests.cs`, a new `AdmittedVersionsNoteTests.cs`; `tests/Consultologist.Web.E2E.Tests/Help32E2ETests.cs`, `Profile32E2ETests.cs`

**The three tests that pin today's words** (`HelpPageTests.cs:22`, `TimeZoneProfileTests.cs:64`, `LetterDetailsProfileTests.cs:69`) each run with 31 admitted and 32 not, so by R800 each stays green **unchanged**. One that fails is a **block**, not a test to turn.

- [ ] **Step 1:** Failing tests: Review Focus 4's third and 5; `AnEngineAdmittingNeither_DrawsNoSectionAndNoCard`; `ACardRenderedAlone_ReadsTodaysWords`; the nine cells of the wording table on `AdmittedVersionsNote`.
- [ ] **Step 2:** Implement; append the six drafts. The suite. Commit.

### Task 5: The browser run, the documents and the pull request

**Files:**
- Modify: `docs/customizable-workflow/engine-v32.md`, `docs/customizable-workflow/package-format-v32/index.md` (the picker at 32, with R799's healing read; what Verify checks and what it will not; the notes; what waits for Milestone 41: a rerun's line, R796; the Rerun button, R797)

- [ ] **Step 1:** Full build and suite; `.github/scripts/run-e2e.sh`, which runs the browser tests of Tasks 2 and 4. A browser test that fails for a reason outside this plan's change is a **block**, not a fix.
- [ ] **Step 2:** Write the two documents.
- [ ] **Step 3:** Open the pull request into `m40-build` with: the table of § 1 and that it reaches 31 (Owner action 3); the picker's case table and R799; the nine draft sentences; whether V32's replay and hashing are still copies of 31's; any existing test turned (none is expected); Owner actions.

---

## Verification

1. `dotnet build Consultologist.sln`; the suite without the browser tests; `.github/scripts/run-e2e.sh`: all green.
2. `git diff --stat` shows no file under `src/Consultologist.Api/V31/`, `src/Consultologist.PackageFormat/V31/` or a protected path; `V31FrozenTests` is green.
3. `git diff` of `tests/Consultologist.Web.Tests` shows no existing assertion changed.
4. `SentenceReviewTests` is green with the nine drafts in the index.
5. On dev, by the owner's agent (R771): Owner action 1; and one answer of each of the eight functions read for its header.

## Not verified while planning (the builder reports, and stops where noted)

- Anything of 32's code or of plans 01 to 41 as built: none exists. Every line number is 31's.
- Whether .NET's server-sent-events result writes its own `Cache-Control` over the one set before it runs. If it does, Task 1's stream test fails and that is a **block**.
- Whether the refusals of `GetConsultGenerationJobEvents` leave through one place a wrapper can reach.
- The exact shape `GetJobRecordEventsAsync` returns for a refusal, and `RecordEvent`'s members; `plan-35` names them and does not give the signatures.
- Whether `Row31`'s `Text("label")` answers `title` after `plan-30`, or the picker must ask for `title`.
- Whether a 32 deliverable row keeps `substitutions` and replays as 31's does after plans 27 to 29 (Task 3 blocks on it).
- Whether trimming keeps both replay libraries in the Web's bundle, and the bundle's growth.
- Any browser's cache behaviour.
- `Profile.razor`'s other cards were searched for "31" and not read in full.
- factoryctl's branch names.

## Names invented

`NoStore` and its two methods; `NoStoreTests`; `RecordLibrary`, `RecordReplayVerify`, `LibraryFor`; the check's line name `version`; `AdmittedVersionsNote` and the cards' parameter; every test name; the nine draft sentences; the branch `m40-area-19`. None is checked against factoryctl.

## Revisions (2026-12-27, after the owner's rulings and the independent review)

| Source | Change |
|---|---|
| R787 | Cut from the one draft; this is the first of two plans, with its own constraints, browser run, documents and pull request |
| R788, R789 | The picker's words for a hand-released deliverable; the line for a log that could not be read |
| R790, R801 | The check uses the record's own library; exactly 31 and exactly 32; the version from the record's bytes |
| R791, R800 | The notes here, in three forms; Profile's gate with Help's |
| R794, R798 | A task of its own: the header on eight functions, the stream and the zip among them |
| R796, R797 | A rerun's line and the Rerun button named as not this plan's |
| R799 | The healing read written in the picker's section and the security table |
| The check, finding 1 | Sentences appended in the task that adds each. The three pinned tests are named; by R800 they stay unchanged, and are not turned |
| The check, finding 3 | The table of where each answer is built; refusals and preflights too; `Api` in the stack and the commit subjects |
| The check, finding 4 | The row route does not test release, said; the log's own `try`; the cases 404, 401, 403, 500; the retry; one test of "a 32 run"; the key `IsReleased` takes; the false line after a failed read |
| The check, finding 5 | `Profile.razor:1656` and `Profile32E2ETests.cs` |
| The check, finding 7 | The fact about `plan-07` corrected; a seam a test can see; `RecordView31.razor:268` |
| The check, finding 11 | This plan's own browser run, documents and verification |
| The check, finding 13 | The storage test dropped; the control is Task 1's header |
| R803 to R806 | Ruled after the revision, as the plan already had them: Start, Cancel, Reschedule, Rerun and Links stay without `no-store`; the log is read only for a run with a blocked deliverable; "This run could not be read." shows for a run of any version; an unknown version prints one line and no hash line |
