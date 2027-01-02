# specVersion 32 the refusal below 32 Implementation Plan (Milestone 40, area 20, fourth pull request, area id `20d`)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 20 in one plan. The owner ruled its sixteen points (R810 to R825), and R813 cut the area into four pull requests; this is the fourth. An independent reviewer, who did not write the draft, then read it against the sources; its findings are applied, and the owner ruled the nine points it raised (R826 to R834). A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27, and the owner ruled the points that reading raised (R869, R870; R863 from area 18's reading is built here). A third independent reader read it on 2026-12-27 as revised; its findings are applied. A fourth independent reader read it on 2026-12-28 and found Task 2 not buildable as written since R921: the copied orchestration tests met an activity nothing answered, and what a job that fails the new check ends as was not defined. Both are corrected, and the owner ruled the points that reading raised (R941 to R943, R945). A fifth independent reader read it on 2027-01-02 and found the fourth read's two faults gone and four small points, which are corrected; it needed no ruling of its own (R1012 and R1039 touch it). The section *Revisions* at the end lists what changed. Nothing of 32's code exists, so every line number is 31's, read on `m40-planning`.

## Context

Area 20 is four pull requests (R813): `plan-44-public-pins-and-packages.md`, `plan-45-wordings-and-profile-preview.md`, `plan-46-lists-contracts-and-release.md` and this plan. **The owner's runbook is in `plan-46`;** this plan builds what its section *The last step* needs.

R250 adds a last step to Milestone 40, after the switch and on the owner's word: no job starts below 32; the one account's own 31 package is migrated first, on its request (R977: its owner imports and publishes it); the agent `concept-extraction` is deleted and, of the agent `test-json`, only the versions that carry the tool, never version 49, which is 32's text writer, and never the agent (R1039, which changes the words of R250 and R978), the other eleven agents that carry the tool being the owner's to decide (R978); dev refuses below 32 first (R979); the MCP app is stopped. R683 hangs a condition on it: real patient data is not processed until that step is done and no 31 job can start.

This plan builds the first part: **a setting that makes the engine refuse a job below 32, on every way a job can start.** The rest of the step is the owner's and the other agent's.

**It is built before `plan-46`** (R945, which changes R833), although `plan-46` has the lower number: `plan-46` is built last, and its pull request is a draft that neither the build nor the driver merges. No area waits for `plan-46` (`BUILD-RUNBOOK.md`, "Area 20c"). **It is in the first release, with 32 off** (`plan-46`, runbook step 4), so the setting can be taken later with no new build.

**This plan is area `20d` of build `m40`** (R1012: the fourth plan of area 20; `plan-44` is `20`, `plan-45` `20b`, `plan-46` `20c`; the build runbook's section "Area 20c" names `20d` too). Its branch is `m40-area-20d`, into `m40-build`, and its issue is titled for that id (`M40 build, area 20d: …`). The build's runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, that runbook wins.

**Not this plan's:** setting the setting; migrating any account's package (A8); deleting the agents or stopping the MCP app; the rest of #1450 (Milestone 41: refusing publish at old versions, removing old load paths, the screens for old versions).

**Goal:** once the owner sets one setting, no job below 32 starts by any door, a clinician is told so before filling a form, and nothing already scheduled is destroyed by the refusal.

**Architecture:** the setting is read once at startup by shared code. The refusal sits in the one starter every door reaches, before either older path. Two places that do not pass the starter in time get their own check: Resume's start of a job parked below 32, and Reschedule before it cancels. **The model check of a 32 job is made once more in its own orchestration, by one activity** (R921, R941), since a model can move while a job waits. The shared route that names an account's current package carries the refusal, so Create shows it on load.

**Tech Stack:** .NET 10, Azure Functions isolated worker, Durable Functions, Blazor WebAssembly, xUnit, NSubstitute, bUnit, Playwright. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/09-migration-and-switch.md` § 12; `08-record-and-patient-data.md` § 13; `design-rulings.md` R141, R250, R683, R818, R819, R821, R824, R830, R162, R833, R837 to R839, R863, R883, R913, R921, R941 to R943, R945, R977 to R979, R1012, R1039; `package-questions.md` P25; `migration-round.md` A8. Also `design-rulings.md`, R970, R1072, R1101.

## Read for this plan (2026-12-27)

| Fact | Basis |
|---|---|
| Every door reaches one starter. Its callers: Create's start, Reschedule and Rerun; email intake; forms | read, `src/Consultologist.Api/Jobs/ConsultGenerationTransport.cs:265, 517, 628`; `Email/EmailIntakeProcessor.cs:322`; `Forms/FormsIntake.cs:265` |
| In the starter the release hold comes first, then the rate limiter, then the package is resolved, then 31's path, then the 5 to 30 path | read, `Jobs/ConsultGenerationJobStarter.cs:277-280, 300, 355-361, 368-372` |
| So a refusal placed after the package is resolved spends a unit of the rate limit, as a malformed reference does today | read, the comment at `:297-299` |
| Reschedule cancels and ends the old job, then calls the starter. For the release hold it already checks first, for that reason | read, `ConsultGenerationTransport.cs:464-472, 499-519` |
| Reschedule's new start reuses the old request, so the starter resolves the package's reference again: from the request's reference, else the account's pin, else the default | read, `ConsultGenerationTransport.cs:517-519`; `ConsultGenerationJobStarter.cs:327-352` |
| Those lines resolve the reference only. The exact version and its spec version are found later: inside 31's frozen starter, and then in `_packageStore.ResolveAsync` on the 5 to 30 path. A registry that cannot be read is answered `RegistryUnavailable`, "Workflow package registry is unavailable." | read, `ConsultGenerationJobStarter.cs:355-361, 368-372, 413-420` |
| The request's type is `ConsultGenerationRequest`; the start error enum, `ConsultGenerationJobStartError`, is in the starter's file | read, `Models/ConsultGenerationRequest.cs:8`; `ConsultGenerationJobStarter.cs:47` |
| A scheduled 31 job cannot be rescheduled today: its input does not read as the 5 to 30 type, so Reschedule answers 409 before it cancels anything | read, `ConsultGenerationTransport.cs:489-498`; `V31/ConsultGenerationOrchestratorV31.cs:25-40` |
| A start error with no arm in `StatusFor` answers 500, and a test fails for it | read, `ConsultGenerationTransport.cs:2727`; `tests/ConsultGenerationStartStatusTests.cs:84-92` |
| The job entity has `RecordStartFailure` for a job refused at its start. It seeds the state from the `Initialize` it is given, then sets the job `Failed` with `StartFailure` saying why and `FailureError` left `null`, stamps the storage, sets `CompletedAtUtc`, adds one history line ("Not started" from 31, "No document applies" below) and writes the index row; it does nothing on a frozen job | read, `Jobs/ConsultGenerationState.cs:269-290` |
| For a job whose state already exists the entity has `FailBlock`, `EndWaitingForUpdate` and `Cancel`, in that order in the file. `EndWaitingForUpdate` changes only a job whose status is the waiting one. None ends a waiting job as failed | read, `Jobs/ConsultGenerationState.cs:661, 1080-1094, 1103` |
| A parked job's entity is already initialised when it is parked | read, `Jobs/EngineDrain.cs:211-213`, the comment on `ParkIfDrainingAsync` |
| An orchestration that is drain-aware waits, after its schedule's timer, while the engine drains. The wait is shared code, `EngineDrainJobs.WaitWhileDrainingAsync`; each orchestrator calls it, and 31's calls it inside `if (input.DrainAware)` | read, `Jobs/EngineDrain.cs:182, 258-270`; `V31/ConsultGenerationOrchestratorV31.cs:98-101`; `docs/customizable-workflow/engine-v31.md`, "During a drain" |
| 31's orchestration, in order: the schedule's timer; the drain wait; `startedAtUtc` taken and the header's first entity call (`RecordV31Header`); `MarkRunning`; `load-plan`, whose input is `(PackageName, PackageVersion, ResolveHash, LockHash)` from the orchestration's input; a plan that does not load is finalized `Failed` with the refusal's sentence | read, `V31/ConsultGenerationOrchestratorV31.cs:92-131`; `V31/LoadPlanV31Activity.cs:12` |
| The test harness throws for an activity it was not told of. 31's job harness names each activity and answers `check-drain` unrecorded; `plan-01` copies it to `tests/V32Engine` | read, `tests/Engine/FakeOrchestrationContext.cs:208-211`; `tests/V31Engine/V31Job.cs`, its `.On(…)` list |
| `AJob_RunsToCompleted` holds that the header is the first entity call and that every activity call comes after it | read, `tests/V31Engine/OrchestratorV31Tests.cs:45-48` |
| `plan-37` names four failed endings of a 32 job, and after the finalize at each sends the clinician one message, at most one for a job, and none once a send was accepted | read, `plan-37-delivery-row-and-messages.md`, "A failed job's message" |
| `DurablePayloadReplayTests` holds the JSON shape of stored payloads; it says nothing of the order of an orchestration's calls | read, `tests/DurablePayloadReplayTests.cs:9-23`, by the fourth reader |
| An activity's name is the deployed contract, and one test holds every function name registered once | read, `AGENTS.md`; `tests/FunctionRegistrationTests.cs` |
| `EngineDrainJobs.StartParkedAsync` is static, answers `Task<bool>`, and has two callers: Resume, and `ParkIfDrainingAsync` for a drain that ended between the check and the park. 31's frozen starter calls `ParkIfDrainingAsync` | read, `Jobs/AdminDrain.cs:82`; `Jobs/EngineDrain.cs:215-233, 241`; `V31/V31JobStarter.cs:277` |
| `WorkflowPackages/Current` answers the record `WorkflowPackageResponse`, whose members are written in PascalCase, nulls included; for a 31 package it is built by frozen code | read, `Workflow/WorkflowPackageModels.cs:186`; `AGENTS.md`, the casing trap |
| A 32 job is refused at its start when the engine serves another model version than its package pinned; the check is in 32's starter | read, `plan-13-catalogues-and-using.md`, D9 and its file list |
| Resume schedules each parked job by its orchestrator's name and never passes the starter. A parked job names its orchestrator | read, `Jobs/EngineDrain.cs:241-254, 198-208`; `Jobs/AdminDrain.cs:78-86` |
| A 5 to 30 job is parked in shared code; a 31 job inside 31's frozen starter | read, `ConsultGenerationJobStarter.cs:1192`; the freeze |
| A job asleep on a schedule sleeps up to seven days, in its own orchestration | read, `docs/DURABLE_JOBS.md:423` |
| Create asks the shared route `WorkflowPackages/Current` for the account's package, and 31's start checks from frozen code | read, `Workflow/WorkflowPackages.cs:64-66`; `V31/V31StartChecksRoute.cs:34, 65` |
| An email sender who is refused gets a reply built from the start's sender-safe detail | read, `Email/EmailIntakeProcessor.cs:405` |
| `Terminology__InfoUrl` is read by the terminology attestation, which the 5 to 30 path calls at two places | read, `Workflow/TerminologyAttestation.cs:28, 41`; `ConsultGenerationJobStarter.cs:1121, 1781` |
| On the deployed build one thing reads `Terminology__InfoUrl`: `TerminologyAttestationClient`, with which the job starter stamps the edition and the server's build on every record, cached sixty minutes. Its value is the MCP app's public terminology route, so the stamp stops with the app. What reads it on a 32 job's path is still Task 4's to read, with its block (R821) | the other agent's read of 2026-12-28 (`other-agent-replies-2026-12-28.md`); not checked by the planning agent |
| Production holds no job in flight, scheduled or parked at any specVersion, and 13 agents' latest versions carried the SNOMED tool, two of them the engine's (`test-json`, `concept-extraction`). The dev app calls through the same two. **The count was made before version 49 of `test-json` was deployed:** that version has no tool and is 32's text writer, so the agent `test-json` is never deleted (R1039; `plan-46`, runbook step 35) | the same read; `plan-19-concept-nodes-replaced.md` |
| `plan-13` defines `public sealed record StartRefusal(string Sentence)` in `V32/V32StartChecks.cs`: what 32's start check gives for each refused model, service or detector. It is never written to a caller as JSON | read, `plan-13-catalogues-and-using.md`, D9 and Task 3's *Interfaces* |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md`, `docs/customizable-workflow/package-format-v31/`.
- **The freeze:** nothing under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes (`V31FrozenTests`). Every change here is in shared code or the Web, but two files of 32's own code (Task 2: the new activity and the orchestrator; R921, R941).
- **With the setting unset, nothing changes for a job below 32 or in shared code:** every existing test of shared code and of 31 stays green unchanged. **32's orchestration gains one activity whatever the setting** (R921, R941), so the V32 job harness is changed and the copied V32 tests that pin an orchestration's calls are turned, in Task 2, each one named there (R943).
- **The builder runs nothing on dev or in production,** and merges, tags, releases and deploys nothing.
- **No account's package is migrated by anything here** (A8).
- **Fictional inputs only** in every test.
- **Commits are signed by the build user's key and their subjects follow the runbook's** (`plan-03`'s Global Constraints; `BUILD-RUNBOOK.md`, "Commits"); no AI attribution. Nothing is merged, tagged, released or deployed by the session.
- **Every task ends green** (R331, R332): `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"`; Task 3 also runs `.github/scripts/run-e2e.sh` (run, never edited).
- **Every sentence here is a draft** and joins `plan-41`'s list in the task that adds it (R760).
- **R683's condition stands.** Held state: "build waits for 0.4.0" (R265).

## The setting (R818)

`Jobs__MinimumSpecVersion`. Unset means no minimum beyond admission. **The only value it takes is `32`.** Any other value stops the host at startup, with a sentence. So does `32` on a host that does not admit 32, since every job would then be refused.

**A build without this plan ignores the setting without a word.** So it is in every release from the first one with 32 off, and the release document says a release before that one must never be redeployed once the setting is set.

**Once real patient data is processed the setting is never unset** (R683). Its way back ends at the step where the owner confirms R683's condition (`plan-46`, runbook step 34).

## Where the refusal reaches

| Way a job starts | What refuses it | What the caller gets |
|---|---|---|
| Create's start | the starter, after the package is resolved and before 31's path and the 5 to 30 path | the sentence, with a status the page already shows as a refusal |
| Email intake | the starter | the rejection reply, with the sentence as its sender-safe detail |
| Forms | the starter | the form door's refusal, with the sentence |
| Rerun of a job below 32 (R824) | the starter; nothing was cancelled | the sentence |
| Reschedule, when the new start would be below 32 | **a check before the cancel,** beside the release hold's, **on the version the new start would resolve** | the sentence; the scheduled job is left as it was |
| Resume, for a job parked below 32 | `EngineDrainJobs.StartParkedAsync`'s new overload, by the orchestrator's name | see below |
| A job already asleep on a schedule | **nothing:** its orchestration is frozen code. The owner's step waits until none is left (R819) | it runs |

- **The refusal spends a unit of the rate limit,** since it comes after the limiter. It stores no file, signals no entity and starts no orchestration.
- **Nothing below 32 is parked once the setting is set,** since the refusal comes before either path's parking.
- **Reschedule's check asks what the starter would resolve,** not what the old job ran. The new start reuses the old request, and the starter resolves its package again; a check on the old job's version could pass and the starter then refuse after the cancel. So one function, `ResolveForStartAsync`, holds the starter's resolution, and both the starter and Reschedule call it. It has two parts. **The first is drawn out of `:327-352` with no change of behaviour:** the reference (the request's, else the pin, else the default), with the two refusals those lines give today. **The second is new: one registry read that turns that reference into an exact version and its spec version,** before 31's path. Neither older path makes that read at that place today, so it is made **only when the setting is set**: with the setting unset the function is called with `readVersion: false`, answers no exact version, and no request reaches the registry that did not before. When the read fails the start is refused as a registry failure is today (`RegistryUnavailable`, with today's sentence), and at Reschedule that refusal comes before the cancel. **With the setting unset, 31's starter and the 5 to 30 path are handed the reference as written,** so each resolves as it does today. **With the setting set, every path is handed the exact reference the read gave** (R943). Otherwise, for `name@latest`, an account's publish of a version below 32 between this read and the path's own could move `latest`, and 31's path would start a job the check had passed; R683's condition is that no job below 32 can start. A scheduled 31 job never reaches the check: Reschedule already answers 409 for it before any cancel. So the check is live for a 5 to 30 scheduled job, and it is tested on one.
- **A job parked below 32 before the setting was set** is not scheduled at Resume (R837). Its job is ended as failed with the sentence, the parked row is forgotten, and Resume's answer counts it as `refused`. The runbook sets the setting with nothing parked, so this is a guard.
- **How Resume knows.** `EngineDrainJobs.StartParkedAsync` is static and keeps its four parameters and its `Task<bool>`, since `ParkIfDrainingAsync` calls it for a job the starter admitted a moment before. Resume calls a new overload that takes a gate, `Func<ParkedJob, CancellationToken, Task<string?>>`, answering a sentence to refuse with or `null`. `AdminDrain` builds the gate from `SpecVersionAdmission` and passes it. Whether a parked job is below 32 is read from its orchestrator's name: the 5 to 30 one, 31's or 32's. **The sentence names no version (R1072), so the gate needs no number for it** and reads no entity to find one: the name says below 32 or not, and every job below 32 is refused with the one sentence. **The gate passes `RefusalFor` 30 for a parked job on the 5 to 30 orchestrator and 31 for one on 31's; the number is used only for the comparison with 32 (R1104).**
- **How a parked job is ended.** The entity gets one new operation, `FailBeforeStart(string sentence)`, appended last. `RecordStartFailure` cannot be used: it seeds the state from an `Initialize` the caller gives, and a parked job's state already exists and must not be seeded again. `FailBeforeStart` does nothing on a frozen job and nothing on a job whose status is not the waiting one, as `EndWaitingForUpdate` does nothing there. Otherwise it does what `RecordStartFailure` does at `:278-290`, line for line, without the seed: status `Failed`; `StartFailure` the sentence; `FailureError` left `null`; the same storage stamp; `CompletedAtUtc`; one history line; the index row written. **The history line is this operation's own (R970):** `RecordStartFailure` would write "No document applies" for a 5 to 30 job, which reads wrongly beside this plan's sentence, so `FailBeforeStart` writes the draft title "Not started: this version no longer runs" for a job of any version below 32, a draft for the sitting, added to `sentence-review.md` and its index in Task 2, the task that writes `FailBeforeStart`: `plan-41`'s `EveryListedFile_YieldsTheRowsTheIndexCounts` holds each row's `built` text to its file, so a row added before its code fails. No orchestration is scheduled for it.
- **A job parked at 32 is scheduled at Resume as before** (R941, which changes R863's wording). Resume's gate keeps only the below-32 half: it does not load a 32 package and makes no model check. A parked 32 job that Resume schedules passes the drain wait at once and meets `check-start-v32` in its own orchestration (the next point), so one cause has one check and one ending. Shared `AdminDrain` then needs nothing of 32's.
- **Every 32 job checks its models, services and detectors again, in its own orchestration** (R921, R941). The model and edition check is made at a job's start only (`plan-13`, D9; R224), and a model swap happens inside a drain (R778), while jobs wait. 32's orchestration is not frozen, so it runs the same check once more in a new activity, `check-start-v32`.
  - **Where:** after the schedule's timer and the drain wait, **after the header's first call and `MarkRunning`, and before `load-plan-v32`.** Every 32 job passes that place once, scheduled or not, parked or not, whether or not it waited in the drain. It stands outside the `if (input.DrainAware)` that holds the wait. A check made before the wait would read the old model version, and the job would then run on the new one.
  - **Why after the header:** a job that is final with no header and no `startedAtUtc` is a state 31 reaches only through its `catch`. With the header written first, a job that fails the check has the same record a job whose plan does not load has.
  - **What it is given:** `load-plan`'s input, taken from the orchestration's input: the package's name and version and the two hashes. It loads the stored `resolve.json` as `load-plan-v32` does and calls 32's start check on it, through `plan-40`'s `StartCheckOnResolve`. It answers the refusal's sentence, or `null`.
  - **How a failing job ends:** through the orchestration's own failed ending, exactly as the plan-not-loaded ending does (31's is `FinalizeAsync(…, Failed, <sentence>, …)` at `:127-131`), with `plan-13`'s sentence for that refusal in `FailureError`. **It is a fifth failed ending beside `plan-37`'s four, with the clinician's message:** after the finalize the orchestrator makes `plan-37`'s one send for a failed job, under the same two flags (at most one message; none once a send was accepted). `plan-37` is built before this plan, so this task adds the fifth place and its case to `plan-37`'s test.
  - **What it costs:** one more activity for each 32 job, a read of the stored `resolve.json` and of the host's settings, with no call to a model or a service; it is not counted among a job's calls or instances (R138, R140), since it produces nothing. A job below 32 is in frozen code and is not checked (R819).
- **A 32 job accepted during a model swap's drain ends failed** (R942). A job is parked with the version resolved when it was submitted. After `plan-40`'s script has run inside that drain, that version is no longer for this engine, so at Resume the job is scheduled, fails `check-start-v32` and ends failed, and its clinician or sender gets the failed job's message. A scheduled job whose timer ended in that drain ends the same way. **Each such job must be started again by its owner;** `plan-40`'s script prints how many are parked before Resume, and `engine-v32.md` says it plainly.
- **Create shows the refusal on load** (R830). `GET WorkflowPackages/Current` gains a member on its record, written as the record's other members are: the member `StartRefusal`, whose type is a new record, **`StartRefusalResponse(string Code, string Sentence)`**, `null` when a job on that package may start. **`StartRefusalResponse` is a response member's type and is not `plan-13`'s `StartRefusal(string Sentence)`** (`V32/V32StartChecks.cs`), which is the result of 32's start check and is never sent to a caller. The two are different types in different files, neither is built from the other, and this plan uses `plan-13`'s only where it says "`plan-13`'s sentence" (`check-start-v32`). `StartRefusalResponse` is declared beside `WorkflowPackageResponse`, and its two values are `RefusalFor`'s. For a 31 package the record is built by frozen code, so the shared route sets the member on the answer after that code returns (`with { StartRefusal = new StartRefusalResponse(…) }`), and no frozen file changes. The JSON key is the member's name: the Web's reader reads `StartRefusal` or `startRefusal` and treats `null` as absent (`AGENTS.md`, the casing trap). Create draws the sentence in place of its inputs and draws no Start. A Web that does not know the member ignores it and is refused on submit.

## The draft sentence (for `plan-41`'s list)

"This workflow is in an older format that no longer runs. Ask the operator to migrate it."

**Ruled 2027-01-02 (R1072), and built by this plan from the start (R1101).** It replaces this plan's first draft, "This workflow is at specVersion <n>, which no longer runs. Ask for it to be migrated to specVersion 32.", and the earlier draft that `clinician-sentences.md` held in the same row under "Starting a job" (R839): the one says "specVersion" to a clinician, the other names the package (R973). It is still a draft for slice 6, whose second pass reads it after the build. **It has no placeholder:** no version, of the job or of the engine, is written into it, and it is the same sentence for every job below 32 on every door.

It names no package and no account, so it is safe for an email sender. R250 left its wording and its id to the sitting; the wording is ruled since (R1072), and the id is the builder's: the builder gives it the next free id in `v32/sentences.json` and adds the row to `sentence-review.md` in Task 1. **The submodule's commit is pushed and pinned in Task 1:** that task puts the refusal in the starter, which every door reaches, so its own commit holds a live path that reads the sentence from the contract. **The builder builds the wording above, byte for byte** (R1101): it does not wait for a sitting, and it does not wait for `sentence-review.md` to hold the wording. If that document holds another wording for this refusal when this plan is built, the builder says so in the pull request. **A wording for this refusal that names the package or its version is a block:** the earlier draft in `clinician-sentences.md` did, this plan's `TheEmailReply_HoldsTheSentence_AndNoPackageName` holds that the reply to an email sender names no package, and an account's package name holds the account's id (R973); which gives way is the owner's to rule. R1072's wording names neither.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The last step is a setting that takes only the value 32 | R818 |
| D2 | The refusal sits in the shared starter, before both older paths | the check, finding 5; read |
| D3 | Reschedule checks before it cancels | read, the release hold's precedent |
| D4 | Resume does not schedule a job parked below 32; it ends it as failed with the sentence and counts it | the check, finding 5; R837 |
| D4a | 32's orchestration checks a job's model versions and editions once more, for every 32 job, by one activity after the header's first call and `MarkRunning` and before the plan is loaded. A job that fails ends through the orchestration's failed ending, as a fifth ending with the clinician's message. Resume's gate makes no model check | R921, R941, which changes R863's wording; the fourth read, finding 3 |
| D4c | `ResolveForStartAsync` reads the registry for the exact version only when the setting is set | the third read, finding 7 |
| D4b | Reschedule's check is on the version the new start would resolve | the second read, finding 6 |
| D5 | A rerun of a job below 32 gets the same refusal | R824 |
| D6 | A job asleep on a schedule is not refused; the owner's step waits | R819 |
| D7 | Create shows the refusal on load, through the shared current-package route | R830 |
| D8 | The builder reads what needs `Terminology__InfoUrl` at 32, and blocks if anything does | R821 |
| D9 | This plan is built before `plan-46`, which is built last | R945, which changes R833 |
| D10 | With the setting set, every path is handed the exact reference; with it unset, the reference as written | R943; the fourth read, finding 9 |
| D11 | The V32 job harness answers `check-start-v32` recorded, with `null`; the copied tests that pin an orchestration's calls are listed and turned in Task 2 | R943; the fourth read, finding 2 |
| D12 | No block on replay: dev is drained before the deploy that carries this plan | R943, which ends what R883 kept; `plan-37`'s and `plan-09`'s dev rule |
| D13 | `engine-v32.md`'s section "Ending 31" is created here; `plan-46`, built after, adds the runbook's last steps to it | R945 |

## Owner actions (not tasks)

The runbook is in `plan-46`, its section *The last step*. **Before the build, and so first in time:** approve the plan once it is on `main`, by its own id (R1012): `sudo factoryctl add area m40 20d`, then `sudo factoryctl add plan m40 20d <this file's path>`; `add plan` on `20`, `20b` or `20c` would replace that plan's pin. Create its issue (`M40 build, area 20d: …`, label `m40-area`). This plan's own otherwise: none before the merge. After Task 4 the owner reads the builder's answer on `Terminology__InfoUrl` before the runbook's step 35. **Before the deploy of this plan to dev, dev is drained** (D12): a 32 job past the new activity's place at the deploy would fail its replay.

## Review Focus

1. **A job below 32 that still starts** → `WithTheSettingAt32_A31Start_IsRefused_OnEveryDoor` (a theory over Create, email, forms and rerun), `…_A5To30Start_IsRefused`, `AJobParkedBelow32_IsNotScheduledAtResume`, `WithTheSettingAt32_AStartBelow32_DuringADrain_IsRefused_AndNoParkedRowIsWritten` (Tasks 1 and 2).
2. **A scheduled job destroyed by the refusal** → `Reschedule_OfA5To30Job_WhoseNewStartWouldBeBelow32_IsRefused_AndNothingIsCancelled`; `Reschedule_OfA5To30Job_WhosePinNowNames32_IsNotRefusedByThisCheck`; `Reschedule_OfA31Job_Answers409_AsToday` (a guard) (Task 2).
2a. **A job run against a model it was not published for** (R921, R941) → `AJobParkedAt32_WhoseModelVersionMoved_IsScheduledAtResume_AndEndsFailedInItsOwnOrchestration`; `A32JobAsleepAcrossAModelSwap_EndsFailed_BeforeItsPlanIsLoaded`; `A32JobWhoseTimerEndsDuringADrain_IsCheckedAfterTheDrainWait_NotBefore`; `A32JobThatWasWaitingInADrainWhenTheModelMoved_EndsFailed_BeforeItsPlanIsLoaded` (not scheduled); `Every32Job_RunsTheCheckOnce_AfterTheHeader_AndBeforeLoadPlan` (a job that never waited still runs it, and passes; a job with `DrainAware` false runs it too); `A32JobThatFailsTheCheck_HasItsHeader_AndFailureErrorIsTheModelSentence`; `A32JobThatFailsTheCheck_GetsTheFailedJobMessage_Once` (Task 2).
3. **A job refused before the owner says so** → `WithNoSetting_EveryStartIsAsToday`, **a guard: it passes before and after**; `ASettingThatIsNot32_StopsTheHost`; `TheSettingAt32_OnAHostThatDoesNotAdmit32_StopsTheHost` (Task 1).
4. **A 32 job refused** → `WithTheSettingAt32_A32JobStarts_OnEveryDoor` (Task 1).
5. **A clinician told only on submit, or a sender told too much** → `Create_ShowsTheRefusal_OnLoad_AndDrawsNoStart`, `TheEmailReply_HoldsTheSentence_AndNoPackageName` (Tasks 1 and 3).

---

### Task 1: The setting and the starter's refusal

**Files:**
- Modify: `src/Consultologist.Api/Workflow/SpecVersionAdmission.cs` (reads `Jobs:MinimumSpecVersion`; `MinimumSpecVersion`, `RefusalFor(int specVersion)`), `src/Consultologist.Api/Jobs/ConsultGenerationJobStarter.cs` (`ResolveForStartAsync`: its first part drawn out of `:327-352` with no change of behaviour, its second part the new registry read, made only when the setting is set; the refusal, after it and before `:355`; with the setting set, the exact reference handed to each path, D10; one member of `ConsultGenerationJobStartError`, at `:47`, appended last), `src/Consultologist.Api/Jobs/ConsultGenerationTransport.cs` (`StatusFor`, `:2727`: the new error's arm, 422 as `SpecVersionNotYetExecutable` has), `docs/CONFIGURATION.md`
- Submodule, pushed and pinned in this task: `external/consultologist-package-format` on `m40-build`, `v32/sentences.json` (the refusal's sentence, with the next free id)
- Modify: `docs/customizable-workflow/package-format-v32/sentence-review.md` and its index (the refusal's row; the history line's row is Task 2's)
- Test: `tests/V32Engine/MinimumSpecVersionTests.cs`, `tests/ConsultGenerationStartStatusTests.cs` (`NoRefusalFallsThroughToAServerError` must stay green; one test for the new arm)

**Interfaces:**
- Produces: `SpecVersionAdmission.MinimumSpecVersion : int?`; `SpecVersionAdmission.RefusalFor(int specVersion) : (string Code, string Sentence)?`; `ConsultGenerationJobStartError.BelowMinimumSpecVersion`; `ConsultGenerationJobStarter.ResolveForStartAsync(ConsultGenerationRequest request, string appUserId, bool readVersion, CancellationToken) : Task<StartResolution>`, with `StartResolution(WorkflowPackageRef? AsWritten, WorkflowPackageRef? Exact, int? SpecVersion, ConsultGenerationJobStartOutcome? Refusal)`, which Task 2's Reschedule check consumes. With `readVersion` false, `Exact` and `SpecVersion` are `null` and the registry is not read. The starter and Reschedule pass `MinimumSpecVersion != null`.

- [ ] **Step 1:** Failing tests: Review Focus 1's first two, 3 and 4; `TheRefusal_StoresNoFile_SignalsNoEntity_AndStartsNoOrchestration`; `TheRefusal_SpendsOneUnit`; `ARerunOfA31Job_IsRefusedTheSameWay`; `TheEmailReply_HoldsTheSentence_AndNoPackageName`; `TheNewError_Answers422`; `ResolveForStart_AnswersWhatTheStarterResolvedBefore` (a guard over the existing start tests); `WithNoSetting_TheStarterMakesNoRegistryReadItDidNotMakeBefore` (the registry substitute's received calls are the same with and without this plan's code); `WithTheSettingAt32_ARegistryThatCannotBeRead_RefusesAsRegistryUnavailable_AndNothingStarts`; `WithNoSetting_The31Starter_IsHandedTheReferenceAsWritten` (a guard); `WithTheSettingAt32_A32Start_IsHandedTheExactReference` (R943); `WithTheSettingAt32_ALatestThatMovesBelow32AfterTheRead_StartsNoJobBelow32` (the registry substitute answers a 32 version to the read and a 31 one to any later read of `latest`).
- [ ] **Step 2:** Implement. The package's version is read with `WorkflowPackageManifestJson.TryReadSpecVersion`, never by the 5 to 30 manifest model (`AGENTS.md`, the 31 `manifest.json` trap). Run; full suite. Commit.

### Task 2: Reschedule and Resume

**Interfaces:**
- Consumes: `ResolveForStartAsync` and `StartResolution` (Task 1); `plan-40`'s shared delegate `StartCheckOnResolve` (`Workflow/StartCheckOnResolve.cs`), registered only on a host that admits 32, which the new activity calls and which `plan-44` consumes too; 32's stored-plan load, as `load-plan-v32` makes it (`plan-01`); `plan-37`'s failed-job send and its two flags (`failedMessageTried`, the host's `AnySendAccepted`), with its test `AFailedJob_IsFinal_BeforeItsMessageIsTried`.
- Produces: `EngineDrainJobs.StartParkedAsync(DurableTaskClient, IEngineDrain, ParkedJob, Func<ParkedJob, CancellationToken, Task<string?>> gate, CancellationToken) : Task<ParkedStart>` with `enum ParkedStart { Started, AlreadyStarted, Refused }` (the gate refuses only a job below 32); `ConsultGenerationJobEntity.FailBeforeStart(string sentence)`; the activity `check-start-v32`, with `CheckStartV32Input(string PackageName, string PackageVersion, string ResolveHash, string LockHash)`, the members of `load-plan`'s input, and `CheckStartV32Result(string? Refusal)`, the refusal's sentence or `null`.

**Files:**
- Modify: `src/Consultologist.Api/Jobs/ConsultGenerationTransport.cs` (after the job's own checks and before the cancel at `:499`: `ResolveForStartAsync` on the old request, then `RefusalFor`), `src/Consultologist.Api/Jobs/EngineDrain.cs` (a second `StartParkedAsync` that takes the gate; the four-parameter one unchanged), `src/Consultologist.Api/Jobs/AdminDrain.cs` (Resume builds the gate; its answer gains `refused`), `src/Consultologist.Api/Jobs/ConsultGenerationState.cs` (the entity operation `FailBeforeStart`, appended last; in `ConsultGenerationActivityNames`, `CheckStartV32 = "check-start-v32"`, beside the other 32 names), `src/Consultologist.Api/V32/CheckStartV32Activity.cs` (new: it loads the stored `resolve.json` its input names and calls the start check; `[Function("check-start-v32")]`), `src/Consultologist.Api/V32/ConsultGenerationOrchestratorV32.cs` (the activity called on every path, after the header's first call and `MarkRunning`, outside the `if` that holds the drain wait, and before `load-plan-v32`; on a sentence, the finalize of the plan-not-loaded ending and then `plan-37`'s failed-job send), `src/Consultologist.Api/ApiServices.cs`, `tests/FunctionRegistrationTests.cs` (`EveryFunctionName_IsRegisteredOnce` gains `check-start-v32`), `docs/customizable-workflow/package-format-v32/sentence-review.md` and its index (the row for `FailBeforeStart`'s history line, R970). The package-format submodule is not touched here: Task 1 pinned it
- Modify, tests: `tests/V32Engine/V32Job.cs`, the copy of 31's job harness (`plan-01`, Task 7): it answers `check-start-v32` **recorded, with a `null` refusal,** so a test can count it and a test of a refusal can override it; without that every copied orchestration test throws "The test answers no activity" (the fourth reader counted 97 uses of 31's harness in six files, and later plans add more on the copy)
- Test: `tests/V32Engine/MinimumSpecVersionTests.cs`, `tests/V32Scaffold/JobDoorsTests.cs`

**Earlier plans' tests this task turns** (R943). The builder searches `tests/V32*` for every test that pins the calls of 32's orchestration (the first activity's name, the count of activity calls, a list of calls in order) and turns each, listing them in the pull request. Known from 31's set: none that holds "the header before every activity" turns, since the new activity comes after the header (`OrchestratorV31Tests.cs:45-48` and its V32 copy stay true). `plan-37`'s `AFailedJob_IsFinal_BeforeItsMessageIsTried` gains the fifth ending. A copied test that fails for any other reason is a **block**.

- [ ] **Step 1:** Failing tests: Review Focus 2 and 2a; `AJobBelow32_EndedAtResume_HasItsOwnHistoryLine_AndNotNoDocumentApplies` (R970); `AJobParkedBelow32_IsNotScheduledAtResume_IsEndedWithTheSentence_AndCounted`; `AJobParkedAt32_IsScheduledAsBefore`; `ResumesGate_LoadsNo32Package_AndMakesNoModelCheck`; no new test for the copied orchestration tests: the run of `tests/V32Engine`, green with the harness answering the check, is the proof; `WithTheSettingAt32_AStartBelow32_DuringADrain_IsRefused_AndNoParkedRowIsWritten` (it fails until the refusal sits before the 5 to 30 path's parking; it replaces a test that was green on arrival); `FailBeforeStart_EndsTheWait_AndSetsTheJobFailedWithItsSentence`; `FailBeforeStart_SetsWhatRecordStartFailureSets_ButSeedsNothing` (each member named above, on a job at 5 to 30 and on one at 32); `FailBeforeStart_OnAJobThatIsNotWaiting_ChangesNothing`; `TheParkedSentence_IsTheOneRefusalSentence_ForA5To30JobAndA31Job_AndNamesNoVersion` (R1072; it takes the place of a test that held the entity's spec version in the sentence); `Reschedule_WhenTheRegistryCannotBeRead_IsRefused_AndNothingIsCancelled`; `ParkIfDraining_StillStartsAJobWhoseDrainEnded` (a guard on the unchanged overload); `Resume_WithNoSetting_AndNoModelMoved_AnswersAsToday` (a guard).
- [ ] **Step 2:** Implement. `DurablePayloadReplayTests` must stay green: the new entity operation is added and none is renamed. That test holds stored payloads' shape and says nothing of the order of calls. **A 32 orchestration that has passed the new activity's place when this plan is deployed would fail its replay; one still at its timer or in the drain wait would not.** So no test is asked to judge it and there is no block here (R943): dev is drained before the deploy (D12; Owner actions), as `plan-37` and `plan-09` rule for their own new calls, and 32 is not in production at the first release, which carries this plan. Run; full suite. Commit.

### Task 3: Create shows the refusal on load

**Interfaces:**
- Produces: `public sealed record StartRefusalResponse(string Code, string Sentence)` in `Workflow/WorkflowPackageModels.cs`; `WorkflowPackageResponse.StartRefusal : StartRefusalResponse?`.
- Consumes: `SpecVersionAdmission.RefusalFor` (Task 1). Nothing of `plan-13`'s `StartRefusal`.

**Files:**
- Modify: `src/Consultologist.Api/Workflow/WorkflowPackageModels.cs` (the new record `StartRefusalResponse(string Code, string Sentence)`; `WorkflowPackageResponse` gains `StartRefusal`, of type `StartRefusalResponse?`, a last optional member, `null` by default, so frozen code that builds the record compiles unchanged. It is not `plan-13`'s `StartRefusal`, and the file takes no `using` of `V32/V32StartChecks.cs`'s type for it), `src/Consultologist.Api/Workflow/WorkflowPackages.cs` (`GetCurrentAsync`, `:64`: sets it on the answer), the Web's reader of that answer under `src/Consultologist.Web/Services/`, `src/Consultologist.Web/Pages/Consults.razor`
- Test: `tests/V32Scaffold/PackageDoorsTests.cs`, `tests/Consultologist.Web.Tests/` (beside the Consults tests), `tests/Consultologist.Web.E2E.Tests/`

- [ ] **Step 1:** Failing tests: `Current_ForAPackageBelowTheMinimum_CarriesTheRefusal`; `Current_WithNoSetting_HasANullRefusal`; `TheMembersType_IsStartRefusalResponse_WithCodeAndSentence_AndIsNotTheStartChecksRecord` (the serialised member holds exactly `Code` and `Sentence`); Review Focus 5's first; `AnAnswerWithoutTheMember_DrawsCreateAsToday`. The member is written as the record's other members are, PascalCase with the null written; the Web's reader reads either casing and treats a null value as absent (`AGENTS.md`, the casing trap). `A31PackagesAnswer_CarriesTheRefusal_ThoughFrozenCodeBuiltIt`; `TheReader_ReadsEitherCasing`.
- [ ] **Step 2:** Implement. The sentence is drawn where Create draws its inputs; no Remove or select is added, so no label trap is met. Run; full suite; `run-e2e.sh`. Commit.

### Task 4: `Terminology__InfoUrl`, the documents and the pull request

**Files:**
- Modify: `docs/customizable-workflow/engine-v32.md` (**the section "Ending 31" is created here,** D13: the setting, where the refusal reaches, the job asleep on a schedule, the release that must not be redeployed, "never unset"; and, under the model swap's section that `plan-40` wrote, that a 32 job accepted during a swap's drain ends failed with the clinician's message, R942), `docs/CONFIGURATION.md`

- [ ] **Step 1:** **Read what uses `Terminology__InfoUrl` on a 32 job's path, on the attestation route and in pin health** (R821). Today's readers are at `ConsultGenerationJobStarter.cs:1121` and `:1781`, on the 5 to 30 path. Write the answer in the pull request. **If anything at 32 needs it, block:** the owner then leaves it set at runbook step 35.
- [ ] **Step 2:** Write the documents. Run; full suite.
- [ ] **Step 3:** Open the pull request into `m40-build` with: the table *Where the refusal reaches*; the draft sentence and its id; Step 1's answer; that this branch does not hold `plan-46`, which is built after it; the copied tests Task 2 turned; that dev must be drained before this plan is deployed there. Commit.

---

## Verification (end to end)

1. Build and suite green at each task's end; `run-e2e.sh` green after Task 3; `V31FrozenTests` and `DurablePayloadReplayTests` green.
2. With no setting, every existing test of shared code and of 31 is green unchanged; the copied V32 tests Task 2 names are turned for the new activity and no other.
3. With the setting at 32 on substitutes: a 31 and a 5 to 30 start are refused on Create, email, forms and rerun; a reschedule whose new start would be below 32 is refused with nothing cancelled; a job parked below 32 is ended at Resume; a 32 job starts on each door; a 32 job whose model moved while it waited ends failed with its header written and one message sent; Create shows the sentence on load.
4. Nothing of this plan is verified on dev or in production by the build.

## Not verified while planning (the builder reports, and stops where noted)

- Anything of 32's code: where `plan-01`'s V32 arm sits in the starter, and that the refusal can sit before it without changing a 32 start.
- **Settled by reading (the third read, finding 7):** the starter does not know the package's version before `:355`. `ResolveForStartAsync`'s second part is a new registry read, made only when the setting is set; with it set, a start reads the registry once more than today. Not verified: which store call gives an exact version and its spec version for a reference at any version from 5 to 32 without loading the package (the builder names it in the pull request; `WorkflowPackageManifestJson.TryReadSpecVersion` reads the version).
- What uses `Terminology__InfoUrl` at 32 (Task 4 reads it).
- 31's orchestrator's schedule path, which is frozen and was not read: that a job asleep cannot be refused is taken from the freeze.
- Whether any job below 32 is scheduled in production **on the day of the last step.** None was on 2026-12-28: no job was in flight, scheduled or parked at any specVersion (the other agent's reply to `message-switch-facts.md`, `other-agent-replies-2026-12-28.md`). The runbook's wait (`plan-46`, runbook step 32) reads it again and sees both kinds: the jobs script prints `5-30` and `31` in its engine column.
- ~~That a parked 5 to 30 job's entity holds `PackageSpecVersion`, which the parked sentence names.~~ Not needed since R1072: the sentence names no version, so the gate reads no entity for one. The gate gives `RefusalFor(int specVersion)` 30 for a parked 5 to 30 job and 31 for a parked 31 job (R1104); the sentence is the same for every version below 32.
- Whether `check-start-v32`'s call is counted anywhere a job's calls or instances are (the run limits, the call estimate, the record's rows). The plan takes it that it is not, since it produces no row. If 32's limits or estimates would count it, that is reported, and the estimates of the fixtures are a **block** if they move.
- **What becomes of a parked job's held inputs when Resume ends it** (the third read, finding 12; a guess, not read). R162 rules that a file of a job refused at its start is deleted in the request that refuses it. A job parked below 32 has already stored its inputs, and Resume's gate ends it by `FailBeforeStart`; the runbook sets the setting with nothing parked, so this is a guard only. The guess is that the daily sweep takes them, since the job is terminal. The builder reads the sweep and writes the answer in the pull request; **if nothing takes them, block.** Since R941 a 32 job is never ended by the gate: one that fails `check-start-v32` ends in its own orchestration, as any failed 32 job does, and its inputs go as a failed job's do.
- Whether `plan-37`'s failed-job send can be made at a fifth place with the two flags it already has, and that `load-plan-v32`'s way of loading a stored `resolve.json` can be called from a second activity. If either cannot, Task 2 is a **block**.
- Whether Create draws a 422 with this sentence as it draws `SpecVersionNotYetExecutable`'s today. If the page needs another status, Task 1 is a **block**.
- Where 32's start check, 32's orchestration's timer, its drain wait and its header's first call sit, and that the check can be called with a stored `resolve.json` alone (R921, R941). If it needs what only a start has, Task 2 is a **block**.
- Whether Durable's `ReadInputAs` answers null or throws for a 31 job's input at Reschedule; the 409 is read from the code, not run.
- The area id `20d` is R1012's and the build runbook's; factoryctl was not run.
- Whether `sentence-review.md` holds, when this plan is built, a wording for this refusal other than R1072's. The builder builds R1072's and reports the other ("The draft sentence"); a wording that names the package is a block.

## Names this plan invents

`Jobs__MinimumSpecVersion`, `MinimumSpecVersion`, `RefusalFor`, `BelowMinimumSpecVersion`, `ResolveForStartAsync`, `StartResolution`, `FailBeforeStart`, the gate's shape, `ParkedStart`, the activity `check-start-v32` with its class `CheckStartV32Activity`, its constant `CheckStartV32` and its records `CheckStartV32Input` and `CheckStartV32Result`, the response member `StartRefusal` and its type `StartRefusalResponse` (not `plan-13`'s `StartRefusal`), Resume's `refused`, one draft sentence, and every test name. The area id `20d` and the branch `m40-area-20d` follow R1012.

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

## Revisions (2026-12-27, after the third independent read)

| Source | Change |
|---|---|
| Finding 6 | The scheduled 32 job's re-check is after the drain wait and before the first node, with the reason and one test |
| Finding 7 | `ResolveForStartAsync` is described as it must be built: the reference drawn out of `:327-352` unchanged, and a new registry read for the exact version and spec version, made only when the setting is set. What a failed read answers, and that the older paths still get the reference as written, are stated, with three tests. The request's type is `ConsultGenerationRequest` |
| Finding 8 | Three facts corrected: `RecordStartFailure` exists, and `FailBeforeStart` says how it differs and names each member it sets; the start error enum is in the starter's file; the three cited operations are in the order of their lines. The new activity is named `check-start-v32`, with its class, its constant and `FunctionRegistrationTests`; Task 2 has an interfaces block |
| Finding 11 | The parked sentence's number comes from the entity's `PackageSpecVersion`; the orchestrator's name says only below 32 or not. `message-switch-facts.md` asks about 31 jobs only, said |
| Finding 12 | A "not verified" line, with a block: what becomes of a parked job's held inputs when Resume ends it |
| R913; `plan-44` | Resume's gate reaches the start check through `plan-44`'s delegate `StartCheckOnResolve` |
| `plan-46`'s runbook, now thirty-five steps | The steps this plan cites are 33 (R683 confirmed) and 34 (the deletion), where it said 32 and 33 |
| The cross-plan pass after the third read | `StartCheckOnResolve` is `plan-40`'s, which is built first; this plan and `plan-44` consume it |
| R921 | Ruled after the revision: every 32 job runs `check-start-v32` after its drain wait and before its first node, not only a scheduled one; one more activity for each 32 job; two tests. The "not built" line is withdrawn |

## Revisions (2026-12-28, after the fourth independent read)

| Source | Change |
|---|---|
| Finding 2; R943 | Task 2 lists the V32 job harness and says how it answers `check-start-v32` (recorded, with `null`); the copied tests that pin an orchestration's calls are searched for, turned and listed, and any other failure is a block. "Every existing test stays green unchanged" is narrowed to shared code and 31. D11 |
| Finding 3; R941 | The check stands after the header's first call and `MarkRunning` and before the plan is loaded; it takes `load-plan`'s input; a failing job ends through the orchestration's failed ending, as a fifth ending with `plan-37`'s message. Resume's gate keeps only the below-32 half and schedules a parked 32 job as before; shared `AdminDrain` loads nothing of 32's. D4a; seven tests under Review Focus 2a |
| Finding 3; R942 | A 32 job accepted during a model swap's drain ends failed with the clinician's message; said in "Where the refusal reaches" and in the release document |
| Finding 7; R943 | The replay block is gone: dev is drained before the deploy, and `DurablePayloadReplayTests` is said to hold payload shapes only. R883's row in the first table is ended by this. D12 |
| Finding 9; R943 | With the setting set the exact reference is handed to each path; three tests in Task 1. D10 |
| Finding 14 | `WaitWhileDrainingAsync` is shared code on `EngineDrainJobs`, not a copy, and the check stands outside the `if` that holds it; `StartParkedAsync` is `EngineDrainJobs`' and answers `Task<bool>`; the activity is on every path; two files of 32's code change; `StartCheckOnResolve` is `plan-40`'s wherever it is named |
| Finding 15 | Not ruled: the history line of a 5 to 30 job that Resume ends is listed under *Not verified* for the owner |
| R945, which changes R833 | Built before `plan-46`, which is built last; "Ending 31" is created here. D9, D13 |
| `plan-46`'s runbook, now thirty-six steps | The steps this plan cites are 32 (the wait), 34 (R683 confirmed) and 35 (the deletion), where it said 31, 33 and 34 |
| R970 | A job below 32 that Resume ends gets a history line of its own, a draft for the sitting, in place of "No document applies"; `FailBeforeStart`, one test, one more row of `sentence-review.md`; the *Not verified* line is gone |
| The other agent's replies (2026-12-28); R977 to R979 | Two fact rows: what reads `Terminology__InfoUrl` on the deployed build, no job in flight, thirteen agents with the tool. The Context names R977, R978 and R979; Task 4's read at 32 and its block are unchanged |

## Revisions (2027-01-02, after the fifth independent read)

| Source | Change |
|---|---|
| The fifth read, 2027-01-02: findings 1 to 4 of the report on plans 43 to 47, each checked against its source and all applied; R1012, R1039; the coordinating agent's point on `StartRefusal` | **Finding 1:** the row for `FailBeforeStart`'s history line is added in Task 2, with its code; `sentence-review.md` and its index are in Task 2's files. **Finding 2:** the package-format submodule is pushed and pinned in Task 1, whose starter reads the sentence; Task 2 no longer pins it, and the test copy is gone. **Finding 3:** a wording ruled before this plan is built is built byte for byte; one that names the package is a block. **Finding 4:** the copied orchestration tests need no new test. **`StartRefusal`:** the response member's type is `StartRefusalResponse(string Code, string Sentence)`, said plainly not to be `plan-13`'s `StartRefusal(string Sentence)`, with one test and an interfaces block in Task 3. **R1012:** the area id is `20d`, with its `add area` and `add plan`. **R1039:** the Context and one fact row say that version 49 of `test-json`, and the agent, are never deleted. The commit line is `plan-03`'s. The line on scheduled jobs below 32 carries the reply of 2026-12-28 |

## Revisions (2027-01-02, the first sentences sitting)

| Source | Change |
|---|---|
| The first sentences sitting, 2027-01-02 (R1101) | **R1072:** the refusal is "This workflow is in an older format that no longer runs. Ask the operator to migrate it.", in place of this plan's draft that named the job's specVersion and of the earlier draft in `clinician-sentences.md`; the passages on two candidates and on the owner choosing at the sitting are gone. **R1101:** the builder builds that wording from the start and does not look for a ruled one in `sentence-review.md`; it reports another wording found there. This changes what the fifth read's finding 3 wrote, but for its block, which stays: a wording that names the package or its version is a block, and `TheEmailReply_HoldsTheSentence_AndNoPackageName` stays. **The lost placeholder:** the sentence names no version, so Resume's gate reads no entity for a number (this changes the third read's finding 11), the parked sentence's test is turned, and the *Not verified* line on the entity's `PackageSpecVersion` is struck. What is refused, where, and with what status are unchanged. The history line "Not started: this version no longer runs" (R970) is not ruled and stays a draft for the sitting. R1104: the number the gate passes for a parked job |
