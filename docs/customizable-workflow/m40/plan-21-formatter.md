# specVersion 32 the formatter and the one stored form Implementation Plan (Milestone 40, area 11, second pull request)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

> **Written 2026-12-26 in planning. It is not approved.** A first draft held all of area 11 in one plan. The owner ruled its twelve open points (R584 to R595), and R584 cut the area into two pull requests; this is the second. An independent reviewer, who did not write the draft, then read it against the sources and found this part not ready: the line-ending question was not answered, the stored form was under-specified, and the switch left out the conformance export and plan 19's hand-written files. Its findings are applied, with the owner's rulings R596 to R599. A second independent reader, who wrote no plan and saw no earlier review, read it on 2026-12-27, and the owner ruled its points (R843 to R845); its findings are applied. No point is open. The section *Revisions* at the end lists what changed.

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

This plan is built on the first: two of the four rule rewrites are of list operations, which exist only after it. Its branch is written as `m40-area-11b`, into `m40-build`; the name is the plan's own, and what factoryctl accepts for a second pull request of one area is not checked. The runbook is `docs/customizable-workflow/package-format-v32/BUILD-RUNBOOK.md`; where this plan and its standing rules differ, the runbook wins.

**Goal:** one script rewrites a package to the one stored form and writes its derived members; publish and import refuse a file that is not in that form, and name the script; every migrated package is in it.

**Architecture:** the formatter is one pure class, `V32/Format/PackageFormatter.cs`, in the format library. It takes a package's files and gives them back in the stored form with a list of what it changed, each change of a named kind. It reads no disk and no clock. Three callers use it: the script; publish and import, as a check; the rewriter, as step 46. JSON is written by `System.Text.Json`'s writer with an encoder of our own, and every line end goes through `LineEndings` (`plan-03`, D2). **A file is judged after intake has converted its line ends** (R596), so a file with `\n` between lines is never unformatted for that. A fault the formatter can fix that already has a sentence of its own keeps it; "unformatted" is said only of layout and of a native path.

**Tech Stack:** .NET 10, xUnit, NSubstitute. `System.Text.Json` (`Utf8JsonWriter`, `JsonNode`, a subclass of `JavaScriptEncoder`). No new package.

**Spec:** `docs/customizable-workflow/m40/design-32/03-rule-language.md` §§ 10 and 11; `01-files-and-members.md`, each file kind's member table; `09-migration-and-switch.md` § 4 (step 46) and A18; `producers.md`, round 11; `package-questions.md`, P42; `plan-03-line-endings.md` (D2, D4, D5, D12); `plan-20-list-operations.md`; `design-rulings.md`, R142, R185, R198, R238, R239, R247, R248, R341, R342, R344, R347, R351, R481, R517, R561, R579, R584, R588, R592 to R594, R596, R598, R601 to R603, R764, R781, R844, R845.

## Counted, read and measured for this plan

| Fact | Basis |
|---|---|
| `sourceHash` is taken over each source file's text, with `\r\n` read as `\n` at 31. So the stored form changes it for every package | read, `V31/SourceHash.cs:22-37` |
| Source is `manifest.json`, a `README.md`, and every file under the nine folders. `notices.json`, `resolve.json`, `lock.json`, `publish.json` and `dag.mmd` are not | read, `V31/SourceHash.cs:39-43` |
| A header file at 31 is a `---` line, the header as JSON on one line, a `---` line, then the body | read, a fixture's `nodes/section_count.md` |
| `SourceShapes` holds one flat list of members for each file kind, and no order below the top level | read, `V31/SourceShapes.cs:44, 68-165` |
| 32's intake makes a `\n` file and a `\r\n` file alike, and one `sourceHash` | read, `plan-03`, lines 33, 43 and 233 |
| The repository's `.gitattributes` is `* text=auto`; 31's check script reads `\r\n` as `\n` on purpose, refuses a stale `dag.mmd`, passes a folder that has none, and has `--write-dag` | read, `scripts/check-workflow-package-v31.cs:18-20` |
| `plan-03`'s `NoBareLineBreakTests` fails on a `\n` escape or a bare `WriteIndented` in V32 code outside `LineEndings.cs` | read, `plan-03`, D2 |
| `plan-03`'s step 59a already rewrites a lone `\n` or `\r` in every string of every JSON file and in each string literal of a template's body | read, `plan-03`, D5 |
| The rewriter's order today ends: the derived members (`DerivedStep`); 59a; 59b; the `\r\n` write, which has no number | read, `plan-02`, D7 and D8; `plan-03`, D4; R347 |
| Numbers keep their digits through `JsonNode`: `1.0`, `1e3`, `1.50`, `-0`, `0.1E-5`, a 23-digit integer and `2E+2` survive parse, reorder, `DeepClone` and an indented write; the write is idempotent | **measured** by the reviewer, .NET 10, `/home/factory/Projects/M40/scratch-rules-review/stj/Program.cs` |
| No built-in encoder escapes "only what JSON requires". `UnsafeRelaxedJsonEscaping` still escapes U+00A0, U+2028, U+007F and every astral code point; the default also escapes `é`, `<`, `&`, `'` and `+` | **measured** by the reviewer |
| A string that holds a lone surrogate makes the writer throw `InvalidOperationException` | **measured** by the reviewer, and again by the second reader |
| A repeated key does **not** make `JsonNode` throw unless that object's members are accessed: `JsonNode.Parse` then `WriteTo` writes the repeated key through. 31's strict reader refuses one by its own check | **measured** by the second reader (the first review's row said it throws on first access, which holds only for an object the formatter reads into); read, `V31/StrictJson.cs:160-169` |
| A `JavaScriptEncoder` subclass on `Utf8JsonWriter` is honoured on .NET 10: U+007F, U+00A0, U+2028 and an astral character are written as themselves, the short escapes work, and `{}` and `[]` are written on one line | **measured** by the second reader, `/home/factory/Projects/M40/scratch-second-read/area11/enc/Program.cs` |
| Of the fixtures' header files, about four in ten have a body that does not end with a line end (172 of 395 with hand edits laid over; 7 more have an empty body) | counted by the second reader; counted again on `migrated/` alone, 152 of 356 and 6 |
| An element of a loop's `.items` has a member `item`, and `item` is also a root name | read, `V31/ScopeTree.Items.cs:128-134` |
| The contract repository's check requires every conformance family to have a row, with `exportedBy`, in the conformance chapter's table of the format document | read, `external/…/scripts/check-v31.py:724-733` |
| `ToJsonString` writes no final line end | **measured** by the reviewer |
| The 31 conformance folder holds `compiled-documents/*/resolve.json` (with `sourceHash`), `migration-vectors` and `refusal-packages` | read, `external/…/v31/conformance/` |
| Plan 19's hand-written files, about 70 in five folders, are laid over after the rewriter | read, `plan-19`, D4; R561, R579 |
| The printer already reads its own text back, and "any change to its output is a major version" | read, `V31/JsonLogicPrinter.cs:10-16, 186` |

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
| A lone `\n` or `\r` in a string | refused at publish (R351); rewritten by step 59a | also rewritten by the formatter, in every string | R198, R598 |
| The derived members | written by the author, checked at publish | written by the formatter, checked at publish, whose sentence gains the script's name | round 11 |
| `?:` and a comparison with three operands | refused, each with its sentence | still refused with that sentence, which names the script; the formatter rewrites them | part 03 §§ 4.6, 11.1 |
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
| A string | only the escapes JSON requires (R592): `"`, `\` and U+0000 to U+001F, the short form where JSON has one (`\r`, `\n`, `\t`, `\b`, `\f`) and `\u` with four hex digits otherwise. Every other character is written as itself: `é`, `<`, `&`, `'`, `+`, U+007F, U+00A0, U+2028 and an astral character |
| `true`, `false`, `null` | lower case |

**Member order.**

| Where | Order |
|---|---|
| The top level of each file kind | V32's `SourceShapes` for that kind, which the renames plan holds to part 01's tables. An index and the manifest follow their schemas' order |
| A struct the format defines, at any depth: `expect`, `dependsOn`, `onEmpty` and the other `on…` structs, `stop`, `prompt`, a part, an input, `source`, `entry`, `body`, `markers`, `classifier`, `retry` | a new table, `V32/Format/StoredOrder.cs`, written from part 01's tables. A test holds it and `SourceShapes` to the order of `properties` in the v32 schemas |
| A map keyed by a name an author chose: `inputs`, a node's `with`, `parts`, `bindings`, an `object` rule's fields, a snippet's `value`, a format's `properties` | the order written, always. The evaluator keeps an `object`'s field order in the value |
| A rule | untouched but for the rewrites below: an operation is an object of one key, and its operands are a list |
| A format file | its keywords in the order written; only white space and escapes change (R248) |
| A member the shape does not know | kept, after the known members, in the order written. It is never dropped; publish refuses it with the sentence it has today |

**A header file.** Line 1 is `---`. The header follows as JSON in the form above. Then a line `---`. The body follows, **byte for byte as it came**, but for the one rewrite below. Each of the two fence lines and the header ends with the stored line end. **The body's end is the author's:** the formatter adds no line end to a body and takes none away, since about four in ten fixture bodies end without one and an added one would move `bodyHash` and the prompt sent. A file with an empty body ends with the line end after the closing fence and nothing more. The header and body are split by V32's `FrontMatter`, not by the formatter's own reading.

**What is rewritten inside a value.**

| What | Becomes | Kind of change | Ruling |
|---|---|---|---|
| `?:` | `if` | refused spelling | part 03 § 11.1 |
| A comparison with three operands | two joined by `and`, the middle operand written twice | refused spelling | part 03 § 11.1 |
| Inside a list operation, a `var` whose path does not start at a root; the empty path | `item.value.<path>`; `item.value` | native path | part 03 § 11.1 |
| Inside `reduce`, `current` and `accumulator` | `item.value` and `item.accumulator` | native path | part 03 § 11.1 |
| A lone `\n` or `\r` in any string of a JSON file or a header, a title included | `\r\n` | line break | R198, R351, R598 |
| A lone `\n` or `\r` escape in a string literal inside a template's body | `\r\n` | line break | R198; `plan-03`, D5 |
| A derived member that is missing or wrong | what publish derives | derived member | round 11 |

- **Not rewritten:** `!!`, `==`, `!=` and `log`; a `matches` pattern (R198; `plan-03`'s table of pattern forms); `var`'s array form and default, and an `if` with no else. R185 rules that spellings other than the four rewrites are left as written, so each keeps whatever refusal it has today.
- **A path that starts `item.value`, `item.parent` or `item.accumulator` is always the stored form** (R844). The formatter never reports it and never changes it. Without this, every correct rule over a loop's `.items` would be reported on every run, since an `.items` element has a member called `item` (plan 19's propose assembly reads `item.value.item.value`).
- **One case the formatter will not decide** (part 03 § 11.1): any other path inside a list operation that starts with a root's name (`node`, `input`, `pass`, a bare `item` with another second segment) while the element's format has a member of that name. Nothing is changed and both spellings are reported. **An undecided path never changes the script's exit code and never refuses a publish or an import** (R844): it is a line in the script's output and, in the rewriter, a hand-edit notice (D10).
- **A body is not touched except for a lone break in a string literal.** The code is step 59a's (`Migration32/LiteralSteps.cs`): if it is not callable on one file's text as it stands, it is lifted into the format library and 59a calls the same function.

**A file the formatter cannot read.** A JSON file or header that does not parse, that holds a repeated key at any depth, or that holds a string the writer will not write (a lone surrogate) is returned as it came and listed with its reason. **A repeated key is looked for explicitly,** by a walk of the tokens as 31's strict reader makes (`V31/StrictJson.cs:160-169`, in its V32 copy): `JsonNode` writes one through without complaint in an object the formatter never reads into, such as a format file or an author-keyed map. It is not "unformatted": publish's own refusal of it speaks.

## Decisions this plan takes

| # | Decision | Source |
|---|---|---|
| D1 | **The formatter is one pure function.** `PackageFormatter.Format(files, registry)` takes a package's files after intake's conversion and gives the files in the stored form, the changes, what it would not decide, what it could not read, and why the derived members were not written. The script, the publish check and step 46 all call it. | P42; R185 |
| D2 | **Each change has a kind,** one of: `white space`, `member order`, `escape`, `native path`, `refused spelling`, `line break`, `derived member`. The kind decides which sentence publish says (D6). | part 03 §§ 4.6, 11.2; the review |
| D3 | **An encoder of our own on the library's writer.** `V32/Format/StoredJsonEncoder.cs` subclasses `JavaScriptEncoder` and escapes only `"`, `\` and U+0000 to U+001F. Task 2 writes the test of U+00A0, U+2028, U+007F and an astral character **first**; if `Utf8JsonWriter` escapes any of them in spite of the encoder, it is a **block**, and the planning agent brings the choice of a writer of our own. | R592; measured |
| D4 | **The derived members the formatter writes:** `dependsOn.model`, `dependsOn.run` and `dependsOn.profile` on every node and check, from the copied `SourceDerived.Flags`; `expect.reproducible` on every kind but `agent` and `detect`, in the form that kind has today: `true` on `computed` and `rendered`, the derived value on flow nodes and `call` (R239), the per-leaf `true` on `retrieve` (R517). | round 11; part 03 § 11.2; R588 |
| D5 | **A package that does not type** (R593). The layout, the rule rewrites and the line breaks are always written. The derived members are written only when the package then parses and types. Otherwise `NotDerived` holds the refusals, and the script says the derived members were not written. | R593 |
| D6 | **Which sentence.** Publish and import run `Format` on the package after intake. A change of kind `white space`, `member order`, `escape` or `native path` makes the file **unformatted**: one sentence for each such file, naming the file and the script. A `refused spelling` keeps the sentence that names the operation (part 03 § 4.6), a `line break` keeps `plan-03`'s sentence (its D12), and a `derived member` keeps its own (part 03 § 11.2); each of the three gains the script's name. A file with changes of both sorts gets both. A file the formatter could not read gets neither from here. `dag.mmd` is not part of it: publish writes its own (R247). | P42; part 03 §§ 4.6, 11.2 |
| D7 | **Judged after intake** (R596). "Would change" compares `Format`'s output with the file as intake's conversion left it. So line ends between lines never make a file unformatted, a Linux checkout under `* text=auto` passes, and the hand-edit folders and the packages' repository need no `* -text`. The check script converts the same way before it compares, as 31's reads `\r\n` as `\n`. | R596; `plan-03`, lines 33 and 43 |
| D8 | **The script.** `scripts/format-workflow-package.cs <package-dir> [--write]`. Without `--write` it lists each file it would change and the kinds, and writes nothing: exit code 0 when nothing would change, 1 when something would, 2 when it could not finish (a file it could not read, or derived members not written). **When both hold, 2.** An undecided path is listed and changes no exit code (R844). With `--write` it writes what it can, and `dag.mmd` by the check script's own drawing code: exit code 0 when all is written or nothing needed writing, 2 when it could not finish; never 1. It writes `\r\n`, whatever the checkout's own line ends. | R185, R247, R593 |
| D9 | **The check script.** `scripts/check-workflow-package-v32.cs` gains the unformatted check and the three sentences' script name. Its refusal of a stale `dag.mmd`, its pass for a folder with none, and `--write-dag` are the copied script's and are kept (R594). The test fixtures carry no `dag.mmd`. | R247, R594; `check-workflow-package-v31.cs:18-20` |
| D10 | **Step 46 is the formatter.** It runs after `DerivedStep`, 59a and 59b, and before the rewriter's last `\r\n` write. `DerivedStep` stays where `plan-02` put it; on the rewriter's output step 46 then changes no derived member, and a test holds that. Every later plan's step that changes which nodes exist is placed before it; slice 4's comparison of each `if` with its derived gate comes after it (A18). It has no report line for layout. An undecided path is a hand-edit notice; by R844 a path that starts `item.value`, `item.parent` or `item.accumulator` is never one. `NotDerived` is not an error of this step: the package's own refusals are reported where they are today. | A18; R347, R481; `plan-02`, D7 and D8; `plan-03`, D4 |
| D11 | **Tests that build a package in code** pass it through `Formatted.Of(files)`, a test helper over `PackageFormatter.Format`, at the place each test project builds its upload. **A test whose subject is a fault the formatter would repair does not:** it builds through `Raw.Of(files)`, which only converts line ends as intake does. Task 4 lists them. The refusal of D6 sits at the doors (publish, import, the check script) and not in `SourceCheck.Run`, so tests of the parser and the checker need no change. | judgement; the review |
| D12 | **A new conformance family, `stored-form`:** pairs of a file as written and the same file in the stored form, one pair for each row of *The stored form, exactly*, and one file that cannot be read. The stored form is part of the contract from Task 1. | the review; judgement |
| D13 | **New sentences are drafts** until slice 6's review, each listed in the pull request: an unformatted file; the script's name added to three sentences; the formatter's "both spellings" notice; "the derived members were not written". | K44 |

## Owner actions (not tasks)

1. After this plan is merged, dev packages published at 32 before it are published again from formatted files; a stored version is not rewritten.

## Review Focus

1. **The formatter must never change what a package means.** Formatting twice gives the same bytes; a formatted package publishes to the same `resolve.json` as before but for its hashes over source text; a body's bytes are untouched but for a lone break in a string literal; a rule with `!!` or `==` is left → `Format_IsIdempotent`, `Format_ChangesNoBody_ButALoneBreakInALiteral`, `Format_LeavesWhatItCannotRewriteExactly`, `TheFixtures_PublishTheSame_ButForSourceHashes` (Tasks 2, 4).
2. **A French note's characters must survive.** `é`, a no-break space, U+2028, U+007F and an emoji are each written as themselves, and read back equal → `StoredJson_WritesTheFourCharactersAsThemselves`, `StoredJson_EscapesOnlyWhatJsonRequires` (Task 2).
3. **The formatter must never throw, and never drop.** A file that does not parse, a repeated key, a lone surrogate, a member the shape does not know → `Format_AFileItCannotRead_IsReturnedAsItCame`, one case each; `AnUnknownMember_IsKept_AfterTheKnownOnes` (Task 2).
4. **A checkout's line ends must not refuse a package.** The same package with `\n` and with `\r\n` between lines publishes alike, and neither is unformatted → `AnLfPackage_IsNotUnformatted`, `TheCheckScript_ReadsLfAsStored` (Task 4).
5. **The right sentence for each fault.** A wrong derived member, a `?:`, a lone break in a title and a mis-ordered header each get their own sentence, and each names the script → `EachKindOfChange_GetsItsSentence` (Task 4).

---

### Task 1: The contracts, pushed and not pinned

**Files (in `external/consultologist-package-format`, branch `m40-build`):** `v32/sentences.json` (D13's sentences, as drafts); `package-format-v32.md` (the stored form, as the section above, and D6's rule); `v32/conformance/stored-form/` with its hand-written pairs (D12), among them an empty object and an empty list on one line, a header file whose body ends with no line end, and a rule over `.items` that reads `item.value.item.value` and is unchanged; its entry in `index.json`, since the folder exists in the same commit; and **its row in the conformance chapter's table of `package-format-v32.md`, with `exportedBy`**, which the check requires of every family (`scripts/check-v31.py:724-733`, and its v32 copy). **The schemas' order of `properties` is read against part 01's tables here, by hand or by a throwaway script, and a schema out of that order is corrected in this commit;** the pull request lists each. The test that holds it runs after the pin (Task 4).

- [ ] **Step 1:** Commit, run the contract repository's own check, and push; the pin does not move. Full suite in the engine repository, unchanged.

### Task 2: The formatter, written and not called

**Files:**
- Create: `src/Consultologist.PackageFormat/V32/Format/PackageFormatter.cs`, `StoredJson.cs`, `StoredJsonEncoder.cs` (D3), `StoredOrder.cs`, `RuleRewrites.cs`, `DerivedMembers.cs` (D4)
- Modify: `Migration32/LiteralSteps.cs` only if 59a's function must be lifted (see *A body is not touched*)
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
  ```

- [ ] **Step 1:** `StoredJsonTests`, the encoder first: `StoredJson_WritesTheFourCharactersAsThemselves` (U+00A0, U+2028, U+007F, an astral character). Run it against a bare `Utf8JsonWriter` with the new encoder before anything else is written; a failure is D3's **block**. Then: `StoredJson_EscapesOnlyWhatJsonRequires` (`é`, `<`, `&`, `'`, `+` as themselves; `"`, `\`, a tab and U+0001 escaped, in the stated forms); `ANumber_KeepsItsDigits` (the seven of the measured list); `TheFile_EndsWithOneStoredLineEnd`; `AHeaderFile_HasItsThreeParts`, with a body and with none; `ABodyWithNoFinalLineEnd_GetsNone`, and `ABodyThatEndsWithOne_KeepsExactlyThat`; `AnEmptyObjectAndAnEmptyList_AreOnOneLine`; `AFormatFile_KeepsItsKeywordOrder` (R248).
- [ ] **Step 2:** `StoredOrderTests`: a header's members come out in the shape's order; an index's and the manifest's too; each nested struct of the table in its order; `AnAuthorKeyedMap_KeepsItsWrittenOrder`, for each map of the table; `AnObjectRulesFields_KeepTheirOrder`; `AnUnknownMember_IsKept_AfterTheKnownOnes`. `StoredOrder` is held here to part 01's tables, written into the test. The test against the schemas, `TheOrders_MatchTheSchemas`, is Task 4's: a schema order corrected in Task 1's commit is not in the pinned checkout until the pin moves, so the test could not end green here.
- [ ] **Step 3:** `RuleRewritesTests`: part 03 § 11.1's four rows, each compared as a **tree** with the section's example (its printed layout is not the writer's); `current` and `accumulator` in `reduce`; the empty path; the undecided case reports both spellings and changes nothing; `APathThatStartsItemValue_IsNeverUndecided`, over a loop's `.items` whose element has a member `item` (`item.value.item.value`), and the same for `item.parent` and `item.accumulator` (R844); `Format_LeavesWhatItCannotRewriteExactly` (`!!`, `==`, `!=`, `log`, a `var` in array form); a lone `\n` in a title, in a rule's literal and in a template's string literal each becomes `\r\n` (R598); a `matches` pattern is left; a doubled backslash is left.
- [ ] **Step 4:** `DerivedMembersTests`: on a fictional package with every derived member wrong, each is rewritten to what publish derives; on an `agent` and a `detect` node `expect.reproducible` is left as written; a `retrieve` node's stays per-leaf `true`; `APackageThatDoesNotType_GetsItsLayoutAndRewrites_AndNoDerivedMember` (D5).
- [ ] **Step 5:** `PackageFormatterTests`: `Format_IsIdempotent` over every 32 fixture; `Format_ChangesNoBody_ButALoneBreakInALiteral`; `Format_AFileItCannotRead_IsReturnedAsItCame` (a file that does not parse; a repeated key at the top level; **a repeated key nested inside a format file's `properties` and inside an author-keyed map**, which the formatter never reads into; a lone surrogate), each listed in `Unread`, each returned byte for byte and none throwing; `Format_ReturnsEveryOtherFileAsItCame` (`README.md`, `notices.json`, `dag.mmd`); `EachChange_HasItsKind`; `AFormattedFixture_HasNoDerivedMemberChanged`, since on the 25 fixtures the derived members are already right.
- [ ] **Step 6:** Implement. `NoBareLineBreakTests` passes with the new files in the tree. Full suite. Commit.

### Task 3: The script, the helpers and step 46, not yet required

**Files:**
- Create: `scripts/format-workflow-package.cs`; `src/Consultologist.PackageFormat/Migration32/FormatterStep.cs` (46, not in the rewriter's list); `tests/V32Scaffold/Formatted.cs` and `Raw.cs` (D11)
- Modify: `scripts/check-workflow-package-v32.cs` (the unformatted check, behind a switch the next task turns on)
- Test: beside `tests/V32Publish/ScriptsTests.cs`; `tests/V32Renames/RewriterTests.Formatter.cs`

- [ ] **Step 1:** Tests. `FormatScript_ListsWhatWouldChange_AndWritesNothing`; `FormatScript_WithWrite_WritesTheFilesAndTheDrawing`; `FormatScript_WritesCrLf_OnAnLfFolder`; the exit codes of D8, one test each, among them `FormatScript_WithWrite_OnAPackageThatDoesNotType_WritesTheLayout_AndExits2` (R593), `FormatScript_WhenSomethingWouldChangeAndAFileIsUnread_Exits2`, and `FormatScript_AnUndecidedPath_IsListed_AndChangesNoExitCode` (R844); `Step46_ChangesNoDerivedMember_AfterDerivedStep`; `Step46_AnUndecidedPath_IsAHandEditNotice`; `Step46_HasNoReportLineForLayout`.
- [ ] **Step 2:** Implement the script, the two helpers and the step. Full suite. Commit.

### Task 4: The switch

**Earlier plans' tests this task turns, each listed in the pull request:**
- Every test that sends a package built in code through publish, import or the check script: each test project's builder goes through `Formatted.Of` (D11). The builder lists the files changed.
- **Tests whose subject the helper would repair, moved to `Raw.Of`:** `plan-03`'s three line-break refusals (its D12; Task 4 there, the line "one refusal test for each of D12's three sentences") and `Intake_ALoneCr_IsRefused_S01015`; the copied tests of `?:` and of a comparison with three operands; the copied tests of a wrong flag and a wrong `reproducible`; any copied test of an unknown member or of member order. Each then asserts its own sentence, now with the script's name.
- `plan-03`'s `Intake_AnLfFile_And_ACrLfFile_GiveOneSourceHash` must pass **unchanged** (R596).
- Every golden and every pinned `sourceHash`, `resolveHash`, `lockHash` and publish hash of a 32 fixture: regenerated, since `sourceHash` is over file text.
- `plan-13`'s `SentBytesTests` must pass **unchanged**. A change there is a **block**: the formatter touched something a model is sent.
- `plan-03`'s line-ending tests on a fixture's bytes, where they hold a header's one-line form; `plan-20`'s Task 6 goldens of the two `computed` headers.

**Files:**
- Modify: the pin; `V32/Publish/PackagePublish.cs` and the Api's 32 ingestor (D6); `V32/SourceSentences.cs` or its fellows for the script's name in three sentences; `Migration32/` (step 46 registered at D10's place); `scripts/check-workflow-package-v32.cs` (the switch on); the 32 fixtures and goldens, regenerated; `external/…/v32/conformance/`, exported with `CONFORMANCE_EXPORT_V32` and pushed
- Test: `tests/V32Publish/UnformattedTests.cs`

- [ ] **Step 1:** Write the failing tests: `Publish_RefusesAnUnformattedFile_AndNamesTheScript`; `Import_RefusesAnUnformattedFile`; `OneSentence_ForEachUnformattedFile`; `EachKindOfChange_GetsItsSentence` (a mis-ordered header and a native path: unformatted; a `?:`, a lone break in a title and a wrong derived member: each its own sentence with the script's name; a file with a mis-ordered header and a `?:`: both); `AnLfPackage_IsNotUnformatted`; `TheCheckScript_ReadsLfAsStored`; `AFileThatDoesNotParse_GetsItsOwnRefusal_AndNotUnformatted`; `EveryMigratedFixture_IsFormatted`; `AnUndecidedPath_RefusesNoPublish` (R844); `TheOrders_MatchTheSchemas`, which reads the now pinned `external/…/v32/schemas/` and holds `SourceShapes` and `StoredOrder` to each schema's order of `properties`, failing loudly when the folder is absent; `TheFixtures_PublishTheSame_ButForSourceHashes`, which compares each fixture's `resolve.json` before and after as **canonical JSON**, not bytes, and allows only `sourceHash` and the hashes taken over it.
- [ ] **Step 2:** Wire the check and step 46. Regenerate the fixtures and goldens. **What moves, and nothing else:** each fixture's file bytes outside its bodies; `sourceHash`; the hashes taken over it. A body that moves for any reason but a lone break in a string literal (a line end added to or taken from a body's end among them), a `bodyHash` without such a break, a node's hash over its canonical header, a prompt or a render is a **block**.
- [ ] **Step 3:** Export the conformance files, push, and re-pin. Three families move and are named in the pull request: `compiled-documents` (every `sourceHash`), `migration-vectors` (the migrated output is now in the stored form), and `refusal-packages` (each is put in the stored form, so that it is refused for its own reason and not as unformatted; one whose subject the formatter would repair is kept raw and its expected sentence gains the script's name). `stored-form` (Task 1) is checked against the engine by a test in `UnformattedTests`.
- [ ] **Step 4:** Full suite; `.github/scripts/run-e2e.sh`. Commit.

### Task 5: The documents and the pull request

- [ ] **Step 1:** Documents: `package-format-v32/index.md` (the stored form; the script; what an author writes and what the formatter writes; that a `\n` checkout is accepted); `engine-v32.md` (dev packages are published again from formatted files; the refusals an uploader sees and which names the script).
- [ ] **Step 2:** Full build and suite; each check script. Open the pull request into `m40-build`, with the builder's list of test files changed, the tests moved to `Raw.Of`, the three conformance families and the hashes that moved.

---

## Carried to other plans

- **Plan 19** (`plan-19-concept-nodes-replaced.md`, built after this one): its hand-written files are laid over after the rewriter, so step 46 never reaches them (R561, R579). They are written in the stored form, with their derived members, and its test `EveryHandEditFolder_IsValidAtTheCurrent32` also asserts that `Format` would change none of them. The folders need no `* -text` (D7). Plan 19 says so.
- **Area 12:** it changes the formatter with step 40 and the row's `leaves` (R169, R588): `expect.reproducible` per leaf on `computed` and `rendered`.
- **Slice 6's plan** (`plan-40-republish-door.md`): the bulk publish door against a later formatter. Ruled since: the door formats a package before it publishes it again and says so (R764), and its comparison of two versions' source is made after each is formatted in memory (R781). Both call `PackageFormatter.Format`.

## Not in this plan

- **Milestone 41:** the Editor running the formatter on paste and on save, and showing the derived members read-only (P42).
- **Slice 4:** the comparison of each `if` with its derived gate, which A18 puts after the formatter.
- **The packages' repository.** It stays `\n` (R342, R596); nothing there is rewritten by this plan.
- **`var`'s array form and default, and an `if` with no else:** not in the stored form. R185 leaves spellings other than the four rewrites as written.

## Verification (end to end)

1. The full build and suite, the e2e script and each check script pass.
2. `V31FrozenTests` passes; `SentBytesTests` passes unchanged; `NoBareLineBreakTests` passes.
3. `dotnet run -v q --file scripts/format-workflow-package.cs -- <a raised fictional folder>` exits 1 and lists changes; with `--write` it exits 0; run again without, it exits 0; the check script then exits 0.
4. The same folder checked out with `\n` line ends passes the check script.

## Not verified while planning (the builder reports, and stops where noted)

- **Whether `Utf8JsonWriter` honours a custom encoder for every character.** Measured since by the second reader on .NET 10: it does, for the four characters and the short escapes. Task 2's first test stays, and stays a **block** if the build machine differs (D3).
- **Whether a native path also draws the checker's own sentence** ("does not exist", `V31/ExpressionChecker.cs:226`) beside "unformatted". The plan requires only that "unformatted" is said and names the script; the builder reports what else is said.
- **Whether the writer, given a string with a lone surrogate, can be made not to throw.** The plan does not rely on it: such a file is unread.
- **Whether publish refuses a lone surrogate today,** and with which sentence.
- **Whether V32's `SourceShapes` is in part 01's order for every file kind** after the renames plan, and whether the v32 schemas' `properties` are. `TheOrders_MatchTheSchemas` shows it; Task 1 reads the two by hand and corrects a schema out of part 01's order in its commit; Task 4's test holds it after the pin. A difference found only then is corrected in the contract repository and re-pinned in Task 4, and the pull request lists each.
- **Whether V32's `FrontMatter` splits a header file with an empty body** in one byte form only.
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
