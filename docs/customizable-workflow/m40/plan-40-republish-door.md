# specVersion 32 the bulk publish door Implementation Plan (Milestone 40, area 18, second pull request; area id `18b`)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 18 in one plan. The owner ruled its thirteen points (R759 to R771), and R759 cut the area into three pull requests; this is the second. An independent reviewer, who did not write the draft, then read it against the sources; its findings are applied, and the owner ruled the eight points it raised (R772 to R779). The section *Revisions* at the end lists what changed. The choices the revision made were then ruled (R780 to R786). A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27; its findings are applied, and the owner ruled its points (R861 to R864). A third independent reader read the plan as revised, on 2026-12-27, and judged it not safe as written on two paths; its findings are applied, each after its source was opened, and the owner ruled the two paths (R893, R894). It was read again in the fifth read (2027-01-02); that read's findings and R1012 are applied, and none of them needed a ruling.

## Context

Area 18 is three pull requests (R759): `plan-39-last-steps-and-proof.md`, this plan, and `plan-41-sentence-list.md`. This plan builds 32's one operator door of its own (A9; part 09 § 10.1).

**What the door is for.** A 32 job is refused at its start when the deployment serves another model version than the package pinned (`plan-13`, D9; P25), or another edition of a service (R224). So after a model swap or a move of the SNOMED edition, every package in use is published again against the current catalogue, and each exact pin follows. The door does that, on the owner's hand, each time (R59).

The build is run by factoryctl as area `18b` of build `m40`, on branch `m40-area-18b`, into `m40-build`, after `plan-39`'s pull request is merged (R1012: area 18's first plan is `plan-39-last-steps-and-proof.md`; this is the second plan of the area, and `plan-41` is `18c`). The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Not this plan's:** how a pin is set back, which is asked in area 20's plan (R768); the switch's own pin record (R161); any run of the door in production; any tag in `consultologist-workflows`; any screen.

**Goal:** an operator can list every 32 package in use; publish an account's own package again as a new version with each exact pin following; and, after a public package is tagged again in the content repository, move each exact pin to the new version when its source is the same. Each has a preview first and a record after.

**Architecture:** one new class in `src/Consultologist.Api/V32/` behind two operator routes, written and tested unwired, then registered in one switch task. V32's publisher gains a third path that writes no pin; the door then moves pins only by the publisher's existing compare-and-swap, `MovePinIfUnchangedAsync`. The run over all packages is a script's work (R767): the door takes one package for each call.

**Tech Stack:** .NET 10, Azure Functions isolated worker, xUnit, NSubstitute. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/09-migration-and-switch.md` § 10; `migration-round.md` (A8, A9); `package-questions.md` (P25); `design-rulings.md` R59, R61, R145, R170, R224, R331, R332, R761, R764, R765, R767 to R769, R772 to R775, R495, R778, R780 to R785, R861 to R864, R881, R893, R894, R977; `plan-01-scaffold.md` (D1, D9); `plan-13-catalogues-and-using.md` (D3, D7, D9, Task 3's interfaces); `plan-15-retrieve.md` and `plan-16-detect.md` (a job's start); `plan-44-public-pins-and-packages.md` (the read beside the resolver); `plan-47-refusal-below-32.md` (Resume); `plan-21-formatter.md`; `message-third-package-storage.md`. Also `design-rulings.md`, R921 and R930 (ruled after the third read's revisions), R941 and R942 (after the fourth read), and R1012 (the area's id).

## Counted and read for this plan (2026-12-27)

Everything is read from 31's code, of which V32's is a copy (`plan-01`, D1). Nothing of 32 exists.

| Fact | Basis |
|---|---|
| 31's operator doors are `Operator/MigratePackage` (GET, POST), `Operator/RestorePin`, `Operator/Drain` (GET, POST), `Operator/Resume`, `Operator/PinHealth`, `Operator/Usage`, `Operator/CatalogStrands`, `Operator/Accounts/{id}/Close`. None lists `options`. The first two have their shell in shared code (`Jobs/AdminMigratePackage.cs`, `Jobs/AdminRestorePin.cs`) and their logic in the frozen `Api/V31/` | read; searched by the reviewer |
| One gate serves every operator route: 401 with no account, 403 unless the account is listed as an operator. Its 401 and 403 carry CORS headers and no `Cache-Control` | read, `Jobs/AdminDrain.cs:180-191`, `Auth/AccountAuthorizer.cs:71-84` |
| **The publisher's two paths both write the publishing account's pin.** `PublishAsync` ends in an unconditional save of `name@<new>`. `PublishMigratedAsync` writes on the setting's ETag alone, whatever the pin's value was | read, `Api/V31/V31PackagePublisher.cs:398-422` |
| `MovePinIfUnchangedAsync(appUserId, name, from, version, write, ct)` moves a pin only when it is exactly `name@from`, by the ETag write; a pin already at `name@version` counts as moved; with `write` false it writes nothing | read, the same file, 340-378 |
| The publisher records ownership for the id it is given, before the first byte is written, and moves the latest pointer on every publish | read, the same file, 197-202 and 402 |
| The publisher assigns the next CalVer version from the latest pointer and retries on a version already taken | read, the same file, 187-232 |
| A name that does not start with `acct-` is read from the public container alone, when one is configured; an `acct-` name from the two private containers. The engine's writer writes only the private ones | read, `Workflow/WorkflowPackageBlobContainerFactory.cs:97-121`, `Workflow/WorkflowPackageNaming.cs:105` |
| The content repository's CI publishes a public version, on a tag, with this repository's check script. The script's options are `--version` and `--published-by`: a version made so says nothing of the version it replaces | read, `scripts/check-workflow-package-v31.cs:7-14`; the reviewer's read of its options |
| A pin is the account setting `consult.workflowPackage`; with none, the app setting `WorkflowPackages__Default`; with neither, `general@latest`. A pin naming a package the account cannot access is ignored | read, `Workflow/WorkflowPackagePinResolver.cs:19-75` |
| The stored source of a version is told by `SourceHash.IsSource`; `publish.json`, the compiled copies, `publish-report.json` and `migration-report.json` are not source | read, `Api/V31/V31PackageContent.cs:40-56` |
| The publisher writes `manifest.json` again with its own serializer | read by the reviewer, `V31PackagePublisher.cs:477-497` |
| `publishedBy` in `v31/schemas/publish-report.schema.json` is one of four words, `ci`, `editor`, `api`, `operator-migration`, or `ci` followed by a space and a release tag (the pattern `^ci \S.*$`). The task is the same for it: one more value in the `enum`. `migratedFrom` is in `publish-stamp.schema.json` | read, the schema's `anyOf` |
| 31's migrate door found a version already made from the same source by its stamp (`FindMigrationAsync`), and published nothing new. **It looked only at the version the latest pointer names:** an older version with the same stamp was not found | read, `Api/V31/MigratePackage.cs:256`; `Api/V31/V31PackagePublisher.cs:300-320` |
| A migration report reaches the publisher only as `request.MigrationReport`. Sent so, the publisher sets `publishedBy` to `operator-migration` and rewrites the report's `newVersion` | read, `V31PackagePublisher.cs:254-264, 272-288` |
| The ownership record answers `OwnsAsync(appUserId, name)` and `ListAsync(appUserId)`. It has no read of a name's owner | read, `Workflow/WorkflowPackageOwnership.cs:17-29` |
| 31's bulk script carries forward, on a rerun, each row of its record whose outcome is `published` or `unknown` and whose package it did not answer again; a refused row is not carried | read, `PackageFormat/BulkPublishScript.cs:32-34, 183-184` |
| A 32 version's `resolve.json` names what it was published against: `requires.models`, `requires.detectors` and `requires.services`, each `{ name: version }`. **It holds no edition:** a service's edition is the pinned catalogue entry's. A job's start compares the model versions with `Models__<name>__Version`, each service's entry's edition with `Services__<name>__Edition`, and also refuses where an address or a key setting is missing | read, `plan-13` D7 and D9, `plan-15` (*The request*, the settings rows) and `plan-16` (*A job's start*) |
| **Publish pins the catalogue's `current`, and does not hold it equal to what the host serves:** "where a package's model version is not the one the host runs, publish adds a note and still publishes". The host's served version is a separate setting | read, `plan-13` D3, D7, D9; R495; `plan-16` (*A job's start*) |
| The resolver answers the deployment's default for an account with no stored pin, a malformed pin or a pin on a package it cannot access; `MovePinIfUnchangedAsync` reads the stored setting and answers `(false, null)` when there is none | read, `Workflow/WorkflowPackagePinResolver.cs:36-73`; `Api/V31/V31PackagePublisher.cs` (`MovePinIfUnchangedAsync`, lines 359-362 on 2026-12-28) |
| The publisher takes the stamp's `migratedFrom` only from `PublishOptions.MigratedFrom`, which `OptionsOf` derives from `request.MigrationReport`; the pipeline stores the report as `Utf8.GetBytes(options.MigrationReport)` | read, `Api/V31/V31PackagePublisher.cs:254-264`; `V31/Publish/PackagePublish.cs:155-159` |
| Resume schedules a parked job by its orchestrator's name and never passes the starter, where the model check is. A job is parked by the starter's last step with the version it resolved | read, `Jobs/EngineDrain.cs` (`EngineDrainJobs.StartParkedAsync` and the park above it); `plan-13` D9 |
| 31's publisher check, `CheckAsync`, returns `(string Version, PublishReport Report)`. `PublishReport` holds `ResolveHash` and no `resolve.json`; the compiled files are in the pipeline's `PublishOutcome.Files`, which `CheckAsync` drops | read, `Api/V31/V31PackagePublisher.cs` (`CheckAsync`, `Pipeline`); the fourth read of area 18, finding 3 |
| The start check is three functions, each called by the V32 job starter and each giving `IReadOnlyList<StartRefusal>`: `ServedModels.Check(RunPlan plan, AgentCatalogue catalogue)` (`plan-13`), `ServedServices.Check(RunPlan plan)` (`plan-15`) and `ServedDetectors.Check(RunPlan plan)` (`plan-16`). **The first takes the agents catalogue as well as the plan** (it gives the pinned model entry, which the sentence names); the other two take the plan alone. `StartRefusal` is `public sealed record StartRefusal(string Sentence)`, in `V32/V32StartChecks.cs`, defined by `plan-13`. Each check reads `requires` from `plan.Document` and needs no job. The starter refuses the job with the checks' sentences. None of the three plans produces one function over a `resolve.json` | read, as revised on 2027-01-02: `plan-13` (D9; Task 3's interfaces; Task 5's Api files), `plan-15` (Task 4's interfaces), `plan-16` (Task 4's interfaces) |
| 31's `RunPlan.Build(string resolve, string resolveHash, string lockHash, TimeSpan? matchTimeLimit)` makes a plan from a `resolve.json`'s text. It stores the two hashes and reads neither; the plan holds the whole document as `Document` | read, `V31/Run/RunPlan.cs` |
| Production has 4 accounts and 3 stored pins: `general@latest` twice, and one exact pin on an account's own package, `acct-<root>/test/general/general@v2026.12.1`. The fourth account has no pin and takes the default, `test/general@v2026.12.1`. The third package in use is that account's own: its full name starts with `acct-` and it is held in an account's registry, written by the engine's 31 migration publish. The read of 2026-12-24 had left the prefix off | the other agent's reads of 2026-12-24 and 2026-12-28 (`other-agent-replies-2026-12-28.md`); not checked by the planning agent |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `scripts/m39-build/`, the runbook, every approved plan's file, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under the two `V31` source folders changes. The door's shell is a new shared file; no existing shared file changes but `ApiServices.cs`, `FunctionRegistrationTests.cs`, two documents, and `Workflow/WorkflowPackagePinResolver.cs` with its interface, which gain one read and lose nothing (Task 3).
- **An account's own package is never migrated without the account's request** (A8). The door republishes a package that is at 32; it refuses one below 32 untouched, and it never calls the rewriter.
- **A pin is moved only by `MovePinIfUnchangedAsync`:** when it is exactly `name@from`, and only while it is still as read. A pin written `latest`, a name alone, another version, another package, or changed in between is left alone and reported. The door writes no other setting, and no call of the door's own publish path writes a pin.
- **No pin is moved to a version this host would refuse.** A version is reused, or named as `to`, only when it is its package's latest and is for this engine (R861). **The door's own new version is tested the same way before it is published** (R893): if a job on it would be refused at its start on this host, nothing is published and no pin moves.
- **No account is moved onto changed content.** The door's own publish sends the stored source, formatted. A move to a public package's new version is refused unless the two versions' sources are equal apart from the manifest's `version` (R772).
- **The door passes the package's recorded owner to the publisher,** never the operator's id.
- **The door tells no account owner anything** (R59; R61).
- **No tool of this area undoes a write run.** A republished version is never deleted; the old version stays; how a pin is set back is area 20's question (R768).
- **Operator routes are under `Operator/`,** never `Admin` (AGENTS.md). Both functions apply `FunctionCors`. Neither lists `options`: no browser calls them.
- **32 stays a preview.** No 32 version is published to a public registry. The plan builds and tests; it runs nothing against production.
- **No log line of a call holds an account id:** the door's own line and every line written by what it calls. The door reads pins through the read beside the resolver that logs nothing (`plan-44`'s `DescribePinAsync`, built here; Task 3). **An account id here is the whole id** (R973): a package's name is not one, though an account's package name is made from its id, since the name is what pins, routes, records and this door's own answer carry. The test looks for the whole id.
- **Patient data.** The door's answer, its log line and the script's files hold package names, versions, account ids, pins, hashes, file paths and publish's refusal sentences, which never hold a value. They hold no text of a package's files and nothing of a run.
- **The script's files hold account ids and are never in a repository.** The script refuses a folder inside a git work tree.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. New pieces are written and tested unwired; contract files are pushed and not pinned; one switch task (R331, R332). A task that cannot be brought green is a **block**.
- **Fictional inputs only.**

## The two routes (R170, R767)

| Route | Function | Does |
|---|---|---|
| `GET Operator/RepublishPackages` | `OperatorRepublishPackagesList` | lists every 32 package in use, with who pins it and how; changes nothing |
| `POST Operator/RepublishPackages` | `OperatorRepublishPackages` | acts on one package; with `write` absent or `false` it is a preview and changes nothing |

**"In use"** is a package version at 32 that some account reaches: by its stored pin, or through the deployment's default when it has no stored pin or one the resolver does not use. A 32 version that no account reaches is not listed.

**"Public"** (R774) is a package held in a public registry. In the code that is the registry `WorkflowPackageBlobContainerFactory.GetContainersFor(name)` answers for the name: the public container for a name that does not start with `acct-`, the private pair otherwise. So in today's code the registry and the name give the same answer, and the door asks the factory, not the name. See *Choices the revision made, since ruled*.

**The list's answer:**

```json
{ "packages": [
    { "name": "acct-…/letters", "version": "v2027.01.2", "registry": "account",
      "ownerAppUserId": "…", "latest": true, "republishedFrom": null, "forThisEngine": false,
      "pinnedBy": [ { "appUserId": "…", "pin": "acct-…/letters@v2027.01.2", "exact": true } ],
      "byDefault": 0 },
    { "name": "general", "version": "v2027.01.1", "registry": "public",
      "ownerAppUserId": null, "latest": true, "republishedFrom": null, "forThisEngine": true,
      "pinnedBy": [ { "appUserId": "…", "pin": "general@latest", "exact": false } ],
      "byDefault": 2 } ],
  "default": { "pin": "general@latest", "exact": false },
  "notRead": 0 }
```

- **`ownerAppUserId` is an app user id** from the ownership record, never a package's root; `null` for a public package.
- **`latest`** says whether the version is the one its package's latest pointer names.
- **`republishedFrom`** is the version's stamp member of that name, or `null` (R862). It is information for the operator; the script does not decide by it (R894).
- **`forThisEngine`** (R894) says whether a job on the version would pass the start check on this host now (*A version for this engine*, below). It is what the script decides by.
- **`pinnedBy` lists accounts by their stored pin only,** read through `DescribePinAsync`: an account whose stored pin names this package and resolves to this version. `exact` is true when the stored pin is exactly `name@version`. **`byDefault`** counts the accounts that reach the version through the deployment's default (no stored pin, or one the resolver does not use). They are a count and never a pin to move: no setting of theirs names the version.
- **`default`** is the app setting as written, or `null` when it is not set. It is not an account and is never in `pinnedBy`.
- **`notRead`** counts accounts for which the read of the stored pin, or of a package's latest pointer where the pin follows it, **threw** (a storage fault). A malformed or a foreign pin is not such a case: the read answers it as following the default, and it is counted in `byDefault`. With any `notRead`, a write run of the script stops before it sends anything.

**The request of a POST:** `{ "name", "from", "to", "write" }` and no other member. `from` is an exact version. `to` is given only for a public package, and a body that gives it for an account's package is refused as a bad request.

**Its answer:**

```json
{ "name": "acct-…/letters", "from": "v2027.01.2", "to": "v2027.01.3",
  "outcome": "republished", "write": true,
  "formatted": [ { "file": "nodes/plan.md", "change": "stored form" } ],
  "pins": [ { "appUserId": "…", "found": "acct-…/letters@v2027.01.2", "moved": true } ],
  "default": null,
  "refusals": [], "resolveHash": "sha256:…", "lockHash": "sha256:…" }
```

- **`outcome`** is one of: `republished`; `already republished`; `pins moved`; `nothing to do` (R894); or `not republished: <reason>`, with the reason one of `not found`, `not at specVersion 32`, `not in use`, `public`, `not the latest version`, `owner not found`, `refused`, `the new version was not found`, `the new version is not newer`, `the new version's source differs`, `the new version is not the latest`, `the new version is not for this engine`.
- **`formatted`** lists each file the formatter changed, with the kind of change the formatter reports for it: one of `plan-21`'s seven `FormatChangeKind` values (`WhiteSpace`, `MemberOrder`, `Escape`, `NativePath`, `RefusedSpelling`, `LineBreak`, `DerivedMember`), written as that plan writes them, or its reason for a file it declined. An empty list means no byte changed (R764).
- **`default`** is `{ "pin", "action": "Move the setting WorkflowPackages__Default by hand." }` when the default is exactly `name@from`, else `null`. The door cannot write an app setting.

## What a POST does, in order

1. **The gate:** `AdminDrain.OperatorRefusalAsync` (401, 403), as shared code answers them.
2. **32 must be admitted on this host,** else S09-001's answer; nothing is read and no V32 service is resolved.
3. **The body reads,** else 400 with `{ "error", "code": "bad_request" }`.
4. **`name@from` exists, is at 32, and is in use.** Otherwise the outcome says which, and nothing is written. A package below 32 is never touched.
4a. **An account's own version that is already for this engine is still republished when the door is called for it** (R930). The door does not answer `nothing to do` for it: an operator who names a version means it. Only the script leaves such a version alone, by the list's `forThisEngine` (R894). `TheDoor_CalledForAnAccountVersionThatIsForThisEngine_StillRepublishes` (Task 3).
5. **A public package** (R761, R772) is not published by the door.
   - **`from` is the version its latest pointer names and is for this engine:** `nothing to do` (R894), with or without `to`. Accounts on `name@latest`, and those that reach it by the default, already run it. Nothing is written.
   - **Otherwise, without `to`:** `not republished: public`, with the line "Publish it again from the content repository, then call this with the new version."
   - **Otherwise, with `to`:** the door moves pins and publishes nothing. It refuses unless `to` is a stored version of the same name at 32, is newer than `from` by the version's own order, and holds the same source after each is formatted in memory with `PackageFormatter.Format` (R781): every formatted source file byte-equal, and `manifest.json` equal as JSON once `version` is removed from both. Nothing formatted is stored by this call. **`to` must also be the version the package's latest pointer names, and be for this engine** (R861; see *A version for this engine* below). Then each exact pin moves (step 10) and the outcome is `pins moved`.
6. **A version already republished from `from`** (R775, narrowed by R861): the door reads the stamp of the one version the package's latest pointer names, as 31's `FindMigrationAsync` did. When that version is not `from`, its stamp says `republishedFrom: "<from>"`, and it is for this engine, the door publishes nothing, takes it as `to`, moves the pins (step 10), and the outcome is `already republished`. An older version with that stamp is never reused: it was made for an earlier swap. This check comes before step 7, since after a first call `from` is no longer the latest. When the latest was made from `from` and is not for this engine (a second swap came since), the outcome is `not republished: not the latest version`; the operator republishes the latest, and a pin still on `from` is set by hand, since no tool of this area moves a pin across two versions.
7. **`from` must be the version its latest pointer names** (R773), else `not republished: not the latest version`.
8. **The owner is found by a walk.** The ownership record has no read of a name's owner, and no shared file changes, so the door asks `OwnsAsync(appUserId, name)` for each account of the list's walk. With none, `not republished: owner not found`. With more than one (the record does not forbid it), the same outcome, with the count and no id in the sentence: the door does not choose between owners. The one owner's app user id and account kind are what the publisher is given.
9. **The source is read, formatted, checked for this engine, and published.** The source is the stored version's files by V32's `SourceHash.IsSource`. It is formatted with `PackageFormatter.Format` (`plan-21`). **Before anything is written the door runs the publisher's check** (`PublishWithoutPinAsync` with `write` false), which answers, as its third member, the `resolve.json` the new version would hold, **and applies the start check to it** (R893). 31's check hands back no `resolve.json` (the facts table), so Task 2's new path keeps the pipeline's compiled files long enough to return that one. If a job on it would be refused at its start on this host, the outcome is `not republished: the new version is not for this engine`, with sentence 15, and nothing is published and no pin moves: publish pins the catalogue's `current`, and the host's settings may not have followed it, or may have run ahead of the catalogue this build holds. A preview makes the same test. Only then is it published by the publisher's new path, `PublishWithoutPinAsync`, with `publishedBy` `operator-republish` and `republishedFrom: "<from>"` on the stamp. That path writes the version, the ownership record and the latest pointer, and no pin. **A stored `migration-report.json` is carried as its bytes** (R782, R864): the door reads the file of `from` and hands the bytes to the new path, which stores them as they are. It is not sent as `request.MigrationReport`, which would make the publisher say `operator-migration` and rewrite the report's `newVersion`. So the carried report still names the version it was first stored in; the stamp's `republishedFrom` is what ties the two versions. **The stamp's `migratedFrom` is carried too:** the door reads it from `from`'s stamp and hands it to the new path as its own argument, since the publisher takes it from nowhere but the request's report. A preview runs the publisher's check: the version it would assign and the report, nothing written. **A package that fails to publish keeps its version and every pin:** `not republished: refused`, with publish's sentences in `refusals`. By P25 its next job is refused.
10. **Each exact pin moves** from `name@from` to `name@to` by `MovePinIfUnchangedAsync`, for each account the list names with `exact: true`. `moved` is false, with the pin as found, when it was not exactly `name@from` at the write. A pin written `latest` or as the name alone gets no write and is listed with `"exact": false`. An account that reaches the version through the default is in no list of pins and gets no write.
11. **One log line:** the package, the two versions, the outcome and the count of pins moved. No account id and no request text. No other line of the call holds an account id.

**A version for this engine** (R861, R893). A version is for this engine when a job on it would pass the start check on this host: every model in its `resolve.json`'s `requires.models` at the version the host's `Models__<name>__Version` gives; every service in `requires.services` whose pinned catalogue entry's edition is the host's `Services__<name>__Edition`, with its address and key settings present; every detector in `requires.detectors` with its address present (`plan-13` D9; `plan-15`; `plan-16`). `resolve.json` holds no edition, so the check needs the services catalogue as well; the door reads no setting of its own. It reaches the function the job starter calls through one shared delegate that this plan produces, `StartCheckOnResolve` (Task 3; its registration gives the host's agents catalogue to the model check, Task 5), which `plan-44`'s `oldestAt32Loads` and `plan-47`'s gate at Resume consume. **It is asked in three places:** of a version to be reused (step 6), of `to` (step 5), and of the version the door is about to publish (step 9). The list asks it of every version it lists.

**A job accepted before or during a swap (R863, R921, R941, R942).** The start check is made at the job's start, and a parked or scheduled job does not pass the starter again. So 32's orchestration makes it again for **every** 32 job, in `plan-47`'s activity `check-start-v32`, after the drain wait and the header's first call and before any node (R921, R941). Resume's own gate keeps only `plan-47`'s refusal of a job below 32; it does not load a 32 package. That code is `plan-47`'s, not this plan's. **What it means for a swap, said plainly (R942):** a job is parked with the version it resolved when it was accepted. After this door has run, that version is `from`, which is not for this engine. So **every 32 job accepted during the swap's drain, and every scheduled 32 job that comes due on a package whose pin moved, ends failed at its check,** with the start check's sentence and the clinician's message of a failed job (`plan-37`'s fifth ending, R941). Nothing of it is run on the new model. The clinician starts the job again. The script prints the drain's `parked` count before and after a write run, with "each of these ends failed at Resume" (Task 5), and Owner action 3 says it.

**The latest pointer** moves with every publish, as today. An account on `acct-…/letters@latest` runs the new version at its next job. That is the purpose.

**Two calls at the same moment** on one package can both pass step 6 and make two versions. Each pin moves once, to whichever write came first; the other call reports `moved: false` with the pin as found. Nothing locks (R775). The script sends one call at a time.

**A publish that succeeds and a pin move that fails** leaves the new version as latest and the pin on `from`. The answer says `moved: false`. A second call is step 6's case: it publishes nothing and moves the pin, since the new version is the latest and is for this engine.

**A job that is accepted between the publish and the pin move** resolves `name@from`, which still exists. Inside a drain it is parked and ends failed at its check (above); in a preview run outside a drain nothing is published, so the case does not arise. Whether a job on `from` is refused is P25's rule, not the door's.

## The script and its record (R765, R767)

`scripts/republish-packages-v32.cs`, with its logic in `src/Consultologist.PackageFormat/RepublishScript.cs` (as `BulkPublishScript` is): `<operator folder> --engine <url> [--write] [--public <name>@<from>=<to>]…`.

- **It asks for the list, then sends one POST for each listed version that is not for this engine** (R894), one at a time, in the list's order. **A version the list shows with `forThisEngine: true` is not sent:** it needs nothing. Its row is written `nothing to do` and counts as done. For a public version that is sent, the script gives `to` when a `--public` option names that package and version, and no `to` otherwise.
- **It refuses a folder inside a git work tree** (the folder or any parent holds `.git`), before it calls anything.
- **The engine's base is `https://`,** or `http://` only for localhost, since the operator's token is sent to it. Nothing else is called.
- **Without `--write` it is a preview** and writes `republish-preview.json`.
- **With `--write`,** before the first POST it writes the list as answered to a new file, `pins-before-republish.<UTC time>.json`. It never opens an existing one, so a second run cannot replace the first run's record of the pins.
- **After every answer it writes `republish-record.json`,** through a temporary file moved over it: the engine's base, and one row for each package with the engine's answer and the time. This is R59's "one entry for each package". A row for a refused package says "its next job is refused".
- **A rerun carries earlier rows forward,** as 31's `BulkPublishScript` does (R765): each row of the existing record whose outcome is `republished`, `already republished`, `pins moved` or `unknown` and whose package this run did not answer again stays, the latest row for each package, and the file is built from the merged rows. A refused row is not carried: if the package is still listed it is sent and answered again, and if it is no longer in use it has no row to keep the exit at 1. A record it cannot read is exit 2, nothing sent.
- **A record made for another engine is refused:** a run whose `--engine` is not the record's stops before it calls anything.
- **An answer that did not come** is recorded `unknown: <fault>` and the run stops, exit 2: the package may have been published. **What a second run sends is decided by the list alone** (R894; the skip by the script's own record, R862's remedy, is withdrawn: at the next swap it would have skipped every version the swap before had made). After a lost answer where the publish and the pin move both succeeded, the list shows the new version, which is for this engine, and the script sends nothing for it. Where the publish succeeded and a pin did not move, the list still shows the old version in use, which is not for this engine; the script sends it, and the door's step 6 moves the pin. At a later swap every version in use is again not for this engine, whichever swap made it, and each is sent.
- **It prints no account id** (R864): the screen shows each package's name, versions and outcome and the count of pins; account ids are in the files only.
- **It reads the drain's state** from `GET Operator/Drain`, prints it beside the count of packages, and writes it in both files. **With `--write` it refuses to start when the engine is not draining** (R783), with a sentence that says so; a preview runs in any state.
- **Exit codes:** 0 every listed version republished, its pins moved, or `nothing to do` (or would be); 1 any answered row that is not one of those three (a package refused; a public version that is not for this engine with no `--public`; `not the latest version`; `owner not found`; `not in use`; each of the "the new version…" outcomes), a pin not moved, or an exact default; 2 usage, a folder in a work tree, another engine's record, a list with `notRead`, an engine fault, or an unknown row.
- **Building the script does not approve running it.** The owner approves each run.

## Who may do what

| Action | Who | Changes |
|---|---|---|
| `GET Operator/RepublishPackages` | an operator | nothing |
| `POST …` with no `write` | an operator | nothing |
| `POST …` with `write: true`, an account's own package | an operator, on the owner's word each time | one new version in the owner's registry; its latest pointer; each pin that is exactly `name@from`. Its content is not changed but for the stored form, listed file by file |
| `POST …` with `write: true` and `to`, a public package | the same | each pin that is exactly `name@from`, and only when the two sources are equal. No version, no pointer |
| A package below 32 | nobody, by this door | nothing |
| The deployment's default | the owner, by hand | the app setting |

**Undo:** none by this door or its script. The old version stays in the registry, and `pins-before-republish.*.json` lists every pin as it was.

## Draft sentences (for `plan-41`'s list)

1. "Package '<name>@<from>' was not found."
2. "Package '<name>@<from>' is not at specVersion 32. This door does not migrate a package."
3. "Package '<name>@<from>' is not in use."
4. "Package '<name>' is public. Publish it again from the content repository, then call this with the new version."
5. "Version '<from>' is not the latest version of '<name>'. Only the latest version is published again."
6. "Package '<name>' has no recorded owner."
7. "Version '<to>' of '<name>' was not found at specVersion 32."
8. "Version '<to>' is not newer than '<from>'."
9. "Version '<to>' does not hold the same source as '<from>'. No pin was moved."
10. "Move the setting WorkflowPackages__Default by hand."
11. "Version '<to>' is not the latest version of '<name>'. No pin was moved."
12. "Version '<to>' of '<name>' would be refused at a job's start on this engine. No pin was moved." (It covers a model version, an edition, and a missing address or key: the start check refuses for each.)
13. "Package '<name>' has <n> recorded owners. This door does not choose between them."
14. "Version '<from>' of '<name>' is the latest and this engine runs it. Nothing to do."
15. "Package '<name>' as it would be published now would be refused at a job's start on this engine. Nothing was published."

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | One package for each POST; a GET lists; the script walks the list. | R767 |
| D2 | "In use" is what some account reaches, by its stored pin or through the default; the default is reported apart. | `PinHealthReporter`; R59; the third read, finding 10 |
| D3 | The door does not publish a public package; it moves pins to a named `to` under R772's three tests. | R761, R772 |
| D4 | "Public" is the registry the factory answers for the name. | R774; `WorkflowPackageBlobContainerFactory.cs:118-121` |
| D5 | The door refuses a version that is not the latest. | R773 |
| D6 | A version already republished from `from` is reused only when it is the latest and is for this engine; no lock. | R775, R861 |
| D13 | The list carries each version's `republishedFrom` and `forThisEngine`; the script sends what is not for this engine, and carries earlier rows forward by outcome. The skip by the script's record is withdrawn. | R862, R894; R765 |
| D14 | The owner of a name is found by a walk with `OwnsAsync`; two owners are refused. | `WorkflowPackageOwnership.cs:17-29`; the freeze on shared files; R881 |
| D15 | The migration report is carried as bytes, by a parameter of the new publish path. | R782, R864 |
| D16 | The model check after a swap is `plan-47`'s code: the activity `check-start-v32`, for every 32 job, after the drain wait and the header's first call. Resume's gate (`EngineDrainJobs.StartParkedAsync`) keeps only the refusal below 32. A 32 job accepted during the swap's drain ends failed with the clinician's message. | R863, R921, R941, R942; R837 |
| D17 | `StartCheckOnResolve` wraps one function this plan writes, `V32StartChecks.OnResolve`, the first sentence of `V32StartChecks.OnResolveAll`, which calls the three checks of plans 13, 15 and 16 in the starter's order and keeps every refusal. The starter calls `OnResolveAll`, and its own answer does not change. The delegate is registered only on a host that admits 32. | R861, R893; the fourth read, findings 8 and 10; the fifth read, finding 40-1 |
| D21 | The door applies the start check to the version it is about to publish, before any write. | R893; R495 |
| D18 | A public version that is its package's latest and is for this engine is `nothing to do`. | R894 |
| D19 | `pinnedBy` is by stored pin; accounts on the default are a count. Pins are read through `DescribePinAsync`, which this plan builds in the shared resolver file with the signature `plan-44` names, and which logs nothing. | the third read, finding 10; `plan-44` D13 |
| D20 | `migratedFrom` is an argument of the new publish path. | the third read, finding 8 |
| D7 | The door formats before it publishes and lists each changed file. | R764 |
| D8 | The door's publish path writes no pin; a pin moves only by `MovePinIfUnchangedAsync`. | the publisher, read; R59 |
| D9 | The record is the script's files in the operator's folder; the engine stores `republishedFrom` on the new version's stamp and nothing else. | R765 |
| D10 | The door refuses a package below 32 and never calls the rewriter. | A8, A9 |
| D11 | The shell is in shared code beside 31's (`src/Consultologist.Api/Jobs/OperatorRepublishPackages.cs`); its logic is in `Api/V32/`. The logic is registered on every host and resolved only after admission is checked. | 31's `AdminRestorePin`; the freeze; `plan-01` D9 |
| D12 | New sentences are drafts, each listed in the pull request and in `plan-41`'s list. | R339, R760 |

## Choices the revision made, since ruled

- **R774 and the code give one answer today** (R780). The code reads a name that does not start with `acct-` from the public container alone. So "held in a public registry" and "a name not starting `acct-`" cannot differ on a host with a public container. The plan asks the factory, so the door follows the code if the code's rule changes. **Production's third package is an account's own by both** (the reply of 2026-12-28): its full name is `acct-<root>/test/general/general`. **Ruled (R977):** the door republishes it at a model swap as it does any account's package, and it reaches 32 only when its owner asks, by importing and publishing it; the door migrates nothing.
- **R772's source test compares the two versions after each is formatted in memory** (R781), so a tag made after a formatter change still moves its exact pins.
- **A migrated package's migration report is carried to the republished version unchanged** (R782). It is not source, so the door copies it, as bytes (R864).
- **The script refuses a write run when the engine is not draining** (R783).
- **The `to` call is tested on substitutes only, and first run for real in area 20** (R784).

## Owner actions (not tasks)

1. ~~**Before this plan is approved:** forward `message-third-package-storage.md`.~~ **Done 2026-12-28:** forwarded and answered; R977 rules who republishes the third package, and nothing of this plan waits on it.
2. **After the merge, on dev only** (R769): the script without `--write`, then with it, against dev; read the record. **A run on dev where every version in use is for this engine sends nothing** (R894), so the trial is made after one model entry's version has moved on dev: the catalogue's new entry released to dev and dev's `Models__<name>__Version` set to it, inside a drain. **The `to` call for a public package cannot be tried on dev before the switch:** no 32 version is in a public registry while 32 is a preview. It is tried on substitutes here and first run for real in area 20.
3. **In production, each time, on the owner's word,** once area 20 has turned 32 on, after a model swap or a move of the SNOMED edition (R224), **inside a drain** (R778), in this order (**every 32 job accepted while this drain is on ends failed at Resume, with its message, and the clinician starts it again, R942; so the drain is kept short and is not started while jobs are known to be coming; until `plan-47` is built no such check exists and a swap is run with nothing parked**): start the drain; **wait until `GET Operator/Drain` shows `producing` 0** (the model check is at a job's start only, so a job still producing when the setting moves would run its remaining nodes against the new model, unchecked; `plan-46`'s switch waits the same way); release the catalogue's new entry and move the deployment's setting; tag each public package in use in the content repository and wait for its CI; run the script without `--write` and read the preview; run it with `--write` and the `--public` options; move an exact default by hand if the record says so; read the record, and the `parked` count the script printed, which is the number of jobs that will end failed; end the drain.
4. **The owner tells each account's owner** whose package was refused (R61). The door sends nothing.
5. **Before the build, and so first in time:** approve this plan once it is on `main`: `sudo factoryctl add area m40 18b`, then `sudo factoryctl add plan m40 18b <this file's path>`. The id is `18b` (R1012); `add plan` on `18` would replace `plan-39`'s pin.

## Review Focus

1. **The door moving a pin it should not** → `APinWrittenLatest_IsByteUnchanged`, `APinOnAnotherPackage_IsByteUnchanged`, `APinChangedBetweenReadAndWrite_IsLeft_AndReported`, `APinToAnotherVersion_IsLeft`, `TheDoorsPublish_WritesNoPin` (Tasks 2, 3).
2. **An account moved onto changed content** → `ATo_WhoseSourceDiffers_MovesNoPin`, `ATo_ThatDiffersOnlyInStoredForm_MovesThePin` (R781), `ATo_ThatIsOlder_MovesNoPin`, `ATo_AtAnotherSpecVersion_MovesNoPin`, `ATo_ForAnAccountsPackage_IsABadRequest` (Task 3).
3. **A caller who is not an operator** → `WithNoAccount_401`, `AnAccountNotListed_403_AndNothingIsRead`, for both functions (Task 4).
4. **A package below 32 reaching the door** → `A31Package_IsNotRepublished_AndNothingIsWritten` (the publisher and the settings store receive no call); `TheDoorsAssembly_NeverReferencesTheRewriter`, a reference test: no method of `RepublishPackages` or of the shell names a type of `Migration32/` or `WorkflowPackageMigration31To32`, read from the compiled assembly, since the rewriter is a static call with no seam a substitute could watch (Task 3).
5. **A second call making a second version, a pin moved to a stale version, or a failed publish stranding a package silently** → `ASecondCall_ReusesTheVersion_AndMovesThePin`; `AnOlderVersionRepublishedFromIt_IsNotReused`; `ALatestMadeForAnotherModel_IsNotReused_AndNoPinMoves`; `ATo_ThatIsNotTheLatest_MovesNoPin`; `ATo_ForAnotherEdition_MovesNoPin` (R861); `TheDoorsOwnPublish_ForAnotherModelThanTheHostServes_PublishesNothing_AndMovesNoPin` (R893); the script's `AVersionForThisEngine_IsNotSent`, `AtASecondSwap_EveryVersionInUseIsSentAgain` and `AfterALostAnswer_TheNewVersionIsNotSentAgain` (R894); `ARefusedPackage_KeepsItsVersionAndEveryPin_AndIsListedWithItsSentence`; the script's `ARefusedPackage_IsRecorded_WithItsNextJobRefused` (Tasks 3, 5).
6. **An account id in a log line** → `NoLogLineOfACall_HoldsAnAccountId`, over every logger the door and what it calls are given, for a GET and a POST, with an account whose stored pin is malformed and one whose pin names another account's package among the accounts walked (Task 3).
7. **A write run outside a drain** → the script's `AWriteRun_WhenNotDraining_IsRefused_AndSendsNoPost`, `APreview_RunsInAnyState` (R783; Task 5).

---

### Task 1: The contracts, pushed and not pinned

**Files:**
- Submodule, pushed and not pinned: `external/consultologist-package-format` on `m40-build`: `v32/schemas/publish-report.schema.json` (`publishedBy` gains `operator-republish`); `v32/schemas/publish-stamp.schema.json` (gains `republishedFrom`, optional, and absent unless set (R785); no stored stamp and no stamp golden moves); `v32/sentences.json` (the fifteen draft sentences).
- Create: `tests/Fixtures/V32HandEdits/_republish_contracts/` (the pushed files, for the tests of Tasks 2 and 3; deleted in Task 5).

- [ ] **Step 1:** Write, run `scripts/check-v32.py`, push; do not move the pin.
- [ ] **Step 2:** Build and full suite: green. Commit.

### Task 2: The publisher's path that writes no pin, written and not called

**Files:**
- Modify: `src/Consultologist.Api/V32/V32PackagePublisher.cs` (a new public method; the two existing paths are not changed); V32's `PublishOptions` and `PublishedStamp` (`RepublishedFrom`, `null` unless set); V32's `PublishReport` or its sentences only if `publishedBy` is checked against a list in code.
- Test: `tests/V32Engine/PublishWithoutPinTests.cs`

**Interfaces:**
- Produces: `V32PackagePublisher.PublishWithoutPinAsync(string ownerAppUserId, string? accountKind, WorkflowPackagePublishRequest request, string name, string republishedFrom, string? migratedFrom, ReadOnlyMemory<byte>? migrationReportBytes, bool write, CancellationToken ct) : Task<(WorkflowPackagePublishResponse? Published, PublishReport Report, JsonObject? Resolve)>`. `Resolve` is the `resolve.json` the version holds, or would hold when `write` is false, read from the pipeline's compiled files; it is `null` only when the package is refused. `request.MigrationReport` must be `null` (an `ArgumentException` otherwise). `publishedBy` is `operator-republish`, whatever the request holds. `migrationReportBytes`, when given, is stored as `migration-report.json` byte for byte: `OnVersion`'s rewrite of `newVersion` is not applied, and the stamp's `migratedFrom` is the `migratedFrom` argument, which the door reads from `from`'s stamp; it is not derived from the report. With `write` false it runs the check and writes nothing. It writes the version, the ownership record for `ownerAppUserId` and the latest pointer, and calls neither `SaveAsync` nor `SaveIfUnchangedAsync` on the settings store.

- [ ] **Step 1:** Tests on substitutes (construct first, override after, as AGENTS.md says): `TheDoorsPublish_WritesNoPin` (the settings store receives no write of any kind); `TheStamp_NamesTheVersionItCameFrom`; `TheReport_SaysOperatorRepublish_AndFitsItsSchema` against `_republish_contracts/`; `Ownership_IsRecordedForTheOwnerGiven`; `ARefusedPackage_WritesNothing`; `AStampWithNoRepublishedFrom_IsWrittenAsBefore` (no golden of an earlier plan moves); `AMigrationReport_IsStoredByteForByte_AndThePublishedBySaysRepublish`; `ARequestThatCarriesAMigrationReport_IsRefused`; `ARepublishedMigratedVersion_KeepsMigratedFromOnItsStamp`; `WithNoMigratedFrom_TheStampHasNone`. `APreview_AnswersTheResolveItWouldWrite_AndWritesNothing` and `ARefusedPackage_AnswersNoResolve` (the third member, R893). Run: fail.
- [ ] **Step 2:** Implement, sharing `PublishCoreAsync`'s body and not its pin write.
- [ ] **Step 3:** Run the class and the full suite. Commit.

### Task 3: The door's logic, written and not registered

**Files:**
- Create: `src/Consultologist.Api/V32/RepublishPackages.cs`; `src/Consultologist.Api/Workflow/StartCheckOnResolve.cs` (shared; the delegate alone)
- Modify: `src/Consultologist.Api/V32/V32StartChecks.cs` (`OnResolveAll`, `OnResolve`), `src/Consultologist.Api/V32/V32JobStarter.cs` (calls `OnResolveAll` in place of its three calls; what it answers is not changed)
- Modify, shared and not frozen: `src/Consultologist.Api/Workflow/WorkflowPackagePinResolver.cs` and `IWorkflowPackagePinResolver` (one new read; `ResolvePinAsync` is not changed)
- Test: `tests/V32Engine/RepublishPackagesTests.cs`; `tests/WorkflowPackagePinDescriptionTests.cs`

**Interfaces:**
- Consumes: `PublishWithoutPinAsync` (Task 2); V32's publisher check and `MovePinIfUnchangedAsync`; `IWorkflowPackagePinResolver.DescribePinAsync` (produced here); `IAccountStore`; `IWorkflowPackageOwnership`; `WorkflowPackageBlobContainerFactory.GetContainersFor`; V32's stored-version reader and `SourceHash.IsSource`; `PackageFormatter.Format` (`plan-21`); `StartRefusal` and the three start checks of `plan-13`, `plan-15` and `plan-16`, as the facts table gives them: `ServedModels.Check(RunPlan plan, AgentCatalogue catalogue)`, `ServedServices.Check(RunPlan plan)`, `ServedDetectors.Check(RunPlan plan)`; `AgentCatalogue` (`plan-13`), the one the starter already holds; V32's `RunPlan.Build`.
- Produces: `RepublishPackages.ListAsync(CancellationToken) : Task<JsonObject>`; `RepublishPackages.RunAsync(RepublishRequest request, CancellationToken) : Task<JsonObject>`; `RepublishRequest.Read(string body) : (RepublishRequest? Request, string? Error)` with members `Name`, `From`, `To`, `Write` and no other; and, in `WorkflowPackagePinResolver.cs`, `DescribePinAsync(string appUserId, CancellationToken) : Task<PinDescription>` with `PinDescription(string? Stored, string Kind, string? FollowsDefaultBecause, WorkflowPackageRef Resolved)`, exactly as `plan-44` names it: `Kind` is `exact`, `latest`, `default` or `none`; `FollowsDefaultBecause` is `malformed`, `foreign_package` or `null`; it logs nothing. `plan-44` is built after this plan and consumes it. Also, in shared code, `Workflow/StartCheckOnResolve.cs`: `delegate Task<string?> StartCheckOnResolve(JsonObject resolveJson, CancellationToken ct)`, which answers the refusal's sentence when 32's start check refuses that compiled package on this host and `null` when it passes. It wraps two functions **this task writes** in `src/Consultologist.Api/V32/V32StartChecks.cs`:
  - `V32StartChecks.OnResolveAll(RunPlan plan, AgentCatalogue catalogue) : IReadOnlyList<StartRefusal>` calls `ServedModels.Check(plan, catalogue)`, `ServedServices.Check(plan)` and `ServedDetectors.Check(plan)` and gives every refusal of the three, each check's in the order that check gave them. **The order of the three calls is the order in which the starter called them before this task;** the builder reads it in `V32JobStarter.cs` and says it in the pull request. Only the model check is given the catalogue.
  - `V32StartChecks.OnResolve(JsonObject resolveJson, AgentCatalogue catalogue) : string?` makes a `RunPlan` from the `resolve.json` with V32's `RunPlan.Build` (the document's text; the empty string for each of the two hashes, which `Build` stores and no check reads; no time limit), calls `OnResolveAll`, and answers the first refusal's sentence, or `null` when there is none. That plan is used for nothing else. A `resolve.json` that `Build` refuses answers that refusal's sentence.
  - **The V32 job starter is changed to call `OnResolveAll`** with the plan and the catalogue it already holds, in place of its three calls, so the start of a job and this door cannot differ. **The starter's own answer does not change:** it refuses with what it refused with before (the checks' sentences, `plan-13`, Task 5). No test of plans 13, 15 or 16 on a start refusal is turned, and one that must be is a **block**.
  - The delegate is registered in `ApiServices.cs`, only on a host that admits 32, in Task 5, as `(resolveJson, ct) => OnResolve(resolveJson, <the host's AgentCatalogue>)`, with the catalogue `plan-13` registers for such a host; it is the one name by which this door, `plan-44` and `plan-47` reach the start check.
- **Not produced:** a walk over accounts for another plan. The door walks accounts itself, inside `Api/V32/`, behind admission. `plan-44`'s `Operator/PublicPins` must work on a host with 32 off, so it builds its own walk in shared code and takes nothing from this class. It takes `DescribePinAsync`, which is shared code and reads no V32 service.

- [ ] **Step 1:** Tests on substitutes: Review Focus 1, 2, 4 and 5; `APreview_WritesNothing_AndNamesTheVersionItWouldAssign`; `TheSource_IsTheStoredVersionsSourceFiles_AndNothingElse` (no `publish.json`, compiled copy, `publish-report.json`, `migration-report.json` or diagram is sent as source); `AMigrationReport_IsCarriedUnchanged` (R782: the bytes stored for the new version equal the bytes stored for `from`); the five tests of Review Focus 5's R861 line; `TheList_CarriesEachVersionsRepublishedFrom`; `ForThisEngine_IsTheStartChecksAnswer_OnTheStoredResolve`; `APackageWithTwoOwners_IsRefused_AndNamesNeither`; `TheOwner_IsFoundByOwnsAsync_OverTheWalk`; `EachFormattedFile_IsListedWithItsChange`; `ARepublishedVersion_IsInTheStoredForm` (the files the publisher stores, `manifest.json` among them, pass `plan-21`'s formatted check; if the publisher's own write of the manifest fails it, **block**); `AVersionNotTheLatest_IsRefused`; `AnAlreadyRepublishedVersion_IsFoundBeforeTheLatestCheck` (only the latest pointer's version is read); `APublicPackage_WithNoTo_IsNotRepublished`; `APublicPackage_WithATo_MovesExactPins_AndPublishesNothing`; `Public_IsTheRegistryTheFactoryAnswers`; `AnExactDefault_IsReported_AndNotWritten`; `ThePublisher_IsGivenTheOwner_NeverTheCaller`; `APackageWithNoOwner_IsRefused`; `InUse_IsWhatAnAccountReaches_ByItsPinOrTheDefault`; `PinnedBy_ListsStoredPinsOnly`; `AnAccountOnTheDefault_IsCountedByDefault_AndGetsNoPinWrite`; `TheList_SaysWhetherEachVersionIsForThisEngine`; `APublicLatestVersionForThisEngine_IsNothingToDo`; `TheDoorsOwnPublish_ForAnotherModelThanTheHostServes_PublishesNothing_AndMovesNoPin`, and the same in a preview; `AMigratedVersion_IsRepublishedWithItsMigratedFrom`; `AnAccountWhosePinReadThrows_IsCountedNotRead`, and `AMalformedPin_IsCountedByDefault_NotNotRead`; `TheDoor_CalledForAnAccountVersionThatIsForThisEngine_StillRepublishes` (R930, step 4a); `APreview_AnswersTheResolveItWouldWrite` is Task 2's; in `V32StartChecksTests`: `OnResolveAll_GivesEveryRefusalOfTheThreeChecks_InTheStartersOrder` (one plan that each check refuses); `OnResolveAll_GivesTheCatalogueToTheModelCheckAlone` (the refused model is named by its catalogue entry); `OnResolve_AnswersTheFirstRefusal_InTheStartersOrder`; `OnResolve_ForAResolveThatPasses_AnswersNull`; `OnResolve_AndTheStarter_AnswerTheSame` (one compiled package, both paths: the starter's refusal holds `OnResolveAll`'s sentences, and `OnResolve`'s is the first of them); `OnResolve_ForAMissingAddressOrKey_Refuses`; `OnResolve_ForAResolveThePlanBuilderRefuses_AnswersItsSentence`; the start-refusal tests of plans 13, 15 and 16 pass unchanged; `ABodyWithAnotherMember_IsRefused`; `TheLogLine_HoldsNoAccountId`; `NoLogLineOfACall_HoldsAnAccountId` (Review Focus 6). In `WorkflowPackagePinDescriptionTests`: one test for each `Kind` and each reason; `DescribePin_LogsNothing`; `ResolvePin_AnswersAsBefore`. Run: fail.
- [ ] **Step 2:** Implement, in the order of *What a POST does*. No `[Function]` attribute anywhere.
- [ ] **Step 3:** Run the class and the full suite. Commit.

### Task 4: The route's shell, written and not registered

**Files:**
- Create: `src/Consultologist.Api/Jobs/OperatorRepublishPackages.cs` (two methods, no `[Function]` attribute yet: the gate, admission, the body, `FunctionCors`, `Cache-Control: no-store` on the door's own answers, the JSON written as a `JsonObject`). It takes `IServiceProvider` and resolves `RepublishPackages` only after admission is checked.
- Test: `tests/V32Engine/OperatorRepublishPackagesTests.cs`

- [ ] **Step 1:** Tests: Review Focus 3 for both methods; `AHostNotAdmitting32_AnswersS09001_AndResolvesNoV32Service`, built from `ApiServices`'s own registrations with no preview setting, as `plan-01`'s `AHostNotAdmitting32_DoesNotReadTheV32Catalogue` is; `ABodyThatDoesNotRead_Is400_WithErrorAndCode`; `TheDoorsOwnAnswers_AreNoStore_AndCarryCors` (200, 400 and S09-001's; the gate's 401 and 403 are shared code's and are asserted only for their status). Run: fail.
- [ ] **Step 2:** Implement the shell. Run; full suite. Commit.

### Task 5: The script, then the switch

**Files:**
- Create: `src/Consultologist.PackageFormat/RepublishScript.cs`, `scripts/republish-packages-v32.cs`
- Modify: `src/Consultologist.Api/Jobs/OperatorRepublishPackages.cs` (the two `[Function]` and `[HttpTrigger]` attributes, `get` and `post`, no `options`); `src/Consultologist.Api/ApiServices.cs` (the shell and `RepublishPackages` registered on every host; `StartCheckOnResolve` registered only on a host that admits 32, over `V32StartChecks.OnResolve` and that host's `AgentCatalogue`, with the test `AHostNotAdmitting32_HoldsNoStartCheckOnResolve` beside `AHostNotAdmitting32_AnswersS09001_AndResolvesNoV32Service`); `tests/FunctionRegistrationTests.cs` (the two names and the route; `NoHttpRoute_BeginsWithAReservedSegment` already guards `Admin`); `docs/customizable-workflow/engine-v32.md` (the door, its preview, its record, the order of Owner action 3 with its wait for `producing` 0, that every 32 job accepted during the swap's drain ends failed with its message (R942), that it tells no owner and undoes nothing); `docs/CONFIGURATION.md` (the operator routes' list).
- Delete: `tests/Fixtures/V32HandEdits/_republish_contracts/`.
- Test: `tests/V32Publish/RepublishScriptTests.cs`
- Submodule: move the pin.

- [ ] **Step 1:** Tests of the script's logic on a stub engine: `WithoutWrite_NothingIsPosted`; `AFolderInAGitWorkTree_IsRefused_BeforeAnyCall`; `PinsBefore_IsANewFileEachRun_AndNoneIsOverwritten`; `ARecordForAnotherEngine_IsRefused`; `ALostAnswer_IsUnknown_AndTheRunStops`; `ASecondRun_SendsWhatIsStillListedAndNotForThisEngine`; `AVersionForThisEngine_IsNotSent`, with its row `nothing to do` and exit 0; `AtASecondSwap_EveryVersionInUseIsSentAgain`; `AfterALostAnswer_TheNewVersionIsNotSentAgain`; `ARerun_CarriesEarlierRowsForward_ByOutcome` (a refused row is not carried); `ARecordItCannotRead_StopsTheRun`; `AWriteRun_WhenNotDraining_IsRefused_AndSendsNoPost`; `APreview_RunsInAnyState`; `NoAccountId_IsPrinted`; `ARefusedPackage_IsRecorded_WithItsNextJobRefused`; `APublicPackage_IsSentItsTo_OnlyWhenNamed`; `AnExactDefault_ExitsOne`; `AListWithNotRead_StopsAWriteRun`; `AWriteRun_PrintsTheParkedCount_BeforeAndAfter_WithWhatBecomesOfThem` (R942); `AnHttpEngineThatIsNotLocal_IsRefused`; `OnePostAtATime`. Run: fail.
- [ ] **Step 2:** Implement the script; add the attributes and registrations.
- [ ] **Step 3:** Full build and suite; `.github/scripts/run-e2e.sh`. Open the pull request into `m40-build` with: Owner actions 2 and 3; the fifteen draft sentences; the table *Who may do what*; the five choices since ruled (R780 to R784); that no tool here undoes a write run.

---

## Verification (end to end)

1. `dotnet build Consultologist.sln` and the suite are green; `.github/scripts/run-e2e.sh` is green; `V31FrozenTests` holds.
2. A host with no preview setting starts, and both routes answer S09-001 to an operator.
3. Not the build's, on dev after the owner's deploy (Owner action 2): the script lists the packages in use; with `--write` each account's package has a new version, each exact pin has moved, a `latest` pin is as it was, and the record says so. A second account that is not an operator gets 403 from both routes.

## Not verified while planning (the builder reports, and stops where noted)

- Anything of V32's code: that its publisher has the check, `MovePinIfUnchangedAsync` and `PublishCoreAsync` under 31's names, and that `plan-01`'s copy kept them.
- ~~How production's third package is stored.~~ **Given 2026-12-28** by the other agent: an account's registry, a name that starts with `acct-` (R977). Not read by the planning agent: the production store.
- Whether the settings store's conditional write holds under two writers; read as 31 documents it, not run.
- The shape of `migratedFrom` in the stamp's schema. `republishedFrom` is optional and absent unless set (R785); if the builder finds that a stamp golden moves all the same, Task 1 is a **block** for the owner.
- ~~Whether the publisher's own write of `manifest.json` is the stored form `plan-21` accepts.~~ Settled by `plan-21` (its D6 and Task 4, the fourth read's finding 4): the 32 publisher writes the manifest with `StoredJson.Write`, with a test of its own there. Task 3's test here stays as a check of the door's path, and is no block.
- ~~Whether the publisher's check with `write` false hands back the `resolve.json` it would write.~~ Read 2026-12-28: 31's `CheckAsync` does not. Task 2's new path returns it as a third member, with a test.
- Whether an account's own package can be for this engine while it is in use after a swap; the list's `forThisEngine` is asked of each version, and what it costs to ask it of every listed version in one GET is not measured.
- ~~The exact signatures of the three start checks as plans 13, 15 and 16 build them.~~ **Read 2027-01-02 in the three plans as revised:** `ServedModels.Check(RunPlan plan, AgentCatalogue catalogue)` (`plan-13`, Task 3), `ServedServices.Check(RunPlan plan)` (`plan-15`, Task 4) and `ServedDetectors.Check(RunPlan plan)` (`plan-16`, Task 4), each `: IReadOnlyList<StartRefusal>`, with `StartRefusal(string Sentence)` defined by `plan-13`; `plan-13` says its check needs no job. If the code as built differs from these, that is a **block**.
- The order in which the starter calls the three checks, and the exact form of its refusal (every sentence, or a code with them): no plan states either, and the builder reads both in `V32JobStarter.cs`. Task 3 keeps both as found.
- That V32's `RunPlan.Build` still only stores the two hashes, as 31's does, and that `ServedServices.Check` and `ServedDetectors.Check` read nothing of the plan but its `Document`. If a check reads a hash, `OnResolve` cannot give it one from a `resolve.json` alone: a **block**.
- Where a 32 job is checked again after a swap (R863, R921, R941): `plan-47` says it (the activity `check-start-v32` for every 32 job, after its drain wait and the header's first call, before any node); not this plan's code.
- What becomes of the held inputs of a parked job that ends failed at its check: `plan-47`'s open point, not this plan's.
- Whether two accounts can own one name in practice; the record does not forbid it, and the door refuses the case.
- How long one republish takes against the Functions host's request limit.
- Whether `PinHealthReporter`'s walk of accounts is reusable as it is, or is in a frozen file.
- ~~That `plan-44`'s text is changed to consume `DescribePinAsync` from this plan.~~ Done in the cross-plan pass: `plan-44` consumes `DescribePinAsync`, `PinDescription` and `StartCheckOnResolve` from here.
- `plan-13` D9 on how publish picks the model version: read through part 09's citation.

## Names this plan invents

`OperatorRepublishPackages`, `OperatorRepublishPackagesList`, `StartCheckOnResolve`, `V32StartChecks.OnResolve`, `V32StartChecks.OnResolveAll`, `RepublishPackages`, `RepublishRequest`, `PublishWithoutPinAsync`, `RepublishedFrom` and `republishedFrom`, `operator-republish`, `RepublishScript`, `republish-packages-v32.cs`, `--public`, `republish-preview.json`, `republish-record.json`, `pins-before-republish.<UTC time>.json`, `_republish_contracts`, `migrationReportBytes`, the words `nothing to do`, `the new version is not the latest`, `the new version is not for this engine`, the list's members `forThisEngine` and `byDefault`, the argument `migratedFrom`, `DescribePinAsync` and `PinDescription` (the names are `plan-44`'s), `WorkflowPackagePinDescriptionTests`, the answer's member names and outcome words, and every test name. The branch `m40-area-18b` and the area id `18b` are R1012's. No other name is checked against what earlier plans' builds named.

## Revisions

| Source | Change |
|---|---|
| R759 | Area 18 cut into three plans; this one holds the door |
| R761, R772, R774 | A public package is not published by the door; pins move to a named `to` under three tests; "public" by registry |
| R764 | The door formats first; each changed file is listed |
| R765, R767, R769 | The record is the script's; one package for each call; tried on dev only |
| R768 | No undo here; how a pin is set back is area 20's question |
| R773, R775 | A version not the latest refused; a republished version reused, checked first |
| R778 | The run is inside a drain, in the owner actions |
| R780 to R785 | The third package waits for a reply; the source test after formatting; the migration report carried; the script refuses outside a drain; the `to` call on substitutes; `republishedFrom` optional |
| The check, finding 1 | The door's own publish path writes no pin; pins move only by the compare-and-swap; tests that a `latest` pin and another package's pin are untouched |
| The check, finding 3 | An exact default is reported, with the line to move the setting by hand |
| The check, finding 6 | The before-file is new each run; a record for another engine is refused; the concurrency case is stated |
| The check, finding 9 | The logic is registered on every host and resolved after admission; the test builds a real host's services |
| The check, finding 10 | The real schema files; `publishedBy`'s new value; the publisher, the stamp and the options in the file lists; the source by `IsSource`; the stored-form test |
| The check, finding 11 | No preflight; the no-store test covers the door's own answers |
| The check, findings 14, 16, 18, 19 | Formatter changes file by file; no undo, said plainly; the script refuses a folder in a git work tree; the publisher is given the recorded owner, and `ownerAppUserId` is an app user id |
| The check, finding 15 | "A drain is not needed" removed |
| R861 | Only the latest pointer's version is reused, and only when it is for this engine; the same two tests on `to`; "for this engine" is the start check's answer on the stored `resolve.json`; two outcomes, two sentences, five tests |
| R862 | The list carries `republishedFrom`; the script skips a version its own record made and carries earlier rows forward |
| R863 | The model check at Resume is said: `plan-47`'s code (first written as at `EngineDrain.StartParkedAsync`; since R921 and R941 an activity in 32's orchestration); a swap is run with nothing parked until it is built |
| R864 | The migration report as bytes, by a parameter of the new publish path; the script prints no account id |
| The second read, finding 5 | The owner of a name by a walk with `OwnsAsync`; two owners refused, with a sentence |
| The second read, finding 6 | Two tests (since renumbered: Review Focus 7's) are in Task 5's list; the rewriter test is a reference test on the assembly |
| The second read, finding 8 | No `options`, as before; the door provides no account walk to `plan-44` |
| The second read, facts | The gate is at `AdminDrain.cs:180-191`; thirteen draft sentences, not ten (fifteen since the third read) |
| R881 | Accepted and said: a pin still on the old version after two model swaps has no tool and is moved by hand; two recorded owners of one package name make the door refuse the package (D14) |

## Revisions (2026-12-27, after the third independent read)

| Source | Change |
|---|---|
| Finding 1; R893 | The door applies the start check to the version it is about to publish, before any write and in a preview too; the sentence that said its own publish needs no test is removed, with the fact that publish pins `current` and the host's setting is apart (R495); a test and sentence 15 |
| Finding 2; R894 | The list carries `forThisEngine`; the script sends each listed version that is not for this engine; the skip by the script's own record is withdrawn; three script tests |
| Finding 3; R894 | A public version that is its package's latest and is for this engine is `nothing to do`, counts as done, and is not sent by the script; sentence 14; exit codes |
| Finding 8 | `PublishWithoutPinAsync` gains `migratedFrom`; two tests |
| Finding 9 | Owner action 3 waits until `producing` is 0 before the setting moves, and `engine-v32.md` says so |
| Finding 10 | `pinnedBy` is by stored pin; accounts on the default are the count `byDefault` and get no pin write; "in use" reworded |
| Finding 19 | `requires.services` holds no edition: the check reads the pinned catalogue entry's; sentence 12 covers a missing address or key too |
| Finding 20 | 31's script carries `published` and `unknown` rows only; this script carries by outcome, and a refused row is not carried |
| Finding 21 | The Spec line gains R495, R881, R893, R894 and the plans the body rests on |
| The reader's note, told to the planning agent | Pins are read through the read beside the resolver that logs nothing, built here with `plan-44`'s names; a test asserts no log line of a call holds an account id |
| R894, for dev | Owner action 2 says a run on dev sends nothing unless a model entry's version has moved there |
| The cross-plan pass after the third read | The shared delegate `StartCheckOnResolve` is produced here, since this plan is built before `plan-44` and `plan-47`, which consume it; it is the one name for the start check on a stored `resolve.json` across the three plans |
| R921, R930 | Ruled after the revision: every 32 job is checked again after its drain wait (`plan-47`'s code). The door, called for an account's own version that is already for this engine, still republishes it; only the script skips it; one test |

## Revisions (2026-12-28, after the fourth independent read)

| Source | Change |
|---|---|
| Finding 3 | `PublishWithoutPinAsync` returns, as a third member, the `resolve.json` it would write; 31's `CheckAsync` hands back none (a fact row); the block is gone |
| Findings 8 and 10 | Task 3 writes `V32StartChecks.OnResolve`, the one function the delegate wraps and the starter calls; Task 5 registers `StartCheckOnResolve` on a host that admits 32, with a test; D17 |
| Finding 6; R941, R942 | The paragraph on a job across a swap is rewritten: the check is `plan-47`'s activity for every 32 job, Resume's gate keeps only the below-32 half, and every 32 job accepted during the swap's drain ends failed with the clinician's message. Owner action 3, D16, `engine-v32.md` and the script (the `parked` count, one test) say so |
| Finding 9 | R930's test is in Task 3's list |
| Finding 13 | D16 and the facts name `EngineDrainJobs.StartParkedAsync`; `MovePinIfUnchangedAsync` cited by name; the old Revisions row on Review Focus 6 corrected |
| Finding 16 | `notRead` is a read that threw; a malformed or foreign pin is counted by the default |
| Not applied | The reader's note, given in its reply only, is not ruled: the plan's rule and test on log lines stand as they were |
| Cross-plan pass after the fourth read (2026-12-28) | The block on the publisher's manifest write goes, since `plan-21` now has the publisher write the stored form; `formatted` carries `plan-21`'s seven kinds of change, by name |
| R973 | The log-line rule means the whole account id; a package's name is not one |
| The other agent's replies (2026-12-28); R977 | The third package in use is an account's own, by name and by registry; R780 is closed and Owner action 1 is done. The door republishes it at a model swap like any account's package, and it reaches 32 by its owner's import and publish |

## Revisions (2027-01-02, after the fifth read)

| Source | Change |
|---|---|
| Finding 40-1; the report on plans 13 to 16, finding 4 | `V32StartChecks.OnResolveAll(RunPlan, AgentCatalogue)` keeps every refusal of the three checks; `OnResolve(JsonObject, AgentCatalogue)` makes the plan from the `resolve.json` and answers the first sentence. The model check takes the catalogue, the other two the plan alone, as `plan-13`, `plan-15` and `plan-16` now give them, with `plan-13`'s `StartRefusal`. The starter calls `OnResolveAll` and answers as before. The *Not verified* line on the three signatures is replaced by what the plans say; two facts rows, D17, Task 3's files, interfaces and tests, Task 5's registration |
| Finding 40-2 | The second row numbered D17 is D21; exit code 1 covers every answered row that is not one of the three done outcomes; `publishedBy` also allows `ci` with a tag |
| R1012 | The area id is `18b`, with its branch and the owner's two commands. The "not checked against factoryctl" notes are gone |
