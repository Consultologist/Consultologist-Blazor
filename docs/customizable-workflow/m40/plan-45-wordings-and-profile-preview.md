# specVersion 32 the wordings and the Profile preview Implementation Plan (Milestone 40, area 20, second pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 20 in one plan. The owner ruled its sixteen points (R810 to R825), and R813 cut the area into four pull requests; this is the second. An independent reviewer, who did not write the draft, then read it against the sources; its findings are applied, and the owner ruled the nine points it raised (R826 to R834). A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27, and the owner ruled the points that reading raised (R869, R870). The section *Revisions* at the end lists what changed. Nothing of 32's code exists, so every line number is 31's, read on `m40-planning`.

## Context

Area 20 is four pull requests (R813): `plan-44-public-pins-and-packages.md`, this plan, `plan-46-lists-contracts-and-release.md` and `plan-47-refusal-below-32.md`. **The owner's runbook is in `plan-46`.**

This plan holds two things that earlier plans carried to area 20:

- **The Profile card's letter preview** (R757). `plan-38` moved two of the Web's three preview call sites to the job's version and left the third, the letter-details card, at 31.
- **The ruled wordings applied** (R760). `plan-41` gathers every drafted sentence in one list. The owner rules the wordings at a sitting of the owner's choosing (R85, R87). This plan applies what was ruled, in one change.

The two tasks are in that order on purpose (R816). **With no sitting held, Task 2 is a block and the pull request is opened with Task 1 alone.** The other three plans do not wait for it, and neither does the switch unless the owner says so.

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
| `plan-41`'s index names, for each row, the file its built text is in, and a test holds each file to the index | read, `plan-41-sentence-list.md`, lines 127 and 132 |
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

## Owner actions (not tasks)

The runbook is in `plan-46`. This plan's own:

1. **Hold the sitting on `sentence-review.md`** when wanted (R85, R87), and say when it is done. Until then Task 2 stays blocked.
2. **If the sitting is held after this pull request has merged,** Task 2 is built as a pull request of its own on the same plan.

## Review Focus

1. **A preview that is not how the letter will be made** → `AnEngineAdmitting32_PreviewsAt32`, `AnEngineAdmittingBoth_PreviewsAt32`, `AGridTable_IsDrawnInThePreview_At32_AndNotAt31` (Task 1).
2. **Today's Profile changed for an engine at 31** → `AnEngineAdmitting31Only_PreviewsAt31`, **a guard: it passes before and after** (Task 1).
3. **A wording applied that the owner did not rule, or a ruled one missed** → `EveryRuledWording_IsWhatTheCodeSays`, `NoRowWithoutARuling_IsChanged` (Task 2).
4. **A sentence changed in one place and not another** → `plan-41`'s `EveryListedFile_YieldsTheRowsTheIndexCounts`, turned to the ruled texts (Task 2).

---

### Task 1: The letter preview at the engine's version

**Files:**
- Modify: `src/Consultologist.Web/Shared/Profile/LetterDetailsCard.razor` (`:90`, `:99`, `:119`: the constant becomes a parameter, `PreviewSpecVersion`, whose default is 31), `src/Consultologist.Web/Pages/Profile.razor` (`:892`, `:1656`: the parameter set to 32 when the engine admits 32)
- Test: `tests/Consultologist.Web.Tests/LetterDetailsProfileTests.cs`, `tests/Consultologist.Web.E2E.Tests/Profile32E2ETests.cs`

**Interfaces:**
- Consumes: `MarkdownPreview.Render(string, int)` with `Pipeline32` behind 32 (`plan-38`); Profile's read of the engine's admitted versions (`plan-42`).
- Produces: `LetterDetailsCard.PreviewSpecVersion` (`[Parameter] int`, default 31).

- [ ] **Step 1:** Failing tests: Review Focus 1, with a fictional signature that holds a grid table; `ACardRenderedAlone_PreviewsAt31`. Review Focus 2's guard is listed and left as it is.
- [ ] **Step 2:** Implement. Run; full suite; `run-e2e.sh`.
- [ ] **Step 3:** Open the pull request into `m40-build`. It says: Task 2 is blocked until the sitting, if it is; and D2. Commit.

### Task 2: The ruled wordings applied

**Blocked until the owner says the sitting is held.** The builder then reads `docs/customizable-workflow/package-format-v32/sentence-review.md`.

**Files:**
- Submodule: `external/consultologist-package-format` on `m40-build`, `v32/sentences.json` (pushed and not pinned first; pinned in this task's last commit)
- Modify: each constant, markup file and golden that `sentence-review.json` names for a row with a ruled wording; `sentence-review.md` and its index (each applied row marked as built with its new text)
- Test: `tests/V32Scaffold/SentenceReviewTests.cs` (`plan-41`, Task 1's file list)

- [ ] **Step 1:** **Block if any row the owner ruled "change" has no ruled text,** naming the rows. A row ruled "clear" is left.
- [ ] **Step 2:** Failing tests: Review Focus 3 and 4. `EveryRuledWording_IsWhatTheCodeSays` reads each ruled text from the list and finds it in the file the index names.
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
- Whether a golden holds a sentence in a form the index's `built` text does not match (white space, escaping). If so, Task 2 is a **block** for that row.
- The branch name against factoryctl.

## Names this plan invents

The parameter `PreviewSpecVersion`; `EveryRuledWording_IsWhatTheCodeSays`, `NoRowWithoutARuling_IsChanged` and the other test names; the branch `m40-area-20b`. None is checked against factoryctl.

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
