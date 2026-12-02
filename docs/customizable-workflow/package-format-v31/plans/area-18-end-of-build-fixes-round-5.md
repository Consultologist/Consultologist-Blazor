# Area 18: end-of-build fixes, round 5 (specVersion 31) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build the owner's six rulings on #1570: Help and Profile show and name what applies only to specVersion 31; the Time zone and Letter details cards survive a sign-in that has ended; 5–30 diagrams are drawn in the browser tests; the job check sees 31 jobs and never passes on a partial read; the pins the bulk publish moves can be restored; the design's release steps say what was built.

**Architecture:** Seven tasks, one per ruling, with ruling 5 split into the engine's side (a conditional pin write and the operator route `Admin/RestorePin`) and the operator's side (the bulk publish saves pins first; a restore tool). Tasks 1 and 2 are the Web pages; Task 3 is browser tests only (a fault it finds is fixed in the same task); Task 4 is a shell script, its offline tests and its runbook; Task 7 is the design's text. Each task is independently testable and is built in this order.

**Tech Stack:** C# / .NET 10, Blazor WebAssembly, Azure Functions (isolated) with Durable Functions, Azure Tables; xUnit + NSubstitute (`tests/Consultologist.Api.Tests.csproj`), bUnit (`tests/Consultologist.Web.Tests`), Playwright (`tests/Consultologist.Web.E2E.Tests`); bash + python3 (`scripts/show-active-jobs.sh`); Mermaid 12.3.0 with ELK.

**Spec:** the rulings are **the body of [#1570](https://github.com/Consultologist/Consultologist-Blazor/issues/1570)** (`gh api repos/Consultologist/Consultologist-Blazor/issues/1570 --jq .body`); read your task's ruling there, in full, before you start. The design's parts are in `docs/customizable-workflow/package-format-v31/` (`D` below). Read `AGENTS.md` first.

**Not this area's:** the issue's own *Not this area* list: turning 31 on (#1571); the content repositories and this branch's submodule pins; any Azure, Foundry or live-registry change, deployment or model call; the older CodeQL alerts; the Copilot and Zoom apps.

## Global Constraints

- **Worktree only:** `~/Projects/worktrees/m39-area-18` on `m39-area-18`; run `git submodule update --init` if `external/` is empty. No content repo is touched; no pin under `external/` moves.
- **Never edit** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md` or `BUILD-RUNBOOK.md`. A shell command that names one of those paths and holds a `>` is refused by the guard: write files with the file tool. Never force-push; a pushed commit is never amended.
- **This repository is public.** The plan, commits, comments, tests' names and docs describe only what specVersion 31 and this area's changes do, in the present tense. The Help text is never compared with how 5–30 jobs handle model errors: say only that the section applies to 31 workflows.
- **31 stays off in production:** `WorkflowPackageValidator.AcceptedSpecVersions`, `WorkflowPackageStore.SupportedSpecVersions`, `SpecVersionAdmission` and the Editor's `NewestSpecVersion` do not change.
- **How 5–30 jobs run does not change.** No existing 5–30 test expectation changes. A fix that would change a stored diagram, a published package's files or a 31 golden: stop and report.
- **Fictional only:** Margaret Okafor, Dr A. Sample, Sample Oncology Clinic; invented clinical text; invented account and storage names (`tests/PublicByDesignTests.cs` scans `scripts/` and tests for private names).
- **Never show or log an exception's text,** except the Api's existing 400 sentence on a settings save. No package text, signature or closing is written to any operator file.
- **No new CodeQL alert:** no user-supplied text in a log line; operator-supplied path segments are checked before they reach a path or a URL.
- **No new numbered sentence.** The content repos hold the sentence contract and are closed to this area: operator-tool outcomes and page copy here are plain text. If a repo check demands a contract row for one, stop and report.
- **Commits:** small, by concern: `Web (#1570): …`, `Api (#1570): …`, `PackageFormat (#1570): …`, `Scripts (#1570): …`, `Tests (#1570): …`, `Docs (#1570): …`. Every message ends with exactly `Co-Authored-By: Claude <noreply@anthropic.com>`. Push after each task.
- **Tests:** library and Api: `dotnet test tests/Consultologist.Api.Tests.csproj --filter "FullyQualifiedName~<Class>"`; Web: `dotnet test tests/Consultologist.Web.Tests --filter "FullyQualifiedName~<Class>"`; browser: `.github/scripts/run-e2e.sh` (read its output directly or through `| tail`; never redirect it with `>`). Each task ends with `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` green; Tasks 1 and 3 also with the browser suite green.
- **Each task ticks its own checkboxes in this file** in its last commit, and adds a line to *Recorded in the build* for any choice it took that this plan does not state.
- **A task that cannot be built as written** (the code and the ruling disagree, a ruling's stop-and-report holds) stops and reports to the controller with the evidence; it does not invent another form.
- **Subagents are dispatched in the foreground** (an unattended session ends with the controller's turn).

## Decisions this plan takes

Each goes in the PR body under *Decisions made during build*.

| # | Ruling | Choice |
|---|---|---|
| D1 | 1 | The three notes' copy. Help, the first paragraph of the section, before its introduction: *"This section applies only to consults run with a specVersion 31 workflow."* Time zone card: *"Only specVersion 31 workflows use your time zone."* Letter details card: *"Only specVersion 31 workflows use these details."* Each is a `<p class="applies-31-note">`. |
| D2 | 1 | The gate is `EngineView.Admits(31)` from `IWorkflowEndpointService.GetEngineAsync()`, which answers `null` when the engine can't be read: `null` hides all three. Help asks once, when it loads. A hidden card is not rendered at all, so it reads and writes no setting. |
| D3 | 1 | Help scrolls itself: once the section is on the page, and on every later location change to `/help`, it scrolls to the element the fragment names (`consultologistScrollToId`, a new `wwwroot/js/fragment-scroll.js`). Only a fragment matching `^[A-Za-z0-9_-]+$` is passed. |
| D4 | 2 | A sign-in that ends while **loading** redirects (`exception.Redirect()`), as Profile's loaders do. While **saving**, the card keeps the exception, shows the ruling's sentence as an error and a **Sign in again** button (`.time-zone-sign-in`, `.letter-details-sign-in`) that calls `Redirect()` when clicked. |
| D5 | 2 | A 403 while loading is told apart by `HttpRequestException.StatusCode`: `AccountEndpointService.GetSettingAsync` now carries the answer's status in the exception it throws (its message is unchanged). The card then shows its heading and its note only: no warning, no state, no inputs, no Save. |
| D6 | 3 | Package diagrams are drawn by `WorkflowDagDiagram.Generate` in the test and rendered by the app's own `consultologistMermaid.render` in the page, under the production policy; run diagrams are drawn by the app itself (`RunDagDiagram.Build`) from a stubbed job on History, under the production policy. The Editor's Graph pane is not driven. |
| D7 | 4 | The script reads each table a page at a time (`--num-results 1000`, following `nextMarker` with `--marker`) and fails (exit 1, no verdict) on a query that fails, output that is not the expected JSON, or a row missing a column it reads. |
| D8 | 4 | Parked jobs are read as blobs under `drain/parked/` when `TEXT_ACCOUNT` is set (`az storage blob list --auth-mode login`, containers `PARKED_CONTAINERS`, default `personal-job-outputs org-job-outputs`). Unset, or the listing fails: *"Parked jobs: not checked. Ask the engine: GET Admin/Drain."* An index row at *Waiting for an update to finish* with no orchestration is also listed as parked. |
| D9 | 4 | Three last lines: `Safe to release`; `Wait: N job(s) running or due`; `No job is running, but N job(s) are parked by a drain: Resume before a release that uses the hold`. Exit codes stay: 0 for a verdict, 1 for a read that failed, 2 for usage. |
| D10 | 4 | The script's tests run it as a process (`bash`, with a fake `az` first on `PATH`), in `tests/Consultologist.Api.Tests.csproj`. They fail loudly where `bash` or `python3` is missing. |
| D11 | 5 | The saved file is `<operator folder>/pins-before-publish.json`: `{ "engine", "entries": [ { "owner", "name", "pin", "resolved", "latest", "time" } ] }`, `pin` the raw setting or `null`. Only a `--publish` run writes it; a dry run reads it and writes nothing. It is written whole, before the first publish is sent, by the record's own temporary-file-then-move. |
| D12 | 5 | The engine's list (`GET Admin/MigratePackage`) gains `pin` and `latest` on each row; `version` stays the exact version the pin resolves to. A row without them (an engine that does not send them) stops a `--publish` run before anything is sent. |
| D13 | 5 | The restore is the operator route `POST Admin/RestorePin`, one account a call, behind the operator check alone (`AdminDrain.OperatorRefusalAsync`); the tool is `scripts/restore-pins-v31.cs` over `RestorePinsScript`, `<operator folder> --engine <url> [--write]`, its results in `restore-pins-record.json`. |
| D14 | 5 | The conditional write is the Azure Table's own: the pin is read with its ETag and replaced with `If-Match`; a 412 (or the row gone) is the outcome `changed`, nothing written. |
| D15 | 5 | The 31 version a pin must still hold is the bulk-publish record's `newVersion` of that package's `published` row. A package with no such row (an `unknown` row, a `not migrated` row) is reported and not sent. |
| D16 | 6 | The issue's "part 10 § 5, the agent steps" are the `consultologist-agents` steps of part 10 § 1.6 (index step 1); § 5 itself lists no agent step. § 1.6 is corrected, and § 5 where it conflicts. |

## Review Focus

1. **A fragment naming an element outside the gated section, or no element** (`/help#nothing`): the page loads and stays where it is, with no error. *(Task 1's bUnit test `AFragmentNamingNothing_DoesNothing`.)*
2. **Save clicked twice, or the sign-in ending on a delete** (the field cleared): the text stays and nothing redirects. *(Task 2's tests run the sign-in end on `DeleteSettingAsync` too.)*
3. **A `Scheduled` index row with no wake time, or one that does not parse:** it counts as due, never as sleeping through. *(Task 4's `AScheduledJobWithNoWakeTime_Holds`.)*
4. **A saved-pins file edited by hand into something that is not the shape, or holding two entries for one package:** the publish run and the restore both refuse before sending. *(Tasks 5–6: `ASavedFileThatDoesNotRead_StopsTheRun`, `TwoEntriesForOnePackage_AreRefused`.)*
5. **A restore asked to write a `to` that is `latest`, a 31 version, another account's package, or a version that does not exist:** refused with nothing written. *(Task 5's theory `ARestoreThatIsNotAnExact5To30VersionOfTheAccountsPackage_IsRefused`.)*

---

### Task 1: Help and Profile say what applies only to 31 (ruling 1)

**Files:**
- Modify: `src/Consultologist.Web/Pages/Help.razor`, `src/Consultologist.Web/Pages/Profile.razor` (the card at ~l.890 and the one at ~l.1279), `src/Consultologist.Web/Shared/Profile/TimeZoneCard.razor`, `src/Consultologist.Web/Shared/Profile/LetterDetailsCard.razor`, `src/Consultologist.Web/wwwroot/index.html`
- Create: `src/Consultologist.Web/wwwroot/js/fragment-scroll.js`
- Test: `tests/Consultologist.Web.Tests/HelpPageTests.cs`, `TimeZoneProfileTests.cs`, `LetterDetailsProfileTests.cs`, `ProfileSectioningTests.cs`; `tests/Consultologist.Web.E2E.Tests/ApiMock.cs`, new `Help31E2ETests.cs`

**Interfaces:**
- Consumes: `IWorkflowEndpointService.GetEngineAsync() : Task<EngineView?>`, `EngineView.Admits(int)`.
- Produces: `window.consultologistScrollToId(id) : boolean`; `Api31.Engine` (string? body of `GET Public/Engine`; `null` leaves the request aborted); CSS class `applies-31-note`. Profile keeps the field `previews31`; both cards render only inside `@if (previews31)`.

- [x] **Step 1: bUnit tests, failing.** Existing Help, time-zone and letter-details tests that need the section or a card now stub the engine as admitting 31 (`new EngineView("abc", null, null, PreviewSpecVersions: [31])`); update `ProfileSectioningTests` to the order with and without 31. New tests:
  - `HelpPageTests`: `WithoutTheEngine_TheModelErrorsSectionIsAbsent` (default `null` engine: no `#model-errors`, no `[id^=model-error-]`); `With31Admitted_TheSectionShows_AndItsNoteComesBeforeItsIntroduction` (the first `p` of `#model-errors` has class `applies-31-note` and text D1; 31 in `AcceptedSpecVersions` shows it too); `AFragment_IsScrolledTo_OnceTheSectionShows` (navigate to `help#model-error-timeout`, complete the engine task after the first render, assert one `consultologistScrollToId` invocation with `model-error-timeout`); `ALaterFragment_IsScrolledTo` (a `LocationChanged` to `help#model-errors` invokes it again); `AFragmentNamingNothing_DoesNothing` (`help#x%20y` invokes nothing and throws nothing).
  - `TimeZoneProfileTests` / `LetterDetailsProfileTests`: `Without31Admitted_TheCardIsAbsent_AndNoSettingIsReadOrWritten` (no `.time-zone-card` / `.letter-details-card`; `AccountService.DidNotReceive()` for `GetSettingAsync`, `SaveSettingAsync`, `DeleteSettingAsync` on the card's keys); `With31Admitted_TheCardSaysItAppliesOnlyTo31` (`.applies-31-note` text D1).
- [x] **Step 2: Run them; they fail.**
- [x] **Step 3: Implement.** Help: inject `IWorkflowEndpointService`, `NavigationManager`, `IJSRuntime`; `admits31` set in `OnInitializedAsync`; the section inside `@if (admits31)`; scroll in `OnAfterRenderAsync` when a scroll is pending, and subscribe to `LocationChanged` (dispose it); swallow `JSException`/`JSDisconnectedException`. `fragment-scroll.js`: `window.consultologistScrollToId = id => { const e = document.getElementById(id); if (!e) return false; e.scrollIntoView(); return true; };`, loaded from `index.html` beside the other scripts (and added wherever those scripts are listed for the app's update/offline cache, if they are). Profile: wrap both cards in `@if (previews31)`. Each card: its note under its heading.
- [x] **Step 4: bUnit green.**
- [x] **Step 5: Browser test, `Help31E2ETests`** (collection `browser`). `ApiMock.Install31Async` answers `**/Public/Engine` from `Api31.Engine` when it is set. Tests: `AFirstLoadAtAModelErrorsLink_ScrollsToItsSection` (viewport 1280×600, `Engine` admitting 31 by preview, `GotoAsync("/help#model-error-cut-off")`, `Expect(#model-error-cut-off).ToBeInViewportAsync()`); `TheLinkFromA31Job_ScrollsToItsSection` (a History record whose node row carries a model failure of kind `timeout`, built beside `Fixtures31`; click `a.model-failure-help`; URL ends `/help#model-error-timeout`; that element is in the viewport); `WithoutTheEngine_TheSectionIsAbsent` (`Engine` null: `#model-errors` has count 0 after the page's `h1` shows).
- [x] **Step 6: Full suites** (solution filter, then `.github/scripts/run-e2e.sh`). Green.
- [x] **Step 7: Commit** (`Tests (#1570)`, `Web (#1570)`), tick, push.

### Task 2: the two cards and a sign-in that has ended (ruling 2)

**Files:**
- Modify: `src/Consultologist.Web/Shared/Profile/TimeZoneCard.razor`, `LetterDetailsCard.razor`, `src/Consultologist.Web/Services/Accounts/AccountEndpointService.cs` (`GetSettingAsync` only)
- Test: `tests/Consultologist.Web.Tests/TimeZoneProfileTests.cs`, `LetterDetailsProfileTests.cs` (a shared helper `SignInEnded(NavigationManager)` beside them, built as `V31/ConsultsStartChecks31Tests.cs:468–493` builds its exception), `EndpointUrlTests.cs` or the service's own tests for the status

**Interfaces:**
- Consumes: Task 1's gate (tests stub the engine as admitting 31).
- Produces: `GetSettingAsync` throws `HttpRequestException(message, null, response.StatusCode)` on a non-success answer other than 404.

Exact copy: `SignInEndedMessage = "Your sign-in has ended, so your changes may not all be saved. Copy anything you want to keep, then sign in again."`; button text `Sign in again`.

- [x] **Step 1: Tests, failing, each in both cards** (the redirect is read from bUnit's `NavigationManager` history: an entry to `authentication/login`):
  - `ASignInThatEndsWhileLoading_Redirects`.
  - `ASignInThatEndsWhileSaving_KeepsTheText_SaysSo_AndRedirectsOnlyOnTheClick`: type, Save with `SaveSettingAsync` throwing `SignInEnded`; the input still holds the typed text; the message is `SignInEndedMessage`; no login entry in the history; click the button; one login entry.
  - `ASignInThatEndsOnADelete_KeepsTheCard` (the field cleared, `DeleteSettingAsync` throws).
  - Letter details only: `ASignInThatEndsBeforeAnyField_…` (first write throws: no field saved, all three inputs keep their text) and `ASignInThatEndsBetweenTwoFields_…` (credentials saved, organisation throws: `.letter-credentials-state` shows the new value, the organisation and closing inputs keep their text, the closing was not sent).
  - `AnyOtherFailureWhileLoading_ShowsTheLoadMessage` and `…WhileSaving_ShowsTheSaveMessage` (throw `InvalidOperationException("secret-text")`: the card's existing message shows, the markup does not contain `secret-text`, and the render does not throw).
  - `ACancelledRequest_IsNotReported` (`OperationCanceledException` on load and on save: no message).
  - `AForbiddenLoad_ShowsNoWarning_AndOffersNoEditing` (`HttpRequestException("x", null, HttpStatusCode.Forbidden)`: no message element, no select/inputs, no Save, no Sign in again).
  - `TheApis400Sentence_StillShows` stays green.
  - Service: `GetSettingAsync` on a 403 answer throws with `StatusCode == Forbidden`.
- [x] **Step 2: Run; fail.**
- [x] **Step 3: Implement** per D4, D5. Catch order in each handler: `AccessTokenNotAvailableException`, `OperationCanceledException`, the 400 filter (save only), the 403 filter (load only), then `Exception`. No `ILogger` call takes an exception or its message.
- [x] **Step 4: Green; solution filter green.**
- [x] **Step 5: Commit, tick, push.**

### Task 3: 5–30 diagrams in the browser (ruling 3)

**Files:**
- Create: `tests/Consultologist.Web.E2E.Tests/Diagrams530E2ETests.cs`, `tests/Consultologist.Web.E2E.Tests/Fixtures530.cs` (manifests and job bodies, fictional), `ProductionPolicy.cs` (the policy reader and `OpenUnderPolicyAsync`, moved out of `RunDiagram31E2ETests` and used by both)
- Modify: `MermaidProbe.cs`, `ApiMock.cs`, `RunDiagram31E2ETests.cs`, the E2E `.csproj` if fixture files are linked

**Interfaces:**
- Consumes: `WorkflowDagDiagram.Generate(WorkflowPackageManifest, WorkflowDerivedEdges.Walk?)` (called as `WorkflowPackages.cs` and `EditorPackageWalk.Diagram` call it for that specVersion); the app's `RunDagOverlay` on `/history/<job>`.
- Produces: `ProductionPolicy.OpenAsync(IPage, string url)` (navigation document served with the production `content-security-policy`, violations collected in `window.__cspViolations`); `MermaidProbe.DrawAsync(IPage, string diagram) : Task<ILocator>` (renders through `consultologistMermaid.render`, puts the SVG on the page, returns it).

- [x] **Step 1: Package diagrams.** A theory over these shapes, each generated in the test from a manifest: a plain chain (specVersion 5); `forEach` (6); deliverables with `when` (8 or 9); `for`, `if` and `case` (26); a macro folder (26); nested `for` with `while`, `case` and `let` (30, from `tests/Fixtures/ByteEquivalence/vendored/example-nested-note` and `fixture-packages/composer-sources`, linked not copied); macros at 30 (`vendored/example-macros`). Each: opened under `ProductionPolicy`; draws with no error and no layout-fallback console message (as `Mermaid12E2ETests` detects it); the SVG's bounding box is over 50×50; each expected node label (named in the theory's data) is found in the SVG; `window.__cspViolations` is empty.
- [x] **Step 2: Run diagrams.** `ApiMock` serves a 5–30 job body per test (`ApiMock.DetailJson` generalised). Jobs: a chain all Completed; one with a Skipped node (dashed edge); one Failed with a node Failed and later nodes yet to run; one `forEach` job stopped early (items "not run": the tally text `· N not run`); one `while` at specVersion 30 stopped at its bound. Each: History opened under `ProductionPolicy`, the run-diagram button clicked; the SVG shows, is over 50×50, holds the expected labels; the expected class (`done`, `skipped`, `failed`, `ranNot`, `running`) is on the expected node (`g.node.<class>` containing the label); no `.muted-text` error; no violation. Controls: the close button closes the dialog; reopened, Escape closes it; focus returns to the button that opened it.
- [x] **Step 3: Run the browser suite.** A failure that is a fault in the diagram code or the interop: fix it in this task with a unit test beside the existing diagram tests, unless the fix changes a stored diagram, a published package's files or a 31 golden — then stop and report. A failure that is the test's own: fix the test.
- [x] **Step 4: Solution filter and browser suite green.**
- [x] **Step 5: Commit** (`Tests (#1570)`, and `Web`/`PackageFormat (#1570)` for a fix), tick, record under *Recorded in the build* what was found, push.

### Task 4: the job check sees 31 jobs (ruling 4)

**Files:**
- Modify: `scripts/show-active-jobs.sh`, `docs/DURABLE_JOBS.md` ("Draining before a release"), `docs/CONFIGURATION.md` ("Holding new jobs for a release") and `docs/customizable-workflow/engine-v31.md` ("The drain") where they conflict
- Create: `tests/Scripts/ShowActiveJobsTests.cs`, `tests/Scripts/fake-az.sh` (copied to the test output; it answers from a folder of canned files named in `FAKE_AZ_DIR`, and logs each call's arguments)

**Interfaces:**
- Produces: the script's contract: env `HOST_ACCOUNT`, `INDEX_ACCOUNT` (required), `TEXT_ACCOUNT` (optional), `HUB`, `INDEX_TABLE`, `PARKED_CONTAINERS`; `--window N`; the lines of D8 and D9.

Rules (the ruling, with D7–D9):
- Hub filter: `(Name eq 'ConsultGenerationOrchestrator' or Name eq 'ConsultGenerationOrchestratorV31') and (RuntimeStatus eq 'Running' or RuntimeStatus eq 'Pending')`. A job's id is the row's `PartitionKey` in the hub and its `JobId` in the index.
- Index filter adds `Status eq 'Waiting for an update to finish'` and `Status eq 'delivering'`. Several index rows for one job: the one that is not `Queued` gives the status.
- A live job holds unless its index status is `Scheduled` with a wake time that parses and is after now + window. Index rows with no orchestration: *Waiting for an update to finish* → parked (D8); the rest → listed, not counted, as today.
- Every page is read; any failure is exit 1 with one line on stderr and no verdict line.

- [x] **Step 1: Tests, failing** (each runs `bash scripts/show-active-jobs.sh` with the fake `az`; asserts stdout's last line, the exit code, and where named the fake's call log): `A31JobRunning_Holds`; `A31JobPending_Holds`; `A31JobWaitingForAnUpdate_Holds`; `A530JobRunning_Holds`; `NoJob_IsSafeToRelease`; `AScheduledJobBeyondTheWindow_SleepsThrough_ForEitherOrchestrator` (theory); `AScheduledJobInsideTheWindow_Holds`; `AScheduledJobWithNoWakeTime_Holds`; `AnIndexRowWithNoOrchestration_IsListedAndNotCounted`; `TheHubQueryFails_NoVerdict`; `TheIndexQueryFails_NoVerdict`; `OutputThatIsNotJson_NoVerdict`; `ARowMissingAColumn_NoVerdict` (theory: hub without `RuntimeStatus`, index without `JobId`, index without `Status`); `ASecondPage_IsRead` (page 1 empty of running jobs with a `nextMarker`, page 2 holds one: `Wait: 1 …`, and the second call carries `--marker`); `ASecondPageThatFails_NoVerdict`; `ParkedJobs_AreSaid` (`TEXT_ACCOUNT` set, one blob under `drain/parked/`: D9's third line); `NoParkedJobs_IsSaid`; `WithoutTheTextAccount_ParkedIsNotChecked_AndPointsToTheRoute` (the line of D8; last line `Safe to release`); `TheParkedListingFails_IsNotChecked`; `AWaitingIndexRowWithNoOrchestration_IsParked`; `TheScript_NamesBothOrchestrators` (text).
- [x] **Step 2: Run; fail.**
- [x] **Step 3: Rewrite the script's queries and verdict** (bash for arguments and usage; one `python3 -I` program that calls `az` through `subprocess` and pages). Keep the header comment true.
- [x] **Step 4: Green.**
- [x] **Step 5: `docs/DURABLE_JOBS.md`:** the steps for each case the ruling lists, in its words: the first engine release that includes this branch uses `Jobs__HoldNewJobs` (the engine it replaces has no Drain route) and keeps the hold until every instance has been replaced; why (a job this branch starts takes a `check-drain` step the earlier engine does not have, so no job may start on one and continue on the other, either way; a job asleep on its timer, or started before the release, is not affected); rolling back to that engine uses the hold, never Drain: first Resume, check that nothing is parked, wait until no job is running; later releases can use Drain and Resume once tested on dev, and their steps check both orchestrators; setting or clearing the hold restarts the app; after the first production 31 job, never go back to an engine without 31. Say what each of the script's three last lines means in each case, and `TEXT_ACCOUNT`. Align `CONFIGURATION.md` and `engine-v31.md` where they say otherwise.
- [x] **Step 6: Solution filter green; commit** (`Tests`, `Scripts`, `Docs`), tick, push.

### Task 5: the engine can restore a pin (ruling 5, the engine's side)

**Files:**
- Modify: `src/Consultologist.Api/Auth/AccountSettingsStore.cs` (+ the interface and `AccountModels.cs`), `src/Consultologist.Api/V31/MigratePackage.cs` (`ListAsync` rows), `src/Consultologist.Api/Jobs/AdminMigratePackage.cs` if the list is shaped there, `src/Consultologist.Api/ApiServices.cs`
- Create: `src/Consultologist.Api/V31/RestorePin.cs`, `src/Consultologist.Api/Jobs/AdminRestorePin.cs`
- Test: `tests/V31Engine/RestorePinTests.cs`, `tests/V31Engine/MigratePackageTests.cs` (the list), the settings store's tests; every test fake of `IAccountSettingsStore`

**Interfaces (produced; Task 6 relies on them):**
- `record VersionedAccountSetting(AccountSetting Setting, string ETag)`
- `IAccountSettingsStore.GetVersionedAsync(string appUserId, string key, CancellationToken) : Task<VersionedAccountSetting?>`
- `IAccountSettingsStore.SaveIfUnchangedAsync(string appUserId, string key, string value, string contentType, string etag, CancellationToken) : Task<bool>` — `UpdateEntityAsync(entity, new ETag(etag), TableUpdateMode.Replace)`; a 412 or 404 is `false`; any other fault is thrown.
- `GET Admin/MigratePackage` rows: `{ owner, name, version, specVersion, pin, latest }` (`pin`: the raw `consult.workflowPackage` setting, or JSON `null` when the account has none; `latest`: the package's latest version).
- `POST Admin/RestorePin`, body (strict JSON, these members only) `{ "owner", "name", "from", "to", "write" }`; 401/403 as `Admin/MigratePackage`; a bad body 400 `{error}`; otherwise 200 `{ "owner", "name", "from", "to", "outcome", "pin" }`, `Cache-Control: no-store`. `pin` is the account's pin as the route last read or wrote it (or `null`).
- Outcomes (`RestorePin.Restored = "restored"`, `WouldRestore = "would restore"`, `Changed = "changed"`, `NotRestoredPrefix = "not restored: "`).

`RestorePin.RunAsync(request, ct)`, in this order, writing nothing until the last step:
1. `from` and `to` each parse as an exact CalVer version (never `latest`, never a name); `name` is an account package (`WorkflowPackageNaming.IsAccountPackage`); the account exists; the package is the account's (`IWorkflowPackageOwnership.OwnsAsync`). Otherwise `not restored: <reason>`.
2. `name@to` exists and loads through the 5–30 load path a job start uses, and its specVersion is in `WorkflowPackageStore.SupportedSpecVersions` (5–30). Otherwise `not restored: <reason>`. A storage fault is not caught (the route's 500).
3. Read the pin with its ETag. No pin → `not restored: the account has no pin`. Pin is `name@to` → `restored`. Pin is not exactly `name@from` → `changed` (the answer's `pin` says what it is).
4. `write` false → `would restore`.
5. `SaveIfUnchangedAsync(owner, key, "name@to", "text/plain", etag)`: true → `restored`; false → `changed`, with the pin read again.

It never calls `SetLatestPointerAsync`, any registry write, any other setting's save, or a job start.

- [ ] **Step 1: Tests, failing.** Store: `SaveIfUnchangedAsync` with a stale ETag writes nothing and answers false (over the store's existing test seam; if the store has only a live-table implementation, test the 412 mapping over a substituted `TableClient`). `RestorePinTests` (a rig as `MigratePackageTests.Rig`, with a settings fake that keeps an ETag per write): `APinStillAtThe31Version_IsRestored_ToTheExactVersion`; `APreview_WritesNothing_AndSaysWouldRestore`; `APinChangedByItsOwner_IsLeftAlone_AndReported`; `APinChangedBetweenTheReadAndTheWrite_IsNotOverwritten` (the fake changes the pin when `GetVersionedAsync` returns: outcome `changed`, the owner's value still there); `APinAlreadyRestored_IsRestored_AndNothingIsWritten`; `AnAccountWithNoPin_IsNotRestored`; theory `ARestoreThatIsNotAnExact5To30VersionOfTheAccountsPackage_IsRefused` (`to` = `latest`; `to` a 31 version; `to` a version that does not exist; a name alone; another account's package; a public package; an unknown account); `ARestore_TouchesNothingElse` (no latest-pointer write, no registry write, no other setting, no job); route: 401, 403 for a non-operator, 400 for a bad body or an unknown member, 200 with `no-store`. `MigratePackageTests`: `TheList_GivesEachRowsPinAndLatest` (a pin at `name@latest` is listed as written, with `version` the exact one; an account with no setting lists `pin: null`).
- [ ] **Step 2: Run; fail.**
- [ ] **Step 3: Implement.** Register `RestorePin` and `AdminRestorePin` in `ApiServices`. Log lines carry no request text.
- [ ] **Step 4: Green; solution filter green.**
- [ ] **Step 5: Commit** (`Tests`, `Api`), tick, push.

### Task 6: the bulk publish saves pins first, and the restore tool (ruling 5, the operator's side)

**Files:**
- Modify: `src/Consultologist.PackageFormat/BulkPublishScript.cs`, `docs/customizable-workflow/registry-operations.md` ("The bulk publish", and a new "Restoring the pins" after it), `docs/customizable-workflow/engine-v31.md` (the list's two members; `Admin/RestorePin`), `D/10-migration-and-tools.md` § 1.7 (and § 1.5 where it describes the list or the record)
- Create: `src/Consultologist.PackageFormat/RestorePinsScript.cs`, `scripts/restore-pins-v31.cs`
- Test: `tests/V31Publish/ScriptsTests.cs` (or `RestorePinsScriptTests.cs` beside it, sharing `FakeEngine`), `tests/V31Engine/RestorePinPathTests.cs`

**Interfaces:**
- Consumes: Task 5's list members and route.
- Produces: `BulkPublishScript.SavedPinsFile = "pins-before-publish.json"`; `RestorePinsScript.RecordFile = "restore-pins-record.json"`, `Route = "api/Admin/RestorePin"`, `Parse(IReadOnlyList<string>) : (RestorePinsArguments? Arguments, string? Usage)`, `RunAsync(RestorePinsArguments, HttpClient, string? token, TimeProvider, TextWriter output, TextWriter error, CancellationToken) : Task<int>`; `record RestorePinsArguments(string Folder, Uri Engine, bool Write)`. The `--engine` rule is `BulkPublishScript`'s own (shared, not copied). Exit codes: 0 every pin restored (or, in a preview, would be); 1 at least one pin not restored (`changed`, `not restored`, nothing saved for it); 2 a fault or an `unknown` row.

**Save first** (`BulkPublishScript.RunAsync`, D11, D12): after the list is read and the folder checked, and before the first POST of a `--publish` run, every listed package with no entry gets one (`pin`, `resolved` = the row's `version`, `latest`, `time`), and the file is written. An existing entry is never rewritten or dropped, whatever the engine now lists. The run exits 2 with nothing sent when: the file exists and does not read, is for another engine, or holds two entries for one package; a listed row lacks `pin` or `latest`; the write fails. A dry run reads and checks the file and writes nothing to it.

**Restore** (`RestorePinsScript.RunAsync`): reads the saved file and the bulk-publish record; either missing, unreadable or for another engine → exit 2, nothing sent. For each `published` row of the record, in order: the saved entry missing or malformed → reported `nothing saved`, not sent; its `pin` null → reported `no pin was set`, not sent; otherwise POST `{owner, name, from: row.newVersion, to: entry.resolved, write}` (always the exact saved version, whatever form the saved pin had). Each result is a row `{owner, name, oldPin: "name@from", newPin: "name@to", outcome, time}`, written after every row as the record is; an answer that is not 2xx with a known outcome is `unknown: <fault>` (the answer's text is never kept) and the run stops there. Rows of an earlier run are carried as the bulk record carries its own; a preview (`no --write`) writes its rows too, marked by the file's `write: false`. A summary line ends the run.

- [ ] **Step 1: Tests, failing.** Bulk publish: `APublishRun_SavesEveryListedPackagesPin_BeforeItsFirstPublish` (`FakeEngine.OnPost` reads the file at the first POST); `ARerun_NeverChangesOrRemovesASavedEntry` (the engine now lists other values and fewer packages: the file's earlier entries are byte-identical); `ARerun_AddsOnlyAPackageNotYetSaved`; `ADryRun_WritesNoSavedFile_AndChangesNone`; `ASavedFileThatDoesNotRead_StopsTheRun`; `ASavedFileForAnotherEngine_StopsTheRun`; `TwoEntriesForOnePackage_AreRefused`; `AListRowWithoutItsPin_StopsAPublishRun_BeforeAnythingIsSent`; `ASavedFileThatCannotBeWritten_PublishesNothing`; `TheSavedFile_HoldsNoPackageText` (its members are exactly D11's). Restore tool: `APreview_IsTheDefault_AndSendsWriteFalse`; `Write_RestoresEachPublishedPackagesPin_ToTheExactSavedVersion`; `ASavedPinAtLatest_IsRestoredToTheExactVersionSavedWithIt`; `ASavedPinThatIsANameAlone_IsRestoredToTheExactVersionSavedWithIt`; `NoPinWasSet_ChangesNothing_AndIsReported`; `AMissingOrUnreadableEntry_ChangesNothing_AndIsReported`; `ASavedFileForAnotherEngine_SendsNothing`; `APinChangedByItsOwner_IsReported_AndExits1`; `ALostAnswer_IsUnknown_ExitsTwo_AndTheNextRunAsksAgain`; `APartlyFinishedRun_IsFinishedByTheNext`; `ASecondRun_ReportsRestored`; `EachResult_HasItsTimeItsOldPinAndItsNew`; `TheSavedFile_IsNeverWrittenByTheRestore` (bytes equal before and after, in a preview, a write and a fault); the arguments theory (`http://` to another host refused); `TheRestoreScript_IsTheLibrarysRun` (text of `scripts/restore-pins-v31.cs`).
- [ ] **Step 2: Run; fail. Step 3: Implement. Step 4: Green.**
- [ ] **Step 5: The whole path, `RestorePinPathTests.MigrateRestoreRunA30JobAndMoveForward`**, over the engine's rigs with one settings fake and one registry fake through all four steps: (1) the bulk publish of an account package at 30: a 31 version is written, latest and the pin move to it; (2) `RestorePin` with `write`: the pin is the exact 30 version, latest is still the 31 version; (3) a job started for the account takes the 5–30 path: it resolves the 30 version and schedules `ConsultGenerationOrchestrator`, not the 31 orchestrator (use the job starter's existing test rig; if none can start a job offline, assert the starter's own routing decision and record which); (4) the bulk publish again with `publish`: outcome `published` with the same 31 version, the pin at it, and no second version written (`Writes` unchanged). If step 4 cannot be made safe with the route as it is, stop and report.
- [ ] **Step 6: Docs.** `registry-operations.md`: the saved file (what, when, never rewritten); "Restoring the pins": the command, preview first, each outcome and exit code, the limits (moves a pin only if it is still exactly the 31 version the bulk publish gave it; always an exact 5–30 version; `@latest` still means 31; never moves latest or a published version; starts no job), moving forward again with the bulk-publish rerun, and that **building the tool does not approve running it: the owner approves each production run**. Part 10 § 1.7: the rollback names the tool and its limits. `engine-v31.md`: the route.
- [ ] **Step 7: Solution filter green; commit** (`Tests`, `PackageFormat`, `Scripts`, `Docs`), tick, push.

### Task 7: the design's release steps match what was built (ruling 6)

**Files:**
- Modify: `D/index.md` § 5; `D/09-engine-and-pages.md` §§ 1.3, 2, 2.1, 3.6 and § 9 where it names the bump; `D/10-migration-and-tools.md` §§ 1.5, 1.6, 5; `docs/customizable-workflow/registry-operations.md` and `engine-v31.md` ("Before 31 leaves preview", the agents paragraph) where they conflict
- Test: any docs test that pins these sections (`grep -rn "Phasing\|leaves preview" tests/`), kept green

Check first, read-only: `git -C ~/Projects/consultologist-agents fetch origin && git -C ~/Projects/consultologist-agents log --oneline origin/main..origin/m39-build`, its `README.md`, `agents/v31/`, `agents/judgement.yaml` and `.github/workflows/publish.yml` on `origin/m39-build`. Write only what that branch and this build do.

- [ ] **Step 1: The agent steps** (part 10 § 1.6, index step 1; D16). What the build does: the 31 catalogue is added beside the 5–30 one (`agents/v31/`: pure-shape formats, `bindings.json` by format and producer, `agents.json`), with one new agent, `judgement` version 1; no 5–30 format, agent, binding, catalogue version or pin is retired or changed (the branch's own check holds the 5–30 files byte-identical). Remove the steps that retire `prose` and the `agent_*` formats, rewrite formats in place or publish new Foundry versions of existing agents. Say that **the operator checks that `judgement` version 1 exists in Foundry before any 31 run, because the engine's startup check does not** (it attests the 31 agents against git only).
- [ ] **Step 2: Turning 31 on.** Part 09 §§ 1.3, 2, 2.1 and index § 5 no longer say that adding 31 to both version lists is the bump. They say: turning 31 on is #1571 (area 19), not part of the unattended build; it is on for every eligible account as soon as that release is live; the preview setting must be removed as part of that deployment, because the engine does not start while the setting lists a version the build has released (state it as part 09 § 2.1 does, checked against `SpecVersionAdmission`).
- [ ] **Step 3: The order,** by the owner's decisions of 2026-12-01 (the issue's ruling 6): the contract releases and the dev tests come before `m39-build` is merged into `main`; the first production engine release has 31 off; area 19 turns it on later; the contract releases and their publishing changes are separate PRs the owner approves. Index § 5's list of areas names the build as it was (thirteen areas, then the end-of-build rounds 14–18). Each deploy's drain follows Task 4's `DURABLE_JOBS.md` (the first release by the hold).
- [ ] **Step 4: Two things said plainly,** in index § 5 and part 10 § 1.5: publishing a migrated package moves its latest version and the account's pin together; record storage must be set up before 31 is on.
- [ ] **Step 5: Read the changed sections against each other** (index § 5, part 09 § 2, part 10 §§ 1.5–1.7, the two "Before 31 leaves preview" lists, `DURABLE_JOBS.md`): no two say different things about the order, the drain or the pins. Quoted owner's conditions stay word for word; a line after the quote says what has since been decided.
- [ ] **Step 6: Solution filter green; commit** (`Docs (#1570)`), tick, push.

---

## Recorded in the build

*(Each task adds what it chose that this plan does not state, and what it found.)*

- Task 1: the existing Time zone and Letter details bUnit classes stub the engine as admitting 31 in their constructors (a test that wants it absent stubs `null`); `LetterDetailsProfileTests.Without31Admitted_TheCardHasNoPreviewAndNoHint` became `Without31Admitted_NoCardPreviewOrHintShows`, since the card is no longer drawn without 31. Help scrolls only for a location change within `/help`, so a move to another page with a fragment is not scrolled by it; a fragment is read from the URI's text after `#` and must match `^[A-Za-z0-9_-]+$` unescaped (so `x%20y` is never passed). `Api31.EngineAdmitting31` is the shared body for a 31-admitting engine in browser tests. The `LetterDetailsCard`'s `Previews` parameter is unchanged (always true where the card is drawn).
- Task 2: `SignInEndedMessage` is `ProfileCardCopy.SignInEndedMessage` (`Services/Accounts/ProfileCardCopy.cs`), shared by both cards; the test helper is `SignInEndedHelper` in the test project. A Save that follows a sign-in that ended clears the message and the button. A cancelled request cannot fail a test first: Blazor drops a cancelled event or initialiser task, so `ACancelledRequest_IsNotReported` is green before the change as well as after. The 403 service test was written after the one-line service change, so it has no red run. A card whose load was redirected or cancelled draws its inputs and no state, as after any failed load; a 403 on any one of Letter details' three reads hides the whole card body.
- Task 3: no fault was found in the diagram code or the interop: every 5-30 diagram and run diagram drew first time, so there is no fix and no RED run (each assertion was shown able to fail by changing an expected class, label, tally text and the dashed-edge flag). `ProductionPolicy.OpenAsync` takes an optional policy (the 31 detector test serves a stricter one); `MermaidProbe` also holds `WatchConsoleAsync` and `LayoutFallbacks`, which `Mermaid12E2ETests` now uses; `ApiMock.InstallAsync` takes the job body to serve. The package diagram is made as the Api makes it: the manifest read by `WorkflowPackageManifestJson.Read` with the accepted versions, `WorkflowImpliedPaths.WithImpliedPrompts`, and from 25 `WorkflowDerivedEdges.WalkOf` over the bundled formats catalogue (`external/consultologist-agents/agents`); the E2E project cannot reference the Api, so the manifests are checked by that strict read, not by the full validator. A 30 package from the fixtures is checked to draw its stored `dag.mmd` byte for byte (`composer-sources` has none). The "forEach stopped early" run is a 30 `for` loop: only a loop row has the `· N not run` tally, a 5-25 `forEach` node never does. A `running` run (class `running`) is added beside the five the task names. Fix round 1: the run diagrams also draw a 5-25 `forEach` job (record schema 8, items completed, failed and yet to run, by the job's own rosters), a 30 `case` job (one branch taken, the other drawn as a pruned dashed box) and a `for` in a `for`. Macros have no run-diagram shape: `RunDagDiagram.Build` (`src/Consultologist.Web/Services/Provenance/RunDagDiagram.cs`) reads no macro field of the job (a macro appears only in the package diagram), so none is drawn. The 8 package diagram's deliverable `when` is asserted (`when == follow_up`); a run not marked dashed is asserted to draw no dotted edge.
- Task 4: the fake `az` answers `entity-<table>.json`, `entity-<table>@<nextpartitionkey>.json` for a later page and `blob-<container>.json`, fails a call that has a `<name>.fail`, and refuses (exit 97) a call with no canned answer or without `--auth-mode login`; the tests copy it into a temporary `bin/az`. The marker's shape (`nextMarker` `{nextpartitionkey, nextrowkey}`, `{}` on the last page; `--marker` needing both keys) was checked against the CLI's source (`operations/table.py`, `_validators.py`), not a live `az`, which the build may not run. The table queries keep a `--query` projection that holds `nextMarker`, so no input column leaves `az`; a projected column that is absent reads null and counts as missing. Blobs are listed with `--num-results "*"` (every page) and `--query "[].name"`. No `NOW` override: wake times in the tests are hours from the window's edge. Where several non-`Queued` index rows disagree, a job sleeps through only if every one is `Scheduled` beyond the window. A missing `HOST_ACCOUNT` or `INDEX_ACCOUNT` is now exit 2 (usage), as a bad `--window` is; `az`'s own stderr is not shown, so a failure is one line. Index rows and parked blobs for the same job count once. Two tests beyond the list: `AStaleQueuedRow_DoesNotGiveTheStatus`, `ARunningJobOutranksAParkedOne`.
