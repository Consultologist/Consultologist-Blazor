# specVersion 32 line-ending switch Implementation Plan (Milestone 40, area 02)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-25 in planning. It is not approved.** A first draft was read by an independent reviewer; its fifteen findings are applied, and the owner's rulings R340 to R358 are in place of the draft's open points. The section *Revisions* at the end lists what changed.

## Context

Area 00 made specVersion 32 a copy of 31. Area 01 gave it its final names and proved the renamed package identical to 31 under a name map. This plan is the third in the order (`migration-round.md`, A17; `quick-rulings.md`, #1465, point 6): it makes `\r\n` the one line ending of 32, so that the converter and every later slice are written once with it. It adds no feature. It changes every stored hash that covers a text with a line break.

The comparison with 31 that area 01 built is **kept through this one area** and proves that line endings changed and nothing else (`design-rulings.md`, R340, which narrows R197; R348, R349). Area 03 deletes it.

The build is run by factoryctl as area 02 of build `m40`, on branch `m40-area-02`, into `m40-build`. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** inside a 32 package, a 32 run and a 32 record every text holds `\r\n` and no lone `\n` or `\r`; a model is sent `\n` and its reply is converted back; and the hash in the record is the hash of the bytes the clinician receives.

**Architecture:** only `V32` code changes. One new class, `V32/LineEndings.cs`, owns the line ending and every conversion; no other V32 file writes a line break of its own. The work is done in two moves so that every task ends green. First every existing site is routed through `LineEndings.Stored` while its value is still `"\n"`, and the new pieces (conversions on arrival and at the model boundary, publish's refusals, the rewriter's steps, the contracts) are written and tested but not called and not pinned. Then one task flips the value to `"\r\n"`, wires the new pieces, pins the contracts, converts the tests and regenerates every snapshot and golden. The shared doors still hand a 32 job its inputs in 31's form; the V32 job starter converts them on arrival. The model boundary is `AgentTurn.Finish` for a reply and the send in `RunAgentNodeV32Activity` and the offline host.

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright. No new package.

**Spec:** `quick-rulings.md`, #1465 (six points); `design-32/01-files-and-members.md` § 1.1; `06-templates-and-macros.md` § 16; `08-record-and-patient-data.md` § 1.3; `03-rule-language.md` § 10; `09-migration-and-switch.md` §§ 4.1, 4.9, 4.10 and 9; `design-rulings.md`, R14, R142, R153, R197 to R201, R203, R209, R245, R340 to R355; `open-decisions-proposals.md`, E19.

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes; `tests/V31FrozenTests.cs` holds it. No file under `external/…/v31/` changes.
- **Shared code keeps 31's behaviour.** `src/Consultologist.Api/CanonicalText.cs`, `ConsultGenerationJobStarter.NormalizeInputs`, `Documents/DocumentExtraction.cs`, `ConsultMarkdown`, the PDF and DOCX writers, `OperatorWeeklySummary.cs` and the account settings are used by 5 to 31 and are not changed. 32 converts after them.
- **32 stays a preview**, admitted only through `WorkflowPackages__PreviewSpecVersions`.
- **The model boundary is the one exception** (#1465, point 2; R355). Nothing else inside 32 holds, hashes or compares a `\n` form.
- **A lone `\r` in a package file's own bytes is refused,** as at 31 (S01-015), at import and at publish. A lone `\r` in a reply, a typed input, a profile field or an extracted document is converted (E19; #1465, points 4 and 5; R350).
- **Storage stays 12** and the record's member names stay 31's (R314, R27), until slice 5. Only the three hash definition numbers change here.
- **The formatter is not built here** (slice 2, P42). This plan builds publish's refusals and the rewriter's steps; an author who hits a refusal edits by hand until slice 2.
- **A package kept in git is not touched** (R342): intake reads `\n` and `\r\n` to the same hashes.
- **Fictional inputs only.** Commits are signed by the build user's key; nothing is merged, tagged, released or deployed by the session.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.

## What changes to `\r\n`, and what stays

File and line are 31's; the V32 copy of each file is the one changed.

| Thing | At 31 (file:line read) | At 32 | Ruling |
|---|---|---|---|
| A package file at intake | `\r\n` made `\n`; a lone `\r` refused (`V31/SourceIntake.cs:123-127`) | `\n` and `\r\n` made `\r\n`; a lone `\r` refused | #1465, points 1 and 5; E19 |
| `sourceHash`'s listing | each text with `\r\n` made `\n` (`V31/SourceHash.cs:31`) | each text in the `\r\n` form | #1465, point 1 |
| A registry format's front matter | read with `\n` (`V31/TypeRegistry.cs:60`, `FrontMatter.cs:21,28`) | read in the `\r\n` form | #1465, point 1 |
| The join of an array of lines: a part's `text`, a macro's `instruction`, a template body, a `description` | `\n` (`SourceTemplates.Parts.cs:56`, `SourceTemplates.Macros.cs:170`, `PackageTemplates.cs:272`, `BodyComposer.Units.cs:246`, `ResolveCompiler.cs:97`, `SourceMembers.cs:70`) | `\r\n`; one line holds no line break, and publish refuses one | R199 |
| Two descriptions merged | `\n` (`V31/FormatTypes.cs:665`) | `\r\n` | R199 |
| A macro's `question` and `classifier.body` | not at 31 | joined with `LineEndings.Join` by slice 3's plan, which builds them | R199 |
| A body split into lines | on `\n`, so a line would keep its `\r` (`SourceTemplates.Macros.cs:415-434`, `SourceTemplates.Deliverables.cs:290`) | split by `LineEndings.Lines` | #1465, point 1 |
| The one final line ending a unit drops | a final `\n` only (`Templates/BodyComposer.Units.cs:144`) | a final `\r\n` | #1465, point 1 |
| A loop's `.content` | items joined with `\n\n` (`Run/PlanRunner.Loops.cs:616`); the heading's `\n\n` (`:620`) left area 01 with the heading | `\r\n\r\n` | R199 |
| A string in any package file: a literal in a rule or a template, a format's `const`, `enum` or `default`, a sentence, a `title` | may hold `\n` | holds `\r\n`; publish refuses a lone `\n` or `\r` | R198, R351 |
| A `matches` pattern | `.` is `[^\n\r]` (`IRegexp.cs:664`); `\n` and `\r` escapes and classes, no anchors, no `\s` (`IRegexp.cs:530-534`) | `.` unchanged; a line break is the pair `\r\n`; the table under D5 says what is refused | R198, R346, R352 |
| `size` of a text | counts a line break as one (`JsonLogicFunctions.cs:308-324`, by runes) | counts it as two, with no code change | R199 |
| A cap counted in code points or bytes | a description's 500 on the joined text (`SourceMembers.cs:70-71`); a pattern's 200 (`IRegexp.cs:49`); byte bounds (`SourceBounds.cs:14,17`; `SourceIntake.cs:79`) | counted on the stored form: a break is two | R353 |
| A typed input, an extracted document | `\n`, trailing white space off (`Api/CanonicalText.cs`, shared) | converted to `\r\n` on arrival in the V32 starter; trailing white space is trimmed as the shared door does, and definition 8 says so | #1465, point 5; R343 |
| A profile field (name, credentials, organisation, closing, signature) | from account settings, as stored (`Api/V31/V31JobStarter.cs:351-375`) | converted to `\r\n` on arrival in the V32 starter | R350 |
| A prompt, and a format description sent in a schema | composed, hashed and sent with `\n` | composed and hashed with `\r\n`; sent with `\r\n` made `\n`; the stored copy of what was sent is the `\r\n` form | #1465, points 2 and 3; R355 |
| A plain reply | kept as it arrives | every `\n`, `\r\n` and lone `\r` made `\r\n` before any check, store or hash | #1465, point 4 |
| A structured reply | the raw text kept (`Templates/AgentTurn.cs:100-114`) | the raw text's own line breaks are converted and it is stored so; each string of the value parsed from it is converted too | R354 |
| The retry note's fault lines | `$"- {f}\n"` (`Templates/AgentTurn.cs:133-138`) | `\r\n`, as part of a prompt | #1465, point 1 |
| Plain text made from Markdown | `\n` (`PlainConversion.cs:35`) | `\r\n` | #1465, point 1 |
| A composed deliverable, a `rendered` node's text | `\n` | `\r\n`; `composedHash` is the hash of the bytes delivered | #1465, point 1 |
| Offsets in the record: a substitution's `start` and `size`, a run spot's `start` and `length` | counted on `\n` text (`Templates/BodyComposer.Substitutions.cs:96-106,125-126`; `AgentTurn.cs:290-291`) | counted on the stored text | R349 |
| A test's values | hashed with `\r\n` made `\n` (`Publish/PackageTests.cs:90`, `PackageTestFile.cs:63`, `Publish/TestExpectations.cs:228,278`) | an input's text, a stubbed reply and an expected `text` converted to `\r\n` as the real thing is | R245 |
| Stubs and replies the harness writes | `\n` (`Harness/OfflineStubs.cs:81-104`; `Harness/OfflineHost.cs:58,124`) | written as a model would (`\n`), then converted as a reply is | R245 |
| `dag.mmd` | `\n` (`Diagram/DiagramWriter.cs:57-91`) | `\r\n` | R345 |
| The email's own body, operator alerts, a job's joined refusal sentences | `\n` (`Api/V31/DeliveryChannels.cs:71,129,177` and `Fenced` at `:261`; `OperatorAlerts.cs:91-103`; `V31JobStarter.cs:199-200`; `CompiledPackageStore.cs:327`) | `\r\n` | R344 |
| Indented JSON the Api writes | the platform's line ending (`Api/V31/V31PackagePublisher.cs:85,491`, `WriteIndented`) | `NewLine` set to `LineEndings.Stored` | #1465, point 1 |
| Keys the engine builds in memory with `\n` as a separator | `JsonLogicEvaluator.cs:138`, `BodyComposer.FolderItems.cs:71` | unchanged: never stored, hashed or shown | plan |
| Line counting for a sentence's line number | counts `\n` (`StrictJson.cs:95,121`; `SourceTemplates.LineEndings.cs:90`; `SourceTemplates.FolderRoutes.cs:72`) | unchanged: a `\r\n` has one `\n` | plan |
| The Markdown line-ending warning, the escape, a marker's line | already read `\r\n` as one ending (`Templates/MarkdownLineEndings.cs:277,450,647`; `MarkdownEscape.cs:43`; `MacroReply.cs:213-214`; `Run/PlanFormats.cs:290-293`) | unchanged in rule; tested on `\r\n` text (N34) | part 06 § 16.4 |
| Canonical JSON | escapes `\n` and `\r` (`CanonicalJson.cs:123-125`) | unchanged (RFC 8785) | read |
| The weekly summary (`OperatorWeeklySummary.cs:33-40`), the 30-to-31 migration (`MigratePackage.cs:463`, `Harness/ChoiceClassifiers.cs:33`) | `\n` | not in V32 (the scaffold's D1); unchanged | the freeze |
| A package kept in git | either form | unchanged | R342 |
| Detector offsets | not at 31 | not here: slice 2 (P20; part 04 § 4.4) | |
| 31, and every version below | `\n` | unchanged | the freeze |

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The hash definitions for a 32 job become `effectiveInputHash` 8, `workflowOutputHash` 5 and node hash 8. They sit in `provenance-versions.json`'s `preview` block; the main ladders still end 7, 4 and 7. `hash-definitions.md` gains their `\r\n` form with worked values, and definition 8 of `effectiveInputHash` says trailing white space is trimmed. The converter later lands in the same 8. | R203, R343 |
| D2 | One class owns the line ending. `NoBareLineBreakTests` reads every `.cs` file of both V32 trees and fails, outside `LineEndings.cs` and the two "unchanged" rows sourced "plan" above, on: a `\n` or `\r` escape inside any string, character or interpolated literal; `AppendLine`; `Environment.NewLine`; `ReplaceLineEndings`; `WriteIndented` with no `NewLine` set beside it; a raw or verbatim literal that spans lines. | plan |
| D3 | Typed inputs, extracted text and profile fields reach a 32 job in 31's form, and the V32 job starter converts them. `effectiveInputHash` 8 hashes the converted form. | #1465, point 5; R343, R350 |
| D4 | The rewriter's last act is to write `\r\n` in every file it returns. It has no step number and no report line. Order: area 01's list to 37a and the derived members; then 59a; 59b; the write. **This tail (the derived members, 59a, 59b, the write) stays last as later plans add steps (R960):** each of them places its steps after 37a and before the derived-members step, never between the tail's parts and never after 59b. From `plan-21-formatter.md` on, step 46 and then `plan-25-derived-gates.md`'s steps 56, 58, 58a and 59 stand between 59b and the write, by those plans' own decisions. | R142, R209, R325, R347 |
| D5 | Step 59a works on parsed values. It rewrites each lone `\n` or `\r` to `\r\n` in every string of every JSON file of the package, and in each string literal inside a template's body, where the break is the escape text `\n` or `\r` inside the literal. A doubled backslash (`\\n`) is not a break and is untouched. It reports one line with its count. A `matches` pattern follows the table below; a raw line feed and an escape are treated alike. A line of an array that holds a break is split into two lines of the array (R356). After the rewrite, a pattern over 200 code points, a description over 500 and a file over a byte bound are each a hand edit with a notice (R353, R357). | R198, R209, R346, R351, R352, R353, R356, R357 |
| D6 | Step 59b lists each rule that takes `size` of a value whose format is a text, and edits nothing. | R199, R209 |
| D7 | The snapshot (step 60) is made by a script of its own, `scripts/snapshot-workflow-package-v32.cs`, from the copied `Harness/` code; `Raised.From31` calls the same function for the 22 fixtures that publish. A test an author wrote gets a hand-edit notice. | R153, R200 |
| D8 | The comparison with 31 is kept for this area: `Stage2DifferencesTests` is extended with `LineEndingMap`, and area 03 deletes both. A hash is checked by its class in `LineEndingHashes` (Task 3). **Recomputed:** where the harness or the package holds the hashed text, 32's hash equals 32's own hash function applied to 31's text with its breaks converted. **Equal:** where that text holds no line break, the two hashes are equal. **Presence only:** where the text is not held. A hash in no class is a **block**. | R340, R348 |
| D9 | Every V32 golden file is written wholly with `\r\n`: the tests' golden writers frame with `LineEndings.Stored`, so a `.run.txt` golden has no "body" to tell from its framing. Goldens are regenerated once, with `GOLDEN_UPDATE_V32=1`. `GoldenLineEndingsTests` holds the rule: no lone `\n` or `\r` in any golden file's bytes, and no lone escape in any JSON string of one. The pull request shows, for each golden kind, the count of files changed and that the changes are line endings, hashes, the three hash numbers, offsets and `size` values only. | R153; plan |
| D10 | Git stores golden and conformance bytes untouched: a `.gitattributes` of `* -text` in every `tests/V32*/Golden/` folder and in `v32/conformance/`. They are this plan's first commit, before any `\r\n` file exists. A copied `eol=lf` file is replaced. | R341 |
| D11 | The Web's source changes nothing. A browser's text area gives `\n` and the door converts; a `<pre>` draws `\r\n` as one break; Mermaid is given a `\r\n` diagram. Browser tests pin all three. The Editor is Milestone 41. | #1465, point 5; `triage.md`; R345; plan |
| D12 | The sentences: S01-015 keeps its id and says the line is counted in the file as written. Three new refusals, drafts until slice 6: a lone line break in a string; a line break in a pattern that is not in an allowed form; a line break inside one line of an array. | R198, R199, R351, R352; plan |
| D13 | Tests copied from 31 are converted in the switch task with one helper, `tests/V32Scaffold/Crlf.cs` (`Crlf.Of(string)`). Expected text is converted. An inline package's source stays as written, since intake reads both forms (E19), except a `\n` or `\r` escape inside one of its strings or patterns, which publish now refuses and which is edited. About 170 files under `tests/V31*` hold such escapes and about 100 hold raw strings, by a search; each file converted by hand is listed in the pull request. | E19; plan |
| D14 | The switch is one task (Task 4). A fixture's snapshot pins its prompts by hash and a mismatch refuses publish (`Publish/PackagePublish.cs:133-137`), so 32 cannot be half switched and green. | plan |
| D15 | A reply is converted in one place, `AgentTurn.Finish`, which the offline host and the activity share. The send is converted in the activity and the host, by `LineEndings.ToModel`. | #1465, points 2 and 4; R354, R355; plan |

**The pattern rule (R352), on the parsed pattern.** Outside a character class a line break is the pair `\r\n` and nothing else, and a quantifier goes on the pair as a group. Inside a class `\r` and `\n` appear together or not at all.

| Pattern | Publish | Step 59a |
|---|---|---|
| `\r\n` | accepted | untouched |
| `(\r\n)+` | accepted | untouched |
| `[^\r\n]*` | accepted | untouched |
| a plain `\n`: outside a class, no quantifier, no `\r` before it | refused | rewritten to `\r\n` |
| `[^\n]`, `[\n ]` | refused | hand edit, with a notice |
| `\r?\n` | refused | hand edit, with a notice |
| `\n+`, `\r\n+` | refused | hand edit, with a notice |
| a rewrite whose result passes 200 code points | — | hand edit, with a notice |

## Owner actions (not tasks)

1. Approve the plan, with plans 01 and 02, by the one list in `plan-01-scaffold.md`, "Owner actions" (R993): `sudo factoryctl add area m40 02`, then `sudo factoryctl add plan m40 02 docs/customizable-workflow/m40/plan-03-line-endings.md`. Once pinned, this file changes only on the owner's word (R994).
2. Create area 02's issue (`M40 build, area 02: the line-ending switch`, label `m40-area`), in that list's step 4.
3. After the merge: deploy dev, publish the raised fixtures again, and read one run of the named fixture (R201, R211): its delivered document's bytes hash to `composedHash`.

## Review Focus

1. **A lone `\n` surviving inside the engine** (a join, a stub, a retry note, a signature) → `NoLoneLineEndingTests.EveryTextOfARun_HoldsOnlyCrLf`, over the 22 fixtures and one inline package with a three-line reply and a three-line signature: every prompt, reply, render, output string, deliverable and row string (Task 4).
2. **The sent bytes not reproducible from the record** → `ModelBoundaryTests.TheSentPrompt_IsTheRecordedOneWithCrLfMadeLf`, and `AReplyWithMixedEndings_IsStoredAsCrLf` (`\n`, `\r\n`, lone `\r`, in a string three levels deep) (Tasks 3 and 4).
3. **Git changing a golden's bytes on a CI checkout** → `GoldenStorageTests.EveryV32GoldenFolder_IsMarkedMinusText` (Task 1), `GoldenLineEndingsTests.EveryGolden_HoldsNoLoneEnding` (Task 4), and the `git ls-files --eol` step on a fresh clone (Task 5).
4. **31 changed by a shared edit** → `V31FrozenTests`; `SharedDoorsTests.A31Job_StillGetsLf` and `A31Job_ItsEffectiveInputHash_IsDefinition7` (Task 4).
5. **A hash that changes for a reason other than line endings** → `Stage2DifferencesTests.EveryHash_IsInOneClass_AndHoldsItsRule` and `EveryOffset_IsTheOneWorkedOutFromTheConvertedText` (Task 4).

---

### Task 1: Git stores goldens as bytes

The first commit, before any file holds `\r\n`.

**Files:**
- Create or replace: `.gitattributes` with the one line `* -text` in each `tests/V32*/Golden/` folder: `V32Source`, `V32Types`, `V32Logic`, `V32Resolve`, `V32Templates`, `V32Run`, `V32Engine`, `V32Publish`, `V32Diagram`, and any other the scaffold made. `tests/V32Run/Golden/.gitattributes`, if copied from 31's (`*.run.txt text eol=lf`), is replaced.
- Submodule, pushed: `external/consultologist-package-format/v32/conformance/.gitattributes` (`* -text`)
- Create: `tests/V32Scaffold/GoldenStorageTests.cs`

- [ ] **Step 1:** Test `EveryV32GoldenFolder_IsMarkedMinusText`: every folder named `Golden` under a `tests/V32*` folder holds a `.gitattributes` whose only rule is `* -text`. Run: fail.
- [ ] **Step 2:** Write the files. Run `git add --renormalize .`; expected: no content change, since no golden holds `\r` yet. Push the submodule's `m40-build`; do not move the pin.
- [ ] **Step 3:** Full suite. Commit and push.

### Task 2: One place for the line ending

Every existing site goes through `LineEndings`, whose value is still `"\n"`. Behaviour and every golden are unchanged.

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/LineEndings.cs`; `tests/V32Source/LineEndingsTests.cs`, `tests/V32Source/NoBareLineBreakTests.cs`
- Modify, format library: `V32/SourceIntake.cs`, `SourceHash.cs`, `SourceModel.cs` (the doc of `Normalised`), `TypeRegistry.cs`, `FrontMatter.cs`, `SourceSentences.cs`, `SourceMembers.cs`, `FormatTypes.cs`, `FormatValues.cs`, `ResolveCompiler.cs`, `Diagram/DiagramWriter.cs`, `Templates/SourceTemplates.Parts.cs`, `SourceTemplates.Macros.cs`, `SourceTemplates.Deliverables.cs`, `PackageTemplates.cs`, `BodyComposer.Units.cs`, `TemplateTags.cs`, `PlainConversion.cs`, `AgentTurn.cs`, `MacroReply.cs`, `MarkdownEscape.cs`, `MarkdownLineEndings.cs`, `Run/PlanRunner.Loops.cs`, `Run/PlanFormats.cs`, `Publish/PackageTests.cs`, `PackageTestFile.cs`, `TestExpectations.cs`, `Harness/OfflineStubs.cs`, `OfflineHost.cs`, `OfflineRun.cs`
- Modify, Api: `src/Consultologist.Api/V32/DeliveryChannels.cs`, `OperatorAlerts.cs`, `V32JobStarter.cs`, `CompiledPackageStore.cs`, `V32PackagePublisher.cs` (`NewLine` beside each `WriteIndented`)
- Modify, tests: the golden writers of the `tests/V32*` folders frame with `LineEndings.Stored` (D9)

**Interfaces:**
- Produces:
  ```csharp
  public static class LineEndings
  {
      public static readonly string Stored;                 // "\n" until Task 4, then "\r\n"
      public static string Join(IEnumerable<string> lines);
      public static IReadOnlyList<string> Lines(string text);    // splits on \r\n, \n and a lone \r
      public static string Convert(string text, string ending);  // \n, \r\n and a lone \r -> ending
      public static string ToStored(string text);           // Convert(text, Stored)
      public static string ToModel(string stored);          // \r\n -> \n
      public static JsonNode? ToStored(JsonNode? value);    // every string, at any depth; keys untouched
      public static int? LoneCarriageReturn(string text);   // offset of a \r not followed by \n, else null
      public static bool HasLone(string text);              // a \n not after \r, or a \r not before \n
  }
  ```

- [ ] **Step 1:** Tests on `Convert(text, "\r\n")` and its fellows, which do not depend on `Stored`: `Convert_IsIdempotent`; `Convert_ALoneCr_BecomesOneEnding` (`"a\rb"`, `"a\r\nb"`; `"a\n\rb"` gives two); `ToModel_Then_Convert_GivesTheStoredTextBack`; `Lines_Then_Join_KeepsTheText`; `HasLone_FindsEachKind`; `ToStored_OfAValue_ConvertsEveryString_AndNoKey`. And `NoBareLineBreak_InV32Sources` (D2). Run: fail.
- [ ] **Step 2:** Write the class with `Stored = "\n"`. Route each site in the lists above through it: a join by `Join`, a split by `Lines`, a normalisation by `ToStored`, a dropped final ending by `Stored`. Intake's refusal of a lone `\r` stays ahead of its conversion.
- [ ] **Step 3:** Full suite. Expected: no golden changes. A golden that does is a **block**. Commit and push.

### Task 3: The new pieces, written and not yet called

Nothing here is called by publish, a run or `Migrate`, and no pin moves, so the suite is as Task 2 left it.

**Files:**
- Create: `V32/LineEndingChecks.cs` (publish's refusals), `V32/Run/ModelBoundary.cs`, `V32/Run/ArrivalText.cs`; `src/Consultologist.PackageFormat/Migration32/LiteralSteps.cs` (59a, 59b), `StoredFormWrite.cs`; `scripts/snapshot-workflow-package-v32.cs`
- Create, tests: `tests/V32Logic/LineEndingChecksTests.cs`, `tests/V32Run/ModelBoundaryTests.cs`, `tests/V32Engine/ArrivalTextTests.cs`, `tests/V32Renames/RewriterTests.LineEndings.cs`, `tests/V32Renames/LineEndingMap.cs`, `LineEndingHashes.cs`, `tests/V32Scaffold/Crlf.cs`
- Modify: `V32/IRegexp.cs` (a walk over the parsed pattern for `LineEndingChecks`)
- Submodules, pushed and not pinned: `consultologist-package-format` (`v32/sentences.json`: S01-015's words and D12's three; `v32/schemas/migration-report.schema.json` if step 59b's list needs a member; `scripts/check-v32.py`); `consultologist-provenance` (`provenance-versions.json` `preview`: 8, 5, 8; `hash-definitions.md`, three sections with worked values; `scripts/check-v31.py` lines 22 and 76, which assert an empty `preview`: they assert the main ladders end 7, 4 and 7 and say nothing of `preview`, R358)

**Interfaces:**
- Produces:
  ```csharp
  internal static class LineEndingChecks
  {
      public static IEnumerable<StringFault> InStrings(string fileKind, JsonNode file);   // R351: a lone \n or \r in any string
      public static IEnumerable<StringFault> InTemplateLiterals(string body);             // R198
      public static PatternVerdict InPattern(string pattern);                             // R352: Accepted, Plain (rewritable), HandEdit
      public static IEnumerable<StringFault> InLinesOfAnArray(JsonArray lines);           // R199
  }
  internal static class ModelBoundary
  {
      public static string Sent(string storedPrompt);            // ToModel
      public static JsonNode SentSchema(JsonNode storedSchema);  // ToModel on every string (R355)
      public static string Reply(string raw);                    // Convert(raw, "\r\n") on the raw text (R354)
      public static JsonNode? ReplyValue(JsonNode? parsed);      // every string converted (R354)
  }
  internal static class ArrivalText
  {
      public static string Input(string fromTheSharedDoor);      // typed, extracted, email, forms, a previous run
      public static string ProfileField(string fromSettings);    // R350
  }
  ```
  `LineEndingMap.Apply(JsonNode)` converts every string of a 31 result; `LineEndingMap.Offset(string text31, int start31)` and `Size(…)` give R349's expected values; `LineEndingHashes.All : IReadOnlyList<(string Member, HashClass Class, string Source)>` is D8's closed table, with `resolveHash`, `lockHash`, a node hash and a format's full hash as presence only, and `sourceHash`, `effectiveInputHash`, a prompt's, a reply's, a render's, an output's, a body's (`bodyHash`, `templateHash`) and a deliverable's as recomputed.

- [ ] **Step 1:** Tests, each calling the new function directly with `"\r\n"` as the stored form.
  - Checks: `AStringWithALoneLf_IsAFault` and `…ALoneCr…`, one row for a rule's literal, a format's `const`, `enum` and `default`, a sentence and a `title` (R351); `ATemplateLiteralWithALoneLf_IsAFault`, and `ADoubledBackslash_IsNot` (R198); `ThePatternTable`, one row for each row of D5's table, with a raw line feed beside each escape (R352); `ALineHoldingALineBreak_IsAFault` (R199).
  - Boundary: the two of *Review Focus* 2; `ASentSchemasDescriptions_AreLf` (R355); `AStructuredReply_KeepsItsRawText_WithItsOwnBreaksConverted` and `…ItsValuesStrings_AreConverted` (R354).
  - Arrival: `AnInput_FromLf_CrLf_AndALoneCr_IsCrLf`; `AProfileField_OfThreeLines_IsCrLf` (R350); `TrailingWhiteSpace_IsAlreadyGone_AndStaysGone` (R343).
  - Rewriter: `EveryReturnedFile_IsCrLf`; `TheWrite_HasNoReportLine` (R347); `Step59a_RewritesEveryString`, on `test/general`'s `array.join "\n\n---\n\n"` and on a format's `default`; `Step59a_APlainPatternBreak_IsRewritten`; `Step59a_EachOtherPatternForm_IsAHandEdit`; `Step59a_APatternOver200_And_ADescriptionOver500_AreHandEdits` (R353); `Step59a_ALineHoldingABreak_IsSplitInTwo_AndTheJoinedTextIsTheSame` (R356); `AFileOverAByteBound_OnlyAsCrLf_IsAHandEdit` (R357); `Step59b_ListsEachSizeOfAText_AndEditsNothing`; `TheSnapshot_IsMadeOnlyForAPackageThatPublishes`; `AnAuthorsTest_GetsAHandEditNotice`.
  Run: fail.
- [ ] **Step 2:** Implement. Run each repository's check script; push each `m40-build`. Do not move a pin.
- [ ] **Step 3:** Full suite, unchanged but for the new tests. Commit and push.

### Task 4: The switch

One task, by D14. The order of its steps keeps `dotnet build` passing after each; the suite is green at its end.

**Files:**
- Modify: `V32/LineEndings.cs` (`Stored = "\r\n"`); `V32/SourceBounds.cs`, `SourceIntake.cs` (bounds counted after the conversion, R353); the publish path that reports faults (`SourceParser.cs`, `SourceExpressions.cs`, `Templates/DialectRules.cs`, `ResolveSentences.cs`) calls `LineEndingChecks`; `Templates/AgentTurn.cs` (`Finish` calls `ModelBoundary.Reply` and `ReplyValue` first; `HashVersion`); `Run/RecordRows.cs` (`NodeHashVersion`, `DeliverableHashVersion`); `Harness/OfflineHost.cs` (`ModelBoundary.Sent`); `src/Consultologist.Api/V32/RunAgentNodeV32Activity.cs` (`Sent`, `SentSchema`); `V32JobStarter.cs` (`ArrivalText` after `NormalizeInputs` and on each profile field; `EffectiveInputHash`); `V32/Run/RunInputsBuilder.cs`; `src/Consultologist.Api/Workflow/ConsultGenerationProvenance.cs` (three constants `…At32`: 8, 5, 8)
- Modify: `WorkflowPackageMigration31To32.cs` (D4's order, held by the test `TheStepList_EndsWithTheDerivedStep_59a_59b_AndTheWrite`), `tests/V32Scaffold/Raised.cs`, `scripts/migrate-workflow-package.cs`; the three submodule pins; `tests/V31ContractsTests.cs` lines 93 to 96 (R358: the main ladders end 7, 4 and 7, and nothing is said of `preview`; `V32ContractsTests` asserts `preview` holds 8, 5 and 8), `tests/V32ContractsTests.cs`
- Modify, tests: `tests/V32Renames/Stage2DifferencesTests.cs`, `RenamesDifferences.cs` (`LineEndings` list); every `tests/V32*` folder (D13), their goldens and the 22 snapshots
- Create: `tests/V32Run/NoLoneLineEndingTests.cs`, `tests/V32Scaffold/GoldenLineEndingsTests.cs`, `tests/V32Scaffold/SharedDoorsTests.cs`, `tests/V32Engine/InputsOnArrivalTests.cs`, `tests/V32Engine/OutsideADocumentTests.cs`

**Interfaces:**
- Consumes: Tasks 2 and 3.
- Produces: `RenamesDifferences.LineEndings`, a closed list: `text` (every string, compared with `LineEndingMap.Apply` of 31's); `hash` (by `LineEndingHashes`, R348); `offset` (the four members of R349); `size_of_a_text` (the value of a rule step 59b listed, and a value that read it; R199); `hash_definition_numbers` (7, 4, 7 to 8, 5, 8).

- [ ] **Step 1:** Write the failing tests.
  - The comparison, in `Stage2DifferencesTests`: 31's results under the name map and then `LineEndingMap`; each difference must be in area 01's lists or classified as exactly one `LineEndings` entry; `dag.mmd` is compared under both maps, no longer byte for byte. The two of *Review Focus* 5.
  - A run: *Review Focus* 1; `ALoopsContent_JoinsWithTwoCrLf`; `AnInlineReply_LosesOneFinalEnding_OfAnyKind`; `AMarkerAloneOnItsLine_IsFound_WhateverTheReplysEndings`; `TheReplyHash_IsOfTheConvertedReply`; `ADeliverablesHash_IsTheHashOfItsBytes`; `TheStubbedRun_And_TheHostsRun_ConvertAlike`; `Size_CountsABreakAsTwo`; `Cat_In_StartsWith_EndsWith_HasWord_AreOrdinal_OnCrLfText`; `Dot_StillStopsAtBothCharacters`; `TheDialectsWhiteSpaceRules_OnCrLfText`, one row for each rule of 31 part 05 § 2.6, the `~` marker and the dropped final ending among them (N34).
  - Publish: `Intake_AnLfFile_And_ACrLfFile_GiveOneSourceHash` (E19); `Intake_ALoneCr_IsRefused_S01015`; one refusal test for each of D12's three sentences (from `plan-21` on these three are built with its helper `Faulted.Of`, which formats the package and then puts in the one fault; `plan-21` moves them); `ADescriptionOver500_CountedWithCrLf_IsRefused` and `AByteBound_IsCountedAfterConversion`, with an `\n` and a `\r\n` upload of one file refused alike (R353); `ARegistryFormat_IsReadFromACrLfFile`; `ATestsInput_Reply_And_ExpectedText_AreConverted` (R245).
  - Arrival and the Api: `ATypedInput_AnExtractedDocument_AnEmailBody_AFormsAnswer_APreviousRun_AreCrLf`; `AProfilesSignature_IsCrLf_InTheDocument` (R350); `A32Job_SaysDefinitions8_5_8`; `TheWorkedValues_OfHashDefinitions_AreReproduced`; *Review Focus* 4; `TheEmailsOwnBody_AnAlert_And_JoinedRefusals_AreCrLf` (R344); `TheDiagram_IsCrLf` (R345); `IndentedJson_IsCrLf_OnAnyPlatform`; `ThePdf_And_TheDocx_OfACrLfDocument_HoldThe31Text` (the shared writers; a failure is a **block**).
  - Goldens: `GoldenLineEndingsTests` (D9).
- [ ] **Step 2:** Flip `Stored`. Wire the checks, the boundary, the arrival conversions and the hash numbers; build. Wire the rewriter's steps and the write; build. Move the pins and change the two contract tests.
- [ ] **Step 3:** Convert the copied tests (D13). Regenerate the 22 snapshots with the script, then every golden with `GOLDEN_UPDATE_V32=1`, and read the diff by D9.
- [ ] **Step 4:** Full suite. A difference in no list, a hash in no class, or a golden change D9 does not name is a **block**: nothing is added to a list without the owner. Commit and push.

### Task 5: The proof on the pushed head

- [ ] **Step 1:** Export conformance with `CONFORMANCE_EXPORT_V32`, push the package-format checkout's `m40-build`, re-pin.
- [ ] **Step 2:** In a fresh clone of the pushed branch, with submodules, run `git ls-files --eol -- 'tests/V32*/Golden'` and the same in `v32/conformance/`. Expected: each file with a line break shows `i/crlf` and `w/crlf`, with the attribute `-text`; none shows `i/lf` or `i/mixed`. Run the full suite there, then `.github/scripts/run-e2e.sh`. A red result that is green in the working tree is a **block**.
- [ ] **Step 3:** Record this commit's hash in `docs/customizable-workflow/package-format-v32/index.md` as the line-ending proof, with the count of fixtures, the count of hashes in each class, and the differences found (none outside the lists). Say there that area 03 deletes `Stage2DifferencesTests`, `LineEndingMap`, `LineEndingHashes`, the name map and `RenamesDifferences`. Commit and push.

### Task 6: The Web, the documents and the pull request

**Files:**
- Modify: `tests/Consultologist.Web.E2E.Tests/Fixtures32.cs`, `Create32E2ETests.cs`, `History32E2ETests.cs`, the 32 package view's browser tests; `tests/Consultologist.Web.Tests/`; `docs/customizable-workflow/engine-v32.md`, `package-format-v32/index.md`; `external/consultologist-package-format/package-format-v32.md`; `consultologist-provenance/provenance-record.md`

- [ ] **Step 1:** Browser tests: `ATextWithCrLf_IsDrawnWithOneBreakEach` (History and the run view); `ATypedNote_IsSentAsTheBrowserGivesIt`; `ADiagramWithCrLf_IsDrawn`, which gives the page's Mermaid a 32 fixture's stored `dag.mmd` and counts the same nodes as for its `\n` form (R345). Render tests of the first two. Expected: pass with no change to the Web (D11); a failure that needs one is a **block**.
- [ ] **Step 2:** Write the documents: the stored form and the one exception; the three numbers; that the comparison with 31 is kept through this area and deleted in the next (R340); that a package kept in git needs no change (R342); the refusals an author can meet before the formatter exists.
- [ ] **Step 3:** Full build and suite; `.github/scripts/run-e2e.sh`; each check script. Open the pull request with the runbook's body. Under *Goldens to review*: each kind with its count and D9's statement. Under *Decisions made during build*: the proof's commit, every notice's and sentence's wording, each hash's class, and each test converted by hand.

---

## Not in this plan

- **The formatter** and "an unformatted file" (slice 2, P42); whether a file with `\n` is unformatted is its plan's.
- **A macro's `question` and `classifier.body`** (slice 3): their joins use `LineEndings.Join` when they are built (R199).
- **Detector offsets** in the stored form (slice 2; P20).
- **The converter** and extraction's own text (area 03); this plan converts what the shared extractor already returns. Area 03 also deletes the comparison with 31 (R340).
- **`transcript_text`** (R14) and **the locale**, step 60a (slice 1, R210).
- **Copy, and what a selection holds** (R288, R301; slice 5).
- **Storage 13** and the record's names (slice 5).
- **The packages' own repository** (R342).
- **The same measurements on an open-weight model** (N3 of part 10; W5).

## Verification (end to end)

1. The build, the suite and the browser suite are green on the pushed head and in a fresh clone; `V31FrozenTests` passes with its hash unchanged.
2. `NoLoneLineEndingTests`, `ModelBoundaryTests`, `NoBareLineBreakTests`, `GoldenLineEndingsTests` and `Stage2DifferencesTests` pass.
3. `scripts/migrate-workflow-package.cs --to 32 <a 31 fixture>` writes only `\r\n`; `check-workflow-package-v32.cs` on the result exits 0; publishing the folder and publishing its upload give one `sourceHash` (R142).
4. The owner's, on dev: the named fixture is run; the downloaded document's SHA-256 is its row's `composedHash`.

## Not verified while planning (the builder reports, and stops where noted)

- Counted 2026-12-25: in the fixtures' JSON files one string holds a line break (a snapshot's signature), and no line of an array does, so R356's split is tested on an inline package.
- Every file under `V32/` that writes or reads a line ending: the lists come from two searches of 31's tree. `NoBareLineBreakTests` finds the rest; a site it finds that no row of the table covers is a **block**.
- Measured 2026-12-25 (`lineending-libraries-measurement.md`, in the planning folder): Markdig 0.41.3 gives the same tree and HTML for `\r\n` text as for `\n` (615 texts); Scriban 7.2.5's `~` and `-` treat `\r\n` as one line end (18 hand-written templates, 278 fixture files); Mermaid 12.3.0 draws the seven golden diagrams from `\r\n` text with the same boxes, edges and labels. Not run: 31's own template context and renderers, and the PDF and DOCX writers, all shared. If one gives a different output for `\r\n` text, that is a **block**: shared code is not changed here.
- Whether a structured reply's hash covers its raw text or its value. 31's choice is kept; the builder states which.
- Each hash's class in `LineEndingHashes`: the table in Task 3 is a starting point, read from `hash-definitions.md` and the reviewer's notes, not from every hash's code.
- Mermaid's SVG is not the same byte for byte for two runs of one text, so `ADiagramWithCrLf_IsDrawn` compares counts and labels, as Task 6 says.
- Which diagram writer the Web uses for a 32 package (`V31PackageView.razor:3,106` runs 31's in the browser).
- Whether `resolve.json`, `lock.json` and `publish.json` are stored in canonical form with no line ending of their own.
- Whether Durable's history or Table Storage changes a `\r\n` in a stored string.
- Whether any public package holds a lone `\r`. No fixture file under `migrated/` or `hand-edits/` holds a `\r` at all (searched).
- How many fixture rules take `size` of a text, and the exact count of test files to convert.
- That areas 00 and 01 are built as their plans say: the names of the V32 golden folders, whether the scaffold copied `tests/V31Run/Golden/.gitattributes`, and that `PlanRunner.Loops.cs:620`'s heading left with area 01.

## Revisions (2026-12-25, after the independent review)

| What | Change |
|---|---|
| The open points N1 to N8 | ruled: R340 to R347 |
| The comparison with 31 | kept for this area and tightened: hashes by class (R348), offsets worked out (R349) |
| Profile fields | converted on arrival (R350) |
| A line break in any string of a package | refused, and rewritten by step 59a (R351) |
| The pattern rule | stated on the parsed pattern, with its table (R352) |
| Caps, structured replies, what a model is sent | R353, R354, R355 |
| A line of an array holding a break; a file over a byte bound; the two guards of 31's contract | R356, R357, R358 |
| The task order | every task ends green: git attributes; routing with the value unchanged; the new pieces unwired and the contracts unpinned; one switch; the proof; the Web |
| Git | attributes first, a copied `eol=lf` file replaced, a check on a fresh clone |
| Goldens | written wholly with `\r\n`, so no golden has a body apart from its framing |
| The contract tests | `V31ContractsTests` and the provenance check script no longer assert an empty `preview` |
| Copied tests | converted with one helper and a rule (D13) |
| Sites added | profile fields, the final ending a unit drops, merged descriptions, expected `text` hashes, the offline host, two splits on `\n`, indented JSON, the email's body and `Fenced`, alerts, joined refusals, the diagram writer |
| The source test | widened to every literal, `AppendLine`, `Environment.NewLine`, `WriteIndented` and literals that span lines, in both trees |
| R344 and R345 | given files, tests and a browser test of a `\r\n` diagram |

## Revisions (2026-12-27, cross-plan pass after the third read)

| Source | Change |
|---|---|
| Area 11's third read, finding 5 | The three line-break refusal tests are noted as rebuilt with `plan-21`'s `Faulted.Of`; nothing this plan builds changes |

## Revisions (2026-12-28, after the fourth independent read, across the plans)

| Source | Change |
|---|---|
| The across-plans read, finding 1; R960 | D4 says the tail stays last as later plans add steps, with a test of the step list's end. The order as built by this plan is unchanged |
| R993, R994 (2026-12-28) | Owner actions point to plan 01's one list; once pinned, this file changes only on the owner's word |
