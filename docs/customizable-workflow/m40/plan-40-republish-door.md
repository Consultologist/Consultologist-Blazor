# specVersion 32 the bulk publish door Implementation Plan (Milestone 40, area 18, second pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 18 in one plan. The owner ruled its thirteen points (R759 to R771), and R759 cut the area into three pull requests; this is the second. An independent reviewer, who did not write the draft, then read it against the sources; its findings are applied, and the owner ruled the eight points it raised (R772 to R779). The section *Revisions* at the end lists what changed. The choices the revision made were then ruled (R780 to R786). A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27; its findings are applied, and the owner ruled its points (R861 to R864).

## Context

Area 18 is three pull requests (R759): `plan-39-last-steps-and-proof.md`, this plan, and `plan-41-sentence-list.md`. This plan builds 32's one operator door of its own (A9; part 09 § 10.1).

**What the door is for.** A 32 job is refused at its start when the deployment serves another model version than the package pinned (`plan-13`, D9; P25), or another edition of a service (R224). So after a model swap or a move of the SNOMED edition, every package in use is published again against the current catalogue, and each exact pin follows. The door does that, on the owner's hand, each time (R59).

Its branch is written as `m40-area-18b`, into `m40-build`; the name is not checked against factoryctl. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Not this plan's:** how a pin is set back, which is asked in area 20's plan (R768); the switch's own pin record (R161); any run of the door in production; any tag in `consultologist-workflows`; any screen.

**Goal:** an operator can list every 32 package in use; publish an account's own package again as a new version with each exact pin following; and, after a public package is tagged again in the content repository, move each exact pin to the new version when its source is the same. Each has a preview first and a record after.

**Architecture:** one new class in `src/Consultologist.Api/V32/` behind two operator routes, written and tested unwired, then registered in one switch task. V32's publisher gains a third path that writes no pin; the door then moves pins only by the publisher's existing compare-and-swap, `MovePinIfUnchangedAsync`. The run over all packages is a script's work (R767): the door takes one package for each call.

**Tech Stack:** .NET 10, Azure Functions isolated worker, xUnit, NSubstitute. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/09-migration-and-switch.md` § 10; `migration-round.md` (A8, A9); `package-questions.md` (P25); `design-rulings.md` R59, R61, R145, R170, R224, R331, R332, R761, R764, R765, R767 to R769, R772 to R775, R778, R780 to R785, R861 to R864; `plan-01-scaffold.md` (D1, D9); `plan-13-catalogues-and-using.md` (D9); `plan-21-formatter.md`; `message-third-package-storage.md`.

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
| `publishedBy` is a closed list in `v31/schemas/publish-report.schema.json`: `ci`, `editor`, `api`, `operator-migration`. `migratedFrom` is in `publish-stamp.schema.json` | read |
| 31's migrate door found a version already made from the same source by its stamp (`FindMigrationAsync`), and published nothing new. **It looked only at the version the latest pointer names:** an older version with the same stamp was not found | read, `Api/V31/MigratePackage.cs:256`; `Api/V31/V31PackagePublisher.cs:300-320` |
| A migration report reaches the publisher only as `request.MigrationReport`. Sent so, the publisher sets `publishedBy` to `operator-migration` and rewrites the report's `newVersion` | read, `V31PackagePublisher.cs:254-264, 272-288` |
| The ownership record answers `OwnsAsync(appUserId, name)` and `ListAsync(appUserId)`. It has no read of a name's owner | read, `Workflow/WorkflowPackageOwnership.cs:17-29` |
| 31's bulk script carries forward, on a rerun, each row of its record that it did not answer again | read, `PackageFormat/BulkPublishScript.cs:26-36, 180-188` |
| A 32 version's `resolve.json` names what it was published against: `requires.models` and `requires.detectors`, `requires.services` with each service's version and edition. A job's start compares them with the host's settings | read, `plan-13` D7 and D9, `plan-15` lines 120-121, `plan-16` line 176 |
| Resume schedules a parked job by its orchestrator's name and never passes the starter, where the model check is | read, `Jobs/EngineDrain.cs:241-254`; `plan-13` D9 |
| Production had 11 versions at 31, 4 accounts and 3 distinct pins on 2026-12-24. The third package in use is `test/general/general`, called an account's own copy | the other agent's read; not checked by the planning agent |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `scripts/m39-build/`, the runbook, every approved plan's file, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under the two `V31` source folders changes. The door's shell is a new shared file; no existing shared file changes but `ApiServices.cs`, `FunctionRegistrationTests.cs` and two documents.
- **An account's own package is never migrated without the account's request** (A8). The door republishes a package that is at 32; it refuses one below 32 untouched, and it never calls the rewriter.
- **A pin is moved only by `MovePinIfUnchangedAsync`:** when it is exactly `name@from`, and only while it is still as read. A pin written `latest`, a name alone, another version, another package, or changed in between is left alone and reported. The door writes no other setting, and no call of the door's own publish path writes a pin.
- **No pin is moved to a version this host would refuse.** A version is reused, or named as `to`, only when it is its package's latest and what its `resolve.json` requires is what the host serves now (R861).
- **No account is moved onto changed content.** The door's own publish sends the stored source, formatted. A move to a public package's new version is refused unless the two versions' sources are equal apart from the manifest's `version` (R772).
- **The door passes the package's recorded owner to the publisher,** never the operator's id.
- **The door tells no account owner anything** (R59; R61).
- **No tool of this area undoes a write run.** A republished version is never deleted; the old version stays; how a pin is set back is area 20's question (R768).
- **Operator routes are under `Operator/`,** never `Admin` (AGENTS.md). Both functions apply `FunctionCors`. Neither lists `options`: no browser calls them.
- **32 stays a preview.** No 32 version is published to a public registry. The plan builds and tests; it runs nothing against production.
- **Patient data.** The door's answer, its log line and the script's files hold package names, versions, account ids, pins, hashes, file paths and publish's refusal sentences, which never hold a value. They hold no text of a package's files and nothing of a run.
- **The script's files hold account ids and are never in a repository.** The script refuses a folder inside a git work tree.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. New pieces are written and tested unwired; contract files are pushed and not pinned; one switch task (R331, R332). A task that cannot be brought green is a **block**.
- **Fictional inputs only.**

## The two routes (R170, R767)

| Route | Function | Does |
|---|---|---|
| `GET Operator/RepublishPackages` | `OperatorRepublishPackagesList` | lists every 32 package in use, with who pins it and how; changes nothing |
| `POST Operator/RepublishPackages` | `OperatorRepublishPackages` | acts on one package; with `write` absent or `false` it is a preview and changes nothing |

**"In use"** is a package version at 32 that some account's effective pin resolves to, by the resolver's own answer (as `PinHealthReporter` lists them), the deployment's default among them. A 32 version that no pin reaches is not listed.

**"Public"** (R774) is a package held in a public registry. In the code that is the registry `WorkflowPackageBlobContainerFactory.GetContainersFor(name)` answers for the name: the public container for a name that does not start with `acct-`, the private pair otherwise. So in today's code the registry and the name give the same answer, and the door asks the factory, not the name. See *Choices the revision made, since ruled*.

**The list's answer:**

```json
{ "packages": [
    { "name": "acct-…/letters", "version": "v2027.01.2", "registry": "account",
      "ownerAppUserId": "…", "latest": true, "republishedFrom": null,
      "pinnedBy": [ { "appUserId": "…", "pin": "acct-…/letters@v2027.01.2", "exact": true } ] },
    { "name": "general", "version": "v2027.01.1", "registry": "public",
      "ownerAppUserId": null, "latest": true, "republishedFrom": null,
      "pinnedBy": [ { "appUserId": "…", "pin": "general@latest", "exact": false } ] } ],
  "default": { "pin": "general@latest", "exact": false },
  "notRead": 0 }
```

- **`ownerAppUserId` is an app user id** from the ownership record, never a package's root; `null` for a public package.
- **`latest`** says whether the version is the one its package's latest pointer names.
- **`republishedFrom`** is the version's stamp member of that name, or `null` (R862). With it the script can tell a version the door made from one that still waits.
- **`default`** is the app setting as written, or `null` when it is not set. It is not an account and is never in `pinnedBy`.
- **`notRead`** counts accounts whose pin could not be resolved. With any, a write run of the script stops before it sends anything.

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

- **`outcome`** is one of: `republished`; `already republished`; `pins moved`; or `not republished: <reason>`, with the reason one of `not found`, `not at specVersion 32`, `not in use`, `public`, `not the latest version`, `owner not found`, `refused`, `the new version was not found`, `the new version is not newer`, `the new version's source differs`, `the new version is not the latest`, `the new version is not for this engine`.
- **`formatted`** lists each file the formatter changed, with the kind of change the formatter reports for it (`plan-21`: the stored form, a derived member written, a lone break in a string, a file it declined). An empty list means no byte changed (R764).
- **`default`** is `{ "pin", "action": "Move the setting WorkflowPackages__Default by hand." }` when the default is exactly `name@from`, else `null`. The door cannot write an app setting.

## What a POST does, in order

1. **The gate:** `AdminDrain.OperatorRefusalAsync` (401, 403), as shared code answers them.
2. **32 must be admitted on this host,** else S09-001's answer; nothing is read and no V32 service is resolved.
3. **The body reads,** else 400 with `{ "error", "code": "bad_request" }`.
4. **`name@from` exists, is at 32, and is in use.** Otherwise the outcome says which, and nothing is written. A package below 32 is never touched.
5. **A public package** (R761, R772) is not published by the door.
   - **Without `to`:** `not republished: public`, with the line "Publish it again from the content repository, then call this with the new version."
   - **With `to`:** the door moves pins and publishes nothing. It refuses unless `to` is a stored version of the same name at 32, is newer than `from` by the version's own order, and holds the same source after each is formatted in memory with `PackageFormatter.Format` (R781): every formatted source file byte-equal, and `manifest.json` equal as JSON once `version` is removed from both. Nothing formatted is stored by this call. **`to` must also be the version the package's latest pointer names, and be for this engine** (R861; see *A version for this engine* below). Then each exact pin moves (step 10) and the outcome is `pins moved`.
6. **A version already republished from `from`** (R775, narrowed by R861): the door reads the stamp of the one version the package's latest pointer names, as 31's `FindMigrationAsync` did. When that version is not `from`, its stamp says `republishedFrom: "<from>"`, and it is for this engine, the door publishes nothing, takes it as `to`, moves the pins (step 10), and the outcome is `already republished`. An older version with that stamp is never reused: it was made for an earlier swap. This check comes before step 7, since after a first call `from` is no longer the latest. When the latest was made from `from` and is not for this engine (a second swap came since), the outcome is `not republished: not the latest version`; the operator republishes the latest, and a pin still on `from` is set by hand, since no tool of this area moves a pin across two versions.
7. **`from` must be the version its latest pointer names** (R773), else `not republished: not the latest version`.
8. **The owner is found by a walk.** The ownership record has no read of a name's owner, and no shared file changes, so the door asks `OwnsAsync(appUserId, name)` for each account of the list's walk. With none, `not republished: owner not found`. With more than one (the record does not forbid it), the same outcome, with the count and no id in the sentence: the door does not choose between owners. The one owner's app user id and account kind are what the publisher is given.
9. **The source is read, formatted and published.** The source is the stored version's files by V32's `SourceHash.IsSource`. It is formatted with `PackageFormatter.Format` (`plan-21`). It is published by the publisher's new path, `PublishWithoutPinAsync`, with `publishedBy` `operator-republish` and `republishedFrom: "<from>"` on the stamp. That path writes the version, the ownership record and the latest pointer, and no pin. **A stored `migration-report.json` is carried as its bytes** (R782, R864): the door reads the file of `from` and hands the bytes to the new path, which stores them as they are. It is not sent as `request.MigrationReport`, which would make the publisher say `operator-migration` and rewrite the report's `newVersion`. So the carried report still names the version it was first stored in; the stamp's `republishedFrom` is what ties the two versions. A preview runs the publisher's check: the version it would assign and the report, nothing written. **A package that fails to publish keeps its version and every pin:** `not republished: refused`, with publish's sentences in `refusals`. By P25 its next job is refused.
10. **Each exact pin moves** from `name@from` to `name@to` by `MovePinIfUnchangedAsync`, for each account the list names with `exact: true`. `moved` is false, with the pin as found, when it was not exactly `name@from` at the write. A pin written `latest` or as the name alone gets no write and is listed with `"exact": false`.
11. **One log line:** the package, the two versions, the outcome and the count of pins moved. No account id and no request text.

**A version for this engine** (R861). A version is for this engine when a job on it would pass the start check on this host: every model in its `resolve.json`'s `requires.models` at the version the host's `Models__<name>__Version` gives, and every service and detector in `requires.services` and `requires.detectors` at the version and edition the host serves (`plan-13` D9; `plan-15`; `plan-16`). The door calls the same function the job starter calls, on the stored `resolve.json`, and reads no setting of its own. The door's own publish needs no such test: it is made against the host's catalogue in the same call.

**A job parked or asleep across a swap** (R863). The start check is made once, at the job's start, and Resume schedules a parked job without passing the starter. So a job parked or scheduled before the setting moved would run the old version against the new model, unchecked. The check is made again where `plan-47` gives Resume its refusal: `EngineDrain.StartParkedAsync`, which every Resume reaches. A parked 32 job whose package is no longer for this engine is not scheduled; it is ended as failed with the start check's own sentence, and counted in Resume's answer, as `plan-47` ends a job parked below 32 (R837). That code is `plan-47`'s to build, not this plan's; this plan's Owner action 3 rests on it, and until `plan-47` is built the owner runs a swap with nothing parked. A job asleep on a schedule wakes inside its orchestration, which is not the starter either; `plan-47`'s task says where its check sits.

**The latest pointer** moves with every publish, as today. An account on `acct-…/letters@latest` runs the new version at its next job. That is the purpose.

**Two calls at the same moment** on one package can both pass step 6 and make two versions. Each pin moves once, to whichever write came first; the other call reports `moved: false` with the pin as found. Nothing locks (R775). The script sends one call at a time.

**A publish that succeeds and a pin move that fails** leaves the new version as latest and the pin on `from`. The answer says `moved: false`. A second call is step 6's case: it publishes nothing and moves the pin, since the new version is the latest and is for this engine.

**A job that starts between the publish and the pin move** runs `name@from`, which still exists. Whether it is refused is P25's rule, not the door's.

## The script and its record (R765, R767)

`scripts/republish-packages-v32.cs`, with its logic in `src/Consultologist.PackageFormat/RepublishScript.cs` (as `BulkPublishScript` is): `<operator folder> --engine <url> [--write] [--public <name>@<from>=<to>]…`.

- **It asks for the list, then sends one POST for each package,** one at a time, in the list's order. For a public package it sends `to` when a `--public` option names that package and version, and no `to` otherwise.
- **It refuses a folder inside a git work tree** (the folder or any parent holds `.git`), before it calls anything.
- **The engine's base is `https://`,** or `http://` only for localhost, since the operator's token is sent to it. Nothing else is called.
- **Without `--write` it is a preview** and writes `republish-preview.json`.
- **With `--write`,** before the first POST it writes the list as answered to a new file, `pins-before-republish.<UTC time>.json`. It never opens an existing one, so a second run cannot replace the first run's record of the pins.
- **After every answer it writes `republish-record.json`,** through a temporary file moved over it: the engine's base, and one row for each package with the engine's answer and the time. This is R59's "one entry for each package". A row for a refused package says "its next job is refused".
- **A rerun carries earlier rows forward,** as 31's `BulkPublishScript` does (R765): each row of the existing record whose package this run did not answer again stays, the latest row for each package, and the file is built from the merged rows. A record it cannot read is exit 2, nothing sent.
- **A record made for another engine is refused:** a run whose `--engine` is not the record's stops before it calls anything.
- **An answer that did not come** is recorded `unknown: <fault>` and the run stops, exit 2: the package may have been published. **What a second run sends** (R862): a package the list shows at a version whose `republishedFrom` is `null`, or names a version that no row of this record has as its `from`. It skips a version the list shows with `republishedFrom` equal to the `from` of a row of its own record whose outcome is `republished`, `already republished` or `unknown`: that version is the one this run of the swap made. The row is kept and marked `skipped: made by this record`. Without this a rerun after a lost answer, where the publish and the pin move both succeeded, would publish the new version again. For a package whose publish succeeded and whose pin did not move, the list still shows the old version in use, the script sends it, and the door's step 6 moves the pin.
- **It prints no account id** (R864): the screen shows each package's name, versions and outcome and the count of pins; account ids are in the files only.
- **It reads the drain's state** from `GET Operator/Drain`, prints it beside the count of packages, and writes it in both files. **With `--write` it refuses to start when the engine is not draining** (R783), with a sentence that says so; a preview runs in any state.
- **Exit codes:** 0 every package republished or its pins moved (or would be); 1 a package refused, a public package with no `--public`, a pin not moved, or an exact default; 2 usage, a folder in a work tree, another engine's record, a list with `notRead`, an engine fault, or an unknown row.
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
12. "Version '<to>' of '<name>' was published for another model or edition than this engine serves. No pin was moved."
13. "Package '<name>' has <n> recorded owners. This door does not choose between them."

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | One package for each POST; a GET lists; the script walks the list. | R767 |
| D2 | "In use" is the pin resolver's answer over every account, with the default reported apart. | `PinHealthReporter`; R59 |
| D3 | The door does not publish a public package; it moves pins to a named `to` under R772's three tests. | R761, R772 |
| D4 | "Public" is the registry the factory answers for the name. | R774; `WorkflowPackageBlobContainerFactory.cs:118-121` |
| D5 | The door refuses a version that is not the latest. | R773 |
| D6 | A version already republished from `from` is reused only when it is the latest and is for this engine; no lock. | R775, R861 |
| D13 | The list carries each version's `republishedFrom`; the script skips what its own record made, and carries earlier rows forward. | R862; R765 |
| D14 | The owner of a name is found by a walk with `OwnsAsync`; two owners are refused. | `WorkflowPackageOwnership.cs:17-29`; the freeze on shared files; R881 |
| D15 | The migration report is carried as bytes, by a parameter of the new publish path. | R782, R864 |
| D16 | The model check at Resume is `plan-47`'s code, at `EngineDrain.StartParkedAsync`. | R863; R837 |
| D7 | The door formats before it publishes and lists each changed file. | R764 |
| D8 | The door's publish path writes no pin; a pin moves only by `MovePinIfUnchangedAsync`. | the publisher, read; R59 |
| D9 | The record is the script's files in the operator's folder; the engine stores `republishedFrom` on the new version's stamp and nothing else. | R765 |
| D10 | The door refuses a package below 32 and never calls the rewriter. | A8, A9 |
| D11 | The shell is in shared code beside 31's (`src/Consultologist.Api/Jobs/OperatorRepublishPackages.cs`); its logic is in `Api/V32/`. The logic is registered on every host and resolved only after admission is checked. | 31's `AdminRestorePin`; the freeze; `plan-01` D9 |
| D12 | New sentences are drafts, each listed in the pull request and in `plan-41`'s list. | R339, R760 |

## Choices the revision made, since ruled

- **R774 and the code give one answer today** (R780). The code reads a name that does not start with `acct-` from the public container alone. So "held in a public registry" and "a name not starting `acct-`" cannot differ on a host with a public container, and production's third package, `test/general/general`, is public by both. The plan asks the factory, so the door follows the code if the code's rule changes. Who republishes that package is ruled after the reply to `message-third-package-storage.md`.
- **R772's source test compares the two versions after each is formatted in memory** (R781), so a tag made after a formatter change still moves its exact pins.
- **A migrated package's migration report is carried to the republished version unchanged** (R782). It is not source, so the door copies it, as bytes (R864).
- **The script refuses a write run when the engine is not draining** (R783).
- **The `to` call is tested on substitutes only, and first run for real in area 20** (R784).

## Owner actions (not tasks)

1. **Before this plan is approved:** forward `message-third-package-storage.md`; the ruling on who republishes the third package follows the reply (R780).
2. **After the merge, on dev only** (R769): the script without `--write`, then with it, against dev; read the record. **The `to` call for a public package cannot be tried on dev before the switch:** no 32 version is in a public registry while 32 is a preview. It is tried on substitutes here and first run for real in area 20.
3. **In production, each time, on the owner's word,** once area 20 has turned 32 on, after a model swap or a move of the SNOMED edition (R224), **inside a drain** (R778), with nothing parked at its start until `plan-47`'s Resume check is built (R863), in this order: start the drain; release the catalogue's new entry and move the deployment's setting; tag each public package in use in the content repository and wait for its CI; run the script without `--write` and read the preview; run it with `--write` and the `--public` options; move an exact default by hand if the record says so; read the record; end the drain.
4. **The owner tells each account's owner** whose package was refused (R61). The door sends nothing.

## Review Focus

1. **The door moving a pin it should not** → `APinWrittenLatest_IsByteUnchanged`, `APinOnAnotherPackage_IsByteUnchanged`, `APinChangedBetweenReadAndWrite_IsLeft_AndReported`, `APinToAnotherVersion_IsLeft`, `TheDoorsPublish_WritesNoPin` (Tasks 2, 3).
2. **An account moved onto changed content** → `ATo_WhoseSourceDiffers_MovesNoPin`, `ATo_ThatDiffersOnlyInStoredForm_MovesThePin` (R781), `ATo_ThatIsOlder_MovesNoPin`, `ATo_AtAnotherSpecVersion_MovesNoPin`, `ATo_ForAnAccountsPackage_IsABadRequest` (Task 3).
3. **A caller who is not an operator** → `WithNoAccount_401`, `AnAccountNotListed_403_AndNothingIsRead`, for both functions (Task 4).
4. **A package below 32 reaching the door** → `A31Package_IsNotRepublished_AndNothingIsWritten` (the publisher and the settings store receive no call); `TheDoorsAssembly_NeverReferencesTheRewriter`, a reference test: no method of `RepublishPackages` or of the shell names a type of `Migration32/` or `WorkflowPackageMigration31To32`, read from the compiled assembly, since the rewriter is a static call with no seam a substitute could watch (Task 3).
5. **A second call making a second version, a pin moved to a stale version, or a failed publish stranding a package silently** → `ASecondCall_ReusesTheVersion_AndMovesThePin`; `AnOlderVersionRepublishedFromIt_IsNotReused`; `ALatestMadeForAnotherModel_IsNotReused_AndNoPinMoves`; `ATo_ThatIsNotTheLatest_MovesNoPin`; `ATo_ForAnotherEdition_MovesNoPin` (R861); the script's `ASecondRun_SkipsTheVersionItsOwnRecordMade` (R862); `ARefusedPackage_KeepsItsVersionAndEveryPin_AndIsListedWithItsSentence`; the script's `ARefusedPackage_IsRecorded_WithItsNextJobRefused` (Tasks 3, 5).
6. **A write run outside a drain** → the script's `AWriteRun_WhenNotDraining_IsRefused_AndSendsNoPost`, `APreview_RunsInAnyState` (R783; Task 5).

---

### Task 1: The contracts, pushed and not pinned

**Files:**
- Submodule, pushed and not pinned: `external/consultologist-package-format` on `m40-build`: `v32/schemas/publish-report.schema.json` (`publishedBy` gains `operator-republish`); `v32/schemas/publish-stamp.schema.json` (gains `republishedFrom`, optional, and absent unless set (R785); no stored stamp and no stamp golden moves); `v32/sentences.json` (the thirteen draft sentences).
- Create: `tests/Fixtures/V32HandEdits/_republish_contracts/` (the pushed files, for the tests of Tasks 2 and 3; deleted in Task 5).

- [ ] **Step 1:** Write, run `scripts/check-v32.py`, push; do not move the pin.
- [ ] **Step 2:** Build and full suite: green. Commit.

### Task 2: The publisher's path that writes no pin, written and not called

**Files:**
- Modify: `src/Consultologist.Api/V32/V32PackagePublisher.cs` (a new public method; the two existing paths are not changed); V32's `PublishOptions` and `PublishedStamp` (`RepublishedFrom`, `null` unless set); V32's `PublishReport` or its sentences only if `publishedBy` is checked against a list in code.
- Test: `tests/V32Engine/PublishWithoutPinTests.cs`

**Interfaces:**
- Produces: `V32PackagePublisher.PublishWithoutPinAsync(string ownerAppUserId, string? accountKind, WorkflowPackagePublishRequest request, string name, string republishedFrom, ReadOnlyMemory<byte>? migrationReportBytes, bool write, CancellationToken ct) : Task<(WorkflowPackagePublishResponse? Published, PublishReport Report)>`. `request.MigrationReport` must be `null` (an `ArgumentException` otherwise). `publishedBy` is `operator-republish`, whatever the request holds. `migrationReportBytes`, when given, is stored as `migration-report.json` byte for byte: `OnVersion`'s rewrite of `newVersion` is not applied, and the stamp's `migratedFrom` is copied from `from`'s stamp by the door, not derived from the report. With `write` false it runs the check and writes nothing. It writes the version, the ownership record for `ownerAppUserId` and the latest pointer, and calls neither `SaveAsync` nor `SaveIfUnchangedAsync` on the settings store.

- [ ] **Step 1:** Tests on substitutes (construct first, override after, as AGENTS.md says): `TheDoorsPublish_WritesNoPin` (the settings store receives no write of any kind); `TheStamp_NamesTheVersionItCameFrom`; `TheReport_SaysOperatorRepublish_AndFitsItsSchema` against `_republish_contracts/`; `Ownership_IsRecordedForTheOwnerGiven`; `ARefusedPackage_WritesNothing`; `AStampWithNoRepublishedFrom_IsWrittenAsBefore` (no golden of an earlier plan moves); `AMigrationReport_IsStoredByteForByte_AndThePublishedBySaysRepublish`; `ARequestThatCarriesAMigrationReport_IsRefused`. Run: fail.
- [ ] **Step 2:** Implement, sharing `PublishCoreAsync`'s body and not its pin write.
- [ ] **Step 3:** Run the class and the full suite. Commit.

### Task 3: The door's logic, written and not registered

**Files:**
- Create: `src/Consultologist.Api/V32/RepublishPackages.cs`
- Test: `tests/V32Engine/RepublishPackagesTests.cs`

**Interfaces:**
- Consumes: `PublishWithoutPinAsync` (Task 2); V32's publisher check and `MovePinIfUnchangedAsync`; `IWorkflowPackagePinResolver`; `IAccountStore`; `IWorkflowPackageOwnership`; `WorkflowPackageBlobContainerFactory.GetContainersFor`; V32's stored-version reader and `SourceHash.IsSource`; `PackageFormatter.Format` (`plan-21`); the job starter's start check for models, services and detectors (`plan-13` D9, `plan-15`, `plan-16`), called on a stored `resolve.json` (if it can be called only with a job, **block** and report its signature).
- Produces: `RepublishPackages.ListAsync(CancellationToken) : Task<JsonObject>`; `RepublishPackages.RunAsync(RepublishRequest request, CancellationToken) : Task<JsonObject>`; `RepublishRequest.Read(string body) : (RepublishRequest? Request, string? Error)` with members `Name`, `From`, `To`, `Write` and no other.
- **Not produced:** a walk over accounts for another plan. The door walks accounts itself, inside `Api/V32/`, behind admission. `plan-44`'s `Operator/PublicPins` must work on a host with 32 off, so it builds its own walk in shared code and takes nothing from this class.

- [ ] **Step 1:** Tests on substitutes: Review Focus 1, 2, 4 and 5; `APreview_WritesNothing_AndNamesTheVersionItWouldAssign`; `TheSource_IsTheStoredVersionsSourceFiles_AndNothingElse` (no `publish.json`, compiled copy, `publish-report.json`, `migration-report.json` or diagram is sent as source); `AMigrationReport_IsCarriedUnchanged` (R782: the bytes stored for the new version equal the bytes stored for `from`); the five tests of Review Focus 5's R861 line; `TheList_CarriesEachVersionsRepublishedFrom`; `ForThisEngine_IsTheStartChecksAnswer_OnTheStoredResolve`; `APackageWithTwoOwners_IsRefused_AndNamesNeither`; `TheOwner_IsFoundByOwnsAsync_OverTheWalk`; `EachFormattedFile_IsListedWithItsChange`; `ARepublishedVersion_IsInTheStoredForm` (the files the publisher stores, `manifest.json` among them, pass `plan-21`'s formatted check; if the publisher's own write of the manifest fails it, **block**); `AVersionNotTheLatest_IsRefused`; `AnAlreadyRepublishedVersion_IsFoundBeforeTheLatestCheck` (only the latest pointer's version is read); `APublicPackage_WithNoTo_IsNotRepublished`; `APublicPackage_WithATo_MovesExactPins_AndPublishesNothing`; `Public_IsTheRegistryTheFactoryAnswers`; `AnExactDefault_IsReported_AndNotWritten`; `ThePublisher_IsGivenTheOwner_NeverTheCaller`; `APackageWithNoOwner_IsRefused`; `InUse_IsThePinResolversAnswer`; `AnAccountWhosePinDoesNotResolve_IsCountedNotRead`; `ABodyWithAnotherMember_IsRefused`; `TheLogLine_HoldsNoAccountId`. Run: fail.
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
- Modify: `src/Consultologist.Api/Jobs/OperatorRepublishPackages.cs` (the two `[Function]` and `[HttpTrigger]` attributes, `get` and `post`, no `options`); `src/Consultologist.Api/ApiServices.cs` (the shell and `RepublishPackages` registered on every host); `tests/FunctionRegistrationTests.cs` (the two names and the route; `NoHttpRoute_BeginsWithAReservedSegment` already guards `Admin`); `docs/customizable-workflow/engine-v32.md` (the door, its preview, its record, the order of Owner action 3, that it tells no owner and undoes nothing); `docs/CONFIGURATION.md` (the operator routes' list).
- Delete: `tests/Fixtures/V32HandEdits/_republish_contracts/`.
- Test: `tests/V32Publish/RepublishScriptTests.cs`
- Submodule: move the pin.

- [ ] **Step 1:** Tests of the script's logic on a stub engine: `WithoutWrite_NothingIsPosted`; `AFolderInAGitWorkTree_IsRefused_BeforeAnyCall`; `PinsBefore_IsANewFileEachRun_AndNoneIsOverwritten`; `ARecordForAnotherEngine_IsRefused`; `ALostAnswer_IsUnknown_AndTheRunStops`; `ASecondRun_SendsWhatIsStillListed`; `ASecondRun_SkipsTheVersionItsOwnRecordMade`; `ARerun_CarriesEarlierRowsForward`; `ARecordItCannotRead_StopsTheRun`; `AWriteRun_WhenNotDraining_IsRefused_AndSendsNoPost`; `APreview_RunsInAnyState`; `NoAccountId_IsPrinted`; `ARefusedPackage_IsRecorded_WithItsNextJobRefused`; `APublicPackage_IsSentItsTo_OnlyWhenNamed`; `AnExactDefault_ExitsOne`; `AListWithNotRead_StopsAWriteRun`; `AnHttpEngineThatIsNotLocal_IsRefused`; `OnePostAtATime`. Run: fail.
- [ ] **Step 2:** Implement the script; add the attributes and registrations.
- [ ] **Step 3:** Full build and suite; `.github/scripts/run-e2e.sh`. Open the pull request into `m40-build` with: Owner actions 2 and 3; the thirteen draft sentences; the table *Who may do what*; the five choices since ruled (R780 to R784); that no tool here undoes a write run.

---

## Verification (end to end)

1. `dotnet build Consultologist.sln` and the suite are green; `.github/scripts/run-e2e.sh` is green; `V31FrozenTests` holds.
2. A host with no preview setting starts, and both routes answer S09-001 to an operator.
3. Not the build's, on dev after the owner's deploy (Owner action 2): the script lists the packages in use; with `--write` each account's package has a new version, each exact pin has moved, a `latest` pin is as it was, and the record says so. A second account that is not an operator gets 403 from both routes.

## Not verified while planning (the builder reports, and stops where noted)

- Anything of V32's code: that its publisher has the check, `MovePinIfUnchangedAsync` and `PublishCoreAsync` under 31's names, and that `plan-01`'s copy kept them.
- How production's third package is stored (R780; `message-third-package-storage.md`). Not read: the production store, which is not the planning agent's to read.
- Whether the settings store's conditional write holds under two writers; read as 31 documents it, not run.
- The shape of `migratedFrom` in the stamp's schema. `republishedFrom` is optional and absent unless set (R785); if the builder finds that a stamp golden moves all the same, Task 1 is a **block** for the owner.
- Whether the publisher's own write of `manifest.json` is the stored form `plan-21` accepts (Task 3 tests it).
- Whether the start check for models, services and detectors is one function that takes a `resolve.json` and no job. The plans that build it (`plan-13`, `plan-15`, `plan-16`) were read by search; Task 3 blocks if it is not.
- Where a job asleep on a schedule is checked again after a swap (R863): `plan-47` says it (32's orchestration runs the start check in an activity after the schedule's timer, and blocks if that breaks replay); not this plan's code.
- Whether two accounts can own one name in practice; the record does not forbid it, and the door refuses the case.
- How long one republish takes against the Functions host's request limit.
- Whether `PinHealthReporter`'s walk of accounts is reusable as it is, or is in a frozen file.
- `plan-13` D9 on how publish picks the model version: read through part 09's citation.

## Names this plan invents

`OperatorRepublishPackages`, `OperatorRepublishPackagesList`, `RepublishPackages`, `RepublishRequest`, `PublishWithoutPinAsync`, `RepublishedFrom` and `republishedFrom`, `operator-republish`, `RepublishScript`, `republish-packages-v32.cs`, `--public`, `republish-preview.json`, `republish-record.json`, `pins-before-republish.<UTC time>.json`, `_republish_contracts`, `migrationReportBytes`, the words `skipped: made by this record`, `the new version is not the latest`, `the new version is not for this engine`, the answer's member names and outcome words, every test name, and the branch `m40-area-18b`. None is checked against factoryctl or against what earlier plans' builds named.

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
| R863 | The model check at Resume is said: `plan-47`'s code at `EngineDrain.StartParkedAsync`; a swap is run with nothing parked until it is built |
| R864 | The migration report as bytes, by a parameter of the new publish path; the script prints no account id |
| The second read, finding 5 | The owner of a name by a walk with `OwnsAsync`; two owners refused, with a sentence |
| The second read, finding 6 | Review Focus 6's two tests are in Task 5's list; the rewriter test is a reference test on the assembly |
| The second read, finding 8 | No `options`, as before; the door provides no account walk to `plan-44` |
| The second read, facts | The gate is at `AdminDrain.cs:180-191`; thirteen draft sentences, not ten |
| R881 | Accepted and said: a pin still on the old version after two model swaps has no tool and is moved by hand; two recorded owners of one package name make the door refuse the package (D14) |
