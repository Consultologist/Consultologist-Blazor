# specVersion 32 the wordings and the Profile preview Implementation Plan (Milestone 40, area 20, second pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 20 in one plan. The owner ruled its sixteen points (R810 to R825), and R813 cut the area into four pull requests; this is the second. An independent reviewer, who did not write the draft, then read it against the sources; its findings are applied, and the owner ruled the nine points it raised (R826 to R834). A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27, and the owner ruled the points that reading raised (R869, R870). A third independent reader read it on 2026-12-27 as revised and found one gap, in Task 2; it is corrected. A fourth independent reader read it on 2026-12-28 and found one more, also in Task 2: where its contract commit stands against the runbook's two contract releases; it is stated. The section *Revisions* at the end lists what changed. Nothing of 32's code exists, so every line number is 31's, read on `m40-planning`.

## Context

Area 20 is four pull requests (R813): `plan-44-public-pins-and-packages.md`, this plan, `plan-46-lists-contracts-and-release.md` and `plan-47-refusal-below-32.md`. **The owner's runbook is in `plan-46`.**

This plan holds two things that earlier plans carried to area 20:

- **The Profile card's letter preview** (R757). `plan-38` moved two of the Web's three preview call sites to the job's version and left the third, the letter-details card, at 31.
- **The ruled wordings applied** (R760). `plan-41` gathers every drafted sentence in one list. The owner rules the wordings at a sitting of the owner's choosing (R85, R87). This plan applies what was ruled, in one change.

The two tasks are in that order on purpose (R816). **With no sitting held, Task 2 is a block and the pull request is opened with Task 1 alone.** The other three plans do not wait for it, and neither does the switch unless the owner says so.

**When the wordings can reach a release** (the fourth read, finding 8; `plan-46`'s runbook, R946, R961). Task 2 changes `v32/sentences.json` in the package-format contract, and that contract is released twice by the runbook: at step 3, with 32 a preview, and at step 10, with 32 supported. A published contract version is never changed. So:

- **Task 2 merged before runbook step 3:** the ruled wordings are in the first release. Nothing more is needed.
- **Merged after step 3 and before step 10:** the engine's pin is by then a released commit on the contract's `main`, which is not an ancestor of a new commit on its `m40-build`, and the driver refuses such a pin (`BUILD-RUNBOOK.md`, "Other repositories"). The owner merges the contract's `m40-build` into its `main` again, releases it under a new number, and moves the engine's pin; `plan-46`'s branch is then brought up to `m40-build`'s head by a build session (its runbook step 6), before the dev run.
- **Merged after step 10:** the wordings are a contract release of their own, under a new number, with a new release of the engine. Only the owner makes either.

The builder does none of these; the pull request of Task 2 says which case it is in, by what the owner tells the session.

The branch is written as `m40-area-20b`, into `m40-build`; the name is not checked against factoryctl. The build's runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, that runbook wins.

**Not this plan's:** rewording anything; holding the sitting; the notes of `plan-42` (R791, R800), which already follow what the engine admits; any deploy.

**Goal:** the letter-details card previews as a new letter will be made, and every sentence the owner ruled reads in the code as the owner ruled it.

**Architecture:** the card takes the version to preview at as a parameter, which Profile sets from what the engine admits. The wordings are applied from `sentence-review.md` by hand, in one change, with a test that holds the code to the list.

**Tech Stack:** .NET 10, Blazor WebAssembly, bUnit, Playwright, xUnit. No new package.

**Spec:** `docs/customizable-workflow/m40/design-rulings.md` R85, R87, R751, R757, R760, R800, R816, R817; `plan-38-grid-tables.md`, "The Web's three call sites"; `plan-41-sentence-list.md`; `plan-42-picker-check-and-notes.md`, its notes task.

## Read for this plan (2026-12-27)

| Fact | Basis |
|---|---|
| The card previews through a constant, 31, at two call sites | read, `src/Consultologist.Web/Shared/Profile/LetterDetailsCard.razor:90, 99, 119` |
| Profile draws the card with one parameter beside the signature, `Previews` | read, `src/Consultologist.Web/Pages/Profile.razor:892` |
| Profile reads what the engine admits once, as a boolean for 31 | read, `Profile.razor:1656`; `plan-42` changes this gate to "31 or 32" |
| `plan-41`'s index names, for each row, the file its built text is in, and a test holds each file to the index | read, `plan-41-sentence-list.md`, its *Files* list and Task 1 |
| A row of `plan-41`'s index is `{ id, audience, source, file, built }`; its document has, for each row, the wording as built and "a proposed wording, if any". **Neither holds a ruling or a ruled text** | read, `plan-41-sentence-list.md`, "For each row" and its *Files* list |
| No fixture is known to hold a grid table | not checked; R809 rules own fictional text for such a test |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md`, `docs/customizable-workflow/package-format-v31/`.
- **The freeze:** nothing under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes. A ruled wording for a sentence that only frozen code says is listed in the pull request and not applied.
- **The builder words nothing.** A wording is the owner's ruled text, byte for byte.
- **The builder runs nothing on dev or in production,** and merges, tags, releases and deploys nothing.
- **Fictional text only** in every test.
- **Signed commits, no AI attribution.** Subjects: `Web|Api|PackageFormat|Tests|Docs (M40 area 20): …`.
- **Every task ends green** (R331, R332): `dotnet build Consultologist.sln`, `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"`, and `.github/scripts/run-e2e.sh` (run, never edited), since both tasks change the Web.
- **Held state:** "build waits for 0.4.0" (R265).

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The card previews at 32 when the engine admits 32, and at 31 otherwise | R757, R817 |
| D2 | An account still on a 31 package of its own then sees a 32 preview after the switch. The plan says so and adds no second preview | R817 |
| D3 | The preview task comes first; the wordings task blocks with no sitting held, and the pull request is not held by it | R816 |
| D4 | The wordings are applied in one change: `sentences.json`, the constants, the markup, and the goldens that hold a sentence | R760 |
| D5 | The grid-table preview test uses its own hand-written fictional text | R809 |
| D6 | **Where a ruling is written.** The sitting's result is two columns of `sentence-review.md`, `Ruling` (`clear` or `change`, empty where the row was not ruled) and `Ruled wording` (the owner's text, for a `change` row). Whoever holds the sitting with the owner writes them there, at the owner's dictation; the builder never does. Task 2's first step copies them, byte for byte, into two members of each row of `sentence-review.json`: `ruling` (`"clear"`, `"change"` or `null`) and `ruledText` (a string, or `null`). The tests read the two members | the third read, finding 13; R85, R87 |

## Owner actions (not tasks)

The runbook is in `plan-46`. This plan's own:

1. **Hold the sitting on `sentence-review.md`** when wanted (R85, R87), and say when it is done. Until then Task 2 stays blocked. **The sitting's result is written in the document's two columns `Ruling` and `Ruled wording`** (D6), by whoever holds the sitting with the owner. If `plan-41` built the document without those columns, they are added, empty, before the sitting.
2. **If the sitting is held after this pull request has merged,** Task 2 is built as a pull request of its own on the same plan.
3. **Tell the session that builds Task 2 where the runbook stands** (before step 3, between steps 3 and 10, or after step 10), and make the contract merge, release and pin move that case needs (*When the wordings can reach a release*).

## Review Focus

1. **A preview that is not how the letter will be made** → `AnEngineAdmitting32_PreviewsAt32`, `AnEngineAdmittingBoth_PreviewsAt32`, `AGridTable_IsDrawnInThePreview_At32_AndNotAt31` (Task 1).
2. **Today's Profile changed for an engine at 31** → `AnEngineAdmitting31Only_PreviewsAt31`, **a guard: it passes before and after** (Task 1).
3. **A wording applied that the owner did not rule, or a ruled one missed** → `EveryRuledWording_IsWhatTheCodeSays`, `NoRowWithoutARuling_IsChanged`, `TheIndexsRuledText_IsTheDocumentsByteForByte` (Task 2).
4. **A sentence changed in one place and not another** → `plan-41`'s `EveryListedFile_YieldsTheRowsTheIndexCounts`, turned to the ruled texts (Task 2).

---

### Task 1: The letter preview at the engine's version

**Files:**
- Modify: `src/Consultologist.Web/Shared/Profile/LetterDetailsCard.razor` (`:90`, `:99`, `:119`: the constant becomes a parameter, `PreviewSpecVersion`, whose default is 31), `src/Consultologist.Web/Pages/Profile.razor` (`:892`, `:1656`: the parameter set to 32 when the engine admits 32)
- Test: `tests/Consultologist.Web.Tests/LetterDetailsProfileTests.cs`, `tests/Consultologist.Web.E2E.Tests/Profile32E2ETests.cs`

**Interfaces:**
- Consumes: `MarkdownPreview.Render(string, int)`, which for 32 reaches the grid-table pipeline only through `ConsultMarkdown.ForDocument` and its guard (`plan-38`; R890: `For(32)` gives 31's pipeline); Profile's read of the engine's admitted versions (`plan-42`).
- Produces: `LetterDetailsCard.PreviewSpecVersion` (`[Parameter] int`, default 31).

- [ ] **Step 1:** Failing tests: Review Focus 1, with a fictional signature that holds a grid table; `ACardRenderedAlone_PreviewsAt31`. Review Focus 2's guard is listed and left as it is.
- [ ] **Step 2:** Implement. Run; full suite; `run-e2e.sh`.
- [ ] **Step 3:** Open the pull request into `m40-build`. It says: Task 2 is blocked until the sitting, if it is; and D2. **It also reports what the Web on `main` before Milestone 40 shows for a 32 package and a 32 job** (R986), since a tab open since before the runbook's step 4 keeps that Web: the builder runs `plan-01`'s three Web tests (Task 12: `A32Package_OpensReadOnly`, `A32Input_IsDrawnFromItsFormat`, `A32Run_ShowsItsRecord`) against `main`'s Web in a scratch worktree, changing nothing there, and lists each result. A failure is reported to the owner, not patched. Commit.

### Task 2: The ruled wordings applied

**Blocked until the owner says the sitting is held.** The builder then reads `docs/customizable-workflow/package-format-v32/sentence-review.md`.

**Files:**
- Submodule: `external/consultologist-package-format` on `m40-build`, `v32/sentences.json` (pushed and not pinned first; pinned in this task's last commit). **After runbook step 3 the pin this task needs is one the driver refuses until the owner has merged and released the contract again** (*When the wordings can reach a release*); the builder then stops with the commit pushed and not pinned, and says so
- Modify: `sentence-review.json` (each row gains `ruling` and `ruledText`, D6, copied from the document's two columns); each constant, markup file and golden that `sentence-review.json` names for a row whose `ruling` is `change`; `sentence-review.md` and its index (each applied row's `built` set to its `ruledText`)
- Test: `tests/V32Scaffold/SentenceReviewTests.cs` (`plan-41`, Task 1's file list)

- [ ] **Step 1:** Copy the document's `Ruling` and `Ruled wording` columns into each row's `ruling` and `ruledText` (D6). **Block if the document has no such columns, or if any row whose `ruling` is `change` has no ruled text,** naming the rows. A row ruled `clear`, and a row with no ruling, is left as built.
- [ ] **Step 2:** Failing tests: Review Focus 3 and 4. `EveryRuledWording_IsWhatTheCodeSays` reads each `ruledText` of a row whose `ruling` is `change` and finds it in the file the row's `file` names. `NoRowWithoutARuling_IsChanged` holds each row whose `ruling` is `clear` or `null` to the `built` text it had before this task. `TheIndexsRuledText_IsTheDocumentsByteForByte` holds the two members to the document's two columns.
- [ ] **Step 3:** Apply, in one change. Regenerate the goldens that hold a sentence with `GOLDEN_UPDATE_V32=1` and read the diff: only sentences move. A ruled wording for a sentence in frozen code is listed and not applied. Run; full suite; `run-e2e.sh`.
- [ ] **Step 4:** The pull request lists each row: its id, the old text, the ruled text, the files changed. Commit.

---

## Verification (end to end)

1. Build and suite green at each task's end; `run-e2e.sh` green; `V31FrozenTests` green.
2. With a substitute engine that admits 32, the card draws a grid table; with one that admits 31 only, it reads as today.
3. After Task 2, no file holds a sentence that the list says was changed.
4. Nothing of this plan is verified on dev or in production by the build.

## Not verified while planning (the builder reports, and stops where noted)

- Anything of 32's code: `Pipeline32`, `MarkdownPreview.Render`'s second parameter after `plan-38`, Profile's gate after `plan-42`.
- How many rows the sitting will change, and whether any is said only by frozen code.
- That `plan-41`'s document is built with the two columns of D6 and its index rows with the two members; `plan-41` names all four since the cross-plan pass of 2026-12-27. If they are missing as built when the sitting is held, Owner action 1 adds them.
- Where the runbook stands when Task 2 is built; the owner says (Owner action 3).
- Whether a golden holds a sentence in a form the index's `built` text does not match (white space, escaping). If so, Task 2 is a **block** for that row.
- The branch name against factoryctl.

## Names this plan invents

The parameter `PreviewSpecVersion`; the columns `Ruling` and `Ruled wording` and the members `ruling` and `ruledText`; `TheIndexsRuledText_IsTheDocumentsByteForByte`; `EveryRuledWording_IsWhatTheCodeSays`, `NoRowWithoutARuling_IsChanged` and the other test names; the branch `m40-area-20b`. None is checked against factoryctl.

## Revisions

| Source | What changed from the first draft |
|---|---|
| R813 | One of four plans; the runbook is in `plan-46` |
| R816 | The preview task comes first, so the pull request opens without the sitting; the wordings task blocks alone |
| R817 | The preview uses 32 when both versions are admitted; an account on a 31 package of its own sees a 32 preview, said |
| R809 | The grid-table test uses its own fictional text |
| The check, finding 15 | `AnEngineAdmitting31Only_PreviewsAt31` labelled a guard |
| The check, finding 9 | The refusal's sentence of `plan-47` is on `plan-41`'s list like any other; this plan applies it only if the sitting ruled it |
| R842 | Ruled after the revision, as the plan already had it: a sitting held after this pull request has merged makes the wordings a pull request of their own |
| The second read (area 18's reader, finding 12) | `SentenceReviewTests` is in `tests/V32Scaffold/`, where `plan-41` puts it. The second read of this plan found nothing else to correct |

## Revisions (2026-12-27, after the third independent read)

| Source | Change |
|---|---|
| Finding 13 | Where a ruling is written is defined (D6): two columns of `sentence-review.md`, written at the sitting, and two members of each index row, `ruling` and `ruledText`, copied by Task 2's first step. Task 2's tests read the members; one more test holds them to the document. A stale line citation of `plan-41` is replaced by the section's name |
| The other findings of the third read | None bears on this plan. It cites no step number of `plan-46`'s runbook |
| The cross-plan pass after the third read | The preview's consumed line says how 32 reaches the grid-table pipeline (R890); `plan-41` now names the two columns and the two members |

## Revisions (2026-12-28, after the fourth independent read)

| Source | Change |
|---|---|
| Finding 8 | The wordings' contract commit is placed against the runbook's two contract releases (steps 3 and 10; R946): before step 3 it is in the first release; between them the owner merges, releases and re-pins the contract; after step 10 it is a contract release of its own. Task 2 says the builder stops with the commit pushed and not pinned where the driver would refuse the pin. Owner action 3 |
| R945 | `plan-46` is built last; a Task 2 merged after it is taken in by its runbook's step 6. This plan cites the runbook's steps 3, 6 and 10 |
| The other findings of the fourth read | None bears on this plan |
| R961 | The two contract releases this plan is placed against keep their steps (3 and 10); only the provenance contract's numbers changed, which this plan does not name |
| R986 | Task 1's pull request reports what `main`'s Web before Milestone 40 shows for a 32 package and a 32 job, by `plan-01`'s three Web tests run against it (`plan-46`, step 13 and "Not verified") |
