# specVersion 32 the lists, the contracts and the release Implementation Plan (Milestone 40, area 20, third pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 20 in one plan. The owner ruled its sixteen points (R810 to R825), and R813 cut the area into four pull requests; this is the third. An independent reviewer, who did not write the draft, then read it against the sources; its findings are applied, and the owner ruled the nine points it raised (R826 to R834). A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27 and found the runbook not safe to follow as written; the runbook is rebuilt for its findings, and the owner ruled the points that reading raised (R869, R870, with R863 and R864 from area 18's). The section *Revisions* at the end lists what changed. Nothing of 32's code exists, so every line number is 31's, read on `m40-planning`.

## Context

Area 20 is four pull requests (R813): `plan-44-public-pins-and-packages.md`, `plan-45-wordings-and-profile-preview.md`, this plan and `plan-47-refusal-below-32.md`.

This plan is the bump: 32 joins the engine's compiled-in lists, the contracts list 32 as supported, and the release document is written. **It holds the owner's runbook for the whole area,** and the other three plans point here.

**Its pull request is never merged by the build.** Merging it turns 32 on for every host that deploys it, so the merge is a step of the owner's runbook. **It is rebased last** (R833): `plan-47` is built on `m40-build` without it, although it carries the higher number.

The branch is written as `m40-area-20c`, into `m40-build`; the name is not checked against factoryctl. The build's runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, that runbook wins.

**Not this plan's:** any deploy, setting, tag, drain, publish or pin move (the owner's); the reading of runs on dev (an agent the owner starts, R771); the pins' tools (`plan-44`); the refusal (`plan-47`); the rest of #1450 (Milestone 41); the open-weight models (Milestone 43, P29).

**Goal:** the owner can turn 32 on in production step by step, knowing before each step what must hold, how to see that it worked, how to go back and until when; and later, on the owner's word, can end 31.

**Architecture:** the bump follows 31's own (`package-format-v31/plans/area-19-turn-on-specversion-31.md`, read only). The contracts move in two stages, as 31's did (R835): each contract repository's `m40-build` is merged into its `main` before the first release, with 32 still a preview; the change that lists 32 as supported is a draft pull request into that `main`, merged by the owner after go (R829). The runbook is a document in the repository, held to this plan by a test of its step list.

**Tech Stack:** .NET 10, Azure Functions isolated worker, xUnit, NSubstitute, bUnit, Playwright; python3 for the contract checks. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/09-migration-and-switch.md` §§ 2, 7, 10, 11, 12; `08-record-and-patient-data.md` § 13; `design-rulings.md` R30, R60, R61, R125, R161, R201, R224, R227, R250, R265, R683, R771, R778, R784, R810 to R842, R863, R864, R869, R870; `migration-round.md` A8, A9, A19; `package-questions.md` P25, P37.

## Read for this plan (2026-12-27)

| Fact | Basis |
|---|---|
| The engine admits a version that is in the supported list, or in the preview setting | read, `src/Consultologist.Api/Workflow/SpecVersionAdmission.cs:39-40` |
| The two compiled-in lists end at 31 today | read, `src/Consultologist.Api/Workflow/WorkflowPackageStore.cs:97`; `src/Consultologist.PackageFormat/WorkflowPackageValidator.cs:32` |
| A preview setting that lists a version the build already admits stops the host at startup | read, `SpecVersionAdmission.cs:81-86` |
| The word `PreviewSpecVersions` is on 25 lines in 8 test files today, for 31 alone | counted by search of `tests/` |
| `plan-01` wrote `ThePreview_Holds32` and `ThirtyTwo_IsNotSupportedYet`, and `ASettingListing32_AdmitsIt` and `WithNoSetting_32IsNotAdmitted` | read, `plan-01-scaffold.md`, lines 121 and 162 |
| The provenance contract has four preview lists, all empty today | read, `external/consultologist-provenance/provenance-versions.json` |
| `spec-versions.json` lists 5 to 31 as supported | read, `external/consultologist-package-format/spec-versions.json` |
| Dev reuses production's public registries and Foundry | read, `docs/CONFIGURATION.md:33-35` |
| During a drain every door parks the job; the flag survives a deploy | read, `src/Consultologist.Api/Jobs/EngineDrain.cs:215-233`; `docs/customizable-workflow/engine-v31.md`, "The drain", from line 994 |
| Resume schedules each parked job by its orchestrator's name | read, `EngineDrain.cs:241-254`; `Jobs/AdminDrain.cs:78-86` |
| A scheduled job sleeps on a timer for up to seven days | read, `docs/DURABLE_JOBS.md:423` |
| 31 was released in two stages: the milestone branch with the version off first, the bump later | read, `engine-v31.md`, "Releasing 31", from line 1310 |
| Earlier plans set these on dev only: the converter's endpoint and role (`plan-06`, line 115); the stand-in model's version (`plan-13`, line 182); the search service's address, key and edition (`plan-15`, line 173); the detector's address, its model's version and a role (`plan-16`, line 209); the lookup service's address, key and edition (`plan-19`, line 274) | read, each plan |
| `plan-37` puts a look at the production mailbox on this checklist | read, `plan-37-delivery-row-and-messages.md`, line 175 |
| At 31 the contracts were released first and the milestone branch released with 31 off; the release that listed 31 as supported came later, under a new version number, with the build's pin moved to the released commit | read, `engine-v31.md:1314-1323` |
| An account with no usable pin follows `WorkflowPackages__Default`; with no default set the resolver falls back to `general@latest` | read, `src/Consultologist.Api/Workflow/WorkflowPackagePinResolver.cs:20, 61-68` |
| The pin route never moves a pin on an account's own package | read, `plan-44-public-pins-and-packages.md`, "The two routes" |
| The jobs script's verdict ignores a job that wakes after its window, 30 minutes by default; `--window` takes minutes; its engine column prints `5-30` or `31` | read, `scripts/show-active-jobs.sh:46-53, 212-230` |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md`, `docs/customizable-workflow/package-format-v31/`.
- **The freeze:** nothing under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes (`V31FrozenTests`).
- **The builder runs nothing on dev or in production,** calls no model and no outside service, and merges, tags, releases and deploys nothing. **This plan's pull request, and each contract pull request, is never merged by the build.**
- **No account's package is migrated, republished or re-pinned beyond what the rulings allow** (R30, R60, A8).
- **This repository is public.** No secret, no account id and no production name is written in it. The release document names settings, never their values.
- **Fictional inputs only** in every test, fixture and run on dev.
- **Signed commits, no AI attribution.** Subjects: `Api|PackageFormat|Tests|Docs|Build (M40 area 20): …`.
- **Every task ends green** (R331, R332): `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"`; Task 1 also runs `.github/scripts/run-e2e.sh` (run, never edited).
- **R683's condition stands:** real patient data is not processed until R250's step is done and no 31 job can start.
- **Held states:** "build waits for 0.4.0" (R265); "edition held at 2025-11-30" (R227).

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The bump follows 31's: 32 joins `AcceptedSpecVersions` and `SupportedSpecVersions`; `SpecVersionAdmission.Implemented` is empty; a preview setting that lists 32 stops the host | read, 31's area 19 |
| D2 | The V32 agents catalogue is resolved at every startup once 32 is in the lists, so a defect in it stops the host; the release document says so | read, `engine-v31.md`, "Releasing 31" |
| D3 | The contracts: `supported` and `documents` gain 32, `preview` becomes `{}`, `directories` gains `"32": "v32"`; the version number is the owner's | read, 31's area 19 |
| D4 | Every member of the provenance contract's four preview lists moves to its released list; after the switch a change to the record is storage 14 | P37; `plan-32`, D8 |
| D5 | Each contract `m40-build` is merged into its `main` before the first release, with 32 still a preview; only "32 supported" is merged after go, into `main`, with a merge commit; dev runs on branch pins | R829, R835; `plan-01` |
| D6 | The switch uses two drains with one fictional 32 job in production between them; `general` is tagged last | R827 |
| D7 | The first release from `m40-build` has 32 off and carries plans 44, 45 and 47 | 31's precedent; the check, finding 2 |
| D8 | After the first public tag going back is by pins only and the build is fixed forward | R832 |
| D9 | On dev a public package is tried as a fictional account's own package | R815 |
| D10 | The owner says at go or no-go whether the switch comes before or after the edition move | R823 |
| D11 | The Web is deployed before the engine | R825 |
| D12 | The last step: the setting first, then the wait, then the checks, then the deletion | R818, R819; the check, finding 5 |
| D13 | The operator's pin is set back before the pin record is taken | the second read, finding 2 |
| D14 | Going back for an account with no usable pin is the default set to the exact 31 version; the default's own step depends on its value | R161; the second read, finding 3 |
| D15 | The dev-run checklist is filled from the reader's reviews file | R864 |

## The owner's runbook

Each step is the owner's, in this order. The builder does none of them. **Steps that cannot be undone are marked.** "Back" is how the step is undone, and until when. "The list" is `GET Operator/PublicPins`, read with `switch-pins-v32.cs <folder> --engine <production> --list` (`plan-44`), which prints counts and package names and never an account id.

**Before anything**

1. **R125's gate on the SNOMED server is in place** (R506). *Check:* the write request the planning agent wrote is refused.
2. **The other agent's reply to `message-switch-facts.md` is read.** It gives each stored pin as written, the value of `WorkflowPackages__Default`, whether the operator has a pin, and whether a 31 job is scheduled. Steps 21, 22 and 30 depend on it. *Check:* the owner knows whether the default is an exact version, `latest`, or unset.
3. **Each contract repository's `m40-build` is merged into its `main`, with a merge commit and never a squash, with 32 still a preview there** (R835), as 31 did. The engine's `m40-build` then pins those commits on `main`, and the suite is run again. *Back:* a preview entry can still change in a later contract version, so this is not one of the steps that cannot be undone.
4. **The first release, with 32 off.** `m40-build` is merged into `main` with a merge commit, holding every plan but this one, and released. *Needs:* plans 44, 45 (its first task at least) and 47 merged into `m40-build`; step 3 done. **How the Web deploys is the owner's to confirm:** `AGENTS.md` says the Web and the Function App deploy apart, and the workflows were not opened. If the Web deploys on this merge, this is where the new Web reaches production, before any engine that admits 32 (R825); its notes follow what the engine admits (R800), so with 32 off it reads as today. *Check:* `GET /api/HttpProbe` answers 204; the attestation names the commit and no 32; the list answers; a 31 job's page and Profile read as before. *Back:* the release before it and the previous Web, at any time before step 12.
5. **Production's settings and roles for 32 are set.** Each was set on dev only by its plan:
   - `DocumentExtraction__ConverterEndpoint`, and the role that lets the app's identity call it (`plan-06`);
   - `Models__standin_model__Version` (`plan-13`);
   - `Services__snomed_search__Address`, `__Key` (a secret) and `__Edition` (`plan-15`);
   - `Detectors__health_text__Address` and `Models__health_text_model__Version`, and the role the Language resource needs (`plan-16`);
   - `Services__snomed_concepts_by_id__Address`, `__Key` and `__Edition` (`plan-19`);
   - the production mailbox's Sent Items and settings looked at (`plan-37`).

   Nothing reads them while 32 is off. A missing one does not stop the host: it refuses each 32 job that needs it. *Check:* step 15's job, for the settings its package uses. *Back:* unset them, at any time.

**The dev run**

6. **Dev is deployed with this plan's branch,** the contracts on the branch pins of Task 2 (R829), and the preview setting removed in the same deploy. With the setting left, the host does not start. *Check:* the probe answers 204; the attestation names 32 with no preview version. *Back:* dev's previous build with the setting put back.
7. **Each public package is tried on dev as a fictional account's own package** (R815), since a public 32 version on dev would be live in production. **The owner also imports and publishes one fictional 32 package as an operator's own,** the way step 14 needs (R840); Task 3's report says what the engine's doors allow. **An agent the owner starts reads one run of each,** with fictional inputs, and the fixed reading list of R201 (R771). *Check:* `dev-run-checklist.md` is filled from the reader's `migration-reviews.json` (R777, R864), each line with a job id. *Not tried by this:* the content repository's publish at 32, whose first real use is step 19. **The package (R884):** the builder proposes one in the pull request that uses the model, the search service and the lookup, and the owner names it. The same one is used in steps 14 and 15.
8. **Go or no-go is the owner's word** (R60). The owner also says whether the switch comes before or after the edition move of about 2027-01-24 (R227, R823). If the edition moves after the switch, every 32 package in use is republished by `plan-40`'s door inside a drain (R224, R778). *On no-go:* production holds a release with 32 off, contracts that list 32 as a preview, and some unread settings. Nothing else has changed.

**The release**

9. **Cannot be undone: the contracts list 32 as supported.** In each contract repository, Task 2's draft pull request is merged into `main` with a merge commit and released under a new version number: 32 supported, every preview member of the record released. A published contract version is never withdrawn; a later change to the record is storage 14.
10. **This plan's pull request is merged.** Its branch is rebased on `m40-build`, its submodule pins moved to the released commits of step 9, and the suite is green on that exact commit. Then the owner merges it into `m40-build`, and `m40-build` into `main`, each with a merge commit. Nothing is released yet. If the Web deploys on a merge to `main`, this merge deploys a Web this plan does not change. *Back:* a revert on `main`, before step 12.
11. **First drain:** `POST Operator/Drain`, then `GET Operator/Drain` until `producing` is 0, and `scripts/show-active-jobs.sh`. *Back:* Resume.
12. **`WorkflowPackages__PreviewSpecVersions` is removed if it is set, the release is cut from step 10's commit, and the engine is deployed with 32 on.** *Check:* the probe answers 204 and the attestation names the release's commit and 32, on every instance. *Back:* step 4's release, **until any 32 version is published or pinned in production.** Step 14 is the first the owner makes; from step 13 an account can make one too.
13. **Resume.** The jobs parked in step 11 run at the version resolved when they were submitted, which is 31 or below. No 32 output has left yet. **From here any account may import and publish a 32 package of its own.** *Check, before any later way back by redeploy:* the list shows no account whose resolved pin is at 32.
14. **The operator imports and publishes one fictional 32 package as the operator's own, and pins it.** The operator's pin as it was is noted first, from the list. The package is the owner's to name; the dev run of step 7 used the same one. From this step the build's way back needs step 16 first. It is the package of step 7 (R884).
15. **Cannot be undone in one respect: one fictional 32 job is run in production** (R827), on that package, with fictional inputs. It leaves the first record at storage 13. *Check:* the job completes; its record downloads and verifies; the record has a completed row for each kind of producer the package has (an agent node, a `retrieve`, a `detect`, an extraction row), which shows that each setting of step 5 the package uses was read. A setting no node of that package uses is not shown by this job, and the checklist names which. **This is the evidence for the tags.** **What this job does not prove (R884):** the detector and the converter. Their production settings of step 5 stay unproved until a job that uses them runs.
16. **The operator's pin is set back to what step 14 noted.** The pin record of step 18 must not hold the operator's own fictional package: the route never moves a pin on an account's own package, so the operator would stay on it. *Check:* the list shows the operator's stored pin as it was. *Back, for the build, from here until step 19:* step 4's release, while `scripts/show-active-jobs.sh --window 10080` prints no line whose engine is 32, `GET Operator/Drain` shows `parked` 0, and the list shows no account whose resolved pin is at 32.
17. **Second drain,** as step 11.
18. **The pin record:** `switch-pins-v32.cs <a new folder outside every repository> --engine <production>` with no other option. It writes `pins-before-switch.json` and moves nothing. No package has a 32 version yet, so each is reported as `no pair yet`, and the run exits 0. *Check:* the counts are the accounts the owner expects, by kind; `default.asSet` is what step 2 said; no account id is printed.
19. **Cannot be undone: the first public tag at 32.** In `consultologist-workflows`, in the content pull request the owner approved, one example package is tagged first, one tag for each push. This is the first real use of the content repository's publish at 32, on a package no account uses. *Check:* `--list --package <that example>` shows its `oldestAt32`, and `oldestAt32Loads` is true. Then the other example packages, each read the same way. The three with no 31 version go from 30 to 32 on `latest`.
20. **`test/general` is tagged,** read with `--list` as in step 19, and its exact pins moved: `switch-pins-v32.cs … --package test/general --write`. *Check:* the record shows each pin moved or left, with the pin as found. *Back:* `--back --write`.
21. **Last point of return for clinicians: before this step. `general` is tagged last.** From this tag an account whose stored pin is `general@latest` runs 32. **So does every account with no usable pin, when the default is `latest`, `general@latest` or unset** (the resolver then falls back to `general@latest`); step 2 says which. The tag is read with `--list`, then the exact pins are moved, the operator's among them when it is an exact pin on `general` (R834). *Back, three parts:* `--back --write`, which sets back each pin the switch moved and writes each recorded `latest` pin as the exact 31 version (R811); **`WorkflowPackages__Default` set to the exact 31 version of `general`,** which is the only way back for an account with no usable pin (R161), needed whenever the default was not already an exact 31 version; and later, when the fault is mended, `--restore-latest` and the default put back as it was.
22. **`WorkflowPackages__Default`, by what step 2 said.** If it is an exact 31 version, it is set to the 32 version by hand; it is an app setting, so the app restarts. *Back:* the exact 31 version. If it is `latest`, `general@latest` or unset, nothing is set: those accounts moved with step 21's tag, and their way back is in step 21.
23. **Cannot be undone: Resume.** The parked jobs start, and the first 32 letters and emails leave. *Check:* one fictional job on `general` runs at 32, and its record downloads and verifies.
24. **The list is read again,** with `--list`, now that the tags, the pins and the default have moved. *Check:* it names every account whose resolved pin is still below 32. The record of step 18 cannot show this: it was made before any tag.
25. **Cannot be undone: each account's owner whose package stays at 31 is told,** by email, with a date (R30, R61). They are the accounts step 24's read names.
26. **Afterwards, when wanted:** the first real run of the door's `to` call (R784), at the next model swap or edition move, inside a drain (R778).

**After step 19 the build is fixed forward** (R832). Going back is by pins and the default only, and it leaves a rerun of a 32 job, a scheduled 32 job, a parked job and every 32 record as they are (`plan-44`, "Going back by pins").

**The last step (R250), later and on the owner's word**

27. **The one account's own 31 package reaches 32 on that account's request** (A8). How is ruled after the other agent's reply (R780, R820); the working choice is that its owner imports and publishes the migrated folder.
28. **The list is read:** every account's resolved pin is at 32. If one is not, its owner is told and the step waits until it is.
29. **`Jobs__MinimumSpecVersion=32` is set** (`plan-47`), with no drain on and nothing parked. It needs a build that has `plan-47`; any other ignores it without a word, so no release before step 4's is ever redeployed from here. *Check:* a start on a fictional 31 package is refused with the sentence, which Create shows on load; a 32 job runs. *Back:* unset it, **only until step 32**.
30. **Wait until no job below 32 is scheduled, in flight or parked** (R819). A job already asleep on a schedule is in frozen code and wakes whatever the setting says; it sleeps at most seven days. *Check:* `scripts/show-active-jobs.sh --window 10080` prints **no line whose engine column is `5-30` or `31`**, and `GET Operator/Drain` shows `parked` 0. **The script's verdict line is not the check:** with its default window of 30 minutes it says "Safe to release" while a job sleeps for six days.
31. **The list is read again:** every account's resolved pin is at 32. If one is not, the step waits, as in step 28.
32. **R683's condition is confirmed by the owner:** no real patient data has been processed while a job below 32 could start. **From here the setting is never unset.**
33. **Cannot be undone: the other agent deletes the two agents with the tool and stops the MCP app,** on a message the planning agent writes when the owner asks. `Terminology__InfoUrl` is unset if `plan-47`'s reading allows (R821). The SNOMED server stays. The agents' definitions stay in the agents repository as history (R822). **Foundry is shared, so this ends 31 on dev too.**
34. **R250's step is called done.** #1450's text on GitHub is brought up to date by the owner.

## What stays in production stores when 31 retires

The release document says it, so nobody takes "31 is retired" for "31's data is gone":

- every record of 31 and older, which History keeps opening (part 09 § 12);
- held inputs and run text until the retention sweeps take them, and orchestration history for seven days;
- every package version of 31 and older in the registries, with its compiled form;
- telemetry already written, the hashes of R683 among it;
- the two agents' definitions in the agents repository (R822).

## Review Focus

1. **A host that stops at startup after the bump** → `APreviewSettingListing32_StopsTheHost_WithTheSentence`, `WithNoSetting_32IsAdmitted`, `ADefectiveV32Catalogue_StopsTheHost` (Task 1).
2. **A test still admitting 32 through the setting** → the builder's count and list; `NoTest_Admits32ThroughThePreviewSetting` (Task 1).
3. **A preview member of the record left behind** → `EveryPreviewList_IsEmpty`, `EveryMemberThatWasPreview_IsReleased` (Task 2).
4. **The runbook in the repository drifting from this plan** → `TheRunbook_HasItsThirtyFourSteps_AndMarksTheSixThatCannotBeUndone` (Task 3).
5. **A package or a reading line missed on dev** → `TheChecklist_NamesEveryPublicFixture_AndEveryLineOfTheReadingList` (Task 3).

---

### Task 1: 32 in the compiled-in lists

**Files:**
- Modify: `src/Consultologist.PackageFormat/WorkflowPackageValidator.cs` (`:32`), `src/Consultologist.Api/Workflow/WorkflowPackageStore.cs` (`:97`), `src/Consultologist.Api/Workflow/SpecVersionAdmission.cs` (`Implemented` empty), `src/Consultologist.Api/ApiServices.cs` (the V32 catalogue resolved at every startup), `docs/CONFIGURATION.md` (the preview setting's row)
- Test: `tests/V31Engine/SpecVersionAdmissionTests.cs` (shared code's tests, `plan-01` D14), `tests/V32Scaffold/PackageDoorsTests.cs`, `tests/V32Scaffold/JobDoorsTests.cs`, `tests/SpecVersionSetTests.cs`, `tests/EngineAttestationTests.cs`, and every file the count of Step 1 finds

- [ ] **Step 1:** **Count and list every test that admits 32 through `WorkflowPackages__PreviewSpecVersions`** (today the word is on 25 lines in 8 files for 31 alone; 32's count is the builder's to make). The list goes in the pull request.
- [ ] **Step 2:** Failing tests: Review Focus 1 and 2; `S09001_Lists32`. `plan-01`'s `ASettingListing32_AdmitsIt` and `WithNoSetting_32IsNotAdmitted` are turned, and the not-admitted rows of `PackageDoorsTests` go, since nothing can reach them.
- [ ] **Step 3:** Implement. Each listed test admits 32 with no setting. Search `AcceptedSpecVersions|SupportedSpecVersions|ReaderSpecVersions` in `src`, `scripts` and `tests`, classify each use as 31's area 19 did (reads, or admits), and list any that changes. Run; full suite; `run-e2e.sh`. Commit.

### Task 2: The contracts

**Files (submodules; each a new branch from that repository's `m40-build`, and a draft pull request that the owner retargets to that repository's `main` once runbook step 3 has merged `m40-build` there (R835); never merged by the build):**
- `external/consultologist-package-format`: `spec-versions.json` (D3; `version` left for the owner)
- `external/consultologist-provenance`: `provenance-versions.json` (D4: all four preview lists emptied, each member moved to its released list) and `provenance-record.md`
- `external/consultologist-agents`: its README (32 is no longer a preview; the two agents with the tool stay as history, R822)
- Test: `tests/V32ContractsTests.cs`, `tests/ProvenanceVersionSetTests.cs`

- [ ] **Step 1:** Read the four preview lists at `m40-build`'s head and write them in the pull request: storage 13 and node hash definition 8 are expected, and any other is listed too.
- [ ] **Step 2:** Failing tests: Review Focus 3; `ThirtyTwo_IsSupported`; `ThePreview_IsEmpty`. `plan-01`'s `ThePreview_Holds32` and `ThirtyTwo_IsNotSupportedYet` are removed in the same change.
- [ ] **Step 3:** The three content commits, pushed. The pins are moved to the branches' commits; the pull request says they must be moved to the released commits before this plan's pull request is merged (runbook steps 9 and 10). Run; full suite. Commit.

### Task 3: The release document, the checklist and the pull request

**Files:**
- Modify: `docs/customizable-workflow/engine-v32.md`: "Before 32 leaves preview", "Releasing 32" (the runbook above, with its checks and ways back), "Going back", "Ending 31", "What stays when 31 retires"
- Create: `docs/customizable-workflow/package-format-v32/dev-run-checklist.md`: one line for each of the thirteen public packages; R201's once-on-dev runs, with the line for text written twice (R850; `plan-39`'s tenth reading id); the lines plans 36, 37 and 38 carried; the operator's own fictional 32 package (R840); which of step 5's settings that package's nodes use. Each line has a place for a job id and for the `review` entry, **which is copied from the reader's `migration-reviews.json`** (`plan-39`; R777, R864): the checklist is the owner's page, the reviews file is the record
- In the pull request (R884): the builder proposes the fictional 32 package for steps 7, 14 and 15, one of the fixtures at 32 that uses a model, `snomed_search` and `snomed_concepts_by_id`, with the settings its one job reads; the runbook and `dev-run-checklist.md` say the detector and the converter are not proved by it.
- Create: `docs/customizable-workflow/package-format-v32/release-steps.json` (the step numbers, their titles, and which cannot be undone)
- Test: `tests/V32Scaffold/ReleaseDocumentTests.cs`

- [ ] **Step 1:** **The builder's report for R840.** Read 32's import and publish doors (`plan-01`'s `PackageDoorsTests` names them) and write in the pull request whether an operator account can import and publish a 32 package as its own and pin it, on a host that admits 32, and by which calls. One test on substitutes pins the answer: `AnOperator_CanImportPublishAndPinA32Package_AsItsOwn`. **If the doors do not allow it, block:** runbook steps 7 and 14 then need another way, which is the owner's to rule.
- [ ] **Step 2:** Failing tests: Review Focus 4 and 5. The first holds `engine-v32.md`'s numbered steps to `release-steps.json`; the second holds the checklist to `plan-39`'s `ReadingList` and to the thirteen names of `tests/Fixtures/ByteEquivalence/vendored/index.json`.
- [ ] **Step 3:** Write the documents. No setting's value, no account id and no production name is in them. Run; full suite.
- [ ] **Step 4:** Open the pull request into `m40-build`, marked **not to be merged by the build**, with: the list of Task 1; the preview lists of Task 2; the addresses of the three contract pull requests; Step 1's report; the runbook; and the three things in it that are the owner's to confirm (how the Web deploys, the default's value, the package of step 14). Commit.

---

## Verification (end to end)

1. Build and suite green at each task's end; `run-e2e.sh` green after Task 1; `V31FrozenTests` green.
2. A host with no setting admits 32; with `WorkflowPackages__PreviewSpecVersions=32` it stops with the sentence.
3. The contract tests are green on the branch pins.
4. The runbook in `engine-v32.md` has thirty-four steps, six of them marked as not undoable (9, 15, 19, 23, 25, 33).
5. Nothing of this plan is verified on dev or in production by the build.

## Not verified while planning (the builder reports, and stops where noted)

- Anything of 32's code; every line number is 31's.
- Any production or dev fact; `message-switch-facts.md` asks the ones the runbook needs.
- The release and deploy workflows, which are under `.github/` and were not opened. **How the Web deploys is the owner's to confirm** (steps 4 and 10); `AGENTS.md` says only that it deploys apart from the Function App.
- The value of `WorkflowPackages__Default` in production (steps 2, 21 and 22 are written for each case).
- Which fictional package the operator uses in steps 7, 14 and 15, and so which of step 5's settings that job proves.
- Whether an operator can import and publish a 32 package as their own through the engine's doors (steps 7 and 14); Task 3's first step reports it and blocks if not.
- How an operator sets their own stored pin back (step 16): by the door that set it in step 14.
- How `consultologist-workflows` and its CI are laid out.
- Whether a re-created Foundry agent would keep the version a 31 package pinned.
- The branch name against factoryctl.

## Names this plan invents

`dev-run-checklist.md`, `release-steps.json`, `ReleaseDocumentTests`, the section titles of `engine-v32.md`, every test name, and the branch `m40-area-20c`. None is checked against factoryctl.

## Revisions

| Source | What changed from the first draft |
|---|---|
| R813, R833 | One of four plans, holding the runbook; never merged by the build and rebased last |
| R815 | Step 5: a fictional account's own package, not test names in a registry |
| R823 | The edition order is said at go or no-go; the draft's own step for it is gone |
| R825 | The Web first |
| R827 | Two drains; one fictional 32 job in production between them; an example package tagged first and `general` last |
| R829 | The contracts merged after go, with merge commits; the pins moved and the suite run again |
| R832 | Fix forward after the first tag, and what going back by pins leaves |
| R818, R819 | The last step turned: the setting, the wait, the checks, the confirmation, the deletion |
| R822 | The agents' definitions stay |
| The check, finding 2 | A first release with 32 off, carrying plans 44, 45 and 47; the pin record after it |
| The check, finding 3 | The content repository's publish at 32 first used on an example package |
| The check, finding 4 | Production's settings and roles for 32 as a step, with `plan-37`'s mailbox check |
| The check, finding 5 | Nothing parked and no drain at the setting; every account's resolved pin read; the setting never unset once R683's condition is confirmed |
| The check, finding 8 | The contracts' release marked as not undoable; all four preview lists; `plan-01`'s two tests removed |
| The check, finding 9 | The builder counts the tests that admit 32 through the setting |
| The check, finding 12 | The limit of the build's way back said as "until any 32 version is published or pinned" |
| The check, finding 14 | What stays in production stores; the last step ends 31 on dev too |
| The check, table of steps | Resume, the messages and the first record at storage 13 marked as not undoable |
| R835, R840 | Ruled after the revision. **This row first said "as the plan already had them", which was false for the runbook's steps: the second read found R835 not applied.** It is applied now (steps 3 and 9, Task 2), and R840's report is a step of Task 3. The rulings: the contracts' `m40-build` merged to their `main` before the first release with 32 still a preview, and "32 supported" released after go, as 31 did (`engine-v31.md`, "Releasing 31"); the fictional 32 package of step 13 tried on dev at step 5, and the builder reports whether the engine's doors allow it |
| The second read, finding 1; R835 | The contracts in two stages: `m40-build` merged to each `main` before the first release with 32 a preview (step 3); "32 supported" after go (step 9); Task 2's pull requests retargeted to `main`; the open question on a contract pin removed |
| The second read, finding 2 | The operator's pin noted before step 14 and set back in step 16, before the pin record |
| The second read, finding 3 | Step 21's way back has three parts, the default among them (R161); step 22 depends on the default's value, which step 2 learns |
| The second read, finding 4 | The tags are read with `--list --package`, which also says the version loads; the owners to tell come from a read after the default has moved (step 24) |
| The second read, finding 5 | The jobs script run with `--window 10080`, and the check is the engine column, not the verdict line |
| The second read, finding 12 | Merging this plan's pull request and cutting the release are steps (10, 12); where the Web deploys is the owner's to confirm, with R825's order and its way back said (step 4) |
| The second read, finding 13 | Each *Back* limit corrected (steps 12, 14, 16); step 15 says how a setting is seen to be read and what it does not show; a read for an account's own 32 package after step 13; R840's report is Task 3's first step, with a block; steps 28 and 31 agree |
| R864 | The checklist is filled from the reviews file |
| R863 | Named here only: Resume checks a parked 32 job's model again (`plan-47`, Task 2), which step 26's drain relies on |
| R869, R870 | The pin script goes on row by row; `--back` works with 32 off. Steps 18 to 21 are written for both |
| R850, after the second read | The dev-run checklist has the line for text written twice |
| R884 | The builder proposes the fictional 32 package (model, search service, lookup) and the owner names it; steps 7, 14 and 15 and Task 3 say so, and that the detector and converter stay unproved by that job |
