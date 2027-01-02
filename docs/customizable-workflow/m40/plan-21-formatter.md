# specVersion 32 the formatter and the one stored form Implementation Plan (Milestone 40, area 11b: the second pull request of area 11)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 11 in one plan. The owner ruled its twelve open points (R584 to R595), and R584 cut the area into two pull requests; this is the second. An independent reviewer, who did not write the draft, then read it against the sources and found this part not ready: the line-ending question was not answered, the stored form was under-specified, and the switch left out the conformance export and plan 19's hand-written files. Its findings are applied, with the owner's rulings R596 to R599. A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27, and the owner ruled its points (R843 to R845); its findings are applied. A third independent reader read it on 2026-12-27 and measured the writer again; the owner ruled R901, and its findings are applied, each after its source was opened. Two choices that reader left (a third was ruled by R923) were marked as the plan's own; both are ruled since (R1026; *Points the plan takes on its own*). The section *Revisions* at the end lists what changed. A fourth independent reader read it on 2026-12-28; the owner ruled R951, and its findings are applied, each after its source was opened; the choices that revision made on its own are listed under *Points the plan takes on its own*. A fifth independent reader read it on 2027-01-02; the owner ruled R1026 and the area ids (R1012), and its findings are applied, each after its source was opened.

## Context

Area 11 is two pull requests (R584), built **before area 10** (R551):

| Pull request | Plan | Holds |
|---|---|---|
| first | `plan-20-list-operations.md` | the list operations, `onEmpty` on a `computed` and a `call` node, step 42 |
| **second** | **this plan** | the formatter, its script, the refusal of an unformatted file, rewriter step 46 |

| What this plan holds | Issue | Rewriter step |
|---|---|---|
| The formatter, its script, "an unformatted file" | #1466, P42 | 46 (R481) |
| The four rule rewrites of the formatter | P42, R185 | none |

This plan is built on the first: two of the four rule rewrites are of list operations, which exist only after it. The build is run by factoryctl into `m40-build`, as area `11b` on branch `m40-area-11b` (R1012: the second plan of an area takes the area's id with a `b`). The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** one script rewrites a package to the one stored form and writes its derived members; publish and import refuse a file that is not in that form, and name the script; every migrated package is in it.

**Architecture:** the formatter is one pure class, `V32/Format/PackageFormatter.cs`, in the format library. It takes a package's files and gives them back in the stored form with a list of what it changed, each change of a named kind. It reads no disk and no clock. Three callers use it: the script; publish and import, as a check; the rewriter, as step 46. JSON is written by `System.Text.Json`'s writer with an encoder of our own, and every line end goes through `LineEndings` (`plan-03`, D2). **A file is judged after intake has converted its line ends** (R596), so a file with `\n` between lines is never unformatted for that. A fault the formatter can fix that is not layout is said by a sentence about that fault, which names the script (D6); "unformatted" is said only of layout and of a native path.

**Tech Stack:** .NET 10, xUnit, NSubstitute. `System.Text.Json` (`Utf8JsonWriter`, `JsonNode`, a subclass of `JavaScriptEncoder`). No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/03-rule-language.md` §§ 10 and 11; `01-files-and-members.md`, each file kind's member table; `09-migration-and-switch.md` § 4 (step 46) and A18; `producers.md`, round 11; `package-questions.md`, P42; `plan-03-line-endings.md` (D2, D4, D5, D12); `plan-20-list-operations.md`; `design-rulings.md`, R142, R185, R198, R238, R239, R247, R248, R341, R342, R344, R347, R351, R353, R356, R357, R481, R517, R561, R579, R584, R588, R592 to R594, R596, R598, R601 to R603, R764, R781, R844, R845, R901. `plan-02-renames.md` (D7, D8); `plan-22-leaves.md` (D7). Also `design-rulings.md`, R923 (ruled after the third read's revisions) and R951 (ruled after the fourth read); `producers.md`, round 11, for `producer`; `plan-20-list-operations.md` (D3, D8). Also `design-rulings.md`, R966. Also R960 and R962 (the one order of the rewriter's steps, part 09 § 5), R1012 (area ids) and R1026 (the two choices that were the plan's own), ruled after the fifth read.

## Counted, read and measured for this plan

| Fact | Basis |
|---|---|
| `sourceHash` is taken over each source file's text, with `\r\n` read as `\n` at 31. So the stored form changes it for every package | read, `V31/SourceHash.cs:22-37` |
| Source is `manifest.json`, a `README.md`, and every file under the nine folders. `notices.json`, `resolve.json`, `lock.json`, `publish.json` and `dag.mmd` are not | read, `V31/SourceHash.cs:39-43` |
| A header file at 31 is a `---` line, the header as JSON on one line, a `---` line, then the body | read, a fixture's `nodes/section_count.md` |
| `SourceShapes` holds one flat list of members for each file kind, and no order below the top level | read, `V31/SourceShapes.cs:44, 68-165` |
| 32's intake makes a `\n` file and a `\r\n` file alike, and one `sourceHash` | read, `plan-03`, *Global Constraints* (R342), the table *What changes to `\r\n`, and what stays* and Task 4's intake tests |
| The repository's `.gitattributes` is `* text=auto`; 31's check script reads `\r\n` as `\n` on purpose, refuses a stale `dag.mmd`, passes a folder that has none, and has `--write-dag` | read, `scripts/check-workflow-package-v31.cs:18-20` |
| `plan-03`'s `NoBareLineBreakTests` fails on a `\n` escape or a bare `WriteIndented` in V32 code outside `LineEndings.cs` | read, `plan-03`, D2 |
| `plan-03`'s step 59a already rewrites a lone `\n` or `\r` in every string of every JSON file and in each string literal of a template's body | read, `plan-03`, D5 |
| The rewriter's order today ends: the derived members (`DerivedStep`); 59a; 59b; the `\r\n` write, which has no number | read, `plan-02`, D7 and D8; `plan-03`, D4; R347 |
| Numbers keep their digits through `JsonNode`: `1.0`, `1e3`, `1.50`, `-0`, `0.1E-5`, a 23-digit integer and `2E+2` survive parse, reorder, `DeepClone` and an indented write; the write is idempotent | **measured** by the reviewer, .NET 10, `/home/factory/Projects/M40/scratch-rules-review/stj/Program.cs` |
| No built-in encoder escapes "only what JSON requires". `UnsafeRelaxedJsonEscaping` still escapes U+00A0, U+2028, U+007F and every astral code point; the default also escapes `é`, `<`, `&`, `'` and `+` | **measured** by the reviewer |
| A lone surrogate does **not** always make the writer throw. A parsed value whose text holds the escape `\ud800` throws `InvalidOperationException` on write, and on read as a string. A .NET string built in code that holds a lone surrogate is written **cut off at the surrogate, with no exception, as valid JSON**, when the encoder escapes only what D3 names: `"a\ud800b"` came out as `"a"` | **measured** by the third reader (`/home/factory/Projects/M40/scratch-third-read/area11/enc/Program.cs`, .NET 10.0.116) and run again by the planning agent; the earlier row said it always throws |
| A repeated key does **not** make `JsonNode` throw unless that object's members are accessed: `JsonNode.Parse` then `WriteTo` writes the repeated key through. 31's strict reader refuses one by its own check | **measured** by the second reader (the first review's row said it throws on first access, which holds only for an object the formatter reads into); read, `V31/StrictJson.cs:160-169` |
| A `JavaScriptEncoder` subclass on `Utf8JsonWriter` is honoured on .NET 10: U+007F, U+00A0, U+2028 and an astral character are written as themselves, the short escapes work, and `{}` and `[]` are written on one line | **measured** by the second reader, `/home/factory/Projects/M40/scratch-second-read/area11/enc/Program.cs` |
| Of the fixtures' header files, about four in ten have a body that does not end with a line end (152 of 356 on `migrated/` alone, with 6 empty bodies; 159 of 363 and 6 with the hand edits laid over. The earlier "172 of 395, 7" was the two folders added together, not an overlay) | counted by the second reader on `migrated/`; the overlay counted by the fourth reader |
| An element of a loop's `.items` has a member `item`, and `item` is also a root name | read, `V31/ScopeTree.Items.cs:128-134` |
| The contract repository's check requires every conformance family to have a row, with `exportedBy`, in the conformance chapter's table of the format document | read, `external/…/scripts/check-v31.py:724-733` |
| `ToJsonString` writes no final line end | **measured** by the reviewer |
| The 31 conformance folder holds `compiled-documents/*/resolve.json` (with `sourceHash`), `migration-vectors` and `refusal-packages` | read, `external/…/v31/conformance/` |
| Plan 19's hand-written files, about 70 in five folders, are laid over after the rewriter | read, `plan-19`, D4; R561, R579 |
| The checker refuses a path whose first segment is no root, as a read that does not exist | read, `V31/ExpressionChecker.cs:225-226` |
| When the rules do not type, `SourceCheck.Run` gives no expressions and still gives the scopes (`Resolution`) and the types | read, `V31/SourceCheck.cs:84-86` |
| Every member of a header is required; the parser refuses a header without one, with "is missing '<member>'" | read, `V31/SourceShapes.cs:87-108`; `v31/sentences.json` line 148 |
| `SourceDerived.Check` gives its derived values only when there is no refusal, and a written flag that differs from the derived one is a refusal. The class that holds the values, `Derivation`, is private | read, `V31/SourceDerived.cs:76, 93-109`; `SourceDerived.Flags.cs:144-166` |
| `plan-02`'s `DerivedStep` uses "the derivation publish itself uses" and names no function | read, `plan-02-renames.md`, D8 |
| `?:` is refused by S03-006, the sentence of every unknown operation; a comparison with three operands by S03-010, the sentence of every wrong operand count; a wrong derived member by S03-036, S04-015 or S04-016 | read, `V31/JsonLogicShape.cs:123-128, 154-160`; `V31/SourceDerived.Flags.cs:156-165`; `v31/sentences.json` |
| 31's check script skips every symbolic link, refuses to write `dag.mmd` through one, draws `dag.mmd` from a compiled `resolve.json`, and gets its refusals from `PackagePublish.CheckAsync` | read, `scripts/check-workflow-package-v31.cs:22-25, 169-170 (lines 126-128 build the options), 188-197` |
| The engine's canonical JSON writes a control character's escape with lower-case hex digits | read, `V31/CanonicalJson.cs:126` |
| A stored test's `fileHash` in the publish report is taken over the test file's text | read, `V31/Publish/PackageTestFile.cs:63` |
| The printer already reads its own text back, and "any change to its output is a major version" | read, `V31/JsonLogicPrinter.cs:10-16, 186` |
| The checker's roots are seven: `input`, `node`, `check`, `item`, `pass`, `param` and `run`, with `deliverable` under `checks/`. `profile` has a sentence of its own, and `snippet`, `part`, `macro`, `renderer` and (outside `checks/`) `deliverable` share one | read, `V31/ExpressionChecker.cs:33, 39-42, 221-224` |
| **The engine rewrites `manifest.json` itself before the check, and not in the stored form.** The publisher replaces `name` and `version` and writes the manifest again with `WriteIndented` and `UnsafeRelaxedJsonEscaping`; the check script does the same for `--version`. Both run before the publish check | read, `Api/V31/V31PackagePublisher.cs:83-87, 476-494`; `scripts/check-workflow-package-v31.cs:290-304` |
| With those options U+00A0, U+202F, U+2028, U+007F, U+0085 and an emoji are written as `\u` escapes; `é`, `’` and `«` as themselves; an ASCII manifest comes out as the stored form | **measured** by the fourth reader, .NET 10.0.116, `/home/factory/Projects/M40/scratch-fourth-read/area11/man/` |
| `producer` is a derived member on every kind but `agent`: "Everywhere else the producer follows from the kind. The formatter writes it, and publish refuses a header whose value is wrong or missing and names the formatter". A wrong one is refused today by S01-028, which an agent node's own wrong choice shares | read, `producers.md`, round 11; part 04 § 1; `V31/SourceSentences.cs:146-151` |
| The types step, which runs before any derivation, reads `reproducible` and refuses a `computed` or `rendered` node whose value is not `true`, with S01-027, which an agent node's own value shares | read, `V31/SourceTypes.Nodes.cs:95-104` |
| S03-006 and S03-010 are said by the shape check inside `SourceCheck.Run`, and "is missing" by the parser. The copied tests of a comparison with three operands are checker tests and pass no door | read, `V31/JsonLogicShape.cs:123-128, 154-160`; the fourth reader's citations `tests/V31Logic/ExpressionSentencesTests.cs:95, 147` and `JsonLogicShapeTests.cs:46`, not opened for this revision |
| `plan-03`'s three line-break sentences are: a lone break in a string; a break in a pattern that is not in an allowed form; a break inside one line of an array | read, `plan-03-line-endings.md`, D12 |
| The bounds a rule is held to: 32 JSON levels and 1,000 expression nodes | read, `V31/SourceBounds.cs:26-29` |
| 31's splitter gives an empty body for a file that ends at the closing fence, with or without a line end | read by the fourth reader, `V31/FrontMatter.cs:28-35`; not opened for this revision |

## Global Constraints

- **Protected paths, never edited:** `.github/`, `.claude/`, `AGENTS.md`, `CLAUDE.md`, `CLAUDE.local.md`, `.mcp.json`, the runbook, every approved plan's file, `scripts/m39-build/`, and the whole of `docs/customizable-workflow/package-format-v31/`.
- **31 is frozen.** No file under either `V31/` source folder or `external/…/v31/` changes.
- **Shared code is not changed by this plan.** A change the builder finds it needs there is a **block**.
- **32 stays a preview.** Storage stays 13.
- **The formatter never changes what a package means, and never throws.** A file it cannot read is returned as it came, with the reason.
- **No line break of its own.** Every line end the formatter writes comes from `LineEndings`; `NoBareLineBreakTests` holds it.
- **No placeholder for a struct a later plan fills** (R168). `expect.reproducible` is written in the form each kind has when this plan starts; step 40 stays whole in area 12 (R588).
- **Fictional inputs only.** Tests call no live service and no model. Commits are signed by the build user's key; nothing is merged, tagged, released or deployed by the session.
- **Every task ends green:** `dotnet build Consultologist.sln` and `dotnet test Consultologist.sln --filter "FullyQualifiedName!~Consultologist.Web.E2E.Tests"` pass on the task's last commit, which is pushed. A task that cannot be brought green is a **block**.

## What is built, and what is not

| Thing | Before this plan | After | Ruling |
|---|---|---|---|
| The formatter | none | `PackageFormatter.Format`, and `scripts/format-workflow-package.cs <package-dir> [--write]` | P42; R185 |
| The stored form | a header on one line; any member order | as *The stored form, exactly* below | R185, R238, R248 |
| An unformatted file | not a notion | refused at publish, at import and by the check script, with the script named | P42 |
| A file with `\n` between lines | converted at intake | the same; never unformatted for that | R596 |
| A lone `\n` or `\r` in a string | refused at publish (R351); rewritten by step 59a | also rewritten by the formatter, in every string but a line of an array, which is split (R901) | R198, R598, R901 |
| The derived members | written by the author, checked at publish | written by the formatter, checked at publish, whose sentence gains the script's name | round 11 |
| `?:` and a comparison with three operands | refused, by the sentence of every unknown operation and of every wrong operand count | still refused, each by a sentence of its own that names the script (D6); the formatter rewrites them | part 03 §§ 4.6, 11.1 |
| `dag.mmd` | written by publish; `--write-dag` on the check script | also written by the format script with `--write`; a package with none passes the check script, as today | R247, R594 |
| Rewriter step 46 | not built | the formatter, after 59b and before the last write | A18; R481 |
| The packages kept in git | `\n` | unchanged | R342, R596 |
| The Editor running the formatter | no | no; Milestone 41 | P42 |

## The stored form, exactly

**Which files.** The formatter rewrites `manifest.json`, every `.json` file under the nine source folders (index files and the files under `tests/` among them), and the header of every header file there. It returns every other file as it came: a `README.md`, `notices.json`, `resolve.json`, `lock.json`, `publish.json`, `dag.mmd`, and any file under a source folder that is neither JSON nor a header file.

**JSON text.**

| Point | Stored form |
|---|---|
| Indentation | two spaces; one member or one list element to a line, as `Utf8JsonWriter` writes with `Indented` and `IndentSize` 2 |
| Line end | `LineEndings.Stored`, also once at the end of a `.json` file. The writer writes no final one, so it is appended. A header file's end is its body's (below) |
| An empty object or list | `{}` or `[]` on one line, as the writer writes it |
| A number | its digits as written; never re-rendered |
| A string | only the escapes JSON requires (R592): `"`, `\` and U+0000 to U+001F, the short form where JSON has one (`\r`, `\n`, `\t`, `\b`, `\f`) and `\u` with four **lower-case** hex digits otherwise (`\u001f`), as the engine's canonical JSON writes them (`V31/CanonicalJson.cs:126`). Every other character is written as itself: `é`, `<`, `&`, `'`, `+`, U+007F, U+00A0, U+2028 and an astral character |
| `true`, `false`, `null` | lower case |

**Member order.**

| Where | Order |
|---|---|
| The top level of each file kind | V32's `SourceShapes` for that kind, which the renames plan holds to part 01's tables. An index and the manifest follow their schemas' order |
| A struct the format defines, at any depth: `expect`, `dependsOn`, `onEmpty` and the other `on…` structs, `stop`, `prompt`, a part, an input, `source`, `entry`, `body`, `markers`, `classifier`, `retry` | a new table, `V32/Format/StoredOrder.cs`, written from part 01's tables. A test holds it and `SourceShapes` to the order of `properties` in the v32 schemas |
| A map keyed by a name an author chose: `inputs`, a node's `with`, `parts`, `bindings`, an `object` rule's fields, a snippet's `value`, a format's `properties` | the order written, always. The evaluator keeps an `object`'s field order in the value |
| A per-leaf `expect.reproducible`, which `retrieve` and `detect` have when this plan is built (R517) | the format's own order of its leaves, as `plan-22` D7 keeps it. Said here so that the formatted fixtures do not move again in area 12 |
| Any other object, at any depth, that is in neither row above: a test file's `outputs`, the maps under its `expect` and `expect.reads`, a `case`'s branches | the order written. This is the default: only a top level and a struct named above are ever reordered |
| A rule | untouched but for the rewrites below: an operation is an object of one key, and its operands are a list |
| A format file | its keywords in the order written; only white space and escapes change (R248), and a lone line break in one of its strings, a `default` among them, as in every string (R598) |
| A member the shape does not know | kept, after the known members, in the order written. It is never dropped; publish refuses it with the sentence it has today |

**A header file.** Line 1 is `---`. The header follows as JSON in the form above. Then a line `---`. The body follows, **byte for byte as it came**, but for the one rewrite below. Each of the two fence lines and the header ends with the stored line end. **The body's end is the author's:** the formatter adds no line end to a body and takes none away, since about four in ten fixture bodies end without one and an added one would move `bodyHash` and the prompt sent. A file with an empty body ends with the line end after the closing fence and nothing more. The header and body are split by V32's `FrontMatter`, not by the formatter's own reading.

**What is rewritten inside a value.**

| What | Becomes | Kind of change | Ruling |
|---|---|---|---|
| `?:` | `if` | refused spelling | part 03 § 11.1 |
| A `<` or a `<=` with three operands, the two comparisons JSON Logic itself takes three of | two joined by `and`, the middle operand written twice | refused spelling | part 03 § 11.1 |
| Inside a list operation, a `var` whose path does not start at a root; the empty path | `item.value.<path>`; `item.value` | native path | part 03 § 11.1 |
| Inside `reduce`, `current` and `accumulator` | `item.value` and `item.accumulator` | native path | part 03 § 11.1 |
| A lone `\n` or `\r` in any string of a JSON file or a header, a title included | `\r\n` | line break | R198, R351, R598 |
| A lone `\n` or `\r` escape in a string literal inside a template's body | `\r\n` | line break | R198; `plan-03`, D5 |
| A line of an array of lines (a part's `text`, a macro's `instruction`, a `description`) that holds a line break | two lines of the array, split there, by step 59a's own code; the joined text is the same | line break | R356, R901 |
| Inside a list operation, a path of a `missing`, and a path in a `missing_some`'s array, that does not start at a root | `item.value.<path>`, as for a `var` (`plan-20`, D8) | native path | part 03 § 11.1; `plan-20`, D8 |
| A derived member that is missing or wrong, `producer` on every kind but `agent` among them (R951) | what publish derives (D4) | derived member | round 11; R951 |

- **Not rewritten:** `!!`, `==`, `!=` and `log`; a `matches` pattern (R198; `plan-03`'s table of pattern forms); `var`'s array form and default, and an `if` with no else. R185 rules that spellings other than the four rewrites are left as written, so each keeps whatever refusal it has today.
- **A path that starts `item.value`, `item.parent` or `item.accumulator` is always the stored form** (R844). The formatter never reports it and never changes it. Without this, every correct rule over a loop's `.items` would be reported on every run, since an `.items` element has a member called `item` (plan 19's propose assembly reads `item.value.item.value`).
- **A native path needs no type.** A path inside a list operation whose first segment is no root's name is a native path and is rewritten, whether or not the package types: the checker would refuse it as it stands (`V31/ExpressionChecker.cs:225-226`), so no other reading exists.
- **A path that starts with a root's name is never rewritten.** The roots are the checker's own, all of them: `input`, `node`, `check`, `item`, `pass`, `param` and `run`, with `deliverable` under `checks/` (`V31/ExpressionChecker.cs:33, 42`). The five names the checker refuses with sentences of their own, `profile`, `snippet`, `part`, `macro` and `renderer`, are never rewritten either: this last is the plan's own choice. Such a path is either an outer read, a refused read, or the one case below, and it is left as written in each. (An earlier text gave three roots, `node`, `input` and `pass`; a builder who followed it would have rewritten `run.locale` or `check.a.value` inside a list operation and broken a valid rule.)
- **A bare `item.<member>` inside a list operation, where `<member>` is not `value`, `parent` or `accumulator`, is a native path and is rewritten** (R923, which widens R844 by one start): `item.status` becomes `item.value.item.status`. **`item.id`, `item.content` and `item.title` are left out** (R951): they are a loop item's members, the author most likely meant the loop's item, and `plan-20` D3 refuses each inside a list operation with a sentence that names `item.parent`. The formatter leaves them as written and reports nothing, so that sentence is said alone. Under `plan-20` D3 a list operation's `item` has only those three members, so no other reading exists there; it needs no type, as any native path. `ABareItemMember_InAListOperation_IsRewrittenAsNative` (Task 2).
- **One case the formatter will not decide** (part 03 § 11.1): any other path inside a list operation that starts with a root's name (any of the seven above but `item`) while the element's format has a member of that name. Nothing is changed and both spellings are reported. **To know the element's format the formatter types the list operand** with `ExpressionChecker.ListElement` (Task 2), from the scopes and types `SourceCheck.Run` still gives when the rules themselves do not type (`V31/SourceCheck.cs:84-86`). Where the list operand cannot be typed (the package does not parse, or does not resolve), the path is left as written and **nothing is reported** (ruled, R1026: by R844 the report is a line of output and nothing more). `ListElement` takes no frame, so a list operand that itself reads an enclosing list operation's `item` cannot be typed, and by the same rule nothing is reported for a path inside it. **An undecided path never changes the script's exit code and never refuses a publish or an import** (R844): it is a line in the script's output and, in the rewriter, a hand-edit notice (D10).
- **After a line break is rewritten or a line is split,** a description over 500 code points and a file over a byte bound are refused for that, as `plan-03` D5 says of step 59a (R353, R357), and the script lists the file with that reason. **The rewrite of a three-operand comparison adds two JSON levels and writes the middle operand twice,** so a rule at 32 levels or near 1,000 expression nodes passes a bound after `--write` (`V31/SourceBounds.cs:26-29`); it is then refused for that bound, and the script lists the file with that reason too.
- **A body is not touched except for a lone break in a string literal.** The code is step 59a's (`Migration32/LiteralSteps.cs`): if it is not callable on one file's text as it stands, it is lifted into the format library and 59a calls the same function.

**A file the formatter cannot read.** A JSON file or header that does not parse, that holds a repeated key at any depth, or that holds a lone surrogate in a string or in a member's name is returned as it came and listed with its reason. **A lone surrogate is looked for explicitly, and the writer is not relied on to refuse one** (measured: it cuts a string built in code at the surrogate and says nothing). The same token walk that looks for a repeated key looks at each string and each name for an escape `\ud800` to `\udfff` that is not half of a pair, and for bytes that are not UTF-8. `StoredJson.Write` also walks the value it is given, names included, before it writes, and answers "cannot be written" for a lone surrogate, so that a caller that hands it a value built in code is refused and not cut. **A repeated key is looked for explicitly,** by a walk of the tokens as 31's strict reader makes (`V31/StrictJson.cs:160-169`, in its V32 copy): `JsonNode` writes one through without complaint in an object the formatter never reads into, such as a format file or an author-keyed map. It is not "unformatted": publish's own refusal of it speaks.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | **The formatter is one pure function.** `PackageFormatter.Format(files, registry)` takes a package's files after intake's conversion and gives the files in the stored form, the changes, what it would not decide, what it could not read, and why the derived members were not written. The script, the publish check and step 46 all call it. | P42; R185 |
| D2 | **Each change has a kind,** one of: `white space`, `member order`, `escape`, `native path`, `refused spelling`, `line break`, `derived member`. The kind decides which sentence publish says (D6). | part 03 §§ 4.6, 11.2; the review |
| D3 | **An encoder of our own on the library's writer.** `V32/Format/StoredJsonEncoder.cs` subclasses `JavaScriptEncoder` and escapes only `"`, `\` and U+0000 to U+001F, the `\u` form in lower-case hex. It is never the guard against a lone surrogate: `StoredJson.Write` looks first (*A file the formatter cannot read*). Task 2 writes the test of U+00A0, U+2028, U+007F and an astral character **first**; if `Utf8JsonWriter` escapes any of them in spite of the encoder, it is a **block**, and the planning agent brings the choice of a writer of our own. | R592; measured |
| D4 | **How they are derived.** `SourceDerived.Check` cannot be used as it stands: it gives no value when a written flag is wrong, and a header that lacks a derived member does not parse (both read). So Task 2 adds one function to `V32/SourceDerived.cs`, `SourceDerived.Derive(package, types, resolution, expressions, templates, dialect) : PackageDerived?`, which runs the same derivation with **every written derived member set aside** and gives the values, or `null` when the package does not type. `plan-02`'s `DerivedStep` calls the same function from this plan on. Before it parses, `DerivedMembers` works on a copy of the files in which each header's `dependsOn`, on every kind but `agent` and `detect` its `expect.reproducible`, and on every kind but `agent` its `producer` (R951) is replaced by a fixed stand-in of the right shape. **The stand-in must be the value the steps before the derivation accept,** because the types step reads `reproducible` and refuses a `computed` or `rendered` node whose value is not `true` (S01-027, `V31/SourceTypes.Nodes.cs:95-104`): it is `true` on those two kinds, the per-leaf `true` on `retrieve`, and the kind's own producer for `producer`. The stand-in is never written; `Derive` sets the written members aside and gives its own values. **`Derive` gives `null`** when the package does not type, and also when the derivation itself refuses: a circle (A05-003) or S03-044. **A flag the derivation does not know** (no template reads were had, `V31/SourceDerived.Flags.cs:154`) is never written. So a header that lacks a derived member is repaired, and one that lacks any other member still does not parse (D5). **The derived members the formatter writes:** `dependsOn.model`, `dependsOn.run` and `dependsOn.profile` on every node and check, from the copied `SourceDerived.Flags`; `expect.reproducible` on every kind but `agent` and `detect`, in the form that kind has today: `true` on `computed` and `rendered`, the derived value on flow nodes and `call` (R239), the per-leaf `true` on `retrieve` (R517); **`producer` on every kind but `agent`, the one the kind has** (R951; round 11: on an agent node it is the author's choice and is left as written). | round 11; R951; part 03 § 11.2; R588; `V31/SourceDerived.cs:76, 93-109` |
| D5 | **A package that does not type** (R593). The layout, the rule rewrites and the line breaks are always written; of the rule rewrites, a native path needs no type and the undecided case is reported only where the list operand types (above). The derived members are written only when the package then parses and types. Otherwise `NotDerived` holds the refusals, and the script says the derived members were not written. | R593 |
| D6 | **Which sentence.** Publish and import run `Format` on the package after intake. A change of kind `white space`, `member order`, `escape` or `native path` makes the file **unformatted**: one sentence for each such file, naming the file and the script. A `refused spelling`, a `line break` and a `derived member` are each said with a sentence that names the script. **They are three kinds and ten sentences, five new and five that gain the script's name:** `?:` and a comparison with three operands are refused at 31 by S03-006 and S03-010, which are the sentences of every unknown operation and of every wrong operand count and so cannot name the script; each gets **a new sentence of its own** in `v32/sentences.json`, said in place of the shared one for that spelling only: for `?:`, and for a `<` or `<=` with three operands (any other comparison with three operands keeps S03-010, and is not rewritten). **Where each is said (the plan's own choice; the fourth read, finding 6):** the two spellings are new fault kinds of V32's shape check, and the missing derived member is a new refusal of V32's parser, so the sentence is said by the code that finds the fault and nothing is taken out of another list by matching its text. The door adds only "unformatted". A wrong derived member keeps S03-036, S04-015 or S04-016, whose text gains the script's name. **Two derived members are refused today by a sentence an agent node's own choice shares,** which the script cannot fix there: a wrong `expect.reproducible` on a `computed` or `rendered` node (S01-027) and a wrong `producer` on a kind other than `agent` (S01-028). Each gets a new sentence for the derived case, with the script's name; S01-027 and S01-028 stay as they are for an agent node. A missing derived member gets a new sentence, in place of the general "is missing '<member>'", for the derived members only. Two of `plan-03`'s three line-break sentences (its D12) gain the script's name: a lone break in a string, and a break inside one line of an array. **The third, a break in a pattern that is not in an allowed form, does not:** the formatter leaves a `matches` pattern as written. The builder takes the next free id in each new sentence's family and lists all ten in the pull request. A file with changes of both sorts gets both. A file the formatter could not read gets neither from here. `dag.mmd` is not part of it: publish writes its own (R247). | P42; part 03 §§ 4.6, 11.2 |
| D7 | **Judged after intake** (R596). "Would change" compares `Format`'s output with the file as intake's conversion left it. So line ends between lines never make a file unformatted, a Linux checkout under `* text=auto` passes, and the hand-edit folders and the packages' repository need no `* -text`. The check script converts the same way before it compares, as 31's reads `\r\n` as `\n`. | R596; `plan-03`, *Global Constraints* (R342) and the table *What changes to `\r\n`, and what stays* |
| D8 | **The script.** `scripts/format-workflow-package.cs <package-dir> [--write]`. Without `--write` it lists each file it would change and the kinds, and writes nothing: exit code 0 when nothing would change, 1 when something would, 2 when it could not finish (a file it could not read, derived members not written, or a drawing that could not be compared, below). **When both hold, 2.** An undecided path is listed and changes no exit code (R844). With `--write` it writes what it can, and `dag.mmd` by the check script's own drawing code: exit code 0 when all is written or nothing needed writing, 2 when it could not finish; never 1. It writes `\r\n`, whatever the checkout's own line ends. **Links:** it reads the folder as the check script does, skips every symbolic link and reparse point, file or folder, and with `--write` refuses a target that is a link (exit code 2, nothing written through it), as `scripts/check-workflow-package-v31.cs:22-25, 192-197` does for `dag.mmd`. **`dag.mmd` needs a compiled package** (the drawing is made from `resolve.json`, `:188`), so `--write` runs the whole publish check on the formatted files: a package that types and does not compile gets its files written and no `dag.mmd`, and exit code 2 with the refusals. Without `--write`, a `dag.mmd` that is there and differs from the fresh drawing is listed and counts as "would change"; a folder with none is not listed for it (R594; both ruled, R1026). **Without `--write` the publish check is run only when a `dag.mmd` is there.** If the package then does not compile, no fresh drawing exists: the drawing is listed as **not compared**, with the refusals, and the exit code is 2 (R1026), which is what `--write` gives for the same package. **`--write` cannot be undone by the script,** and a failure part-way leaves the files written so far: the script says both in its first line of output and in its help, and tells the author to commit first. **No file is ever left half-written** (R951): each is written to a new file beside it and moved over the old one. **With `--write` every file the formatter read is written, changed or not,** so that a folder that came with `\n` line ends does not end mixed: this second point is the plan's own choice. | R185, R247, R593 |
| D9 | **The check script says "unformatted" from one place.** It gets its refusals from `PackagePublish.CheckAsync` (`check-workflow-package-v31.cs:169-170`), and Task 4 puts D6's refusal there, so the script says it once and has no check or switch of its own. Its refusal of a stale `dag.mmd`, its pass for a folder with none, and `--write-dag` are the copied script's and are kept (R594). The test fixtures carry no `dag.mmd`. | R247, R594; `check-workflow-package-v31.cs:18-20` |
| D10 | **Step 46 is the formatter.** It runs after `DerivedStep`, 59a and 59b, and before the rewriter's last `\r\n` write. **Its place in the step list is exact: immediately after 59b, and the last step before the write,** as the one order of part 09 § 5 has it (`… the derived members; 59a; 59b; 46; 56, 58, 58a, 59; the write`; R960). `plan-25`'s steps 56 to 59 are not there yet and are registered after 46. `TheStepList_Runs46_After59b_AndBeforeTheWrite` holds it, and `plan-03`'s test of the list's end is turned (Task 4). `DerivedStep` stays where `plan-02` put it; on the rewriter's output step 46 then changes no derived member, and a test holds that. Every later plan's step that changes which nodes exist is placed before it; slice 4's comparison of each `if` with its derived gate comes after it (A18). It has no report line for layout. An undecided path is a hand-edit notice; by R844 a path that starts `item.value`, `item.parent` or `item.accumulator` is never one. `NotDerived` is not an error of this step: the package's own refusals are reported where they are today. | A18; R347, R481; `plan-02`, D7 and D8; `plan-03`, D4 |
| D11 | **Tests that build a package in code** pass it through `Formatted.Of(files)`, a test helper over `PackageFormatter.Format`, at the place each test project builds its upload. **A test whose subject is a fault the formatter would repair** builds the package without that fault, passes it through `Formatted.Of`, and then puts the one fault into the formatted bytes with `Faulted.Of(formatted, file, edit)`, a second helper that applies one text edit to one file and nothing else. So the package is in the stored form in everything but the subject, and the test gets its own sentence and not "unformatted" beside it (D6 gives a file with changes of both sorts both sentences, and a package built in code and left raw has its header on one line). Task 4 lists them. The refusal of D6 sits at the doors (publish, import, the check script) and not in `SourceCheck.Run`, so the copied tests of the parser and the checker need no change **for "unformatted"**. They do change for D6's new sentences, which the shape check and the parser now say: the copied checker tests of `?:` and of a three-operand `<` or `<=`, and the copied parser tests of a header that lacks a derived member, assert the new sentence. Those tests pass no door, so `Faulted.Of` is not for them. Task 4 lists them. | judgement; the review |
| D12 | **A new conformance family, `stored-form`:** pairs of a file as written and the same file in the stored form, one pair for each row of *The stored form, exactly*, and one file that cannot be read. The stored form is part of the contract from Task 1. | the review; judgement |
| D13 | **New sentences are drafts** until slice 6's review, each listed in the pull request: an unformatted file; the ten sentences of D6 (five new, five that gain the script's name); the formatter's "both spellings" notice; "the derived members were not written"; the script's lines for a link, for `--write` that cannot be undone, for a drawing that was not compared (D8), and for a file refused for a bound after a line was split. | K44 |

## Owner actions (not tasks)

1. Approve the plan once it is on `main`: `sudo factoryctl add area m40 11b`, then `sudo factoryctl add plan m40 11b <this file's path>`. The id is `11b` (R1012); `add plan` on `11` would replace the first plan's pin.
2. Create its issue (`M40 build, area 11b: the formatter and the one stored form`, label `m40-area`).
3. After this plan is merged, dev packages published at 32 before it are published again from formatted files; a stored version is not rewritten.

## Review Focus

1. **The formatter must never change what a package means.** Formatting twice gives the same bytes; a formatted package publishes to the same `resolve.json` as before but for its hashes over source text; a body's bytes are untouched but for a lone break in a string literal; a rule with `!!` or `==` is left → `Format_IsIdempotent`, `Format_ChangesNoBody_ButALoneBreakInALiteral`, `Format_LeavesWhatItCannotRewriteExactly`, `TheFixtures_PublishTheSame_ButForSourceHashes` (Tasks 2, 4).
2. **A French note's characters must survive.** `é`, a no-break space, U+2028, U+007F and an emoji are each written as themselves, and read back equal → `StoredJson_WritesTheFourCharactersAsThemselves`, `StoredJson_EscapesOnlyWhatJsonRequires` (Task 2).
3. **The formatter must never throw, and never drop.** A file that does not parse, a repeated key, a lone surrogate, a member the shape does not know → `Format_AFileItCannotRead_IsReturnedAsItCame`, one case each; `StoredJson_AStringBuiltInCodeWithALoneSurrogate_IsRefused_AndNotCut`; `AnUnknownMember_IsKept_AfterTheKnownOnes` (Task 2).
4. **A checkout's line ends must not refuse a package.** The same package with `\n` and with `\r\n` between lines publishes alike, and neither is unformatted → `AnLfPackage_IsNotUnformatted`, `TheCheckScript_ReadsLfAsStored` (Task 4).
5. **The right sentence for each fault.** A wrong derived member, a `?:`, a lone break in a title and a mis-ordered header each get their own sentence, and each names the script → `EachKindOfChange_GetsItsSentence` (Task 4).

---

### Task 1: The contracts, pushed and not pinned

**Files (in `external/consultologist-package-format`, branch `m40-build`):** `v32/sentences.json` (D13's sentences, as drafts); `package-format-v32.md` (the stored form, as the section above, and D6's rule); `v32/conformance/stored-form/` with its hand-written pairs (D12), among them an empty object and an empty list on one line, a header file whose body ends with no line end, and a rule over `.items` that reads `item.value.item.value` and is unchanged; its entry in `index.json`, since the folder exists in the same commit; and **its row in the conformance chapter's table of `package-format-v32.md`, with `exportedBy`**, which the check requires of every family (`scripts/check-v31.py:724-733`, and its v32 copy). **The schemas' order of `properties` is read against part 01's tables here, by hand or by a throwaway script, and a schema out of that order is corrected in this commit;** the pull request lists each. The test that holds it runs after the pin (Task 4).

- [ ] **Step 1:** Commit, run the contract repository's own check, and push; the pin does not move. Full suite in the engine repository, unchanged.

### Task 2: The formatter, written and not called

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/Format/PackageFormatter.cs`, `StoredJson.cs`, `StoredJsonEncoder.cs` (D3), `StoredOrder.cs`, `RuleRewrites.cs`, `DerivedMembers.cs` (D4)
- Modify: `Migration32/LiteralSteps.cs` only if 59a's function must be lifted (see *A body is not touched*); `V32/SourceDerived.cs` (`Derive`, D4) and `Migration32/DerivedStep.cs` (it calls `Derive`); `V32/ExpressionChecker.Lists.cs` (`ListElement`, below)
- Test: `tests/V32Format/StoredJsonTests.cs`, `StoredOrderTests.cs`, `RuleRewritesTests.cs`, `DerivedMembersTests.cs`, `PackageFormatterTests.cs`

**Interfaces:**
- Produces:
  ```csharp
  public static class PackageFormatter
  {
      // files: each source file's bytes after intake's line-end conversion
      public static FormatResult Format(IReadOnlyDictionary<string, byte[]> files, TypeRegistry registry);
  }
  public enum FormatChangeKind { WhiteSpace, MemberOrder, Escape, NativePath, RefusedSpelling, LineBreak, DerivedMember }
  public sealed record FormatChange(string File, FormatChangeKind Kind, string What);
  public sealed record FormatResult(
      IReadOnlyDictionary<string, byte[]> Files,
      IReadOnlyList<FormatChange> Changes,
      IReadOnlyList<FormatUndecided> Undecided,   // file, the path, both spellings
      IReadOnlyList<FormatUnread> Unread,         // file, why it could not be read
      IReadOnlyList<SourceRefusal> NotDerived);   // why the derived members were not written (D5)

  // V32/SourceDerived.cs: the derivation with every written derived member set aside; null when the package does not type
  public static PackageDerived? Derive(SourcePackage package, PackageTypes types, Resolution resolution,
      PackageExpressions expressions, PackageTemplates? templates, DialectCheck? dialect);

  // V32/ExpressionChecker.Lists.cs: the element format of a list operand, typed in the scope outside; null when it does not type
  public static JsonNode? ListElement(JsonNode? listOperand, RuleSite site, ExpressionScope scope, FormatSet formats);
  ```
  The parameter types of `Derive` and `ListElement` are those `SourceDerived.Check` and `ExpressionChecker.Check` take in the V32 copy; the builder uses their real names and lists them in the pull request.

- [ ] **Step 1:** `StoredJsonTests`, the encoder first: `StoredJson_WritesTheFourCharactersAsThemselves` (U+00A0, U+2028, U+007F, an astral character). Run it against a bare `Utf8JsonWriter` with the new encoder before anything else is written; a failure is D3's **block**. Then: `StoredJson_EscapesOnlyWhatJsonRequires` (`é`, `<`, `&`, `'`, `+` as themselves; `"`, `\`, a tab and U+0001 escaped, in the stated forms); `AControlCharacter_IsEscapedInLowerCaseHex` (U+001F is `\u001f`); `StoredJson_AStringBuiltInCodeWithALoneSurrogate_IsRefused_AndNotCut`, with a lone high surrogate in the middle of a value, at its end, and in a member's name, each a .NET string built in the test: `Write` answers that it cannot be written and gives no bytes; `ANumber_KeepsItsDigits` (the seven of the measured list); `TheFile_EndsWithOneStoredLineEnd`; `AHeaderFile_HasItsThreeParts`, with a body and with none; `ABodyWithNoFinalLineEnd_GetsNone`, and `ABodyThatEndsWithOne_KeepsExactlyThat`; `AnEmptyObjectAndAnEmptyList_AreOnOneLine`; `AFormatFile_KeepsItsKeywordOrder` (R248).
- [ ] **Step 2:** `StoredOrderTests`: a header's members come out in the shape's order; an index's and the manifest's too; each nested struct of the table in its order; `AnAuthorKeyedMap_KeepsItsWrittenOrder`, for each map of the table; `AnObjectRulesFields_KeepTheirOrder`; `ATestFilesOutputs_AndACasesBranches_KeepTheirWrittenOrder` (the default row); `APerLeafReproducible_IsInTheFormatsOrder` (a `retrieve` node's); `AnUnknownMember_IsKept_AfterTheKnownOnes`. `StoredOrder` is held here to part 01's tables, written into the test. The test against the schemas, `TheOrders_MatchTheSchemas`, is Task 4's: a schema order corrected in Task 1's commit is not in the pinned checkout until the pin moves, so the test could not end green here.
- [ ] **Step 3:** `RuleRewritesTests`: part 03 § 11.1's four rows, each compared as a **tree** with the section's example (its printed layout is not the writer's); `current` and `accumulator` in `reduce`; the empty path; `ANativePath_IsRewritten_InAPackageThatDoesNotType` (the package's other rules do not type; `status` inside a `filter` still becomes `item.value.status`); `APathThatStartsWithARootsName_IsNeverRewritten`, one row for each of the seven roots, for `deliverable` under `checks/`, and for `profile`, `snippet`, `part`, `macro` and `renderer`; `ItemId_Content_AndTitle_InAListOperation_AreLeftAsWritten_AndNotReported` (R951); `ANativePathUnderMissing_AndInMissingSomesArray_IsRewritten`; `AThreeOperandComparison_IsRewrittenForLessThanAndLessOrEqualOnly`; `ARuleAtTheDepthBound_IsRefusedForTheBound_AfterAThreeOperandRewrite`; `ABareItemMember_InAListOperation_IsRewrittenAsNative` (R923; in a package that does not type too); the undecided case reports both spellings and changes nothing, where the list operand types; `WhereTheListOperandDoesNotType_NothingIsReported`; `APathThatStartsItemValue_IsNeverUndecided`, over a loop's `.items` whose element has a member `item` (`item.value.item.value`), and the same for `item.parent` and `item.accumulator` (R844); `Format_LeavesWhatItCannotRewriteExactly` (`!!`, `==`, `!=`, `log`, a `var` in array form); a lone `\n` in a title, in a rule's literal, in a format's `default` and in a template's string literal each becomes `\r\n` (R598); `ALineOfAnArray_ThatHoldsABreak_IsSplitInTwo`, for a part's `text`, a macro's `instruction` and a `description`, each giving what step 59a gives for the same file (R901); a `matches` pattern is left; a doubled backslash is left.
- [ ] **Step 4:** `DerivedMembersTests`: on a fictional package with every derived member wrong, each is rewritten to what publish derives; `AHeaderWithNoDependsOn_AndOneWithNoReproducible_AreRepaired` (a missing derived member); `AHeaderMissingAnotherMember_IsNotRepaired_AndNothingIsDerived`; `Derive_SetsTheWrittenValuesAside` (the same values come out whatever is written); `DerivedStep_AndTheFormatter_GiveTheSameMembers`; on an `agent` and a `detect` node the values of `expect.reproducible` are left as written (a `detect` node's per-leaf form is still put in the format's order); `AWrongProducer_OnEveryKindButAgent_IsRewritten_AndAnAgentNodesIsLeft` (R951); `AMissingProducer_IsRepaired`; `TheStandIn_LetsAComputedAndARenderedNodeType`; `Derive_GivesNull_ForACircle`; `AFlagTheDerivationDoesNotKnow_IsNotWritten`; a `retrieve` node's stays per-leaf `true`; `APackageThatDoesNotType_GetsItsLayoutAndRewrites_AndNoDerivedMember` (D5).
- [ ] **Step 5:** `PackageFormatterTests`: `Format_IsIdempotent` over every 32 fixture; `Format_ChangesNoBody_ButALoneBreakInALiteral`; `Format_AFileItCannotRead_IsReturnedAsItCame` (a file that does not parse; a repeated key at the top level; **a repeated key nested inside a format file's `properties` and inside an author-keyed map**, which the formatter never reads into; a lone surrogate as the escape `\ud800` in a value and in a member's name), each listed in `Unread`, each returned byte for byte and none throwing; `Format_ReturnsEveryOtherFileAsItCame` (`README.md`, `notices.json`, `dag.mmd`); `EachChange_HasItsKind`; `AFormattedFixture_HasNoDerivedMemberChanged`, since on the 25 fixtures the derived members are already right.
- [ ] **Step 6:** Implement. `NoBareLineBreakTests` passes with the new files in the tree. Full suite. Commit.

### Task 3: The script, the helpers and step 46, not yet required

**Files:**
- Create: `scripts/format-workflow-package.cs`; `src/Consultologist.PackageFormat/Migration32/FormatterStep.cs` (46, not in the rewriter's list); `tests/V32Scaffold/Formatted.cs` and `Faulted.cs` (D11)
- The check script is not changed here: it says "unformatted" through `PackagePublish`, from Task 4 (D9).
- Test: beside `tests/V32Publish/ScriptsTests.cs`; `tests/V32Renames/RewriterTests.Formatter.cs`

- [ ] **Step 1:** Tests. `FormatScript_ListsWhatWouldChange_AndWritesNothing`; `FormatScript_WithWrite_WritesTheFilesAndTheDrawing`; `FormatScript_WritesCrLf_OnAnLfFolder`, which also asserts that a file with no other change is written, so no file of the folder keeps `\n`; `FormatScript_WithWrite_LeavesNoHalfWrittenFile_WhenAWriteFails` (a write that throws for one file leaves that file's old bytes whole, R951); the exit codes of D8, one test each, among them `FormatScript_WithWrite_OnAPackageThatDoesNotType_WritesTheLayout_AndExits2` (R593), `FormatScript_WhenSomethingWouldChangeAndAFileIsUnread_Exits2`, and `FormatScript_AnUndecidedPath_IsListed_AndChangesNoExitCode` (R844); `FormatScript_SkipsALink_AndWithWrite_RefusesToWriteThroughOne`; `FormatScript_WithWrite_OnAPackageThatTypesAndDoesNotCompile_WritesTheFiles_NoDrawing_AndExits2`; `FormatScript_AStaleDrawing_CountsAsWouldChange_AndAFolderWithNone_DoesNot`; `FormatScript_WithoutWrite_ADrawingOnAPackageThatDoesNotCompile_IsListedAsNotCompared_AndExits2`, which also asserts that nothing is written, and that the same package with no `dag.mmd` has no line for a drawing and takes its exit code from D8's other rows (R1026); `FormatScript_SaysThatWriteCannotBeUndone`; `Faulted_ChangesOneFile_AndNothingElse`; `Step46_ChangesNoDerivedMember_AfterDerivedStep`; `Step46_AnUndecidedPath_IsAHandEditNotice`; `Step46_HasNoReportLineForLayout`.
- [ ] **Step 2:** Implement the script, the two helpers and the step. Full suite. Commit.

### Task 4: The switch

**Earlier plans' tests this task turns, each listed in the pull request:**
- Every test that sends a package built in code through publish, import or the check script: each test project's builder goes through `Formatted.Of` (D11). The builder lists the files changed.
- **Tests whose subject the helper would repair, built with `Faulted.Of` (D11):** `plan-03`'s three line-break refusals (its D12; Task 4 there, the line "one refusal test for each of D12's three sentences") and `Intake_ALoneCr_IsRefused_S01015`; the copied tests of `?:` and of a comparison with three operands; the copied tests of a wrong flag, a wrong `reproducible` and a wrong `producer` where they go through a door; any copied test of an unknown member or of member order. Each then asserts its own sentence, the one D6 names for it, and asserts that "unformatted" is not said beside it.
- `plan-03`'s `Intake_AnLfFile_And_ACrLfFile_GiveOneSourceHash` must pass **unchanged** (R596).
- Every golden and every pinned `sourceHash`, `resolveHash`, `lockHash` and publish hash of a 32 fixture: regenerated, since `sourceHash` is over file text.
- `plan-13`'s `SentBytesTests` must pass **unchanged**. A change there is a **block**: the formatter touched something a model is sent.
- **The copied checker and parser tests that assert S03-006 for `?:`, S03-010 for a three-operand `<` or `<=`, "is missing" for a derived member, S01-027 on a `computed` or `rendered` node, or S01-028 on a kind other than `agent`:** each asserts D6's new sentence. They pass no door and use no helper (D11). The builder lists each.
- `plan-03`'s line-ending tests on a fixture's bytes, where they hold a header's one-line form; `plan-20`'s Task 6 goldens of the two `computed` headers.
- **`plan-03`'s `TheStepList_EndsWithTheDerivedStep_59a_59b_AndTheWrite`** (its Task 4): step 46 now stands between 59b and the write, as `plan-03`'s own D4 says it will. The test is rewritten here and **keeps its name**, so that a later plan finds it. Afterwards it asserts that the step list ends, in this order and with nothing between, with the derived-members step, 59a, 59b and 46, and that the write follows 46. `plan-03`'s file is approved and is not edited; only the test is.
- The other earlier tests of the step list (`plan-04`, `plan-08`, `plan-09`, `plan-17`, `plan-20`) hold a step before the derived-members step and must pass **unchanged**.

**Files:**
- Modify: the pin; `V32/Publish/PackagePublish.cs` and the Api's 32 ingestor (D6); `V32/SourceSentences.cs` or its fellows for D6's ten sentences, in V32's shape check and parser as D6 says; **the V32 copies of the two places that write `manifest.json` before the check** (`Api/V32/V32PackagePublisher.cs`, where `name` and `version` are assigned, and `scripts/check-workflow-package-v32.cs`, its `Versioned`, the copy of 31's lines 290 to 304, which serves `--version`), each of which writes the manifest with `StoredJson.Write` and drops the copy's own rule for the final line end (31 keeps one only if the upload had one): the file ends as `StoredJson.Write` ends it. So the engine's own rewrite is never "unformatted"; `Migration32/` (step 46 registered at D10's place); the 32 fixtures and goldens, regenerated; `external/…/v32/conformance/`, exported with `CONFORMANCE_EXPORT_V32` and pushed
- Test: `tests/V32Publish/UnformattedTests.cs`; `tests/V32Renames/RewriterTests.Formatter.cs` (Task 3's file; the step-list test joins it here, where the step is registered)

- [ ] **Step 1:** Write the failing tests: `Publish_RefusesAnUnformattedFile_AndNamesTheScript`; `Import_RefusesAnUnformattedFile`; `OneSentence_ForEachUnformattedFile`; `EachKindOfChange_GetsItsSentence` (a mis-ordered header and a native path: unformatted; a `?:`, a comparison with three operands, a lone break in a title, a wrong derived member and a missing one: each its own sentence of D6 with the script's name, and not the shared S03-006, S03-010 or "is missing"; a wrong `reproducible` on a `computed` node and a wrong `producer` on a `rendered` node: each the new sentence, and not S01-027 or S01-028; a wrong `producer` on an agent node: S01-028, without the script's name; a break in a pattern: `plan-03`'s sentence, without the script's name; a three-operand `===`: S03-010, without the script's name; an unknown operation that is not `?:` still gets S03-006 without the script's name; a file with a mis-ordered header and a `?:`: both); `TheCheckScript_SaysUnformattedOnce`; `AManifestWithANoBreakSpace_PublishedWithAnAssignedVersion_IsNotUnformatted`, through the publisher and through the check script's `--version` (a formatted manifest whose title holds U+00A0: before this change the engine's own rewrite escaped it and the check refused the engine's bytes); `AManifestWithNoFinalLineEnd_PublishedWithAnAssignedVersion_EndsWithOne`, through both places; `TheStepList_Runs46_After59b_AndBeforeTheWrite`, which asserts that step 46 is the step directly after 59b and that the write comes after it (D10); `AnLfPackage_IsNotUnformatted`; `TheCheckScript_ReadsLfAsStored`; `AFileThatDoesNotParse_GetsItsOwnRefusal_AndNotUnformatted`; `EveryMigratedFixture_IsFormatted`; `AnUndecidedPath_RefusesNoPublish` (R844); `TheOrders_MatchTheSchemas`, which reads the now pinned `external/…/v32/schemas/` and holds `SourceShapes` and `StoredOrder` to each schema's order of `properties`, failing loudly when the folder is absent; `TheFixtures_PublishTheSame_ButForSourceHashes`, which compares each fixture's `resolve.json` before and after as **canonical JSON**, not bytes, and allows only `sourceHash` and the hashes taken over it.
- [ ] **Step 2:** Wire the check and step 46. Regenerate the fixtures and goldens. **What moves, and nothing else:** each fixture's file bytes outside its bodies; `sourceHash`; the hashes taken over it; and each stored test's `fileHash` in a publish report, which is taken over the test file's text (`V31/Publish/PackageTestFile.cs:63`). A body that moves for any reason but a lone break in a string literal (a line end added to or taken from a body's end among them), a `bodyHash` without such a break, a node's hash over its canonical header, a prompt or a render is a **block**.
- [ ] **Step 3:** Export the conformance files, push, and re-pin. Three families move and are named in the pull request: `compiled-documents` (every `sourceHash`), `migration-vectors` (the migrated output is now in the stored form), and `refusal-packages` (each is put in the stored form, so that it is refused for its own reason and not as unformatted; one whose subject the formatter would repair is put in the stored form in everything but that subject, as `Faulted.Of` does, so that its closed list of expected sentences holds its own sentence of D6 and not "unformatted" beside it). `stored-form` (Task 1) is checked against the engine by a test in `UnformattedTests`.
- [ ] **Step 4:** Full suite; `.github/scripts/run-e2e.sh`. Commit.

### Task 5: The documents and the pull request

- [ ] **Step 1:** Documents: `package-format-v32/index.md` (the stored form; the script; what an author writes and what the formatter writes; that a `\n` checkout is accepted); `engine-v32.md` (dev packages are published again from formatted files; the refusals an uploader sees and which names the script).
- [ ] **Step 2:** Full build and suite; each check script. Open the pull request into `m40-build`, with the builder's list of test files changed, the tests built with `Faulted.Of`, the three conformance families and the hashes that moved.

---

## Carried to other plans

- **Plan 19** (`plan-19-concept-nodes-replaced.md`, built after this one): its hand-written files are laid over after the rewriter, so step 46 never reaches them (R561, R579). They are written in the stored form, with their derived members, and its test `EveryHandEditFolder_IsValidAtTheCurrent32` also asserts that `Format` would change none of them. The folders need no `* -text` (D7). Plan 19 says so.
- **Area 12:** it changes the formatter with step 40 and the row's `leaves` (R169, R588): `expect.reproducible` per leaf on `computed` and `rendered`.
- **Slice 6's plan** (`plan-40-republish-door.md`): the bulk publish door against a later formatter. Ruled since: the door formats a package before it publishes it again and says so (R764), and its comparison of two versions' source is made after each is formatted in memory (R781). Both call `PackageFormatter.Format`.

## Points the plan takes on its own

Each is written so that it is not assumed in silence. All seven are ruled: five by R966 and two by R1026.

**Ruled (R966):**

- **Where D6's new sentences are said:** by V32's shape check and parser. The door adds only "unformatted".
- **Which three-operand comparisons are rewritten:** `<` and `<=`, the two JSON Logic itself takes three operands of. Any other keeps S03-010.
- **`profile`, `snippet`, `part`, `macro` and `renderer` at the start of a path are never rewritten,** as the seven roots are not.
- **With `--write`, every file read is written,** changed or not, so that a `\n` folder does not end mixed.
- **A fifth pair of sentences:** S01-027 and S01-028 are split for the derived case, as S03-006 is for `?:`.

**Ruled (R1026):**

- **Where a list operand cannot be typed, an undecided path is not reported.** Nothing is changed in either case; only the report line is at stake (R844). It holds in a valid package too: `ListElement` takes no frame, so a list operation whose list is read from an enclosing item (`filter(item.value.codes, …)`) is never typed, and a path inside it that starts with a root's name is never reported. The root reading wins there, as everywhere.
- **Without `--write`, a stale `dag.mmd` counts as "would change" and a folder with none does not** (D8; R247, R594). A package whose drawing cannot be made, because it does not compile, is listed as not compared, and the exit code is 2.

## Not in this plan

- **Milestone 41:** the Editor running the formatter on paste and on save, and showing the derived members read-only (P42).
- **Slice 4:** the comparison of each `if` with its derived gate, which A18 puts after the formatter.
- **The packages' repository.** It stays `\n` (R342, R596); nothing there is rewritten by this plan.
- **`var`'s array form and default, and an `if` with no else:** not in the stored form. R185 leaves spellings other than the four rewrites as written.

## Verification (end to end)

1. The full build and suite, the e2e script and each check script pass.
2. `V31FrozenTests` passes; `SentBytesTests` passes unchanged; `NoBareLineBreakTests` passes.
3. On a raised fictional folder, which step 46 has already formatted, `dotnet run -v q --file scripts/format-workflow-package.cs -- <folder>` exits 0. With one header's two members swapped by hand it exits 1 and lists the change; with `--write` it exits 0; run again without, it exits 0; the check script then exits 0.
4. The same folder checked out with `\n` line ends passes the check script.

## Not verified while planning (the builder reports, and stops where noted)

- **Whether `Utf8JsonWriter` honours a custom encoder for every character.** Measured since by the second reader on .NET 10: it does, for the four characters and the short escapes. Task 2's first test stays, and stays a **block** if the build machine differs (D3).
- **Whether a native path also draws the checker's own sentence** ("does not exist", `V31/ExpressionChecker.cs:226`) beside "unformatted". The plan requires only that "unformatted" is said and names the script; the builder reports what else is said.
- **A lone surrogate.** Measured since by the third reader: the writer throws for a parsed escape and cuts a string built in code, silently. The plan relies on neither: the formatter looks for one itself.
- **How `RewriterPackage` holds a file, and so how step 46's bytes survive to the rewriter's last write** (the third reader's guess, not confirmed). `plan-03` D5 says step 59a "works on parsed values", and `plan-02` names `RewriterPackage` without its members. If the rewriter writes parsed headers itself at the end, step 46's layout and escapes would be lost after it; if it holds text, step 46 gets files whose line ends are not yet `\r\n`, and V32's `FrontMatter` must split them. The builder reads `RewriterPackage` first; if step 46's output is not what the last write keeps, byte for byte but for line ends, it is a **block**. `plan-25` also edits files after step 46.
- **Whether `plan-03`'s third line-break refusal covers the pair `\r\n` inside an array's line** as well as a lone break. The formatter splits by step 59a's own code either way (R901).
- **Whether publish refuses a lone surrogate today,** and with which sentence.
- **Whether V32's `SourceShapes` is in part 01's order for every file kind** after the renames plan, and whether the v32 schemas' `properties` are. `TheOrders_MatchTheSchemas` shows it; Task 1 reads the two by hand and corrects a schema out of part 01's order in its commit; Task 4's test holds it after the pin. A difference found only then is corrected in the contract repository and re-pinned in Task 4, and the pull request lists each.
- **An empty body.** 31's splitter gives an empty body for a file that ends at the closing fence, with or without a line end (`V31/FrontMatter.cs:28-35`, read by the fourth reader). So two byte forms read as one, and the formatter writes the closing fence with its line end and nothing after; the builder confirms it on V32's copy.
- **Whether `Derive` gives `null` for a fixture where the old `DerivedStep` wrote an added node's members** (the fourth reader's guess, not confirmed). `DerivedStep` calls `Derive` from Task 2 on, and the step is already in the rewriter. If a fixture does not type at that point of the build and a golden moves in Task 2, that is a **block**: what moves is stated only for Task 4.
- **How many fixtures type at 32 when this plan is built.** `AFormattedFixture_HasNoDerivedMemberChanged` passes with nothing derived for a fixture that does not type; the builder reports the number that type, and the test asserts that each of the 22 that publish does.
- **How a per-leaf `expect.reproducible` is ordered before `plan-22`'s `FormatLeaves.Of` exists,** and when the node's format does not resolve (the fourth reader's guess). `plan-15`'s `CallNodeExpect.Read` is the only reader then. Where the format does not resolve, the order written is kept; if `CallNodeExpect.Read` cannot give the format's order of leaves, **block**.
- **Whether step 59a's rewrite is callable on one file's text.** If not it is lifted (Task 2).
- **How many test files build a package in code** and go through a door, and whether each project has one place for it (D11). Not counted.
- **Whether `resolve.json` copies header members in written order.** The comparison in Task 4 is of canonical JSON either way.
- **Whether any earlier plan's test pins a header's bytes** beyond those named in Task 4.
- **What the Web shows** for the new refusals; they arrive as publish refusals and no Web file is expected to change.
- **The 32 folders do not exist yet.** Every path under `V32/`, `Migration32/` and `tests/V32…` is as the earlier plans name them.
- Read for this plan: part 03 in full; plans 02, 03, 13 and 19 by search; `V31/SourceHash.cs`, `SourceShapes.cs` and a fixture's files at the lines cited. Not read: `package-questions.md` P42 and `producers.md` round 11 at source beyond the passages part 03 cites; the Web.

## Revisions (2026-12-26, after the owner's rulings and the independent review)

The draft's points on this part are ruled: escapes (R592), a package that does not type (R593), no `dag.mmd` (R594), step 40 whole in area 12 (R588). Of the reviewer's findings, those that touch this plan:

| Finding | What changed |
|---|---|
| 1 | Task 4 exports, pushes and re-pins the conformance files and names the three families; a new family `stored-form` (D12) |
| 2 | Plan 19's hand-written files are carried: written in the stored form, and its folder test asserts formatted |
| 8 | Step 46's place: after `DerivedStep`, 59a and 59b, before the last write; what it reports (D10) |
| 9 | An encoder of our own on the library's writer, tested on four characters first; the formatter never throws (D3) |
| 10 | "A body is not touched except a lone break in a string literal", by step 59a's code; every line end through `LineEndings` |
| 11 | The stored form stated in full: order below the top level, maps that keep written order, an unknown member, a file that cannot be read, which files, a header file's three parts, the final line end, trees compared, the exit codes with `--write` |
| 12 | Each change has a kind; a wrong derived member, a refused spelling and a lone break keep their sentences (D6); the tests the helper would repair are listed and built raw (D11); `resolve.json` compared as canonical JSON |
| 15 | Stale text removed; the stale-drawing refusal is the copied script's; one branch name for each pull request, marked unchecked |
| O1 | A file with `\n` is not unformatted: judged after intake (R596, D7) |
| O3 | A lone break is rewritten in every string (R598) |
| O4 | Carried to slice 6's plan |

Findings 3 to 7, 13 and 14, and O2, are the first plan's.

**Ruled after the revision (2026-12-26):** a native path is "unformatted" (R601); the rewriter's derived-members step stays and step 46 runs after it and before the final line-ending write (R602); a file that cannot be read is returned as it came and refused by its own sentence, not as "unformatted" (R603).

## Revisions (2026-12-27, after the second independent read)

A second reader, who wrote no plan and saw no earlier review, read this plan against the sources, counted the fixtures' header files and measured the writer on .NET 10. The owner ruled R843 to R845. What changed here:

| Finding or ruling | What changed |
|---|---|
| F1 | A body's end is the author's: the formatter adds no line end to a body and takes none away. The claim that the body ends with the stored line end is dropped; two tests; a moved body end is named as a block in Task 4 |
| R844; F4 | A path that starts `item.value`, `item.parent` or `item.accumulator` is always the stored form; an undecided path never changes the exit code and never refuses. Tests in Tasks 2, 3 and 4; a conformance pair |
| R845 | R601 reads "a native JSON Logic path", which is what this plan already built; no change here |
| F6 | `TheOrders_MatchTheSchemas` moves to Task 4, after the pin; Task 1 reads the schemas' order by hand; Task 2 holds `StoredOrder` to part 01's tables |
| F8 | A repeated key is looked for explicitly, at any depth; the fact row is corrected; nested cases join the test |
| F9 | The door is ruled (R764, R781); `var`'s array form and an `if` with no else are left as written by R185, not "unruled"; the Spec list gains R601 to R603 |
| F10 | `stored-form` gets its row, with `exportedBy`, in the conformance chapter's table in Task 1 |
| F11 | The exit code when both 1 and 2 apply is 2; `{}` and `[]` are on one line; a native path's second sentence is named under *Not verified* |

R843, and findings F2, F3, F5 and F7, are the first plan's.

## Revisions (2026-12-27, after the third independent read)

A third reader, who read the plan before the second read's findings, opened the code it cites and measured the writer again on .NET 10.0.116; the planning agent ran the surrogate measurement itself. Each finding was checked against its source before it was applied. The owner ruled R901.

| Finding or ruling | What changed |
|---|---|
| 2 | A native path is rewritten with no type; a path that starts with a root's name is never rewritten; the undecided case is typed through `ExpressionChecker.ListElement`, from the scopes a package that does not type still has. Four tests. Two choices are the plan's own and are listed |
| 3 | `SourceDerived.Derive` sets the written derived members aside, and a stand-in lets a header that lacks one parse; `DerivedStep` calls the same function. D4, Task 2's files and interfaces, four tests |
| 5 | `Raw.Of` is replaced by `Faulted.Of`: the package is formatted, then given its one fault. D11, Tasks 3 and 4, and the refusal packages |
| 6 | A lone surrogate is looked for explicitly, in values and names, and `StoredJson.Write` refuses one in a value built in code. The fact row is corrected; D3; two tests |
| 7; R901 | A line of an array that holds a line break is split in two, by step 59a's code; a bound passed after it is refused for that |
| 8 | Three kinds and nine sentences: `?:`, a comparison with three operands and a missing derived member each get a new sentence, since S03-006, S03-010 and "is missing" are shared with faults the script cannot fix. D6, D13 and `EachKindOfChange_GetsItsSentence` |
| 10 | Lower-case hex; the default order of any other object; the per-leaf `expect.reproducible` in the format's order now; a format file's strings |
| 11 | Verification 3 uses a folder made unformatted on purpose |
| 12 | The script skips links and refuses to write through one; a package that does not compile gets no `dag.mmd` and exit code 2; a stale drawing counts without `--write`; `--write` cannot be undone, and says so |
| 13 | "Unformatted" is said from `PackagePublish` alone; the check script has no check or switch of its own (D9); Task 3 no longer edits it |
| 17 | How `RewriterPackage` holds a file is named under *Not verified*, with a block (the reader's guess) |
| 19 | A stored test's `fileHash` joins "what moves" |
| R923 | Ruled after the revision: a bare `item.<member>` inside a list operation is rewritten as a native path and leaves the undecided list; one test |

Findings 1, 4, 9, 14, 15 and 16 are the first plan's. Finding 18's design passages are the planning agent's.

## Revisions (2026-12-28, after the fourth independent read)

Each finding's source was opened before the change, but for the three citations marked "not opened for this revision" in the facts. The reader's report is `/home/factory/Projects/M40/scratch-fourth-read/area11-findings.md`.

| Source | Change |
|---|---|
| Finding 3 | The roots never rewritten are the checker's seven, with `deliverable` under `checks/`; the five refused names are never rewritten either (ruled since, R966); the test has a row for each |
| Finding 4 | Two fact rows; Task 4's files gain the V32 copies of the publisher and of the check script's `--version`, each writing the manifest with `StoredJson.Write`; one test with a no-break space |
| Finding 5; R951 | `producer` on every kind but `agent` is a derived member: D4, the stand-in, the rewrite table, D6 and three tests |
| Finding 6 | D6 names where each new sentence is said (V32's shape check and parser; the door adds only "unformatted"); D11 and Task 4 list the copied checker and parser tests that turn; the three-operand rewrite is for `<` and `<=` |
| Finding 7 | The stand-in is the value the types step accepts; a wrong `reproducible` on a `computed` or `rendered` node is S01-027's, split for the derived case; `Derive` gives `null` for a circle too, and an unknown flag is never written |
| Finding 8 | Two of `plan-03`'s three line-break sentences gain the script's name; the pattern's does not. The sentences are ten: five new, five that gain the name |
| Finding 10; R951 | `item.id`, `item.content` and `item.title` are left out of R923's rewrite and keep `plan-20` D3's sentence; one test |
| Finding 13 | A three-operand rewrite can pass a bound, and is then refused for it; a native path under `missing` and in `missing_some`'s array is rewritten; a nested list operand that cannot be typed reports nothing |
| Finding 15; R951 | Each file is written beside itself and moved over; with `--write` every file read is written (ruled since, R966); two tests |
| Finding 16 | The body counts are an overlay, not a sum; the check script's citation; "two choices"; the table row on a lone break names R901; "its values" on a `detect` node; the empty body is read |
| Finding 17 | Three guesses are *Not verified* lines, two with a block |
| Cross-plan pass after the fourth read (2026-12-28) | Citations of other plans by line number are replaced by the decision, task or section they name |
| R966 | Five of the plan's own choices are ruled: where the new sentences are said; `<` and `<=` only; the five refused names never rewritten; every file read written with `--write`; the split of S01-027 and S01-028. Two stay the plan's own (an untyped operand's undecided path; a stale `dag.mmd`) |

## Revisions (2027-01-02, after the fifth read)

Each finding's source was opened before the change. The reader's report is `/home/factory/Projects/M40/scratch-fifth-read/report-20-22.md`.

| Source | Change |
|---|---|
| Finding 21.1 | Task 4's list of earlier tests names `plan-03`'s `TheStepList_EndsWithTheDerivedStep_59a_59b_AndTheWrite`, rewritten there under its own name to hold the tail with step 46 in it. D10 names step 46's neighbours in the one order of part 09 § 5 (R960), with `TheStepList_Runs46_After59b_AndBeforeTheWrite` |
| Finding 21.2; R1026 | D8: without `--write` the publish check runs only when a `dag.mmd` is there; a package that does not compile has its drawing listed as not compared, exit code 2. One test in Task 3; a draft line in D13 |
| Finding 21.3 | D9 cites the check script's lines 169 to 170 |
| Finding 21.4 | Task 4 names `scripts/check-workflow-package-v32.cs` and its `Versioned` |
| Finding 21.5 | Each of the two places drops the copy's rule for the final line end; one test |
| R1026 | The two choices that were the plan's own are ruled and stand; the "not ruled" marks are gone |
| R1012 | Area `11b`: the title, the branch, the issue title and the two commands in *Owner actions* |
