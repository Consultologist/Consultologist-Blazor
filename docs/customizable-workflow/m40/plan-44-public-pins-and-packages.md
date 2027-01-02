# specVersion 32 the public pins and the public packages Implementation Plan (Milestone 40, area 20, first pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 20 in one plan. The owner ruled its sixteen points (R810 to R825), and R813 cut the area into four pull requests; this is the first. An independent reviewer, who did not write the draft, then read it against the sources; its findings are applied, and the owner ruled the nine points it raised (R826 to R834). A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27, and the owner ruled the points that reading raised (R869, R870). A third independent reader read it on 2026-12-27 as revised; its findings are applied, and the owner ruled the point that bears on this plan (R913). A fourth independent reader read it on 2026-12-28; its findings are applied, and the owner ruled the points that bear on this plan (R947, R948). A fifth independent reader read it on 2027-01-02; its two findings are applied, and no point of this plan needed a ruling. The section *Revisions* at the end lists what changed. Nothing of 32's code exists, so every line number is 31's, read on `m40-planning`.

## Context

Area 20 is the last area of Milestone 40: "Turning 32 on: the dev run, the switch, the last step" (`milestone-size.md`, row 20). It is four pull requests (R813):

| Order | Plan | Holds |
|---|---|---|
| First | this plan | The switch's tools: the list of every account's pin, the pin move by account, the script and its record; the public packages' 32 source; the jobs script learning 32's orchestrator |
| Second | `plan-45-wordings-and-profile-preview.md` | The Profile card's letter preview at the engine's version; the ruled wordings applied |
| Third | `plan-46-lists-contracts-and-release.md` | 32 in the compiled-in lists, the contracts, the release document. **It holds the owner's runbook.** A draft, never merged by the build or the driver. **Built last, after `plan-47`** (R945) |
| Fourth | `plan-47-refusal-below-32.md` | The refusal of a job below 32, behind a setting (R250) |

**The owner's runbook has one home: `plan-46`.** This plan holds only its own owner steps and points there for the rest.

Most of area 20 is the owner's work. A builder writes code, scripts, tests and documents. Only the owner deploys, changes a setting, tags, drains, runs anything on dev or in production, or writes to an account's owner.

The build is run by factoryctl as area `20` of build `m40`, on branch `m40-area-20`, into `m40-build` (R1012: this is the area's first plan and keeps the area's own id; `plan-45` is `20b`, `plan-46` `20c` and `plan-47` `20d`). The build's runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, that runbook wins.

**Not this plan's:** any deploy, setting, tag, drain, publish or pin move on dev or in production; the bulk publish door (`plan-40`); the lists and contracts (`plan-46`); the refusal (`plan-47`); how the one account's own 31 package reaches 32: its owner imports and publishes it when its owner asks (R977, which closes R820).

**Goal:** before the switch the owner can read every account's pin in one list; at the switch each exact pin on a public package follows its package from 31 to 32; and from the same record each pin the switch wrote can be set back, a stored `latest` pin among them.

**Architecture:** one new class in shared code (it reads 31 and 32 versions, so it is not under `V32/`) behind an operator route pair, written and tested unwired, then registered in one switch task. A script drives the pair from a record kept in the operator's folder. A second script makes the thirteen public packages' 32 source from the content checkout.

**Tech Stack:** .NET 10, Azure Functions isolated worker, xUnit, NSubstitute; file-based C# scripts; python3 inside `scripts/show-active-jobs.sh`. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/09-migration-and-switch.md` §§ 2, 10.2, 11.2; `design-rulings.md` R30, R60, R161, R768, R774, R780, R810 to R815, R820, R826 to R828, R831, R832, R834, R836, R841, R861, R869, R870, R885, R893, R894, R913, R914, R916; `migration-round.md` A8, A9, A19. Also `design-rulings.md`, R969, R971, R977, R1012; `other-agent-replies-2026-12-28.md`.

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
| The in-repo 31 shape of each is `tests/Fixtures/ByteEquivalence/migrated/<name>` with `hand-edits/<name>` laid over; the 32 hand edits are `tests/Fixtures/V32HandEdits/<name>` | read; `plan-39-last-steps-and-proof.md`, its files under `tests/Fixtures/V32HandEdits/` |
| Three of the thirteen (`example-macros`, `example-macros-warnings`, `example-nested-note`) do not publish at 31; their newest public version is at 30 | read, `plan-39`, its facts table |
| A version published by the content repository carries no migration report | searched, `scripts/check-workflow-package-v31.cs`, `scripts/stamp-workflow-package.cs` |
| The jobs script names the 5 to 30 and 31 orchestrators only | read, `scripts/show-active-jobs.sh:94-95`; its test is `tests/Scripts/ShowActiveJobsTests.cs` |
| Production has 4 accounts and 3 stored pins (read 2026-12-28): `general@latest` twice, and one exact pin on an account's own package, `acct-<root>/test/general/general@v2026.12.1`. The fourth account has no pin and resolves to the default, `WorkflowPackages__Default` = `test/general@v2026.12.1`. **So no account holds a stored pin on `general` at an exact version, and none holds a stored pin on public `test/general`:** it is in use through the default alone. The read of 2026-12-24 had been taken to mean one exact pin on `test/general` and one on a copy; it was one pin, on the account's own package | the other agent's reads (`other-agent-replies-2026-12-28.md`); not checked by the planning agent |
| 31's restore script takes the operator's bearer token from the environment variable `ACCESS_TOKEN` | read, `scripts/restore-pins-v31.cs:7` |
| A 32 job is refused at its start when the host serves another model version, service edition or detector than its package pinned; `plan-40` names that test "a version for this engine" and calls the starter's own function for it on a stored `resolve.json` | read, `plan-13-catalogues-and-using.md`, D9; `plan-15`; `plan-16`; `plan-40-republish-door.md`, "A version for this engine" (R861) |
| The content repository's CI stamps a public version with its own copy of the check script and catalogues | read, `plan-39-last-steps-and-proof.md`, its readers table |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md`, `docs/customizable-workflow/package-format-v31/`.
- **The freeze:** nothing under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes (`V31FrozenTests`).
- **The builder runs nothing on dev or in production,** calls no model and no outside service, and merges, tags, releases and deploys nothing.
- **No account's own package is touched** (R30, A8). The route moves a pin only on a public package, and only between the two versions R828 names.
- **No claim and no override is set by a tool.**
- **A record that holds account ids is kept in the operator's folder, outside any git work tree,** and no account id is printed to the screen.
- **No log line of a call holds an account id,** for both functions: the function's own line and every line written by what it calls. It is `plan-40`'s sentence for its own door, taken here for the list and for the move. **An account id here is the whole id** (R973): a package's name is not one, though an account's package name is made from its id, since the name is what pins, routes, records and this door's own answer carry. The test looks for the whole id.
- **This repository is public.** No secret, no account id and no production name is written in it.
- **Fictional inputs only** in every test and fixture.
- Commits are signed by the build user's key and their subjects follow the runbook's; nothing is merged, tagged, released or deployed by the session (`plan-03`'s Global Constraints).
- **Every task ends green** (R331, R332): `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"`.
- **Every sentence here is a draft** and joins `plan-41`'s list in the task that adds it (R760).
- **Held states:** "build waits for 0.4.0" (R265); "edition held at 2025-11-30" (R227).

## The two routes (R810, R826, R831)

Both sit under the operator gate, in shared code, and answer `Cache-Control: no-store` with CORS as the drain routes do. Neither function lists `options`, as no operator route does today. Neither needs 32 to be admitted, except where said: the list, the back move and `restore_latest` must work on a host with 32 off.

**`GET Operator/PublicPins[?package=<name>…]`** changes nothing. It answers:

```json
{ "engine": "<host name>", "readAtUtc": "…", "admits32": false,
  "default": { "asSet": "general@latest", "resolved": "general@v2026.12.1", "specVersion": 31 },
  "packages": [ { "name": "general", "newestBelow32": "v2026.12.1", "oldestAt32": null, "oldestAt32Loads": null, "to32": null } ],
  "accounts": [ { "appUserId": "…", "stored": "general@latest", "kind": "latest",
                  "followsDefaultBecause": null,
                  "resolved": "general@v2026.12.1", "specVersion": 31, "registry": "public" } ] }
```

- **`accounts` lists every account,** not only those on a public package (R831). One read serves the pin record, the list of owners to tell, and the check before the last step (`plan-46`'s runbook).
- **`kind`** is one of `exact`, `latest`, `default`, `none`. `default` means a stored pin that the resolver does not use, and `followsDefaultBecause` says why: `malformed` (a name alone is one) or `foreign_package`. `none` means no stored pin.
- **`stored` is the pin as written,** white space included. `resolved` is what the resolver answers, as an exact reference, and `specVersion` is that version's.
- **`registry`** is `public` or `account`, as `WorkflowPackageBlobContainerFactory.GetContainersFor` answers for the resolved name (R774).
- **`packages`** lists each public package any account's stored or resolved pin names, the default's package, and each name given in a `package` query member, so a package no account uses can be read too (`plan-46`'s runbook reads an example package this way). For each: its newest version below 32 and its oldest at 32 (R828), either `null` when there is none; and `to32` (see below).
- **`oldestAt32Loads`** is `true` or `false` on a host that admits 32, and `null` on a host that does not admit 32 or when there is no version at 32. **It is `true` only when both hold** (R913): the version's compiled package loads as a job start would load it; and the version is for this engine, which is 32's start check on its `resolve.json`'s `requires`: every model at the version the host's setting gives, every service and detector at the version and edition the host serves. The second half is the function `plan-40` already calls on a stored `resolve.json` (R861), which is the job starter's own; this plan consumes it and writes no second check. A missing setting on the host makes the answer `false`, as it would refuse the job. Nothing else in the list loads a package. **This is the switch's proof that a version the content repository's CI published can start a job.** It is read for each package as its own tag lands: for the eleven examples before the second drain, for `test/general` inside it, and for `general` only after `general`'s own tag, inside the drain and before Resume (`plan-46`, runbook steps 19, 22 and 23). So for `general` it is a proof made before any job runs, not before the tag.
- **`to32` is the route's 32 version for the package** (R947, which changes R828 on this point): **the oldest version at 32 for which `oldestAt32Loads`'s two tests hold.** It is `oldestAt32` when that one loads, a newer one when the first did not and a mended version was tagged (R832), and `null` when none passes, when there is none at 32, or on a host that does not admit 32. To find it the list tries the package's versions at 32 from the oldest on and stops at the first that passes; with the first one sound, that is the one load `oldestAt32Loads` already makes.
- **`default.asSet`** is the setting as written, `null` when it is unset; the resolver then falls back to `general@latest`, and `resolved` shows what that names.
- **The list is read without the resolver's log lines.** `ResolvePinAsync` logs the account id and the pin for a malformed or foreign pin. The list uses the read beside it that `plan-40` built, `DescribePinAsync`, which answers the stored pin, its kind, the reason it follows the default and the resolved reference, and logs nothing. `ResolvePinAsync` keeps its behaviour and its log lines.
- **An operator sees account ids here,** as pin health already shows them (`Workflow/PinHealth.cs`).

**`POST Operator/PublicPins`** takes `{ "direction", "write", "moves": [ { "appUserId", "expected", "to" } ] }` and nothing else (R826). `direction` is `forward`, `back` or `restore_latest`. It publishes nothing. For each entry, in order:

1. **The stored pin is read with its tag.** It must equal `expected`, compared as parsed references, so stray white space does not hide a match. Otherwise the entry is `left`, with the pin as found.
2. **The pair must be the package's own** (R828, R947): the name is public; `from` is that package's newest version below 32; **for `forward`, `to32` is the list's `to32`,** the oldest version at 32 that loads and passes the start check (R913, R947), and with none the move is refused. `back` and `restore_latest` do not ask that (R870): a host with 32 off cannot load a 32 version, and they write only the 31 pin or `latest`. **For `back`, `expected` may name any version at 32 of that same package:** on a host with 32 off the route cannot tell which 32 version passed the check, and the script sends a `back` entry only for a pin its own record shows it wrote (R812). That reading of R870 beside R947 is this plan's own, named for the owner. The pair each direction allows:

   | Direction | `expected` | `to` |
   |---|---|---|
   | `forward` | `name@from` | `name@to32` |
   | `back` | `name@<a version at 32>` | `name@from` |
   | `back` | `name@latest` | `name@from` |
   | `restore_latest` | `name@from` | `name@latest` |

   Any other pair is `refused`, with a sentence. A package with no version below 32, or none at 32, has no pair; one with versions at 32 of which none passes the check has no `forward` pair.
3. **`forward` is refused on a host that does not admit 32.** `back` and `restore_latest` are not.
4. **With `write` true the pin is written only if its tag is unchanged** (`SaveIfUnchangedAsync`). A lost race is `left`, with the pin found after it.
5. **Each entry is answered** `{ appUserId, found, outcome }`, where `outcome` is `moved`, `would_move`, `left` or `refused`.

- **A pin on an older version of a public package has no pair.** The list shows it, and it is left for the owner.
- **A stored `latest` pin gets no forward write.** It follows the registry's pointer by itself.
- **The operator's own pin is moved like any other exact pin** (R834).
- **An account's own package is always `refused`.** What counts as an account's own is the registry's answer. The third package in use is one (the reply of 2026-12-28; R977): its full name starts with `acct-` and it is held in an account's registry. The route moves no pin on it, and it reaches 32 by its owner's import and publish.
- **The three example packages with no 31 version have a pair by the same rule** (R828): `from` is each one's newest version below 32, which is its 30 version, and `newestBelow32` shows it. On `latest` they go from 30 to 32 with the tag; no account uses them by the other agent's read. (This line said "have no pair" until the fourth read, against rule 2 above.)
- **The route holds R828's guard; the script holds R812's.** The route cannot know what the switch wrote. The script sends a `back` entry only for a row of its own record.
- **The walk over accounts is this plan's own,** in shared code: `IAccountStore.ListAsync`, as pin health uses it. It does not use `plan-40`'s door, which sits under `V32/` behind admission and lists only packages at 32. **The two doors do different things and neither replaces the other:** `plan-40`'s publishes a new version of an account's own package and, since R894, says for each listed version whether it is for this engine, answering `nothing to do` for a public version that is its package's latest and is for this engine; this route publishes nothing and moves pins on public packages only. They share one thing, the start check's function (R861, R893, R913).

## The script and its record (R161, R811, R812)

`ACCESS_TOKEN=<an operator account's bearer token> scripts/switch-pins-v32.cs <operator folder> --engine <address> [--package <name>] [--list] [--write] [--back | --restore-latest] [--skip <row>…]`. The token is read from the environment, as `scripts/restore-pins-v31.cs` reads it, and is never printed or written to a file.

- **It refuses a folder inside a git work tree,** and prints counts and package names only, never an account id.
- **`pins-before-switch.json` is written by the first run that is not a `--list` run, and never overwritten.** It holds the engine's address, the time, and the whole list, each account's `kind` among it. **Every run reads the list again. The accounts and their pins as found come from the record; each package's `from` and `to32` come from the list read in that run, never from the record.** The record is made before `test/general` and `general` have a 32 version (`plan-46`'s runbook, the step "The pin record"), so it holds `to32: null` for both, and a forward run that took the pair from it would report `no pair yet` at the two steps that matter and move nothing. A run against another engine is refused. A new attempt at the switch, after one was abandoned, needs a new folder; the abandoned folder is kept, since it holds the only record of the pins that attempt moved, and `--back` for them is run from it.
- **`--list` reads the list and changes no file but `pins-read-<time>.json`,** which it writes in the folder: the whole list as it is now. **It never writes `pins-before-switch.json`, and it works in a folder that holds no record** (`plan-46`'s runbook reads the list at four steps before the record is made). A folder that holds only read files is still a folder with no record: the first run without `--list` writes the record there. It prints, for each package, the two versions of its pair and whether the 32 one loads, and counts by kind and by resolved spec version. `plan-46`'s runbook uses it to see a tag land and to make the list of owners to tell. A run with no `--write`, `--back` or `--restore-latest` in a folder that already holds a record is a preview of the forward move and writes nothing.
- **A list that has changed since the record does not stop a run** (R869). The script goes on row by row. A row whose stored pin is no longer the one the record holds is sent as recorded, the route leaves it (its compare-and-swap, R826), and the script reports it with the pin found. An account that is in the list and not in the record is sent nothing and is reported as `not in the record`. The counts of both are printed, and the exit code is 1.
- **Before a package's 32 version exists, a preview finds no pair for it.** That is reported as `no pair yet`, and it is not a failure: the first run, which only makes the record, exits 0 with it.
- **`pins-moves.jsonl` gets one line of intent before each POST** (the account, the pin expected, the pin to write) and one line of outcome after it. After a lost answer a rerun reads its own intent: a pin found at the target with an intent and no outcome is recorded as `moved, answer lost`. **A window is left open and said:** if the script's write failed and the account's owner wrote the same target pin before the rerun, that pin is taken for the script's own, and `--back` would set it back. The route cannot tell the two apart. The switch runs inside a drain and takes minutes, and the record marks such a row, so the owner can leave it out of a back run with `--skip <row>`.
- **Forward** sends each exact pin the record holds on `name@from`, to `to32` of the list read in that run. A row whose `kind` is `latest` is sent nothing. **A row that `pins-moves.jsonl` already holds as `moved` is not sent again:** it is counted as `already moved` and does not make the exit code 1.
- **`--back`** sends an entry only for a row of the record: a pin the script moved, back to `name@from` (`from` as the list read in that run gives it); and **each row whose `kind` in the record is `latest`,** from `name@latest` to `name@from` (R811). **It takes the `latest` rows from the record's own `kind`, and from nothing a forward run wrote,** so it works when no forward run was made: production's two accounts on `general@latest` are the case, with no exact pin on `general` to move. A pin that is no longer what the switch wrote or left is `left` by the route, and reported (R812).
- **`--restore-latest`** sends, for each `latest` row of the record that `pins-moves.jsonl` shows `--back` wrote, `name@from` back to `name@latest`.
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
| D4 | A 32 version is a package's own by the registry alone: the newest below 32 to the oldest at 32 that loads and passes the start check | R828, as R947 changes it |
| D5 | A stored `latest` pin is recorded by its `kind`, written as the exact 31 version on going back whether or not a forward run was made, and can be restored to `latest` | R811; the third read, finding 3 |
| D6 | A pin is set back only when it is exactly what the switch wrote; the script holds this from its record | R812 |
| D7 | The operator's pin is moved by the route | R834 |
| D8 | The public packages' 32 source is made from the content checkout at each package's tag, and the script stops on a difference from the in-repo source | R814; A8 |
| D9 | The builder opens the content pull request as a draft, never merged or tagged; the owner names each 32 version | R814 |
| D10 | After the first public tag going back is by pins only | R832 |
| D11 | A list that has changed does not stop the script: it goes on row by row and reports each pin it left | R869 |
| D12 | `back` and `restore_latest` do not need the 32 version to load | R870 |
| D13 | The list reads pins through `plan-40`'s read beside the resolver, `DescribePinAsync`, which logs nothing, and walks accounts itself | the second read, finding 8; area 18's reader, finding 8 |
| D14 | `oldestAt32Loads` is the compiled package's load and 32's start check together, through the function `plan-40` calls | R913, R861 |
| D15 | `--list` never writes the record and needs none | the third read, finding 5 |
| D16 | For every one of the thirteen the script migrates from the in-repo 31 form; it never runs the 30 to 31 migration | the third read, finding 14; `plan-39` |
| D17 | The list gives `to32` beside `oldestAt32` and `oldestAt32Loads`; `forward` moves to `to32`; `back` accepts any version at 32 of the same package as the pin expected (R969) | R947; R870; R969; the fourth read, finding 6 |
| D18 | No log line of a call of either function holds an account id | `plan-40`'s rule for its door, taken here; the fourth read |
| D19 | **The owner opens the draft pull request in `consultologist-workflows`** (R971). The builder hands its content over, as Task 3 leaves it, and pushes nothing to that repository; the build's runbook has no row for it | R971; R944 covers `plan-46`'s area only; the fourth read, finding 1 |

## Owner actions (not tasks)

The runbook is in `plan-46`. This plan's own:

1. ~~**Before Task 1 starts:** forward `message-switch-facts.md` and give the builder the reply.~~ **Done 2026-12-28:** the reply is `other-agent-replies-2026-12-28.md`, in the planning folder, and Task 1 no longer waits on it (R977).
2. **In the content pull request:** name each package's 32 version; merge it and tag as `plan-46`'s runbook orders (R914, R948): merged at step 18; the eleven examples tagged at step 19, before the second drain; `test/general` at step 22 and `general` at step 23, inside it.
3. **The owner opens the draft pull request in `consultologist-workflows`** (R971; D19), from what Task 3 hands over: the thirteen packages at 32 as a folder in the engine's pull request, with the script that made them. The build's runbook names three other repositories a session may push to, and `consultologist-workflows` is not one.

## Review Focus

1. **A pin moved that should not be** → `APinThatIsNotTheOneExpected_IsLeft_AndReported`, `APinChangedBetweenReadAndWrite_IsLeft`, `APairThatIsNotThePackagesOwn_IsRefused`, `AnAccountsOwnPackage_IsRefused`, `APinOnAnOlderVersion_HasNoPair`, `AForwardMove_OfALatestPin_IsRefused` (Task 1).
2. **Going back that does not go back, or goes too far** → `Back_SendsOnlyRowsOfItsOwnRecord`, `Back_WritesALatestPin_AsTheExact31Version`, `Back_WithNoForwardRun_StillWritesEachRecordedLatestPin`, `RestoreLatest_WritesOnlyRowsThatWereLatest`, `APinItsOwnerChangedSince_IsLeft` (Tasks 1 and 2).
3. **A caller who is not an operator** → `WithNoAccount_401`, `AnAccountNotListed_403_AndNothingIsRead`, for both functions (Task 1).
4. **A record that misleads** → `TheBeforeFile_IsNeverOverwritten`, `ARecordForAnotherEngine_IsRefused`, `AForwardRun_TakesThePairFromTheListReadNow_NotFromTheRecord`, `APinChangedSinceTheRecord_IsLeftAndReported_AndTheRunGoesOn`, `AnAccountNotInTheRecord_IsSentNothing_AndReported`, `ARerunAfterItsOwnMoves_IsNotStoppedByThem`, `ARerunAfterItsOwnMoves_SendsThemNothing_AndExitsZero`, `List_InAFolderWithNoRecord_WritesNoRecord`, `TheFirstRunWithoutList_InAFolderOfReadFilesOnly_WritesTheRecord`, `AfterALostAnswer_ARerunReadsItsOwnIntent`, `NoAccountId_IsPrinted` (Task 2).
5. **The public packages' 32 source drifting from the content repository** → `AContentCheckoutThatDiffers_StopsTheScript_NamingTheFile`, `AMissingTag_StopsTheScript` (Task 3).
6. **A public version that loads and cannot start a job** → `OldestAt32Loads_IsFalse_WhenTheStartCheckRefusesTheVersion`, `OldestAt32Loads_IsFalse_WhenAHostSettingItNeedsIsMissing`, `Forward_ToAVersionTheStartCheckRefuses_IsRefused` (Task 1).
7. **A package whose first 32 version is faulty, stuck for ever** (R947) → `To32_IsTheOldestAt32ThatPasses_WhenTheOldestDoesNot`, `To32_IsNull_WhenNoVersionAt32Passes_AndForwardIsRefused`, `Forward_MovesToTo32_NotToTheOldestAt32`, `Back_FromTheMendedVersion_IsAllowed_OnAHostThatDoesNotAdmit32` (Task 1).
8. **An account id in a log line** → `TheList_OverAMalformedAndAForeignPin_WritesNoLogLine`, and `TheMove_WritesNoLogLineThatHoldsAnAccountId`, each on the real classes with a capturing logger (Task 1).

---

### Task 1: The list and the move, unwired

**No longer blocked on the reply to `message-switch-facts.md`** (answered 2026-12-28; R977). `AnAccountsOwnPackage_IsRefused` builds a package whose name starts with `acct-`, held in an account's registry with its ownership row, as production's third package is.

**Files:**
- Create: `src/Consultologist.Api/Workflow/PublicPins.cs` (the logic), `src/Consultologist.Api/Jobs/OperatorPublicPins.cs` (two methods, no `[Function]` attribute yet: the gate, the body, `FunctionCors`, `Cache-Control: no-store`)
- Submodule, pushed and not pinned: `external/consultologist-package-format` on `m40-build`: `v32/sentences.json` (sentences 1 to 3). Until Task 2 pins that commit, this task's code and tests read the three sentences from a test copy, as `plan-47` does for its own; no path a host serves reads them, since the functions are not registered yet
- Modify: `docs/customizable-workflow/package-format-v32/sentence-review.md` and its index (`plan-41`)
- Test: `tests/V32Engine/PublicPinsTests.cs`, `tests/V32Engine/OperatorPublicPinsTests.cs`

**Interfaces:**
- Consumes: `AdminDrain.OperatorRefusalAsync`; `IAccountStore.ListAsync`; `IAccountSettingsStore.GetVersionedAsync` and `SaveIfUnchangedAsync`; `WorkflowPackageOwnership.CanAccessAsync`; `WorkflowPackageRef.TryParse`; `WorkflowPackageBlobContainerFactory.GetContainersFor` and `GetPublicContainer`; `WorkflowPackageManifestJson.TryReadSpecVersion`; `SpecVersionAdmission.Admits`; 32's compiled package store, `V32.ICompiledPackageStore` (`plan-01`), which loads a 32 version's `resolve.json` "as a job start would"; `plan-40`'s shared delegate `StartCheckOnResolve` (`delegate Task<string?> StartCheckOnResolve(JsonObject resolveJson, CancellationToken ct)` in `Workflow/StartCheckOnResolve.cs`: the refusal's sentence when 32's start check refuses that compiled package on this host, `null` when it passes; registered only on a host that admits 32), which is "a version for this engine" (R861); and `plan-40`'s read in `WorkflowPackagePinResolver.cs`, `DescribePinAsync(string appUserId, CancellationToken) : Task<PinDescription>` with `PinDescription(string? Stored, string Kind, string? FollowsDefaultBecause, WorkflowPackageRef Resolved)`, which logs nothing.
- Produces: `PublicPins.ListAsync(IReadOnlyList<string> packages, CancellationToken) : Task<JsonObject>` (`packages` holds the names of the `package` query members, empty when there is none); `PublicPins` is shared code and works with 32 off, so it takes both `plan-40`'s `StartCheckOnResolve` and 32's compiled package store as optional dependencies, each absent on a host with 32 off, and with either absent `oldestAt32Loads` and `to32` are `null`; `PublicPins.MoveAsync(PublicPinsRequest request, CancellationToken) : Task<JsonObject>`; `PublicPinsRequest(string Direction, bool Write, IReadOnlyList<PublicPinMove> Moves)`; `PublicPinMove(string AppUserId, string Expected, string To)`; `PublicPackageVersions.ListAsync(string name, CancellationToken) : Task<IReadOnlyList<(string Version, int SpecVersion)>>`, a lister over the public container. **No version lister was found in today's code by search;** the builder reads how the registry sweep lists the public container and builds this one beside it, and blocks if the registry cannot be listed by name.

- [ ] **Step 1:** Tests on substitutes (construct first, override after, as `AGENTS.md` says): Review Focus 1 and 3, and the route's half of 2; `TheList_HoldsEveryAccount_WithStoredKindAndResolved`; `ANameAlone_IsKindDefault_Malformed`; `AForeignPackagePin_IsKindDefault_ForeignPackage`; `AStoredPinWithWhiteSpace_MatchesItsParsedForm`; `TheList_WorksOnAHostThatDoesNotAdmit32`; `Back_WorksOnAHostThatDoesNotAdmit32`; `Forward_OnAHostThatDoesNotAdmit32_IsRefused`; `WithoutWrite_NothingIsWritten`; `ABodyWithAnotherMember_Is400`; `TheDoorsOwnAnswers_AreNoStore_AndCarryCors`; `Back_DoesNotLoadThe32Version` and `Forward_ToAVersionThatDoesNotLoad_IsRefused` (R870); `APackageNamedInTheQuery_IsListed_ThoughNoAccountUsesIt`; `OldestAt32Loads_IsNull_OnAHostThatDoesNotAdmit32`; Review Focus 6, 7 and 8; `ThePackagesAt30_HaveAPairFromTheir30Version`; `AnUnsetDefault_IsShownAsNull_AndResolvesToTheFallback`; `DescribePin_AnswersTheKindAndTheReason_ForEachOfTheSixKindsOfStoredPin`; **`TheList_OverAMalformedAndAForeignPin_WritesNoLogLine`, run on the real resolver class with a capturing logger, not on a substitute** (on a substitute it could not fail); `ResolvePin_StillLogsAsToday` (a guard).
- [ ] **Step 2:** Implement, unwired. Run; full suite. Commit.

### Task 2: The script and its record, then the switch

**Files:**
- Create: `scripts/switch-pins-v32.cs`, `src/Consultologist.PackageFormat/SwitchPinsScript.cs` (its logic, testable without a host)
- Modify: `OperatorPublicPins.cs` (the two `[Function]` attributes, `OperatorPublicPinsList` with `get`, `OperatorPublicPins` with `post`; no `options`), `src/Consultologist.Api/ApiServices.cs` (registered on every host), `tests/FunctionRegistrationTests.cs`; the package-format submodule (sentences 4 to 6), then pinned; `sentence-review.md`
- Test: `tests/V32Publish/SwitchPinsScriptTests.cs`

- [ ] **Step 1:** Tests: Review Focus 4 and the script's half of 2 (**`AForwardRun_TakesThePairFromTheListReadNow_NotFromTheRecord`:** a record whose package holds `to32: null`, and a list read in the run that gives it a `to32`; the forward run sends each recorded exact pin on `name@from` to that `to32`, and reports no `no pair yet`); `AFolderInsideAGitWorkTree_IsRefused`; `AForwardRun_SendsExactPins_AndRecordsLatestOnes`; `List_WritesOnlyItsOwnReadFile`; `TheToken_IsReadFromTheEnvironment_AndNeverWritten`; `APreviewBeforeAnyTag_ReportsNoPairYet_AndExitsZero`; `Skip_LeavesARowOutOfABackRun`; `OneIntentLine_IsWrittenBeforeEachPost`; exit codes 0, 1, 2; `EveryFunctionName_IsRegisteredOnce` gains the two names; `NoHttpRoute_BeginsWithAReservedSegment` stays green.
- [ ] **Step 2:** Implement; wire the two functions. Run; full suite. Commit.

### Task 3: The public packages' source at 32

**Files:**
- Create: `scripts/migrate-public-packages-v32.cs`, `src/Consultologist.PackageFormat/PublicPackagesScript.cs`
- Test: `tests/V32Migration/PublicPackagesAt32Tests.cs`

`migrate-public-packages-v32.cs <content checkout> <versions file> <out folder>` does this for each of the thirteen packages.

**The versions file** is JSON, one entry for each of the thirteen names and no other member: `{ "<name>": { "fromTag": "<the tag of the version in use>", "version32": "<the 32 version>" } }`. The member is `version32`, the number the owner names; it is not the route's `to32`, which is the oldest 32 version that passes the check. A name missing, a name that is not one of the thirteen, or an empty value stops the script before it reads anything. The builder writes the file with proposed `version32` values; the owner names them in the content pull request (R841).


1. **It reads the package from the content checkout at the tag the versions file names** (`git show <tag>:packages/<name>/…`), and stops when the tag is not there.
2. **It compares that source with the in-repo source of the same version,** file by file, apart from the manifest's `version`. For the ten whose tag is at 31 the in-repo source is `migrated/<name>` with `hand-edits/<name>` laid over, by the rule 31's test helper `MigrationFixture.Edited` follows (`tests/V31Migration/MigrationFixture.cs`). That helper is test code in a folder `plan-01` does not copy, so the script has an overlay of its own in `PublicPackagesScript`, and one test holds it equal to the helper's result on every fixture. For the three whose tag is at 30 it is `vendored/<name>`, the 30 source that the in-repo 31 form was migrated from. **These are not package files and are left out of the comparison:** `migrated/<name>/notices.json`; `hand-edits/<name>/README.md`, `options.json` and `keys.json`; and each `<path>.deleted` file, which removes `<path>` and is not itself compared. **On any other difference it stops and names the file.** It never skips.
3. **It runs `WorkflowPackageMigration31To32.Migrate` on the in-repo 31 form,** for all thirteen: `migrated/<name>` with `hand-edits/<name>` laid over, by step 2's overlay. It lays `tests/Fixtures/V32HandEdits/<name>` over the result, formats it (`plan-21`), sets the manifest's `version` from the versions file's `version32`, and runs the check of `scripts/check-workflow-package-v32.cs`. **It never runs the 30 to 31 migration** (D16): for the three at 30, step 2 has shown that the content checkout holds the 30 source the in-repo 31 form was made from, and their open hand edits at 31 are closed by `plan-39`'s step 62, whose result is in `V32HandEdits/<name>`. A package with an open hand edit stops the script.

- [ ] **Step 1:** Tests: Review Focus 5, on a throwaway git repository the test makes in a temporary folder **from the in-repo source as `MigrationFixture.Edited` builds it**, so the files that are not package files are present on one side and the test would fail if they were compared; `AVersionsFileMissingAName_StopsTheScript_BeforeAnyRead`; `APackageWithAnOpenHandEdit_StopsTheScript`; `TheScriptsOverlay_EqualsTheTestHelpers_OnEveryFixture`; `EachPublicPackage_FromTheInRepoSource_EqualsItsFixtureAt32` over the thirteen, **a guard that the pipeline is the one `plan-39` proved, not a test of drift**. **"Its fixture at 32" is what `plan-39`'s proof builds for that name:** `Raised.From31(<name>)` with `tests/Fixtures/V32HandEdits/<name>` laid over and formatted, before any version is set.
- [ ] **Step 2:** Implement. Run; full suite. Commit.

**The content pull request (R814).** With the script's output **the owner opens a draft pull request in `consultologist-workflows`** (R971), on a branch of its own; the builder hands the content over in the engine's pull request and pushes nothing there. It holds the thirteen packages at 32; the CI's move to `scripts/check-workflow-package-v32.cs`; the repository's README; and a note of the app's Help page and the spec's own examples, which `plan-39`'s readers table lists for the content release. The version numbers in it are the builder's proposals; the owner names each. It is never merged or tagged by the build. **Whether a build session may open it is Owner action 3** (D19): where the build runbook the session is handed does not allow a pull request in `consultologist-workflows`, the builder attaches the script's output and the pull request's text to this plan's own pull request and opens nothing there. **The owner merges it before the second drain, having confirmed that the merge publishes nothing, and tags on the merged `main`** (R914, R948; `plan-46`, runbook steps 18 and 19). The pull request says, at its top, what that repository's CI does on a merge as far as the builder could read it there, so the owner can confirm it.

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
- ~~How the third package in use is stored.~~ **Given 2026-12-28:** an account's registry, a name that starts with `acct-` (R977).
- How the public container is listed by package name: no lister was found by search (Task 1 blocks if there is none to build on).
- Whether loading a version "as a job start would" can be asked of the store without starting anything, and whether `plan-40`'s delegate `StartCheckOnResolve` answers for a stored `resolve.json` alone. **If either cannot, Task 1 is a block:** `oldestAt32Loads` is the switch's only proof before the last point of return (R913), so it is not built weaker.
- What `consultologist-workflows`' CI does on a merge to its `main` (the owner confirms that it publishes nothing, `plan-46`, runbook step 18).
- How `consultologist-workflows` and its CI are laid out; that repository is not on the planning machine. If its tags are not of the form `vendored/index.json` shows (`<name>-<version>`), Task 3 is a **block**.
- Where `PublicPackagesScript` can sit. Task 3 places it in `Consultologist.PackageFormat`, which has no Azure or engine dependency (`AGENTS.md`), and it must run the check of `scripts/check-workflow-package-v32.cs`; 31's check script builds against the Api project. **If 32's check needs the Api, the class sits where that check's logic sits,** and the builder says which in the pull request.
- Whether `V32.ICompiledPackageStore` is the name `plan-01`'s copy gives the store, and that shared code can hold it as an optional dependency.
- Whether the settings store's conditional write holds under two writers; read as 31 documents it, not run.
- How long the list takes over every account against the host's request limit.
- ~~The branch name against factoryctl.~~ **Answered (R1012):** the area's first plan keeps the area's id, `20`, and its branch is `m40-area-20` (read by the fifth read's readers, factoryctl's `04-commands.md` and `05-configuration.md`).

## Names this plan invents

`Operator/PublicPins`, `OperatorPublicPins`, `OperatorPublicPinsList`, `PublicPins`, `PublicPinsRequest`, `PublicPinMove`, the answers' members and the words `forward`, `back`, `restore_latest`, `moved`, `would_move`, `left`, `refused`, `malformed`, `foreign_package`; `switch-pins-v32.cs`, `SwitchPinsScript`, `--package`, `--back`, `--restore-latest`, `pins-before-switch.json`, `pins-moves.jsonl`, `pins-read-<time>.json`, `--list`, `--skip`, `PublicPackageVersions`, `oldestAt32Loads`, `to32`, the `package` query member, the outcome words `not in the record`, `no pair yet`, `already moved` and `moved, answer lost`; the environment variable `ACCESS_TOKEN`, as 31's script names it; `migrate-public-packages-v32.cs`, `PublicPackagesScript`, the versions file and its members `fromTag` and `version32`; six draft sentences; every test name. The area id `20` and the branch `m40-area-20` are R1012's.

## Revisions

| Source | What changed from the first draft |
|---|---|
| R810 | The route pair stated as an exception to A9; "no new operator door" removed |
| R811 | A back write for a stored `latest` pin, `wasLatest` in the record (**replaced after the third read by the record's own `kind`**), and `restore_latest` |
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
| The check, finding 13 | The record names its engine and time; intent before each call; a write run refused when the list has changed (**withdrawn by R869, three rows below**); no account id printed; `no-store`, CORS and the `options` rule; Task 1 blocked on the reply |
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

## Revisions (2026-12-27, after the third independent read)

| Source | Change |
|---|---|
| Finding 2; R913 | `oldestAt32Loads` is defined: the compiled package's load and 32's start check on the version's `requires`, through the function `plan-40` calls (R861). `forward` asks the same. Three tests, Review Focus 6, a fact row, D14, the shared delegate `StartCheckOnResolve`, and a block if the check cannot be called |
| Finding 3 | `--back` takes the `latest` rows from the record's own `kind`, so it works when no forward run was made; the member `wasLatest` is gone; one test; D5 reworded |
| Finding 4; R914, R916 | The content pull request is merged by the owner before the second drain and tagged on the merged `main`, examples first; the abandoned folder is kept, and why |
| Finding 5 | `--list` never writes the record and works without one; two tests; D15 |
| Finding 14 | `ListAsync` takes the package names; Task 1 reads its three sentences from a test copy until Task 2 pins them; the three packages at 30 are migrated from the in-repo 31 form, never by the 30 to 31 migration (D16); a row already moved is not sent again and does not make the exit code 1; the token comes from `ACCESS_TOKEN` |
| Finding 18 | The stale Revisions row on a refused write run is marked withdrawn |
| `plan-40` after R893 and R894 | The relation of the two doors is stated, and what they share |
| The cross-plan pass after the third read | `DescribePinAsync`, `PinDescription` and the delegate `StartCheckOnResolve` are consumed from `plan-40`, which is built first and produces them; this plan produces none of the three |

## Revisions (2026-12-28, after the fourth independent read)

| Source | Change |
|---|---|
| Finding 6; R947 | The list gives `to32`, the oldest version at 32 that loads and passes the start check; `forward` moves to it and is refused with none; `back` accepts any version at 32 of the same package, since a host with 32 off cannot make the check (ruled since, R969). `oldestAt32Loads` is said to be a proof made for each package as its own tag lands, and for `general` after its tag and before Resume. D4, D17, Review Focus 7 |
| Finding 10 | 32's compiled package store is named among what Task 1 consumes, optional as the delegate is |
| Finding 11 | The three packages at 30 have a pair from their 30 version, by rule 2; the line that said "no pair" is corrected, with a test |
| Finding 12 | The script has its own overlay, held to 31's test helper by a test; "its fixture at 32" is defined; where the script's class can sit is listed as not verified |
| Finding 13; R948 | Owner action 2 and Task 3 follow the runbook's new order: the eleven examples before the second drain |
| Finding 1; R944 | R944's row is for `plan-46`'s area. The draft pull request in `consultologist-workflows` is Owner action 3 and D19; Task 3 says what the builder does when it may not open it |
| The reader's note on the move | Both functions take `plan-40`'s rule that no log line of a call holds an account id, with one test on the move. D18, Review Focus 8 |
| Finding 14 | The citation of `plan-39` is by what it names, not by line |
| `plan-46`'s runbook, now thirty-six steps | The steps this plan cites are 18 (the content merge), 19 (the eleven examples), 22 (`test/general`) and 23 (`general`), where it said 17, 20, 21 and 22 |
| R945 | `plan-46` is built last, after `plan-47`; the table of the four plans says so |
| R969, R971 | Going back accepts any 32 version of the same package: ruled (D17). The owner opens the content repository's draft pull request and the builder hands its content over; D19, Owner action 3, *The content pull request*; the *Not verified* line is gone |
| R973 | The log-line rule means the whole account id; a package's name is not one |
| The other agent's replies (2026-12-28); R977 | The stored pins and the default are as read on 2026-12-28: no account holds a stored pin on public `test/general`, which is in use through the default; the third package is an account's own. Task 1 no longer waits on the reply; R780 and R820 are closed |

## Revisions (2027-01-02, the fifth read)

| Source | Change |
|---|---|
| The fifth read, finding 1 | Every run reads the list again: the accounts and their pins come from the record, each package's `from` and `to32` from the list read in that run. One test, `AForwardRun_TakesThePairFromTheListReadNow_NotFromTheRecord` (Task 2, *Review Focus* 4) |
| The fifth read, finding 2 | The versions file's member is `version32`, so that `to32` names one thing, the route's member |
| R1012 | The area id is `20`, the area's own: this is its first plan. The two "not checked against factoryctl" notes are answered |
| The fifth read's brief, on commits | The plan's own commit-subject form is replaced by `plan-03`'s wording and the runbook's subjects |
