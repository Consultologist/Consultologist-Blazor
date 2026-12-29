# specVersion 32 the lists, the contracts and the release Implementation Plan (Milestone 40, area 20, third pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 20 in one plan. The owner ruled its sixteen points (R810 to R825), and R813 cut the area into four pull requests; this is the third. An independent reviewer, who did not write the draft, then read it against the sources; its findings are applied, and the owner ruled the nine points it raised (R826 to R834). A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27 and found the runbook not safe to follow as written; the runbook is rebuilt for its findings, and the owner ruled the points that reading raised (R869, R870, with R863 and R864 from area 18's). A third independent reader read it on 2026-12-27 as revised: it found that the first two tasks could not each end green and that the runbook was not yet safe in two places; both are corrected, and the owner ruled the points that reading raised (R913 to R916). A fourth independent reader read it on 2026-12-28: it found the runbook not safe in two places (the plan deferred to a build runbook that says the opposite of its own safety rules, and the branch was rebased after the dev run and after go); both are corrected, and the owner ruled the points that reading raised (R944 to R948, with R941 to R943 for `plan-47`). **The runbook is thirty-six steps since that read.** The section *Revisions* at the end lists what changed. Nothing of 32's code exists, so every line number is 31's, read on `m40-planning`.

## Context

Area 20 is four pull requests (R813): `plan-44-public-pins-and-packages.md`, `plan-45-wordings-and-profile-preview.md`, this plan and `plan-47-refusal-below-32.md`.

This plan is the bump: 32 joins the engine's compiled-in lists, the contracts list 32 as supported, and the release document is written. **It holds the owner's runbook for the whole area,** and the other three plans point here.

**Its pull request is never merged by the build.** Merging it turns 32 on for every host that deploys it, so the merge is a step of the owner's runbook. **It is built last, after `plan-47`** (R945, which changes R833), although `plan-47` carries the higher number: its branch then stands on an `m40-build` that holds every other plan, and its count of the tests that admit 32 through the preview setting takes in `plan-47`'s.

The branch is written as `m40-area-20c`, into `m40-build`; the name is not checked against factoryctl. The build's runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`.

**Where this plan and that runbook's section "Area 20c" rule, and the rest of that runbook does not** (R944). The build runbook's step 5 opens a pull request "ready for review (not a draft)" for the driver to merge, and its section "Other repositories" has a builder push contract commits straight to each contract repository's `m40-build` and pin them. A session that did so here would turn 32 on in `m40-build` before the first release with 32 off. So for this area, and for it alone:

- **The pull request is opened as a draft and stays one.** The driver never merges it; the owner merges it by hand at runbook step 11.
- **The contract commits go on a new branch of each contract repository,** made from that repository's `m40-build`, as draft pull requests there. Nothing of this area is pushed to a contract repository's `m40-build`. Task 2 pins those branch commits on this area's branch only, so the driver's pin rule refuses the merge, and that refusal is meant.
- **No other area waits for this one,** and the unattended build has ended when every other approved area is merged, with this one open.
- **A rebase of this branch is made by a build session the owner starts,** never by hand at the switch (runbook step 6).

On every other point the build runbook's standing rules hold. The row and the section were added to the build runbook on 2026-12-28, on the owner's word; **if the build runbook a session is handed lacks the section "Area 20c", that is a block.**

**Not this plan's:** any deploy, setting, tag, drain, publish or pin move (the owner's); the reading of runs on dev (an agent the owner starts, R771); the pins' tools (`plan-44`); the refusal (`plan-47`); the rest of #1450 (Milestone 41); the open-weight models (Milestone 43, P29).

**Goal:** the owner can turn 32 on in production step by step, knowing before each step what must hold, how to see that it worked, how to go back and until when; and later, on the owner's word, can end 31.

**Architecture:** the bump follows 31's own (`package-format-v31/plans/area-19-turn-on-specversion-31.md`, read only). The contracts move in two stages, as 31's did (R835): each contract repository's `m40-build` is merged into its `main` and released before the first release, with 32 still a preview (R946); the change that lists 32 as supported is a draft pull request into that `main`, merged by the owner after go (R829). **The engine's side is one switch** (the third read, finding 1): the contract commits are pushed first and not pinned, and then the compiled-in lists, the three pins and the turned tests move in one commit, since a test holds the engine's list equal to the pinned contract's. The runbook is a document in the repository, held to this plan by a test of its step list.

**Tech Stack:** .NET 10, Azure Functions isolated worker, xUnit, NSubstitute, bUnit, Playwright; python3 for the contract checks. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/09-migration-and-switch.md` §§ 2, 7, 10, 11, 12; `08-record-and-patient-data.md` § 13; `design-rulings.md` R30, R60, R61, R125, R161, R201, R224, R227, R250, R265, R683, R771, R778, R784, R810 to R842, R863, R864, R869, R870, R884, R913 to R916, R942, R944 to R948, R961, R977 to R979; `other-agent-replies-2026-12-28.md`; `migration-round.md` A8, A9, A19; `package-questions.md` P25, P37.

## Read for this plan (2026-12-27)

| Fact | Basis |
|---|---|
| The engine admits a version that is in the supported list, or in the preview setting | read, `src/Consultologist.Api/Workflow/SpecVersionAdmission.cs:39-40` |
| The two compiled-in lists end at 31 today | read, `src/Consultologist.Api/Workflow/WorkflowPackageStore.cs:97`; `src/Consultologist.PackageFormat/WorkflowPackageValidator.cs:32` |
| A preview setting that lists a version the build already admits stops the host at startup | read, `SpecVersionAdmission.cs:81-86` |
| The word `PreviewSpecVersions` is on 25 lines in 8 test files today, for 31 alone | counted by search of `tests/` |
| `plan-01` wrote `ThePreview_Holds32` and `ThirtyTwo_IsNotSupportedYet`, and `ASettingListing32_AdmitsIt` and `WithNoSetting_32IsNotAdmitted` | read, `plan-01-scaffold.md`, Task 4 Step 1 and Task 6 Step 1 |
| The provenance contract has four preview lists, all empty today | read, `external/consultologist-provenance/provenance-versions.json` |
| `spec-versions.json` lists 5 to 31 as supported | read, `external/consultologist-package-format/spec-versions.json` |
| Dev reuses production's public registries and Foundry | read, `docs/CONFIGURATION.md:33-35` |
| During a drain every door parks the job; the flag survives a deploy | read, `src/Consultologist.Api/Jobs/EngineDrain.cs:215-233`; `docs/customizable-workflow/engine-v31.md`, "The drain", from line 994 |
| Resume schedules each parked job by its orchestrator's name | read, `EngineDrain.cs:241-254`; `Jobs/AdminDrain.cs:78-86` |
| A scheduled job sleeps on a timer for up to seven days | read, `docs/DURABLE_JOBS.md:423` |
| 31 was released in two stages: the milestone branch with the version off first, the bump later | read, `engine-v31.md`, "Releasing 31", from line 1310 |
| Earlier plans set these on dev only: the converter's endpoint and role (`plan-06`); the stand-in model's version (`plan-13`); the search service's address, key and edition (`plan-15`); the detector's address, its model's version and a role (`plan-16`); the lookup service's address, key and edition (`plan-19`) | read, each plan's *Owner actions* |
| `plan-37` puts a look at the production mailbox on this checklist | read, `plan-37-delivery-row-and-messages.md`, *Owner actions* |
| At 31 the contracts were released first and the milestone branch released with 31 off; the release that listed 31 as supported came later, under a new version number, with the build's pin moved to the released commit | read, `engine-v31.md:1314-1323` |
| An account with no usable pin follows `WorkflowPackages__Default`; with no default set the resolver falls back to `general@latest` | read, `src/Consultologist.Api/Workflow/WorkflowPackagePinResolver.cs:20, 61-68` |
| The pin route never moves a pin on an account's own package | read, `plan-44-public-pins-and-packages.md`, "The two routes" |
| The jobs script lists every live job at any window; its verdict ignores a job that wakes after its window, 30 minutes by default; `--window` takes minutes and changes only each line's note and the verdict; its engine column prints `5-30` or `31` | read, `scripts/show-active-jobs.sh:46-53, 212-232` |
| A test holds the engine's supported list equal to `supported` in the pinned `spec-versions.json`; two more pin "5 to 31" and the sentence "…30 or 31" | read, `tests/SpecVersionSetTests.cs:45-51, 93-107` |
| Publishing writes the publishing account's own pin | read, `src/Consultologist.Api/V31/V31PackagePublisher.cs:398-422` |
| An account's setting can be deleted through its own door | read, `src/Consultologist.Api/Account.cs:896` (`AccountSettingDelete`) |
| The lookup by id is used only by a `retrieve` that reads a `detect` node's codes; five fixtures hold concept nodes | read, `plan-19-concept-nodes-replaced.md`, "The nodes, counted" and "The detect route" |
| 31's release document says the release workflow must call Drain, deploy and Resume, and caps the wait for `producing` at 60 minutes | read, `docs/customizable-workflow/engine-v31.md:1043-1054`; the workflow itself was not opened |
| The vendored public packages are thirteen: eleven examples, `general` and `test/general` | counted, `tests/Fixtures/ByteEquivalence/vendored/index.json` |
| The build's runbook has a builder open the pull request "ready for review (not a draft)", after which "the driver merges"; push contract commits "directly" to each contract repository's `m40-build`; and never pin a commit `m40-build` lacks. Its section "Area 20c", added 2026-12-28, sets those aside for this area | read, `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`, step 5, "Other repositories" and "Area 20c" |
| The provenance contract's `version` on `m40-build` is `v2027.01.1`, "the version 32 will be released as"; from `plan-01` every job a build of `m40-build` runs is stamped with the vendored contract's version; `V32ContractsTests.TheProvenanceVersion_Is32s` holds the vendored file to that value | read, `plan-01-scaffold.md`, D15 and Task 4; `design-rulings.md`, R203, R262 |
| `plan-47` is built before this plan and adds tests of a 32 job; both plans change `Workflow/SpecVersionAdmission.cs`, `ApiServices.cs`, `docs/CONFIGURATION.md`, `tests/V32Scaffold/JobDoorsTests.cs` and `PackageDoorsTests.cs`, and `engine-v32.md`'s "Ending 31" | read, `plan-47-refusal-below-32.md`, its tasks' file lists |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md`, `docs/customizable-workflow/package-format-v31/`.
- **The freeze:** nothing under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes (`V31FrozenTests`).
- **The builder runs nothing on dev or in production,** calls no model and no outside service, and merges, tags, releases and deploys nothing. **This plan's pull request, and each contract pull request, is a draft and is never merged by the build or by the driver** (`BUILD-RUNBOOK.md`, "Area 20c"; R944). No commit of this plan is pushed to a contract repository's `m40-build`.
- **No account's package is migrated, republished or re-pinned beyond what the rulings allow** (R30, R60, A8).
- **This repository is public.** No secret, no account id and no production name is written in it. The release document names settings, never their values.
- **Fictional inputs only** in every test, fixture and run on dev.
- **Signed commits, no AI attribution.** Subjects: `Api|PackageFormat|Tests|Docs|Build (M40 area 20): …`.
- **Every task ends green** (R331, R332): `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"`; Task 2 also runs `.github/scripts/run-e2e.sh` (run, never edited).
- **R683's condition stands:** real patient data is not processed until R250's step is done and no 31 job can start.
- **Held states:** "build waits for 0.4.0" (R265); "edition held at 2025-11-30" (R227).

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The bump follows 31's: 32 joins `AcceptedSpecVersions` and `SupportedSpecVersions`; `SpecVersionAdmission.Implemented` is empty; a preview setting that lists 32 stops the host | read, 31's area 19 |
| D2 | The V32 agents catalogue is resolved at every startup once 32 is in the lists, so a defect in it stops the host; the release document says so | read, `engine-v31.md`, "Releasing 31" |
| D3 | The contracts: `supported` and `documents` gain 32, `preview` becomes `{}`, `directories` gains `"32": "v32"`; the version number is the owner's | read, 31's area 19 |
| D4 | Every member of the provenance contract's four preview lists moves to its released list; after the switch a change to the record is storage 14 | P37 |
| D5 | Each contract `m40-build` is merged into its `main` and released before the first release, with 32 still a preview; the provenance contract is released there as `v2027.01.1`, the value `plan-01` put on its `m40-build`, and the other two under numbers the owner chooses; only "32 supported" is merged after go, into `main`, with a merge commit, under the next number the owner chooses; dev runs on branch pins | R829, R835, R946, R961; `plan-01`, D15 |
| D6 | The switch uses two drains with one fictional 32 job in production between them. The eleven example packages are tagged before the second drain; only `test/general` and `general` are tagged inside it, `general` last | R827, as R948 changes it |
| D7 | The first release from `m40-build` has 32 off and carries plans 44, 45 and 47 | 31's precedent; the check, finding 2 |
| D8 | After the first public tag going back is by pins only and the build is fixed forward | R832 |
| D9 | On dev a public package is tried as a fictional account's own package | R815 |
| D10 | The owner says at go or no-go whether the switch comes before or after the edition move | R823 |
| D11 | The Web is deployed before the engine | R825 |
| D12 | The last step: the setting first, then the wait, then the checks, then the deletion | R818, R819; the check, finding 5 |
| D13 | The operator's pin is set back before the pin record is taken | the second read, finding 2 |
| D14 | Going back for an account with no usable pin is the default set to the exact 31 version; the default's own step depends on its value | R161; the second read, finding 3 |
| D15 | The dev-run checklist is filled from the reader's reviews file | R864 |
| D16 | The contracts are pushed and not pinned in Task 1; the lists, the pins and the turned tests move in one commit in Task 2 | the third read, finding 1; `tests/SpecVersionSetTests.cs:45-51` |
| D17 | The content pull request is merged before the second drain, the owner confirming that the merge publishes nothing | R914 |
| D18 | The runbook's fictional package is one of the five concept fixtures; its production job proves the detector too, and only the converter stays unproved | R915, which changes R884 |
| D19 | The owner makes the two commits that move the engine's pins (steps 3 and 11). The second drain's length is written as not measured | R916 |
| D21 | This plan is built last, after `plan-47`. A rebase of its branch is runbook step 6, before the dev run, made by a build session the owner starts; step 11 moves pins and nothing else | R945, which changes R833; the fourth read, finding 4 |
| D22 | Runbook step 3 is a release of each contract, and is marked as not undoable in that respect. The provenance contract's number there is `v2027.01.1`; step 10's is the next number the owner chooses, written into Task 1's draft pull request as the stand-in `v2027.01.2`, which the owner confirms or replaces at go. Task 2's switch commit turns `plan-01`'s `TheProvenanceVersion_Is32s` to that value. 32's record is then one content released twice (R203 as R961 reads it) | R946, R961; the fourth read, finding 5 |
| D23 | The runbook says what is done when `oldestAt32Loads` is false for an example, for `test/general` and for `general` | R947; the fourth read, finding 6 |
| D24 | For this area the build runbook's section "Area 20c" and this plan rule over that runbook's step 5 and "Other repositories" | R944; the fourth read, finding 1 |
| D25 | `engine-v32.md`'s section "Ending 31" is written by `plan-47`, which is built first; this plan adds the runbook's last steps to it and rewrites none of `plan-47`'s paragraphs | R945; the fourth read, finding 4 |
| D20 | A public version is taken to load only when it also passes 32's start check on the host (`plan-44`, `oldestAt32Loads`) | R913 |

## The owner's runbook

Each step is the owner's, in this order. The builder does none of them. **Steps that cannot be undone are marked.** "Back" is how the step is undone, and until when. "The list" is `GET Operator/PublicPins`, read with `switch-pins-v32.cs <folder> --engine <production> --list` (`plan-44`), which prints counts and package names and never an account id. A `--list` run writes only its own `pins-read-<time>.json` in the folder, never the pin record, and works in a folder that holds no record; the account ids are in that file, not on the screen. One operator folder, outside every repository, serves the whole switch. **A way back by redeploy is always made inside a drain** (Drain, the wait for `producing` 0, the deploy, Resume). **How the deploys start** (read by the other agent, 2026-12-28; `other-agent-replies-2026-12-28.md`, "To `message-web-deploy.md`"): every published release, and every start by hand of `main_canada-east-ai-function.yml`, deploys the engine whatever it changes; every push to `main` that touches a path outside `src/Consultologist.Api/**`, `tests/**`, `docs/**`, `*.md` and `tests.yml` deploys the Web, and a release never does; the release workflow neither drains nor resumes, so every drain here is the owner's by hand. **From step 3 to the end** (R989): no release is published but those this runbook names or a fix forward, each inside a drain by hand; the engine's workflow is never started by hand in production, since such a deploy stamps only the commit and the attestation checks expect the release; and nothing is pushed to `main` outside those paths but this runbook's merges and a fix forward. **A release is redeployed** (R990) by re-running that release's workflow run, which keeps its release event and so its tag; if the run can no longer be re-run, by starting the workflow by hand on the release's tag, and the attestation then names the commit only, which the check accepts for that redeploy.

**Before anything**

1. **R125's gate on the SNOMED server is in place** (R506). *Check:* the write request the planning agent wrote is refused.
2. **The other agent's reply to `message-switch-facts.md` is read.** It gives each stored pin as written, the value of `WorkflowPackages__Default`, whether the operator has a pin, and whether a job below 32 is scheduled. Steps 15, 17, 19, 21, 23, 24 and 32 depend on it. *Check:* the owner knows whether the default is an exact version, `latest`, or unset. **As read on 2026-12-28** (`other-agent-replies-2026-12-28.md`): four accounts; three stored pins, `general@latest` twice (the two operators) and one exact pin on an account's own package, `acct-<root>/test/general/general@v2026.12.1`; one account with no pin; the default is the exact version `test/general@v2026.12.1`; no job is in flight, scheduled or parked at any specVersion. **So no account holds a stored pin on public `test/general`: it is in use through the default alone.** The read is made again at the switch, since these are facts of a day.
3. **Cannot be undone in one respect: each contract repository's `m40-build` is merged into its `main`, with a merge commit and never a squash, and each contract is released from that `main`, with 32 still a preview there** (R835, R946), as 31 did (`engine-v31.md`, "Releasing 31": "the contracts are released, and `m39-build` is merged into `main` and released with 31 off"). **The provenance contract is released as `v2027.01.1`** (R961), the value its `m40-build` already holds (`plan-01`, D15; R262), so nothing on that branch and no test changes for this step. **The other two contracts' numbers are the owner's** (R946), each one a number not yet published. **Why a release and not only a merge:** from step 4 every production record is stamped with the version of the contract the engine vendors (`plan-01`, D15), so that version must be one that is published. **Step 10's release of that contract takes the next number** (R961), which reverses R946 on the number. **The owner then makes the commit on the engine's `m40-build` that moves its three pins to the released commits on `main`** (R916), and the suite is run again on that commit. *If it stops halfway:* one or two contract repositories merged and released is harmless; a preview entry binds nothing. *Back:* a published contract version is never withdrawn, which is the one respect. What it holds for 32 is a preview, and a preview entry can still change in a later contract version.
4. **The first release, with 32 off.** *Needs:* plans 44, 45 (its first task at least) and 47 merged into `m40-build`; step 3 done. **One step, done in this order** (R987):
   1. **`m40-build` is merged into `main`** with a merge commit, holding every plan but this one. **The Web deploys on this push** (R988), so this is where the new Web reaches production, before any engine that admits 32 (R825); its notes follow what the engine admits (R800), so with 32 off, against today's engine, it reads as today. *Check:* Profile, in a freshly loaded tab, shows the Web's full commit as this merge commit (R985; `docs/CONFIGURATION.md`, `Build:Commit`).
   2. **A drain by hand,** as step 12: `POST Operator/Drain`, `GET Operator/Drain` until `producing` is 0, and `scripts/show-active-jobs.sh`. The release workflow drains nothing.
   3. **The release is cut from that merge commit.** The engine deploys on it. *Check:* `GET /api/HttpProbe` answers 204; the attestation names the release's commit and no 32, on every instance (`docs/DURABLE_JOBS.md`, "Checking that every instance has been replaced"); the list answers; Profile, freshly loaded, shows the engine's commit as the release's; a 31 job's page and Profile read as before.
   4. **Resume.**

   *Back:* for the engine, the release before it, redeployed inside a drain as the opening says; for the Web, a revert commit on `main`, which deploys by its push. Either at any time before step 13.
5. **Production's settings and roles for 32 are set.** Each was set on dev only by its plan:
   - `DocumentExtraction__ConverterEndpoint`, and the role that lets the app's identity call it (`plan-06`);
   - `Models__standin_model__Version` (`plan-13`);
   - `Services__snomed_search__Address`, `__Key` (a secret) and `__Edition` (`plan-15`);
   - `Detectors__health_text__Address` and `Models__health_text_model__Version`, and the role the Language resource needs (`plan-16`);
   - `Services__snomed_concepts_by_id__Address`, `__Key` and `__Edition` (`plan-19`);
   - the production mailbox's Sent Items and settings looked at (`plan-37`).

   Nothing reads them while 32 is off. A missing one does not stop the host: it refuses each 32 job that needs it, and it makes `oldestAt32Loads` false for a version that needs it (step 19). *Check:* step 16's job, for the settings its package uses. *Back:* unset them, at any time.

**The dev run**

6. **This plan's branch is at `m40-build`'s head** (R945, which changes R833). This plan is built last, on an `m40-build` that holds every other plan, so when nothing has merged there since, this step is only its check. **If anything has merged into `m40-build` since this plan was built** (a fix round; `plan-45`'s second task after the sitting), **a build session the owner starts rebases the branch,** counts again the tests that admit 32 through the preview setting and turns each (Task 2, Step 1), and runs the build, the suite and `run-e2e.sh` (`BUILD-RUNBOOK.md`, "Area 20c"). The owner never rebases it by hand. *Check:* the branch's first parent is `m40-build`'s head, and the three verifications are green on the branch's head. **From here until step 11 nothing is merged into `m40-build`.** If something must be, this step and steps 7 to 9 are made again, so that the build that is released is the build that was read on dev. *Back:* not needed; nothing outside the branch has changed.
7. **Dev is deployed with this plan's branch as step 6 left it,** the contracts on the branch pins of Task 2 (R829), and the preview setting removed in the same deploy. With the setting left, the host does not start. *Check:* the probe answers 204; the attestation names 32 with no preview version. *Back:* dev's previous build with the setting put back.
8. **Each public package is tried on dev as a fictional account's own package** (R815), since a public 32 version on dev would be live in production. **The owner also imports and publishes one fictional 32 package as an operator's own,** the way step 15 needs (R840); Task 3's report says what the engine's doors allow. **An agent the owner starts reads one run of each,** with fictional inputs, and the fixed reading list of R201 (R771). *Check:* `dev-run-checklist.md` is filled from the reader's `migration-reviews.json` (R777, R864), each line with a job id. *Not tried by this:* the content repository's publish at 32, whose first real use is step 19. **The package (R884, R915):** one of the five fixtures at 32 that hold concept nodes (`plan-19`: `general`, `test/general`, `example-two-documents`, `example-v12-constructs`, `composer-gates`), imported under a fictional name as the operator's own. The builder proposes which in the pull request, with the settings its one job reads, and the owner names it. The lookup by id is reached only through a `detect` node (`plan-19`, "The detect route"), so the job uses the detector too. The same package is used in steps 15 and 16.
9. **Go or no-go is the owner's word** (R60). The owner also says whether the switch comes before or after the edition move of about 2027-01-24 (R227, R823), and the longest the second drain may last (step 20). If the edition moves after the switch, every 32 package in use is republished by `plan-40`'s door inside a drain (R224, R778). *On no-go:* production holds a release with 32 off, contracts that list 32 as a preview, and some unread settings. Nothing else has changed.

**The release**

10. **Cannot be undone: the contracts list 32 as supported.** In each contract repository, Task 1's draft pull request is merged into `main` with a merge commit and released under a new version number: 32 supported, every preview member of the record released. **The provenance contract's number is the next one the owner chooses** (R961): Task 1's draft pull request holds the stand-in `v2027.01.2`, and the owner confirms or replaces it at go, before this merge. `v2027.01.1` was step 3's, with 32's record a preview; 32's record is one content released twice, which is how R203's "one contract version for 32" now reads. A published contract version is never withdrawn. **This comes before any production proof (steps 13 and 16), as it did at 31:** a defect of the record found at step 16 is then a change at storage 14. *If it stops halfway:* one contract released and not the others; the rest are released before step 11.
11. **This plan's pull request is merged.** **The owner makes the one commit on its branch that moves its three submodule pins to the released commits of step 10** (R916), **and nothing else: no rebase is made here** (R945; step 6 made it, before the dev run). The suite is green on that exact commit. Then the owner merges the draft pull request into `m40-build` by hand (`BUILD-RUNBOOK.md`, "Area 20c": the driver never merges it), and `m40-build` into `main`, each with a merge commit. Nothing is released yet. **This merge deploys the Web** (R988): it moves the three submodule pointers, which no ignored path covers. The Web it deploys is this plan's, which changes no Web, with everything merged into `m40-build` since step 4 (`plan-45`'s Task 2 after the sitting, if it came then). Until step 13 it meets step 4's engine, with 32 off, so its notes read as today (R800). **Profile, in a freshly loaded tab, then shows the Web's full commit as this merge commit** (R985). *If the suite is red after the pins move:* the contracts say "supported" and no engine does yet; nothing is merged until it is green. *Back:* a revert on `main`, before step 13.
12. **First drain:** `POST Operator/Drain`, then `GET Operator/Drain` until `producing` is 0, and `scripts/show-active-jobs.sh`. *Back:* Resume.
13. **`WorkflowPackages__PreviewSpecVersions` is removed if it is set, the release is cut from step 11's commit, and the engine is deployed with 32 on.** *Check:* the probe answers 204 and the attestation names the release's commit and 32, on every instance. **A tab open since before step 4 still runs the old Web** until its user clicks Reload on the new-version banner; nothing reloads it (`docs/CONFIGURATION.md`, "How a new build reaches an open tab"; R986). From here such a tab can meet an engine that admits 32, so R825's order holds only for tabs loaded since step 4. *If the host does not start:* jobs stay parked and the drain's flag survives; step 4's release is deployed again, inside this drain. *Back:* step 4's release, redeployed inside a drain, **until an account other than the operator has published or pinned a 32 version;** the list shows it (step 14's check). For the operator's own package of step 15 the way back needs step 17 first.
14. **Resume.** The jobs parked in step 12 run at the version resolved when they were submitted, which is 31 or below. No 32 output has left yet. **From here any account may import and publish a 32 package of its own, and publishing moves the publisher's own pin to it,** which is how such an account reaches 32 without any step of this runbook. *Check, before any later way back by redeploy:* the list shows no account whose resolved pin is at 32.
15. **The operator imports and publishes one fictional 32 package as the operator's own.** Publishing writes the operator's pin to it. **The operator's stored pin as it was is noted first,** from the `pins-read-<time>.json` of a `--list` run; the screen prints no account id. The package is the one of step 8 (R884, R915).
16. **Cannot be undone in one respect: one fictional 32 job is run in production** (R827), on that package, with fictional inputs. It leaves the first record at storage 13. *Check:* the job completes; its record downloads and verifies; the record has a completed row for each kind of producer the package has (an agent node, a `retrieve` on each service the package uses, a `detect`), which shows that each setting of step 5 the package uses was read. A setting no node of that package uses is not shown by this job, and the checklist names which. **This is the evidence for the tags.** **What this job proves and does not (R915):** it proves the detector as well as the model and the lookup, so the Language resource's role of step 5 must work or this step fails. It does not prove the converter, whose production setting stays unproved until a job with a file input runs.
17. **The operator's pin is set back to what step 15 noted,** through the account's own settings, as any account sets its pin; where the operator had no pin before, setting back is deleting the setting. The pin record of step 21 must not hold the operator's own fictional package: the route never moves a pin on an account's own package, so the operator would stay on it. *Check:* a `--list` run's read file shows the operator's stored pin as it was. *Back, for the build, from here until step 19:* step 4's release, redeployed inside a drain, while `scripts/show-active-jobs.sh --window 10080` prints no line whose engine is 32, `GET Operator/Drain` shows `parked` 0, and the list shows no account whose resolved pin is at 32. The operator's 32 package and the storage 13 record of step 16 stay in the stores either way.
18. **The content pull request is merged in `consultologist-workflows`** (R914), with a merge commit. **The owner confirms first that the merge itself publishes nothing:** that repository's CI is not on the planning machine and was not read. If the merge would publish, stop here: the order of this step is then the owner's to rule again. *Back:* a revert in that repository, at any time before step 19.
19. **Cannot be undone: the first public tag at 32. The eleven example packages are tagged, before the second drain** (R948, which changes R827 and R916). No job is parked for this step, so the content repository's first publishes at 32, whose length is not known, cost no clinician a wait. **Needed first:** a `--list` run's read file shows no account whose stored or resolved pin names an example package. R948 rests on the other agent's earlier read that none does, and that read was not made again. **If one does, stop:** that account would move to 32 at the tag with no drain, and the order is the owner's to rule again. Then, in `consultologist-workflows`, on the merged `main` of step 18, one example package is tagged first, one tag for each push. This is the first real use of the content repository's publish at 32, on a package no account uses. *Check:* `--list --package <that example>` shows its `oldestAt32`, and `oldestAt32Loads` is true. **That answer includes 32's start check on this host** (R913): the version's models, services and detectors at the versions and editions production serves. So a version the content repository published against other catalogues is seen here, before any clinician's package is tagged. Then the other ten example packages, each read the same way. The three with no 31 version go from 30 to 32 on `latest`. *If an example's publish fails its check, or its `oldestAt32Loads` is false:* nothing is parked and no account uses it. It is mended by a newer version (R832); by R947 the route's 32 version for a package is the oldest at 32 that passes the check, so the list's `to32` (`plan-44`) then names the mended one, while `oldestAt32Loads` stays false for the first. **The second drain does not begin until every example has a `to32`,** or the owner says the switch goes on without that example. *Back:* none for a tag. **From this step the build is fixed forward** (R832).
20. **Second drain,** as step 12. **Its length is not measured** (R916). It holds two tags with a CI publish each (`test/general` and `general`), three script runs and, in one case, an app restart (step 24), and every clinician's job is parked for all of it. The eleven examples' publishes are no longer inside it (R948). `engine-v31.md` ("What the release workflow must call, in order") caps a release's wait for `producing` at 60 minutes; nothing caps this drain, so the owner says at step 9 how long it may last before the switch is abandoned as steps 22 and 23 say.
21. **The pin record:** `switch-pins-v32.cs <the operator folder> --engine <production>` with no other option. It writes `pins-before-switch.json` and moves nothing. `test/general` and `general` have no 32 version yet and are reported as `no pair yet`; the eleven examples show a pair, and no account's pin is on one (step 19). The run exits 0. *Check:* the counts are the accounts the owner expects, by kind; `default.asSet` is what step 2 said; no account id is printed.
22. **`test/general` is tagged,** read with `--list --package test/general` as in step 19, and its exact pins moved (as read on 2026-12-28 there is none: no account holds a stored pin on it, the script moves nothing and exits 0, and the account that reaches it does so through the default, which step 24 moves; what this step says of "the one account" and of `--back` applies only if a stored pin on it exists by then): `switch-pins-v32.cs <the operator folder> --engine <production> --package test/general --write`. *Check:* `oldestAt32Loads` is true; the record shows each pin moved or left, with the pin as found. *If the tag is made and the pin not moved:* the account stays at 31, which is harmless. **If `oldestAt32Loads` is false** (R947): the route refuses the forward move, so the account stays at 31 and nothing has changed for it. The owner then either mends it inside this drain with a newer version, which by R947 becomes the route's 32 version once it passes the check (the list's `to32` names it), and runs the move again; or abandons. `test/general` is the only package tagged before `general` that holds `general`'s nodes, so a `false` here is the last warning before step 23. **Abandoning before step 23** (a publish fails its check, the answer is false, the drain's limit is reached): if this step's pin was moved, `--back --write` for `test/general` is run first, from the same folder, so that the one account is at 31 again before its parked jobs start; then Resume. Clinicians on `general` are at 31 either way. The tags made stay. **The folder is kept:** it holds the only record of `test/general`'s moved pin, and `--back` for it is run from that folder even when a later attempt uses a new one. *Back:* the same command with `--back --write`.
23. **Last point of return for clinicians: before this step. `general` is tagged last.** From this tag an account whose stored pin is `general@latest` runs 32. **So does every account with no usable pin, when the default is `latest`, `general@latest` or unset** (the resolver then falls back to `general@latest`); step 2 says which. The tag is read with `--list --package general`, and then, **whether or not any account holds an exact pin on `general`,** this is run: `switch-pins-v32.cs <the operator folder> --engine <production> --package general --write`. It moves each exact pin, the operator's among them when it is one (R834); with none to move it moves nothing and exits 0. *If the tag is made and the CI publish is pending or failed:* nothing has changed for any account until the version is in the registry; the list shows it. **If `oldestAt32Loads` is false for `general`** (R947): do not Resume. Every job is still parked, so nothing has run at 32. The three parts of *Back* below are made first, inside this drain, and then Resume: every account runs 31. When a mended version is tagged and the list's `to32` names it, the third part is made inside a drain of its own. *Back, three parts:* `switch-pins-v32.cs <the operator folder> --engine <production> --package general --back --write`, which sets back each pin the switch moved and writes each pin the record holds as `latest` as the exact 31 version (R811), **from the record alone, whether or not the forward run was made;** **`WorkflowPackages__Default` set to the exact 31 version of `general`,** which is the only way back for an account with no usable pin (R161), needed whenever the default was not already an exact 31 version; and later, when the fault is mended, `--restore-latest --write` and the default put back as it was.
24. **`WorkflowPackages__Default`, by what step 2 said.** As read on 2026-12-28 it is an exact 31 version, `test/general@v2026.12.1`, and one account with no pin resolves to it. If it is an exact 31 version, it is set to the 32 version by hand; it is an app setting, so the app restarts inside the drain, and the drain's flag survives. *Back:* the exact 31 version. If it is `latest`, `general@latest` or unset, nothing is set: those accounts moved with step 23's tag, and their way back is in step 23.
25. **Cannot be undone: Resume.** The parked jobs start, and the first 32 letters and emails leave. A job parked after step 23's tag runs at 32 whatever the pins say later (`plan-44`, "Going back by pins"). *Check:* one fictional job on `general` runs at 32, and its record downloads and verifies.
26. **The list is read again,** with `--list`, now that the tags, the pins and the default have moved. *Check:* it names every account whose resolved pin is still below 32. The record of step 21 cannot show this: it was made before the two tags that move accounts.
27. **Cannot be undone: each account's owner whose package stays at 31 is told,** by email, with a date (R30, R61). They are the accounts step 26's read names.
28. **Afterwards, when wanted:** the first real run of the door's `to` call (R784), at the next model swap or edition move, inside a drain (R778). **Every 32 job accepted during such a drain ends failed at Resume, with the clinician's message** (R942; `plan-40`, `plan-47`): its package's version is no longer for this engine. The door's script prints how many are parked, so the owner knows the number before Resume.

**From step 19 the build is fixed forward** (R832). Going back is by pins and the default only, and it leaves a rerun of a 32 job, a scheduled 32 job, a parked job and every 32 record as they are (`plan-44`, "Going back by pins").

**The last step (R250), later and on the owner's word**

29. **The one account's own 31 package reaches 32 on that account's request** (A8; R977, which closes R780 and R820): its owner imports and publishes the migrated folder, and publishing moves that owner's pin. As read on 2026-12-28 it is `acct-<root>/test/general/general`, pinned at an exact 31 version by the account that owns it; the pin route never moves it (`plan-44`, "An account's own package is always `refused`"). **Until it is at 32 that account's jobs run at 31, and the last step is not taken:** steps 30 and 33 are where that is checked.
30. **The list is read:** every account's resolved pin is at 32, the one account's own package among them (R977). If one is not, its owner is told and the step waits until it is.
31. **`Jobs__MinimumSpecVersion=32` is set** (`plan-47`), **on dev first and then in production** (R979: dev calls the same two agents, so dev refuses below 32 and has made its own wait of step 32 before step 35), with no drain on and nothing parked. It needs a build that has `plan-47`; any other ignores it without a word, so no release before step 4's is ever redeployed from here. It is an app setting, so the app restarts. *Check:* a start on a fictional 31 package is refused with the sentence, which Create shows on load; a 32 job runs. *Back:* unset it, **only until step 34**.
32. **Wait until no job below 32 is scheduled, in flight or parked** (R819), in production and on dev (R979). As read on 2026-12-28 production holds none at any specVersion, and the latest time any job was ever scheduled for was 2026-11-08; the read is made again here. A job already asleep on a schedule is in frozen code and wakes whatever the setting says; it sleeps at most seven days. *Check:* `scripts/show-active-jobs.sh --window 10080` prints **no line whose engine column is `5-30` or `31`**, and `GET Operator/Drain` shows `parked` 0. The script lists every live job at any window; the window changes only each line's note and the verdict. **The script's verdict line is not the check:** with its default window of 30 minutes it says "Safe to release" while a job sleeps for six days. A job below 32 that is suspended, or that waits on something that does not come, holds this step until it ends or the owner cancels it.
33. **The list is read again:** every account's resolved pin is at 32. If one is not, the step waits, as in step 30.
34. **R683's condition is confirmed by the owner:** no real patient data has been processed while a job below 32 could start. **From here the setting is never unset.**
35. **Cannot be undone: the other agent deletes the two agents the engine uses that carry the tool, `test-json` and `concept-extraction` by the catalogue's names, and stops the MCP app,** on a message the planning agent writes when the owner asks. **Thirteen agents' latest versions carry the tool** (the other agent's read, 2026-12-28); the other eleven are test and spike agents the catalogue does not name, and stopping the app breaks every one of them. **So before the app is stopped the other agent lists the eleven and the owner decides each, one by one** (R978): the last step deletes only the two. *Needs:* steps 31 and 32 done on dev as well as in production (R979). `Terminology__InfoUrl` is unset if `plan-47`'s reading allows (R821). The SNOMED server stays. The agents' definitions stay in the agents repository as history (R822). **Foundry is shared, so this ends 31 on dev too.** *If it stops halfway* (the agents deleted and the app still up, or the reverse): the rest is done; neither half can be put back.
36. **R250's step is called done.** #1450's text on GitHub is brought up to date by the owner.

## What stays in production stores when 31 retires

The release document says it, so nobody takes "31 is retired" for "31's data is gone":

- every record of 31 and older, which History keeps opening (part 09 § 12);
- held inputs and run text until the retention sweeps take them, and orchestration history for seven days;
- every package version of 31 and older in the registries, with its compiled form;
- telemetry already written, the hashes of R683 among it;
- the definitions of the two agents the engine used, in the agents repository (R822; R978).

## Review Focus

1. **A host that stops at startup after the bump** → `APreviewSettingListing32_StopsTheHost_WithTheSentence`, `WithNoSetting_32IsAdmitted`, `ADefectiveV32Catalogue_StopsTheHost` (Task 2).
2. **A test still admitting 32 through the setting** → the builder's count and list; `NoTest_Admits32ThroughThePreviewSetting` (Task 2).
3. **A preview member of the record left behind** → `EveryPreviewList_IsEmpty`, `EveryMemberThatWasPreview_IsReleased` (Task 2).
4. **The runbook in the repository drifting from this plan** → `TheRunbook_HasItsThirtySixSteps_AndMarksTheSevenThatCannotBeUndone` (Task 3).
5. **A package or a reading line missed on dev** → `TheChecklist_NamesEveryPublicFixture_AndEveryLineOfTheReadingList` (Task 3).

---

### Task 1: The contracts, pushed and not pinned

**Files (submodules only; each a new branch from that repository's `m40-build`, never that repository's `m40-build` itself (`BUILD-RUNBOOK.md`, "Area 20c"), and a draft pull request that the owner retargets to that repository's `main` once runbook step 3 has merged `m40-build` there (R835); never merged by the build). Nothing in this repository changes in this task, and no pin moves:**
- `external/consultologist-package-format`: `spec-versions.json` (D3; `version` left for the owner)
- `external/consultologist-provenance`: `provenance-versions.json` (D4: all four preview lists emptied, each member moved to its released list; `version` is the stand-in `v2027.01.2`, the number after step 3's `v2027.01.1`, which the owner confirms or replaces at go; R961) and `provenance-record.md`
- `external/consultologist-agents`: its README (32 is no longer a preview; the two agents with the tool stay as history, R822)

- [ ] **Step 1:** Read the four preview lists at `m40-build`'s head and write them in the pull request: storage 13 and node hash definition 8 are expected, and any other is listed too.
- [ ] **Step 2:** The three content commits, each on its new branch. Run each repository's own check script. Push. **Do not move a pin:** with the pins moved and the engine's lists still ending at 31, `tests/SpecVersionSetTests.cs`'s `WhatTheEngineRuns_IsWhatTheRegistryPublishes` fails, and with the lists moved first it fails the other way. The suite of this repository is run and is green, unchanged.

### Task 2: The switch: the lists, the pins and the turned tests, in one commit

**Files:**
- Modify: `src/Consultologist.PackageFormat/WorkflowPackageValidator.cs` (`:32`), `src/Consultologist.Api/Workflow/WorkflowPackageStore.cs` (`:97`), `src/Consultologist.Api/Workflow/SpecVersionAdmission.cs` (`Implemented` empty), `src/Consultologist.Api/ApiServices.cs` (the V32 catalogue resolved at every startup), `docs/CONFIGURATION.md` (the preview setting's row); the three submodule pins, moved to Task 1's branch commits
- Test: `tests/V31Engine/SpecVersionAdmissionTests.cs` (shared code's tests, `plan-01` D14), `tests/V32Scaffold/PackageDoorsTests.cs`, `tests/V32Scaffold/JobDoorsTests.cs`, `tests/SpecVersionSetTests.cs`, `tests/EngineAttestationTests.cs`, `tests/V32ContractsTests.cs`, `tests/ProvenanceVersionSetTests.cs`, and every file the count of Step 1 finds

**Earlier tests this task turns, all in the one commit:**
- `tests/SpecVersionSetTests.cs`: `WhatTheEngineRuns_IsWhatTheRegistryPublishes` stays as it is and is green only once both sides have moved; `TheEngineAdmits5To31` becomes `TheEngineAdmits5To32` (`Enumerable.Range(5, 28)`); `TheRefusalSentence_StillReadsAsASentence` expects "…29, 30, 31 or 32".
- `plan-01`'s `V32ContractsTests.TheProvenanceVersion_Is32s` is turned to hold the vendored provenance file's `version` equal to Task 1's value for the supported release (R961); if the owner replaces the stand-in at go, the same build session that makes runbook step 6 or step 11 turns it again.
- `plan-01`'s `ThePreview_Holds32` and `ThirtyTwo_IsNotSupportedYet` are removed; `ASettingListing32_AdmitsIt` and `WithNoSetting_32IsNotAdmitted` are turned; the not-admitted rows of `PackageDoorsTests` go, since nothing can reach them.

- [ ] **Step 1:** **Count and list every test that admits 32 through `WorkflowPackages__PreviewSpecVersions`** (today the word is on 25 lines in 8 files for 31 alone; 32's count is the builder's to make). **`plan-47`'s tests are among them,** since this plan is built after it (R945). The list goes in the pull request. **The count is made again, and each new test turned, at every rebase of this branch** (runbook step 6): a test added to `m40-build` after this plan was built can admit 32 only through the setting.
- [ ] **Step 2:** Failing tests: Review Focus 1, 2 and 3; `S09001_Lists32`; `ThirtyTwo_IsSupported`; `ThePreview_IsEmpty`; and the turned tests above.
- [ ] **Step 3:** Implement, and move the three pins to Task 1's commits in the same change. Each listed test admits 32 with no setting. Search `AcceptedSpecVersions|SupportedSpecVersions|ReaderSpecVersions` in `src`, `scripts` and `tests`, classify each use as 31's area 19 did (reads, or admits), and list any that changes. The pull request says the pins must be moved again, to the released commits, before this plan's pull request is merged (runbook steps 10 and 11, which are the owner's). Run; full suite; `run-e2e.sh`. **One commit:** no commit of this task holds the lists without the pins or the pins without the lists.

### Task 3: The release document, the checklist and the pull request

**Files:**
- Modify: `docs/customizable-workflow/engine-v32.md`: "Before 32 leaves preview", "Releasing 32" (the runbook above, with its checks and ways back), "Going back", "What stays when 31 retires"; and in "Ending 31", which `plan-47` wrote (D25), the runbook's last steps are added after `plan-47`'s paragraphs, none of which is rewritten
- Create: `docs/customizable-workflow/package-format-v32/dev-run-checklist.md`: one line for each of the thirteen public packages; R201's once-on-dev runs, with the line for text written twice (R850; `plan-39`'s tenth reading id, `text_written_twice`); the line for a macro's text placed although its instruction's condition is false (R897; `plan-39`'s eleventh, `macro_text_where_condition_false`); the lines plans 36, 37 and 38 carried; the operator's own fictional 32 package (R840); which of step 5's settings that package's nodes use. Each line has a place for a job id and for the `review` entry, **which is copied from the reader's `migration-reviews.json`** (`plan-39`; R777, R864; an entry's `version` is `null` as the script writes it and is filled by the reader with the version dev's publish gave, `plan-39` D12): the checklist is the owner's page, the reviews file is the record
- In the pull request (R884, R915): the builder proposes the fictional 32 package for steps 8, 15 and 16, one of the five concept fixtures at 32 (`plan-19`), with the settings its one job reads: the model, the detector and its model, the lookup by id and, for the four that propose a term, the search service. The runbook and `dev-run-checklist.md` say that the job proves the detector too and that the converter is not proved by it.
- Create: `docs/customizable-workflow/package-format-v32/release-steps.json` (the step numbers, their titles, and which cannot be undone)
- Test: `tests/V32Scaffold/ReleaseDocumentTests.cs`

- [ ] **Step 1:** **The builder's report for R840.** Read 32's import and publish doors (`plan-01`'s `PackageDoorsTests` names them) and write in the pull request whether an operator account can import and publish a 32 package as its own and pin it, on a host that admits 32, and by which calls. One test on substitutes pins the answer: `AnOperator_CanImportPublishAndPinA32Package_AsItsOwn`. **If the doors do not allow it, block:** runbook steps 8 and 15 then need another way, which is the owner's to rule.
- [ ] **Step 2:** Failing tests: Review Focus 4 and 5. The first holds `engine-v32.md`'s numbered steps to `release-steps.json`; the second holds the checklist to `plan-39`'s `ReadingList` and to the thirteen names of `tests/Fixtures/ByteEquivalence/vendored/index.json`.
- [ ] **Step 3:** Write the documents. No setting's value, no account id and no production name is in them. Run; full suite.
- [ ] **Step 4:** Open the pull request into `m40-build` **as a draft, marked not to be merged by the build or the driver** (`BUILD-RUNBOOK.md`, "Area 20c"), with: the list of Task 2's first step; the preview lists of Task 1; the addresses of the three contract pull requests; Step 1's report; the runbook; and the things in it that are the owner's to confirm: how the Web deploys; whether the release workflow drains and resumes by itself; that merging the content pull request publishes nothing (step 18); that no account's pin names an example package (step 19); the default's value; the package of step 15; how long the second drain may last; each contract's version number for step 3, and who sets the provenance contract's `version` to it. Commit.

---

## Verification (end to end)

1. Build and suite green at each task's end; `run-e2e.sh` green after Task 2; `V31FrozenTests` green.
2. A host with no setting admits 32; with `WorkflowPackages__PreviewSpecVersions=32` it stops with the sentence.
3. The contract tests are green on the branch pins, in the same commit that moves the lists.
4. The runbook in `engine-v32.md` has thirty-six steps, seven of them marked as not undoable (3 in one respect, 10, 16 in one respect, 19, 25, 27, 35); the last point of return for clinicians is before step 23; the build is fixed forward from step 19.
5. Nothing of this plan is verified on dev or in production by the build.

## Not verified while planning (the builder reports, and stops where noted)

- Anything of 32's code; every line number is 31's.
- Any production or dev fact by the planning agent. The other agent's read of 2026-12-28 gives the ones the runbook needs (`other-agent-replies-2026-12-28.md`); they are a day's facts and are read again at step 2.
- The release and deploy workflows were read by the other agent on 2026-12-28, not by the planning agent (`other-agent-replies-2026-12-28.md`, "To `message-web-deploy.md`"); they are a day's facts and are read again at step 2. **How long GitHub lets a workflow run be re-run, and that a re-run keeps its release event** (R990): the planning agent's knowledge of GitHub (30 days), not checked.
- What today's Web, in a tab open since before step 4, shows for a 32 package and a 32 job (R986). `plan-01`, D10, expects a 32 package to open read-only, since the Web's gates are `>= 31`; nothing has tried it with a 32 job. The builder of `plan-45` reports it.
- The value of `WorkflowPackages__Default` in production (steps 2, 23 and 24 are written for each case).
- Which of the five concept fixtures the operator uses in steps 8, 15 and 16, and so which of step 5's settings that job proves (R915).
- Whether an operator can import and publish a 32 package as their own through the engine's doors (steps 8 and 15); Task 3's first step reports it and blocks if not.
- How an operator sets their own stored pin back (step 17). Publishing set it in step 15; the way back is the account's own settings door, and a delete where there was no pin before. Which calls those are at 32 is Task 3's first step to report.
- What a host with 32 off shows for the operator's own 32 package and for the storage 13 record of step 16, after a way back by redeploy (steps 13 and 17). A guess from `plan-01`, Task 8: S09-001 for the package; the record's page is not known.
- Whether merging the content pull request publishes anything (step 18): the owner confirms it.
- **Whether any account's pin names an example package** (step 19). R948 rests on the other agent's read of 2026-12-24 that none does; it was not read again. Step 19 reads the list first and stops if one does.
- Whether a builder session can open a draft pull request in a contract repository and in `consultologist-workflows`; the driver's code and factoryctl were not read.
- How long the second drain lasts (step 20): not measured. How long the eleven examples' publishes take (step 19): not measured either, and no job waits on them.
- Whether a job below 32 can wait without end (step 32).
- How `consultologist-workflows` and its CI are laid out.
- Whether a re-created Foundry agent would keep the version a 31 package pinned.
- The branch name against factoryctl.

## Names this plan invents

`dev-run-checklist.md`, `release-steps.json`, `ReleaseDocumentTests`, the section titles of `engine-v32.md`, every test name, and the branch `m40-area-20c`. None is checked against factoryctl.

## Revisions

**Step numbers in this first table, and in the table of the third read below it, are those of the runbook as it stood at each revision.** The third read added one step; the fourth read added one more and moved one (see the last table): the runbook is now thirty-six steps.

| Source | What changed from the first draft |
|---|---|
| R813, R833 | One of four plans, holding the runbook; never merged by the build and rebased last |
| R815 | Step 7 (written "step 5" until the third read; that was the number in the first draft): a fictional account's own package, not test names in a registry |
| R823 | The edition order is said at go or no-go; the draft's own step for it is gone |
| R825 | The Web first |
| R827 | Two drains; one fictional 32 job in production between them; an example package tagged first and `general` last |
| R829 | The contracts merged after go, with merge commits; the pins moved and the suite run again. **Changed by R835, two rows below:** only "32 supported" is merged after go |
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
| R835, R840 | Ruled after the revision. **This row first said "as the plan already had them", which was false for the runbook's steps: the second read found R835 not applied.** It is applied now (steps 3 and 9, Task 2), and R840's report is a step of Task 3. The rulings: the contracts' `m40-build` merged to their `main` before the first release with 32 still a preview, and "32 supported" released after go, as 31 did (`engine-v31.md`, "Releasing 31"); the fictional 32 package of step 14 tried on dev at step 7 (written "step 13" and "step 5" until the third read), and the builder reports whether the engine's doors allow it |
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

## Revisions (2026-12-27, after the third independent read)

| Source | Change |
|---|---|
| Finding 1 | Tasks 1 and 2 could not each end green: `SpecVersionSetTests.WhatTheEngineRuns_IsWhatTheRegistryPublishes` holds the engine's list equal to the pinned contract's. Task 1 is now the contracts, pushed and not pinned; Task 2 is the switch, with the lists, the three pins and the turned tests in one commit. `TheEngineAdmits5To31` and `TheRefusalSentence_StillReadsAsASentence` are named as turned. D16 |
| Finding 2; R913 | Step 20's check says what `oldestAt32Loads` proves: 32's start check on the host, so a version the content repository published against other catalogues is seen before `general` is tagged. Step 5 says a missing setting makes it false. D20 |
| Finding 3 | Step 22 gives its command in full and is run whether or not any account holds an exact pin on `general`; its way back is from the record alone (`plan-44`) |
| Finding 4; R914 | A new step 17 merges the content pull request before the second drain, the owner confirming that the merge publishes nothing. Step 20 tags on the merged `main`, and says what to do when the switch is abandoned before step 22 and that the folder is kept. **The runbook is thirty-five steps;** every step from the old 17 on is one higher. D17 |
| Finding 5 | The runbook's opening says what a `--list` run writes and that it needs no record; one folder serves the switch; step 19 no longer asks for a new folder |
| Finding 9; R915 | The fictional package is one of the five concept fixtures; step 15 proves the detector too, and only the converter stays unproved; its check no longer contradicts itself. D18 |
| Finding 10 | Step 12's way back is limited by another account's 32 version, and the operator's own by step 16; what the older host shows for the operator's leftovers is listed as not verified |
| Finding 15; R916 | The owner makes the two pin-moving commits (steps 3 and 10). D19 |
| Finding 16; R916 | The second drain's length is written as not measured, with what it holds; the owner sets its limit at go (steps 8 and 18). The eleven examples are tagged first, then `test/general`, then `general`. **R916 says "twelve example packages"; the vendored index holds eleven beside `general` and `test/general`,** and the plan follows the index |
| Finding 17 | Whether the release workflow drains and resumes by itself is written as the owner's fact (step 4, *Not verified*), with what follows if it does. The workflow was not opened |
| Finding 18 | Three stale rows of the first Revisions table corrected in place, with a note on its step numbers; how the operator's pin is set back is corrected (publishing set it; a delete where there was none) |
| The reader's table of steps | "If it stops halfway" is said for steps 3, 9, 10, 12, 21, 22 and 34; step 13 says publishing moves the publisher's own pin; step 14 says the pin is noted from the read file; step 31 says the script lists every job at any window and what holds the step |
| R897 | The dev-run checklist takes the reading-list line for a macro's text placed although its condition is false, if `plan-39` holds it by then |
| The cross-plan pass after the third read | The checklist names both added reading ids as `plan-39` holds them, eleven in all; a reviews entry's `version` is filled by the reader, not the script |

## Revisions (2026-12-28, after the fourth independent read)

**The runbook's numbers, old to new.** Steps 1 to 5 keep their numbers. A new step 6 is the branch brought to `m40-build`'s head. The example tags move from inside the second drain to before it.

| Step | After the third read | Now |
|---|---|---|
| The branch at `m40-build`'s head (new) | | 6 |
| Dev deployed; the dev try; go or no-go | 6, 7, 8 | 7, 8, 9 |
| The contracts list 32 as supported | 9 | 10 |
| This plan's pull request merged | 10 | 11 |
| First drain; deploy with 32 on; Resume | 11, 12, 13 | 12, 13, 14 |
| The operator's package; its job; the pin set back | 14, 15, 16 | 15, 16, 17 |
| The content pull request merged | 17 | 18 |
| The first public tag: the eleven examples | 20 | 19 |
| Second drain | 18 | 20 |
| The pin record | 19 | 21 |
| `test/general` | 21 | 22 |
| `general`; the last point of return is before it | 22 | 23 |
| The default; Resume; the list; the owners told; afterwards | 23 to 27 | 24 to 28 |
| The last step: the account's package; the list; the setting; the wait; the list; R683 confirmed; the deletion; done | 28 to 35 | 29 to 36 |

Cannot be undone: 3 (in one respect, new), 10, 16 (in one respect), 19, 25, 27, 35. Fixed forward from step 19. The setting's way back ends at step 34.

| Source | Change |
|---|---|
| Finding 1; R944 | The sentence "that runbook wins" is gone. The plan says where it and the build runbook's section "Area 20c" rule: a draft pull request the driver never merges; contract commits on a branch of their own; no area waits for this one; a rebase by a build session. A missing section is a block. Task 1, Task 3's last step and the Global Constraints say the same. D24 |
| Finding 4, and the reader across the plans, finding 2; R945 | Built last, after `plan-47`. Step 6 is the rebase, before the dev run, by a build session the owner starts, with the count of Task 2 made again; step 11 moves pins and nothing else. Which plan writes "Ending 31" is said. D21, D25 |
| Finding 5; R946 | Step 3 is a release of each contract under the owner's numbers, marked as not undoable in that respect; `v2027.01.1` is step 10's. **What R946 left** (the provenance contract's number at step 3 against `plan-01`'s D15) is settled by R961, in the row below. D22 |
| Finding 6; R947 | Steps 19, 22 and 23 say what is done when `oldestAt32Loads` is false; step 22 says that `--back` for `test/general` comes before a Resume that abandons. D23 |
| Finding 13; R948 | The eleven examples are tagged at step 19, before the second drain, after a read of the list that stops if any account's pin names an example. The second drain holds two tags. D6 |
| Finding 14 | Step 2 names every step that depends on the reply; the citations of plans 06, 13, 15, 16, 19 and 37 and of `engine-v31.md` are by section; D4 no longer cites `plan-32`; the row of the third read on the eleventh reading id is settled (`plan-39` holds it) |
| Finding 16 | A way back by redeploy is made inside a drain: the runbook's opening, and steps 13 and 17 |
| R942 | Step 28 says that every 32 job accepted during a later swap's drain ends failed at Resume, with the clinician's message |
| Cross-plan pass after the fourth read (2026-12-28) | Citations of other plans by line number are replaced by the decision, task or section they name |
| R961 | Step 3 releases the provenance contract as `v2027.01.1`, the value its `m40-build` holds, so nothing changes before step 3. Step 10's release takes the next number: Task 1's draft pull request holds the stand-in `v2027.01.2`, the owner confirms or replaces it at go, and Task 2 turns `TheProvenanceVersion_Is32s`. The *Not verified* line is gone. It reverses R946 on the number. D5, D22, steps 3 and 10, Task 1, Task 2 |

## Revisions (2026-12-28, after the other agent's replies)

| Source | Change |
|---|---|
| The reply to `message-switch-facts.md` | Step 2 carries the facts as read: three stored pins, the default `test/general@v2026.12.1`, no job in flight. No account holds a stored pin on public `test/general`; steps 22 and 24 say so. The runbook stays thirty-six steps, with the same seven that cannot be undone |
| R977 | Step 29: the one account's own package reaches 32 by its owner's import and publish; steps 30 and 33 hold the last step until it has |
| R978 | Step 35 deletes only the two agents the engine uses; the other agent lists the other eleven for the owner before the MCP app is stopped |
| R979 | Steps 31, 32 and 35: dev refuses below 32, and has made its wait, before production's last step |
| R984 | Steps 4 and 11: how the Web deploys and whether the release drains are asked of the other agent (`message-web-deploy.md`); "the owner's to confirm" stays until the reply |
| R985 | Steps 4 and 11: the check reads Profile's two commits in a freshly loaded tab |
| R986 | Step 13: a tab open since before step 4 keeps the old Web; "Not verified" names what it shows for 32, reported by `plan-45`'s builder |
| R987 | Step 4 is one step in four parts, in order: the merge (the Web deploys), a drain by hand, the release (the engine deploys), Resume; its way back names each |
| R988 | Steps 4 and 11 say the Web deploys on their merge; step 11's Web holds what merged into `m40-build` since step 4 |
| R989 | The opening: how the deploys start, as read; from step 3 no release, start by hand or push to `main` but this runbook's, each release inside a drain by hand. The "if the workflow drains by itself" passages are gone |
| R990 | The opening: a release is redeployed by re-running its workflow run, else by a start by hand on its tag; "Not verified" names the re-run's limit |
