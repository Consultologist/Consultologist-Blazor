# specVersion 32 the refusal below 32 Implementation Plan (Milestone 40, area 20, fourth pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 20 in one plan. The owner ruled its sixteen points (R810 to R825), and R813 cut the area into four pull requests; this is the fourth. An independent reviewer, who did not write the draft, then read it against the sources; its findings are applied, and the owner ruled the nine points it raised (R826 to R834). A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27, and the owner ruled the points that reading raised (R869, R870; R863 from area 18's reading is built here). The section *Revisions* at the end lists what changed. Nothing of 32's code exists, so every line number is 31's, read on `m40-planning`.

## Context

Area 20 is four pull requests (R813): `plan-44-public-pins-and-packages.md`, `plan-45-wordings-and-profile-preview.md`, `plan-46-lists-contracts-and-release.md` and this plan. **The owner's runbook is in `plan-46`;** this plan builds what its section *The last step* needs.

R250 adds a last step to Milestone 40, after the switch and on the owner's word: no job starts below 32; the one account's own 31 package is migrated first, on its request; the two agents with the tool are deleted; the MCP app is stopped. R683 hangs a condition on it: real patient data is not processed until that step is done and no 31 job can start.

This plan builds the first part: **a setting that makes the engine refuse a job below 32, on every way a job can start.** The rest of the step is the owner's and the other agent's.

**It is built on `m40-build` without `plan-46`** (R833), although `plan-46` has the lower number: `plan-46`'s pull request is never merged by the build and is rebased last. **It is in the first release, with 32 off** (`plan-46`, runbook step 4), so the setting can be taken later with no new build.

The branch is written as `m40-area-20d`, into `m40-build`; the name is not checked against factoryctl. The build's runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, that runbook wins.

**Not this plan's:** setting the setting; migrating any account's package (A8); deleting the agents or stopping the MCP app; the rest of #1450 (Milestone 41: refusing publish at old versions, removing old load paths, the screens for old versions).

**Goal:** once the owner sets one setting, no job below 32 starts by any door, a clinician is told so before filling a form, and nothing already scheduled is destroyed by the refusal.

**Architecture:** the setting is read once at startup by shared code. The refusal sits in the one starter every door reaches, before either older path. Two places that do not pass the starter in time get their own check: Resume's start of a parked job, and Reschedule before it cancels. The shared route that names an account's current package carries the refusal, so Create shows it on load.

**Tech Stack:** .NET 10, Azure Functions isolated worker, Durable Functions, Blazor WebAssembly, xUnit, NSubstitute, bUnit, Playwright. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/09-migration-and-switch.md` § 12; `08-record-and-patient-data.md` § 13; `design-rulings.md` R141, R250, R683, R818, R819, R821, R824, R830, R833, R837 to R839, R863; `package-questions.md` P25; `migration-round.md` A8.

## Read for this plan (2026-12-27)

| Fact | Basis |
|---|---|
| Every door reaches one starter. Its callers: Create's start, Reschedule and Rerun; email intake; forms | read, `src/Consultologist.Api/Jobs/ConsultGenerationTransport.cs:265, 517, 628`; `Email/EmailIntakeProcessor.cs:322`; `Forms/FormsIntake.cs:265` |
| In the starter the release hold comes first, then the rate limiter, then the package is resolved, then 31's path, then the 5 to 30 path | read, `Jobs/ConsultGenerationJobStarter.cs:277-280, 300, 355-361, 368-372` |
| So a refusal placed after the package is resolved spends a unit of the rate limit, as a malformed reference does today | read, the comment at `:297-299` |
| Reschedule cancels and ends the old job, then calls the starter. For the release hold it already checks first, for that reason | read, `ConsultGenerationTransport.cs:464-472, 499-519` |
| Reschedule's new start reuses the old request, so the starter resolves the package again: from the request's reference, else the account's pin, else the default | read, `ConsultGenerationTransport.cs:517-519`; `ConsultGenerationJobStarter.cs:322-338` |
| A scheduled 31 job cannot be rescheduled today: its input does not read as the 5 to 30 type, so Reschedule answers 409 before it cancels anything | read, `ConsultGenerationTransport.cs:489-498`; `V31/ConsultGenerationOrchestratorV31.cs:25-40` |
| A start error with no arm in `StatusFor` answers 500, and a test fails for it | read, `ConsultGenerationTransport.cs:2727`; `tests/ConsultGenerationStartStatusTests.cs:84-92` |
| The job entity has no operation that ends a job that never started as failed: it has `Cancel`, `FailBlock` and `EndWaitingForUpdate` | read, `Jobs/ConsultGenerationState.cs:661, 1080, 1103` |
| `StartParkedAsync` is static and has two callers: Resume, and `ParkIfDrainingAsync` for a drain that ended between the check and the park. 31's frozen starter calls `ParkIfDrainingAsync` | read, `Jobs/AdminDrain.cs:82`; `Jobs/EngineDrain.cs:215-233, 241`; `V31/V31JobStarter.cs:277` |
| `WorkflowPackages/Current` answers the record `WorkflowPackageResponse`, whose members are written in PascalCase, nulls included; for a 31 package it is built by frozen code | read, `Workflow/WorkflowPackageModels.cs:186`; `AGENTS.md`, the casing trap |
| A 32 job is refused at its start when the engine serves another model version than its package pinned; the check is in 32's starter | read, `plan-13-catalogues-and-using.md`, D9 and its file list |
| Resume schedules each parked job by its orchestrator's name and never passes the starter. A parked job names its orchestrator | read, `Jobs/EngineDrain.cs:241-254, 198-208`; `Jobs/AdminDrain.cs:78-86` |
| A 5 to 30 job is parked in shared code; a 31 job inside 31's frozen starter | read, `ConsultGenerationJobStarter.cs:1192`; the freeze |
| A job asleep on a schedule sleeps up to seven days, in its own orchestration | read, `docs/DURABLE_JOBS.md:423` |
| Create asks the shared route `WorkflowPackages/Current` for the account's package, and 31's start checks from frozen code | read, `Workflow/WorkflowPackages.cs:64-66`; `V31/V31StartChecksRoute.cs:34, 65` |
| An email sender who is refused gets a reply built from the start's sender-safe detail | read, `Email/EmailIntakeProcessor.cs:405` |
| `Terminology__InfoUrl` is read by the terminology attestation, which the 5 to 30 path calls at two places | read, `Workflow/TerminologyAttestation.cs:28, 41`; `ConsultGenerationJobStarter.cs:1121, 1781` |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md`, `docs/customizable-workflow/package-format-v31/`.
- **The freeze:** nothing under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes (`V31FrozenTests`). Every change here is in shared code or the Web, but one in 32's own code (Task 2, R863).
- **With the setting unset, nothing changes:** every existing test stays green unchanged.
- **The builder runs nothing on dev or in production,** and merges, tags, releases and deploys nothing.
- **No account's package is migrated by anything here** (A8).
- **Fictional inputs only** in every test.
- **Signed commits, no AI attribution.** Subjects: `Api|Web|PackageFormat|Tests|Docs (M40 area 20): …`.
- **Every task ends green** (R331, R332): `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"`; Task 3 also runs `.github/scripts/run-e2e.sh` (run, never edited).
- **Every sentence here is a draft** and joins `plan-41`'s list in the task that adds it (R760).
- **R683's condition stands.** Held state: "build waits for 0.4.0" (R265).

## The setting (R818)

`Jobs__MinimumSpecVersion`. Unset means no minimum beyond admission. **The only value it takes is `32`.** Any other value stops the host at startup, with a sentence. So does `32` on a host that does not admit 32, since every job would then be refused.

**A build without this plan ignores the setting without a word.** So it is in every release from the first one with 32 off, and the release document says a release before that one must never be redeployed once the setting is set.

**Once real patient data is processed the setting is never unset** (R683). Its way back ends at the step where the owner confirms R683's condition (`plan-46`, step 32).

## Where the refusal reaches

| Way a job starts | What refuses it | What the caller gets |
|---|---|---|
| Create's start | the starter, after the package is resolved and before 31's path and the 5 to 30 path | the sentence, with a status the page already shows as a refusal |
| Email intake | the starter | the rejection reply, with the sentence as its sender-safe detail |
| Forms | the starter | the form door's refusal, with the sentence |
| Rerun of a job below 32 (R824) | the starter; nothing was cancelled | the sentence |
| Reschedule, when the new start would be below 32 | **a check before the cancel,** beside the release hold's, **on the version the new start would resolve** | the sentence; the scheduled job is left as it was |
| Resume, for a job parked below 32 | `StartParkedAsync`, by the orchestrator's name | see below |
| A job already asleep on a schedule | **nothing:** its orchestration is frozen code. The owner's step waits until none is left (R819) | it runs |

- **The refusal spends a unit of the rate limit,** since it comes after the limiter. It stores no file, signals no entity and starts no orchestration.
- **Nothing below 32 is parked once the setting is set,** since the refusal comes before either path's parking.
- **Reschedule's check asks what the starter would resolve,** not what the old job ran. The new start reuses the old request, and the starter resolves its package again; a check on the old job's version could pass and the starter then refuse after the cancel. So one function, `ResolveForStartAsync`, holds the starter's resolution (the request's reference, else the pin, else the default, to an exact version and its spec version), and both the starter and Reschedule call it. A scheduled 31 job never reaches the check: Reschedule already answers 409 for it before any cancel. So the check is live for a 5 to 30 scheduled job, and it is tested on one.
- **A job parked below 32 before the setting was set** is not scheduled at Resume (R837). Its job is ended as failed with the sentence, the parked row is forgotten, and Resume's answer counts it as `refused`. The runbook sets the setting with nothing parked, so this is a guard.
- **How Resume knows.** `StartParkedAsync` is static and keeps its four parameters, since `ParkIfDrainingAsync` calls it for a job the starter admitted a moment before. Resume calls a new overload that takes a gate, `Func<ParkedJob, CancellationToken, Task<string?>>`, answering a sentence to refuse with or `null`. `AdminDrain` builds the gate from `SpecVersionAdmission` and passes it. A parked job's spec version is read from its orchestrator's name: 5 to 30, 31 or 32.
- **How a parked job is ended.** The entity gets one new operation, `FailBeforeStart(string sentence)`, appended last: it ends the waiting state and sets the job failed with that sentence, as a start failure would have. No orchestration is scheduled for it.
- **A job parked at 32 across a model swap** (R863). The model and edition check is made at a job's start only (`plan-13`, D9; R224), and Resume does not pass the start. So the same gate, for a parked 32 job, calls 32's start check again with the job's pinned `requires`. A job that fails it is ended by `FailBeforeStart` with `plan-13`'s sentence for that refusal, and counted as `refused`. The check is 32's code, so the gate reaches it through a delegate that is registered only on a host that admits 32.
- **A 32 job asleep on a schedule across a model swap** (R863). Its orchestration is 32's, which is not frozen. After its timer and before its first node, 32's orchestration runs the same check in an activity; a job that fails it ends failed with the same sentence. A job below 32 asleep on a schedule is in frozen code and is not checked (R819).
- **Create shows the refusal on load** (R830). `GET WorkflowPackages/Current` gains a member on its record, written as the record's other members are: `StartRefusal: { Code, Sentence }`, `null` when a job on that package may start. For a 31 package the record is built by frozen code, so the shared route sets the member on the answer after that code returns (`with { StartRefusal = … }`), and no frozen file changes. The Web's reader reads `StartRefusal` or `startRefusal` and treats `null` as absent (`AGENTS.md`, the casing trap). Create draws the sentence in place of its inputs and draws no Start. A Web that does not know the member ignores it and is refused on submit.

## The draft sentence (for `plan-41`'s list)

"This workflow is at specVersion <n>, which no longer runs. Ask for it to be migrated to specVersion 32."

`clinician-sentences.md` already held a draft for this refusal, added 2026-12-25, under "Starting a job". Both wordings are in that one row since 2026-12-27 (R839), and the owner chooses at the sitting. The builder uses this plan's wording until then.

It names no package and no account, so it is safe for an email sender. R250 left its wording and its id to the sitting: the builder gives it the next free id in `v32/sentences.json` and adds the row to `sentence-review.md` in Task 1. **The submodule's commit is pinned in Task 2,** the first task whose code reads the sentence from the contract on a real path; until then Task 1's tests read a test copy. If the sitting was held before this plan is built, the row stays a draft for a later sitting, and the pull request says so.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The last step is a setting that takes only the value 32 | R818 |
| D2 | The refusal sits in the shared starter, before both older paths | the check, finding 5; read |
| D3 | Reschedule checks before it cancels | read, the release hold's precedent |
| D4 | Resume does not schedule a job parked below 32; it ends it as failed with the sentence and counts it | the check, finding 5; R837 |
| D4a | Resume checks a parked 32 job's model versions and editions again, and 32's orchestration checks them after a schedule's timer | R863 |
| D4b | Reschedule's check is on the version the new start would resolve | the second read, finding 6 |
| D5 | A rerun of a job below 32 gets the same refusal | R824 |
| D6 | A job asleep on a schedule is not refused; the owner's step waits | R819 |
| D7 | Create shows the refusal on load, through the shared current-package route | R830 |
| D8 | The builder reads what needs `Terminology__InfoUrl` at 32, and blocks if anything does | R821 |
| D9 | This plan is built without `plan-46` | R833 |

## Owner actions (not tasks)

The runbook is in `plan-46`, its section *The last step*. This plan's own: none before the merge. After Task 4 the owner reads the builder's answer on `Terminology__InfoUrl` before the runbook's step 33.

## Review Focus

1. **A job below 32 that still starts** → `WithTheSettingAt32_A31Start_IsRefused_OnEveryDoor` (a theory over Create, email, forms and rerun), `…_A5To30Start_IsRefused`, `AJobParkedBelow32_IsNotScheduledAtResume`, `WithTheSettingAt32_AStartBelow32_DuringADrain_IsRefused_AndNoParkedRowIsWritten` (Tasks 1 and 2).
2. **A scheduled job destroyed by the refusal** → `Reschedule_OfA5To30Job_WhoseNewStartWouldBeBelow32_IsRefused_AndNothingIsCancelled`; `Reschedule_OfA5To30Job_WhosePinNowNames32_IsNotRefusedByThisCheck`; `Reschedule_OfA31Job_Answers409_AsToday` (a guard) (Task 2).
2a. **A job run against a model it was not published for** (R863) → `AJobParkedAt32_WhoseModelVersionMoved_IsEndedWithTheModelSentence_AndCounted`; `A32JobAsleepAcrossAModelSwap_EndsFailed_BeforeItsFirstNode` (Task 2).
3. **A job refused before the owner says so** → `WithNoSetting_EveryStartIsAsToday`, **a guard: it passes before and after**; `ASettingThatIsNot32_StopsTheHost`; `TheSettingAt32_OnAHostThatDoesNotAdmit32_StopsTheHost` (Task 1).
4. **A 32 job refused** → `WithTheSettingAt32_A32JobStarts_OnEveryDoor` (Task 1).
5. **A clinician told only on submit, or a sender told too much** → `Create_ShowsTheRefusal_OnLoad_AndDrawsNoStart`, `TheEmailReply_HoldsTheSentence_AndNoPackageName` (Tasks 1 and 3).

---

### Task 1: The setting and the starter's refusal

**Files:**
- Modify: `src/Consultologist.Api/Workflow/SpecVersionAdmission.cs` (reads `Jobs:MinimumSpecVersion`; `MinimumSpecVersion`, `RefusalFor(int specVersion)`), `src/Consultologist.Api/Jobs/ConsultGenerationJobStarter.cs` (`ResolveForStartAsync` drawn out of `:322-338` with no change of behaviour; the refusal, after it and before `:355`), `src/Consultologist.Api/Jobs/ConsultGenerationState.cs` (one start error, appended last), `src/Consultologist.Api/Jobs/ConsultGenerationTransport.cs` (`StatusFor`, `:2727`: the new error's arm, 422 as `SpecVersionNotYetExecutable` has), `docs/CONFIGURATION.md`
- Submodule, pushed and not pinned: `external/consultologist-package-format` on `m40-build`, `v32/sentences.json`
- Modify: `docs/customizable-workflow/package-format-v32/sentence-review.md` and its index
- Test: `tests/V32Engine/MinimumSpecVersionTests.cs`, `tests/ConsultGenerationStartStatusTests.cs` (`NoRefusalFallsThroughToAServerError` must stay green; one test for the new arm)

**Interfaces:**
- Produces: `SpecVersionAdmission.MinimumSpecVersion : int?`; `SpecVersionAdmission.RefusalFor(int specVersion) : (string Code, string Sentence)?`; `ConsultGenerationJobStartError.BelowMinimumSpecVersion`; `ConsultGenerationJobStarter.ResolveForStartAsync(ConsultGenerationJobRequest request, string appUserId, CancellationToken) : Task<(WorkflowPackageRef? Exact, int? SpecVersion, ConsultGenerationJobStartOutcome? Refusal)>`, which Task 2's Reschedule check consumes.

- [ ] **Step 1:** Failing tests: Review Focus 1's first two, 3 and 4; `TheRefusal_StoresNoFile_SignalsNoEntity_AndStartsNoOrchestration`; `TheRefusal_SpendsOneUnit`; `ARerunOfA31Job_IsRefusedTheSameWay`; `TheEmailReply_HoldsTheSentence_AndNoPackageName`; `TheNewError_Answers422`; `ResolveForStart_AnswersWhatTheStarterResolvedBefore` (a guard over the existing start tests).
- [ ] **Step 2:** Implement. The package's version is read with `WorkflowPackageManifestJson.TryReadSpecVersion`, never by the 5 to 30 manifest model (`AGENTS.md`, the 31 `manifest.json` trap). Run; full suite. Commit.

### Task 2: Reschedule and Resume

**Files:**
- Modify: `src/Consultologist.Api/Jobs/ConsultGenerationTransport.cs` (after the job's own checks and before the cancel at `:499`: `ResolveForStartAsync` on the old request, then `RefusalFor`), `src/Consultologist.Api/Jobs/EngineDrain.cs` (a second `StartParkedAsync` that takes the gate; the four-parameter one unchanged), `src/Consultologist.Api/Jobs/AdminDrain.cs` (Resume builds the gate; its answer gains `refused`), `src/Consultologist.Api/Jobs/ConsultGenerationState.cs` (the entity operation `FailBeforeStart`, appended last), `src/Consultologist.Api/V32/` (the start check offered as the delegate Resume's gate calls, registered when 32 is admitted; the same check in an activity after a schedule's timer, in 32's orchestration), `src/Consultologist.Api/ApiServices.cs`; the package-format submodule pinned
- Test: `tests/V32Engine/MinimumSpecVersionTests.cs`, `tests/V32Scaffold/JobDoorsTests.cs`

- [ ] **Step 1:** Failing tests: Review Focus 2 and 2a; `AJobParkedBelow32_IsNotScheduledAtResume_IsEndedWithTheSentence_AndCounted`; `AJobParkedAt32_IsScheduledAsBefore`; `WithTheSettingAt32_AStartBelow32_DuringADrain_IsRefused_AndNoParkedRowIsWritten` (it fails until the refusal sits before the 5 to 30 path's parking; it replaces a test that was green on arrival); `FailBeforeStart_EndsTheWait_AndSetsTheJobFailedWithItsSentence`; `ParkIfDraining_StillStartsAJobWhoseDrainEnded` (a guard on the unchanged overload); `Resume_WithNoSetting_AndNoModelMoved_AnswersAsToday` (a guard).
- [ ] **Step 2:** Implement. `DurablePayloadReplayTests` must stay green: the new entity operation is added, none is renamed, and 32's orchestration gains an activity call only on the scheduled path. **If 32's orchestration cannot take a new activity call without breaking the replay of a 32 job in flight on dev, block** and report it; nothing of 32 is in flight in production before the switch. Run; full suite. Commit.

### Task 3: Create shows the refusal on load

**Files:**
- Modify: `src/Consultologist.Api/Workflow/WorkflowPackageModels.cs` (`WorkflowPackageResponse` gains `StartRefusal`, a last optional member, `null` by default, so frozen code that builds the record compiles unchanged), `src/Consultologist.Api/Workflow/WorkflowPackages.cs` (`GetCurrentAsync`, `:64`: sets it on the answer), the Web's reader of that answer under `src/Consultologist.Web/Services/`, `src/Consultologist.Web/Pages/Consults.razor`
- Test: `tests/V32Scaffold/PackageDoorsTests.cs`, `tests/Consultologist.Web.Tests/` (beside the Consults tests), `tests/Consultologist.Web.E2E.Tests/`

- [ ] **Step 1:** Failing tests: `Current_ForAPackageBelowTheMinimum_CarriesTheRefusal`; `Current_WithNoSetting_HasANullRefusal`; Review Focus 5's first; `AnAnswerWithoutTheMember_DrawsCreateAsToday`. The member is written as the record's other members are, PascalCase with the null written; the Web's reader reads either casing and treats a null value as absent (`AGENTS.md`, the casing trap). `A31PackagesAnswer_CarriesTheRefusal_ThoughFrozenCodeBuiltIt`; `TheReader_ReadsEitherCasing`.
- [ ] **Step 2:** Implement. The sentence is drawn where Create draws its inputs; no Remove or select is added, so no label trap is met. Run; full suite; `run-e2e.sh`. Commit.

### Task 4: `Terminology__InfoUrl`, the documents and the pull request

**Files:**
- Modify: `docs/customizable-workflow/engine-v32.md` ("Ending 31": the setting, where the refusal reaches, the job asleep on a schedule, the release that must not be redeployed, "never unset"), `docs/CONFIGURATION.md`

- [ ] **Step 1:** **Read what uses `Terminology__InfoUrl` on a 32 job's path, on the attestation route and in pin health** (R821). Today's readers are at `ConsultGenerationJobStarter.cs:1121` and `:1781`, on the 5 to 30 path. Write the answer in the pull request. **If anything at 32 needs it, block:** the owner then leaves it set at runbook step 33.
- [ ] **Step 2:** Write the documents. Run; full suite.
- [ ] **Step 3:** Open the pull request into `m40-build` with: the table *Where the refusal reaches*; the draft sentence and its id; Step 1's answer; that this branch does not hold `plan-46`. Commit.

---

## Verification (end to end)

1. Build and suite green at each task's end; `run-e2e.sh` green after Task 3; `V31FrozenTests` and `DurablePayloadReplayTests` green.
2. With no setting, every existing test is green unchanged.
3. With the setting at 32 on substitutes: a 31 and a 5 to 30 start are refused on Create, email, forms and rerun; a reschedule whose new start would be below 32 is refused with nothing cancelled; a job parked below 32 is ended at Resume; a 32 job starts on each door; Create shows the sentence on load.
4. Nothing of this plan is verified on dev or in production by the build.

## Not verified while planning (the builder reports, and stops where noted)

- Anything of 32's code: where `plan-01`'s V32 arm sits in the starter, and that the refusal can sit before it without changing a 32 start.
- Whether the starter knows the package's version before `:355` without loading it twice.
- What uses `Terminology__InfoUrl` at 32 (Task 4 reads it).
- 31's orchestrator's schedule path, which is frozen and was not read: that a job asleep cannot be refused is taken from the freeze.
- Whether any job of 5 to 30 is scheduled in production; `message-switch-facts.md` asks.
- Whether Create draws a 422 with this sentence as it draws `SpecVersionNotYetExecutable`'s today. If the page needs another status, Task 1 is a **block**.
- Where 32's start check and 32's orchestration's timer sit, and that the check can be called with a parked job's `requires` alone (R863). If it needs what only a start has, Task 2 is a **block**.
- Whether Durable's `ReadInputAs` answers null or throws for a 31 job's input at Reschedule; the 409 is read from the code, not run.
- The branch name against factoryctl.

## Names this plan invents

`Jobs__MinimumSpecVersion`, `MinimumSpecVersion`, `RefusalFor`, `BelowMinimumSpecVersion`, `ResolveForStartAsync`, `FailBeforeStart`, the gate's shape, `StartRefusal`, Resume's `refused`, one draft sentence, every test name, and the branch `m40-area-20d`. None is checked against factoryctl.

## Revisions

| Source | What changed from the first draft |
|---|---|
| R813, R833 | One of four plans; built without `plan-46`; in the first release |
| R818 | The setting takes only 32; it also stops a host that does not admit 32 |
| R819 | A job asleep on a schedule is waited for, not refused |
| R821 | The read of `Terminology__InfoUrl` is a step with a block |
| R824 | A rerun refused the same way |
| R830 | Create shows the refusal on load |
| The check, finding 5 | The refusal in the shared starter before both older paths; Reschedule checks before it cancels; Resume does not schedule a job parked below 32; a unit of the rate limit is spent, said; the setting never unset once real data is processed; a build without this plan ignores the setting, said |
| The check, finding 9 | The sentence gets an id and joins `plan-41`'s list in Task 1 |
| The check, finding 15 | `History_StillOpensA31Record` dropped as a test of this plan: nothing here touches History |
| R837, R838, R839 | Ruled after the revision: Resume ends a job parked below 32 as failed with the sentence and counts it; the setting on a host that does not admit 32 stops the host; the sentence is one row of `clinician-sentences.md` with the earlier draft |
| The second read, finding 6 | Reschedule's check is on the version the new start would resolve, through one function the starter also calls; tested on a 5 to 30 job, since a 31 job is already answered 409 before any cancel |
| The second read, finding 7 | `StatusFor`'s arm for the new error, with its test file, in Task 1 |
| The second read, finding 14 | The sentence's commit pinned in Task 2; the entity operation `FailBeforeStart` and its file; a gated overload of `StartParkedAsync`, built by Resume, with the old one unchanged; the test that was green on arrival replaced; the answer's casing as the record has it, set by the shared route after frozen code returns |
| R863 (area 18's reading) | Resume checks a parked 32 job's model versions and editions again, and 32's orchestration checks them after a schedule's timer; a failing job ends failed with `plan-13`'s sentence |
| R869, R870 | Rule `plan-44`'s script and route; nothing here changes for them |
| R883 | The block on the scheduled job's re-check stands (Task 2, Step 2): if 32's orchestration cannot take the activity call without breaking replay, the point returns to the owner |
