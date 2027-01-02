# specVersion 32 "a format is always named" Implementation Plan (Milestone 40, area 07b: area 07's second pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-25 in planning. It is not approved.** It was written from the inventory of an independent review of area 07's first draft, and was then read once, whole, by a second independent reviewer, whose own script confirmed its counts. That review's findings on this plan are applied, and the owner's rulings R479 to R502 are in place of every open point. The section *Revisions* at the end lists what changed. It was read again in the fifth read (2027-01-02); that read's findings and R1012 and R1021 are applied.

## Context

Area 07 is two pull requests, split by step number (`design-rulings.md`, R479, R492, R493):

| Pull request | Plan | Holds |
|---|---|---|
| first, area `07` | `plan-13-catalogues-and-using.md` | the catalogues, `using`, model pinning, step 39, and step 36: one `markdown` format |
| second, area `07b` (R1012) | **this plan** | steps 35, 35a and 35b: a format is always named |

At 31 a `format` member may hold a whole schema, written where it is used. At 32 it holds a name, or a named format narrowed where it is used, and nothing else (`formats.md`, #1426; part 02 § 1.1). An inline schema is refused at publish, on inputs and on nodes alike. The rewriter makes a format file for each inline shape and names it, and that is not a hand edit (R28).

The build is run by factoryctl as area `07b` of build `m40`, on branch `m40-area-07b`, into `m40-build`, after the first pull request is merged. The id is the plan's own (R1012): the second plan of an area takes the area's id with `b`. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** every `format` member of a 32 package is a name or a narrowed reference; publish refuses any other; a 31 package's inline formats become format files without asking; every loop, every list input and every fit that published at 31 still publishes; and no fixture's prompt, sent format, render, output or deliverable changes by one byte.

**Architecture:** one check in V32 publish, on every member that holds a format. Three rewriter steps, placed before step 36, so the files they make still hold 31's Markdown names and step 36 rewrites them with every other reference. Three places in the engine that looked for an inline list now open a name one level: the check of a flow node's declared format, the fit of a worked-out type, and the starter's test for a list input. A format's type hash covers its shape only (R497), so a shape that gains a name keeps its type hash; its full hash and the three package hashes move.

**Tech Stack:** .NET 10, xUnit, NSubstitute, bUnit, Playwright. No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/02-formats-and-inputs.md` § 1.1; `01-files-and-members.md` §§ 5, 8 and 14.1; `05-loops-functions-gates.md` § 5.3; `09-migration-and-switch.md` § 4.4 (steps 35, 35a, 35b) and § 14.3; `formats.md`, #1426; `open-decisions-proposals.md`, E57 and E64; `design-rulings.md`, R28, R81, R479, R492, R493, R497 to R501, R1012 and R1021; `names.md`, H22.

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes; `tests/V31FrozenTests.cs` holds it.
- **Shared code keeps 31's behaviour, with a test.** This plan expects to change none.
- **32 stays a preview.**
- **No exception to the rule.** A one-off enum and a "list of X" each need a format file (`formats.md`, #1426). A format file may still nest shapes within itself.
- **Two names fit only when they are the same name** (part 02 § 1.1; R498). A name is opened only where R498 and the flow node's check say so, and only one level.
- **The rewriter makes up no title.** Every file it makes has `"title": ""` (`names.md`, H22; part 09 § 4.4).
- **What a model is sent does not change.** No agent node of a fixture holds an inline format. `SentBytesTests` of the first pull request must pass unchanged; a difference is a **block**.
- **Fictional inputs only.** Commits are signed by the build user's key; nothing is merged, tagged, released or deployed by the session.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.

## What is built

### The rule

| Member that holds a format | At 31 and after the first pull request | After this plan | Ruling |
|---|---|---|---|
| `format` on an input, a node, a function parameter, a snippet, a macro, a renderer, a deliverable; `source.extract.format` | a name, a narrowed reference, or an inline schema | a name, or `{ "$ref": "<name>", <keywords> }`, with `title` and `description` allowed beside the `$ref` as part 01 § 14.1 has it; any other object is refused at publish | part 02 § 1.1; `formats.md`, #1426 |
| An `if` or `case` node whose bodies return different formats | an inline union in `format` | the name of a format file with `anyOf` at its root; where every body returns one format, the node names that format | E57 |
| A check loop's `format` | an inline list of `check_result` | the name `check_results`, a format file of the package | E64; R81 |
| A format file | may nest shapes | unchanged | `formats.md`, #1426 |
| `resolve.json` | an inline format is written whole on its holder | the holder's `format` is the name, with the format expanded beside it as 31 expands any named format; `formatHashes` and `typeHashes` gain a key for each new file | part 02 § 1.1; R373's pattern |

A row's `format` is not this plan's: no node row holds one at 31, a flow row's two format hashes are `null` (`V31/Run/PlanRunner.cs:895-896`), and the row's `format` of part 08 § 5.1 is area 15's.

### What opens a name, and how far

At 31 three places decide by looking at an inline list. After step 35 that list is a name, so each must open the name one level. Nothing else opens a name.

| Place | 31's code | At 32 | Ruling |
|---|---|---|---|
| A flow node's declared format against the one its body gives | `SourceTypes.Nodes.cs:187-192` requires a `for`'s format to be the `Same` as the list of its `returns` format; a name's type form is `{ "$ref": name }` and is never opened (`FormatTypes.cs:447-450`). The same lines check a union (`:189,195-198`) | a flow node's named format is opened one level, and that file's type form is compared with the derived one. Without this all 41 fixture loops are refused (S02-015) | part 01 § 8 ("checked against the format its `returns` gives it"); E57 |
| A worked-out, unnamed type against a named format | `Fitter` fits two lists only when both are inline arrays (`FormatTypes.cs:735-771`), used at `ExpressionChecker.cs:89` and `SourceResolve.Calls.cs:80` | a worked-out, unnamed type fits a named format when it fits that file's shape, opened one level. Two names fit only when they are the same name | R498 |
| A list input at a job's start | `V31JobStarter.cs:303-307` sets `several` only when the input's `format` is an object with `items`; a named list is `{ "$ref": "#/$defs/x" }`. It feeds extraction (`:126`) | `several` is read from the expanded format the plan holds for the name. 14 fixture inputs are lists of Markdown | the second check, finding 3 |

### The rewriter's steps, and what each leaves to the next

| Step | Takes | Leaves alone | Count on the 25 fixtures | Ruling |
|---|---|---|---|---|
| 35 | every inline `format` member on an input, a `for`, a `while`, a `computed` or other leaf node, a function parameter and a node inside a function. Each distinct shape in a package becomes one format file, and each member that held it names the file. A notice gives the name and lists every holder; where two of a package's shapes have one type form, it also says their holders no longer fit each other (D3) | an inline union on an `if` or a `case` (35a's); a check loop's inline list of `check_result` (35b's); `extract.format`, which is never inline (plan-04, D6) | 74 members: 33 on inputs, 41 on `for` nodes (39 lists of block Markdown, 2 lists of plain text). 46 distinct shapes, so 46 files | part 09, step 35; R28, R497, R499 |
| 35a | an `if` or `case` node whose `format` is an inline union: it gets `formats/<node id>.json`, with `anyOf` at its root and one branch for each format a body returns | a node whose bodies return one format: it names that format and gets no file | 0: all 12 `if` and `case` nodes name a format | part 09, step 35a; E57 |
| 35b | in a package with a check loop, the inline list of `check_result` becomes one file, `formats/check_results.json`, and every check loop names it | | 0 check loops | part 09, step 35b; E64; R81 |

Counted with hand edits laid over, by the first reviewer and again by the second's own script (2026-12-25). `formats.md` says "all 169 nodes name their format". That is wrong for the 41 loops (part 09 § 14.3, item 1); the cost it states was counted on inputs only.

### The name step 35 gives (R497, R499, R500)

| Shape | Name | Count of the 46 |
|---|---|---|
| A list whose `items` is a reference to a named format and nothing else | the element's format name, then `_list`. Where the element is Markdown the layout is part of the name: `markdown_block_list`, `markdown_inline_list`. Step 35 runs before step 36, so it meets `markdown_block` and takes the name as it stands; given `{ "$ref": "markdown", "x-layout": "block" }` it writes the same name | 27: 25 `markdown_block_list` (one in each package), 2 `plaintext_list` |
| A list of a list, a list of an inline object, an object, an enum, any other shape | the id of its first holder. "First" is inputs in the manifest's order, then nodes in the reader's order, pre-order, outer before inner | 19: 10 enums, 6 lists of an inline object, 3 objects |
| A name already taken | `_2`, then `_3`. A name is taken when a format file of the package, a catalogue format or a built-in format holds it (part 02 § 1.1), or an earlier file of this step does | 0 in the fixtures |

No two shapes of one package take the same list name in the fixtures (counted, `/home/factory/Projects/M40/scratch-plans/shapes_by_kind.py`). The builder lists every name, with its package and holders, in the pull request.

**A function's inline format** (R501), on a parameter or on a node inside it: the file goes in the package's `formats/`, named as any other, and the name is added to the function's `uses.formats`. A function finds its own formats and then only the package formats it lists (`V31/FormatSet.cs:87-140`). No fixture defines a function.

### Hashes

| Hash | Moves? | Why |
|---|---|---|
| `sourceHash`, `resolveHash`, `lockHash` | yes | files are added and headers change |
| `formatHashes` and `typeHashes` in `resolve.json` | each gains a key for each new file | a named format has an entry there |
| A `for` node's entry in `resolve.json`, on the 41 loops | its `format` is the name, and its `formatHash` is the file's | the full hash covers the file, its `title` and `$schema` among them |
| An input's entry | its `format` is the name; it carries no `formatHash` at 31 (`ResolveCompiler.Entries.cs:44-56`) and gains none | |
| `typeHash`, anywhere | **no** | the type form drops `title` and `$schema` (`FormatTypes.cs:503-508`), so an inline shape and its named file share one; R497 |
| `sentFormatHash`, a prompt's `inputHash`, a render, an output, a deliverable | no | no agent node holds an inline format, and no value changes |
| Step 36's report line | its count falls | the 63 `$ref`s it met inside inline schemas are 35 inside the 46 files; the base count of plan-13 is then 318, not 346 |

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | Step 35 makes one file for each distinct shape in a package, with a notice listing every holder. | R497 |
| D2 | A file step 35 makes is `formats/<name>.json` in the package, with `$schema` the 32 dialect, `"title": ""`, and the inline schema's own members after them, unchanged. | part 09 § 4.4 and its example at § 6 (`formats/sections.json`); `names.md`, H22 |
| D3 | Two inline schemas are one shape when their canonical JSON is equal, every keyword and description included. The 46 are the same 46 when compared without titles (counted). So two inline formats of one type that differ only in `description` or `title` are two shapes, with two files and two names (for two lists of block Markdown, `markdown_block_list` and `markdown_block_list_2`). At 31 they were one type (`FormatTypes.Same` compares type forms, which drop both members: `V31/FormatTypes.cs:150, 503-504`); at 32 two names fit only when they are the same name (R498), so an edge between their holders that published at 31 is refused. Step 35 does not merge them. Where two shapes of a package have one type form, each one's notice names the other's file and says that their holders no longer fit each other, and that naming one file on both restores the fit. No fixture has the case, so `TheFixtures_PublishWithTheSameEdges` does not see it; production's packages were not counted for it. | plan; R1021 |
| D4 | The name is as the table above has it: a list of a named format after what it holds; any other shape after its first holder, in the order stated. | R497, R499 |
| D5 | A taken name gets `_2`, then `_3`, and the notice says so. | R500 |
| D6 | A function's inline format goes to the package's `formats/`, and its name joins the function's `uses.formats`, since a function sees only its own formats and the package formats it lists (`V31/FormatSet.cs:87-140`). | R501 |
| D7 | The steps run in number order, 35, 35a, 35b, before step 36. A file step 35 makes still holds `markdown_block`; step 36, which rewrites a `$ref` at any depth of a format file, then rewrites it (plan-13's step 36). | plan-13; plan |
| D8 | Fit after naming. Two names fit only when equal (part 02 § 1.1; `formats.md`, #1426; 31 already does this, `FormatTypes.cs:92-97,147-151`). A worked-out, unnamed type fits a named format by that file's shape, opened one level (R498). A flow node's declared name is opened one level against the type its body gives (part 01 § 8). These three rules are the whole of it; `TheFixtures_PublishWithTheSameEdges` and `All41FixtureLoops_Publish` hold them on the fixtures. | part 02 § 1.1; R498; part 01 § 8 |
| D9 | Two format files of one package with the same shape and different names do not fit each other. Their rows may show one `typeHash`; the documents say so. | `formats.md`, #1426; part 02 § 1.1 |
| D10 | Publish's check is one function, `InlineFormatCheck.IsNamed`, defined as area 03's `FormatReference.TryRead(member) != null`, called at every place of the rule's table. `TryRead` takes no registry, so a `$ref` with a keyword `keywords.json` does not list is named; plan-04's `FormatNarrowing.Check`, which holds the `FormatSet`, refuses it with its own sentence. The notices of step 35, D3's among them, are drafts, listed in the pull request. The check has one draft sentence: "'format' holds a whole schema. At specVersion 32 a format is always named: put it in a file under 'formats' and write the file's name." | part 02 § 1.1; plan-04; K44 |
| D11 | Tests copied from 31 that write a package inline with an inline format are converted in the switch task, by the rewriter where they hold a package folder and by hand elsewhere, each listed in the pull request. | R328 |
| D12 | The switch is one task (Task 3). | R331, R332 |

## Owner actions (not tasks)

1. Approve the plan once it is on `main`: `sudo factoryctl add area m40 07b`, then `sudo factoryctl add plan m40 07b docs/customizable-workflow/m40/plan-14-formats-always-named.md` (R1012). The id is its own: `add plan` on `07` would replace the first plan's pin.
2. Create its issue (`M40 build, area 07b: a format is always named`, label `m40-area`).
3. After the merge: deploy dev, publish the raised fixtures again, and read one run.

## Review Focus

1. **A loop refused because its format has a name** → `NamedFlowFormatTests.All41FixtureLoops_Publish`, and `AForNode_NamingAListFile_IsCheckedAgainstItsBody_OneLevelDeep` with a wrong element refused by S02-015 (Task 3).
2. **A list input read as one value** → `NamedListInputTests.ANamedListInput_IsSeveral_AtAJobsStart`: a job on a fixture with a list-of-Markdown input, given two files, extracts two elements (Task 3).
3. **Two holders that fitted at 31 and no longer do, or two names that now fit by shape** → `TheFixtures_PublishWithTheSameEdges`; `ANamedList_FitsWhereTheInlineListDid`; `TwoFilesOfOneShape_AndTwoNames_DoNotFit` (Task 3); and, for two inline formats that differ only in a description, `TwoShapesThatDifferOnlyInDescription_GetTwoNames_AndTheNoticeSaysTheyNoLongerFit` (Task 2; R1021).
4. **An inline format still accepted somewhere** → `InlineFormatTests.AWholeSchema_IsRefused`, one row for each place of the rule's table, `extract.format` and a function's parameter among them (Task 3).
5. **A type hash that moves, or a model sent something else** → `NamedFormatHashTests.NoTypeHash_Moves`; `SentBytesTests.AfterFormatsAreNamed_NothingSentDiffers`, against the first pull request's recorded file (Task 3).

---

### Task 1: The contracts, pushed and not pinned

**Files (submodule, on its `m40-build`):**
- `external/consultologist-package-format/v32/`: `schemas/common.schema.json`, where area 03 left a format "inline until slice 2" (plan-04): `format` is a string, or an object with `$ref` required and beside it only `title`, `description` and keywords of `keywords.json`; every schema that takes its `format` from there or states its own (inputs in `manifest`, the node and flow schemas, `function-index`, `snippet`, `macro`, `renderer`, `deliverable`, `check`); `resolve.schema.json` the same on a holder; `sentences.json` (D10's sentence); conformance cases for each; `scripts/check-v32.py`; `package-format-v32.md`.

- [ ] **Step 1:** Edit; run `check-v32.py`. Commit and push. Move no pin; run the suite to show it is unchanged.

### Task 2: The three steps and the check, written and not yet wired

**Files:**
- Create: `src/Consultologist.PackageFormat/Migration32/NamedFormatSteps.cs` (35, 35a, 35b); `src/Consultologist.PackageFormat/V32/InlineFormatCheck.cs`; `tests/V32Renames/RewriterTests.NamedFormats.cs`; `tests/V32Types/InlineFormatCheckTests.cs`

**Interfaces:**
- Produces: `InlineFormatCheck.IsNamed(JsonNode formatMember) : bool`, which is `FormatReference.TryRead(formatMember) != null` (D10); the three steps as `IRewriterStep`.
- Consumes: area 03's `FormatReference.TryRead`.

- [ ] **Step 1:** Tests.
  - Check: `AName_IsNamed`; `ANarrowedReference_IsNamed`; `ARefWithTitleAndDescription_IsNamed` (part 01 § 14.1); `AListSchema_IsNot`; `AnEnumSchema_IsNot`; `ARefWithAnUnlistedKeyword_IsNamed_AndPlan04sNarrowingRefusesIt` (`IsNamed` is `true`, and `FormatNarrowing.Check` on the same reference, with a `FormatSet`, refuses it).
  - Step 35: `MakesOneFile_ForEachDistinctShape`; `TwoHoldersOfOneShape_NameOneFile`; `TheFile_HasTheDialect_AnEmptyTitle_AndTheSchemaUnchanged`; `AListOfANamedFormat_IsNamedAfterWhatItHolds`, with rows `markdown_block` gives `markdown_block_list`, `plaintext` gives `plaintext_list`, `{ "$ref": "markdown", "x-layout": "inline" }` gives `markdown_inline_list`; `AListOfAnInlineObject_AnObject_AnEnum_AndAListOfAList_AreNamedAfterTheFirstHolder`; `FirstIs_InputsInManifestOrder_ThenNodesPreOrder_OuterBeforeInner`, on an input and a loop that share a shape, and on a loop nested in a loop; `ATakenName_Gets_2_Then_3_AndTheNoticeSaysSo`, against a package format, a catalogue format, a built-in format and an earlier file of the step; `TheNotice_NamesTheFile_AndListsEveryHolder`; `TwoShapesThatDifferOnlyInDescription_GetTwoNames_AndTheNoticeSaysTheyNoLongerFit` (R1021: two inputs whose inline lists of `markdown_block` differ only in `description`, and a second pair that differ only in `title`, get `markdown_block_list` and `markdown_block_list_2`; each notice names the other file and says the holders no longer fit each other); `TwoShapesOfDifferentTypeForms_GetNoSuchSentence`; `AFunctionsInlineFormat_GoesToThePackagesFormats_AndJoinsUsesFormats` (R501), on a parameter and on a node inside the function; `Takes_AWhile_AndAComputedNode`; `Leaves_AnInlineUnion_AndACheckLoopsList` (35a's and 35b's); `ExtractFormat_IsNeverInline_SoIsUntouched`; `ReportsOneLine_WithItsCount`; `OnTheFixtures_Names74Members_In46Files`, and `OnTheFixtures_TheNamesAre_25_2_And19` (25 `markdown_block_list`, 2 `plaintext_list`, 19 after a holder).
  - Step 35a, on an inline package: `AnInlineUnion_BecomesAnAnyOfFile_NamedFromTheNode`; `ANodeWhoseBodiesReturnOneFormat_NamesIt_AndGetsNoFile`; `ANoticeIsWritten`; `OnTheFixtures_ChangesNothing`.
  - Step 35b, on an inline package with two check loops: `TheListOfCheckResult_BecomesCheckResults_Once`; `EveryCheckLoop_NamesIt`; `OnTheFixtures_ChangesNothing`.
  Run: fail.
- [ ] **Step 2:** Implement. Nothing calls the check or the steps. Full suite. Commit and push.

### Task 3: The switch

One task, by D12.

**Files:**
- Modify: the pin; V32 publish, where each `format` member is parsed (`SourceParser.cs`, `SourceParser.Nodes.cs`, `SourceParser.Flow.cs`, `SourceParser.Functions.cs`, `SourceDeliverables.cs`, `SourceChecks.cs`, `Templates/SourceTemplates.Macros.cs`, `.Snippets.cs`, `.Renderers.cs`), calling `InlineFormatCheck`
- Modify, the three places that open a name: `V32/SourceTypes.Nodes.cs` (31 lines 187-192 and 195-198: a flow node's named format, a `for`'s list and an `if` or `case`'s union alike, is opened one level and its type form compared with the derived one); `V32/FormatTypes.cs` (`Fitter`, 31 lines 735-771: R498), with its two callers `ExpressionChecker.cs` (31 line 89) and `SourceResolve.Calls.cs` (31 line 80) handing it the `FormatSet`; `src/Consultologist.Api/V32/V32JobStarter.cs` (31 lines 303-307: `several` from the expanded format)
- Modify: `ResolveCompiler.Entries.cs` and `CompiledFormats.cs` (a holder's `format` is the name); the code paths that handled an inline format on a holder, removed where nothing reaches them, each listed in the pull request
- Modify: `WorkflowPackageMigration31To32.cs` (steps 35, 35a, 35b before step 36); `tests/V32Scaffold/Raised.cs`; `tests/V32ContractsTests.cs`; every `tests/V32*` folder (D11), their goldens and the 22 snapshots; plan-13's `Step36_OnTheFixtures_Rewrites346` is untouched, since it feeds the raw 31 fixtures to step 36 alone
- Create: `tests/V32Types/InlineFormatTests.cs`, `tests/V32Types/NamedFlowFormatTests.cs`, `tests/V32Types/NamedFitTests.cs`, `tests/V32Engine/NamedListInputTests.cs`, `tests/V32Run/NamedFormatHashTests.cs`

- [ ] **Step 1:** Write the failing tests.
  - *Review Focus* 1 to 5.
  - `NamedFitTests`: `ANamedList_FitsWhereTheInlineListDid` — on each fixture with a loop, every edge into and out of the loop that publish accepted with the inline list is accepted with the name, and the value a reader gets is equal; `AComputedNode_ThatBuildsAList_FitsItsNamedFile` (a `computed` node whose rule gives a list of `plaintext`, declared `plaintext_list`); `…WithAWrongElement_IsRefused`; `ANamedFormat_IsOpenedOneLevelOnly` (a file whose items name a second list file: the inner name is compared by name); `TwoDifferentNames_OfOneShape_DoNotFit`, at a call's argument and at an expression.
  - `NamedFlowFormatTests`: `AnIfNode_NamingAUnionFile_IsCheckedAgainstItsBodies` (35a's shape).
  - Compiler and hashes: `Resolve_WritesTheName_AndExpandsTheFormatBeside`; `FormatHashesAndTypeHashes_GainAKey_ForEachNewFile` (46 over the fixtures); `The41LoopEntries_HoldTheName_AndTheFilesFormatHash`; `AnInputEntry_HoldsTheName_AndNoFormatHash`; `SourceResolveAndLockHashes_Move`; `Step36sBaseCount_Is318_AfterTheFormatsAreNamed`: the report lines of step 36 over the raised fixtures sum to 318, plus the 40 `extract.format` names and the heading nodes that plan-13's `Step36_InThePipeline_AlsoRewritesExtractFormat_AndTheHeadingNodes` pins. 318 is the base count, 346 less the 63 inline `$ref`s plus the 35 inside the 46 files; in the pipeline step 36 meets more (plan-13, "What step 36 also meets in the pipeline").
- [ ] **Step 2:** Move the pin. Change publish, the three places and the compiler; build. Wire the steps; convert the test packages; regenerate the 22 snapshots and the goldens with `GOLDEN_UPDATE_V32=1`, and read the diff: new files under `formats/`, names in headers, the three package hashes, the new keys in `formatHashes` and `typeHashes`, the 41 loop entries, and step 36's report lines.
- [ ] **Step 3:** Full suite, then `.github/scripts/run-e2e.sh`. A `typeHash`, a prompt, a render, an output or a deliverable that moves is a **block**. Commit and push.

### Task 4: The Web, the documents and the pull request

**Files:**
- Modify: `tests/Consultologist.Web.E2E.Tests/Fixtures32.cs`, `Create32E2ETests.cs`; `tests/Consultologist.Web.Tests/`; `docs/customizable-workflow/engine-v32.md`, `package-format-v32/index.md`

- [ ] **Step 1:** Add to `Fixtures32` a package description whose list input names a format file. Browser test `ANamedListInput_IsDrawnAsTheInlineOneWas`, with a render test. The Web's reader follows `$ref` already (`Services/Workflow/V31/InputShape.cs:82-89`). Expected: pass with no change to the Web; a failure that needs one is a **block**.
- [ ] **Step 2:** Write the documents: the rule; what the rewriter makes and how it names it (the table of names); that an author may rename a made file afterwards (R28); the three places a name is opened one level, and that two files of one shape and two names do not fit, though their rows may show one `typeHash`; that two inline formats which differed only in a description become two names, what the notice says of them, and that naming one file on both restores the fit (D3).
- [ ] **Step 3:** Export conformance and re-pin. Full build and suite; `.github/scripts/run-e2e.sh`; the check script. Open the pull request with the runbook's body. Under *Decisions made during build*: every file step 35 made in each fixture with its name and holders, each test package converted by hand, and each code path removed.

---

## Not in this plan

- **Everything of the first pull request:** the catalogues, `using`, step 36, step 39.
- **Area 09:** `x-evidence` and step 37; an `anyOf` branch that is a narrowed reference is allowed here as anywhere a `$ref` stands (E57), and area 09 first writes one.
- **Area 11:** the formatter, which will hold "an unformatted file" (P42).
- **Area 15:** a row's `format` (part 08 § 5.1).
- **Slice 6:** the reviewed wording of D10's sentence and of the notices.
- **Milestone 41:** the Editor making a format file when an author types a list.

## Verification (end to end)

1. The build, the suite and the browser suite are green on the pushed head; `V31FrozenTests` passes with its hash unchanged.
2. `InlineFormatTests`, `NamedFlowFormatTests`, `NamedFitTests`, `NamedListInputTests`, `NamedFormatHashTests`, `SentBytesTests` and the rewriter's tests pass.
3. `scripts/migrate-workflow-package.cs --to 32 <a 31 fixture with a loop>` writes `formats/markdown_block_list.json` and that name in the loop's header; `check-workflow-package-v32.cs` on the result exits 0; a search of the raised package finds no `format` member that is an object without `$ref`.
4. The owner's, on dev: one raised fixture with a loop and a list input is published and run with two files on the input; its document is that of its run before this pull request.

## Not verified while planning (the builder reports, and stops where noted)

- Whether a rule can build a list at all at this point of the build: the rule language's list operations are area 11's. If none can, `AComputedNode_ThatBuildsAList_FitsItsNamedFile` is written against `Fitter` directly, with a derived list type, and the pull request says so.
- How `Fitter`'s two callers reach a `FormatSet` at 31; Task 3 hands it to them, and a caller that cannot be given one is a **block**.
- Whether a function's `uses.formats` exists under that name after area 01's renames (R501 words it "the function's list of the formats it uses").
- Whether any code path exists only for an inline format on a holder.
- What `V32JobStarter.cs` looks like after areas 03 to 06; the lines cited are 31's.
- Parts 01, 05 and `formats.md` were read at the sections cited, not in full.
- That the first pull request is built as planned; no V32 code exists.

## Revisions (2026-12-25)

| What | Change |
|---|---|
| This plan | new: split from area 07's first draft by step number (R493) |
| Its counts | from the first reviewer's inventory; confirmed by the second reviewer's own script (74, 33, 41, 46, 0, 0) |
| Naming and the type hash | R497; the type hash holding is confirmed in 31's code (`FormatTypes.cs:503-508`) |
| `formats.md`'s "all 169 nodes name their format" | noted as wrong for the 41 loops |
| **After the second check** | |
| The four open points | N1 ruled by R499 (a list named after what it holds; "first" defined); N2 by R500; N3 by R501, with D6's reason corrected; N4 settled by reading: by name |
| Every loop failing publish | a flow node's named format is opened one level against its body's type; `SourceTypes.Nodes.cs` is in the switch; a test over all 41 loops (finding 1) |
| A worked-out type against a named format | R498 in `Fitter`, with tests of a `computed` list, of one level only, and of two names (finding 2) |
| A named list input | the starter reads the expanded format; a test at a job's start (finding 3) |
| Two tests on members that do not exist | replaced: the 41 loop entries and the new keys in `formatHashes` and `typeHashes`; no row test (finding 4) |
| Step 36's count after this plan | 318, with its report lines among what moves (finding 5) |
| The steps' boundaries | what 35 takes and leaves; a `while`, a `computed` and a function's format named (finding 8) |
| The check and the contract | `IsNamed` is `FormatReference.TryRead != null`, so `title` and `description` beside a `$ref` pass; `common.schema.json` in Task 1 (finding 11) |
| **The fifth read** (2027-01-02) | findings 1 to 3 of the report on plans 13 to 16: `Step36sReportLines_SumTo318_InThePipeline` renamed `Step36sBaseCount_Is318_AfterTheFormatsAreNamed` and worded with what step 36 also meets in the pipeline (1); a `$ref` with an unlisted keyword is named, and plan-04's narrowing refuses it (2; D10, Task 2); D3 stands, with a notice and a test for two inline formats of one type and different descriptions (3; R1021). Area id `07b`, its branch, its issue's title and its two commands (R1012) |
