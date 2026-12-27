# specVersion 32 the picker, the record check and the notes Implementation Plan (Milestone 40, area 19, first pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 19 in one plan. The owner ruled its eleven points (R787 to R797), and R787 cut the area into two pull requests; this is the first. An independent reviewer, who did not write the draft, then read it against the sources; its findings are applied, and the owner ruled the five points it raised (R798 to R802) and four the revision left (R803 to R806). A second independent reader, who wrote no plan and saw no earlier review, read this plan on 2026-12-27; its findings are applied, and the owner ruled its points (R865 to R868). The two sections *Revisions* at the end list what changed.

## Context

Area 19 is "Create and History at 32" (`milestone-size.md`, the areas table, row 19; slice 6, #1610). It is two pull requests (R787): this plan, and `plan-43-web-corpus-and-proof.md`.

The sources give the area a title and one carried item. What it holds follows from two rulings:

- **R25:** the History work in Milestone 40 is the smallest: the Release button, Copy, the log and the hashes. Everything else History could show waits for Milestone 41 and is in the downloaded record meanwhile (part 08 § 11).
- **`plan-01`, D10:** the Web's gates are `>= 31`, so a 32 package already opens read-only and Create draws its inputs.

Plans 01 to 38 each made the small Web change their own area needed. **This plan is what is left of behaviour:** the previous-run picker for a deliverable released by hand (R713), the browser's record check on the job's own library (R790, R801), the three notes that say 31 with the two gates behind them (R791, R800), and `Cache-Control: no-store` on the answers that carry a run (R794, R798, R866). The proof over every fixture is `plan-43`'s.

Its branch is written as `m40-area-19`, into `m40-build`; the name is not checked against factoryctl. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Not this plan's:** every History line R25 leaves to Milestone 41; a 32 rerun's verdict line (R796); a Rerun button that knows a file was dropped (R797); Create's widgets for a document or an image (R183, R369); Create's screen for a rerun (R159); the Editor; the Profile card's letter preview itself (area 20, R757); applying the ruled wordings (area 20, R760); renaming the `…31` components, which serve both versions; the corpus and the proof (`plan-43`).

**Goal:** a clinician can pick a deliverable of a 32 run that was released by hand as an input; the browser's Verify checks a 32 record with 32's own code and never shows green for a version it does not know; no note on Help or Profile names a version the engine does not admit; and no answer that carries a run may be stored by a cache.

**Architecture:** no new page and no new route. One Api task sets a header, **before any byte of an answer's body is written**, on the functions that answer a job, its rows, its record, its log, its zip and its stream. Three Web tasks change the picker, the record check and the notes, each behind the job's or the engine's own version. Every new sentence is a draft and joins `plan-41`'s list in the task that adds it.

**Tech Stack:** .NET 10 isolated Azure Functions; Blazor WebAssembly, Fluent UI, bUnit; Playwright browser tests (`.github/scripts/run-e2e.sh`, run and never edited). No new package.

**Spec:** `design-32/08-record-and-patient-data.md` §§ 9.3, 11, 13; `design-rulings.md` R25, R671, R692, R709, R713, R714, R720, R741, R757, R760, R787 to R806, R865, R866, R868; `plan-33-events-log-and-copy.md`; `plan-34-release.md` ("A released deliverable as a previous-run input"); `plan-35-release-and-log-screens.md`; `plan-41-sentence-list.md`.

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
| A run with **no** entry draws the loading skeleton, for as long as it has none | read, the same file, `:77-80` |
| The same sentence is drawn, rightly, for a run whose rows hold no released deliverable, and one test pins it | read, `:83-86`; `tests/Consultologist.Web.Tests/PreviousRunPickerTests.cs:123-131`, `AStorage12Run_WithNoReleasedDeliverable_SaysWhatA5To30RunSays` |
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
| The stream's class sets `Cache-Control: no-cache` and then runs .NET's server-sent-events result, which writes `no-cache,no-store` itself. So the stream's success answer holds `no-store` today | read, `ConsultGenerationTransport.cs:1072, 2694-2708`; the one string `no-cache,no-store` in the installed `Microsoft.AspNetCore.Http.Results.dll` 10.0.16 (R866). Not run on a host |
| The stream's refusals are action results returned after `FunctionCors.Apply(req, req.HttpContext.Response)`; its 403 is a `ForbidResult`, and the Api registers no authentication services | read, `ConsultGenerationTransport.cs:1013-1058`, `:1042`; searched, `src/Consultologist.Api` for `AddAuthentication` |
| The Api runs the ASP.NET Core integration, so an `HttpResponseData` is the request's own `HttpResponse` | read, `Api/Program.cs:12`; `Microsoft.Azure.Functions.Worker.Extensions.Http.AspNetCore` 2.0.2, which holds `AspNetCoreHttpResponseData` and `GetHttpContext` |
| The job, rows and record answers have written their body before the function's method returns | read, `ConsultGenerationTransport.cs:2071`; `Api/V31/RecordRoutes.cs:156`, `:266` |
| Every `no-store` in the Api today is set before the body is written | read, e.g. `Api/Jobs/AdminDrain.cs:200-201` |
| The sign-in refusals (401, 403) of the job, rows and record routes have no body | read, `Api/Auth/AccountAuthorizer.cs:71-84` |
| The records of two test helpers carry no `packageSpecVersion`: `RecordCheck31Tests.Document()` (12 of that class's 13 tests build on it) and `History31PageTests.SealedDocument()` (its Verify tests, `:565-666`) | read, `tests/Consultologist.Web.Tests/RecordCheck31Tests.cs:14-33`; `V31/History31PageTests.cs:523-543` |
| A third record with no version, inline, is in a test that downloads and does not press Verify | read, `V31/History31DeliverablesTests.cs:495-520` |
| The log, the copy, the zip and the release are answered from one shared shell over 32's code | read, `plan-33`, line 306; `plan-34`, line 284 |
| The Api allows three request headers across origins: `Content-Type`, `Authorization`, `Last-Event-ID` | read, `Api/FunctionCors.cs:89, 108` |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md`, `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen** in the format library and the Api (`tests/V31FrozenTests.cs`). No file under `src/Consultologist.Api/V31/` or `src/Consultologist.PackageFormat/V31/` changes.
- **The Web is not frozen, and a 31 job and a 5 to 30 job are drawn exactly as today,** with one named exception: the picker's line after a failed read (Task 2). Every existing Web test keeps its assertions. **Two test helpers are turned, and no other:** the fictional records of `RecordCheck31Tests.Document()` and `History31PageTests.SealedDocument()` gain `"packageSpecVersion": 31`, since a real record always carries it (R865; Task 3). A need to change any other existing test, or any existing assertion, is a **block**.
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

### 1. `Cache-Control: no-store` (R794, R798, R866)

Every answer of the functions below carries a `Cache-Control` that holds `no-store`: a success, a refusal (400, 401, 403, 404, 409, 500) and a preflight alike, so two answers of one route never differ in this header and `plan-33`'s `AnotherAccountsJob_AnswersAsAJobThatDoesNotExist_OnEveryRoute` holds as written.

**The header is set before the body.** On this host an answer is the request's own `HttpResponse`, and each of these answers has written its body by the time the function's method returns. A header set then is refused by the server once the response has started. So the header is set **at the function's entry, as its first statement, on the request's own response,** and every answer the function then builds carries it.

| Answer | Function | Where the first statement goes | Reaches |
|---|---|---|---|
| The job | `GetConsultGenerationJob` | `Jobs/ConsultGenerationTransport.cs`, `GetAsync`, shared: before its log line at `:951` | every version |
| The rows, the record | `GetConsultGenerationJobRows`, `GetConsultGenerationJobRecord` | `Jobs/ConsultGenerationRecordFunctions.cs`, `plan-01`'s shared shell: before it calls the V31 or V32 method. The frozen method is not edited; the answer it builds is the same response | 31 and 32 |
| The log, the copy, the zip, the release | `GetConsultGenerationJobRecordEvents`, `RecordConsultGenerationJobCopy`, `GetConsultGenerationJobRecordArchive`, `ReleaseConsultGenerationJobDeliverable` | `Jobs/ConsultGenerationRecordEventFunctions.cs`, the shared shell of plans 33 and 34: before it calls 32's method | 32 only |
| The stream | `GetConsultGenerationJobEvents` | `ConsultGenerationTransport.cs`, `GetEventsAsync`: before its log line at `:1007`, on `req.HttpContext.Response`. That covers its preflight and its refusals. Its success answer already holds `no-cache,no-store`, written by .NET's stream result, and is accepted as it is (R866). `CorsResultActionResult` is not edited | every version |

- **One helper,** `NoStore`, with two methods.
  - `NoStore.AtEntry(HttpRequestData req)` sets `Cache-Control: no-store` on `req.FunctionContext.GetHttpContext()?.Response`; `NoStore.AtEntry(HttpResponse response)` does the same for the stream's function. Neither does anything when there is no context, which is a test's fake request.
  - `NoStore.Ensure(HttpResponseData response)` is the last statement of each of the seven `HttpResponseData` functions. It adds the header **only when the answer does not already hold a `Cache-Control`**. On the host the answer always holds it, from the entry, so `Ensure` writes nothing after the body. In a unit test, whose fake request has no context, `Ensure` is what the test sees.
- **Never** inside `V31/`, never in `Auth/AccountAuthorizer.cs` (which every route in the Api shares), and never in the helper `CreateJsonResponseAsync` (which Start, Cancel, Reschedule, Rerun and Links share, and which stay without the header, R803). So this plan reaches exactly the eight functions above.
- **The proof on a real host is a step of Task 1,** since a fake answer cannot show a header refused after the body. **Where the host cannot be started on the builder's machine, the proof moves to the owner's agent on dev (R883),** read before anything else there, and the pull request says it was not run. If the host answers 500, or an answer lacks the header, that is a **block**.
- **The stream's 403.** It is a `ForbidResult`. The unit test asserts the header on `req.HttpContext.Response` as the function leaves it, and does not execute the result. What the host answers for it is read in the host proof and written in the pull request; this plan does not change it.
- **It is a shared change, named as R741 names its own:** from the deploy that carries it, a 31 or older job's answer, rows and record carry the header too, as do the stream's refusals.
- `FunctionCors` is not changed. The change is under `src/Consultologist.Api/**`, so it deploys the Function App.

### 2. The previous-run picker at 32 (R713, R788, R789, R799)

**"A 32 run" is one test here: the job's `SchemaVersion` is 13 or more,** the member the picker already reads. By `plan-07`'s D1 that is the same set as spec version 32 or more, which is the test `plan-34`'s Api arm uses.

For such a run the picker lists a deliverable when its row is `released`, **or** its row is `blocked` and `RecordEvents32.IsReleased(log, row.Key)` holds. The second argument is the row's key (`deliverable.<id>`), which is what a `release` entry's `deliverable` member holds.

- **The log is asked only when the run has at least one `blocked` deliverable row.** A run below storage 13, and a 32 run with nothing blocked, is read as today with no request for a log.
- **A deliverable released by hand is listed in the same words as one released by its checks** (R788): its title, nothing more.
- **The label** is read through `Row31`'s accessor as `plan-30` leaves it, which answers `title` or `label`.
- **The chosen text comes from the row route,** as today. The row route does not test release; the page does, and the Api decides again at Start (`plan-34`), since Create sends a reference and not the text. So the picker never asks the row route for a row it does not list.
- **The log's own read has its own `try`,** apart from the job and rows reads.
- **A log that was read is not read again** while the picker stays on the page (R868): its answer is stored with the run, as the job and the rows are (`:193`). A release made in History afterwards is listed when Create is opened again. No sentence says so; none exists for the job and the rows either.

| Case | What the picker does |
|---|---|
| A released row | lists it, as today |
| A blocked row with a release in the log | lists it, in the same words |
| A blocked row with no release | does not list it, and never fetches its text |
| The log's route answers 404, 401, 403 or 500, or cannot be reached | lists the released rows only, and under them the line "This run's log could not be read, so a deliverable released by hand is not listed." (R789). The log is asked again at the next expand of that run; the job and the rows are not |
| A sign-in that has ended (`AccessTokenNotAvailableException`) | redirects, as today |
| The job or the rows could not be read | the line "This run could not be read." in place of today's "This run lists no deliverables.", which is false there. The run gets **no** entry in `details`; its id is put in a new set, `failedRuns`, and the markup tests that set **before** the "no entry" test that draws the skeleton (`:77-80`). The next expand of the run takes it out of the set and reads again, with the skeleton shown while it reads, as `RowText31` forgets a failed fetch |
| A run that truly lists nothing released | "This run lists no deliverables.", as today |
| The text was deleted by the sweep | the notice it shows today for a dropped text |
| Another account's run | cannot arise from the list, which is the account's own jobs; a 404 is the second or third row above |

- **Reading the log can schedule a send** (R799). `plan-34`'s read route calls `Releases.EnsureScheduledAsync`, so expanding a run whose release still owes an email schedules it again. That is R720's healing, ordered by the same account's release, and is accepted.
- **Reading the log brings each release's reason into the page's memory** (R709 gives it to the job's own account). The picker draws none of it and keeps only the answer of `IsReleased` for each blocked row.

### 3. The record check in the browser (R790, R801, R806, R865)

`RecordCheck31.Check` keeps its public signature. It reads the record's own `packageSpecVersion` from the bytes it was given, which `recordHash` covers, and never from the job answer.

**The order of the steps is fixed here, since today's code adds the hash line before it parses (`:31-36`) and R806 withholds that line for a version the page does not know:**

1. Parse the bytes. **Bytes that do not parse, or whose root is not an object,** give today's two lines unchanged: the `recordHash` line and the false `deliverables` line. Never green.
2. Read `packageSpecVersion` at the root. It counts only when it is a JSON number that reads as an integer. A string (`"32"`), a number with a fraction or an exponent (`32.0`, `3.2e1`), `null` and an absent member all count as **absent**.
3. **Absent, or any integer but 31 and 32:** one line, `version`, neither true nor false, and nothing else: no `recordHash` line and no `deliverables` line. This is so even when the record also has no `deliverables` array. Nothing is green.
4. **Exactly 31 or exactly 32:** the `recordHash` line, then today's lines, with that version's library.

| The record's `packageSpecVersion` | What is checked |
|---|---|
| exactly 31 | as today, with 31's `CanonicalJson` and 31's `RecordReplay` |
| exactly 32 | the same lines, with `Consultologist.PackageFormat.V32.CanonicalJson` and `V32.Run.RecordReplay` |
| any other integer | one line, `version`: "This page cannot check a record of specVersion <n>." |
| absent, or not a JSON integer | one line, `version`: "This page cannot check a record that does not say its specVersion." |
| bytes that do not parse | today's two lines, unchanged |

- **The seam, and the proof that `Check` goes through it.** `RecordCheck31.LibraryFor(int specVersion)` answers a `RecordLibrary(Func<string, string> HashText, RecordReplayVerify Verify)`, or `null` for a version that is not 31 or 32. The public `Check` calls an **internal overload that takes a `Func<int, RecordLibrary?>`**, and passes `LibraryFor`. Two kinds of test hold it:
  - on `LibraryFor`: the two delegates' declaring types are V32's for 32 and V31's for 31;
  - on the overload, with a spy: a 32 record makes the spy be asked for 32 and no other version, and **every** `composedHash` line and `replay` line comes from the spy's two delegates (a spy whose `HashText` answers a fixed string makes the `composedHash` line false). So `Check` cannot still call 31's code at `:88` or `:101` while the tests pass, even while the two libraries are copies.
- **Existing tests whose records carry no version** (R865). Two helpers gain `"packageSpecVersion": 31`: `RecordCheck31Tests.Document()` and `History31PageTests.SealedDocument()`. No assertion of either class changes. They are listed as turned in the pull request, with the count of tests that build on each. `History31DeliverablesTests.cs:500`'s inline record is left: that test downloads and does not press Verify. If it or any other test turns out to reach `Check` with a record that has no version, the builder gives that fixture the member too and lists it; a changed assertion is a **block**.
- **One more read of a 31 name:** `RecordView31.razor:268` reads `row["label"]` from the record's bytes for the "could not be checked" sentence. `plan-30-record-names.md`'s Task 4 makes it read `title`, then `label` (R671), so there is no window between the two plans; this plan does not edit that line.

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
| A record of a version the page does not know, or that does not say its version | one line and no other, the hash line included; never green (R801, R806) |
| A file on Create | not this plan's: such an input is not fillable there (R369) |

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | Area 19 adds no History line that R25 leaves to Milestone 41. A rerun's line and the Rerun button stay as they are. | R25, R796, R797 |
| D2 | The `…31` components and services keep their names and serve 32. | `plan-01`, D10; plans 30, 35 |
| D3 | `no-store` is set as the first statement of eight functions, on the request's own response, before any body is written; a last statement adds it only where it is not already there. | R794, R798; the host's rule that headers close when the body starts |
| D3a | The stream's success answer keeps .NET's `no-cache,no-store`. | R866 |
| D4 | The header is not set in `AccountAuthorizer` or `CreateJsonResponseAsync`, so no other route changes. | R794 names its answers |
| D5 | The picker decides from the rows and the log, with no new Api member. | R713; `plan-34`; `plan-35` |
| D6 | "A 32 run" is `SchemaVersion >= 13`. | `plan-07`, D1 |
| D7 | The log is asked only for a run with a blocked deliverable row. | judgement: fewer reads of a reason, fewer healing reads |
| D8 | A failed log read is tried again at the next expand; a failed job or rows read stores nothing but the run's id in `failedRuns`. A log that was read is not read again until the picker is made anew. | R789, R868; `RowText31`'s rule |
| D9 | The check reads the version from the record's bytes and checks exactly 31 and exactly 32. Anything else, a version that is not a JSON integer among it, prints one line and no hash line. | R790, R801, R806 |
| D9a | Two test helpers' records are turned to say 31. | R865 |
| D10 | The notes' words and the two gates follow what the engine admits; today's words stand for 31 alone. | R791, R800 |
| D11 | Each sentence joins `plan-41`'s list in the task that adds it. | R760 |

## Owner actions (not tasks)

1. **After the dev deploy** (R771): the owner's agent, with a fictional account, releases the `release` package's blocked note in History, picks it as an input of a second run on Create, and presses Verify on both runs.
2. **The sitting on the sentences** (R760) includes this plan's nine drafts: the picker's two lines, the check's line in its two forms counted as one, and the six new forms of the three notes.
3. **The deploy that carries Task 1 reaches 31 and older jobs** (the header on the job, rows and record answers and on the stream's refusals). It is the owner's to time, as R741's changes are.

## Review Focus

1. **The picker offering a text the account may not use** → `ABlockedRow_WithNoRelease_IsNotListed_AndItsTextIsNeverFetched`; `ALogThatCannotBeRead_ListsOnlyReleasedRows_AndSaysSo` (one case each for 404, 401, 403, 500 and a thrown request); `NoReleaseReason_ReachesTheMarkup` (Task 2).
2. **A green tick on a record that was not checked** → `ARecordOfAnotherVersion_PrintsOneLine_AndIsNotOk` (33, 30, absent); `A32Record_IsCheckedBy32sLibrary`; `Check_AsksTheSeam_AndUsesOnlyWhatItAnswers`; `AVersionThatIsNotAJsonInteger_IsReadAsAbsent`; `ATamperedText_FailsTheCheck_At32`; `ATamperedSubstitution_FailsTheReplay_At32` (Task 3).
3. **An answer that carries a run without the header, or two answers of one route that differ in it** → `EveryAnswerOfTheEightFunctions_HoldsNoStore`; `plan-33`'s byte-for-byte test, run again; **the host proof of Task 1's Step 3**, which alone can show a header refused after the body (Task 1).
4. **A 31 or older job drawn differently** → every existing assertion unchanged (two helpers' records turned, R865); `A31Run_AsksForNoLog_AndIsListedAsBefore`; `A31Record_IsCheckedBy31sLibrary`; `AnEngineAdmitting31Only_ShowsTodaysWords` for each note (Tasks 2, 3, 4).
5. **A note that names a version the engine does not admit, or a card that is never drawn** → `AnEngineAdmitting32Only_DrawsBothCards_AndTheHint`; `AnEngineAdmitting32Only_ShowsTheModelErrors`; the six wordings (Task 4).

---

### Task 1: `no-store` on the answers that carry a run

**Files:**
- Create: `src/Consultologist.Api/NoStore.cs` (beside `FunctionCors.cs`)
- Modify, shared: `src/Consultologist.Api/Jobs/ConsultGenerationTransport.cs` (`GetAsync` `:945`: `NoStore.AtEntry(req)` as its first statement, and `NoStore.Ensure` on each answer it returns, by moving its present body unchanged to a private method; `GetEventsAsync` `:999`: `NoStore.AtEntry(req.HttpContext.Response)` as its first statement), `Jobs/ConsultGenerationRecordFunctions.cs`, `Jobs/ConsultGenerationRecordEventFunctions.cs` (the two statements in each of their six functions)
- Not modified: `CorsResultActionResult` (`:2694-2708`); anything under `V31/`; `Auth/AccountAuthorizer.cs`; `CreateJsonResponseAsync`
- Modify, documents: `docs/WRAPPER.md` (lines 22 and 40 quote `no-cache` for the stream; what the stream answers is `no-cache,no-store`, R866); `docs/customizable-workflow/engine-v32.md` (the header, the eight functions, and that it reaches 31)
- Test: `tests/NoStoreTests.cs`

**Interfaces:**
- Produces:
  ```csharp
  public static class NoStore
  {
      public const string Value = "no-store";
      public static void AtEntry(HttpRequestData req);          // the request's own response; nothing with no HttpContext
      public static void AtEntry(HttpResponse response);        // the stream's function
      public static HttpResponseData Ensure(HttpResponseData response);   // adds it only when no Cache-Control is there
  }
  ```

- [ ] **Step 1:** Failing tests:
  - `EveryAnswerOfTheEightFunctions_HoldsNoStore`, a theory with one row for each function and each answer the function can give (200, each refusal, the preflight), built as `RecordRoutesTests` and `plan-33`'s route tests build theirs. For the seven `HttpResponseData` functions it reads the returned answer's header; for the stream it reads `req.HttpContext.Response.Headers.CacheControl` on a `DefaultHttpContext` after each refusal, the 403 among them, without executing the result.
  - `TheStreamsAnswer_HoldsNoStore`: the returned result executed on a `DefaultHttpContext` with a stream of one event; the header **contains** `no-store`. It does not assert that `no-cache` is absent (R866). If the result cannot be executed without the host's services, this assertion moves to Step 3 and the pull request says so.
  - `AtEntry_SetsTheRequestsOwnResponse_BeforeAnyBody`, on a `DefaultHttpContext`; `AtEntry_WithNoContext_DoesNothing`; `Ensure_AddsNothing_WhenTheHeaderIsThere`.
  - `ARowsAnswerOfA31Job_HoldsNoStore`; `StartCancelRescheduleRerunAndLinks_AreAsBefore` (no `Cache-Control` appears on them, R803); `TheAllowedRequestHeaders_AreUnchanged`.
- [ ] **Step 2:** Implement. Run the class, `V31FrozenTests`, `FunctionRegistrationTests`, `plan-33`'s and `plan-34`'s route tests, then the suite. Any existing test this turns is listed in the pull request; none is expected.
- [ ] **Step 3: The proof on a real host.** Start the Api locally (`func start`, as `AGENTS.md` gives it) and, with no token, ask each of the eight functions for an answer that needs no sign-in: its preflight, its 401, and, where the route has one, the 400 for a blank job id, which has a body. Read each answer's status and `Cache-Control`. **A 500, or an answer without `no-store`, is a block.** A 200 with a body cannot be asked without a sign-in and a job: it is read on dev (Verification 5). If the host cannot be started on the builder's machine (it needs a storage emulator), the builder says so in the pull request, and Owner action 1 reads the eight headers before anything else. Write what the stream's 403 path answers, if it could be reached.
- [ ] **Step 4:** The two documents. Commit.

### Task 2: The picker lists a deliverable released by hand

**Files:**
- Modify: `src/Consultologist.Web/Shared/PreviousRunPicker.razor` (`:77-80` and `:101-104`: a `failedRuns` set tested before the skeleton's test, and the failed read's line; `:189-223` the reads: the job and rows as today but, on a failure, adding the run to `failedRuns` and storing no entry; an expand of a run in `failedRuns` removes it and reads again; then the log in its own `try` for `SchemaVersion >= 13` with a blocked row, its answer stored with the run; the two conditions; one disabled menu item for the log's line)
- Modify: `docs/customizable-workflow/package-format-v32/sentence-review.md`, `sentence-review.json` (two drafts)
- Test: `tests/Consultologist.Web.Tests/PreviousRunPickerTests.cs`, `ConsultsPreviousRunTests.cs`; `tests/Consultologist.Web.E2E.Tests/Create32E2ETests.cs`, `Fixtures32.cs`

**Interfaces:**
- Consumes: `IAIEndpointService.GetJobRecordEventsAsync` (it returns the status of a refusal) and `RecordEvents32.IsReleased(IReadOnlyList<RecordEvent>, string)` (`plan-35`); `Row31`'s accessors through `RecordNames31` (`plan-30`).

- [ ] **Step 1:** Failing tests: Review Focus 1 and 4's first; `ABlockedRow_WithARelease_IsListed_InTheWordsOfAReleasedOne_AndItsTextIsLoaded`; `IsReleased_IsAskedWithTheRowsKey`; `A32Run_WithNothingBlocked_AsksForNoLog`; `AFailedLogRead_IsTriedAgainAtTheNextExpand_AndTheJobIsNot`; `AFailedJobRead_SaysTheRunCouldNotBeRead_AndIsReadAgain` (it also asserts that no skeleton is left on screen after the failure); `ALogThatWasRead_IsNotAskedAgain_WhileThePickerStays` (R868); `AStorage12Run_WithNoReleasedDeliverable_SaysWhatA5To30RunSays` (the existing test at `PreviousRunPickerTests.cs:124`, unchanged, run again); `ATitle_IsReadFromTitleOrLabel`; `TheLogsLine_SitsInsideTheSpanThatCancelsTheClick` (the wrapper's `blazor:onclick:preventdefault` attribute, pinned in markup as `AGENTS.md` says).
- [ ] **Step 2:** Implement; append the two drafts to `plan-41`'s list. Run the two classes and `SentenceReviewTests`, then the suite.
- [ ] **Step 3:** The browser test in `Create32E2ETests`: on `Fixtures32`'s `release` run with a release entry, open a second Create, expand the run, pick the note. It runs in Task 5. Commit.

### Task 3: The browser's record check uses the record's own library

**Files:**
- Modify: `src/Consultologist.Web/Services/Provenance/V31/RecordCheck31.cs` (`LibraryFor`; the internal overload; the steps in the order of § 3, so the parse and the version come before the hash line of `:31-36`; the two calls at `:88` and `:101` through the library)
- Modify: `sentence-review.md`, `sentence-review.json` (one draft, in its two forms)
- Test: `tests/Consultologist.Web.Tests/RecordCheck31Tests.cs`; `tests/Consultologist.Web.Tests/V31/History31DeliverablesTests.cs`
- **Earlier tests this task turns** (R865), by their fixture only: `RecordCheck31Tests.Document()` (`:14-33`; 12 of the class's 13 tests build on it) and `History31PageTests.SealedDocument()` (`V31/History31PageTests.cs:523-543`; the Verify tests at `:565-666`) each gain `["packageSpecVersion"] = 31`. No assertion changes.

**Interfaces:**
- Produces:
  ```csharp
  public delegate bool RecordReplayVerify(string text, JsonArray substitutions, out string? fault);
  public sealed record RecordLibrary(Func<string, string> HashText, RecordReplayVerify Verify);
  public static RecordLibrary? LibraryFor(int specVersion);     // 31 and 32; null otherwise
  internal static RecordCheckResult Check(string? recordHash, byte[] recordBytes,
      IReadOnlyDictionary<string, string?> composedTexts, Func<int, RecordLibrary?> libraryFor);
  ```
  `Check(string?, byte[], IReadOnlyDictionary<string, string?>)` is unchanged in signature and calls the overload with `LibraryFor`; `RecordView31.razor:238` is not edited. If the Web grants its tests no `InternalsVisibleTo`, the overload is public and the pull request says so.

- [ ] **Step 1:** Turn the two helpers, and run both classes: **with today's code they stay green**, which shows the member alone changes nothing.
- [ ] **Step 2:** Failing tests: Review Focus 2; `A31Record_IsCheckedBy31sLibrary` and `A32Record_IsCheckedBy32sLibrary`, each on `LibraryFor`'s delegates' declaring types; `Check_AsksTheSeam_AndUsesOnlyWhatItAnswers` (the spy of § 3, on a 31 record and on a 32 record); `ARecordOfAnotherVersion_PrintsOneLine_AndIsNotOk` (33, 30, absent; the one line is `version`, and no `recordHash` line is there); `AVersionThatIsNotAJsonInteger_IsReadAsAbsent` (`"32"`, `32.0`, `null`); `ARecordWithNoVersionAndNoDeliverables_PrintsTheVersionLineOnly`; `TheVersion_IsReadFromTheRecordsBytes` (a 32 record gives 32's lines whatever the job answer says); `ARecordThatDoesNotParse_PrintsTodaysLines`; `ACouldNotBeCheckedSentence_NamesTheTitle_OfAStorage13Row`. The 32 record is a storage 13 golden of V32 with its composed text held, so a `composedHash` line and a replay line are each asserted `true`.
- [ ] **Step 3:** Implement. **If a 32 deliverable row has no `substitutions` member, or 32's replay needs something the row does not hold, that is a block.** If V32's two classes are still byte-for-byte 31's, the builder says so in the pull request; the seam and its spy test stay.
- [ ] **Step 4:** Append the draft. The suite. Commit.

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
- [ ] **Step 3:** Open the pull request into `m40-build` with: the table of § 1 and that it reaches 31 (Owner action 3); the picker's case table and R799; the nine draft sentences; whether V32's replay and hashing are still copies of 31's; the host proof's eight answers, and what the stream's 403 path answered; the two test helpers turned under R865, with the count of tests on each, and any other fixture given the member; Owner actions.

---

## Verification

1. `dotnet build Consultologist.sln`; the suite without the browser tests; `.github/scripts/run-e2e.sh`: all green.
2. `git diff --stat` shows no file under `src/Consultologist.Api/V31/`, `src/Consultologist.PackageFormat/V31/` or a protected path; `V31FrozenTests` is green.
3. `git diff` of `tests/Consultologist.Web.Tests` shows no existing assertion changed; the only existing lines changed are the two helpers' records (R865).
4. `SentenceReviewTests` is green with the nine drafts in the index.
5. On dev, by the owner's agent (R771): Owner action 1; and one answer **with a body** of each of the eight functions read for its status and its header, which is the part of Task 1's proof a local host cannot give.

## Not verified while planning (the builder reports, and stops where noted)

- Anything of 32's code or of plans 01 to 41 as built: none exists. Every line number is 31's.
- **That a header set after the body is refused on this host,** and that `req.CreateResponse()` answers the request's own response, so a header set at entry is on it. Both are read from the host's design and the extension's names, not run. Task 1's Step 3 is the proof, and it blocks.
- That .NET's server-sent-events result writes `no-cache,no-store`: read as a string in the installed library, not run.
- What the host answers for the stream's `ForbidResult` with no authentication services registered. Not run; Task 1's Step 3 reads it if it can be reached.
- Whether the Functions host starts on the builder's machine without a storage emulator.
- Whether any existing test beyond the two helpers reaches `Check` with a record that has no version.
- The exact shape `GetJobRecordEventsAsync` returns for a refusal, and `RecordEvent`'s members; `plan-35` names them and does not give the signatures.
- Whether `Row31`'s `Text("label")` answers `title` after `plan-30`, or the picker must ask for `title`.
- Whether a 32 deliverable row keeps `substitutions` and replays as 31's does after plans 27 to 29 (Task 3 blocks on it).
- Whether trimming keeps both replay libraries in the Web's bundle, and the bundle's growth.
- Any browser's cache behaviour.
- `Profile.razor`'s other cards were searched for "31" and not read in full.
- factoryctl's branch names.

## Names invented

`NoStore` and its methods `AtEntry` and `Ensure`; `NoStoreTests`; `RecordLibrary`, `RecordReplayVerify`, `LibraryFor`, the internal overload of `Check`; the picker's `failedRuns`; the check's line name `version`; `AdmittedVersionsNote` and the cards' parameter; every test name; the nine draft sentences; the branch `m40-area-19`. None is checked against factoryctl.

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

## Revisions (2026-12-27, after the second independent read)

| Source | Change |
|---|---|
| The second read, finding 1 | The header is set at each function's entry, on the request's own response, before any body; `Ensure` at the exit adds it only where it is absent; a proof on a real host is a step of Task 1, and blocks |
| The second read, finding 2; R865 | Two test helpers' records gain `packageSpecVersion` 31 and are listed as turned; the "no existing test turns" line corrected |
| The second read, finding 3; R866 | The stream's `no-cache,no-store` accepted; the test asserts that the header contains `no-store`; "replaces `no-cache`" and the edit of `CorsResultActionResult` removed |
| The second read, finding 4 | `Check` gets an internal overload that takes the library, tested with a spy |
| The second read, finding 7 | The picker's failed state defined (`failedRuns`, tested before the skeleton); the existing test's real name |
| The second read, finding 8 | The stream's 403 is a `ForbidResult`: the unit test reads the header the function leaves; the host proof reads what the host answers |
| The second read, finding 9; R868 | A log that was read is not read again while the picker stays; no new sentence |
| The second read, finding 10 | The order of the check's steps; a version that is not a JSON integer is absent; no version and no deliverables gives the `version` line only |
| The second read, finding 12 | The header note and the Spec line name R803 to R806 and R865, R866, R868 |
| Cross-plan, after the second read | The `RecordView31.razor:268` edit is `plan-30`'s Task 4; this plan keeps the fact and no longer lists the file |
| R883 | The host proof moves to the owner's agent on dev when the builder's machine cannot start the host |
