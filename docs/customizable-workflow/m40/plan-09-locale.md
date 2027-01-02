# specVersion 32 locale Implementation Plan (Milestone 40, area 06)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-25 in planning. It is not approved.** A first draft was read by an independent reviewer, who ran a script under three machine settings; its fourteen findings are applied, and the owner's rulings R424 to R443 are in place of the draft's open points. The section *Revisions* at the end lists what changed.

## Context

Areas 00 to 05 made specVersion 32 a renamed, `\r\n` copy of 31 that takes files, converts them, and records each extraction at storage 13. This plan is the last of slice 1 (`design-rulings.md`, R210; `milestone-size.md`, area 06, "small"). It adds the locale: a closed choice, `en-CA` or `fr-CA`, that a template's date formatting follows (`input-kinds.md`, § The locale; R55).

At 31 everything renders in the invariant culture (31 part 05 § 2.4; `V31/Templates/BodyComposer.cs:457`; `V31/LockCompiler.cs:22`). The template dialect has seven built-ins, and one of them formats: `date.to_string` (`V31/Templates/DialectRules.cs:43-46`; `TemplateValues.cs:164-176`). Its pattern must be a string literal (`DialectRules.cs:163-167`), so publish can read every pattern. No built-in formats a number. So at 32 the locale reaches one built-in, and nothing is built for numbers (R429).

The build is run by factoryctl as area 06 of build `m40`, on branch `m40-area-06`, into `m40-build`, in one pull request. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

| Area | Holds | Plan |
|---|---|---|
| 00 to 05 | the scaffold, renames, line endings, file inputs, the converter, extraction rows, `entry` and the doors | `plan-01` to `plan-08` |
| **06** | **the locale** | **this plan** |
| 06b, 06c, 06d | transcripts, the spreadsheet door, images (R361, R372; ids by R1012) | `plan-10` to `plan-12` |

**Goal:** a 32 package says its locale or leaves it to the account; a run knows its locale; `date.to_string` writes month names, day names and the locale's date and time forms from data pinned in the contract; the result does not depend on the machine's culture, its ICU or its time zone; and the 25 fixtures, raised to 32, render the same bytes as before. A 31 package whose pattern would print differently under `en-CA` is reported by the rewriter (R440).

**Architecture:** only `V32` code changes, with three additions to shared code: the account setting's key, its check, and two files embedded in the format library's project. The locale's data is two small files in the contract, `v32/locales/en-CA.json` and `fr-CA.json` (R424). One new class, `V32/Locales.cs`, builds a culture from a file by cloning the invariant culture and setting the file's members; it never asks the host's ICU. **The template context stays invariant.** The run's culture is passed to the date formatter alone (`TemplateValues.cs:176`), because Scriban's own writing of a number under a real `fr-CA` context gives `3,5` (run by the reviewer), and 31 is safe only because every write goes through `TemplateValues.Written` (`BodyComposer.cs:563-599`). Every rule operation, comparison and hash stays invariant. The work is done in two moves so that every task ends green (R331, R332): the contract, the class, the rewriter's steps and the account setting are written and tested but not called; then one task makes `locale` required in the manifest and in every test, wires the run's locale, and regenerates the snapshots and goldens.

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright. Scriban 7.2.5, already in `Directory.Packages.props` (its `DateTimeFunctions.ToString(date, pattern, culture)` does the formatting, as at 31). No new package.

**Spec:** `input-kinds.md`, § The locale; `design-32/01-files-and-members.md` § 4 and § 14.3; `02-formats-and-inputs.md` § 2.9; `03-rule-language.md` § 3.1 and § 8; `06-templates-and-macros.md` § 2.6; `08-record-and-patient-data.md` § 3.1 and § 12; `09-migration-and-switch.md` § 4.1 (step 5) and § 4.10 (step 60a); `design-rulings.md`, R55 and the note on it under R64, R148, R153, R165, R200, R210, R229, R245, R277, R331, R332, R424 to R443 and R1091; `open-decisions-proposals.md`, E2; `migration-round.md`, A11.

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes; `tests/V31FrozenTests.cs` holds it. No file under `external/…/v31/` changes.
- **Shared code keeps 31's behaviour.** Three shared files gain an addition: `src/Consultologist.Api/Auth/AccountModels.cs` (a key and its two values), `src/Consultologist.Api/Account.cs` (its check, beside the time zone's at `:525-531`), and `src/Consultologist.PackageFormat/Consultologist.PackageFormat.csproj` (two embedded files). A test pins that a job below 32 never reads the new setting.
- **32 stays a preview**, admitted only through `WorkflowPackages__PreviewSpecVersions`.
- **The locale covers date formatting only** (`input-kinds.md`, § The locale; R429). Comparisons, `matches`, `lower`, `cat`, `has_word`, case mapping (R426), every sentence the engine writes, and every number written by a template stay invariant (R55; part 03 § 8).
- **No silent default.** A run that needs a locale and has none is refused at its start. No code falls back to `en-CA`, to the invariant culture or to the process's culture.
- **32's formatting never reads the host.** Not its culture, not its ICU data (R424), not its time zone (R441). The process's culture is empty on the planning machine (`LANG=C.UTF-8`) and is not set by the application. Tests run the whole table of pattern letters in a second process under other settings.
- **What the locale reaches, stated exactly.** It reaches a model: all three fixture date calls stand in agent prompts (for example `migrated/example-conditional-documents/nodes/sections_consult_note_section/consult_note_section.md:1,6`). Where a manifest leaves the locale open, a prompt's text, its hash and its node's hash follow the account's locale. `effectiveInputHash` covers inputs only (`Api/V31/V31JobStarter.cs:401`) and does not hold the locale. The SNOMED lookup stays English (R229), and the converter is given no locale.
- **Storage stays 13** as area 05 left it. This plan adds one string member to `runFacts` (R165, R430).
- **Fictional inputs only.** Commits are signed by the build user's key; nothing is merged, tagged, released or deployed by the session.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.

## What the locale is, and what it reaches

File and line are 31's; the V32 copy of each file is the one changed.

| Thing | At 31 (file:line read) | At 32 | Ruling |
|---|---|---|---|
| The supported locales | none | a closed list, `en-CA` then `fr-CA`, in `constants.json`; any other value is refused wherever it is written | `input-kinds.md`, § The locale |
| The spelling | — | the language tag's own, with its hyphen and capitals; compared ordinally | part 01 § 4; E2 |
| The manifest's `locale` | no member | required; one of the list, or `null` for "the package fixes none" | E2; part 01 § 4 |
| The account's locale | no setting; the account has a time zone (`Auth/AccountModels.cs:136`, checked at `Account.cs:525-531`) | a setting, `account.locale`, one of the list, refused otherwise, cleared by `AccountSettingDelete` (`Account.cs:896`); a card on the Profile page sets it | R427 |
| A run's locale | — | the manifest's where it is not `null`; else the account's | `input-kinds.md`, § The locale |
| "Uses the locale" | — | derived at publish: a body holds a `date.to_string` whose pattern has one of the twelve letters below, or something names `run.locale` | R430, R439 |
| `needs.locale` | `needs.profile` only (`V31StartChecks.cs:78-80`) | a boolean in `resolve.json`, written beside `needs.profile` (`ResolveCompiler.cs:102`): true only where the manifest's `locale` is `null` and the package uses the locale | R428, R439 |
| A run with no locale | a missing time zone refuses the start, S06-008 (`Api/V31/V31StartChecks.cs:82-91`) | refused at the start, with a sentence of its own (D10), where `needs.locale` is true and the account has none | `input-kinds.md`, § The locale; R439; R1091 |
| The run fact `run.locale` | run facts are `date`, `id`, `package`, `engine` (`V31/JsonLogicOperations.cs:73`) | a fifth, a closed choice a rule and a template may read and compare; `resolve.json`'s `run` lists it only for a named read | R55; part 03 § 3.1 |
| A job from email or a form | — | the same rule, at that job's start | `package-questions.md`, round C; part 02 § 2.9 |
| A rerun | works `run.date` out again at its own start (`Api/V31/RunInputsStore.cs:129-135`; it goes through the starter, `V31JobStarter.cs:137`) | its locale is worked out again the same way | R433 |
| A test's `run` | exactly the run facts the package reads; may be `{}` (`V31/Publish/PackageTestFile.cs:116-121`, `SameSet`) | exactly the facts read, plus `locale`, which every test holds; a test whose `locale` differs from one the manifest fixes is refused | R55 and its note; R245; R434 |
| `date.to_string` | Scriban's pattern in the invariant culture (`TemplateValues.cs:164-176`) | the same pattern, formatted with the run's culture where the run has one, and with the invariant culture where the package does not use the locale | R55; R424; R437 |
| A date-time that carries an offset, given to `date.to_string` | moved to the machine's zone before it is formatted (`TemplateValues.cs:171`, `RoundtripKind`): `2026-11-16T15:04:05-08:00` gives `23` for `%H` under UTC and `18` under Toronto (measured 2027-01-02) | printed at its own clock time, `15`, on every machine | R1016; R441 |
| `string.upcase`, `string.downcase`, `string.capitalize` | invariant (`TemplateValues.cs:105-107,139-145`) | invariant | R426 |
| A number written by a template | invariant (`TemplateValues.cs:95-97`) | invariant; no built-in formats a number | R429 |
| A rule: `cat`, `lower`, `matches`, `has_word`, `in`, comparisons, `add_days`, `days_between` | invariant or ordinal (`V31/JsonLogicFunctions.cs:123,215,246-251,418-444`) | unchanged | R55; part 03 § 8 |
| `run.date` | the ISO date of the start in the account's time zone (`V31StartChecks.cs:184-190`) | unchanged; the locale does not touch it | 31 part 03 § 4.3 |
| The header's `runFacts.locale` | — | a string, written where the package uses the locale, whether the manifest fixes it or not | R165; R430 |
| A body's "depends on the run" mark | derived from the paths a body reads (`V31/LineageFlags.cs:137,146`; `SourceDerived.cs:166,189`; written at `ResolveCompiler.Entries.cs:144,372`) | also set for a body that formats in the locale where the manifest's `locale` is `null`; it feeds lineage only and makes no run spot | R435; R438 |
| `lock.json` | `"culture": "invariant"` (`V31/LockCompiler.cs:22,80`; `v31/schemas/lock.schema.json:145-147`) | no new member; `culture` keeps its value, and its description says "all but a template's date formatting, which follows the run's locale" | R277; R431 |
| The locale's data | none | two files under the `package-format` tag the lock already pins | R424; R431 |
| The template dialect's version | 31's | unchanged here; area 14 changes it | R148; R432 |
| Sentences, notices, the email's own body, alerts | English | English; not in this plan | `clinician-sentences.md` |
| The Web's own dates and numbers | the browser's | unchanged | — |

### The pattern letters

Run by the reviewer on .NET 10.0.116 with Scriban 7.2.5, under `LANG=C.UTF-8`, under `DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1`, and under `fr-FR` with `TZ=America/Toronto`; the same result in all three.

| Group | Letters | Why | Ruling |
|---|---|---|---|
| **Follows the locale** (twelve) | `%a %A %b %B %h %c %p %P %r %x %X %D` | names: `%a %A %b %B %h`, and `%c` (abbreviated day, abbreviated genitive month); the morning and afternoon marks: `%p %P %r`; patterns: `%x` (short date), `%X` (long time); the date separator: `%D %x` | R425; R437 |
| **The same for every locale** | `%R %T %U %W` | they read the time separator and the week rule, which the data files do not hold; the clone keeps the invariant's `:` and first-day rule, which both locales have anyway (measured) | R437 |
| **The same for every locale** | `%C %d %e %F %H %I %j %k %l %L %m %M %n %N %S %t %u %V %w %y %Y %%`, and `%v` | they read no culture member | run |
| **Refused at publish** | `%Z %s` | both follow the machine's time zone: `%Z` gave `+00:00` under UTC and `-05:00` under Toronto | R441 |
| Not directives | `%+` (prints `%+`), `%g` (prints nothing) | as at 31 | run |

For 16 November 2026 15:04:05:

| Pattern | invariant | `en-CA` | `fr-CA` |
|---|---|---|---|
| `%d %b %Y` | `16 Nov 2026` | `16 Nov 2026` | `16 nov. 2026` |
| `%d %B %Y` | `16 November 2026` | `16 November 2026` | `16 novembre 2026` |
| `%A` | `Monday` | `Monday` | `lundi` |
| `%c` | `Mon Nov 16 15:04:05 2026` | the same | `lun. nov. 16 15:04:05 2026` |
| `%x` | `11/16/2026` | `2026-11-16` | `2026-11-16` |
| `%X` | `15:04:05` | `3:04:05 p.m.` | `15 h 04 min 05 s` |
| `%I:%M %p` | `03:04 PM` | `03:04 p.m.` | `03:04 p.m.` |
| `%D` | `11/16/26` | `11-16-26` | `11-16-26` |

The pattern `%g` alone prints Scriban's default form with an English month (` 16 Nov 2026`), and `%v` prints an English month (`16-NOV-2026`), under both locales; neither depends on the machine (measured 2027-01-02). Inside a longer pattern `%g` prints nothing, as the table says.

So under `en-CA` a 31 package's output differs only where its pattern holds `%x`, `%X`, `%p`, `%P`, `%r` or `%D` (R440). Every `en-CA` name equals the invariant culture's (measured for all twelve months, both forms, and all seven days, 2026-12-25).

**The fixtures** (counted by script, hand edits laid over, and confirmed by the reviewer): 25 packages; three calls of `date.to_string`, all `"%d %b %Y"`, in two packages (`example-conditional-documents`, two; `example-v12-constructs`, one), each on an input's date; no case built-in; 13 packages hold a stored test, 12 with `"run": {}` and one with `run.date`. **No fixture's rendered output changes** when it is raised with `"locale": "en-CA"`.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The closed list is `["en-CA", "fr-CA"]`, in `v32/constants.json` as `locales`. `Locales.Supported` is written in code in that order, and `V32ContractsTests.TheLocales_AreTheContracts` holds it equal to the contract's list from Task 5. A value outside it is refused at publish in the manifest and in a test's `run`, and by the settings route for the account. | `input-kinds.md`, § The locale |
| D2 | **The data files (R424).** Each has exactly the members printed in Task 1: four lists of twelve month names from January (full, full genitive, abbreviated, abbreviated genitive), two lists of seven day names from Sunday (full, abbreviated), the two marks, the short date pattern, the long time pattern and the date separator, with `locale` and `source`. No time separator and no week rule (R437). `Locales.Parse(json)` clones the invariant culture's `DateTimeFormat`, sets each member (adding the empty thirteenth month .NET expects), and returns a read-only culture. It never calls `CultureInfo.GetCultureInfo` or `new CultureInfo(name)`. The genitive lists are there because `%c` reads the abbreviated genitive names, which a clone otherwise keeps in English (finding 1). | R424; R437; plan for the member names |
| D3 | A run's locale is worked out once, in the V32 starter: the manifest's `locale` if not `null`, else the account's setting. It travels to the orchestration as a member of its input beside `TimeZone` (`Api/V31/ConsultGenerationOrchestratorV31.cs:36`), and into the run as `RunInputs.Locale : string?`. A rerun goes through the same starter (R433). | `input-kinds.md`, § The locale; R433 |
| D4 | The template context keeps `PushCulture(CultureInfo.InvariantCulture)` (`BodyComposer.cs:457`). The composer takes `RunInputs.Locale`, asks `Locales.Culture` once, and hands the culture to `DateText` (`TemplateValues.cs:176`) and to nothing else. Where `RunInputs.Locale` is `null`, `DateText` gets the invariant culture; R439's refusal means no pattern that follows the locale is reached then. **An offset date-time (R1016).** At 32 `DateText` reads a date-time that carries an offset with `DateTimeOffset` (invariant culture) and formats its own clock time, its `.DateTime`; it is never moved to the machine's zone. A date alone, a date-time with no offset and one ending in `Z` are read as at 31, and print the same on every machine as they do today (measured for `Z`). 31's result for an offset is named in the pull request as a difference from 31. | finding 11; R55; R1016 |
| D5 | **Formatting in the locale** is a `date.to_string` whose pattern holds one of the twelve letters, a doubled `%%` aside. `LocalePatterns.FollowsTheLocale(pattern)` decides it; the list is fixed by R437 and not grown by any test. | R437 |
| D6 | **Two derived facts (R439).** `formatsInLocale`: some body of the package formats in the locale (D5). It is written once, as a boolean at the top level of `resolve.json`, always present. Its name and place are ruled (R443). `needs.locale`: true only where the manifest's `locale` is `null` and the package uses the locale, that is, `formatsInLocale` or a named read of `run.locale`. | R428, R430, R439, R443 |
| D7 | **How "reads the locale" is carried** (finding 5). `resolve.json`'s `run` lists `locale` only for a named read, and only then is the fact given to rules and templates (`V31StartChecks.cs:137`). The header's `runFacts.locale` is written where the package uses the locale (`V31StartChecks.cs:164`). The culture comes from `RunInputs.Locale`, never from `RunFacts`. A test's `run` must be exactly the facts read plus `locale` (`PackageTestFile.cs:116-121`). | R165, R430; finding 5 |
| D8 | **The run mark (R435, R438).** Where the manifest's `locale` is `null`, a body with `FormatsInLocale` is marked as depending on the run. The derivation gains one more source beside `HasRunRoot` (`LineageFlags.cs:137,146`; `SourceDerived.cs:166,189`) and writes the mark where it does today (`ResolveCompiler.Entries.cs:144,372`). No path is added to a body's read paths, so `SourceTemplates.RunSpots.cs:33-39` is not reached and S05-024 is not given. The formatting body itself gets no warning, since it holds no run spot. A body that reads the value of a node marked this way is treated as 31 treats a reader of any run-dependent value: that output is a run spot, with S05-060, by the copied rule and with no new code. Where a sentence names the cause of the mark (the flag's `Because`, `LineageFlags.cs:100-101`; S03-036 and the run-dependent warnings), the cause is `run.locale`. Where the manifest fixes the locale, no mark is set. | R435, R438 |
| D9 | `run.locale` is typed as a closed choice of D1's list, so a comparison with any other string is refused at publish as for any closed choice. | R55; part 03 § 3.1 |
| D10 | The start refuses a job where `needs.locale` is true and the account has no locale: a new sentence, a draft, beside S06-008: "Set your language and region in your account settings before running this workflow." It is a draft for slice 6, ruled 2027-01-02 (R1091); it keeps "account settings" to match S06-008. A package that does not use the locale starts with none and records none. | `input-kinds.md`, § The locale; R439; R1091 |
| D11 | **Refused patterns (R441).** Publish refuses a `date.to_string` whose pattern holds `%Z` or `%s`, with a draft sentence: "A date pattern cannot use '%Z' or '%s' at specVersion 32: both follow the server's time zone." | R441 |
| D12 | **The rewriter.** Step 5 writes `"locale": "en-CA"` in the manifest, after `specVersion` and before `derivedFrom` (part 01 § 4). It also reads every `date.to_string` pattern: one holding `%x %X %p %P %r %D` gets a notice that its output changes under `en-CA` (R440), and one holding `%Z` or `%s` gets a hand-edit notice (R441). Step 60a writes `"locale": "en-CA"` in every test's `run`. Each step writes one report line with its count (R436). Both run after area 05's steps (after step 33c) and before the derived-members step (`DerivedStep`, `plan-02-renames.md`, D8), then 59a, 59b and the `\r\n` write (`plan-03-line-endings.md`, D4) (R960). Earlier this row said "before the final write", which put them after 59b. | A11; E2; R200, R210, R436, R440, R441 |
| D13 | The harness's fixed run (`V31/Harness/SnapshotTest.cs:24-33`) gains `Locale = "en-CA"`; the snapshot script writes it in `run`. | R153 |
| D14 | Goldens: `LocaleGoldenTests` runs one fictional body holding every one of the twelve letters, under `en-CA` and under `fr-CA`, with one golden file for each. | `input-kinds.md`, § The locale |
| D15 | **The data files reach the engine as embedded resources** of the format library's project, added in Task 5 from the pinned contract. Before Task 5, `Locales.Parse` is used on copies under `tests/Fixtures/Locales/`. The Api's own copy rule (`Consultologist.Api.csproj:80-84`) is not changed. The library names no file under `external/` today and the Web references the library, so from Task 5 the Web's build needs the submodule's files too (see *Not verified*). | finding 8; R332 |
| D16 | **A second process proves independence.** `tests/LocaleProbe/` is a small console project in the solution that prints the whole table (every letter, both locales) as JSON. `LocaleProcessTests` runs its built assembly three times and compares the bytes. | finding 14; plan |
| D17 | The Web holds the setting's key in `Web/Services/Accounts/Locales.cs`, as `TimeZones.cs:10` does, with a test that pins it to the Api's key. The card's note reads, as a draft for slice 6, ruled 2027-01-02 (R1091): "Used by workflows that leave their language open. It sets how dates are written." | R427; finding 13; R1091 |
| D18 | New sentences are drafts until slice 6's review, each listed in the pull request: an unknown locale in a manifest; a test without `run.locale`; an unknown locale in a test; a test's locale against the manifest's (R434); a job with no locale (D10); a refused pattern (D11); the setting's refusal. The sentence of D10 and the card's note of D17 are ruled ahead of the build (R1091, R1101) and are built as worded there; they stay drafts for slice 6. | K44; R1091, R1101 |
| D19 | The switch is one task (Task 5): `locale` becomes required in the manifest and in every test, so the reader, the rewriter and every test package change together. | R331, R332 |

## Owner actions (not tasks)

1. Approve the plan once it is on `main`: `sudo factoryctl add area m40 06`, then `sudo factoryctl add plan m40 06 <this file's path>`.
2. After the merge: deploy dev; set a locale on the dev account; publish the raised fixtures again; run `example-conditional-documents` once with the account at `fr-CA` and its manifest's `locale` set to `null` by hand, and read the month in the document.

## Review Focus

1. **The result depending on the machine** → `LocaleProcessTests.TheWholeTable_IsTheSame_InThreeProcesses`: the probe run with `DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1`, with `LANG=fr_FR.UTF-8` and `TZ=America/Toronto`, and with neither, gives byte-equal output, equal to the pinned table (Task 2).
2. **A raised fixture rendering differently** → `RaisedFixturesTests.EveryPromptAndDeliverableHash_IsUnchangedByTheLocale`: for the 22 fixtures that publish, the regenerated snapshot's `expect` equals the one before this area in every prompt and deliverable hash (Task 5).
3. **A silent default** → `StartTests.APackageThatNeedsALocale_OnAnAccountWithNone_IsRefused`, and `NoFallbackTests.NoV32File_NamesEnCa_OutsideTheRewriterTheHarnessAndLocales` (Task 5).
4. **The locale leaking where it must not** → `RuleTests.EveryOperation_GivesTheSameAnswer_UnderBothLocales`, one row for `cat` of a number, `lower`, `matches`, `has_word`, `add_days` and a comparison; `ANumberInATemplate_IsInvariant_UnderFrCa` (`3.5` and an `array.join` of numbers, not `3,5`); `HashTests.WhereNoBodyFormats_NoHashChangesWithTheAccountsLocale`; and its opposite, stated on purpose, `WhereABodyFormats_AndTheManifestIsNull_ThePromptHashFollowsTheLocale` (Task 5).
5. **A 31 job touched by the new setting** → `V31FrozenTests`; `SharedSettingsTests.A31Start_NeverReadsTheLocaleSetting` (Task 4).

---

### Task 1: The contract, pushed and not pinned

**Files (submodules, on their `m40-build`):**
- `external/consultologist-package-format/v32/`: `constants.json` (`"locales": ["en-CA", "fr-CA"]`; `locale` added as the fifth of `runFacts`, after `engine`, since `JsonLogicOperationsTests`' V32 copy holds the code's `RunFacts` equal to this list); `schemas/constants.schema.json` (`locales`, required; the schema is closed, so the new member needs its entry); `locales/en-CA.json`, `locales/fr-CA.json`, `schemas/locale.schema.json` (every member below required, lists of exactly twelve or seven strings, no other member); `schemas/manifest.schema.json` (`locale`, required, the list or `null`); `schemas/test.schema.json` (`run.locale`, required); `schemas/resolve.schema.json` (`locale` in the `run` list's values, `needs.locale`, and `formatsInLocale`); `schemas/lock.schema.json` (the description of `culture`, by R431; no member added); `sentences.json` (D18); `scripts/check-v32.py` (its `runFacts` list, written out by hand as `check-v31.py:63` does, and `locales`); `package-format-v32.md`.
- `external/consultologist-provenance`: `provenance-record.md` (`runFacts.locale`: a string, written where the package uses the locale; R165, R430).

**The two files, in full.** Every value was read on 2026-12-25 from .NET 10 with ICU 78.2 (`new CultureInfo(name).DateTimeFormat`; script in `/home/factory/Projects/M40/scratch-locale/names/`). The builder copies them as printed and measures nothing. Months run from January and days from Sunday.

`locales/en-CA.json`:

```json
{
  "locale": "en-CA",
  "source": "CLDR as carried by ICU 78.2, read through .NET 10 on 2026-12-25",
  "monthNames": ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"],
  "monthGenitiveNames": ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"],
  "abbreviatedMonthNames": ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"],
  "abbreviatedMonthGenitiveNames": ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"],
  "dayNames": ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"],
  "abbreviatedDayNames": ["Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"],
  "amDesignator": "a.m.",
  "pmDesignator": "p.m.",
  "shortDatePattern": "yyyy-MM-dd",
  "longTimePattern": "h:mm:ss tt",
  "dateSeparator": "-"
}
```

`locales/fr-CA.json`:

```json
{
  "locale": "fr-CA",
  "source": "CLDR as carried by ICU 78.2, read through .NET 10 on 2026-12-25",
  "monthNames": ["janvier", "février", "mars", "avril", "mai", "juin", "juillet", "août", "septembre", "octobre", "novembre", "décembre"],
  "monthGenitiveNames": ["janvier", "février", "mars", "avril", "mai", "juin", "juillet", "août", "septembre", "octobre", "novembre", "décembre"],
  "abbreviatedMonthNames": ["janv.", "févr.", "mars", "avr.", "mai", "juin", "juill.", "août", "sept.", "oct.", "nov.", "déc."],
  "abbreviatedMonthGenitiveNames": ["janv.", "févr.", "mars", "avr.", "mai", "juin", "juill.", "août", "sept.", "oct.", "nov.", "déc."],
  "dayNames": ["dimanche", "lundi", "mardi", "mercredi", "jeudi", "vendredi", "samedi"],
  "abbreviatedDayNames": ["dim.", "lun.", "mar.", "mer.", "jeu.", "ven.", "sam."],
  "amDesignator": "a.m.",
  "pmDesignator": "p.m.",
  "shortDatePattern": "yyyy-MM-dd",
  "longTimePattern": "HH 'h' mm 'min' ss 's'",
  "dateSeparator": "-"
}
```

`en-CA`'s long time pattern is written with an ordinary space before the mark (R442). The source data has U+202F, a narrow no-break space, there; this is the one character in which the file differs from the source, and `TheTable` pins the ordinary space.

- [ ] **Step 1:** Edit; run each repository's check script. Commit and push each `m40-build`. Do not move a pin.
- [ ] **Step 2:** Full suite in this repository, unchanged. Nothing is committed here by this task.

### Task 2: The locales, written and not yet called

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/Locales.cs`, `V32/Templates/LocalePatterns.cs`
- Create: `tests/Fixtures/Locales/en-CA.json`, `fr-CA.json` (copies of Task 1's files, until Task 5); `tests/V32Templates/LocalesTests.cs`, `LocalePatternsTests.cs`, `LocaleProcessTests.cs`, `Fixtures/locale-table.json` (the pinned table)
- Create: `tests/LocaleProbe/LocaleProbe.csproj`, `Program.cs`, added to `Consultologist.sln`
- Modify: `tests/Consultologist.Api.Tests.csproj` (`<Compile Remove="LocaleProbe/**" />`, beside the three it has, since a sibling project under `tests/` is otherwise compiled into it; and a `ProjectReference` to the probe with `ReferenceOutputAssembly="false"`, so the probe is built before `LocaleProcessTests` runs and its assembly is not referenced)

**Interfaces:**
- Produces:
  ```csharp
  public static class Locales
  {
      public static IReadOnlyList<string> Supported { get; }     // "en-CA", "fr-CA", written in code (D1)
      public static bool IsSupported(string? value);             // ordinal, exact spelling
      public static CultureInfo Parse(string dataFileJson);      // D2; throws on a file that does not fit the schema's shape
      public static CultureInfo Culture(string locale);          // from the embedded files; throws NotSupportedException until Task 5 embeds them
  }
  internal static class LocalePatterns
  {
      public static IReadOnlyList<string> FollowTheLocale { get; }   // the twelve, in R437's order
      public static IReadOnlyList<string> Refused { get; }           // "%Z", "%s"
      public static bool FollowsTheLocale(string pattern);           // true where the pattern holds one of the twelve; "%%" is skipped
      public static string? FirstRefused(string pattern);            // the first of Refused the pattern holds, else null
      public static IReadOnlyList<string> ChangesUnderEnCa(string pattern);   // those of %x %X %p %P %r %D it holds (R440)
  }
  ```
  The probe prints, for the instant 16 November 2026 15:04:05 with no offset, one JSON object: for each locale's test copy, each letter of the three groups of the table above with its output.

- [ ] **Step 1:** Tests.
  - `Supported_IsEnCaThenFrCa`: the list equals `["en-CA", "fr-CA"]`.
  - `IsSupported_IsExact`: true for the two; false for `en-ca`, `en_CA`, `en`, `fr`, `""` and `null`.
  - `Parse_SetsEveryMember`: for each file, each list and string read back from the culture's `DateTimeFormat` equals the file's, and the thirteenth month is `""`.
  - `Parse_KeepsTheInvariantsTimeSeparatorAndWeekRule`: `:` and `FirstDay` (R437).
  - `Parse_RefusesAFileWithAMissingOrExtraMember`, and one with eleven months.
  - `EnCa_HasTheInvariantNames`: all six name lists equal the invariant culture's.
  - `TheTable`: one row for each cell of the measured table above, both locales, equal bytes; `%c` under `fr-CA` is `lun. nov. 16 15:04:05 2026` (finding 1).
  - `TheTwelve_AreExactlyThoseWhoseBytesDifferFromTheInvariants`: over every letter of the three groups, a letter is in `FollowTheLocale` if and only if its output under the `en-CA` or the `fr-CA` culture differs from its output under the invariant culture. So `%R %T %U %W` are not in it.
  - `FollowsTheLocale_IgnoresADoubledPercent` (`"%%b"` is false; `"%%%b"` is true); `FirstRefused_FindsZAndS`; `ChangesUnderEnCa_NamesTheSix`.
  - `Formatting_IsTheSame_UnderAnotherThreadCulture`: with `CultureInfo.CurrentCulture` and `CurrentUICulture` set to a culture built in the test with marker names, the table's bytes do not change.
  - *Review Focus* 1.
  Run: fail.
- [ ] **Step 2:** Implement. `Culture` is not called by any other code yet.
- [ ] **Step 3:** Full suite. Commit and push.

### Task 3: The rewriter's steps, not yet wired

**Files:**
- Create: `src/Consultologist.PackageFormat/Migration32/LocaleSteps.cs`; `tests/V32Renames/RewriterTests.Locale.cs`

- [ ] **Step 1:** Tests.
  - `Step5_WritesEnCa_InTheManifest_AfterSpecVersion_BeforeDerivedFrom`.
  - `Step5_LeavesAManifestThatHasALocale`.
  - `Step5_GivesANotice_ForEachPatternThatChangesUnderEnCa`: one inline package for each of `%x %X %p %P %r %D`; the notice names the file and the letter (R440). `Step5_GivesNoNotice_ForPercentDPercentBPercentY`.
  - `Step5_GivesAHandEditNotice_ForPercentZ_AndPercentS` (R441).
  - `Step60a_WritesEnCa_InEveryTestsRun`, on a `run` of `{}` and on one that holds `date`; `Step60a_LeavesARunThatHasALocale`.
  - `EachStep_WritesOneReportLine_WithItsCount` (R436).
  - `TheFixtures_GetNoNotice`: over the 25 fixtures with hand edits laid over, steps 5 and 60a give no notice.
  Run: fail.
- [ ] **Step 2:** Implement. Full suite. Commit and push.

### Task 4: The account's locale

Shared code, by addition. No job reads the setting yet.

**Files:**
- Modify, shared: `src/Consultologist.Api/Auth/AccountModels.cs` (`AccountSettingKeys.Locale = "account.locale"`); `src/Consultologist.Api/Account.cs` (the check, beside `:525-531`; it reads `AccountSettingKeys.Locales`, an `IReadOnlyList<string>` of the two values written beside the key in `AccountModels.cs`, and `V32` is not referenced)
- Create, Web: `src/Consultologist.Web/Services/Accounts/Locales.cs` (the key and the two values, D17); `Shared/Profile/LocaleCard.razor`; modify `Pages/Profile.razor` (inside the same `@if (previews31)` block as the time zone's card, `:1282-1285`, after it)
- Create: `tests/SharedSettingsTests.cs`; `tests/Consultologist.Web.Tests/LocaleProfileTests.cs`; a browser test beside `Profile31E2ETests.cs`

- [ ] **Step 1:** Tests.
  - `TheLocaleSetting_TakesEnCa_AndFrCa`: each is stored and read back.
  - `TheLocaleSetting_RefusesAnyOtherValue`: `en`, `en-ca`, `de-DE` and `""` answer 400 with a sentence that names the two values, and nothing is stored.
  - `TheLocaleSetting_CanBeCleared`, by `AccountSettingDelete`.
  - `TheWebsKey_IsTheApis`: `Web.Services.Accounts.Locales.Key` equals `AccountSettingKeys.Locale`, and its two values equal `AccountSettingKeys.Locales`.
  - `TheAccountsLocales_AreLocalesSupported`: `AccountSettingKeys.Locales` equals `Locales.Supported` (Task 2), in order, so a third locale cannot be added in one place only.
  - *Review Focus* 5: a 31 start on an account with the setting at `fr-CA` reads no setting but those it reads today, and its record is byte-equal to one with the setting absent.
  - The card: `TheCard_ShowsEnglishCanada_FrenchCanada_AndNotSet`; `ChoosingOne_SavesIt`; `TheCard_ShowsItsNote` (D17's text); the browser test picks `fr-CA`, reloads, and reads it back.
  Run: fail.
- [ ] **Step 2:** Implement.
- [ ] **Step 3:** Full suite and `.github/scripts/run-e2e.sh`. Commit and push.

### Task 5: The switch

One task, by D19. The order of its steps keeps `dotnet build` passing after each; the suite is green at its end.

**Files:**
- Modify, shared project file: `src/Consultologist.PackageFormat/Consultologist.PackageFormat.csproj` (two `EmbeddedResource` items, linked from `external/consultologist-package-format/v32/locales/`, D15)
- Modify, format library: `V32/Locales.cs` (`Culture` reads the embedded files); `V32/SourceParser.cs`, `SourceModel.cs`, `SourceMembers.cs` (the manifest's `locale`); `V32/JsonLogicOperations.cs` (`RunFacts` gains `locale`, the fifth, as in the contract) and `V32/SourceExpressions.cs` (D9); `V32/Templates/BodyComposer.cs`, `TemplateValues.cs` (D4), `DialectRules.cs` (D11's refusal, where the pattern literal is read at `:163-167`), `PackageTemplates.cs`, `SourceTemplates.Renderers.cs` (each body's `FormatsInLocale`); `V32/LineageFlags.cs`, `SourceDerived.cs`, `ResolveCompiler.Entries.cs` (D8); `V32/ResolveCompiler.cs`, `ResolveCompiler.Requires.cs` (`needs.locale`, `formatsInLocale`, the `run` list; D6, D7); `V32/Run/RunPlan.cs`, `RunInputsBuilder.cs`, `RunScope.cs` (`RunInputs.Locale`); `V32/Publish/PackageTestFile.cs`, `PackageTests.cs` (D7's set; R434); `V32/Harness/SnapshotTest.cs`, `OfflineRun.cs` (D13); `V32/LockCompiler.cs` (the comment beside `culture` only)
- Modify, Api: `src/Consultologist.Api/V32/V32StartChecks.cs` (D10's refusal; `RunFacts` and `RecordedRunFacts`, D7), `V32JobStarter.cs` (D3), `RunInputsStore.cs`, `ConsultGenerationOrchestratorV32.cs` (the input's `Locale`), `V32StartChecksRoute.cs`
- Modify: `WorkflowPackageMigration31To32.cs` (D12's order, held by the test `TheStepList_Runs5And60a_After33c_AndBeforeTheDerivedStep` in `tests/V32Renames/RewriterTests.Locale.cs`), `tests/V32Scaffold/Raised.cs`, `scripts/snapshot-workflow-package-v32.cs`; the submodule pins; `tests/V32ContractsTests.cs`; every `tests/V32*` folder that holds a manifest or a test file, their goldens and the 22 snapshots; `tests/Fixtures/Locales/` removed, with `LocalesTests` and the probe reading the embedded files
- Create: `tests/V32Templates/LocaleGoldenTests.cs` with `Golden/locale.en-CA.md` and `locale.fr-CA.md`; `tests/V32Publish/LocalePublishTests.cs`; `tests/V32Engine/StartTests.Locale.cs`; `tests/V32Scaffold/RaisedFixturesTests.cs`, `NoFallbackTests.cs`

**Interfaces:**
- Consumes: Tasks 1 to 4.
- Produces: the manifest's `Locale : string?`; a body's `FormatsInLocale : bool`; `RunPlan.FormatsInLocale`, `RunPlan.ReadsRunLocale`, `RunPlan.UsesLocale` (either), `RunPlan.NeedsLocale` (D6); `RunInputs.Locale : string?`; the run fact `locale`.

- [ ] **Step 1:** Write the failing tests.
  - Contract: `TheLocales_AreTheContracts` (D1); `TheEmbeddedFiles_AreThePinnedOnes`, byte for byte; `EachDataFile_FitsItsSchema`.
  - Publish: `AManifestWithoutLocale_IsRefused`; `ALocaleOfNull_IsAccepted`; `AnUnknownLocale_IsRefused`, for `en`, `en-ca` and `de-DE`; `ATestWithoutRunLocale_IsRefused` (R55); `ATestsUnknownLocale_IsRefused`; `ATestsLocale_OtherThanTheManifests_IsRefused`, and `…_WhereTheManifestIsNull_IsAccepted` for either value (R434); `ATestsRun_IsTheFactsRead_PlusLocale`: a package reading `run.date` needs `{ date, locale }`, and `{ locale, id }` is refused (D7); `RunLocale_IsAClosedChoice_InARule`: `=== "fr-CA"` is accepted and `=== "fr"` refused (D9); `ANamedReadOfRunLocale_InATemplate_PlacesTheTag`: `{{ run.locale }}` renders `en-CA`, and `resolve.json`'s `run` lists `locale`; `APatternWithPercentZ_OrPercentS_IsRefused` with D11's sentence (R441); `FormatsInLocale_IsTrue_ForEachOfTheTwelve`, one row each, and `…_IsFalse_ForPercentDPercentMPercentY`, for `%R %T %U %W`, and for a package with no date call; `NeedsLocale_IsTrue_OnlyWhereTheManifestIsNull_AndThePackageUsesTheLocale`, four rows: null and uses, null and does not, fixed and uses, fixed and does not (R439); `TheRunList_HoldsLocale_OnlyForANamedRead` (D7).
  - The run mark: `ABodyThatFormats_UnderANullManifest_DependsOnTheRun`; `…_UnderAFixedManifest_DoesNot`; `AnInputsDate_FormattedInTheLocale_IsNotARunSpot_AndIsNotRefused` (`{{ input.seen_on.value | date.to_string "%d %B %Y" }}` publishes, with no S05-024); `ABodyThatReadsAMarkedNodesValue_GetsS05060_AndTheFormattingBodyGetsNone`: under a `null` manifest a body that writes the marked node's value gets S05-060, which names the read as it is written, and the formatting body gets no warning; `TheCauseOfTheMark_IsRunLocale`: the flag's cause path for that node is `run.locale` (D8; R435, R438).
  - A run: `DateToString_FollowsTheRunsLocale`, on `%d %B %Y`, `%x` and `%X` under both; `LocaleGoldenTests` (D14); `TheContext_IsInvariant_UnderFrCa`: `{{ 3.5 }}` is `3.5` and `{{ [1.5, 2] | array.join ";" }}` is `1.5;2` (D4); `Upcase_Downcase_Capitalize_AreInvariant_UnderFrCa` (R426); `AnOffsetDateTime_FormatsItsOwnHour_WhateverTheMachinesZone`: an input value `2026-11-16T15:04:05-08:00` gives `15` for `%H` in a process whose zone is Toronto and in one whose zone is UTC (R1016; D4), and `ADateTimeEndingInZ_FormatsItsOwnHour`: `2026-11-16T15:04:05Z` gives `15` in both; *Review Focus* 4; `TheManifestsLocale_WinsOverTheAccounts`; `ANullManifestLocale_TakesTheAccounts`.
  - The start and the record: *Review Focus* 3; `APackageThatDoesNotUseTheLocale_StartsWithNone_AndRecordsNone`, on an account with no setting; `RunFacts_HoldLocale_WhereThePackageUsesIt`, three rows: a named read, formatting under a `null` manifest, formatting under a fixed manifest (R430); `RunFacts_Locale_IsAString`; `AnEmailJob_TakesTheAccountsLocale` and `AFormJob_TakesTheAccountsLocale`: each starts a package with a `null` manifest on an account at `fr-CA` and records `fr-CA`; `AnEmailJob_ThatNeedsALocale_OnAnAccountWithNone_IsRefused_WithItsSentence` (D10's sentence, and no job is started); `TheStartChecksRoute_SaysTheLocalesRefusal`: `V32StartChecksRoute` answers D10's sentence before a start, for a package that needs a locale on an account with none, and says nothing of the locale for a package that does not use it; `ARerun_WorksItsLocaleOutAgain`: the account moves from `en-CA` to `fr-CA` between the job and its rerun, and the rerun records `fr-CA` (R433).
  - The raise: *Review Focus* 2; `EveryRaisedManifest_HoldsEnCa`; `EveryRaisedTest_HoldsRunLocale`.
- [ ] **Step 2:** Move the pins and embed the files. Change the reader, the compiler and the templates; build. Change the runner, the starter and the orchestration's input; build.
- [ ] **Step 3:** Wire steps 5 and 60a. Convert the test packages. Regenerate the 22 snapshots with the script, then the goldens with `GOLDEN_UPDATE_V32=1`, and read the diff: `locale` in each manifest, `run.locale` in each test, `needs.locale` and `formatsInLocale` in each `resolve.json`, `runFacts.locale` in the records of the two packages that format a date, `sourceHash`, `resolveHash` and `lockHash`, and nothing in any prompt, render or deliverable.
- [ ] **Step 4:** Full suite. A prompt or deliverable hash that moved is a **block**. `AnOffsetDateTime_FormatsItsOwnHour_WhateverTheMachinesZone` passes on the V32 `DateText` (D4); 31's result (`23` under UTC, `18` under Toronto, measured 2027-01-02) is named in the pull request as a difference from 31 (R1016). Commit and push.

### Task 6: The Web, the documents and the pull request

**Files:**
- Modify: `tests/Consultologist.Web.E2E.Tests/Fixtures32.cs`, `History32E2ETests.cs`; `tests/Consultologist.Web.Tests/`; `docs/customizable-workflow/engine-v32.md`, `package-format-v32/index.md`; `external/consultologist-package-format/package-format-v32.md`

- [ ] **Step 1:** Add to `Fixtures32` a record whose `runFacts` holds `"locale": "fr-CA"`. Browser test `ARunsLocale_IsShownWithItsRunFacts`: History lists `locale` with the value `fr-CA` beside `date` (`Shared/History31/RunFacts31.razor:91` prints every fact it is given), with a render test of the same. Expected: pass with no change to the Web's source; a failure that needs one is a **block**.
- [ ] **Step 2:** Write the documents: the two locales; where a run's locale comes from; the table of pattern letters in its three groups, with the line that `%g` alone and `%v` print an English month under both locales; that an offset date-time prints its own clock time, which differs from 31 (R1016); that a prompt's text and hash follow the account's locale where the manifest leaves it open; that the data is pinned and where; how to add a locale later (a data file, the list, goldens).
- [ ] **Step 3:** Export conformance and re-pin. Full build and suite; `.github/scripts/run-e2e.sh`; each check script. Open the pull request with the runbook's body. Under *Decisions made during build*: each sentence's wording and the card's note. Under the differences from 31: an offset date-time prints its own clock time (R1016), with 31's two measured results.

---

## Not in this plan

- **A third locale.** Adding one is a data file, the list and its goldens.
- **Number formats** (R429), and any new built-in.
- **Case mapping by locale** (R426).
- **The time zone.** Nothing about it changes but the refusal of `%Z` and `%s`; `previewTimeZone` stays as at 31 (part 01 § 15).
- **The lookup's language** (R229), and a French SNOMED entry.
- **Sentences in French.** Every sentence the engine writes stays English.
- **The Editor's preview of a locale** (Milestone 41).
- **The dialect's version:** area 14 (R432).
- **Transcripts, the spreadsheet door and images** (R361, R372).

## Verification (end to end)

1. The build, the suite and the browser suite are green on the pushed head; `V31FrozenTests` passes with its hash unchanged.
2. `LocalesTests`, `LocaleProcessTests`, `LocaleGoldenTests`, `RaisedFixturesTests`, `NoFallbackTests` and `StartTests.Locale` pass.
3. `scripts/migrate-workflow-package.cs --to 32 <a 31 fixture>` writes `"locale": "en-CA"` in the manifest and in each test's `run`, with no notice; `check-workflow-package-v32.cs` on the result exits 0.
4. The owner's, on dev: owner action 2. The document's month is in French, the record's `runFacts` holds `"locale": "fr-CA"`, and the same package with its manifest at `en-CA` gives the 31 bytes.

## Not verified while planning (the builder reports, and stops where noted)

- Ruled since (R442): `en-CA`'s long time pattern holds an ordinary space, not the source's U+202F. Not checked: whether the PDF's font has U+202F, which no longer matters for this file.
- Ruled since (R443): the derived fact is `formatsInLocale`, at the top level of `resolve.json`.
- The values are from one machine, .NET 10 with ICU 78.2. Another ICU's values were not measured; R424 makes that not matter once the files are pinned.
- The Function App's process culture, ICU and time zone: not read; the planning agent does not query deployments. `LocaleProcessTests` is what stands in for it.
- **Whether the Web's build checks out `external/consultologist-package-format`.** It was asked and is not answered; R984 to R992 do not say. An `EmbeddedResource` whose file is absent fails the compile, and `Consultologist.Web.csproj` references the format library, so if the Web's build has no submodule checkout the two embedded files of D15 stop it. The builder does not open `.github/`. After Task 5's push, a Web build or preview check that fails because the two files are absent is a **block**, since `.github/` is protected; the builder reports the check's name and its message.
- Verified since (the fifth read): S05-060 is a warning for a run spot (`V31/Templates/DialectSentences.cs`, `ReadsRunFact`: "… reads <run.fact or run-dependent value> at line <n>. Its main hash differs between runs; runs are compared on the run-neutral hash."). D8 is written from it.
- Verified since (the fifth read): run facts are typed in `V31/SourceExpressions.cs:55-57`, every fact but `date` as `string`; the templates test the list at `Templates/SourceTemplates.RunSpots.cs:75,175`, `BodyComposer.RunSpots.cs:61` and `PackageTemplates.cs:306`. D9 changes the V32 copy of `SourceExpressions.cs`.
- Verified since (the fifth read, measured 2027-01-02): 31 moves an ISO date-time that carries an offset to the machine's time at `TemplateValues.cs:171` (`Kind=Local`; `%H` gave `23` under UTC and `18` under `TZ=America/Toronto` for `2026-11-16T15:04:05-08:00`; a value ending in `Z` gave `15` in both). Ruled (R1016): 32 prints the value's own clock time (D4).
- Whether the orchestration's input can gain a member while a 32 job is in flight on dev. 32 is a preview; dev jobs are let finish before the deploy.
- The PDF and DOCX writers and the email's own text were searched for culture use, not read; one use of the current culture was found, in the Web.
- How Create sends a date input.
- That areas 00 to 05 are built as their plans say; no V32 code exists.
- Parts 03, 06 and 08 were read at the sections named, not in full.

## Revisions (2026-12-25, after the independent review)

| What | Change |
|---|---|
| The open points N1 to N13 | ruled: R424 to R436 |
| The pattern letters | twelve follow the locale, not ten (R437); `%R %T %U %W` are the same for every locale; `%+` is not a directive |
| The data files | gain the genitive month names, since `%c` reads them; printed in full, every value measured |
| The template context | stays invariant; the culture goes to the date formatter alone |
| "The locale reaches no model" | withdrawn: the fixtures' date calls stand in prompts; the constraint and Review Focus 4 are reworded |
| The run mark | lineage only, with no run spot and no S05-024 (R438) |
| `needs.locale` | true only for a `null` manifest that uses the locale; a second derived fact decides the header (R439) |
| How "reads the locale" is carried | the `run` list, the header, `RunInputs.Locale`, a test's set (D7) |
| A raised package | the goal says the fixtures render the same; step 5 gives a notice for six letters (R440) |
| The machine's time zone | `%Z` and `%s` refused (R441); an offset date-time tested |
| Task 2 | reads test copies through `Locales.Parse`; the files are embedded at the switch; `Supported` is written in code and held to the contract |
| The proof of independence | a probe run in three processes, in place of a test that could pass wrongly |
| `lock.schema.json` | its description of `culture` changes unconditionally (R431) |
| The Profile card | a key holder in the Web with a pin test, and the card's note |
| Named tests | each has its assertion |

## Revisions (2026-12-28, after the fourth independent read, across the plans)

| Source | Change |
|---|---|
| The across-plans read, finding 1; R960 | D12: steps 5 and 60a run after 33c and before the derived-members step, not after 59b; a test of the step list holds it |
| 2027-01-02, the fifth read, findings 09.1 to 09.10; R1016 | An offset date-time prints its own clock time at 32 (D4, a table row, Task 5's test no longer a block, the difference named in the pull request). The contract's `runFacts` gains `locale`, with the constants schema and the check script. A *Not verified* line makes a Web build without the submodule a block. D8: the formatting body gets no warning; a reader of a marked node's value gets S05-060, cause `run.locale`; the test renamed. The probe is left out of the Api's test project. `V32/SourceExpressions.cs` named for D9. The card sits inside `previews31`. `AccountSettingKeys.Locales`, pinned to `Locales.Supported`. `%g` alone and `%v`. Two tests added: an email job refused with no locale; the start-checks route. Three *Not verified* lines replaced by facts. |
| The first sentences sitting, 2027-01-02 (R1101) | R1091: D10 states the locale refusal's wording, "Set your language and region in your account settings before running this workflow.", clear as drafted. D17: the card's note says "workflows" where it said "packages"; `TheCard_ShowsItsNote` reads D17's text and follows it. D18 and the table row of a run with no locale cite the ruling. Each stays a draft for slice 6 |
