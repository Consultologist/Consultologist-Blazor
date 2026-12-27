# specVersion 32 the public pins and the public packages Implementation Plan (Milestone 40, area 20, first pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 20 in one plan. The owner ruled its sixteen points (R810 to R825), and R813 cut the area into four pull requests; this is the first. An independent reviewer, who did not write the draft, then read it against the sources; its findings are applied, and the owner ruled the nine points it raised (R826 to R834). A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27, and the owner ruled the points that reading raised (R869, R870). The section *Revisions* at the end lists what changed. Nothing of 32's code exists, so every line number is 31's, read on `m40-planning`.

## Context

Area 20 is the last area of Milestone 40: "Turning 32 on: the dev run, the switch, the last step" (`milestone-size.md`, row 20). It is four pull requests (R813):

| Order | Plan | Holds |
|---|---|---|
| First | this plan | The switch's tools: the list of every account's pin, the pin move by account, the script and its record; the public packages' 32 source; the jobs script learning 32's orchestrator |
| Second | `plan-45-wordings-and-profile-preview.md` | The Profile card's letter preview at the engine's version; the ruled wordings applied |
| Third | `plan-46-lists-contracts-and-release.md` | 32 in the compiled-in lists, the contracts, the release document. **It holds the owner's runbook.** Never merged by the build |
| Fourth | `plan-47-refusal-below-32.md` | The refusal of a job below 32, behind a setting (R250) |

**The owner's runbook has one home: `plan-46`.** This plan holds only its own owner steps and points there for the rest.

Most of area 20 is the owner's work. A builder writes code, scripts, tests and documents. Only the owner deploys, changes a setting, tags, drains, runs anything on dev or in production, or writes to an account's owner.

The branch is written as `m40-area-20`, into `m40-build`; the name is not checked against factoryctl. The build's runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, that runbook wins.

**Not this plan's:** any deploy, setting, tag, drain, publish or pin move on dev or in production; the bulk publish door (`plan-40`); the lists and contracts (`plan-46`); the refusal (`plan-47`); how the one account's own 31 package reaches 32 (R820, after the other agent's reply).

**Goal:** before the switch the owner can read every account's pin in one list; at the switch each exact pin on a public package follows its package from 31 to 32; and from the same record each pin the switch wrote can be set back, a stored `latest` pin among them.

**Architecture:** one new class in shared code (it reads 31 and 32 versions, so it is not under `V32/`) behind an operator route pair, written and tested unwired, then registered in one switch task. A script drives the pair from a record kept in the operator's folder. A second script makes the thirteen public packages' 32 source from the content checkout.

**Tech Stack:** .NET 10, Azure Functions isolated worker, xUnit, NSubstitute; file-based C# scripts; python3 inside `scripts/show-active-jobs.sh`. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/09-migration-and-switch.md` §§ 2, 10.2, 11.2; `design-rulings.md` R30, R60, R161, R768, R774, R780, R810 to R815, R820, R826 to R828, R831, R832, R834, R836, R841, R869, R870; `migration-round.md` A8, A9, A19.

## Read for this plan (2026-12-27)

| Fact | Basis |
|---|---|
| An account's stored pin is used first; the default only when the account has no usable pin | read, `src/Consultologist.Api/Workflow/WorkflowPackagePinResolver.cs:36-66` |
| A stored pin that is a name alone, or holds more than one `@`, does not parse; it is logged as malformed and the default is used. Parsing trims white space | read, `src/Consultologist.PackageFormat/WorkflowPackageManifest.cs:1436-1450`; the resolver, `:53-59` |
| A pin on another account's package is ignored and the default is used | read, the resolver, `:43-51` |
| With a public container configured, a name outside `acct-` is read from the public container alone | read, `src/Consultologist.Api/Workflow/WorkflowPackageBlobContainerFactory.cs:118-121` |
| One gate serves every operator route: 401 with no account, 403 unless the account is listed as an operator | read, `src/Consultologist.Api/Jobs/AdminDrain.cs:180-191` |
| The settings store has a read with the row's tag and a write that succeeds only if the tag is unchanged | read, `src/Consultologist.Api/Auth/AccountSettingsStore.cs:24, 31` |
| 31's restore door is by account: it takes the owner and writes one pin | read, `src/Consultologist.Api/V31/RestorePin.cs:93-150` |
| No route today reports an account's stored pin on a public package | searched |
| No operator route today lists `options`: the drain's pair is `post` and `get` | read, `src/Consultologist.Api/Jobs/AdminDrain.cs:36, 55` |
| The resolver logs the account id and the pin for a malformed pin and for a pin on another account's package, and answers no reason | read, the resolver, `:44-59` |
| Pin health walks every account with `IAccountStore.ListAsync` | read, `src/Consultologist.Api/Workflow/PinHealthReporter.cs:55`; `Auth/AccountStore.cs:61` |
| With no usable pin and no default set, the resolver falls back to `general@latest` | read, the resolver, `:20, 61-68` |
| `migrated/<name>/notices.json`, and `hand-edits/<name>/README.md`, `options.json` and `keys.json`, are not package files; a `<path>.deleted` file removes `<path>` | read, `tests/Fixtures/ByteEquivalence/README.md`, about lines 307 and 342 to 351 |
| The vendored public packages are thirteen, all at specVersion 30 | counted, `tests/Fixtures/ByteEquivalence/vendored/index.json` and its 13 manifests |
| The in-repo 31 shape of each is `tests/Fixtures/ByteEquivalence/migrated/<name>` with `hand-edits/<name>` laid over; the 32 hand edits are `tests/Fixtures/V32HandEdits/<name>` | read; `plan-39-last-steps-and-proof.md`, line 235 |
| Three of the thirteen (`example-macros`, `example-macros-warnings`, `example-nested-note`) do not publish at 31; their newest public version is at 30 | read, `plan-39`, its facts table |
| A version published by the content repository carries no migration report | searched, `scripts/check-workflow-package-v31.cs`, `scripts/stamp-workflow-package.cs` |
| The jobs script names the 5 to 30 and 31 orchestrators only | read, `scripts/show-active-jobs.sh:94-95`; its test is `tests/Scripts/ShowActiveJobsTests.cs` |
| Production had 4 accounts and 3 distinct pins on 2026-12-24: two on `general@latest`, one exact on `test/general`, one on a copy of its own | the other agent's read (`design-rulings.md`, about lines 2239 to 2281); not checked by the planning agent |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md`, `docs/customizable-workflow/package-format-v31/`.
- **The freeze:** nothing under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes (`V31FrozenTests`).
- **The builder runs nothing on dev or in production,** calls no model and no outside service, and merges, tags, releases and deploys nothing.
- **No account's own package is touched** (R30, A8). The route moves a pin only on a public package, and only between the two versions R828 names.
- **No claim and no override is set by a tool.**
- **A record that holds account ids is kept in the operator's folder, outside any git work tree,** and no account id is printed to the screen.
- **This repository is public.** No secret, no account id and no production name is written in it.
- **Fictional inputs only** in every test and fixture.
- **Signed commits, no AI attribution.** Subjects: `Api|PackageFormat|Scripts|Tests|Docs (M40 area 20): …`.
- **Every task ends green** (R331, R332): `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"`.
- **Every sentence here is a draft** and joins `plan-41`'s list in the task that adds it (R760).
- **Held states:** "build waits for 0.4.0" (R265); "edition held at 2025-11-30" (R227).

## The two routes (R810, R826, R831)

Both sit under the operator gate, in shared code, and answer `Cache-Control: no-store` with CORS as the drain routes do. Neither function lists `options`, as no operator route does today. Neither needs 32 to be admitted, except where said: the list, the back move and `restore_latest` must work on a host with 32 off.

**`GET Operator/PublicPins[?package=<name>…]`** changes nothing. It answers:

```json
{ "engine": "<host name>", "readAtUtc": "…", "admits32": false,
  "default": { "asSet": "general@latest", "resolved": "general@v2026.12.1", "specVersion": 31 },
  "packages": [ { "name": "general", "newestBelow32": "v2026.12.1", "oldestAt32": null, "oldestAt32Loads": null } ],
  "accounts": [ { "appUserId": "…", "stored": "general@latest", "kind": "latest",
                  "followsDefaultBecause": null,
                  "resolved": "general@v2026.12.1", "specVersion": 31, "registry": "public" } ] }
```

- **`accounts` lists every account,** not only those on a public package (R831). One read serves the pin record, the list of owners to tell, and the check before the last step (`plan-46`'s runbook).
- **`kind`** is one of `exact`, `latest`, `default`, `none`. `default` means a stored pin that the resolver does not use, and `followsDefaultBecause` says why: `malformed` (a name alone is one) or `foreign_package`. `none` means no stored pin.
- **`stored` is the pin as written,** white space included. `resolved` is what the resolver answers, as an exact reference, and `specVersion` is that version's.
- **`registry`** is `public` or `account`, as `WorkflowPackageBlobContainerFactory.GetContainersFor` answers for the resolved name (R774).
- **`packages`** lists each public package any account's stored or resolved pin names, the default's package, and each name given in a `package` query member, so a package no account uses can be read too (`plan-46`'s runbook reads an example package this way). For each: its newest version below 32 and its oldest at 32 (R828), either `null` when there is none.
- **`oldestAt32Loads`** is `true` or `false` on a host that admits 32, by loading that version as a job start would, and `null` on a host that does not admit 32 or when there is no version at 32. Nothing else in the list loads a package.
- **`default.asSet`** is the setting as written, `null` when it is unset; the resolver then falls back to `general@latest`, and `resolved` shows what that names.
- **The list is read without the resolver's log lines.** `ResolvePinAsync` logs the account id and the pin for a malformed or foreign pin. The list uses a new read beside it, `DescribePinAsync`, which answers the stored pin, its kind, the reason it follows the default and the resolved reference, and logs nothing. `ResolvePinAsync` keeps its behaviour and its log lines.
- **An operator sees account ids here,** as pin health already shows them (`Workflow/PinHealth.cs`).

**`POST Operator/PublicPins`** takes `{ "direction", "write", "moves": [ { "appUserId", "expected", "to" } ] }` and nothing else (R826). `direction` is `forward`, `back` or `restore_latest`. It publishes nothing. For each entry, in order:

1. **The stored pin is read with its tag.** It must equal `expected`, compared as parsed references, so stray white space does not hide a match. Otherwise the entry is `left`, with the pin as found.
2. **The pair must be the package's own** (R828): the name is public; `from` is that package's newest version below 32; `to32` is its oldest version at 32; both exist. **For `forward`, `to32` must also load.** `back` and `restore_latest` do not ask that (R870): a host with 32 off cannot load it, and they write only the 31 pin or `latest`. The pair each direction allows:

   | Direction | `expected` | `to` |
   |---|---|---|
   | `forward` | `name@from` | `name@to32` |
   | `back` | `name@to32` | `name@from` |
   | `back` | `name@latest` | `name@from` |
   | `restore_latest` | `name@from` | `name@latest` |

   Any other pair is `refused`, with a sentence. A package with no version below 32, or none at 32, has no pair.
3. **`forward` is refused on a host that does not admit 32.** `back` and `restore_latest` are not.
4. **With `write` true the pin is written only if its tag is unchanged** (`SaveIfUnchangedAsync`). A lost race is `left`, with the pin found after it.
5. **Each entry is answered** `{ appUserId, found, outcome }`, where `outcome` is `moved`, `would_move`, `left` or `refused`.

- **A pin on an older version of a public package has no pair.** The list shows it, and it is left for the owner.
- **A stored `latest` pin gets no forward write.** It follows the registry's pointer by itself.
- **The operator's own pin is moved like any other exact pin** (R834).
- **An account's own package is always `refused`.** What counts as an account's own is the registry's answer; the reply to `message-switch-facts.md` decides whether the third package in use is one (R780).
- **The three example packages with no 31 version have no pair.** On `latest` they go from 30 to 32 with the tag; no account uses them by the other agent's read.
- **The route holds R828's guard; the script holds R812's.** The route cannot know what the switch wrote. The script sends a `back` entry only for a row of its own record.
- **The walk over accounts is this plan's own,** in shared code: `IAccountStore.ListAsync`, as pin health uses it. It does not use `plan-40`'s door, which sits under `V32/` behind admission and lists only packages at 32.

## The script and its record (R161, R811, R812)

`scripts/switch-pins-v32.cs <operator folder> --engine <address> [--package <name>] [--list] [--write] [--back | --restore-latest] [--skip <row>…]`.

- **It refuses a folder inside a git work tree,** and prints counts and package names only, never an account id.
- **`pins-before-switch.json` is written by the first run and never overwritten.** It holds the engine's address, the time, and the whole list. A run against another engine is refused. A new attempt at the switch, after one was abandoned, needs a new folder.
- **`--list` reads the list again and changes no file but `pins-read-<time>.json`,** which it writes beside the record: the whole list as it is now. It prints, for each package, the two versions of its pair and whether the 32 one loads, and counts by kind and by resolved spec version. `plan-46`'s runbook uses it to see a tag land and to make the list of owners to tell. A run with no `--write`, `--back` or `--restore-latest` in a folder that already holds a record is a preview of the forward move and writes nothing.
- **A list that has changed since the record does not stop a run** (R869). The script goes on row by row. A row whose stored pin is no longer the one the record holds is sent as recorded, the route leaves it (its compare-and-swap, R826), and the script reports it with the pin found. An account that is in the list and not in the record is sent nothing and is reported as `not in the record`. The counts of both are printed, and the exit code is 1.
- **Before a package's 32 version exists, a preview finds no pair for it.** That is reported as `no pair yet`, and it is not a failure: the first run, which only makes the record, exits 0 with it.
- **`pins-moves.jsonl` gets one line of intent before each POST** (the account, the pin expected, the pin to write) and one line of outcome after it. After a lost answer a rerun reads its own intent: a pin found at the target with an intent and no outcome is recorded as `moved, answer lost`. **A window is left open and said:** if the script's write failed and the account's owner wrote the same target pin before the rerun, that pin is taken for the script's own, and `--back` would set it back. The route cannot tell the two apart. The switch runs inside a drain and takes minutes, and the record marks such a row, so the owner can leave it out of a back run with `--skip <row>`.
- **Forward** sends each exact pin on `name@from`. A row whose `kind` is `latest` is recorded with `wasLatest: true` and sent nothing.
- **`--back`** sends an entry only for a row of the record: a pin the script moved, back to `name@from`; and a `wasLatest` row, from `name@latest` to `name@from` (R811). A pin that is no longer what the switch wrote or left is `left` by the route, and reported (R812).
- **`--restore-latest`** sends, for each `wasLatest` row that `--back` wrote, `name@from` back to `name@latest`.
- **Exit codes** as `plan-40`'s script: 0 all done, 1 something left or refused, 2 the run could not start.

## Going back by pins, and what it leaves (R832)

After the first public tag at 32 going back is by pins only, and the build is fixed forward. Going back by pins leaves these as they are:

- a rerun of a 32 job, which uses its record's exact reference;
- a 32 job asleep on a schedule, which wakes at the version it was started with;
- a job parked during a drain, which runs at the version resolved when it was submitted;
- every 32 record, which stays readable.

No step cancels a scheduled 32 job. The release document says so (`plan-46`).

## Draft sentences (for `plan-41`'s list)

1. "'<expected>' to '<to>' is not this package's own move. The switch moves a pin only between '<from>' and '<to32>'."
2. "Package '<name>' belongs to an account. The switch does not move its pin."
3. "This engine does not admit specVersion 32, so no pin is moved to it."
4. "<n> pins are not as the record holds them and were left. <m> accounts are not in the record."
5. "The record was made for another engine."
6. "The folder is inside a git work tree. Choose a folder outside every repository."

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The switch has its own operator route pair, `Operator/PublicPins`, an exception to A9's one door | R810 |
| D2 | A move is a list of `{ appUserId, expected, to }` from the record, each written only if the stored pin is still the one expected | R826 |
| D3 | The list gives every account's stored pin, its kind, its resolved pin and that package's version | R831 |
| D4 | A 32 version is a package's own by the registry alone: the newest below 32 to the oldest at 32 | R828 |
| D5 | A stored `latest` pin is recorded, written as the exact 31 version on going back, and can be restored to `latest` | R811 |
| D6 | A pin is set back only when it is exactly what the switch wrote; the script holds this from its record | R812 |
| D7 | The operator's pin is moved by the route | R834 |
| D8 | The public packages' 32 source is made from the content checkout at each package's tag, and the script stops on a difference from the in-repo source | R814; A8 |
| D9 | The builder opens the content pull request as a draft, never merged or tagged; the owner names each 32 version | R814 |
| D10 | After the first public tag going back is by pins only | R832 |
| D11 | A list that has changed does not stop the script: it goes on row by row and reports each pin it left | R869 |
| D12 | `back` and `restore_latest` do not need the 32 version to load | R870 |
| D13 | The list reads pins through a new read beside the resolver that logs nothing, and walks accounts itself | the second read, finding 8; area 18's reader, finding 8 |

## Owner actions (not tasks)

The runbook is in `plan-46`. This plan's own:

1. **Before Task 1 starts:** forward `message-switch-facts.md` and give the builder the reply. Task 1 is blocked without it (R780, R820).
2. **In the content pull request:** name each package's 32 version and tag.

## Review Focus

1. **A pin moved that should not be** → `APinThatIsNotTheOneExpected_IsLeft_AndReported`, `APinChangedBetweenReadAndWrite_IsLeft`, `APairThatIsNotThePackagesOwn_IsRefused`, `AnAccountsOwnPackage_IsRefused`, `APinOnAnOlderVersion_HasNoPair`, `AForwardMove_OfALatestPin_IsRefused` (Task 1).
2. **Going back that does not go back, or goes too far** → `Back_SendsOnlyRowsOfItsOwnRecord`, `Back_WritesALatestPin_AsTheExact31Version`, `RestoreLatest_WritesOnlyRowsThatWereLatest`, `APinItsOwnerChangedSince_IsLeft` (Tasks 1 and 2).
3. **A caller who is not an operator** → `WithNoAccount_401`, `AnAccountNotListed_403_AndNothingIsRead`, for both functions (Task 1).
4. **A record that misleads** → `TheBeforeFile_IsNeverOverwritten`, `ARecordForAnotherEngine_IsRefused`, `APinChangedSinceTheRecord_IsLeftAndReported_AndTheRunGoesOn`, `AnAccountNotInTheRecord_IsSentNothing_AndReported`, `ARerunAfterItsOwnMoves_IsNotStoppedByThem`, `AfterALostAnswer_ARerunReadsItsOwnIntent`, `NoAccountId_IsPrinted` (Task 2).
5. **The public packages' 32 source drifting from the content repository** → `AContentCheckoutThatDiffers_StopsTheScript_NamingTheFile`, `AMissingTag_StopsTheScript` (Task 3).

---

### Task 1: The list and the move, unwired

**Blocked until the owner gives the reply to `message-switch-facts.md`.** How the third package in use is stored decides what `AnAccountsOwnPackage_IsRefused` must build.

**Files:**
- Create: `src/Consultologist.Api/Workflow/PublicPins.cs` (the logic), `src/Consultologist.Api/Jobs/OperatorPublicPins.cs` (two methods, no `[Function]` attribute yet: the gate, the body, `FunctionCors`, `Cache-Control: no-store`)
- Submodule, pushed and not pinned: `external/consultologist-package-format` on `m40-build`: `v32/sentences.json` (sentences 1 to 3)
- Modify: `docs/customizable-workflow/package-format-v32/sentence-review.md` and its index (`plan-41`)
- Test: `tests/V32Engine/PublicPinsTests.cs`, `tests/V32Engine/OperatorPublicPinsTests.cs`

**Interfaces:**
- Consumes: `AdminDrain.OperatorRefusalAsync`; `IAccountStore.ListAsync`; `IAccountSettingsStore.GetVersionedAsync` and `SaveIfUnchangedAsync`; `WorkflowPackageOwnership.CanAccessAsync`; `WorkflowPackageRef.TryParse`; `WorkflowPackageBlobContainerFactory.GetContainersFor` and `GetPublicContainer`; `WorkflowPackageManifestJson.TryReadSpecVersion`; `SpecVersionAdmission.Admits`.
- Produces: `PublicPins.ListAsync(CancellationToken) : Task<JsonObject>`; `PublicPins.MoveAsync(PublicPinsRequest request, CancellationToken) : Task<JsonObject>`; `PublicPinsRequest(string Direction, bool Write, IReadOnlyList<PublicPinMove> Moves)`; `PublicPinMove(string AppUserId, string Expected, string To)`; in `WorkflowPackagePinResolver.cs` (shared, not frozen), `DescribePinAsync(string appUserId, CancellationToken) : Task<PinDescription>` with `PinDescription(string? Stored, string Kind, string? FollowsDefaultBecause, WorkflowPackageRef Resolved)`, which logs nothing; `PublicPackageVersions.ListAsync(string name, CancellationToken) : Task<IReadOnlyList<(string Version, int SpecVersion)>>`, a lister over the public container. **No version lister was found in today's code by search;** the builder reads how the registry sweep lists the public container and builds this one beside it, and blocks if the registry cannot be listed by name.

- [ ] **Step 1:** Tests on substitutes (construct first, override after, as `AGENTS.md` says): Review Focus 1 and 3, and the route's half of 2; `TheList_HoldsEveryAccount_WithStoredKindAndResolved`; `ANameAlone_IsKindDefault_Malformed`; `AForeignPackagePin_IsKindDefault_ForeignPackage`; `AStoredPinWithWhiteSpace_MatchesItsParsedForm`; `TheList_WorksOnAHostThatDoesNotAdmit32`; `Back_WorksOnAHostThatDoesNotAdmit32`; `Forward_OnAHostThatDoesNotAdmit32_IsRefused`; `WithoutWrite_NothingIsWritten`; `ABodyWithAnotherMember_Is400`; `TheDoorsOwnAnswers_AreNoStore_AndCarryCors`; `Back_DoesNotLoadThe32Version` and `Forward_ToAVersionThatDoesNotLoad_IsRefused` (R870); `APackageNamedInTheQuery_IsListed_ThoughNoAccountUsesIt`; `OldestAt32Loads_IsNull_OnAHostThatDoesNotAdmit32`; `AnUnsetDefault_IsShownAsNull_AndResolvesToTheFallback`; `DescribePin_AnswersTheKindAndTheReason_ForEachOfTheSixKindsOfStoredPin`; **`TheList_OverAMalformedAndAForeignPin_WritesNoLogLine`, run on the real resolver class with a capturing logger, not on a substitute** (on a substitute it could not fail); `ResolvePin_StillLogsAsToday` (a guard).
- [ ] **Step 2:** Implement, unwired. Run; full suite. Commit.

### Task 2: The script and its record, then the switch

**Files:**
- Create: `scripts/switch-pins-v32.cs`, `src/Consultologist.PackageFormat/SwitchPinsScript.cs` (its logic, testable without a host)
- Modify: `OperatorPublicPins.cs` (the two `[Function]` attributes, `OperatorPublicPinsList` with `get`, `OperatorPublicPins` with `post`; no `options`), `src/Consultologist.Api/ApiServices.cs` (registered on every host), `tests/FunctionRegistrationTests.cs`; the package-format submodule (sentences 4 to 6), then pinned; `sentence-review.md`
- Test: `tests/V32Publish/SwitchPinsScriptTests.cs`

- [ ] **Step 1:** Tests: Review Focus 4 and the script's half of 2; `AFolderInsideAGitWorkTree_IsRefused`; `AForwardRun_SendsExactPins_AndRecordsLatestOnes`; `List_WritesOnlyItsOwnReadFile`; `APreviewBeforeAnyTag_ReportsNoPairYet_AndExitsZero`; `Skip_LeavesARowOutOfABackRun`; `OneIntentLine_IsWrittenBeforeEachPost`; exit codes 0, 1, 2; `EveryFunctionName_IsRegisteredOnce` gains the two names; `NoHttpRoute_BeginsWithAReservedSegment` stays green.
- [ ] **Step 2:** Implement; wire the two functions. Run; full suite. Commit.

### Task 3: The public packages' source at 32

**Files:**
- Create: `scripts/migrate-public-packages-v32.cs`, `src/Consultologist.PackageFormat/PublicPackagesScript.cs`
- Test: `tests/V32Migration/PublicPackagesAt32Tests.cs`

`migrate-public-packages-v32.cs <content checkout> <versions file> <out folder>` does this for each of the thirteen packages.

**The versions file** is JSON, one entry for each of the thirteen names and no other member: `{ "<name>": { "fromTag": "<the tag of the version in use>", "to32": "<the 32 version>" } }`. A name missing, a name that is not one of the thirteen, or an empty value stops the script before it reads anything. The builder writes the file with proposed `to32` values; the owner names them in the content pull request (R841).


1. **It reads the package from the content checkout at the tag the versions file names** (`git show <tag>:packages/<name>/…`), and stops when the tag is not there.
2. **It compares that source with the in-repo source,** file by file, apart from the manifest's `version`. The in-repo source is built as `MigrationFixture.Edited` builds it: `migrated/<name>` with `hand-edits/<name>` laid over for the ten at 31, and `vendored/<name>` for the three at 30. **These are not package files and are left out of the comparison:** `migrated/<name>/notices.json`; `hand-edits/<name>/README.md`, `options.json` and `keys.json`; and each `<path>.deleted` file, which removes `<path>` and is not itself compared. **On any other difference it stops and names the file.** It never skips.
3. **It runs `WorkflowPackageMigration31To32.Migrate`,** lays `tests/Fixtures/V32HandEdits/<name>` over the result, formats it (`plan-21`), sets the manifest's `version` from the versions file, and runs the check of `scripts/check-workflow-package-v32.cs`. For the three at 30 the source is `plan-39`'s step 62 result. A package with an open hand edit stops the script.

- [ ] **Step 1:** Tests: Review Focus 5, on a throwaway git repository the test makes in a temporary folder **from the in-repo source as `MigrationFixture.Edited` builds it**, so the files that are not package files are present on one side and the test would fail if they were compared; `AVersionsFileMissingAName_StopsTheScript_BeforeAnyRead`; `APackageWithAnOpenHandEdit_StopsTheScript`; `EachPublicPackage_FromTheInRepoSource_EqualsItsFixtureAt32` over the thirteen, **a guard that the pipeline is the one `plan-39` proved, not a test of drift**.
- [ ] **Step 2:** Implement. Run; full suite. Commit.

**The content pull request (R814).** With the script's output the builder opens a **draft** pull request in `consultologist-workflows`, on a branch of its own. It holds the thirteen packages at 32; the CI's move to `scripts/check-workflow-package-v32.cs`; the repository's README; and a note of the app's Help page and the spec's own examples, which `plan-39`'s readers table lists for the content release. The version numbers in it are the builder's proposals; the owner names each. It is never merged or tagged by the build.

### Task 4: The jobs script sees a 32 job, and the pull request

**Files:**
- Modify: `scripts/show-active-jobs.sh` (`:19-20`, `:94-95`: the name `ConsultGenerationOrchestratorV32` joins the filter and the printed column), `tests/Scripts/ShowActiveJobsTests.cs`
- Modify: `docs/customizable-workflow/engine-v32.md` ("The switch's pins", "The public packages at 32", "Going back by pins")

- [ ] **Step 1:** Test: `TheFilter_NamesAllThreeOrchestrators`; `A32Job_IsListedAsRunning`. Fails.
- [ ] **Step 2:** Implement; write the documents. Run; full suite.
- [ ] **Step 3:** Open the pull request into `m40-build` with: the two answers' shapes; the six draft sentences; the section *Going back by pins, and what it leaves*; the content pull request's address. Commit.

---

## Verification (end to end)

1. Build and suite green at each task's end; `V31FrozenTests` green throughout.
2. On substitutes: a forward run, a back run and a restore run leave every pin exactly as the record says, and a pin its owner changed between them is untouched.
3. The script on a throwaway content checkout makes thirteen folders that pass the check script.
4. Nothing of this plan is verified on dev or in production by the build.

## Not verified while planning (the builder reports, and stops where noted)

- Anything of 32's code; every line number is 31's.
- How the third package in use is stored (Task 1 is blocked on it).
- How the public container is listed by package name: no lister was found by search (Task 1 blocks if there is none to build on).
- Whether loading a version "as a job start would" can be asked of the store without starting anything.
- How `consultologist-workflows` and its CI are laid out; that repository is not on the planning machine. If its tags are not of the form `vendored/index.json` shows (`<name>-<version>`), Task 3 is a **block**.
- Whether the settings store's conditional write holds under two writers; read as 31 documents it, not run.
- How long the list takes over every account against the host's request limit.
- The branch name against factoryctl.

## Names this plan invents

`Operator/PublicPins`, `OperatorPublicPins`, `OperatorPublicPinsList`, `PublicPins`, `PublicPinsRequest`, `PublicPinMove`, the answers' members and the words `forward`, `back`, `restore_latest`, `moved`, `would_move`, `left`, `refused`, `malformed`, `foreign_package`; `switch-pins-v32.cs`, `SwitchPinsScript`, `--package`, `--back`, `--restore-latest`, `pins-before-switch.json`, `pins-moves.jsonl`, `pins-read-<time>.json`, `--list`, `--skip`, `wasLatest`, `DescribePinAsync`, `PinDescription`, `PublicPackageVersions`, `oldestAt32Loads`, the `package` query member, the outcome words `not in the record`, `no pair yet` and `moved, answer lost`; `migrate-public-packages-v32.cs`, `PublicPackagesScript`, the versions file; six draft sentences; every test name; the branch `m40-area-20`. None is checked against factoryctl.

## Revisions

| Source | What changed from the first draft |
|---|---|
| R810 | The route pair stated as an exception to A9; "no new operator door" removed |
| R811 | A back write for a stored `latest` pin, `wasLatest` in the record, and `restore_latest` |
| R812, R826 | The move is a list by account from the record; the route holds R828's guard and the script holds R812's |
| R813 | One of four plans; the runbook moved to `plan-46` |
| R814 | The content pull request as a draft, with the CI's check script and the README; the owner names each version |
| R828 | The registry as the proof of a package's own pair; pins on older versions listed and left; the three packages at 30 said |
| R831 | The list holds every account, with stored pin, kind, resolved pin and version, and works with 32 off |
| R832 | What going back by pins leaves |
| R834 | The operator's pin moved by the route |
| The check, finding 1 | The draft's move of every pin at a version replaced |
| The check, finding 6 | The migration-report guard removed: no public version carries one |
| The check, finding 7 | The 31 source named rightly (`vendored/` is at 30); the script reads the content checkout and stops on a difference |
| The check, finding 10 | Kinds of pin; parsed comparison; the list and the back move on a host with 32 off |
| The check, finding 11 | The jobs script learns 32's orchestrator |
| The check, finding 13 | The record names its engine and time; intent before each call; a write run refused when the list has changed; no account id printed; `no-store`, CORS and the `options` rule; Task 1 blocked on the reply |
| R836, R841 | Ruled after the revision, as the plan already had them: `restore_latest` as a third direction; the builder proposes each public package's 32 version and the owner names it |
| R869 | The script no longer refuses a write run when the list has changed: it goes on row by row and reports each pin left and each account not in the record. Sentence 4 reworded |
| R870 | `back` and `restore_latest` do not need the 32 version to load; `forward` still does |
| The second read, finding 4 (`plan-46`'s runbook) | `packages` also lists the default's package and each name asked for; `oldestAt32Loads`; the script's `--list` mode, which writes its own read file |
| The second read, finding 8 | A read beside the resolver that logs nothing and answers the reason; the log test run on the real class; a version lister in *Produces*, with a block |
| The second read, finding 9 | A preview before any tag reports `no pair yet` and exits 0; a rerun is not stopped by the script's own moves |
| The second read, finding 10 | The files that are not package files listed and left out of the comparison; the versions file's shape defined; the test built from the in-repo source |
| The second read, finding 11 | The window after a lost answer said, with `--skip` |
| Area 18's reader, finding 8 | No `options` on either function (the fact taken from `plan-33` was false); the walk over accounts is this plan's own, in shared code, working with 32 off |
| R885 | Ruled: the lost-answer window stays open and is said, with `--skip` for the operator |
