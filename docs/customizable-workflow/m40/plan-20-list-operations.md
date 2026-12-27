# specVersion 32 the rule language's list operations, and `onEmpty` on a computed value Implementation Plan (Milestone 40, area 11, first pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 11 in one plan. The owner ruled its twelve open points (R584 to R595), and R584 cut the area into two pull requests; this is the first. An independent reviewer, who did not write the draft, then read it against the sources and counted the fixtures again by script: its findings are applied, with the owner's rulings R596 to R599. A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27, and the owner ruled its points (R843 to R845); its findings are applied. No point is open. The section *Revisions* at the end lists what changed.

## Context

Area 11 is the rule language's operations and the formatter (`milestone-size.md`, row 11; R481). Its topic is slice 3's (#1607), and it is **built before area 10** (R551), because the nodes that replace the concept nodes are written with `filter`, `map`, `first`, `some` and `merge`, and with `onEmpty` on a `computed` node (R583; `plan-19-concept-nodes-replaced.md`, *What this plan needs from area 11*).

| Pull request | Plan | Holds |
|---|---|---|
| **first** | **this plan** | the list operations, `first`, `last`, `reduce`, `merge`, `missing_some`, `blank` on a list; `onEmpty` on a `computed` and a `call` node, and rewriter step 42; one time limit for the pattern work of one rule |
| second | `plan-21-formatter.md` | the formatter, its script, the refusal of an unformatted file, rewriter step 46 |

| What this plan holds | Issue | Rewriter step |
|---|---|---|
| The operations of part 03 §§ 4.2 to 4.4 and `blank` on a list | #1471, #1533, under #1607 | none: no 31 rule uses one, and none changes meaning (counted) |
| `onEmpty` on a `computed` and a `call` node | #1593 | 42, moved here from slice 3's later plan (R583, R587) |

**Not this area's:** `transcript_text` (built in `plan-10-transcripts.md`, D9); `terms_subset` 2.0.0 (`plan-18`); the four forms on a `judgement`'s answer and their rewrites (area 12; R65, R78, R527); step 40 and the row's `leaves`, whole in area 12 (R169, R588); `pair` and `join` (out of 32, R116); a derived `some` gate (slice 4).

The build is run by factoryctl as area 11 of build `m40`, into `m40-build`. This plan's branch is `m40-area-11`; the second plan's is written as `m40-area-11b`. Both names are the plan's own: what factoryctl accepts for a second pull request of one area is not checked. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** a rule may walk a list (`filter`, `map`, `some`, `all`, `none`, `reduce`), take its first or last element, join lists and ask which of several paths are missing, with `item` naming the element; and a `computed` or `call` node says what an empty value does.

**Architecture:** only `V32` code changes, and no shared file. The new operations are added to the format library beside the copied ones: the written form in `V32/JsonLogicShape.cs`, the types in a new partial `V32/ExpressionChecker.Lists.cs`, the evaluation as **our own compilers** registered on the Corvus evaluator in a new `V32/JsonLogicEvaluator.Lists.cs`. A list operation's element is held on a small stack of frames inside the evaluator and read by our own `var`; no copy of the data is made for each element (D7; tried on a throwaway probe). Every consumer of the operation list takes the set as a parameter until the switch task, so each task before it ends green.

**Tech Stack:** .NET 10, xUnit, NSubstitute. `Corvus.Text.Json.JsonLogic` 5.8.12, already there (`Directory.Packages.props:29`). No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/03-rule-language.md`, all of it but § 11; `01-files-and-members.md` §§ 6.5, 7.1, 7.3 and 7.5; `04-nodes-and-producers.md` on `computed` and `call` nodes; `05-loops-functions-gates.md` §§ 2.4 to 2.6; `09-migration-and-switch.md` § 4 (step 42); `producers.md`, "The rule language", rounds 6 and 10, and the decisions of 2026-12-06; `quick-rulings.md`, #1533 and #1593; `package-questions.md`, P32; `open-decisions-proposals.md`, E22 to E27; `design-rulings.md`, R2, R40, R79, R147, R238, R239, R257, R275, R296, R481, R551, R576, R583, R584 to R591, R595, R597, R599, R600, R843. 31's part 03 (`package-format-v31/03-expressions.md`) for every rule kept.

## Counted and read for this plan

Counted by script over the 25 fixtures with their hand edits laid over (`/home/factory/Projects/M40/scratch-rules/count_rules.py`), counted again by the reviewer's own script (`/home/factory/Projects/M40/scratch-rules-review/count.py`), and read in 31's code.

| Fact | Basis |
|---|---|
| The fixtures hold 133 rules: 123 `if`, 6 `expression`, 2 `while`, 2 `until` | counted twice |
| They use 14 operations: `var` 146, `===` 105, `!==` 14, `blank` 8, `>` 6, `and` 6, `!` 5, `terms_subset` 4, `size` 4, `or` 4, `>=` 2, `in` 1, `trim` 1, `cat` 1. None is a list operation, `first`, `last`, `reduce`, `merge` or `missing_some` | counted twice |
| All 8 `blank` operands are text (`.content`). So no fixture rule changes meaning under this plan. The three packages that use `blank` are `example-two-documents`, `general` and `test/general` | counted twice |
| The largest rule has 14 expression nodes and 7 levels | counted |
| There are 6 `computed` leaves: 4 checks (`check_result`) and 2 nodes, `topic_tally` in `composer-sources` (`plaintext`) and `section_count` in `example-nested-note` (`number`). No `call` node. So step 42 changes two fixture files | counted twice |
| 31 lists 21 standard and 18 custom operations, one version for every custom one | read, `V31/JsonLogicOperations.cs:27-71` |
| That one version is written in four places: `ResolveCompiler.Requires.cs:33-34` (every custom operation used, not only new ones), `LockCompiler.cs:102-103`, `Run/VersionsRan.cs:27` and `Api/V31/EngineCapabilitiesFactory.cs:41-44`; `RequiresCheck.cs:135` reads the whole list. `Toolchain.cs:57` holds the evaluator's version, not an operation's | read; counted again by the second reader |
| The evaluator's version is written from `Toolchain.Evaluator` in three places: `requires.evaluator` (`ResolveCompiler.Requires.cs:71`), `lock.json`'s `evaluator` (`LockCompiler.cs:77`) and each record's `versionsRan.evaluator` (`Run/VersionsRan.cs:41`) | read |
| 31's checker types each read path once for the whole rule, before any operation, and keys its reads and refused reads by the path as written | read, `V31/ExpressionChecker.cs:65-74, 129, 150`; `ExpressionChecker.Operations.cs:100` |
| "An operation's result is never nullable for typing, though it can be `null` at run time" | read, 31's area 04 plan, D25; `V31/ExpressionChecker.Operations.cs:115, 131, 419-432` |
| A read's nullability gathers along its path: a member read through a nullable member is nullable | read, `V31/FormatReads.cs:97-122` |
| An `.items` element's `value` and `content` are nullable; its `item.value` and `state` are not; `state` is an enum that holds `completed` | read, `V31/ScopeTree.Items.cs:125-158`, `ScopeTree.cs:118` |
| `object` is accepted only where a format is expected; a nullable field needs a nullable property | read, `V31/ExpressionChecker.Operations.cs:463-500`; D27 |
| A condition may be `missing`, accepted by its name alone | read, `V31/ExpressionChecker.cs:82, 100`; `Operations.cs:157` |
| The reads of a rule are collected by `JsonLogicShape.Collect`, which knows `var` and `missing` | read, `V31/JsonLogicShape.cs:331-338` |
| A deliverable's `if` may not read text | read, `V31/ExpressionChecker.cs:244` (`ReadsContent`) |
| The time limit of `matches` and `has_word` is for one evaluation of one pattern | read, `V31/JsonLogicFunctions.cs:30-34, 341, 369`; `JsonLogicEvaluator.cs:385-392` |
| 31's evaluator already replaces Corvus's own `var`, `and` and `or` with ours, and serialises every call under one lock | read, `V31/JsonLogicEvaluator.cs:104, 258, 299-316` |
| The printer prints a name it does not know as a function, and its parser never reads the operation list | read, `V31/JsonLogicPrinter.cs` (`Classify` and `Body`, the default arms) |
| Our own compilers for `filter`, `map` and `some` replace Corvus's, and `item.parent` reaches the enclosing element and then the loop's `item` | **measured** on a throwaway probe, `/home/factory/Projects/M40/scratch-rules/probe/Program.cs`, Corvus 5.8.12. `all`, `none`, `reduce` and `missing_some` were not tried |
| A rule over a 200-item list nested twice (40,000 inner evaluations) took 33 ms; over 1,000 items nested twice, 376 ms; a `map` of a `filter` over 101,307 rows (10 MB of data) took 141 ms, and 239 ms with parsing | **measured** on the probe, not on the engine: it leaves out the engine's own conversion of the data and of the result |
| A `computed` node's value that does not fit its format already fails the node. A value that is `null` as a whole is not validated: it goes on to `onEmpty` | read, `V31/Run/PlanRunner.cs:406-433`, line 427 |
| A `call` node's value settles in `V31/Run/PlanRunner.Calls.cs:78`, a file 31 already has | read |
| A declined rule returns before any evaluation, so it pushes no frame | read, `V31/JsonLogicEvaluator.cs:248-249` |
| 31's rule for a deliverable's `if` refuses a node read's `content` segment before any `value`; a text field read after `value` is allowed | read, `V31/ExpressionChecker.cs:244-256` |
| The contract repository's check requires the `schemas` family's cases to equal the example files on disk, and refuses an index entry whose file or folder does not exist | read, `external/…/scripts/check-v31.py:714-720` |
| The check that a node's format is bound to an entry is for agent nodes only; a `computed` node may name any format the registry holds | read, `V31/SourceTypes.Nodes.cs:113-128`, `PublishedTypeRegistry.cs:17-26` |
| `requires.evaluator` is written in every `resolve.json` | read, `V31/ResolveCompiler.Requires.cs:71` |
| The `schemas` conformance family holds a valid and an invalid instance for each file kind | read, `external/…/v31/conformance/index.json` |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under `src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` changes; `tests/V31FrozenTests.cs` holds it. No file under `external/…/v31/` changes.
- **Shared code is not changed by this plan.** A change the builder finds it needs there is a **block**.
- **32 stays a preview**, admitted only through `WorkflowPackages__PreviewSpecVersions`.
- **No operation outside part 03 § 4.** `==`, `!=`, `!!`, `log`, `substr`, `?:`, a three-operand comparison, `pair`, `join` and the library's own extras stay refused, at publish and again by the evaluator (part 03 § 4.6).
- **Evaluation never throws** (31 part 03 § 6.2). Every new operation has a row for a `null` operand and for each run-time case below, and each row is a conformance vector.
- **Explicit over default.** `onEmpty` is always written on a `computed` and a `call` node; no reader fills it in. `null` never stands for an action.
- **No placeholder for a struct a later plan fills** (R168). `expect.reproducible` keeps the form each kind has when this plan starts (R588).
- **Storage stays 13,** changing in place while 32 is a preview (P37, R27, R362).
- **Fictional inputs only.** Tests call no live service and no model. Commits are signed by the build user's key; nothing is merged, tagged, released or deployed by the session.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.

## What is built, and what is not

| Thing | Before this plan | After | Ruling |
|---|---|---|---|
| `filter`, `map`, `some`, `all`, `none` | refused as unknown operations | allowed and typed; the element is `item.value` | part 03 § 4.2; round 6 |
| `first`, `last` | none | our own operations, version `1.0.0`, listed in `requires.operations` when used; not nullable for typing | part 03 § 4.3; R585, R589 |
| `reduce` | refused | allowed, limited to a number, over a list whose element type allows no `null` | R40, R257, R597 |
| `merge`, `missing_some` | refused | allowed; `merge` takes lists of one element type only; `missing_some` takes a literal minimum and literal paths, and may be a condition | part 03 § 4.4; E22, E23 |
| `blank` | text only, `1.0.0` | text or a list; true for an absent list and an empty one; `1.1.0` | #1533; R589 |
| `item` inside a list operation | not a notion | `.value`, `.parent`, and `.accumulator` in `reduce`; no `.id`, `.content` or `.title` | part 03 § 3.3 |
| A `null` list | not a notion | part 03 § 5.2's table, row for row | round 6; E23 |
| The printed form | 31's | each new operation prints as `name(a, b)`, and reads back; `printer` stays `1.0.0` | R147, R589 |
| The evaluator's version | `1.0.0` | `1.1.0` | R589 |
| The time limit of `matches` and `has_word` | one limit for each evaluation of one pattern | one limit for all the pattern work of one evaluation of a rule | R591; part 03 § 12 |
| A deliverable's `if` | may not read text | nor through a list operation's item | R599 |
| `onEmpty` on a `computed` and a `call` node | no member | `{ action, sentence }`, `accept` or `fail`; never on a check | #1593; ruling 27; R583, R587 |
| The four forms on a `judgement`'s answer | any form | unchanged here; area 12 | R65 |
| A bound on list operations | none | none; timed, and returned to the owner only if over 2 seconds on the build machine | R275, R296, R590 |

## The operations, exactly

Operand counts and kinds, for `V32/JsonLogicOperations.cs`. "Standard" is standard JSON Logic and is covered by the evaluator's version; "ours" has a version of its own.

| Operation | Kind | Operands | Gives | On a `null` list | On an empty list |
|---|---|---|---|---|---|
| `filter` | standard | list, rule | a list of the same element type | `null` | `[]` |
| `map` | standard | list, rule | a list of the rule's type | `null` | `[]` |
| `some` | standard | list, rule | boolean | `false` | `false` |
| `all` | standard | list, rule | boolean | `false` | `false` |
| `none` | standard | list, rule | boolean | `true` | `true` |
| `reduce` | standard | list, rule, start | number | `null` | the start |
| `merge` | standard | one or more lists | a list of the one element type | `null` when any operand is `null` | `[]` |
| `missing_some` | standard | a literal whole number of at least 1, one literal array of path strings | a list of strings, never `null` | takes no list | the same |
| `first` | ours, `1.0.0` | one list | one element | `null` | `null` |
| `last` | ours, `1.0.0` | one list | one element | `null` | `null` |
| `blank` | ours, `1.1.0` | text or a list | boolean | `true` | `true` |

**At run time, beyond the table** (each a conformance vector):

| Case | Gives | Source |
|---|---|---|
| An operand typed as a list holds something that is not a list | the operation's `null`-list row | D8a; evaluation never throws |
| `reduce`'s start reads `null` | `null` | D8a; unknown stays unknown |
| `reduce`'s rule gives `null` for one element | `null` for the whole `reduce`, and the walk stops | D8a |
| `filter`, `some`, `all`, `none`: the inner rule gives `null` or an empty list for an element | counts as false for that element | part 03 § 4.2 |

- **The inner rule of `filter`, `some`, `all` and `none` must type as a condition** does: a boolean, or a boolean or `null`, or the list `missing` or `missing_some` gives.
- **`filter` and `map` keep the list's order.** `merge` joins its operands in the order written.
- **`reduce`:** the list's element type allows no `null` (R597); the start is a number literal, or a read whose format is `number` or `integer` and not nullable; the rule must type as a number that is not declared nullable; `item.accumulator` is a `number`; the result is a `number`, never an `integer`. Every other `reduce` is refused with one sentence (R40), and a list that can hold `null` with a second, which says to filter it first.
- **`merge`:** every operand is a list, and all element types are the same by `FormatTypes.Same`. A single value is refused, never wrapped.
- **`missing_some`:** a path there is missing as for `missing`: `null`, absent or `""`. Its paths are reads of the rule, as `missing`'s are. A minimum above the number of paths is refused at publish. A minimum equal to the number of paths is accepted; part 03 § 4.4 says a refusal of it is "not proposed", and accepting it is this plan's own decision.
- **A path has no list position, still.** `first` and `last` are the only reads of a place in a list, and a rule may not read a member of what either gives (part 03 § 4.3).

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | **The operation set is a parameter until the switch.** `JsonLogicOperations.All` stays the copied list. A second list, `JsonLogicOperations.Lists`, holds the ten new ones. `JsonLogicShape.Check`, `Paths` and `Reads`, the checker and the evaluator each gain an overload that takes the set. The printer needs none: it prints an unknown name as a function and its parser reads no list. Tasks 2 to 4 test with `All` plus `Lists`; Task 6 folds `Lists` into `All` and removes the overloads' second use. | R331, R332 |
| D2 | **Reads are collected with their depth.** `JsonLogicShape.Reads(rule)` gives each `var` path, each `missing` path and each path in a `missing_some`'s literal array, with the number of list operations around it. A path whose root is `item` and that has fewer `parent` segments than its depth is **local**: it names an element and is no read of the package. Any other path is an **outer read**, written with that many `parent` segments removed. `Paths` returns the outer reads only, so dependency edges, the three flags, `resolve.json`'s reads and the run's data are worked out from the same paths as today. | part 03 §§ 3.1 and 3.3; `V31/JsonLogicShape.cs:72, 314-350` |
| D3 | **A list operation is a scope frame in the checker.** The list operand is typed first, in the scope outside. Its element type is the list's `items` (`ItemsOf`). The inner rule is then typed with a frame pushed: `item.value` is the element, read on through `FormatReads.Read`; `item.accumulator` is `number`, in a `reduce`'s frame only, and `item.parent.accumulator` reaches an enclosing `reduce`'s; `item.parent` pops one frame, and past the last frame goes to the site's scope, so the loop's `item` is reached as today. `item.id`, `item.content` and `item.title` on a list operation's `item` are refused with one sentence. `item.parent` with nothing enclosing is refused with one sentence. **Local reads stay out of the checker's `Reads` and `RefusedReads`,** which are keyed by the written path: inside two frames one path means two things. Outer reads go in under their outer spelling (D2). | part 03 § 3.3; `V31/ExpressionChecker.cs:65-74, 129, 150` |
| D4 | **Results follow 31's D25** (R585). `filter` gives a list of the operand's element type, with the operand's own `null` set aside: a nullable list in gives a list that is not nullable for typing. `map` gives a list of the inner rule's type, with `null` in the element only when that type is declared nullable (a read of a nullable member, a `null` literal, an `if` with such a branch). `first` and `last` give the element's format. No operation's result is nullable for typing; each can be `null` at run time. **A value that is `null` as a whole is not validated: it goes to `onEmpty`** (R67; R843; `V31/Run/PlanRunner.cs:427`), where `accept` keeps it and `fail` fails the node. **A `null` inside a value** (a list element, or a field of an `object`) where the format allows none fails the node as a value that does not fit (`:427-431`). R585's failure is that second case only (R843). | 31's area 04 plan, D25; R585, R843 |
| D5 | **A read through a nullable member stays nullable.** The checker does not narrow a type by a test written beside it: `if(item.value.state === "completed", …)` leaves `item.value.value` nullable. Plan 19's propose assembly is written without such a read (R586). | `V31/FormatReads.cs:97-122`; R586 |
| D6 | **The target passes through.** `map`'s inner rule takes the element of the target (`ElementTarget`); `filter`'s list operand and each `merge` operand take the target itself; `first`'s and `last`'s operand takes a list of the target; an `if`'s branches take the target as today. So `object` is accepted as the inner rule of a `map` whose result is held to a list format, and inside an `if` there. An `if`'s branches must still have one type (`OneType`, `Operations.cs:180-253`): two `object`s under one target have it; a `string` branch beside a `plaintext` one does not. Where no format is expected, `object` is A04-008 as today. | D27; `V31/ExpressionChecker.Operations.cs:450-459, 466` |
| D7 | **Our own compilers, and a stack of frames.** `V32/JsonLogicEvaluator.Lists.cs` registers a compiler for each of `filter`, `map`, `some`, `all`, `none`, `reduce` and `missing_some`; `first`, `last`, `merge` and `blank` go through the generic path into `JsonLogicFunctions.Apply`. A list compiler evaluates its list, then for each element pushes a frame (the element, and in `reduce` the result so far) on a stack the evaluator holds, runs the inner rule on the same data, and pops. Our `var` reads a path that starts `item` from the stack when the stack is not empty: the top for `item.value` and `item.accumulator`, one lower for each `parent`, and the data's own `item` past the bottom. Every call is already under the evaluator's lock, so one stack for each evaluator is enough. The stack is emptied in a `finally`. Part 03 § 13 describes "a data object that holds the usual roots and `item`"; the stack has the same meaning and copies nothing. If the engine's timing (Task 4) is worse than a copy, the builder reports both and keeps the faster. | part 03 § 13; the probe |
| D8 | **`missing` and `missing_some` inside a list operation** read a path through the same walk as `var`, so `item.value.x` there names the element's member. | D7; judgement |
| D8a | **The run-time rows beyond part 03 § 5.2** are those of the table above. They are this plan's, on the two rules that evaluation never throws and that unknown stays unknown. | 31 part 03 § 6.2; judgement |
| D9 | **`plainConverts` keeps its numbering.** A `plain` inside a list operation is one entry, in the same depth-first order; whether it converts is decided from its operand's type in the inner scope. | 31's area 04 plan, D14 |
| D10 | **One time limit for the pattern work of one evaluation of a rule** (R591). `JsonLogicEvaluator.Evaluate` starts a budget of the engine's setting, 2 seconds by default, under its lock; every `matches` and `has_word` in that evaluation, inside a list operation or not, spends from it, and the one that runs it out fails as a timed-out pattern does today. So a rule with two `matches` outside any list now shares one limit, where at 31 each had its own. A rule that holds a pattern is still decided by the host, as today (part 03 § 8). | R591; part 03 § 12, amended; `V31/JsonLogicFunctions.cs:30-34` |
| D11 | **Versions** (R589). `evaluator` `1.1.0`; `blank` `1.1.0`; `first` and `last` `1.0.0`; `printer` `1.0.0`, unchanged. `JsonLogicOperation` gains a `Version` member, since one version for every custom operation no longer holds (`blank`, and plan-18's `terms_subset`). Each of the four places that writes the one version writes the operation's own: `V32/ResolveCompiler.Requires.cs`, `V32/LockCompiler.cs`, `V32/Run/VersionsRan.cs`, `src/Consultologist.Api/V32/EngineCapabilitiesFactory.cs`; `V32/RequiresCheck.cs` compares each. `V32/Toolchain.cs` holds the evaluator's version, which becomes `1.1.0`. | R589; `V31/JsonLogicOperations.cs:26` |
| D12 | **`requires.operations` lists every operation of ours a package uses,** as at 31, each with its own version: `first` and `last` at `^1.0.0`, `blank` at `^1.1.0`. It does not list the standard ones. `requires.evaluator`, `lock.json`'s `evaluator` and each record's `versionsRan.evaluator` are written from the evaluator's version, so every `resolve.json`, every `lock.json` and every record golden moves at the switch. | part 03 § 4.7; `V31/ResolveCompiler.Requires.cs:30-35, 71` |
| D13 | **`onEmpty` on a `computed` and a `call` node** (R583, R587). The header member is required: `{ "action": "accept", "sentence": false }`, or `"fail"` with `true` or a string. A check carries none. After the value is computed and fits its format, `V32/Run/EmptyValue.cs` (plan-15, D7) says whether it is empty: `null` as a whole, blank text, an empty list, or an object whose every member is `null`, blank text or an empty list; a boolean, a number and a choice never are. `accept` keeps the value. `fail` fails the node with the sentence. On a `call` the value is what the function returns. `sentence: true` is the engine's draft "A value this step needed came out empty." (R595), which serves a `call` node too. | #1593; P32; R67; ruling 27; R583, R587, R595 |
| D14 | **Step 42** writes `"onEmpty": { "action": "accept", "sentence": false }` on every `computed` node that is not a check, and on every `call` node, at the member's place in part 01's table. It runs **after plan-10's step 34**, which adds a `computed` node `<input id>_text` through the rewriter, and before the derived members, 59a, 59b and the last write (`plan-03`, D4). It reports nothing (part 09, row 42). On the fixtures it changes two files. | part 09 § 4, step 42; `plan-10`, D10 |
| D15 | **A `computed` node may name a catalogue format.** The check that ties a format to an entry is for agent nodes (`V31/SourceTypes.Nodes.cs:113-128`); one registry serves every kind. Task 3 pins it with a test. It settles plan 19's third carried point with no ruling. | the code read |
| D16 | **A deliverable's `if` reads no text through a list operation's item** (R599). "As for a direct read": 31's rule refuses a node read's `content` and allows a text field read after `value` (`V31/ExpressionChecker.cs:244-256`). So `ReadsContent` is asked of a local read in the two forms that are a node's text: `item.value.content` where the frame's list is a loop's `.items`, and `item.value.nodes.<id>.content` there. Each is refused with the sentence a direct read gets. A text field of an element's value (`item.value.value.<field>`, or `item.value.<field>` over a plain list) is allowed, as a direct `node.x.value.<field>` is. | R599; `V31/ExpressionChecker.cs:244-256` |
| D17 | **`missing_some` may be a condition.** `IsMissing` accepts both names: at a top-level condition, at an `if`'s condition, and as the inner rule of `filter`, `some`, `all` and `none`. | part 03 § 4.4; `V31/ExpressionChecker.cs:82, 100` |
| D18 | **New sentences are drafts** until slice 6's review, each listed in the pull request: the inner rule that is not a condition; `item.parent` with nothing enclosing; a member a list operation's `item` does not have; a `merge` operand that is not a list, and lists of two types; a `reduce` that is not on numbers; a `reduce` over a list that can hold `null`; `missing_some`'s two literals, and a minimum above its paths; `onEmpty`'s default sentence. | part 03 § 15.1, item 13; K44 |

## Owner actions (not tasks)

1. Read the three times Task 4 reports. A bound on list operations returns to you only if one is over 2 seconds on the build machine (R275, R590).
2. After this plan is merged, dev packages published at 32 before it are published again: `requires.evaluator` moved, and a `computed` or `call` node needs `onEmpty`.

## Review Focus

1. **`item` must not leak between scopes.** A rule inside a loop, with a `filter` inside a `map`: `item.value` is the inner element, `item.parent.value` the outer, `item.parent.parent.value` the loop's item, and a failure in the inner rule leaves the stack empty for the next rule → `ItemsStack_IsEmptyAfterAFailure`, `ItemParent_ReachesEachLevel_AndThenTheLoop` (Task 4); `AnOuterRead_InsideAListOperation_IsADependencyEdge`, `ALocalRead_IsNot` (Task 2); `TheSamePath_InTwoFrames_IsTypedTwice` (Task 3).
2. **Unknown must stay unknown.** A list from a node that did not run gives `null` from `filter`, `map`, `merge`, `reduce`, `first` and `last`, `false` from `some` and `all`, `true` from `none` and `blank` → one conformance vector for each row of part 03 § 5.2 and of the run-time table above (Task 4).
3. **A `null` inside a value where the format allows none must fail the node, not pass; a value that is `null` as a whole goes to `onEmpty`** (R843). A `map` whose rule gives `null` for one element into a list of strings, and `first` of an empty list as a field of an `object` whose property is not nullable (plan 19's `<id>_codes` shape), each fail the node → `AComputedValue_WithANullInsideWhereNoneIsAllowed_FailsTheNode`. `first` of an empty list as the node's whole value is `null`, is not validated, and does what `onEmpty` says → `AWholeNullValue_GoesToOnEmpty_AcceptKeepsIt_FailFailsIt` (Task 6).
4. **An empty value must do what the node says.** `{ "concepts": [] }` with `accept` completes with the value; with `fail` fails with the sentence; a check is never asked; a `call` node's returned value is asked the same way (R587) → `OnEmpty_Accept_KeepsTheValue`, `OnEmpty_Fail_FailsWithItsSentence`, `ACheck_CarriesNoOnEmpty`, `ACallNode_WithAnEmptyReturn_DoesWhatItsOnEmptySays` (Tasks 5, 6).
5. **A long list must not multiply a pattern's time limit.** A `filter` over 1,000 elements whose rule holds a slow `matches` stops at the one budget → `PatternBudget_IsOneForTheWholeRule`, `PatternBudget_IsResetForTheNextRule` (Task 4).

---

### Task 1: The contracts, pushed and not pinned

**Files (in `external/consultologist-package-format`, branch `m40-build`; the one repository this plan pushes to):**
- `v32/constants.json`: `standardOperations` gains the eight standard names; `operations` gains `first` and `last` at `1.0.0`, and `blank` becomes `1.1.0`; `evaluator` `1.1.0` (R589).
- `v32/schemas/node-computed.schema.json`, `node-call.schema.json`: `onEmpty` required. `v32/schemas/resolve.schema.json`: `requires.operations` admits the two names.
- `v32/conformance/schemas/`: the **hand-written instances** change in the same commit. Each valid `computed` and `call` node instance gains `onEmpty`; one invalid instance of each is added without it; one invalid check instance is added that carries it. **Each added instance gets its entry in the `schemas` family of `v32/conformance/index.json` in this commit:** the check holds that family's cases equal to the example files on disk (`scripts/check-v31.py:717-720`, and its v32 copy).
- `v32/sentences.json`: D18's sentences, as drafts. `scripts/check-v32.py` if it lists operations.
- **Not here:** entries in `v32/conformance/index.json` for the vector folders. They are added with the export in Task 6: the contract repository's check refuses an entry whose folder does not exist (`check-v31.py:714-716`).

- [ ] **Step 1:** Make the commit, run the contract repository's own check, and push. The engine's pin does not move.
- [ ] **Step 2:** Full build and suite in the engine repository, unchanged. Commit nothing there.

### Task 2: The written form and the reads, not yet in the set

**Files:**
- Modify: `src/Consultologist.PackageFormat/V32/JsonLogicOperations.cs` (`Lists`; `Version` on the record, every copied operation keeping its present value; `All` unchanged), `V32/JsonLogicShape.cs`
- Test: `tests/V32Logic/JsonLogicShapeTests.Lists.cs`, `JsonLogicPrinterTests.Lists.cs`

**Interfaces:**
- Produces: `JsonLogicOperations.Lists : IReadOnlyList<JsonLogicOperation>`; `JsonLogicOperation.Version : string`; `JsonLogicShape.Check(JsonNode? rule, IReadOnlyList<JsonLogicOperation> set)`; `JsonLogicShape.Reads(JsonNode? rule, IReadOnlyList<JsonLogicOperation> set) : IReadOnlyList<RuleRead>` with `RuleRead(string Path, int Depth, bool Local, string Outer)`; `JsonLogicShape.Paths` unchanged in signature, returning outer reads only; `ShapeFaultKind` gains `MissingSomeMin`, `MissingSomePaths`, `MissingSomeMinAbovePaths`.

- [ ] **Step 1:** Tests. Arity of each operation, one row each. `MissingSome_NeedsALiteralMinOfAtLeastOne_AndALiteralArrayOfPaths`; `MissingSome_AMinAboveItsPaths_IsRefused`; `MissingSome_AMinEqualToItsPaths_IsAccepted`. `Reads_GiveEachPathItsDepth`; `ALocalRead_IsNot` an outer read (`item.value.x` at depth 1); `AnOuterRead_InsideAListOperation_IsADependencyEdge` (`item.parent.value.x` at depth 1 is the outer `item.value.x`; `node.a.value` at depth 2 is itself); `ItemAccumulator_IsLocal_InReduceOnly`; `MissingSome_PathsAreDependencyEdges`, and inside a `filter` its `item.value.x` path is local. Printer: each operation prints as `name(a, b)` and `TryParse` reads it back to the same tree; `AListOperation_PrintsItsInnerRuleBare`. With the set left at `All`, `filter` is still an unknown operation (the copied test stays).
- [ ] **Step 2:** Implement. If a printer test fails, the printer is changed in `V32/JsonLogicPrinter.cs` and the pull request says why the code read was wrong. Run `--filter "FullyQualifiedName~Tests.V32Logic"`, then the full suite. Commit.

### Task 3: The types, not yet in the set

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/ExpressionChecker.Lists.cs`
- Modify: `V32/ExpressionChecker.cs` (a frame stack in `Context`; `Check` gains the set; `IsMissing` takes both names; `ReadsContent` asked of local reads), `V32/ExpressionChecker.Operations.cs` (`blank` takes a list; `Judge` dispatches the new names), `V32/ExpressionSentences.cs`
- Test: `tests/V32Logic/ExpressionCheckerListsTests.cs`

**Interfaces:**
- Consumes: `JsonLogicShape.Reads` (Task 2).
- Produces: `ExpressionChecker.Check(rule, site, scope, formats, set)`; no other new public name.

- [ ] **Step 1:** Tests, each on a fictional format set (`med_list` of part 03 § 4.2; a loop over a list of strings; a loop's `.items`):
  - Results: the examples of part 03 §§ 4.2 to 4.4 type as stated, the two `med_list` rules and the `reduce` sum among them.
  - `Filter_NeedsACondition` (a number is refused; a boolean or `null` is accepted; a `missing` and a `missing_some` are accepted). `MissingSome_IsACondition`: at a top-level condition, at an `if`'s condition, and as a `filter`'s inner rule (D17).
  - `Filter_OfANullableList_IsNotNullableForTyping` (D4).
  - `ItemParent_WithNothingEnclosing_IsRefused`; `ItemId_OnAListOperationsItem_IsRefused`, and `content` and `title`.
  - `TheSamePath_InTwoFrames_IsTypedTwice`: `item.value.name` in a `map` over one list and in a `filter` over another, in one rule, each typed by its own element; neither is in `Reads`.
  - `ItemParentAccumulator_ReachesAnEnclosingReduce`.
  - `First_IsNotNullableForTyping`: `first(map(filter(codes, …), item.value.code))` fits a `string` leaf (plan-19's `<id>_codes`; R585).
  - `Map_OfANullableMember_GivesAListThatHoldsNull`, and it does not fit a list of `string`.
  - `AMember_ReadThroughANullableItem_IsNullable`: in a `map` over a loop's `.items`, `item.value.value.term` is nullable and is refused as a non-nullable field of an `object` (A04-009), with and without an `if` on `item.value.state` around it (D5).
  - `ItemsElement_MembersRead`: `item.value.state`, `item.value.item.value` and `item.value.nodes.<id>.value` type inside a `map` over `.items`.
  - `Object_InsideMap_TakesTheTargetsItem`; `Object_InsideAnIfInsideMap`, both branches; `AnIf_WithAStringAndAPlaintextBranch_IsRefused`; `Object_InsideMap_WithNoTarget_IsA04008`.
  - **Plan 19's rules, as stored there:** `In_OverAMapsResult` (its `match` filter); `ItemParent_AcrossTwoListOperations` (its `<id>_codes` rule); `TheDetectAssembly_Types`; `TheProposeAssembly_Types`, the `merge` of a `map` over the loop's `.value` and a `map` over `filter(.items, item.value.state !== "completed")` that reads `item.value.item.value` (R586).
  - `Merge_OfTwoElementTypes_IsRefused`; `Merge_OfASingleValue_IsRefused`.
  - `Reduce`: a text start, a `null` start, a nullable read as the start and a rule that can give `null` are each refused with R40's sentence; `Reduce_OverAListThatCanHoldNull_IsRefused`, with `+(item.accumulator, item.value)` over a list of `number | null`, and it is accepted once the list is filtered (R597).
  - `Blank_TakesAList`; `Blank_StillRefusesANumber`.
  - `AComputedNode_MayNameACatalogueFormat`: a `computed` node whose format is `concept_candidates`, built by `object` inside `map`, types (D15).
  - `ADeliverablesIf_ReadingTextThroughAListItem_IsRefused`: `some(node.loop.items, !blank(item.value.content))` on a deliverable's `if`, and the same with `item.value.nodes.<id>.content`. Each asserts **the sentence's id**, the one a direct read of `node.x.content` gets there: a refusal for any other reason does not pass. Run with the set passed in (`All` plus `Lists`); with the set left at `All` the rule is refused at the shape step as an unknown operation (`V31/ExpressionChecker.cs:63-65`), which shows nothing. `ADeliverablesIf_ReadingATextFieldThroughAListItem_IsAllowed`: `some(node.loop.items, item.value.value.note === "x")`, as a direct `node.x.value.note` is (R599; D16).
  - `PlainConverts_KeepTheirOrder_InsideAListOperation`.
- [ ] **Step 2:** Implement D3 to D6, D9, D16 and D17. Run the class, then the full suite. Commit.

### Task 4: The evaluator, the `null` rows, the one budget and the timing, not yet in the set

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/JsonLogicEvaluator.Lists.cs`
- Modify: `V32/JsonLogicEvaluator.cs` (`Compilers` takes the set; `Var` reads the stack; `Evaluate` starts and clears the pattern budget), `V32/JsonLogicFunctions.cs` (`first`, `last`, `merge`, `blank` on a list, `MissingSome`; `matches` and `has_word` spend from the budget)
- Test: `tests/V32Logic/JsonLogicEvaluatorListsTests.cs`, `LogicVectors.Lists.cs`, `PatternBudgetTests.cs`, `ListTimingTests.cs`

- [ ] **Step 1:** Tests. One for each cell of *The operations, exactly*, of its run-time table and of part 03 § 5.2. The examples of part 03 with their stated values. `ARuleThatGivesNull_ForAnElement_CountsAsFalse`. `ItemParent_ReachesEachLevel_AndThenTheLoop`. `ItemsStack_IsEmptyAfterAFailure`: a rule that fails **mid-walk**, after a frame is pushed (a `filter` whose inner rule runs the pattern budget out on a later element, with the setting lowered in the test), then a second rule on the same evaluator that reads the loop's own `item.value` and gets the loop's item. A declined rule will not do: it returns before any evaluation and pushes no frame (`V31/JsonLogicEvaluator.cs:248-249`). `TwoThreads_EvaluateListRules_WithoutCrossing` (the lock; 31's comment at `V31/JsonLogicEvaluator.cs:99-104`). `ARuleOfDepth32_Evaluates`. With the set left at `All`, a rule that names `filter` is still declined.
- [ ] **Step 2:** `PatternBudgetTests`, with the setting lowered in the test: `PatternBudget_IsOneForTheWholeRule` (a `filter` whose rule holds a slow `matches`, over enough elements to pass the budget, fails as a timed-out pattern); `TwoMatches_OutsideAnyList_ShareOneBudget`; `PatternBudget_IsResetForTheNextRule`; `ARuleWithOneFastMatch_IsUnchanged`.
- [ ] **Step 3:** Implement D7, D8, D8a and D10. Start from the probe's shape; it is not copied as it stands. `all`, `none`, `reduce` and `missing_some` were not tried on the probe: if Corvus will not take our compiler for one of them, **block**.
- [ ] **Step 4:** `ListTimingTests`, on the engine's evaluator through `IJsonLogicRule.Evaluate`, data conversion included: (a) the probe's nested rule over 200 items; (b) the same over 1,000; (c) a `map` of a `filter` over a rows value of 10 MB (R296). Each writes its time to the test output on every machine. Each **asserts** the 2 seconds of R590 only when the environment variable `M40_LIST_TIMING_ENFORCE` is `1`, which the build machine's run sets and CI does not. Run it so on the build machine and paste the three times into the pull request. A time over 2 seconds there is a **block**: the bound returns to the owner (R275, R590).
- [ ] **Step 5:** Full suite. Commit.

### Task 5: `onEmpty` and step 42, written and not wired

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/Run/ComputedEmpty.cs`; `src/Consultologist.PackageFormat/Migration32/OnEmptyStep.cs` (42, not in the rewriter's list)
- Test: `tests/V32Run/ComputedEmptyTests.cs`; `tests/V32Renames/RewriterTests.OnEmpty.cs`

**Interfaces:**
- Consumes: `EmptyValue.IsEmpty` (plan-15, D7).
- Produces: `ComputedEmpty.Decide(JsonNode? value, JsonNode format, JsonObject onEmpty, FormatSet formats) : EmptyOutcome` (`Keep`, or `Fail(string sentence)`); `OnEmptyStep : IRewriterStep`.

- [ ] **Step 1:** Tests: `OnEmpty_Accept_KeepsTheValue`, for `null`, `""`, white space, `[]`, `{ "concepts": [] }`; `OnEmpty_Fail_FailsWithItsSentence`, with `true` (the draft default) and with a string; `ABooleanANumberAndAChoice_AreNeverEmpty`; `Step42_WritesAccept_OnAComputedAndACallNode`; `Step42_WritesAccept_OnTheNodeStep34Added`; `Step42_LeavesAChecksHeader`; `Step42_OnTheFixtures_ChangesTwoFiles`.
- [ ] **Step 2:** Implement. Full suite. Commit.

### Task 6: The switch

**Earlier plans' tests this task turns, each rewritten here and listed in the pull request:**
- The copied tests that hold a list operation refused: in `tests/V32Logic/JsonLogicShapeTests.cs`, `JsonLogicEvaluatorTests.cs`, `ExpressionSentencesTests.cs` (S03-006's allowed list), and the printer golden `refused.json`.
- The copied `JsonLogicOperationsTests` (21 standard and 18 custom, plus what plan-10 added; the one version), and every copied test that pins the one operation version in `lock.json`, `versionsRan`, the toolchain or the engine's capabilities.
- `plan-14`'s `AComputedNode_ThatBuildsAList_FitsItsNamedFile`, written against `Fitter` because no rule could build a list; it becomes a real rule with `map`.
- `plan-10`'s tests of step 34 that pin the header of `<input id>_text` or publish the raised inline package: the header gains `onEmpty` (D14).
- Any test of an earlier plan that holds `onEmpty` refused on a `computed` or `call` node, and every test that builds a `computed` or `call` header in code, which now needs the member.
- The copied test of a pattern's time limit, where it holds one limit for each pattern (D10).
- `plan-13`'s `SentBytesTests` must pass **unchanged**: no prompt, sent format, render or output moves here. A change there is a **block**.

**Files:**
- Modify: the pin of the package-format repository; `V32/JsonLogicOperations.cs` (`Lists` folded into `All`); `V32/SourceShapes.cs` (`NodeComputed`, `NodeCall` gain `onEmpty`); `V32/SourceParser.Nodes.cs`; the four version sites of D11, `V32/Toolchain.cs` and `V32/RequiresCheck.cs`; `V32/Run/PlanRunner.cs` (the copy of `V31/Run/PlanRunner.cs:406-433`: `ComputedEmpty.Decide` after the fit, and for a value that is `null` as a whole, which is not fitted) and `V32/Run/PlanRunner.Calls.cs` for a `call`'s value (the copy of `V31/Run/PlanRunner.Calls.cs:78`, where the call settles with what the function returned: `ComputedEmpty.Decide` before that settle; `plan-15` extends this file and does not create it); `Migration32/` (step 42 registered at D14's place); the 32 fixtures and goldens, regenerated; `external/…/v32/conformance/`, exported with `CONFORMANCE_EXPORT_V32`, its `index.json` gaining the new folders' entries, and pushed.
- Test: `tests/V32Run/ComputedNodesRunTests.cs`; `tests/V32Publish/ListOperationsPublishTests.cs`

- [ ] **Step 1:** Write the failing tests: *Review Focus* 3 and 4, among them `ACallNode_WithAnEmptyReturn_DoesWhatItsOnEmptySays`, run offline on a fictional function whose `return` is an empty list, once with `accept` (the node completes with `[]`) and once with `fail` (it fails with the sentence); `APackage_ThatUsesFirst_ListsItInRequires`; `APackage_ThatUsesFilter_DoesNot`; `APackage_ThatUsesBlank_RequiresIt_At110`; `TheStartCheck_ComparesEachOperationsOwnVersion` (a package that requires `blank` `^1.1.0` starts; one that requires `first` `^2.0.0` does not); `AComputedNode_WithoutOnEmpty_IsRefused`; `ACallNode_WithoutOnEmpty_IsRefused`; `ACheck_CarriesNoOnEmpty`; `AFictionalPackage_WithAListRule_PublishesAndRunsOffline`, whose `computed` node is part 03 § 4.2's `active_names` and whose macro `if` is its `some` rule; `ARuleOver1000ExpressionNodes_InsideAListOperation_IsRefused`, the count taking in the inner rule.
- [ ] **Step 2:** Move the pin; fold the set; wire the reader, the runner, the versions and step 42.
- [ ] **Step 3:** Regenerate the 32 fixtures and goldens. **What moves, and nothing else:**
  - the headers of `composer-sources/nodes/topic_tally.md` and `example-nested-note/nodes/section_count.md`, and the hashes over them;
  - `requires.evaluator` in every `resolve.json`, `evaluator` in every `lock.json`, and `versionsRan.evaluator` in every record golden, with the hashes over each (all three are written from `Toolchain.Evaluator`);
  - in `example-two-documents`, `general` and `test/general`: `requires.operations.blank`, `lock.json`'s `operations.blank`, and the record's versions.

  Anything else that moves is a **block**. Export the conformance vectors, add their index entries, push; re-pin.
- [ ] **Step 4:** Full suite; `.github/scripts/run-e2e.sh`. Commit.

### Task 7: The documents and the pull request

- [ ] **Step 1:** Documents: `docs/customizable-workflow/package-format-v32/index.md` (the operations under *Changes from 31*, with the table above; `onEmpty`; the versions; the one pattern budget); `engine-v32.md` (the versions; the budget's setting now covers a whole rule). The author documentation states two things part 03 asks for: "not over 65" is true when the age is missing (§ 5.1), and two lists are paired through a loop's `.items`, never by position (§ 4.3).
- [ ] **Step 2:** Full build and suite; each check script. Open the pull request into `m40-build`. Under *Decisions made during build*: every sentence of D18, the three times of Task 4, whether R599's gap was real, each earlier test rewritten, and the hashes that moved.

---

## What plan 19 needs, and where it is met

| Plan 19's line | Met by |
|---|---|
| `filter`, `map`, `first`, `some`, `merge`; `first` in `requires.operations` | Tasks 2 to 6; D12 |
| `object` as the inner rule of a `map`, and through an `if` inside it | D6; Task 3's `Object_Inside…` tests and `TheDetectAssembly_Types` |
| `item.parent` across two nested list operations | D3, D7; `ItemParent_AcrossTwoListOperations`, `ItemParent_ReachesEachLevel_AndThenTheLoop` |
| `in` with a `map`'s result as its list | Task 3, `In_OverAMapsResult`; no code change is expected, since `In` reads the list's `items` (`Operations.cs:340-376`) |
| `onEmpty` on a `computed` node, and P32's rule for a computed value | D13; Tasks 5 and 6 (R583) |
| The nesting of about 26 levels against 32 | `ARuleOfDepth32_Evaluates`; the bound is unchanged |
| Whether `first` gives a nullable type | No (R585; D4) |
| A member read through a loop item that may be `null` | It is nullable (D5). Plan 19's propose assembly is the two lists merged (R586), and `TheProposeAssembly_Types` holds it |
| Whether a `computed` node may name a catalogue format | Yes, by the code read; pinned by a test (D15) |

## Not in this plan

- **The second pull request** (`plan-21-formatter.md`): the formatter, step 46, the refusal of an unformatted file.
- **Area 12:** the four forms on a `judgement`'s answer, inside a list operation too (R65, R78), and steps 57 to 57b; step 40 and the row's `leaves` (R169, R588); a classifier's `question`.
- **Slice 4:** a derived `some` gate (R15, R115).
- **Milestone 42 and 44:** the evaluator swap (#1458, #1459); the `null` rules (#1453); pairing two lists (#1485); a wider `reduce` (R79).
- **Plan 19's hand-written files.** They are written after this plan is built and carry `onEmpty` from the start; step 42 does not reach them (R561, R579).

## Verification (end to end)

1. The full build and suite, the e2e script and each check script pass.
2. `V31FrozenTests` passes; `SentBytesTests` passes unchanged.
3. A fictional package with part 03 § 4.2's rules publishes at 32 and runs offline to the stated values.
4. The three times of Task 4, taken on the build machine, are in the pull request and each is under 2 seconds.

## Not verified while planning (the builder reports, and stops where noted)

- **Corvus on the engine's own path.** The probe called the library directly. The engine converts the data to text and back for each evaluation (`V31/JsonLogicEvaluator.cs:251-259`); Task 4's timing shows that cost.
- **Our own compilers for `all`, `none`, `reduce` and `missing_some`.** The probe tried `filter`, `map` and `some` only. A **block** in Task 4 if one is not taken.
- **What a run does with a 32 package stored before this plan, whose `computed` or `call` node has no `onEmpty`.** Owner action 2 has such a package published again; the plan builds no reading of an absent member (*Explicit over default*).
- **How a pattern "spends" from D10's budget.** 31 builds each `Regex` with a fixed time-out and caches it (`V31/JsonLogicFunctions.cs:341-361`), so a per-call remainder cannot be a cached instance's time-out as it stands. The builder chooses (a time-out passed at each match, or a check of the remainder before and after each match) and says which in the pull request.
- **Whether R114 treats a `computed` node's value as possibly `null`** under `onEmpty: accept`, where a `with` reads it (plan 19's `with.ids`).
- **How many copied tests build a `computed` or `call` header in code.** Not counted.
- **What the Web shows** for the new refusals; they arrive as publish refusals and no Web file is expected to change.
- **The 32 folders do not exist yet.** Every path under `V32/`, `Migration32/` and `tests/V32…` is as the earlier plans name them. Line numbers are 31's.
- Read in full for this plan: part 03; `milestone-size.md`; plan-19's needs; `V31/JsonLogicOperations.cs`, `ExpressionChecker.cs`, `ExpressionChecker.Operations.cs`, `JsonLogicEvaluator.cs`. Read by search: parts 01, 04, 05, 09 and 10; `design-rulings.md`; `producers.md`; `quick-rulings.md`; `package-questions.md`; `JsonLogicShape.cs`, `JsonLogicPrinter.cs`, `JsonLogicFunctions.cs`, `FormatReads.cs`, `FormatTypes.cs`, `ScopeTree*.cs`, `ResolveCompiler.Requires.cs`, `PlanRunner.cs`; plans 02, 03, 10, 13 to 19. Not read: `open-decisions-proposals.md` at source; 31's part 03.

## Revisions (2026-12-26, after the owner's rulings and the independent review)

The draft's twelve open points are ruled (R584 to R595): two pull requests; `first` and `last` not nullable for typing; plan 19's propose assembly as two lists merged; `onEmpty` on a `call` node too; step 40 whole in area 12; the versions; 2 seconds; one pattern budget; the default sentence. Of the reviewer's findings, those that touch this plan:

| Finding | What changed |
|---|---|
| 3 | A version for each operation, in the places that write one (four, counted again on 2026-12-27) and in `RequiresCheck` (D11); the `blank` lines join "what moves" in Task 6; a start-check test |
| 4 | R591's one budget is built in Task 4 with four tests (D10); part 03 § 12 is amended |
| 5 | `missing_some`'s literal paths are reads (D2), with `MissingSome_PathsAreDependencyEdges` |
| 6 | `missing_some` is accepted as a condition in three places (D17) |
| 7 | Task 1 edits the hand-written schema instances; the index entries for vector folders move to Task 6 |
| 8 | Step 42 runs after plan-10's step 34 (D14); plan-10's tests are named in Task 6 |
| 13 | Local reads stay out of `Reads` and `RefusedReads`; `filter` sets the operand's `null` aside; `item.parent.accumulator`; a deliverable's `if` (R599, D16) |
| 14 | The run-time table: an operand that is not a list, a `null` start, a `null` mid-walk; a minimum above the paths is refused |
| 15 | Stale text removed; the printer needs no overload; one pin; the default sentence serves `call`; two branch names, marked unchecked; D15 rests on the code alone; the timing test asserts on the build machine only (R590); a minimum equal to the path count is marked as the plan's own |
| O2 | A `reduce` over a list that can hold `null` is refused (R597) |

Findings 1, 2, 9, 10, 11 and 12, and O1, O3 and O4, are the second plan's.

**Ruled after the revision (2026-12-26):** the run-time cases part 03 § 5.2 does not list are as this plan writes them (R600): an operand that is not a list gives what a `null` list gives; a `reduce` whose start or rule gives `null` gives `null`; a `missing_some` minimum above its path count is refused at publish.

## Revisions (2026-12-27, after the second independent read)

A second reader, who wrote no plan and saw no earlier review, read this plan against the sources and counted the fixtures again by its own script; every count held. The owner ruled R843 to R845. What changed here:

| Finding or ruling | What changed |
|---|---|
| R843; F3 | A value that is `null` as a whole goes to `onEmpty` (R67); R585's failure is of a `null` inside a value. D4, the fact row and Review Focus 3 say so; the test is split in two |
| F2 | The one operation version is in four places, not five; `Toolchain.cs:57` is the evaluator's. `lock.json`'s `evaluator` and `versionsRan.evaluator` join "what moves" in Task 6 |
| F5 | D16 is limited to a node's text, as R599's "as for a direct read" says; the test asserts the sentence's id, is run with the set passed in, and has a twin for an allowed text field |
| F7 | `ItemsStack_IsEmptyAfterAFailure` fails mid-walk; a `call` node with `onEmpty` is run (R587); the 31 line where a call's value settles is cited, and `PlanRunner.Calls.cs` is said to exist at 31 |
| F10 | Task 1's new schema instances get their index entries in Task 1; the check's refusal of an entry with no folder is read, and is no longer "not verified" |
| F9 | The Spec list gains R600 and R843 |
| F11 | Two things a builder would guess are named under *Not verified*: the budget's spending against a cached `Regex`, and a stored 32 package with no `onEmpty` |

R844 and R845, and findings F1, F4, F6 and F8, are the second plan's.
