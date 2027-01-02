# specVersion 32 the wordings and the Profile preview Implementation Plan (Milestone 40, area 20b: the second pull request of area 20)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-27 in planning. It is not approved.** A first draft held all of area 20 in one plan. The owner ruled its sixteen points (R810 to R825), and R813 cut the area into four pull requests; this is the second. An independent reviewer, who did not write the draft, then read it against the sources; its findings are applied, and the owner ruled the nine points it raised (R826 to R834). A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27, and the owner ruled the points that reading raised (R869, R870). A third independent reader read it on 2026-12-27 as revised and found one gap, in Task 2; it is corrected. A fourth independent reader read it on 2026-12-28 and found one more, also in Task 2: where its contract commit stands against the runbook's two contract releases; it is stated. A fifth independent reader read it on 2027-01-02; its findings are applied, and the owner ruled its points (R1043, R1048). The section *Revisions* at the end lists what changed. Nothing of 32's code exists, so every line number is 31's, read on `m40-planning`.

## Context

Area 20 is four pull requests (R813): `plan-44-public-pins-and-packages.md`, this plan, `plan-46-lists-contracts-and-release.md` and `plan-47-refusal-below-32.md`. **The owner's runbook is in `plan-46`.**

This plan holds two things that earlier plans carried to area 20:

- **The Profile card's letter preview** (R757). `plan-38` moved two of the Web's three preview call sites to the job's version and left the third, the letter-details card, at 31.
- **The ruled wordings applied** (R760). `plan-41` gathers every drafted sentence in one list. The owner rules the wordings at a sitting of the owner's choosing (R85, R87). This plan applies what was ruled, in one change.

The two tasks are in that order on purpose (R816). **With no sitting held, Task 2 is not built. This is not a block of the build runbook:** the session does not label the area issue `needs-decision`, since that label would stop the driver before this pull request is merged and before `plan-47` and `plan-46` are started. It opens the pull request with Task 1 alone and says in it that Task 2 waits. **The session knows the sitting is held only from the owner's own comment on the area issue;** with no such comment it is not held. The other three plans do not wait for it, and neither does the switch unless the owner says so.

**What waits on the sitting, and what does not** (R85, R760, R839; the sitting was not held as of 2027-01-02, `SESSION-LOG.md`):

- **Waits: all of Task 2, and nothing else in this plan.** Its four steps; its four tests and the turning of `plan-41`'s `EveryListedFile_YieldsTheRowsTheIndexCounts`; the commit to `v32/sentences.json` in the package-format contract, and its pin; Owner actions 1 to 3.
- **Does not wait:** Task 1, its pull request and its report for R986; plans 44, 46 and 47; the switch, unless the owner says so (R816).
- **A sitting held after this pull request has merged** (R842): this area is built by then, and the driver never starts a built area again. Task 2 is then built as area `20e`, under a plan file of its own (R1048; Owner action 2).
- **Task 2 applies a ruled wording only to a row that has a `file`.** A sentence whose code is not built when the sitting is held is only in the document's section *Not found* (`plan-41`), with no `file`, and Task 2 cannot apply a ruling for it. **The refusal below 32 is the case (R839):** its code and its row are `plan-47`'s, built after this plan, and so is `plan-47`'s history line (R970). **So the owner's ruling on R839's sentence is applied by no task of this plan unless the sitting is held after `plan-47` has merged.** Then every row has a file, and Task 2, in its own area, applies it with the rest. At an earlier sitting a ruling for such a row is left in the document; Task 2 lists each such row in its pull request as ruled and not applied; and what `plan-47`'s builder does with a ruling it finds there is `plan-47`'s to say (its section "The draft sentence").
- **For the sitting, on R839's sentence.** Its row in `clinician-sentences.md` ("new (added 2026-12-25)") holds two candidates. **The first names the package and its version** ("This workflow (\<package\>@\<version\>) is in an older format…"). The refusal also goes to an email sender, and an account's package name is made from the account's id (R973), so the first candidate cannot go to an email sender as it stands. The owner has this beside the row when choosing.

**When the wordings can reach a release** (the fourth read, finding 8; `plan-46`'s runbook, R946, R961). Task 2 changes `v32/sentences.json` in the package-format contract, and that contract is released twice by the runbook: at step 3, with 32 a preview, and at step 10, with 32 supported. A published contract version is never changed. So:

- **Task 2 merged before runbook step 3:** the ruled wordings are in the first release. Nothing more is needed.
- **Merged after step 3 and before step 10:** the engine's pin is by then a released commit on the contract's `main`, which is not an ancestor of a new commit on its `m40-build`, and the driver refuses such a pin (`BUILD-RUNBOOK.md`, "Other repositories"). The owner commits a new number to `spec-versions.json` on the contract's `m40-build`, merges it into its `main` again (the merge is the publish, R1011; `plan-46`, D27), and moves the engine's pin; `plan-46`'s branch is then brought up to `m40-build`'s head by a build session, with a merge (its runbook step 6; R1040), before the dev run.
- **Merged after step 10:** the wordings are a contract release of their own, under a new number, with a new release of the engine. Only the owner makes either.

The builder does none of these; the pull request of Task 2 says which case it is in, by what the owner tells the session.

The build is run by factoryctl into `m40-build`, as area `20b` on branch `m40-area-20b` (R1012: the second plan of an area takes the area's id with a `b`; `plan-44` is `20`, `plan-46` `20c`, `plan-47` `20d`). The build's runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, that runbook wins.

**Not this plan's:** rewording anything; holding the sitting; the notes of `plan-42` (R791, R800), which already follow what the engine admits; any deploy.

**Goal:** the letter-details card previews as a new letter will be made, and every sentence the owner ruled reads in the code as the owner ruled it.

**Architecture:** the card takes the version to preview at as a parameter, which Profile sets from what the engine admits. The wordings are applied from `sentence-review.md` by hand, in one change, with a test that holds the code to the list.

**Tech Stack:** .NET 10, Blazor WebAssembly, bUnit, Playwright, xUnit. No new package.

**Spec:** `docs/customizable-workflow/m40/design-rulings.md` R85, R87, R751, R757, R760, R800, R816, R817, R839, R842, R970, R973, R986, R1012, R1040, R1043, R1048; `plan-38-grid-tables.md`, "The Web's three call sites"; `plan-41-sentence-list.md`; `plan-42-picker-check-and-notes.md`, its notes task.

## Read for this plan (2026-12-27)

| Fact | Basis |
|---|---|
| The card previews through a constant, 31, at two call sites | read, `src/Consultologist.Web/Shared/Profile/LetterDetailsCard.razor:90, 99, 119` |
| Profile draws the card with one parameter beside the signature, `Previews` | read, `src/Consultologist.Web/Pages/Profile.razor:892` |
| Profile reads what the engine admits once, as a boolean for 31 | read, `Profile.razor:1656`; `plan-42` changes this gate to "31 or 32" |
| `plan-41`'s index names, for each row, the file its built text is in, and a test holds each file to the index | read, `plan-41-sentence-list.md`, its *Files* list and Task 1 |
| A row of `plan-41`'s index is `{ id, audience, source, file, built, ruling, ruledText }`, the last two `null` as `plan-41` builds them. Its document has, for each row, the wording as built, "a proposed wording, if any", and two columns left empty for the sitting, `Ruling` and `Ruled wording`. A sentence a plan drafted that the code does not hold is a row of the document's last section, *Not found*, and has no `file` | read again 2027-01-02, `plan-41-sentence-list.md`, "For each row", "The two reconciliations" and Task 1's *Files* list |
| The refusal below 32 has two candidate wordings in one row of `clinician-sentences.md`; the first names the package and its version | read, `clinician-sentences.md`, the row "new (added 2026-12-25)"; R839 |
| In the build a **block** means: label the area issue `needs-decision` and end the session. The driver reads that label before it looks for a pull request, and stops | read, `BUILD-RUNBOOK.md`, "When the plan does not settle something"; read by the fifth reader, factoryctl's `03-build-model.md` |
| factoryctl refuses one plan file for two areas: an area's `path` may be "no other area's plan (each area has its own file)" | read, factoryctl's `05-configuration.md`, `[areas.plans]` |
| The build runbook has a session work only inside its area's worktree, and blocks a plan that changes a page and names no browser test. The repository's `build/` folder is ignored by git | read, `BUILD-RUNBOOK.md`; `.gitignore` |
| `plan-01`'s three Web tests are "each the 31 test's fixture with `specVersion` 32", and passed against the Web with no source change | read, `plan-01-scaffold.md`, Task 12 and D10 |
| No fixture is known to hold a grid table | not checked; R809 rules own fictional text for such a test |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `scripts/m39-build/`, `AGENTS.md`, `CLAUDE.md`, `docs/customizable-workflow/package-format-v31/`.
- **The freeze:** nothing under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes. A ruled wording for a sentence that only frozen code says is listed in the pull request and not applied.
- **The builder words nothing.** A wording is the owner's ruled text, byte for byte.
- **The builder runs nothing on dev or in production,** and merges, tags, releases and deploys nothing.
- **Fictional text only** in every test.
- Commits are signed by the build user's key and their subjects follow the runbook's; nothing is merged, tagged, released or deployed by the session (`plan-03`'s Global Constraints).
- **Every task ends green** (R331, R332): `dotnet build Consultologist.sln`, `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"`, and `.github/scripts/run-e2e.sh` (run, never edited), since both tasks change the Web.
- **Held state:** "build waits for 0.4.0" (R265).

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | The card previews at 32 when the engine admits 32, and at 31 otherwise | R757, R817 |
| D2 | An account still on a 31 package of its own then sees a 32 preview after the switch. The plan says so and adds no second preview | R817 |
| D3 | The preview task comes first. With no sitting held the wordings task is not built, and that is not a block of the build runbook: no `needs-decision` label, and the pull request is opened with Task 1 and merged as any other | R816; the fifth read, finding 1 |
| D4 | The wordings are applied in one change: `sentences.json`, the constants, the markup, and the goldens that hold a sentence | R760 |
| D5 | The grid-table preview test uses its own hand-written fictional text | R809 |
| D6 | **Where a ruling is written.** The sitting's result is two columns of `sentence-review.md`, `Ruling` (`clear` or `change`, empty where the row was not ruled) and `Ruled wording` (the owner's text, for a `change` row). Whoever holds the sitting with the owner writes them there, at the owner's dictation; the builder never does. Task 2's first step copies them, byte for byte, into two members of each row of `sentence-review.json`: `ruling` (`"clear"`, `"change"` or `null`) and `ruledText` (a string, or `null`). The tests read the two members | the third read, finding 13; R85, R87 |
| D7 | A sitting held after this pull request has merged makes Task 2 an area of its own, `20e`, with a plan file of its own, since a built area is never started again and factoryctl refuses one plan file for two areas | R842; R1012; R1048; the fifth read, finding 1 |
| D8 | Task 2 applies a ruling only to a row with a `file`. A ruled row with none is listed in the pull request and not applied; R839's wording is applied here only at a sitting held after `plan-47` has merged | the fifth read, "What in plan 45 waits on the sitting" |
| D9 | R986's report is made inside the area's worktree, in a folder under the ignored `build/`, on `origin/main`'s Web and the three tests as `plan-01`'s pull request left them. What an old tab draws for 32's real shapes is not shown by it; the switch's runbook answers that at its step 13 (R1043), and this plan does not restate it | R986; R1043; the fifth read, finding 2 |

## Owner actions (not tasks)

The runbook is in `plan-46`. This plan's own:

1. **Hold the sitting on `sentence-review.md`** when wanted (R85, R87), and say on the area issue when it is done. Until then Task 2 is not built. **Held after `plan-47` has merged, every row has a file and every ruling can be applied; held earlier, the ruling on R839's sentence and on any other row still in *Not found* is applied by no task of this plan** (Context, *What waits on the sitting*). **At the sitting, R839's first candidate names the package and version and cannot go to an email sender as it stands.** **The sitting's result is written in the document's two columns `Ruling` and `Ruled wording`** (D6), by whoever holds the sitting with the owner. If `plan-41` built the document without those columns, they are added, empty, before the sitting.
2. **If the sitting is held after this pull request has merged** (R842, R1048), the owner adds an area of its own for Task 2, `20e` (R1048): a row in `BUILD-RUNBOOK.md`; its issue (`M40 build, area 20e: the ruled wordings applied`, label `m40-area`), on which the owner says that the sitting is held and where the runbook stands (Owner action 3); `sudo factoryctl add area m40 20e`; and `sudo factoryctl add plan m40 20e <path>`, where the path is **a plan file of its own** that holds this plan's Task 2 with the constraints, decisions D4, D6 and D8 and the *Not verified* lines it needs. factoryctl refuses this file for a second area. The planning agent writes that file when the sitting is held (R1048); no build session writes it. Held before area `20b` is built, Task 2 is built there.
3. **Tell the session that builds Task 2 where the runbook stands** (before step 3, between steps 3 and 10, or after step 10), and make the contract's number, its merge (which publishes it) and the pin move that case needs (*When the wordings can reach a release*).
4. **Before the build, and so first in time:** approve the plan once it is on `main`: `sudo factoryctl add area m40 20b`, then `sudo factoryctl add plan m40 20b <this file's path>`. The id is `20b` (R1012); `add plan` on `20` would replace `plan-44`'s pin. Create its issue (`M40 build, area 20b: the wordings and the Profile preview`, label `m40-area`).

## Review Focus

1. **A preview that is not how the letter will be made** → `AnEngineAdmitting32_PreviewsAt32`, `AnEngineAdmittingBoth_PreviewsAt32`, `AGridTable_IsDrawnInThePreview_At32_AndNotAt31` (Task 1).
2. **Today's Profile changed for an engine at 31** → `AnEngineAdmitting31Only_PreviewsAt31`, **a guard: it passes before and after** (Task 1).
3. **A wording applied that the owner did not rule, or a ruled one missed** → `EveryRuledWording_IsWhatTheCodeSays`, `NoRowWithoutARuling_IsChanged`, `TheIndexsRuledText_IsTheDocumentsByteForByte`; the pull request's diff of `sentence-review.json`, where `built` changes on `change` rows only; each ruled row with no `file` listed as not applied (Task 2).
4. **A sentence changed in one place and not another** → `plan-41`'s `EveryListedFile_YieldsTheRowsTheIndexCounts`, turned to the ruled texts; the browser test `ARuledSentence_ReadsOnItsPage_AsRuled` (Task 2).
5. **The build stopped by a sitting that was not held** → Task 1's pull request is opened with no `needs-decision` label on the area issue (Task 1, Step 3).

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
- [ ] **Step 3:** Open the pull request into `m40-build`. It says: that Task 2 waits for the sitting, if the owner has not said on the area issue that it is held (**the issue is not labelled `needs-decision` for it**); and D2. **It also reports what the Web on `main` before Milestone 40 shows for a 32 package and a 32 job** (R986), since a tab open since before the runbook's step 4 keeps that Web. The method (D9), all of it inside the area's worktree and none of it committed: in a new folder under the ignored `build/`, the builder writes out the repository's tree as `plan-01`'s pull request left it on `m40-build` (its merge commit, found in `m40-build`'s history by area `00`'s pull request (branch `m40-area-00`)), which holds the three Web tests of `plan-01`'s Task 12 (`A32Package_OpensReadOnly`, `A32Input_IsDrawnFromItsFormat`, `A32Run_ShowsItsRecord`); replaces that copy's `src/Consultologist.Web` with `origin/main`'s; builds the Web's test project there; and runs the three tests by name. The report names both commits and lists each result; a copy that does not build is a result and is reported as one. **It says what the report does not show:** the three tests use 31's fixtures marked 32, so they do not show what an old tab draws for 32's real shapes; the switch's runbook covers that at its step 13 (`plan-46`; R1043). A failure is reported to the owner, not patched. Commit.

### Task 2: The ruled wordings applied

**Not built until the owner says, on the area issue, that the sitting is held** (Context: this is not a block of the build runbook, and no label is set for it). Built in this area when that is said before this area's session starts; otherwise in area `20e`, from a plan file of its own (Owner action 2). The builder then reads `docs/customizable-workflow/package-format-v32/sentence-review.md`.

**Files:**
- Submodule: `external/consultologist-package-format` on `m40-build`, `v32/sentences.json` (pushed and not pinned first; pinned in this task's last commit). **After runbook step 3 the pin this task needs is one the driver refuses until the owner has merged the contract again, which publishes it** (*When the wordings can reach a release*); the builder then stops with the commit pushed and not pinned, and says so
- Modify: `sentence-review.json` (each row's `ruling` and `ruledText`, which `plan-41` built as `null`, are filled, D6, copied from the document's two columns); each constant, markup file and golden that `sentence-review.json` names for a row whose `ruling` is `change`; `sentence-review.md` and its index (each applied row's `built` set to its `ruledText`)
- Test: `tests/V32Scaffold/SentenceReviewTests.cs` (`plan-41`, Task 1's file list); the version-32 browser test file of the page that draws the row chosen below (`tests/Consultologist.Web.E2E.Tests/`, one of `plan-01`'s five `…32E2ETests.cs` files, or a new one beside them where the page has none)

- [ ] **Step 1:** Copy the document's `Ruling` and `Ruled wording` columns into each row's `ruling` and `ruledText` (D6). **Block if the document has no such columns, or if any row whose `ruling` is `change` has no ruled text,** naming the rows. A row ruled `clear`, and a row with no ruling, is left as built. **A ruling written against a row of *Not found*, which has no row in the index and no `file`, is not copied and not applied** (D8): the builder lists each such row for the pull request, R839's among them if it is one.
- [ ] **Step 2:** Failing tests: Review Focus 3 and 4. `EveryRuledWording_IsWhatTheCodeSays` reads each `ruledText` of a row whose `ruling` is `change` and finds it in the file the row's `file` names. `NoRowWithoutARuling_IsChanged`: for each row whose `ruling` is `clear` or `null`, `ruledText` is `null` and `built` is still found in its file (a test cannot read the text a row had before this task; the pull request's diff of `sentence-review.json` shows that `built` changed on `change` rows only). `TheIndexsRuledText_IsTheDocumentsByteForByte` holds the two members to the document's two columns. **One browser test, `ARuledSentence_ReadsOnItsPage_AsRuled`:** for the first row in the index's order whose `ruling` is `change` and whose `file` is under `src/Consultologist.Web/`, the page that draws it shows the ruled text (the build runbook blocks a plan that changes a page and names no browser test). If no ruled row is drawn by the Web, no browser test is added and the pull request says so.
- [ ] **Step 3:** Apply, in one change. Regenerate the goldens that hold a sentence with `GOLDEN_UPDATE_V32=1` and read the diff: only sentences move. A ruled wording for a sentence in frozen code is listed and not applied. Run; full suite; `run-e2e.sh`.
- [ ] **Step 4:** The pull request lists each row: its id, the old text, the ruled text, the files changed. It also lists each ruled row that was not applied and why (frozen code; no `file`, D8), names the browser test's row or says that no ruled row is drawn by the Web, and says which case of *When the wordings can reach a release* it is in. Commit.

---

## Verification (end to end)

1. Build and suite green at each task's end; `run-e2e.sh` green; `V31FrozenTests` green.
2. With a substitute engine that admits 32, the card draws a grid table; with one that admits 31 only, it reads as today.
3. After Task 2, no file holds a sentence that the list says was changed.
4. Nothing of this plan is verified on dev or in production by the build.

## Not verified while planning (the builder reports, and stops where noted)

- Anything of 32's code: `Pipeline32`, `MarkdownPreview.Render`'s second parameter after `plan-38`, Profile's gate after `plan-42`.
- How many rows the sitting will change, and whether any is said only by frozen code.
- That `plan-41`'s document is built with the two columns of D6 and its index rows with the two members; `plan-41` names all four since the cross-plan pass of 2026-12-27. Read again on 2027-01-02: `plan-41` builds the two columns empty and the two members `null`. If they are missing as built when the sitting is held, Owner action 1 adds them.
- Where the runbook stands when Task 2 is built; the owner says (Owner action 3).
- Whether a golden holds a sentence in a form the index's `built` text does not match (white space, escaping). If so, Task 2 is a **block** for that row.
- ~~The branch name against factoryctl.~~ **Answered (R1012):** an id such as `20b` is valid, the branch is `m40-area-20b`, and `add plan` on the first plan's id would replace that plan's pin (read by the fifth read's readers, factoryctl's `04-commands.md` and `05-configuration.md`).
- Whether the tree of `plan-01`'s merge commit builds with `origin/main`'s Web laid in (Task 1, Step 3). If it does not, that is the report's result; nothing is patched to make it build.
- What `plan-47` as built does with a ruling for its sentence that it finds in *Not found*; that plan was being revised when this one was (2027-01-02).

## Names this plan invents

The parameter `PreviewSpecVersion`; the columns `Ruling` and `Ruled wording` and the members `ruling` and `ruledText`; `TheIndexsRuledText_IsTheDocumentsByteForByte`; `EveryRuledWording_IsWhatTheCodeSays`, `NoRowWithoutARuling_IsChanged`, `ARuledSentence_ReadsOnItsPage_AsRuled` and the other test names. The area ids `20b` and `20e` and the branch `m40-area-20b` are R1012's.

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

## Revisions (2027-01-02, the fifth read)

| Source | Change |
|---|---|
| The fifth read, finding 1; R842 | "Task 2 is a block" is gone: with no sitting held Task 2 is not built, no `needs-decision` label is set, and the pull request opens with Task 1. A later sitting makes Task 2 area `20e` with a plan file of its own, which the planning agent writes then (R1048; factoryctl takes one plan file for one area). Context, D3, D7, Owner actions 1 and 2, Task 1 Step 3, Task 2, *Review Focus* 5 |
| The fifth read, finding 2; R1043 | R986 stands. The report's method is stated, inside the worktree (D9), with what it cannot show; the reload after step 4 is the switch runbook's step 13 and is cited, not restated |
| The fifth read, finding 3 | The stale fact row on `plan-41` is corrected: it builds the two columns and the two members, and Task 2 fills them. `NoRowWithoutARuling_IsChanged` asserts what a test can read. One browser test, `ARuledSentence_ReadsOnItsPage_AsRuled` |
| The fifth read, "What in plan 45 waits on the sitting" | Context says what waits (all of Task 2, nothing else) and what does not. A ruled row with no `file` is not applied (D8), so R839's wording is applied by no task of this plan unless the sitting follows `plan-47`'s merge. A note for the sitting: R839's first candidate names the package and version |
| R1012 | Area `20b`, its branch, its issue title and its two commands (Owner action 4) |
| R1040 | `plan-46`'s branch takes in a later `m40-build` by a merge |
| The fifth read's brief, on commits | The plan's own commit-subject form is replaced by `plan-03`'s wording and the runbook's subjects |
