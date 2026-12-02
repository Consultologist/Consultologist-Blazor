# Area 20: end-of-build fixes, round 6 (specVersion 31) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build the owner's five rulings on #1575: the Time zone and Letter details cards can't be edited until they've loaded; the run-diagram browser tests catch a layout fallback and cover the dialog's outside click and focus; the restore and the bulk-publish rerun say what really happened and never overwrite an owner's change; the job check can't stop after one page and holds for a `Suspended` job; the release steps check every instance by the rule decided.

**Architecture:** Six tasks. Task 1 is the two Web cards; Task 2 is browser tests only (a fault it finds is fixed in the same task); Task 3 is the engine's side of ruling 3 (`Admin/RestorePin`, `Admin/MigratePackage`); Task 4 is the operator tools' side of ruling 3 and their docs; Task 5 is the job-check script, its offline tests and the rollback steps; Task 6 is the release steps' text. Each task is independently testable and is built in this order (Task 4 consumes Task 3's outcome).

**Tech Stack:** C# / .NET 10, Blazor WebAssembly, Azure Functions (isolated), Azure Tables; xUnit + NSubstitute (`tests/Consultologist.Api.Tests.csproj`), bUnit (`tests/Consultologist.Web.Tests`), Playwright (`tests/Consultologist.Web.E2E.Tests`); bash + python3 (`scripts/show-active-jobs.sh`).

**Spec:** the rulings and the decisions are **the body of [#1575](https://github.com/Consultologist/Consultologist-Blazor/issues/1575)** (`gh api repos/Consultologist/Consultologist-Blazor/issues/1575 --jq .body`); read your task's ruling there, in full, before you start. The design's parts are in `docs/customizable-workflow/package-format-v31/` (`D` below). Read `AGENTS.md` first. Area 18's plan (`plans/area-18-end-of-build-fixes-round-5.md`, its *Decisions* and *Recorded in the build*) says how what this area changes was built.

**Not this area's:** the issue's own *Not this area* list: turning 31 on (#1571); the content repositories and this branch's submodule pins; any Azure, Foundry or live-registry change, deployment or model call; the older CodeQL alerts; the Copilot and Zoom apps.

## Global Constraints

- **Worktree only:** `~/Projects/worktrees/m39-area-20` on `m39-area-20`. No content repo is touched; no pin under `external/` moves. Push with `git push origin m39-area-20` (the branch's upstream is not its own name).
- **Never edit** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md` or `BUILD-RUNBOOK.md`. A shell command that names one of those paths and holds a `>` is refused by the guard: write files with the file tool. Never force-push; a pushed commit is never amended.
- **This repository is public.** The plan, commits, comments, tests' names and docs describe only what specVersion 31 and this area's changes do, in the present tense.
- **31 stays off in production:** `WorkflowPackageValidator.AcceptedSpecVersions`, `WorkflowPackageStore.SupportedSpecVersions`, `SpecVersionAdmission` and the Editor's `NewestSpecVersion` do not change.
- **How 5–30 jobs run does not change.** No existing 5–30 test expectation changes. A fix that would change a stored diagram, a published package's files or a 31 golden: stop and report.
- **Fictional only:** Margaret Okafor, Dr A. Sample, Sample Oncology Clinic; invented clinical text; invented account and storage names (`tests/PublicByDesignTests.cs` scans `scripts/` and tests for private names).
- **Never show or log an exception's text,** except the Api's existing 400 sentence on a settings save. No package text, signature or closing is written to any operator file.
- **No new CodeQL alert:** no user-supplied text in a log line; operator-supplied path segments are checked before they reach a path or a URL.
- **No new numbered sentence.** The content repos hold the sentence contract and are closed to this area: operator-tool outcomes and page copy here are plain text. If a repo check demands a contract row for one, stop and report.
- **Commits:** small, by concern: `Web (#1575): …`, `Api (#1575): …`, `PackageFormat (#1575): …`, `Scripts (#1575): …`, `Tests (#1575): …`, `Docs (#1575): …`. Every message ends with exactly `Co-Authored-By: Claude <noreply@anthropic.com>`. Push after each task.
- **Tests:** library and Api: `dotnet test tests/Consultologist.Api.Tests.csproj --filter "FullyQualifiedName~<Class>"`; Web: `dotnet test tests/Consultologist.Web.Tests --filter "FullyQualifiedName~<Class>"`; browser: `.github/scripts/run-e2e.sh` (read its output directly or through `| tail`; never redirect it with `>`). Each task ends with `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` green; Tasks 1 and 2 also with the browser suite green.
- **Each task ticks its own checkboxes in this file** in its last commit, and adds a line to *Recorded in the build* for any choice it took that this plan does not state.
- **A task that cannot be built as written** (the code and the ruling disagree, a stop-and-report holds) stops and reports to the controller with the evidence; it does not invent another form.
- **Subagents are dispatched in the foreground** (an unattended session ends with the controller's turn).

## Decisions this plan takes

Each goes in the PR body under *Decisions made during build*.

| # | Ruling | Choice |
|---|---|---|
| D1 | 1 | Each card has a `loading` field, true until `OnInitializedAsync` ends (set false in a `finally`). While it is true the inputs, **Use this browser's zone** and **Save** are drawn disabled (`disabled="@(loading \|\| requestInProgress)"`), not hidden, so the card does not jump when the read ends. |
| D2 | 1 | A timeout while saving Letter details (an `OperationCanceledException` whose inner exception is a `TimeoutException`, or a `TimeoutException`) says: *"Saving your letter details took too long, so some may already be saved. Check them, then try again."* (`ProfileCardCopy.LetterDetailsSaveTimedOutMessage`, an error). The Time zone card writes one setting and keeps its message. |
| D3 | 1 | `.applies-31-note` gets a rule in `wwwroot/css/app.css` beside `.panel-description, .muted-text`: the same muted colour and line height, `font-size: 0.85rem`, `font-style: italic`, `margin: 0`. |
| D4 | 2 | The dialog already closes on a click on its backdrop (`.run-dag-overlay`) and traps focus (`consultologistDialog`); the two new tests prove it in the browser. A failure that is the dialog's fault is fixed in Task 2 with a bUnit test beside `RunDiagram31PageTests`. |
| D5 | 3 | **The lost answer.** When `SaveIfUnchangedAsync` answers false and the pin read again is exactly `name@to`, `RestorePin` answers `restored`. |
| D6 | 3 | **The server's check of `from`.** After `to` is checked and before the pin is read, `RestorePin` reads `name@from`'s stamp in the 31 registry: no 31 stamp → `not restored: from is not a published specVersion 31 version of the package.`; its `migratedFrom` is not `to` → `not restored: from was not migrated from to.` A storage fault is thrown, as the route's other reads are. |
| D7 | 3 | **Moving forward.** The rerun of a package already published from its pinned version reads the pin with its ETag and writes `name@<31 version>` with `SaveIfUnchangedAsync` only while the pin is exactly `name@<the version migrated from>`. Otherwise (the pin is another value, or the write answers false and the pin read again is not the 31 version) nothing is written and the answer's outcome is `pin changed` (`MigratePackage.PinChanged`), with `newVersion` the 31 version and a new last member `pin`, the pin found. A dry run reads the same and answers `pin changed` or `would publish`, writing nothing. A pin written `name@latest` or as a name alone is not exact, so it is left alone too: it follows the latest pointer to the 31 version by itself. |
| D8 | 3 | **`pin changed` in the bulk publish.** `BulkPublishScript` takes `pin changed` as an answered row, prints it, exits 1 at least, and does not carry it forward. `owners.json` lists it under `published` with its outcome, as any row that is neither `unknown` nor `not migrated` is. The restore reports such a package `not published: pin changed`, which leaves the exit as it is (the bulk publish never moved that pin). |
| D9 | 3 | **The restore record.** `newPin` is `name@to` only in a `restored` row; in every other row it is `null`. Every row whose answer carries a pin (text) and whose outcome is not `restored` has `foundPin`, before `time`; a `changed` row always has it (`null` when the pin is gone). |
| D10 | 3 | **A published pin the restore can't account for.** A package whose latest bulk row is exactly `not migrated: ` + `MigrationSentences.AlreadyAt(31)` is reported `not published: already at specVersion 31`, not sent, and the run exits 1 at least. |
| D11 | 3 | **Unreadable packages.** A `--publish` run whose list says `notRead` above 0 stops before the pins are saved and before anything is sent: exit 2, no file written, one line saying how many could not be read and that a dry run lists the rest. A dry run is as before (exit 1 with its warning). |
| D12 | 4 | A page of `PAGE` (1000) rows or more whose `nextMarker` is `{}` is a failed read: *"… could not be read: a full page came with no continuation marker"*, exit 1, no verdict. |
| D13 | 4 | The hub filter gains `or RuntimeStatus eq 'Suspended'`. A `Suspended` instance holds like a `Running` one, whatever its index row says except a `Scheduled` row beyond the window (the existing rule for every live job). |
| D14 | 4 | The fake `az` appends each refusal to `FAKE_AZ_DIR/refused.log`. The tests' `Run` reads it into `Result.Refused`; every test that expects no refusal asserts it is empty (in `AssertNoVerdict` and in a shared check `Run` makes unless told a refusal is expected). |
| D15 | 5 | **Every instance replaced.** After the deploy finishes, the operator checks `GET Public/Engine` (it reports the new release's commit) and `GET HttpProbe` (204) together, at least a minute apart, until **10 checks in a row** show the new build, **over at least 10 minutes**; a check that shows the earlier build, or fails, starts the count again. The hold stays **at least 10 minutes after the release** and until those checks pass. The docs say this is a strong check, not proof: a request can't choose its instance. |

## Review Focus

1. **A card whose read fails, is forbidden or redirects:** the inputs come out of the loading state (enabled, or not drawn for a 403) and nothing stays disabled for ever. *(Task 1: `AfterAFailedLoad_TheInputsAreEnabled`.)*
2. **A restore whose `from` is a 31 version published by hand, or migrated from another version than `to`:** refused, nothing written. *(Task 3: the two new rows of the refusal theory.)*
3. **A rerun racing an owner:** the pin changes between the rerun's read and its write; the owner's value stays and the row says `pin changed`. *(Task 3: `ARerun_WhosePinChangesBetweenTheReadAndTheWrite_LeavesItAlone`.)*
4. **A restore record read by the next run after this change:** an earlier record's rows with `newPin` set on a `changed` row still read, and carried rows are kept as they were. *(Task 4: `AnEarlierRecordsRows_AreCarriedAsWritten`.)*
5. **A table with exactly 1000 active rows:** the read fails rather than passing on what may be a cut answer. *(Task 5: `AFullPageWithAnEmptyMarker_NoVerdict`.)*

---

### Task 1: the Profile cards can't be edited until they've loaded (ruling 1)

**Files:**
- Modify: `src/Consultologist.Web/Shared/Profile/TimeZoneCard.razor`, `LetterDetailsCard.razor`, `src/Consultologist.Web/Services/Accounts/ProfileCardCopy.cs`, `src/Consultologist.Web/wwwroot/css/app.css`
- Test: `tests/Consultologist.Web.Tests/TimeZoneProfileTests.cs`, `LetterDetailsProfileTests.cs`; `tests/Consultologist.Web.E2E.Tests/Profile31E2ETests.cs` (the note's style)

**Interfaces:**
- Produces: `ProfileCardCopy.LetterDetailsSaveTimedOutMessage` (D2's text); CSS rule `.applies-31-note` (D3).

- [x] **Step 1: bUnit tests, failing.** Each read is held with a `TaskCompletionSource<AccountSetting?>` the test completes.
  - `TimeZoneProfileTests`: `WhileTheReadIsPending_TheSelectTheBrowserButtonAndSaveAreDisabled` (`.time-zone-select` has `disabled`; `.time-zone-browser` and `.time-zone-save` are disabled; after the read completes with a zone, none is, and the select holds the zone read); `WhileTheReadIsPending_AValueCannotBeChanged` (clicking `.time-zone-browser` and `.time-zone-save` while pending calls neither `consultologistBrowserTimeZone` nor `SaveSettingAsync`/`DeleteSettingAsync`); `AfterAFailedLoad_TheInputsAreEnabled` (the read throws `InvalidOperationException`: the load message shows and the three controls are enabled).
  - `LetterDetailsProfileTests`: theory `WhileAReadIsPending_TheInputsAndSaveAreDisabled(int pendingRead)` over 1, 2, 3 (the earlier reads completed, read *n* pending: `.letter-credentials-input`, `.letter-organisation-input`, `.letter-closing-input` have `disabled` and `.letter-details-save` is disabled; after every read completes none is, and each input holds what was read); `WhileAReadIsPending_SaveWritesNothing`; `AfterAFailedLoad_TheInputsAreEnabled`; `ATimeoutWhileSaving_SaysSomeDetailsMayAlreadyBeSaved` (credentials saved, the organisation write throws `TaskCanceledException("x", new TimeoutException())`: the message is `LetterDetailsSaveTimedOutMessage`, an error; the three inputs keep their text; no Sign in again button); the existing timed-out-save test of this card takes the new message, and the Time zone card's keeps its own.
- [x] **Step 2: Run them; they fail.**
- [x] **Step 3: Implement** D1 and D2 in both cards (the redirect on load stays as it is), and D3 in `app.css`.
- [x] **Step 4: bUnit green.**
- [x] **Step 5: Browser test.** `Profile31E2ETests`: `TheAppliesOnlyTo31Notes_AreStyled` (Profile with the engine admitting 31: the computed `font-style` of `.time-zone-card .applies-31-note` and `.letter-details-card .applies-31-note` is `italic`; Help's `#model-errors .applies-31-note` too, in this test or `Help31E2ETests`).
- [x] **Step 6: Full suites** (solution filter, then `.github/scripts/run-e2e.sh`). Green.
- [x] **Step 7: Commit** (`Tests (#1575)`, `Web (#1575)`), tick, push.

### Task 2: the run-diagram browser tests catch a layout fallback (ruling 2)

**Files:**
- Modify: `tests/Consultologist.Web.E2E.Tests/Diagrams530E2ETests.cs`, `Help31E2ETests.cs` (and `ApiMock.cs` only if a helper is needed)

**Interfaces:**
- Consumes: `MermaidProbe.WatchConsoleAsync(IPage)`, `MermaidProbe.LayoutFallbacks(console)` as the package-diagram cases use them.

- [x] **Step 1: The fallback check.** `OpenRunDiagramAsync` watches the console after `ProductionPolicy.OpenAsync` and before the run-diagram button is clicked, and returns the page with what it watched; `ARunDiagram_ShowsItsBoxesAndStates_UnderTheProductionPolicy` and `TheRunDiagramsControls_CloseItAndReturnFocus` assert `Assert.Empty(MermaidProbe.LayoutFallbacks(console))` after the diagram has drawn. Show the assertion can fail (for example by running one case once with a console message of the fallback's form injected through `page.EvaluateAsync`), and record how under *Recorded in the build*.
- [x] **Step 2: `AClickOutsideTheRunDiagram_ClosesIt`.** With the dialog open, click the backdrop at a point outside the panel (`page.Mouse.ClickAsync` at a corner of `.run-dag-overlay`'s box that is outside `.run-dag-panel`'s box; assert the point is outside first); `.run-dag-panel` has count 0; focus is back on the opener (`AssertFocusOnOpenerAsync`). A click inside the panel (on its title) leaves it open.
- [x] **Step 3: `KeyboardFocus_StaysInsideTheRunDiagram`.** With the dialog open, press `Tab` 12 times and `Shift+Tab` 12 times; after each press `document.activeElement` is inside `.run-dag-panel` (`panel.contains(document.activeElement)`), and the close button is reached at least once.
- [x] **Step 4: `Help31E2ETests.WithoutTheEngine_TheSectionIsAbsent`** waits until the engine read has failed before it checks: the navigation runs inside `page.RunAndWaitForRequestFailedAsync` (predicate: the URL contains `/Public/Engine`), then the `#glossary` wait, then the absent check.
- [x] **Step 5: Run the browser suite.** A failure that is the dialog's fault: fix it here (D4) unless the fix changes a stored diagram or a 31 golden — then stop and report. A failure that is the test's own: fix the test.
- [x] **Step 6: Solution filter and browser suite green; commit** (`Tests (#1575)`, and `Web (#1575)` for a fix), tick, push.

### Task 3: the engine says what really happened (ruling 3, the engine's side)

**Files:**
- Modify: `src/Consultologist.Api/V31/RestorePin.cs`, `src/Consultologist.Api/V31/MigratePackage.cs`, `src/Consultologist.Api/V31/V31PackagePublisher.cs`, `src/Consultologist.Api/ApiServices.cs` if a constructor changes
- Test: `tests/V31Engine/RestorePinTests.cs`, `tests/V31Engine/MigratePackageTests.cs`, `tests/V31Engine/RestorePinPathTests.cs`, `tests/V31Engine/CompositionTests.cs` if a constructor changes

**Interfaces (produced; Task 4 relies on them):**
- `V31PackagePublisher.ReadMigratedFromAsync(string? accountKind, string name, string version, CancellationToken ct) : Task<(bool Is31, string? MigratedFrom)>` — reads `name@version`'s stamp as `FindMigrationAsync` reads the latest version's: `Is31` false when there is no stamp or `PublishedStamp.TryRead` does not read it; `MigratedFrom` is `V31PackageContent.MigratedFrom(stamp)`. Reads only; a storage fault is thrown.
- `V31PackagePublisher.MovePinAsync` is replaced by `MovePinIfUnchangedAsync(string appUserId, string name, string from, string version, bool write, CancellationToken ct) : Task<(bool Moved, string? Pin)>` (D7): `Moved` true when the pin is `name@version` after the call (written now, or found there after a write that answered false), or when `write` is false and the pin is exactly `name@from`; `Pin` is the pin as last read or written.
- `MigratePackage.PinChanged = "pin changed"`; an answer of that outcome has `newVersion` (the 31 version) and a last member `pin` (text or null). `POST Admin/MigratePackage`'s other answers are unchanged and have no `pin` member.
- `RestorePin`'s two new reasons (D6), after `not restored: `, and D5's `restored`.

- [x] **Step 1: Tests, failing.**
  - `RestorePinTests`: `AWriteThatWorkedButWhoseAnswerWasLost_IsRestored` (the settings fake's `SaveIfUnchangedAsync` writes the value and then answers false, as a retry that meets a 412 does: outcome `restored`, `pin` is `name@to`, one write); `AWriteRefusedWithThePinElsewhere_IsStillChanged` stays green (`APinChangedBetweenTheReadAndTheWrite_IsNotOverwritten`); the refusal theory gains `from` a 5–30 version of the package, `from` a version that does not exist, `from` a 31 version with no `migratedFrom` (published by hand), and `from` a 31 version migrated from another version than `to`, each with D6's reason, nothing written and the pin not read with its ETag (`GetVersionedAsync` not called); `APinAlreadyRestored_IsRestored_AndNothingIsWritten` still holds with a `from` that passes D6. The rig publishes the 31 version with its stamp through the registry fake the publisher reads.
  - `MigratePackageTests`: `ARerun_MovesThePin_OnlyWhileItIsTheVersionMigratedFrom` (the already-published path, pin exactly `name@old`: outcome `published`, the pin is `name@new`, written through `SaveIfUnchangedAsync`, never `SaveAsync`); `ARerun_WhosePinTheOwnerChanged_LeavesItAlone_AndSaysPinChanged` (the pin resolves to `old` when the run reads it and is another exact version when the conditional read comes: outcome `pin changed`, `newVersion` the 31 version, `pin` the owner's value, nothing written); `ARerun_WhosePinChangesBetweenTheReadAndTheWrite_LeavesItAlone` (the fake changes the pin when `GetVersionedAsync` returns: `pin changed`, the owner's value still there); `ARerun_WhoseWriteAnswerWasLost_IsPublished`; `ADryRunRerun_WritesNothing_AndSaysWhatItWouldDo` (`would publish` with the pin exact; `pin changed` otherwise); `ARerunOfAPinWrittenAsLatest_LeavesItAlone`.
  - `RestorePinPathTests.MigrateRestoreRunA30JobAndMoveForward` stays green with the real route's new check and the conditional move (its step 4 moves the pin from the restored exact version).
- [x] **Step 2: Run; fail.**
- [x] **Step 3: Implement** D5–D7. `RestorePin` takes `V31PackagePublisher` (and reads the account's kind as `MigratePackage` does). Log lines carry no request text. Keep each class's summary true.
- [x] **Step 4: Green; solution filter green.**
- [x] **Step 5: Commit** (`Tests`, `Api`), tick, push.

### Task 4: the operator tools say what really happened (ruling 3, the operator's side)

**Files:**
- Modify: `src/Consultologist.PackageFormat/BulkPublishScript.cs`, `src/Consultologist.PackageFormat/RestorePinsScript.cs`, `scripts/restore-pins-v31.cs` and `scripts/bulk-publish-v31.cs` (their header comments, where they list outcomes and exit codes), `docs/customizable-workflow/registry-operations.md` ("The bulk publish", "Restoring the pins"), `docs/customizable-workflow/engine-v31.md` (`Admin/RestorePin`, `Admin/MigratePackage`), `D/10-migration-and-tools.md` §§ 1.5 and 1.7 where they describe these
- Test: `tests/V31Publish/ScriptsTests.cs`, `tests/V31Publish/RestorePinsScriptTests.cs` (`ScriptsTests.FakeEngine` answers as Task 3's routes do)

**Interfaces:**
- Consumes: Task 3's `pin changed` answer and the route's new reasons.
- Produces: `RestorePinsScript.AlreadyAt31Kind = "already at specVersion 31"`, `PinChangedKind = "pin changed"` (each after `NotPublishedPrefix`); `BulkPublishScript`'s exit 2 for D11.

- [x] **Step 1: Tests, failing.**
  - Bulk publish: `APublishRun_WithAPackageThatCouldNotBeRead_PublishesNothing` (`notRead` 2 and `--publish`: exit 2, no POST, no `pins-before-publish.json`, no record, no owners file, stderr says 2 could not be read); `ADryRun_WithAPackageThatCouldNotBeRead_ListsWhatItRead` (as today: every listed package sent with `publish: false`, exit 1, the warning); the existing `notRead` test at `ScriptsTests.cs` ~l.983 is split between those two; `APinChangedRow_IsRecorded_Exits1_AndIsNotCarried` (the engine answers `pin changed` with `newVersion` and `pin`: the row is in the record as answered, the line is printed, exit 1; a later run that does not list the package drops it); `OwnersLists_APinChangedPackage_UnderPublished`.
  - Restore: `ARowThatDidNotWrite_HasNoNewPin_AndThePinFound` (theory over the route's answers in a `--write` run: `changed` with a pin, `changed` with no pin, `not restored: the account has no pin.` and an `unknown` row: `newPin` is null in each; `foundPin` is the answer's pin where it has one, and present as null for `changed` without one); `ARestoredRow_HasItsNewPin_AndNoFoundPin`; `APreview_PrintsWhereEachPinWouldGo` (the printed line still ends `-> name@to: would restore`); `APackageAlreadyAt31InTheBulkRecord_IsReported_AndExits1` (the bulk record's latest row for a package with a saved entry is `not migrated: The package is already at specVersion 31.`: outcome `not published: already at specVersion 31`, not sent, exit 1, the other packages still sent); `APinChangedBulkRow_IsReported_AndLeavesTheExit`; `AnEarlierRecordsRows_AreCarriedAsWritten` (a `restored` row written before this change, with members in the earlier order, is carried byte for byte); `TheOutcomes_AreTheRoutes` still holds.
- [x] **Step 2: Run; fail. Step 3: Implement** D8–D11. The summary lines count the new outcomes as they count the others. **Step 4: Green.**
- [x] **Step 5: Docs.** `registry-operations.md`: the bulk publish stops a `--publish` run when a package could not be read, and what a dry run does; the `pin changed` outcome, what the operator does with it, and the rerun's conditional move; "Restoring the pins": the route's own check of the 31 version, the lost answer, `not published: already at specVersion 31` and `not published: pin changed`, the record's `newPin` and `foundPin` for every row, the exit codes. `engine-v31.md` and part 10 §§ 1.5, 1.7: the same facts where they describe the routes, the rerun and the rollback. Read the changed sections against each other.
- [x] **Step 6: Solution filter green; commit** (`Tests`, `PackageFormat`, `Scripts`, `Docs`), tick, push.

### Task 5: the job check can't stop after one page (ruling 4)

**Files:**
- Modify: `scripts/show-active-jobs.sh`, `tests/Scripts/fake-az.sh`, `tests/Scripts/ShowActiveJobsTests.cs`, `docs/DURABLE_JOBS.md` ("Draining before a release": "What the script says" and "Rolling back to an engine without the drain"), `docs/customizable-workflow/engine-v31.md` where it names the statuses counted

**Interfaces:**
- Produces: the hub filter `(Name eq 'ConsultGenerationOrchestrator' or Name eq 'ConsultGenerationOrchestratorV31') and (RuntimeStatus eq 'Running' or RuntimeStatus eq 'Pending' or RuntimeStatus eq 'Suspended')`; `FAKE_AZ_DIR/refused.log` (D14).

- [x] **Step 1: Tests, failing.** `AFullPageWithAnEmptyMarker_NoVerdict` (theory: the hub, the index; 1000 rows and `nextMarker` `{}`: exit 1, no stdout, one stderr line); `AFullPageWithAMarker_IsRead_AndItsLastPageEndsIt` (1000 rows with a marker, then a page of 1: the verdict counts 1001 where they are live); `ASuspendedJob_Holds` (theory: both orchestrators; `Wait: 1 job(s) running or due`); `ALiveJobWithNoIndexRow_Holds` (status shown is its runtime status); `A530JobPending_Holds`; `TheWindowArgument_UsageErrors` (theory: `--window` with no value, `abc`, `-5`, `1.5`, and an unknown argument: exit 2, no stdout, no call to `az`); `ABlobOutsideTheParkedFolder_IsNotChecked` (a listing that names `other/x.json`: the not-checked line, and the parked jobs seen before it still count); `AFailedBlobListing_IsNotChecked_ForEitherContainer` (theory: the first container's listing fails, the second's fails); `TheFakesRefusal_IsToldFromACannedFailure` (the fake run directly without `--auth-mode login`: exit 97 and a line in `refused.log`; with a `.fail` file: exit 1 and no `refused.log`). Replace `Assert.DoesNotContain("fake az:", run.Stderr)` by D14's check, and update `HubFilter` and `TheScript_NamesBothOrchestrators`.
- [x] **Step 2: Run; fail.**
- [x] **Step 3: Implement** D12, D13 in the script (keep its header comment true: the statuses, the full-page rule) and D14 in the fake.
- [x] **Step 4: Green.**
- [x] **Step 5: `docs/DURABLE_JOBS.md`.** "What the script says": `Suspended` counts; a full page with no continuation marker is a failed read. "Rolling back to an engine without the drain", **in the numbered steps themselves**: a step that reads the script's job lines before the deploy: a job the script marks `31` in its engine column that is asleep on its timer (listed as sleeping through the release) means **the rollback must not go ahead**, because it would wake on an engine without 31; wait for it to run and finish, or fix forward. Say that the last line alone does not show this: `Safe to release` can be printed with such a job listed. Keep the closing rule (after the first production 31 job, don't go back) and make the two agree.
- [x] **Step 6: Solution filter green; commit** (`Tests`, `Scripts`, `Docs`), tick, push.

### Task 6: the release steps check every instance (ruling 5)

**Files:**
- Modify: `docs/DURABLE_JOBS.md` ("The first engine release that includes the drain", the rollback's step that deploys, "Later releases" where it verifies), and every other place that relies on the earlier rule: `grep -rn "every instance\|HttpProbe\|five minutes" docs/DURABLE_JOBS.md docs/CONFIGURATION.md docs/customizable-workflow/engine-v31.md docs/customizable-workflow/registry-operations.md docs/customizable-workflow/package-format-v31/*.md`
- Test: any docs test that pins these sections (`grep -rn "every instance\|count every instance" tests/`), kept green

- [ ] **Step 1: The rule,** D15, written once in `DURABLE_JOBS.md` under its own heading ("Checking that every instance has been replaced") with the numbered checks, what starts the count again, the 10 minutes, and the sentence that it is a strong check, not proof, and why.
- [ ] **Step 2: Every place that relied on "after `Public/Engine` and `HttpProbe` answer, count every instance as replaced"** (the first release's steps 3–5, the rollback's deploy step, the script table's cells if they say so, `engine-v31.md` ~l.1034, part 09 § 3.6, `CONFIGURATION.md`'s hold section, index § 5 and part 10 if they state it) now states the rule or points to that heading; none keeps "wait at least five minutes" or "only then count every instance as replaced".
- [ ] **Step 3: Read the changed sections against each other:** no two say different things about how long the hold stays or what proves the instances replaced.
- [ ] **Step 4: Solution filter green; commit** (`Docs (#1575)`), tick, push.

---

## Recorded in the build

*(Each task adds what it chose that this plan does not state, and what it found.)*
- Task 1: the cards' `UseBrowserZoneAsync` and `SaveAsync` also return at once while `loading`, besides the disabled controls, so a click that reaches a handler anyway changes and writes nothing. The load's tidy-up (`saved`/inputs set from what was read, `loading = false`) runs in the `finally`, so a redirect, a cancelled read, a 403 and a failure all leave the loading state.
- Task 1: a timeout while saving Letter details is caught as a `TimeoutException` or an `OperationCanceledException` whose inner exception is a `TimeoutException`, before the generic catch; the Time zone card keeps its message. `TheAppliesOnlyTo31Notes_AreStyled` checks Help's note in the same test (it opens `/help` after `/profile` with the same mocked engine).
- Task 2: the fallback assertion was shown to fail once by injecting `console.warn('Layout algorithm elk is not registered. Using dagre as fallback.')` through `page.EvaluateAsync` before the assertion in `ARunDiagram_ShowsItsBoxesAndStates_UnderTheProductionPolicy`: every case failed with `Assert.Empty() Failure` listing the warning. The injection was removed; none is committed.
- Task 2: `KeyboardFocus_StaysInsideTheRunDiagram` found a real fault in the dialog: `dialog-focus.js`'s focusable selector matched `button` but the close control is a `fluent-button` custom element, so the trap's list was empty, Tab only re-focused the panel and the close button was never reachable by keyboard (Escape and the backdrop still closed it). Fixed by adding `fluent-button:not([disabled])` to the selector (no stored diagram or 31 golden changes). The fix is browser-only JavaScript, so no bUnit test can cover it; the browser test is its proof (red before, green after).
- Task 2: this Playwright version has no `RunAndWaitForRequestFailedAsync`, so `WithoutTheEngine_TheSectionIsAbsent` sets a `page.RequestFailed` handler (URL contains `/Public/Engine`) before the navigation and awaits it (30 s) before the `#glossary` wait.
- Task 2: `AClickOutsideTheRunDiagram_ClosesIt` clicks the title first (stays open), then 2 px inside the overlay's top-left corner, after asserting that point is outside the panel's box.
- Task 2: unlike D4, the dialog fix has no bUnit test, because it is in `dialog-focus.js`, which bUnit does not run; the browser test `KeyboardFocus_StaysInsideTheRunDiagram` fails without it and passes with it.
- Task 2: with the close button now in the trap's list, focus on open lands on the close button, the first focusable element in document order (`activate` focuses `focusable(panel)[0]`, falling back to the panel only when the list is empty), rather than on the panel. The keyboard test's inside check is `panel.contains(document.activeElement)`.
- Task 3: the real registry's read of a missing version's stamp (`V31RegistryWriter.ReadFileAsync` over `IRegistryFiles.TryReadAsync`) answers null rather than throwing, so `from` a version that does not exist has no 31 stamp and takes D6's first reason with no not-found handling; any registry fault is thrown (`AStorageFault_IsNotCaught` covers the stamp read). `RestorePin`'s rig reads the stamps through the real `V31RegistryWriter` over `FakeRegistry`.
- Task 3: `MovePinIfUnchangedAsync` answers `Moved` false when the first read already finds `name@<31 version>` (the pin is not exactly `name@from`), following the interface as written; the rerun cannot reach that case, since such a pin resolves to the 31 version and the run answers already at 31.
- Task 3: the `MigratePackageTests` rig keeps the owner's pin as the table does (an ETag per write, `Owner` for the owner's own write) behind the settings substitute, and its pin now resolves to the exact stored version by default (it resolved `latest` before); the rerun tests check that nothing is written since the first run (`AssertNothingWrittenByTheRerun`), as the rig's own check counts the first run's write. `ARerunOfAPinWrittenAsLatest_LeavesItAlone` covers `name@latest` and the name alone.
- Task 3: `RestorePin` reads the account's kind (`GetAccountKindAsync`, blank as null) after `to`'s checks, just before `from`'s stamp; `ARestore_TouchesNothingElse` now lists the publisher among what it holds and checks the one stamp read, no registry change and no latest-pointer call. No `tests/V31Publish` test changed or broke.
- Task 4: D11's line is `error: <n> of the accounts' active packages could not be read, so a --publish run publishes nothing; a dry run lists the rest. Nothing is sent, no file is written.` (exit 2), written right after the list is read, before the folder walk; so the folder check's note about unread packages is now reached by a dry run alone.
- Task 4: the bulk summary adds `, <n> pin changed` only when there is any (as `unknown`); the restore's adds `not published (already at specVersion 31)` and `not published (pin changed)` through `Counted`, as its other `not published` kinds. The bulk script's `pin changed` constant is `RestorePinsScript.PinChangedKind`, and `TheOutcomes_AreTheRoutes` holds it equal to `MigratePackage.PinChanged`.
- Task 4: `ScriptsTests.FakeEngine` now answers as Task 3's routes do: a `pin changed` answer has the owner's pin last; the restore refuses a `from` this engine did not publish (`Migrated`, filled by each publish) or one not migrated from `to`, before it reads the pin, and every `not restored` answer (a `RestoreOutcomes` one too) carries a null pin. No existing restore test changed.
- Task 4: found: a `pin changed` package that a later run no longer lists is not carried, so its folder then names no package and stops that run (exit 2); `APinChangedRow_IsRecorded_Exits1_AndIsNotCarried` removes the folder before the later run, and `registry-operations.md` tells the operator to set it aside. Added `APinChangedRow_NeverLowersAnExitOf2` (a fault after a `pin changed` row still exits 2).
- Task 4: `ARestoredRow_HasItsNewPin_AndNoFoundPin`, `APreview_PrintsWhereEachPinWouldGo` and `AnEarlierRecordsRows_AreCarriedAsWritten` passed before the change: they hold what stays (a carried row is a deep copy, compared by its compact JSON, as the record file is re-indented on write). For D10, the docs tell the operator to put back the bulk record kept from before the run that replaced the published row.
- Task 4 (review fix round 1): for a package reported `not published: already at specVersion 31`, the docs no longer say to put the earlier bulk record back whole, which would drop the rows of packages the later run published. They say to copy that package's own `published` row into the current record, after the `not migrated` row (or in its place). `APublishedRowCopiedAfterTheAlreadyAt31Row_IsSent` proves that the last row wins and that the package is sent and restored. D9's branch for a row that is neither `restored` nor `changed` but whose answer carried a pin as text has no test: `Admin/RestorePin` sends no such answer today (every `not restored` answer has a null pin, and a `would restore` row is written only by a preview, which writes no record), and the fake engine answers as the route does; the branch is there for an answer that does.
- Task 5: the fake appends `<reason>: <call>` to `refused.log`; `Run` asserts `Refused` is empty for every test (no test needed an opt-out, so there is none; `TheFakesRefusal_IsToldFromACannedFailure` runs the fake directly), and no existing test depended on a refusal. The window usage errors already held in the script. Found: `Admin/Drain`'s `producing` counts `Pending` and `Running` instances only (not `Suspended`, nor a running one asleep on a schedule or waiting for an update); the engine is unchanged and `DURABLE_JOBS.md` and `engine-v31.md` say so, and tell the operator to run the script too before a drain deploy.
